<script setup>
import { computed } from 'vue';

const props = defineProps({
  reservation: {
    type: Object,
    required: true
  }
});

// We can format the date nicely for the user
const formattedDate = computed(() => {
  const date = new Date(props.reservation.ReservationDate);
  return date.toLocaleString('ru-RU', { 
    day: 'numeric', 
    month: 'long', 
    // hour: '2-digit', 
    // minute: '2-digit' 
  });
});
const formattedTime = computed(() => {
  const time = props.reservation.ReservationStartTime;
  const [hours, minutes, seconds] = time.split(':');
  const timed =  new Date();
  timed.setHours(hours, minutes, seconds)

  const formated = new Intl.DateTimeFormat('ru-RU', {
    hour: 'numeric',
    minute: 'numeric',
    hour12: false
  }).format(timed)
  return formated
  
})
</script>

<template>
  <div class="reminder-card">
    <div class="reminder-icon">⚠️</div>
    <div class="reminder-content">
      <p class="reminder-text">
        <strong>Напоминание:</strong> У вас запланировано бронирование на 
        <span class="date-highlight">{{ formattedDate }} {{ formattedTime }}</span>
      </p>
      <p class="reminder-subtext">Не забудьте подтвердить детали, если это необходимо.</p>
    </div>
  </div>
</template>

<style scoped>
.reminder-card {
  background-color: #fff3cd; /* Warning Yellow */
  border: 1px solid #ffeeba;
  border-left: 5px solid #ffc107; /* Thick yellow accent */
  padding: 15px;
  border-radius: 8px;
  display: flex;
  align-items: center;
  margin-bottom: 20px;
  box-shadow: 0 2px 5px rgba(0,0,0,0.1);
}

.reminder-icon {
  font-size: 24px;
  margin-right: 15px;
}

.reminder-text {
  margin: 0;
  color: #856404;
  font-size: 0.95em;
}

.date-highlight {
  font-weight: bold;
  text-decoration: underline;
  color: #000;
}

.reminder-subtext {
  margin: 5px 0 0 0;
  font-size: 0.85em;
  color: #856404;
  opacity: 0.8;
}
</style>