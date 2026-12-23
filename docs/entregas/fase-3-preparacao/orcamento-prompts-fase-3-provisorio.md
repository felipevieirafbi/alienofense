# Orçamento e Prompts Prontos — Preparação da Fase 3 (`CHRONO COALITION`)

> **Status:** **`PROVISÓRIO — AGUARDANDO APROVAÇÃO PEÇA A PEÇA DO FELIPE (ZERO CRÉDITO GASTO)`**  
> **Data:** 23/12/2026 · **Base Git (`HEAD`):** `2b317a9` *(zero commit, zero push, zero publicação)*  
> **Governança:** zero chamada paga ao Meshy, zero compra, zero `.fbx`/`.glb` deixados em `Assets/`, zero PII *(e-mail da conta e caminhos de usuário do SO omitidos)* e zero preços/monetização inventados.  
> **Referência máxima:** Bíblia v3.4 ([logo-v3-04.png](file:///C:/AlienOffense/docs/arte/logo-v3/principais/logo-v3-04.png) · [gemas-das-seis-racas.md](file:///C:/AlienOffense/docs/design-pack/gemas-das-seis-racas.md)) · Pipeline: [meshy-hero-pipeline/SKILL.md](file:///C:/AlienOffense/.agents/skills/meshy-hero-pipeline/SKILL.md) · Spec complementar: [preparacao-fase-3-meshy-provisoria.md](file:///C:/AlienOffense/docs/specs/preparacao-fase-3-meshy-provisoria.md).  
> **Pré-requisito verificado (Fase 2):** [relatorio-fase-2-provisorio.md](file:///C:/AlienOffense/docs/entregas/fase-2/relatorio-fase-2-provisorio.md) — **`PROVISÓRIO — portão aberto`** *(zero defeito bloqueante: **`57/57`** EditMode, **`23/23`** PlayMode incluindo VFX/telegraph, graça pós-draft, câmera adaptativa, fila `_pendingDrafts`, save local `progress.json`, input teclado/toque e `SettingsStore`, `<output>` sanitizado `PII=0` real, `60,00/59,91 FPS` Fase 2 A13 (`res Era 1 = 544,38 MB`) · `60,00/59,94 FPS` Visual A11 · `59,93/59,92` `20:9` · `59,91/59,83` `4:3`, telemetria `36 == 36` `PII=0`, QA mobile `8/8` limpo com pill `60 FPS`, pipeline importação dry-run **`6/6` invariantes + `LFS_OK`**, Windows **`126,65 MB` / `132.802.657 B`** (A13), Android APK smoke **`67,44 MB` / `70.716.143 B`** (A11))*.

---

## 1. Auditoria Somente Leitura do Saldo Meshy (`1.891` vs. `2.791` — `0` Gastos)

Consultas gratuitas executadas ao vivo via MCP hospedado `meshy_meshy` (`get_balance`, `get_account` e `list_tasks`):

| Campo verificado | Valor real (`23/12/2026`) | Evidência / observação |
|---|---|---|
| **Plano / tier** | **`premium`** (`can_download=true`, `can_view_3d=true`, `downloads: unlimited`) | Texturas `meshy-7` (`2k`/`4k`/`8k`) e `meshy-n1` (`2k`); `geometry_resolutions`: `standard`, `2k`, `4k`. |
| **Saldo reportado pela API (`get_balance`)** | **`1.891` créditos** | Valor idêntico ao lido na sessão da stack (`1.891`). *(E-mail da conta omitido por regra `PII=0`.)* |
| **Saldo conferido por Felipe em `22/12` (web)** | **`2.791` créditos** (`1.691` expirando em `12/01/2027`) | Diferença de **`-900` créditos** (`1.891 = 1.691 + 200`, ou seja, exatamente os `1.691` do lote de vencimento + `200` de cota base/adicional). |
| **Histórico de modelos (`list_tasks`, `models`)** | **`125` modelos** — tarefa mais recente: **`2026-12-14 02:37:53 UTC`** | **8 dias antes** do início da construção Unity/Fase 2 (`22–23/12/2026`). **Prova objetiva de `0` créditos gastos pelo projeto.** |
| **Histórico de imagens (`list_tasks`, `images`)** | **`0` imagens** | Nenhuma imagem gerada ou enviada no Meshy por este projeto. |

### Explicação honesta da diferença (`1.891` na API vs. `2.791` no painel web)
- **Confirmado:** nenhuma geração 3D ou de imagem ocorreu após **`14/12/2026 02:37 UTC`** — portanto **`0` créditos foram gastos** durante as Fases 0, 1, A3 e 2.
- **Hipóteses prováveis para os `-900` créditos (a confirmar por Felipe no extrato web do Meshy antes de gastar):**
  1. Separação entre o **bucket reportado pelo endpoint da API/MCP (`get_balance`)** (ex.: créditos de assinatura/API `1.691 + 200`) e **créditos bônus/promocionais ou saldo separado no painel web**.
  2. Consumo manual em outra sessão/experimento ou expiração de lote promocional que não aparece como tarefa nova em `list_tasks` após `14/12/2026`.
- **Atenção de prazo (`12/01/2027`):** conforme [perguntas-para-definir-com-amigo.md](file:///C:/AlienOffense/docs/design-pack/perguntas-para-definir-com-amigo.md#L29), a renovação do plano Meshy Premium está prevista para **`12/01/2027` (`R$ 216/mês`)**; se **`1.691`** créditos realmente expirarem nessa data, o Lote 1 abaixo foi dimensionado para consumir uma fração segura deles, sempre com aprovação peça a peça do Felipe.

### Tabela Oficial de Preços da API Meshy *(lida de `get_balance` em `23/12/2026`)*

| Ferramenta / opção | Créditos | Notas da API |
|---|---:|---|
| `image_to_3d` *(padrão: `latest` + textura `2k`)* | **`30`** | `20` geometria + `10` textura `2k` (`image_to_3d_untextured` = **`20`**) |
| `text_to_3d_preview` *(`latest`/`meshy-7`/`7.1`/`7.5`)* | **`20`** | `meshy-smart-topology-latest` / `meshy-t3-preview` = **`10`** · `meshy-t2`/`t2.5` = **`5`** |
| `text_to_3d_refine` / `texture_model` | **`10`** | Mesmo preço para `2k` ou `4k` (`meshy-7`/`meshy-n1`); `8k` (`meshy-7`) = **`15`** |
| `geometry_resolution` (`2k` ou `4k` Ultra) | **`+5`** | Adicional sobre o modelo base (não obrigatório para mobile) |
| `remesh_model` | **`5`** | Útil para bater orçamento de triângulos mobile (`LOD0`/`LOD1`) |
| `resize_model` | **`1`** | Opcional — normalmente ajustamos escala direto no `ModelImporter` do Unity |
| `check_rigging` | **`1`** | Pré-checagem barata antes de pagar o rig |
| `rig_model` | **`5`** | **Inclui animações `walk` e `run`!** |
| `animate_model` | **`3` / ação** | Cada clipe extra (ex.: `idle`, `attack`, `hit`, `death`) |
| `text_to_motion` | **`3` (`swift`) / `10` (`prime`)** | Caso alguma ação não exista na biblioteca padrão |
| `image_to_relief` | **`20`** | Não necessário no Lote 1 |

---

## 2. Orçamento Exato por Peça — Lote 1 (`Grey` + Era 1)

> **Prioridade financeira:** usar primeiro os créditos que expiram em **`12/01/2027`** (`1.691` no registro do Felipe), começando por **1 peça piloto (`P1 — Grey`)** para validar qualidade, escala, rig e importação `.fbx` no Unity antes de autorizar `P2–P5`.

| Prio | Peça | Composição de chamadas (`get_balance` real) | Base *(créd.)* | C/ 1 re-roll de malha *(créd.)* | Escala / collider (`1 u = 1 m`) | `LOD0` / `LOD1` tris | Textura Android ASTC | Destino |
|---|---|---|---:|---:|---|---|---|---|
| **P1** | **Grey** *(herói inicial)* | `image_to_3d` (`30`) + `remesh_model` (`5`) + `check_rigging` (`1`) + `rig_model` c/ walk+run (`5`) + `3–4` `animate_model` (`9–12`: idle, ataque pulso, onda/conjuração, hit/queda) | **`50–53`** | **`80–88`** | `1,45 m` / `r = 0,45 m` | `8.000–12.000` / `3.500–5.500` | `1024 px` *(halo/props `512 px`)* | `Assets/Art/Models/Heroes/Grey/` |
| **P2** | **Homem de Clava** *(inimigo melee Era 1)* | `image_to_3d` (`30`) + `remesh_model` (`5`) + `rig_model` c/ walk+run (`5`) + `2` `animate_model` (`6`: ataque clava, queda/hit) | **`46`** | **`76`** | `~1,70 m` / `r = 0,45 m` | `2.500–4.500` / `1.000–1.800` | `512 px` | `Assets/Art/Models/Enemies/Era01/Clubman/` |
| **P3** | **Atirador de Estilingue** *(inimigo ranged Era 1)* | `image_to_3d` (`30`) + `remesh_model` (`5`) + `rig_model` c/ walk+run (`5`) + `2` `animate_model` (`6`: disparo estilingue, queda/hit) | **`46`** | **`76`** | `~1,65 m` / `r = 0,42 m` | `2.500–4.500` / `1.000–1.800` | `512 px` | `Assets/Art/Models/Enemies/Era01/Slinger/` |
| **P4** | **Uga, o Primeiro Teimoso** *(chefe Era 1)* | `image_to_3d` (`30`) + `remesh_model` (`5`) + `check_rigging` (`1`) + `rig_model` c/ walk+run (`5`) + `3` `animate_model` (`9`: golpe clava, arremesso pedra, rugido/queda) | **`50`** | **`80`** | `~2,60–2,80 m` | `6.000–9.500` / `2.500–4.500` | `1024 px` *(clava `512 px`)* | `Assets/Art/Models/Bosses/Era01/Uga/` |
| **P5** | **Grande Fogueira / Totens** *(T1–T3)* | **1 estado *Íntegra*** sem fogo assado: `image_to_3d` (`30`) + `remesh_model` (`5`); *Rachada* e *Destruída* compostos no Unity *(ou **`105`** se gerar 3 estados separados)* | **`35`** *(opc. `105`)* | **`65`** *(opc. `135–195`)* | `T1/T2/T3`: `Ø 6 × 8,0 / 8,5 / 9,0 m` | `4.000–7.000` / `1.500–3.000` | `1024 px` base / `512 px` totens | `Assets/Art/Models/Towers/Era01/Bonfire/` |
| **P6** *(opc.)* | **Props-chave Era 1** *(Caverna, Ponte, Árvore, Rocha)* | `2` a `4` peças estáticas × `image_to_3d` (`30`) + `remesh` opcional (`0–5`) = **`30–35` créd./peça** *(procedural já roda `60 FPS`!)* | **`60–140`** | **`120–200`** | Instanciados (`GPU Instancing`) | `500–2.500` / `250–1.000` | `512 px` | `Assets/Art/Models/Environment/Era01/` |

### Totais Consolidados e Margem sobre `1.691` Créditos

| Cenário | Créditos | % de `1.691` *(expiração)* | Sobra estimada *(de `1.691`)* |
|---|---:|---:|---:|
| **Essencial `P1–P5` (sem re-roll, `P5` 1 estado)** | **`227–230`** | **`~13,4%–13,6%`** | **`~1.461–1.464`** |
| **Essencial `P1–P5` (c/ 1 re-roll em todas)** | **`377–385`** | **`~22,3%–22,8%`** | **`~1.306–1.314`** |
| **Essencial `P1–P5` + `P5` em 3 estados Meshy** | **`297–300`** *(base)* / **`447–515`** *(re-roll)* | **`~17,6%–30,5%`** | **`~1.176–1.394`** |
| **Essencial `P1–P5` + `P6` completo (4 props)** | **`367–370`** *(base)* / **`577–585`** *(re-roll)* | **`~21,7%–34,6%`** | **`~1.106–1.324`** |

> **Recomendação de uso inteligente do prazo `12/01/2027`:** começar com **piloto único `P1 — Grey` (`~50–88` créd.)**. Aprovada a qualidade no Unity, fechar `P2–P5` (**`~177–300` créd.**). Os **`~1.300+` créditos** restantes só devem ser destinados aos **outros 5 heróis (`Reptiliano`, `Arcturiano`, `Anunaki`, `Mantis`, `Nórdico` — `~250–440` créd. no total)** e **6 naves oficiais (`~210–390` créd.)** se Felipe aprovar explicitamente cada peça.

---

## 3. Prompts e Referências Prontos por Peça *(Bíblia v3.4 — Zero Geração Executada)*

> **Regra para `image_to_3d`:** enviar sempre **1 figura isolada recortada** (sem grade, sem linha divisória, sem texto, fundo neutro limpo) para evitar fusão de membros ou ruído na malha. Manter `should_texture: true`, `texture_resolution: "2k"` *(reduzida no Unity para `1024`/`512` ASTC — pagar `8k` `+5 créd.` não ajuda no mobile)*.

### P1 — Grey *(Controlador · Gema Safira Pulso `#38B6FF`, Hexágono)*
- **Referências oficiais:** [01-turnaround-regua.png](file:///C:/AlienOffense/docs/arte/personagens/grey/aprovados/01-turnaround-regua.png) *(recortar vista frontal isolada em A-pose)* · [02-silhueta-preta.png](file:///C:/AlienOffense/docs/arte/personagens/grey/aprovados/02-silhueta-preta.png) · [ficha-grey.md](file:///C:/AlienOffense/docs/arte/personagens/grey/ficha-grey.md) · [gemas-das-seis-racas.md](file:///C:/AlienOffense/docs/design-pack/gemas-das-seis-racas.md).
- **Prompt pronto (EN — Meshy `image_to_3d` / guia de textura):**
  ```text
  Stylized MOBA game character, Grey alien scientist controller in clean A-pose, hand-painted stylized PBR texture, crisp color blocking, smooth sculptural anatomy. Elongated oval grey-blue head (#8EA3BE), sharp arched brows, dark glossy eyes. Dark navy bodysuit (#0B1026), architectural flared white-cream ceramic coat with matte silver trim and tall parabolic collar. Glowing flat sky-blue hexagonal gem (#38B6FF) centered on chest. Oversized white ceramic Pulse Gauntlet with glowing blue core orb and three stabilizer claws worn strictly on the RIGHT forearm only. Separate personal crescent dorsal halo floating behind shoulders with three glowing blue lens orbs. Slender floating body with pointed armored legs, strictly THREE long fingers including thumb on each hand. No background, no text, no UI bars, no realistic skin pores.
  ```
- **Regras canônicas / pós-importação Unity:** travar **3 dedos por mão**; ***Luva de Pulso* exclusivamente no antebraço direito**; sobrepor/encaixar [Gem_01_Hexagon.asset](file:///C:/AlienOffense/Assets/Art/Meshes/Gem_01_Hexagon.asset) no peito se a textura borrar o hexágono; **halo dorsal é pessoal do Grey** (não misturar com a moldura das 6 gemas de [logo-v3-04.png](file:///C:/AlienOffense/docs/arte/logo-v3/principais/logo-v3-04.png)).

### P2 — Homem de Clava *(Inimigo Corpo a Corpo — Era 1)*
- **Referências oficiais:** [02-humanos-unidades.png](file:///C:/AlienOffense/docs/arte/eras/era-1-primitiva/aprovados/02-humanos-unidades.png) *(recortar quadrante superior esquerdo isolado)* · [ficha-era-1-primitiva.md](file:///C:/AlienOffense/docs/arte/eras/era-1-primitiva/ficha-era-1-primitiva.md).
- **Prompt pronto (EN):**
  ```text
  Stylized MOBA low-poly prehistoric caveman melee enemy in clean A-pose, hand-painted stylized PBR texture, readable chunky silhouette for top-down camera. Stocky bearded warrior, warm tanned skin (#B87D52), messy dark brown hair tied with a small white bone pin, necklace of fangs, spotted orange-brown fur loincloth (#C89B5A / #4C3322), leather wrist wraps, barefoot. Expressive goofy grin, chunky cartoon proportions. Holding no weapon or separate crude wooden club prop. No text, no ground plane, no realistic grime.
  ```
- **Regras canônicas / modularidade:** avaliar gerar a **clava de madeira** como prop separado *(permite reutilizar o corpo base em animações/eras futuras)*. Se vier acoplada, conferir eixo e mão direita antes do `rig_model`.

### P3 — Atirador de Estilingue *(Inimigo à Distância — Era 1)*
- **Referências oficiais:** [02-humanos-unidades.png](file:///C:/AlienOffense/docs/arte/eras/era-1-primitiva/aprovados/02-humanos-unidades.png) *(recortar quadrante superior direito isolado)*.
- **Prompt pronto (EN):**
  ```text
  Stylized MOBA prehistoric caveman slingshot archer enemy in clean A-pose, hand-painted stylized PBR texture, crisp silhouette distinct from stocky melee unit. Slender wiry young hunter, tousled dark brown hair, ragged warm tan-beige fur tunic with rope belt and small leather stone pouch on hip, barefoot, expressive mischievous face. Forked wooden slingshot prop held cleanly. No text, no ground plane, no floating stones, no realistic noise.
  ```
- **Regras canônicas / modularidade:** não incluir pedra voando no modelo; o projétil continua sendo o pool `Projectile_SlingStone` em runtime.

### P4 — Uga, o Primeiro Teimoso *(Chefe — Era 1)*
- **Referências oficiais:** [04-lider-uga.png](file:///C:/AlienOffense/docs/arte/eras/era-1-primitiva/aprovados/04-lider-uga.png) *(recortar corpo inteiro à esquerda; clava isolada à direita se modular)* · [ficha-era-1-primitiva.md](file:///C:/AlienOffense/docs/arte/eras/era-1-primitiva/ficha-era-1-primitiva.md).
- **Prompt pronto (EN):**
  ```text
  Stylized MOBA prehistoric boss chieftain in clean A-pose, hand-painted stylized PBR texture, imposing broad-shouldered muscular silhouette (~2.7 m tall). Bronze-tan skin (#B87D52), fierce thick dark beard, long dark hair with top bun pinned by a large white bone, spotted leopard-style fur cape over right shoulder, chunky fang necklace, torn dark fur skirt with bone-and-stone belt, leather wrist wraps, barefoot. Clean topology around hands so giant stone-headed tied club (separate prop or right socket) attaches cleanly. No text, no ground base, no realistic pores.
  ```
- **Regras canônicas:** já existe `Mesh_UgaClub.asset` procedural; testar encaixe no socket da mão direita ou gerar a clava de pedra lascada separada se houver folga de orçamento.

### P5 — Grande Fogueira / Totens Tribais *(Torre Geradora T1–T3)*
- **Referências oficiais:** [03-torre-grande-fogueira.png](file:///C:/AlienOffense/docs/arte/eras/era-1-primitiva/aprovados/03-torre-grande-fogueira.png) *(recortar painel esquerdo — **Íntegra**)* · [MapCatalog.cs](file:///C:/AlienOffense/Assets/Scripts/Core/MapCatalog.cs).
- **Prompt pronto (EN):**
  ```text
  Stylized MOBA prehistoric tribal bonfire generator tower base (NO FIRE, NO FLAMES, NO SMOKE), hand-painted stylized PBR texture, readable isometric diorama silhouette. Circular stepped stone dais with short front stone stairs, six vertical carved standing stones (menhirs) wrapped and connected by thick golden-brown rope leaving front stair gap open, two wooden carved horned tribal totems flanking rear sides, two tribal skin drums flanking front apron, central pyramid of crossed dark wooden logs ready for dynamic fire VFX. Solid grounded contacts, zero floating pieces, no text, no HP bar.
  ```
- **Regras canônicas:** **NÃO assar fogo sólido nem fumaça** (usar `ChronoStylizedFire.shader` + partículas já prontos no Unity); **NÃO replicar o totem esquerdo flutuando** do painel *Rachada* da arte `03`.

### P6 *(Opcional)* — Props-Chave da Era 1 *(Avaliar se Procedural `60 FPS` Já Basta)*
- **Referências oficiais:** [01-diorama-vale-primitivo.png](file:///C:/AlienOffense/docs/arte/eras/era-1-primitiva/aprovados/01-diorama-vale-primitivo.png) · [03b-mapa-base-coalizao-arte-isometrica.png](file:///C:/AlienOffense/docs/arte/mapas/03b-mapa-base-coalizao-arte-isometrica.png).
- **Prompts curtos (EN — só se aprovado):**
  - *Árvore estilizada:* `Stylized MOBA prehistoric broadleaf tree, gnarled warm brown trunk with exposed roots, layered sunlit multi-tone green canopy (#2D6B33 to #9AD14B), hand-painted PBR texture, clean mobile topology, no ground plane.`
  - *Rocha musgosa:* `Stylized MOBA mossy limestone boulder cluster, faceted painterly stone with lush moss cap on top surfaces, hand-painted PBR texture, flat grounded bottom, no text.`
  - *Caverna pré-histórica:* `Stylized MOBA prehistoric rocky cave arch entrance with deep vaulted interior depth, mossy warm limestone ledges, wooden lashed palisade stakes at sides, hand-painted PBR texture, no fire, no solid black backing.`
  - *Ponte de troncos:* `Stylized MOBA rustic lashed-log wooden footbridge spanning a stream, cylindrical timber logs bound with thick hemp rope and short corner posts, hand-painted PBR texture, no water.`

---

## 4. Teste Seco do Pipeline FBX + Git LFS (`0` Crédito Meshy)

Executado com asset **gratuito já existente em cache local** (`Library/PackageCache/com.unity.ai.navigation@bb03111bde40/Samples~/Prefabs/BanyanTree.fbx`, **`462.272 B`**), copiado temporariamente para `Assets/Art/Models/_DisposableFbxSmoke/BanyanTree.fbx` e **removido logo após validação**:

| Verificação | Resultado real |
|---|---|
| `git check-attr filter diff merge text -- Assets/Art/Models/_DisposableFbxSmoke/BanyanTree.fbx` | **`filter: lfs` · `diff: lfs` · `merge: lfs` · `text: unset`** |
| Importação Unity `6000.7.1f1` (`-batchmode -nographics -quit`) | **`UNITY_IMPORT_EXIT=0` · `LOG_ERROR_COUNT=0`** |
| `.fbx.meta` gerado | **`META_EXISTS=True` (`3.138 B`)**, YAML **`Force Text`** (`fileFormatVersion: 2`, `ModelImporter` `serializedVersion: 24600`) |
| Limpeza imediata após teste | **`LEFT_FBX_GLB=0`** em `Assets/`, **`LOCK_AFTER=False`** |

> **Regra crítica dos 3 dias (API Meshy):** modelos gerados pela API Meshy expiram em **3 dias**. Quando Felipe aprovar uma peça, baixar `.fbx` (+ texturas PBR) **na mesma sessão** via `download_model` direto para `Assets/Art/Models/<categoria>/<nome>/`, manter o fallback `.fbx` direto (sem instalar `meshy-for-unity-0.2.5` no repo principal) e rodar `mobile-perf-gate` + `screenshot-review`.

### 4.2 Validação Ponta a Ponta do Pipeline de Importação — Onda A9 (`0` Meshy)

Executado via [ChronoModelImportPipeline.cs](file:///C:/AlienOffense/Assets/Scripts/Editor/ChronoModelImportPipeline.cs) + [Phase3AssetSpecs.cs](file:///C:/AlienOffense/Assets/Scripts/Core/Phase3AssetSpecs.cs) usando **2 arquivos `.obj` procedurais descartáveis** (fora de escala: `2,90 m`, pés em `Y = +0,50 m`) — **zero download externo, zero crédito Meshy**, evidência em [pipeline-dryrun-report.json](file:///C:/AlienOffense/docs/entregas/fase-3-preparacao/pipeline-dryrun-report.json):

| Invariante validada | Valor medido | Status |
|---|---|---|
| Normalização de escala (`globalScale`) | `2,900 m` → **`1,450 m`** (`scale = 0,500`, `P1_Grey`) | **PASS** |
| Ancoragem de pivô nos pés | `minY +0,500 m` → **`0,000 m`** | **PASS** |
| Material URP + GPU Instancing | **`Universal Render Pipeline/Lit`**, `enableInstancing = true` | **PASS** |
| `LODGroup` mobile | **`2` níveis** (`LOD0: 192 tris @ 0,25` · `LOD1: 72 tris @ 0,04`) | **PASS** |
| `CapsuleCollider` | `r = 0,450 m`, `h = 1,450 m`, `centerY = 0,725 m` | **PASS** |
| Higiene Unity / RAM / Git LFS | `isReadable = false`, `.meta`/`prefab` **`Force Text`**, `git check-attr` **`filter:lfs diff:lfs merge:lfs text:unset`**, limpeza **`MODELS_LEFTOVER = 0`** | **PASS** |

Testes unitários dedicados: [Phase3AssetSpecsTests.cs](file:///C:/AlienOffense/Assets/Tests/EditMode/Phase3AssetSpecsTests.cs) (**`3/3` novos**, total EditMode **`50/50 Passed`** na Onda A12).

### 4.3 Matriz de Critérios de Aceite PASS/FAIL por Peça & Guia de Recorte de Referência

| Peça | Recorte exato antes de `image_to_3d` (fundo neutro, sem texto/grade) | Critério **PASS** | Motivo de **FAIL / re-roll** | Custo unitário de re-roll |
|---|---|---|---|---|
| **P1 — Grey** | [01-turnaround-regua.png](file:///C:/AlienOffense/docs/arte/personagens/grey/aprovados/01-turnaround-regua.png): **só vista frontal A-pose**, recortada sem régua nem sombras laterais | `1,45 m`, **3 dedos/mão**, **Luva só no braço direito**, hexágono `#38B6FF` limpo, halo separado | 4+ dedos, luva na esquerda, halo fundido às costas ou textura borrada | Malha `30` · Textura `10` · Rig `5` · Anim `3/clipe` |
| **P2 — Clava** | [02-humanos-unidades.png](file:///C:/AlienOffense/docs/arte/eras/era-1-primitiva/aprovados/02-humanos-unidades.png): quadrante **superior esquerdo** isolado | `~1,70 m`, silhueta parruda legível top-down, pele `#B87D52`, sem chão | Corpo fusionado com borda/texto ou proporção realista | Malha `30` · Textura `10` · Rig `5` · Anim `3/clipe` |
| **P3 — Estilingue** | [02-humanos-unidades.png](file:///C:/AlienOffense/docs/arte/eras/era-1-primitiva/aprovados/02-humanos-unidades.png): quadrante **superior direito** isolado | `~1,65 m`, silhueta esguia distinta do Clava, sem pedra voadora | Membros finos fundidos ou pedra solta na malha | Malha `30` · Textura `10` · Rig `5` · Anim `3/clipe` |
| **P4 — Uga** | [04-lider-uga.png](file:///C:/AlienOffense/docs/arte/eras/era-1-primitiva/aprovados/04-lider-uga.png): **corpo inteiro à esquerda** (clava isolada opcional à direita) | `~2,70 m`, porte chefe, capa pintada, mão limpa p/ clava | Capa fundida nos braços impedindo rig limpo ou dedos derretidos | Malha `30` · Textura `10` · Rig `5` · Anim `3/clipe` |
| **P5 — Fogueira** | [03-torre-grande-fogueira.png](file:///C:/AlienOffense/docs/arte/eras/era-1-primitiva/aprovados/03-torre-grande-fogueira.png): **painel esquerdo (*Íntegra*)** isolado | Base `Ø 6 m`, 6 menires + corda + 2 totens + 2 tambores apoiados, **zero fogo assado** | Fogo sólido na malha, totem flutuando ou buraco sob base | Malha `30` · Textura `10` · Remesh `5` |
| **P6 — Props** | Recorte individual de [01-diorama-vale-primitivo.png](file:///C:/AlienOffense/docs/arte/eras/era-1-primitiva/aprovados/01-diorama-vale-primitivo.png) | `500–2.500` tris `LOD0`, base plana, estilo painterly coeso | Geometria ruidosa, fundo colado ou estouro acima do teto mobile | Malha `30` · Remesh `5` |

---

## 5. Pendências da Stack (`get_hierarchy` + Aprovação `Ask` do MCP `unity`)

Verificado **sem reiniciar o Antigravity** e **sem interromper sprints**:

| Item | Resultado real (`23/12/2026`) | Status |
|---|---|---|
| **Reteste `get_hierarchy` com Editor assentado** | Aberto `Editor\Unity.exe` (`PID 27240`), `unity status` reportou `Port 7800 · ready · C:\AlienOffense · 6000.7.1f1` no poll #2 (`~20 s`), aguardado **`+20 s` de settlement**, e **`unity command --project-path C:\AlienOffense get_hierarchy`** na **1ª tentativa** retornou **`EXIT=0` · `Sucesso: true`** (`Main Camera`, `Directional Light` + componentes URP). Editor fechado de forma limpa (`REMAINING_EDITORS=0`, `LOCK_AFTER_EDITOR=False`, daemon CLI intacto `CLI_DAEMON_COUNT=1`). | **RESOLVIDO** *(o `503` anterior era realmente apenas startup settlement)* |
| **Aprovação `Ask` do MCP `"unity"`** | Conferido em `mcp_config.json`: único servidor Unity = **`"unity"`** (`command: unity`, `args: mcp --project-path C:\AlienOffense`), **`autoApprove: null`**, **`approvalMode: null`** → zero auto-aprovação de `eval`/`delete`/`package`; política padrão **`Ask`**. *(Confirmação visual final do card na UI do Antigravity ocorre em uma recarga/reinício seguro quando Felipe escolher.)* | **OK em disco** *(conferir UI em recarga futura)* |

---

## 6. Decisões Pendentes do Felipe

1. **Extrato web Meshy (`2.791` vs. `1.891`):** confirmar no painel web se os `-900` créditos estão em bucket bônus/web separado e qual é a data/valor exato do lote que expira em **`12/01/2027`** (além da renovação de **`R$ 216/mês`**).
2. **Piloto `P1 — Grey`:** aprovar (ou ajustar) a geração isolada do **Grey** (`~50–88` créd. estimados) como 1ª peça para validar qualidade/rig/gema `#38B6FF` antes do resto.
3. **Teto do Lote 1 (`P1–P5`):** aprovar orçamento máximo em créditos (`~227–230` base / `~377–385` c/ 1 re-roll) e estratégia de re-roll.
4. **Estratégia `P5 — Grande Fogueira`:** `1` estado *Íntegra* (+ *Rachada/Destruída* no Unity, **`35` créd.**) vs. `3` estados completos no Meshy (**`105` créd.**).
5. **Armas `P2`/`P3`/`P4`:** props separados (mais modulares) vs. acoplados à malha.
6. **Inclusão de `P6` (props-chave Era 1):** gastar `60–140` créd. adicionais em árvore/rocha/caverna/ponte ou manter o procedural `60 FPS` por enquanto.
7. **Pendências herdadas da Fase 2 / projeto:** ratificar `BibleUiFactory` (`uGUI`) vs. migração para `UI Toolkit`; avaliar o portão visual *(nota: a re-captura de `08-era-01-gargalo-arena.png` e `comparacao-04` com **`UGA · CHEFE` visível e nítido** já foi concluída em `[Vigia 02:05]`, não estando mais pendente)*; decisões de monetização/preços, cânone novo e qualquer `git commit`/`push`/publicação.
