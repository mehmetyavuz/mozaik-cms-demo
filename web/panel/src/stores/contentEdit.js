import { defineStore } from "pinia"
import {ref, watch} from "vue"

export const useContentEditStore = defineStore('contentEditStore', () => {
    const images = ref([])
    const files = ref([])

    const localStorageImages = localStorage.getItem('panel.images')
    if (localStorageImages) {
        images.value = JSON.parse(localStorageImages)
    }
    watch(
        images,
        (useVal) => {
            localStorage.setItem('panel.images', JSON.stringify(useVal))
        },
        { deep: true }
    )

    const localStorageFiles = localStorage.getItem('panel.files')
    if (localStorageFiles) {
        files.value = JSON.parse(localStorageFiles)
    }
    watch(
        files,
        (useVal) => {
            localStorage.setItem('panel.files', JSON.stringify(useVal))
        },
        { deep: true }
    )

    return { images, files }
})