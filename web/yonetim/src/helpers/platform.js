/*
 * Platformun adres düzeni. API'den bir kez öğrenilir:
 *  - baseHost doluysa kiracılar alt alan adlarından yayınlanır (nova.<baseHost>), platformun
 *    karşılama sayfası ve yönetim panelleri baseHost'un kendisindedir;
 *  - subdomains doluysa yalnızca o kiracıların alt alan adı vardır, diğerleri ?site= ile açılır;
 *  - baseHost boşsa her şey tek adrestedir ve kiracı ?site= parametresiyle seçilir.
 */
import {reactive} from 'vue'

// Tepkiseldir: adres düzeni öğrenilmeden çizilen bağlantılar sonradan kendini düzeltir.
const state = reactive({baseHost: null, tenant: null, subdomains: null})

export function loadPlatform() {
    const api = import.meta.env.VITE_API_BASE_URL || '/api'
    return fetch(api + '/platform')
        .then(response => (response.ok ? response.json() : null))
        .then(data => {
            if (data) Object.assign(state, data)
        })
        .catch(() => {})
        .then(() => state)
}

export const platform = () => state

const origin = (host) => `${window.location.protocol}//${host}${window.location.port ? ':' + window.location.port : ''}`

// Kiracının kendi alt alan adı var mı? (subdomains listesi yoksa hepsinin vardır)
export function hasSubdomain(domain) {
    return !!state.baseHost && (!state.subdomains || state.subdomains.includes(domain))
}

// Bir kiracının ziyaretçi sitesindeki adres (path "/" ile başlar).
// Alt alan adı olmayan kiracılar platform adresinde ?site= ile açılır.
export function tenantUrl(domain, path = '/') {
    if (hasSubdomain(domain)) return origin(`${domain}.${state.baseHost}`) + path
    return platformUrl(path) + (path.includes('?') ? '&' : '?') + 'site=' + encodeURIComponent(domain)
}

// Platformun kendi adresi: karşılama sayfası ve paneller
export function platformUrl(path = '/') {
    return state.baseHost ? origin(state.baseHost) + path : path
}
