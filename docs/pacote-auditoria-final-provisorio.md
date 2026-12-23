# Pacote de Auditoria Final — CHRONO COALITION (PROVISÓRIO)

> [!WARNING]
> **STATUS: PROVISÓRIO — Aguardando auditoria e decisão peça a peça do Felipe**
> Este pacote consolida, com verificação independente diretamente em disco, todos os entregáveis até a **Bíblia de Arte v3.4**, os **11 mapas cartográficos Unity**, o **Sprint 9 (Cliente & Menus / Specs)** e os arquivos de apoio. **Nenhuma peça está aprovada em nome do Felipe.** Zero commit, push, publicação, gasto ou mensagem externa.

- **Data da consolidação:** 22/12/2026
- **Estado do repositório (`git rev-parse --short HEAD`):** `2b317a9` (preservado intacto)
- **Escopo de acesso desta verificação:** 100% somente leitura fora deste documento único
- **PDFs da Bíblia v3.4:** Master HD `239.621.555 B` (`228,52 MB`) · Leve mobile `13.810.896 B` (`13,17 MB`, dentro da meta `<= 20 MB`) · `50` páginas `1152×648 pt` · `0` erros/avisos MuPDF
- **Previews JPG:** `50/50` (`p01.jpg`–`p50.jpg`, máx. `349.241 B` `<= 1 MB`, total `11.494.579 B`)
- **Assets reduzidos:** `8/8` (`assets-reduzidos/`, máx. `414.392 B` `<= 1 MB`)
- **Integridade preservada:** `11/11` mapas cartográficos (`CARTO_DIFF = []`), `v1.pdf` e `v2-provisoria.pdf` intactos, `docs/arte/` originais intactos

---

## Seção 1 — Índice Único Verificado em Disco

Todos os links abaixo são **relativos a `docs/`**. Tamanhos em bytes, dimensões e contagens foram medidos diretamente em disco (`MB` = base binária `1024²`).

### 1.1 Bíblia de Arte v3.4 (Master HD + Leve Mobile) e Histórico

| Documento | Arquivo (link relativo) | Páginas / Formato | Tamanho exato | Status em disco |
|---|---|---|---|---|
| **Bíblia v3.4 — Master HD** | [chrono-coalition-biblia-v3-provisoria-master.pdf](chrono-coalition-biblia-v3-provisoria-master.pdf) | `50` págs · `1152×648 pt` (`16×9 in`) · `0` avisos MuPDF | `239.621.555 B` (`228,52 MB`) | OK |
| **Bíblia v3.4 — Leve mobile** | [chrono-coalition-biblia-v3-provisoria-leve.pdf](chrono-coalition-biblia-v3-provisoria-leve.pdf) | `50` págs · `1152×648 pt` (`1920×1080` q=80) · `0` avisos MuPDF | `13.810.896 B` (`13,17 MB` ≤ `20 MB`) | OK |
| Histórico — Bíblia v1 | [chrono-coalition-biblia-v1.pdf](chrono-coalition-biblia-v1.pdf) | `8` págs · `595.0×841.9 pt` | `10.800.470 B` (`10,30 MB`) | OK (intacto) |
| Histórico — Bíblia v2 provisória | [chrono-coalition-biblia-v2-provisoria.pdf](chrono-coalition-biblia-v2-provisoria.pdf) | `49` págs · `842.0×474.0 pt` | `21.959.361 B` (`20,94 MB`) | OK (intacto) |
| Índice página → tema (v3.4) | [README-indice-pagina-tema.md](arte/biblia-v3-previews/README-indice-pagina-tema.md) | Markdown (changelog v3.4 + histórico v3.3–v3.3.2) | `15.913 B` | OK |

### 1.2 Todos os 50 Previews JPG (`p01.jpg`–`p50.jpg`)

Todos os `50/50` previews em `arte/biblia-v3-previews/` existem em disco, têm resolução `1600×900` e ficam bem abaixo de `1 MB` (máx. `349.241 B`, total `11.494.579 B` / `10,96 MB`).

