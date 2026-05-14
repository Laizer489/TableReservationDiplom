<script setup>
import { ref, onMounted, onUnmounted } from 'vue';

const props = defineProps({
    images: {
        type: Array,
        required: true,
        // Expecting array of strings: ['url1', 'url2']
    }
});

const currentIndex = ref(0);
let intervalId = null;

const nextSlide = () => {
    currentIndex.value = (currentIndex.value + 1) % props.images.length;
};

const prevSlide = () => {
    currentIndex.value = (currentIndex.value - 1 + props.images.length) % props;
};

const goToSlide = (index) => {
    currentIndex.value = index;
};

// Auto-play logic
onMounted(() => {
    intervalId = setInterval(nextSlide, 5000); // Changes every 5 seconds
});

onUnmounted(() => {
    if (intervalId) clearInterval(intervalId);
});
</script>

<template>
    <div class="slider-container">
        <div class="slider-wrapper">
            <div 
                v-for="(img, index) in images" 
                :key="index" 
                class="slide"
                :class="{ 'active': index === currentIndex }"
            >
                <img :src="img" alt="Restaurant Promo" class="slide-image" />
            </div>

            <!-- Navigation Arrows -->
            <button class="arrow prev" @click="prevSlide" aria-label="Previous slide">❮</button>
            <button class="arrow next" @click="nextSlide" aria-label="Next slide">❯</button>

            <!-- Dots/Indicators -->
            <div class="dots">
                <span 
                    v-for="(_, index) in images" 
                    :key="index"
                    :class="{ 'dot-active': index === currentIndex }"
                    @click="goToSlide(index)"
                    class="dot"
                ></span>
            </div>
        </div>
    </div>
</template>

<style scoped>
.slider-container {
    width: 100%;
    max-width: 1200px;
    margin: 0 auto 30px auto;
    overflow: hidden;
    border-radius: 15px;
    position: relative;
    box-shadow: 0 4px 15px rgba(0,0,0,0.2);
}

.slider-wrapper {
    position: relative;
    height: 400px; /* Adjust height as needed */
}

.slide {
    position: absolute;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    opacity: 0;
    transition: opacity 0.8s ease-in-out;
}

.slide.active {
    opacity: 1;
}

.slide-image {
    width: 100%;
    height: 100%;
    object-fit: cover; /* This ensures image fills the area without stretching */
}

.arrow {
    position: absolute;
    top: 50%;
    transform: translateY(-50%);
    background: rgba(0, 0, 0, 0.5);
    color: white;
    border: none;
    padding: 15px;
    cursor: pointer;
    font-size: 1.5rem;
    border-radius: 50%;
    transition: background 0.3s;
    z-index: 10;
}

.arrow:hover {
    background: rgba(0, 0, 0, 0.8);
}

.prev { left: 20px; }
.next { right: 20px; }

.dots {
    position: absolute;
    bottom: 15px;
    left: 50%;
    transform: translateX(-50%);
    display: flex;
    gap: 10px;
    z-index: 10;
}

.dot {
    width: 12px;
    height: 12px;
    background: rgba(255, 255, 255, 0.5);
    border-radius: 50%;
    cursor: pointer;
    transition: all 0.3s;
}

.dot-active {
    background: white;
    transform: scale(1.2);
}

/* Responsive adjustment */
@media (max-width: 768px) {
    .slider-wrapper {
        height: 250px;
    }
}
</style>