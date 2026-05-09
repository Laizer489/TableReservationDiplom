vue
<script setup>
import { computed } from 'vue';
import ReservationItem from './ReservationItem.vue';
import UpcomingReminder from './mondal_windows/UpcomingReminder.vue'; // Import the new component

const props = defineProps({
  reservations: {
    type: Array,
    required: true
  }
});

const upcomingReservation = computed(() => {
  const now = new Date();
  const oneWeekFromNow = new Date();
  oneWeekFromNow.setDate(now.getDate() + 7);

  // Find a reservation where the date is between 'now' and '7 days from now'
  // AND the status is NOT 'отменена' (cancelled)
  return props.reservations.find(res => {
    const resDate = new Date(res.ReservationDate);
    return resDate > now && resDate <= oneWeekFromNow && res.ReservationStatus !== 'Отменён';
  });
});

const emit = defineEmits(['cancel-reservation', 'pay-reservation']);

const onCancelReservation = (reservationId) => {
  const confirmation = confirm("Вы точно хотите отменить бронь?");
  if (confirmation) {
    emit('cancel-reservation', reservationId);
  }
};

const onPayReservation = (reservationId) => {
  const payed = confirm("Подтверждаете оплату данного бронирования?");
  if (payed) {
    emit('pay-reservation', reservationId)
  }
}
</script>

<template>
  <div class="reservation-history">
    
    <UpcomingReminder 
      v-if="upcomingReservation" 
      :reservation="upcomingReservation" 
    />

    <h2 v-if="reservations.length === 0">История бронирований</h2>
    
    <div v-else class="history-list">
       <!-- We still show the history, but the UI is cleaner -->
       <ReservationItem
        v-for="reservation in reservations"
        :key="reservation.ReservationId"
        :reservation="reservation"
        @cancel="onCancelReservation"
        @pay="onPayReservation" 
        />
    </div>
  </div>
</template>

<style scoped>
.reservation-history {
  max-width: 600px;
  margin: 0 auto;
}
.history-list {
  display: grid;
  gap: 15px;
}
</style>