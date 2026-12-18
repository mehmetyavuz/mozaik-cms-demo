import {HTTP} from '@/helpers/http'

// Demo kurulumunun bilgilerini döner; demo kurulumu değilse (404) ya da API'ye ulaşılamazsa null.
export const getDemoStatus = () =>
    HTTP.get('demo/status')
        .then(response => (response.data && response.data.enabled ? response.data : null))
        .catch(() => null)

// Ziyaretçiye özel demo kopyasını siler. Demo kurulumu değilse ya da kopya zaten yoksa hata yok sayılır.
export const endDemo = () => HTTP.post('demo/end').catch(() => null)
