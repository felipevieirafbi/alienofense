# Manifest — Tier A adaptado (mattpocock/skills)

- Origem: https://github.com/mattpocock/skills
- Commit fixo: `6634aff3416b6cd9cc6ac825ab68349096ff35eb` (19/12/2026), versão 1.3.2
- Licença: MIT (arquivo `LICENSE-mattpocock-skills.txt` neste pacote; manter a atribuição no repo do jogo)
- Preparado em: 21/12/2026, por decisão do Felipe: instalar o Tier A adaptado no repo do jogo quando ele existir
- Skills incluídas (12): grilling, grill-with-docs, domain-modeling, to-questionnaire, to-spec, to-tickets, tdd, diagnosing-bugs, code-review, prototype, handoff e codebase-design (dependência de vocabulário do tdd)
- Fora do pacote: todo o restante do upstream (in-progress, misc, implement/implement-spec, triage, wayfinder etc.), conforme `../avaliacao-mattpocock-skills.md`

## Adaptações aplicadas sobre o upstream
1. Referências a "Skill tool" e a `/setup-matt-pocock-skills` substituídas por caminhos em `.agents/skills/` e configuração no `AGENTS.md` do repo.
2. `to-spec` e `to-tickets`: saída padrão em Markdown local (`docs/specs/`, `docs/tickets/`); tracker externo só com aprovação explícita do Felipe.
3. `handoff`: destino `docs/handoffs/` no repo, em vez de pasta temporária do sistema.
4. `code-review`: dois passes separados; subagentes paralelos apenas se disponíveis e dentro da cota; revisão nunca commita.
5. `prototype`: cena greybox descartável na Unity em vez de HTML/pnpm; captura da decisão sem commit automático.
6. `tdd`: seção local de costuras Unity (EditMode para lógica pura, playtest para sensação/arte).
7. `grill-with-docs`/`grilling`: entrevista e documentos em PT-BR, rodadas enxutas, sem commit/publicação automática.
8. Regra geral registrada no `AGENTS-snippet.md`: nenhuma skill autoriza commit, push, publicação, gasto ou envio externo sem aprovação do Felipe; segredos nunca são lidos nem expostos.

## Checksums (SHA-256) dos arquivos do pacote
| Arquivo | SHA-256 |
|---|---|
| `.agents/skills/code-review/SKILL.md` | `9ed4d28adfac34f9d4855e40a51097fab51edb314e7ceaf8e6d0dc8cfc984eaa` |
| `.agents/skills/code-review/agents/openai.yaml` | `8229ca854e11dc8e6aef2131ee03f31fb1561cf905fab9ccc325180cf3331352` |
| `.agents/skills/codebase-design/DEEPENING.md` | `f3dd099ce99289bd213914d8ee3e2429b78309c3957ca4583f7659551b1d53c1` |
| `.agents/skills/codebase-design/DESIGN-IT-TWICE.md` | `c222ab5a82e0405672eb9062d62496139a08828e45d07fc5f18e4952c10fac1a` |
| `.agents/skills/codebase-design/SKILL.md` | `2c20617f87ec8af6a434859f381b2f061a69b530444e74eb39e78bb016a6d1e2` |
| `.agents/skills/codebase-design/agents/openai.yaml` | `edebc9e4fcfe102114012575eaa9600b9b5fd08c311664f389c36e7bc717740f` |
| `.agents/skills/diagnosing-bugs/SKILL.md` | `849198df88cdb65fd0d97236604c1fca7ff2f22d2f705f9724a800d0266b118d` |
| `.agents/skills/diagnosing-bugs/agents/openai.yaml` | `3e430dbe4334a87597488c060cb3dc3786bb00c9182877d6f5ec41f62490e90b` |
| `.agents/skills/diagnosing-bugs/scripts/hitl-loop.template.sh` | `35103539fc36873eea36074769ad454f9379d6fc8b2dc0e26ce987fd3bfe5503` |
| `.agents/skills/domain-modeling/ADR-FORMAT.md` | `76f8be226ec34c6dbc298f6cdecade75f012b30001ff13cf0ca3a620761656b4` |
| `.agents/skills/domain-modeling/GLOSSARY-FORMAT.md` | `479bb4d9cae0ef5cca8fa23ffb5ed5b1b93b41490878315551ceb0c727146cb6` |
| `.agents/skills/domain-modeling/SKILL.md` | `d0ad21ef16c6d77ef309b24916c4a0fa38f54fed61b9ec07d31e6f26ac967092` |
| `.agents/skills/domain-modeling/agents/openai.yaml` | `f6bf2aa996c6e6f53fdd0708e18a0d16a56aed8322cca59fedbe3c0d2c75f06b` |
| `.agents/skills/grill-with-docs/SKILL.md` | `dfae1416f370e8c609e8c8572801f5289b9bd971adc9d0e6d0b2cbebb1bcf0c9` |
| `.agents/skills/grill-with-docs/agents/openai.yaml` | `94cd0ab161fb468a836349f5ed482ba58ce8e709a05c57ce533d739dbd35cca9` |
| `.agents/skills/grilling/SKILL.md` | `4dba3c98e9ee2e50c02bd9e2967f166c03f94c577fc04a9a9bb72253d29a8afd` |
| `.agents/skills/grilling/agents/openai.yaml` | `1411d7df7d99b7e621a1ff8283c8133cc2464be63d064e52d8ce169c6800ee9b` |
| `.agents/skills/handoff/SKILL.md` | `aeea2ad2197bf0d9beeed8f142482e1ea33261d421e52bb879d27c9e94471395` |
| `.agents/skills/handoff/agents/openai.yaml` | `5c479fd562c691851690e8b18c8501045bef0943c10743d636b2fae26add1d28` |
| `.agents/skills/prototype/LOGIC.md` | `f61c7d249e786a79ef289018901c348271e1798dd0b0bc5607b5c6f4d4a01ab9` |
| `.agents/skills/prototype/SKILL.md` | `9c5110fa9f20960c298c41299f3f55807221e0dc0eb227d976df1ccaee7a685e` |
| `.agents/skills/prototype/UI.md` | `723211e878acbc7b6ff09755263f3295cde724ba902ff0064da41eed51d45ad3` |
| `.agents/skills/prototype/agents/openai.yaml` | `5af65e43ab41a350436697b81e27b7f848d36782043b73c322bb2c9fa9cc55dc` |
| `.agents/skills/tdd/SKILL.md` | `0d93d246c2f6e6171864a3b6144df4b852bf92e2cc39e09fc9092475a225bd5d` |
| `.agents/skills/tdd/agents/openai.yaml` | `ea6f01cf1b8c06a4b0f5b649d74b1b8ce8685e72af1b38d70d877693e092af0b` |
| `.agents/skills/tdd/mocking.md` | `3ceb807fdf4a47d6a93d4d9a891e5ba6d362a6247bd08adc451feebfc17361ef` |
| `.agents/skills/tdd/tests.md` | `859f9e592c188fda4fc7277dd180e4ce9c7a2e13f6efe1f6f29eccc9d28c106a` |
| `.agents/skills/to-questionnaire/SKILL.md` | `b5eb929842ee0e93d867c5e906d183d350f2f2d149eaeaa86967d94d8eda1d3b` |
| `.agents/skills/to-questionnaire/agents/openai.yaml` | `9e8a06c38c8842eea8d4922cb9d1ead8e3ace647bab259b943c994a1b4742bc2` |
| `.agents/skills/to-spec/SKILL.md` | `c25e4151c4e86d36224ee7bdcbb275a1d2f4b82d6feb44a4b1f8db3d6d810865` |
| `.agents/skills/to-spec/agents/openai.yaml` | `1c5b4d1e3d8e52287ef19cc2742fdbbfae1914ac75d33af3e4c8174f08cc55bb` |
| `.agents/skills/to-tickets/SKILL.md` | `d344e2729f300e13c7b9f9b4178a3af57566e4483e2a90c62bbbe469a6c028b9` |
| `.agents/skills/to-tickets/agents/openai.yaml` | `21bc6215fffcd7614e9f772bb1760e87cc5fc7dcc707e7d282bc9414267a6090` |
| `AGENTS-snippet.md` | `10156c9aa4e468ce27fa5603e6fb267a7d83ea162432d0eda66a63f6c59112e4` |
| `LICENSE-mattpocock-skills.txt` | `0e7ac423bf2c6e223b7c5b156f8cf72da49d748e56a1641402c31f22ad07dbb5` |
| `README-INSTALACAO.md` | `23b464d9c55f4039dbc392d3bc9895df007264059084f30636bfc546ab4ffa64` |

