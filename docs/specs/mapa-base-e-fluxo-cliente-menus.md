# Spec — Mapa da Base da Coalizão e Fluxo Completo de Cliente & Menus (CHRONO COALITION)

> [!WARNING]
> **Status:** `PROVISÓRIO` — aguardando revisão e aprovação explícita de Felipe e Brainiac. Nada neste documento está aprovado em nome de Felipe.  
> **Data:** 2026-12-22 · **Sprint:** 9 · **Idioma:** PT-BR  
> **Escopo:** especificação funcional, espacial (CAD Unity `1 u = 1 m`) e visual (8 telas) do **Mapa de Início da Coalizão** e do **fluxo completo de cliente e menus**, preservando alinhamento com o protótipo greybox de 2 semanas ([`prototipo-greybox-2-semanas.md`](prototipo-greybox-2-semanas.md)), a paleta e as gemas oficiais ([`gemas-das-seis-racas.md`](../design-pack/gemas-das-seis-racas.md)) e a auditoria das telas provisórias ([`README-cliente-provisorio.md`](../arte/cliente-provisorio/README-cliente-provisorio.md)).

---

## 1. Resumo das Decisões Obrigatórias (Pablo & Felipe)

Estas diretrizes regem toda a arquitetura de navegação, base jogável, UI e economia deste documento:

1. **Zero modo versus/PvP no MVP:** foco exclusivo em experiência **solo** (com arquitetura preparada para **co-op futuro**). O botão de modo Versus é **removido** do cliente inicial e não há fila/matchmaking competitivo.
2. **Lore fora da dorsal inicial:** **zero cutscene obrigatória** antes de jogar. A narrativa e as fichas de mundo ficam em acesso discreto e opcional pela aba secundária **`ARQUIVO*`** (topo da interface) e no terminal lateral da Base. Meta: entrar em combate em **1 clique** no menu ou caminhada curta na Base.
3. **Desbloqueio de raças estilo LoL (zero pay-to-win):** todas as 6 raças são acessíveis jogando, sem compra obrigatória com dinheiro real:
   - **2 grátis / rotação semanal:** **Grey** (inicial permanente) + **Reptiliano** (em rotação semanal).
   - **4 desbloqueáveis com `Fragmentos` ganhos em partida:** **Arcturiano** (`1.200`), **Anunaki** (`1.200`), **Mantis** (`1.600`) e **Nórdico** (`1.600`).
4. **Monetização cosmética + Skin Grátis de Isca:** receita principal prevista exclusivamente em cosméticos. Na **1ª vitória** (ex.: derrubar **3 Grandes Fogueiras na Era 1**), o jogador libera uma 1ª skin simples/recolor gratuita — exemplo: ***Grey — Jaleco Recruta*** — que puxa o jogador para conhecer a aba `LOJA` sem forçar gasto. Regra inviolável: **hitbox, dano, vida e velocidade permanecem idênticos**, e a **cor e o formato da gema racial nunca mudam** em skins (*gema travada*).
5. **Ranking simples e barato entre amigos:** reset semanal todo **domingo às 23:59**, baseado apenas em lista **local / Steam Friends**, enviando **1 payload JSON leve** ao fim de cada ofensiva. Zero servidor competitivo global e zero anti-cheat pesado nesta fase.
6. **Paleta oficial e acessibilidade forma + cor:** nenhum estado, raça, raridade ou alerta é comunicado apenas por cor. Toda a UI respeita os tokens oficiais e as **6 gemas** em sentido horário `12h → 10h` (ou esquerda → direita em listas e seletores).

### 1.1 Tokens de Paleta Oficial de Interface

| Papel na interface | Cor | Hex | Uso na UI |
|---|---|---|---|
| Fundo do cliente | Azul-noite profundo | `#0B1026` | Plano de fundo de menus, canvas base e transições |
| Painéis e cartas | Azul-marinho escuro | `#151B3D` | Cards, molduras de estações, modais e contêineres |
| Bordas estruturais | Azul-ardósia | `#2A3566` | Contorno de painéis, trilhas de barra e divisórias |
| Texto principal | Branco aurora | `#F4F7FF` | Títulos, valores numéricos e rótulos prioritários |
| Texto secundário | Azul-claro suave | `#A9B4D8` | Legendas, atalhos, descrições e notas auxiliares |
| Ação principal (`JOGAR`) | Verde-limão | `#A6E22E` | CTA primário (texto escuro), vida do herói, vitória/aberto |
| Perigo / horda humana | Laranja extração | `#FF7043` | Empurrão humano, alertas de evento (sem vermelho-sangue) |
| Ouro / recompensa | Dourado quente | `#FFC94D` | `Fragmentos`, destaques, títulos de seção e metas |
| Energia temporal | Violeta | `#8B7CFF` | Cadeados de eras bloqueadas e anel-relógio temporal |

### 1.2 As 6 Gemas Oficiais (Ordem Horária `12h → 10h` / Esquerda → Direita)

Conforme [`gemas-das-seis-racas.md`](../design-pack/gemas-das-seis-racas.md), cada gema deve ser identificável mesmo em **preto e branco e em tamanho reduzido**:

| Posição (relógio) | Raça | Função | Gema | Hex | Forma obrigatória | Custo (MVP) |
|---|---|---|---|---|---|---|
| `12h` | **Grey** | Controlador | Safira pulso | `#38B6FF` | **Hexágono** | Grátis (inicial) |
| `2h` | **Reptiliano** | Tanque | Âmbar de guerra | `#FFB02E` | **Triângulo apontando para cima** | Rotação semanal |
| `4h` | **Arcturiano** | Suporte | Opala de luz | `#7FE7DC` | **Gota** | `1.200 Fragmentos` |
| `6h` | **Anunaki** | Engenheiro | Topázio de fundação | `#D9A441` | **Quadrado** | `1.200 Fragmentos` |
| `8h` | **Mantis** | Enxame | Peridoto vivo | `#A6E22E` | **Oval vertical (ovo)** | `1.600 Fragmentos` |
| `10h` | **Nórdico** | Atirador | Ametista aurora | `#8B7CFF` | **Losango vertical** | `1.600 Fragmentos` |

---

## 2. Mapa de Início da Coalizão (Base / Ponte de Preparação)

O hub jogável fica ancorado diretamente em `Z = 0` do Corredor Mestre (`180 m × 36 m`), evitando tela de carregamento extra entre preparação e combate no protótipo.

**Referências visuais:**
- Planta CAD medida (`1 u Unity = 1 m` — **fonte numérica de verdade**): [`03a-planta-base-coalizao-medida.png`](../arte/mapas/03a-planta-base-coalizao-medida.png)
- Planta cartográfica ilustrada (`2560×1440`, `27,0 px/m`, Bíblia v3.2 `p45`, **PROVISÓRIO**): [`mapa-00-base-inicio-coalizao.png`](../arte/mapas/cartografia-eras/mapa-00-base-inicio-coalizao.png) · Guia geral e reconciliações (`mapa-00..mapa-10`): [`README-cartografia-eras.md`](../arte/mapas/cartografia-eras/README-cartografia-eras.md)
- Conceito isométrico provisório: [`03b-mapa-base-coalizao-arte-isometrica.png`](../arte/mapas/03b-mapa-base-coalizao-arte-isometrica.png)

### 2.1 Dimensões CAD e Coordenadas (Unity `1 u = 1 m`)

