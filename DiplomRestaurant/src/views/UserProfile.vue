<script setup>
import axios from 'axios';
import UserInfo from '../../Components/UserInfo.vue';
import ReservationHistory from '../../Components/ReservationHistory.vue';
import { VueCookies } from "vue-cookies";
import { inject, onMounted } from 'vue';

onMounted(() => {   
    const $cookies = inject<VueCookies>('$cookies');
});
</script>

<script>
    export default {
  name: 'UserProfile',
  components: {
    UserInfo,
    ReservationHistory,
  },
  data() {
    return {
      userData: null,
      reservations: [],
      loadingReservations: false,
      errorReservations: null,
      userId: null
    };
  },
  async created() {
    this.userId = this.$cookies.get('user_id');
    if (this.userId) {
      await this.fetchUserData();
      await this.fetchReservationHistory();
    } else {
      console.error('Пользователь не найден в cookies');
      // Возможно, перенаправить на страницу входа
    }
  },
  methods: {
    async fetchUserData() {
      try {
        const response = await axios.get(`https://localhost:7212/api/User/Получить пользователя по ID?id=${this.userId}`);
        this.userData = response.data;
      } catch (error) {
        console.error('Ошибка получения данных пользователя:', error);
      }
    },
    async fetchReservationHistory() {
      this.loadingReservations = true;
      this.errorReservations = null;
      try {
        const response = await axios.get(`https://localhost:7212/api/Reservation/Получить бронь пользователя?userId=${this.userId}`);
        this.reservations = response.data.map((res, index) => ({
          ...res,
          reservationNumber: index + 1 // Добавляем порядковый номер
        }));
      } catch (error) {
        console.error('Ошибка получения списка брони:', error);
        this.errorReservations = error.message;
      } finally {
        this.loadingReservations = false;
      }
    },
    async handleCancelReservation(reservationId) {
      try {
        // Предполагаем, что у вас есть эндпоинт для отмены брони
        const response = await axios.delete(`https://localhost:7212/api/Reservation/Удалить бронь?id=${reservationId}`);
        await this.fetchReservationHistory();
        alert('Бронирование успешно отменено!');
      } catch (error) {
        console.error('Error cancelling reservation:', error);
        alert(`Ошибка отмены бронирования: ${error.response?.data?.message || error.message}`);
      }
    },
    logout() {
    this.$cookies.remove('user_id');
    this.$cookies.remove('user_email');
    this.$cookies.remove('user_name');
    this.$cookies.remove('user_patronomic');
    this.$cookies.remove('user_phone');
    this.$cookies.remove('user_role');
    this.$cookies.remove('user_surname');

    this.$router.push('/Catalog');
    }
  }
};
</script>

<template>
  <div class="user-profile">
    <h1>Профиль пользователя</h1>

    <UserInfo :userData="userData" />

    <button @click="logout" class="logout-button">Выйти из аккаунта</button>

    <h2>История бронирований</h2>
    <div v-if="loadingReservations">Загрузка истории бронирований...</div>
    <div v-else-if="errorReservations">Ошибка загрузки истории: {{ errorReservations }}</div>
    <div v-else-if="reservations.length === 0">У вас пока нет бронирований.</div>
    <ReservationHistory
      v-else
      :reservations="reservations"
      @cancel-reservation="handleCancelReservation"
    />
  </div>
</template>

<style scoped>
.user-profile {
  padding: 20px;
}
h1, h2 {
  margin-bottom: 15px;
}

.logout-button {
  display: inline-block;
  margin-top: 15px;
  padding: 8px 15px;
  background-color: #f44336;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 14px;
  transition: background-color 0.3s ease;
}

.logout-button:hover {
  background-color: #d32f2f;
}
</style>