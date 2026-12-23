# Spec — Telemetria Mínima desde o Protótipo (CHRONO COALITION)

> [!WARNING]
> **Status: PROVISÓRIO — aguardando revisão e aprovação de Felipe + Pablo.**
> Nada neste documento está aprovado em nome de Felipe, nem autoriza contratação de serviços externos, criação de contas, envio de dados pela rede ou alteração de código em produção.

**Data:** 2026-12-22
**Escopo documental:** arquitetura, contrato de dados, métricas e critérios de decisão de telemetria desde o protótipo greybox até a transição para Vertical Slice/Beta.
**Documentos relacionados:**
- [prototipo-greybox-2-semanas.md](./prototipo-greybox-2-semanas.md) — arquitetura `ChronoCoalition.Core` / `ChronoCoalition.Runtime` / `ChronoCoalition.Tests.EditMode`, escopo solo e vocabulário PT-BR.
- [05-draft-roguelike-1-de-3.md](../tickets/05-draft-roguelike-1-de-3.md) — pool local de poderes e pausa ao derrubar `Grande Fogueira`.
- [06-retorno-ancora-armas-persistentes.md](../tickets/06-retorno-ancora-armas-persistentes.md) — retorno pela `Âncora Temporal`, `Luva de Pulso` e `Lança Neural`.
- [08-hud-prototipo-telemetria-run.md](../tickets/08-hud-prototipo-telemetria-run.md) — resumo de fim de run e telemetria local do protótipo.
- [10-playtest-decisao-go-no-go.md](../tickets/10-playtest-decisao-go-no-go.md) — sessão de playtest Felipe/Pablo e ADR Go/Ajustar/No-Go.

---

## 1. Contexto e Princípios

Decisão de produto do Pablo que rege esta spec: **a telemetria é a espinha dorsal do projeto desde o protótipo** — para decidir equilíbrio, loop central e monetização ética com dados, e não no achismo — porém deve permanecer **barata, mínima, sem PII e compatível com a LGPD**.

> [!NOTE]
> **Conciliação com o protótipo de 2 semanas:** a spec [prototipo-greybox-2-semanas.md](./prototipo-greybox-2-semanas.md) mantém *analytics externo e backend* fora do escopo do greybox. Por isso, **na Fase 1 (Greybox)** a telemetria é **100% local e offline** (`JsonlLocalTelemetrySink`, custo US$ 0), já respeitando o mesmo contrato de eventos da Fase 2 (`BatchedHttpTelemetrySink`, pós-validação).

### Princípios Inegociáveis

1. **Espinha dorsal sem bloat:** todo evento precisa responder a uma pergunta concreta de design, equilíbrio, retenção ou negócio listada na Seção 5. Se um evento não alimenta decisão, ele não entra.
2. **Zero PII por construção:** uso de **allowlist estrita** de campos. Nomes, e-mails, IPs armazenados, chat, IDs permanentes de hardware e caminhos locais com nome de usuário do sistema operacional nunca entram no envelope nem no `payload`.
3. **Opt-out visível e imediato:** controle claro em **`CONFIG. → PRIVACIDADE / DADOS`** com alternância liga/desliga sem reiniciar o jogo, sem *dark patterns*, acompanhado de explicação em linguagem simples, botão **Rotacionar ID anônimo agora**, botão **Apagar logs locais** e botão **Exportar dados locais (.jsonl)**.
4. **ID anônimo rotativo local:** `anon_player_id` é um UUIDv4 aleatório salvo apenas localmente, desvinculado de conta ou hardware, com rotação automática a cada **30 dias** (ou manual a qualquer momento pelo jogador).
5. **Offline-first e não bloqueante:** a emissão de eventos nunca trava a thread de renderização, nunca depende de internet e nunca propaga exceção para o loop de gameplay. Se o sink falhar ou estiver desabilitado, o jogo continua normalmente.
6. **Custo zero até provar o loop:** nenhum SDK de terceiros, nenhuma conta de cloud e nenhuma assinatura antes do veredicto **Go** no Ticket 10.

---

## 2. Arquitetura em Camadas

A arquitetura espelha exatamente a separação em três assemblies definida em [prototipo-greybox-2-semanas.md](./prototipo-greybox-2-semanas.md), isolando domínio puro de I/O local e de qualquer transporte de rede futuro.

