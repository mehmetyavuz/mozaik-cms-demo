import 'bootstrap/dist/css/bootstrap.min.css'
import 'bootstrap/dist/js/bootstrap.bundle.min.js'
import '@fontsource-variable/bricolage-grotesque'
import '@/assets/theme.css'
import {createApp} from 'vue'
import {createPinia} from 'pinia'

import i18n from '@/lang/i18n'
import router from '@/router'
import App from '@/App.vue'
import {createHead} from "@vueuse/head";
import {reveal} from '@/helpers/motion'

const app = createApp(App)

app.use(createHead())
app.use(createPinia())
app.use(i18n)
app.use(router)
app.directive('reveal', reveal)

app.mount('#app')
