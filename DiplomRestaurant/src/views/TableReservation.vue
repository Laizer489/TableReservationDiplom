<script setup>
import { ref, computed, onMounted, watch } from 'vue';
import axios from 'axios';
import cookies from 'vue-cookies';

// --- Reactive State (Composition API) ---
const reservationIdsToPay = ref([]); // Holds IDs for the payment loop
const prs = ref(0); // Person number
const tme = ref(''); // time
const dte = ref(''); // date
const pne = ref(''); // phone number

const selected = ref([]); // list of selected tables
const tableList = ref([]); // list of tables
const unavailableMessage = ref(''); // message
const messageColor = ref('black'); // color of the message

const selectedType = ref(null); 
const dishTypes = ref([]); 
const filteredDishes = computed(() => {
    if (selectedType.value === null) {
        return dishes.value;
    }
    return dishes.value.filter(dish => dish.DishTypeId === selectedType.value);
});

// --- MODAL STATES ---
const showMenuModal = ref(false);
const dishes = ref([]); // To store available dishes from API
const selectedDishes = ref([]); // Dishes the user wants to order
const currentReservationIdForOrder = ref(null); // The ID from the newly created reservation

const showPaymentModal = ref(false);
const lastReservationId = ref(null);
const isProcessingPayment = ref(false);
const isProcessingOrder = ref(false);

// --- Methods ---
const fetchCategories = async () => {
    try {
        const response = await axios.get('https://localhost:7212/api/FoodReservation/Получить типы блюд');
        dishTypes.value = response.data;
    } catch (e) {
        console.error("Error fetching categories:", e);
    }
};

const availableTables = computed(() => {
    const maxTableCapacity = tableList.value.length > 0 
        ? Math.max(...tableList.value.map(t => t.tableCapacity)) 
        : 0;

    return tableList.value
        .map(table => ({
            text: `стол ${table.tableId}, Место: ${table.tablePlace}, до ${table.tableCapacity} персон`,
            value: table,
            capacity: table.tableCapacity
        }))
        .filter(option => {
            if (prs.value <= 0) return false;

            if (prs.value <= maxTableCapacity) {
                return option.capacity >= prs.value && option.capacity <= (prs.value + 2);
            } 
            else {
                return true; 
            }
        });
});


const clearMessage = () => {
    unavailableMessage.value = '';
    messageColor.value = 'black';
};

const getType = async (typeId) => {
    try {
        const response = await axios.get(`https://localhost:7212/api/TableReservationMain/Получить тип по идентификатору?id=${typeId}`);
        return response.data.TypeName;
    } catch (e) {
        console.error("Ошибка при получении Типа стола:", e);
        return "Unknown";
    }
};

const fetchTables = async () => {
    try {
        const response = await axios.get('https://localhost:7212/api/TableReservationMain/Получить столы');
        tableList.value = response.data;
    } catch (e) {
        console.error("Ошибка при получении данных о столах:", e);
    }
};
watch(prs, (newVal) => {
    selected.value = [];
});

const preventBadPaste = (e) => {
  const clipboardData = e.clipboardData || window.clipboardData;
  const pastedData = clipboardData.getData('Text');

  if (!/^\d+$/.test(pastedData)) {
    e.preventDefault();
  }
};

const validateInput = (e) => {
  const cleanValue = e.target.value.replace(/[^0-9]/g, '');
  if (e.target.value !== cleanValue) {
    e.target.value = cleanValue;
  }
}
const handleKeyDown = (e) => {
  if (['-', '+', 'e', '.', ','].includes(e.key)) {
    e.preventDefault();
  }
};

const fetchExistingReservations = async (tableId, date) => {
    try {
        const response = await axios.get(`https://localhost:7212/api/Reservation/Получить бронь по дате и времени?tableId=${tableId}&date=${date}`);
        return response.data || [];
    } catch (e) {
        console.error("Ошибка при получении списка резерваций:", e);
        return [];
    }
};

