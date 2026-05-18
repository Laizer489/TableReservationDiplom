<script setup>
import { ref, onMounted } from 'vue';
import axios from 'axios';

// --- State (Replaces 'data' and external variables) ---
const tables = ref([]);
const newTableCapacity = ref('');
const selectedTableType = ref('');
const tablePlace = ref("");
const tableTypes = ref([]);

// --- API Base URL ---
const API_BASE = 'https://localhost:7212/api/TableReservationMain';

// --- Methods ---
const fetchTables = async () => {
  try {
    const response = await axios.get(`${API_BASE}/Получить столы`);
    tables.value = response.data;
  } catch (error) {
    console.error('Error fetching tables:', error);
  }
};

// Fetch available table types (for the dropdown)
const fetchTableTypes = async () => {
  try {
    const response = await axios.get(`${API_BASE}/Получить типы`);
    tableTypes.value = response.data;
  } catch (error) {
    console.error('Error fetching table types:', error);
  }
};

// Add a new table
const addTable = async () => {
  if (newTableCapacity.value && selectedTableType.value && tablePlace.value) {
    try {
      await axios.post(`${API_BASE}/Новый стол`, {
        tableCapacity: newTableCapacity.value,
        tableTypeId: selectedTableType.value,
        tablePlace: tablePlace.value,
      });
      // Reset form and refresh list
      newTableCapacity.value = '';
      tablePlace.value = '';
      selectedTableType.value = '';
      fetchTables(); 
    } catch (error) {
      console.error('Error adding table:', error);
    }
  } else {
    alert("Пожалуйста заполните все поля");
  }
};

// Delete a table
const updateTableStatus = async (tableId) => {
  try {
    await axios.put(`${API_BASE}/Удалить стол?id=${tableId}`);
    fetchTables();
  } catch (error) {
    console.error('Error updating table status:', error);
    alert("Ошибка при обновлении статуса");
  }
};

// Helper to find Type Name for display
const getTableName = (id) => {
  const type = tableTypes.value.find((t) => t.TypeId == id);
  return type ? type.TypeName : "Unknown";
};

// --- Lifecycle Hook ---
onMounted(() => {
  fetchTables();
  fetchTableTypes();
});
</script>

<template>
  <div class="container">
    <h2 class="title">Менеджер столов</h2>

    <!-- Add New Table Section -->
    <div class="section add-table-section">
      <h3 class="section-title">Добавить новый стол</h3>
      <div class="add-table-form">
        <label>Вместимость:</label>
        <input type="number" v-model="newTableCapacity" placeholder="0">

        <label>Тип:</label>
        <select v-model="selectedTableType">
          <option disabled value="">Выберите тип</option>
          <option v-for="type in tableTypes" :key="type.TypeId" :value="type.TypeId">
            {{ type.TypeName }}
          </option>
        </select>

        <label>Место:</label>
        <input type="text" v-model="tablePlace" placeholder="Напр: У окна">

        <button @click="addTable" class="btn-add">Добавить стол</button>
      </div>
    </div>

    <!-- Existing Tables List -->
    <div class="section existing-tables-section">
      <h3 class="section-title">Существующие столы</h3>
      <div class="existing-tables-list">
        <ul v-if="tables.length > 0">
          <li v-for="table in tables" :key="table.tableId" :class="['table-item', table.tableStatus === 'В запасе' ? 'status-reserve' : 'status-hall']">
            <div class="table-info">
              <span class="table-id">Стол: {{ table.tableId }}</span> | 
              <span class="table-details">Вместимость: {{ table.tableCapacity }} | Место: {{ table.tablePlace }}</span>
              <span class="status-badge" :class="table.tableStatus === 'В запасе' ? 'badge-reserve' : 'badge-hall'">
                {{ table.tableStatus }}
              </span>
            </div>
            
            <div class="table-actions">
              <button 
                v-if="table.tableStatus === 'В зале'" 
                @click="updateTableStatus(table.tableId)"
                class="btn-reserve"
              >
                Убрать в запас
              </button>

              <button 
                v-else 
                @click="updateTableStatus(table.tableId)"
                class="btn-return"
              >
                Вернуть в зал
              </button>
            </div>
          </li>
        </ul>
        <p v-else class="empty-msg">Столов пока нет.</p>
      </div>
    </div>
  </div>
