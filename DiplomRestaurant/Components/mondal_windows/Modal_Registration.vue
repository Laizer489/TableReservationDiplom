<script setup>
import { ref, computed, onMounted, inject } from 'vue';
import axios from 'axios';
import { VueCookies} from 'vue-cookies';
import {useRouter } from 'vue-router';

onMounted(() => {   
    
    const $cookies = inject<VueCookies>('$cookies');
});
</script>

<script>
    const router = useRouter();

    const userName = ref('');
    const userSurname = ref('');
    const userPatronomic = ref('');
    const userPhone = ref('');
    const userMail = ref('');
    const userPassword = ref('');

    const errorMessage = ref('');
    const successMessage = ref('');
    const loading = ref(false);
export default {
    data() {
        
        const showRegistrationModal = ref(false);
        
        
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
            errorMessage.value = '';
            
            if (userName.value && userSurname.value && userPhone.value && userMail.value && userPassword.value){

                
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
            
            if (data != null) {
                this.$cookies.set('user_id', response.data.UserId);
                successMessage.value = 'Регистрация прошла успешно!';
                this.clearFields();
            } else {
                errorMessage.value = response.data.message || "Произошла ошибка при регистрации.";
            }
            
        } catch (error) {
            console.error("Registration Error:", error);
            errorMessage.value = "Ошибка сервера";
        } finally{
            loading.value = false;
        }
        }
        else {
            alert("Заполните все обязательные поля");
        }
    },
    toggleRegistrationModal(){
        this.$router.push("\Catalog")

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
    <div class="modal-overlay">
        <div class="modal">
            <button class="close-btn"  @click="toggleRegistrationModal()">X</button>
            <h2>Регистрация</h2>
            <input type="text" placeholder="Имя пользователя" v-model="userName">
            <input type="text" placeholder="Фамилия" v-model="userSurname">
            <input type="text" placeholder="Отчество (если есть)" v-model="userPatronomic">
            <input type="text" placeholder="Номер телефона" v-model="userPhone">
            <input type="text" placeholder="Email" v-model="userMail">
            <input type="password" placeholder="Пароль" v-model="userPassword">

            <button @click="registerUser">Зарегистрироваться</button>

            <p v-if="errorMessage" :class="{ error: errorMessage }">{{ errorMessage }}</p>
            <p v-if="successMessage" :class="{ success: successMessage }">{{ successMessage }}</p>
        </div>
    </div>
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
    top: 9px; 
    right: -150px;
    font-size: 22px;
    background: transparent;
    border: none;
    cursor: pointer;
    color: #666;
    }

    input[type="text"], 
    input[type="password"] {

    width: 100%;
    padding: 9px;
    margin: 15px 0 10px;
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
    margin-top: 15px;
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