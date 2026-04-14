<script setup>
import { inject, onMounted, ref } from 'vue';
import Modal_Authoriztion from '../Components/mondal_windows/Modal_Authoriztion.vue';
import {VueCookies} from 'vue-cookies'
import { user_model } from '../Models/user_model';

onMounted(() => {   
    const $cookies = inject<VueCookies>('$cookies');
  });
</script>

<script>
  const isVis = ref(false)

  const visibOpt = ref({
    isVisable: {
      visibility: 'visible'
    },
    isHidden: {
      visibility: 'hidden'
    }
  });

  export default{
      components: { Modal_Authoriztion },
      data(){
        return {
          user: user_model,
          modalVisible: false,
        }
      },
      methods: {
        toggleModal() {
          this.modalVisible = true;
        },
        setUserCookie(Customer) {
          $cookies.set("user_id", Customer.UserId, '30d');
          $cookies.set("user_name", Customer.UserName, '30d');
          $cookies.set("user_phone", Customer.UserPhone, '30d');
          $cookies.set("user_role", Customer.UserRoleId, '30d');
          $cookies.set("user_surname", Customer.UserSurname, '30d');
          $cookies.set("user_patronomic", Customer.UserPatronomic, '30d');
          $cookies.set("user_email", Customer.UserMail, '30d');
        },
        handleSuccess(data) {
          console.log(data.UserName)
          this.modalVisible = false;
          this.setUserCookie(data)
          alert("Добро пожаловть, " + data.UserName)
        }

      }
  }
</script>

<template>
  <!-- Header -->
  <div class="page-wrapper">

    <header class="NavPanel" >
      <div class="MainPanel">
        <RouterLink to="/Catalog">Меню</RouterLink>
        <RouterLink to="/TableReservation">Столы</RouterLink>
        
        <img alt="Restaurant Logo" width="50px" src="">
        
        <RouterLink>О ресторане</RouterLink>
        <RouterLink>Работа</RouterLink>
        
      </div>
      <button id="profile-icon" @click="toggleModal" title="Войти по телефону"></button>
      <Modal_Authoriztion 
              :show="modalVisible" 
              @close="modalVisible = false" 
              @success="handleSuccess"
              />

      <p>underHeader</p>
    </header>

  <!-- MainPage -->
    <div class="content">
      <RouterView class="RouterView"/>
    </div>
  
    <!-- Footer -->
    <footer class="footer">

    </footer>
  </div>
</template>

<style scoped>
  .MainPanel {
    background-color: skyblue;
    height: 40px;
    display: flex;
    flex-direction: row;
    padding: 10px;
    justify-content: space-evenly;
    width: 100%;
    vertical-align: top;
  }

  .MainPanel a  {
    background-color: transparent;
    border: 0px;
    font-size: 18pt;
    padding: 5px 10px;
    text-decoration: none;
    color: black;
  }

  .MainPanel a:hover {
    color: red;
    -webkit-text-stroke: 0.5px black;
    font-weight: bold;
  }

  body {
    margin-top: 40px;
  }
</style>