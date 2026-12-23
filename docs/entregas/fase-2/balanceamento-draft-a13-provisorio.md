# Balanceamento do Draft 1-de-3 — Era 1 (`CHRONO COALITION` · Onda A13)

> **Status:** **`PROVISÓRIO — ZERO DECISÃO EXECUTADA (AGUARDANDO AVALIAÇÃO DO FELIPE)`**  
> **Origem dos números:** saída literal UTF-8 emitida por `DraftBalanceSimulator.GenerateMarkdownReport(before, after)` durante a execução real do `EditMode` (`57/57 Passed`, `6,102958 s`, [editmode_results.xml](./editmode_results.xml) sanitizado com `<output>` removido).  
> **Escopo:** apenas números matemáticos puros do Draft 1-de-3 na Era 1 (zero alterações em `MapCatalog.cs` ou `WaveDirector`, zero economia, zero monetização, zero PII).

---

## 1. Objetivo e Ajustes Aplicados

Avaliar com rigor determinístico as 8 cartas do Draft da Era 1 ([DraftPowerCatalog.cs](../../../Assets/Scripts/Core/Combat/DraftPowerCatalog.cs)) antes e depois de dois ajustes pontuais:

1. **`disparo_duplo` (`LANÇA DUPLA`):** reduzir multiplicador por projétil de `0.90f` (`-10%`) para **`0.75f` (`-25%`)**.
   - Descrição atualizada: `"+1 projétil paralelo por disparo (-25% dano por projétil)."`
2. **`mira_orbital` (`MIRA ORBITAL`):** adicionar **`mods.DamageMultiplier *= 1.15f;`** (`+15%` dano) mantendo `+2,5 m` de alcance e `+25%` velocidade de projétil.
   - Breakpoint real atingido: `22 × 1,15 = 25,3` dano/tiro → **abate `Clubman` (`50 HP`) em 2 tiros** (`50,6 >= 50 HP`, contra 3 tiros em `1.00f` e `1.12f`).
   - `StatTag` atualizado: `"+2,5 m / +15% DANO"`
   - Descrição atualizada: `"+2,5 m de alcance, +25% velocidade dos projéteis e +15% dano."`

Os testes em [DraftSystemTests.cs](../../../Assets/Tests/EditMode/DraftSystemTests.cs) validam exatamente `1.30f * 0.75f` e `1.30f * 0.75f * 1.15f`.

---

## 2. Constantes Reais da Era 1 Espelhadas no Simulador

Fonte: [DraftBalanceSimulator.cs](../../../Assets/Scripts/Core/Combat/DraftBalanceSimulator.cs) (100% puro, zero `UnityEngine`):

| Entidade | Origem no repositório | Parâmetros espelhados |
|---|---|---|
| **Torres `T1/T2/T3`** | [MapCatalog.cs](../../../Assets/Scripts/Core/MapCatalog.cs) (`Era1Towers`) | `T1: 450 HP (Z=55 m)`, `T2: 750 HP (Z=115 m)`, `T3: 1100 HP (Z=160 m)` |
| **Ondas** | [WaveDirector.cs](../../../Assets/Scripts/Core/Combat/WaveDirector.cs) | `T1: 6,5 s (2C+1S)`, `T2: 5,8 s (2C+2S)`, `T3: 5,2 s (3C+2S)`, `delay=1,4 s`, `max=18`, graça pós-draft `1,8 s` |
| **Herói (Grey)** | [HeroCombatController.cs](../../../Assets/Scripts/Runtime/Combat/HeroCombatController.cs) + [BiblePalette.cs](../../../Assets/Scripts/Core/BiblePalette.cs) | `150 HP`, `22` dano, `1,75/s`, `11,0 m` alcance (`+2,5 m` offset torre), `6,0 m/s`, `[Q]: 35 dano / 5,5 s cd / 6,5 m raio` (`100%` dano em área, interrompe telegraph) |
| **Âncora Temporal** | [TemporalAnchorHealth.cs](../../../Assets/Scripts/Runtime/Combat/TemporalAnchorHealth.cs) | `1000 HP` (`Z=-12 m`) |
| **Clubman** | [PrimitiveEnemyController.cs](../../../Assets/Scripts/Runtime/Combat/PrimitiveEnemyController.cs) | `50 HP`, `10` dano, `1,35 s` cd, `3,2 m/s`, `1,95 m` alcance, telegraph `0,38 s` |
| **Slinger** | [PrimitiveEnemyController.cs](../../../Assets/Scripts/Runtime/Combat/PrimitiveEnemyController.cs) | `35 HP`, `8` dano, `2,15 s` cd, `3,0 m/s`, `9,0 m` alcance, pedra `15,5 m/s`, telegraph `0,42 s` |

