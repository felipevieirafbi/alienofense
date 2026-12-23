# Auditoria Geral Consolidada — `CHRONO COALITION` (`2026-12-23`)

> [!CAUTION]
> **Status:** **`PROVISÓRIO — AUDITORIA GERAL CONSOLIDADA (EVOLUÇÃO PAUSADA · NENHUM PORTÃO FECHADO · ZERO DECISÃO EXECUTADA)`**  
> **Diretriz `[Felipe 07:38 -03]`:** nenhuma feature nova, nenhuma correção visual nova e nenhuma transição de fase executada após a Onda A13. Este dossiê é exclusivamente analítico; ao concluir, a execução **para** aguardando decisão do Felipe.  
> **Governança verificada em disco:** `HEAD = 2b317a904ba8e8bd216af20277747ab6117db2ab` (`2b317a9`, branch `main`) · árvore local com **`69` entradas não commitadas** (`16` modificadas, `53` não rastreadas, `0` deletadas) · `0` commits/push/publicação · **`0` créditos Meshy gastos** (`0` `.fbx`/`.glb`/`.gltf`/`.obj` em `Assets/`) · `0` `Editor\Unity.exe` em execução (`Temp/UnityLockfile = False`) · `MapCatalog.cs` sem diff (`0` linhas alteradas) · **`PII = 0`**.  
> **Referência máxima:** Bíblia v3.4 ([logo-v3-04.png](../arte/logo-v3/principais/logo-v3-04.png) · [gemas-das-seis-racas.md](../design-pack/gemas-das-seis-racas.md) · cartografia manda nas medidas/posições, arte da era manda na aparência).

---

## 1. Inventário do Que Existe Hoje *(verificado em disco em `23/12/2026`)*

### 1.1 Cenas (`Assets/Scenes/` — `5` arquivos)

| Cena | Tamanho | Modificação | Papel atual |
|---|---:|---|---|
| [Boot.unity](../../Assets/Scenes/Boot.unity) | `8.459 B` | `23/12 07:31:19` | Bootstrap (`GameApp`) e carga imediata do menu |
| [MainMenu.unity](../../Assets/Scenes/MainMenu.unity) | `11.637 B` | `23/12 07:31:20` | Menu inicial, Personagens (`6` raças), Configurações e Arquivo (3 Atos) |
| [CoalitionBase.unity](../../Assets/Scenes/CoalitionBase.unity) | `2.815.928 B` | `23/12 07:31:20` | Hub `mapa-00` (`48×36 m`), Âncora Temporal, Portão Zero e 4 estações |
| [Era01_Primitiva.unity](../../Assets/Scenes/Era01_Primitiva.unity) | `5.642.757 B` | `23/12 07:31:21` | Corredor `mapa-01` (`204×36 m`, Arena até `Z=183 m`), torres `T1–T3` e loop Fase 2 |
| [SampleScene.unity](../../Assets/Scenes/SampleScene.unity) | `11.413 B` | `10/11 04:32:53` | **Resíduo do template URP** *(não usado pelo jogo)* |

### 1.2 Código e Assemblies (`77` arquivos `.cs` · `31.672` linhas · `5` `.asmdef`)

