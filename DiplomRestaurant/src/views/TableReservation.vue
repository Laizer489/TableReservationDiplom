vue
<script setup>
import { ref, computed, onMounted, watch } from 'vue';
import axios from 'axios';
import cookies from 'vue-cookies';

// --- Reactive State (Composition API) ---
const prs = ref(0);
const tme = ref('');
const dte = ref('');
const pne = ref('');
const selected = ref(""); // Stores the table object
const tableList = ref([]);
const tbls = ref([]); // The list used for the dropdown
const unavailableMessage = ref('');
const messageColor = ref('black');

// --- NEW STATE FOR MODAL ---
const showPaymentModal = ref(false);
const lastReservationId = ref(null);
const isProcessingPayment = ref(false);

const availableTables = computed(() => {
    return tableList.value.map(table => ({
        text: `стол ${table.tableId}, Место: ${table.tablePlace}, до ${table.tableCapacity} персон`,
        value: table,
        capacity: table.tableCapacity
    })).filter(option => option.capacity >= prs.value); 
});

// --- Methods ---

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
        // We just store the raw data. We don't need a separate 'tbls' ref anymore.
        tableList.value = response.data;
    } catch (e) {
        console.error("Ошибка при получении данных о столах:", e);
    }
};
// We use a watcher to automatically trigger the filter whenever 'prs' changes
watch(prs, (newVal) => {
    selected.value = ""; 
    // Resetting selected to "" ensures the dropdown goes back to "Пожалуйста, выберите стол"
});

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
    if (!selected.value || !tme.value || !prs.value || !dte.value || !pne.value) {
        messageColor.value = "red";
        unavailableMessage.value = 'Пожалуйста, заполните все поля';
        return;
    }

    let userId = cookies.get('user_id') || '';

    // Check availability logic
    const reservationTime = new Date(`${dte.value} ${tme.value}`);
    const existingReservations = await fetchExistingReservations(selected.value.tableId, dte.value);

    let isAvailable = true;
    for (const res of existingReservations) {
        let existingEndTime = new Date(`${dte.value} ${res.ReservationStartTime}`);
        existingEndTime.setHours(existingEndTime.getHours() + 3); // Add 3 hours duration

        // If the requested time falls within an existing booking window
        if (reservationTime < existingEndTime) {
            isAvailable = false;
            break;
        }
    }

    if (!isAvailable) {
        messageColor.value = "red";
        unavailableMessage.value = "Этот стол будет использоваться в это время.";
        return;
    }

    // Prepare End Time for API (Assuming 3 hour slot)
    let endsTime = new Date(`${dte.value} ${tme.value}`);
    endsTime.setHours(endsTime.getHours() + 3);
    const formattedEndTime = `${endsTime.getHours().toString().padStart(2, '0')}:${endsTime.getMinutes().toString().padStart(2, '0')}`;

    try {
        // IMPORTANT: We capture the response from the API
        const response = await axios.post('https://localhost:7212/api/Reservation/Добавить бронь', {
            tableId: selected.value.tableId,
            userId: cookies.get('user_id') || '',
            startTime: tme.value,
            date: dte.value,
            peoples: prs.value,
            endTime: formattedEndTime,
            status: "Не оплачен",
            phone: pne.value
        });

        const reservationId = response.data.reservationId;

        messageColor.value = 'green';
        unavailableMessage.value = "Бронирование успешно!";

        lastReservationId.value = reservationId;
        showPaymentModal.value = true;
        // Reset form
        prs.value = 0;
        tme.value = '';
        dte.value = '';
        pne.value = '';
    } catch (error) {
        console.error('Error adding Reservation:', error);
        messageColor.value = 'red';
        unavailableMessage.value = "Ошибка при сохранении брони.";
    }
};

// --- NEW PAYMENT FUNCTION ---
const processPayment = async () => {
    isProcessingPayment.value = true;
    try {
        // The URL format you requested: /api/Reservation/Обновление статуса?id={id}&{statusName}
        // Note: I am assuming the status name in the query string is 'Оплачен'
        const statusName = 'Оплачен';
        const url = `https://localhost:7212/api/Reservation/Обновление статуса?id=${lastReservationId.value}&status=${statusName}`;
        
        await axios.put(url);

        messageColor.value = 'green';
        unavailableMessage.value = "Оплата прошла успешно! Стол забронирован.";
        showPaymentModal.value = false; // Close modal on success
    } catch (error) {
        console.error("Payment Error:", error);
        alert("Ошибка при проведении оплаты.");
    } finally {
        isProcessingPayment.value = false;
    }
};

const closePaymentModal = () => {
    showPaymentModal.value = false;
    lastReservationId.value = null;
};

onMounted(() => {
    fetchTables();
});
</script>

<template>
 <div class="reservation-form-container">
    <p class="form-title">Резервирование столов</p>

    <div class="form-group">
      <label for="personinp">Ожидаемое кол-во человек</label>
      <input
        type="number"
        v-model.number="prs"
        id="personinp"
        class="form-input"
        placeholder="Введите количество"
      />
    </div>

    <div class="form-group">
      <label for="tableselect">Выберите стол</label>
      <!-- We loop through 'availableTables' instead of 'tbls' -->
      <select
        v-model="selected"
        name="tableselect"
        id="tableselect"
        class="form-select"
      >
        <option disabled value="">Пожалуйста, выберите стол</option>
        <option
          v-for="option in availableTables"
          :key="option.value.tableId"
          :value="option.value"
        >
          {{ option.text }}
        </option>
      </select>
    </div>

    <div class="form-group">
      <label for="timeInput">Выберите время</label>
      <input type="time" id="timeInput" v-model="tme" class="form-input" />
    </div>

    <div class="form/group">
      <label for="dateInput">Выберите дату</label>
      <input type="date" id="dateInput" v-model="dte" class="form-input" />
    </div>

    <div class="form-group">
      <label for="phoneInput">Введите телефон</label>
      <input type="tel" id="phoneInput" v-model="pne" class="form-input" />
    </div>

    <button @click="newReservation" class="submit-button">Зарезервировать</button>

    <!-- Using v-bind for dynamic color -->
    <p :style="{ color: messageColor }" class="error-message">
        {{ unavailableMessage }}
    </p>
  </div>

 
    <!-- MODAL OVERLAY -->
    <div v-if="showPaymentModal" class="modal-overlay">
        <div class="modal-content">
            <h3>Подтверждение оплаты</h3>
            <p>Вы забронировали стол на {{ dte }}.<br> Желаете оплатить бронь сейчас?</p>
            
            <div class="modal-actions">
                <button @click="closePaymentModal" class="btn-secondary" :disabled="isProcessingPayment">
                    Закрыть
                </button>
                <button @click="processPayment" class="btn-pay" :disabled="isProcessingPayment">
                    {{ isProcessingPayment ? 'Оплата...' : 'Оплатить стол' }}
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
  background: #28a745;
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
</style>

