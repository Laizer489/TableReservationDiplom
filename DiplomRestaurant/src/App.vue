<script setup>
import { inject, ref, onMounted } from 'vue';
import { useRouter, RouterLink, RouterView, useRoute } from 'vue-router';
import { VueCookies } from 'vue-cookies';
import Modal_Authoriztion from '../Components/mondal_windows/Modal_Authoriztion.vue';
import Modal_Registration from '../Components/mondal_windows/Modal_Registration.vue';
import { user_model } from '../Models/user_model';

// Inject cookies from the global properties
const cookies = inject<VueCookies>('$cookies');
const router = useRouter();
const route = useRoute();

// Reactive State
const modalVisible = ref(false);
const showRegistration = ref(false);
const user = ref(user_model);

/**
 * Handles successful login
 * @param {Object} data - The user data returned from API
 */
const handleSuccess = (data) => {
  console.log("Login successful for:", data.UserName);
  modalVisible.value = false;
  setUserCookie(data);
  alert("Добро пожаловать, " + data.UserName);
};

/**
 * Sets user information in browser cookies
 */
const setUserCookie = (customer) => {
  $cookies.set("user_id", customer.UserId, '30d');
  $cookies.set("user_name", customer.UserName, '30d');
  $cookies.set("user_phone", customer.UserPhone, '30d');
  $cookies.set("user_role", customer.UserRoleId, '30d');
  $cookies.set("user_surname", customer.UserSurname, '30d');
  $cookies.set("user_patronomic", customer.UserPatronomic, '30d');
  $cookies.set("user_email", customer.UserMail, '30d');
};

/**
 * Triggered when clicking the profile icon
 */
const toggleModal = () => {
  if (!$cookies.get("user_id")) {
    // If user is not logged in, show the login modal
    modalVisible.value = true;
  } else {
    // If user is already logged in, redirect to Profile
    router.push('/Profile');
  }
  // Reset registration toggle whenever modal opens
  showRegistration.value = false;
};

/**
 * Redirects to Registration Page
 */
const toggleRegistration = () => {
  showRegistration.value = true;
};

const closeModal = () => {
  modalVisible.value = false;
  showRegistration.value = false;
};
</script>

<template>
  <div class="page-wrapper">
    <header class="NavPanel">
      <div class="MainPanel">
        <RouterLink to="/Catalog">Меню</RouterLink>
        <RouterLink to="/TableReservation">Столы</RouterLink>
        <img alt="Restaurant Logo" src="../Resources/imgs/logo.png">
        <RouterLink to="">О ресторане</RouterLink>
        <RouterLink to="/AdminPage">Работа</RouterLink>
      </div>
      
      <!-- Profile Icon -->
      <button 
        id="profile-icon" 
        @click="toggleModal" 
        title="Авторизироваться"
      ></button>

      <!-- Auth Modal -->
      <Modal_Authoriztion
        :show="modalVisible && !showRegistration"
        @close="closeModal"
        @success="handleSuccess"
        @register="toggleRegistration" 
      />

      <!-- Registration Modal (If you decide to use it as a modal instead of a page) -->
      <Modal_Registration
        :show="modalVisible && showRegistration"
        @close="closeModal" 
      />
    </header>

    <main class="content">
      <RouterView class="RouterView" />
    </main>

    <footer class="footer">
      <p>&copy; 2023 Название Ресторана. Все права защищены.</p>
    </footer>
  </div>
</template>

<style scoped>
/* Your CSS remains largely the same, I've just cleaned up the structure */
.page-wrapper {
  display: flex;
  flex-direction: column;
  min-height: 100vh; 
  background-color: #f8f9fa; 
}

.NavPanel {
  background-color: #ffffff; 
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.05);
  padding-bottom: 15px;
  position: sticky; 
  top: 0;
  z-index: 1000;
  display: flex;
  justify-content: flex-end; /* Aligns profile icon to the right */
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
  transition: color 0.3s ease, -webkit-text-stroke 0.3s ease;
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
  height: 500px; /* Adjust as needed */
  max-height: 50px;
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

.content {
  flex-grow: 1; 
  padding: 20px; 
  max-width: 1200px;
  margin: 20px auto;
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