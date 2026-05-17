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

// --- MODAL STATES ---
const showPaymentModal = ref(false);
const lastReservationId = ref(null);
const isProcessingPayment = ref(false);

// --- DISH ORDERING STATE ---
const showDishModal = ref(false);
const dishesMenu = ref([]); // All available dishes from DB
const cart = ref([]);      // Items the user wants to order

// --- Methods ---
const availableTables = computed(() => {
    // 1. Find the largest table capacity we have in our list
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
            // If user enters 0 or empty, show nothing or all (your choice)
            if (prs.value <= 0) return false;

            // IF the request is SMALLER than or EQUAL to the biggest table:
            // Only show tables that can fit the request exactly (the old way)
            if (prs.value <= maxTableCapacity) {
                return option.capacity >= prs.value && option.capacity <= (prs.value + 2);
            } 
            
            // IF the request is LARGER than the biggest table (The "Big Group" Mode):
            // Show ALL tables so the user can start adding them up!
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
// We use a watcher to automatically trigger the filter whenever 'prs' changes
watch(prs, (newVal) => {
    selected.value = [];
});

const preventBadPaste = (e) => {
  const clipboardData = e.clipboardData || window.clipboardData;
  const pastedData = clipboardData.getData('Text');

  // If the pasted string contains anything other than digits, block it
  if (!/^\d+$/.test(pastedData)) {
    e.preventDefault();
  }
};

const validateInput = (e) => {
  // Replace anything that isn't a digit (use [^0-9.] if you want decimals)
  const cleanValue = e.target.value.replace(/[^0-9]/g, '');
  if (e.target.value !== cleanValue) {
    e.target.value = cleanValue;
  }
}
const handleKeyDown = (e) => {
  // Prevent symbols: '-', '+', 'e', '.', and ','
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
    // Validation
    if (selected.value.length === 0 || !tme.value || !prs.value || !dte.value || !pne.value) {
        messageColor.value = "red";
        unavailableMessage.value = 'Пожалуйста, заполните все поля и выберите хотя бы один стол';
        return;
    }

    const totalCapacitySelected = selected.value.reduce((sum, table) => sum + table.tableCapacity, 0);

    // 1. Validation: Check if user provided enough people to justify the table count
    if (prs.value > 0 && totalCapacitySelected < prs.value) {
        messageColor.value = 'red';
        unavailableMessage.value = `Вы выбрали столы, но их суммарная вместимость (${totalCapacitySelected}) меньше количества человек (${prs.value}). Добавьте еще столы!`;
        return;
    }

    // 2. Basic validation (same as before)
    if (selected.value.length === 0 || !tme.value || !dte.value || !pne.value) {
        messageColor.value = "red";
        unavailableMessage.value = 'Пожалуйста, выберите все необходимые столы и заполните данные!';
        return;
    }

    // Check availability for ALL selected tables
    const reservationTime = new Date(`${dte.value} ${tme.value}`);
    
    for (const tableObj of selected.value) {
        const existingReservations = await fetchExistingReservations(tableObj.tableId, dte.value);
        
        for (const res of existingReservations) {
            let existingEndTime = new Date(`${dte.value} ${res.ReservationStartTime}`);
            existingEndTime.setHours(existingEndTime.getHours() + 3);

            if (reservationTime < existingEndTime) {
                messageColor.value = "red";
                unavailableMessage.value = `Стол ${tableObj.tableId} уже занят на это время.`;
                return; // Stop execution if any table is unavailable
            }
        }
    }

    reservationIdsToPay.value = [];
    messageColor.value = 'black';
    unavailableMessage.value = "Обработка бронирования...";

    try {
        let endsTime = new Date(`${dte.value} ${tme.value}`);
        endsTime.setHours(endsTime.getHours() + 3);
        const formattedEndTime = `${endsTime.getHours().toString().padStart(2, '0')}:${endsTime.getMinutes().toString().padStart(2, '0')}`;

        // IMPORTANT: We capture the response from the API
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

        reservationIdsToPay.value = responses.map(res => res.data.reservationId);

        messageColor.value = 'green';
        unavailableMessage.value = `Успешно забронировано столов: ${reservationIdsToPay.value.length}. Желаете оплатить?`;

        lastReservationId.value = reservationIdsToPay.value;
        showPaymentModal.value = true;

        resetForm();
    } catch (error) {
        console.error('Error adding Reservations:', error);
        messageColor.value = 'red';
        unavailableMessage.value = "Ошибка при создании одной или нескольких броней.";
    }
    finally {
        isProcessingPayment.value = false
    }
};
const resetForm = () => {
    prs.value = 0;
    tme.value = '';
    dte.value = '';
    pne.value = '';
    selected.value = [];
};

// --- NEW PAYMENT FUNCTION ---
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
    showPaymentModal.value = false;
    lastReservationId.value = null;
};

onMounted(() => {
    fetchTables();
});

// Fetch dishes when the dish modal opens
const fetchDishes = async () => {
    try {
        const response = await axios.get('https://localhost:7212/api/Dish/ПолучитьВсе');
        dishesMenu.value = response.data;
    } catch (e) {
        console.error("Ошибка при получении меню:", e);
    }
};

const addToCart = (dish) => {
    const existing = cart.value.find(item => item.DishId === dish.DishId);
    if (existing) {
        existing.quantity += 1;
    } else {
        cart.value.push({ ...dish, quantity: 1 });
    }
};

const removeFromCart = (dishId) => {
    const index = cart.value.findIndex(item => item.DishId === dishId);
    if (index > -1) {
        if (cart.value[index].quantity > 1) {
            cart.value[index].quantity -= 1;
        } else {
            cart.value.splice(index, 1);
        }
    }
};

const cartTotal = computed(() => {
    return cart.value.reduce((sum, item) => sum + (item.DishPrice * item.quantity), 0);
});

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

 
    <!-- MODAL OVERLAY -->
    <div v-if="showPaymentModal" class="modal-overlay">
    <div class="modal-content">
        <h3>Подтверждение оплаты</h3>
        <!-- Updated text to show the number of tables -->
        <p>Вы забронировали столов: {{ reservationIdsToPay.length }}<br> 
        Желаете оплатить бронь сейчас?</p>
        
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
</style>