| Parâmetro | Valor exato |
|---|---|
| Área total jogável | **`48 m × 36 m`** (`1.728 m²`) |
| Eixo lateral (`X`) | **`-24 m` a `+24 m`** |
| Eixo longitudinal (`Z`) | **`-36 m` a `0 m`** (conectado ao corredor em `Z = 0`) |
| Largura do Portão Zero | **`14 m`** (`X = -7 m` a `+7 m`, em `Z = 0`) |
| Velocidade base de caminhada | **`6,0 m/s`** |
| Meta UX (`Spawn → Portão Zero`) | **`14 m`** (`2,3 s` a `6,0 m/s`) — *ver ressalva geométrica abaixo* |

> [!NOTE]
> **Checagem geométrica honesta (`03a` vs. coordenadas):**  
> A prancha [`03a-planta-base-coalizao-medida.png`](../arte/mapas/03a-planta-base-coalizao-medida.png) registra a meta UX *"Spawn → 14 m → Portão Zero = 2,3 s de caminhada"*. Na planta medida, porém, as duas setas verdes dividem `Z = -28 → Z = 0` em **dois trechos de `14 m`**:
> - `Spawn (0, -28)` → `Âncora Temporal (0, -14)` = **`14 m`** (`2,33 s` a `6,0 m/s`).
> - `Âncora Temporal (0, -14)` → `Portão Zero (0, 0)` = **`14 m`** (`2,33 s` a `6,0 m/s`).
> - Caminhada contínua direta `Spawn → Portão Zero` = **`28 m`** (`4,67 s` a `6,0 m/s`).  
> **Decisão recomendada para o blockout Unity:** se a meta estrita for `2,3 s` do Spawn até cruzar o corredor, posicionar o retorno pós-vitória ou interação rápida direto na `Âncora Temporal` (`14 m` até `Z = 0`) ou oferecer botão/interação de embarque imediato ao tocar a Âncora; caso contrário, atualizar o texto da prancha `03a` para `28 m (4,7 s)`.  
> **Nota de integração com o Corredor Mestre:** a planta `01a` reserva uma base simplificada de `24 m` (`Z = -24..0`, Âncora em `(0, -12)`), enquanto esta planta dedicada `03a` expande o hub de preparação para `36 m` (`Z = -36..0`, Âncora em `(0, -14)`), mantendo o eixo lateral (`X = -24..+24` na base vs. `-18..+18` no corredor) conectado exatamente no `Portão Zero (Z = 0)`. Na integração Unity, consolidar uma única medida de `Z` da base antes do bake final do NavMesh.

### 2.2 Estações Interativas da Base

| # | Estação / Marco | Coordenadas `(X, Z)` | Dimensão / Raio | Função e integração com menus | Tela aberta | Telemetria |
|---|---|---|---|---|---|---|
| 0 | **Spawn Inicial** | `(0, -28)` | Ponto / marcador | Nasce aqui ao abrir o jogo ou voltar da ofensiva; linha visual direta para a Âncora e o Portão Zero. | — | `session_started` |
| 1 | **Âncora Temporal** | `(0, -14)` | **`Ø 8 m`** (`r = 4,0 m`) · **`HP 1000`** | Centro de defesa da base durante o combate. Ao recuar (`[B]`) ou morrer, o jogador volta aqui preservando `Fragmentos` e armas. Interagir em modo Base abre seleção de Era e início rápido da ofensiva (sem modo versus). | `WF-02` | `base_station_interacted` |
| 2 | **Seleção de Raça & Skins** | `(-14, -22)` | **`r = 3,5 m`** | Troca rápida de herói com prévia 3D, exibe as 2 raças grátis/rotação, as 4 desbloqueáveis por `Fragmentos` (estilo LoL) e botão direto para a `LOJA` / Skin Grátis de Isca. | `WF-02` / `WF-03` | `base_station_interacted`, `hero_unlocked`, `cosmetic_shop_opened` |
| 3 | **Bancada de Armas** | `(+14, -22)` | **`r = 3,5 m`** | Gasto de `Fragmentos` persistidos entre ofensivas para compra e upgrade de armas (*Luva de Pulso* inicial e *Lança Neural* perfurante). **Nota de escopo:** `03a` prevê *3 níveis no lançamento*; no protótipo greybox de 2 semanas mantém-se **1 nível de melhoria por arma**. | Painel overlay de loadout *(pós-WF)* | `base_station_interacted`, `weapon_upgraded` |
| 4 | **Ranking de Amigos + Arquivo** | `(-15, -8)` | **`r = 3,0 m`** | Placar semanal leve entre amigos (melhor era, menor tempo, torres derrubadas). Inclui aba/botão discreto e opcional **`ARQUIVO*`** (lore/fichas) fora da dorsal principal. | `WF-04` (ou modal `ARQUIVO*`) | `base_station_interacted`, `friend_rank_viewed` |
| 5 | **Boneco de Treino (DPS)** | `(+15, -8)` | **`r = 3,0 m`** | Alvo holográfico imortal para sentir auto-ataque (*Pulso Psíquico*), dano/recarga da *Onda de Repulsão* e alcance (**`11 m`** para o Grey) antes de cruzar o Portão Zero. | HUD local de DPS | `base_station_interacted` |
| 6 | **Portão Zero** | `Z = 0` (`X = -7..+7`) | Largura **`14 m`** | Saída física direta para o corredor da era selecionada; cruzar o gatilho inicia a ofensiva (ou solicita confirmação da Era ativa se não selecionada). | `WF-06` | `run_started` |

### 2.3 Ressalvas Honestas — Arte Isométrica `03b`

- **Anel do portal com 6 luzes circulares genéricas:** em [`03b-mapa-base-coalizao-arte-isometrica.png`](../arte/mapas/03b-mapa-base-coalizao-arte-isometrica.png), o arco central da Âncora Temporal exibe **6 gemas/luzes praticamente circulares/facetadas** com cores e posições incorretas (topo ciano, ~`2h` amarelo, ~`4h` laranja, ~`5h` **rosa/magenta**, ~`8h` roxo e ~`10h` **verde**). **Ação obrigatória na Unity 3D:** substituir os 6 engastes por malhas/emissivos com as **formas e cores oficiais em `12h → 10h`** definidas na seção 1.2 (`12h` hexágono `#38B6FF`, `2h` triângulo p/ cima `#FFB02E`, `4h` gota `#7FE7DC`, `6h` quadrado `#D9A441`, `8h` oval vertical `#A6E22E`, `10h` losango vertical `#8B7CFF`), eliminando totalmente o tom rosa/magenta.
- **Inversão espacial de Ranking/Arquivo e Boneco de Treino:** na perspectiva isométrica de `03b`, o quiosque de **Ranking/Arquivo** aparece na **base-esquerda (primeiro plano)** e o **Boneco de Treino** na **base-direita (primeiro plano)**, enquanto na planta CAD [`03a-planta-base-coalizao-medida.png`](../arte/mapas/03a-planta-base-coalizao-medida.png) ambos ficam ao **norte** (`(-15, -8)` e `(+15, -8)`), próximos ao Portão Zero. **A planta CAD `03a` governa o posicionamento e as colisões reais na Unity** (`48 m × 36 m`).
- **Hologramas genéricos na estação esquerda:** a bancada de **Seleção de Raça & Skins** exibe **3 hologramas humanos genéricos** como *placeholder* visual. Na Unity, substituir pelas malhas/prévias 3D dos **heróis alienígenas reais** da coalizão.
- **Elementos puramente cênicos:** a caverna à esquerda do Portão Zero e o diorama flutuante em `03b` servem apenas como atmosfera visual, sem sala ou colisão obrigatória no protótipo.

---

## 3. Fluxo Completo das 8 Telas (Diagrama Mermaid)

