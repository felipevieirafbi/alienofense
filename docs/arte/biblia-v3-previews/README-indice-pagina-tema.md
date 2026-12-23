# Índice de Previews — Bíblia de Arte v3.4 (Provisória)

Status: **PROVISÓRIO** — aguardando auditoria visual de Felipe + Brainiac. Zero commit, push, gasto ou divulgação externa.

> **Logo Oficial Única (correção Felipe 22/12/2026):** a **única** logo oficial permitida é **`docs/arte/logo-v3/principais/logo-v3-04.png`** (e seu recorte alfa limpo `logo_v3_04_clean.png`). Os arquivos `logo-referencia-brainiac.png`, `simbolo-v3-02.png`, `horizontal-v3-01.png` e `chrono-coalition-logo-grey-gemas.png` **não** são a logo oficial e foram removidos de `100%` das páginas da Bíblia v3.4 (`0` referências no HTML e no `_CACHE_MAP`).

## Versões PDF geradas da mesma fonte HTML (v3.4)
- **Master (alta definição):** `../../chrono-coalition-biblia-v3-provisoria-master.pdf` — **239.621.555 B (228,52 MB)**, `50` páginas `16in × 9in` (`1152×648 pt`), `0` erros/avisos MuPDF.
- **Leve (compartilhar):** `../../chrono-coalition-biblia-v3-provisoria-leve.pdf` — **13.810.896 B (13,17 MB)**, `1920×1080` JPEG q=`80` (alfa/gradientes achatados, dentro do teto `<= 20 MB`), `50` páginas, `0` erros/avisos MuPDF.
- **Histórico preservado intacto:** `chrono-coalition-biblia-v1.pdf`, `chrono-coalition-biblia-v2-provisoria.pdf`, backups `02a/02b-v33-naves-genericas.png` em `docs/arte/conjunto/descartes/` e as `11` plantas em `docs/arte/mapas/cartografia-eras/` não foram alterados.
- **Catálogo das 11 plantas cartográficas Unity:** [README-cartografia-eras.md](../mapas/cartografia-eras/README-cartografia-eras.md) (`mapa-00` em `p45`, `mapa-01..10` em `p26,p28,...,p44`).