| Pág. | Seção | Tema | Link | Dimensões | Tamanho exato | Notas (README v3.4) |
|---|---|---|---|---|---|---|
| **p01** | Abertura | Capa — Key Art (6 Naves Oficiais) & logo-v3-04 | [p01.jpg](arte/biblia-v3-previews/p01.jpg) | `1600×900` RGB | `349.241 B` (`341,1 KB`) | **v3.4:** `02b` full-bleed com as **6 naves oficiais** em órbita + `logo_v3_04_clean.png` (`29 px` livres sobre o brilho do halo do Grey) + badge `V3.4` |
| **p02** | Abertura | Sumário & O Jogo em 1 Página | [p02.jpg](arte/biblia-v3-previews/p02.jpg) | `1600×900` RGB | `172.632 B` (`168,6 KB`) | **v3.4:** backdrop astrolábio + marca d'água `logo_v3_04_clean.png` (`5,5%`) + cantoneiras douradas + box `EDIÇÃO V3.4 DUAL (MASTER + LEVE)` |
| **p03** | Identidade | Logo Oficial (logo-v3-04) & 6 Gemas | [p03.jpg](arte/biblia-v3-previews/p03.jpg) | `1600×900` RGB | `227.292 B` (`222,0 KB`) | **v3.4:** redesenhado exclusivamente em torno de **`logo-v3-04.png`** + `logo_v3_04_clean.png` (testes `96/48 px` e `P&B`), full-frame original, regras invioláveis, 6 gemas SVG e 8 swatches (zero `simbolo-v3-02` / `horizontal-v3-01` / `logo-referencia-brainiac`) |
| **p04** | História | Três Atos & Canon | [p04.jpg](arte/biblia-v3-previews/p04.jpg) | `1600×900` RGB | `280.571 B` (`274,0 KB`) | **v3.4:** tipografia monumental (`I/II/III` `158 px`, títulos `35 px`), epígrafe `Georgia` emoldurada, `era-{1,6,10}_graded.png` vivas, barra `RIO`, fita das 10 eras e fólio `V3.4` |
| **p05** | Cap. I | Os Seis Heróis da Coalizão | [p05.jpg](arte/biblia-v3-previews/p05.jpg) | `1600×900` RGB | `200.496 B` (`195,8 KB`) | **v3.4:** plintos esculturais com topo metálico na cor da raça, guias `0,0/1,0/2,0 m` calibradas, `turn_front.png` coloridos (`12h→10h`, Mantis bípede) e faixa dos 6 verbos únicos |
| **p06** | Grey (12h) | Splash, Stats & Expressões | [p06.jpg](arte/biblia-v3-previews/p06.jpg) | `1600×900` RGB | `220.839 B` (`215,7 KB`) | **v3.4:** wireframe hexagonal atrás do painel direito, cantoneiras metálicas e eyebrow `enhance_hero_eyebrow` · 3 medalhões RGBA preservados |
| **p07** | Grey (12h) | Turnaround, Armas & Nave | [p07.jpg](arte/biblia-v3-previews/p07.jpg) | `1600×900` RGB | `219.808 B` (`214,7 KB`) | **v3.4:** wireframe hexagonal de fundo + cantoneiras no card esquerdo · `turn_34`, `action_1_cut` e 2 cards de nave separados preservados |
| **p08** | Grey (12h) | Torres & 12 Skins | [p08.jpg](arte/biblia-v3-previews/p08.jpg) | `1600×900` RGB | `175.444 B` (`171,3 KB`) | **v3.4:** wireframe hexagonal + filete no cabeçalho · grade `3×3` nativa RGBA e 12/12 skins preservadas |
| **p09** | Reptiliano (2h) | Splash, Stats & Expressões | [p09.jpg](arte/biblia-v3-previews/p09.jpg) | `1600×900` RGB | `232.429 B` (`227,0 KB`) | **v3.4:** wireframe triangular atrás do painel direito + `enhance_hero_eyebrow` · 3 medalhões RGBA preservados |
| **p10** | Reptiliano (2h) | Turnaround, Armas & Nave | [p10.jpg](arte/biblia-v3-previews/p10.jpg) | `1600×900` RGB | `237.889 B` (`232,3 KB`) | **v3.4:** wireframe triangular de fundo + cantoneiras · `turn_34`, `action_1_cut` e 2 cards de nave separados preservados |
| **p11** | Reptiliano (2h) | Torres & 12 Skins | [p11.jpg](arte/biblia-v3-previews/p11.jpg) | `1600×900` RGB | `185.568 B` (`181,2 KB`) | **v3.4:** wireframe triangular + filete no cabeçalho · grade `3×3` nativa RGBA e 12/12 skins preservadas |
| **p12** | Arcturiano (4h) | Splash, Stats & Expressões | [p12.jpg](arte/biblia-v3-previews/p12.jpg) | `1600×900` RGB | `231.284 B` (`225,9 KB`) | **v3.4:** wireframe gota atrás do painel direito + `enhance_hero_eyebrow` · 3 medalhões RGBA preservados |
| **p13** | Arcturiano (4h) | Turnaround, Armas & Nave | [p13.jpg](arte/biblia-v3-previews/p13.jpg) | `1600×900` RGB | `213.075 B` (`208,1 KB`) | **v3.4:** wireframe gota de fundo + cantoneiras · `turn_34` limpo (`v3.3.2`) e 2 cards de nave separados preservados |
| **p14** | Arcturiano (4h) | Torres & 12 Skins | [p14.jpg](arte/biblia-v3-previews/p14.jpg) | `1600×900` RGB | `175.429 B` (`171,3 KB`) | **v3.4:** wireframe gota + filete no cabeçalho · grade `3×3` nativa RGBA e 12/12 skins preservadas |
| **p15** | Anunaki (6h) | Splash, Stats & Expressões | [p15.jpg](arte/biblia-v3-previews/p15.jpg) | `1600×900` RGB | `239.555 B` (`233,9 KB`) | **v3.4:** wireframe quadrado atrás do painel direito + `enhance_hero_eyebrow` · 3 medalhões RGBA preservados |
| **p16** | Anunaki (6h) | Turnaround, Armas & Nave | [p16.jpg](arte/biblia-v3-previews/p16.jpg) | `1600×900` RGB | `229.479 B` (`224,1 KB`) | **v3.4:** wireframe quadrado de fundo + cantoneiras · `turn_34` limpo (`v3.3.2`) e 2 cards de nave separados preservados |
| **p17** | Anunaki (6h) | Torres & 12 Skins | [p17.jpg](arte/biblia-v3-previews/p17.jpg) | `1600×900` RGB | `174.094 B` (`170,0 KB`) | **v3.4:** wireframe quadrado + filete no cabeçalho · grade `3×3` nativa RGBA e 12/12 skins preservadas |
| **p18** | Mantis (8h) | Splash, Stats & Expressões | [p18.jpg](arte/biblia-v3-previews/p18.jpg) | `1600×900` RGB | `240.703 B` (`235,1 KB`) | **v3.4:** wireframe oval atrás do painel direito + `enhance_hero_eyebrow` · texto enxame chibi e 3 medalhões RGBA preservados |
| **p19** | Mantis (8h) | Turnaround, Armas & Nave | [p19.jpg](arte/biblia-v3-previews/p19.jpg) | `1600×900` RGB | `215.326 B` (`210,3 KB`) | **v3.4:** wireframe oval de fundo + cantoneiras · Mantis bípede + **5 filhotes distintos (`swarm_1..5.png`)** intactos |
| **p20** | Mantis (8h) | Torres & 12 Skins | [p20.jpg](arte/biblia-v3-previews/p20.jpg) | `1600×900` RGB | `179.207 B` (`175,0 KB`) | **v3.4:** wireframe oval + filete no cabeçalho · grade `3×3` nativa RGBA e 12/12 skins preservadas |
| **p21** | Nórdico (10h) | Splash, Stats & Expressões | [p21.jpg](arte/biblia-v3-previews/p21.jpg) | `1600×900` RGB | `208.059 B` (`203,2 KB`) | **v3.4:** wireframe losango atrás do painel direito + `enhance_hero_eyebrow` · selo `10H · APAGAR` e 3 medalhões RGBA preservados |
| **p22** | Nórdico (10h) | Turnaround, Armas & Nave | [p22.jpg](arte/biblia-v3-previews/p22.jpg) | `1600×900` RGB | `190.542 B` (`186,1 KB`) | **v3.4:** wireframe losango de fundo + cantoneiras · `turn_34`, `action_1_cut` e 2 cards de nave separados preservados |
| **p23** | Nórdico (10h) | Torres & 12 Skins | [p23.jpg](arte/biblia-v3-previews/p23.jpg) | `1600×900` RGB | `165.688 B` (`161,8 KB`) | **v3.4:** wireframe losango + filete no cabeçalho · grade `3×3` nativa RGBA e 12/12 skins preservadas |
| **p24** | Cap. II | Panorama das 10 Eras | [p24.jpg](arte/biblia-v3-previews/p24.jpg) | `1600×900` RGB | `271.331 B` (`265,0 KB`) | **v3.4:** backdrop `acts` no cabeçalho + filete ouro→ciano · fita contínua `era-1..10_graded.png` preservada |
| **p25** | Era 01 | Primitiva — Visual | [p25.jpg](arte/biblia-v3-previews/p25.jpg) | `1600×900` RGB | `260.169 B` (`254,1 KB`) | **v3.4:** backdrop topográfico + rosa-dos-ventos `N/L/S/O` · diorama e 7 recortes RGBA limpos preservados |
| **p26** | Era 01 | Primitiva — Planta Cartográfica | [p26.jpg](arte/biblia-v3-previews/p26.jpg) | `1600×900` RGB | `238.850 B` (`233,3 KB`) | `mapa-01-era-primitiva.png` intacto (`1:1 Unity`, zero sobreposição) · `folio-slim` `V3.4` |
| **p27** | Era 02 | Egito Antigo — Visual | [p27.jpg](arte/biblia-v3-previews/p27.jpg) | `1600×900` RGB | `259.340 B` (`253,3 KB`) | **v3.4:** backdrop topográfico + rosa-dos-ventos · diorama e recortes RGBA limpos preservados |
| **p28** | Era 02 | Egito Antigo — Planta Cartográfica | [p28.jpg](arte/biblia-v3-previews/p28.jpg) | `1600×900` RGB | `238.338 B` (`232,8 KB`) | `mapa-02-era-egito.png` intacto (`1:1 Unity`) · `folio-slim` `V3.4` |
| **p29** | Era 03 | Clássica — Visual | [p29.jpg](arte/biblia-v3-previews/p29.jpg) | `1600×900` RGB | `266.194 B` (`260,0 KB`) | **v3.4:** backdrop topográfico + rosa-dos-ventos · diorama e recortes RGBA limpos preservados |
| **p30** | Era 03 | Clássica — Planta Cartográfica | [p30.jpg](arte/biblia-v3-previews/p30.jpg) | `1600×900` RGB | `243.250 B` (`237,5 KB`) | `mapa-03-era-classica.png` intacto (`1:1 Unity`) · `folio-slim` `V3.4` |
| **p31** | Era 04 | Medieval — Visual | [p31.jpg](arte/biblia-v3-previews/p31.jpg) | `1600×900` RGB | `243.152 B` (`237,5 KB`) | **v3.4:** backdrop topográfico + rosa-dos-ventos · diorama e recortes RGBA limpos preservados |
| **p32** | Era 04 | Medieval — Planta Cartográfica | [p32.jpg](arte/biblia-v3-previews/p32.jpg) | `1600×900` RGB | `233.690 B` (`228,2 KB`) | `mapa-04-era-medieval.png` intacto (`1:1 Unity`) · `folio-slim` `V3.4` |
| **p33** | Era 05 | Navegações — Visual | [p33.jpg](arte/biblia-v3-previews/p33.jpg) | `1600×900` RGB | `232.244 B` (`226,8 KB`) | **v3.4:** backdrop topográfico + rosa-dos-ventos · diorama e recortes RGBA limpos preservados |
| **p34** | Era 05 | Navegações — Planta Cartográfica | [p34.jpg](arte/biblia-v3-previews/p34.jpg) | `1600×900` RGB | `246.713 B` (`240,9 KB`) | `mapa-05-era-navegacoes.png` intacto (`1:1 Unity`) · `folio-slim` `V3.4` |
| **p35** | Era 06 | Industrial — Visual | [p35.jpg](arte/biblia-v3-previews/p35.jpg) | `1600×900` RGB | `246.054 B` (`240,3 KB`) | **v3.4:** backdrop topográfico + rosa-dos-ventos · diorama e recortes RGBA limpos preservados |
| **p36** | Era 06 | Industrial — Planta Cartográfica | [p36.jpg](arte/biblia-v3-previews/p36.jpg) | `1600×900` RGB | `249.010 B` (`243,2 KB`) | `mapa-06-era-industrial.png` intacto (`1:1 Unity`) · `folio-slim` `V3.4` |
| **p37** | Era 07 | Guerras — Visual | [p37.jpg](arte/biblia-v3-previews/p37.jpg) | `1600×900` RGB | `208.576 B` (`203,7 KB`) | **v3.4:** backdrop topográfico + rosa-dos-ventos · diorama e recortes RGBA limpos preservados |
| **p38** | Era 07 | Guerras — Planta Cartográfica | [p38.jpg](arte/biblia-v3-previews/p38.jpg) | `1600×900` RGB | `242.706 B` (`237,0 KB`) | `mapa-07-era-guerras.png` intacto (`1:1 Unity`) · `folio-slim` `V3.4` |
| **p39** | Era 08 | Atual — Visual | [p39.jpg](arte/biblia-v3-previews/p39.jpg) | `1600×900` RGB | `232.282 B` (`226,8 KB`) | **v3.4:** backdrop topográfico + rosa-dos-ventos · diorama e recortes RGBA limpos preservados |
| **p40** | Era 08 | Atual — Planta Cartográfica | [p40.jpg](arte/biblia-v3-previews/p40.jpg) | `1600×900` RGB | `239.623 B` (`234,0 KB`) | `mapa-08-era-atual.png` intacto (`1:1 Unity`) · `folio-slim` `V3.4` |
| **p41** | Era 09 | Futura Próxima — Visual | [p41.jpg](arte/biblia-v3-previews/p41.jpg) | `1600×900` RGB | `238.044 B` (`232,5 KB`) | **v3.4:** backdrop topográfico + rosa-dos-ventos · diorama e recortes RGBA limpos preservados |
| **p42** | Era 09 | Futura Próxima — Planta Cartográfica | [p42.jpg](arte/biblia-v3-previews/p42.jpg) | `1600×900` RGB | `243.455 B` (`237,7 KB`) | `mapa-09-era-futura-proxima.png` intacto (`1:1 Unity`) · `folio-slim` `V3.4` |
| **p43** | Era 10 | Cascata — Visual | [p43.jpg](arte/biblia-v3-previews/p43.jpg) | `1600×900` RGB | `217.646 B` (`212,5 KB`) | **v3.4:** backdrop topográfico + rosa-dos-ventos · diorama e recortes RGBA limpos preservados |
| **p44** | Era 10 | Cascata — Planta Cartográfica | [p44.jpg](arte/biblia-v3-previews/p44.jpg) | `1600×900` RGB | `244.518 B` (`238,8 KB`) | `mapa-10-era-cascata.png` intacto (`1:1 Unity`) · `folio-slim` `V3.4` |
| **p45** | Cap. III | Base / Início da Coalizão (48×36 m) | [p45.jpg](arte/biblia-v3-previews/p45.jpg) | `1600×900` RGB | `258.415 B` (`252,4 KB`) | **v3.4:** backdrop tático `base` (radar) · `mapa-00` intacto + `03b_dusk` + `01a` · fólio `V3.4` |
| **p46** | Produto | Cliente & Menus Completo | [p46.jpg](arte/biblia-v3-previews/p46.jpg) | `1600×900` RGB | `260.783 B` (`254,7 KB`) | **v3.4:** backdrop tático `client` · 8 telas PT-BR intactas (`art-01..08`), zero Versus · fólio `V3.4` |
| **p47** | Expansão | Campanha 2 (Humano 2.0 → 5.0) | [p47.jpg](arte/biblia-v3-previews/p47.jpg) | `1600×900` RGB | `302.838 B` (`295,7 KB`) | **v3.4:** backdrop neural hexagonal violeta/âmbar · grade 2×2 e ressalva `3.0` intactas · fólio `V3.4` |
| **p48** | Epílogos | Os 6 Finais por Raça | [p48.jpg](arte/biblia-v3-previews/p48.jpg) | `1600×900` RGB | `318.611 B` (`311,1 KB`) | **v3.4:** backdrop arcos de aurora temporal · grade 3×2 `graded/finais/01..06_graded.png` · fólio `V3.4` |
| **p49** | Apêndice | Seis Sombras, Stats & Portões | [p49.jpg](arte/biblia-v3-previews/p49.jpg) | `1600×900` RGB | `165.543 B` (`161,7 KB`) | **v3.4:** backdrop técnico `appendix` · refs atualizadas para `logo-v3-04` · sombras `#151B3D` e tabela `0–10` |
| **p50** | Fecho | Contracapa Editorial | [p50.jpg](arte/biblia-v3-previews/p50.jpg) | `1600×900` RGB | `128.554 B` (`125,5 KB`) | **v3.4:** astrolábio dourado + **`logo_v3_04_clean.png`** (`290 px`) + selo `Bíblia V3.4 · 50 Spreads · +11 Plantas Cartográficas Unity · Edição Dual (Master + Leve)` |

