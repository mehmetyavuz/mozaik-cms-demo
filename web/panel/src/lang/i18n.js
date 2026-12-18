// Arayüz dili (içerik dilinden bağımsızdır). Bu dosya web/panel ve web/yonetim içinde aynıdır.
// Seçim ziyaretçi sitesiyle ortak "mozaik.lang" anahtarında saklanır.
import {createI18n} from 'vue-i18n'
import tr from './tr.json'
import en from './en.json'

export const LOCALES = ['tr', 'en']
const STORAGE_KEY = 'mozaik.lang'

const detectLocale = () => {
    let stored = null
    try {
        stored = localStorage.getItem(STORAGE_KEY)
    } catch (error) {
        stored = null
    }
    if (LOCALES.includes(stored)) {
        return stored
    }
    return (navigator.language || '').toLowerCase().startsWith('tr') ? 'tr' : 'en'
}

const i18n = createI18n({
    legacy: false,
    globalInjection: true,
    locale: detectLocale(),
    fallbackLocale: 'tr',
    messages: {tr, en}
})

export const t = i18n.global.t
export const te = i18n.global.te
export const getLocale = () => i18n.global.locale.value

// Sekme başlığı: sayfanın adı (varsa) ve uygulamanın adı
let pageTitleKey = null
const applyTitle = () => {
    document.title = pageTitleKey ? `${t(pageTitleKey)} · ${t('app.title')}` : t('app.title')
}

// Yönlendirici her sayfa değişiminde çağırır; başlığı olmayan sayfalarda yalnızca uygulamanın adı kalır
export const setPageTitle = (titleKey) => {
    pageTitleKey = titleKey || null
    applyTitle()
}

const applyLocale = () => {
    document.documentElement.lang = getLocale()
    applyTitle()
}

export const setLocale = (locale) => {
    if (!LOCALES.includes(locale) || locale === getLocale()) {
        return
    }
    i18n.global.locale.value = locale
    try {
        localStorage.setItem(STORAGE_KEY, locale)
    } catch (error) {
        console.warn(STORAGE_KEY, error)
    }
    applyLocale()
}

// Başka bir sekmede (ya da ziyaretçi sitesinde) dil değişirse bu sekme de uyar
window.addEventListener('storage', event => {
    if (event.key === STORAGE_KEY && LOCALES.includes(event.newValue) && event.newValue !== getLocale()) {
        i18n.global.locale.value = event.newValue
        applyLocale()
    }
})

applyLocale()

export default i18n
