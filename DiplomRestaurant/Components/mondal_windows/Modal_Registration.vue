<script setup>
import { ref, computed, inject } from 'vue';
import axios from 'axios';
import { VueCookies } from 'vue-cookies';
import { useRouter } from 'vue-router';

// Props to handle visibility from App.vue
const props = defineProps({
  show: Boolean
});

// Emits to communicate with App.vue
const emit = defineEmits(['close']);

// Dependencies
const router = useRouter();
const cookies = inject<VueCookies>('$cookies');

// Form State
const userName = ref('');
const userSurname = ref('');
const userPatronomic = ref('');
const userPhone = ref('');
const userMail = ref('');
const userPassword = ref('');

// UI State
const errorMessage = ref('');
const successMessage = ref('');
const loading = ref(false);

// Validation logic (Computed)
const isFormValid = computed(() => {
  const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
  return !!userName.value &&
         !!userSurname.value &&
         !!userPhone.value &&
         emailRegex.test(userMail.value) &&
         !!userPassword.value;
});

// Reset fields after success or error
const clearFields = () => {
  userName.value = '';
  userSurname.value = '';
  userPatronomic.value = '';
  userPhone.value = '';
  userMail.value = '';
  userPassword.value = '';
};

// Handle closing the modal
const closeModal = () => {
  emit('close');
};

// The Registration Logic
const registerUser = async () => {
  errorMessage.value = '';
  successMessage.value = '';
  loading.value = true;

  try {
    const response = await axios.post('https://localhost:7212/api/User/Регистрация пользователя', {
      userName: userName.value,
      userSurname: userSurname.value,
      userPatronomic: userPatronomic.value,
      userPhone: userPhone.value,
      userMail: userMail.value,
      userPassword: userPassword.value,
      userRoleId: 1
    });

    const data = response.data;

    // Note: Check your API response structure here. 
    // If 'data' is not null, we assume success.
    if (data && data.UserId) {
      // Success! Save to cookies if you want them logged in immediately
      $cookies.set('user_id', data.UserId, '30d');
      successMessage.value = 'Регистрация прошла успешно!';
      clearFields();
      
      // Optional: Redirect after a short delay
      setTimeout(() => {
        router.push('/Profile');
        errorMessage.value = '';
        successMessage.value = '';
        closeModal();
      }, 1000);
    } else {
      errorMessage.value = "Произошла ошибка при регистрации.";
    }

  } catch (error) {
    console.error("Registration Error:", error);
    // Check if error has a response from the server
    errorMessage.value = error.response?.data?.message || "Ошибка сервера";
  } finally {
    loading.value = false;
  }
};
</script>

<template>
  <!-- We use the 'show' prop to decide if the modal is visible -->
  <div v-if="show" class="modal-overlay" @click.self="closeModal">
    <div class="modal">
      <button class="close-btn" @click="closeModal">X</button>
      
      <h2>Регистрация</h2>
      
      <form @submit.prevent="registerUser">
        <input type="text" placeholder="Имя пользователя" v-model="userName" required>
        <input type="text" placeholder="Фамилия" v-model="userSurname" required>
        <input type="text" placeholder="Отчество (если есть)" v-model="userPatronomic">
        <input type="text" placeholder="Номер телефона" v-model="userPhone" required>
        <input type="email" placeholder="Email" v-model="userMail" required>
        <input type="password" placeholder="Пароль" v-model="userPassword" required>

        <button type="submit" :disabled="!isFormValid || loading">
          {{ loading ? 'Загрузка...' : 'Зарегистрироваться' }}
        </button>
      </form>

      <p v-if="errorMessage" class="error">{{ errorMessage }}</p>
      <p v-if="successMessage" class="success">{{ successMessage }}</p>
    </div>
  </div>
</template>

<style scoped>
/* I've kept your styling but cleaned up the button/input logic */
.modal-overlay {
  position: fixed;
  inset: 0;
  background: rgba(0,0,0,0.5);
  display: flex;
  justify-content: center;
  align-items: center;
  z-index: 2000;
}

.modal {
  background: #fff;
  padding: 25px 30px;
  border-radius: 8px;
  width: 320px;
  box-shadow: 0 2px 10px rgba(0,0,0,0.3);
  position: relative;
}

.close-btn {
  position: absolute;
  top: 10px; 
  right: -150px;
  font-size: 20px;
  background: transparent;
  border: none;
  cursor: pointer;
  color: #666;
}

input {
  width: 100%;
  padding: 9px;
  margin: 10px 0;
  font-size: 16px;
  border: 1px solid #ccc;
  border-radius: 4px;
  box-sizing: border-box; /* Ensures padding doesn't break width */
}

button {
  width: 100%;
  background-color: #28a745;
  color: white;
  font-size: 16px;
  padding: 10px 0;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  margin-top: 15px;
}

button:disabled {
  background-color: #6c757d;
  cursor: not-allowed;
}

.error { color: #d93025; font-size: 14px; margin-top: 10px; }
.success { color: #28a745; font-size: 14px; margin-top: 10px; }
</style>