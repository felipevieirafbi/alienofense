# Relatório de QA Visual e Técnico — Fase 0 e Fase 1 (CHRONO COALITION)

> [!WARNING]
> **Status:** **`PROVISÓRIO — Portão da Fase 1 aguardando aprovação do Felipe`**  
> **Data da auditoria (rodada v2 pós-`[Felipe 22:04]`):** 2026-12-23 · **Auditor independente:** `p1-qa-verifier` (100% somente leitura fora deste relatório)  
> **Governança:** **zero commit**, **zero push**, **zero publicação externa**, **zero gasto** e **0 créditos Meshy gastos** (saldo preservado para a Fase 3 mediante orçamento aprovado por peça).  
> **Commit base (`HEAD`):** `2b317a9` (alterações permanecem locais na árvore de trabalho; pasta temporária `_frames/` removida da entrega).

---

## 1. Resumo Executivo e Veredito

**Veredito técnico e visual:** **APROVADO COM RESSALVAS MENORES NÃO-BLOQUEANTES** (para apreciação do Felipe no Portão da Fase 1).

A rodada de melhoria `[Felipe 22:04]` resolveu todos os principais desvios visuais, de costura espacial, de UX e de paridade de telemetria apontados na auditoria inicial:

- **Menu e UI:** `logo-v3-04.png` oficial no topo central **sem encobrir o Reptiliano**; retratos oficiais 2D em todas as 6 raças (`02`) sem string técnica exposta; Configurações (`03`) com toggle `(opt-out imediato)` e os 3 botões (`ROTACIONAR ID`, `EXPORTAR LOGS (.JSONL)`, `APAGAR LOGS`) + prévia **Cor vs. P&B**.
- **Build, testes e estabilidade:** **`24/24` testes EditMode aprovados (`failed="0"`)**, build Windows funcional (`116,03 MB` totais / `115,80 MB` distribuíveis), **`0` erros `CS*`**, **`0` exceções de runtime/compilação**, **`0` shader magenta** e **`12/12` waypoints `reached=True`**.
- **Performance real:** **`59,83 FPS`** médios em `CoalitionBase` (`min 58,62`, `p95 16,90 ms`) e **`59,90 FPS`** médios em `Era01_Primitiva` (`min 58,77`, `p95 16,84 ms`) em `1280×720` (`Intel(R) Arc(TM) A350M Graphics`).
- **Costura espacial e telemetria:** `C1/C2/C3/C6/C8` afastados da parede e `C7` reposicionado em `(10,0; 1,5; 142)` no flanco elevado (validado visualmente e por teste EditMode); **paridade exata `5 == 5`** entre `metrics.json` e `telemetria-amostra.jsonl`, `dropped=0`, UTF-8 sem BOM, 12 campos raiz canônicos e **`0` PII**.
- **Ressalvas honestas restantes:** detalhes menores de enquadramento/polimento de blockout documentados na Seção 7 (ex.: placa `C7` encoberta pela barra `GemLegend` no ângulo de `07`, faixa reta `RiverEmbankment` cruzando a borda externa da arena circular, `INTERAGIR [E]` ausente em `05`, `Boneco de Treino` parcialmente atrás do botão `CONFIG / MENU [ESC]` em `05`, e texto pequeno em `RANKING / ARQUIVO` / `BONECO DE TREINO` / `UGA`), todos **não bloqueantes** para a Fase 1.

### Tabela Consolidada PASS / FAIL

