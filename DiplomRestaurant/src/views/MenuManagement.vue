<script setup>
import { ref, onMounted } from 'vue';
import axios from 'axios';

const API_BASE_URL = 'https://localhost:7212/api';

// State for Form
const newDishName = ref('');
const newDishPrice = ref(0);
const selectedDishtypeId = ref('');
const newImageName = ref('');
const newDishContent = ref('');
const newDishDescription = ref('');

// State for Lists
const dishTypes = ref([]);
const dishes = ref([]);

onMounted(() => {
  fetchDishTypes();
  fetchDishes();
});

// Fetch data from API
const fetchDishes = async () => {
  try {
    const response = await axios.get(`${API_BASE_URL}/FoodReservation/Все блюда`);
    dishes.value = response.data;
  } catch (error) {
    console.error('Error fetching dishes:', error);
  }
};

const fetchDishTypes = async () => {
  try {
    const response = await axios.get(`${API_BASE_URL}/FoodReservation/Получить типы блюд`);
    dishTypes.value = response.data;
  } catch (error) {
    console.error('Error fetching dishtypes:', error);
  }
};

const addDish = async () => {
  if (newDishName.value && newDishPrice.value && selectedDishtypeId.value) {
    try {
      await axios.post(`${API_BASE_URL}/FoodReservation/Добавить блюдо`, { 
          name: newDishName.value,
          price: newDishPrice.value,
          typeId: selectedDishtypeId.value,
          photo: newImageName.value,
          content: newDishContent.value,
          description: newDishDescription.value,
              });
      console.log("New Dish Added!");
      clearDishForm();
      fetchDishes(); // Refresh list
    } catch (error) {
      console.error('Error adding Dish:', error);
    }
  }
};

// Toggle Status (Remove/Return to Menu)
const toggleDishStatus = async (dish) => {
  const newStatus = dish.dishStatus === 'В меню' ? 'Не в меню' : 'В меню';
  try {
    await axios.put(`${API_BASE_URL}/FoodReservation/Изменить Статус?id=${dish.DishId}`)
    fetchDishes();
    console.log(`succesfully changed status for ${dish.DishName}`);
  } catch (error) {
    console.error('Error updating status:', error);
    alert('Не удалось изменить статус');
  }
};

const clearDishForm = () => {
  newDishName.value = '';
  newDishPrice.value = 0;
  selectedDishtypeId.value = '';
  newImageName.value = '';
  newDishContent.value = '';
  newDishDescription.value = '';
};

const handleImageError = (event) => {
    event.target.src = '../../Resources/imgs/placeholder.jpg';
};
</script>

<template>
  <div class="menu-manager-container">
    <!-- Form Section - Updated to match User style -->
    <div class="user-section">
      <h3>Добавить блюдо</h3>
      <div class="add-dish-form">
        <label>Название:</label>
        <input type="text" v-model="newDishName" placeholder="Название блюда">

        <label>Цена:</label>
        <input type="number" v-model.number="newDishPrice">

        <label>Тип блюда:</label>
        <select v-model="selectedDishtypeId">
          <option disabled value="">Выберите тип блюда</option>
          <option v-for="type in dishTypes" :key="type.TypeId" :value="type.TypeId">{{ type.TypeName }}</option>
        </select>

        <label>Фото (имя файла):</label>
        <input type="text" v-model="newImageName" placeholder="image.jpg/png">

        <label>Состав:</label>
        <input v-model="newDishContent" placeholder="Состав блюда..."></input>

        <label>Описание:</label>
        <input v-model="newDishDescription" placeholder="Описание для клиента..."></input>

        <button class="btn-add" @click="addDish">Добавить блюдо</button>
      </div>
    </div>

    <!-- Cards List Section -->
    <div class="dishes-grid">
      <div v-for="dish in dishes" :key="dish.DishId" class="dish-card" :class="{ 'out-of-menu': dish.DishStatus !== 'В меню' }">
        <div class="card-image">
           <img :src="`../../Resources/imgs/${dish.DishPhoto}`" @error="handleImageError" alt="dish photo">
        </div>
        <div class="card-content">
          <h3>{{ dish.DishName }}</h3>
          <p class="price">{{ dish.DishPrice }} руб.</p>
          <p class="description">{{ dish.DishDescription }}</p>
          <p class="composition"><em>{{ dish.DishContent }}</em></p>
          
          <button 
            @click="toggleDishStatus(dish)" 
            :class="dish.DishStatus === 'В меню' ? 'btn-remove' : 'btn-return'"
          >
            {{ dish.DishStatus === 'В меню' ? 'Убрать из меню' : 'Вернуть в меню' }}
          </button>
        </div>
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

/* Main Container */
.menu-manager-container {
  padding: 20px;
  font-family: sans-serif;
}

/* Replicating the User Section style for the Form */
.user-section {
  margin-bottom: 30px;
  padding: 20px;
  border: 1px solid #ddd;
  border-radius: 8px;
  background-color: #fff;
}

.user-section h3 {
  margin-top: 0;
  margin-bottom: 20px;
  color: #555;
  border-bottom: 1px solid #eee;
  padding-bottom: 10px;
}

/* The Grid Layout for the form inputs */
.add-dish-form {
  display: grid;
  grid-template-columns: auto 1fr;
  gap: 15px;
  align-items: center;
  margin-bottom: 30px;
}

.add-dish-form label {
  font-weight: bold;
  color: #666;
  text-align: right;
  padding-right: 10px;
}

/* Matching the input styles from the user page */
.add-dish-form input, 
.add-dish-form select {
  padding: 10px;
  border: 1px solid #ccc;
  border-radius: 4px;
  width: 95%;
}

/* Button spanning full width of the grid */
.btn-add {
  grid-column: 1 / -1;
  margin-top: 10px;
  padding: 12px 25px;
  background-color: #28a745;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 16px;
  transition: background-color 0.3s ease;
}

.btn-add:hover {
  background-color: #218838;
}

/* Grid for Cards */
.dishes-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(200px, 1fr));
  gap: 20px;
}

/* Card Styling */
.dish-card {
  border: 1px solid #ddd;
  border-radius: 8px;
  overflow: hidden;
  background: white;
    transition: transform 0.2s;
}

.dish-card:hover {
  transform: translateY(-5px);
  box-shadow: 0 5px 15px rgba(0,0,0,0.1);
}

.dish-card.out-of-menu {
  opacity: 0.6;
  filter: grayscale(0.5);
}

.card-image img {
  width: 100%;
  height: 150px;
  object-fit: cover;
}

.card-content {
  padding: 15px;
  text-align: center;
}

.card-content h3 { margin: 0; font-size: 1.2rem; }
.card-content .price { font-weight: bold; color: #d9534f; }
.card-content .description { font-size: 0.85rem; color: #666; margin: 5px 0; }
.card-content .composition { font-size: 0.75rem; color: #999; }

/* Button Styles */
.btn-remove {
  width: 100%;
  padding: 8px;
  margin-top: 10px;
  background-color: #dc3545;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
}

.btn-return {
  width: 100%;
  padding: 8px;
  margin-top: 10px;
  background-color: #17a2b8;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
}

.btn-remove:hover { background-color: #c82333; }
.btn-return:hover { background-color: #138496; }
</style>