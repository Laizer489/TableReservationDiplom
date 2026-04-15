<script setup>
import { ref, onMounted } from 'vue';
import axios from 'axios';
</script>

<script>
    export default {
  name: 'MenuManagement',
  setup() {
    const newDishName = ref('');
    const newDishPrice = ref(0);
    const selectedDishtypeId = ref();
    const newImageName = ref('');
    const dishTypes = ref([]);


    onMounted(() => {
      fetchDishTypes();
    });

    function fetchDishTypes() {
      axios.get('/api/dishtypes')
        .then(response => {
          dishTypes.value = response.data;
        })
        .catch(error => console.error('Error fetching dishtypes:', error));
    }

    function addDish() {
      if (newDishName.value && newDishPrice.value && selectedDishtypeId.value && newImageName.value) {
        axios.post('/api/dishes', { 
            name: newDishName.value,
            price: newDishPrice.value,
            dishtypeId: selectedDishtypeId.value,
            imageName: newImageName.value
        })
        .then(() => {
           console.log("New Dish Added!");
           clearDishForm();
        })
        .catch(error => console.error('Error adding Dish:', error));
      }
    }

    function clearDishForm(){
       newDishName.value = '';
       newDishPrice.value = 0;
       selectedDishtypeId.value = undefined;
       newImageName.value = "";
    }



    return {
      newDishName,
      newDishPrice,
      selectedDishtypeId,
      newImageName,
      dishTypes,
      addDish,
      clearDishForm
    };
  },
};
</script>

<template>
  <div class="menu-section">
    <h2>Менеджер меню</h2>

    <h3>Добавить блюдо</h3>
    <div class="add-dish-form">
      <label for="name">Название:</label>
      <input type="text" id="name" v-model="newDishName">

      <label for="price">Цена:</label>
      <input type="number" id="price" v-model="newDishPrice">

      <label for="dishtype">Тип блюда:</label>
      <select id="dishtype" v-model="selectedDishtypeId">
        <option disabled value="">Выберите тип блюда</option>
        <option :value="type.id" v-for="type in dishTypes" :key="type.id">{{ type.name }}</option>
      </select>

      <label for="imageName">Название фотографии:</label>
      <input type="text" id="imageName" v-model="newImageName">

      <button @click="addDish">Добавить блюдо</button>
    </div>
  </div>
</template>

<style scoped>
h2 {
  text-align: center;
  margin-bottom: 25px;
  color: #444;
}

.menu-section {
  margin-bottom: 30px;
  padding: 20px;
  border: 1px solid #ddd;
  border-radius: 8px;
  background-color: #fff;
}

.menu-section h3 {
  margin-top: 0;
  margin-bottom: 20px;
  color: #555;
  border-bottom: 1px solid #eee;
  padding-bottom: 10px;
}

.add-dish-form {
  display: grid;
  grid-template-columns: auto 1fr;
  gap: 15px;
  align-items: center;
}

.add-dish-form label {
  font-weight: bold;
  color: #666;
  text-align: right; 
  padding-right: 10px; 
}

.add-dish-form input[type="text"],
.add-dish-form input[type="number"],
.add-dish-form input[type="email"], 
.add-dish-form input[type="tel"],  
.add-dish-form input[type="password"],
.add-dish-form select {
  padding: 10px;
  border: 1px solid #ccc;
  border-radius: 4px;
  width: 100%;
}

.add-dish-form input[type="number"] {
  width: auto;
  min-width: 80px;
}

.add-dish-form button {
  grid-column: 1 / -1;
  margin-top: 20px;
  padding: 12px 25px;
  background-color: #007bff;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 16px;
  transition: background-color 0.3s ease;
}

.add-dish-form button:hover {
  background-color: #0056b3;
}
</style>