| Categoria | Verificação | Resultado | Evidência auditada |
| :--- | :--- | :---: | :--- |
| **Visual (UI)** | `01-menu-inicial.png` vs. `logo-v3-04.png` | **PASS** | Logo oficial exata (anel dourado, Grey, 6 gemas `12h→10h`), posicionada no topo central entre Anunaki/Grey e Arcturiano; **Reptiliano 100% visível** (cabeça, machado, armadura e cauda); zero Versus; 5 botões alinhados |
| **Visual (UI)** | `02-menu-personagens.png` | **PASS** | 6 raças `12h→10h` com **retratos oficiais 2D**, Mantis como `Enxame · MULTIPLICAR`, stats `0–10` limpos, zero corte; string técnica `BiblePalette.Races` **removida** e substituída por texto ao jogador |
| **Visual (UI)** | `03-menu-configuracoes.png` | **PASS** | URP, áudio, joystick, acessibilidade, toggle `Telemetria Local Ativa (opt-out imediato)`, **`ROTACIONAR ID` / `EXPORTAR LOGS (.JSONL)` / `APAGAR LOGS`**, prévia **Cor vs. P&B** com ícones facetados |
| **Visual (3D)** | `04-base-coalizao-visao-geral.png` (`mapa-00`) | **PASS** *(ressalva menor)* | Deck metálico rebitado `48×36 m`, Âncora com 6 gemas 3D `12h→10h` **sem magenta**, 4 estações com conduítes radiais, árvores direto na grama, Portão Zero e rio traseiro; rótulos das 2 estações do fundo pequenos na câmera geral |
| **Visual (3D/HUD)** | `05-base-com-joystick-mobile.png` | **PASS** *(ressalva menor)* | Câmera MOBA (`47° / 13,5 m / FOV 38°`), joystick virtual em safe area (thumb deslocado), `60 FPS`, `GemLegend`; botão `INTERAGIR [E]` não aparece na captura e o torso do `Boneco de Treino` fica atrás de `CONFIG / MENU [ESC]` |
| **Visual (3D)** | `06-era-01-entrada-corredor.png` (`mapa-01`) | **PASS** | Rio cristalino animado com contenção de pedra, `C2` **totalmente livre da parede `X=+7`**, rampa `RP1` em pedra, Grey no topo `+1,5 m`, `T1 - FOGUEIRA` em placa escura de alto contraste, `R1_PocketDeck` na margem |
| **Visual (3D)** | `07-era-01-gargalo-torres.png` | **PASS** *(ressalva menor)* | Gargalo `Z3`, `C8` livre do meio-fio, `C7` sobre o flanco `+1,5 m` (sem recorte de parede), `T3 - FOGUEIRA` legível, `Uga`, **zero magenta**; placa `C7` oculta sob `GemLegend`, `RiverEmbankment` cruza a borda da arena e `T2` está atrás da câmera |
| **Vídeo MP4** | `video-fase1-esqueleto-jogavel.mp4` + 6 frames | **PASS** *(ressalva menor)* | H.264 High L3.1, `yuv420p`, `1280×720`, `30 fps` CFR, **`33,90 s`**, **`1.017` frames** (exato com `metrics.json`), `11.187.703 bytes`; 6/6 frames íntegros (HUD mostra `10–18 FPS` durante captura síncrona `ReadPixels`). Pasta `_frames/` **ausente** |
| **Testes** | `editmode_results.xml` | **PASS** | `result="Passed"`, **`24/24`**, `failed="0"`, `skipped="0"`, `inconclusive="0"`, `0,128 s` |
| **Métricas** | `metrics.json` | **PASS** | Carga `155,44 ms` / `77,77 ms`; `59,83` / `59,90 FPS` médios; `frame_count: 1017`; `gate_triggered_naturally: true`; `return_to_base_ok: true`; `era1_max_y: 1.58` |
| **Telemetria** | `telemetria-amostra.jsonl` + paridade | **PASS** | **Paridade exata `5 == 5`** (`dropped=0`), UTF-8 sem BOM, `12` campos raiz canônicos, allowlist `19` eventos, UUIDv4, ISO-8601 UTC `Z`, **`0` PII** |
| **Logs Unity** | `unity_setup_v3.log`, `unity_tests_v3.log`, `unity_build_v3.log`, `player_showcase_v3.log` | **PASS** | `0` erros `CS*`, `0` exceções runtime/compilação, `0` shader magenta, **`12/12` waypoints `reached=True`** |
| **Build Windows** | `Builds/Windows/` e `ChronoCoalition.exe` | **PASS** | `.exe` **`575.488 bytes`**; total **`121.668.394 bytes` (`116,03 MB`, 204 arquivos)**; distribuível **`121.429.419 bytes` (`115,80 MB`, 203 arquivos)** |
| **Git** | Integridade do repositório | **PASS** | `HEAD` == **`2b317a9`**, zero commit, zero push |
| **Orçamento IA** | Consumo Meshy | **PASS** | **`0` créditos gastos** (`0` referências a Meshy em `Assets/Scripts`) |

---

## 2. Índice de Entregáveis Verificados (Links Relativos)

