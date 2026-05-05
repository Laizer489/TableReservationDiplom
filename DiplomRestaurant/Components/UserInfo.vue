<script>
export default {
  name: 'UserInfo',
  props: {
    userData: {
      type: Object,
      required: true
    }
  }
};
</script>

<template>
    <div v-if="userData" class="user-info-card">
    <h3>Личные данные</h3>
    <p><strong>Имя:</strong> {{ userData.UserName }}</p>
    <p><strong>Фамилия:</strong> {{ userData.UserSurname }}</p>
    <p><strong>Отчество:</strong> {{ userData.UserPatronomic }}</p>
    <p><strong>Телефон:</strong> {{ userData.UserPhone }}</p>
    <p><strong>Email:</strong> {{ userData.UserMail }}</p>
    <!-- Пароль отображать не рекомендуется -->
  </div>
  <div v-else>
    <p>Данные пользователя не загружены.</p>
  </div>
</template>

<style scoped>
.user-info-card {
  border: 1px solid #ccc;
  padding: 15px;
  margin-bottom: 20px;
  border-radius: 5px;
}
h3 {
  margin-top: 0;
  margin-bottom: 10px;
}
p {
  margin-bottom: 8px;
}
</style>