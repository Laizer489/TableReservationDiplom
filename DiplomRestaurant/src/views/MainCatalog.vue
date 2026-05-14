vue
<script setup>
import { ref, onMounted } from 'vue'
import axios from 'axios'
import Item_Card from '../../Components/Item_Card.vue';

const dishList = ref([]);

const fetchDishes = async () => {
    try {
        const response = await axios.get('https://localhost:7212/api/FoodReservation/Все блюда');
        dishList.value = response.data;
    } catch (error) {
        console.error("Ошибка при получении данных о блюдах:", error);
    }
};

onMounted(() => {
    fetchDishes();
});
</script>

<template>
  <div class="catalog-page-wrapper"> 
    <h1 class="catalog-title">Наше Меню</h1> 
    <div class="catalog-container">
      <!-- Using v-for with the ref-based dishList -->
      <div v-for="dish in dish ke" :key="dish.id" class="catalog-item"> 
        <Item_Card :dish="dish"/>
      </div>
    </div>
  </div>
</template>

<style scoped>
.catalog-container {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(280px, 1fr)); 
  gap: 20px; 
  padding: 20px; 
  max-width: 1200px; 
  margin: 0 auto; 
}

.catalog-title {
  text-align: center;
  font-size: 2.5em;
  margin-bottom: 30px;
  color: #343a40;
}
</style>