| Tipo | Arquivo | Tamanho / Info |
| :--- | :--- | :--- |
| Screenshot 01 | [`01-menu-inicial.png`](./01-menu-inicial.png) | `1.668.826 bytes` — Menu Inicial com `logo-v3-04` centralizada e key art `02a` |
| Screenshot 02 | [`02-menu-personagens.png`](./02-menu-personagens.png) | `668.227 bytes` — Seleção de 6 raças `12h→10h` com retratos 2D oficiais + atributos `0–10` |
| Screenshot 03 | [`03-menu-configuracoes.png`](./03-menu-configuracoes.png) | `474.581 bytes` — URP, áudio, joystick, privacidade (3 botões) e prévia Cor vs. P&B |
| Screenshot 04 | [`04-base-coalizao-visao-geral.png`](./04-base-coalizao-visao-geral.png) | `997.645 bytes` — Visão geral da Base `mapa-00` (`48×36 m`) com deck metálico |
| Screenshot 05 | [`05-base-com-joystick-mobile.png`](./05-base-com-joystick-mobile.png) | `532.396 bytes` — Base com câmera MOBA e joystick virtual mobile |
| Screenshot 06 | [`06-era-01-entrada-corredor.png`](./06-era-01-entrada-corredor.png) | `1.339.565 bytes` — Entrada da Era 1, `C1/C2` corrigidos, rampa `RP1` e `T1 - FOGUEIRA` |
| Screenshot 07 | [`08-era-01-gargalo-arena.png`](./08-era-01-gargalo-arena.png) *(renomeado de `07-era-01-gargalo-torres.png` a partir da Onda A3)* | `1.334.625 bytes` — Gargalo `Z3`, `C7/C8` corrigidos, `T3 - FOGUEIRA` e arena de `Uga` |
| Vídeo Showcase | [`video-fase1-esqueleto-jogavel.mp4`](./video-fase1-esqueleto-jogavel.mp4) | `11.187.703 bytes` (`10,67 MB`) — H.264 `1280×720`, `30 fps`, `33,90 s`, `1.017` frames |
| Métricas JSON | [`metrics.json`](./metrics.json) | `1.026 bytes` — Carga, FPS por cena, `frame_count`, flags de fluxo e telemetria |
| Testes EditMode | [`editmode_results.xml`](./editmode_results.xml) | `21.123 bytes` — NUnit XML (`24/24 Passed`) |
| Amostra Telemetria | [`telemetria-amostra.jsonl`](./telemetria-amostra.jsonl) | `2.546 bytes` — 5 eventos reais da sessão de showcase (paridade `5 == 5`) |

**Referências da Bíblia v3.4 auditadas:** [`logo-v3-04.png`](../../arte/logo-v3/principais/logo-v3-04.png) · [`gemas-das-seis-racas.md`](../../design-pack/gemas-das-seis-racas.md) · [`mapa-00-base-inicio-coalizao.png`](../../arte/mapas/cartografia-eras/mapa-00-base-inicio-coalizao.png) · [`03a-planta-base-coalizao-medida.png`](../../arte/mapas/03a-planta-base-coalizao-medida.png) · [`mapa-01-era-primitiva.png`](../../arte/mapas/cartografia-eras/mapa-01-era-primitiva.png) · [`01a-planta-mestra-medida-unity.png`](../../arte/mapas/01a-planta-mestra-medida-unity.png) · [`02a-variacoes-6-eras-planta-comparativa.png`](../../arte/mapas/02a-variacoes-6-eras-planta-comparativa.png) · [`mapa-mestre-corredor-e-eras.md`](../../specs/mapa-mestre-corredor-e-eras.md) · [`mapa-base-e-fluxo-cliente-menus.md`](../../specs/mapa-base-e-fluxo-cliente-menus.md) · [`telemetria-minima-prototipo.md`](../../specs/telemetria-minima-prototipo.md) · [`ficha-era-3-classica.md`](../../arte/eras/era-3-classica/ficha-era-3-classica.md).

---

## 3. Changelog Peça a Peça — Melhoria `[Felipe 22:04]` (Antes → Depois)

