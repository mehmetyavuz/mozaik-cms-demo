import {defineStore} from "pinia"
import i18n from "@/lang/i18n"

export const useCommonStore = defineStore('commonStore', () => {
    // Yüklenen dosyaların sunulduğu adres
    const sourcePath = import.meta.env.VITE_SOURCE_PATH || '/dosya/'

    const categories = [null, 'haber', 'etkinlik', 'duyuru', 'gundem', 'egitim', 'saglik', 'spor']
    const categoriesPlural = [null, 'haberler', 'etkinlikler', 'duyurular', 'gundem', 'egitim', 'saglik', 'spor']

    const getDateString = (date) => {
        const d = new Date(date)
        const month = d.toLocaleString(i18n.global.locale, {month: 'long'})
        return `${d.getDate()} ${month} ${d.getFullYear()}`
    }

    return {sourcePath, categories, categoriesPlural, getDateString}
})
