// Ziyaretçi sitesinin adresi. Varsayılan kurulumda site, panelle aynı alan adının kökünden
// yayınlanır ve gösterilecek site adresteki ?site= parametresiyle seçilir.
const SITE_URL = import.meta.env.VITE_SITE_URL || '/'

// Sitenin ana sayfası
export const siteHomeUrl = (domain, lang = 'tr') =>
    `${SITE_URL}${lang}?site=${encodeURIComponent(domain)}`

// Bir içerik/menü bağlantısının ziyaretçi sitesindeki adresi.
// Dış bağlantılar (https://..., /tr/...) olduğu gibi döner; boş bağlantılar için null.
export const siteLinkUrl = (domain, lang, link) => {
    if (!link || link === '#') {
        return null
    }
    if (link.includes('.') || link.includes('/')) {
        return link
    }
    return `${SITE_URL}${lang || 'tr'}/icerik/${link}?site=${encodeURIComponent(domain)}`
}
