---
name: draft-balance
description: Metodologia para equilibrar o Draft 1-de-3 poderes, curvas de ondas humanas, torres geradoras T1/T2/T3 e economia de Fragmentos via ScriptableObjects e testes EditMode no CHRONO COALITION.
---

# Balanceamento de Draft, Ondas e Torres (`CHRONO COALITION`)

## Pilares do design (Bíblia v3.4)
- **Meta de partida solo:** `5–8 min` com `1–2` recuos táticos pela Âncora Temporal (`HP 1000`).
- **Corredor padrão (`MapCatalog.cs`):** `T1 (55 m, HP 450)` → `T2 (115 m, HP 750)` → `T3 (160 m, HP 1100)` → Arena do Chefe (`172 m`). Evento anti-repetição em `Z = 65..105 m` (`18–25 s`, aviso `3 s` em `#FF7043`).
- **Zero pay-to-win:** nenhuma arma, poder do draft ou desbloqueio altera atributos por dinheiro real. Raças seguem rotação semanal / `Fragmentos` (Grey grátis, Reptiliano rotação, Arcturiano/Anunaki `1.200`, Mantis/Nórdico `1.600`).
- **Dados em `ScriptableObject`:** nunca fixar números de balanceamento no código de lógica. Manter funções puras em `ChronoCoalition.Core` para permitir testes EditMode rápidos.

## Checklist de revisão de balanceamento
1. **Duração teórica (TTK e travessia):** recalcular `tempo_travessia + TTK_torre + tempo_ondas` usando as velocidades canônicas (`BiblePalette.Races`) — validar que o jogador sente progressão real ao escolher 1 de 3 poderes após cada torre.
2. **Draft 1-de-3 sem escolhas mortas:** cada carta oferecida deve entregar mudança perceptível na run (dano, controle/repulsão, cadência, alcance ou construção/estase), mantendo sinergia e sem travar uma única build obrigatória.
3. **Empurrão humano (cabo de guerra):** garantir que avançar sem recuar ou sem construir em `C1..C8` gera risco real à Âncora, e que recuar (`[B]`) preserva Fragmentos de forma justa.
4. **Testes EditMode obrigatórios:** cobrir fórmulas de dano, escalonamento por torre/onda, sorteio determinístico do Draft (sem duplicatas na mesma escolha) e limites de stats (`>= 0`, zero `NaN`/`Infinity`).
5. **Telemetria local (`0` PII):** acompanhar `run_ended`, `picked_power_ids`, `duration_s`, `towers_destroyed` e `retreat_triggered` nos logs `.jsonl` locais para ajustar números com evidência real de playtest.