| Assembly / Pasta | Arquivos | Linhas | Principais módulos |
|---|---:|---:|---|
| `ChronoCoalition.Core` *(C# puro)* | `20` | `4.832` | [BiblePalette.cs](../../Assets/Scripts/Core/BiblePalette.cs) (`270`), [MapCatalog.cs](../../Assets/Scripts/Core/MapCatalog.cs) (`179`), `CameraRigMath` (`208`), `MovementMath` (`228`), [LocalProgressData.cs](../../Assets/Scripts/Core/LocalProgressData.cs) (`238`), `Phase3AssetSpecs` (`176`), `Combat/` (`8` arq. / `2.452` L: inclui `DraftPowerCatalog`, `DraftSystem`, [DraftBalanceSimulator.cs](../../Assets/Scripts/Core/Combat/DraftBalanceSimulator.cs), [WaveDirector.cs](../../Assets/Scripts/Core/Combat/WaveDirector.cs), `TugOfWarState`, `HealthModel`), `Telemetry/` (`6` arq. / `1.081` L: inclui `TelemetryAllowlist`, `TelemetryEmitter`) |
| `ChronoCoalition.Runtime` | `37` | `15.726` | [GameApp.cs](../../Assets/Scripts/Runtime/GameApp.cs) (`693`), `SceneFlowController` (`173`), [SettingsStore.cs](../../Assets/Scripts/Runtime/SettingsStore.cs) (`167`), [LocalProgressStore.cs](../../Assets/Scripts/Runtime/LocalProgressStore.cs) (`188`), `JsonlLocalTelemetrySink` (`348`), `FpsTracker` (`136`), `BibleThemeAssets` (`73`), `Camera/` (`IsometricCameraRig` `350`), `Combat/` (`8` arq. / `4.813` L: [Era1RunManager.cs](../../Assets/Scripts/Runtime/Combat/Era1RunManager.cs), [HeroCombatController.cs](../../Assets/Scripts/Runtime/Combat/HeroCombatController.cs), [PrimitiveEnemyController.cs](../../Assets/Scripts/Runtime/Combat/PrimitiveEnemyController.cs), `GeneratorTowerBehaviour`, `CombatProjectile`, [CombatVfxPool.cs](../../Assets/Scripts/Runtime/Combat/CombatVfxPool.cs), `TemporalAnchorHealth`, `WorldHealthBar`), `Diagnostics/` (`4` arq. / `1.981` L), `Input/` (`4` arq. / `559` L), `Player/` (`GreyTestController` `260`), `UI/` (`7` arq. / `5.641` L: [CorridorHudController.cs](../../Assets/Scripts/Runtime/UI/CorridorHudController.cs), [MainMenuController.cs](../../Assets/Scripts/Runtime/UI/MainMenuController.cs), [BibleUiFactory.cs](../../Assets/Scripts/Runtime/UI/BibleUiFactory.cs), `RunResultModalController`, `DraftModalController`, etc.), `World/` (`4` arq. / `334` L) |
| `ChronoCoalition.Editor` | `4` | `7.726` | [ChronoProjectSetup.cs](../../Assets/Scripts/Editor/ChronoProjectSetup.cs) (`5.032`), [ChronoMeshFactory.cs](../../Assets/Scripts/Editor/ChronoMeshFactory.cs) (`2.239`), [ChronoModelImportPipeline.cs](../../Assets/Scripts/Editor/ChronoModelImportPipeline.cs) (`343`), [ChronoBuildTools.cs](../../Assets/Scripts/Editor/ChronoBuildTools.cs) (`112`) |
| `ChronoCoalition.Tests.EditMode` | `11` | `2.112` | **`57/57 Passed`** (`6,10 s`) — catálogo/mapa, movimento, câmera, vida, ondas, cabo de guerra, draft, simulador Antes/Depois, telemetria, save local e specs Fase 3 |
| `ChronoCoalition.Tests.PlayMode` | `3` | `1.066` | **`23/23 Passed`** (`11,01 s`) — loop completo Era 1, draft simultâneo, telegraph/cancelamento, câmera no gargalo, graça pós-draft, input teclado/toque, `SettingsStore` e save local |
| `TutorialInfo` *(resíduo URP)* | `2` | `210` | `Readme.cs` (`19`), `ReadmeEditor.cs` (`191`) |

### 1.3 Assets em `Assets/`

- **Shaders (`29` no total):** **`6` HLSL customizados do jogo** (`ChronoBaseIslandGround` `528` L, `ChronoEra1Ground` `471` L, `ChronoMossyRock` `254` L, `ChronoPortalVortex` `194` L, `ChronoStylizedFire` `184` L, `ChronoCrystalWater` `183` L) + `23` shaders/shadergraphs do TextMesh Pro (inclui `TMP_SDF-HDRP LIT/UNLIT` não usados em URP).
- **Malhas / materiais / prefabs / texturas:** **`36`** mesh `.asset` procedurais em `Assets/Art/Meshes/`, **`93`** `.mat`, **`11`** `.prefab` (`BaseStation`, `BuildSlot`, `Enemy_Clubman`, `Enemy_Slinger`, `GateZero`, `GeneratorTower_Bonfire`, `GreyTestCharacter`, `Projectile_PsychicPulse`, `Projectile_SlingStone`, `ShelterPocket`, `TemporalAnchor`), **`37`** `.png` (maiores: `key-art-02a-1080p.png` `3,47 MB`, `logo-v3-04-clean.png` `1,59 MB`, `tex_riverbed_pebbles.png` `1,12 MB`, `tex_era1_grass.png` `0,92 MB`).
- **Config / `ScriptableObject`:** `1` asset de tema ([BibleThemeAssets.asset](../../Assets/Resources/BibleThemeAssets.asset)), `2` perfis URP (`Profile_CoalitionBase.asset`, `Profile_Era01.asset`), `2` fontes SDF (`Bahnschrift`, `SegoeUI`) e `Mobile_RPAsset` / `PC_RPAsset`. **Zero `ScriptableObject` de balanceamento/cartas/ondas.**
- **Ausências totais:** **`0` modelos 3D** (`.fbx`/`.glb`/`.gltf`/`.obj`), **`0` arquivos de áudio** (`.wav`/`.ogg`/`.mp3`/`.mixer`), **`0` Animators/clips** (`.controller`/`.anim`), **`0` telas `UI Toolkit` do jogo** (`.uxml`/`.uss` existem apenas em `TutorialInfo/`).

### 1.4 Subsistemas Ativos (Loop, Draft, Save, Telemetria e UI)

| Subsistema | Estado real hoje |
|---|---|
| **Loop Era 1** (`Era1RunManager`) | Fluxo `MainMenu → CoalitionBase → Portão Zero → Era01_Primitiva → Vitória/Derrota/Recuo → Base`. Torres `T1 (450 HP)`, `T2 (750 HP)`, `T3 (1100 HP)` destrutíveis, inimigos `Clubman (50 HP)` e `Slinger (35 HP)` com pool, telegraph laranja/âmbar cancelável por `[Q]`, `CombatVfxPool` zero-GC (`32` anéis / `128` fagulhas), câmera adaptativa no gargalo (`109..166 m`) e fila `_pendingDrafts`. |
| **Draft 1-de-3** (`DraftSystem` + `DraftPowerCatalog` + `DraftBalanceSimulator`) | `8` cartas gratuitas ligadas às `6` raças (`disparo_duplo = 0.75`, `mira_orbital = 1.15`), escolha aberta ao cair `T1` e `T2`, graça pós-draft `1,8 s`, simulador determinístico (`12` perfis + Monte Carlo `240` seeds) em [balanceamento-draft-a13-provisorio.md](./fase-2/balanceamento-draft-a13-provisorio.md). |
| **Save local mínimo** (`LocalProgressStore` → `progress.json`) | Persistência local offline (sem conta/nuvem/monetização/PII), com `SetTransientMode(true)` durante capturas automatizadas; lida pelo badge de desbloqueio em `MainMenuController`. **Não possui tela de histórico/estatísticas para o jogador.** |
| **Telemetria local** (`TelemetryEmitter` + `JsonlLocalTelemetrySink` + `TelemetryAllowlist`) | Offline, opt-out imediato, rotação de ID anônimo, exportação/exclusão de `.jsonl` em Configurações. Allowlist de `19` eventos + filtro anti-PII reforçado (caminhos de usuário com `/` ou `\`, `Bearer`/`AIza`/`sk-`/`ghp_`, MAC). |
| **UI e Configurações** (`BibleUiFactory` + modais) | **`100% uGUI`** (`Canvas` + `TextMeshProUGUI`). Menu Inicial, Personagens (`6` cartas com retratos oficiais 2D, apenas Grey jogável), Configurações (qualidade URP, sliders de áudio, joystick, escala HUD, daltonismo, flash reduzido, privacidade), Arquivo (`3` Atos), HUD de corredor, Draft modal, Resultado e modais simples de texto para estações da Base. |

### 1.5 Builds Smoke (`Builds/`, ignorados pelo Git)

| Plataforma | Artefato | Tamanho / arquivos | Marco / observação |
|---|---|---:|---|
| **Windows Standalone Mono** | [ChronoCoalition.exe](../../Builds/Windows/ChronoCoalition.exe) | **`126,65 MB`** (`132.802.657 B`, `221` arq.) | **Onda A13** (`23/12 07:51:27`, `WIN_EXIT=0`, `0` shader warnings) |
| **Android APK Smoke** | [ChronoCoalition-smoke.apk](../../Builds/Android/ChronoCoalition-smoke.apk) | **`67,44 MB`** (`70.716.143 B`, `1` arq.) | **Onda A11** (`23/12 07:01:14`, `IL2CPP ARM64 ASTC Development` — **defasado frente à A13**) |

### 1.6 Stack, Pacotes, Skills, MCP e Documentação

- **Engine / CLI / Pipeline:** Unity `6000.7.1f1` (URP `17.7.0`), Unity CLI `1.0.0-beta.5`, `com.unity.pipeline 1.2.0` (`get_hierarchy EXIT=0`), Git LFS `3.8.1` (`Force Text` `m_SerializationMode=2`, `Visible Meta Files`), `QualitySettings`: `Mobile` (`renderScale=0.8`, `MSAA=1`, sombras `1024 / 45 m / 1 cascata`, `SRP Batcher=1`, `HDR=1`) e `PC` (`renderScale=1`, `MSAA=4`, sombras `2048 / 70 m / 2 cascatas`, `SRP Batcher=1`, `HDR=1`).
- **Mobile `ProjectSettings`:** `companyName/productName = Chrono Coalition`, `bundleVersion = 0.2.0-fase2`, `Android: com.chronocoalition.game`, `minSdk = 26`, `ARM64` (`IL2CPP`), Landscape travado. *(Atenção: `Standalone` ainda está `com.Unity-Technologies.URP-Blank`.)*
- **MCPs & Plugins:** plugin oficial `unity 0.1.12-beta` (`using-unity`, `38` refs), único MCP Unity `"unity"` (`Ask`), plugin `meshy 0.1.0` (`https://mcp.meshy.ai/mcp`, `0` gastos).
- **Pacotes em [manifest.json](../../Packages/manifest.json) (`10` extras pinados):** `primetween 1.5.3`, `addressables 4.2.0`, `ai.navigation 2.0.17`, `cinemachine 6.7.0`, `memoryprofiler 1.2.1`, `profile-analyzer 1.5.0`, `pipeline 1.2.0`, `probuilder 6.1.4`, `recorder 5.1.8`, `shadergraph 17.7.0`, `test-framework 1.9.0` (+ `ugui 2.7.0`, `inputsystem 6.7.0`, `urp 17.7.0`).
- **Skills locais (`.agents/skills/` — `25`):** `build-release`, `codebase-design`, `code-review`, `diagnosing-bugs`, `domain-modeling`, `draft-balance`, `grilling`, `grill-with-docs`, `handoff`, `meshy-hero-pipeline`, `mobile-perf-gate`, `prototype`, `screenshot-review`, `tdd`, `to-questionnaire`, `to-spec`, `to-tickets`, `unity-animation`, `unity-build-pipeline`, `unity-build-size`, `unity-csharp-scripting`, `unity-input-system`, `unity-navmesh`, `unity-physics`, `unity-scriptableobjects`. Manifesto em [skills-manifest.md](../agents/skills-manifest.md).
- **Documentação (`docs/`):** `design-pack/` (`59` arq.), `arte/` (`399` arq.), `entregas/` (`43` arq. antes deste dossiê), `tickets/` (`10` arq. `01..10`), `specs/` (`5` arq.), `agents/` (`2` arq.), `adr/` (`0` ADRs reais — só `.gitkeep`), `handoffs/` (`0` handoffs reais — só `.gitkeep`).

---

## 2. O Que Ficou BOM *(com prova clicável)*

1. **Identidade 2D e UI alinhadas à Bíblia v3.4:** [01-menu-inicial.png](./fase-0-1/01-menu-inicial.png) exibe a logo oficial [logo-v3-04.png](../arte/logo-v3/principais/logo-v3-04.png) centralizada sem cobrir o Reptiliano, key art com as 6 naves e heróis oficiais e botões obsidiana/ouro; [02-menu-personagens.png](./fase-0-1/02-menu-personagens.png) traz os 6 recortes oficiais (`12h→10h`), Mantis como `Enxame · MULTIPLICAR`, atributos `0–10` e zero `FRAG.` ou texto técnico; [03-menu-configuracoes.png](./fase-0-1/03-menu-configuracoes.png) inclui prévia **Cor vs. P&B** das 6 gemas e controles completos de privacidade.
2. **Loop jogável ponta a ponta + Game Feel A13 claramente visível:** [01-combate-era1.png](./fase-2/01-combate-era1.png) mostra anéis de telegraph laranja nos `Clubman`, anel ciano da `Onda de Repulsão [Q]`, `2` projéteis `Pulso Psíquico` em voo, `T1` 100% livre e fogueira da caverna leste limpa (anel de pedras quentes sem disco verde); [02-draft-1-de-3.png](./fase-2/02-draft-1-de-3.png), [03-vitoria-era1.png](./fase-2/03-vitoria-era1.png) e [04-derrota-era1.png](./fase-2/04-derrota-era1.png) validam o ciclo completo; vídeos [video-fase1-esqueleto-jogavel.mp4](./fase-0-1/video-fase1-esqueleto-jogavel.mp4) (`11,44 MB`, `30,30 s`) e [video-fase2-loop-jogavel.mp4](./fase-2/video-fase2-loop-jogavel.mp4) (`9,07 MB`, `17,73 s`, `532` fr) provam movimento contínuo e câmera adaptativa no gargalo.
3. **Arquitetura `Core` pura + suíte automatizada verde:** `57/57 Passed` em EditMode ([fase-0-1/editmode_results.xml](./fase-0-1/editmode_results.xml) e [fase-2/editmode_results.xml](./fase-2/editmode_results.xml), `6,10 s`) e `23/23 Passed` em PlayMode ([playmode_results.xml](./fase-2/playmode_results.xml), `11,01 s`), todos sanitizados (`OUTPUTS=0`, `PII=0`).
4. **Balanceamento simulado determinístico e honesto:** [balanceamento-draft-a13-provisorio.md](./fase-2/balanceamento-draft-a13-provisorio.md) eliminou a carta morta (`DeadCount: 1 → 0`), derrubou dominância total (`3 → 2`, `TTK: 2 → 1`), reduziu amplitude de `PowerIndex` (`0,571 → 0,510`) e documentou com transparência o efeito de média móvel em `pulso_ecoante`/`cadencia_astral` e a sobrevivência `+23,0%` de `couraca_ambar`.
5. **Telemetria local blindada e com paridade exata:** [fase-0-1/telemetria-amostra.jsonl](./fase-0-1/telemetria-amostra.jsonl) (`5 == 5`: `retreat_triggered=1`, `run_ended=1`, `run_started=1`, `session_ended=1`, `session_started=1`) e [fase-2/telemetria-amostra.jsonl](./fase-2/telemetria-amostra.jsonl) (`36 == 36`: `draft_offered=2`, `draft_picked=2`, `player_damaged=11`, `run_ended=2`, `run_started=2`, `session_ended=1`, `session_started=1`, `tower_destroyed=3`, `wave_spawned=12`), `dropped=0` e `PII=0`.
6. **Layout multi-aspecto sem cortes e ganho de memória:** `8/8` capturas mobile em `20:9` ([metrics](./fase-2/qa-mobile-20x9/metrics.json), [02-combate](./fase-2/qa-mobile-20x9/02-era1-combate-mobile-hud.png)) e `4:3` ([metrics](./fase-2/qa-mobile-4x3/metrics.json), [01-base](./fase-2/qa-mobile-4x3/01-base-mobile-hud.png)) com pills `60 FPS`, `gen0=0`, `0` sobreposições; em `1280×720` Fase 2 ([metrics](./fase-2/metrics.json)), a memória reservada da Era 1 caiu de `802,44 MB` para **`544,38 MB`**.
7. **Preparação de Fase 3 disciplinada (`0` gastos):** [orcamento-prompts-fase-3-provisorio.md](./fase-3-preparacao/orcamento-prompts-fase-3-provisorio.md), [preparacao-fase-3-meshy-provisoria.md](../specs/preparacao-fase-3-meshy-provisoria.md) e [pipeline-dryrun-report.json](./fase-3-preparacao/pipeline-dryrun-report.json) (`6/6` invariantes + `LFS_OK=True`, `0` resíduos) prontos antes de gastar 1 crédito Meshy.
8. **Configurações de acessibilidade/escala reais:** `HudScale` (`13` refs em `SettingsStore`, `CorridorHudController`, `MainMenuController`) e `ReducedFlash` (`12` refs em `SettingsStore`, `IsometricCameraRig`, `CombatVfxPool`, `PrimitiveEnemyController`, `MainMenuController`) estão realmente conectados ao runtime.

---

## 3. O Que Está RUIM ou Abaixo da Bíblia v3.4 *(item a item, 6 eixos)*

### 3.1 Visual *(vs. Bíblia v3.4)*
- **Distância crítica 3D vs. arte 2D:** `0` modelos 3D importados e `0` Animators. Grey, inimigos (`Clava`, `Estilingue`), `Uga`, torres `T1–T3`, árvores, rochas e paliçadas seguem low-poly/geométricos procedurais muito abaixo do padrão MOBA das artes de referência ([comparacao-01](./fase-0-1/comparacoes/comparacao-01-base-biblia-vs-unity.png) .. [comparacao-04](./fase-0-1/comparacoes/comparacao-04-era1-gargalo-arena-biblia-vs-unity.png)).
- **Base (`comparacao-01`):** vale contínuo jogável difere da ilha flutuante cortada da `03b`; `Ranking / Arquivo` (tablet) e `Boneco de Treino` (holograma) são placeholders simplificados; rótulos distantes ficam pequenos na câmera geral.
- **Era 1 (`comparacao-02..04`):** corredor mais linear que os panoramas `01`/`01b`; desnível real de `+1,5 m` visualmente baixo perto da escarpa ilustrada; `EventZone` (`Z=65..105`) vazia em props; linha horizontal sutil ao sul de `RP1` e vinco escuro discreto perto de `T2`.
- **Artefatos de combate pós-A13:** em [01-combate-era1.png](./fase-2/01-combate-era1.png), vários `Clubman` empilham-se muito próximos ao Grey durante wind-up simultâneo; no frame `mp4_f3` (`10,99 s`) do [MP4 Fase 2](./fase-2/video-fase2-loop-jogavel.mp4), a placa `T1 · GRANDE FOGUEIRA` ainda aparece sobre os troncos apagados enquanto o Grey atravessa atrás dela; cartas do Draft ([02-draft-1-de-3.png](./fase-2/02-draft-1-de-3.png)) são apenas tipográficas (sem ilustração por carta).

### 3.2 Gameplay
- **Jogo 100% mudo:** **`0` arquivos de áudio**, **`0` `AudioSource`**, **`0` `AudioClip`** e **`0` `AudioMixer`** — impacto zero de som em tiro, hit, repulsão, queda de torre ou draft.
- **Construção em `C1–C8` inexistente:** slots são apenas discos decorativos (`0` implementação da `Torre de Estase` do [ticket 07](../tickets/07-construcao-colocavel-torre-estase.md)).
- **Evento anti-repetição ausente:** **`0` referências** a `Mamute` / `Mammoth` em `Assets/Scripts/` (`EventZone Z=65..105` sem evento de partida).
- **Chefe `Uga` não é jogável:** apenas prop estático na arena que é desativado quando `T3` cai (`Era1RunManager.cs`), sem IA, ataques ou barra de chefe. `Xamã` também ausente.
- **Estações da Base são só modais de texto:** `HandleStationInteracted` em [CorridorHudController.cs](../../Assets/Scripts/Runtime/UI/CorridorHudController.cs) abre `_stationModal` com título/subtítulo estáticos — sem Bancada de Armas/equipamento ([ticket 06](../tickets/06-retorno-ancora-armas-persistentes.md)), sem troca de herói (`1` de `6` jogável), sem ranking e sem dano no Boneco de Treino.
- **Sem `NavMesh`:** `0` referências a `NavMesh` em `Assets/Scripts/`; inimigos usam steering linear direto (risco de empilhamento/obstáculos em mapas futuros).
- **Zero playtest humano real e curva `T3` agressiva:** [ticket 10](../tickets/10-playtest-decisao-go-no-go.md) não foi executado; no simulador, `no_cards` tem **`0%` WR** porque `T3` spawna `42,3 HP/s > 38,5 DPS` base, deixando `pulso_ecoante` e `cadencia_astral` como únicos *T3-breakers* solo.

### 3.3 Código / Arquitetura
- **Violação da Regra #4 ([AGENTS.md](../../AGENTS.md)):** **`0` linhas** de `UI Toolkit` (`UnityEngine.UIElements` / `UIDocument` / `.uxml` / `.uss` do jogo) contra **`5.641` linhas** em `uGUI` (`Assets/Scripts/Runtime/UI/`).
- **Violação da metodologia `draft-balance`:** **`0` `ScriptableObject` de balanceamento** (os únicos `ScriptableObject`s no código são `BibleThemeAssets` e o setup de perfis URP); constantes ficam hardcoded e duplicadas entre runtime e [DraftBalanceSimulator.cs](../../Assets/Scripts/Core/Combat/DraftBalanceSimulator.cs).
- **Arquivos monolíticos ("God files"):** os **7 maiores arquivos somam `14.445` de `31.672` linhas (`45,6%` de todo o código)**: `ChronoProjectSetup.cs` (`5.032` L), `ChronoMeshFactory.cs` (`2.239` L), `CorridorHudController.cs` (`1.821` L), `MainMenuController.cs` (`1.737` L), `DraftBalanceSimulator.cs` (`1.593` L), `PrimitiveEnemyController.cs` (`1.030` L) e `Era1RunManager.cs` (`993` L).
- **6 pacotes instalados e ociosos (`0` referências em `Assets/Scripts/`):** `Cinemachine`, `AI Navigation`, `Addressables`, `PrimeTween`, `ProBuilder` e `Recorder`.
- **Resíduos de template URP:** `SampleScene.unity`, `SampleSceneProfile.asset`, `Readme.asset`, pasta `Assets/TutorialInfo/` (inclui `3` `.uss` e `2` `.cs`), `TMP_SDF-HDRP LIT/UNLIT` e `applicationIdentifier.Standalone = com.Unity-Technologies.URP-Blank`.
- **Documentação arquitetural vazia:** `0` ADRs em [docs/adr/](../adr/) e `0` handoffs em [docs/handoffs/](../handoffs/).

### 3.4 Performance Mobile
- **Cegueira em hardware real:** **`0` execuções em smartphone Android físico**. Todas as medições de FPS/memória vêm do PC (`Intel Arc A350M`).
- **APK smoke defasado e inchado:** [ChronoCoalition-smoke.apk](../../Builds/Android/ChronoCoalition-smoke.apk) é da **Onda A11** (não contém A12/A13) e já pesa **`67,44 MB`** (`Development`) **sem nenhum áudio e sem nenhum modelo 3D** — agravado por texturas grandes (`key-art-02a` `3,47 MB`, `logo-v3-04-clean` `1,59 MB`, `tex_riverbed_pebbles` `1,12 MB`), pacotes não usados e shadergraphs HDRP do TMP.
- **HDR ligado no Mobile:** `Mobile_RPAsset.m_SupportsHDR = 1` (aumenta custo de banda de memória em GPUs mobile).
- **Shaders e métricas no limite:** `ChronoBaseIslandGround.shader` (`528` L) e `ChronoEra1Ground.shader` (`471` L) não foram perfilados em Mali/Adreno; `p95` no PC em `1280×720` (`16,82–16,85 ms`) e `4:3` Era 1 (`16,95 ms`) está levemente acima da meta literal `<= 16,7 ms` do `mobile-perf-gate`; alocação `390–451 MB` no PC e `gc_gen0_delta = 1` residual em Era 1 Fase 2.

### 3.5 UI / UX
- **Controles sem efeito real em Configurações ([03-menu-configuracoes.png](./fase-0-1/03-menu-configuracoes.png)):** sliders `Música` (`MusicVolume`) e `Efeitos (SFX)` (`SfxVolume`) existem e salvam em `PlayerPrefs`, mas **`0` áudio existe** para eles controlarem; `ColorblindReinforcement` também só aparece em `SettingsStore` e `MainMenuController` (sem alteração dinâmica no HUD de combate, embora as 6 gemas já tenham forma própria).
- **Dicas de teclado vazando em aspecto mobile:** [qa-mobile-20x9/02-era1-combate-mobile-hud.png](./fase-2/qa-mobile-20x9/02-era1-combate-mobile-hud.png) e [qa-mobile-4x3/01-base-mobile-hud.png](./fase-2/qa-mobile-4x3/01-base-mobile-hud.png) continuam exibindo `[Q]`, `[B]`, `[ESC]` e `[E]` nos botões mesmo com joystick virtual ativo.
- **Save local invisível:** `progress.json` grava histórico/runs, mas não há tela ou painel onde o jogador visualize seu progresso.
- **Detalhe em `05` da Fase 1:** em [05-base-com-joystick-mobile.png](./fase-0-1/05-base-com-joystick-mobile.png) (captura mais antiga pré-A11), `INTERAGIR [E]` voltou a aparecer na A11/A13 (`qa-mobile-4x3/01`), mas a placa distante de estações ainda compete com o enquadramento próximo da Âncora.

### 3.6 Processo
- **Árvore Git sem checkpoint:** **`69` itens locais não commitados** desde `2b317a9` (risco real de perda/regressão).
- **Sequência longa antes do portão humano:** 11 ondas autônomas (`A3–A13`) refinaram geometria procedural pré-Meshy sem o Felipe aprovar os portões `D1`/`D2` nem validar no celular.
- **Drift entre relatórios históricos:** documentos antigos em `docs/entregas/fase-0-1/` preservam métricas superadas ([relatorio-fase-0-e-1-provisorio.md](./fase-0-1/relatorio-fase-0-e-1-provisorio.md) cita `24/24` e `116,03 MB`; [relatorio-stack-unity-agente.md](./fase-0-1/relatorio-stack-unity-agente.md) cita `48,25 MB`), exigindo sempre checar a data da coleta no topo de cada arquivo.

---

## 4. Riscos e Dívidas Consolidadas

| # | Risco / Dívida | Severidade | Impacto concreto | Situação atual |
|:-:|---|:---:|---|---|
| **1** | **Portões abertos (`D1`/`D2`) + `69` itens sem commit desde `2b317a9`** | **ALTA** | Perda de trabalho ou retrabalho por falta de checkpoint e direção confirmada | `HEAD=2b317a9`, `69` entradas locais |
| **2** | **Saldo Meshy (`-900` créd.) + prazo `12/01/2027` + expiração de `3` dias da API** | **ALTA** | API mostra `1.891` vs `2.791` no painel web (`22/12`); renovação `R$ 216/mês` e possível vencimento de `1.691` créd. | `0` gastos; aguarda extrato web (`D5`) |
| **3** | **Cegueira mobile real (`0` runs em celular físico + APK A11 `67,44 MB` + `HDR=1`)** | **ALTA** | Risco de FPS baixo, aquecimento ou APK acima do limite ao entrar áudio e 3D | Só medido em PC `Intel Arc A350M` |
| **4** | **`uGUI` (`5.641` L) vs. `UI Toolkit` (`0` L — Regra #4)** | **MÉDIA** | Dívida técnica crescente e conflito direto com `AGENTS.md` | Aguardando decisão `D3` |
| **5** | **Lacunas do core loop (`AUDIO=0`, `C1–C8`, Mamutes, `Uga`, Bancada de Armas)** | **ALTA** | Sensação de protótipo incompleto mesmo com combate funcional | Pendente pós-decisão |
| **6** | **6 reconciliações cartográficas e de cânone (`mapa-00`/`mapa-01`)** | **MÉDIA** | Base `Z=-36` vs `-24`, Mantis `Enxame` vs `Assassino`, `14 m` vs `28 m`, offsets `C1–C8`, câmera `47°` vs `52°`, Arena `Z=183` + Era 3 | Listadas em [relatorio-fase-0-e-1-provisorio.md](./fase-0-1/relatorio-fase-0-e-1-provisorio.md#L151); aguarda `D7` |
| **7** | **Monolitos + `0` `ScriptableObject` de balanceamento + `6` pacotes ociosos + `0` ADRs** | **MÉDIA** | Custo alto de manutenção/iteração quando entrarem Eras 2–10 e mais 5 heróis | `45,6%` do código em 7 arquivos |
| **8** | **Monetização / `FRAG.` / rotação semanal fora da UI** | **BAIXA** *(agora)* | Sem impacto técnico no protótipo, mas trava economia da Base/loja até alinhamento com Pablo Diego | `0` preços na UI (`D6`) |

---

## 5. O Que Precisa Melhorar *(ordem de prioridade e impacto — NADA em execução)*

### 5.1 Depende de Decisão do Felipe *(bloqueado até aprovação explícita)*

| Prio | ID | Decisão | Impacto / o que destrava | Custo / risco |
|:-:|---|---|---|
| **P0** | **`D8`** | **Checkpoint Git (`commit`/`push`)** + checar card `Ask` do MCP `"unity"` | Salva todo o trabalho local (`69` itens) no GitHub antes de qualquer mudança | `0` créd. |
| **P0** | **`D5`** | **Extrato web Meshy (`-900` créd., `12/01/2027`, `R$ 216/mês`)** | Confirma orçamento líquido real e evita expiração ou renovação indesejada | `0` créd. |
| **P0** | **`D1` / `D2`** | **Avaliação dos Portões Visual (Base/Era 1) e Fase 2 (A13)** | Fecha oficialmente a linha de base pré-Meshy ou aponta ajustes obrigatórios | `0` créd. |
| **P1** | **`D3`** | **`uGUI` temporário vs. migração já para `UI Toolkit`** | Encerra conflito com a Regra #4 antes de construir novas telas (armas/ranking/loja) | `0` créd. (`~1–2` sprints se migrar já) |
| **P1** | **`D7`** | **Ratificar as 6 reconciliações cartográficas (`mapa-00`/`mapa-01`)** | Libera `NavMesh` bake e atualiza pranchas sem retrabalho de cena | `0` créd. |
| **P1** | **`D4`** | **Aprovar ou não o piloto único `P1 — Grey` no Meshy** | Primeira prova real de salto 3D contra a Bíblia v3.4 (`.fbx` baixado na mesma sessão!) | **`50–88` créd.** no piloto |
| **P2** | **`D6`** | **Monetização / `FRAG.` / rotação semanal (com Pablo)** | Define economia real da Bancada de Armas e desbloqueio de raças | `0` créd. *(manter fora até lá)* |

### 5.2 Não Depende de Decisão do Felipe *(backlog técnico futuro — ZERO execução agora)*

| Prio | Frente | Ação recomendada (após liberação) | Impacto |
|:-:|---|---|---|
| **P0** | **Áudio mínimo** | Criar `AudioSource` / mixer básico com SFX (Pulso, hit, `[Q]`, queda de torre, Draft, Vitória/Derrota) e ligar `MasterVolume`/`MusicVolume`/`SfxVolume` já existentes na UI | Enorme salto de *game feel* |
| **P0** | **Validação Android real** | Regerar `ChronoCoalition-smoke.apk` pós-A13, testar em celular Android real e rodar `Profile Analyzer` + `Memory Profiler` (desligar `HDR` no `Mobile_RPAsset` se pesado) | Elimina cegueira mobile |
| **P1** | **Pilares faltantes da Era 1** | `NavMesh` bake, construção em `C1–C8` (`Torre de Estase`), evento anti-repetição `Mamutes` (`Z=65..105`), combate real do chefe `Uga` e Bancada de Armas básica | Fecha o loop completo dos tickets `01–10` |
| **P2** | **Higiene arquitetural** | Fatiar `ChronoProjectSetup.cs`, extrair balanceamento para `ScriptableObject`, remover `SampleScene`/`TutorialInfo`/`TMP_SDF-HDRP*`, corrigir `Standalone appId`, criar primeiros ADRs em `docs/adr/`, exibir stats de `progress.json`, ocultar placa de torre destruída e esconder `[Q]/[B]/[ESC]` no touch | Reduz dívida e tamanho do APK |
| **P3** | **Pacotes & relatórios antigos** | Decidir uso ou remoção dos `6` pacotes ociosos (`Cinemachine`, `Addressables`, `PrimeTween`, `ProBuilder`, `Recorder`, `AI Navigation` se não assar NavMesh) e marcar relatórios pré-A13 como históricos congelados | Limpeza e clareza |

---

## 6. Recomendação de Próximo Passo Único

> **Fazer uma única sessão curta de decisão com o Felipe (`D8 → D5 → D1/D2/D3/D7`) antes de escrever qualquer nova linha de código ou gastar qualquer crédito:**
> 1. Autorizar **1 checkpoint Git (`commit`/`push`)** protegendo as `69` alterações locais desde `2b317a9` (`D8`).
> 2. Conferir o **extrato web do Meshy** (`-900` créd. e prazo **`12/01/2027`**, `D5`).
> 3. Escolher **uma única trilha imediata** após `D1/D2/D3/D7`: **ou** rodar o **piloto isolado `P1 — Grey` (`50–88` créd.)** para aproveitar créditos antes de `12/01/2027` e validar o padrão 3D real, **ou** executar primeiro o **fechamento jogável sem gasto** (áudio mínimo + `C1–C8`/Mamutes/`Uga` + APK atualizado testado em celular Android real).

---

**Evolução pausada conforme `[Felipe 07:38 -03]`. Nenhum próximo passo foi enfileirado ou iniciado. Aguardando decisão do Felipe.**

*Links principais de apoio:* [resumo-noite-2026-12-23-provisorio.md](./resumo-noite-2026-12-23-provisorio.md) · [relatorio-fase-2-provisorio.md](./fase-2/relatorio-fase-2-provisorio.md) · [balanceamento-draft-a13-provisorio.md](./fase-2/balanceamento-draft-a13-provisorio.md) · [relatorio-visual-era1-base-provisorio.md](./fase-0-1/relatorio-visual-era1-base-provisorio.md) · [relatorio-stack-unity-agente.md](./fase-0-1/relatorio-stack-unity-agente.md) · [orcamento-prompts-fase-3-provisorio.md](./fase-3-preparacao/orcamento-prompts-fase-3-provisorio.md) · [preparacao-fase-3-meshy-provisoria.md](../specs/preparacao-fase-3-meshy-provisoria.md).
