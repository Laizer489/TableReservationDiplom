<script setup>
import axios from 'axios';
</script>

<script>
export default {
  name: 'AuthModal',
  props: {
    show: { type: Boolean, required: true }
  },
  data() {
    return {
      loginOrEmail: '',
      password: '',
      message: '',
      error: false,
      success: false,
      loading: false,
    }
  },
  emits: ['close', 'success'],
  methods: {
    closeModal() {
      this.clearState();
      this.$emit('close');
    },
    clearState() {
      this.loginOrEmail = ''; 
      this.password = ''; 
      this.message = '';
      this.error = false;
      this.success = false;
      this.loading = false;
    },
    async sendLoginCredentials() { 
      this.message = '';
      this.error = false;
      this.success = false;

      if (!this.loginOrEmail || !this.password) {
        this.error = true;
        this.message = 'Пожалуйста, введите логин/почту и пароль.';
        return;
      }

      this.loading = true;

      try {
        const response = await axios.post('https://localhost:7212/api/TableReservationMain/Авторизация пользователя', {
          nameEmail: this.loginOrEmail,
          password: this.password 
        });

        const data = await response.data;

        if (data != null) {
          this.success = true;
          this.message = data.message || 'Авторизация успешна!';
          this.$emit('success', data);
        } else {
          this.error = true;
          this.message = data.message || 'Неверный логин/почта или пароль.';
        }
      } catch (e) {
        this.error = true;
        this.message = 'Ошибка при попытке авторизации. Попробуйте позже.';
        console.error('Login error:', e);
      } finally {
        this.loading = false;
      }
    }
  }
}
</script>


<template>
    <teleport to="body">
    <div v-if="show" class="modal-overlay" @click.self="closeModal">
      <div class="modal">
        <button class="close-btn" @click="closeModal" title="Закрыть">&times;</button>
        <h2>Авторизация</h2> <!-- Заголовок изменен -->
        <input
          type="text"
          v-model="loginOrEmail"
          placeholder="Логин или Email"                  
          @keydown.enter="sendLoginCredentials"
        />
        <input
          type="password"
          v-model="password"
          placeholder="Пароль"
          @keydown.enter="sendLoginCredentials"
        />
        <button @click="sendLoginCredentials" :disabled="loading">
            {{ loading ? 'Вход...' : 'Войти' }}
        </button>
        <p :class="{ error: error, success: success }">{{ message }}</p>
      </div>
    </div>
  </teleport>
</template>


<style scoped>
    /* Стили остаются в основном прежними */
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
    top: 12px;
    right: -150px; /* Возможно, стоит уменьшить, чтобы кнопка была ближе */
    font-size: 22px;
    background: transparent;
    border: none;
    cursor: pointer;
    color: #666;
    }
    input[type="text"], /* Общий стиль для инпутов */
    input[type="password"] {
    width: 100%;
    padding: 9px;
    margin: 15px 0 10px; /* Немного уменьшен нижний отступ для первого инпута, чтобы дать место второму */
    font-size: 16px;
    border: 1px solid #ccc;
    border-radius: 4px;
    }
    button {
    width: 100%;
    background-color: #28a745; /* Или другой цвет, подходящий для кнопки логина */
    color: white;
    font-size: 16px;
    padding: 10px 0;
    border: none;
    border-radius: 4px;
    cursor: pointer;
    margin-top: 15px; /* Добавлен отступ сверху для кнопки */
    }
    button:disabled {
    background-color: #6c757d;
    cursor: not-allowed;
    }
    p {
    margin-top: 15px;
    font-size: 14px;
    }
    .error {
    color: #d93025;
    }
    .success {
    color: #28a745;
    }

</style>