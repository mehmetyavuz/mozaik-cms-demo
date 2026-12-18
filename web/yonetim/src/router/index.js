import { createRouter, createWebHistory } from 'vue-router'
import { useUserStore } from '@/stores/userStore.js'
import Login from '@/views/Login.vue'
import {setPageTitle} from '@/lang/i18n'

const routes = [
    {path: '/', redirect: 'sites'},
    {path: '/login', name: 'login', component: Login},
    {
        path: "/sites", name: "sites", meta: {titleKey: 'nav.sites'},
        component: () => import("@/views/Sites.vue")
    },
    {
        path: "/people", name: "people", meta: {titleKey: 'nav.users'},
        component: () => import("@/views/People.vue")
    },
    {path: '/:pathMatch(.*)*', name: 'not-found', meta: {tabKey: 'notFound.heading'}, component: () => import("@/views/NotFound.vue")}
]

const router = createRouter({
    // https://router.vuejs.org/guide/essentials/history-mode.html#html5-mode
    // https://router.vuejs.org/guide/essentials/history-mode.html#nginx
    // proje publish edildiğinde route yapısının düzgün çalışması için
    // sunucuda yapılması gereken ayarlar yukarıda verilmiştir.
    history: createWebHistory(import.meta.env.BASE_URL),
    linkActiveClass: 'active',
    routes
})

router.beforeEach((to, from, next) => {

    const userStore = useUserStore()

    // oturum açılmışsa ve login sayfası açılmak isteniyorsa
    // siteler sayfasına yönlendir
    if (userStore.user && to.name === 'login') {
        next({ name: 'sites' })
        return
    }

    if (!userStore.user) {
        if (to.name !== 'login') {
            next({ name: "login" })
        }
        else { 
            next() 
        }
    } else {
        next()
    }
})

// Sekme başlığı: liste sayfalarında sayfa başlığı (titleKey), form sayfalarında tabKey
router.afterEach(to => setPageTitle(to.meta.titleKey || to.meta.tabKey))

export default router