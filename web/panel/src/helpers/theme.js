// Kiracının (sitenin) vurgu rengini arayüze uygular.
// Renk API'den gelir: GET get-template?domain= → {siteId, templateId, name, themeColor}

export const DEFAULT_ACCENT = '#ff5a3c'
const INK = '#14121f'
const CREAM = '#f6f1e7'

const HEX = /^#[0-9a-f]{6}$/i

export const normalizeColor = (color) => (typeof color === 'string' && HEX.test(color.trim()) ? color.trim().toLowerCase() : DEFAULT_ACCENT)

// WCAG bağıl parlaklığı
const luminance = (hex) => {
    const channel = (i) => {
        const v = parseInt(hex.substr(i, 2), 16) / 255
        return v <= 0.03928 ? v / 12.92 : Math.pow((v + 0.055) / 1.055, 2.4)
    }
    return 0.2126 * channel(1) + 0.7152 * channel(3) + 0.0722 * channel(5)
}

const contrast = (a, b) => {
    const la = luminance(a)
    const lb = luminance(b)
    return (Math.max(la, lb) + 0.05) / (Math.min(la, lb) + 0.05)
}

// Vurgu rengi üzerindeki metin koyu (mürekkep) renktedir; yalnızca çok koyu vurgu renklerinde açık renge döner
export const inkOn = (color) => (contrast(color, INK) >= 3.5 ? INK : CREAM)

export const applyAccent = (color) => {
    const accent = normalizeColor(color)
    const root = document.documentElement
    root.style.setProperty('--accent', accent)
    root.style.setProperty('--accent-ink', inkOn(accent))
    return accent
}
