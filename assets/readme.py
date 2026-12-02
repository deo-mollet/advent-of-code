# Génère assets/readme.svg (tout le README en une image animée).
# La progression se lit dans etoiles.txt (à la racine). Lancé automatiquement à chaque commit (hook pre-commit).
import random
import re
import sys
from pathlib import Path

# etoiles.txt : une ligne par jour, ex. "Jour 3 : 2"  (0, 1 ou 2 étoiles)
ETOILES = {jour: 0 for jour in range(1, 13)}
for num, ligne in enumerate(Path(__file__).parent.parent.joinpath("etoiles.txt").read_text(encoding="utf-8").splitlines(), 1):
    if not ligne.strip() or ligne.lstrip().startswith("#"):
        continue
    m = re.fullmatch(r"\s*Jour\s+(\d+)\s*:\s*(\d)\s*", ligne)
    if not m or int(m[1]) not in ETOILES or int(m[2]) > 2:
        sys.exit(f"etoiles.txt ligne {num} invalide : « {ligne} »  (attendu : Jour 1-12 : 0, 1 ou 2)")
    ETOILES[int(m[1])] = int(m[2])

W, H = 900, 1290
MONO = "ui-monospace, 'SF Mono', Menlo, Consolas, monospace"
random.seed(7)


def star(cx, cy, r, **attrs):
    import math
    pts = []
    for i in range(10):
        rr = r if i % 2 == 0 else r * 0.45
        a = -math.pi / 2 + i * math.pi / 5
        pts.append(f"{cx + rr * math.cos(a):.1f},{cy + rr * math.sin(a):.1f}")
    extra = " ".join(f'{k.replace("_", "-")}="{v}"' for k, v in attrs.items())
    return f'<polygon points="{" ".join(pts)}" {extra}/>'


total = sum(ETOILES.values())
pct = total / 24

# --- neige + étoiles du ciel -------------------------------------------------
flakes = "".join(
    f'<circle class="f" cx="{random.uniform(0, W):.0f}" cy="-10" r="{r}" '
    f'style="--d:{random.uniform(-30, 30):.0f}px;animation-duration:{random.uniform(10, 22):.1f}s;'
    f'animation-delay:{-random.uniform(0, 22):.1f}s;opacity:{0.35 + r / 7:.2f}"/>'
    for r in (random.choice([1.2, 1.6, 2, 2.6, 3.2]) for _ in range(90))
)
sky = "".join(
    f'<circle class="s" cx="{random.uniform(0, W):.0f}" cy="{random.uniform(0, 160):.0f}" '
    f'r="{random.choice([0.8, 1, 1.4])}" style="animation-delay:{-random.uniform(0, 3):.1f}s"/>'
    for _ in range(30)
)

# --- sapin -------------------------------------------------------------------
tx = 760
lights = [(-22, 150, "#ff4d6d"), (18, 138, "#ffd166"), (-8, 175, "#4cc9f0"), (30, 190, "#ff4d6d"),
          (-38, 205, "#ffd166"), (6, 212, "#4cc9f0"), (-14, 122, "#ffd166"), (44, 222, "#ff4d6d"),
          (-48, 228, "#4cc9f0"), (20, 160, "#06d6a0")]
tree = f'''
  <circle class="glow" cx="{tx}" cy="170" r="120" fill="url(#halo)"/>
  <rect x="{tx - 10}" y="232" width="20" height="22" fill="#6b3e26"/>
  <polygon points="{tx},100 {tx - 40},160 {tx + 40},160" fill="#1b7f4c"/>
  <polygon points="{tx},125 {tx - 55},195 {tx + 55},195" fill="#18975a"/>
  <polygon points="{tx},160 {tx - 70},236 {tx + 70},236" fill="#14ad66"/>
  {"".join(f'<circle class="l" cx="{tx + dx}" cy="{y}" r="4" fill="{c}" style="animation-delay:{i * 0.27:.2f}s"/>' for i, (dx, y, c) in enumerate(lights))}
  <g class="topstar">{star(tx, 94, 17, fill="#ffd166")}</g>'''

