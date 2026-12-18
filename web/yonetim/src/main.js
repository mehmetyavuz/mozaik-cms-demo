import 'bootstrap/dist/css/bootstrap.min.css'
import '@fontsource-variable/bricolage-grotesque'
import '@/assets/mozaik.css'
import { createApp } from 'vue'
import { createPinia } from 'pinia'

import i18n from '@/lang/i18n'
import router from '@/router'
import App from '@/App.vue'
import {startListMotion} from '@/helpers/motion'


const pinia = createPinia()
const app = createApp(App)

app.use(pinia)
app.use(i18n)
app.use(router)

app.mount('#app')

startListMotion(document.getElementById('app'))

import 'bootstrap/dist/js/bootstrap.js'