const newReservation = async () => {
    isProcessingPayment.value = true;
    clearMessage();
    
    try {
        const endsAt = new Date(new Date().setHours(new Date().getHours() + 2));
        const formattedEndTime = endsAt.toTimeString().slice(0, 5);

        const reservationPromises = selected.value.map(tableObj => {
            return axios.post('https://localhost:7212/api/Reservation/Добавить бронь', {
                tableId: tableObj.tableId,
                userId: cookies.get('user_id') || 35,
                startTime: tme.value,
                date: dte.value,
                peoples: prs.value,
                endTime: formattedEndTime,
                status: "Не оплачен",
                phone: pne.value
            });
        });
        
        const responses = await Promise.all(reservationPromises);
        const firstResId = responses[0].data.reservationId;
        reservationIdsToPay.value = responses.map(res => res.data.reservationId);
        currentReservationIdForOrder.value = firstResId;

        const wantFood = window.confirm("Бронирование создано! Желаете заказать блюда к вашему столу?");

        if (wantFood) {
            showMenuModal.value = true;
            await fetchDishes();
        } else {
            showMenuModal.value = false;
            showPaymentModal.value = true;
        }
    } catch (error) {
        console.error('Error adding Reservations:', error);
        messageColor.value = 'red';
        unavailableMessage.value = "Ошибка при создании брони.";
    } finally {
        isProcessingPayment.value = false;
    }
};
const resetForm = () => {
    prs.value = 0;
    tme.value = '';
    dte.value = '';
    pne.value = '';
    selected.value = [];
};
const processPayment = async () => {
    isProcessingPayment.value = true;
    messageColor.value = 'black';
    
    try {
        const paymentPromises = reservationIdsToPay.value.map(id => {
            const statusName = 'Оплачен';
            const url = `https://localhost:7212/api/Reservation/Обновление статуса?id=${id}&status=${statusName}`;
            return axios.put(url);
        });

        await Promise.all(paymentPromises);

        messageColor.value = 'green';
        unavailableMessage.value = "Все оплаты прошли успешно! Столы забронированы.";
        showPaymentModal.value = false;
        reservationIdsToPay.value = []; // Clear after success
    } catch (error) {
        console.error("Payment Error:", error);
        messageColor.value = 'red';
        unavailableMessage.value = "Ошибка при проведении одной из оплат.";
    } finally {
        isProcessingPayment.value = false;
    }
};

const toggleTable = (tableObj) => {
    const index = selected.value.findIndex(item => item.tableId === tableObj.tableId);
    if (index > -1) {
        selected.value.splice(index, 1);
    } else {
        selected.value.push(tableObj);
    }
    clearMessage();
    
    const currentTotalCapacity = selected.value.reduce((sum, t) => sum + t.tableCapacity, 0);
    
    if (prs.value > 0 && currentTotalCapacity < prs.value) {
        messageColor.value = 'orange';
        // This tells the user exactly how many more seats they need to add!
        unavailableMessage.value = `Внимание: Текущая вместимость: ${currentTotalCapacity}. Нужно добавить еще ${prs.value - currentTotalCapacity} мест.`;
    } else if (prs.value > 0 && currentTotalCapacity >= prs.value) {
        messageColor.value = 'green';
        unavailableMessage.value = `Все столы выбраны! Суммарная вместимость: ${currentTotalCapacity}`;
    }
};

const closePaymentModal = () => {
    messageColor.value = 'green';
    unavailableMessage.value = "Бронирование сохранено! Вы можете оплатить его позже в любое время.";
    showPaymentModal.value = false;
    lastReservationlyId.value = null;
    resetForm();
};

onMounted(async () => {
    fetchTables();
    await fetchCategories();
});

const fetchDishes = async () => {
    try {
        // Replace with your actual endpoint to get dishes that are "В меню"
        const response = await axios.get('https://localhost:7212/api/FoodReservation/Все блюда');
        dishes.value = response.data;
    } catch (e) {
        console.error("Ошибка при получении меню:", e);
    }
};

const toggleDish = (dish) => {
    const index = selectedDishes.value.findIndex(d => d.DishId === dish.DishId);
    if (index > -1) {
        selectedDishes.value.splice(index, 1);
    } else {
        selectedDishes.value.push(dish);
    }
};