```mermaid
flowchart LR
    subgraph Core["ChronoCoalition.Core (C# puro)"]
        DOM["Modelos de Dominio (Health, Wave, Draft, Economy, TugOfWar)"]
        SVC["TelemetryEmitter (Envelope, Allowlist, Throttle)"]
        EVT["TelemetryEvent (Imutavel)"]
        SINK["ITelemetrySink (Interface)"]
        NULL["NullTelemetrySink (Opt-out)"]
    end

    subgraph Tests["ChronoCoalition.Tests.EditMode"]
        FAKE["FakeTelemetrySink (Memoria)"]
    end

    subgraph Runtime["ChronoCoalition.Runtime (Unity)"]
        CFG["CONFIG. -> PRIVACIDADE / DADOS"]
        JSONL["JsonlLocalTelemetrySink (Fase 1 Local)"]
        DISK["persistentDataPath/telemetry/session-id.jsonl (5 MB / 7 dias)"]
        ANALISE["Script Offline Python ou DuckDB (Ticket 10)"]
    end

    subgraph Fase2["Fase 2 Pos-Validacao (Plugavel)"]
        HTTP["BatchedHttpTelemetrySink (Gzip + Retry)"]
        API["Backend Barato (US$ 0 a US$ 25/mes ate 10k MAU)"]
    end

    DOM --> SVC
    SVC --> EVT
    EVT --> SINK
    SINK -.-> NULL
    SINK -.-> FAKE
    SINK --> JSONL
    CFG -->|"Liga/Desliga, Rotacionar ID, Apagar"| SVC
    JSONL --> DISK
    DISK --> ANALISE
    SINK -.->|"Apos Go + Revisao Juridica"| HTTP
    HTTP -.-> API
```

### 2.1 Camada `ChronoCoalition.Core` (C# puro, sem `UnityEngine`)

- **`TelemetryEvent` (`readonly struct` / tipo imutável):** contém exatamente os 12 campos do envelope comum (Seção 3), com dicionário/estrutura de `payload` somente leitura validada contra a allowlist daquele `event_name`.
- **`ITelemetrySink` (interface pública mínima):**
  - `bool IsEnabled { get; }`
  - `void Emit(in TelemetryEvent telemetryEvent);`
  - `void Flush();`
- **`NullTelemetrySink`:** implementação *no-op* usada quando o jogador desativa a coleta em `CONFIG. → PRIVACIDADE / DADOS`.
- **`TelemetryEmitter`:** único ponto de entrada para os modelos de domínio (`HealthModel`, `WaveDirector`, `DraftSystem`, `RunEconomy` / `LoadoutState`, `TugOfWarState`). Responsável por:
  - preencher `schema_version`, `event_id` (UUIDv4), `ts_utc` (via interface `ITimeProvider` injetável para testes determinísticos), `session_id` e `anon_player_id`;
  - checar `IsEnabled` antes de alocar `payload` ou chamar o sink;
  - aplicar agregação/throttle em `player_damaged` e `anchor_damaged` (janela de **2 s**, com *flush* imediato em dano letal);
  - rejeitar qualquer `event_name` ou chave de `payload` fora da allowlist;
  - capturar falhas internas do sink sem quebrar a partida.
- **Testabilidade em `ChronoCoalition.Tests.EditMode`:** uso exclusivo de **`FakeTelemetrySink`** (em memória, registrando eventos emitidos) e `ITimeProvider` controlado, sem depender de disco, rede ou `MonoBehaviour`.

### 2.2 Camada `ChronoCoalition.Runtime` (Fase 1 — Protótipo Local)

- **`JsonlLocalTelemetrySink`:** implementa `ITelemetrySink` e grava um objeto JSON por linha (UTF-8 sem BOM, formato **JSONL**) em:
  `Application.persistentDataPath/telemetry/session-<session_id>.jsonl`
- **Fila em memória:** capacidade limitada (ex.: **512 eventos**). A escrita em disco ocorre em lotes curtos fora do frame crítico (a cada **2 s** ou ao acumular **25 eventos**). Se a fila saturar, descarta os eventos mais antigos (*drop-oldest*) e incrementa apenas um contador local interno — sem congelar a taxa de quadros.
- **Rotação e retenção:**
  - tamanho máximo por arquivo: **5 MB** (ao atingir, fecha e abre `session-<session_id>-part<N>.jsonl`);
  - teto total do diretório `telemetry/`: **25 MB**;
  - retenção máxima: **7 dias** (arquivos mais antigos são removidos na abertura da sessão).
- **Flush seguro:** chamada síncrona protegida por `try/catch` em:
  - `run_ended` (garante integridade da run mesmo se o processo fechar em seguida);
  - `OnApplicationPause(true)` (cobre perda de foco em dispositivos móveis/desktop);
  - `OnApplicationQuit()`.
- **Integração com `CONFIG. → PRIVACIDADE / DADOS`:** desativar o toggle troca imediatamente para `NullTelemetrySink`, limpa a fila em memória pendente e não grava novos eventos. O botão **Apagar logs locais** remove os arquivos em `telemetry/` com confirmação simples.
- **Análise pós-playtest (Ticket 10):** os arquivos `.jsonl` das sessões de Felipe e Pablo podem ser inspecionados localmente com script Python ou DuckDB (custo US$ 0, zero upload).

### 2.3 Fase 2 — Backend Plugável Barato (Pós-Validação, Não Contratar Agora)

Somente após o veredicto **Go** no Ticket 10 e revisão jurídica de privacidade, ativa-se o segundo sink implementando a **mesma** interface `ITelemetrySink`:

- **`BatchedHttpTelemetrySink`:**
  - mantém *spool* local offline-first (reaproveita os arquivos JSONL não enviados);
  - compacta lotes com **gzip** e envia periodicamente (ex.: a cada **30–60 s** ou no encerramento da run) via HTTPS;
  - *backoff* exponencial em erro de rede, descarte por idade (> 7 dias) e silêncio total para o jogador se offline;
  - *proxy* / endpoint de ingestão descarta o endereço IP de conexão antes de gravar qualquer registro analítico.

**Estimativa honesta de custo até ~10.000 MAU** *(ordens de grandeza indicativas; conferir tabelas vigentes no momento de eventual contratação)*:

| Opção plugável (Fase 2) | Faixa até ~10k MAU | Prós | Cuidados |
| :--- | :--- | :--- | :--- |
| **Cloudflare Workers + R2/D1** | ~US$ 0 a US$ 5/mês | Ultra barato, fácil descartar IP na borda, dono dos dados em JSONL/Parquet | Exige script próprio para dashboards/SQL |
| **Supabase** (Postgres) | ~US$ 0 (Free) a ~US$ 25/mês (Pro) | SQL pronto, fácil exportar/apagar por `anon_player_id` | Free tier tem limite de tamanho/inatividade |
| **PostHog** | ~US$ 0 (Free) a ~US$ 25/mês conforme volume | Funis e retenção prontos sem construir painel | Vigiar volume bruto de `player_damaged` para não estourar cota grátis |
| **Unity Gaming Services Analytics** | ~US$ 0 (Free até teto de MAU/eventos) a baixo custo acima | Integração nativa com Unity | Menor controle de pipeline bruto; checar aderência à allowlist |

> [!IMPORTANT]
> **Decisão atual:** **US$ 0/mês.** Não contratar serviço, não criar conta de cloud e não instalar SDK externo de analytics antes da validação do Ticket 10. O throttling de combate (2 s) reduz ~80%–95% do volume de eventos, mantendo qualquer opção futura dentro da faixa de **~US$ 0 a US$ 25/mês** até ~10k MAU.

---

## 3. Envelope Comum JSON

Todos os eventos — em Fase 1 (`.jsonl` local) e Fase 2 (lote HTTP gzip) — compartilham exatamente estes **12 campos** na raiz:

| Campo | Tipo | Obrigatório | Descrição / Valores permitidos |
| :--- | :--- | :---: | :--- |
| `schema_version` | `string` | Sim | Versão SemVer do contrato (ex.: `"1.0.0"`). |
| `event_id` | `string` | Sim | UUIDv4 único por evento (deduplicação/idempotência na Fase 2). |
| `event_name` | `string` | Sim | Nome `snake_case` pertencente à allowlist dos **19 eventos** (Seção 4). |
| `ts_utc` | `string` | Sim | Carimbo ISO-8601 em UTC com sufixo `Z` (ex.: `"2026-12-22T15:30:00.123Z"`). |
| `session_id` | `string` | Sim | UUIDv4 efêmero gerado ao abrir o jogo; muda a cada inicialização. |
| `anon_player_id` | `string` | Sim | UUIDv4 aleatório local e **rotativo** (30 dias automático ou manual). Nunca vinculado a hardware/conta. |
| `build_version` | `string` | Sim | Versão da build (ex.: `"0.1.0-greybox"`). |
| `mode` | `string` | Sim | Enum: `"solo"`, `"hub"`, `"coop"`, `"versus"`. |
| `era_id` | `string \| null` | Sim | Identificador da era (ex.: `"era_01_primitiva"`). `null` quando no hub/menu. |
| `hero_id` | `string \| null` | Sim | Identificador do herói (no protótipo: `"grey"`). `null` antes de selecionar herói. |
| `platform` | `string` | Sim | Rótulo genérico sem modelo/serial: `"windows_mono"`, `"linux"`, `"macos"`, `"editor_win"`. |
| `payload` | `object` | Sim | Objeto JSON específico e enxuto do evento, sem texto livre do usuário. |

### Exemplo completo (envelope + payload sintético)

```json
{
  "schema_version": "1.0.0",
  "event_id": "00000000-0000-4000-8000-000000000101",
  "event_name": "tower_destroyed",
  "ts_utc": "2026-12-22T15:32:18.450Z",
  "session_id": "00000000-0000-4000-8000-000000000001",
  "anon_player_id": "00000000-0000-4000-8000-00000000aaaa",
  "build_version": "0.1.0-greybox",
  "mode": "solo",
  "era_id": "era_01_primitiva",
  "hero_id": "grey",
  "platform": "windows_mono",
  "payload": {
    "run_id": "r-0001",
    "tower_type": "grande_fogueira",
    "tower_index": 1,
    "tower_max_hp": 1200,
    "active_combat_s": 68.4,
    "tug_progress": 0.34,
    "fragments_earned_total": 145
  }
}
```

---

## 4. Catálogo Mínimo de 19 Eventos Essenciais