```mermaid
flowchart LR
    WF01["WF-01 Tela Inicial (Ponte de Comando)"] -->|"JOGAR (1 clique)"| WF06["WF-06 HUD da Partida"]
    WF01 -->|"BASE DA COALIZÃO"| BASE["Base Jogável (48 x 36 m)"]
    WF01 -->|"ERAS & RAÇAS"| WF02["WF-02 Seleção de Era & Raça"]
    WF01 -->|"LOJA (SKIN GRÁTIS!)"| WF03["WF-03 Loja de Cosméticos"]
    WF01 -->|"RANKING"| WF04["WF-04 Ranking entre Amigos"]
    WF01 -->|"CONFIG."| WF05["WF-05 Configurações & Acessibilidade"]
    WF01 -.->|"Opcional (fora da dorsal)"| ARQ["ARQUIVO* (Lore / Fichas)"]

    BASE -->|"Âncora (0, -14)"| WF02
    BASE -->|"Raça & Skins (-14, -22)"| WF02
    BASE -->|"Atalho Skins"| WF03
    BASE -->|"Ranking (-15, -8)"| WF04
    BASE -.->|"Terminal opcional"| ARQ
    BASE -->|"Portão Zero (Z = 0)"| WF06

    WF02 -->|"INICIAR OFENSIVA"| WF06
    WF04 -->|"DESAFIAR RECORDE"| WF02

    WF06 -->|"Torre derrubada (pausa)"| WF07["WF-07 Draft 1-de-3 Poderes"]
    WF07 -->|"ESCOLHER poder"| WF06
    WF06 -->|"[ESC] Pausa"| WF05
    WF06 -->|"Vitória, Derrota ou [B] Âncora"| WF08["WF-08 Resultado da Ofensiva"]

    WF08 -->|"EQUIPAR NA BASE"| BASE
    WF08 -->|"NOVA OFENSIVA"| WF06
    WF08 -->|"VER LOJA (SKIN GRÁTIS)"| WF03
    WF08 -->|"MENU INICIAL"| WF01
```

> **Regras transversais de barra superior (`WF-01` a `WF-05`):**
> - Abas fixas à esquerda: `INÍCIO` · `ERAS & RAÇAS` · `LOJA` · `RANKING` · `CONFIG.` · `ARQUIVO*` (visualmente discreta).
> - Saldos persistentes fixos à direita: `FRAGMENTOS` (ouro `#FFC94D`, ganhos jogando) e `CRÉD. COSM.` (azul-claro `#38B6FF`, reserva futura exclusiva para cosméticos — sem loja real no protótipo de 2 semanas).
> - **Nenhuma aba de PvP / Versus** e **nenhum bloqueio de cutscene**.

---

## 4. Detalhamento das 8 Telas

### 4.1 Inventário de Wireframes e Artes Provisórias

As **8/8 artes provisórias** estão agora em disco em `docs/arte/cliente-completo/arte-provisoria/` — **todas em `1920×1080`, com texto real em PT-BR (zero barras cinza `.blank-bar`)**, sistema tipográfico unificado (`Bahnschrift` display caixa alta tabular + `Segoe UI` corpo) e backups v1 preservados em `docs/arte/cliente-completo/arte-provisoria/descartes/*-v1.png`. `art-01` a `art-04` aplicam correções visuais e texto real PT-BR via Chrome Headless sobre os backups v1 (`build_client_arts_01_04.py`); `art-05` a `art-08` foram recompostas em HTML5/CSS3 + SVG vetorial das 6 gemas + recortes RGBA limpos dos heróis e do símbolo v3 `02` (`build_client_arts_05_08.py`), sem uso de `gflow-cli` (WAF HTTP 403, zero créditos gastos).

| Tela | Wireframe (`1920×1080`) | Arte provisória (`1920×1080`) | Situação da arte (revisão v3.1 provisória) |
|---|---|---|---|
| `WF-01` Tela Inicial | [`wf-01-tela-inicial.png`](../arte/cliente-completo/wireframes/wf-01-tela-inicial.png) | [`art-01-tela-inicial-ponte.png`](../arte/cliente-completo/arte-provisoria/art-01-tela-inicial-ponte.png) | **OK (Provisória · v3.1)** — Mantis bípede oficial (recorte do turnaround 3/4 com sombra de contato), triângulo do Reptiliano ▲ p/ cima (peito e cinto), rótulos reais (`PONTE`, `ERAS`, `LOJA`, `RANKING`, `CONFIG.`, `ARQUIVO*`, `JOGAR`) |
| `WF-02` Seleção de Era & Raça | [`wf-02-selecao-era-e-raca.png`](../arte/cliente-completo/wireframes/wf-02-selecao-era-e-raca.png) | [`art-02-mapa-de-eras.png`](../arte/cliente-completo/arte-provisoria/art-02-mapa-de-eras.png) + [`art-03-selecao-de-heroi.png`](../arte/cliente-completo/arte-provisoria/art-03-selecao-de-heroi.png) | **OK (Provisória · v3.1)** — `art-02`: 10 eras rotuladas (`09`/`10` `EM BREVE`), 6 gemas SVG oficiais `12h→10h` (rubi vermelho removido), neon ciano domado, botão `VOLTAR`; `art-03`: texto real PT-BR, stats Grey `0–10` proporcionais (`3/4/6/8/10/5`), `GRÁTIS NA ROTAÇÃO · 1.200 FRAG.`, `Q/W/E/R`, `CONFIRMAR HERÓI` |
| `WF-03` Loja de Cosméticos | [`wf-03-loja-cosmeticos.png`](../arte/cliente-completo/wireframes/wf-03-loja-cosmeticos.png) | [`art-05-loja-cosmeticos-isca.png`](../arte/cliente-completo/arte-provisoria/art-05-loja-cosmeticos-isca.png) | **OK (Provisória · v3.1)** — texto real PT-BR, zero `.blank-bar`, *Grey — Jaleco Recruta* (`skin_2`), *Nórdico — Oficial de Gala* (`600 CRISTAIS`), 6 skins nomeadas com preços em Frag./Cristais e 6 gemas SVG oficiais |
| `WF-04` Ranking entre Amigos | [`wf-04-ranking-amigos.png`](../arte/cliente-completo/wireframes/wf-04-ranking-amigos.png) | [`art-06-ranking-amigos.png`](../arte/cliente-completo/arte-provisoria/art-06-ranking-amigos.png) | **OK (Provisória · v3.1)** — texto real PT-BR, **6/6 linhas (todos os 6 heróis, incluindo Arcturiano)** com retratos RGBA limpos, `REINICIA DOM 23:59`, código `CC-7K2M`, `COPIAR CONVITE` e `JOGAR SOLO` |
| `WF-05` Configurações | [`wf-05-configuracoes.png`](../arte/cliente-completo/wireframes/wf-05-configuracoes.png) | [`art-07-configuracoes.png`](../arte/cliente-completo/arte-provisoria/art-07-configuracoes.png) | **OK (Provisória · v3.1)** — texto real PT-BR, 5 abas (`VÍDEO`, `ÁUDIO`, `CONTROLES`, `ACESSIBILIDADE`, `PRIVACIDADE`), toggles/sliders rotulados incl. `Opt-out` e 6 gemas oficiais rotuladas |
| `WF-06` HUD da Partida | [`wf-06-hud-partida.png`](../arte/cliente-completo/wireframes/wf-06-hud-partida.png) | [`art-04-hud-e-draft.png`](../arte/cliente-completo/arte-provisoria/art-04-hud-e-draft.png) | **OK (Provisória · v3.1)** — combinada com draft: `ERA 1 · GRANDE FOGUEIRA`, `BASE 1.000/1.000`, `TORRE 2/3 · 03:42`, torres ativas padronizadas em `#FF7043`, `HP 140/180` e hotkeys `Q/W/E/R` + `B` |
| `WF-07` Draft 1-de-3 Poderes | [`wf-07-draft-poderes.png`](../arte/cliente-completo/wireframes/wf-07-draft-poderes.png) | [`art-04-hud-e-draft.png`](../arte/cliente-completo/arte-provisoria/art-04-hud-e-draft.png) | **OK (Provisória · v3.1)** — `ESCOLHA 1 DE 3 PODERES` + 3 cartas com título e efeito real (*Pulso Ecoante*, *Escama Refletora*, *Cúpula Vital*) |
| `WF-08` Resultado da Ofensiva | [`wf-08-resultado-ofensiva.png`](../arte/cliente-completo/wireframes/wf-08-resultado-ofensiva.png) | [`art-08-resultado-ofensiva.png`](../arte/cliente-completo/arte-provisoria/art-08-resultado-ofensiva.png) | **OK (Provisória · v3.1)** — selo **`VITÓRIA — ERA 1 CONTIDA`** + card comparativo **`DERROTA — ÂNCORA ROMPIDA`**, barra `82% AVANÇO · 3/3 TORRES`, baú `+320 FRAGMENTOS · SKIN GRÁTIS DESBLOQUEADA`, 4 métricas, `VOLTAR À PONTE` e `PRÓXIMA ERA` |

