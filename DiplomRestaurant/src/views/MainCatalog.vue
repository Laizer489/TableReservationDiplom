vue
<script setup>
import {ref} from 'vue'
import axios from 'axios'
import Item_Card from '../../Components/Item_Card.vue';
</script>

<script>
export default {
        components: {Item_Card},
        data() {
            return{
                dishList: [],
            }
        },
        mounted() {
            this.fetchDishes();
        },
        methods: {
            fetchDishes(){
                axios.get('https://localhost:7212/api/FoodReservation/Все блюда')
                    .then(response => {
                    this.dishList = response.data;
                    })
                    .catch(error => {
                    console.error("Ошибка при получении данных о блюдах:", error);
                });
            }
        }
    }
</script>

<template>
  <div class="catalog-page-wrapper"> 
    <h1 class="catalog-title">Наше Меню</h1> 
    <div class="catalog-container">
      <div v-for="dish in dishList" :key="dish.id" class="catalog-item"> 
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