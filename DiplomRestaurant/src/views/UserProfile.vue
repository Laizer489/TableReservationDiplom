<script setup>
import { ref, onMounted, inject } from 'vue';
import { useRouter } from 'vue-router';
import axios from 'axios';
import { VueCookies } from "vue-cookies";
import UserInfo from '../../Components/UserInfo.vue';
import ReservationHistory from '../../Components/ReservationHistory.vue';

const $cookies = inject('$cookies');
const router = useRouter();

const userData = ref(null);
const reservations = ref([]);
const loadingReservations = ref(false);
const errorReservations = ref(null);
const userId = ref($cookies.get('user_id'));

// Base API URL for easier maintenance
const API_BASE = 'https://localhost:7212/api';

const payReservation = async (reservationese) => {
  try {
    for (const res of reservationese){
      await axios.put(`${API_BASE}/Reservation/Обновление статуса?id=${res.ReservationId}&status=Оплачен`);
    }
    
    alert('Оплата прошла успешно!');

    await fetchReservationHistory(); 
  } catch (error) {
    console.error('Ошибка при оплате:', error);
  }
};

const fetchUserData = async () => {
  try {
    const response = await axios.get(`${API_BASE}/User/Получить пользователя по ID?id=${userId.value}`);
    userData.value = response.data;
  } catch (error) {
    console.error('Ошибка получения данных пользователя:', error);
  }
};

const fetchReservationHistory = async () => {
  loadingReservations.value = true;
  errorReservations.value = null;
  try {
    const response = await axios.get(`${API_BASE}/Reservation/Получить бронь пользователя?userId=${userId.value}`);
    const activeReservations = response.data.filter(res => res.ReservationStatus !== 'Отменён');
    
    const groups = {};

    activeReservations.forEach(res => {
      const groupKey = `${res.ReservationDate}_${res.ReservationStartTime}_${res.ReservatoinEndTime}_${userId.value}_${res.ReservationStatus}`;
      
      if (!groups[groupKey]) {
        groups[groupKey] = {
          ...res,
          isGroup: true,
          items: [res],
          totalPersons: res.ReservationPersons,
        };
      } else {
        groups[groupKey].items.push(res);
        groups[groupKey].totalPersons = res.ReservationPersons;
      }
    });
     
    const visibleGroups = Object.values(groups).filter(group => {
        return group.items.length > 0;
    });

    reservations.value = visibleGroups;

  } catch (error) {
    console.error('Ошибка:', error);
    errorReservations.value = error.message;
  } finally {
    loadingReservations.value = false;
  }
};

const handleCancelReservation = async (group) => {
  try {
    for (const res of group)
    {
      await axios.put(`${API_BASE}/Reservation/Обновление статуса?id=${res.ReservationId}&status=Отменён`);
    }
    alert('Бронирование успешно отменено!');
    await fetchReservationHistory();
  } catch (error) {
    console.error('Error cancelling reservation:', error);
    alert(`Ошибка отмены бронирования: ${error.response?.data?.message || error.message}`);
  }
};

const logout = () => {
  const keysToRemove = ['user_id', 'user_email', 'user_name', 'user_patontomic', 'user_phone', 'user_role', 'user_surname'];
  keysToRemove.forEach(key => $cookies.remove(key));
  
  router.push('/Catalog');
};

// Lifecycle hook: Load data when component mounts
onMounted(() => {
  if (userId.value) {
    fetchUserData();
    fetchReservationHistory();
  } else {
    console.error('Пользователь не найден в cookies');
    // router.push('/Login'); // Optional: redirect to login
  }
});
</script>

<template>
  <div class="user-profile">
    <h1>Профиль пользователя</h1>

    <UserInfo :userData="userData" />

    <button @click="logout" class="logout-button">Выйти из аккаунта</button>

    <hr />

    <h2>История бронирований</h2>
    
    <div v-if="loadingReservations">Загрузка истории бронирований...</div>
    <div v-else-if="errorReservations" class="error-msg">Ошибка загрузки истории: {{ errorReservations }}</div>
    <div v-else-if="reservations.length === 0">У вас пока нет бронирований.</div>
    
    <ReservationHistory
      v-else
      :reservations="reservations"
      @cancel-reservation="handleCancelReservation"
      @pay-group="payReservation"
    />
  </div>
</template>

<style scoped>
.user-profile {
  padding: 20px;
  max-width: 800px;
  margin: 0 auto;
}
h1, h2 {
  margin-bottom: 15px;
}
.error-msg {
  color: #f44336;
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