---

### 4.2 `WF-01` — Tela Inicial (Ponte de Comando)

- **Wireframe:** [`wf-01-tela-inicial.png`](../arte/cliente-completo/wireframes/wf-01-tela-inicial.png) · **Arte provisória:** [`art-01-tela-inicial-ponte.png`](../arte/cliente-completo/arte-provisoria/art-01-tela-inicial-ponte.png)
- **Objetivo:** colocar o jogador no combate em **1 clique** sem lore obrigatória, comunicando claramente a premissa visual (Terra bipartida limpa vs. poluída) e as 6 raças.
- **Componentes:**
  - Barra superior com 6 abas (`INÍCIO`, `ERAS & RAÇAS`, `LOJA`, `RANKING`, `CONFIG.`, `ARQUIVO*`) e saldos (`FRAGMENTOS`, `CRÉD. COSM.`).
  - Moldura central da ponte com as **6 gemas oficiais** em `12h → 10h` (`#38B6FF`, `#FFB02E`, `#7FE7DC`, `#D9A441`, `#A6E22E`, `#8B7CFF`).
  - Wordmark oficial `LOGO V3 · CHRONO COALITION` (*Save Earth From Humans*) sobre a **Terra bipartida**.
  - 6 atalhos rápidos de raça na base interna da janela (`Grey`, `Reptil.`, `Arct.`, `Anun.`, `Mantis`, `Nórd.`).
  - Trio de CTAs inferiores: **`BASE DA COALIZÃO`** (secundário), **`JOGAR (OFENSIVA SOLO)`** (primário `#A6E22E`) e **`LOJA (SKIN GRÁTIS!)`** (destaque `#FFC94D`).
  - Nota de rodapé discreta: sem modo Versus no MVP; co-op sinalizado para pós-validação.
- **Atalhos:** `Enter` / `Espaço` aciona `JOGAR (OFENSIVA SOLO)` usando última Era/raça válidas; `Esc` abre confirmação de saída ou `CONFIG.`.
- **Estado persistido vs. resetado:** lê perfil local (`Fragmentos`, raça/skin equipada, última Era jogada, estado da Skin Grátis de Isca, opt-out de telemetria). Nada é resetado ao abrir a tela.
- **Gancho de telemetria:** `session_started` ao inicializar a sessão; `cosmetic_shop_opened` ao clicar em `LOJA (SKIN GRÁTIS!)`.
- **Critérios de aceite:**
  - Zero botão ou texto de modo Versus/PvP.
  - Zero cutscene ou modal de história antes do primeiro clique em `JOGAR`.
  - Aba `ARQUIVO*` presente e funcional, visualmente subordinada às abas primárias.
  - 6 gemas em ordem horária exata `12h → 10h` e legíveis em escala de cinza.
- **Atualização v3.1 provisória (`art-01`, backup v1 em `descartes/`):**
  - **Mantis unificado:** o Mantis insetoide agachado da versão v1 foi removido do piso e substituído pelo recorte do **Mantis bípede oficial** (`mantis/aprovados/01-turnaround-regua.png`, vista 3/4 sem filhote e sem linhas da régua, com sombra de contato e escala coerente, sem encobrir o botão `JOGAR`).
  - **Triângulo do Reptiliano corrigido:** gema do peito e fivela do cinto substituídas por triângulos âmbar `#FFB02E` **apontando para cima**.
  - **Navegação com texto real:** pílulas superiores (`PONTE`, `ERAS`, `LOJA`, `RANKING`, `CONFIG.`, `ARQUIVO*`), botão `JOGAR` em `Bahnschrift` caixa alta e rótulos dos ícones do dock (`CONFIG.`, `LOJA`, `ERAS`).
- **Ressalvas honestas remanescentes da ilustração base (`art-01`):**
  - Cristal hexagonal do **Grey** (`#38B6FF`) ainda está parcialmente encoberto pelo tablet/mão esquerda na ilustração base.
  - **Arcturiano** exibe **4 cristais** flutuantes nos ombros em vez dos **3 oficiais**, e o contorno esquerdo da letra `C` de `CHRONO` toca o 4º cristal.
  - Escala do **Anunaki** está próxima à do **Nórdico**, comprimindo a diferença real de porte (`2,55 m` vs. `1,95 m`).
  - **Nórdico** usa visor/óculos de duas lentes em vez do monóculo no olho direito (e está sem o *Rifle de Luz*).
  - Na versão Unity, apenas a ilustração limpa fica na camada de fundo; logo, botões, rótulos e saldos entram em UI nativa localizável.

---

### 4.3 `WF-02` — Seleção de Era & Raça (Desbloqueio Tipo LoL)

- **Wireframe:** [`wf-02-selecao-era-e-raca.png`](../arte/cliente-completo/wireframes/wf-02-selecao-era-e-raca.png) · **Artes provisórias:** [`art-02-mapa-de-eras.png`](../arte/cliente-completo/arte-provisoria/art-02-mapa-de-eras.png) e [`art-03-selecao-de-heroi.png`](../arte/cliente-completo/arte-provisoria/art-03-selecao-de-heroi.png)
- **Objetivo:** permitir escolher a Era (6 eras de lançamento com corredor `180 m × 36 m` + 1 evento anti-repetição único) e a raça (2 grátis/rotação + 4 desbloqueáveis com `Fragmentos`).
- **Componentes:**
  - **Painel esquerdo — `1. ESCOLHA A ERA (6 DE LANÇAMENTO)`:**
    1. `Era 1 · Primitiva` — Evento anti-repetição: *Estouro de Mamutes* (`ABERTA`)
    2. `Era 2 · Egito Antigo` — Evento anti-repetição: *Tempestade & Raio* (`ABERTA` no WF — *confirmar no balanceamento se exige concluir Era 1*)
    3. `Era 3 · Clássica` — Evento anti-repetição: *Testudo + Balista* (`REQ: Era 2`)
    4. `Era 4 · Medieval` — Evento anti-repetição: *Cheia + Catapulta* (`REQ: Era 3`)
    5. `Era 5 · Navegações` — Evento anti-repetição: *Barris + Bordada* (`REQ: Era 4`)
    6. `Era 6 · Industrial` — Evento anti-repetição: *Trem + Fuligem* (`REQ: Era 5`)
    *(As Eras 7–10 mostradas no anel conceitual de `art-02` ficam fora do lançamento inicial e aparecem bloqueadas com cadeado violeta `#8B7CFF` quando reintroduzidas em conteúdo futuro.)*
  - **Painel direito — `2. ESCOLHA A RAÇA (2 GRÁTIS/ROTAÇÃO · 4 DESBLOQUEÁVEIS)`:** grade `3×2` com gema (forma+cor), nome, função e botão de ação:
    - **Grey** (`Controlador`): `GRÁTIS (INICIAL)`
    - **Reptiliano** (`Tanque`): `ROTAÇÃO SEMANAL`
    - **Arcturiano** (`Suporte`): `1.200 Fragmentos`
    - **Anunaki** (`Engenheiro`): `1.200 Fragmentos`
    - **Mantis** (`Enxame`): `1.600 Fragmentos`
    - **Nórdico** (`Atirador`): `1.600 Fragmentos`
  - **Faixa inferior de confirmação:** resumo (`Selecionado: <Raça> (<Função>) · <Era> · Skin equipada: <Skin>`), aviso explícito *"Nenhuma raça é pay-to-win: todas liberáveis com Fragmentos ganhos em partida. Sem fila PvP/versus no MVP."* e CTA **`INICIAR OFENSIVA`** (`#A6E22E`).
