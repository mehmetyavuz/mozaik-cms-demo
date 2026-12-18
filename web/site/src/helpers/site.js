import {platform} from '@/helpers/platform'

/*
 * Gösterilecek kiracının alan adını belirler.
 *
 * Alt alan adlı kurulumda kiracı adresin kendisidir (nova.ornek.com -> "nova") ve API tarafından
 * bildirilir. Tek adresten yayınlanan kurulumda (yerel geliştirme) kiracı, adresteki ?site=
 * parametresiyle seçilir ve sekme kapanana kadar hatırlanır; hiçbiri yoksa VITE_SITE_DOMAIN kullanılır.
 * Kiracı belirlenemiyorsa null döner.
 */
const STORAGE_KEY = 'cms.site'

export function resolveDomain() {
    if (platform().tenant) return platform().tenant

    const fromQuery = new URLSearchParams(window.location.search).get('site')
    if (fromQuery) {
        sessionStorage.setItem(STORAGE_KEY, fromQuery)
    }
    return sessionStorage.getItem(STORAGE_KEY)
        || import.meta.env.VITE_SITE_DOMAIN
        || (platform().baseHost ? null : window.location.host.split('.')[0])
}

// İçerik bağlantısı: içinde nokta olanlar dış adrestir, diğerleri sitenin kendi içeriğidir.
export const isExternal = (link) => typeof link === 'string' && link.indexOf('.') > 0

export function contentHref(link, lang) {
    if (typeof link !== 'string' || !link) return '#'
    if (isExternal(link) || link.startsWith('/')) return link
    return '/' + lang + '/icerik/' + link
}
