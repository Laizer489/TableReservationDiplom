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
    fetchReservations() {
      axios.get('https://localhost:7212/api/TableReservationMain/Получить брони')
      .then(response => {
        reservations.value = response.data;
      })
      .catch(error => console.error('Error fetching reservations:', error));
    },
    
   
    deleteReservation(reservationId) {
      axios.delete(`https://localhost:7212/api/TableReservationMain/Удалить бронь?id=${reservationId}`)
      .then(() => {
        this.fetchReservations();
      })
      .catch(error => console.error('Error deleting reservation:', error));
    },
    
    getCustomerName(customerId){

      return "Customer #" + customerId;
    }
  }
};
</script>

<template>
  <div class="reservations-section">
    <h2>Менеджер брони</h2>

    <div class="reservations-list">
      <h3>Все резервации</h3>
      <ul>
        <li v-for="reservation in reservations" :key="reservation.id">
          <span>
            {{ reservation.ReservationId }}: {{ getCustomerName(reservation.ReservationUserId) }}, Стол {{ reservation.ReservationTableId }} , Время: {{ reservation.ReservationStartTime }}
          </span>
          <button @click="deleteReservation(reservation.ReservationId)">Удалить</button>
        </li>
      </ul>
    </div>
  </div>
</template>


<style scoped>
h2 {
  text-align: center;
  margin-bottom: 25px;
  color: #444;
}

.reservations-section {
  margin-bottom: 30px;
  padding: 20px;
  border: 1px solid #ddd;
  border-radius: 8px;
  background-color: #fff;
}

.reservations-section h3 {
  margin-top: 0;
  margin-bottom: 20px;
  color: #555;
  border-bottom: 1px solid #eee;
  padding-bottom: 10px;
}

.reservations-list ul {
  list-style: none;
  padding: 0;
}

.reservations-list li {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 12px;
  margin-bottom: 8px;
  border: 1px solid #eee;
  border-radius: 4px;
  background-color: #fdfdfd;
  transition: box-shadow 0.2s ease;
}

.reservations-list li:hover {
  box-shadow: 0 2px 5px rgba(0,0,0,0.05);
}

.reservations-list li span {
  flex-grow: 1;
  margin-right: 15px;
  color: #333;
}

.reservations-list button {
  padding: 8px 15px;
  background-color: #dc3545;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  transition: background-color 0.3s ease;
  flex-shrink: 0;
}

.reservations-list button:hover {
  background-color: #c82333;
}
</style>