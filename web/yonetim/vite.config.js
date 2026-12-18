import {fileURLToPath, URL} from 'url'
import {defineConfig} from 'vite'
import vue from '@vitejs/plugin-vue'

// Geliştirme sunucusu API isteklerini yerelde çalışan API'ye iletir
const api = process.env.VITE_DEV_API || 'http://localhost:8080'

// https://vitejs.dev/config/
export default defineConfig({
    // Genel yönetim, API ile aynı alan adında /yonetim/ altından yayınlanır
    base: '/yonetim/',
    server: {
        port: 8089,
        proxy: {
            '/api': api,
            '/dosya': api
        }
    },
    // vue-i18n derleme bayrakları (ileti derleyicisi new Function kullanmasın diye JIT açık)
    define: {
        __VUE_I18N_FULL_INSTALL__: true,
        __VUE_I18N_LEGACY_API__: false,
        __INTLIFY_PROD_DEVTOOLS__: false,
        __INTLIFY_JIT_COMPILATION__: true
    },
    plugins: [vue()],
    resolve: {
        alias: {
            '@': fileURLToPath(new URL('./src', import.meta.url))
        }
    }
})
