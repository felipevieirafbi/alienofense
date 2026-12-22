# 01: Bootstrap Unity 6.7 LTS, Cena Greybox e EditMode Verde

**What to build:** Projeto Unity 6.7 LTS URP funcional na raiz do repositório com uma cena greybox jogável do corredor da Era Primitiva (chão, limites laterais, área da base da coalizão e 3 marcadores visuais das futuras torres Fogueira), assemblies separados para lógica pura (`ChronoCoalition.Core`), runtime (`ChronoCoalition.Runtime`) e testes EditMode (`ChronoCoalition.Tests.EditMode`), além de um primeiro teste EditMode passando pela CLI.

**Blocked by:** None (can start immediately)

**Status:** ready-for-agent

- [ ] Abrir a cena greybox do corredor no Unity 6.7 LTS e apertar Play sem erros nem exceções no console.
- [ ] A geometria greybox deixa legíveis o ponto de partida (base da coalizão), o sentido de avanço do corredor e os 3 pontos das torres geradoras.
- [ ] Os assemblies `ChronoCoalition.Core` (sem dependência de `UnityEngine`), `ChronoCoalition.Runtime` e `ChronoCoalition.Tests.EditMode` compilam sem erros.
- [ ] Pelo menos 1 teste automatizado de `HealthModel` passa em EditMode via `unity test` em linha de comando.
- [ ] Pacote Unity Pipeline está instalado e reconhecido pelo projeto.
