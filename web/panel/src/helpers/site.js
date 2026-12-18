import {tenantUrl} from '@/helpers/platform'

// Ziyaretçi sitesindeki adresler. Alt alan adlı kurulumda kiracının kendi adresine (nova.ornek.com),
// tek adresli kurulumda ?site= parametresine gider.

// Sitenin ana sayfası
export const siteHomeUrl = (domain, lang = 'tr') => tenantUrl(domain, `/${lang}`)

// Bir içerik/menü bağlantısının ziyaretçi sitesindeki adresi.
// Dış bağlantılar (https://...) olduğu gibi döner; site içi yollar (/tr/...) kiracının adresine eklenir;
// boş bağlantılar için null.
export const siteLinkUrl = (domain, lang, link) => {
    if (!link || link === '#') {
        return null
    }
    if (link.startsWith('/')) {
        return tenantUrl(domain, link)
    }
    if (link.includes('.') || link.includes('/')) {
        return link
    }
    return tenantUrl(domain, `/${lang || 'tr'}/icerik/${link}`)
}