# --- calendrier (6 x 2) ------------------------------------------------------
cw, ch, gap, x0, y0 = 120, 120, 16, 50, 360
cards = []
for i, jour in enumerate(range(1, 13)):
    x, y = x0 + (i % 6) * (cw + gap), y0 + (i // 6) * (ch + gap)
    n = ETOILES[jour]
    done = n == 2
    stars = "".join(
        star(x + cw / 2 + dx, y + 92, 11,
             fill="#ffd166" if k < n else "#2a3768",
             **({"class": "won", "style": f"animation-delay:{k * 0.4 + i * 0.1:.1f}s"} if k < n else {}))
        for k, dx in enumerate((-16, 16))
    )
    ribbon = '' if done else (
        f'<rect x="{x + cw / 2 - 6}" y="{y}" width="12" height="{ch}" fill="#ff4d6d" opacity=".18"/>'
        f'<rect x="{x}" y="{y + 42}" width="{cw}" height="12" fill="#ff4d6d" opacity=".18"/>')
    cards.append(f'''
  <g class="card" style="animation-delay:{0.6 + i * 0.08:.2f}s">
    <rect x="{x}" y="{y}" width="{cw}" height="{ch}" rx="14" fill="{'#1d2c5c' if done else '#16224a'}" stroke="{'#ffd166' if done else '#2b3b6e'}" stroke-width="{2 if done else 1.5}"/>
    {ribbon}
    <text x="{x + cw / 2}" y="{y + 62}" text-anchor="middle" class="num">{jour:02d}</text>
    {stars}
  </g>''')

# --- terminal (boucle : commande tapée puis sortie) --------------------------
term_y = 760
cmds = [
    ("$ dotnet run", "# lance le JOUR choisi dans Program.cs", 0.00),
    ("Jour 1 · Partie 1 : ★", "", 0.22),
    ("Jour 1 · Partie 2 : ★", "", 0.30),
    ("$ dotnet run -- 3 2", "# jour 3, partie 2", 0.42),
    ("Jour 3 · Partie 2 : ★", "", 0.64),
]
term_lines, clips = [], []
for k, (txt, comment, t0) in enumerate(cmds):
    ly = term_y + 70 + k * 24
    is_cmd = txt.startswith("$")
    if is_cmd:
        wfull = (len(txt) + 1 + len(comment)) * 9.6 + 30
        t1 = t0 + 0.14
        clips.append(f'''<clipPath id="c{k}"><rect x="76" y="{ly - 18}" height="26" width="0">
      <animate attributeName="width" values="0;0;{wfull:.0f};{wfull:.0f};0" keyTimes="0;{t0};{t1:.2f};.95;1" dur="10s" repeatCount="indefinite"/>
    </rect></clipPath>''')
        term_lines.append(
            f'<g clip-path="url(#c{k})"><text x="78" y="{ly}" class="t"><tspan fill="#06d6a0">$</tspan>'
            f'{txt[1:]} <tspan fill="#5d6b98">{comment}</tspan></text></g>')
    else:
        term_lines.append(
            f'<text x="78" y="{ly}" class="t" opacity="0">{txt.replace("★", "")}<tspan fill="#ffd166">★</tspan>'
            f'<animate attributeName="opacity" values="0;0;1;1;0" keyTimes="0;{t0};{t0 + 0.02:.2f};.95;1" dur="10s" repeatCount="indefinite"/></text>')

# --- structure ---------------------------------------------------------------
tree_txt = [
    ("advent-of-code/", "", "#ffd166"),
    ("├── Input.cs", "Input.Get(jour) → le texte de \"Jour N/input.txt\"", "#cdeccf"),
    ("├── Program.cs", "point d'entrée : choisit le jour et la partie", "#cdeccf"),
    ("└── Jour N/", "", "#ffd166"),
    ("    ├── input.txt", "les données du jour", "#cdeccf"),
    ("    ├── Part1.cs", "★ première étoile", "#cdeccf"),
    ("    └── Part2.cs", "★ deuxième étoile", "#cdeccf"),
]
st_y = 1000
structure = "".join(
    f'<text x="78" y="{st_y + 36 + k * 22}" class="t" fill="{c}" style="animation-delay:{1.2 + k * 0.12:.2f}s" >'
    f'<tspan>{a}</tspan><tspan x="330" fill="#5d6b98">{("# " + b) if b else ""}</tspan></text>'
    for k, (a, b, c) in enumerate(tree_txt)
)

svg = f'''<svg xmlns="http://www.w3.org/2000/svg" width="{W}" height="{H}" viewBox="0 0 {W} {H}" role="img" aria-label="Advent of Code 2026 — {total} / 24 étoiles">
  <style>
    .f {{ fill:#fff; animation: fall linear infinite; }}
    @keyframes fall {{ from {{ transform: translate(0,0); }} to {{ transform: translate(var(--d), {H + 30}px); }} }}
    .s {{ fill:#fff; animation: tw 3s ease-in-out infinite; }}
    @keyframes tw {{ 0%,100% {{ opacity:.15; }} 50% {{ opacity:.9; }} }}
    .l {{ animation: blink 2.7s steps(1) infinite; }}
    @keyframes blink {{ 0%,100% {{ opacity:1; }} 50% {{ opacity:.2; }} }}
    .topstar {{ transform-box: fill-box; transform-origin: center; animation: pulse 2s ease-in-out infinite; }}
    @keyframes pulse {{ 0%,100% {{ transform: scale(1); filter: drop-shadow(0 0 4px #ffd166); }} 50% {{ transform: scale(1.18); filter: drop-shadow(0 0 14px #ffd166); }} }}
    .glow {{ animation: glow 3s ease-in-out infinite; }}
    @keyframes glow {{ 0%,100% {{ opacity:.35; }} 50% {{ opacity:.7; }} }}
    .title {{ font: 800 54px {MONO}; fill:url(#gold); }}
    .h {{ font: 700 15px {MONO}; fill:#ffd166; letter-spacing:4px; }}
    .num {{ font: 800 34px {MONO}; fill:#e8f1ff; }}
    .t {{ font: 500 16px {MONO}; fill:#cdeccf; white-space:pre; }}
    .pill {{ font: 700 14px {MONO}; }}
    .card {{ animation: pop .6s cubic-bezier(.2,1.4,.4,1) both; }}
    @keyframes pop {{ from {{ opacity:0; transform: translateY(18px); }} to {{ opacity:1; transform: none; }} }}
    .won {{ transform-box: fill-box; transform-origin: center; animation: pulse 2.4s ease-in-out infinite; }}
    .shine {{ animation: shine 2.5s linear infinite; }}
    @keyframes shine {{ from {{ transform: translateX(-200px); }} to {{ transform: translateX(900px); }} }}
    .fade {{ animation: fade 1s ease both; }}
    @keyframes fade {{ from {{ opacity:0; }} to {{ opacity:1; }} }}
  </style>
  <defs>
    <linearGradient id="sky" x1="0" y1="0" x2="0" y2="1">
      <stop offset="0" stop-color="#0b1026"/><stop offset=".25" stop-color="#1a2a4f"/><stop offset="1" stop-color="#0b1026"/>
    </linearGradient>
    <linearGradient id="gold" x1="0" y1="0" x2="1" y2="0">
      <stop offset="0" stop-color="#ffd166"/><stop offset=".5" stop-color="#fff3b0"/><stop offset="1" stop-color="#ffd166"/>
    </linearGradient>
    <linearGradient id="bar" x1="0" y1="0" x2="1" y2="0">
      <stop offset="0" stop-color="#06d6a0"/><stop offset="1" stop-color="#ffd166"/>
    </linearGradient>
    <linearGradient id="gleam" x1="0" y1="0" x2="1" y2="0">
      <stop offset="0" stop-color="#fff" stop-opacity="0"/><stop offset=".5" stop-color="#fff" stop-opacity=".35"/><stop offset="1" stop-color="#fff" stop-opacity="0"/>
    </linearGradient>
    <radialGradient id="halo"><stop offset="0" stop-color="#ffd166" stop-opacity=".5"/><stop offset="1" stop-color="#ffd166" stop-opacity="0"/></radialGradient>
    <clipPath id="barclip"><rect x="50" y="682" width="800" height="16" rx="8"/></clipPath>
    {"".join(clips)}
  </defs>

  <rect width="{W}" height="{H}" rx="20" fill="url(#sky)"/>
  {sky}

  <!-- En-tête -->
  {tree}
  <text x="58" y="112" class="title">Advent of Code</text>
  <text x="60" y="150" style="font:700 26px {MONO}; fill:#ff4d6d; letter-spacing:6px">— 2026 —</text>
  <g class="fade" style="animation-delay:.3s">
    <rect x="58" y="176" width="150" height="30" rx="15" fill="#512BD4"/>
    <text x="133" y="196" text-anchor="middle" class="pill" fill="#fff">C# · .NET 10</text>
    <rect x="220" y="176" width="112" height="30" rx="15" fill="none" stroke="#06d6a0" stroke-width="1.5"/>
    <text x="276" y="196" text-anchor="middle" class="pill" fill="#06d6a0">12 jours</text>
    <rect x="344" y="176" width="112" height="30" rx="15" fill="none" stroke="#ffd166" stroke-width="1.5"/>
    <text x="400" y="196" text-anchor="middle" class="pill" fill="#ffd166">★ {total} / 24</text>
  </g>
  <path d="M0 262 Q 200 244 420 260 T 900 252 V 290 H 0 Z" fill="#e8f1ff" opacity=".9"/>

  <!-- Calendrier -->
  <text x="50" y="338" class="h fade" style="animation-delay:.5s">CALENDRIER DE L'AVENT</text>
  {"".join(cards)}

  <!-- Progression -->
  <g class="fade" style="animation-delay:1.4s">
    <text x="50" y="668" class="h">PROGRESSION</text>
    <text x="850" y="668" text-anchor="end" class="h">{total} / 24 ★</text>
    <rect x="50" y="682" width="800" height="16" rx="8" fill="#16224a" stroke="#2b3b6e"/>
    <g clip-path="url(#barclip)">
      <rect x="50" y="682" height="16" width="0" fill="url(#bar)">
        <animate attributeName="width" from="0" to="{800 * pct:.0f}" begin="1.6s" dur="1.6s" fill="freeze" calcMode="spline" keySplines=".2 .8 .2 1" keyTimes="0;1"/>
      </rect>
      <rect class="shine" x="50" y="682" width="120" height="16" fill="url(#gleam)"/>
    </g>
  </g>

  <!-- Terminal -->
  <text x="50" y="{term_y - 14}" class="h fade" style="animation-delay:1.6s">LANCER UNE SOLUTION</text>
  <g class="fade" style="animation-delay:1.7s">
    <rect x="50" y="{term_y}" width="800" height="196" rx="12" fill="#070b1c" stroke="#2b3b6e"/>
    <circle cx="74" cy="{term_y + 20}" r="6" fill="#ff5f57"/><circle cx="94" cy="{term_y + 20}" r="6" fill="#febc2e"/><circle cx="114" cy="{term_y + 20}" r="6" fill="#28c840"/>
    <text x="450" y="{term_y + 25}" text-anchor="middle" style="font:500 13px {MONO}; fill:#5d6b98">zsh — advent-of-code</text>
    {"".join(term_lines)}
  </g>

  <!-- Structure -->
  <text x="50" y="{st_y - 14}" class="h fade" style="animation-delay:1.9s">STRUCTURE</text>
  <g class="fade" style="animation-delay:2s">
    <rect x="50" y="{st_y}" width="800" height="196" rx="12" fill="#16224a" stroke="#2b3b6e"/>
    {structure}
  </g>

  <!-- Pied de page -->
  <path d="M0 {H - 52} Q 220 {H - 72} 450 {H - 54} T 900 {H - 60} V {H - 20} Q 900 {H} 880 {H} H 20 Q 0 {H} 0 {H - 20} Z" fill="#e8f1ff"/>
  <text x="450" y="{H - 18}" text-anchor="middle" style="font:600 14px {MONO}; fill:#1a2a4f">fait avec ☕ et C# · adventofcode.com</text>

  {flakes}
</svg>
'''
Path(__file__).with_name("readme.svg").write_text(svg, encoding="utf-8")
print(f"readme.svg généré — {total} / 24 étoiles")
