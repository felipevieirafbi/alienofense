# 06: Retorno pela Âncora Temporal e Equipamento Persistente

**What to build:** Fluxo completo de retorno pela **Âncora Temporal** (voluntário via botão/atalho de recuar, ou automático ao morrer ou vencer). Ao voltar para a base entre ofensivas, o jogador mantém seus **Fragmentos** e pode comprar/equipar **2 armas** (*Luva de Pulso* inicial e *Lança Neural* perfurante) com **1 nível de melhoria** cada (`LoadoutState` + `RunEconomy`), enquanto todos os poderes locais da run são resetados para a próxima tentativa.

**Blocked by:** 05: Draft Roguelike 1-de-3 Poderes ao Derrubar Torre

**Status:** ready-for-agent

- [ ] É possível acionar o retorno voluntário pela Âncora Temporal durante a ofensiva, além do retorno automático em derrota ou vitória.
- [ ] Na tela/zona da base entre ofensivas, o jogador compra a *Lança Neural* (feixe que perfura múltiplos humanos em linha), alterna entre as 2 armas e aplica o upgrade de nível quando tiver Fragmentos suficientes.
- [ ] Compra sem saldo suficiente é bloqueada claramente sem deixar o saldo negativo.
- [ ] Ao iniciar nova ofensiva, Fragmentos remanescentes, arma equipada e upgrades persistem, enquanto torres, inimigos e poderes do draft resetam completamente.
- [ ] Testes EditMode de `RunEconomy` e `LoadoutState` validam compra, saldo insuficiente, upgrade e reset seletivo dos poderes.
