<script setup>
import { ref, onMounted } from 'vue';
import axios from 'axios';

</script>

<script>
const reservations = ref([]); // ref для реактивности
export default {
  name: 'ReservationManagement',
  data() {
    return {
      reservations: [],
    };
  },
  mounted() {
    this.fetchReservations();
  },
  methods: {
    fetchReservations() {
      axios.get('https://localhost:7212/api/Reservation/Получить брони')
        .then(response => {
          const allReservations = response.data;
          const today = new Date();
          today.setHours(0, 0, 0, 0); // Обнуляем время для сравнения с началом дня

          const nextWeek = new Date(today);
          nextWeek.setDate(today.getDate() + 7); // Следующая неделя

          // Фильтруем бронирования:
          // 1. Начинаются сегодня или позже.
          // 2. Не позднее, чем через 7 дней от сегодня.
          reservations.value = allReservations.filter(reservation => {
            const reservationDate = new Date(reservation.ReservationDate);
            return reservationDate >= today && reservationDate < nextWeek;
          });
        })
        .catch(error => console.error('Ошибка получения бронирований:', error));
    },
    confirmReservation(reservationId, stautsName = "Подтверждён") {
      axios.put(`https://localhost:7212/api/Reservation/Обновление статуса?id=${reservationId}&status=${stautsName}`) // Предполагается, что это PUT запрос для обновления статуса
        .then(() => {
          this.fetchReservations(); // Обновляем список после подтверждения
        })
        .catch(error => console.error('Ошибка подтверждения бронирования:', error));
    },
    
    getCustomerName(customerId) {
      return "Клиент #" + customerId;
    },
    formatDateTime(dateTimeString) {
        const options = { year: 'numeric', month: '2-digit', day: '2-digit'};
        return new Date(dateTimeString).toLocaleString('ru-RU', options);
    }
  }
};
</script>

<template>
  <div class="reservations-section">
    <h2>Менеджер бронирований</h2>

    <div class="reservations-list">
      <h3>Бронирования на следующую неделю</h3>
      <ul v-if="reservations.length > 0">
        <li v-for="reservation in reservations" :key="reservation.ReservationId">
          <span>
            ID: {{ reservation.ReservationId }},
            {{ getCustomerName(reservation.ReservationUserId) }},
            Стол №{{ reservation.ReservationTableId }},
            Время: {{ formatDateTime(reservation.ReservationDate) }}, {{ reservation.ReservationStartTime }}-{{ reservation.ReservatoinEndTime }}
            Статус: {{ reservation.ReservationStatus }}
          </span>
          <!-- Кнопка "Подтвердить" -->
          <button @click="confirmReservation(reservation.ReservationId)">Подтвердить</button>
        </li>
      </ul>
      <p v-else>Нет бронирований на следующую неделю.</p>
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

/* Стиль для кнопки "Подтвердить" */
.reservations-list button {
  padding: 8px 15px;
  background-color: #28a745; /* Зеленый цвет для подтверждения */
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  transition: background-color 0.3s ease;
  flex-shrink: 0;
}

.reservations-list button:hover {
  background-color: #218838; /* Более темный зеленый при наведении */
}
</style>