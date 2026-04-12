<script setup>
import axios from 'axios';
</script>

<script>
export default {
  name: 'PhoneAuthModal',
  props: {
    show: { type: Boolean, required: true }
  },
  data() {
    return {
      Name: '',
      Phone: '',
      Points: 0,
      error: false,
      success: false,
      loading: false,
    }
  },
  user() {
    return {
      Name: '',
      Phone: '',
      Points: 0,
    }
  },
  emits: ['close', 'success'],
  methods: {
    closeModal() {
      this.clearState();
      this.$emit('close');
    },
    clearState() {
      this.Phone = '';
      this.Name = '';
      this.Points = 0;
      this.error = false;
      this.success = false;
      this.loading = false;
    },
    validatePhone(phone) {
      const regex = /^7\s?\d{3}\s?\d{3}[-\s]?\d{2}[-\s]?\d{2}$/;
      return regex.test(phone.trim());
    },
    async sendPhone() {
      this.message = '';
      this.error = false;
      this.success = false;

      if (!this.validatePhone(this.phone)) {
        this.error = true;
        this.message = 'Введите корректный номер телефона в формате 7 XXX XXX-XX-XX';
        return;
      }

      this.loading = true;

      try {
        const response = await axios.post('https://localhost:7088/api/User/login', {
          phone: this.phone });

        const data = await response.data;

        if (data.name) {
          this.success = true;
          this.message = data.message || 'Код успешно отправлен!';
          this.$emit('success', data);
        } else {
          this.error = true;
          this.message = data.message || 'Ошибка при отправке номера';
        }
      } catch {
        this.error = true;
        this.message = 'Введите номер телефона.';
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
        <h2>Авторизация по телефону</h2>
        <input 
          type="tel" 
          v-model="phone" 
          placeholder="7 XXX XXX-XX-XX" 
          @keydown.enter="sendPhone" 
        />
        <button @click="sendPhone" :disabled="loading">{{ loading ? 'Отправка...' : 'Войти' }}</button>
        <p :class="{ error: error, success: success }">{{ message }}</p>
      </div>
    </div>
  </teleport>
</template>

<style scoped>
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
    right: -150px;
    font-size: 22px;
    background: transparent;
    border: none;
    cursor: pointer;
    color: #666;
    }
    input[type="tel"] {
    width: 100%;
    padding: 9px;
    margin: 15px 0 20px;
    font-size: 16px;
    border: 1px solid #ccc;
    border-radius: 4px;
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