### 1.3 Key Art `02a`/`02b`, Seis Sombras `01a`/`01b` e Cópias Reduzidas (`<= 1 MB`)

#### Conjunto principal (`arte/conjunto/`)
| Arquivo | Link | Dimensões | Tamanho exato | Status |
|---|---|---|---|---|
| `01a-teste-seis-sombras-cego.png` | [01a-teste-seis-sombras-cego.png](arte/conjunto/01a-teste-seis-sombras-cego.png) | `2400×1350` RGB | `280.227 B` (`0,27 MB`) | OK |
| `01b-teste-seis-sombras-escala-gabarito.png` | [01b-teste-seis-sombras-escala-gabarito.png](arte/conjunto/01b-teste-seis-sombras-escala-gabarito.png) | `2400×1350` RGB | `240.939 B` (`0,23 MB`) | OK |
| `02a-key-art-provisoria-sem-logo.png` | [02a-key-art-provisoria-sem-logo.png](arte/conjunto/02a-key-art-provisoria-sem-logo.png) | `2688×1512` RGB | `5.811.822 B` (`5,54 MB`) | OK (v3.4 · 6 naves oficiais) |
| `02b-key-art-provisoria-com-logo-v3.png` | [02b-key-art-provisoria-com-logo-v3.png](arte/conjunto/02b-key-art-provisoria-com-logo-v3.png) | `2688×1512` RGB | `6.013.882 B` (`5,74 MB`) | OK (v3.4 · 6 naves + logo-v3-04) |
| `README-conjunto-provisorio.md` | [README-conjunto-provisorio.md](arte/conjunto/README-conjunto-provisorio.md) | — | `23.772 B` (`0,02 MB`) | OK |

*Backups históricos em `arte/conjunto/descartes/`:* `13` arquivos PNG preservados (inclui `v1/v2/v3`, `v3.3` com naves genéricas e rascunhos legados).

| Backup histórico (`arte/conjunto/descartes/`) | Dimensões | Tamanho exato |
|---|---|---|
| [02a-key-art-v1-filhote-duplicado.png](arte/conjunto/descartes/02a-key-art-v1-filhote-duplicado.png) | `1344×756` RGB | `1.847.119 B` (`1,76 MB`) |
| [02a-v2-mantis-divergente.png](arte/conjunto/descartes/02a-v2-mantis-divergente.png) | `2688×1512` RGB | `6.718.318 B` (`6,41 MB`) |
| [02a-v3-remendo-mancha.png](arte/conjunto/descartes/02a-v3-remendo-mancha.png) | `2688×1512` RGB | `4.040.373 B` (`3,85 MB`) |
| [02a-v33-naves-genericas.png](arte/conjunto/descartes/02a-v33-naves-genericas.png) | `2688×1512` RGB | `5.616.641 B` (`5,36 MB`) |
| [02b-v33-naves-genericas.png](arte/conjunto/descartes/02b-v33-naves-genericas.png) | `2688×1512` RGB | `5.836.473 B` (`5,57 MB`) |
| [02b-key-art-v1-sem-emblema-filhote-duplicado.png](arte/conjunto/descartes/02b-key-art-v1-sem-emblema-filhote-duplicado.png) | `1344×756` RGB | `1.862.601 B` (`1,78 MB`) |
| [02b-v2-logo-cabeca-grey.png](arte/conjunto/descartes/02b-v2-logo-cabeca-grey.png) | `2688×1512` RGB | `5.719.007 B` (`5,45 MB`) |
| [02b-v3-remendo-mancha.png](arte/conjunto/descartes/02b-v3-remendo-mancha.png) | `2688×1512` RGB | `4.378.070 B` (`4,18 MB`) |
| [chrono_coalition_key_art_v1_1797943653057.png](arte/conjunto/descartes/chrono_coalition_key_art_v1_1797943653057.png) | `1344×756` RGB | `1.853.354 B` (`1,77 MB`) |
| [chrono_coalition_key_art_v2_1797943726325.png](arte/conjunto/descartes/chrono_coalition_key_art_v2_1797943726325.png) | `1344×756` RGB | `1.839.087 B` (`1,75 MB`) |
| [key_art_v1_v1_1797902978407.png](arte/conjunto/descartes/key_art_v1_v1_1797902978407.png) | `1344×756` RGB | `1.641.209 B` (`1,57 MB`) |
| [key_art_v1_v2_1797903002697.png](arte/conjunto/descartes/key_art_v1_v2_1797903002697.png) | `1344×756` RGB | `1.603.481 B` (`1,53 MB`) |
| [key_art_v1_v3_1797903022370.png](arte/conjunto/descartes/key_art_v1_v3_1797903022370.png) | `1344×756` RGB | `1.724.736 B` (`1,64 MB`) |

#### Cópias reduzidas para auditoria (`arte/biblia-v3-previews/assets-reduzidos/`, `8/8 <= 1 MB`)
| Arquivo | Link | Dimensões | Tamanho exato | Status |
|---|---|---|---|---|
| `02a-key-art-sem-logo.jpg` | [02a-key-art-sem-logo.jpg](arte/biblia-v3-previews/assets-reduzidos/02a-key-art-sem-logo.jpg) | `1600×900` RGB | `382.109 B` (`373,2 KB`) | OK (`<= 1 MB`) |
| `02b-key-art-com-logo-v3.jpg` | [02b-key-art-com-logo-v3.jpg](arte/biblia-v3-previews/assets-reduzidos/02b-key-art-com-logo-v3.jpg) | `1600×900` RGB | `398.551 B` (`389,2 KB`) | OK (`<= 1 MB`) |
| `evento-era-1-manada.jpg` | [evento-era-1-manada.jpg](arte/biblia-v3-previews/assets-reduzidos/evento-era-1-manada.jpg) | `1600×900` RGB | `334.118 B` (`326,3 KB`) | OK (`<= 1 MB`) |
| `evento-era-4-cheia-catapulta.jpg` | [evento-era-4-cheia-catapulta.jpg](arte/biblia-v3-previews/assets-reduzidos/evento-era-4-cheia-catapulta.jpg) | `1600×900` RGB | `414.392 B` (`404,7 KB`) | OK (`<= 1 MB`) |
| `evento-era-6-trem-fuligem.jpg` | [evento-era-6-trem-fuligem.jpg](arte/biblia-v3-previews/assets-reduzidos/evento-era-6-trem-fuligem.jpg) | `1600×900` RGB | `369.785 B` (`361,1 KB`) | OK (`<= 1 MB`) |
| `grey-01-turnaround.jpg` | [grey-01-turnaround.jpg](arte/biblia-v3-previews/assets-reduzidos/grey-01-turnaround.jpg) | `1600×900` RGB | `231.054 B` (`225,6 KB`) | OK (`<= 1 MB`) |
| `nordico-01-turnaround.jpg` | [nordico-01-turnaround.jpg](arte/biblia-v3-previews/assets-reduzidos/nordico-01-turnaround.jpg) | `1600×900` RGB | `206.913 B` (`202,1 KB`) | OK (`<= 1 MB`) |
| `nordico-08a-torres.jpg` | [nordico-08a-torres.jpg](arte/biblia-v3-previews/assets-reduzidos/nordico-08a-torres.jpg) | `1600×900` RGB | `189.160 B` (`184,7 KB`) | OK (`<= 1 MB`) |

