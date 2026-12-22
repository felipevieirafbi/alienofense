# 08: HUD de Protótipo, Cabo de Guerra e Telemetria de Run

**What to build:** HUD minimalista legível no estilo do protótipo reunindo HP do herói, HP da base, barra de cabo de guerra no topo, Fragmentos, arma equipada, cooldown da *Onda de Repulsão*, contador das 3 torres e indicação de retorno/Torre de Estase. Ao final de cada ofensiva (recuo, derrota ou vitória), exibe um resumo objetivo da run (duração, torres derrubadas, humanos derrotados, Fragmentos ganhos e causa do fim) e registra o resumo localmente em log/console para análise de playtest.

**Blocked by:** 05: Draft Roguelike 1-de-3 Poderes ao Derrubar Torre, 06: Retorno pela Âncora Temporal e Equipamento Persistente, 07: Construção Colocável Destrutível (Torre de Estase)

**Status:** ready-for-agent

- [ ] Todos os indicadores essenciais ficam legíveis em resolução 16:9 sem poluir o corredor nem cobrir o herói.
- [ ] A barra de cabo de guerra reage em tempo real ao avanço dos humanos e à queda de cada fogueira.
- [ ] Ao encerrar uma ofensiva, a tela de resumo mostra duração, torres derrubadas, humanos derrotados, Fragmentos coletados e motivo do fim, permitindo ir para a base/equipamento ou reiniciar.
- [ ] Não há erro de layout ou overflow em 1920×1080 e 1280×720.