</template>

<style scoped>
h2 {
  text-align: center;
  margin-bottom: 25px;
  color: #444;
}

.section {
  margin-bottom: 30px;
  padding: 20px;
  border: 1px solid #ddd;
  border-radius: 8px;
  background-color: #fff;
}

.section h3 {
  margin-top: 0;
  margin-bottom: 20px;
  color: #555;
  border-bottom: 1px solid #eee;
  padding-bottom: 10px;
}

.add-table-form {
  display: grid;
  grid-template-columns: auto 1fr;
  gap: 15px;
  align-items: center;
}

.add-table-form label {
  font-weight: bold;
  color: #666;
  text-align: right;
}

.add-table-form input[type="number"],
.add-table-form select {
  padding: 10px;
  border: 1px solid #ccc;
  border-radius: 4px;
  width: 90%;
  margin-left: 10px;
}

.add-table-form select {
  width: 93.5%;
}

.add-table-form input[type="text"]{
  padding: 10px;
  border: 1px solid #ccc;
  border-radius: 4px;
  width: 90%;
  margin-left: 10px;
}

.add-table-form button {
  padding: 10px 20px;
  background-color: #28a745;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  transition: background-color 0.3s ease;
}

.add-table-form button:hover {
  background-color: #218838;
}

/* Список существующих таблиц */
.existing-tables-list ul {
  list-style: none;
  padding: 0;
}

.existing-tables-list li {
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

.existing-tables-list li:hover {
  box-shadow: 0 2px 5px rgba(0,0,0,0.05);
}

.existing-tables-list li span {
  flex-grow: 1; /* Позволяет тексту занимать доступное пространство */
  margin-right: 15px;
}

.existing-tables-list button {
  padding: 8px 15px;
  background-color: #dc3545; /* Красный для удаления */
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  transition: background-color 0.3s ease;
  flex-shrink: 0; /* Предотвращает сжатие кнопки */
}

.existing-tables-list button:hover {
  background-color: #c82333;
}

.container {
  max-width: 800px;
  margin: 0 auto;
  padding: 20px;
  font-family: sans-serif;
}

.title { text-align: center; color: #333; }
.section-title { margin-top: 0; color: #555; border-bottom: 1px solid #eee; padding-bottom: 10px; }

.add-table-form {
  display: grid;
  grid-template-columns: 100px 1fr;
  gap: 10px;
  align-items: center;
  background: #f9f9f9;
  padding: 15px;
  border-radius: 8px;
}

.btn-add {
  grid-column: span 2;
  padding: 10px;
  background-color: #28a745;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-weight: bold;
}

.table-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 12px;
  margin-bottom: 8px;
  border-radius: 4px;
  border: 1px solid #ddd;
  background-color: #fff;
}

/* Styling based on status */
.status-reserve { background-color: #fff3cd; } /* Light yellow for reserved */
.status-hall { background-color: #d4edda; }     /* Light green for in hall */

.table-info {
  flex-grow: 1;
  margin-right: 10px;
}

.status-badge {
  margin-left: 10px;
  padding: 2px 6px;
  border-radius: 4px;
  font-size: 0.8em;
  font-weight: bold;
}

.badge-reserve { background-color: #ffc107; color: #856404; }
.badge-hall { background: #28a745; color: white; }

.btn-reserve {
  background-color: #ffc107;
  color: #856404;
  border: 1px solid #ffeeba;
  padding: 5px 10px;
  border-radius: 4px;
  cursor: pointer;
  font-weight: bold;
}

.btn-return {
  background-color: #28a745;
  color: white;
  border: none;
  padding: 5px 10px;
  border-radius: 4ms;
  cursor: pointer;
  font-weight: bold;
}

.empty-msg { text-align: center; color: #888; }

button:hover { opacity: 0.8; }
</style>