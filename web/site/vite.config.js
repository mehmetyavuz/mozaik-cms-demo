import {fileURLToPath, URL} from 'url'

import {defineConfig} from 'vite'
import vue from '@vitejs/plugin-vue'
import vueI18n from '@intlify/vite-plugin-vue-i18n'

// Geliştirme sunucusu API ve dosya isteklerini yerelde çalışan API'ye iletir
const api = process.env.VITE_DEV_API || 'http://localhost:8080'

// https://vitejs.dev/config/
export default defineConfig({
  server: {
    port: 5173,
    proxy: {
      '/api': api,
      '/dosya': api
    }
  },
  plugins: [
    vue(),
    vueI18n({
      compositionOnly: false
    })
  ],
  resolve: {
    alias: {
      '@': fileURLToPath(new URL('./src', import.meta.url))
    }
  }
})
