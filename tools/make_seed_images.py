#!/usr/bin/env python3
"""Örnek içerikte kullanılan görselleri üretir (api/WebApi/SeedFiles altına).

Görseller telifsizdir: hepsi bu betiğin çizdiği soyut SVG'lerdir ve her kiracı
kendi tema renginden türeyen bir paletle çizilir. Çıktı depoya eklenir; betiği
yalnızca görselleri değiştirmek için yeniden çalıştırın.
"""
import colorsys
import hashlib
import os
from xml.sax.saxutils import escape

ROOT = os.path.join(os.path.dirname(__file__), "..", "api", "WebApi", "SeedFiles")
FONT = "system-ui, -apple-system, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif"
INK, CREAM = "#14121f", "#f6f1e7"

# Kiracı alan adı -> tema rengi (DemoSeeder ile aynı)
SITES = {"nova": "#ff5a3c", "pusula": "#e11d74", "defne": "#0f9d7a", "kanat": "#e69500"}


def rnd(key, n):
    """Anahtardan türetilen, her çalıştırmada aynı kalan 0-1 arası sayılar."""
    out, i = [], 0
    while len(out) < n:
        out += [b / 255 for b in hashlib.sha256(f"{key}:{i}".encode()).digest()]
        i += 1
    return out[:n]


def shift(color, dh=0.0, dl=0.0, ds=0.0):
    r, g, b = (int(color[i:i + 2], 16) / 255 for i in (1, 3, 5))
    h, l, s = colorsys.rgb_to_hls(r, g, b)
    r, g, b = colorsys.hls_to_rgb((h + dh) % 1, min(max(l + dl, 0), 1), min(max(s + ds, 0), 1))
    return f"#{int(r * 255):02x}{int(g * 255):02x}{int(b * 255):02x}"


def scene(key, w, h, accent):
    """Geometrik kompozisyon: büyük daire, halkalar, şeritler ve nokta ızgarası."""
    r = rnd(key, 24)
    dark = r[0] < 0.5
    bg = INK if dark else CREAM
    fg = CREAM if dark else INK
    second = shift(accent, 0.08 if r[1] < 0.5 else -0.08, 0.12)
    u = min(w, h)
    cx, cy = w * (0.55 + r[2] * 0.3), h * (0.3 + r[3] * 0.4)
    p = [f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {w} {h}" width="{w}" height="{h}">',
         f'<rect width="{w}" height="{h}" fill="{bg}"/>',
         f'<circle cx="{cx:.0f}" cy="{cy:.0f}" r="{u * (0.42 + r[4] * 0.2):.0f}" fill="{accent}"/>',
         f'<circle cx="{cx - u * 0.35:.0f}" cy="{cy + u * 0.3:.0f}" r="{u * (0.2 + r[5] * 0.12):.0f}" fill="{second}"/>']
    # Halkalar
    rx, ry = w * (0.1 + r[6] * 0.25), h * (0.55 + r[7] * 0.3)
    for i in range(4):
        p.append(f'<circle cx="{rx:.0f}" cy="{ry:.0f}" r="{u * (0.1 + i * 0.07):.0f}" fill="none" stroke="{fg}" '
                 f'stroke-width="{max(2, u // 180)}" opacity="{0.55 - i * 0.1:.2f}"/>')
    # Eğik şeritler
    sx = w * (0.05 + r[8] * 0.4)
    for i in range(5):
        x = sx + i * u * 0.05
        p.append(f'<rect x="{x:.0f}" y="{-h * 0.2:.0f}" width="{u * 0.018:.0f}" height="{h * 0.8:.0f}" fill="{fg}" opacity="0.8" '
                 f'transform="rotate(24 {x:.0f} 0)"/>')
    # Nokta ızgarası
    gx, gy, step = w * (0.6 + r[9] * 0.2), h * (0.62 + r[10] * 0.1), u * 0.045
    for i in range(6):
        for j in range(4):
            p.append(f'<circle cx="{gx + i * step:.0f}" cy="{gy + j * step:.0f}" r="{u * 0.008:.1f}" fill="{fg}"/>')
    p.append(f'<rect x="{w * r[11] * 0.5:.0f}" y="{h * 0.86:.0f}" width="{w * 0.3:.0f}" height="{u * 0.03:.0f}" fill="{second}"/>')
    p.append("</svg>")
    return "".join(p)


def wrap(title, width):
    lines, line = [], ""
    for word in title.split():
        if len(line) + len(word) > width and line:
            lines.append(line)
            line = word
        else:
            line = (line + " " + word).strip()
    return lines + [line]


