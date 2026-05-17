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

  return props.reservations.find(res => {
    const resDate = new Date(res.ReservationDate);
    return resDate > now && resDate <= oneWeekFromNow && res.ReservationStatus !== 'Отменён';
  });
});

const emit = defineEmits(['cancel-reservation', 'pay-group']);

const onCancelReservation = (group) => {
  const confirmation = confirm("Вы точно хотите отменить бронь?");
  if (confirmation) {
    emit('cancel-reservation', group);
  }
};

const onPayGroupReservation = (group) => {
  const payed = confirm("Подтверждаете оплату данного бронирования?");
  if (payed) {
    emit('pay-group', group)
  }
}
</script>

<template>
  <div class="reservation-history">
    <UpcomingReminder 
      v-if="upcomingReservation" 
      :reservation="upcomingReservation" 
    />

    <div v-if="reservations.length === 0">У вас пока нет бронирований.</div>
    
    <div v-else class="history-list">
       <ReservationItem
        v-for="group in reservations"
        :key="group.ReservationId" 
        :reservation="group" 
        @cancel="onCancelReservation"
        @pay="onPayGroupReservation" 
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