### 1.4 Logo Oficial (`docs/arte/logo-v3/principais/logo-v3-04.png`) e Arquivo Comparativo (`10/10` arquivos)

> [!CAUTION]
> **REGRA DA LOGO OFICIAL (correção do Felipe em 22/12/2026):**
> A **ÚNICA** logo oficial permitida do projeto é **`docs/arte/logo-v3/principais/logo-v3-04.png`** (`1.650.902 B`, `1024×1024` RGB) — e seu recorte alfa limpo `logo_v3_04_clean.png` (`890×943` RGBA, `1.588.764 B`).
> **`logo-referencia-brainiac.png`, `simbolo-v3-02.png`, `horizontal-v3-01.png` e `chrono-coalition-logo-grey-gemas.png` NÃO são a logo oficial** e foram 100% eliminados da Bíblia v3.4 (`0` referências no HTML e no `_CACHE_MAP`).

| Subpasta / Papel | Link | Dimensões | Tamanho exato | Status |
|---|---|---|---|---|
| **`principais` (OFICIAL)** | [logo-v3-04.png](arte/logo-v3/principais/logo-v3-04.png) | `1024×1024` RGB | `1.650.902 B` (`1,57 MB`) | **OFICIAL ÚNICA** |
| `raiz` *(comparativo/legado)* | [README-escolha-logo-v3.md](arte/logo-v3/README-escolha-logo-v3.md) | — | `9.305 B` (`0,01 MB`) | Histórico |
| `raiz` *(comparativo/legado)* | [comparativo-legibilidade-v3.png](arte/logo-v3/comparativo-legibilidade-v3.png) | `1428×1556` RGB | `1.240.739 B` (`1,18 MB`) | Histórico |
| `horizontal` *(não oficial)* | [horizontal-v3-01.png](arte/logo-v3/horizontal/horizontal-v3-01.png) | `1344×756` RGB | `1.501.103 B` (`1,43 MB`) | Arquivo (fora da v3.4) |
| `horizontal` *(não oficial)* | [horizontal-v3-02.png](arte/logo-v3/horizontal/horizontal-v3-02.png) | `1344×756` RGB | `1.347.681 B` (`1,29 MB`) | Arquivo (fora da v3.4) |
| `principais` *(não oficial)* | [logo-v3-01.png](arte/logo-v3/principais/logo-v3-01.png) | `1024×1024` RGB | `1.810.131 B` (`1,73 MB`) | Arquivo (fora da v3.4) |
| `principais` *(não oficial)* | [logo-v3-02.png](arte/logo-v3/principais/logo-v3-02.png) | `1024×1024` RGB | `1.829.412 B` (`1,74 MB`) | Arquivo (fora da v3.4) |
| `principais` *(não oficial)* | [logo-v3-03.png](arte/logo-v3/principais/logo-v3-03.png) | `1344×756` RGB | `1.507.443 B` (`1,44 MB`) | Arquivo (fora da v3.4) |
| `so-simbolo` *(não oficial)* | [simbolo-v3-01.png](arte/logo-v3/so-simbolo/simbolo-v3-01.png) | `1024×1024` RGB | `1.693.306 B` (`1,61 MB`) | Arquivo (fora da v3.4) |
| `so-simbolo` *(não oficial)* | [simbolo-v3-02.png](arte/logo-v3/so-simbolo/simbolo-v3-02.png) | `1024×1024` RGB | `1.239.448 B` (`1,18 MB`) | Arquivo (fora da v3.4) |

### 1.5 Os 11 Mapas Cartográficos Unity (`arte/mapas/cartografia-eras/`, `11/11` PNGs + README)

Plantas ilustradas complementares (`1 u = 1,0 m`). As **fontes numéricas de verdade** para o blockout Unity permanecem sendo `01a-planta-mestra-medida-unity.png` (`204×36 m`) e `03a-planta-base-coalizao-medida.png` (`48×36 m`). Todos os `11/11` PNGs permanecem idênticos byte a byte entre a Onda 1 e a Onda 2 (`CARTO_DIFF = []`).

| Escopo | Link | Dimensão Unity | Spread Bíblia | Badge | Resolução | Tamanho exato | Status |
|---|---|---|---|---|---|---|---|
| Base / Início da Coalizão | [mapa-00-base-inicio-coalizao.png](arte/mapas/cartografia-eras/mapa-00-base-inicio-coalizao.png) | `48×36 m` (`1.728 m²`) | `p45` | `HUB` | `2560×1440` RGB | `1.773.736 B` (`1,69 MB`) | OK (intacto) |
| Era 01 — Primitiva (A Fogueira) | [mapa-01-era-primitiva.png](arte/mapas/cartografia-eras/mapa-01-era-primitiva.png) | `204×36 m` (`Z=-24..+180`) | `p26` | `LANÇAMENTO` | `2560×1440` RGB | `1.513.472 B` (`1,44 MB`) | OK (intacto) |
| Era 02 — Egito Antigo (A Obra do Anunaki) | [mapa-02-era-egito.png](arte/mapas/cartografia-eras/mapa-02-era-egito.png) | `204×36 m` (`Z=-24..+180`) | `p28` | `LANÇAMENTO` | `2560×1440` RGB | `1.510.030 B` (`1,44 MB`) | OK (intacto) |
| Era 03 — Clássica (A Legião) | [mapa-03-era-classica.png](arte/mapas/cartografia-eras/mapa-03-era-classica.png) | `204×36 m` (`Z=-24..+180`) | `p30` | `LANÇAMENTO`* | `2560×1440` RGB | `1.539.808 B` (`1,47 MB`) | OK (intacto) |
| Era 04 — Medieval (O Castelo) | [mapa-04-era-medieval.png](arte/mapas/cartografia-eras/mapa-04-era-medieval.png) | `204×36 m` (`Z=-24..+180`) | `p32` | `LANÇAMENTO` | `2560×1440` RGB | `1.424.398 B` (`1,36 MB`) | OK (intacto) |
| Era 05 — Navegações (O Porto Pirata) | [mapa-05-era-navegacoes.png](arte/mapas/cartografia-eras/mapa-05-era-navegacoes.png) | `204×36 m` (`Z=-24..+180`) | `p34` | `LANÇAMENTO` | `2560×1440` RGB | `1.398.583 B` (`1,33 MB`) | OK (intacto) |
| Era 06 — Industrial (A Fábrica) | [mapa-06-era-industrial.png](arte/mapas/cartografia-eras/mapa-06-era-industrial.png) | `204×36 m` (`Z=-24..+180`) | `p36` | `LANÇAMENTO` | `2560×1440` RGB | `1.345.337 B` (`1,28 MB`) | OK (intacto) |
| Era 07 — Guerras (O Front) | [mapa-07-era-guerras.png](arte/mapas/cartografia-eras/mapa-07-era-guerras.png) | `204×36 m` (`Z=-24..+180`) | `p38` | `EXPANSÃO` | `2560×1440` RGB | `1.441.763 B` (`1,37 MB`) | OK (intacto) |
| Era 08 — Atual (A Cidade) | [mapa-08-era-atual.png](arte/mapas/cartografia-eras/mapa-08-era-atual.png) | `204×36 m` (`Z=-24..+180`) | `p40` | `EXPANSÃO`* | `2560×1440` RGB | `1.251.567 B` (`1,19 MB`) | OK (intacto) |
| Era 09 — Futura Próxima (O Céu Laranja) | [mapa-09-era-futura-proxima.png](arte/mapas/cartografia-eras/mapa-09-era-futura-proxima.png) | `204×36 m` (`Z=-24..+180`) | `p42` | `EXPANSÃO` | `2560×1440` RGB | `1.336.638 B` (`1,27 MB`) | OK (intacto) |
| Era 10 — Cascata (O Fim da Linha) | [mapa-10-era-cascata.png](arte/mapas/cartografia-eras/mapa-10-era-cascata.png) | `204×36 m` (`Z=-24..+180`) | `p44` | `EXPANSÃO` | `2560×1440` RGB | `1.393.383 B` (`1,33 MB`) | OK (intacto) |
| Guia & reconciliações | [README-cartografia-eras.md](arte/mapas/cartografia-eras/README-cartografia-eras.md) | Índice + checklist Unity | — | `PROVISÓRIO` | — | `17.188 B` | OK |

*\*Badges provisórios sujeitos às reconciliações listadas na Seção 4 (Era 3 e Era 8 no corte de 6 eras).*

### 1.6 Entregáveis do Sprint 9 / Cliente Completo & Specs

