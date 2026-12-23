# Relatório de Instalação — Stack Unity / Agente (`CHRONO COALITION`)

> **Status:** **`PROVISÓRIO — aguardando avaliação do Felipe antes da Fase 2`**  
> **Data:** 2026-12-23 · **Base de referência:** Bíblia v3.4 (`logo-v3-04.png`, 6 gemas `12h→10h`)  
> **Governança:** **`HEAD` permanece em `2b317a9`**, **0 commits**, **0 push**, **0 publicação**, **0 compras pagas**, **0 créditos Meshy gastos**, **0 PII / segredos expostos**.

---

## 1. Resumo Executivo por Item

| # | Frente | Status | Evidência resumida |
| :---: | :--- | :---: | :--- |
| **1** | **Unity CLI oficial + Pipeline + MCP único** | **OK** *(ressalva menor)* | `unity 1.0.0-beta.5`, `com.unity.pipeline 1.2.0`, MCP único `"unity"` em `mcp_config.json` (legado `unityMCP` removido), `unity status` **`Port 7800 · ready`**, `unity list` listou ferramentas oficiais (`223` linhas visíveis antes de truncamento); `get_hierarchy` deu `503` transitório de startup settlement |
| **2** | **Plugin oficial Unity no Antigravity** | **OK** | `agy plugin install https://github.com/Unity-Technologies/unity-agent-plugin` → **`unity` (`0.1.12-beta`, `enabled`)**, skill `using-unity` (**38 referências**) + regra `AGENTS` |
| **3** | **Android Build Support + SDK/NDK/OpenJDK + Smoke APK** | **OK** | `6000.7.1f1` em `E:` com `AndroidPlayer`, `SDK` (`build-tools 36.0.0`, `cmake 3.22.1`, `cmdline-tools 21.0`, `platform-tools 37.0.1`, `platforms 34/36/37.0`), `NDK r27c` (`27.2.12479018`), `OpenJDK 17.0.21.1+2`; APK smoke **IL2CPP ARM64** gerado (`48,25 MB`) |
| **4** | **Pacotes Unity 6.7 pinados + PrimeTween** | **OK** | **10/10 pacotes** resolvidos em `packages-lock.json` com **`0` erros `CS*`**; zero pacotes proibidos (Netcode, Terrain/Polybrush, LeanTween, UniRx, DOTween, Feel/Odin, VFX Graph, Burst/Jobs explícitos) |
| **5** | **Meshy MCP + Teste compatibilidade Unity `v0.2.5`** | **OK** | MCP hospedado **`https://mcp.meshy.ai/mcp`** ativo e autenticado (`plugin meshy 0.1.0`), saldo **`1891` créditos** (`tier: premium`, `downloads: unlimited`, **`0` gastos**). `meshy-for-unity-0.2.5.unitypackage` importou e compilou limpo na `6000.7.1f1` em projeto descartável (**`0` erros**, `2` warnings `CS0618`) — mantido fora de `C:\AlienOffense` por enquanto |
| **6** | **Skills seletivas Unity + 5 próprias + `AGENTS.md`** | **OK** | **25 skills** em `.agents/skills/` (`12` Tier A + **`8` Unity seletivas** @ `2edd54a` + **`5` próprias em PT-BR**), `skills-manifest.md` e `AGENTS.md` enxuto atualizados |
| **7** | **Git LFS + `.gitattributes` + `.gitignore`** | **OK** | `git-lfs/3.8.1` inicializado (`git lfs install`), `Force Text` (`m_SerializationMode: 2`), `Visible Meta Files`, YAML e `*.shadergraph`/`*.shadersubgraph`/`*.compute`/`*.inputactions`/`*.spriteatlasv2` fora do LFS |

---

## 2. Detalhamento e Evidências

