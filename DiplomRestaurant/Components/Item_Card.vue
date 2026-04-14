
<script setup>
import { defineProps } from 'vue';

const props = defineProps({
    dish: {
        type: Object,
        required: true
    },
    cardWidth:{
        type: Number,
        default: 250 // Default card width in pixels
    }
});
</script>

<template>
    <div class="item-card" :style="{ width: cardWidth + 'px', border: '1px solid #ddd'}">
        <img v-if="dish.DishPhoto" :src="dish.DishPhoto" alt="Dish Photo" style="width: 100%; height: 150px; object-fit: cover;">
        <div class="item-details">
            <h3>{{ dish.DishName }}</h3>
            <p>Цена: Р{{ dish.DishPrice }}</p>
        </div>
    </div>
</template>

<style scoped>
/* Basic styles for the Item Card */
.item-card {
    margin: 16px;
    padding: 8px;
    background-color: #fff;
    border-radius: 8px;
    box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
}

.item-details {
    padding: 8px;
}

h3 {
    font-size: 1.2em;
    margin-bottom: 4px;
}

p {
    font-size: 1em;
    margin-bottom: 4px;
}
</style>