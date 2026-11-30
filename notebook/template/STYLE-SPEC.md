# STYLE-SPEC: "Arhitekture neuronskih mreža – skripta" (study-notes page)

Files: `original.html` (exact copy, 1313 lines, 175,039 bytes, single page, no supporting files), `template.html` (same page, placeholder content; lines 1-116 CSS/MathJax and the whole script body from `function el(` to `</script>` are byte-identical to the original).
Runtime capabilities declared: NONE (no `window.claude.*`, no contract pin). External: Google Fonts CSS (Inter 400/500/600/700, JetBrains Mono 400/500), MathJax 3.2.2 `tex-svg.min.js` (cdnjs, async). Only browser storage: localStorage `nnTheme`, `nnSrc2`.

## 1. Document skeleton (order matters)
1. Host-injected `<head>` reset style (color-scheme:light, safe-area padding, `[hidden]` rule). Keep as is.
2. `<title>`, `<meta name="claude:viewport-fit-sides" content="cover">`, Google Fonts `<link>`.
3. One big `<style>` (lines 5-112), then `<script>window.MathJax={tex:{inlineMath:[['\\(','\\)']],displayMath:[['\\[','\\]']]},svg:{fontCache:'global',displayAlign:'center'}};</script>` and the MathJax script tag.
4. `<div id="bar">` (reading progress, fixed top 3px).
5. `<div class="shell">` containing `<nav class="rail" id="rail">` (header `.rh` with title span "Kazalo" + `#railX` button "Zatvori"; empty `#railBody` filled by JS) and `<main>`.
6. `<main>`: `p.kick`, `h1`, `p.intro`, `div.howto`, `ol.toc#toc` (empty, filled by JS), then `section.chapter#chN` x5 (ch1..ch5), then `section.chapter.src-index#sources`.
7. After `</main></div>`: `<div id="card" hidden role="dialog" aria-label="Izvor">` (source popover), `.dock` toolbar (3 buttons), then the `<script>`.
Chapter anchors are `#ch1..#ch5` and `#sources`; h3 ids are auto-generated `chN-sJ` by JS (J = 0-based index of h3 in chapter). Deep link `#ch2` works through native anchors + `html{scroll-behavior:smooth;scroll-padding-top:24px}`.

## 2. Design tokens
Spacing unit `--u:8px` (all paddings/margins are multiples of 8; 4/6/12 occasionally). Single column `max-width:680px`, body side padding `max(16px, safe-area)`. `main` padding `64px 0 160px` (bottom room for dock).

| Token | Light | Dark |
|---|---|---|
| --bg | #ffffff | #0f1216 |
| --fg | #1f2328 | #e4e7eb |
| --muted | #5b6470 | #9aa3af |
| --faint | #8b94a1 | #6f7885 |
| --line | #e5e8ec | #242a32 |
| --soft | #f5f7f9 | #171b21 |
| --accent | #1457d2 | #7fa9ff |
| --accent-soft | #eaf1fd | #17233b |
| --nbc (notebook ref green) | #1a6b45 | #6fcf9f |
| --warn (own-note amber) | #8a5a00 | #f0c377 |
| --warn-soft | #fdf3dc | #2e2511 |

Dark mode: `@media (prefers-color-scheme: dark){:root:not([data-theme="light"]){...; color-scheme:dark}}` plus `:root[data-theme="dark"]{...}` (same values). Theme toggle sets `data-theme` on `<html>`.

Fonts: `--sans:'Inter',system-ui,-apple-system,'Segoe UI',sans-serif`; `--mono:'JetBrains Mono',ui-monospace,Menlo,monospace`. Body 17px/1.7, weight 400, antialiased.
Type scale (nothing outside it): `--xs:12px --s:14px --base:17px --lede:20px --h3:22px --h2:32px --h1:44px`. Layout vars `--rail:288px` (unused), `--top:52px` (unused).
Radii: 12px (callout, howto, pre, card), 6-8px (code, tags, small buttons), 999px (dock, dock buttons), 4px (own-text). Shadows: dock `0 8px 28px rgba(0,0,0,.28)`; rail open `0 0 48px rgba(0,0,0,.25)`; card `0 16px 48px rgba(0,0,0,.22)`. Focus ring: `2px solid var(--accent)`, offset 2px (dock buttons -2px inset). Transition: only rail `transform .2s`.

## 3. Typography rules
- `h1` 44/1.12, -0.025em, 700, mb16, text-wrap:balance. `p.kick` 12px 600 .04em accent, mb8. `p.intro` / `.lede` 20/1.6 muted (intro mb32, lede mb24).
- `section.chapter` padding-top 96px (first-of-type 64px); `section.chapter>h2` 32/1.2, -0.02em, 700, mb24.
- `h3` 22/1.3, -0.012em, 650, margin 56 0 16. `h4` 17 600 margin 32 0 8. `h5` 17 600 muted margin 24 0 8.
- `p` mb16. `ul,ol` padding-left 24, mb16; `li` mb8, padding-left 4; nested list margin-top 8.
- `b,strong` 600. `code` mono .85em, bg --soft, padding 2px 6px, radius 6. `pre` bg --soft, radius 12, padding 16 24, 14px/1.6, overflow-x auto, margin 24 0; `pre code` resets.

