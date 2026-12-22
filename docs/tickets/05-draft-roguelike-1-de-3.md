# 05: Draft Roguelike 1-de-3 Poderes ao Derrubar Torre

**What to build:** Pool de 6 a 9 poderes locais da run gerenciado por `DraftSystem` (ex.: dano extra, cadência maior, projétil duplo, alcance maior, empurrão reforçado, lentidão estendida, cura por abate, recarga menor ou raio maior da *Onda de Repulsão*). Sempre que uma Grande Fogueira é derrubada (antes do fim da ofensiva), a partida pausa e exibe exatamente 3 opções distintas para o jogador escolher 1; o efeito é aplicado imediatamente no Grey.

**Blocked by:** 04: Torre Geradora Fogueira (3 Instâncias) e Cabo de Guerra

**Status:** ready-for-agent

- [ ] Derrubar a 1ª ou 2ª torre pausa a ação e abre 3 cartas de poder sempre distintas (sem duplicata na mesma oferta).
- [ ] Escolher 1 poder fecha o menu, retoma o jogo e altera imediatamente o comportamento real de combate do Grey.
- [ ] Os testes EditMode de `DraftSystem` validam sorteio sem repetição, aplicação de modificadores e limpeza ao resetar a run.
- [ ] Poderes escolhidos permanecem acumulados durante a mesma ofensiva e deixam claro por nome/ícone simples qual efeito oferecem.