São exatamente **19 eventos canônicos** (mantendo `session_ended` e `run_ended` separados porque representam ciclos de vida distintos: abertura/fechamento do jogo vs. início/fim de cada ofensiva).

A coluna **Ativação** indica o que dispara já no protótipo de 2 semanas (`Greybox`) e o que já nasce tipado na allowlist para ativar quando a feature entrar (`Hub / Vertical Slice`): **12 eventos** disparam no `Greybox` (13 contando `base_station_interacted` para as trocas na base da `Âncora Temporal`) e **6 eventos** ficam prontos no schema para `Hub / Vertical Slice`.

| # | Categoria | `event_name` | Quando dispara | Ativação | KPI / Decisão que alimenta |
| :-: | :--- | :--- | :--- | :--- | :--- |
| 1 | Sessão/Hub | `session_started` | Abertura do cliente (com opt-in ativo) | Greybox | Retenção D1/D7, coortes |
| 2 | Sessão/Hub | `session_ended` | `OnApplicationQuit` ou encerramento limpo | Greybox | Duração de sessão, saúde do flush |
| 3 | Sessão/Hub | `base_station_interacted` | Interação com estação da base/`Âncora Temporal` | Greybox (base) / Hub | Uso real de equipamentos e estações |
| 4 | Sessão/Hub | `weapon_upgraded` | Compra ou upgrade de `Luva de Pulso` / `Lança Neural` | Greybox | Economia de `Fragmentos` e progressão |
| 5 | Sessão/Hub | `hero_unlocked` | Desbloqueio de novo herói da coalizão | Hub / VS | Progressão de elenco e metas |
| 6 | Run/Combate | `run_started` | Início de uma ofensiva no corredor | Greybox | Denominador de funil, replay em 2 min |
| 7 | Run/Combate | `wave_spawned` | Geração de onda por `Grande Fogueira` ativa | Greybox | Calibração de ritmo e pressão de horda |
| 8 | Run/Combate | `tower_destroyed` | Queda de uma `Grande Fogueira` (T1/T2/T3) | Greybox | Conclusão T1/T2/T3, DPS e TTK por torre |
| 9 | Run/Combate | `player_damaged` | Dano agregado ao herói (janela de 2 s ou letal) | Greybox | Dano por era e por tipo de inimigo |
| 10 | Run/Combate | `anchor_damaged` | Dano agregado à base/`Âncora Temporal` ou `Torre de Estase` (2 s ou letal) | Greybox | Risco real do cabo de guerra |
| 11 | Run/Combate | `retreat_triggered` | Jogador aciona retorno voluntário pela `Âncora Temporal` | Greybox | Taxa de recuo tático (decisão risco/recompensa) |
| 12 | Run/Combate | `run_ended` | Fim da ofensiva (vitória, derrota, recuo ou abandono) | Greybox | Duração 5–8 min, win-rate, replay, Ticket 10 |
| 13 | Draft/Anti-repetição | `draft_offered` | Oferta de 3 poderes após queda da `Grande Fogueira` | Greybox | Denominador de pick-rate e verificação de unicidade |
| 14 | Draft/Anti-repetição | `draft_picked` | Jogador escolhe 1 dos 3 poderes do draft | Greybox | Pick-rate, win-rate e tempo de decisão |
| 15 | Draft/Anti-repetição | `era_event_triggered` | Início de evento anti-repetição da era | Hub / VS | Frequência e cobertura de variação |
| 16 | Draft/Anti-repetição | `era_event_resolved` | Fim do evento anti-repetição (sucesso/falha/ignorado) | Hub / VS | Taxa de sobrevivência e balanceamento |
| 17 | Monetização/Social | `free_bait_skin_unlocked` | Desbloqueio da Skin Grátis de Isca (Decisão Pablo) | Hub / VS | Ativação do funil cosmético ético |
| 18 | Monetização/Social | `cosmetic_shop_opened` | Abertura da loja puramente cosmética (Decisão Pablo) | Hub / VS | Conversão Isca → Loja |
| 19 | Monetização/Social | `friend_rank_viewed` | Visualização do Ranking entre Amigos (Decisão Pablo) | Hub / VS | Engajamento social → nova ofensiva |

> [!TIP]
> **Controle de volume:** `player_damaged` e `anchor_damaged` **nunca** disparam por frame ou por projétil isolado. O `TelemetryEmitter` acumula `damage_total` e `hit_count` em janelas de **2 s** por `(target_type, source_type)`, emitindo imediatamente apenas se o dano for **letal**. `wave_spawned` dispara 1 vez por onda (não por inimigo individual).

### 4.1 Exemplos Enxutos de `payload` (todos os 19 eventos)

