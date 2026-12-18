import axios from 'axios'
import router from '@/router/index'
import {getLocale} from '@/lang/i18n'
import {useUserStore} from '@/stores/userStore'
import {useToastStore} from '@/stores/toast'

// API varsayılan olarak panelle aynı alan adında /api altındadır
export const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || '/api'

const ax = axios.create({
    baseURL: API_BASE_URL
})


ax.interceptors.request.use(
    request => {
        // API sonuç iletilerini arayüz dilinde döner
        request.headers['Accept-Language'] = getLocale()
        const userStore = useUserStore()
        let user = userStore.user
        if (user) {
            request.headers['Authorization'] = `Bearer ${user.token}`
        }
        return request
    },
    error => {
        return Promise.reject(error)
    }
)


ax.interceptors.response.use(
    response => {
        if (response.config.method !== 'get') {
            useToastStore().detail = ''
        }
        return response
    },
    error => {
        // Oturum geçersizse (ya da demo çalışma alanı silinmişse) giriş sayfasına dön.
        // Ağ hatalarında error.response tanımsızdır.
        const status = error.response ? error.response.status : null

        // API hata açıklamasını düz metin olarak döner; işlem sonucu bildiriminde gösterilir
        useToastStore().detail = error.response && typeof error.response.data === 'string'
            ? error.response.data
            : ''
        if ([401, 403].includes(status)) {
            const userStore = useUserStore()
            userStore.user = null
            router.push({name: 'login'})
        }

        return Promise.reject(error);
    })


export const HTTP = ax
