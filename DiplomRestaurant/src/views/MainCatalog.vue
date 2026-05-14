<script setup>
import { ref, onMounted, computed } from 'vue';
import axios from 'axios';
import Item_Card from '../../Components/Item_Card.vue';
import DishModal from '../../Components/mondal_windows/Dish_Modal.vue';
import ImageSlider from '../../Components/ImageSlider.vue';

const promoImages = [
    '../Resources/imgs/Burger.png',
    '../Resources/imgs/Risotto.png',
    '../Resources/imgs/festiveturkey.png'
];

const dishList = ref([]);
const dishTypes = ref([]);
const selectedType = ref(null); // Tracks which category is clicked

const selectedDishForModal = ref(null);
const isModalOpen = ref(false);

const fetchAllData = async () => {
    try {
        // 1. Fetch both types and dishes simultaneously
        const [typesRes, dishesRes] = await Promise.all([
            axios.get('https://localhost:7212/api/FoodReservation/Получить типы блюд'),
            axios.get('https://localhost:7212/api/FoodReservation/Все блюда')
        ]);

        dishTypes.value = typesRes.data; // Expecting array of { Type_Id, Type_Name }
        // dishList.value = dishesRes.data; // Expecting array of dishes

        dishList.value = dishesRes.data.filter(dish => dish.DishStatus === "В меню");
    } catch (error) {
        console.error("Ошибка при загрузке данных:", error);
    }
};

// This computed property filters dishes based on the selected category
const filteredDishes = computed(() => {
    if (!selectedType.value) {
        return dishList.value; // Show all if no category selected
    }
    // Filter dishes where the dish's dishTypeId matches the selected Type_Id
    return dishList.value.filter(dish => dish.DishTypeId === selectedType.value);
});

onMounted(() => {
    fetchAllData();
});

const openModal = (dish) => {
    selectedDishForModal.value = dish;
    isModalOpen.value = true;
};

const closeModal = () => {
    isModalOpen.value = false;
    selectedDishForModal.value = null;
};
</script>

<template>
  <div class="catalog-page-wrapper"> 

    <ImageSlider :images="promoImages"/>

    <h1 class="catalog-title">Наше Меню</h1> 

    <!-- Category Navigation -->
    <div class="category-nav">
        <button 
            @click="selectedType = null" 
            :class="{ active: selectedType === null }"
            class="category-btn"
        >

            Все
        </button>
        <button 
            v-for="type in dishTypes" 
            :key="type.TypeId"
            @click="selectedType = type.TypeId"
            :class="{ active: selectedType === type.TypeId }"
            class="category-btn"
        >
            {{ type.TypeName }}
        </button>
    </div>

    <div class="catalog-container">
      <div v-for="dish in filteredDishes" :key="dish.dish_Id" class="catalog-item"> 
        <!-- Listen for the open-details event from the card -->
        <Item_Card :dish="dish" @open-details="openModal"/>
      </div>

    <DishModal 
        :isOpen="isModalOpen" 
        :dish="selectedDishForModal" 
        @close="closeModal"
    />
      
      <!-- Show message if category is empty -->
      <div v-if="filteredDishes.length === 0" class="empty-msg">
        В этой категории пока нет блюд.
      </div>
    </div>
  </div>
</template>

<style scoped>
.catalog-page-wrapper {
    padding: 20px;
}

.catalog-title {
  text-align: center;
  font-size: 2.5em;
  margin-bottom: 20px;
  color: #343a40;
}

/* Navigation Bar Styles */
.category-nav {
    display: flex;
    justify-content: center;
    gap: 15px;
    margin-bottom: 30px;
    flex-wrap: wrap;
}

.category-btn {
    padding: 10px 20px;
    border: 1px solid #343a40;
    background: white;
    border-radius: 20px;
    cursor: pointer;
    transition: all 0.3s ease;
    font-weight: 600;
}

.category-btn:hover {
    background: #343a40;
    color: white;
}

.category-btn.active {
    background: #343a40;
    color: white;
    box-shadow: 0 4px 10px rgba(0,0,0,0.2);
}

.catalog-container {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(280px, 1fr)); 
  gap: 20px; 
  max-width: 1200px; 
  margin: 0 auto; 
}

.empty-msg {
    text-align: center;
    grid-column: 1 / -1;
    font-size: 1.2em;
    color: #888;
    margin-top: 40px;
}
</style>