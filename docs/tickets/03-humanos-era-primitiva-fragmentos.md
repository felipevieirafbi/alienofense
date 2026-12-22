# 03: Humanos da Era Primitiva e Coleta de Fragmentos

**What to build:** Duas variantes humanas da Era Primitiva em greybox com silhuetas e cores bem distintas — **Homem de Clava** (corpo a corpo, persegue e bate) e **Atirador de Estilingue** (mantém distância e dispara projéteis desviáveis) — usando `HealthModel`, causando dano no herói, sofrendo empurrão/lentidão do Grey e soltando **Fragmentos** coletáveis ao morrer que somam no saldo da run (`RunEconomy`).

**Blocked by:** 02: Movimento WASD, Câmera e Ataque do Grey Solo

**Status:** ready-for-agent

- [ ] Homem de Clava persegue o alvo (herói ou base/construção) e aplica dano corpo a corpo quando encosta.
- [ ] Atirador de Estilingue para em alcance médio e dispara projétil visível que o jogador consegue desviar andando.
- [ ] Ambos recebem dano, knockback e lentidão do *Pulso Psíquico* e são repelidos pela *Onda de Repulsão*.
- [ ] Ao morrer, cada humano solta Fragmentos coletáveis que desaparecem ao contato e incrementam o saldo gerido por `RunEconomy` (coberto por testes EditMode).
