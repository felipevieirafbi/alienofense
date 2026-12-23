# Preparação da Fase 3 — Arte 3D via Meshy (`CHRONO COALITION`)

> [!WARNING]
> **Status:** **`PROVISÓRIO — AGUARDANDO APROVAÇÃO PEÇA A PEÇA DO FELIPE (ZERO CRÉDITO GASTO)`**  
> **Pacote executável de orçamento & prompts (`get_balance` real + `list_tasks` + FBX/LFS + `get_hierarchy`):** ver [orcamento-prompts-fase-3-provisorio.md](../entregas/fase-3-preparacao/orcamento-prompts-fase-3-provisorio.md) *(valores de `227–230` créd. base / `377–385` c/ re-roll substituem as faixas preliminares abaixo).*  
> **Governança:** zero chamadas pagas ao Meshy, zero `.fbx`/`.glb` importados em `Assets/`, zero commit/push/publicação e zero PII neste documento.  
> **Referência máxima:** Bíblia v3.4 ([logo-v3-04.png](../arte/logo-v3/principais/logo-v3-04.png) · [gemas-das-seis-racas.md](../design-pack/gemas-das-seis-racas.md)) · Pipeline: [meshy-hero-pipeline/SKILL.md](../../.agents/skills/meshy-hero-pipeline/SKILL.md) · Portão mobile: [mobile-perf-gate/SKILL.md](../../.agents/skills/mobile-perf-gate/SKILL.md).

---

## 1. Estado Atual da Conta e do Pipeline Meshy

