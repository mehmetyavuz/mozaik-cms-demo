// Mozaik yönetim arayüzünün hareketleri (anime.js).
// Bu dosya web/panel ve web/yonetim içinde aynıdır.
// Kurallar: "azaltılmış hareket" tercihinde ya da sekme görünmüyorken hiçbir şey oynatılmaz;
// bir animasyon yarıda kalsa bile içerik görünmez kalmasın diye satır içi stiller süre dolunca temizlenir.
import {animate, stagger} from 'animejs'

const canAnimate = () =>
    !document.hidden &&
    !(window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches)

const LATE_MS = 250

const reset = (elements) => {
    for (const el of elements) {
        el.style.opacity = ''
        el.style.transform = ''
    }
}

const play = (elements, params, total) => {
    // Güvenlik ağı: animasyon tamamlanmasa da içerik görünür hale gelir
    const guard = setTimeout(() => reset(elements), total + 400)
    try {
        animate(elements, {
            ...params,
            onComplete: () => {
                clearTimeout(guard)
                reset(elements)
            }
        })
    } catch (error) {
        clearTimeout(guard)
        reset(elements)
        console.warn('motion', error)
    }
}

// Animasyon ancak tarayıcı gerçekten kare çiziyorsa başlar: kare gelmiyorsa (arka plandaki sekme vb.)
// hiçbir öğe gizlenmez. Kare, DOM değişikliğiyle aynı çizimden önce geldiği için titreme olmaz.
const run = (elements, params, total, immediate = false) => {
    if (elements.length === 0 || !canAnimate()) {
        return
    }
    if (immediate) {
        play(elements, params, total)
    } else {
        const asked = performance.now()
        requestAnimationFrame(() => {
            // Kare çok geç geldiyse (sekme arka plandaydı) içerik zaten görülmüştür; oynatma
            if (performance.now() - asked < LATE_MS) {
                play(elements, params, total)
            }
        })
    }
}

// Öğeleri sırayla, aşağıdan yukarı doğru belirir
export const staggerIn = (elements, {step = 45, distance = 14, duration = 520, immediate = false} = {}) => {
    const list = Array.from(elements)
    run(list, {
        opacity: {from: 0},
        y: {from: distance},
        duration,
        delay: stagger(step),
        ease: 'outExpo'
    }, duration + step * list.length, immediate)
}

// Küçük bir "oturma" hareketi: sürüklenen satır bırakıldığında, kaydet düğmesine basıldığında
export const settle = (element, from = 1.035) => {
    if (!element) {
        return
    }
    run([element], {
        scale: {from},
        duration: 520,
        ease: 'outElastic(1, .55)'
    }, 520)
}

// İşlem sonucu bildirimi: sağdan kayarak gelir, mozaik karosu dönerek yerine oturur
export const toastIn = (toastEl) => {
    if (!toastEl) {
        return
    }
    run([toastEl], {
        x: {from: 48},
        scale: {from: .92},
        duration: 620,
        ease: 'outElastic(1, .7)'
    }, 620)
    const mark = toastEl.querySelector('.mz-mark')
    if (mark) {
        run([mark], {
            rotate: {from: -200, to: -9},
            scale: {from: 0},
            duration: 700,
            delay: 120,
            ease: 'outBack'
        }, 820)
    }
}

// Listelere yeni gelen satırları (tablo satırları ve .mz-row / .mz-stagger öğeleri) sırayla gösterir.
// Aynı öğe yalnızca bir kez oynatılır; sürükle-bırak sırasında yer değiştiren satırlar yeniden oynatılmaz.
export const startListMotion = (root) => {
    if (!root || typeof MutationObserver === 'undefined') {
        return
    }
    const SELECTOR = 'tbody > tr, .mz-row, .mz-stagger > *'
    const seen = new WeakSet()
    let pending = []
    let scheduled = false
    let scheduledAt = 0

    const flush = () => {
        scheduled = false
        const late = performance.now() - scheduledAt >= LATE_MS
        const fresh = late ? [] : pending.filter(el => el.isConnected)
        pending = []
        // Çok uzun listelerde yalnızca ilk satırlar oynatılır
        staggerIn(fresh.slice(0, 24), {step: 32, distance: 10, duration: 460, immediate: true})
    }

    const collect = (node) => {
        if (node.nodeType !== 1) {
            return
        }
        const found = node.matches(SELECTOR) ? [node] : []
        found.push(...node.querySelectorAll(SELECTOR))
        for (const el of found) {
            if (!seen.has(el)) {
                seen.add(el)
                pending.push(el)
            }
        }
    }

    new MutationObserver(mutations => {
        for (const mutation of mutations) {
            mutation.addedNodes.forEach(collect)
        }
        if (pending.length > 0 && !scheduled) {
            scheduled = true
            scheduledAt = performance.now()
            requestAnimationFrame(flush)
        }
    }).observe(root, {childList: true, subtree: true})

    // SortableJS (vuedraggable) bırakma anında kök öğede "end" olayı yayar
    document.addEventListener('end', event => {
        if (event.item instanceof HTMLElement) {
            settle(event.item)
        }
    })
}
