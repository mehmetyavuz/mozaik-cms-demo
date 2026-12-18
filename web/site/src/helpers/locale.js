/*
 * Arayüz dili. Seçim tarayıcıda saklanır ve aynı alan adındaki yönetim panelleriyle ortaktır;
 * seçim yoksa tarayıcının dili Türkçe ise Türkçe, değilse İngilizce kullanılır.
 */
const STORAGE_KEY = 'mozaik.lang'
export const LOCALES = ['tr', 'en']

export function preferredLocale() {
    const saved = localStorage.getItem(STORAGE_KEY)
    if (LOCALES.includes(saved)) return saved
    return (navigator.language || '').toLowerCase().startsWith('tr') ? 'tr' : 'en'
}

export function saveLocale(locale) {
    if (LOCALES.includes(locale)) localStorage.setItem(STORAGE_KEY, locale)
}

export const otherLocale = (locale) => (locale === 'tr' ? 'en' : 'tr')
