import {watch, ref} from 'vue'
import {defineStore} from 'pinia'

export const useMenuStore = defineStore('menuStore', () => {
    const menu = ref(null)

    const localStorageMenu = JSON.parse(localStorage.getItem('panel.menu'))
    if (localStorageMenu) {
        menu.value = localStorageMenu
    }

    watch(
        menu,
        (menuVal) => {
            localStorage.setItem('panel.menu', JSON.stringify(menuVal))
        },
        {deep: true}
    )

    return {
        menu
    }
})