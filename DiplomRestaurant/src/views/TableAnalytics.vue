<script setup>
import { ref, onMounted, watch } from 'vue';
import axios from 'axios';
// You will need to install: npm install chart.js vue-chartjs
import { Bar } from 'vue-chartjs';
import { Chart as ChartJS, Title, Tooltip, Legend, BarElement, CategoryScale, LinearScale } from 'chart.js';

ChartJS.register(Title, Tooltip, Legend, BarElement, CategoryScale, LinearScale);

const startDate = ref('');
const endDate = ref('');
const tableStats = ref([]); // For the list of tables and their count
const chartData = ref(null);
const loading = ref(false);

const API_BASE_URL = 'https://localhost:7212/api';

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

const fetchTableStats = async () => {
  if (!startDate.value || !endDate.value) return;
  
  loading.value = true;
  try {
    const response = await axios.get(`${API_BASE_URL}/analytics/table-distribution-range`, {
      params: { start: startDate.value, end: endDate.value }
    });
    tableStats.value = response.data;
  } catch (error) {
    console.error("Error fetching table stats:", error);
  } finally {
    loading.value = false;
  }
};

const fetchYearlyTrend = async () => {
  try {
    const response = await axios.get(`${API_BASE_URL}/analytics/yearly-trend`);
    chartData.value = {
      labels: response.data.map(item => item.month),
      datasets: [
        {
          label: 'Total Reservations',
          backgroundColor: '#007bff',
          data: response.data.map(item => item.count)
        }
      ]
    };
  } catch (error) {
    console.error("Error fetching yearly trend:", error);
  }
};

onMounted(() => {
  setInitialDates();
  fetchYearlyTrend();
});
</script>

<template>
  <div class="analytics-container">
    <h2>Аналитика бронирований</h2>

    <!-- Date Filter Section -->
    <div class="filter-card">
      <label>Выберите период:</label>
       <input type="date" v-model="startDate" :max="endDate" />
      <input type="date" v-model="endDate" :min="startDate" />
      <button @click="fetchTableStats" :disabled="loading">Применить</button>
    </div>

    <div class="dashboard-grid">
      <!-- Table Specific Stats (List) -->
      <div class="stats-card">
        <h3>Детализация по столам</h3>
        <p class="info-text">Покажите количество бронирований за выбранный период.</p>
        <table class="stats-table">
          <thead>
            <tr>
              <th>ID Стола</th>
              <th>Кол-во бронирований</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="item in tableStats" :key="item.tableId">
              <td>Стол №{{ item.tableId }}</td>
              <td>{{ item.count }}</td>
            </tr>
            <tr v-if="tableStats.length === 0">
              <td colspan="2" class="empty-msg">Нет данных за этот период</td>
            </tr>
          </tbody>
        </table>
      </div>

      <!-- Yearly Chart Section -->
      <div class="chart-card">
        <h3>Динамика бронирований за год</h3>
        <div v-if="chartData" class="chart-container">
          <Bar :data="chartData" :options="{ responsive: true }" />
        </div>
        <div v-else class="chart-placeholder">
          Загрузка данных графика...
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.analytics-container {
  padding: 20px;
}

.filter-card {
  background: #f8f9fa;
  padding: 15px;
  border-radius: 8px;
  margin-bottom: 20px;
  border: 1px solid #ddd;
}

.filter-card input {
  margin: 0 10px;
  padding: 5px;
}

.dashboard-grid {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 20px;
}

.stats-card, .chart-card {
  background: white;
  padding: 20px;
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
}

.stats-table {
  width: 100%;
  border-collapse: collapse;
  margin-top: 10px;
}

.stats-table th, .stats-table td {
  border: 1px solid #eee;
  padding: 8px;
  text-align: center;
}

.stats-table th {
  background-color: #f8f9fa;
}

.empty-msg {
  text-align: center;
  color: #888;
  font-style: italic;
}

.chart-container {
  height: 300px;
}

.chart-placeholder {
  height: 300px;
  display: flex;
  align-items: center;
  justify-content: center;
  color: #aaa;
}

@media (max-width: 992px) {
  .dashboard-grid {
    grid-template-columns: 1fr;
  }
}
</style>