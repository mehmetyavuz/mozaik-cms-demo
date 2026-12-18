import { watch, ref } from 'vue'
import { defineStore } from 'pinia'

export const useUserStore = defineStore('userStore', () => {
    const user = ref(null)

    const localStorageUser = JSON.parse(localStorage.getItem('panel.user'))
    if (localStorageUser) {
        user.value = localStorageUser
    }

    watch(
        user,
        (userVal) => {
            localStorage.setItem('panel.user', JSON.stringify(userVal))
        },
        { deep: true }
    )

    return {
        user
    }
})