---

## 3. Metodologia de Simulação (`DraftBalanceSimulator`)

- **Passo discreto:** `SimDt = 0,05 s`, teto `360 s`, usando `WaveDirector`, `HealthModel`, `DraftSystem` e `DraftPowerCatalog` reais.
- **12 perfis determinísticos de habilidade (`P01..P12`):** variam eficiência de *kiting*, gatilho de recuo, aproveitamento da `Onda de Repulsão [Q]`, esquiva lateral de `SlingStone`/telegraph e precisão de *spread*.
- **Fidelidade física:** âncora local de pressão (`engageZ = towerZ - min(towerEngageRange, 10,5 m)`, recuo máximo de `3,5 m` ao fugir de `Clubman < 2,6 m`, evitando recuo infinito até `Z = -11 m`), dano integral `100%` da `Onda de Repulsão [Q]` espelhando `HeroCombatController.cs:326`, interrupção de telegraph por `[Q]` (`AttackTimer >= 0,55 s`), graça pós-draft de `1,8 s` ao fechar cada escolha e *spread* de `8°` nos projéteis extras.
- **Monte Carlo (`240` seeds, `1..240`):** `ControlledRandom` e `GreedyLowestTtk` via `DraftSystem.OfferThree`.
- **Detectores explícitos:**
  - **Carta morta:** `WinRateDelta < 0.04 && TtkReductionPct < 0.04 && HeroHpDelta < 0.05 && SurvivalDeltaPct < 0.12`. *(O termo `SurvivalDeltaPct` evita falsos positivos em cartas puramente defensivas como `couraca_ambar`, cujo HP final é `0%` quando o herói morre diante de `T3`, mesmo prolongando a run em `+23,0%`.)*
  - **Carta dominante:** `TtkReductionPct > 1.75 * avgTtkReduction || PowerIndex > 1.65 * avgPowerIndex`, onde `PowerIndex = max(0, dWR)*0.45 + max(0, TTKRed)*0.35 + max(0, dHeroHP)*0.20`.

---

## 4. Resultados Reais (`Before` vs `After` — `EditMode 57/57 Passed`)

### 4.1 Antes (Base Fase 2) (`disparo_duplo = 0.90`, `mira_orbital = 1.00`)