#### Plantas CAD / Artes base de mapas (`arte/mapas/`, `5/5`)
| Arquivo | Link | Dimensões | Tamanho exato | Status |
|---|---|---|---|---|
| `01a-planta-mestra-medida-unity.png` | [01a-planta-mestra-medida-unity.png](arte/mapas/01a-planta-mestra-medida-unity.png) | `2720×1530` RGB | `261.139 B` (`0,25 MB`) | OK |
| `01b-mapa-mestre-arte-topdown.png` | [01b-mapa-mestre-arte-topdown.png](arte/mapas/01b-mapa-mestre-arte-topdown.png) | `1344×756` RGB | `1.882.103 B` (`1,79 MB`) | OK |
| `02a-variacoes-6-eras-planta-comparativa.png` | [02a-variacoes-6-eras-planta-comparativa.png](arte/mapas/02a-variacoes-6-eras-planta-comparativa.png) | `2720×1530` RGB | `153.021 B` (`0,15 MB`) | OK |
| `03a-planta-base-coalizao-medida.png` | [03a-planta-base-coalizao-medida.png](arte/mapas/03a-planta-base-coalizao-medida.png) | `2720×1530` RGB | `228.168 B` (`0,22 MB`) | OK |
| `03b-mapa-base-coalizao-arte-isometrica.png` | [03b-mapa-base-coalizao-arte-isometrica.png](arte/mapas/03b-mapa-base-coalizao-arte-isometrica.png) | `1344×756` RGB | `1.664.653 B` (`1,59 MB`) | OK |

#### Eventos anti-repetição por Era (`arte/mapas/eventos-eras/`, `6/6`)
| Arquivo | Link | Dimensões | Tamanho exato | Status |
|---|---|---|---|---|
| `evento-era-1-manada.png` | [evento-era-1-manada.png](arte/mapas/eventos-eras/evento-era-1-manada.png) | `2720×1530` RGB | `5.144.689 B` (`4,91 MB`) | OK |
| `evento-era-2-tempestade-areia.png` | [evento-era-2-tempestade-areia.png](arte/mapas/eventos-eras/evento-era-2-tempestade-areia.png) | `1344×756` RGB | `1.746.636 B` (`1,67 MB`) | OK |
| `evento-era-3-testudo-balista.png` | [evento-era-3-testudo-balista.png](arte/mapas/eventos-eras/evento-era-3-testudo-balista.png) | `1344×756` RGB | `1.984.270 B` (`1,89 MB`) | OK |
| `evento-era-4-cheia-catapulta.png` | [evento-era-4-cheia-catapulta.png](arte/mapas/eventos-eras/evento-era-4-cheia-catapulta.png) | `2720×1530` RGB | `6.403.388 B` (`6,11 MB`) | OK |
| `evento-era-5-bordada-barris.png` | [evento-era-5-bordada-barris.png](arte/mapas/eventos-eras/evento-era-5-bordada-barris.png) | `1344×756` RGB | `1.928.853 B` (`1,84 MB`) | OK |
| `evento-era-6-trem-fuligem.png` | [evento-era-6-trem-fuligem.png](arte/mapas/eventos-eras/evento-era-6-trem-fuligem.png) | `2720×1530` RGB | `5.477.099 B` (`5,22 MB`) | OK |

#### Arte provisória do Cliente (`arte/cliente-completo/arte-provisoria/`, `8/8`)
| Tela | Link | Dimensões | Tamanho exato | Status |
|---|---|---|---|---|
| `art-01-tela-inicial-ponte.png` | [art-01-tela-inicial-ponte.png](arte/cliente-completo/arte-provisoria/art-01-tela-inicial-ponte.png) | `1920×1080` RGB | `2.877.012 B` (`2,74 MB`) | OK |
| `art-02-mapa-de-eras.png` | [art-02-mapa-de-eras.png](arte/cliente-completo/arte-provisoria/art-02-mapa-de-eras.png) | `1920×1080` RGB | `2.526.989 B` (`2,41 MB`) | OK |
| `art-03-selecao-de-heroi.png` | [art-03-selecao-de-heroi.png](arte/cliente-completo/arte-provisoria/art-03-selecao-de-heroi.png) | `1920×1080` RGB | `1.904.785 B` (`1,82 MB`) | OK |
| `art-04-hud-e-draft.png` | [art-04-hud-e-draft.png](arte/cliente-completo/arte-provisoria/art-04-hud-e-draft.png) | `1920×1080` RGB | `2.549.541 B` (`2,43 MB`) | OK |
| `art-05-loja-cosmeticos-isca.png` | [art-05-loja-cosmeticos-isca.png](arte/cliente-completo/arte-provisoria/art-05-loja-cosmeticos-isca.png) | `1920×1080` RGB | `1.181.865 B` (`1,13 MB`) | OK |
| `art-06-ranking-amigos.png` | [art-06-ranking-amigos.png](arte/cliente-completo/arte-provisoria/art-06-ranking-amigos.png) | `1920×1080` RGB | `876.989 B` (`0,84 MB`) | OK |
| `art-07-configuracoes.png` | [art-07-configuracoes.png](arte/cliente-completo/arte-provisoria/art-07-configuracoes.png) | `1920×1080` RGB | `442.583 B` (`0,42 MB`) | OK |
| `art-08-resultado-ofensiva.png` | [art-08-resultado-ofensiva.png](arte/cliente-completo/arte-provisoria/art-08-resultado-ofensiva.png) | `1920×1080` RGB | `966.037 B` (`0,92 MB`) | OK |

#### Wireframes do Cliente (`arte/cliente-completo/wireframes/`, `8/8`)
| Tela | Link | Dimensões | Tamanho exato | Status |
|---|---|---|---|---|
| `wf-01-tela-inicial.png` | [wf-01-tela-inicial.png](arte/cliente-completo/wireframes/wf-01-tela-inicial.png) | `1920×1080` RGB | `83.486 B` (`81,5 KB`) | OK |
| `wf-02-selecao-era-e-raca.png` | [wf-02-selecao-era-e-raca.png](arte/cliente-completo/wireframes/wf-02-selecao-era-e-raca.png) | `1920×1080` RGB | `140.693 B` (`137,4 KB`) | OK |
| `wf-03-loja-cosmeticos.png` | [wf-03-loja-cosmeticos.png](arte/cliente-completo/wireframes/wf-03-loja-cosmeticos.png) | `1920×1080` RGB | `116.390 B` (`113,7 KB`) | OK |
| `wf-04-ranking-amigos.png` | [wf-04-ranking-amigos.png](arte/cliente-completo/wireframes/wf-04-ranking-amigos.png) | `1920×1080` RGB | `127.313 B` (`124,3 KB`) | OK |
| `wf-05-configuracoes.png` | [wf-05-configuracoes.png](arte/cliente-completo/wireframes/wf-05-configuracoes.png) | `1920×1080` RGB | `102.930 B` (`100,5 KB`) | OK |
| `wf-06-hud-partida.png` | [wf-06-hud-partida.png](arte/cliente-completo/wireframes/wf-06-hud-partida.png) | `1920×1080` RGB | `59.977 B` (`58,6 KB`) | OK |
| `wf-07-draft-poderes.png` | [wf-07-draft-poderes.png](arte/cliente-completo/wireframes/wf-07-draft-poderes.png) | `1920×1080` RGB | `73.240 B` (`71,5 KB`) | OK |
| `wf-08-resultado-ofensiva.png` | [wf-08-resultado-ofensiva.png](arte/cliente-completo/wireframes/wf-08-resultado-ofensiva.png) | `1920×1080` RGB | `99.340 B` (`97,0 KB`) | OK |

#### Especificações técnicas (`specs/`, `4/4`)
| Spec | Link | Tamanho exato | Status |
|---|---|---|---|
| `mapa-base-e-fluxo-cliente-menus.md` | [mapa-base-e-fluxo-cliente-menus.md](specs/mapa-base-e-fluxo-cliente-menus.md) | `48.537 B` (`47,4 KB`) | OK |
| `mapa-mestre-corredor-e-eras.md` | [mapa-mestre-corredor-e-eras.md](specs/mapa-mestre-corredor-e-eras.md) | `24.958 B` (`24,4 KB`) | OK |
| `prototipo-greybox-2-semanas.md` | [prototipo-greybox-2-semanas.md](specs/prototipo-greybox-2-semanas.md) | `12.781 B` (`12,5 KB`) | OK |
| `telemetria-minima-prototipo.md` | [telemetria-minima-prototipo.md](specs/telemetria-minima-prototipo.md) | `33.154 B` (`32,4 KB`) | OK |

### 1.7 Lore, Gemas, Fichas de Personagens, 10 Eras, Campanha 2 e 6 Finais

#### Documentos-chave e Fichas de Personagens (`6/6`)
| Categoria | Link | Tamanho exato | Status |
|---|---|---|---|
| Lore fechada (v1) | [lore-fechada-v1.md](lore/lore-fechada-v1.md) | `71.691 B` (`70,0 KB`) | OK |
| Gemas das 6 raças | [gemas-das-seis-racas.md](design-pack/gemas-das-seis-racas.md) | `2.845 B` (`2,8 KB`) | OK |
| Ficha de personagem | [ficha-anunaki.md](arte/personagens/anunaki/ficha-anunaki.md) | `24.432 B` (`23,9 KB`) | OK |
| Ficha de personagem | [ficha-arcturiano.md](arte/personagens/arcturiano/ficha-arcturiano.md) | `26.181 B` (`25,6 KB`) | OK |
| Ficha de personagem | [ficha-grey.md](arte/personagens/grey/ficha-grey.md) | `18.117 B` (`17,7 KB`) | OK |
| Ficha de personagem | [ficha-mantis.md](arte/personagens/mantis/ficha-mantis.md) | `25.468 B` (`24,9 KB`) | OK |
| Ficha de personagem | [ficha-nordico.md](arte/personagens/nordico/ficha-nordico.md) | `29.103 B` (`28,4 KB`) | OK |
| Ficha de personagem | [ficha-reptiliano.md](arte/personagens/reptiliano/ficha-reptiliano.md) | `19.477 B` (`19,0 KB`) | OK |

