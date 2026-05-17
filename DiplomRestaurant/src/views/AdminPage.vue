<script setup>
import { ref, inject, onMounted } from 'vue';
import { useRouter } from 'vue-router';
import { VueCookies } from 'vue-cookies';
import { user_model } from '../../Models/user_model';

const $cookies = inject('$cookies');
const router = useRouter();

const user = user_model;
const isAdmin = ref(false);

onMounted(() => {
    const role = $cookies.get('user_role');
    
    if (role !== '3') {
        router.push('/Catalog');
    } else {
        isAdmin.value = true;
    }
});

// If you need to use functions in the template, they are accessible here
const navigateTo = (path) => {
    router.push(path);
};
</script>

<template>
  <div class="admin-layout">
    <!-- Sidebar Navigation -->
    <nav class="admin-sidebar">
      <div class="sidebar-header">
        <h3>Панель Администратора</h3>
      </div>
      <div class="sidebar-links">
        <router-link to="/AdminPage/TableManagement">Менеджер столов</router-link>
        <router-link to="/AdminPage/ReservationManagement">Менеджер брони</router-link>
        <router-link to="/AdminPage/MenuManagement">Менеджер меню</router-link>
        <router-link to="/AdminPage/UserManagement">Менеджер пользователей</router-link>
      </div>
    </nav>

    <!-- Main Content Area -->
    <main class="admin-content">
      <div class="content-wrapper">
        <router-view></router-view>
      </div>
    </main>
  </div>
</template>

<style scoped>
/* The main container takes the full height of the screen */
.admin-layout {
  display: flex;
  min-height: 100vh; /* Full viewport height */
  background-color: #f0f2f5;
}

/* Sidebar Styling */
.admin-sidebar {
  width: 250px; /* Fixed width for the sidebar */
  background-color: #343a40; /* Dark professional color */
  color: white;
  display: flex;
  flex-direction: column;
  border-right: 1px solid #dee2e6;
  transition: all 0.3s;
}

.sidebar-header {
  padding: 20px;
  text-align: center;
  background-color: #212529;
  font-weight: bold;
  font-size: 1.2rem;
}

.sidebar-links {
  display: flex;
  flex-direction: column; /* Makes the links stack vertically */
  padding: 10px 0;
}

/* Link styling inside the sidebar */
.sidebar-links a {
  padding: 15px 20px;
  text-decoration: none;
  color: #c2c7d6;
  border-bottom: 1px solid #495057;
  transition: all 0.2s ease;
}

.sidebar-links a:hover {
  background-color: #495057;
  color: white;
}

/* Highlight the active route */
.sidebar-links a.router-link-active {
  background-color: #007bff;
  color: white;
  font-weight: bold;
}

/* Main Content Area */
.admin-content {
  flex-grow: 1; /* Takes up all remaining space to the right */
  padding: 20px;
  overflow-y: auto; /* Allows content to scroll if it's long */
}

.content-wrapper {
  background-color: white;
  padding: 20px;
  border-radius: 8px;
  box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
  min-height: 80vh;
}

/* Responsive: If screen is small, move sidebar to top */
@media (max-width: 768px) {
  .admin-layout {
    flex-direction: column;
  }
  .admin-sidebar {
    width: 100%;
    height: auto;
  }
  .sidebar-links {
    flex-direction: row;
    justify-content: center;
    flex-wrap: wrap;
  }
}
</style>