| # | Peça | Antes (auditoria inicial) | Depois (rodada `[Felipe 22:04]` auditada) | Status |
| :-: | :--- | :--- | :--- | :---: |
| **1** | **Menu Inicial (`01`)** | Logo `logo-v3-04` posicionada sobre parte do tronco e do machado do Reptiliano | Logo `logo-v3-04` oficial reposicionada no topo central (no céu entre Anunaki/Grey e Arcturiano); **Reptiliano 100% desobstruído** (cabeça, machado, armadura e cauda). Barra inferior `SAVE EARTH FROM HUMANS` + 5 botões (`PERSONAGENS`, `ERA 1 DIRETO`, `JOGAR · BASE`, `CONFIGURAÇÕES`, `ARQUIVO*`) + selo `v0.1.0-fase1 · SOLO`, zero Versus | **PASS** |
| **2** | **Personagens (`02`) + Configurações (`03`)** | Silhuetas simples sem retratos 2D; rodapé exibia string técnica `BiblePalette.Races`; toggle rotulado `(Opt-In)` e botão de exportação `.jsonl` ausente | Retratos oficiais 2D nos 6 cards `12h→10h` e no painel de detalhe; rodapé reescrito para o jogador (`"Prévia Fase 1 jogável com Grey (inicial grátis). Demais raças desbloqueáveis com Fragmentos ou rotação semanal."`); toggle atualizado para **`Telemetria Local Ativa (opt-out imediato)`** e 3 botões ativos (**`ROTACIONAR ID`**, **`EXPORTAR LOGS (.JSONL)`**, **`APAGAR LOGS`**); prévia **Cor vs. P&B** com ícones facetados | **PASS** |
| **3** | **Base da Coalizão (`04`)** | Piso liso com pouca leitura modular; árvores assentadas sobre blocos cúbicos cinza; enquadramento menos integrado ao rio | Deck metálico azul-noite com painéis rebitados e moldura dourada (`48×36 m`); conduítes radiais ligando a `Âncora Temporal` (6 gemas 3D `12h→10h` sem magenta) às 4 estações satélites CAD `03a`; árvores diretamente no gramado (sem pedestais cúbicos); `Portão Zero` limpo e rio traseiro texturizado | **PASS** *(ressalva menor)* |
| **4** | **Era 1 Primitiva (`06` / `07`)** | `C2 (6, 38)` tangenciando a parede `+1,5 m`; `C7 (7, 142)` cortado pela parede `X=+7`; rótulos `T1`/`T3`/`UGA` com baixo contraste sobre chama; rio com fim reto visível | `C1 (-4,35; 0; 22)`, `C2 (4,35; 0; 38)`, `C3 (-4,35; 0; 72)`, `C6 (-3,2; 0; 130)` e `C8 (-3,2; 0; 152)` livres da parede/meio-fio; **`C7 (10,0; 1,5; 142)`** elevado sobre o flanco sul pós-`RP3`; teste EditMode dedicado (`MapCatalog_Era1BuildSlotsDoNotClipFlankWall`); placas `T1 - FOGUEIRA` / `T3 - FOGUEIRA` / `C2` / `C8` com fundo escuro e alto contraste; rio animado com extensão curva até `Z=246` e floresta de horizonte | **PASS** *(ressalva menor)* |
| **5** | **Câmera / Boneco (`05` e MP4)** | Câmera fixa em `52° / 18 m / FOV 40°` em gameplay; `3` de `10` waypoints no showcase falharam por timeout; vídeo de `26,07 s` / `782` frames | Calibração **MOBA mobile-first** em gameplay (**`47° / 13,5 m / FOV 38°`**), mantendo constantes CAD `01a` (`52° / 18 m / FOV 40°`) preservadas em [`MapCatalog.cs`](../../../Assets/Scripts/Core/MapCatalog.cs) + teste `MapCatalog_MobaCameraCalibrationWithinPlayableRange`; Grey estilizado nitidamente legível em close-up com halo e anel de pé; **`12/12` waypoints `reached=True`**; vídeo ampliado para **`33,90 s` / `1.017` frames** | **PASS** *(ressalva menor)* |
| **6** | **HUD / Telemetria** | `metrics.json` gravava `4` eventos enquanto `.jsonl` continha `5` (por flush final após gravação do JSON); pasta temporária `_frames/` existia na entrega | `GemLegend` (6 gemas `12h→10h`) visível nos frames 3D; **`metrics.json` (`telemetry_events_written: 5`) == `telemetria-amostra.jsonl` (`5` linhas não vazias)**, `dropped=0`, UTF-8 sem BOM, `12` campos raiz, allowlist `19` eventos, **`0` PII**; pasta `_frames/` removida de `docs/entregas/fase-0-1/` | **PASS** |
| **7** | **Reconciliações Bíblia v3.4** | Tabela resumida sem recomendação clara por item para o portão da Fase 2 | Seção dedicada (Seção 6 abaixo) consolidando os **6 pontos** com evidência direta em arquivos da Bíblia e **leitura recomendada** (todos marcados como *pendentes de decisão explícita do Felipe* — zero cânone inventado) | **PASS** *(aguarda Felipe)* |

---

## 4. Métricas Reais Auditadas

### 4.1 Ambiente, Build e Testes

| Métrica | Valor real medido |
| :--- | :--- |
| Versão da Unity | `6000.7.1f1` (`d6f3d73be958`) |
| Backend / GPU detectada | Direct3D 12 `[level 12.2]` · **`Intel(R) Arc(TM) A350M Graphics`** (`4018 MB` VRAM, driver `32.0.101.8826`) |
| Resolução da captura | `1280×720` |
| Testes EditMode (`editmode_results.xml`) | **`24 / 24 Passed`** (`failed="0"`, `skipped="0"`, `inconclusive="0"`, `0,1277 s`): `BibleAndMapCatalogTests` (`7/7`), `CameraRigStepperTests` (`4/4`), `MovementStepperTests` (`5/5`), `TelemetryEmitterTests` (`8/8`) |
| Executável Windows | `Builds/Windows/ChronoCoalition.exe` — **`575.488 bytes` (`0,55 MB`)** *(stub launcher preservado de `22/12/2026 21:27:25`; `boot.config`, `globalgamemanagers` e `globalgamemanagers.assets` atualizados em `22/12/2026 22:44:50`)* |
| Pasta `Builds/Windows` (total em disco) | **`121.668.394 bytes` (`116,03 MB`)** em `204` arquivos |
| Pasta `Builds/Windows` (sem `BackUpThisFolder_ButDontShipItWithYourGame`) | **`121.429.419 bytes` (`115,80 MB`)** distribuíveis em `203` arquivos |
| Créditos Meshy gastos | **`0`** |

