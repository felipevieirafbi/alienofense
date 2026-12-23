---
name: build-release
description: Procedimento padrão de compilação, testes, smoke builds (Windows e Android APK/AAB), telemetria e higiene Git LFS/Force Text para CHRONO COALITION. Nunca faz commit, push ou publicação sem aprovação explícita do Felipe.
---

# Build, Smoke Tests e Higiene de Release (`CHRONO COALITION`)

## Regras invioláveis
1. **Um editor / um dono:** **batchmode falha se o Unity Editor estiver aberto** (lock em `Temp/UnityLockfile`). Confirmar `Get-Process Unity` vazio antes de rodar `unity test`, `unity build`, `-batchmode` ou smoke tests.
2. **Sem publicação autônoma:** NUNCA rodar `git commit`, `git push`, `git tag`, upload em loja ou publicação externa sem ordem explícita do Felipe.
3. **Zero segredos e zero PII:** nunca incluir keystores, senhas, `.env`, tokens ou caminhos pessoais de usuário em logs, relatórios ou amostras de telemetria (`telemetria-amostra.jsonl`).

## Fluxo de verificação padrão
1. **Higiene Git / Unity:**
   - `EditorSettings.asset`: `m_SerializationMode: 2` (`Force Text`).
   - `VersionControlSettings.asset`: `m_Mode: Visible Meta Files`.
   - `.gitattributes`: YAML/texto fora do LFS (`*.unity`, `*.prefab`, `*.asset`, `*.meta`, `*.shadergraph`, `*.inputactions`, `*.uxml`, `*.uss`); binários no LFS (`*.fbx`, `*.glb`, `*.png`, `*.wav`, `*.mp4`, `*.ttf`).
2. **Compilação limpa:** abrir/resolver pacotes em batchmode com exit code `0` e `0` erros `CS*`.
3. **Testes EditMode (Unity CLI):**
   ```powershell
   unity test C:\AlienOffense --mode EditMode --output docs/entregas/fase-0-1/editmode_results.xml -- -nographics
   ```
   Exigir `result="Passed"` e `failed="0"`.
4. **Build Windows Standalone (smoke):**
   ```powershell
   unity run C:\AlienOffense -- -nographics -executeMethod ChronoCoalition.Editor.ChronoBuildTools.BuildWindowsStandalone
   ```
   Confirmar `Builds/Windows/ChronoCoalition.exe` gerado e sem erros.
5. **Build Android APK (smoke local, sem publicar):**
   ```powershell
   & "E:\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe" -batchmode -nographics -quit -projectPath "C:\AlienOffense" -buildTarget Android -executeMethod ChronoCoalition.Editor.ChronoBuildTools.BuildAndroidSmoke
   ```
   Confirmar `Builds/Android/ChronoCoalition-smoke.apk` (ignorado pelo `.gitignore`), tamanho em MB e restauração do build target para PC quando apropriado.
6. **Telemetria & Relatório:** conferir paridade exata de eventos (`metrics.json == .jsonl`), `0` PII e `BROKEN=0` nos links do relatório da fase. Parar no portão aguardando avaliação do Felipe.