## 4. Component catalogue
| Component | Purpose | Markup | CSS |
|---|---|---|---|
| Progress bar | scroll progress | `<div id="bar" aria-hidden="true"></div>` | `#bar` fixed top, 3px, accent, width set by JS |
| Cover block | kicker, title, intro | `<p class="kick">..</p><h1>..</h1><p class="intro">..</p>` | `.kick,h1,.intro` |
| How-to box | reading instructions | `<div class="howto"><p>..</p></div>` | `.howto` soft bg, radius 12, pad 16/24, 14px |
| Chapter TOC | list of chapters on cover | `<ol class="toc" id="toc"></ol>` (JS fills `li>a>span`) | `.toc` top+bottom hairlines, links 17px 500, hover span turns accent |
| Chapter | content unit | `<section id="ch1" class="chapter"><h2>..</h2><p class="lede">..</p>..</section>` | `section.chapter` |
| Sections | headings | `h3` (nav entries), `h4`, `h5` | see 3 |
| Callout | key idea / warning | `<div class="callout"><p><b>Ključna ideja.</b> text</p></div>` or `<div class="callout"><b>Pazi.</b> text</div>` (no inner p). Labels used: "Ključna ideja.", "Pazi.", "Što naučiti." | `.callout` --accent-soft bg, radius 12, pad 16/24, margin 24 0; last child mb 0 |
| Table | data | `<div class="tw"><table><tr><th>..</th></tr><tr><td>..</td></tr></table></div>` (sometimes thead/tbody; empty top-left `<th></th>` for matrices; row headers as `th` in rows) | `.tw` scrolls x; `table` 14px, only bottom hairlines, header 12px 600 muted with 1px --fg bottom border, nowrap |
| Display equation | MathJax block | `<span class="eq">\[ ... \]</span>`; source tag may sit inside the span after the `\]` | `.eq` block, centered, margin 16 0 |
| Inline math | | `\( ... \)` in text/tables | `mjx-container:not([display]){white-space:nowrap}` |
| Code block | | `<pre><code>..</code></pre>` (escape `<` as `&lt;`) | `pre`, `pre code` |
| Inline code | | `<code>..</code>` | `code` |
| Source tag | citation chip | `<span class="ref" data-k="s:p02:17"></span>` (lecture p02, slide 17) or `data-k="n:02-perceptron__perceptron:28"` (notebook key, cell 28). Adjacent tags merge into one chip (JS). Static examples: `<span class="ref">text</span>`, `<span class="ref nb">text</span>` | `.ref` 12px, faint, 1px --line border, radius 6, pad 2/6, margin-left 4, inline-block; `.nb` green; hover/`.open` soft bg; `body.no-src .ref{display:none}` |
| Own-note tag | marks non-source explanation | `<span class="own-tag">vlastito objašnjenje</span>` | `.own-tag` 12px 600 uppercase amber chip |
| Own-text highlight | the own-note text | `<span class="own-text">..</span><span class="own-tag">..</span>` | `.own-text` --warn-soft bg, radius 4, box-decoration clone |
| Source popover | opens on tag click | `<div id="card" hidden role="dialog">` built by JS: `.it` blocks with `h5` title and `.row` (`.k` label, `.v` mono path, "Kopiraj" button) | `#card`, `#card .row` grid 96px/1fr/auto; fixed, width min(480px, 100vw-32px), max-height min(70vh,520px) |
| Sources index | final chapter | `<section class="chapter src-index" id="sources"><h2>Popis izvora</h2><p class="lede">..</p><div class="tw"><table>4 cols</table></div></section>` | `.src-index td:nth-child(2),(3)` mono 12px, min-width 180px |
| Dock | floating toolbar | `<div class="dock" role="toolbar">` with `#railBtn` (hamburger icon, "Kazalo"), `span.sep`, `#srcBtn` (bookmark icon, "Izvori", aria-pressed), `span.sep`, `#theme` (half-filled circle, "Tema") | `.dock` fixed bottom center, bg --fg / text --bg (inverts per theme), pill, pad 4, buttons 14px 500 pad 12/16; unpressed source button opacity .75, pressed fills bookmark (`.bm`), hides slash (`.sl`) |
| Rail (TOC drawer) | navigation | `<nav class="rail" id="rail">` filled by JS: `a.ch` per chapter, `div.grp` with `a.sec` per h3 | `nav.rail` fixed left, width min(340px,90vw), slides in via `body.rail-on`; `a.on` accent on accent-soft; only current chapter's `.grp.open` shown |

