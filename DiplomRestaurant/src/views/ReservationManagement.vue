<script setup>
import { ref, onMounted } from 'vue';
import axios from 'axios';

const reservations = ref([]); 
const isLoading = ref(false);
const ApiBase = 'https://localhost:7212/api/Reservation';

const formatDateTime = (dateTimeString) => {
  const options = { year: 'numeric', month: '2-digit', day: '2-digit' };
  return new Date(dateTimeString).toLocaleString('ru-RU', options);
};

const getCustomerName = (customerId) => {
  return "Клиент #" + customerId;
};

const fetchReservations = async () => {
  isLoading.value = true;
  try {
    const response = await axios.get(`${ApiBase}/Получить%20брони`);
    const allReservations = response.data;
    
    const today = new Date();
    today.setHours(0, 0, 0, 0);
    const nextWeek = new Date(today);
    nextWeek.setDate(today.getDate() + 7);

    const groups = {};

    allReservations.forEach(res => {
      const resDate = new Date(res.ReservationDate);
      if (resDate < today || resDate >= nextWeek) return;

      const fingerprint = `${res.ReservationDate}_${res.ReservationStartTime}_${res.ReservationUserPhone}`;
      
      if (!groups[fingerprint]) {
        groups[fingerprint] = {
          id: res.ReservationId,
          date: res.ReservationDate,
          time: res.ReservationStartTime,
          phone: res.ReservationUserPhone,
          userDisplay: getCustomerName(res.ReservationUserId),
          status: res.ReservationStatus,
          rows: [] 
        };
      }
      groups[fingerprint].rows.push(res);
    });

    reservations.value = Object.values(groups);
  } catch (error) {
    console.error('Ошибка получения бронирований:', error);
  } finally {
    isLoading.value = false;
  }
};

const confirmGroupReservation = async (group) => {
  isLoading.value = true;
  try {
    const promises = group.rows.map(row => {
      return axios.put(`${ApiBase}/Обновление%20статуса?id=${row.ReservationId}&status=${encodeURIComponent("Подтверждён")}`);
    });
    await Promise.all(promises);
    await fetchReservations();
  } catch (error) {
    console.error('Ошибка подтверждения группы:', error);
  } finally {
    isLoading.value = false;
  }
};

onMounted(() => {
  fetchReservations();
});
</script>

<template>
  <div class="reservations-section">
    <h2 class="title">Менеджер бронирований</h2>

    <div v-if="isLoading" class="loading">Обработка...</div>

    <div v-else class="reservations-container">
      <div v-if="reservations.length === 0" class="empty-msg">
        Нет бронирований на следующую неделю.
      </div>

      <div v-for="group in reservations" :key="group.id" class="reservation-card">
        <div class="card-header">
          <span class="card-date">{{ formatDateTime(group.date) }}</span>
          <span class="card-time">{{ group.time }}</span>
          <span class="card-phone">📞 {{ group.phone }}</span>
          <span :class="['status-badge', group.status]">
            {{ group.status }}
          </span>
        </div>
        
        <div class="card-body">
          <p><strong>Заказ:</strong> {{ group.userDisplay }}</p>
          <p class="table-info">
            Столы: <span class="table-number">{{ group.rows.map(r => '№' + r.ReservationTableId).join(', ') }}</span>
          </p>
          <p class="small-text">Кол-во персон: {{ group.rows[0].ReservationPersons }}</p>
        </div>

        <div class="card-footer">
          <button @click="confirmGroupReservation(group)" :disabled="group.status === 'Подтверждён'">
            {{ group.status === 'Подтверждён' ? 'Подтверждено' : 'Подтвердить заказ' }}
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.reservations-section {
  padding: 20px;
  background-color: #f8f9fa;
  min-height: 100vh;
}

.title {
  text-align: center;
  color: #333;
}

.reservations-container {
  display: flex;
  flex-direction: column;
  gap: 15px;
  max-width: 600px;
  margin: 0 auto;
}

.reservation-card {
  background: white;
  border-radius: 10px;
  border: 1px solid #ddd;
  box-shadow: 0 4px 6px rgba(0,0,0,0.1);
  overflow: hidden;
}

.card-header {
  padding: 10px 15px;
  background-color: #f1f1f1;
  border-bottom: 1px solid #ddd;
  display: flex;
  justify-content: space-between;
  font-size: 0.85rem;
}

.card-body {
  padding: 15px;
}

.table-info {
  font-weight: bold;
  color: #d9534f;
}

.small-text {
  font-size: 0.8rem;
  color: #888;
}

.status-badge {
  padding: 2px 8px;
  border-radius: 12px;
  font-size: 0.8rem;
}

.status-badge.Подтверждён { background: #d4edda; color: #155724; }
.status-badge.Не\0020\0020оплачен { background: #fff3cd; color: #856404; }

.card-footer {
  padding: 10px 15px;
  background-color: #f8f9fa;
  text-align: right;
}

button {
  padding: 8px 16px;
  border-radius: 5px;
  border: none;
  background-color: #28a745;
  color: white;
  cursor: pointer;
  font-weight: bold;
}

button:disabled {
  background-color: #ccc;
  cursor: not-allowed;
}

.loading, .empty-msg {
  text-align: center;
  margin-top: 50px;
  color: #666;
}
</style>