#### Pastas das 10 Eras (`arte/eras/`, `10/10` pastas · `5` arquivos por pasta)
| Era (pasta) | Ficha `.md` (link) | Arquivos | Tamanho total da pasta | Status |
|---|---|---|---|---|
| `arte/eras/era-1-primitiva/` | [ficha-era-1-primitiva.md](arte/eras/era-1-primitiva/ficha-era-1-primitiva.md) (`11.781 B`) | `5` | `5.211.637 B` (`4,97 MB`) | OK |
| `arte/eras/era-10-cascata/` | [ficha-era-10-cascata.md](arte/eras/era-10-cascata/ficha-era-10-cascata.md) (`15.596 B`) | `5` | `5.085.328 B` (`4,85 MB`) | OK |
| `arte/eras/era-2-egito/` | [ficha-era-2-egito.md](arte/eras/era-2-egito/ficha-era-2-egito.md) (`13.541 B`) | `5` | `5.252.619 B` (`5,01 MB`) | OK |
| `arte/eras/era-3-classica/` | [ficha-era-3-classica.md](arte/eras/era-3-classica/ficha-era-3-classica.md) (`14.175 B`) | `5` | `5.400.473 B` (`5,15 MB`) | OK |
| `arte/eras/era-4-medieval/` | [ficha-era-4-medieval.md](arte/eras/era-4-medieval/ficha-era-4-medieval.md) (`10.011 B`) | `5` | `5.307.753 B` (`5,06 MB`) | OK |
| `arte/eras/era-5-navegacoes/` | [ficha-era-5-navegacoes.md](arte/eras/era-5-navegacoes/ficha-era-5-navegacoes.md) (`9.966 B`) | `5` | `5.230.013 B` (`4,99 MB`) | OK |
| `arte/eras/era-6-industrial/` | [ficha-era-6-industrial.md](arte/eras/era-6-industrial/ficha-era-6-industrial.md) (`11.279 B`) | `5` | `5.454.581 B` (`5,20 MB`) | OK |
| `arte/eras/era-7-guerras/` | [ficha-era-7-guerras.md](arte/eras/era-7-guerras/ficha-era-7-guerras.md) (`14.442 B`) | `5` | `4.647.309 B` (`4,43 MB`) | OK |
| `arte/eras/era-8-atual/` | [ficha-era-8-atual.md](arte/eras/era-8-atual/ficha-era-8-atual.md) (`11.435 B`) | `5` | `5.150.577 B` (`4,91 MB`) | OK |
| `arte/eras/era-9-futura-proxima/` | [ficha-era-9-futura-proxima.md](arte/eras/era-9-futura-proxima/ficha-era-9-futura-proxima.md) (`15.317 B`) | `5` | `6.777.575 B` (`6,46 MB`) | OK |

#### Campanha 2 — Humano 2.0 → 5.0 (`arte/campanha-2/`, `4` artes + README + `2` descartes)
| Tipo | Link | Dimensões | Tamanho exato | Status |
|---|---|---|---|---|
| Arte conceitual | [01-humano-2-0-armas-pensam.png](arte/campanha-2/01-humano-2-0-armas-pensam.png) | `1344×756` RGB | `2.047.172 B` (`1,95 MB`) | OK |
| Arte conceitual | [02-humano-3-0-corpo-e-peca.png](arte/campanha-2/02-humano-3-0-corpo-e-peca.png) | `1344×756` RGB | `1.693.459 B` (`1,62 MB`) | OK |
| Arte conceitual | [03-humano-4-0-a-rede.png](arte/campanha-2/03-humano-4-0-a-rede.png) | `1344×756` RGB | `1.479.053 B` (`1,41 MB`) | OK |
| Arte conceitual | [04-humano-5-0-a-colmeia.png](arte/campanha-2/04-humano-5-0-a-colmeia.png) | `1344×756` RGB | `1.845.477 B` (`1,76 MB`) | OK |
| README | [README-campanha-2.md](arte/campanha-2/README-campanha-2.md) | — | `13.923 B` (`0,01 MB`) | OK |
| Backup pré-v3.1 | [01-humano-2-0-armas-pensam-pre-v31.png](arte/campanha-2/descartes/01-humano-2-0-armas-pensam-pre-v31.png) | `1344×756` RGB | `1.723.700 B` (`1,64 MB`) | OK |
| Backup pré-v3.1 | [04-humano-5-0-a-colmeia-pre-v31.png](arte/campanha-2/descartes/04-humano-5-0-a-colmeia-pre-v31.png) | `1344×756` RGB | `1.620.687 B` (`1,55 MB`) | OK |

#### Os 6 Finais por Raça (`arte/finais/`, `6` artes + README)
| Tipo | Link | Dimensões | Tamanho exato | Status |
|---|---|---|---|---|
| Arte de epílogo | [01-final-grey-curiosidade.png](arte/finais/01-final-grey-curiosidade.png) | `1344×756` RGB | `1.556.623 B` (`1,48 MB`) | OK |
| Arte de epílogo | [02-final-reptiliano-honra.png](arte/finais/02-final-reptiliano-honra.png) | `1344×756` RGB | `1.939.110 B` (`1,85 MB`) | OK |
| Arte de epílogo | [03-final-arcturiano-escuta.png](arte/finais/03-final-arcturiano-escuta.png) | `1344×756` RGB | `1.556.035 B` (`1,48 MB`) | OK |
| Arte de epílogo | [04-final-anunaki-obra.png](arte/finais/04-final-anunaki-obra.png) | `1344×756` RGB | `1.711.594 B` (`1,63 MB`) | OK |
| Arte de epílogo | [05-final-mantis-apetite.png](arte/finais/05-final-mantis-apetite.png) | `1344×756` RGB | `1.836.663 B` (`1,75 MB`) | OK |
| Arte de epílogo | [06-final-nordico-vigilancia.png](arte/finais/06-final-nordico-vigilancia.png) | `1344×756` RGB | `1.550.960 B` (`1,48 MB`) | OK |
| README | [README-finais-por-raca.md](arte/finais/README-finais-por-raca.md) | — | `26.415 B` (`0,03 MB`) | OK |

---

## Seção 2 — Checklist Peça a Peça (Aprovar / Ajustar / Reprovar)

Marque **uma opção por item** durante a auditoria com **Felipe + Brainiac** e registre notas ou ajustes pontuais na coluna de observações.

