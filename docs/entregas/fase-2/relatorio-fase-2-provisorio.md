# Relatório de Auditoria QA — Fase 2 (`CHRONO COALITION`)

> **Status:** **`PROVISÓRIO — PORTÃO DA FASE 2 ABERTO AGUARDANDO AUDITORIA/APROVAÇÃO DO FELIPE`**  
> **Veredito independente de QA:** **`PROVISÓRIO — loop jogável, game feel A13 (VFX pooled, telegraph cancelável, graça pós-draft, câmera adaptativa no gargalo), balanceamento simulado do Draft (disparo_duplo 0.75 / mira_orbital 1.15), save local progress.json, fila _pendingDrafts, regressão (57/57 EditMode + 23/23 PlayMode), profiling FPS/memória (1280×720, 20:9, 4:3; memória reservada Era 1 caiu de 802,44 para 544,38 MB) e correções A5–A13 validados em disco; desvios pré-Meshy e decisão uGUI vs. UI Toolkit permanecem abertos`**  
> **Data da auditoria:** `23/12/2026` *(pós-Onda A13)* · **Base Git (`HEAD`):** `2b317a904ba8e8bd216af20277747ab6117db2ab` (`2b317a9`)  
> **Governança verificada:** zero `Editor\Unity.exe` aberto (`Temp/UnityLockfile=False`), zero `.fbx`/`.glb`/`.obj` em `Assets/`, zero gasto Meshy, zero commit/push/publicação, **`PII=0`** neste relatório, nos `.jsonl`, em `pipeline-dryrun-report.json` e nos **3 XMLs NUnit sanitizados**.

---

## 1. Resumo Executivo

A Fase 2 entrega um loop jogável ponta a ponta da **Era 1 — Primitiva** (Base da Coalizão → corredor com 3 Torres Geradoras `T1–T3` → ondas humanas → combate com `Pulso Psíquico` automático e `Onda de Repulsão [Q]` → Draft 1-de-3 ao derrubar `T1` e `T2` → **Vitória** após `T3` → retorno à Base → **Derrota** ao zerar a vida do herói), validado em disco por testes automatizados, vídeo H.264, telemetria local anonimizada e smoke builds **Windows e Android atualizados na Onda A11**.

