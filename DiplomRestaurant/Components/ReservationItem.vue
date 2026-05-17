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
  emit('cancel', props.reservation.items);
};

const handlePay = () => {
  emit('pay', props.reservation.items)
}
</script>

<template>
  <div class="reservation-item group-item">
    <h4 class="group-header">
      Бронирование (Группа)
    </h4>
    <p><strong>Дата:</strong> {{ reservation.ReservationDate }} {{ reservation.ReservationStartTime }} - {{ reservation.ReservatoinEndTime }}</p>
    <p><strong>Всего человек:</strong> {{ reservation.totalPersons }}</p>
    <p class="item-count">Столиков в заказе: {{ reservation.items.length }}</p>
    <p>Статус: {{ reservation.ReservationStatus }}</p>
    
    <div class="group-details">
       <!-- You can list individual tables here if you want -->
       <small v-for="item in reservation.items" :key="item.ReservationId">
         Стол №{{ item.ReservationTableId }}
       </small>
    </div>
    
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

.group-item {
  border: 2px solid #2ecc71; /* Green border to signify a group/batch */
  background-color: #f0fff4;
}
.group-header {
  color: #27ae60;
  margin-bottom: 5px;
}
.item-count {
  font-size: 0.8em;
  color: #666;
}
</style>