| Item | Registro verificado no projeto | Observação / ação prévia |
|---|---|---|
| **MCP hospedado** | `https://mcp.meshy.ai/mcp` (`plugin meshy 0.1.0`, ativo e autenticado) | Consultas `get_balance` e `get_account` são gratuitas; manter zero chamada paga sem OK do Felipe ([relatorio-stack-unity-agente.md](../entregas/fase-0-1/relatorio-stack-unity-agente.md)). |
| **Saldo verificado** | **`1.891` créditos** (`tier: premium`, `downloads: unlimited`; `meshy-7` até `8k`, `meshy-n1` `2k`) | Leitura read-only em `23/12/2026` (`get_balance` + `list_tasks`): **`125` modelos** (último em **`2026-12-14 02:37:53 UTC`**) e **`0` imagens** → **`0` gastos do projeto**. Difere em `-900` dos **`2.791`** anotados em `22/12` no painel web — confirmar extrato web antes do Lote 1. |
| **Validade / renovação (`12/01/2027`)** | Renovação do plano **Meshy Premium em `12/01/2027` sobe para `R$ 216/mês`** ([perguntas-para-definir-com-amigo.md](../design-pack/perguntas-para-definir-com-amigo.md#L29)) | **Nota honesta:** o registro histórico da coordenação também cita um alerta de **`1.691` créditos expirando em `12/01/2027`**, porém esse número **`1.691` não consta em nenhum `.md` de `docs/`** (verificado em disco). Confirmar diretamente no painel Meshy + `get_balance`/`get_account` antes de aprovar qualquer geração. |
| **Expiração de 3 dias (API Meshy)** | **REGRA CRÍTICA:** assets gerados pela API Meshy são apagados dos servidores em **3 dias** | Baixar o `.fbx` (e texturas PBR, se aplicável) para `Assets/Art/Models/<categoria>/<nome>/` **na mesma sessão** em que for gerado. Nunca guardar apenas URL remota. |
| **Custo pré-aprovado peça a peça** | Proibido chamar ferramentas pagas sem aprovação explícita por peça ([AGENTS.md](../../AGENTS.md)) | Inclui `text_to_3d_preview`, `text_to_3d_refine`, `image_to_3d`, `texture_model`, `remesh_model`, `rig_model`, `animate_model`, `text_to_motion`, `image_to_relief`, `text_to_image` e `image_to_image`. |
| **Compatibilidade Unity `6000.7.1f1`** | `meshy-for-unity-0.2.5.unitypackage` importou e compilou limpo em projeto descartável (**`0` erros `CS*`**, `2` warnings `CS0618` em `MeshyBridgeWindow.cs`) | O plugin **não está instalado** em `C:\AlienOffense` (`Assets/ai.meshy` ausente). **Fluxo padrão recomendado:** **fallback `.fbx` direto** (`download_model` → `Assets/Art/Models/...` + script Editor para escala/materiais URP), evitando depender de ponte TCP/plugin. |
| **Pasta destino e Git LFS** | `Assets/Art/Models/` ainda **não existe** (`0` `.fbx`/`.glb`/`.obj` hoje); [.gitattributes](../../.gitattributes) rastreia `*.fbx`, `*.glb`, `*.gltf`, `*.obj`, `*.png` em LFS (`git-lfs/3.8.1`, `Force Text`, `Visible Meta Files`) | **2 dry-runs validados (`0` Meshy):** (1) `BanyanTree.fbx` (`462.272 B`, `EXIT=0`) e (2) **Onda A9** via [ChronoModelImportPipeline.cs](../../Assets/Scripts/Editor/ChronoModelImportPipeline.cs) + [pipeline-dryrun-report.json](../entregas/fase-3-preparacao/pipeline-dryrun-report.json) (**`6/6` invariantes**: escala `2,90→1,45 m`, pivô `0,00 m`, `URP/Lit` instanced, `LOD0=192 / LOD1=72`, `CapsuleCollider`, `isReadable=false`, `Force Text`, `LFS_OK`, limpeza `MODELS_LEFTOVER=0`). |
| **Uso comercial e lojas** | Plano pago Meshy Premium permite uso comercial privado sem atribuição ([perguntas-para-definir-com-amigo.md](../design-pack/perguntas-para-definir-com-amigo.md#L29)) | Se houver publicação na Steam, declarar uso de conteúdo de IA visível no *Content Survey*. |

---

## 2. Fila Priorizada de Geração 3D — Lote 1 (Era 1 + Base Essenciais)

> [!IMPORTANT]
> **Valores sincronizados com `get_balance` ao vivo (`23/12/2026`):** ver tabela completa de preços da API e prompts prontos em [orcamento-prompts-fase-3-provisorio.md](../entregas/fase-3-preparacao/orcamento-prompts-fase-3-provisorio.md). **Nenhum crédito será gasto** sem OK peça a peça do Felipe.

| Prio | Peça (categoria) | Referência oficial Bíblia v3.4 | Escala / collider (`1 u = 1 m`) | Orçamento mobile (`LOD0` / `LOD1` tris) | Textura (Android ASTC / PC) | Custo real API `get_balance` *(base / c/ 1 re-roll)* | Caminho destino |
|---|---|---|---|---|---|---|---|
| **P1** | **Grey** *(herói principal + gema hexagonal `#38B6FF` no peito + halo dorsal pessoal de 3 esferas + Luva de Pulso direita)* | [ficha-grey.md](../arte/personagens/grey/ficha-grey.md) · [01-turnaround-regua.png](../arte/personagens/grey/aprovados/01-turnaround-regua.png) · [02-silhueta-preta.png](../arte/personagens/grey/aprovados/02-silhueta-preta.png) · [05a-movimento-locomocao.png](../arte/personagens/grey/aprovados/05a-movimento-locomocao.png) · [gemas-das-seis-racas.md](../design-pack/gemas-das-seis-racas.md) | `1,45 m` / `r = 0,45 m` ([BiblePalette.cs](../../Assets/Scripts/Core/BiblePalette.cs)) | `8.000–12.000` / `3.500–5.500` | `1024 px` base/normal (ASTC 6×6) · `512 px` halo/props | **`50–53` créd.** *(img→3D `30` + remesh `5` + check `1` + rig c/ walk+run `5` + 3–4 anims `9–12`)* · c/ 1 re-roll: **`80–88`** | `Assets/Art/Models/Heroes/Grey/` |
| **P2** | **Homem de Clava** *(inimigo corpo a corpo Era 1)* | [ficha-era-1-primitiva.md](../arte/eras/era-1-primitiva/ficha-era-1-primitiva.md) · [02-humanos-unidades.png](../arte/eras/era-1-primitiva/aprovados/02-humanos-unidades.png) *(quadrante sup. esq.)* | `~1,70 m` / `r = 0,45 m` *(conferir contra Grey `1,45 m`)* | `2.500–4.500` / `1.000–1.800` | `512 px` (ASTC 6×6) | **`46` créd.** *(img→3D `30` + remesh `5` + rig `5` + 2 anims `6`)* · c/ 1 re-roll: **`76`** | `Assets/Art/Models/Enemies/Era01/Clubman/` |
| **P3** | **Atirador de Estilingue** *(inimigo à distância Era 1)* | [ficha-era-1-primitiva.md](../arte/eras/era-1-primitiva/ficha-era-1-primitiva.md) · [02-humanos-unidades.png](../arte/eras/era-1-primitiva/aprovados/02-humanos-unidades.png) *(quadrante sup. dir.)* | `~1,65 m` / `r = 0,42 m` *(conferir contra Grey `1,45 m`)* | `2.500–4.500` / `1.000–1.800` | `512 px` (ASTC 6×6) | **`46` créd.** *(img→3D `30` + remesh `5` + rig `5` + 2 anims `6`)* · c/ 1 re-roll: **`76`** | `Assets/Art/Models/Enemies/Era01/Slinger/` |
| **P4** | **Uga, o Primeiro Teimoso** *(chefe Era 1 + clava gigante c/ pedra + pedra de arremesso)* | [ficha-era-1-primitiva.md](../arte/eras/era-1-primitiva/ficha-era-1-primitiva.md) · [04-lider-uga.png](../arte/eras/era-1-primitiva/aprovados/04-lider-uga.png) | `~2,60–2,80 m` *(presença de chefe na Arena `Ø 22 m`)* | `6.000–9.500` / `2.500–4.500` | `1024 px` (ASTC 6×6) · clava `512 px` | **`50` créd.** *(img→3D `30` + remesh `5` + check `1` + rig `5` + 3 anims `9`)* · c/ 1 re-roll: **`80`** | `Assets/Art/Models/Bosses/Era01/Uga/` |
| **P5** | **Grande Fogueira / Totens Tribais** *(torre geradora T1–T3)* | [ficha-era-1-primitiva.md](../arte/eras/era-1-primitiva/ficha-era-1-primitiva.md) · [03-torre-grande-fogueira.png](../arte/eras/era-1-primitiva/aprovados/03-torre-grande-fogueira.png) · [MapCatalog.cs](../../Assets/Scripts/Core/MapCatalog.cs) | `T1`: `Ø 6 × 8,0 m` · `T2`: `Ø 6 × 8,5 m` · `T3`: `Ø 6 × 9,0 m` (`450/750/1.100 HP`) | `4.000–7.000` / `1.500–3.000` *(sem chama assada)* | `1024 px` torre base / `512 px` totens/tambores (ASTC 6×6) | **`35` créd.** *(1 estado **Íntegra**: img→3D `30` + remesh `5`; c/ re-roll **`65`**)* · ou **`105` créd.** *(3 estados completos; c/ re-roll **`135–195`**)* | `Assets/Art/Models/Towers/Era01/Bonfire/` |
| **P6** *(opcional)* | **Props-chave Era 1** *(Caverna, Ponte, Árvore, Rocha)* | [01-diorama-vale-primitivo.png](../arte/eras/era-1-primitiva/aprovados/01-diorama-vale-primitivo.png) · [03b-mapa-base-coalizao-arte-isometrica.png](../arte/mapas/03b-mapa-base-coalizao-arte-isometrica.png) | Variável por instância (`GPU Instancing`) | `500–2.500` / `250–1.000` | `512 px` (ASTC 6×6 / atlas compartilhado) | **`60–140` créd.** *(2–4 peças × `30–35` créd.)* · c/ 1 re-roll: **`120–200`** | `Assets/Art/Models/Environment/Era01/` |

### Resumo de orçamento (`get_balance` real) — Lote 1
- **Essenciais `P1–P5` (torre *Íntegra* + estados modulares no Unity):** **`227–230` créditos** (sem re-roll) · **`377–385` créditos** (com 1 re-roll por peça).
- **Se incluir 3 estados completos da torre no Meshy (`+70` créd.):** **`297–300` créditos** (base) · **`447–515` créditos** (c/ re-roll).
- **Se incluir `P6` completo (4 props Era 1):** **`367–370` créditos** (base) · **`577–585` créditos** (c/ re-roll).
- **Observação sobre `P6` (procedural já basta?):** `Assets/Art/Meshes/` já possui malhas procedurais rodando a **`60,00 / 59,94 FPS`** (Visual A11) e **`60,00 / 59,91 FPS`** (`res Era 1 = 544,38 MB`, Fase 2 A13) em `CoalitionBase` e `Era01_Primitiva` (**`59,93/59,92` `20:9` · `59,91/59,83` `4:3`**, `EditMode 57/57`, `PlayMode 23/23` pós-A13; [relatorio-visual-era1-base-provisorio.md](../entregas/fase-0-1/relatorio-visual-era1-base-provisorio.md)). Recomenda-se **priorizar `P1–P5` primeiro** e só acionar `P6` se sobrar folga no orçamento aprovado ou se o visual facetado ainda incomodar após polir shader/paleta.

### Restrições específicas de arte para acertar de primeira no Meshy
- **Grey (`P1`):** travar **3 dedos longos totais por mão** (corrigindo a observação da ficha sobre 4 dígitos nas artes 2D); ***Luva de Pulso* sempre no antebraço direito**; **halo dorsal de 3 orbes-lente é pessoal do Grey** (não confundir com a moldura externa das 6 gemas da Logo v3); gema **hexagonal `#38B6FF` *flat-glow*** no peito (sobrepor/encaixar [Gem_01_Hexagon.asset](../../Assets/Art/Meshes/Gem_01_Hexagon.asset) no Unity se o Meshy perder nitidez do hexágono).
- **Homem de Clava (`P2`) e Atirador (`P3`):** recortar cada personagem isolado de [02-humanos-unidades.png](../arte/eras/era-1-primitiva/aprovados/02-humanos-unidades.png) antes de enviar como referência `image_to_3d`; avaliar **clava/estilingue separados** para facilitar reaproveitamento do corpo humanoide base em futuras eras (estratégia citada em [conceito-alien-offense.md](../design-pack/conceito-alien-offense.md#L22)).
- **Uga (`P4`):** já existe `Mesh_UgaClub.asset` procedural; testar se a clava gigante de pedra facetada sai limpa acoplada ou como prop separado no socket da mão direita + pedra de arremesso na esquerda.
- **Grande Fogueira (`P5`):** na prancha `03`, o painel *Rachada* mostra a cabeça entalhada do totem esquerdo **flutuando** — **não replicar flutuação no 3D** (apoiar na plataforma ou manter presa por lasca até o estado *Destruída*). **Não assar fogo sólido na malha:** manter a chama dinâmica usando `ChronoStylizedFire.shader` já calibrado sem estouro ACES.

### Pendências pré-Fase 3 que NÃO exigem créditos Meshy (`0` créd.)
Do [relatorio-visual-era1-base-provisorio.md](../entregas/fase-0-1/relatorio-visual-era1-base-provisorio.md):
1. ~~Rótulo `UGA · CHEFE` encoberto por `TORRES RESTANTES: 3/3` no enquadramento `08`~~ → **RESOLVIDO em `[Vigia 02:05]`** (`(3,85; 2,85; -0,40)`, confirmado visível e nítido em [08-era-01-gargalo-arena.png](../entregas/fase-0-1/08-era-01-gargalo-arena.png) e `comparacao-04`).
2. ~~Warning não-fatal DX11/DX12 em `ChronoEra1Ground.shader:122` (`EnvZero`)~~ → **RESOLVIDO nas Ondas A4–A6** (`min(d * d, 20.0)` + `cliffBand` atenuado no platô, **`0` warnings/erros de shader** no setup `unity_setup_a6.log` e nos builds Android/Windows pós-A6).
3. ~~Contraste/costura reta de `RP1..RP3`, `BuildSlots` planos, penhasco escuro/fino, halo escuro do Grey, cavernas/fauna Era 1, `Bancada de Armas` tangenciando a barra de gemas em `04`, Âncora × `Portão Zero`, fresta de sombra perto de `T1` e recuo em `C2`~~ → **MITIGADOS nas Ondas A4–A6** (`Top-Center` 6 gemas na Base, `Portão Zero` separado c/ rótulo no arco, `FlankTopCap` `Era1Ground` no platô `+1,5 m`, `OrganicCliffSkirt` denso sem `jitterX`, `C2` suavizado, `BuildSlots` esculpidos, `BackHaloArc` removido, `Cave_MidValleyEast` + fauna ambiente, `<output>` sanitizado nos 3 XMLs NUnit; permanecem apenas estética low-poly/`+1,5 m` pré-Meshy e ressalvas menores em `01-combate-era1.png`).

---

## 3. Lotes Futuros *(Fora do Orçamento Imediato até Validar o Lote 1)*

Só entram em pauta após o Lote 1 ser baixado, importado, aprovado em `screenshot-review` e validado no `mobile-perf-gate`:

- **Lote 2 — Outros 5 heróis (`BiblePalette.cs` / gemas `2h → 10h`):**
  - **Reptiliano (`2h`):** `2,25 m / r = 0,72 m` · triângulo âmbar `#FFB02E` · [01-turnaround-regua.png](../arte/personagens/reptiliano/aprovados/01-turnaround-regua.png)
  - **Arcturiano (`4h`):** `2,00 m / r = 0,50 m` · gota ciano-claro `#7FE7DC` · [01-turnaround-regua.png](../arte/personagens/arcturiano/aprovados/01-turnaround-regua.png)
  - **Anunaki (`6h`):** `2,55 m / r = 0,85 m` · quadrado dourado `#D9A441` · [01-turnaround-regua.png](../arte/personagens/anunaki/aprovados/01-turnaround-regua.png)
  - **Mantis (`8h`):** `1,75 m / r = 0,50 m` · oval verde-limão `#A6E22E` · [01-turnaround-regua.png](../arte/personagens/mantis/aprovados/01-turnaround-regua.png)
  - **Nórdico (`10h`):** `1,95 m / r = 0,48 m` · losango violeta `#8B7CFF` · [01-turnaround-regua.png](../arte/personagens/nordico/aprovados/01-turnaround-regua.png)
- **Lote 3 — Naves oficiais, armas e torres colocáveis dos heróis:**
  - **6 naves oficiais** (ex.: disco cerâmico do Grey com gema hexagonal `#38B6FF`): [grey/09-nave-sabotagem.png](../arte/personagens/grey/aprovados/09-nave-sabotagem.png) · [reptiliano/09-nave-sabotagem.png](../arte/personagens/reptiliano/aprovados/09-nave-sabotagem.png) · [arcturiano/09-nave-sabotagem.png](../arte/personagens/arcturiano/aprovados/09-nave-sabotagem.png) · [anunaki/09-nave-sabotagem.png](../arte/personagens/anunaki/aprovados/09-nave-sabotagem.png) · [mantis/09-nave-sabotagem.png](../arte/personagens/mantis/aprovados/09-nave-sabotagem.png) · [nordico/09-nave-sabotagem.png](../arte/personagens/nordico/aprovados/09-nave-sabotagem.png).
  - **Armas extras do Grey** (`Lança Neural`, `Canhão de Estase`, `Extrator de Espécimes`) e **3 torres colocáveis** (`Torre de Estase`, `Antena de Controle Mental`, `Pilar de Levitação`).
- **Lote 4 — Restante da Era 1 + Base + Eras 2–10 + skins cosméticas:**
  - *Xamã da Tribo*, *Mamute Domesticado + Caçador de Lança* (mini-chefe) e eventual *Caçador com lança* a pé independente; fauna ambiente (`veados`, `coelhos`, `peixinhos` da `01-diorama`).
  - Props detalhados da Base (`Âncora Temporal`, `Portão Zero`, `Bancada de Armas`, `Ranking/Arquivo`, `Boneco de Treino`).
  - **Eras 2–10** (`era-2-egito` até `era-10-cascata` em `docs/arte/eras/`) e skins cosméticas (mantendo sempre silhueta e gema oficial travadas).

---

## 4. Checklist de Aprovação do Felipe Antes de Qualquer Geração

- [ ] **Saldo e validade confirmados:** rodar `get_balance` / `get_account` (gratuito) + checar painel Meshy sobre diferença `1.891` vs. `2.791`, possível lote de **`1.691` expirando em `12/01/2027`** e renovação de **`R$ 216/mês`**.
- [ ] **Orçamento máximo aprovado:** definir teto em créditos para o Lote 1 e limite máximo de re-rolls por peça antes de interromper e revisar.
- [ ] **Prioridade exata confirmada:** aprovar ordem (`P1 → P2 → P3 → P4 → P5`, decidindo se começa por piloto único com **`Grey`** e se **`P6` árvore/rocha** entra no Lote 1 ou fica fora).
- [ ] **Estratégia da `Grande Fogueira` (`P5`):** escolher entre `1` modelo base *Íntegra* (+ estados *Rachada/Destruída* compostos no Unity) vs. `3` estados completos gerados no Meshy.
- [ ] **Estratégia de armas em `P2`/`P3`/`P4`:** confirmar se clava/estilingue/clava de Uga serão **props separados** (mais modular/reutilizável) ou acoplados à malha.
- [ ] **Estilo e textura aprovados:** **`hand-painted stylized MOBA`** (formas legíveis de longe, color blocking limpo, zero realismo/ruído fino, zero barra de HP/texto embutido).
- [ ] **Destino e formato confirmados:** `.fbx` (+ texturas PBR reduzidas para `1024`/`512` ASTC) salvos em `Assets/Art/Models/<categoria>/<nome>/`, importados via **fallback FBX direto** (`URP/Lit`, sem instalar `meshy-for-unity-0.2.5` no repo principal por ora) e versionados via Git LFS.
- [ ] **Aprovação explícita da 1ª peça:** autorizar por escrito qual peça será cotada e gerada primeiro (nunca disparar lote inteiro sem validar o 1º resultado).

---

## 5. Riscos e Mitigações

| Risco | Impacto | Mitigação obrigatória |
|---|---|---|
| **Expiração de 3 dias dos assets na API Meshy** | Perda definitiva do arquivo pago no servidor | Baixar `.fbx` e texturas para `Assets/Art/Models/...` **na mesma sessão**; conferir integridade em disco e `.meta` antes de fechar a rodada; nunca manter só URL remota. |
| **Divergência de saldo / renovação `12/01/2027` (`R$ 216/mês`)** | Gasto imprevisto ou perda de créditos antes de vencer | `get_balance` + `get_account` gratuitos antes de cada peça; teto aprovado por lote; validar piloto `Grey` antes de gastar no resto. |
| **Inconsistência da gema oficial (`12h → 10h`) ou anatomia canônica** | Desvio da Bíblia v3.4 (forma/cor da gema, 4 dedos, Luva no braço errado, totem flutuante) | Conferir cada preview/textura contra [gemas-das-seis-racas.md](../design-pack/gemas-das-seis-racas.md) e fichas; substituir/sobrepor gemas peitorais com `Gem_01_Hexagon.asset`..`Gem_06_Diamond.asset` no Unity para nitidez *flat-glow* sem estourar bloom ACES. |
| **Orçamento de memória, tamanho e FPS mobile** | Queda abaixo de `60 FPS`, APK inflado ou picos de GC | Seguir [mobile-perf-gate/SKILL.md](../../.agents/skills/mobile-perf-gate/SKILL.md): `Mobile_RPAsset` (`renderScale = 0.8`, `MSAA = 1x`, sombras `1024`, `45 m`, `1` cascata, `SRP Batcher`, `GPU Instancing`), `60 FPS` (`min >= 55`, `p95 <= 16,7 ms`), `LOD0`/`LOD1`, `maxTextureSize` `1024`/`512` ASTC, zero `Read/Write Enabled` desnecessário, pooling, `Profile Analyzer`/`Memory Profiler` e smoke build Android (**`67,44 MB` pós-Onda A11 `Development`**; `68,51 MB` na A6; `51,43 MB` na Fase 2; `48,25 MB` no smoke inicial da stack). |
| **Rigging, escala ou pés afundando/flutuando** | Animação quebrada ou collider desalinhado | Validar `1 u = 1 m` contra [BiblePalette.cs](../../Assets/Scripts/Core/BiblePalette.cs) e [MapCatalog.cs](../../Assets/Scripts/Core/MapCatalog.cs); usar `Humanoid` apenas se os ossos passarem validação (senão `Generic`); checar `Stand on Ground` e auditar em cena via `screenshot-review`. |
| **Re-rolls caros por referência ambígua** | Estouro do orçamento do Lote 1 | Gerar sempre a partir de turnaround/recorte limpo sem texto; aprovar **preview de malha** antes de pagar refine/textura/rig/animação. |
| **Binários fora do LFS ou registro de IA pendente** | Repositório inchado ou pendência futura na Steam | Confirmar regras em [.gitattributes](../../.gitattributes) (`*.fbx`, `*.glb`, `*.png` no LFS) e manter tabela de rastreio por peça (referência Bíblia, custo real em créditos, data de download local, sem PII). |
