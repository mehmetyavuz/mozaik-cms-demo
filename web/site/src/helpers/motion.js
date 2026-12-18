/*
 * anime.js üzerine ince bir katman: kaydırınca beliren öğeler, sayaçlar ve harf harf başlıklar.
 * Kullanıcı hareketi azaltmayı seçtiyse hiçbir animasyon oynatılmaz ve içerik doğrudan görünür.
 */
import {animate, stagger} from 'animejs'

export const reducedMotion = () => window.matchMedia('(prefers-reduced-motion: reduce)').matches

// theme.css, [data-reveal] öğelerini yalnızca bu sınıf varken gizler: JS çalışmazsa içerik görünür kalır.
if (!reducedMotion()) {
    document.documentElement.classList.add('js-motion')
}

function whenVisible(el, callback, threshold = 0.15) {
    if (!('IntersectionObserver' in window)) return callback()
    const observer = new IntersectionObserver(entries => {
        if (entries.some(entry => entry.isIntersecting)) {
            observer.disconnect()
            callback()
        }
    }, {threshold, rootMargin: '0px 0px -8% 0px'})
    observer.observe(el)
}

function play(targets, delay) {
    animate(targets, {
        opacity: [0, 1],
        translateY: [28, 0],
        duration: 900,
        delay,
        ease: 'outExpo'
    })
}

/*
 * v-reveal            öğe görünür olunca belirir
 * v-reveal.children   öğenin doğrudan çocukları sırayla belirir (liste içeriği sonradan gelse de)
 */
export const reveal = {
    mounted(el, binding) {
        if (reducedMotion()) return
        if (!binding.modifiers.children) {
            el.setAttribute('data-reveal', '')
            whenVisible(el, () => play(el, binding.value || 0))
            return
        }
        const seen = new WeakSet()
        let visible = false
        const run = () => {
            const fresh = [...el.children].filter(child => !seen.has(child))
            if (!fresh.length) return
            fresh.forEach(child => seen.add(child))
            if (visible) play(fresh, stagger(70))
        }
        const hide = () => [...el.children].forEach(child => {
            if (!seen.has(child)) child.setAttribute('data-reveal', '')
        })
        hide()
        // Liste API'den sonradan dolduğunda yeni gelen çocuklar da aynı şekilde belirir
        el._revealObserver = new MutationObserver(() => {
            hide()
            if (visible) run()
        })
        el._revealObserver.observe(el, {childList: true})
        whenVisible(el, () => {
            visible = true
            run()
        }, 0.05)
    },
    unmounted(el) {
        el._revealObserver?.disconnect()
    }
}

// Sayıyı sıfırdan hedefe sayar; öğe görünür olunca başlar.
export function countUp(el, target, format = n => n.toLocaleString('tr-TR')) {
    if (reducedMotion()) {
        el.textContent = format(target)
        return
    }
    el.textContent = format(0)
    const state = {value: 0}
    whenVisible(el, () => animate(state, {
        value: target,
        duration: 1800,
        ease: 'outExpo',
        onUpdate: () => {
            el.textContent = format(Math.round(state.value))
        }
    }), 0.4)
}

// Başlığı sözcüklere böler ve sözcükleri alttan sırayla yükseltir.
export function riseWords(el, delay = 0) {
    const text = el.textContent.trim()
    if (reducedMotion() || !text) return
    el.setAttribute('aria-label', text)
    el.innerHTML = text.split(/\s+/)
        .map(word => `<span aria-hidden="true" style="display:inline-block;overflow:hidden;vertical-align:top;padding-bottom:.12em;margin-bottom:-.12em"><span class="rise-word" style="display:inline-block">${word.replace(/[&<>]/g, c => ({'&': '&amp;', '<': '&lt;', '>': '&gt;'}[c]))}</span></span>`)
        .join(' ')
    animate(el.querySelectorAll('.rise-word'), {
        translateY: ['110%', '0%'],
        duration: 1000,
        delay: stagger(60, {start: delay}),
        ease: 'outExpo'
    })
}

export {animate, stagger}