def poster(key, title, subtitle, accent):
    """Dikey afiş / yayın kapağı."""
    w, h = 400, 560
    r = rnd(key, 4)
    bg = accent if r[0] < 0.5 else INK
    fg = INK if bg == accent else CREAM
    mark = CREAM if bg == accent else accent
    text = "".join(f'<text x="32" y="{120 + i * 46}" font-family="{FONT}" font-size="38" font-weight="800" fill="{fg}">{escape(l)}</text>'
                   for i, l in enumerate(wrap(title, 13)))
    return (f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {w} {h}" width="{w}" height="{h}">'
            f'<rect width="{w}" height="{h}" fill="{bg}"/>'
            f'<circle cx="{w - 40}" cy="{h - 150}" r="170" fill="{mark}"/>'
            f'<circle cx="{w - 40}" cy="{h - 150}" r="90" fill="{bg}"/>'
            f'<rect x="32" y="48" width="64" height="8" fill="{fg}"/>{text}'
            f'<text x="32" y="{h - 36}" font-family="{FONT}" font-size="18" font-weight="600" fill="{fg}">{escape(subtitle)}</text></svg>')


def tile(label, accent):
    """Hızlı erişim kartı: görselin kendisi başlığı taşır."""
    w, h = 300, 200
    return (f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {w} {h}" width="{w}" height="{h}">'
            f'<rect width="{w}" height="{h}" rx="24" fill="{CREAM}"/>'
            f'<rect x="28" y="28" width="64" height="64" rx="18" fill="{accent}"/>'
            f'<text x="60" y="73" text-anchor="middle" font-family="{FONT}" font-size="34" font-weight="800" fill="{INK}">{escape(label[0])}</text>'
            f'<text x="28" y="150" font-family="{FONT}" font-size="24" font-weight="700" fill="{INK}">{escape(label)}</text>'
            f'<path d="M250 140l18 0m-8-8l8 8-8 8" stroke="{INK}" stroke-width="3" fill="none" stroke-linecap="round"/></svg>')


def avatar(key, initials, accent):
    tone = shift(accent, rnd(key, 1)[0] * 0.16 - 0.08, 0.05)
    return (f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 300 300" width="300" height="300">'
            f'<rect width="300" height="300" fill="{tone}"/>'
            f'<circle cx="150" cy="118" r="60" fill="{INK}"/>'
            f'<path d="M36 300c0-68 52-112 114-112s114 44 114 112z" fill="{INK}"/>'
            f'<text x="150" y="136" text-anchor="middle" font-family="{FONT}" font-size="46" font-weight="800" fill="{CREAM}">{escape(initials)}</text></svg>')


def write(path, svg):
    full = os.path.join(ROOT, path)
    os.makedirs(os.path.dirname(full), exist_ok=True)
    with open(full, "w", encoding="utf-8") as f:
        f.write(svg)


# Başlık taşıyan görsellerin her dil için ayrı kopyası üretilir (İngilizce dosyalar "-en" ekiyle).
SERVICES = {"": ["Destek", "Belgeler", "Durum", "Topluluk", "Eğitim", "İş Ortakları", "Yedek Parça", "Blog"],
            "-en": ["Support", "Docs", "Status", "Community", "Training", "Partners", "Spare Parts", "Blog"]}
POSTERS = {"": [("campaign-1", "Açık Kapı Günü", "Fabrika turu"),
                ("campaign-2", "Robotik Yaz Atölyesi", "Beş gün"),
                ("campaign-3", "Otomasyon Zirvesi", "İki gün"),
                ("publication-1", "Yıllık Etki Raporu", "Rapor"),
                ("publication-2", "Depo Otomasyonu Rehberi", "Rehber"),
                ("publication-3", "Güvenlik Teknik Notu", "Teknik not")],
           "-en": [("campaign-1", "Open House Day", "Factory tour"),
                   ("campaign-2", "Robotics Summer Workshop", "Five days"),
                   ("campaign-3", "Automation Summit", "Two days"),
                   ("publication-1", "Annual Impact Report", "Report"),
                   ("publication-2", "Warehouse Automation Guide", "Guide"),
                   ("publication-3", "Safety Technical Note", "Technical note")]}
PEOPLE = {"nova": ["EA", "KS", "DA", "TE"], "kanat": ["ST", "BY", "NU"]}

if __name__ == "__main__":
    for site, accent in SITES.items():
        for i in range(1, 5):
            write(f"{site}/seed/slider-{i}.svg", scene(f"{site}-slider-{i}", 1600, 720, accent))
        for i in range(1, 17):
            write(f"{site}/seed/news-{i:02d}.svg", scene(f"{site}-news-{i}", 720, 480, accent))
        for i in range(1, 4):
            write(f"{site}/seed/media-{i}.svg", scene(f"{site}-media-{i}", 800, 600, accent))
        for i, initials in enumerate(PEOPLE.get(site, []), 1):
            write(f"{site}/seed/person-{i}.svg", avatar(f"{site}-person-{i}", initials, accent))
    for suffix, labels in SERVICES.items():
        for i, label in enumerate(labels, 1):
            write(f"nova/seed/service-{i}{suffix}.svg", tile(label, SITES["nova"]))
    for suffix, posters in POSTERS.items():
        for name, title, sub in posters:
            write(f"nova/seed/{name}{suffix}.svg", poster(name, title, sub, SITES["nova"]))
    print("Görseller üretildi:", os.path.normpath(ROOT))
