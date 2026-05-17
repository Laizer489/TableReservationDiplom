<script setup>
import { computed } from 'vue';

// Define props
const props = defineProps({
  reservation: {
    type: Object,
    required: true
  }
});

// Define emits
const emit = defineEmits(['cancel', 'pay']);

// Logic for disabling the button
const isCancelDisabled = computed(() => {
  const allowedStatusesToCancel = ['Не оплачен', 'Оплачен'];
  return !allowedStatusesToCancel.includes(props.reservation.ReservationStatus);
});

const isUnpaid = computed(() => {
  return props.reservation.ReservationStatus === 'Не оплачен';
});

const handleCancel = () => {
  emit('cancel', props.reservation.ReservationId);
};

const handlePay = () => {
  emit('pay', props.reservation.ReservationId)
}
</script>

<template>
  <div class="reservation-item">
    <h4>Бронирование №{{ reservation.reservationNumber }}</h4>
    <p><strong>Столик:</strong> {{ reservation.ReservationTableId }}</p>
    <p><strong>Тип столика:</strong> {{ reservation.Reservation_TableType || 'Не указан' }}</p>
    <p><strong>Кол-во человек:</strong> {{ reservation.ReservationPersons }}</p>
    <p><strong>Дата:</strong> {{ reservation.ReservationDate }}</p>
    <p><strong>Время:</strong> {{ reservation.ReservationStartTime }} - {{ reservation.ReservatoinEndTime }}</p>
    <p><strong>Статус:</strong> 
      <span :class="['status', reservation.ReservationStatus.toLowerCase().replace(/\s/g, '_')]">
        {{ reservation.ReservationStatus }}
      </span>
    </p>
    
    <div class="actions">
      <!-- Cancel Button -->
      <button
        @click="handleCancel"
        :disabled="isCancelDisabled"
        :class="{ 'disabled-button': isCancelDisabled, 'btn-cancel': true }"
      >
        Отменить
      </button>

      <!-- Pay Button: Only shows if status is 'Не оплачен' -->
      <button
        v-if="isUnpaid"
        @click="handlePay"
        class="btn-pay"
      >
        Оплатить столик
      </button>
    </div>
  </div>
</template>

<style scoped>
.reservation-item {
  border: 1px solid #e0e0e0;
  padding: 15px;
  border-radius: 5px;
  background-color: #f9f9f9;
}
h4 {
  margin-top: 0;
  margin-bottom: 10px;
  color: #333;
}
p {
  margin-bottom: 5px;
  font-size: 0.95em;
}
button {
  background-color: #e74c3c;
  color: white;
  border: none;
  padding: 8px 15px;
  border-radius: 4px;
  cursor: pointer;
  margin-top: 10px;
  transition: background-color 0.3s ease;
}
button:hover:not(:disabled) {
  background-color: #c0392b;
}
button:disabled {
  background-color: #ccc;
  cursor: not-allowed;
}
.status.в.ожидании { color: orange; }
.status.подтверждена { color: green; }
.status.отменена { color: red; }

.actions {
  display: flex;
  gap: 10px;
  margin-top: 15px;
}

.btn-pay {
  background-color: #2ecc71; /* Green color for payment */
  color: white;
  border: none;
  padding: 8px 15px;
  border-radius: 4px;
  cursor: pointer;
  transition: background-color 0.3s ease;
}

.btn-pay:hover {
  background-color: #27ae60;
}

.btn-cancel {
  background-color: #e74c3c;
}

.status.не_оплачен {
  color: #e67e22; /* Orange for unpaid */
  font-weight: bold;
}

.status.оплачен {
  color: #27ae60; /* Green for paid */
}
</style>