<script setup>
import ReservationItem from './ReservationItem.vue';
</script>

<script>
    export default {
    name: 'ReservationHistory',
    components: {
        ReservationItem,
    },
    props: {
        reservations: {
        type: Array,
        required: true
        }
    },
    methods: {
    onCancelReservation(reservationId) {
      const confirmation = confirm("Вы точно хотите отменить бронь?");
      if (confirmation) {
        this.$emit('cancel-reservation', reservationId);
      }
    }
  }
};
</script>

<template>
  <div class="reservation-history">
    <ReservationItem
      v-for="reservation in reservations"
      :key="reservation.ReservationId"
      :reservation="reservation"
      @cancel="onCancelReservation"
    />
  </div>
</template>

<style scoped>
.reservation-history {
  display: grid;
  gap: 15px;
}
</style>