No figures, images, SVG diagrams, tabs, quizzes or interactive widgets exist in the page body (the "live demo" is described in text only). The only SVGs are the three 16x16 dock icons (stroke currentColor 1.5, round caps).

## 5. JS behaviours (all in the final `<script>`, no libraries)
1. Data: `DECK` = `{pNN:{titles:{slideNo:title}}}` (lecture slide titles), `NB` = `{notebookKey:{path,chip,label,figs:{cell:imagePath}}}`.
2. Merge consecutive `.ref[data-k]` siblings (skipping whitespace text) into the first, with `data-keys` list.
3. Chip label: same source -> `Pred. N · sl. a, b, c` (more than 4: first 3 + ` i još K`); notebook -> `<chip> · ćel. n`; mixed -> `K izvora`. Notebook chips get class `nb`, chips get tabindex 0 and role button.
4. Click chip -> popover positioned under the chip (flips above if no room), toggles on second click, Esc / outside click closes. Lecture items show title, slide png path `theory/sources/slides/pNN/s-NN.png`, pdf path, transcript path; notebook items show title, notebook path, transcript `theory/notebooks/<key>.md (## Cell NN)`, optional figure path. "Kopiraj" copies via clipboard (labels "Kopirano"/"Označi"). Enter/Space activates focused chip.
5. TOC: for each `section.chapter` with an h2 -> rail `a.ch` + `div.grp#g-chN`; h3s get ids `chN-sJ` and rail `a.sec`; non-source chapters also get a cover `ol.toc` entry.
6. Scroll (rAF-throttled, passive): progress bar width; active heading = last heading whose top < 30% viewport height; opens only its chapter group; toggles `.on`.
7. Rail open/close: `#railBtn` toggles `body.rail-on` and aria-expanded; closes via `#railX`, link click, outside click, Esc.
8. Source toggle `#srcBtn`: toggles `body.no-src`, aria-pressed; persisted in localStorage `nnSrc2` ('1'/'0'); default on.
9. Theme toggle `#theme`: flips between light and dark (initial from `matchMedia` if no attribute), sets `html[data-theme]`, persisted in `nnTheme`. All storage in try/catch.
10. `upd()` is called once at the end.
UI strings in Croatian (kept verbatim in template): Kazalo, Zatvori, Izvori, Tema, Kopiraj, Kopirano, Označi, Pred., sl., ćel., "i još", "izvora", Predavanje, slajd, Bilježnica, Transkripcija, Slika slajda, Slika izlaza, Popis izvora, aria labels.

## 6. Responsive and print rules
Single fluid column, no breakpoints that work: the stylesheet is TRUNCATED in the stored artifact at its last line (`@media (max-width:600px){@media (prefers-reduced-motion:reduce){html{scroll-behavior:auto}.shell,nav.rail,.dock .track,</style>`). The browser therefore drops those unclosed rules; the template keeps this exact text for byte-identity. Layout is still mobile-safe through `.tw` x-scroll, `pre` x-scroll, MathJax display overflow-x, `max-width:calc(100vw - 24px)` on the dock, `width:min(...)` on rail and card. If a new page should have working reduced-motion, close those braces properly (intended: reduced-motion disables smooth scroll and the rail transition).

## 7. Where content lives (swap only these)
- `<title>` (line 2) and `.kick`, `h1`, `.intro`, `.howto` text (lines 119-122).
- Chapters: every `section.chapter` (id, h2, lede, h3/h4/h5, p, ul/ol, tables, `.eq`, pre, callouts). Add or remove chapters freely; the rail and TOC are generated.
- Citation anchors: every `data-k` attribute must resolve against `DECK` (lecture keys `s:pNN:slide`) or `NB` (keys `n:<notebookKey>:cell`) in the script's first data line (`var DECK=...,NB=...;`). That line is the only content inside the script; also the path templates in `item()` (`theory/sources/slides/...`, `theory/lectures/...`, `theory/notebooks/...`) and label text in `label()` are content-ish strings.
- Sources index table in `#sources` (counts column is hand-written).
- localStorage keys `nnSrc2`/`nnTheme` and the Croatian UI strings are branding; change together if needed.
- If a page needs no citations: drop the `.ref` spans, `DECK/NB`, the `#srcBtn` group and `#sources`; all other JS stays valid (the `srcBtn` code would need removing too).
- Inline math uses `\( \)` and `\[ \]` only (MathJax configured with exactly those delimiters; `$` is not math).

## 8. Content conventions observed (for matching tone)
Croatian prose, short sentences, one idea each; each factual sentence ends with source tag(s); callout lead-ins "Ključna ideja.", "Pazi.", "Što naučiti."; chapters end with "Što naučiti" lists; notebook sections use h4 titles ("Što se gradi", "Predložak", "Eksperiment ...", "Što naučiti"); non-source explanations carry the amber tag.
