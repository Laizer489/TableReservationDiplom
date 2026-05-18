<script setup>
import { ref, onMounted } from 'vue';
import axios from 'axios';

// Reactive state
const users = ref([]);
const roles = ref([]);
const newUserName = ref('');
const newUserSurname = ref('');
const newUserPatronymic = ref('');
const newUserPhoneNumber = ref('');
const newUserEmail = ref('');
const newUserPassword = ref('');
const selectedRoleId = ref('');

// API Base URL (Good practice to keep this in a constant or env variable)
const API_BASE = 'https://localhost:7212/api';

// Fetching data
const fetchUsers = async () => {
  try {
    const response = await axios.get(`${API_BASE}/User/Получить пользователей`);
    users.value = response.data;
  } catch (error) {
    console.error('Error fetching users:', error);
  }
};

const fetchRoles = async () => {
  try {
    const response = await axios.get(`${API_BASE}/TableReservationMain/Получить роли`);
    roles.value = response.data;
  } catch (error) {
    console.error('Error fetching roles:', error);
  }
};

// Adding a user
const addUser = async () => {
  // Validation check
  if (newUserName.value && newUserSurname.value && newUserEmail.value && newUserPassword.value && selectedRoleId.value) {
    try {
      await axios.post(`${API_BASE}/User/Новый пользователь`, {
        name: newUserName.value,
        surname: newUserSurname.value,
        patronymic: newUserPatronymic.value,
        phone: newUserPhoneNumber.value,
        email: newUserEmail.value,
        password: newUserPassword.value,
        roleId: selectedRoleId.value
      });
      
      // Refresh list and clear form after success
      await fetchUsers();
      clearUserForm();
    } catch (error) {
      console.error('Error adding User:', error);
      alert('Ошибка при добавлении пользователя');
    }
  } else {
    alert('Пожалуйста, заполните все обязательные поля');
  }
};

const toggleUserStatus = async (userId, userStatus) => {
  const mes = ref('')
  if (userStatus == 'Активен'){
    mes.value = 'Вы уверены, что хотите заблокировать этого пользователя?'
  }
  else {
    mes.value = 'Вы уверены, что хотите разблокировать этого пользователя?'
  }
  if (confirm(mes.value)) {
    try {
      await axios.delete(`${API_BASE}/User/Удалить пользователя?id=${userId}`);
      await fetchUsers();
    } catch (error) {
      console.error('Error toggling User:', error);
    }
  }
};

// Helper to get role name for display
const getRoleName = (roleId) => {
  const role = roles.value.find((r) => r.RoleId === roleId);
  return role ? role.RoleName : "Неизвестный";
};

// Reset form fields
const clearUserForm = () => {
  newUserName.value = '';
  newUserSurname.value = '';
  newUserPatronymic.value = '';
  newUserPhoneNumber.value = '';
  newUserEmail.value = '';
  newUserPassword.value = '';
  selectedRoleId.value = '';
};

onMounted(() => {
  fetchUsers();
  fetchRoles();
});
</script>

<template>
  <div class="user-section">
    <h2>Менеджер пользователей</h2>

    <div class="add-user-form-container">
      <h3>Добавить пользователя</h3>
      <div class="add-user-form">
        <label>Имя:</label>
        <input type="text" v-model="newUserName">

        <label>Фамилия:</label>
        <input type="text" v-model="newUserSurname">

        <label>Отчество:</label>
        <input type="text" v-model="newUserPatronymic">

        <label>Номер телефона:</label>
        <input type="tel" v-model="newUserPhoneNumber">

        <label>Адрес электронной почты:</label>
        <input type="email" v-model="newUserEmail">

        <label>Пароль:</label>
        <input type="password" v-model="newUserPassword">

        <label>Роль:</label>
        <select v-model="selectedRoleId">
          <option disabled value="">Выберите роль</option>
          <option v-for="role in roles" :key="role.RoleId" :value="role.RoleId">
            {{ role.RoleName }}
          </option>
        </select>

        <button @click="addUser">Добавить пользователя</button>
      </div>
    </div>

    <div class="existing-users-list">
      <h3>Существующие пользователи</h3>
      <ul>
        <li v-for="user in users" :key="user.UserId">
          <span :class="{ 'text-inactive': user.UserStatus === 'Не активен' }">
            {{ user.UserName }} {{ user.UserSurname }} 
            <small>({{ user.UserStatus }})</small> 
            | Почта: {{ user.UserMail }} | Роль: {{ getRoleName(user.UserRoleId) }}
          </span>
          
          <!-- The button text is dynamic based on the user status -->
          <button @click="toggleUserStatus(user.UserId, user.UserStatus)" class="status-btn">
            {{ user.UserStatus === 'Активен' ? 'Заблокировать' : 'Разблокировать' }}
          </button>
        </li>
      </ul>
    </div>
  </div>
</template>

<style scoped>
h2 {
  text-align: center;
  margin-bottom: 25px;
  color: #444;
}

.user-section {
  margin-bottom: 30px;
  padding: 20px;
  border: 1px solid #ddd;
  border-radius: 8px;
  background-color: #fff;
}

.user-section h3 {
  margin-top: 0;
  margin-bottom: 20px;
  color: #555;
  border-bottom: 1px solid #eee;
  padding-bottom: 10px;
}

.add-user-form {
  display: grid;
  grid-template-columns: auto 1fr;
  gap: 15px;
  align-items: center;
  margin-bottom: 30px;
}

.add-user-form label {
  font-weight: bold;
  color: #666;
  text-align: right;
  padding-right: 10px;
}

.add-user-form input[type="text"],
.add-user-form input[type="number"],
.add-user-form input[type="email"],
.add-user-form input[type="tel"],
.add-user-form input[type="password"] {
  padding: 10px;
  border: 1px solid #ccc;
  border-radius: 4px;
  width: 95%;
}
.add-user-form select {
  padding: 10px;
  border: 1px solid #ccc;
  border-radius: 4px;
  width: 99%;
}

.add-user-form button {
  grid-column: 1 / -1;
  margin-top: 10px;
  padding: 12px 25px;
  background-color: #28a745;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 16px;
  transition: background-color 0.3s ease;
}

.add-user-form button:hover {
  background-color: #218838;
}

.existing-users-list ul {
  list-style: none;
  padding: 0;
}

.existing-users-list li {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 12px;
  margin-bottom: 8px;
  border: 1px solid #eee;
  border-radius: 4px;
  background-color: #fdfdfd;
  transition: box-shadow 0.2s ease;
  
}

.existing-users-list li:hover {
  box-shadow: 0 2px 5px rgba(0,0,0,0.05);
}

.existing-users-list li span {
  flex-grow: 1;
  margin-right: 15px;
  color: #333;
}

.existing-users-list button {
  padding: 8px 15px;
  background-color: #dc3545;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  transition: background-color 0.3s ease;
  flex-shrink: 0;
}

.existing-users-list button:hover {
  background-color: #c82333;
}

.text-inactive {
  color: #dc3545;
  font-style: italic;
}

.status-btn {
  padding: 8px 15px;
  background-color: #6c757d; /* Gray color for "Toggle" action */
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  transition: background-color 0.3s ease;
  flex-shrink: 0;
}

.status-btn:hover {
  background-color: #5a6268;
}

</style>