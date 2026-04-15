<script setup>
    import { ref, onMounted, inject } from 'vue';
    import {VueCookies} from 'vue-cookies'
    import axios from 'axios';
    import { RouterLink, useRoute, useRouter } from 'vue-router';
    import { user_model } from '../../Models/user_model';

    onMounted(() => {   
    const $cookies = inject<VueCookies>('$cookies');
     });
</script>

<script>
    const router = useRouter();
    const roleId = $cookies.get('user_role'); 
    let isAdmin = false;

    export default {
        name: 'AdminPage',
        data(){
            return {
            user: user_model,
            modalVisible: false,
            }
        },
        mounted() {
            isAdmin = $cookies.get('user_role') == '3';
            if(!isAdmin){
                this.navigateTo('/Catalog');
            }
        },
        methods:{
            navigateTo(path) {
                this.$router.push(path)
            }
        }
    }
</script>

<template>
  <div>
    <h1>Админ Панель Ресторана</h1>

    <nav class="admin-nav">
      <router-link to="/AdminPage/TableManagement">Менеджер столов</router-link>
      <router-link to="/AdminPage/ReservationManagement">Менеджер брони</router-link>
      <router-link to="/AdminPage/MenuManagement">Менеджер меню</router-link>
      <router-link to="/AdminPage/UserManagement">Менеджер пользователей</router-link>
    </nav>

    <div class="content-area">
      <router-view></router-view>
    </div>
  </div>
</template>


<style>
    
h1 {
  text-align: center;
  margin-bottom: 20px;
  color: #333;
}

/* Контейнер для навигационных ссылок */
.admin-nav {
  display: flex;
  justify-content: center;
  margin-bottom: 30px;
  gap: 15px; /* Расстояние между ссылками */
}

.admin-nav a {
  padding: 10px 20px;
  text-decoration: none;
  color: #007bff;
  border: 1px solid #007bff;
  border-radius: 5px;
  transition: background-color 0.3s ease, color 0.3s ease;
}

.admin-nav a:hover {
  background-color: #007bff;
  color: white;
}

.admin-nav a.router-link-active,
.admin-nav a.router-link-exact-active {
  background-color: #0056b3;
  border-color: #0056b3;
  color: white;
  font-weight: bold;
}

.content-area {
  padding: 20px;
  border: 1px solid #eee;
  border-radius: 8px;
  background-color: #f9f9f9;
  margin: 0 auto;
  max-width: 900px;
}

</style>