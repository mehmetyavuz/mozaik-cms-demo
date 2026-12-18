/*
 * Gösterilecek kiracının alan adını belirler.
 *
 * Gerçek kurulumda her kiracı kendi alt alan adında yayınlanır ve site buradan
 * çözülür (nova.ornek.com -> "nova"). Tek alan adından yayınlanan kurulumlarda
 * (demo, yerel geliştirme) site, adresteki ?site= parametresiyle seçilir ve sekme
 * kapanana kadar hatırlanır; hiçbiri yoksa VITE_SITE_DOMAIN kullanılır.
 */
const STORAGE_KEY = 'cms.site'

export function resolveDomain() {
    const fromQuery = new URLSearchParams(window.location.search).get('site')
    if (fromQuery) {
        sessionStorage.setItem(STORAGE_KEY, fromQuery)
    }
    return sessionStorage.getItem(STORAGE_KEY)
        || import.meta.env.VITE_SITE_DOMAIN
        || window.location.host.split('.')[0]
}

// İçerik bağlantısı: içinde nokta olanlar dış adrestir, diğerleri sitenin kendi içeriğidir.
export const isExternal = (link) => typeof link === 'string' && link.indexOf('.') > 0

export function contentHref(link, lang) {
    if (typeof link !== 'string' || !link) return '#'
    if (isExternal(link) || link.startsWith('/')) return link
    return '/' + lang + '/icerik/' + link
}