- **Atalhos:** setas/`WASD` navegam nos cards; `Enter` confirma desbloqueio (com confirmação simples se gastar `Fragmentos`) ou inicia ofensiva; `Esc` retorna a `WF-01` ou Base.
- **Estado persistido vs. resetado:**
  - **Persistido:** eras desbloqueadas, raças desbloqueadas permanentemente, saldo de `Fragmentos`, rotação semanal vigente, última combinação Era+Raça+Skin.
  - **Resetado ao iniciar:** poderes locais de draft da run anterior permanecem zerados.
- **Gancho de telemetria:** `hero_unlocked` (com `hero_id`, `cost_fragments`, `balance_after`) e `run_started` ao confirmar `INICIAR OFENSIVA`.
- **Critérios de aceite:**
  - Não permite comprar raça com saldo insuficiente (feedback visual claro na Unity).
  - Nunca exibe preço em dinheiro real ou moeda paga para desbloquear raças.
  - Mantém as 6 gemas em ordem oficial esquerda → direita (`Grey`, `Reptiliano`, `Arcturiano`, `Anunaki`, `Mantis`, `Nórdico`) e diferencia visualmente `GRÁTIS`, `ROTAÇÃO SEMANAL` e `DESBLOQUEÁVEL`.
  - Botão de confirmação de `art-03` recebe rótulo nativo (`CONFIRMAR`/`SELECIONAR`/`INICIAR OFENSIVA`) fora da arte.
- **Atualização v3.1 provisória (`art-02` e `art-03`, backups v1 em `descartes/`):**
  - **`art-02-mapa-de-eras.png`:** os **6 engastes pequenos internos errados** (incluindo o rubi vermelho em ~`11h`, banido pela direção de arte) foram cobertos e substituídos pelas **6 gemas SVG oficiais em `12h → 10h`** (`#38B6FF` hexágono, `#FFB02E` triângulo ▲, `#7FE7DC` gota, `#D9A441` quadrado, `#A6E22E` oval vertical, `#8B7CFF` losango vertical). As 10 eras exibem rótulos/números reais (`01 PRIMITIVA` .. `10 CASCATA`, marcando `09 FUTURA` e `10 CASCATA` como `EM BREVE`), véu azul-noite suaviza o neon ciano excessivo e o canto superior esquerdo traz botão `VOLTAR` real. Na Unity 3D, manter o prefab `GemBadgeUI` com as mesmas 6 formas.
  - **`art-03-selecao-de-heroi.png`:** texto real PT-BR aplicado sobre o esqueleto (`SELEÇÃO DE RAÇA`, `GREY · CONTROLADOR`, `GRÁTIS NA ROTAÇÃO · 1.200 FRAG.`, `LUVA DE PULSO`, `HALO DE 3 ESFERAS`), barras proporcionais **`0–10` oficiais do Grey** (`VIDA 3/10`, `DANO 4/10`, `VELOCIDADE 6/10`, `ALCANCE 8/10`, `CONTROLE 10/10`, `CONSTRUÇÃO 5/10`), selos **`Q/W/E/R`**, nomes das 6 raças sobre o seletor inferior e botão verde **`CONFIRMAR HERÓI`**. Na Unity, todos esses rótulos permanecem como TextMeshPro nativo.

---

### 4.4 `WF-03` — Loja de Cosméticos (Skin Grátis de Isca)

- **Wireframe:** [`wf-03-loja-cosmeticos.png`](../arte/cliente-completo/wireframes/wf-03-loja-cosmeticos.png) · **Arte provisória:** [`art-05-loja-cosmeticos-isca.png`](../arte/cliente-completo/arte-provisoria/art-05-loja-cosmeticos-isca.png) *(v3.1: HTML5/CSS3 + texto real PT-BR, zero `.blank-bar`, recortes RGBA limpos: `grey/skin_2` Jaleco Recruta + `nordico/skin_1` Oficial de Gala + 6 skins nomeadas com preços em Frag./Cristais e 6 gemas SVG, `1920×1080`)*
- **Objetivo:** apresentar a monetização **100% cosmética** sem agressividade, usando a **Skin Grátis de Isca** da 1ª vitória para ensinar o fluxo da aba `LOJA` e provar que *zero vantagem de gameplay* está à venda.
- **Componentes:**
  - **Card destaque esquerdo — `SKIN GRÁTIS DE ISCA · 1ª VITÓRIA`:**
    - Exemplo inicial: **`GREY — JALECO RECRUTA`** (*recolor simples · zero vantagem em jogo*).
    - Missão explícita: **`Derrube 3 fogueiras na Era 1`**.
    - CTA **`RESGATAR GRÁTIS (0)`** (`#A6E22E` quando liberada; estado bloqueado com progresso `X/3` antes da 1ª vitória; `EQUIPADA` após resgate).
    - Regra visível: *hitbox, dano e vida idênticos; cada herói terá 1 skin simples grátis*.
  - **Vitrine direita — `VITRINE COSMÉTICA · Filtro: Todas as raças | Só visual (zero poder)`:** grade `3×2` exibindo exemplos de catálogo futuro (todos marcados com **`Gema travada`**):
    - `Grey · Cronomante` (`ÉPICA` · `120 Créd.`)
    - `Reptil. · Ciborgue` (`RARA` · `80 Créd.`)
    - `Arct. · Cristal Vivo` (`ÉPICA` · `120 Créd.`)
    - `Anun. · Construtor` (`RARA` · `80 Créd.`)
    - `Mantis · Neon` (`ÉPICA` · `120 Créd.`)
    - `Nórd. · Gala` (`LENDÁRIA` · `180 Créd.`)
  - **Nota de escopo do protótipo:** compra com dinheiro real (`CRÉD. COSM.`) está **desligada** no protótipo greybox de 2 semanas; apenas a arquitetura visual e o resgate da skin grátis/local entram quando a loja for implementada pós-greybox.
- **Atalhos:** filtro rápido por raça (clique ou `Q`/`E` nas abas de filtro); `Esc` volta para a tela anterior.
- **Estado persistido vs. resetado:**
  - **Persistido:** progresso da missão da skin grátis, status (`bloqueada` / `resgatável` / `resgatada`), skins possuídas e skin equipada por raça.
  - **Resetado:** nenhum estado de loja reseta ao fim de uma ofensiva.
- **Gancho de telemetria:** `free_bait_skin_unlocked` (quando cumprir missão da 1ª vitória / resgate), `cosmetic_shop_opened` (com origem: `WF-01`, `WF-08` ou `Base`).
- **Critérios de aceite:**
  - Todas as cartas da vitrine exibem raridade com texto + cor (nunca só cor) e selo `Gema travada`.
  - Prévia 3D ou retrato de skin mantém inalterados cor e formato da gema da raça.
  - Aviso explícito de zero alteração de hitbox/dano/vida em todas as skins.
  - Nenhum botão de pagamento real funcional no protótipo greybox.