**Sessão / Hub (5 eventos):**
```json
// 1. session_started
{ "telemetry_opt_in": true, "is_first_session": false, "anon_id_age_days": 4, "res_bucket": "1920x1080" }

// 2. session_ended
{ "duration_s": 1142, "runs_completed": 3, "dropped_events": 0, "exit_reason": "quit" }

// 3. base_station_interacted
{ "station_id": "ancora_temporal_armaria", "action": "equip_weapon", "weapon_id": "lanca_neural" }

// 4. weapon_upgraded
{ "weapon_id": "luva_de_pulso", "action": "upgrade", "new_level": 2, "cost_fragments": 120, "balance_after": 35 }

// 5. hero_unlocked
{ "unlocked_hero_id": "reptiliano", "unlock_source": "fragment_milestone", "sessions_to_unlock": 4 }
```

**Run / Combate (7 eventos):**
```json
// 6. run_started
{ "run_id": "r-0001", "weapon_id": "luva_de_pulso", "weapon_level": 1, "fragments_start": 40, "prev_run_gap_s": 54 }

// 7. wave_spawned
{ "run_id": "r-0001", "tower_index": 1, "wave_number": 3, "club_count": 4, "sling_count": 2, "alive_enemies": 7 }

// 8. tower_destroyed
{ "run_id": "r-0001", "tower_type": "grande_fogueira", "tower_index": 1, "tower_max_hp": 1200, "active_combat_s": 68.4, "tug_progress": 0.34, "fragments_earned_total": 145 }

// 9. player_damaged (agregado em janela de 2 s ou letal)
{ "run_id": "r-0001", "source_type": "atirador_estilingue", "damage_total": 28, "hit_count": 2, "hp_after": 52, "is_lethal": false, "window_s": 2.0 }

// 10. anchor_damaged (target_type: "ancora_temporal" | "torre_de_estase", agregado 2 s ou letal)
{ "run_id": "r-0001", "target_type": "torre_de_estase", "source_type": "homem_clava", "damage_total": 60, "hit_count": 4, "hp_after": 0, "is_lethal": true, "window_s": 1.6 }

// 11. retreat_triggered
{ "run_id": "r-0001", "towers_destroyed": 1, "hero_hp_pct": 0.28, "anchor_hp_pct": 0.85, "fragments_carried": 190, "elapsed_s": 195.2 }

// 12. run_ended
{ "run_id": "r-0001", "end_reason": "victory", "duration_s": 392.5, "towers_destroyed": 3, "enemies_killed": 64, "fragments_earned": 340, "stasis_towers_built": 2, "stasis_towers_lost": 1, "repulse_wave_casts": 9, "picked_power_ids": ["dano_extra", "cadencia_maior"], "weapon_id": "luva_de_pulso", "weapon_level": 1 }
```
*Valores permitidos para `end_reason`: `"victory"`, `"hero_death"`, `"anchor_destroyed"`, `"voluntary_retreat"`, `"abandoned"`.*

**Draft / Anti-repetição (4 eventos):**
```json
// 13. draft_offered
{ "run_id": "r-0001", "draft_index": 1, "tower_index": 1, "offered_ids": ["dano_extra", "projetil_duplo", "cura_por_abate"] }

// 14. draft_picked
{ "run_id": "r-0001", "draft_index": 1, "offered_ids": ["dano_extra", "projetil_duplo", "cura_por_abate"], "picked_id": "projetil_duplo", "decision_s": 4.2 }

// 15. era_event_triggered
{ "run_id": "r-0002", "event_type": "emboscada_noturna", "tower_index": 2, "difficulty_tier": 1 }

// 16. era_event_resolved
{ "run_id": "r-0002", "event_type": "emboscada_noturna", "outcome": "survived", "duration_s": 28.0, "hp_lost_pct": 0.24 }
```
*Valores permitidos para `outcome`: `"survived"`, `"cleared"`, `"failed"`, `"ignored"`.*

**Monetização / Social — Decisões Pablo (3 eventos):**
```json
// 17. free_bait_skin_unlocked
{ "skin_id": "grey_pulso_prisma_isca", "unlock_trigger": "first_victory_t3", "runs_to_unlock": 2 }

// 18. cosmetic_shop_opened
{ "entry_point": "free_bait_unlock", "has_unlocked_bait": true, "seconds_since_bait_unlock": 14 }

// 19. friend_rank_viewed
{ "source": "post_run", "run_id": "r-0001", "friends_count_bucket": "1_to_5", "player_rank_bucket": "top_3" }
```
*Observação:* `friends_count_bucket` e `player_rank_bucket` usam faixas discretas em vez de listas ou identificadores de terceiros, preservando privacidade dos amigos. Valores permitidos para `entry_point`: `"main_menu"`, `"free_bait_banner"`, `"free_bait_unlock"`, `"post_run"`.

---

## 5. KPIs e Consultas de Decisão

Metas iniciais são **hipóteses de partida** (provisórias) para orientar ajuste de equilíbrio e revisão no Ticket 10 — não garantias estatísticas.

### 5.1 Diversão & Loop Central

