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
      const roles = ref([]); // To hold list of roles from API
    export default {
  name: 'UserManagement',
  data() {
    onMounted(() => {
      this.fetchUsers();
      this.fetchRoles();
    });
  },
  methods:{

    // Fetch all existing users from the API
    fetchUsers() {
      axios.get('https://localhost:7212/api/TableReservationMain/Получить пользователей') // Replace with your actual endpoint
      .then(response => {
        users.value = response.data;
      })
      .catch(error => console.error('Error fetching users:', error));
    },
    
    // Fetch available Roles from the API
    fetchRoles() {
      axios.get('https://localhost:7212/api/TableReservationMain/Получить роли') // Replace with your actual endpoint for roles
      .then(response => {
          roles.value = response.data;
        })
        .catch(error => console.error('Error fetching roles:', error));
      },
      
      // Add a new user to the database via API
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
            this.fetchUsers();  // Refresh table list after adding successfully
            this.clearUserForm();   // Clear form inputs
          })
          .catch(error => console.error('Error adding User:', error));
        }
      },
      
      // Delete a user via API
      deleteUser(userId) {
        axios.delete(`https://localhost:7212/api/TableReservationMain/Удалить пользователя?id=${userId}`) // Replace with your actual endpoint
        .then(() => {
          this.fetchUsers(); // Refresh user list after deleting
        })
        .catch(error => console.error('Error deleting User:', error));
      },
      
      // Helper function to get role name by ID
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
  <div>
    <h2>User Management</h2>

    <!-- Add New User -->
    <h3>Add New User</h3>
    <label for="name">Name:</label>
    <input type="text" id="name" v-model="newUserName">

    <label for="surname">Surname:</label>
    <input type="text" id="surname" v-model="newUserSurname">

    <label for="patronomic">Patronymic:</label>
    <input type="text" id="patronomic" v-model="newUserPatronymic">

    <label for="phoneNumber">Phone Number:</label>
    <input type="tel" id="phoneNumber" v-model="newUserPhoneNumber">

    <label for="email">Email:</label>
    <input type="email" id="email" v-model="newUserEmail">

    <label for="password">Password:</label>
    <input type="password" id="password" v-model="newUserPassword">

    <label for="roleId">Role ID:</label>
    <select id="roleId" v-model="selectedRoleId">
      <option :value="role.RoleId" v-for="role in roles" :key="role.RoleId">{{ role.RoleName }}</option>
    </select>

    <button @click="addUser">Add User</button>

    <!-- Existing Users List -->
    <h3>Existing Users</h3>
    <ul>
      <li v-for="user in users" :key="user.userId">
        {{ user.UserName }} {{ user.UserSurname }}, Email: {{ user.UserMail }}, Role: {{ getRoleName(user.UserRoleId) }}
        <button @click="deleteUser(user.UserId)">Delete</button>
      </li>
    </ul>
  </div>
</template>

<style scoped>
ul {
  list-style: none;
  padding: 0;
}
li {
  margin-bottom: 5px;
}
button{
  margin-left: 10px;
}
</style>