## Changelog v3.4 (página a página)
- **`p01`:** Capa `02b` full-bleed atualizada com as **6 naves oficiais** em órbita (Grey, Anunaki, Reptiliano, Arcturiano, Nórdico, Mantis; 3 naves genéricas removidas) + **`logo_v3_04_clean.png`** (`29 px` livres sobre o brilho do halo do Grey / `41 px` acima da esfera sólida); badge `V3.4`.
- **`p02`:** Backdrop vetorial `opening` (astrolábio), marca d'água trocada para **`logo_v3_04_clean.png`** (`opacity: .055`), cantoneiras douradas e box `EDIÇÃO V3.4 DUAL (MASTER + LEVE)`.
- **`p03`:** Spread substituído por `v34_logo_p03.render_p03_logo()` — foco exclusivo em **`logo-v3-04.png`** (`1024×1024`) e **`logo_v3_04_clean.png`** (`890×943` RGBA, testes `96/48 px` e `P&B`), regras invioláveis da marca, 6 gemas SVG (`12h → 10h`) e 8 swatches. Zero `simbolo-v3-02`, zero `horizontal-v3-01`, zero `logo-referencia-brainiac`.
- **`p04`:** Spread substituído por `v34_editorial_theme.render_p04_acts()` — paleta obsidiana-cósmica + ouro antigo, numerais romanos `I/II/III` (`158 px`), títulos condensados `35 px`, epígrafe `Georgia` emoldurada, barras `RIO`, fita das 10 eras e preservando `era-{1,6,10}_graded.png` vivas.
- **`p05`:** Spread substituído por `v34_editorial_theme.render_p05_heroes()` — plintos esculturais com topo metálico na cor de cada raça, guias `0,0/1,0/2,0 m` calibradas, `turn_front.png` coloridos em escala real Unity e faixa dos 6 verbos únicos.
- **`p06–p23`:** Backdrops vetoriais `hero` com wireframe facetado da gema da raça (`z-index` limpo atrás dos painéis); `p06/09/12/15/18/21` com cantoneiras metálicas e `enhance_hero_eyebrow`. Todos os `215/215` recortes RGBA, grade `3×3`, `5` filhotes do Mantis (`p19`), `72/72` skins e stats `0–10` preservados intactos.
- **`p24`:** Backdrop `acts` + filete ouro→ciano no cabeçalho; fita contínua `era-1..10_graded.png` preservada.
- **`p25, p27, p29, p31, p33, p35, p37, p39, p41, p43`:** Backdrops topográficos `era` com rosa-dos-ventos `N/L/S/O` atrás dos painéis; dioramas e `70/70` recortes RGBA limpos preservados.
- **`p26, p28, p30, p32, p34, p36, p38, p40, p42, p44`:** Plantas cartográficas `1:1 Unity` mantidas 100% intactas (apenas `folio-slim` atualizado para `V3.4` com dígitos em `Bahnschrift`).
- **`p45–p48`:** Backdrops temáticos `base`, `client`, `campaign2` (malha neural hexagonal) e `endings` (arcos de aurora temporal); `mapa-00`, `8` telas PT-BR, `Campanha 2` e `6 Finais` intactos.
- **`p49`:** Backdrop técnico `appendix`; referências 'Logo v3' atualizadas para `logo-v3-04`; sombras `#151B3D` e tabela `0–10` preservadas.
- **`p50`:** Astrolábio dourado (`closing`) + **`logo_v3_04_clean.png`** (`290 px`) + selo `Bíblia V3.4 · 50 Spreads · +11 Plantas Cartográficas Unity · Edição Dual (Master + Leve)`.
- **Tipografia & Tema (`V34_CSS`):** `Bahnschrift` condensado + `EngraversGothic BT` nos eyebrows/fólios (dígitos em `Bahnschrift` para evitar `1`/`I`), `Georgia` itálico, filete metálico ouro→ciano nos fólios com losango central, zero `-webkit-background-clip: text`.
- **Base herdada (v3.3 → v3.3.2):** `215` recortes RGBA de heróis (grade `3×3` nativa, medalhões escuros, `action_1_cut`, `2` cards de nave separados, `5` filhotes chibi distintos do Mantis) e `70` recortes RGBA limpos das 10 eras, incluindo todas as limpezas cirúrgicas dos patches `v3.3.1` e `v3.3.2`.

## Mapa página → tema (`p01.jpg`..`p50.jpg`, todos `1600×900` e `<= 1 MB`)

