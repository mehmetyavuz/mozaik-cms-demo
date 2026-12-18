import {createRouter, createWebHistory} from 'vue-router'
import {useUserStore} from '@/stores/userStore.js'
import {setPageTitle} from '@/lang/i18n'

const withPrefix = (prefix, routess) =>
    routess.map((route) => {
        route.path = prefix + route.path
        return route
    })

const routes = [
    {path: '/login', redirect: '/'},
    {
        path: '/', name: 'login',
        component: () => import('@/views/Login.vue')
    },
    ...withPrefix('/icerik/', [
        {
            path: 'liste', name: 'content-list', meta: {titleKey: 'nav.contents'},
            component: () => import('@/views/admin/Content/List.vue'),
            props: true
        },
        {
            path: 'duzenle/:id', name: 'content-edit', meta: {tabKey: 'content.edit'},
            component: () => import('@/views/admin/Content/Edit.vue'),
            props: true
        },
        {
            path: 'olustur', name: 'content-create', meta: {tabKey: 'content.create'},
            component: () => import('@/views/admin/Content/Create.vue'),
        }
    ]),
    ...withPrefix('/menu/', [
        {
            path: 'liste', name: 'menu-list', meta: {titleKey: 'nav.menu'},
            component: () => import('@/views/admin/Menu/List.vue')
        },
        {
            path: 'duzenle', name: 'menu-edit', meta: {tabKey: 'menu.edit'},
            component: () => import('@/views/admin/Menu/Edit.vue'),
        },
        {
            path: 'olustur', name: 'menu-create', meta: {tabKey: 'menu.create'},
            component: () => import('@/views/admin/Menu/Create.vue'),
        }
    ]),
    ...withPrefix('/slayt/', [
        {
            path: 'liste', name: 'slider-list', meta: {titleKey: 'nav.sliders'},
            component: () => import('@/views/admin/Slider/List.vue'),
            props: true
        },
        {
            path: 'duzenle', name: 'slider-edit', meta: {tabKey: 'slider.edit'},
            component: () => import('@/views/admin/Slider/Edit.vue'),
        },
        {
            path: 'olustur', name: 'slider-create', meta: {tabKey: 'slider.create'},
            component: () => import('@/views/admin/Slider/Create.vue'),
        }
    ]),
    ...withPrefix('/kampanya/', [
        {
            path: 'liste', name: 'campaign-list', meta: {titleKey: 'nav.campaigns'},
            component: () => import('@/views/admin/Campaign/List.vue'),
            props: true
        },
        {
            path: 'duzenle', name: 'campaign-edit', meta: {tabKey: 'campaign.edit'},
            component: () => import('@/views/admin/Campaign/Edit.vue'),
        },
        {
            path: 'olustur', name: 'campaign-create', meta: {tabKey: 'campaign.create'},
            component: () => import('@/views/admin/Campaign/Create.vue'),
        }
    ]),
    ...withPrefix('/yayin/', [
        {
            path: 'liste', name: 'publication-list', meta: {titleKey: 'nav.publications'},
            component: () => import('@/views/admin/Publication/List.vue'),
            props: true
        },
        {
            path: 'duzenle', name: 'publication-edit', meta: {tabKey: 'publication.edit'},
            component: () => import('@/views/admin/Publication/Edit.vue'),
        },
        {
            path: 'olustur', name: 'publication-create', meta: {tabKey: 'publication.create'},
            component: () => import('@/views/admin/Publication/Create.vue'),
        }
    ]),
    ...withPrefix('/servis/', [
        {
            path: 'liste', name: 'service-list', meta: {titleKey: 'nav.services'},
            component: () => import('@/views/admin/Service/List.vue'),
            props: true
        },
        {
            path: 'duzenle', name: 'service-edit', meta: {tabKey: 'service.edit'},
            component: () => import('@/views/admin/Service/Edit.vue'),
        },
        {
            path: 'olustur', name: 'service-create', meta: {tabKey: 'service.create'},
            component: () => import('@/views/admin/Service/Create.vue'),
        }
    ]),
    ...withPrefix('/sayilar/', [
        {
            path: 'liste', name: 'number-list', meta: {titleKey: 'nav.numbers'},
            component: () => import('@/views/admin/Number/List.vue'),
            props: true
        },
        {
            path: 'duzenle', name: 'number-edit', meta: {tabKey: 'number.edit'},
            component: () => import('@/views/admin/Number/CreateEdit.vue'),
        },
        {
            path: 'olustur', name: 'number-create', meta: {tabKey: 'number.create'},
            component: () => import('@/views/admin/Number/CreateEdit.vue'),
        }
    ]),
    {
        path: '/ayarlar', name: 'settings', meta: {titleKey: 'nav.settings'},
        component: () => import('@/views/admin/Settings.vue')
    },
    {
        path: '/:pathMatch(.*)*', name: 'not-found', meta: {tabKey: 'notFound.heading'},
        component: () => import('@/views/NotFound.vue')
    }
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
    // icerik listesi sayfasına yönlendir
    if (userStore.user && to.name === 'login') {
        next({name: 'content-list'})
        return
    }

    if (!userStore.user) {
        if (to.name !== 'login') {
            next({name: 'login'})
        } else {
            next()
        }
    } else {
        next()
    }
})

// Sekme başlığı: liste sayfalarında sayfa başlığı (titleKey), form sayfalarında tabKey
router.afterEach(to => setPageTitle(to.meta.titleKey || to.meta.tabKey))

export default router