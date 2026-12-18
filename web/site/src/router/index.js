import {createRouter, createWebHistory} from 'vue-router'
import {useSiteStore} from '@/stores/site';
import {HTTP} from '@/helpers/http-common';
import i18n from '@/lang/i18n';
import {resolveDomain} from '@/helpers/site';
import {applyTheme} from '@/helpers/theme';
import {preferredLocale} from '@/helpers/locale';
import {hasSubdomain, loadPlatform, tenantUrl} from '@/helpers/platform';
import Home from '@/views/Home.vue'

const isDemo = import.meta.env.VITE_DEMO === 'true'

const withPrefix = (prefix, routess) =>
    routess.map((route) => {
        route.path = prefix + route.path
        return route
    })

const routes = [
    // Demo kurulumunda kök adres platformun karşılama sayfasıdır; tek kiracılı kurulumda siteye yönlenir.
    isDemo
        ? {path: '/', name: 'landing', component: () => import('@/views/Landing.vue')}
        : {path: '/', redirect: () => '/' + preferredLocale()},
    ...withPrefix('/:lang/', [
        {path: '', name: 'home', component: Home},
        {
            path: 'iletisim', name: 'contact',
            component: () => import('@/views/Contact.vue')
        },
        {
            path: 'icerik/:slug', name: 'content',
            component: () => import('@/views/Content.vue'),
        },
        {
            path: 'liste/:category', name: 'content-list',
            component: () => import('@/views/ContentList.vue'),
            props: true
        },
        {
            path: 'ara/:query', name: 'search',
            component: () => import('@/views/Search.vue'),
            props: true
        }
    ]),
    {path: '/:pathMatch(.*)*', name: 'notFound', component: () => import('@/views/NotFound.vue')}
]

const router = createRouter({
    // Geçmiş (history) modu: sunucu, bilinmeyen adreslerde index.html döndürmelidir.
    history: createWebHistory(),
    linkActiveClass: 'active',
    scrollBehavior: () => ({top: 0}),
    routes
})

let platformReady = null

router.beforeEach(async (to) => {
    // Adres düzeni (alt alan adı mı, ?site= mi) ilk gezinmede API'den öğrenilir.
    const platform = await (platformReady || (platformReady = loadPlatform()))

    if (to.name === 'landing') {
        // Kiracının alt alan adında kök adres o kiracının ana sayfasıdır.
        if (platform.tenant) return '/' + preferredLocale()
        // Karşılama sayfasının adresinde dil yoktur: kayıtlı tercih kullanılır.
        i18n.global.locale = preferredLocale()
        document.documentElement.lang = i18n.global.locale
        return
    }

    // Alt alan adlı kurulumda platform adresine gelen eski ?site= bağlantıları kiracının adresine taşınır;
    // kiracısı belli olmayan adresler karşılama sayfasına döner.
    if (platform.baseHost && !platform.tenant) {
        const domain = resolveDomain()
        if (!domain) return '/'
        if (hasSubdomain(domain)) {
            sessionStorage.removeItem('cms.site')
            window.location.replace(tenantUrl(domain, to.path))
            return false
        }
        // Alt alan adı olmayan kiracı (ör. demoda yeni oluşturulan site) platform adresinde gösterilir.
    }

    // Url'deki dil parametresini global dil olarak atama
    if (i18n.global.availableLocales.includes(to.params.lang)) {
        i18n.global.locale = to.params.lang
        document.documentElement.lang = to.params.lang
    }

    // Kiracı bir kez çözülür: şablonu, adı ve tema rengi API'den gelir.
    const siteStore = useSiteStore()
    if (!siteStore.site.hasOwnProperty('template')) {
        const domain = resolveDomain()
        await HTTP.get('get-template', {params: {domain}})
            .then(response => {
                siteStore.site = {
                    domain,
                    template: response.data.templateId,
                    name: response.data.name,
                    color: response.data.themeColor
                }
                applyTheme(response.data.themeColor)
            })
            .catch(error => console.log('get-template', error))
    }
})

export default router
