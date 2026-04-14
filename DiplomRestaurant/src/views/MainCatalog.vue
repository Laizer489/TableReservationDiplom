vue
<script setup>
import {ref} from 'vue'
import axios from 'axios'
import Item_Card from '../../Components/Item_Card.vue'; // Import the ItemCard component
</script>

<script>
export default {
        components: {Item_Card}, // Register the ItemCard Component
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
    <body class="Catalog">
        <div v-for="dish in dishList" :key="dish.id">
            <Item_Card :dish="dish"/>  <!-- Pass the single dish object -->
        </div>
    </body>
</template>