| Carta | WinRate | dWR | T1 (s) | T2 (s) | T3 (s) | Total (s) | Surv% | TTK Red% | HP Herói% | Âncora% | PowerIdx | Flag |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---|
| `no_cards` | 0.0% | +0.0% | 32.1 | 70.9 | 0.0 | 96.6 | +0.0% | +0.0% | 0.0% | 100.0% | 0.000 | baseline |
| `pulso_ecoante` | 75.0% | +75.0% | 32.1 | 47.6 | 37.4 | 108.9 | +12.7% | +32.8% | 28.9% | 100.0% | 0.510 | DOMINANTE (PWR) |
| `cadencia_astral` | 66.7% | +66.7% | 32.1 | 45.9 | 46.5 | 111.8 | +15.7% | +35.3% | 15.5% | 100.0% | 0.455 | DOMINANTE (TTK) |
| `disparo_duplo` | 75.0% | +75.0% | 32.1 | 35.8 | 42.7 | 105.4 | +9.1% | +49.7% | 30.1% | 100.0% | 0.571 | DOMINANTE (TTK+PWR) |
| `mira_orbital` | 0.0% | +0.0% | 32.1 | 70.6 | 0.0 | 104.9 | +8.6% | +0.4% | 0.0% | 100.0% | 0.001 | MORTA |
| `couraca_ambar` | 0.0% | +0.0% | 32.1 | 70.9 | 0.0 | 118.8 | +23.0% | 0.0% | 0.0% | 100.0% | 0.000 | OK |
| `impacto_sismico` | 0.0% | +0.0% | 32.1 | 57.3 | 0.0 | 90.4 | -6.4% | +19.2% | 0.0% | 100.0% | 0.067 | OK |
| `pulso_vital` | 33.3% | +33.3% | 32.1 | 70.9 | 246.5 | 327.9 | +239.5% | 0.0% | 73.6% | 100.0% | 0.297 | OK |
| `frenesi_enxame` | 58.3% | +58.3% | 32.1 | 61.1 | 111.1 | 178.4 | +84.7% | +15.4% | 5.9% | 91.7% | 0.328 | OK |

- **Médias (8 cartas):** `avgTtkReduction = 19.1%` (ofensivas `>= 4%`: `30.5%`), `avgPowerIndex = 0.279`, `spread = 0.571`.
- **Anomalias:** mortas=`1` [`mira_orbital`] · dominantes=`3` (TTK=`2`, Power=`2`) [`pulso_ecoante`, `cadencia_astral`, `disparo_duplo`].
- **MC Aleatório (`240` seeds):** `WinRate = 32.9%` (`+32.9%` vs base), `Total = 146.4 s`, `HP Herói = 21.7%`, `TopPick = cadencia_astral` (`72/454` = `15.9%`).
- **MC Guloso (menor TTK, `240` seeds):** `WinRate = 56.7%` (`+56.7%` vs base), `Total = 109.6 s`, `HP Herói = 17.6%`, `TopPick = disparo_duplo` (`177/458` = `38.6%`).

### 4.2 Depois (Onda A13) (`disparo_duplo = 0.75`, `mira_orbital = 1.15`)

| Carta | WinRate | dWR | T1 (s) | T2 (s) | T3 (s) | Total (s) | Surv% | TTK Red% | HP Herói% | Âncora% | PowerIdx | Flag |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---|
| `no_cards` | 0.0% | +0.0% | 32.1 | 70.9 | 0.0 | 96.6 | +0.0% | +0.0% | 0.0% | 100.0% | 0.000 | baseline |
| `pulso_ecoante` | 75.0% | +75.0% | 32.1 | 47.6 | 37.4 | 108.9 | +12.7% | +32.8% | 28.9% | 100.0% | 0.510 | DOMINANTE (PWR) |
| `cadencia_astral` | 66.7% | +66.7% | 32.1 | 45.9 | 46.5 | 111.8 | +15.7% | +35.3% | 15.5% | 100.0% | 0.455 | DOMINANTE (TTK+PWR) |
| `disparo_duplo` | 0.0% | +0.0% | 32.1 | 53.0 | 0.0 | 98.4 | +1.8% | +25.2% | 0.0% | 100.0% | 0.088 | OK |
| `mira_orbital` | 0.0% | +0.0% | 32.1 | 48.1 | 0.0 | 117.5 | +21.6% | +31.9% | 0.0% | 100.0% | 0.112 | OK |
| `couraca_ambar` | 0.0% | +0.0% | 32.1 | 70.9 | 0.0 | 118.8 | +23.0% | 0.0% | 0.0% | 100.0% | 0.000 | OK |
| `impacto_sismico` | 0.0% | +0.0% | 32.1 | 57.3 | 0.0 | 90.4 | -6.4% | +19.2% | 0.0% | 100.0% | 0.067 | OK |
| `pulso_vital` | 33.3% | +33.3% | 32.1 | 70.9 | 246.5 | 327.9 | +239.5% | 0.0% | 73.6% | 100.0% | 0.297 | OK |
| `frenesi_enxame` | 58.3% | +58.3% | 32.1 | 61.1 | 111.1 | 178.4 | +84.7% | +15.4% | 5.9% | 91.7% | 0.328 | OK |

