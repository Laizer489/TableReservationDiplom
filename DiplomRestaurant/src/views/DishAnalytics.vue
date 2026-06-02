<script setup>
import { ref, onMounted, computed, watch } from 'vue';
import axios from 'axios';

// Replace with your actual API Base URL
const API_BASE_URL = 'https://localhost:7212/api'; 

const startDate = ref('');
const endDate = ref('');
const analyticsData = ref([]);
const loading = ref(false);
const error = ref(null);

const fetchAnalytics = async () => {
  if (!startDate.value || !endDate.value) {
    alert("Please select both start and end dates.");
    return;
  }

  loading.value = true;
  error.value = null;
  
  try {
    const response = await axios.get(`${API_BASE_URL}/analytics/get-dishAnalytics`, {
      params: { 
        start: startDate.value, 
        end: endDate.value 
      }
    });
    // response.data should be the array of objects you provided
    analyticsData.value = response.data;
  } catch (err) {
    console.error("Error fetching analytics:", err);
    error.value = "Failed to load analytics data. Please try again later.";
  } finally {
    loading.value = false;
  }
};

const setInitialDates = () => {
  const now = new Date();
  const firstDay = new Date(now.getFullYear(), now.getMonth(), 1);
  const lastDay = new Date(now.getFullYear(), now.getMonth() + 1, 0);

  startDate.value = firstDay.toISOString().split('T')[0];
  endDate.value = lastDay.toISOString().split('T')[0];
};

watch(startDate, (newStart) => {
  if (newStart && endDate.value < newStart) {
    endDate.value = newContentLoaded; // Reset end date if it becomes invalid
  }
});

const totalRevenueAll = computed(() => {
  return analyticsData.value.reduce((sum, item) => sum + item.totalRevenue, 0);
});

const totalOrdersAll = computed(() => {
  return analyticsData.value.reduce((sum, item) => sum + item.orderCount, 0);
});

onMounted(() => {
  setInitialDates();
});
</script>

<template>
  <div class="analytics-container">
    <h2>📊 Аналитика блюд</h2>
    
    <div class="filter-bar">
      <label for="start">Период с:</label>
      <input type="date" id="start" v-model="startDate" :max="endDate"/>
      
      <label for="end">по:</label>
      <input type="date" id="end" v-model="endDate" :min="startDate"/>
      
      <button @click="fetchAnalytics" :disabled="loading" class="btn-fetch">
        {{ loading ? 'Загрузка...' : 'Применить' }}
      </button>
    </div>

    <div v-if="error" class="error-message">{{ error }}</div>

    <div v-if="analyticsData.length > 0" class="results-section">
      <div class="summary-cards">
        <div class="card">
          <p>Всего заказов блюд</p>
          <span class="value">{{ totalOrdersAll }}</span>
        </div>
        <div class="card">
          <p>Общая выручка</p>
          <span class="value">{{ totalRevenueAll }} ₽</span>
        </div>
      </div>

      <table class="analytics-table">
        <thead>
          <tr>
            <th>Название блюда</th>
            <th>Кол-во заказов</th>
            <th>Выручка</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="item in analyticsData" :key="item.dishName">
            <td>{{ item.dishName }}</td>
            <td>{{ item.orderCount }}</td>
            <td class="revenue-cell">{{ item.totalRevenue }} ₽</td>
          </tr>
        </tbody>
      </table>
    </div>

    <div v-else-if="!loading" class="empty-state">
      <p>Выберите диапазон дат, чтобы увидеть статистику заказов.</p>
    </div>
  </div>
</template>

<style scoped>
.analytics-container {
  padding: 20px;
}

.filter-bar {
  margin-bottom: 20px;
  padding: 15px;
  background: #f8f9fa;
  border-radius: 8px;
  display: flex;
  align-items: center;
  gap: 10px;
}

.filter-bar input {
  padding: 5px;
  border: 1px solid #ddd;
  border-radius: 4px;
}

.btn-fetch {
  padding: 8px 16px;
  background-color: #007bff;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
}

.btn-fetch:disabled {
  background-color: #ccc;
}

.summary-cards {
  display: flex;
  gap: 20px;
  margin-bottom: 20px;
}

.card {
  background: #fff;
  padding: 15px;
  border-radius: 8px;
  /* solid #eee; */
  box-shadow: 0 2px 4px rgba(0,0,0,0.05);
  flex: 1;
}

.card .value {
  font-size: 1.5rem;
  font-weight: bold;
  color: #28a745;
}

.analytics-table {
  width: 100%;
  border-collapse: collapse;
  background: white;
}

.analytics-table th, .analytics-table td {
  padding: 12px;
  text-align: left;
  border-bottom: 1px solid #eee;
}

.analytics-table th {
  background-color: #f8f9fa;
  color: #333;
}

.revenue-cell {
  font-weight: bold;
  color: #28a745;
}

.error-message {
  color: #dc3545;
  background: #f8d7da;
  padding: 10px;
  border-radius: 4px;
  margin-bottom: 15px;
}

.empty-state {
  text-align: center;
  color: #6c757d;
  margin-top: 50px;
}
</style>