---

### 4.5 `WF-04` — Ranking Simples entre Amigos (Semanal)

- **Wireframe:** [`wf-04-ranking-amigos.png`](../arte/cliente-completo/wireframes/wf-04-ranking-amigos.png) · **Arte provisória:** [`art-06-ranking-amigos.png`](../arte/cliente-completo/arte-provisoria/art-06-ranking-amigos.png) *(v3.1: HTML5/CSS3 + texto real PT-BR, zero `.blank-bar`, **exatamente 6 linhas cobrindo todos os 6 heróis, incluindo Arcturiano**, retratos RGBA limpos, `REINICIA DOM 23:59`, código `CC-7K2M`, `COPIAR CONVITE` e `JOGAR SOLO`, `1920×1080`)*
- **Objetivo:** gerar competição amigável e replay com **custo de infraestrutura mínimo** (sem servidor global nem anti-cheat pesado).
- **Componentes:**
  - **Tabela esquerda — `AMIGOS · SEMANA ATUAL (RESET DOMINGO 23:59)`:** colunas `#`, `AMIGO` (apenas apelido público/local), `RAÇA / GEMA` (ícone forma+cor + nome), `MELHOR ERA`, `TEMPO` (tabular `MM:SS`) e `TORRES` (`X/3`).
  - **Painel direito — Info & Ações:** resumo transparente do modelo barato (*só lista local / Steam Friends, 1 registro por run enviado ao fim, 1 tabela JSON leve por semana, zero matchmaking PvP no MVP, zero anti-cheat caro*), botões **`COPIAR CÓDIGO DE AMIGO`** (`#38B6FF`) e **`DESAFIAR RECORDE`** (`#A6E22E`, leva a `WF-02` já apontando para a melhor era do amigo selecionado).
  - Nota de privacidade: *"apenas apelido público e recordes de partida"* (sem e-mail, IP ou identificador pessoal sensível).
- **Atalhos:** `C` copia código de amigo; `Enter` em linha selecionada aciona `DESAFIAR RECORDE`; `Esc` volta.
- **Estado persistido vs. resetado:**
  - **Persistido (semanal):** melhor entrada pessoal da semana e cache local dos amigos; zera o recorte semanal todo **domingo às 23:59** (histórico arquivado opcionalmente apenas como melhor marca pessoal).
  - **Offline-first:** se não houver rede/Steam Friends, exibe tabela local com o próprio jogador e recordes locais sem travar a interface.
- **Gancho de telemetria:** `friend_rank_viewed` (com origem: `menu`, `base` ou `WF-08`).
- **Critérios de aceite:**
  - Exibe claramente contagem/regra de reset (`DOMINGO 23:59`).
  - Coluna `RAÇA / GEMA` renderiza forma + cor oficial (sem depender apenas de cor).
  - Funciona normalmente offline com fallback local.
  - Envia no máximo **1 JSON leve ao fim da run** (nunca streaming de placar em tempo real).

---

### 4.6 `WF-05` — Configurações & Acessibilidade (Forma + Cor)

- **Wireframe:** [`wf-05-configuracoes.png`](../arte/cliente-completo/wireframes/wf-05-configuracoes.png) · **Arte provisória:** [`art-07-configuracoes.png`](../arte/cliente-completo/arte-provisoria/art-07-configuracoes.png) *(v3.1: HTML5/CSS3 + texto real PT-BR, zero `.blank-bar`, 5 abas `VÍDEO · ÁUDIO · CONTROLES · ACESSIBILIDADE · PRIVACIDADE`, toggles/sliders rotulados incl. `Telemetria Local Anônima — Opt-out` e 6 gemas SVG oficiais rotuladas em `12h→10h`, `1920×1080`)*
- **Objetivo:** concentrar vídeo, áudio, controles simples (`WASD` + auto-ataque), acessibilidade para daltonismo e **opt-out visível de telemetria** compatível com LGPD.
- **Componentes:**
  - **Menu lateral (5 abas):** `VÍDEO`, `ÁUDIO`, `CONTROLES`, `ACESSIBILIDADE`, `PRIVACIDADE / DADOS`.
  - **Controles obrigatórios em `ACESSIBILIDADE` / `PRIVACIDADE / DADOS`:**
    - `Modo Daltonismo (Reforço de forma nas 6 gemas)` (toggle `LIGADO`/`DESLIGADO`).
    - `Tremor de tela / Flash luminoso reduzido` (toggle `LIGADO`/`DESLIGADO`).
    - `Tamanho do texto da HUD` (slider contínuo, ex.: `80%` a `140%`, com rótulo sincronizado ao valor).
    - `Volume Geral / Música / Efeitos` (separar em 3 sliders na aba `ÁUDIO` e manter acesso rápido se útil).
    - **`Enviar telemetria anônima de equilíbrio (opt-out)`** (toggle `LIGADO`/`DESLIGADO`, espelhado em `PRIVACIDADE / DADOS`, acompanhado de explicação curta: zero dados pessoais, apenas métricas de equilíbrio).
  - **Prévia obrigatória no rodapé:** *`PRÉVIA DE LEITURA EM FORMA + COR (MESMO EM P&B CADA RAÇA É ÚNICA)`* exibindo as 6 gemas em ordem oficial esquerda → direita (`Grey`, `Reptil.`, `Arct.`, `Anun.`, `Mantis`, `Nórd.`) + opção de alternar simulação em tons de cinza na verificação de QA.
- **Atalhos:** `Esc` salva/fecha (quando aberta por cima de `WF-06`, retorna à pausa da partida).
- **Estado persistido vs. resetado:** todas as preferências são **persistidas localmente** (`PlayerPrefs` / JSON de configuração) e nunca são apagadas por fim de run ou reset semanal.
- **Gancho de telemetria:** mudança no opt-out **interrompe imediatamente** gravação/envio local de novos eventos (não emite evento de rastreio após desligar!).
- **Critérios de aceite:**
  - **Correção obrigatória sobre o rascunho `WF-05`:** no wireframe, o rótulo `Tamanho do texto da HUD (110%)` diverge do valor à direita (`65%`). Na Unity, **uma única variável de estado** deve alimentar o texto e a barra do slider.
  - **Correção de componente UI:** no wireframe, opções binárias (`LIGADO`) estão desenhadas como barras horizontais; na Unity usar **`Toggle` binário inequívoco** com rótulo textual (`LIGADO` / `DESLIGADO`), reservando sliders apenas para grandezas contínuas (volume, escala de texto).
  - Opt-out de telemetria alcançável em até **2 cliques** a partir do menu inicial ou pausa `[ESC]`.

---

### 4.7 `WF-06` — HUD da Partida (Mínimo, Legível e Anti-Poluição)

