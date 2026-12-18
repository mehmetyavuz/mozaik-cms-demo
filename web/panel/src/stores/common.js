import { defineStore } from "pinia"
import {computed, ref, watch} from "vue"
import {t} from "@/lang/i18n"

export const useCommonStore = defineStore('commonStore', () => {
    // Yüklenen dosyaların sunulduğu adres
    const sourcePath = import.meta.env.VITE_SOURCE_PATH || '/dosya/'
    // Kategori adları arayüz dilinde gösterilir; dizideki sıra API'deki kategori numarasıdır
    const categoryKeys = [null, 'news', 'event', 'announcement', 'agenda', 'education', 'health', 'sports']
    const categories = computed(() => categoryKeys.map(key => (key ? t(`category.${key}`) : null)))
    const selected = ref({})

    const localStorageSelected = localStorage.getItem('panel.selected')
    if (localStorageSelected) {
        selected.value = JSON.parse(localStorageSelected)
    }
    watch(
        selected,
        (useVal) => {
            localStorage.setItem('panel.selected', JSON.stringify(useVal))
        },
        { deep: true }
    )


    const getFileIcon = (type) => {
        switch (type) {
            case 1:
                return 'excel'
            case 2:
                return 'word'
            case 3:
                return 'pdf'
            case 4:
                return 'zip'
            default:
                return 'text'
        }
    }

    return { selected, sourcePath, categories, getFileIcon }
})