<script setup>
import { ref, onMounted } from 'vue';
import axios from 'axios';

</script>

<script>
  const reservations = ref([]);
    export default {
      name: 'ReservationManagement',
      data() 
      {

    onMounted(() => {
      this.fetchReservations();
    });
  },
  methods: {
    // Fetch all existing reservations from the API
    fetchReservations() {
      axios.get('https://localhost:7212/api/TableReservationMain/Получить брони') // Replace with your actual endpoint
      .then(response => {
        reservations.value = response.data;
      })
      .catch(error => console.error('Error fetching reservations:', error));
    },
    
    // Delete a reservation via API
    deleteReservation(reservationId) {
      axios.delete(`https://localhost:7212/api/TableReservationMain/Удалить бронь?id=${reservationId}`) // Replace with your actual endpoint
      .then(() => {
        this.fetchReservations();
      })
      .catch(error => console.error('Error deleting reservation:', error));
    },
    
    // Helper function to get customer name by ID (you may need to adjust based on data structure)
    getCustomerName(customerId){
      // Assuming you have an endpoint for getting customer details
      // You might need to fetch more info about the customer if just id is available
      return "Customer #" + customerId; // placeholder - replace with actual name retrieval logic
    }
  }
};
</script>

<template>
  <div>
    <h2>Reservation Management</h2>

    <!-- Existing Reservations List -->
    <h3>Existing Reservations</h3>
    <ul>
      <li v-for="reservation in reservations" :key="reservation.id">
        {{ reservation.ReservationId }}: Customer {{ getCustomerName(reservation.ReservationUserId) }}, Table {{ reservation.ReservationTableId }} , Time: {{ reservation.ReservationStartTime }}
        <button @click="deleteReservation(reservation.ReservationId)">Delete</button>
      </li>
    </ul>
  </div>
</template>

<style scoped>
ul {
  list-style: none;
  padding: 0;
}
li {
  margin-bottom: 5px;
}
button{
  margin-left: 10px;
}
</style>