import { defineStore } from "pinia"

export const useToastStore = defineStore('toastStore', () => {
    const message = ''
    // API'nin son hata yanıtındaki açıklama (helpers/http.js doldurur)
    const detail = ''

    return { message, detail }
})