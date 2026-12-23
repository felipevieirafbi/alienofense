# Estudo — Alternativas de Cota de Imagem (Google AI Ultra)

**Data:** 22/12/2026 (manhã)  
**Projeto:** CHRONO COALITION (`C:\AlienOffense`)  
**Objetivo:** Avaliar como continuar produzindo concept arts com **consistência de personagem** usando outras frentes do ecossistema **Google AI Ultra** do Felipe quando a cota nativa do Nano Banana no Antigravity (`image-generator`) entra em `RESOURCE_EXHAUSTED` — **sem gastar créditos nem habilitar APIs faturáveis sem aprovação prévia**.

> [!IMPORTANT]
> **Regra de segurança BYOK (obrigatória):** nunca colar `GEMINI_API_KEY` nas configurações BYOK do Antigravity App (`Settings > Models > API Keys`). Isso sobrescreve a cota nativa **Google AI Ultra 20x**. A chave deve permanecer apenas no ambiente do shell para chamadas explícitas via `gemini-api` CLI ou SDK `google-genai` quando aprovadas.

---

## 1. Diagnóstico Atual Deste PC (Somente Leitura — Zero Gasto)

Contexto real da madrugada de 21→22/12/2026: o gerador nativo `image-generator` do Antigravity opera em **janelas móveis de ~3h–5h** (~40–55 imagens por janela) e atinge `RESOURCE_EXHAUSTED` em maratonas de sprints (~23–26 pranchas por sprint). O Sprint 3 já está em pausa programada aguardando o reset automático às **`~08:35 -03:00`**.

| Recurso local | Estado verificado em 22/12/2026 | Observação prática |
|---|---|---|
| **Antigravity nativo (`image-generator`)** | Em cooldown até `~08:35 -03:00` | Timer de retomada automática do Sprint 3 ativo. |
| **MCP `gflow-cli` (`v0.121.0`)** | Instalado; **25.050 créditos Flow** lidos no perfil padrão | `0` imagens geradas hoje no catálogo local; probe direto sem browser retornou `google_session_only` (pode pedir 1× `gflow auth login` interativo para estabilizar o modo direto). |
| **CLI `gemini-api`** | Instalado; `GEMINI_API_KEY` configurada no ambiente local (redigida) | Travou no Portão 1 com HTTP 429 (`monthly spending cap`) após ~26 imagens em `2K`. |
| **CLI `gcloud`** | Instalado e autenticado na conta Google AI Ultra do Felipe | Projetos existentes presentes; nenhuma API faturável foi habilitada para este jogo. |

---

## 2. Tabela Comparativa Geral

| Via | Modelos de imagem | Cota / Custo real | Referência e consistência | Automação a partir deste PC | Riscos / Termos / IP |
|---|---|---|---|---|---|
| **0. Antigravity nativo** *(linha de base)* | Nano Banana 3 (cota Ultra 20x) | **US$ 0 extra**; janela móvel (~3h–5h) | **10/10** — lê `01-turnaround-regua.png` e refs locais | **Total e paralela** (lotes de 4–5 evita 503) | Menor atrito; pausa natural no reset de ~3h |
| **1. Google AI Studio + Gemini API** | `gemini-nano-banana-3` (1K–8K), `gemini-nano-banana-2.1`, `gemini-3.1-flash-image`, `gemini-3.1-flash-lite-image`, `gemini-3-pro-image` | **US$ 100/mês** em créditos GDP do Ultra 20x (acumuláveis 12m); ~US$ 0,034–0,067 (`1K`), ~US$ 0,05–0,134 (`2K`), ~US$ 0,11–0,24 (`4K`); **Batch API: -50%** | **10/10** — até **14 referências** (`-i` / `files upload`), edição multi-turno, fundo transparente PNG | **Total e paralela** via `gemini-api image` (sem Chromium) | **Free Tier pode usar dados para treino**; Paid Tier/créditos **não** treinam. Exige *spending cap* calibrado |
| **2. Google Flow (`flow.google.com` + `gflow-cli`)** | `nano3` (*Nano Banana 3*, 14 refs), `nano2` (*2.1*, 10 refs), `nano2-lite` (3 refs) · *`nano-pro` aposenta em **22/12/2026**; Imagen 4 fora do menu* | **0 créditos Flow/Veo** para imagens (`t2i`, `i2i`, upscale `2K`)! Usa **3 pools diários separados** incluídos no Ultra | **8,5–9/10** — `reference_images` locais + personagens salvos (`@Nome`) | **Alta via MCP `gflow-cli`**, porém **1 por vez (sequencial)** no mesmo perfil Chromium | Automação cliente sobre app web + reCAPTCHA (não é API oficial): risco de HTTP 403/cooldown (`WafRejectionError`), drift de UI e `reconcile` em falhas |
| **3. App Gemini (Web/Mobile Ultra)** | Nano Banana 3 / 2.1 (roteamento dinâmico) | **US$ 0 extra**; pool dinâmico amplo do Ultra (independente do Antigravity, dividido c/ texto) | **8/10** — múltiplas refs na conversa + refino iterativo | **Baixa / não recomendada** (sem API; subagente `browser` é lento e frágil) | Termos de consumidor; revisar config de atividade/revisão humana; SynthID embutido |
| **4. Whisk / ImageFX (`labs.google/fx`)** | ImageFX (texto→imagem); Whisk (3 slots: Assunto/Cena/Estilo) | **US$ 0 extra** em estáticas (créditos só em animação) | **ImageFX: 2/10** (sem travamento) · **Whisk: 5/10** (ótimo p/ moodboard, ruim p/ gema/braço exato) | **Zero API oficial** (wrappers não-oficiais violam ToS) | Google Labs experimental: sujeito a mudanças/descontinuação; menor garantia comercial/privacidade |
| **5. Vertex AI (Google Cloud)** | Família Gemini Image / Nano Banana (`gemini-nano-banana-3`, `gemini-3.1-flash-image` etc.) + Imagen remanescente (*Imagen 4 standalone descontinuado em meados de 2026*) | Por token de imagem (~US$ 0,034 `1K`, ~US$ 0,05 `2K`, ~US$ 0,11 `4K`; Batch **-50%**; refs ~1.120 tokens/img). Aceita créditos Cloud / US$ 300 Free Trial / GDP | **10/10** — até 14 referências, edição precisa, alta estabilidade RPM/TPM | **Total** via Python `google-genai` (`vertexai=True`) + `gcloud` | **Melhor postura jurídica/IP/SLA** (nunca treina). Risco de fatura se créditos acabarem sem Budget Alert |