- **Wireframe:** [`wf-06-hud-partida.png`](../arte/cliente-completo/wireframes/wf-06-hud-partida.png) · **Arte provisória:** [`art-04-hud-e-draft.png`](../arte/cliente-completo/arte-provisoria/art-04-hud-e-draft.png) *(combinada com draft)*
- **Objetivo:** manter **o corredor como informação principal** (*zero minimapa poluindo a tela*), exibindo somente o necessário para decidir entre avançar, construir ou recuar pela Âncora Temporal.
- **Enquadramento de câmera previsto:** **`Câmera 3D elevada 52° · FOV 40°`**.
- **Componentes:**
  - **Topo esquerdo:** barra de vida da base — `BASE HP <atual> / 1000` (azul `#38B6FF`).
  - **Topo central:** barra de **cabo de guerra da fronteira** (`#38B6FF` coalizão vs. `#FF7043` horda humana, com marcador vertical central luminoso) + contador de torres **`T: X/3`** (padronizar na Unity se representa *torres restantes* ou *derrubadas*, com ícones coerentes).
  - **Banner discreto de evento anti-repetição (logo abaixo do cabo de guerra):** ex.: `[!] EVENTO: ESTOURO DE MAMUTES — 14 s` (contorno `#FF7043`, fundo translúcido escuro, compacto, **nunca cobre o centro do corredor**).
  - **Topo direito:** `FRAG: <saldo_run>` · `MM:SS` (fonte tabular) + legenda compacta `[ESC] PAUSA · [B] ÂNCORA`.
  - **Rodapé central:** barra de **HP do herói** (`#A6E22E`, ex.: `HP 140/180`) acima de **dock compacto de 5 slots**:
    1. `AUTO` — *Pulso Psíquico* (auto-ataque estilo Archero no alvo mais próximo ao alcance)
    2. `Q · ONDA` — *Onda de Repulsão* (mostra cooldown radial/numérico)
    3. `E · ESTASE` — *Torre de Estase* (posicionável gastando `Fragmentos`, destrutível pela horda)
    4. `R · NAVE` — slot reservado para habilidade definitiva / nave (pós-protótipo; exibido bloqueado/inativo no greybox de 2 semanas)
    5. `B · RECUAR` — retorno voluntário imediato pela **Âncora Temporal** (exibe breve confirmação/canalização para evitar toque acidental)
- **Atalhos:** `WASD` / setas (mover), `Q` (*Onda de Repulsão*), `E` (posicionar *Torre de Estase*), `R` (reservado), `B` (recuar pela Âncora), `ESC` (pausa → `WF-05` / retomar / recuar / sair).
- **Estado persistido vs. resetado:**
  - `Fragmentos` coletados na ofensiva são promovidos ao saldo persistido ao retornar pela Âncora (vitória, recuo ou derrota conforme regra do `RunEconomy`).
  - HP da run, tempo, torres derrubadas da tentativa, *Torres de Estase* construídas e poderes do draft são locais da partida.
- **Gancho de telemetria:** `run_started`, `wave_spawned`, `player_damaged`, `anchor_damaged`, `era_event_triggered`, `era_event_resolved`, `tower_destroyed`, `retreat_triggered`.
- **Critérios de aceite:**
  - Sem minimapa e sem janelas de texto/lore sobrepostas ao gameplay.
  - `[B]` Âncora e `[ESC]` pausa acessíveis durante toda a partida.
  - Valores numéricos (`HP`, `FRAG`, cronômetro, cooldowns) usam fonte **tabular** (sem "pular" largura a cada segundo).
- **Atualização v3.1 provisória (`art-04`, backup v1 em `descartes/`):** HUD superior rotulado (`ERA 1 · GRANDE FOGUEIRA`, `BASE 1.000/1.000`, `TORRE 2/3 · 03:42`, `[ESC] PAUSA · [B] ÂNCORA`), ícones das 2 torres ativas padronizados em `#FF7043`, barra `HP 140/180` e hotkeys `Q/W/E/R` + `B` sobre o dock inferior.
- **Ressalva remanescente:** na Unity, os widgets de texto, barras e ícones entram em TextMeshPro/Image nativos sobre a cena 3D.

---

### 4.8 `WF-07` — Draft 1-de-3 Poderes (Torre Derrubada)

- **Wireframe:** [`wf-07-draft-poderes.png`](../arte/cliente-completo/wireframes/wf-07-draft-poderes.png) · **Arte provisória:** [`art-04-hud-e-draft.png`](../arte/cliente-completo/arte-provisoria/art-04-hud-e-draft.png) *(combinada com HUD)*
- **Objetivo:** oferecer a decisão roguelike central ao derrubar cada **Grande Fogueira** (`DraftSystem`), com **3 poderes distintos** sorteados de um pool de `6–9` opções locais da run.
- **Componentes:**
  - Anel temporal congelado/girando ao fundo sobre a partida pausada.
  - Cabeçalho em dourado `#FFC94D`: **`TORRE DERRUBADA · ESCOLHA 1 DE 3`**.
  - **3 cartas verticais distintas**, cada uma com:
    - **Gema da raça inspiradora** (forma+cor oficial no topo),
    - Moldura de ícone VFX (sem texto embutido na arte),
    - Nome do poder, raridade (**texto + cor**: `COMUM`, `RARA`, `ÉPICA`), descrição objetiva (localizável na Unity),
    - Botão **`ESCOLHER`** na cor de destaque da carta (texto escuro de alto contraste).
  - *Exemplos visuais presentes no WF-07 (apenas ilustrativos de UI — efeitos reais vêm do `ScriptableObject` do `DraftSystem`):* `Vórtice de Pulso` (Grey `#38B6FF`, hexágono), `Casca Espinhosa` (Reptiliano `#FFB02E`, triângulo p/ cima) e `Orvalho de Cura` (Arcturiano `#7FE7DC`, gota).
  - **Regra de tempo:** **pausa livre no solo** (`Time.timeScale = 0`). **Timer de `10 s` reservado apenas para co-op futuro** (oculto ou desativado no solo, sem apressar playtest individual).
- **Atalhos:** clique em `ESCOLHER` ou teclas numéricas **`[1]`**, **`[2]`**, **`[3]`**.
- **Estado persistido vs. resetado:**
  - **Local da run (resetável):** o poder escolhido modifica imediatamente os atributos do herói no combate atual e é **totalmente zerado** ao retornar pela Âncora Temporal (`WF-08`).
- **Gancho de telemetria:** `draft_offered` (ao exibir as 3 opções, registrando `offer_ids` e `tower_index`) e `draft_picked` (ao selecionar, registrando `picked_id`, `decision_ms`).
- **Critérios de aceite:**
  - Sempre exibe **3 opções distintas** sem repetição na mesma oferta (enquanto o pool contiver ≥ 3 itens).
  - No modo solo, **não há contagem regressiva punitiva** (pausa livre).
  - Fechar ou apertar `ESC` não pula/descarta o draft silenciosamente.
- **Atualização v3.1 provisória (`art-04`, backup v1 em `descartes/`):** cabeçalho **`ESCOLHA 1 DE 3 PODERES`** e 3 cartas preenchidas com título, raridade, efeito e atalho real (**Grey *Pulso Ecoante*** `[1]`, **Reptiliano *Escama Refletora*** `[2]`, **Arcturiano *Cúpula Vital*** `[3]`). O anel temporal congelado da ilustração base mantém 4 losangos cardeais — na Unity, reutilizar o anel oficial com as **6 gemas** em `12h → 10h`.

---

### 4.9 `WF-08` — Resultado da Ofensiva (Vitória, Derrota ou Recuo pela Âncora)