### 2.1 Item 1 — Unity CLI Oficial, Pipeline e MCP Único
- **Versões:** Unity CLI **`1.0.0-beta.5`** (`<USERPROFILE>\AppData\Local\Unity\bin\unity.exe`), **`com.unity.pipeline 1.2.0`** (mais recente confirmada via `unity pipeline list-versions`).
- **Comandos executados:**
  - `unity pipeline install --project-path C:\AlienOffense --non-interactive` → `com.unity.pipeline 1.2.0 C:\AlienOffense true`
  - Backup de `mcp_config.json` salvo no diretório temporário `scratch/` antes da edição (sem exibir tokens/chaves de outros servidores).
  - `unity mcp configure antigravity --project-path C:\AlienOffense --yes` → entrada `"unity"` adicionada (`command: unity`, `args: ["mcp", "--project-path", "C:\\AlienOffense"]`).
  - Entrada legada/terceiros `"unityMCP"` (`http://127.0.0.1:8080/mcp`) **removida**.
  - **Conferência final de unicidade:** único servidor Unity em `mcp_config.json` = **`unity`** (zero Coplay, zero Ivan, zero CoderGamester).
- **Teste somente leitura contra Editor vivo (`6000.7.1f1`):**
  - `unity status` → `Port 7800 | State ready | Project C:\AlienOffense | Version 6000.7.1f1 | PID 26712`
  - `unity pipeline list` → `Pipeline: true | Versão: 1.2.0 | Porta do servidor: 7800 | Servidor acessível: true`
  - `unity list --project-path C:\AlienOffense` → ferramentas oficiais listadas (`223` linhas visíveis na saída capturada antes do truncamento de buffer).
  - `unity command --project-path C:\AlienOffense get_hierarchy` → retornou `503 Service Unavailable: Server Busy` (Editor ainda finalizando settlement de startup após 120 s). O Editor foi encerrado de forma limpa em seguida (`Editor exited=True | Lockfile=False`).
- **Política de segurança MCP:** manter aprovação **`Ask`** no Antigravity; **nunca** auto-aprovar comandos de `eval`, `delete` ou `package`.

### 2.2 Item 2 — Plugin Oficial Unity no Antigravity
- Comando: `agy plugin install https://github.com/Unity-Technologies/unity-agent-plugin`
- `agy plugin list`: **`unity (enabled, 0.1.12-beta)`** (`1 skill: using-unity`, `1 rule: AGENTS`).
- **38 referências oficiais** trazidas em `skills/using-unity/references/` (ex.: `unity-cli`, `unity-pipeline`, `unity-package-management`, `create-ui`, `initialize-ai-navigation`, `urp-postprocessing`, `analyze-profiler-captures`, `project-auditor-fixes`, `instrument-game-telemetry`, `optimize-audio`, `optimize-text-mesh-pro`, `localize-unity-project`, `shader-graph-create-custom-node`, `validate-urp-render-graph-renderer-feature`, `manage-sprite-atlas`, `migrate-birp-to-urp`, `build-live-game`, `implement-in-app-purchases`, etc.).

