<script setup>
import { ref, onMounted } from 'vue';
import axios from 'axios';

</script>

<script>
    const tables = ref([]);
    const newTableCapacity = ref();
    const selectedTableType = ref();
    const tableTypes = ref([]);
    const tablePlace = ref("");
    export default {
        name: 'TableManagement',
        data() {
            
        onMounted(() => {
            this.fetchTables();
            this.fetchTableTypes();
        });
    },
    methods:{
        fetchTables() {
        axios.get('https://localhost:7212/api/TableReservationMain/Получить столы')
            .then(response => {
            tables.value = response.data;
            })
            .catch(error => console.error('Error fetching tables:', error));
        },
        fetchTableTypes() {
        axios.get('https://localhost:7212/api/TableReservationMain/Получить типы')
            .then(response => {
            tableTypes.value = response.data;
            })
            .catch(error => console.error('Error fetching table types:', error));
        },
        addTable() {
            if (newTableCapacity.value && selectedTableType.value && tablePlace.value) {
                axios.post('https://localhost:7212/api/TableReservationMain/Новый стол', { 
                    tableCapacity: newTableCapacity.value, 
                    tableTypeId: selectedTableType.value,
                    tablePlace: tablePlace.value,
                })
                .then(() => {
                this.fetchTables();  // Refresh table list after adding successfully
                newTableCapacity.value = '';
                })
                .catch(error => console.error('Error adding table:', error));
            }
        },
        deleteTable(tableId) {
        axios.delete(`https://localhost:7212/api/TableReservationMain/Удалить стол?id=${tableId}`) // Replace with your actual endpoint
            .then(() => {
            this.fetchTables(); // Refresh table list after deleting
            })
            .catch(error => console.error('Error deleting table:', error));
        },
        getTableName(Id){
            const type = tableTypes.value.find((t) => t.TypeId == Id);
            return type ? type.TypeName : "Unknown";
        }
    },
};
</script>

<template>
  <div>
    <h2>Менеджер столов</h2>

    <!-- Add New Table -->
    <div class="section add-table-section">
      <h3>Добавить новый стол</h3>
      <div class="add-table-form">
        <label for="tableCapacity">Вместимость:</label>
        <input type="number" id="tableCapacity" v-model="newTableCapacity">

        <label for="tableType">Тип:</label>
        <select id="tableType" v-model="selectedTableType">
          <option disabled value="">Выберите тип</option> <!-- Добавлена опция по умолчанию -->
          <option :value="type.TypeId"  v-for="type in tableTypes" :key="type.TypeId">{{ type.TypeName }}</option>
        </select>
        <label for="tablePlace">Место:</label>
        <input type="text" id="tablePlace" v-model="tablePlace">

        <button @click="addTable">Добавить стол</button>
      </div>
    </div>

    <!-- Existing Tables List -->
    <div class="section existing-tables-section">
      <h3>Существующие столы</h3>
      <div class="existing-tables-list">
        <ul>
          <li v-for="table in tables" :key="table.id">
            <span>
              Стол: {{ table.tableId }} | Вместимость: {{ table.tableCapacity }} | Тип: {{ getTableName(table.tableTypeId) }}
            </span>
            <button @click="deleteTable(table.tableId)">Удалить</button>
          </li>
        </ul>
      </div>
    </div>
  </div>;
</template>

<style scoped>
h2 {
  text-align: center;
  margin-bottom: 25px;
  color: #444;
}

/* Разделы формы и списка */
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

/* Форма добавления таблицы */
.add-table-form {
  display: grid;
  grid-template-columns: auto 1fr; /* Авто, 1fr, Авто для выравнивания */
  gap: 15px; /* Расстояние между элементами */
  align-items: center; /*Вертикальное выравнивание */
}

.add-table-form label {
  font-weight: bold;
  color: #666;
}

.add-table-form input[type="number"],
.add-table-form select {
  padding: 10px;
  border: 1px solid #ccc;
  border-radius: 4px;
  width: 90%;
}

.add-table-form select {
  width: 93%;
}

.add-table-form input[type="text"]{
  padding: 10px;
  border: 1px solid #ccc;
  border-radius: 4px;
  width: 90%; /* Занимает всю доступную ширину */
}

.add-table-form button {
  padding: 10px 20px;
  background-color: #28a745; /* Зеленый для добавления */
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
</style>