---

## 3. Análise Detalhada por Via

### 3.1 Google AI Studio (Interface Web + Gemini API / `gemini-api` CLI)
- **Modelos disponíveis:** `gemini-nano-banana-3` (recomendado, `1K` a `8K`, `--background transparent`, `--task svg_layering`, `--task upscale`), `gemini-nano-banana-2.1`, `gemini-3.1-flash-image` (suporta `512`), `gemini-3.1-flash-lite-image` e `gemini-3-pro-image`.
- **Cota, custo e créditos do Ultra:** a assinatura **Google AI Ultra 20x** concede **US$ 100/mês em créditos Google Developer Program / Cloud** (acumuláveis se não usados, cada parcela válida por 12 meses). O resgate é feito em `aistudio.google.com` (*"Claim monthly credits"*) vinculando a conta Ultra a um billing account.
  - Estimativa prática por imagem: `1K` ~US$ 0,034–0,067 · `2K` ~US$ 0,05–0,134 · `4K` ~US$ 0,11–0,24 (**Batch API reduz em 50%**).
  - Um pacote completo de personagem (~18–20 imagens em `1K`/`2K`) sai por cerca de **US$ 1,00–2,50** — ou seja, os US$ 100/mês cobrem facilmente **750 a 2.500+ imagens/mês** sem tirar dinheiro do bolso.
  - **Causa do HTTP 429 no Portão 1:** foi o *monthly spending cap* configurado na chave/projeto local (após ~26 imagens em `2K`), não necessariamente falta de créditos Ultra. Basta o Felipe verificar se os US$ 100/mês estão resgatados/vinculados e calibrar um teto seguro (ex.: US$ 25–50) com alerta.
- **Referência e consistência:** **10/10** — aceita até **14 imagens de referência** via `-i` (ou `files upload`), edição encadeada (`--previous-interaction-id`) e `--output-mime-type image/png` para manter transparência/sem recompressão JPEG.
- **Automação a partir deste PC:** **total e paralela** via `gemini-api image`. A interface web do AI Studio serve bem para ajustes finos manuais.
- **Riscos e termos:** nunca usar **Free Tier** para arte final comercial (prompts/imagens podem ser usados para melhorar produtos). No **Paid Tier / créditos vinculados**, o conteúdo **não** é usado para treinar modelos. Risco financeiro apenas se o *spending cap* estiver alto ou sem alerta.

### 3.2 Google Flow (`flow.google.com` + MCP `gflow-cli`)
- **Modelos verificados no catálogo ao vivo (`gflow models list`, 22/12/2026):**
  - `nano3` (*Nano Banana 3*): `ref_cap = 14` (recomendado).
  - `nano2` (*Nano Banana 2.1*): `ref_cap = 10` (rápido, ótimo para conceitos/rascunhos).
  - `nano2-lite` (*Nano Banana 2 Lite*): `ref_cap = 3`.
  - **Alertas ao vivo:** `nano-pro` (*Nano Banana Pro*) exibe **`retires_on: 2026-12-22`** (descontinuando hoje — **não depender dele**). `Imagen 4` já foi removido do menu do Flow.
