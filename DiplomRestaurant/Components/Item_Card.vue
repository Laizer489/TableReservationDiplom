<script setup>
import { defineProps, defineEmits } from 'vue';

const props = defineProps({
    dish: {
        type: Object,
        required: true
    }
});

const emit = defineEmits(['open-details']);

const handleDetails = () => {
    emit('open-details', props.dish);
};

const handleImageError = (event) => {
    event.target.src = '../Resources/imgs/placeholder.jpg';
};
</script>

<template>
    <div class="item-card">
        <img 
            :src="`../Resources/imgs/${dish.DishPhoto}`" 
            @error="handleImageError"
            alt="Dish Photo" 
            class="dish-photo"
        >
        <div class="item-details">
            <h3 class="dish-name">{{ dish.DishName }}</h3>
            <p class="dish-price">Цена: Р{{ dish.DishPrice }}</p>
            
            <button class="details-btn" @click="handleDetails">Подробнее</button>
        </div>
    </div>
</template>

<style scoped>

.item-card {
    background-color: #fff;
    border-radius: 8px;
    box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1); 
    overflow: hidden; 
    transition: transform 0.3s ease, box-shadow 0.3s ease; 
    display: flex;
    flex-direction: column;
    justify-content: space-between; 
    height: 100%; 
    border: 1px solid #e0e0e0;
}

.item-card:hover {
    transform: translateY(-5px);
    box-shadow: 0 8px 20px rgba(0, 0, 0, 0.15);
}

.dish-photo {
    width: 100%;
    height: 180px;
    object-fit: cover; 
    display: block; 
}

.item-details {
    padding: 16px; 
    flex-grow: 1; 
    display: flex;
    flex-direction: column;
    justify-content: flex-end;
}

.dish-name {
    font-size: 1.3em;
    margin-bottom: 8px;
    color: #343a40;
    font-weight: 600;
    line-height: 1.3; 
}

.dish-price {
    font-size: 1.1em;
    font-weight: bold;
    color: #28a745; 
    margin-top: auto; 
}

.details-btn {
    margin-top: 10px;
    padding: 8px;
    background: #f8f9fa;
    border: 1px solid #ddd;
    border-radius: 5px;
    cursor: pointer;
    transition: all 0.2s;
}

.details-btn:hover {
    background: #e2e6ea;
    border-color: #adb5bd;
}
</style>