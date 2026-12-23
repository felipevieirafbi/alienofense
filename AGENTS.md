# AGENTS.md — CHRONO COALITION (`C:\AlienOffense`)

Contexto e design base: `docs/design-pack/briefing-antigravity.md`. Estrutura: `docs/design-pack/`, `docs/specs/`, `docs/tickets/`, `docs/adr/`, `docs/handoffs/`, `docs/agents/`.

## Regras invioláveis do projeto
1. **Bíblia v3.4 manda:** referência visual, de lore e de mapa máxima (`logo-v3-04.png` oficial, 6 gemas `12h→10h` travadas). Desvio precisa ser sinalizado, nunca inventado.
2. **Portão por fase com avaliação do Felipe:** toda entrega sai `PROVISÓRIA` até aprovação explícita antes da próxima fase.
3. **Um editor / um dono:** **batchmode falha se o Unity Editor estiver aberto** (`Temp/UnityLockfile`). Fechar o Editor antes de rodar `unity test`, `unity build` ou `-batchmode`. Manter **apenas 1 MCP Unity oficial** (`unity`, aprovação **`Ask`** — nunca auto-aprovar `eval`/`delete`/`package`).
4. **UI Toolkit é primário** para telas e HUDs novos (`uGUI` apenas world-space). Mobile-first (`URP Mobile_RPAsset`), PC como espelho.
5. **Zero Meshy sem aprovação peça a peça:** consultar saldo antes, apresentar custo em créditos e aguardar OK do Felipe. Assets da API Meshy **expiram em 3 dias** — baixar `.fbx` para `Assets/Art/Models/` na mesma sessão, sempre.
6. **Sem commit, push, publicação, gasto ou envio externo sem ordem explícita do Felipe.** Nunca ler, copiar ou expor `.env`, chaves, senhas, keystores ou PII.
7. Idioma: PT-BR em conversa, docs, ADRs, specs e tickets. Referências de outros jogos: apenas mecânica (zero asset/nome/texto de terceiros).

## Skills em `.agents/skills/` (manifest em `docs/agents/skills-manifest.md`)
- **Processo/Design (Tier A adaptado, `mattpocock/skills`):** `grilling`, `grill-with-docs`, `domain-modeling`, `to-questionnaire`, `to-spec`, `to-tickets`, `tdd`, `diagnosing-bugs`, `code-review`, `prototype`, `handoff`, `codebase-design`.
- **Unity seletivo (`gamedev-skills/awesome-gamedev-agent-skills`):** `unity-animation`, `unity-build-pipeline`, `unity-build-size`, `unity-csharp-scripting`, `unity-input-system`, `unity-navmesh`, `unity-physics`, `unity-scriptableobjects`.
- **Próprias do projeto:** `meshy-hero-pipeline`, `draft-balance`, `mobile-perf-gate`, `screenshot-review`, `build-release`.
- **Plugin oficial Unity (`unity`):** `using-unity` (referências de CLI, Pipeline, UI Toolkit, NavMesh, URP, Profiler).
- Atualização de skills é manual (revisar diff antes de substituir; sem auto-update).