### 4.2 Performance e Fluxo por Cena (`metrics.json`)

| Cena | Tempo de carga (ms) | FPS Médio | FPS Mínimo | `p95` frame (ms) | `max` frame (ms) | Amostras |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: |
| **`CoalitionBase`** | **`155,44 ms`** | **`59,83`** | **`58,62`** | **`16,90 ms`** | **`17,06 ms`** | `120` |
| **`Era01_Primitiva`** | **`77,77 ms`** | **`59,90`** | **`58,77`** | **`16,84 ms`** | **`17,02 ms`** | `120` |

*Nota sobre o selo FPS no MP4:* o `Phase1ShowcaseRunner.cs` mede os 120 frames limpos antes de ativar `Time.captureFramerate = 30` e `ReadPixels` síncrono. Dentro do vídeo o HUD exibe `10–18 FPS` durante gravação, voltando a `60 FPS` reais nas capturas `05`, `06` e `07`.

- `gate_triggered_naturally`: **`true`** (Portão Zero disparado por caminhada física).
- `return_to_base_ok`: **`true`** (retorno para `CoalitionBase` concluído).
- `era1_max_y`: **`1,58 m`** (`1,50 m` do flanco sul elevado + `0,08 m` de flutuação do Grey).
- `frame_count`: **`1.017`** frames.

### 4.3 Vídeo Showcase (`video-fase1-esqueleto-jogavel.mp4`)

| Parâmetro (`ffprobe`) | Valor verificado |
| :--- | :--- |
| Codec / perfil | **`h264`** (`High`, level `3.1`, tag `avc1`, encoder `Lavc63.24.100 libx264`) |
| Formato de pixel | **`yuv420p`** (`progressive`, 8-bit) |
| Resolução / FPS | **`1280×720`** · **`30/1 fps`** CFR (`r_frame_rate = avg_frame_rate = 30/1`) |
| Duração / frames | **`33,900000 s`** / **`1.017` frames** (exatamente igual a `metrics.json`) |
| Tamanho / bitrate | **`11.187.703 bytes` (`10,67 MB`)** / `2.640.165 bps` (`~2,64 Mbps`) |
| Áudio | Sem trilha de áudio (1 stream de vídeo — esperado para captura silenciosa da Fase 1) |
| Limpeza de entrega | Pasta `_frames/` **não existe** em `docs/entregas/fase-0-1/` |

**Inspeção visual dos 6 frames extraídos no scratch do auditor** (fora do repositório):

| Timestamp | Conteúdo observado | Integridade |
| :---: | :--- | :---: |
| `t = 2 s` | Base da Coalizão — Grey avançando ao lado da Âncora (gema losango violeta visível) rumo ao `Boneco de Treino`; `Portão Zero` no topo; HUD `18 FPS` durante captura | **OK** |
| `t = 8 s` | Era 1 · `Estrada Inicial (Ponte → T1)` — Grey deslocando-se na estrada arenosa quente ao lado da contenção do flanco `+1,5 m`; HUD `16 FPS` | **OK** |
| `t = 14 s` | Era 1 · `Estrada Inicial (Ponte → T1)` — Grey **subindo a rampa de pedra `RP1`** até o flanco `+1,5 m`; `C2` à esquerda totalmente separado da parede; HUD `10 FPS` | **OK** |
| `t = 20 s` | Era 1 · `Aproximação Pós-T1` — Grey ultrapassando `T1` (anel e totem visíveis no canto inferior esquerdo) e cruzando a faixa creme de início de zona; HUD `12 FPS` | **OK** |
| `t = 26 s` | Era 1 · `Zona de Evento Anti-Repetição` — Grey passando ao lado de `C5` (`(0, 100)`) e da borda de `C4` no flanco elevado inferior direito; HUD `13 FPS` | **OK** |
| `t = 31 s` | Era 1 · `Gargalo Estreito (T2 → T3)` — Grey no corredor estreito de `10 m` entre meios-fios de pedra; `C6` livre à esquerda, borda da rampa `RP3` ao topo direito e `R2` no canto inferior direito; HUD `12 FPS` | **OK** |

Zero frames pretos, corrompidos ou congelados; movimento real e contínuo em todo o percurso.

### 4.4 Telemetria (`telemetria-amostra.jsonl`)

