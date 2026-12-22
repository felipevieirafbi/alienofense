# 07: Construção Colocável Destrutível (Torre de Estase)

**What to build:** Permite gastar Fragmentos durante a ofensiva para posicionar a **Torre de Estase** do Grey em pontos do corredor. A torre aplica lentidão visível nos humanos dentro de seu raio (com cor/silhueta azul pulso da raça), não mata sozinha, e possui `HealthModel` próprio para que os humanos consigam atacá-la e destruí-la caso empurrem a linha de frente de volta.

**Blocked by:** 04: Torre Geradora Fogueira (3 Instâncias) e Cabo de Guerra

**Status:** ready-for-agent

- [ ] Com Fragmentos suficientes, o jogador posiciona uma Torre de Estase no corredor descontando o custo correto do saldo.
- [ ] Humanos que entram no raio ficam visivelmente mais lentos enquanto a torre estiver viva.
- [ ] Humanos que avançam ou contra-atacam causam dano na Torre de Estase e conseguem destruí-la, encerrando o efeito de lentidão e mostrando dano progressivo simples.
- [ ] Sem Fragmentos suficientes, o posicionamento é recusado com feedback claro.
