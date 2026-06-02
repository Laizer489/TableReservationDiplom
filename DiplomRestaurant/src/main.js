import { compile, createApp } from 'vue'
import App from './App.vue'
import Catalog from './views/MainCatalog.vue'
import Reservation from './views/TableReservation.vue'
import AdminPage from './views/AdminPage.vue'
// import Profile from './views/UserProfile.vue'
import VueCookies from 'vue-cookies';
// import router from './router'
import UserProfile from './views/UserProfile.vue'
import RegistrationPage from '../Components/mondal_windows/Modal_Registration.vue'
import { createRouter, createWebHistory } from 'vue-router';
import TableManagement from './views/TableManagement.vue'
import UserManagement from './views/UserManagement.vue'
import MenuManagement from './views/MenuManagement.vue'
import ReservationManagement from './views/ReservationManagement.vue'
import TableAnalytics from './views/TableAnalytics.vue'
import DishAnalytics from './views/DishAnalytics.vue'

const routes = [
    { path: '/', redirect: "/Catalog"},
    { path: '/Catalog', component: Catalog},
    { path: '/TableReservation', component: Reservation},
    { path: '/AdminPage', component: AdminPage, children: [
        { path: '/AdminPage/TableManagement', component: TableManagement},
        { path: '/AdminPage/UserManagement', component: UserManagement},
        { path: '/AdminPage/MenuManagement', component: MenuManagement},
        { path: '/AdminPage/ReservationManagement', component: ReservationManagement},
        { path: '/AdminPage/TableAnalytics', component: TableAnalytics},
        { path: '/AdminPage/DishAnalytics', component: DishAnalytics}
    ]},
    { path: '/RegistrationPage', component: RegistrationPage},
    { path: '/Profile', component: UserProfile}
];

const router = createRouter({
    history: createWebHistory(),
    routes
})

const app = createApp(App)
app.use(VueCookies)
app.use(router).mount('#app')