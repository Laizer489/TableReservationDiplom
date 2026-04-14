<script setup>
import {ref} from 'vue'
import axios from 'axios'
</script>

<script>
    const dishes = ref([]);

    export default {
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
                    dishes.value = this.dishList;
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
        <p>Des was here</p>
        <button>asd</button>
    </body>
</template>

<style>
    .Catalog p {
        color: red;
        background-color: aqua;
    }
</style>