| KPI | Fórmula exata | Meta inicial (provisória) | Sinal de alerta |
| :--- | :--- | :---: | :--- |
| **Conclusão T1 / T2 / T3** | `runs_com(tower_destroyed[index=k]) / total(run_started)` | T1 ≥ 80% · T2 ≥ 50% · T3 ≥ 25% | T1 < 60% (início punitivo ou confuso); T3 > 80% (falta tensão) |
| **Duração mediana da run** | `MEDIANA(run_ended.duration_s)` em runs completas | **5 a 8 min** (`300–480 s`) | < 3 min (curta/fácil) ou > 10 min (arrastada) |
| **Recuo tático pela Âncora** | `count(retreat_triggered) / total(run_started)` | **15% a 40%** | 0% (não percebe risco/recompensa de recuar) ou > 60% (difícil demais / farm monótono) |
| **Replay imediato (≤ 2 min)** | `count(run_started com prev_run_gap_s <= 120 na mesma session_id) / count(run_ended)` | **≥ 60%** | < 35% indica baixa vontade de tentar a próxima ofensiva |

*(Nota: para o replay imediato, reportar também excluindo a última `run_ended` antes de `session_ended` voluntário como indicador complementar de sessão.)*

### 5.2 Equilíbrio de Combate, Draft e Anti-repetição

| KPI | Fórmula exata | Meta inicial (provisória) | Ação se fora da faixa |
| :--- | :--- | :---: | :--- |
| **TTK por torre** | `MEDIANA(tower_destroyed.active_combat_s)` agrupado por `tower_index` | T1: 45–75 s · T2: 60–95 s · T3: 75–120 s | Ajustar HP da `Grande Fogueira` ou cadência de spawn |
| **DPS efetivo por torre** | `tower_max_hp / active_combat_s` agrupado por `(tower_index, weapon_id, weapon_level)` | Progressão coerente `Lança Neural` vs `Luva de Pulso` | Calibrar dano base / upgrade das armas |
| **Dano recebido por era** | `SUM(player_damaged.damage_total) / SUM(run_ended.duration_s / 60)` por `(era_id, source_type)` | Equilíbrio `homem_clava` vs `atirador_estilingue` (sem 1 fonte > 80%) | Ajustar velocidade, dano ou alcance do inimigo dominante |
| **Pressão na base / estase** | `SUM(anchor_damaged.damage_total)` por `target_type` e `SUM(stasis_towers_lost) / SUM(stasis_towers_built)` | ≥ 1 `Torre de Estase` construída em ≥ 40% das runs; perda entre 20%–70% | Se 0% perda, ameaça irrelevante; se 100%, custo não compensa |
| **Pick-rate do draft (1-de-3)** | `count(draft_picked[id]) / count(draft_offered onde id in offered_ids)` | **15% a 55%** por poder | < 10%: buff ou clareza; > 70%: nerf ou redistribuir efeito |
| **Win-rate condicional do draft** | `count(run_ended victory com id em picked_power_ids) / count(run_ended com id em picked_power_ids)` | Desvio **≤ ±15 p.p.** vs win-rate base | Desvio > +20 p.p. sugere poder quebrado |
| **Sobrevivência anti-repetição** | `count(era_event_resolved[outcome in ("survived","cleared")]) / count(era_event_triggered)` | **55% a 85%** | < 40%: frustrante; > 95%: inofensivo |

### 5.3 Retenção (D1 / D7) e Funil de Monetização Cosmética (Decisões Pablo)

| KPI | Fórmula exata | Meta inicial (beta/pós-greybox) | Observação |
| :--- | :--- | :---: | :--- |
| **Retenção D1 / D7** | `distinct(anon_player_id ativos em D0+k) / distinct(anon_player_id na coorte D0)` (`k = 1, 7`) | D1 ≥ 30% · D7 ≥ 10% | Rotação de 30 dias preserva janela D1/D7; inválido em amostra de 2 testadores |
| **Desbloqueio da Skin Grátis de Isca** | `distinct(anon_player_id com free_bait_skin_unlocked) / distinct(anon_player_id com >= 1 run_ended)` | ≥ 50% nas primeiras 3 runs | Mede clareza da recompensa visual gratuita |
| **Funil Isca → Loja Cosmética** | `count(cosmetic_shop_opened[entry_point in ("free_bait_banner","free_bait_unlock")]) / count(free_bait_skin_unlocked)` | ≥ 20% | Somente cosméticos, **zero pay-to-win** e sem urgência manipulativa |

### 5.4 Engajamento do Ranking entre Amigos (Decisões Pablo)

| KPI | Fórmula exata | Meta inicial (beta/pós-greybox) |
| :--- | :--- | :---: |
| **Visualização pós-run** | `count(friend_rank_viewed[source="post_run"]) / count(run_ended)` | ≥ 30% |
| **Ranking → Nova ofensiva (≤ 2 min)** | `count(run_started até 120 s após friend_rank_viewed na mesma sessão) / count(friend_rank_viewed)` | ≥ 40% |

### 5.5 Exemplo de consulta local (DuckDB sobre `.jsonl`, custo US$ 0)

