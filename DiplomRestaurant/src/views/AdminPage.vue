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
    <h1>Restaurant Table Reservation - Admin Panel</h1>

    <!-- Navigation Buttons -->
    <router-link to="/AdminPage/TableManagement">Table Management</router-link>
    <router-link to="/AdminPage/ReservationManagement">Reservation Management</router-link>
    <router-link to="/AdminPage/MenuManagement">Menu Management</router-link>
    <router-link to="/AdminPage/UserManagement">Staff Management</router-link>

    <!-- Content area - where each subpage will render -->
    <router-view></router-view>
  </div>
</template>


<style>
    a {
    margin: 5px;
    }

    h1 {
    text-align: center;
    }
</style>