import {ref} from "vue"
import {defineStore} from "pinia"

// Gösterilen kiracı: {domain, template, name, color}
export const useSiteStore = defineStore('siteStore', () => {
    const site = ref({})
    return {site}
})
