import axios from 'axios'
import i18n from '@/lang/i18n'

// API varsayılan olarak siteyle aynı adresten (/api) sunulur
export const HTTP = axios.create({
    baseURL: import.meta.env.VITE_API_BASE_URL || '/api'
})

// API, sonuç iletilerini istenen dilde döner
HTTP.interceptors.request.use(request => {
    request.headers['Accept-Language'] = i18n.global.locale
    return request
})