- **Paridade exata:** `metrics.json` (`telemetry_events_written: 5`, `telemetry_dropped_events: 0`) **`==`** contagem de linhas não vazias em `telemetria-amostra.jsonl` (**`5`**).
- **Codificação:** UTF-8 **sem BOM** (`2.546 bytes`).
- **Envelope canônico:** **`12/12`** campos raiz em `5/5` linhas (`schema_version`, `event_id`, `event_name`, `ts_utc`, `session_id`, `anon_player_id`, `build_version`, `mode`, `era_id`, `hero_id`, `platform`, `payload` — `0` faltando, `0` extras).
- **Allowlist dos 19 eventos:** `session_started`, `run_started`, `retreat_triggered`, `run_ended`, `session_ended` — **`5/5` válidos**.
- **Formatos:** `event_id`, `session_id` e `anon_player_id` em UUIDv4 válido (`5/5`); `ts_utc` em ISO-8601 UTC com sufixo `Z` (`5/5`).
- **Varredura anti-PII:** **`0`** ocorrências (e-mails, IPv4, paths de usuário Windows/POSIX, nomes reais, chaves/tokens/senhas).

---

## 5. Logs Unity v3 e Integridade do Repositório

| Log (scratch) | Tamanho | Erros `CS*` | Exceções | Shader magenta | Observações |
| :--- | :---: | :---: | :---: | :---: | :--- |
| `unity_setup_v3.log` | `159.037 bytes` | `0` | `0` | `0` | `CONCLUÍDO COM SUCESSO` e `Exiting batchmode successfully now!`. Apenas avisos inofensivos `CS0618` (`FindFirstObjectByType`) e `UAL0010`/`UAL0013` em `Phase1ShowcaseRunner`/`JsonlLocalTelemetrySink` |
| `unity_tests_v3.log` | `37.178 bytes` | `0` | `0` | `0` | Execução limpa da suíte EditMode `24/24` |
| `unity_build_v3.log` | `662.263 bytes` | `0` | `0` *(ver nota)* | `0` | `Build Finished, Result: Success.` e `Exiting batchmode successfully now!`. *Nota:* 4 ocorrências da palavra `Exception` no log são apenas nomes de arquivos `.cs` listados no BuildReport (`UnifiedRayTracingException.cs`, `RenderGraph.ExceptionMessages.cs`, `InvalidUsageException.cs`, `ExceptionHelpers.cs`) |
| `player_showcase_v3.log` | `11.297 bytes` | `0` | `0` | `0` | **`12/12` waypoints `reached=True`** (`base_anchor`, `era1_bypass_anchor`, `era1_z22`, `era1_rp1_mouth`, `era1_rp1_top`, `era1_flank_walk`, `era1_rp1_return_top`, `era1_rp1_return_road`, `era1_past_t1`, `era1_past_event`, `era1_chokepoint`, `era1_chokepoint_front`). Único aviso de driver: `d3d12: failed to query info queue interface (0x80004002)` (comum na Intel Arc sem debug layer) |

- **Git:** `git rev-parse --short HEAD` == **`2b317a9`**; **zero commit**, **zero push**, **zero arquivo extra criado no repo além deste relatório**.

---

## 6. Reconciliações da Bíblia v3.4 (Item #7 — Pendentes de Decisão do Felipe)

Nenhum item abaixo altera cânone por conta própria. Todos trazem a evidência exata dos arquivos auditados e uma **leitura recomendada** para decisão única do Felipe antes do `NavMesh` bake da Fase 2:

