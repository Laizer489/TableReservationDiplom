vue
<script setup>
import { inject, onMounted, ref } from 'vue';
import Modal_Authoriztion from '../Components/mondal_windows/Modal_Authoriztion.vue';
import Modal_Registration from '../Components/mondal_windows/Modal_Registration.vue'; 
import { VueCookies } from 'vue-cookies'
import { user_model } from '../Models/user_model';
import { RouterLink, useRoute, useRouter } from 'vue-router';


onMounted(() => {   
    const $cookies = inject<VueCookies>('$cookies');
});
</script>

<script>
  const router = useRouter();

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
      components: { Modal_Authoriztion, Modal_Registration }, 
      data(){
        return {
          user: user_model,
          modalVisible: false,
          showRegistration: false,
        }
      },
      methods: {
        toggleModal() {
          if (!this.$cookies.get("user_id")){

            if (this,this.showRegistration != true){
              this.modalVisible = true;
            }
            else {
              this.showRegistration = true;
            }
            this.showRegistration = false; 
          }
          else {
            this.$router.push('/Profile')
          }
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
        },

        toggleRegistration() {
            // this.showRegistration = true;
            this.modalVisible = false;
            this.$router.push('/RegistrationPage')
        }

      }
  }
</script>

<template>
  <div class="page-wrapper">
    <header class="NavPanel">
      <div class="MainPanel">
        <RouterLink to="/Catalog">Меню</RouterLink>
        <RouterLink to="/TableReservation">Столы</RouterLink>
        <img alt="Restaurant Logo" src="../Resources/imgs/logo.png">
        <RouterLink to="">О ресторане</RouterLink>
        <RouterLink to="AdminPage">Работа</RouterLink>
      </div>
      <button id="profile-icon" @click="toggleModal()" title="Авторизироваться"></button>

      <Modal_Authoriztion
              :show="modalVisible && !showRegistration"
              @close="modalVisible = false"
              @success="handleSuccess"
              @register="toggleRegistration" />
      <RegistrationModal
                :show="modalVisible && showRegistration"
                @close="modalVisible = false" />
    </header>

    <div class="content">
      <RouterView class="RouterView"/>
    </div>

    <footer class="footer">
      <p>&copy; 2023 Название Ресторана. Все права защищены.</p>
    </footer>
  </div>
</template>

<style scoped>
  .page-wrapper {
  display: flex;
  flex-direction: column;
  min-height: 100vh; 
  background-color: #f8f9fa; 
}

/* Header/NavPanel */
.NavPanel {
  background-color: #ffffff; 
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.05);
  padding-bottom: 15px;
  position: sticky; 
  top: 0;
  z-index: 1000;
}

.MainPanel {
  background-color: #f8f9fa; 
  height: 60px; 
  display: flex;
  flex-direction: row;
  padding: 0 20px;
  justify-content: center;
  align-items: center;
  width: 100%;
}

.MainPanel a {
  background-color: transparent;
  border: none;
  font-size: 1.1em; 
  font-weight: 500; 
  padding: 8px 15px;
  margin: 0 15px;
  text-decoration: none;
  color: #343a40;
  transition: color 0.3s ease, -webkit-text-stroke 0.3s ease; /* Плавные переходы */
  position: relative;
}

.MainPanel a::after {
  content: '';
  position: absolute;
  bottom: 0;
  left: 0;
  width: 0%;
  height: 2px;
  background-color: #007bff; 
  transition: width 0.3s ease;
}

.MainPanel a:hover {
  color: #007bff;
  -webkit-text-stroke: none; 
  font-weight: bold; 
}

.MainPanel a:hover::after {
  width: 100%;
}

.MainPanel img {
  margin: 0 20px; 
  height: 50px; 
  object-fit: contain;
}

#profile-icon {
  background-image: url('../Resources/imgs/profile-icon.png');
  background-size: contain;
  background-repeat: no-repeat;
  background-position: center;
  width: 40px;
  height: 40px;
  border: none;
  background-color: transparent;
  cursor: pointer;
  margin-left: auto;
  margin-right: 20px;
  transition: transform 0.3s ease;
}

#profile-icon:hover {
  transform: scale(1.1); 
}

.NavPanel p {
  text-align: center;
  margin-top: 10px;
  color: #6c757d; 
  font-size: 0.9em;
}

/* Content Area */
.content {
  flex-grow: 1; 
  padding: 20px; 
  max-width: 1200px;
  margin: 20px auto;
  width: 100%;
}

.RouterView {
  width: 100%;
}


.footer {
  background-color: #343a40; 
  color: white;
  padding: 20px;
  text-align: center;
  margin-top: auto;
}
</style>