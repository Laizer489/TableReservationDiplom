<script setup>
import { onMounted, ref } from 'vue';
import Modal_Authoriztion from '../Components/mondal_windows/Modal_Authoriztion.vue';
import {VueCookies} from 'vue-cookies';

onMounted(() => {
    const points_label = document.getElementById('p-label');
    label = points_label;
    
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
          //user: user_model,
          modalVisible: false,
        }
      },
      methods: {
        toggleModal() {
          this.modalVisible = true;
        },
        setUserCookie(Customer) {
          $cookies.set("Customer_id", Customer.id, '30d');
          $cookies.set("Customer_name", Customer.name, '30d')
          $cookies.set("Customer_phone", Customer.phone, '30d')
          $cookies.set("Customer_points", Customer.points, '30d')
        }

      }
  }
</script>

<template>
  <!-- Header -->
  <div class="page-wrapper">

    <header class="NavPanel" >
      <div class="MainPanel">
        
        <button>Меню</button>
        <button>Столы</button>
        
        <img alt="Restaurant Logo" width="50px" src="">
        
        <button>О ресторане</button>
        <button>Работа</button>
        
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
     /* Remove absolute positioning */
  }

  .MainPanel button {
    background-color: transparent;
    border: 0px;
    font-size: 18pt;
    padding: 5px 10px; /* Add some padding to buttons */
  }

  .MainPanel button:hover {
    color: red;
    -webkit-text-stroke: 0.5px black;
    font-weight: bold;
  }

  body {
    margin-top: 40px;
  }
</style>