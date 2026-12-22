# 02: Movimento WASD, Câmera e Ataque do Grey Solo

**What to build:** O herói **Grey simplificado para solo** entra no corredor greybox com movimentação fluida via WASD/setas, câmera 3D elevada que acompanha a ação sem perder leitura do corredor, **auto-ataque estilo Archero** (*Pulso Psíquico* com dano viável solo, empurrão leve e lentidão breve no alvo mais próximo dentro do alcance) e a habilidade **Onda de Repulsão** acionável por tecla com feedback visual de área e cooldown.

**Blocked by:** 01: Bootstrap Unity 6.7 LTS, Cena Greybox e EditMode Verde

**Status:** ready-for-agent

- [ ] Mover o Grey por todo o corredor com WASD/setas respeitando os limites laterais e a velocidade configurável via dados.
- [ ] O Grey mira e dispara automaticamente *Pulso Psíquico* no inimigo/alvo de teste mais próximo dentro do alcance, aplicando dano e empurrão visíveis.
- [ ] Acionar *Onda de Repulsão* afasta todos os alvos ao redor e entra em cooldown visível, impedindo uso repetido antes do tempo.
- [ ] A câmera acompanha o Grey mantendo leitura clara de distância entre herói, inimigos e direção da base.
