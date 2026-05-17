<script setup>
import { ref, inject } from 'vue';
import axios from 'axios';
import { VueCookies } from 'vue-cookies';

// Define Props and Emits
const props = defineProps({
  show: { type: Boolean, required: true }
});

const emit = defineEmits(['close', 'success', 'register']);

// Dependencies
const cookies = inject<VueCookies>('$cookies');

// State
const loginOrEmail = ref('');
const password = ref('');
const message = ref('');
const error = ref(false);
const success = ref(false);
const loading = ref(false);

// Reset state when modal closes or opens
const clearState = () => {
  loginOrEmail.value = '';
  password.value = '';
  message.value = '';
  error.value = false;
  success.value = false;
  loading.value = false;
};

const closeModal = () => {
  clearState();
  emit('close');
};

const goToRegistration = () => {
  emit('register');
};

const sendLoginCredentials = async () => {
  message.value = '';
  error.value = false;
  success.value = false;

  if (!loginOrEmail.value || !password.value) {
    error.value = true;
    message.value = 'Пожалуйста, введите логин/почту и пароль.';
    return;
  }

  loading.value = true;

  try {
    const response = await axios.post('https://localhost:7212/api/User/Авторизация пользователя', {
      nameEmail: loginOrEmail.value,
      password: password.value
    });

    const data = response.data;

    // If the API returns success (adjust based on your actual C# response)
    if (data && (data.success || data.UserId)) {
      success.value = true;
      message.value = data.message || 'Авторизация успешна!';
      
      // VERY IMPORTANT: Save the user session!
      // If your API returns a token or UserId, save it here.
      if (data.UserId) {
        $cookies.set('user_id', data.UserId, '30d');
      }

      emit('success', data);
    } else {
      error.value = true;
      message.value = data.message || 'Неверный логин/почта или пароль.';
    }
  } catch (e) {
    error.value = true;
    message.value = 'Неверный логин/почта или пароль.';
    console.error('Login error:', e);
  } finally {
    loading.value = false;
  }
};
</script>

<template>
  <!-- Teleport moves the modal to the body to avoid z-index issues -->
  <teleport to="body">
    <div v-if="show" class="modal-overlay" @click.self="closeModal">
      <div class="modal">
        <button class="close-btn" @click="closeModal" title="Закрыть">&times;</button>
        
        <h2>Авторизация</h2>
        
        <form @submit.prevent="sendLoginCredentials">
          <input
            type="text"
            v-model="loginOrEmail"
            placeholder="Логин или Email"
            required
          />
          <input
            type="password"
            v-model="password"
            placeholder="Пароль"
            required
          />
          
          <button type="submit" :disabled="loading">
            {{ loading ? 'Вход...' : 'Войти' }}
          </button>
        </form>

        <p class="switch-text" @click="goToRegistration">
          Нет аккаунта? <span class="link">Зарегистрироваться</span>
        </p>

        <p v-if="message" :class="{ error: error, success: success }">
          {{ message }}
        </p>
      </div>
    </div>
  </teleport>
</template>

<style scoped>
.modal-overlay {
  position: fixed;
  inset: 0;
  background: rgba(0, 0, 0, 0.5);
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
  box-shadow: 0 2px 10px rgba(0, 0, 0, 0.3);
  position: relative;
}

.close-btn {
  position: absolute;
  top: 10px;
  right: 15px; /* Fixed: moved inside the modal for better UX */
  font-size: 24px;
  background: transparent;
  border: none;
  cursor: pointer;
  color: #666;
}

input {
  width: 100%;
  padding: 10px;
  margin: 15px 0 10px;
  font-size: 16px;
  border: 1px solid #ccc;
  border-radius: 4px;
  box-sizing: border-box; /* Essential for correct width */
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
  transition: background 0.2s;
}

button:hover {
  background-color: #218838;
}

button:disabled {
  background-color: #6c757d;
  cursor: not-allowed;
}

.switch-text {
  margin-top: 20px;
  font-size: 14px;
  text-align: center;
  color: #666;
  cursor: pointer;
}

.link {
  color: #007bff;
  font-weight: bold;
}

.error { color: #d93025; }
.success { color: #28a745; }
</style>