| # | Peça | Referências | Critérios objetivos de auditoria | Decisão do Felipe | Notas |
|---|---|---|---|---|---|
| 1 | **Capa (6 Naves Oficiais + `logo-v3-04`)** | [p01.jpg](arte/biblia-v3-previews/p01.jpg) · [02a](arte/conjunto/02a-key-art-provisoria-sem-logo.png) · [02b](arte/conjunto/02b-key-art-provisoria-com-logo-v3.png) | Pintura contínua edge-to-edge com as **6 naves oficiais** em órbita (Grey, Anunaki, Reptiliano, Arcturiano, Nórdico, Mantis; 3 genéricas removidas) + **`logo-v3-04.png`** (`29 px` livres sobre o brilho do halo do Grey / `41 px` sobre a esfera sólida); badges `V3.4` sem cobrir filhotes/botas; leitura preservada em miniatura `10%`. *Ressalvas menores herdadas:* lente dupla fina no Nórdico, losango lateral no martelo do Anunaki, fivela `V/Y` no Reptiliano. | `[ ] Aprovado` `[ ] Ajustar` `[ ] Reprovar` | |
| 2 | **Logo Oficial (`logo-v3-04`) & 6 Gemas** | [p03.jpg](arte/biblia-v3-previews/p03.jpg) · [logo-v3-04.png](arte/logo-v3/principais/logo-v3-04.png) · [gemas](design-pack/gemas-das-seis-racas.md) | Confirmar **`logo-v3-04.png`** como fonte única oficial (`logo-referencia-brainiac.png`, `simbolo-v3-02.png` e `horizontal-v3-01.png` NÃO são a logo oficial e não constam na v3.4); validar ordem horária `12h→10h`, cor + forma reconhecíveis em `96/48 px` e `P&B`, halo pessoal do Grey separado da moldura dourada e grafia `CHRONO COALITION`. | `[ ] Aprovado` `[ ] Ajustar` `[ ] Reprovar` | |
| 3 | **Mantis bípede + Enxame chibi** | [p01](arte/biblia-v3-previews/p01.jpg) · [p05](arte/biblia-v3-previews/p05.jpg) · [p18](arte/biblia-v3-previews/p18.jpg) · [p19](arte/biblia-v3-previews/p19.jpg) · [ficha-mantis](arte/personagens/mantis/ficha-mantis.md) | Mantis bípede armadurado com gema oval vertical `#A6E22E` no tórax; **enxame real de filhotes chibi distintos** (`4` na capa `02a`/`02b`, `5` na `p19`, zero clone solitário); `swarm_2` fora da lâmina direita; nave-inseto separada do herói. Unificar termo *Enxame* vs. *Assassino*. | `[ ] Aprovado` `[ ] Ajustar` `[ ] Reprovar` | |
| 4 | **Gema do Nórdico (losango violeta limpo)** | [p01](arte/biblia-v3-previews/p01.jpg) · [p05](arte/biblia-v3-previews/p05.jpg) · [p21](arte/biblia-v3-previews/p21.jpg) · [p22](arte/biblia-v3-previews/p22.jpg) · [p23](arte/biblia-v3-previews/p23.jpg) · [ficha-nordico](arte/personagens/nordico/ficha-nordico.md) | Losango vertical violeta `#8B7CFF` **100% desobstruído** no peito e no rifle; botas limpas em pedra seca; selo `10H · APAGAR` legível em `p21`; uniforme branco/capa preservados após remoção das cunhas/réguas em `p05`. Avaliar lente dupla fina vs. monóculo isolado na capa. | `[ ] Aprovado` `[ ] Ajustar` `[ ] Reprovar` | |
| 5 | **Recortes RGBA / grade `3×3` / 2 cards de nave** | [p05](arte/biblia-v3-previews/p05.jpg)–[p23](arte/biblia-v3-previews/p23.jpg) · [p25](arte/biblia-v3-previews/p25.jpg)–[p43](arte/biblia-v3-previews/p43.jpg) | Zero medalhão/quadrado branco em expressões (`p06/09/12/15/18/21`) e ações (`p07/10/13/16/19/22`); **grade `3×3` nativa RGBA** (`ÍNT./RACH./DESTR.`, zero `08b` branco); **2 cards de nave separados** (vitrine RGBA + cena limpa, zero nave duplicada); `70/70` recortes das eras limpos; patches v3.3.1 e v3.3.2 conferidos. | `[ ] Aprovado` `[ ] Ajustar` `[ ] Reprovar` | |
| 6 | **Três Atos & Lore fechada** | [p04.jpg](arte/biblia-v3-previews/p04.jpg) · [lore-fechada-v1.md](lore/lore-fechada-v1.md) | Ato I (*A Invasão Fácil*, Eras 1–4), Ato II (*O Rio Fica Marrom*, Eras 5–8), Ato III (*O Efeito Cascata*, Eras 9–10 + epílogos); tom humor na superfície + mensagem de carona sem sermão, sem gore, sem vilão de capa preta e sem IP de terceiros; separação `CANON × PROPOSTA × PENDÊNCIA PABLO`; 6 buracos de lore resolvidos em gameplay. | `[ ] Aprovado` `[ ] Ajustar` `[ ] Reprovar` | |
| 7 | **Mapas por Era (11 plantas + eventos)** | [p26](arte/biblia-v3-previews/p26.jpg)–[p45](arte/biblia-v3-previews/p45.jpg) · [README-carto](arte/mapas/cartografia-eras/README-cartografia-eras.md) · [spec-corredor](specs/mapa-mestre-corredor-e-eras.md) · [01a](arte/mapas/01a-planta-mestra-medida-unity.png) · [03a](arte/mapas/03a-planta-base-coalizao-medida.png) | Base `48×36 m` (`mapa-00`) + Eras 1–10 `204×36 m` (`mapa-01..10`); Spawn/Âncora (`ANC`), Torres `T1..T3`, Arena `BOSS` (`Ø 22 m`), rotas inimigas + aéreas/flanco `+1,5 m`, **apenas `C1..C8` construíveis**, gargalo **`Z3` `10 m`**, eventos anti-repetição (`6/6` artes em `eventos-eras/`, aviso `3,0 s` `#FF7043`). Reconciliar Era 3/Era 8, `03a` vs `01a`, e ressalvas de `01b`/`03b`. | `[ ] Aprovado` `[ ] Ajustar` `[ ] Reprovar` | |
| 8 | **Cliente & Menus completos** | [p46.jpg](arte/biblia-v3-previews/p46.jpg) · [spec-cliente](specs/mapa-base-e-fluxo-cliente-menus.md) · `art-01..08` · `wf-01..08` | 8 telas PT-BR consistentes (art + wireframe); **zero modo Versus/PvP no MVP**; lore opcional via `ARQUIVO*` (zero cutscene obrigatória); 2 grátis/rotação (Grey + Reptiliano) + 4 por `Fragmentos` (zero P2W); **loja cosmética + 1ª skin grátis de isca** (*gema travada* + hitbox idêntica); ranking local/Steam Friends c/ reset dom. `23:59`; paleta oficial `#0B1026/#151B3D/#A6E22E/#FF7043`. | `[ ] Aprovado` `[ ] Ajustar` `[ ] Reprovar` | |
| 9a | **Extras — Campanha 2 (`Humano 2.0 → 5.0`)** | [p47.jpg](arte/biblia-v3-previews/p47.jpg) · [README-campanha-2](arte/campanha-2/README-campanha-2.md) | Escopo futuro/DLC fora do MVP; zero crianças, zero gore, zero texto de IA; avaliar ressalvas de `02-humano-3-0-corpo-e-peca.png` (5 braços vs. 4 especificados no ciborgue esquerdo + olho óptico/mecânico vs. olho orgânico do *Primeiro Montado*) e ausência do Servidor de Batalha destacado em `01`. | `[ ] Aprovado` `[ ] Ajustar` `[ ] Reprovar` | |
| 9b | **Extras — 6 Finais por Raça** | [p48.jpg](arte/biblia-v3-previews/p48.jpg) · [README-finais](arte/finais/README-finais-por-raca.md) | Epílogos jogáveis (mecânica virada do avesso), sem sermão, humanos aprendendo junto, restauração reversa do vale; `6/6` artes fiéis aos turnarounds e gemas; zero gore/texto garbled/bandeiras reais. | `[ ] Aprovado` `[ ] Ajustar` `[ ] Reprovar` | |
| 9c | **Extras — Seis Sombras & Stats `0–10`** | [p49.jpg](arte/biblia-v3-previews/p49.jpg) · [01a-cego](arte/conjunto/01a-teste-seis-sombras-cego.png) · [01b-gabarito](arte/conjunto/01b-teste-seis-sombras-escala-gabarito.png) | Fazer teste cego de `01a` **antes** de abrir o gabarito; confirmar `6/6` silhuetas distintas em ~`110 px` (inclusive Arcturiano `2,00 m` vs. Nórdico `1,95 m`), escala cabeça–pés e tabela `0–10`. | `[ ] Aprovado` `[ ] Ajustar` `[ ] Reprovar` | |
| 9d | **Extras — Telemetria mínima & Greybox** | [spec-telemetria](specs/telemetria-minima-prototipo.md) · [spec-greybox](specs/prototipo-greybox-2-semanas.md) | Fase 1 100% local/offline (`JsonlLocalTelemetrySink`, custo US$ 0), **zero PII** (allowlist estrita), opt-out imediato em `CONFIG. → PRIVACIDADE / DADOS`, UUIDv4 aleatório rotativo `30 d` e zero SDK externo antes do Go. | `[ ] Aprovado` `[ ] Ajustar` `[ ] Reprovar` | |
| 9e | **Extras — Versão leve mobile (v3.4)** | [biblia-v3-provisoria-leve.pdf](chrono-coalition-biblia-v3-provisoria-leve.pdf) | `13.810.896 B` (`13,17 MB` ≤ `20 MB`), `50/50` páginas `1152×648 pt`, `0` erros/avisos MuPDF, legibilidade preservada em celular/tablet para compartilhamento interno (após aprovação do Felipe). | `[ ] Aprovado` `[ ] Ajustar` `[ ] Reprovar` | |

---

## Seção 3 — Evidência da Conferência Cruzada de Resíduos (`p05, p07, p13, p16, p19, p35, p37` + sanity `p01`)

As 7 páginas abaixo + `p01` (sanity check) foram **renderizadas diretamente de `chrono-coalition-biblia-v3-provisoria-leve.pdf`** (`1920×1080`) e inspecionadas visualmente **com zoom `2×`** após o Patch v3.3.2 (incluindo devolução e segunda passada cirúrgica sobre `p05, p13, p16, p19`).