- **Cota e custo (maior achado do estudo):** gerar imagens no Flow (`t2i`, `i2i`, upscale `2K`, criação de personagem com `--face-prompt`) gasta **0 créditos Flow/Veo**. Usa uma **cota diária separada por modelo** inclusa no Ultra, dividida em **3 pools independentes**:
  1. `nano3` em `1K`
  2. `nano3` em `2K`
  3. `nano2` + `nano2-lite` (pool compartilhado)
  - Os **25.050 créditos Flow** atuais da conta ficam **100% preservados** para vídeo Veo/Omni e upscale `4K`.
- **Referência e consistência:** **8,5–9/10** — aceita `reference_images` com arquivos locais (até 14 no `nano3`) e cadastro de personagens persistentes (`@Nome` via `gflow_character_create`). Restrições do host `flow.google.com`: usar projeto existente + arquivos locais; certas combinações de proporção/referência abrem Chromium visível (`headed`); 1–4 imagens por chamada; sem `image batch` neste host.
- **Automação a partir deste PC:** **alta** pelo MCP `gflow-cli` já instalado — **sempre sequencial** (regra obrigatória: **nunca** rodar duas gerações Chromium em paralelo no mesmo perfil). Como o probe wire atual retornou `google_session_only`, pode ser necessário 1× `gflow auth login` no terminal local antes de gerar de forma estável.
- **Riscos e termos:** automação de navegador sobre interface web de consumidor com reCAPTCHA (não é API enterprise). Riscos: bloqueio temporário / HTTP 403 (`WafRejectionError` se disparar rajadas), drift de seletores de UI, termos de consumidor/Labs e obrigação de `reconcile` em falhas ambíguas (nunca reenviar às cegas).

### 3.3 App Gemini (`gemini.google.com` / Mobile — Plano Ultra)
- **Modelos:** família Nano Banana (3 / 2.1) selecionada dinamicamente.
- **Cota e custo:** **US$ 0 extra** (incluso no Ultra). Pool dinâmico compartilhado com texto/raciocínio, porém **independente** da janela do `image-generator` do Antigravity.
- **Referência e consistência:** **8/10** — aceita upload de múltiplas imagens de referência na mesma conversa e correções iterativas em linguagem natural. Menos controle rígido de aspect ratio exato e sem saída automatizada em lote.
- **Automação a partir deste PC:** **baixa / não recomendada** — não há API oficial; dirigir a UI web pelo subagente `browser` é lento, frágil e arrisca CAPTCHA/ToS. Ideal como **escape manual rápido do Felipe** (testar 1 pose, revisar 1 detalhe ou salvar uma prancha urgente).
- **Riscos e termos:** termos de consumidor; vale conferir a configuração de histórico/revisão humana (*"Atividade nos Apps do Gemini"*); SynthID embutido.

### 3.4 Whisk & ImageFX (`labs.google/fx`)
- **Modelos:** **ImageFX** (texto→imagem, família Imagen/Nano Banana) e **Whisk** (remix visual em 3 slots: *Assunto*, *Cena* e *Estilo*).
- **Cota e custo:** inclusos no Ultra sem custo extra para imagens estáticas (animações Whisk Animate consomem créditos).
- **Referência e consistência:**
  - **ImageFX (`2/10`):** inadequado para personagens recorrentes — não trava turnaround multi-referência.
  - **Whisk (`5/10`):** ótimo para **moodboard, paleta e variações de cenário/estilo**, mas fraco para consistência cirúrgica (gema geométrica exata, braço correto da manopla, grades `2×2`/`3×3` sem texto), porque costuma traduzir as imagens enviadas em descrições textuais intermediárias antes de gerar.
- **Automação a partir deste PC:** **nenhuma via canal oficial** (wrappers/scrapers não-oficiais violam ToS). Uso exclusivamente manual.
- **Riscos e termos:** ferramentas experimentais do **Google Labs** (podem mudar ou sair do ar sem aviso, menor previsibilidade comercial/privacidade que API paga ou Vertex AI, SynthID).