| # | Tema | Conflito / Divergência (evidência em arquivo) | Estado atual na Fase 1 | Leitura recomendada (**pendente de aprovação do Felipe**) |
| :-: | :--- | :--- | :--- | :--- |
| **1** | **Comprimento `Z` da Base** | [`03a-planta-base-coalizao-medida.png`](../../arte/mapas/03a-planta-base-coalizao-medida.png) / [`mapa-00-base-inicio-coalizao.png`](../../arte/mapas/cartografia-eras/mapa-00-base-inicio-coalizao.png) / [`mapa-base-e-fluxo-cliente-menus.md`](../../specs/mapa-base-e-fluxo-cliente-menus.md) §2.1 usam **`48×36 m` (`Z = -36..0`, Âncora em `-14`)**; já [`01a-planta-mestra-medida-unity.png`](../../arte/mapas/01a-planta-mestra-medida-unity.png) / [`mapa-01-era-primitiva.png`](../../arte/mapas/cartografia-eras/mapa-01-era-primitiva.png) / [`mapa-mestre-corredor-e-eras.md`](../../specs/mapa-mestre-corredor-e-eras.md) §3.2 usam **`Z = -24..0` (Âncora em `-12`)** | `CoalitionBase.unity` segue `03a` (`-36..0`, Âncora `-14`); Zona B de `Era01_Primitiva.unity` segue `01a` (`-24..0`, Âncora `-12`) | **Unificar em uma medida única antes do `NavMesh` bake da Fase 2:** recomendamos adotar **`48×36 m` (`Z = -36..0`, Âncora em `-14`)** como hub definitivo (ou manter `-24..0` apenas como antecâmara de combate da Era 1, deixando explícita a fronteira no Portão Zero `Z = 0`) |
| **2** | **Rótulo do Mantis** | [`gemas-das-seis-racas.md`](../../design-pack/gemas-das-seis-racas.md), `mapa-00` e `mapa-01` / [`mapa-base-e-fluxo-cliente-menus.md`](../../specs/mapa-base-e-fluxo-cliente-menus.md) §1.2 definem **`Enxame`**; a planta [`01a`](../../arte/mapas/01a-planta-mestra-medida-unity.png) rotula **`Assassino`** | `BiblePalette.cs` e [`02-menu-personagens.png`](./02-menu-personagens.png) usam **`Enxame · MULTIPLICAR`** | **Recomendado: ratificar `Enxame`** e atualizar o rótulo textual da planta `01a` (e remover a menção dupla em `mapa-mestre` §4.1) |
| **3** | **Meta UX `03a`: `14 m` vs. `28 m`** | Texto de [`03a`](../../arte/mapas/03a-planta-base-coalizao-medida.png) cita `14 m (2,3 s)`, mas as duas setas somam `Spawn(0,-28) → Âncora(0,-14) = 14 m` + `Âncora → Portão Zero(0,0) = 14 m` = **`28 m (4,67 s)`** a `6,0 m/s` (registrado em [`mapa-base-e-fluxo-cliente-menus.md`](../../specs/mapa-base-e-fluxo-cliente-menus.md) §2.1) | [`MapCatalog.cs`](../../../Assets/Scripts/Core/MapCatalog.cs) preserva exatamente `-28`, `-14` e `0` | **Recomendado:** atualizar o texto da prancha `03a` para **`28 m (4,7 s)`** no primeiro spawn **e/ou** posicionar spawn de retorno/embarque rápido direto na Âncora (`14 m / 2,3 s` até `Z = 0`) |
| **4** | **Costura dos slots `C1/C2/C3/C6/C7/C8`** | Na `01a`/`mapa-01`, `C2(6, 38)` tangenciava `X = +7`, `C6(-5, 130)`/`C8(-4, 152)` tangenciavam o gargalo e `C7(7, 142)` (`r = 2,5 m`) caía exatamente sobre a costura `X = +7` entre estrada e flanco `+1,5 m` | **Já corrigidos no código Fase 1** ([`MapCatalog.cs`](../../../Assets/Scripts/Core/MapCatalog.cs)): `C1 (-4,35; 0; 22)`, `C2 (4,35; 0; 38)`, `C3 (-4,35; 0; 72)`, `C6 (-3,2; 0; 130)`, `C8 (-3,2; 0; 152)` e **`C7 (10,0; 1,5; 142)`** elevado no flanco pós-`RP3` (`C4` em `(11; 1,5; 92)` e `C5` em `(0; 0; 100)`) | **Recomendado: ratificar essas coordenadas na `01a` e em `mapa-mestre` §3.3** (validar na Fase 2 passagem do Mamute `r = 1,6 m` no gargalo `10 m` ao lado de `C6/C8` com Torre Aliada `Ø 2,5 m`) |
| **5** | **Calibração da câmera MOBA mobile-first** | Planta CAD [`01a`](../../arte/mapas/01a-planta-mestra-medida-unity.png) e [`mapa-mestre`](../../specs/mapa-mestre-corredor-e-eras.md) §5 especificam **`52° / 18 m / FOV 40°`** | Gameplay atual usa **`47° / 13,5 m / FOV 38°`** (mais próximo/MOBA mobile-first); as constantes CAD `52° / 18 m / FOV 40°` seguem preservadas em [`MapCatalog.cs`](../../../Assets/Scripts/Core/MapCatalog.cs) | **Requer aprovação explícita do Felipe:** confirmar se **`47° / 13,5 m / FOV 38°`** vira o novo padrão de gameplay mobile-first (atualizando `01a` e `mapa-mestre` §5) ou se prefere retornar ao enquadramento mais aberto `52° / 18 m / FOV 40°` |
| **6** | **Borda traseira da Arena (`Z = 183` vs. `180`) & Escopo da Era 3** | (a) Arena `Ø 22 m` (`r = 11 m`) centrada em `(0, 172)` alcança **`Z = 183 m`** (+3 m além do nominal `Z = 180 m`); (b) [`ficha-era-3-classica.md`](../../arte/eras/era-3-classica/ficha-era-3-classica.md) linha 4 marca Era 3 como *"fora do lançamento enxuto de 6 eras"*, enquanto [`02a`](../../arte/mapas/02a-variacoes-6-eras-planta-comparativa.png) e [`mapa-mestre`](../../specs/mapa-mestre-corredor-e-eras.md) §6 tratam Eras **1–6** como lançamento | `MapCatalog.cs` define `Era1MaxZ = 183f` e `Era1NominalMaxZ = 180f`; Fase 1 implementa apenas `Era01_Primitiva` | **Recomendado:** (a) fechar oficialmente a borda traseira da Arena em **`Z = 183 m`**; (b) confirmar **Eras 1–6** como o recorte de lançamento (atualizando a linha 4 da ficha da Era 3) antes do Vertical Slice |

