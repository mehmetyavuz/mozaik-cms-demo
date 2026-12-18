import tr from './tr.json'
import en from './en.json'
import { createI18n } from 'vue-i18n'
import { preferredLocale } from '@/helpers/locale'

const i18n = createI18n({
    locale: preferredLocale(),
    fallbackLocale: 'tr',
    messages: { en, tr }
})

export default i18n