<script setup>
import { ref, computed } from 'vue';
import axios from 'axios';
import Cookies from js-cookie; // Assuming you've installed vue-cookies
</script>

<script>
export default {
    data() {
        const userName = ref('');
        const userSurname = ref('');
        const userPatronomic = ref('');
        const userPhone = ref('');
        const userMail = ref('');
        const userPassword = ref('');
        
        const showRegistrationModal = ref(false);
        
        const errorMessage = ref('');
        const successMessage = ref('');
        const loading = ref(false); // Add a loading state for better UX.
        
        // Basic validation
        const isFormValid = computed(() => {
            return !!userName.value &&
            !!userSurname.value &&
            isValidEmail(userMail.value) &&
            !!userPassword.value;
        });
    },
    methods: {
        isValidEmail(email) {
            const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
            return emailRegex.test(email);
        },
        async registerUser() {
            loading.value = true;
            errorMessage.value = ''; // Clear previous errors
            
            try {
                const response = await axios.post('/api/registration', { // Replace '/api/registration' with your actual API endpoint
                User_Name: userName.value,
                User_Surname: userSurname.value,
                User_Patronomic: userPatronomic.value,
                
                User_Phone: userPhone.value,
                User_Mail: userMail.value,
                User_Password: userPassword.value
            });
            
            if (response.data.success) {
                Cookies.set('user_id', response.data.user_id);  // Store the user ID in a cookie
                successMessage.value = 'Регистрация прошла успешно!';
                clearFields();
            } else {
                errorMessage.value = response.data.message || "Произошла ошибка при регистрации.";
            }
            
        } catch (error) {
            console.error("Registration Error:", error);
            errorMessage.value = "Ошибка сервера";
        } finally{
            loading.value = false; // Set loading to false whether success or failure.
        }
    },
    toggleRegistrationModal(){
        showRegistrationModal.value = !showRegistrationModal.value;
    },
    clearFields() {
        userName.value = '';
        userSurname.value = '';
        userPatronomic.value = '';
        userPhone.value = '';
        userMail.value = '';
        userPassword.value = '';
    }
    }
};

</script>

<template>
    <div class="modal-overlay" v-if="showRegistrationModal">
        <div class="modal">
            <button class="close-btn" @click="toggleRegistrationModal()">X</button>
            <h2>Регистрация</h2>
            <input type="text" placeholder="Имя пользователя" v-model="userName">
            <input type="text" placeholder="Фамилия" v-model="userSurname">
            <input type="text" placeholder="Отчество (если есть)" v-model="userPatronomic">
            <input type="text" placeholder="Номер телефона" v-model="userPhone">
            <input type="text" placeholder="Email" v-model="userMail">
            <input type="password" placeholder="Пароль" v-model="userPassword">

            <button :disabled="!isFormValid || loading" @click="registerUser">Зарегистрироваться</button>

            <p v-if="errorMessage" :class="{ error: errorMessage }">{{ errorMessage }}</p>
            <p v-if="successMessage" :class="{ success: successMessage }">{{ successMessage }}</p>
        </div>
    </div>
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
    top: 9px; /* Adjusted for a bit better visual alignment */
    right: 10px; /* Adjusted for closer proximity to the corner */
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