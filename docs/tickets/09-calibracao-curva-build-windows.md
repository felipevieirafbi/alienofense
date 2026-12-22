# 09: Calibração da Curva (5–8 min) e Build Windows Standalone

**What to build:** Ajuste dos valores em `ScriptableObject` (HP do herói/base/torres, dano e cadência das armas, preço da *Lança Neural*/upgrades/*Torre de Estase*, força dos poderes do draft e curva das 3 fogueiras) para que uma ofensiva completa tenha ritmo tenso de **5 a 8 minutos**, e geração de um **build Windows Standalone (Mono)** jogável fora do Editor via `unity build`.

**Blocked by:** 08: HUD de Protótipo, Cabo de Guerra e Telemetria de Run

**Status:** ready-for-agent

- [ ] Todos os testes EditMode passam via `unity test` antes do build.
- [ ] O build Windows Standalone (Mono) gera executável sem erros e abre direto na cena do protótipo fora do Unity Editor.
- [ ] Pelo menos uma partida completa de ponta a ponta (incluindo draft 1-de-3, retorno pela Âncora, compra/upgrade e Torre de Estase) roda sem travamentos nem quedas severas de FPS no PC de desenvolvimento.
- [ ] Os números de calibração ficam registrados de forma ajustável em dados (sem precisar recompilar código para rebalancear).
