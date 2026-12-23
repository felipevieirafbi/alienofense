# Relatório de Auditoria Visual e Técnica — Onda A11 Sem Meshy (Base & Era 1 vs. Bíblia v3.4)

> [!WARNING]
> **Status:** **`PROVISÓRIO — PORTÃO VISUAL ABERTO AGUARDANDO FELIPE`** *(nenhum portão visual está fechado ou aprovado; **não** declarar acordo contra a Bíblia v3.4 — avaliação peça a peça do Felipe necessária antes de qualquer gasto Meshy na Fase 3).*  
> **Governança:** `HEAD=2b317a9` · `0` commits · `0` push · `0` publicação · `0` gasto externo · **`0` créditos Meshy gastos** (`0` arquivos `.fbx`/`.glb`/`.obj` em `Assets/`).

- **Escopo:** Ondas A3–A11 + **A12 (`[Vigia 06:35]`) e A13 (`[Felipe 06:36]`) sem Meshy** em `CHRONO COALITION`
- **Engine / Builds:** Unity `6000.7.1f1` · URP `17.7` · Windows Standalone Mono (`1280×720`, Direct3D 12, pasta **`126,65 MB` / `132.802.657 B`**, `221` arquivos, **Onda A13**) · Android Smoke APK (`IL2CPP ARM64 ASTC`, **`67,44 MB` / `70.716.143 B`**, `23/12 07:01:14 BRT`, **Onda A11** — *não regerado nas Ondas A12/A13*)
- **Data da coleta:** `2026-12-23` *(capturas GPU Base/Era 1 `06:42–07:01 BRT` A11; testes/build Windows/Fase 2 A13)*
- **Veredito honesto:** **`PROVISÓRIO — fogueiras das cavernas, paredão leste, bordas das rampas RP1–RP3, trilha sul da Base e textos de UI melhorados sem tocar cartografia; higiene GC + filtros PII + fila _pendingDrafts + game feel/balance/save local A13 validados (57/57 EditMode + 23/23 PlayMode, memória reservada Era 1 Fase 2 caiu para 544,38 MB); desvios pré-Meshy permanecem abertos contra a Bíblia v3.4`** *(`0` erros `CS*`, `0` warnings/erros de shader, `PII=0` real nos 3 XMLs NUnit sanitizados, `60,00 / 59,94 FPS` limpos na Fase 1, `gate_triggered_naturally=true`, `return_to_base_ok=true`, `era1_max_y=1,58`, telemetria `5 == 5` com `PII=0`).*

---

## 1. Alterações Aplicadas na Onda A11 (sem Meshy)