```sql
-- Pick-rate por poder do Draft 1-de-3 sobre os arquivos locais da pasta telemetry/
WITH ofertas AS (
  SELECT unnest(from_json(json_extract_string(payload, '$.offered_ids'), '["VARCHAR"]')) AS power_id
  FROM read_json_auto('telemetry/session-*.jsonl')
  WHERE event_name = 'draft_offered'
),
escolhas AS (
  SELECT json_extract_string(payload, '$.picked_id') AS power_id
  FROM read_json_auto('telemetry/session-*.jsonl')
  WHERE event_name = 'draft_picked'
)
SELECT
  o.power_id,
  COUNT(*) AS vezes_ofertado,
  (SELECT COUNT(*) FROM escolhas e WHERE e.power_id = o.power_id) AS vezes_escolhido,
  ROUND(100.0 * (SELECT COUNT(*) FROM escolhas e WHERE e.power_id = o.power_id) / COUNT(*), 1) AS pick_rate_pct
FROM ofertas o
GROUP BY o.power_id
ORDER BY pick_rate_pct DESC;
```

---

## 6. Critérios Go / No-Go Baseados em Dados (Ticket 10)

Alinhado a [10-playtest-decisao-go-no-go.md](../tickets/10-playtest-decisao-go-no-go.md), a decisão pós-playtest é registrada em um ADR em `docs/adr/` e um handoff em `docs/handoffs/` combinando **os logs `.jsonl` locais** e **as respostas qualitativas de Felipe e Pablo**.

> [!NOTE]
> **Limite estatístico honesto:** 2 testadores internos (Felipe + Pablo, alvo mínimo de **6 a 10 runs somadas**) **não medem retenção de mercado**, mas detectam rapidamente se o loop de cabo de guerra é divertido, se o pacing de 5–8 min funciona, se o draft empolga e se há quebra de equilíbrio ou telemetria.

| Indicador | **GO** (Vertical Slice / preparação Co-op) | **AJUSTAR** (iterar greybox 1 ciclo) | **NO-GO / PIVOTAR** (repensar loop) |
| :--- | :--- | :--- | :--- |
| **Conclusão T1 / T2 / T3** | T1 ≥ 80%, T2 ≥ 50% e ao menos 1 vitória T3 (ou derrota justa na T3) | T1 entre 50%–79% ou dificuldade claramente descalibrada (T3 fácil demais ou impossível) | T1 < 50% mesmo após ajuste, ou tédio/abandono antes da T2 |
| **Duração mediana da run** | **5 a 8 min** (`300–480 s`) | 3–5 min ou 8–10 min | < 3 min ou > 10 min sem tensão |
| **Recuo tático (`Âncora Temporal`)** | ≥ 15% das runs têm `retreat_triggered` voluntário (ou decisão consciente de arriscar) | 0% por falta de sinalização visual/HUD ou > 60% por punição excessiva | Mecânica de retorno/risco não gera decisão interessante |
| **Replay imediato (≤ 2 min)** | **≥ 60%** das runs encerradas seguem para nova ofensiva em ≤ 120 s | 35%–59% | < 35% e baixa vontade qualitativa de jogar a 2ª run |
| **Draft 1-de-3 (`draft_picked`)** | Nenhuma opção > 70% nem < 10% (em ofertas suficientes) e mudança perceptível no combate | 1–2 poderes dominantes ou fracos demais | Escolhas parecem indiferentes ao gameplay |
| **Sinal qualitativo Felipe + Pablo** | Ambos relatam prazer em avançar/recuar e querem testar **co-op / 2ª era** | Divergência clara ou pedido de ajuste pontual de feeling/controles/HUD | Ambos relatam loop repetitivo mesmo após 1 rodada de ajustes |
| **Saúde da telemetria** | 0 perda silenciosa no `Flush()`, 0 erro de schema, **0 PII** | Pequenos bugs de payload/throttle a corrigir antes do slice | — |

**Regra de governança:** nenhum dos três veredictos autoriza automaticamente escopo de co-op, arte Meshy ou backend; **toda transição exige decisão explícita de Felipe + Pablo no ADR do Ticket 10**.

---

## 7. Privacidade, LGPD e Lista Explícita do que NUNCA Coletar

Em alinhamento à **LGPD (Lei nº 13.709/2018)** — princípios de finalidade, adequação, necessidade (minimização), transparência e prevenção:

- **Controle visível do jogador (`CONFIG. → PRIVACIDADE / DADOS`):**
  - toggle liga/desliga imediato (sem esconder em submenus);
  - resumo curto do que é registrado (eventos de partida, equilíbrio e telas, sempre anônimos);
  - **Rotacionar ID anônimo agora** (gera novo UUIDv4 local e quebra vínculo com registros futuros);
  - **Apagar logs locais** (exclui todos os arquivos em `persistentDataPath/telemetry/`);
  - **Exportar dados locais (.jsonl)** (permite ao jogador inspecionar exatamente o que foi salvo).