---

## 7. Ressalvas Honestas Restantes (Não Bloqueantes)

1. **Placa `C7` oculta sob `GemLegend` em [`08-era-01-gargalo-arena.png`](./08-era-01-gargalo-arena.png) *(renomeado de `07-era-01-gargalo-torres.png` a partir da Onda A3)*:** o disco `C7` (`(10,0; 1,5; 142)`) está perfeitamente assentado sobre o flanco sul elevado (zero recorte na parede), mas no ângulo de câmera da captura `07` sua etiqueta inferior `C7` fica atrás da barra de gemas no canto inferior direito. Ajustar levemente o offset da placa ou o enquadramento do showcase na próxima passagem.
2. **`RiverEmbankment` cruzando a borda da Arena circular em [`08-era-01-gargalo-arena.png`](./08-era-01-gargalo-arena.png) *(renomeado de `07-era-01-gargalo-torres.png` a partir da Onda A3)*:** a tira reta de pedra (`X = -7,1`, `Z = 0..195`) avança reto sobre a borda externa esquerda da `BossArenaFloor` (`(0, 172), r = 11 m`), que se estende até `X = -11 m`. Encerrar/recortar o meio-fio antes da arena (`Z ≈ 161`) e acompanhar a curva do rio na Fase 2.
3. **Botão `INTERAGIR [E]` ausente em [`05-base-com-joystick-mobile.png`](./05-base-com-joystick-mobile.png):** embora o `Phase1ShowcaseRunner.cs` conduza o Grey até `base_anchor` (`(2,15; 0,08; -17,02)`), o botão contextual `INTERAGIR [E]` não apareceu nesta captura (diferente da rodada anterior). Verificar o raio/condição de ativação de `BaseStationTrigger` em playtest manual.
4. **Sobreposição parcial do `Boneco de Treino` atrás de `CONFIG / MENU [ESC]` em [`05-base-com-joystick-mobile.png`](./05-base-com-joystick-mobile.png):** não há mais texto vazando sob o HUD, mas o corpo do boneco aparece parcialmente atrás do botão no canto superior direito durante o close-up próximo à Âncora.
5. **Placas pequenas à distância:** em `04`, os rótulos das duas estações ao fundo (`RANKING / ARQUIVO` e `BONECO DE TREINO`) ficam pequenos/pouco nítidos na câmera geral; em `07`, `UGA - CHEFE (PLACEHOLDER)` fica justo/pequeno dentro da placa escura. Também o subtítulo top-left em `04`/`05` repete `BASE DA COALIZÃO` / `Base da Coalizão`.
6. **Acabamento de blockout da Fase 1:** o flanco `+1,5 m` em `07` termina em um canto reto após `Z = 170`; há um pequeno detalhe de moldura marrom no canto esquerdo da boca de `RP1` em `06`; em `07`, o subtítulo indica `Gargalo Estreito (T2 → T3)` mas `T2` está atrás da câmera (visível apenas no trecho `t = 22–31 s` do fluxo); e os nomes de arquivos/chamas/personagens seguem placeholder procedural (zero créditos Meshy).
7. **Avisos de compilador inofensivos (`unity_setup_v3.log`):** `CS0618` (`FindFirstObjectByType` obsoleto em Unity 6.7 → trocar por `FindAnyObjectByType`) e `UAL0010`/`UAL0013` em `Phase1ShowcaseRunner` e `JsonlLocalTelemetrySink`. Limpar na abertura da Fase 2.

---

## 8. Próximos Passos Recomendados (Fase 2 — Loop Jogável Completo)

- Fechar as **6 decisões de reconciliação da Seção 6** com Felipe (especialmente comprimento `Z` da Base, câmera `47° / 13,5 m / FOV 38°` vs. `52° / 18 m / FOV 40°` e slots `C1..C8`).
- Executar **`NavMesh` bake** (humano `r = 0,42 m` vs. Mamute `r = 1,6 m`), corrigir `RiverEmbankment` junto à Arena, encerramento do flanco `+1,5 m` e `BaseStationTrigger` / placa `C7`.
- Implementar loop completo: ondas humanas, auto-ataque *Pulso Psíquico* (`11 m` / `+1,5 m` no flanco), ativa *Onda de Repulsão* (`Q`), *Torre de Estase* (`E`), torres destrutíveis `T1/T2/T3`, `TugOfWarState`, Draft 1-de-3 (`WF-07`), economia de Fragmentos, Bancada de Armas e HUD `WF-06`/`WF-08`.
- Manter política **zero gasto Meshy** até a Fase 3 (orçamento aprovado peça a peça pelo Felipe).
