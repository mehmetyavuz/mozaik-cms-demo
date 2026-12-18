/*
 * Kiracının tema rengini (#rrggbb) sayfanın CSS değişkenlerine uygular.
 * Vurgu rengi üzerindeki yazı için mürekkep ile beyazdan kontrastı yüksek olan seçilir.
 */
const INK = '#14121f'

const channels = (hex) => [1, 3, 5].map(i => parseInt(hex.slice(i, i + 2), 16))

function luminance(hex) {
    const [r, g, b] = channels(hex).map(v => {
        v /= 255
        return v <= 0.03928 ? v / 12.92 : Math.pow((v + 0.055) / 1.055, 2.4)
    })
    return 0.2126 * r + 0.7152 * g + 0.0722 * b
}

const contrast = (a, b) => {
    const [hi, lo] = [luminance(a), luminance(b)].sort((x, y) => y - x)
    return (hi + 0.05) / (lo + 0.05)
}

export function onColor(color) {
    return contrast(color, INK) >= contrast(color, '#ffffff') ? INK : '#ffffff'
}

// Rengi beyazla karıştırarak açık bir zemin tonu üretir
export function tint(color, amount = 0.84) {
    return '#' + channels(color).map(v => Math.round(v + (255 - v) * amount).toString(16).padStart(2, '0')).join('')
}

export function isColor(color) {
    return typeof color === 'string' && /^#[0-9a-f]{6}$/i.test(color)
}

export function applyTheme(color) {
    if (!isColor(color)) return
    const root = document.documentElement.style
    root.setProperty('--accent', color)
    root.setProperty('--on-accent', onColor(color))
    root.setProperty('--accent-soft', tint(color))
}