const submitOrder = async () => {
    if (selectedDishes.value.length === 0) {
        alert("Выберите хотя бы одно блюдо!");
        return;
    }

    isProcessingOrder.value = true;
    try {
        const orderResponse = await axios.post(`https://localhost:7212/api/Order/Добавить заказ?reservation=${currentReservationIdForOrder.value}`);
        const newOrderId = orderResponse.data.OrderId;

        const dishPromises = selectedDishes.value.map(dish => {
            const url = `https://localhost:7212/api/Order/Добавить блюдо в заказ?dishId=${dish.DishId}&orderId=${newOrderId}`;
            return axios.post(url, {});
        });

        await Promise.all(dishPromises);

        // SUCCESS: Close menu and IMMEDIATELY open payment
        showMenuModal.value = false;
        showPaymentModal.value = true; 
        alert("Заказ добавлен! Теперь вы можете завершить оплату стола.");
        
    } catch (error) {
        console.error("Ошибка при создании заказа:", error);
        alert("Ошибка при сохранении заказа.");
    } finally {
        isProcessingOrder.value = false;
    }
};
</script>

<template>
 <div class="reservation-form-tally">
    <div class="reservation-form-container">
        <p class="form-title">Бронирование столов</p>

        <div class="form-group">
          <label for="personinp">Количество человек</label>
          <input type="number" v-model.number="prs" @input="clearMessage; validateInput" @paste="preventBadPaste" @keydown="handleKeyDown" min="0" id="personinp" class="form-input" placeholder="0"/>
        </div>

        <!-- NEW: TABLE SELECTION GRID -->
        <div class="table-selection-container">
            <label class="selection-label">Выберите стол(а):</label>
            <div class="tables-grid">
                <div 
                    v-for="option in availableTables" 
                    :key="option.value.tableId"
                    class="table-card"
                    :class="{ 'is-selected': selected.some(s => s.tableId == option.value.tableId) }"
                    @click="toggleTable(option.value)"
                >
                    <span class="table-number">🪑 {{ option.text }}</span>
                    <span class="table-status">Доступен</span>
                </div>
            </div>
        </div>

        <div class="form-group">
          <label for="timeInput">Выберите время</label>
          <input type="time" id="timeInput" v-model="tme" @input="clearMessage" class="form-input" />
        </div>

        <div class="form-group">
          <label for="dateInput">Выберите дату</label>
          <input type="date" id="dateInput" v-model="dte" @input="clearMessage" class="form-input" />
        </div>

        <div class="form-group">
          <length for="phoneInput">Телефон</length>
          <input type="tel" id="phoneInput" v-model="pne" @input="clearMessage" class="form-input" />
        </div>

        <button 
            @click="newReservation" 
            class="submit-button" 
            :disabled="selected.length === 0 || selected.reduce((sum, t) => sum + t.tableCapacity, 0) <= prs.value"
            >
            Забронировать ({{ selected.length }} стол(а).)
        </button>

        <p :style="{ color: messageColor }" class="error-message">
            {{ unavailableMessage }}
        </p>
      </div>
    </div>

 
     <div v-if="showMenuModal" class="modal-overlay">
            <div class="modal-content menu-modal">
    <h3 class="menu-title">Меню ресторана</h3>
    <p class="menu-subtitle">Закажите блюда к вашему столу заранее!</p>
    
    <!-- NEW CATEGORY NAVIGATION -->
    <div class="category-nav">
        <button 
            @click="selectedType = null" 
            :class="{ active: selectedType === null }"
            class="category-btn"
        >
            Все
        </button>
        <button 
            v-for="type in dishTypes" 
            :key="type.TypeId"
            @click="selectedType = type.TypeId"
            :class="{ active: selectedType === type.TypeId }"
            class="category-btn"
        >
            {{ type.TypeName }}
        </button>
    </div>

    <!-- THE CATALOG GRID -->
    <div class="catalog-container">
        <div 
            v-for="dish in filteredDishes" 
            :key="dish.DishId" 
            class="catalog-item"
            @click="toggleDish(dish)"
            :class="{ 'is-selected': selectedDishes.some(d => d.DishId === dish.DishId) }"
        >
            <div class="menu-dish-info">
                <span class="dish-name">{{ dish.DishName }}</span>
                <span class="dish-price">{{ dish.DishPrice }} ₽</span>
            </div>
        </div>

        <!-- Show message if category is empty -->
        <div v-if="filteredDishes.length === 0" class="empty-msg">
            В этой категории пока нет блюд.
        </div>
    </div>

    <div class="menu-footer">
        <div class="menu-total">
            Итого: {{ selectedDishes.reduce((sum, d) => sum + d.DishPrice, 0) }} ₽
        </div>
        <div class="modal-actions">
            <button @click="showMenuModal = false" class="btn-secondary">Закрыть</button>
            <button @click="submitOrder" class="btn-pay" :disabled="isProcessingOrder">
                {{ isProcessingOrder ? '...' : 'Заказать блюда' }}
            </button>
        </div>
    </div>
