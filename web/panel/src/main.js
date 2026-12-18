import 'bootstrap/dist/css/bootstrap.min.css'
import '@fontsource-variable/bricolage-grotesque'
import '@/assets/mozaik.css'
import { createApp } from 'vue'
import { createPinia } from 'pinia'

import i18n from '@/lang/i18n'
import router from '@/router'
import App from '@/App.vue'
import {startListMotion} from '@/helpers/motion'
import {loadPlatform, platformUrl} from '@/helpers/platform'


const pinia = createPinia()
const app = createApp(App)

app.use(pinia)
app.use(i18n)
app.use(router)

// Adres düzeni öğrenildikten sonra başlar. Paneller platformun adresinde çalışır:
// bir kiracının alt alan adından açılırsa oturum ortak kalsın diye oraya yönlenir.
loadPlatform().then(platform => {
    if (platform.tenant) {
        window.location.replace(platformUrl(window.location.pathname))
        return
    }
    app.mount('#app')
    startListMotion(document.getElementById('app'))
})

import 'bootstrap/dist/js/bootstrap.js'
