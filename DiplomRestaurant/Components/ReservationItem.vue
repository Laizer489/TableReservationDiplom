<script>
export default {
  name: 'ReservationItem',
  props: {
    reservation: {
      type: Object,
      required: true
    }
  },
  computed: {
    canCancelBeDisabled() {
      const allowedStatusesToCancel = ['В ожидании']; // Только "В ожидании" можно отменить
      return !allowedStatusesToCancel.includes(this.reservation.ReservationStatus);
    }
  },
  methods: {
    cancelReservation() {
      if (!this.canCancelBeDisabled) {
        this.$emit('cancel', this.reservation.ReservationId);
      }
    }
  }
};
</script>

<template>
  <div class="reservation-item">
    <h4>Бронирование №{{ reservation.reservationNumber }}</h4>
    <p><strong>Столик:</strong> {{ reservation.ReservationTableId }}</p>
    <p><strong>Тип столика:</strong> {{ reservation.Reservation_TableType || 'Не указан' }}</p> <!-- Предполагается, что тип столика может быть в данных -->
    <p><strong>Кол-во человек:</strong> {{ reservation.ReservationPersons }}</p>
    <p><strong>Дата:</strong> {{ reservation.ReservationDate }}</p>
    <p><strong>Время:</strong> {{ reservation.ReservationStartTime }} - {{ reservation.ReservatoinEndTime }}</p>
    <p><strong>Статус:</strong> {{ reservation.ReservationStatus }}</p>

    <button
      @click="cancelReservation"
      :disabled="canCancelBeDisabled"
      :class="{ 'disabled-button': canCancelBeDisabled }"
    >
      Отменить бронирование
    </button>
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
.disabled-button {
  opacity: 0.6;
}
</style>