</div>
     </div>
     
     <div v-if="showPaymentModal" class="modal-overlay">
            <div class="modal-content">
                <h3>Подтверждение оплаты</h3>
                <p>Вы забронировали столов: {{ reservationIdsToPay.length }}</p> 
                <p>Желаете оплатить бронь сейчас?</p>
                
                <div class="modal-actions">
                    <button @click="closePaymentModal" class="btn-secondary" :disabled="isProcessingPayment">
                        Оплатить позже
                    </button>
                    <button @click="processPayment" class="btn-pay" :disabled="isProcessingPayment">
                        {{ isProcessingPayment ? 'Оплата...' : 'Оплатить все столы' }}
                    </button>
                </div>
            </div>
        </div>
    </template>

<style scoped>
.reservation-form-container {
  display: flex;
  flex-direction: column;
  align-items: center; 
  padding: 30px;
  border: 1px solid #ccc;
  border-radius: 8px;
  box-shadow: 0 2px 10px rgba(0, 0, 0, 0.1);
  max-width: 400px; 
  margin: 40px auto; 
  font-family: sans-serif;
}

.form-title {
  font-size: 24px;
  font-weight: bold;
  margin-bottom: 25px;
  color: #333;
}

.form-group {
  display: flex;
  flex-direction: column;
  width: 100%; 
  margin-bottom: 20px; 
}

.form-group label {
  margin-bottom: 8px; 
  font-size: 16px;
  color: #555;
  font-weight: 500;
}

.form-input,
.form-select {
  padding: 12px 15px;
  border: 1px solid #ddd;
  border-radius: 5px;
  font-size: 16px;
  width: 100%; 
  box-sizing: border-box; 
}

.form-select {
  appearance: none; 
  background-image: url('data:image/svg+xml;charset=utf-8,<svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24"><path d="M7 10l5 5 5-5z" fill="%236c757d"/></svg>'); /* Добавляем стрелку */
  background-repeat: no-repeat;
  background-position: right 15px top 50%;
  background-size: 16px auto;
}

.form-input::placeholder {
  color: #aaa;
}

.submit-button {
  width: 100%;
  padding: 12px 20px;
  background-color: #007bff;
  color: white;
  border: none;
  border-radius: 5px;
  font-size: 18px;
  font-weight: bold;
  cursor: pointer;
  transition: background-color 0.3s ease;
  margin-top: 10px;
}

.submit-button:hover {
  background-color: #0056b3;
}

.error-message {
  color: v-bind(messageColor);
  margin-top: 15px;
  font-size: 14px;
  text-align: center;
}

/* MODAL STYLES */
.modal-overlay {
  position: fixed;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  background: rgba(0, 0, 0, 0.6);
  display: flex;
  justify-content: center;
  align-items: center;
  z-index: 1000;
}

.modal-content {
  background: white;
  padding: 30px;
  border-radius: 12px;
  max-width: 350px;
  width: 90%;
  text-align: center;
  box-shadow: 0 4px 20px rgba(0,0,0,0.3);
}

.modal-content h3 {
  margin-top: 0;
  color: #333;
}

.modal-actions {
  display: flex;
  gap: 10px;
  margin-top: 25px;
}

.btn-secondary {
  flex: 1;
  padding: 10px;
  background: #6c757d;
  color: white;
  border: none;
  border-radius: 5px;
  cursor: pointer;
}

.btn-pay {
  flex: 1;
  padding: 10px;
  background: #6c757d;
  color: white;
  border: none;
  border-radius: 5px;
  font-weight: bold;
  cursor: pointer;
}

.btn-pay:hover {
  background: #218838;
}

.btn-secondary:hover {
  background: #5a6268;
}

/* Disable button state */
button:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.table-selection-container {
    width: 100%;
    margin-bottom: 20px;
    text-align: left;
}

.selection-label {
    display: block;
    font-size: 14px;
    color: #666;
    margin-bottom: 8px;
    font-weight: bold;
}

