<script setup>
import { defineProps, defineEmits } from 'vue';

const props = defineProps({
    dish: {
        type: Object,
        required: true
    },
    isOpen: {
        type: Boolean,
        default: false
    }
});

const emit = defineEmits(['close']);

const closeModal = () => {
    emit('close');
};

const handleImageError = (event) => {
    event.target.src = '../Resources/imgs/placeholder.jpg';
};
</script>

<template>
    <!-- The Overlay/Backdrop -->
    <div v-if="isOpen" class="modal-overlay" @click.self="closeModal">
        <div class="modal-content">
            <button class="close-btn" @click="closeModal">&times;</button>
            
            <div class="modal-body">
                <img 
                    :src="`../Resources/imgs/${dish.DishPhoto}`" 
                    @error="handleImageError"
                    alt="Dish Photo" 
                    class="modal-image"
                >
                
                <div class="modal-text">
                    <h2 class="modal-title">{{ dish.DishName }}</h2>
                    <p class="modal-price">Цена: Р{{ dish.DishPrice }}</p>
                    
                    <div class="description-section">
                        <p class="description-text"><em>{{ dish.DishDescription }}</em></p>
                    </div>

                    <div class="ingredients-section">
                        <h4>Состав:</h4>
                        <p class="ingredients-list">{{ dish.DishContent }}</p>
                    </div>
                </div>
            </div>
        </div>
    </div>
</template>

<style scoped>
.modal-overlay {
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    background: rgba(0, 0, 0, 0.7);
    display: flex;
    justify-content: center;
    align-items: center;
    z-index: 1000;
    backdrop-filter: blur(5px);
}

.modal-content {
    background: white;
    width: 90%;
    max-width: 500px;
    border-radius: 15px;
    overflow: hidden;
    position: relative;
    box-shadow: 0 10px 30px rgba(0,0,0,0.3);
    animation: modalAppear 0.3s ease-out;
}

@keyframes modalAppear {
    from { transform: translateY(-20px); opacity: 0; }
    to { transform: translateY(0); opacity: 1; }
}

.close-btn {
    position: absolute;
    top: 10px;
    right: 15px;
    font-size: 2rem;
    border: none;
    background: none;
    cursor: pointer;
    color: #333;
    z-index: 10;
}

.modal-image {
    width: 100%;
    height: 250px;
    object-fit: cover;
}

.modal-text {
    padding: 20px;
}

.modal-title {
    margin: 0;
    font-size: 1.8em;
    color: #343a40;
}

.modal-price {
    font-size: 1.5em;
    color: #28a745;
    font-weight: bold;
    margin: 10px 0;
}

.description-text {
    color: #666;
    font-style: italic;
    margin-bottom: 20px;
}

.ingredients-section {
    border-top: 1px solid #eee;
    padding-top: 15px;
}

.ingredients-list {
    color: #444;
    font-size: 0.95em;
}
</style>