import { ref } from 'vue'
import { defineStore } from 'pinia'


export const useBreadcrumbStore = defineStore('BreadcrumbStore', () => {
    const title = ref('')

    return { title }
})