- **Wireframe:** [`wf-08-resultado-ofensiva.png`](../arte/cliente-completo/wireframes/wf-08-resultado-ofensiva.png) · **Arte provisória:** [`art-08-resultado-ofensiva.png`](../arte/cliente-completo/arte-provisoria/art-08-resultado-ofensiva.png) *(v3.1: HTML5/CSS3 + texto real PT-BR, zero `.blank-bar`, recorte limpo `grey_turn_34_clean`, selo **`VITÓRIA — ERA 1 CONTIDA`** em destaque + card comparativo **`DERROTA — ÂNCORA ROMPIDA`**, barra `82% AVANÇO · 3/3 TORRES`, baú `+320 FRAGMENTOS · SKIN GRÁTIS DESBLOQUEADA`, 4 métricas `06:14 / 142 ABATES / 3 TORRES / 100% ÂNCORA` e CTAs `VOLTAR À PONTE` / `PRÓXIMA ERA`, `1920×1080`)*
- **Objetivo:** deixar transparente **o que persistiu vs. o que foi resetado**, mostrar a variação no ranking entre amigos e oferecer **CTAs de 1 clique** para manter o ritmo de replay (e empurrar a descoberta da Skin Grátis de Isca após a 1ª vitória).
- **Componentes:**
  - **Coluna esquerda — Desfecho + Recompensa:**
    - Gema da raça jogada (forma+cor oficial) + título do resultado: **`VITÓRIA NA ERA <N>!`**, **`RECUO SEGURO PELA ÂNCORA`** ou **`OFENSIVA ENCERRADA`** (derrota por HP da base ou do herói em `0`).
    - Caixa **`RECOMPENSA DESBLOQUEADA!`** separando explicitamente:
      - **Persistido:** `+N Fragmentos (MANTIDOS p/ upgrades e desbloqueio de raças)` + destaque **`Skin Grátis de Isca liberada na Loja!`** (quando elegível na 1ª vitória).
      - **Resetado:** `Poderes locais da run resetados`.
  - **Coluna direita — `RESUMO DA PARTIDA (ENVIADO À TELEMETRIA)`:**
    - `Duração total` (`MM:SS`)
    - `Torres derrubadas` (`X / 3`)
    - `Humanos derrotados`
    - `Evento anti-repetição` (ex.: `Estouro de Mamutes` — *sobreviveu / não sobreviveu*)
    - `Causa do fim` (`Vitória — 3 torres derrubadas` / `Recuo pela Âncora` / `HP do herói = 0` / `HP da base = 0`). **Nota honesta:** o exemplo *"Vitória (T3 + Uga)"* desenhado no WF-08 ilustra um futuro chefe da Era 1; no protótipo greybox de 2 semanas a vitória ocorre ao derrubar as 3 Grandes Fogueiras (sem chefe final).
    - `Ranking de Amigos` (ex.: `Subiu: 4º → 3º` ou `Sem alteração`, com aviso discreto em modo offline).
  - **4 CTAs rápidos (grade `2×2`):**
    - **`EQUIPAR NA BASE`** (borda `#FFC94D` → leva à Base jogável em frente à Bancada/Âncora)
    - **`NOVA OFENSIVA`** (primário `#A6E22E` → inicia nova run direto com o mesmo herói/Era)
    - **`VER LOJA (SKIN GRÁTIS)`** (destaque `#38B6FF` → abre `WF-03`; enfatizar após a 1ª vitória)
    - **`MENU INICIAL`** (neutro → volta para `WF-01`)
- **Atalhos:** `Enter` aciona `NOVA OFENSIVA`; `B` leva a `EQUIPAR NA BASE`; `Esc` volta a `MENU INICIAL`.
- **Estado persistido vs. resetado:** grava `Fragmentos`, desbloqueio de Era/Skin Grátis de Isca e melhor tempo semanal no save local; **reseta imediatamente** poderes do `DraftSystem` e estado transitório da run.
- **Gancho de telemetria:** `run_ended` (resumo completo da partida) + envio único do JSON leve ao Ranking entre Amigos (quando conectado/habilitado) + `free_bait_skin_unlocked` caso a 1ª vitória seja atingida nesta run.
- **Critérios de aceite:**
  - Separa visualmente o que é **mantido** (cor `#FFC94D`/`#A6E22E`) do que foi **resetado** (texto secundário `#A9B4D8`).
  - Oferece retorno direto a `NOVA OFENSIVA` em **1 clique** (suporta medição de replay imediato em até 2 min).
  - `VER LOJA (SKIN GRÁTIS)` só aparece com badge de novidade enquanto a isca estiver pendente de resgate.

---

## 5. Checklist de Implementação de UI na Unity (6.7 LTS URP)

Use este checklist ao construir o Canvas definitivo sobre `ChronoCoalition.Runtime` (sem acoplar regras de negócio de `ChronoCoalition.Core` aos `MonoBehaviour`s de UI):

### 5.1 Grid, Canvas e Escala
- [ ] Configurar `CanvasScaler` em **`Scale With Screen Size`**, resolução de referência **`1920×1080`**, `Match Width Or Height = 0.5` (testar também `16:10` e ultrawide `21:9` com âncoras limpas).
- [ ] Aplicar grid estrutural de **12 colunas** com **margens externas mínimas de `48 px`** (respeitando área segura de TV/monitor).
- [ ] Separar Canvas em duas camadas/prefabs: `Canvas_ClientMenus` (`WF-01` a `WF-05`, `WF-08`) e `Canvas_GameplayHUD` (`WF-06`, `WF-07`), mantendo `ChronoCoalition.Core` livre de `UnityEngine.UI`.
- [ ] Desabilitar `Raycast Target` em imagens decorativas, molduras e textos que não recebem clique.

### 5.2 Tipografia, Localização e Zero Texto na Arte
- [ ] **Nenhum texto funcional embutido em sprites/PNGs de IA** (botões, nomes de era, atributos, descrições de draft, custos e banners de evento usam **TextMeshPro** real).
- [ ] Carregar strings por tabela de localização (PT-BR inicial; chaves estáveis para EN futuro), incluindo formatos numéricos e plurais (`1.200 Fragmentos`, `T: 2/3`).
- [ ] Usar **números tabulares** (*monospace digits* / `mspace`) em cronômetros, `HP`, `Fragmentos`, cooldowns e coluna `TEMPO` do Ranking.
- [ ] Hierarquia tipográfica conforme direção de arte: títulos geométricos pesados em caixa alta; corpo humanista arredondado com contraste WCAG ≥ 4.5:1 sobre `#151B3D` / `#0B1026`.

### 5.3 Paleta, Gemas e Acessibilidade Forma + Cor
- [ ] Criar asset centralizado de tema UI com os 9 tokens oficiais (`#0B1026`, `#151B3D`, `#2A3566`, `#F4F7FF`, `#A9B4D8`, `#A6E22E`, `#FF7043`, `#FFC94D`, `#8B7CFF`) + as 6 cores de raça (`#38B6FF`, `#FFB02E`, `#7FE7DC`, `#D9A441`, `#A6E22E`, `#8B7CFF`).
- [ ] Criar prefab único `GemBadgeUI` contendo as **6 formas vetoriais/SDF oficiais** (hexágono, triângulo p/ cima, gota, quadrado, oval vertical, losango vertical) — reutilizar em `WF-01..08`, na logo e nos engastes do anel temporal (corrigindo `art-02` e `03b`).
- [ ] Validar **teste em escala de cinza (P&B)** nas 8 telas: cada raça, raridade, torre ativa/destruída e estado de botão continua inequívoco sem cor.
- [ ] Garantir que `Toggle`s binários em `WF-05` sejam realmente toggles (não sliders) e que o slider de tamanho de texto da HUD compartilhe uma única fonte numérica entre rótulo e valor (corrigindo divergência `110%` vs `65%` do wireframe).

### 5.4 Integração com Core, Telemetria e Fluxo de Build
- [ ] Ligar `WF-06` e `WF-07` apenas a eventos/snapshots públicos de `HealthModel`, `TugOfWarState`, `WaveDirector`, `DraftSystem`, `RunEconomy` e `LoadoutState`.
- [ ] Confirmar pausa real (`Time.timeScale = 0` ou pausa lógica do simulador) durante `WF-07` no solo, mantendo o timer de `10 s` encapsulado atrás de flag de modo co-op (`false` no MVP).
- [ ] Conectar o toggle de **opt-out de telemetria** (`WF-05`) diretamente ao sink local (`ITelemetrySink`), garantindo zero gravação após desligado.
- [ ] Garantir **0 links para `Versus` / PvP** e **0 cobrança real** ativos no build Windows Standalone (Mono) do protótipo.