| Página | Seção | Tema | Notas / Alterações (v3.4) | Arquivo | Tamanho |
|---|---|---|---|---|---|
| **p01** | Abertura | Capa — Key Art (6 Naves Oficiais) & logo-v3-04 | **v3.4:** `02b` full-bleed com as **6 naves oficiais** em órbita + `logo_v3_04_clean.png` (`29 px` livres sobre o brilho do halo do Grey) + badge `V3.4` | [p01.jpg](p01.jpg) | 341 KB |
| **p02** | Abertura | Sumário & O Jogo em 1 Página | **v3.4:** backdrop astrolábio + marca d'água `logo_v3_04_clean.png` (`5,5%`) + cantoneiras douradas + box `EDIÇÃO V3.4 DUAL (MASTER + LEVE)` | [p02.jpg](p02.jpg) | 169 KB |
| **p03** | Identidade | Logo Oficial (logo-v3-04) & 6 Gemas | **v3.4:** redesenhado exclusivamente em torno de **`logo-v3-04.png`** + `logo_v3_04_clean.png` (testes `96/48 px` e `P&B`), full-frame original, regras invioláveis, 6 gemas SVG e 8 swatches (zero `simbolo-v3-02` / `horizontal-v3-01` / `logo-referencia-brainiac`) | [p03.jpg](p03.jpg) | 222 KB |
| **p04** | História | Três Atos & Canon | **v3.4:** tipografia monumental (`I/II/III` `158 px`, títulos `35 px`), epígrafe `Georgia` emoldurada, `era-{1,6,10}_graded.png` vivas, barra `RIO`, fita das 10 eras e fólio `V3.4` | [p04.jpg](p04.jpg) | 274 KB |
| **p05** | Cap. I | Os Seis Heróis da Coalizão | **v3.4:** plintos esculturais com topo metálico na cor da raça, guias `0,0/1,0/2,0 m` calibradas, `turn_front.png` coloridos (`12h→10h`, Mantis bípede) e faixa dos 6 verbos únicos | [p05.jpg](p05.jpg) | 196 KB |
| **p06** | Grey (12h) | Splash, Stats & Expressões | **v3.4:** wireframe hexagonal atrás do painel direito, cantoneiras metálicas e eyebrow `enhance_hero_eyebrow` · 3 medalhões RGBA preservados | [p06.jpg](p06.jpg) | 216 KB |
| **p07** | Grey (12h) | Turnaround, Armas & Nave | **v3.4:** wireframe hexagonal de fundo + cantoneiras no card esquerdo · `turn_34`, `action_1_cut` e 2 cards de nave separados preservados | [p07.jpg](p07.jpg) | 215 KB |
| **p08** | Grey (12h) | Torres & 12 Skins | **v3.4:** wireframe hexagonal + filete no cabeçalho · grade `3×3` nativa RGBA e 12/12 skins preservadas | [p08.jpg](p08.jpg) | 171 KB |
| **p09** | Reptiliano (2h) | Splash, Stats & Expressões | **v3.4:** wireframe triangular atrás do painel direito + `enhance_hero_eyebrow` · 3 medalhões RGBA preservados | [p09.jpg](p09.jpg) | 227 KB |
| **p10** | Reptiliano (2h) | Turnaround, Armas & Nave | **v3.4:** wireframe triangular de fundo + cantoneiras · `turn_34`, `action_1_cut` e 2 cards de nave separados preservados | [p10.jpg](p10.jpg) | 232 KB |
| **p11** | Reptiliano (2h) | Torres & 12 Skins | **v3.4:** wireframe triangular + filete no cabeçalho · grade `3×3` nativa RGBA e 12/12 skins preservadas | [p11.jpg](p11.jpg) | 181 KB |
| **p12** | Arcturiano (4h) | Splash, Stats & Expressões | **v3.4:** wireframe gota atrás do painel direito + `enhance_hero_eyebrow` · 3 medalhões RGBA preservados | [p12.jpg](p12.jpg) | 226 KB |
| **p13** | Arcturiano (4h) | Turnaround, Armas & Nave | **v3.4:** wireframe gota de fundo + cantoneiras · `turn_34` limpo (`v3.3.2`) e 2 cards de nave separados preservados | [p13.jpg](p13.jpg) | 208 KB |
| **p14** | Arcturiano (4h) | Torres & 12 Skins | **v3.4:** wireframe gota + filete no cabeçalho · grade `3×3` nativa RGBA e 12/12 skins preservadas | [p14.jpg](p14.jpg) | 171 KB |
| **p15** | Anunaki (6h) | Splash, Stats & Expressões | **v3.4:** wireframe quadrado atrás do painel direito + `enhance_hero_eyebrow` · 3 medalhões RGBA preservados | [p15.jpg](p15.jpg) | 234 KB |
| **p16** | Anunaki (6h) | Turnaround, Armas & Nave | **v3.4:** wireframe quadrado de fundo + cantoneiras · `turn_34` limpo (`v3.3.2`) e 2 cards de nave separados preservados | [p16.jpg](p16.jpg) | 224 KB |
| **p17** | Anunaki (6h) | Torres & 12 Skins | **v3.4:** wireframe quadrado + filete no cabeçalho · grade `3×3` nativa RGBA e 12/12 skins preservadas | [p17.jpg](p17.jpg) | 170 KB |
| **p18** | Mantis (8h) | Splash, Stats & Expressões | **v3.4:** wireframe oval atrás do painel direito + `enhance_hero_eyebrow` · texto enxame chibi e 3 medalhões RGBA preservados | [p18.jpg](p18.jpg) | 235 KB |
| **p19** | Mantis (8h) | Turnaround, Armas & Nave | **v3.4:** wireframe oval de fundo + cantoneiras · Mantis bípede + **5 filhotes distintos (`swarm_1..5.png`)** intactos | [p19.jpg](p19.jpg) | 210 KB |
| **p20** | Mantis (8h) | Torres & 12 Skins | **v3.4:** wireframe oval + filete no cabeçalho · grade `3×3` nativa RGBA e 12/12 skins preservadas | [p20.jpg](p20.jpg) | 175 KB |
| **p21** | Nórdico (10h) | Splash, Stats & Expressões | **v3.4:** wireframe losango atrás do painel direito + `enhance_hero_eyebrow` · selo `10H · APAGAR` e 3 medalhões RGBA preservados | [p21.jpg](p21.jpg) | 203 KB |
| **p22** | Nórdico (10h) | Turnaround, Armas & Nave | **v3.4:** wireframe losango de fundo + cantoneiras · `turn_34`, `action_1_cut` e 2 cards de nave separados preservados | [p22.jpg](p22.jpg) | 186 KB |
| **p23** | Nórdico (10h) | Torres & 12 Skins | **v3.4:** wireframe losango + filete no cabeçalho · grade `3×3` nativa RGBA e 12/12 skins preservadas | [p23.jpg](p23.jpg) | 162 KB |
| **p24** | Cap. II | Panorama das 10 Eras | **v3.4:** backdrop `acts` no cabeçalho + filete ouro→ciano · fita contínua `era-1..10_graded.png` preservada | [p24.jpg](p24.jpg) | 265 KB |
| **p25** | Era 01 | Primitiva — Visual | **v3.4:** backdrop topográfico + rosa-dos-ventos `N/L/S/O` · diorama e 7 recortes RGBA limpos preservados | [p25.jpg](p25.jpg) | 254 KB |
| **p26** | Era 01 | Primitiva — Planta Cartográfica | `mapa-01-era-primitiva.png` intacto (`1:1 Unity`, zero sobreposição) · `folio-slim` `V3.4` | [p26.jpg](p26.jpg) | 233 KB |
| **p27** | Era 02 | Egito Antigo — Visual | **v3.4:** backdrop topográfico + rosa-dos-ventos · diorama e recortes RGBA limpos preservados | [p27.jpg](p27.jpg) | 253 KB |
| **p28** | Era 02 | Egito Antigo — Planta Cartográfica | `mapa-02-era-egito.png` intacto (`1:1 Unity`) · `folio-slim` `V3.4` | [p28.jpg](p28.jpg) | 233 KB |
| **p29** | Era 03 | Clássica — Visual | **v3.4:** backdrop topográfico + rosa-dos-ventos · diorama e recortes RGBA limpos preservados | [p29.jpg](p29.jpg) | 260 KB |
| **p30** | Era 03 | Clássica — Planta Cartográfica | `mapa-03-era-classica.png` intacto (`1:1 Unity`) · `folio-slim` `V3.4` | [p30.jpg](p30.jpg) | 238 KB |
| **p31** | Era 04 | Medieval — Visual | **v3.4:** backdrop topográfico + rosa-dos-ventos · diorama e recortes RGBA limpos preservados | [p31.jpg](p31.jpg) | 237 KB |
| **p32** | Era 04 | Medieval — Planta Cartográfica | `mapa-04-era-medieval.png` intacto (`1:1 Unity`) · `folio-slim` `V3.4` | [p32.jpg](p32.jpg) | 228 KB |
| **p33** | Era 05 | Navegações — Visual | **v3.4:** backdrop topográfico + rosa-dos-ventos · diorama e recortes RGBA limpos preservados | [p33.jpg](p33.jpg) | 227 KB |
| **p34** | Era 05 | Navegações — Planta Cartográfica | `mapa-05-era-navegacoes.png` intacto (`1:1 Unity`) · `folio-slim` `V3.4` | [p34.jpg](p34.jpg) | 241 KB |
| **p35** | Era 06 | Industrial — Visual | **v3.4:** backdrop topográfico + rosa-dos-ventos · diorama e recortes RGBA limpos preservados | [p35.jpg](p35.jpg) | 240 KB |
| **p36** | Era 06 | Industrial — Planta Cartográfica | `mapa-06-era-industrial.png` intacto (`1:1 Unity`) · `folio-slim` `V3.4` | [p36.jpg](p36.jpg) | 243 KB |
| **p37** | Era 07 | Guerras — Visual | **v3.4:** backdrop topográfico + rosa-dos-ventos · diorama e recortes RGBA limpos preservados | [p37.jpg](p37.jpg) | 204 KB |
| **p38** | Era 07 | Guerras — Planta Cartográfica | `mapa-07-era-guerras.png` intacto (`1:1 Unity`) · `folio-slim` `V3.4` | [p38.jpg](p38.jpg) | 237 KB |
| **p39** | Era 08 | Atual — Visual | **v3.4:** backdrop topográfico + rosa-dos-ventos · diorama e recortes RGBA limpos preservados | [p39.jpg](p39.jpg) | 227 KB |
| **p40** | Era 08 | Atual — Planta Cartográfica | `mapa-08-era-atual.png` intacto (`1:1 Unity`) · `folio-slim` `V3.4` | [p40.jpg](p40.jpg) | 234 KB |
| **p41** | Era 09 | Futura Próxima — Visual | **v3.4:** backdrop topográfico + rosa-dos-ventos · diorama e recortes RGBA limpos preservados | [p41.jpg](p41.jpg) | 232 KB |
| **p42** | Era 09 | Futura Próxima — Planta Cartográfica | `mapa-09-era-futura-proxima.png` intacto (`1:1 Unity`) · `folio-slim` `V3.4` | [p42.jpg](p42.jpg) | 238 KB |
| **p43** | Era 10 | Cascata — Visual | **v3.4:** backdrop topográfico + rosa-dos-ventos · diorama e recortes RGBA limpos preservados | [p43.jpg](p43.jpg) | 213 KB |
| **p44** | Era 10 | Cascata — Planta Cartográfica | `mapa-10-era-cascata.png` intacto (`1:1 Unity`) · `folio-slim` `V3.4` | [p44.jpg](p44.jpg) | 239 KB |
| **p45** | Cap. III | Base / Início da Coalizão (48×36 m) | **v3.4:** backdrop tático `base` (radar) · `mapa-00` intacto + `03b_dusk` + `01a` · fólio `V3.4` | [p45.jpg](p45.jpg) | 252 KB |
| **p46** | Produto | Cliente & Menus Completo | **v3.4:** backdrop tático `client` · 8 telas PT-BR intactas (`art-01..08`), zero Versus · fólio `V3.4` | [p46.jpg](p46.jpg) | 255 KB |
| **p47** | Expansão | Campanha 2 (Humano 2.0 → 5.0) | **v3.4:** backdrop neural hexagonal violeta/âmbar · grade 2×2 e ressalva `3.0` intactas · fólio `V3.4` | [p47.jpg](p47.jpg) | 296 KB |
| **p48** | Epílogos | Os 6 Finais por Raça | **v3.4:** backdrop arcos de aurora temporal · grade 3×2 `graded/finais/01..06_graded.png` · fólio `V3.4` | [p48.jpg](p48.jpg) | 311 KB |
| **p49** | Apêndice | Seis Sombras, Stats & Portões | **v3.4:** backdrop técnico `appendix` · refs atualizadas para `logo-v3-04` · sombras `#151B3D` e tabela `0–10` | [p49.jpg](p49.jpg) | 162 KB |
| **p50** | Fecho | Contracapa Editorial | **v3.4:** astrolábio dourado + **`logo_v3_04_clean.png`** (`290 px`) + selo `Bíblia V3.4 · 50 Spreads · +11 Plantas Cartográficas Unity · Edição Dual (Master + Leve)` | [p50.jpg](p50.jpg) | 126 KB |

## Assets reduzidos para auditoria (`assets-reduzidos/`, todos `<= 1 MB`)

| Arquivo | Tamanho |
|---|---|
| [02a-key-art-sem-logo.jpg](assets-reduzidos/02a-key-art-sem-logo.jpg) | 373 KB |
| [02b-key-art-com-logo-v3.jpg](assets-reduzidos/02b-key-art-com-logo-v3.jpg) | 389 KB |
| [evento-era-1-manada.jpg](assets-reduzidos/evento-era-1-manada.jpg) | 326 KB |
| [evento-era-4-cheia-catapulta.jpg](assets-reduzidos/evento-era-4-cheia-catapulta.jpg) | 405 KB |
| [evento-era-6-trem-fuligem.jpg](assets-reduzidos/evento-era-6-trem-fuligem.jpg) | 361 KB |
| [grey-01-turnaround.jpg](assets-reduzidos/grey-01-turnaround.jpg) | 226 KB |
| [nordico-01-turnaround.jpg](assets-reduzidos/nordico-01-turnaround.jpg) | 202 KB |
| [nordico-08a-torres.jpg](assets-reduzidos/nordico-08a-torres.jpg) | 185 KB |
