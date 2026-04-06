import { compile, createApp } from 'vue'
import App from './App.vue'
import Catalog from './views/MainCatalog.vue'
import Reservation from './views/TableReservation.vue'
// import List from './views/List.vue'
// import Profile from './views/UserProfile.vue'
import VueCookies from 'vue-cookies';
// import router from './router'
import { createRouter, createWebHistory } from 'vue-router';

const routes = [
    { path: '/', redirect: "/Catalog"},
    { path: '/Catalog', component: Catalog},
    { path: '/TableReservation', component: Reservation}
];

const router = createRouter({
    history: createWebHistory(),
    routes
})

const app = createApp(App)
app.use(VueCookies)
app.use(router).mount('#app')