/* The Grid Layout */
.tables-grid {
    display: grid;
    grid-template-columns: repeat(3, 1fr); /* 3 columns of tables */
    gap: 10px;
    background: #f8f9fa;
    padding: 10px;
    border-radius: 8px;
    border: 1px solid #ddd;
}

/* The Individual Table Card */
.table-card {
    display: flex;
    flex-direction: column;
    align-items: center;
    justify-content: center;
    padding: 10px 5px;
    background: white;
    border: 2px solid #eee;
    border-radius: 8px;
    cursor: pointer;
    transition: all 0.2s ease;
    user-select: none; /* Prevents text highlighting while clicking */
}

.table-number {
    font-weight: bold;
    font-size: 14px;
}

.table-status {
    font-size: 10px;
    color: #28a745;
    text-transform: uppercase;
}

/* When a user clicks/selects a table */
.table-card.is-selected {
    background-color: #007bff;
    border-color: #0056b3;
    color: white;
    transform: scale(1.05);
    box-shadow: 0 4px 8px rgba(0, 123, 255, 0.3);
}

.table-card.is-selected .table-status {
    color: #e0e0e0;
}

/* Disable button if no table selected */
.submit-button:disabled {
    background-color: #ccc;
    cursor: not-allowed;
    opacity: 0.7;
}

/* Small responsive tweak */
@media (max-width: 350px) {
    .tables-grid {
        grid-template-columns: repeat(2, 1fr);
    }
}

/* NEW: MENU MODAL STYLES */
.menu-modal {
    max-width: 450px;
    width: 95%;
}

.menu-grid {
    max-height: 300px;
    overflow-y: auto;
    margin: 20px 0;
    border: 1px solid #eee;
    border-radius: 8px;
    padding: 10px;
    background: #f9f9f9;
}

.menu-item {
    display: flex;
    justify-content: space-between;
    padding: 10px;
    border-bottom: 1px solid #ddd;
    cursor: pointer;
    transition: background 0.2s;
}

.menu-item:hover {
    background: #e9ecef;
}

.menu-item.is-selected {
    background: #d4edda;
    border-color: #c3e6cb;
}

.dish-name {
    font-weight: 500;
}

.dish-price {
    color: #28a745;
    font-weight: bold;
}

.menu-footer {
    margin-top: 20px;
    padding-top: 15px;
    border-top: 1px solid #eee;
}

.menu-total {
    font-size: 18px;
    font-weight: bold;
    margin-bottom: 15px;
}

/* Ensure the overlay covers everything */
.modal-overlay {
    z-index: 2000;
}

.category-nav {
    display: flex;
    justify-content: center;
    gap: 10px;
    margin-bottom: 20px;
    flex-wrap: wrap;
    padding: 5px;
}

.category-btn {
    padding: 6px 15px;
    border: 1px solid #ddd;
    background: white;
    border-radius: 20px;
    cursor: pointer;
    transition: all 0.3s ease;
    font-weight: 600;
    font-size: 14px;
}

.category-btn:hover {
    background: #f8f9fa;
    border-color: #343a40;
}

.category-btn.active {
    background: #343a40;
    color: white;
    box-shadow: 0 4px 8px rgba(0,0,0,0.2);
}

/* Adjusted Catalog Grid for the Modal size */
.catalog-container {
    display: grid;
    grid-template-columns: repeat(auto-fill, minmax(140px, 1fr)); 
    gap: 10px;
    max-height: 300px;
    overflow-y: auto;
    padding: 10px;
    background: #f8f9fa;
    border-radius: 8px;
    border: 1px solid #eee;
    margin-bottom: 15px;
}

.catalog-item {
    display: flex;
    flex-direction: column;
    align-items: center;
    padding: 10px;
    background: white;
    border-radius: 8px;
    border: 1px solid #eee;
    cursor: pointer;
    transition: all 0.2s ease;
    text-align: center;
}

.catalog-item:hover {
    transform: translateY(-2px);
    box-shadow: 0 4px 8px rgba(0,0,0,0.1);
}

.catalog-item.is-selected {
    background: #d4edda;
    border-color: #c3e6cb;
}

.empty-msg {
    grid-column: 1 / -1;
    text-align: center;
    padding: 20px;
    color: #888;
    font-style: italic;
}

.menu-title {
    margin-top: 0;
    color: #333;
}

.menu-subtitle {
    color: #666;
    font-size: 0.9em;
}

</style>