### 3.5 Vertex AI (Google Cloud com Créditos)
- **Modelos:** família **Gemini Image / Nano Banana** (`gemini-nano-banana-3`, `gemini-3.1-flash-image` etc., conforme região) e modelos Imagen remanescentes (*nota:* o **Imagen 4** standalone foi descontinuado em meados de 2026, com migração para a linha Nano Banana).
- **Cota e custo:** cobrança por token de imagem com ótimo custo em escala global (~US$ 0,034 em `1K`, ~US$ 0,05 em `2K`, ~US$ 0,11 em `4K`; **Batch/Flex -50%**; referências contam ~1.120 tokens de entrada cada). Aceita créditos Google Cloud (US$ 300 Free Trial em conta nova elegível, US$ 100/mês do Ultra/GDP se vinculados ao billing account, ou programas para startups no futuro).
- **Referência e consistência:** **10/10** — mesmos recursos multimodais de até 14 referências, edição precisa e cotas (RPM/TPM) muito mais previsíveis.
- **Automação a partir deste PC:** **total** via Python `google-genai` (`vertexai=True`) + `gcloud` já instalado e autenticado neste PC — depende apenas de aprovação do Felipe para escolher/criar um projeto dedicado, vincular créditos, habilitar `aiplatform.googleapis.com` e configurar *Budget Alert*.
- **Riscos e termos:** **melhor postura jurídica, comercial e de propriedade intelectual** (dados nunca usados para treino, SLA enterprise, governança de projeto). Principal risco: cobrança real após esgotar créditos se não houver alerta/teto de orçamento.

---

## 4. Recomendação Prática de Rodízio (CHRONO COALITION)

Ordem recomendada para manter o ritmo de concept arts com **custo real mínimo** e **consistência travada**:

1. **Camada 1 — Padrão (US$ 0 extra):** **Antigravity nativo (`image-generator`)** em lotes de **4–5 subagentes** (evita HTTP 503). Já provou qualidade 10/10 nos Sprints 2, 4 e 5.
2. **Camada 2 — Escape gratuito imediato (0 créditos Flow / US$ 0):** **Google Flow via MCP `gflow-cli`** (sequencial, 1 geração por vez no perfil), alternando os **3 pools diários extras**:
   - `nano3` (`1K`) para pranchas de personagem/eras com até 14 referências → `nano3` (`2K`) para splash/finais → `nano2` para conceitos e explorações rápidas.
   - *Preserva integralmente os 25.050 créditos Flow para vídeo/upscale 4K.*
3. **Camada 3 — Turbo paralelo dentro dos créditos do Ultra (US$ 0 do bolso até US$ 100/mês):** **Gemini API (`gemini-api` CLI)** depois que o Felipe confirmar o resgate dos **US$ 100/mês** no AI Studio e ajustar um *spending cap* seguro (ex.: US$ 25–50). Ideal para maratonas urgentes, lotes paralelos, sprites com **`--background transparent`**, saídas `2K`/`4K` e **Batch API (-50%)**.
4. **Camada 4 — Produção comercial / estúdio (pós-protótipo, com Pablo):** **Vertex AI** para SLA, contratos claros de IP/privacidade e escala com créditos Cloud/Startups.
5. **Camada 5 — Apoio manual do Felipe:** **App Gemini Ultra** (ajustes rápidos pontuais) e **Whisk** (apenas moodboard/exploração solta — nunca para travar turnaround ou gemas).
6. **Fallback sem pressa:** timer automático (`schedule`) aguardando o reset de ~3h da cota nativa, exatamente como foi feito na madrugada de 22/12.

---

## 5. O Que o Antigravity Consegue Executar Sozinho Daqui

| Via | Executa sozinho hoje? | Pré-requisito único do Felipe |
|---|---|---|
| **Antigravity nativo (`image-generator`) + timer `schedule`** | **Sim (agora)** | Nenhum — já em uso e retomando o Sprint 3 às `~08:35`. |
| **Google Flow via MCP `gflow-cli`** (0 créditos Veo, sequencial) | Quase | Aprovar o uso da via + rodar 1× `gflow auth login` no terminal se o modo direto seguir como `google_session_only`. |
| **Gemini API (`gemini-api` CLI)** (paralelo, transparência, `2K`/`4K`, Batch -50%) | Não (travado em 429) | Conferir/resgatar os **US$ 100/mês** no AI Studio e aprovar/ajustar o *monthly spending cap*. |
| **Vertex AI (`google-genai` + `gcloud`)** | Não | Aprovar projeto dedicado, vínculo de créditos/billing, ativação de `aiplatform.googleapis.com` e *Budget Alert*. |
| **App Gemini Web / Whisk / ImageFX** | Não recomendado | Uso manual pelo Felipe (sem API oficial; risco de CAPTCHA e ToS). |

---

## 6. Próximos Passos Sugeridos (Quando Felipe Acordar)
- **Opção zero-gasto imediata:** aprovar ligar o **Google Flow (`gflow-cli`)** como Camada 2 (apenas confirmando a sessão com `gflow auth login` se necessário) — desbloqueia 3 pools diários extras sem gastar os 25.050 créditos Flow.
- **Opção turbo dentro do plano:** checar em `aistudio.google.com` se os **US$ 100/mês** do Ultra 20x estão ativos e definir um teto mensal seguro na chave antes de religar o `gemini-api` CLI.
- **Enquanto isso:** nenhum crédito foi gasto, nenhuma API foi habilitada e o timer do Sprint 3 segue rodando normalmente.