### 2.3 Item 3 — Android Build Support, SDK/NDK/OpenJDK e Smoke APK
- **Editor:** `E:\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe` (`WindowsStandaloneSupport` + `AndroidPlayer`).
- **Módulos verificados em disco (`E:\Unity\Hub\Editor\6000.7.1f1\Editor\Data\PlaybackEngines\AndroidPlayer\`):**
  - `Android Build Support` (`Apk`, `Bee`, `il2cpp`, `UnityEditor.Android.Extensions.dll`)
  - `SDK\build-tools\36.0.0`, `SDK\cmake\3.22.1`, `SDK\cmdline-tools\21.0`, `SDK\platform-tools` (`37.0.1`), `SDK\platforms\android-34`, `android-36`, `android-37.0`
  - `NDK` (`android-ndk-r27c`, revisão `27.2.12479018`)
  - `OpenJDK` (`17.0.21.1+2`, `OpenJDK\bin\java.exe` presente)
- **Nota honesta sobre contorno técnico na instalação:** a 1ª execução de `unity install-modules` (`1.0.0-beta.5`) baixou todos os arquivos para o cache local (`%APPDATA%\UnityHub\downloads`), mas reportou `Falha ao instalar 2 item(ns)` (`android` e `android-ndk-r27c`). Além disso, o instalador NSIS `UnitySetup-Android-Support-for-Editor-6000.7.1f1.exe` limpa `AndroidPlayer\` antes de extrair. Solução aplicada usando exclusivamente os arquivos oficiais já em cache:
  1. Executado `UnitySetup-Android-Support-for-Editor-6000.7.1f1.exe /S /D=E:\Unity\Hub\Editor\6000.7.1f1` (`exit 0`);
  2. Marcado `android=true` em `E:\Unity\Hub\Editor\6000.7.1f1\modules.json`;
  3. Reinstalados `android-sdk-ndk-tools` e `android-open-jdk-17.0.21.1+2` dentro de `AndroidPlayer\`;
  4. Extraído `android-ndk-r27c-windows.zip` do cache local via `tar -xf` (`exit 0`) para `AndroidPlayer\NDK` e marcado `android-ndk-r27c=true` em `modules.json`.
  - Confirmado via `unity modules list 6000.7.1f1`: **`android`, `android-sdk-ndk-tools` e `android-open-jdk-17.0.21.1+2` todos `Instalado`**.
- **Smoke Build Android (`ChronoBuildTools.BuildAndroidSmoke()`):**
  - Configuração: `com.chronocoalition.game`, **`IL2CPP`**, **`ARM64`**, `Landscape`, `ASTC`, `Development`, `buildAppBundle = false` (APK local, sem publicar e sem keystore de produção).
  - Resultado: **`Build Finished, Result: Success.`** (`Gradle 9.3.1 assembleDebug`, `exit=0`, `1.135,8 s` no 1º build frio compilando Burst + C++ NDK).
  - Saída: `Builds/Android/ChronoCoalition-smoke.apk` — **`50.593.139 bytes` (`48,25 MB`)** *(ignorado pelo `.gitignore` `Builds/` e `*.apk`; o valor `818,78 MB` no log do `BuildSummary` soma os símbolos/artefatos intermediários do Gradle)*.
  - Build target restaurado para `Win64` ao final (`RestoreWin64 exit=0`).

### 2.4 Item 4 — Pacotes Unity 6.7 Pinados (`Packages/manifest.json`)
`scopedRegistries`: `npm` (`https://registry.npmjs.org/`, scope `com.kyrylokuzyk`).

| Pacote | Versão pinada & resolvida (`packages-lock.json`) | Origem | Observação |
| :--- | :---: | :---: | :--- |
| `com.unity.cinemachine` | **`6.7.0`** | `builtin` | Linhagem Cinemachine 3.x unificada no Unity 6.7 (`minimumVersion 6.7.0`) |
| `com.unity.ai.navigation` | **`2.0.17`** | `registry` | `NavMeshSurface` / `NavMeshAgent` |
| `com.unity.addressables` | **`4.2.0`** | `registry` | Streaming sob demanda |
| `com.unity.shadergraph` | **`17.7.0`** | `builtin` | Shaders URP |
| `com.unity.test-framework` | **`1.9.0`** | `builtin` | EditMode / PlayMode NUnit |
| `com.unity.probuilder` | **`6.1.4`** | `registry` | Blockout rápido |
| `com.unity.recorder` | **`5.1.8`** | `registry` | Captura de vídeo/frames |
| `com.unity.performance.profile-analyzer` | **`1.5.0`** | `registry` | Comparação de capturas de Profiler |
| `com.unity.memoryprofiler` | **`1.2.1`** | `registry` | Snapshots de memória mobile |
| `com.kyrylokuzyk.primetween` | **`1.5.3`** | `registry` (npm) | Tween zero-alloc |

- **UI:** **UI Toolkit é primário** para novas telas/HUDs (uGUI apenas world-space).
- **Excluídos propositalmente (zero presença em `manifest.json`):** Netcode, Terrain/Polybrush, LeanTween, UniRx, DOTween, Feel/Odin, VFX Graph, Burst/Jobs explícitos. *(Nota: `com.unity.burst` e `com.unity.collections` aparecem apenas como dependências transitivas internas do URP/Editor em `packages-lock.json`, não instaladas explicitamente.)*

### 2.5 Item 5 — Meshy MCP & Teste do Plugin Unity `v0.2.5`
- **MCP hospedado já instalado e validado em leitura:**
  - Plugin Antigravity: `meshy (enabled, 0.1.0)`, `serverUrl: https://mcp.meshy.ai/mcp` (sem necessidade de nova migração ou senha).
  - Chamadas **somente leitura** (`get_balance`, `get_account`): **`tier: premium`**, **`balance: 1891` créditos**, **`downloads: unlimited`** (`meshy-7` até `8k`, `meshy-n1` `2k`). **Zero créditos gastos** *(e-mail da conta omitido por política anti-PII)*.
- **Teste de compatibilidade do `meshy-for-unity-0.2.5.unitypackage` na `6000.7.1f1` (projeto descartável):**
  - Executado em pasta isolada no `scratch/meshy_compat_test/` (**`C:\AlienOffense\Assets\ai.meshy` = `False`** — não instalado no projeto principal).
  - Resultado: **`Import exit=0`**, **`Compile exit=0`**, **`0` erros `CS*`**, apenas **2 avisos `CS0618`** em `MeshyBridgeWindow.cs` (`linhas 1281 e 1298`: `MaterialGlobalIlluminationFlags.RealtimeEmissive` renomeado para `RealtimeIndirectEmission`).
  - `Library/` descartável removida após o teste.
  - **Recomendação prática:** manter **fallback FBX direto** (`download_model` → `Assets/Art/Models/`) como fluxo padrão da Fase 3 até haver necessidade real da ponte TCP `Meshy > Bridge` (que só ajuda na transferência interativa do navegador).
- **Lembrete crítico de pipeline:** **assets gerados via API do Meshy expiram em 3 dias** — sempre baixar o `.fbx` (e texturas) para dentro de `Assets/Art/Models/` na mesma sessão.

### 2.6 Item 6 — Skills Seletivas, Skills Próprias e `AGENTS.md`
- **25 skills locais em `C:\AlienOffense\.agents\skills\`** (todas com frontmatter YAML válido):
  - **Tier A adaptado (12, `mattpocock/skills`):** `code-review`, `codebase-design`, `diagnosing-bugs`, `domain-modeling`, `grill-with-docs`, `grilling`, `handoff`, `prototype`, `tdd`, `to-questionnaire`, `to-spec`, `to-tickets`.
  - **Unity seletivo (8 de ~82, `gamedev-skills/awesome-gamedev-agent-skills` @ `2edd54a2af7234030770e862b155057df79988be`):** `unity-animation`, `unity-build-pipeline`, `unity-build-size`, `unity-csharp-scripting`, `unity-input-system`, `unity-navmesh`, `unity-physics`, `unity-scriptableobjects`.
  - **Próprias do projeto em PT-BR (5):** `meshy-hero-pipeline`, `draft-balance`, `mobile-perf-gate`, `screenshot-review`, `build-release`.
- **[`docs/agents/skills-manifest.md`](../../agents/skills-manifest.md)** atualizado com o commit exato, as 5 skills próprias e o plugin oficial `unity`.
- **[`AGENTS.md`](../../../AGENTS.md)** enxugado com as 7 regras invioláveis (Bíblia v3.4 manda, portão por fase, um editor/um dono + MCP único `Ask`, UI Toolkit primário, zero Meshy sem aprovação peça a peça + regra dos 3 dias, sem commit/push/gasto sem ordem, PT-BR e zero ativos de terceiros).

### 2.7 Item 7 — Git LFS, `.gitattributes` e `.gitignore`
- `git lfs install` → `Updated Git hooks. Git LFS initialized.` (`git-lfs/3.8.1`, endpoint configurado para o remote `alienofense.git/info/lfs`).
- `ProjectSettings/EditorSettings.asset` → `m_SerializationMode: 2` (**`Force Text`**).
- `ProjectSettings/VersionControlSettings.asset` → `m_Mode: Visible Meta Files`.
- `.gitattributes` atualizado: YAML/texto e arquivos Unity textuais (`*.unity`, `*.prefab`, `*.mat`, `*.asset`, `*.meta`, `*.uxml`, `*.uss`, **`*.shadergraph`**, **`*.shadersubgraph`**, **`*.compute`**, **`*.inputactions`**, **`*.spriteatlasv2`**) explicitamente **fora do LFS**; binários (`*.fbx`, `*.glb`, `*.png`, `*.wav`, `*.mp4`, `*.pdf`, `*.ttf`, etc.) no LFS.
- `.gitignore` confirmado ignorando `Library/`, `Temp/`, `Obj/`, `Build/`, `Builds/`, `Logs/`, `UserSettings/`, `*.apk`, `*.aab`, `*.unitypackage`, `*.csproj`, `*.sln`, `.env*` e `chrono-coalition-design-pack.zip`.

---

## 3. Resumo dos Smoke Tests

| Smoke test | Comando / Método | Resultado |
| :--- | :--- | :---: |
| **Resolução + compilação limpa** | `Unity.exe -batchmode -nographics -quit` | **`exit=0` · `0` erros `CS*`** (10/10 pacotes + `pipeline 1.2.0` resolvidos) |
| **Testes EditMode (`unity test`)** | `unity test C:\AlienOffense --mode EditMode` | **`RESULT=Passed` · `25/25` (`failed=0`, `skipped=0`, `0,127 s`)** |
| **Pipeline CLI read-only** | `unity status` + `unity pipeline list` + `unity list` | **`Port 7800 · ready`**, `Pipeline 1.2.0` acessível, `223` linhas de comandos *(retry de `get_hierarchy` ficou pendente após `503` transitório de startup)* |
| **Build Windows Standalone** | `ChronoBuildTools.BuildWindowsStandalone` | **`exit=0` · `Success` · `119,11 MB` (`124.897.886 B`) · `106,3 s`** |
| **Build Android Smoke APK** | `ChronoBuildTools.BuildAndroidSmoke` (`IL2CPP ARM64`) | **`exit=0` · `Success` · `48,25 MB` (`50.593.139 B`) · `1.135,8 s`** |
| **Restauração target `Win64`** | `Unity.exe -batchmode -nographics -quit -buildTarget Win64` | **`exit=0`** |
| **Plugin Meshy `v0.2.5` (isolado)** | `-importPackage` + `-quit` em `scratch\meshy_compat_test` | **`Import exit=0` · `Compile exit=0` · `0` erros (`2` warnings `CS0618`)** |

---

## 4. Espaço em Disco, Pendências e Riscos Honestos

- **Espaço livre após instalação:** `C:` **`36,14 GB`** livres · `E:` **`218,55 GB`** livres *(o cache `%APPDATA%\UnityHub\downloads` ocupa `~7,7 GB` em `C:`; pode ser limpo futuramente com `unity cache clean` se o Felipe quiser liberar espaço)*.
- **Pendências / ações manuais recomendadas:**
  1. **Recarregar/reiniciar a sessão do Antigravity** para que a nova entrada MCP `"unity"` em `mcp_config.json` (e o plugin oficial `unity` `0.1.12-beta`) sejam carregados na lista ativa de servidores MCP e conferir a política de aprovação **`Ask`**.
  2. **Re-executar 1 teste read-only `get_hierarchy`** com o Editor já assentado (após recarregar o Antigravity) — nesta rodada retornou `503 Server Busy` durante a inicialização e não repetimos para não abrir o Editor de novo sem necessidade.
  3. **Aguardar aprovação do Felipe no Portão da Fase 1** (e decisões das reconciliações da Bíblia v3.4 em [`relatorio-fase-0-e-1-provisorio.md`](./relatorio-fase-0-e-1-provisorio.md)) antes de iniciar a **Fase 2**.
- **Riscos mapeados:**
  - `unity` CLI está em **`1.0.0-beta.5`** e o plugin oficial `unity` em **`0.1.12-beta`**: o `install-modules` apresentou falha ao extrair `android-ndk-r27c` e exigiu contorno manual com o cache oficial.
  - O 1º build Android `IL2CPP ARM64` levou **`~19 min`** (frio, com Burst + NDK); builds incrementais serão bem mais rápidos, mas convém usar `Win64` no dia a dia e reservar Android smoke para fechamento de fase.
  - Assets da API Meshy **expiram em 3 dias**; o saldo consultado foi **`1891` créditos** (diferente dos `2.791` anotados anteriormente no briefing — confirmar no painel Meshy antes da Fase 3, sem gastar nada até aprovação peça a peça).
  - Nenhum commit foi feito (`HEAD=2b317a9`); quando o Felipe aprovar o commit, revisar o `git status` para confirmar que `Builds/` e `chrono-coalition-design-pack.zip` permanecem ignorados e apenas os arquivos esperados entram via LFS/texto.

---

## 5. Adendo de Verificação — `23/12/2026` (Pós-Fase 2, Zero Reinício do Antigravity)

- **Reteste `get_hierarchy` com Editor assentado:** **RESOLVIDO.** Aberto `Editor\Unity.exe` (`PID 27240`), `unity status` atingiu `Port 7800 · ready` em `~20 s`, aguardados `+20 s` de settlement, e `unity command --project-path C:\AlienOffense get_hierarchy` retornou **`EXIT=0` · `Sucesso: true`** na 1ª tentativa (`Main Camera`, `Directional Light` + componentes URP). Editor encerrado de forma limpa (`REMAINING_EDITORS=0`, `LOCK_AFTER_EDITOR=False`, daemon CLI intacto `CLI_DAEMON_COUNT=1`).
- **Política `Ask` do MCP `"unity"` em disco:** `mcp_config.json` mantém apenas `"unity"` (`command: unity`, `args: mcp --project-path C:\AlienOffense`) com `autoApprove: null` e `approvalMode: null` (zero auto-aprovação de `eval`/`delete`/`package`). Conferência visual na UI do Antigravity fica para recarga segura futura.
- **Esclarecimento somente leitura do saldo Meshy (`1.891` vs. `2.791`):** `get_balance` retornou **`1.891` créditos** (`tier: premium`, `downloads: unlimited`) e `list_tasks` registrou **`125` modelos** (último em **`2026-12-14 02:37:53 UTC`**, 8 dias antes desta sessão) e **`0` imagens**, comprovando **`0` gastos do projeto**. A diferença de `-900` créditos frente ao painel web em `22/12` (`2.791`, com `1.691` expirando em `12/01/2027`) está documentada para conferência de extrato web em [orcamento-prompts-fase-3-provisorio.md](../fase-3-preparacao/orcamento-prompts-fase-3-provisorio.md).
- **Dry-run FBX + Git LFS (`0` Meshy):** validado com `BanyanTree.fbx` gratuito em cache (`462.272 B`) copiado para `Assets/Art/Models/_DisposableFbxSmoke/`: `git check-attr` retornou `filter/diff/merge: lfs`, Unity `6000.7.1f1` importou com `EXIT=0` / `0` erros e `.fbx.meta` YAML `Force Text` (`3.138 B`); removido imediatamente (`LEFT_FBX_GLB=0`).