1. **Fogueiras das cavernas sem disco verde chapado (`ChronoProjectSetup.cs`, `SpawnCaveProp`):** substituído o `Cylinder` com `Mat_RockMossy` por **8 pedras quentes em anel (`Mat_RockWarm`) + 3 toras cruzadas (`Mat_WoodLogs`)**, mantendo `EmberBed`, chamas estilizadas e partículas.
2. **Paredão leste mais coeso/estratificado (`ChronoMeshFactory.cs`, `BuildOrganicCliffSkirtMesh` + `ChronoProjectSetup.cs`):** reduzido o desfasamento vertical de `jag` entre níveis `iy` e aquecido `Mat_Era1Cliff` (`#DEC69E / 0,68 → #E8D4B2 / 0,74`), reduzindo triângulos pontudos marrom-escuro mantendo o topo musgoso e as cotas exatas `[zStart, zEnd]` / `Y ∈ [-0,22, +1,56]`.
3. **Contenção em pedra nas rampas `RP1–RP3` (`ChronoProjectSetup.cs`):** `RampSideLog_*` trocado de madeira (`Mat_WoodLogs`) para pedra quente (`Mat_RockWarm`, `y - 0,14`, escala `(0,30; 1,68; 0,30)`), eliminando a barra marrom projetada na borda sul de `RP1`.
4. **Trilha sul orgânica na Base (`ChronoBaseIslandGround.shader`):** substituída a lajota retangular cinza abrupta no sudoeste (`southStoneMask` / `slabUv` / `southSideGlow`) por trilha orgânica de terra quente com bordas ruidosas (`nEdge`) e 4 pedras de passo arredondadas (`0` warnings de shader).
5. **Textos limpos na UI (`MainMenuController.cs`):** trocados rótulos internos `FASE 1` por `JOGÁVEL · SOLO` e descrições neutras em `02-menu-personagens.png` e `03-menu-configuracoes.png`.
6. **Higiene de GC & Blindagem PII:** cache de 4 delegates em `Era1RunManager.cs`, cache de strings por frame em `CorridorHudController.cs`, reforço de `TelemetryAllowlist.cs` (caminhos de usuário com `/` ou `\`, `Bearer`/`AIza`/`sk-`/`ghp_`, MAC) e `+2` testes EditMode (`45 → 47`).

*(Mantidas integralmente as entregas A4–A10: Âncora prateada ereta + 6 gemas saturadas `12h→10h`, `Portão Zero` alto/aberto, rio meandrante em S, trilha norte aquecida/larga, `82` árvores, 10 alcovas, `+6 HillMound`, `BuildSlots C1–C8`, `FlankTopCap`, `Cave_MidValleyEast`, fauna ambiente, `UGA · CHEFE` nítido, pipeline Fase 3 `6/6 + LFS_OK` e `BROKEN=0`.)*

---

## 2. Métricas Técnicas Exatas (Pós-Onda A11)

| Verificação | Valor Medido | Status |
|---|---|---|
| Setup `BuildAllPhase0And1` | `SETUP_EXIT=0`, `0` erros `CS*`, **`0` warnings/erros de shader** (`Logs/a11_setup.log`) | **PASS** |
| Pipeline Fase 3 Dry-Run (`0` Meshy) | **`6/6` invariantes** + **`LFS_OK=True`** + **`MODELS_LEFT=0`** ([pipeline-dryrun-report.json](../fase-3-preparacao/pipeline-dryrun-report.json), Onda A9) | **PASS (A9)** |
| EditMode (`editmode_results.xml`) | **`57/57 Passed`** (`6,10 s`, `42.616 B`, **Onda A13**, `<output>` sanitizado `PII=0` real) | **PASS** |
| PlayMode (`docs/entregas/fase-2/playmode_results.xml`) | **`23/23 Passed`** (`11,01 s`, `19.888 B`, **Onda A13**, `<output>` sanitizado `PII=0` real) | **PASS** |
| Build Windows Standalone (`Builds/Windows/`) | `WIN_EXIT=0`, **`126,65 MB`** (`132.802.657 B`, `221` arq., `WIN_SHADER_WARNINGS=0`, `Logs/a13_winbuild.log`) | **PASS** |
| Build Android Smoke APK (`Builds/Android/`) | `ANDROID_EXIT=0`, **`67,44 MB`** (`70.716.143 B`, `23/12 07:01:14 BRT`, **Onda A11**, target restaurado `Win64`) | **PASS (A11)** |
| Load time GPU (`metrics.json`) | `CoalitionBase`: **`136,09 ms`** · `Era01_Primitiva`: **`135,18 ms`** | **PASS** |
| FPS limpo GPU (`1280×720`, D3D12) | `CoalitionBase`: avg **`60,00 FPS`** (`min 59,04`, `p95 16,78 ms`, `max 16,94 ms`, `n=121`) · `Era01_Primitiva`: avg **`59,94 FPS`** (`min 58,86`, `p95 16,76 ms`, `max 16,99 ms`, `n=120`) | **PASS** |
| Memória (`RuntimeMemoryProfiler`, `1280×720`) | `CoalitionBase`: `404,69 MB` alloc / `544,38 MB` res / `7,58 MB` Mono (`gen0=0`) · `Era01_Primitiva`: `451,44 MB` alloc / `804,44 MB` res* / `8,06 MB` Mono (`gen0=0`) | **PASS** |
| Fluxo jogável | `gate_triggered_naturally = true` · `return_to_base_ok = true` · `era1_max_y = 1,58` | **PASS** |
| Vídeo MP4 (`video-fase1-esqueleto-jogavel.mp4`) | `h264`, `yuv420p`, `1280×720`, `30/1 fps`, **`30,30 s`** (`909` frames), **`11.995.467 B` (`11,44 MB`)**, `3.164 kbps` vídeo; `_frames/` removida (`False`) | **PASS** |
| Telemetria (`telemetria-amostra.jsonl`) | Cópia de `session-38f37ca8-6a50-4859-8d01-714fe4681e68.jsonl`, paridade exata **`5 == 5`** (`2.541 B`, `dropped=0`), **`PII=0`** | **PASS** |
| Governança & Meshy | `HEAD=2b317a9` (`0` commits/push/publicação), **`0` créditos Meshy** (`0` `.fbx`/`.glb`/`.obj`), `0` `Editor\Unity.exe` ativo, `Temp/UnityLockfile=False` | **PASS** |

*\*Nota: `total_reserved_mb` de `804,44 MB` em `Era01_Primitiva` (Fase 1) é reserva de arena Unity; a alocação real permaneceu **`451,44 MB`** e o heap Mono/GC **`8,06 MB`** (`gen0=0`).*

---

## 3. Desvios Que Continuam Visíveis Contra a Bíblia v3.4 (Não Declarar Acordo)

| Área | Situação verificada nas 4 pranchas (`23/12 06:47 BRT`) | Motivo / próximo passo |
|---|---|---|
| **Base (`comparacao-01`)** | Estética low-poly facetada (árvores/rochas/arbustos/Grey) vs. pintura 2D da `03b`; vale contínuo vs. ilha flutuante cortada; trilha norte sinuosa parcialmente encoberta pelo ângulo atrás do arco; `Ranking / Arquivo` (tablet azul) e `Boneco de Treino` (holograma laranja) ainda são placeholders geométricos simples; rótulos distantes pequenos | Pré-Meshy / diorama 2D vs. mundo contínuo jogável |
| **Era 1 — `RP1` / penhasco / fauna (`comparacao-02..03`)** | Linha horizontal muito sutil na borda sul de `RP1`; desnível real de **`+1,5 m`** mais baixo que a escarpa ilustrada; vinco escuro discreto perto de `T2`; veados e coelhos (`Z = 22..27`) fora do corte sul de `06`; `EventZone` mais vazia em props que `01b` | Restrição de cota `+1,5 m` + enquadramento de `06` + pré-Meshy |
| **Era 1 — corredor e bioma (`comparacao-02..04`)** | Corredor mais reto/vertical que as artes panorâmicas `01`/`01b` | Composição 2D vs. jogabilidade |
| **Personagens / `Uga` / árvores** | `Grey`, `Uga`, torres `T1–T3`, inimigos e árvores seguem placeholders geométricos / low-poly facetados | Aguardando aprovação peça a peça do Lote 1 em [orcamento-prompts-fase-3-provisorio.md](../fase-3-preparacao/orcamento-prompts-fase-3-provisorio.md) e [preparacao-fase-3-meshy-provisoria.md](../../specs/preparacao-fase-3-meshy-provisoria.md) |
| **Tamanho do APK smoke (`Development`)** | `ChronoCoalition-smoke.apk` em **`67,44 MB`** (`Development` + `IL2CPP ARM64`, **Onda A11**) | Otimizar texturas/build release no portão mobile |

---

## 4. Auditoria Visual Honesta — Prancha a Prancha (`read_file`: `comparacao-01..04` em `high`, menus e extra em `medium`)

- **Prancha 1 ([comparacao-01](./comparacoes/comparacao-01-base-biblia-vs-unity.png)):** **ótimo avanço na Base!** Anel prateado ereto da Âncora com **6 gemas saturadas (`12h→10h`)** e vórtice safira; **`Portão Zero` totalmente aberto**; **rio meandrante em S**; **lajota cinza abrupta no sudoeste substituída por trilha orgânica de terra quente + 4 pedras de passo arredondadas**; `BANCADA DE ARMAS`, `Caverna NW`, barra das 6 gemas em `Top-Center` e `60 FPS` sem sobreposição. **Ainda difere da `03b`:** arte low-poly facetada pré-Meshy, vale contínuo vs. ilha flutuante, tablet/boneco simplificados e trilha norte mais discreta atrás do arco.
- **Prancha 2 ([comparacao-02](./comparacoes/comparacao-02-era1-entrada-biblia-vs-unity.png)):** **melhora nítida nas duas fogueiras das cavernas** — **disco verde chapado eliminado**, agora anel de pedras quentes + lenha cruzada + brasa + chama; `RampSideLog` convertido em contenção de pedra e paredão leste mais coeso/quente; `T1` nítida e `60 FPS`. **Ainda difere da `01-diorama`:** linha sutil sul em `RP1`, `+1,5 m` mais baixo que a arte, veados/coelhos fora do corte sul e árvores/Grey low-poly.
- **Prancha 3 ([comparacao-03](./comparacoes/comparacao-03-era1-meio-biblia-vs-unity.png)):** fogueira da caverna leste limpa (anel de pedras quentes), paredão leste em calcário quente mais suave com topo musgoso, `RP2`/`C4`/`Cave_MidValleyEast` limpos e `60 FPS`. **Ainda difere da `01b`:** vinco escuro discreto perto de `T2`, corredor mais linear e placeholders low-poly.
- **Prancha 4 ([comparacao-04](./comparacoes/comparacao-04-era1-gargalo-arena-biblia-vs-unity.png)):** **`UGA · CHEFE` nítido**, `T3 · GRANDE FOGUEIRA` limpa, `RP3`/`C7`/peixe visíveis e `60 FPS`. **Ainda difere da `01b`:** `Uga`, torres, paliçadas e árvores low-poly e corredor mais reto.
- **Menus & Extra ([02-menu-personagens.png](./02-menu-personagens.png), [03-menu-configuracoes.png](./03-menu-configuracoes.png), [05-base-com-joystick-mobile.png](./05-base-com-joystick-mobile.png)):** **`JOGÁVEL · SOLO`** sem rótulos internos `FASE 1`, zero `FRAG.`, 6 recortes oficiais + gemas `12h→10h`, prévia cor vs. P&B limpa, joystick mobile e `60 FPS`.

---

## 5. Entregáveis Verificados (Links Relativos)

- Screenshots (`1280×720`, `23/12 06:43–06:45 BRT`): [01-menu-inicial.png](./01-menu-inicial.png) (`1.668.758 B`) · [02-menu-personagens.png](./02-menu-personagens.png) (`664.841 B`) · [03-menu-configuracoes.png](./03-menu-configuracoes.png) (`474.258 B`) · [04-base-coalizao-visao-geral.png](./04-base-coalizao-visao-geral.png) (`1.401.684 B`) · [05-base-com-joystick-mobile.png](./05-base-com-joystick-mobile.png) (`624.566 B`) · [06-era-01-entrada-corredor.png](./06-era-01-entrada-corredor.png) (`1.437.566 B`) · [07-era-01-meio-evento-t2.png](./07-era-01-meio-evento-t2.png) (`1.484.594 B`) · [08-era-01-gargalo-arena.png](./08-era-01-gargalo-arena.png) (`1.466.427 B`)
- Pranchas comparativas (`2560×820`, `23/12 06:47 BRT`, pós-Onda A11): [comparacao-01-base-biblia-vs-unity.png](./comparacoes/comparacao-01-base-biblia-vs-unity.png) (`2.787.164 B`) · [comparacao-02-era1-entrada-biblia-vs-unity.png](./comparacoes/comparacao-02-era1-entrada-biblia-vs-unity.png) (`2.728.579 B`) · [comparacao-03-era1-meio-biblia-vs-unity.png](./comparacoes/comparacao-03-era1-meio-biblia-vs-unity.png) (`2.977.599 B`) · [comparacao-04-era1-gargalo-arena-biblia-vs-unity.png](./comparacoes/comparacao-04-era1-gargalo-arena-biblia-vs-unity.png) (`2.973.045 B`)
- Vídeo, testes e dados: [video-fase1-esqueleto-jogavel.mp4](./video-fase1-esqueleto-jogavel.mp4) (`30,30 s`, `909` frames, `11.995.467 B` / `11,44 MB`) · [editmode_results.xml](./editmode_results.xml) (`57/57`, `<output>` sanitizado) · [metrics.json](./metrics.json) (`60,00 / 59,94 FPS` + memória) · [telemetria-amostra.jsonl](./telemetria-amostra.jsonl) (`5 == 5`, `2.541 B`, `PII=0`)

---

## 6. Portão Visual

**PORTÃO VISUAL ABERTO (`PROVISÓRIO`)** — nenhum acordo declarado e nenhum portão fechado. Aguardando avaliação do Felipe (decisões pendentes consolidadas em [resumo-noite-2026-12-23-provisorio.md](../resumo-noite-2026-12-23-provisorio.md)). Zero commit, push, publicação ou gasto Meshy.
