<script setup>
import { ref, onMounted } from 'vue';
import axios from 'axios';

</script>

<script>
    const tables = ref([]);
    const newTableCapacity = ref();
    const selectedTableType = ref();
    const tableTypes = ref([]);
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
            if (newTableCapacity.value && selectedTableType.value) {
                axios.post('https://localhost:7212/api/TableReservationMain/Новый стол', { 
                    table_capacity: newTableCapacity.value, 
                    tableTypeId: selectedTableType.value 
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
    <h2>Table Management</h2>

    <!-- Add New Table -->
    <h3>Add New Table</h3>
    <label for="tableCapacity">Capacity:</label>
    <input type="number" id="tableCapacity" v-model="newTableCapacity">

    <label for="tableType">Type:</label>
    <select id="tableType" v-model="selectedTableType">
      <option :value="type.TypeId"  v-for="type in tableTypes" :key="type.TypeId">{{ type.TypeName }}</option>
    </select>

    <button @click="addTable">Add Table</button>

    <!-- Existing Tables List -->
    <h3>Existing Tables</h3>
    <ul>
      <li v-for="table in tables" :key="table.id">
        Стол: {{ table.tableId }}: Вместимость {{ table.tableCapacity }}, Тип: {{ getTableName(table.tableTypeId) }}
        <button @click="deleteTable(table.tableId)">Delete</button>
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