---

# Adição (22/12/2026) — Skills Seletivas Unity + Skills Próprias do Projeto

## `gamedev-skills/awesome-gamedev-agent-skills` (seletivo — 8 de ~82)
- Origem: https://github.com/gamedev-skills/awesome-gamedev-agent-skills
- Commit fixo: `2edd54a2af7234030770e862b155057df79988be` (`2026-12-20T21:23:05Z`)
- Skills instaladas em `.agents/skills/`: `unity-animation`, `unity-build-pipeline`, `unity-build-size`, `unity-csharp-scripting`, `unity-input-system`, `unity-navmesh`, `unity-physics`, `unity-scriptableobjects`.
- Deliberadamente fora: `unity-tilemap-2d` e todas as skills de Godot/Unreal/Web/Roblox/gêneros/workflows duplicados.

## Skills Próprias do Projeto (PT-BR)
- `.agents/skills/meshy-hero-pipeline/SKILL.md` — orçamento e aprovação peça a peça, expiração de 3 dias da API (baixar FBX na mesma sessão), gemas travadas e Git LFS.
- `.agents/skills/draft-balance/SKILL.md` — balanceamento do Draft 1-de-3, torres/ondas via `ScriptableObject`, EditMode e telemetria local.
- `.agents/skills/mobile-perf-gate/SKILL.md` — portão URP mobile-first (`0.8` scale, `MSAA 1x`, `60 FPS`), `Profile Analyzer`, `Memory Profiler`, UI Toolkit primário.
- `.agents/skills/screenshot-review/SKILL.md` — auditoria visual contra a Bíblia v3.4 (`logo-v3-04.png`, 6 gemas cor+forma+P&B, zero strings técnicas/HUD overlap).
- `.agents/skills/build-release/SKILL.md` — um editor/um dono, `unity test`, smoke builds Windows + Android APK, Git LFS/Force Text, sem commit/push autônomo.

## Plugin Oficial Unity no Antigravity
- Origem: https://github.com/Unity-Technologies/unity-agent-plugin
- Instalado via `agy plugin install`: `unity` (`0.1.12-beta`, `enabled`), skill `using-unity` (38 referências oficiais) + regra `AGENTS`.