- **Médias (8 cartas):** `avgTtkReduction = 20.0%` (ofensivas `>= 4%`: `26.6%`), `avgPowerIndex = 0.232`, `spread = 0.510`.
- **Anomalias:** mortas=`0` [nenhuma] · dominantes=`2` (TTK=`1`, Power=`2`) [`pulso_ecoante`, `cadencia_astral`].
- **MC Aleatório (`240` seeds):** `WinRate = 25.4%` (`+25.4%` vs base), `Total = 152.0 s`, `HP Herói = 19.2%`, `TopPick = cadencia_astral` (`71/451` = `15.7%`).
- **MC Guloso (menor TTK, `240` seeds):** `WinRate = 45.8%` (`+45.8%` vs base), `Total = 115.3 s`, `HP Herói = 8.2%`, `TopPick = cadencia_astral` (`183/448` = `40.8%`).

### 4.3 Comparativo Direto (`Antes` vs `Depois`)

| Métrica | Antes | Depois | Delta |
|---|---:|---:|---:|
| Cartas mortas | 1.00 | **0.00** | **-1.00** |
| Dominantes (`TTK > 1.75× média 8`) | 2.00 | **1.00** | **-1.00** |
| Dominantes (`PowerIndex > 1.65× média`) | 2.00 | 2.00 | +0.00 |
| Amplitude `PowerIndex` (`max - min`) | 0.57 | **0.51** | **-0.06** |
| Win-rate MC Aleatório (`240` seeds) | 32.92% | 25.42% | -7.50% |
| Win-rate MC Guloso TTK (`240` seeds) | 56.67% | 45.83% | -10.83% |
| Concentração top carta (MC Guloso) | 38.65% | 40.85% | +2.20% |

---

## 5. Notas Metodológicas Honestas e Próximos Passos

1. **Efeito de média móvel em `pulso_ecoante` e `cadencia_astral`:** ambas **não** foram alteradas na Onda A13. Em `Before`, `cadencia_astral` (`0.455` PWR) ficava logo abaixo de `1.65 × 0.279 = 0.460`; ao corrigir `disparo_duplo` (`0.571 → 0.088`), a média caiu para `0.232`, fazendo `0.455` cruzar `1.65 × 0.232 = 0.383`. Elas funcionam como *T3-breakers* contra o ritmo real de spawn de `T3` (`42,3 HP/s > 38,5 DPS` base); nerfar as duas agora colapsaria o win-rate solo da Era 1 sem necessidade.
2. **Papel de `couraca_ambar`:** no teste isolado (2× a mesma carta), o herói ainda morre diante de `T3` (`0%` WR), mas a sobrevivência sobe **`+23,0%`** (`96,6 s → 118,8 s`), abrindo janela real em *builds* mistas (ex.: `couraca_ambar` + `pulso_ecoante`/`mira_orbital`).
3. **Aviso registrado pelo teste (`EditMode`):** `[AVISO METODOLOGICO] IsDominantByTtk disparou em After para: pulso_ecoante, cadencia_astral (avgTtkReduction 8 cartas = 0,1996695, avgOffensive = 0,2662553)` — reflexo direto da inclusão de cartas defensivas (`0%` TTK) na média de 8 cartas.
4. **Próximo passo (após avaliação do Felipe):** confrontar estas curvas teóricas com telemetria real de playtest (`.jsonl` local, `0` PII: `picked_power_ids`, `duration_s`, `towers_destroyed`). Nenhuma alteração de cadência em `WaveDirector` foi feita nesta onda.
