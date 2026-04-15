<script setup>
import { ref, onMounted } from 'vue';
import axios from 'axios';
</script>

<script>
      const users = ref([]);
      const newUserName = ref('');
      const newUserSurname = ref('');
      const newUserPatronymic = ref('');
      const newUserPhoneNumber = ref('');
      const newUserEmail = ref('');
      const newUserPassword = ref('');
      const selectedRoleId = ref();
      const roles = ref([]);
    export default {
  name: 'UserManagement',
  data() {
    onMounted(() => {
      this.fetchUsers();
      this.fetchRoles();
    });
  },
  methods:{

    fetchUsers() {
      axios.get('https://localhost:7212/api/TableReservationMain/Получить пользователей')
      .then(response => {
        users.value = response.data;
      })
      .catch(error => console.error('Error fetching users:', error));
    },
    
    fetchRoles() {
      axios.get('https://localhost:7212/api/TableReservationMain/Получить роли')
      .then(response => {
          roles.value = response.data;
        })
        .catch(error => console.error('Error fetching roles:', error));
      },
      
      addUser() {
        if (newUserName.value && newUserSurname.value && newUserEmail.value && newUserPassword.value && selectedRoleId.value) {
          axios.post('https://localhost:7212/api/TableReservationMain/Новый пользователь', { 
            name: newUserName.value,
            surname: newUserSurname.value,
            patronomic: newUserPatronymic.value,
            phone: newUserPhoneNumber.value,
            email: newUserEmail.value,
            password: newUserPassword.value,
            roleId: selectedRoleId.value
          })
          .then(() => {
            this.fetchUsers();
            this.clearUserForm(); 
          })
          .catch(error => console.error('Error adding User:', error));
        }
      },
      
      deleteUser(userId) {
        axios.delete(`https://localhost:7212/api/TableReservationMain/Удалить пользователя?id=${userId}`) 
        .then(() => {
          this.fetchUsers();
        })
        .catch(error => console.error('Error deleting User:', error));
      },
      
      getRoleName(roleId){
        const role = roles.value.find((r) => r.RoleId === roleId);
        return role ? role.RoleName : "Unknown";
      },
      
      clearUserForm(){
        newUserName.value = '';
        newUserSurname.value = '';
        newUserPatronymic.value = '';
        newUserPhoneNumber.value = '';
        newUserEmail.value = '';
        newUserPassword.value = '';
        selectedRoleId.value = undefined;
      }
    }
  };
</script>

<template>
  <div class="user-section">
    <h2>Менеджер пользователей</h2>

    <h3>Добавить пользователя</h3>
    <div class="add-user-form">
      <label for="name">Имя:</label>
      <input type="text" id="name" v-model="newUserName">

      <label for="surname">Фамилия:</label>
      <input type="text" id="surname" v-model="newUserSurname">

      <label for="patronymic">Отчество:</label>
      <input type="text" id="patronymic" v-model="newUserPatronymic">

      <label for="phoneNumber">Номер телефона:</label>
      <input type="tel" id="phoneNumber" v-model="newUserPhoneNumber">

      <label for="email">Адрес электронной почты:</label>
      <input type="email" id="email" v-model="newUserEmail">

      <label for="password">Пароль:</label>
      <input type="password" id="password" v-model="newUserPassword">

      <label for="roleId">Роль:</label>
      <select id="roleId" v-model="selectedRoleId">
        <option disabled value="">Выберите роль</option>
        <option :value="role.RoleId" v-for="role in roles" :key="role.RoleId">{{ role.RoleName }}</option>
      </select>

      <button @click="addUser">Добавить пользователя</button>
    </div>

    <div class="existing-users-list">
      <h3>Существующие пользователи</h3>
      <ul>
        <li v-for="user in users" :key="user.userId">
          <span>
            {{ user.UserName }} {{ user.UserSurname }}, Почта: {{ user.UserMail }}, Роль: {{ getRoleName(user.UserRoleId) }}
          </span>
          <button @click="deleteUser(user.UserId)">Удалить</button>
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
.add-user-form input[type="password"],
.add-user-form select {
  padding: 10px;
  border: 1px solid #ccc;
  border-radius: 4px;
  width: 100%;
}

.add-user-form button {
  grid-column: 1 / -1;
  margin-top: 10px;
  padding: 12px 25px;
  background-color: #007bff;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 16px;
  transition: background-color 0.3s ease;
}

.add-user-form button:hover {
  background-color: #0056b3;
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
</style>