- **Retenção limitada:**
  - Fase 1 (local): **7 dias** / **5 MB por arquivo** / **25 MB total**.
  - Fase 2 (proposta futura): **90 dias** para eventos brutos por `anon_player_id`; após isso, manter apenas agregados estatísticos sem identificador.
- **Aviso jurídico honesto:** esta spec define requisitos técnicos e de produto, mas **não substitui revisão jurídica formal** antes de build pública, ativação do `BatchedHttpTelemetrySink` (base legal, política de privacidade, eventual transferência internacional de dados e tratamento de menores de idade).

### Lista explícita do que NUNCA coletar

Qualquer tentativa de incluir um dos itens abaixo em evento, payload ou log de telemetria é **violação de spec**:

- Nome real, sobrenome, apelido ou nome de usuário de conta/plataforma (Steam, Discord etc.).
- Endereço de e-mail, telefone, documento ou endereço postal.
- Endereço IP armazenado ou *fingerprint* de rede (na Fase 2, descartar na borda antes de gravar).
- Localização geográfica precisa (GPS, CEP, cidade, triangulação Wi-Fi/rede).
- Conteúdo de chat, voz, mensagens entre jogadores ou **qualquer campo de texto livre**.
- Identificadores permanentes de hardware (`deviceUniqueIdentifier`, endereço MAC, serial de disco/CPU/placa-mãe, IMEI, Advertising ID).
- Credenciais, senhas, tokens de acesso, cookies, conteúdo de `.env`, chaves de API ou certificados.
- Caminhos absolutos do sistema de arquivos contendo o nome de usuário do SO (nunca enviar diretórios locais no `payload` nem em erros).
- Lista de arquivos, processos ou aplicativos instalados fora do jogo.

---

## 8. Checklist de Testes EditMode (`ChronoCoalition.Tests.EditMode`)

Os testes exercitam apenas as interfaces públicas de `ChronoCoalition.Core` (usando `FakeTelemetrySink` e `ITimeProvider` falso), seguindo a política de [prototipo-greybox-2-semanas.md](./prototipo-greybox-2-semanas.md):

- [ ] **Emissão das costuras de domínio:** verificar que ações públicas em `HealthModel`, `WaveDirector`, `DraftSystem`, `RunEconomy`/`LoadoutState` e `TugOfWarState` emitem os respectivos eventos (`tower_destroyed`, `draft_offered`, `draft_picked`, `weapon_upgraded`, `retreat_triggered`, `run_ended` etc.) com valores coerentes.
- [ ] **Idempotência de encerramento:** `run_ended` é emitido **exatamente 1 vez** por ofensiva, mesmo se derrota e retorno forem acionados no mesmo tick.
- [ ] **Throttling de dano:** múltiplos golpes em `player_damaged` / `anchor_damaged` dentro de 2 s geram apenas **1 evento agregado** (`damage_total` e `hit_count` somados); golpe letal força emissão imediata com `is_lethal = true`.
- [ ] **Envelope e schema completos:** todos os 19 eventos passam na validação contendo os 12 campos obrigatórios, `schema_version` válido, `event_id` único entre emissões, `ts_utc` em UTC terminando com `Z` e `event_name` dentro da allowlist exata de 19 nomes.
- [ ] **Imutabilidade de `TelemetryEvent`:** após emissão, mutações no chamador não alteram o evento registrado no `FakeTelemetrySink`.
- [ ] **Tolerância a falhas do sink:** quando o `FakeTelemetrySink` lança exceção em `Emit` ou `Flush`, o `TelemetryEmitter` não propaga erro nem interrompe o fluxo de domínio.
- [ ] **Opt-out efetivo (`NullTelemetrySink` / `IsEnabled == false`):** desabilitar a telemetria resulta em **0 eventos** encaminhados ao sink e nenhuma fila oculta retida; reabilitar retoma emissões normalmente.
- [ ] **Rotação de `anon_player_id`:** rotacionar (manualmente ou avançando `ITimeProvider` em +30 dias) gera um novo UUIDv4 distinto do anterior, preservando formato válido e sem reutilizar o antigo.
- [ ] **Allowlist anti-PII:** passar `event_name` desconhecido ou chave extra não catalogada no `payload` é rejeitado/ignorado pelo `TelemetryEmitter`.
- [ ] **Varredura automática de ausência de PII:** serializar amostras dos 19 eventos e verificar via asserção automatizada que não há padrão de e-mail, endereço IP, caminho de diretório de usuário do SO, campos de texto livre ou prefixos de credencial/token.
- [ ] **Persistência local (suíte de integração leve do `JsonlLocalTelemetrySink`):** validar formato JSONL (1 JSON válido por linha, UTF-8 sem BOM), rotação acima de **5 MB**, limpeza de arquivos com idade > **7 dias** usando `ITimeProvider` simulado, `Flush()` íntegro no encerramento e remoção completa ao acionar limpeza de dados locais.