| Página | Recorte(s) | Achado na v3.3.1 | Correção aplicada na v3.3.2 (passadas 1 e 2) | Resultado pós-reexportação (direto de `-leve.pdf`) | Ressalva residual honesta |
|---|---|---|---|---|---|
| **`p01`** *(sanity)* | `02b-key-art-provisoria-com-logo-v3.png` | [02b-key-art-provisoria-com-logo-v3.png](arte/conjunto/02b-key-art-provisoria-com-logo-v3.png) | `2688×1512` RGB | `6.013.882 B` (`5,74 MB`) | OK (v3.4 · 6 naves + logo-v3-04) |
| **`p05`** | `arcturiano/turn_front.png`, `anunaki/turn_front.png`, `nordico/turn_front.png`, `mantis/turn_front.png` | Cunha branca do Nórdico já removida na v3.3.1, mas restavam traços horizontais finos externos das réguas em `arcturiano`, `anunaki`, `nordico` e `mantis` | Removidas barras horizontais neutras e halos triangulares dos cristais (`arc`: `760` + `434` bars, `154` halos, `hem_restored=278`; `anu`: `1008` bars + `30` extra; `nor`: `6740` bars; `man`: `644` bars + `196` bolso) | **PASS** (conferido em 100% e zoom `2×`) — 2 tracinhos à direita dos cristais do Arcturiano e fiapos do Mantis 100% removidos; uniformes/botas/sandálias íntegros | Nenhuma visível |
| **`p07`** | `grey/ship_cut.png`, `grey/turn_34.png` | Mordida em `V` já resolvida na v3.3.1, porém com faixa horizontal acidental sob gema hexagonal / borda serrilhada no brilho do propulsor e réguas externas em `turn_34` | `ship_cut.png` reextraído íntegro (`603×374`), casco restaurado, bolsas laterais removidas e brilho central ciano com degradê alfa suave; `turn_34.png` limpo (`4269` bars) | **PASS** (conferido em 100% e zoom `2×`) — disco voador e hexágono impecáveis, propulsor suave, zero régua externa em `turn_34` | Apenas recorte plano mínimo na borda inferior do anel azul mais baixo de levitação em `turn_34` (imperceptível em 100%) |
| **`p13`** | `arcturiano/turn_34.png` | Faixa vertical grande removida na v3.3.1, mas restavam bolsos brancos internos (crescente do cajado, vão cajado/túnica, halo do cristal esquerdo, barra inferior) e várias réguas horizontais | Passada 1: `flood=20128`, `bars=1071`, `hem_restored=210`, `dust=20`, `fringe=103`. Passada 2: bolso do crescente (`274` px + `19` fringe) e lasca escura/branca da barra inferior esquerda (`159` px + `17` fringe) limpos | **PASS** (conferido em 100% e zoom `2×`) — réguas, halo do cristal, bolso do crescente e lasca inferior removidos; gota ciano, 3 cristais, faixa e túnica protegidos | Residual microscópico de ~`1–2 px` de antialiasing junto ao contorno interno do crescente (invisível em 100%) |
| **`p16`** | `anunaki/turn_34.png`, `action_1_cut.png` | Lasca/letra e poça em `action_1` removidas na v3.3.1; na conferência 2× surgiram réguas à esquerda do joelho + **3 bolsos brancos fechados** visíveis em 100% (tronco/braço esq., acima da ombreira/nuca, cinto/mão esq.) | Passada 1: `bars=333`, `dust=13`. Passada 2: os 3 bolsos fechados removidos (`pockets=553`, `fringe=248`, `det=7`); `action_1_cut.png` mantido | **PASS** (conferido em 100% e zoom `2×`) — todos os 3 bolsos brancos e réguas 100% removidos sobre `#151B3D`; armadura, martelo, barba e sandálias intactos | Nenhuma visível |
| **`p19`** | `mantis/turn_34.png`, `swarm_2.png` | `swarm_2` recuado na v3.3.1; restavam réguas externas à esquerda dos joelhos e pequenos bolsos brancos fechados (punhos/lâminas/cintura) | Passada 1: `bars=868`. Passada 2: bolsos fechados e specks limpos (`pockets=465`, `fringe=442`, `det=25`); antenas verdes e olhos protegidos | **PASS** (conferido em 100% e zoom `2×`) — réguas externas e bolsos visíveis removidos; `5` filhotes distintos bem separados das lâminas | Fenda mínima de ~`1–2 px` na dobra interna de punho/lâmina em zoom `2×` (invisível em 100%) |
| **`p35`** | `era-6/leader_cut.png` (Barão da Fuligem) | Poça cinza-claro sob pés do mech já removida na v3.3.1 (`7.645 px`) | Não alterada na v3.3.2 (zero resíduo detectado) | **PASS** (conferido direto de `-leve.pdf`) — zero poça sob os pés do mech, torre/4 unidades limpas | Nenhuma |
| **`p37`** | `era-7/leader_cut.png` (Coronel Bigode) | Poça cinza-claro sob esteiras do tanque já removida na v3.3.1 (`11.454 px`) | Não alterada na v3.3.2 (zero resíduo detectado) | **PASS** (conferido direto de `-leve.pdf`) — zero poça sob as esteiras do tanque, torre/4 unidades limpas | Nenhuma |

*Nota sobre a segunda passada:* na primeira verificação 2× de `-leve.pdf` pós-v3.3.2, os 3 bolsos brancos fechados de `p16`, o bolso do crescente de `p13` e as 2 linhas direitas de `p05` ainda estavam visíveis e foram devolvidos uma única vez ao integrador; todos foram resolvidos e reverificados em disco nesta versão final.

---

## Seção 3.1 — Changelog da Bíblia v3.4 (PROVISÓRIA)

- **Regra da Logo Oficial aplicada em 100% do PDF (`0` referências proibidas):** única fonte oficial **`docs/arte/logo-v3/principais/logo-v3-04.png`** (e recorte alfa limpo `logo_v3_04_clean.png`, `890×943` RGBA, `interior_holes=0`, `core_rgb_diff=0`). Confirmado via auditoria do HTML gerado e de `_CACHE_MAP`: `0` usos de `simbolo_v3_02`, `simbolo-v3-02`, `horizontal-v3-01`, `horizontal_v3_01`, `logo-referencia-brainiac`, `chrono-coalition-logo-grey-gemas` e `logo_v3_04_cut`.
- **Capa `02a`/`02b` (`p01`):** 3 naves genéricas substituídas pelas **6 naves oficiais** em órbita (`grey`, `anunaki`, `reptiliano`, `arcturiano`, `nordico`, `mantis`), com `max pixel diff = 0` em toda a metade inferior (`y >= 560`). Logo `logo_v3_04_clean.png` posicionada em `02b` com `29 px` livres sobre o brilho do halo do Grey (`41 px` acima da esfera sólida). Backups v3.3 preservados em `arte/conjunto/descartes/02a|02b-v33-naves-genericas.png`.
- **Spread `p03` redesenhado (`v34_logo_p03.py`):** vitrine exclusiva de `logo_v3_04_clean.png` (`430 px`) + testes `96/48 px` e `P&B` + aplicação full-frame original `logo-v3-04.png` + regras invioláveis + 6 gemas SVG (`12h→10h`) + 8 swatches da Nave-Mãe.
- **Design editorial & tipografia (`v34_editorial_theme.py`):** paleta obsidiana-cósmica + ouro antigo, fundos vetoriais SVG temáticos (`opening`, `acts`, `hero`, `era`, `base`, `client`, `campaign2`, `endings`, `appendix`, `closing`), cantoneiras metálicas, filete ouro→ciano com losango central nos fólios `V3.4` (dígitos em `Bahnschrift` para evitar `1`/`I`), `enhance_hero_eyebrow` em `p06/09/12/15/18/21` e spreads monumentais em `p04` (Três Atos) e `p05` (Seis Heróis com plintos esculturais e réguas calibradas).
- **Preservação integral:** `215/215` recortes RGBA de heróis (grade `3×3`, `5` filhotes chibi distintos do Mantis em `p19`, `72/72` skins, stats `0–10`), `70/70` recortes RGBA de eras, `11/11` mapas cartográficos Unity (`1:1`, sem sobreposição), `v1.pdf` e `v2-provisoria.pdf` intactos.
- **Exportação dual validada:** Master `239.621.555 B` (`228,52 MB`) · Leve `13.810.896 B` (`13,17 MB`) · `50/50` págs `1152×648 pt` · `0` avisos MuPDF · `50/50` previews `<= 1 MB` · `8/8` `assets-reduzidos <= 1 MB`.

---

## Seção 4 — Reconciliações Antes do Blockout Unity & Governança

- **Git / Zero efeitos externos:** `HEAD` intacto em `2b317a9`. Nenhum commit, push, gasto, envio externo ou publicação foi realizado. Zero PII em disco neste documento.
- **Reconciliações registradas em [README-cartografia-eras.md](arte/mapas/cartografia-eras/README-cartografia-eras.md) (decisão Felipe + Brainiac antes do NavMesh bake):**
  1. **Base `03a (Z = -36..0)` vs. `01a (Z = -24..0)`:** unificar comprimento `Z`, largura lateral, posição da Âncora (`(0,-14)` vs. `(0,-12)`) e rótulo `14 m / 2,33 s` vs. `28 m / 4,67 s`.
  2. **Lista oficial das 6 eras de lançamento:** reconciliar Era 3 (`ficha-era-3-classica.md` vs. `02a`/Sprint 9) e Era 8 (Sprint 5 vs. Sprint 9).
  3. **Vocabulário do Mantis:** padronizar *Enxame* (`gemas-das-seis-racas.md`) vs. *Assassino* (`01a`).
  4. **Ressalvas geométricas de `01b` e `03b`:** flanco sul `X=+7..+18` DEVE ser elevado **`Y = +1,5 m`** e usar apenas **`C1..C8`**; na Base `03b`, trocar luzes placeholder pelas 6 gemas `12h→10h` (zero magenta), manter Ranking/Boneco ao norte (`Z = -8`) e trocar hologramas placeholder.
  5. **Checagens `01a` e pendências de arte:** parede traseira da Arena (`Z = 180` vs. `Z = 183 m`), `C7` na costura `X = +7`, ponte `Z = 18` fora do `NavMesh`, unidades pendentes nas Eras 2/4/5/6/8 e `PROPOSTA`s de eventos nas Eras 7/8/10.