Nenhuma falha bloqueante foi encontrada. Pontos objetivos abertos para decisão do Felipe:
1. **Decisão técnica de UI (`uGUI` vs. `UI Toolkit`):** telas/HUDs atuais usam `BibleUiFactory` em **`uGUI` (`Canvas` `ScreenSpaceOverlay` + `TextMeshProUGUI`)**, divergindo da regra de `UI Toolkit` primário registrada em [AGENTS.md](../../../AGENTS.md).
2. **Melhorias cumulativas consolidadas (A5–A13):**
   - **Onda A13:** `CombatVfxPool` zero-GC (32 anéis / 128 fagulhas, respeita `ReducedFlash`), **telegraph laranja/âmbar de `Clubman (0,38 s)` e `Slinger (0,42 s)` cancelável pela `Onda de Repulsão [Q]`**, *hit-punch*/explosão de morte e micro-shake amortecido, **graça pós-draft `1,8 s`** no `WaveDirector`, **câmera adaptativa no gargalo (`109..166 m`)** mantendo o Grey no centro seguro, **simulador determinístico do Draft ([balanceamento-draft-a13-provisorio.md](./balanceamento-draft-a13-provisorio.md))** (`disparo_duplo = 0.75`, `mira_orbital = 1.15`, `DeadCount 1→0`, `DominantCount 3→2`, `Spread 0,571→0,510`), **save local mínimo `progress.json`** (`LocalProgressData`/`LocalProgressStore` c/ `TransientMode` em capturas), **`EditMode 57/57`**, **`PlayMode 23/23`** e **Windows `126,65 MB` (`132.802.657 B`)**.
   - **Onda A12:** fila segura `_pendingDrafts` em `Era1RunManager.cs` (evita perda de draft se 2 torres caírem simultaneamente), **`EditMode 50/50`** (`+3`: precedência/clamping `TugOfWarState`, destruição fora de ordem e `dt`/lista nulos em `WaveDirector`), **`PlayMode 19/19`** (`+4`: progressão *Damaged*/`T1→T2→T3`, draft simultâneo, integração `Pulso Psíquico`/`Onda de Repulsão`, slots inválidos/derrota c/ draft aberto) e rebuild Windows `126,58 MB`.
   - **Onda A11:** fogueiras das cavernas com anel de 8 pedras quentes + 3 toras (fim do disco verde chapado), paredão leste mais coeso/estratificado em calcário quente (`#E8D4B2`), contenção em pedra nas rampas `RP1–RP3`, trilha sul orgânica na Base, textos `JOGÁVEL · SOLO` sem rótulos `FASE 1`, cache de delegates (`Era1RunManager`) e strings (`CorridorHudController`) elevando **`min_fps` Era 1 de `49,05` para `58,96 FPS`**, filtro `TelemetryAllowlist` reforçado (caminhos de usuário com `/` ou `\`, tokens, MAC) e **Android APK smoke `67,44 MB`**.
   - **Onda A10:** costura perto de `T2` fechada, junções `RP1–RP3` suavizadas, `T1 · GRANDE FOGUEIRA` 100% livre + 2 `Pulso Psíquico` em voo, **`PlayMode 15/15`** (recuo voluntário, `RestartEra1`, `CompositePlayerInput`, `VirtualJoystickUI`, `SettingsStore`), fix da corrida `IsTransitioning`.
   - **Ondas A5–A9:** `CARTAS ATIVAS` sem truncamento, `SettleLiveFpsPill()` (`60 FPS` nos 8 stills mobile), `UGA · CHEFE` nítido, barra das 6 gemas em `Top-Center` na Base, Âncora prateada ereta + `Portão Zero` aberto, pipeline Fase 3 `6/6 + LFS_OK` e `3/3` nuances de telemetria resolvidas.
3. **Ressalvas menores remanescentes:** (a) geometria procedural low-poly pré-Meshy e cartas do Draft tipográficas; (b) em `04-derrota-era1.png` e nos stills mobile de vitória, o tempo exibe `00:08` / `00:02` por encerramento sintético rápido do runner; (c) `gc_gen0_delta = 1` residual na Era 1 (`1280×720`) sem impacto perceptível (`59,91 FPS`, `min 55,66`, `p95 16,82 ms`); (d) na transição de `T1` destruída em `mp4_f3` (`10,99 s`), a placa `T1 · GRANDE FOGUEIRA` ainda aparece sobre os troncos apagados enquanto o Grey passa atrás dela; (e) em `01-combate-era1.png`, vários `Clubman` ficam empilhados próximos ao Grey durante o wind-up laranja simultâneo.

---

## 2. Métricas Reais Verificadas em Disco (Pós-Onda A13)

### 2.1 Testes automatizados e profiling FPS / memória (`1280×720`, `20:9` e `4:3`)

| Item | Evidência verificada em disco | Resultado |
|---|---|---|
| **EditMode** | [editmode_results.xml](./editmode_results.xml) (`42.616 B`, `6,10 s`, **Onda A13**, `<output>` sanitizado) | **`57/57 Passed`** (`failed=0`, `skipped=0`, `inconclusive=0`, `PII=0`) |
| **PlayMode** | [playmode_results.xml](./playmode_results.xml) (`19.888 B`, `11,01 s`, **Onda A13**, `<output>` sanitizado) | **`23/23 Passed`** (`Phase2CombatLoopPlayModeTests` + `InputAndSettingsPlayModeTests` + `LocalProgressPlayModeTests`, `PII=0`) |
| **Load / FPS `1280×720` (Fase 2)** | [metrics.json](./metrics.json) | Base: load `126,69 ms`, **`60,00 FPS`** (`min 56,67`, `p95 16,85 ms`) · Era 1: load `137,06 ms`, **`59,91 FPS`** (`min 55,66`, `p95 16,82 ms`) |
| **Memória `1280×720` (Fase 2)** | [metrics.json](./metrics.json) | Base: `394,41 MB` alloc / `542,38 MB` res / `7,14 MB` Mono (`gen0=0`) · Era 1: `429,09 MB` alloc / **`544,38 MB` res** *(caiu de `802,44 MB`!)* / `7,55 MB` Mono (`gen0=1`) |
| **Mobile `20:9` (`1600×720`)** | [metrics.json](./qa-mobile-20x9/metrics.json) (`1.111 B`) | Base: **`59,93 FPS`** (`min 59,33`, `411,56 MB` alloc, `6,73 MB` Mono, `gen0=0`) · Era 1: **`59,92 FPS`** (`min 57,14`, `421,06 MB` alloc, `7,30 MB` Mono, `gen0=0`) |
| **Mobile `4:3` (`1024×768`)** | [metrics.json](./qa-mobile-4x3/metrics.json) (`1.111 B`) | Base: **`59,91 FPS`** (`min 59,15`, `390,09 MB` alloc, `6,73 MB` Mono, `gen0=0`) · Era 1: **`59,83 FPS`** (`min 56,85`, `399,59 MB` alloc, `7,31 MB` Mono, `gen0=0`) |
| **Fluxo da run (showcase)** | [metrics.json](./metrics.json) | `gate_triggered_naturally=true`, `towers_destroyed_in_victory_run=3`, `enemies_killed_in_victory_run=15`, `drafts_picked_in_victory_run=2`, `victory_reached=true`, `defeat_reached=true`, `return_to_base_ok=true` |

### 2.2 Vídeo, telemetria e builds smoke

| Artefato | Tamanho / metadados verificados (`ffprobe` / disco) | Integridade |
|---|---|---|
| **Vídeo MP4** | [video-fase2-loop-jogavel.mp4](./video-fase2-loop-jogavel.mp4) — **`9.514.858 B` (`9,07 MB`)**, `h264`, `yuv420p`, `1280×720`, `30/1 fps`, **`532` frames**, **`17,73 s`** | **OK** — diretório temporário `docs/entregas/fase-2/_frames/` inexistente (`False`) |
| **Telemetria vs. `metrics.json`** | [telemetria-amostra.jsonl](./telemetria-amostra.jsonl) (`18.107 B`, sessão `session-c6ef0992-a84b-4e62-81d4-ffa41c50294a.jsonl`) | **Paridade exata `36 == 36` linhas**, `dropped=0`, **`PII=0`** |
| **Windows Smoke Build** | [ChronoCoalition.exe](../../../Builds/Windows/ChronoCoalition.exe) — pasta pós-Onda A13 = **`132.802.657 B` (`126,65 MB`, `221` arquivos)** | **OK** — `WIN_EXIT=0`, `WIN_SHADER_WARNINGS=0` |
| **Android Smoke APK** | [ChronoCoalition-smoke.apk](../../../Builds/Android/ChronoCoalition-smoke.apk) — **`70.716.143 B` (`67,44 MB`)**, `23/12 07:01:14 BRT` | **OK (Onda A11)** — `ANDROID_EXIT=0`; target restaurado `Win64` *(não regerado nas Ondas A12/A13)* |
| **Assets 3D externos** | Busca recursiva `*.fbx`/`*.glb`/`*.obj` em `Assets/` | **`0` arquivos** (zero importação Meshy) |
| **Preparação Fase 3** | [orcamento-prompts-fase-3-provisorio.md](../fase-3-preparacao/orcamento-prompts-fase-3-provisorio.md) · [pipeline-dryrun-report.json](../fase-3-preparacao/pipeline-dryrun-report.json) (`6/6` + `LFS_OK`) · [preparacao-fase-3-meshy-provisoria.md](../../specs/preparacao-fase-3-meshy-provisoria.md) | **OK** — status provisório, zero gasto |

> **Privacidade (NUnit XML sanitizado):** `telemetria-amostra.jsonl`, `metrics.json` e os **3 XMLs NUnit entregáveis** (`docs/entregas/fase-0-1/editmode_results.xml`, `docs/entregas/fase-2/editmode_results.xml` e `docs/entregas/fase-2/playmode_results.xml`) tiveram a tag `<output>` sanitizada (`[REDACTED_LOCAL_PATH]/TestResults.xml`) e validam com XML íntegro e **`PII=0` real**.

---

## 3. Auditoria Visual (`screenshot-review`) — PNGs Pós-Onda A11

Referências oficiais conferidas: [logo-v3-04.png](../../arte/logo-v3/principais/logo-v3-04.png), [gemas-das-seis-racas.md](../../design-pack/gemas-das-seis-racas.md), [02-humanos-unidades.png](../../arte/eras/era-1-primitiva/aprovados/02-humanos-unidades.png), [03-torre-grande-fogueira.png](../../arte/eras/era-1-primitiva/aprovados/03-torre-grande-fogueira.png), [art-04-hud-e-draft.png](../../arte/cliente-completo/arte-provisoria/art-04-hud-e-draft.png) e [art-08-resultado-ofensiva.png](../../arte/cliente-completo/arte-provisoria/art-08-resultado-ofensiva.png).

### 3.1 Screenshots finais `1280×720` pós-Onda A13 (`docs/entregas/fase-2/`, leitura `high`/`medium`)

| Arquivo | Veredito | Evidências observadas e ressalvas reais |
|---|---|---|
| [01-combate-era1.png](./01-combate-era1.png) (`1.455.755 B`) | **PROVISÓRIO — limpo (Onda A13)** | **`T1 · GRANDE FOGUEIRA` 100% livre**, **anéis de telegraph laranja ativos nos `Clubman`**, **anel ciano `Onda de Repulsão [Q]` + 2 projéteis `Pulso Psíquico` em voo**, fogueira da caverna leste limpa (anel de pedras quentes + lenha cruzada), **`60 FPS`**, `59 / 150`, `ÂNCORA 1000 / 1000`, `INIMIGOS CONTIDOS: 9`, `[Q] 5.5s`, 6 gemas `12h→10h`. *(Clubmen empilhados perto do Grey no wind-up; geometria low-poly pré-Meshy.)* |
| [02-draft-1-de-3.png](./02-draft-1-de-3.png) (`785.462 B`) | **PROVISÓRIO — limpo (Onda A13)** | Modal obsidiana/ouro (`364×488`), 3 cartas distintas (`FRENESI DO ENXAME`, `PULSO VITAL`, `PULSO ECOANTE`), `REC · 60 FPS`, zero preço/reroll/monetização. |
| [03-vitoria-era1.png](./03-vitoria-era1.png) (`767.293 B`) | **PROVISÓRIO — limpo (Onda A13)** | `VITÓRIA DA COALIZÃO`, `00:32`, `3 / 3`, `15` inimigos, `100%` Âncora, `FRENESI DO ENXAME` + `IMPACTO SÍSMICO`, zero moeda/upsell. |
| [04-derrota-era1.png](./04-derrota-era1.png) (`697.746 B`) | **PROVISÓRIO — limpo (Onda A13)** | `OFENSIVA RECHAÇADA`, `00:08`, `0 / 3`, `100%` Âncora, `Nenhuma carta escolhida`, `60 FPS`, zero moeda/upsell. |

### 3.2 QA Mobile de Layout Seguro — `20:9` (`1600×720`) e `4:3` (`1024×768`) *(Pós-Onda A13)*

Capturas geradas via `MobileAspectQaRunner` (`-mobileQaCapture`, Build Windows A13) com `MeasureCleanFps` (`1,5 s`) + `SettleLiveFpsPill()`:

| Aspecto | Arquivos verificados | Resultado de layout (zero corte / zero truncamento) | Nota |
|---|---|---|---|
| **`20:9` (`1600×720`)** | [01-base](./qa-mobile-20x9/01-base-mobile-hud.png) (`775.936 B`) · [02-combate](./qa-mobile-20x9/02-era1-combate-mobile-hud.png) (`1.450.108 B`) · [03-draft](./qa-mobile-20x9/03-era1-draft-mobile.png) (`990.479 B`) · [04-vitoria](./qa-mobile-20x9/04-era1-vitoria-mobile.png) (`923.704 B`) · [metrics.json](./qa-mobile-20x9/metrics.json) (`59,93 / 59,92 FPS`, `gen0=0`) | **OK (4/4)** — pill **`60 FPS` estável**, `CADÊNCIA ASTRAL` + `IMPACTO SÍSMICO` sem truncamento, joystick livre, zero corte/sobreposição | `00:02` na Vitória por destruição instantânea no teste |
| **`4:3` (`1024×768`)** | [01-base](./qa-mobile-4x3/01-base-mobile-hud.png) (`526.347 B`) · [02-combate](./qa-mobile-4x3/02-era1-combate-mobile-hud.png) (`908.716 B`) · [03-draft](./qa-mobile-4x3/03-era1-draft-mobile.png) (`623.481 B`) · [04-vitoria](./qa-mobile-4x3/04-era1-vitoria-mobile.png) (`582.807 B`) · [metrics.json](./qa-mobile-4x3/metrics.json) (`59,91 / 59,83 FPS`, `gen0=0`) | **OK (4/4)** — pill **`60 FPS` estável**, 6 gemas `Top-Center`, `INTERAGIR [E] · ÂNCORA TEMPORAL`, zero corte/sobreposição | Idem acima |

Estados de combate (incluindo telegraph laranja, VFX pooled e câmera adaptativa no gargalo conferida nos 4 frames do MP4 em `2,13 s`, `6,38 s`, `10,99 s` e `15,61 s`), Draft (fila `_pendingDrafts`, graça pós-draft `1,8 s`, balanceamento simulado), Vitória, Derrota (`DefeatHero` + `DefeatAnchor`), recuo voluntário, `RestartEra1`, save local (`progress.json`), input teclado/toque, `SettingsStore` e retorno à Base validados em **`PlayMode` (`23/23`)** e **`EditMode` (`57/57`)**.

---

## 4. Conformidade vs. Desvios (Bíblia v3.4 e Regras do Projeto)

| Eixo | Regra / referência | Estado atual (pós-Onda A11) | Classificação |
|---|---|---|---|
| **Identidade e 6 gemas (`12h→10h`)** | `logo-v3-04.png` + [gemas-das-seis-racas.md](../../design-pack/gemas-das-seis-racas.md) | Formas e cores exatas na bandeja do HUD, nas cartas do Draft e no modal de resultado (`hexágono #38B6FF`, `triângulo #FFB02E`, `gota #7FE7DC`, `quadrado #D9A441`, `oval #A6E22E`, `losango #8B7CFF`). | **CONFORME** |
| **Paleta Era 1 e ausência de texto técnico** | [02-humanos-unidades.png](../../arte/eras/era-1-primitiva/aprovados/02-humanos-unidades.png) · [03-torre-grande-fogueira.png](../../arte/eras/era-1-primitiva/aprovados/03-torre-grande-fogueira.png) | Inimigos quentes/terrosos, chama estilizada sem estouro, fogueiras com anel de pedras quentes, zero shader magenta e zero vazamento de `BiblePalette`/`TODO`/`FASE 1`. | **CONFORME** |
| **Recuo `R2` e offsets `C1..C8`** | `mapa-01` / [MapCatalog.cs](../../../Assets/Scripts/Core/MapCatalog.cs) | **`R2`** em `(8,9; 1,5; 122)`; offsets `C1..C8` afastados de paredes/gargalo e cobertos por `EditMode`. | **CONFORME** *(ratificar offsets na prancha `01a` / `mapa-01`)* |
| **Sistema de UI (`UI Toolkit` vs. `uGUI`)** | [AGENTS.md](../../../AGENTS.md) regra #4 (`UI Toolkit` primário) | Telas/HUDs atuais usam **`BibleUiFactory` em `uGUI`**. | **DESVIO TÉCNICO** *(decisão `D3` pendente)* |
| **Monetização / loja / extras** | Escopo atual (zero economia inventada) | Zero preços, `FRAG.`, reroll pago, upsell ou rotação semanal. | **CONFORME** *(por escopo)* |
| **Qualidade visual 3D (pré-Meshy)** | Arte ilustrada final da Bíblia v3.4 | Personagens, inimigos, `T1–T3`, árvores, rochas, paliçadas e penhasco `+1,5 m` seguem procedurais/low-poly pré-Meshy; cartas do Draft tipográficas. | **DESVIO ESPERADO** *(pré-Fase 3)* |
| **Rótulo `UGA · CHEFE`** | [08-era-01-gargalo-arena.png](../fase-0-1/08-era-01-gargalo-arena.png) | `(3,85; 2,85; -0,40)` (`fontSize 4,6`), visível e nítido em `08` e `comparacao-04`. | **CONFORME** |
| **Telemetria pós-Onda A13** | [telemetria-amostra.jsonl](./telemetria-amostra.jsonl) | **`36 == 36`, `dropped=0`, `PII=0`:** sessão `session-c6ef0992-a84b-4e62-81d4-ffa41c50294a.jsonl` (`18.107 B`), `victory_reached=true`, `defeat_reached=true`. Filtro `TelemetryAllowlist` reforçado para caminhos de usuário com `/` ou `\`, tokens e MAC. | **CONFORME** |
| **Shaders DX11/DX12/Android** | `ChronoEra1Ground.shader` · `ChronoBaseIslandGround.shader` | **`0` warnings/erros de shader** no setup (`Logs/a11_setup.log`) e build Windows (`Logs/a11_build_win.log`). | **CONFORME** |

---

## 5. O que está pronto

- **Loop completo Era 1 jogável e testado:** movimentação, câmera MOBA, auto-ataque (`Pulso Psíquico`), habilidade ativa (`Onda de Repulsão [Q]` com *slow*), 3 Torres Geradoras (`T1–T3`), Draft 1-de-3 gratuito, Vitória, Derrota, recuo voluntário, `RestartEra1`, input teclado/toque, persistência `SettingsStore` e retorno estável à Base.
- **Qualidade automatizada:** **`EditMode 57/57`** e **`PlayMode 23/23`** verdes (`<output>` sanitizado, `PII=0`), zero falhas/ignorados.
- **Desempenho e empacotamento:** **`60,00 / 59,91 FPS`** (`1280×720` Fase 2, `res Era 1 = 544,38 MB`), **`59,93 / 59,92`** (`20:9`), **`59,91 / 59,83`** (`4:3`), Windows Standalone (**`126,65 MB`**, `132.802.657 B`, **Onda A13**) e Android APK Smoke (**`67,44 MB`**, `23/12 07:01:14`, **Onda A11**).
- **Observabilidade limpa e higiene:** **`36 == 36`** eventos em `telemetria-amostra.jsonl`, `dropped=0`, `PII=0`; [balanceamento-draft-a13-provisorio.md](./balanceamento-draft-a13-provisorio.md) publicado com saída real do simulador; zero `.fbx`/`.glb`/`.obj`, zero commit/push, zero crédito Meshy gasto.

---

## 6. Referência às Pranchas Comparativas (Fase 0–1, Pós-Onda A11)

- [comparacao-01-base-biblia-vs-unity.png](../fase-0-1/comparacoes/comparacao-01-base-biblia-vs-unity.png) (`2.787.164 B`, `23/12 06:47`)
- [comparacao-02-era1-entrada-biblia-vs-unity.png](../fase-0-1/comparacoes/comparacao-02-era1-entrada-biblia-vs-unity.png) (`2.728.579 B`, `23/12 06:47`)
- [comparacao-03-era1-meio-biblia-vs-unity.png](../fase-0-1/comparacoes/comparacao-03-era1-meio-biblia-vs-unity.png) (`2.977.599 B`, `23/12 06:47`)
- [comparacao-04-era1-gargalo-arena-biblia-vs-unity.png](../fase-0-1/comparacoes/comparacao-04-era1-gargalo-arena-biblia-vs-unity.png) (`2.973.045 B`, `23/12 06:47`)

Contexto visual detalhado: [relatorio-visual-era1-base-provisorio.md](../fase-0-1/relatorio-visual-era1-base-provisorio.md).

---

## 7. Preparação Fase 3 — Arte 3D sem gasto Meshy

Orçamento real `get_balance` (`227–230` créd. base / `377–385` c/ re-roll), prompts prontos, matriz `PASS/FAIL` e pipeline validado `6/6 + LFS_OK`:
- [orcamento-prompts-fase-3-provisorio.md](../fase-3-preparacao/orcamento-prompts-fase-3-provisorio.md)
- [preparacao-fase-3-meshy-provisoria.md](../../specs/preparacao-fase-3-meshy-provisoria.md)

---

## 8. Decisões Recomendadas para o Felipe (Portão da Fase 2)

1. Aprovar (ou pedir ajustes) no portão da **Fase 2** com base neste relatório provisório.
2. Definir **`uGUI` vs. `UI Toolkit`** (`BibleUiFactory` temporário vs. migração planejada).
3. Avaliar os desvios pré-Meshy nomeados em [relatorio-visual-era1-base-provisorio.md](../fase-0-1/relatorio-visual-era1-base-provisorio.md) *(portão visual segue aberto)* antes de autorizar o piloto `P1 — Grey`.
4. Consolidado de todas as decisões (`D1–D8`): [resumo-noite-2026-12-23-provisorio.md](../resumo-noite-2026-12-23-provisorio.md).
