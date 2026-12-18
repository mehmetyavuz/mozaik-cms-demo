import { watch, ref } from 'vue'
import { defineStore } from 'pinia'

export const useUserStore = defineStore('userStore', () => {
    const user = ref(null)

    const localStorageUser = JSON.parse(localStorage.getItem('yonetim.user'))
    if (localStorageUser) {
        user.value = localStorageUser
    }

    watch(
        user,
        (userVal) => {
            localStorage.setItem('yonetim.user', JSON.stringify(userVal))
        },
        { deep: true }
    )

    return {
        user
    }
})