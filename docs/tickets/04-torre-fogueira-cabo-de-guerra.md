# 04: Torre Geradora Fogueira (3 Instâncias) e Cabo de Guerra

**What to build:** Um único prefab/módulo de **Torre Geradora (Grande Fogueira)** instanciado em **3 posições** ao longo do corredor, com curva de vida, intervalo e composição de ondas definida por `ScriptableObject` e orquestrada por `WaveDirector`. Enquanto ativas, as fogueiras enviam ondas humanas rumo à base da coalizão; derrubar uma torre encerra o spawn dela e avança o indicador de cabo de guerra (`TugOfWarState`). Deixar humanos alcançarem e zerarem a base causa derrota; derrubar a 3ª torre conclui a ofensiva com vitória.

**Blocked by:** 03: Humanos da Era Primitiva e Coleta de Fragmentos

**Status:** ready-for-agent

- [ ] As 3 instâncias da Grande Fogueira compartilham o mesmo prefab e escalam dificuldade via `ScriptableObject`.
- [ ] Derrubar uma fogueira interrompe imediatamente novos spawns daquela torre sem impedir as torres ainda de pé.
- [ ] Humanos sem resistência continuam avançando até a base da coalizão e causam dano nela; HP da base em zero ou HP do herói em zero encerra a ofensiva como derrota.
- [ ] Derrubar todas as 3 torres encerra a ofensiva como vitória.
- [ ] `WaveDirector` e `TugOfWarState` possuem testes EditMode verdes validando interrupção de spawn, fronteira, derrota e vitória.
