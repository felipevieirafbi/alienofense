# CHRONO COALITION — Arte de Conjunto (Teste das Seis Sombras & Key Art Provisória)

> [!WARNING]
> **STATUS: PROVISÓRIO — AGUARDANDO APROVAÇÃO INDIVIDUAL DE FELIPE + BRAINIAC**  
> As pranchas desta pasta consolidam os **6 personagens** e o wordmark da **Logo v3** em **caráter exclusivamente provisório**, para teste visual de leitura e composição (Sprint 6 · 22/12/2026). **Nada aqui foi aprovado em nome de Felipe nem substitui os portões individuais de aprovação** de cada personagem e da Logo v3.

**Referências cruzadas:** [`gemas-das-seis-racas.md`](../../design-pack/gemas-das-seis-racas.md) · [`README-escolha-logo-v3.md`](../logo-v3/README-escolha-logo-v3.md) · [`horizontal-v3-01.png`](../logo-v3/horizontal/horizontal-v3-01.png)

---

## 1. Inventário Principal (`docs/arte/conjunto/`)

| Arquivo | Dimensões | Tamanho | Modo | Origem / Técnica | Finalidade |
|---|---|---|---|---|---|
| [`01a-teste-seis-sombras-cego.png`](01a-teste-seis-sombras-cego.png) | `2400×1350` | `0,27 MB` (`280.227 B`) | RGB | Python PIL (zero IA, comp. conexos) | Teste cego sem rótulos (faixa média + miniatura ~110 px) |
| [`01b-teste-seis-sombras-escala-gabarito.png`](01b-teste-seis-sombras-escala-gabarito.png) | `2400×1350` | `0,23 MB` (`240.939 B`) | RGB | Python PIL (zero IA, comp. conexos) | Gabarito em escala cabeça–pés na ordem horária da Logo v3 |
| [`02a-key-art-provisoria-sem-logo.png`](02a-key-art-provisoria-sem-logo.png) | `2688×1512` | `5,36 MB` (`5.616.641 B`) | RGB | Nano Banana 3 nativo (Ultra 20x) + upscale Lanczos `2×` | Key Art provisória **v3.3** contínua edge-to-edge (zero manchas/remendos/bordas borradas, Mantis bípede oficial + **enxame de 4 filhotes chibi distintos**, 6 gemas fiéis, terço superior aberto) |
| [`02b-key-art-provisoria-com-logo-v3.png`](02b-key-art-provisoria-com-logo-v3.png) | `2688×1512` | `5,57 MB` (`5.836.473 B`) | RGB | Composição RGBA limpa de [`logo-v3-04.png`](../logo-v3/principais/logo-v3-04.png) (limpeza de borda em memória) sobre `02a` | Key Art provisória **v3.3** com emblema completo **Logo v3-04** no terço superior aberto (100% fora do halo/cabeça do Grey, martelo do Anunaki e cajado do Arcturiano) |

---

## 2. Frente 2 — Teste das Seis Sombras (Zero Alucinação de IA)

As duas pranchas abaixo foram montadas **exclusivamente em Python PIL**, recortando as silhuetas diretamente das folhas `02-silhueta-preta.png` oficiais — **zero redesenho por IA e zero alteração nos arquivos aprovados**:

- [`../personagens/grey/aprovados/02-silhueta-preta.png`](../personagens/grey/aprovados/02-silhueta-preta.png)
- [`../personagens/reptiliano/aprovados/02-silhueta-preta.png`](../personagens/reptiliano/aprovados/02-silhueta-preta.png)
- [`../personagens/arcturiano/aprovados/02-silhueta-preta.png`](../personagens/arcturiano/aprovados/02-silhueta-preta.png)
- [`../personagens/anunaki/aprovados/02-silhueta-preta.png`](../personagens/anunaki/aprovados/02-silhueta-preta.png)
- [`../personagens/mantis/aprovados/02-silhueta-preta.png`](../personagens/mantis/aprovados/02-silhueta-preta.png)
- [`../personagens/nordico/aprovados/02-silhueta-preta.png`](../personagens/nordico/aprovados/02-silhueta-preta.png)

### 2.1 Prancha Cega — [`01a-teste-seis-sombras-cego.png`](01a-teste-seis-sombras-cego.png)

- **`2400×1350` (Python PIL, `0,27 MB`)**, sem rótulos, sem gemas coloridas e em **ordem embaralhada**, criada para o Felipe tentar nomear os seis personagens olhando apenas para a sombra.
- **Faixa superior (média):** silhuetas extraídas por componentes conexos na imagem cheia (zero corte retangular) com **`79 px` de respiro** entre cada par.
- **Faixa inferior (miniatura ~110 px):** redução direta para teste de leitura à distância, com **`177 px` de respiro** entre cada par.

<details>
<summary><strong>Gabarito de <code>01a-teste-seis-sombras-cego.png</code> (clique para revelar após o teste cego)</strong></summary>

Ordem da **esquerda para a direita** em `01a-teste-seis-sombras-cego.png`:

1. **Mantis** *(postura agachada com lâminas, asas dorsais, antenas e filhote ao pé)*
2. **Anunaki** *(ombros largos, elmo alto com rabo de cavalo e martelo apoiado no chão)*
3. **Grey** *(porte compacto levitando, halo dorsal de 3 esferas e Luva de Pulso no braço direito)*
4. **Nórdico** *(silhueta esguia de gola alta, meia-capa diagonal e Rifle de Luz apontado para baixo)*
5. **Reptiliano** *(tronco largo, cristas na cabeça/ombro, garras e cauda espessa)*
6. **Arcturiano** *(túnica longa fluida, diadema crescente, cajado curvo com gota vazada e cristais flutuantes)*

Resumo em linha: **`Mantis → Anunaki → Grey → Nórdico → Reptiliano → Arcturiano`**

</details>

### 2.2 Prancha de Escala e Gabarito — [`01b-teste-seis-sombras-escala-gabarito.png`](01b-teste-seis-sombras-escala-gabarito.png)

- **`2400×1350` (Python PIL, `0,23 MB`)**, ordenada no **sentido horário da Logo v3** (`12h → 2h → 4h → 6h → 8h → 10h`), com régua lateral de **`0,0m` a `2,5m`** (passos de `0,5m`), **`70 px` de respiro** entre todas as 6 silhuetas e escala relativa cabeça–pés (**Grey** e **Arcturiano** representados levitando acima da linha do chão).

| Posição na Logo v3 | Raça | Altura de referência (cabeça–pés) | Gema no marcador | Estado na linha `0,0m` |
|---|---|---|---|---|
| **12h** | **Grey** | `1,45 m` | Safira pulso `#38B6FF` | Levitando |
| **2h** | **Reptiliano** | `2,25 m` | Âmbar de guerra `#FFB02E` | Apoiado |
| **4h** | **Arcturiano** | `2,00 m` | Opala de luz `#7FE7DC` | Levitando |
| **6h** | **Anunaki** | `2,55 m` | Topázio de fundação `#D9A441` | Apoiado |
| **8h** | **Mantis** | `1,75 m` | Peridoto vivo `#A6E22E` | Apoiado (agachado) |
| **10h** | **Nórdico** | `1,95 m` | Ametista aurora `#8B7CFF` | Apoiado |

### 2.3 Análise Honesta de Reconhecibilidade à Distância (~110 px)

- **Resultado geral: `6/6` distinguíveis pela forma primária**, mesmo na faixa inferior em miniatura (`104–155 px`):
  - **Mantis:** única silhueta em diagonal baixa com **duas lâminas curvas erguidas**, asas dorsais estreitas, antenas em arco e **filhote** no canto inferior direito.
  - **Anunaki:** maior massa vertical e largura de ombros, **elmo cônico com rabo de cavalo** e bloco retangular do **martelo** ancorando a leitura.
  - **Grey:** menor altura corporal, único com **halo circular de 3 esferas** atrás da cabeça e contorno volumoso da *Luva de Pulso* no braço anatômico direito.
  - **Reptiliano:** único com **cauda espessa projetada**, cristas dorsais/ombros espinhosos e proporção pesada de tanque monstruoso.
- **Par de altura mais próxima — Arcturiano (`2,00 m`) vs. Nórdico (`1,95 m`):** apenas `5 cm` de diferença na escala cabeça–pés, mas **não se confundem em ~110 px** porque têm gramáticas opostas de contorno:
  - **Arcturiano (`2,00 m`):** **diadema crescente** formando dois chifres finos na cabeça, **cajado curvo com gota vazada** superando o topo da silhueta, **cristais flutuantes** soltos no ar e **túnica/estola larga** em sino com pés descalços suspensos.
  - **Nórdico (`1,95 m`):** silhueta geométrica e militar — **gola alta escultural**, cabelo curto recortado sem adereços aéreos, **meia-capa diagonal** caída e **`Rifle de Luz`** reto apontado para baixo junto à perna direita.
- **Correção da auditoria do Brainiac (09:45 — RESOLVIDA):** na montagem anterior, a fatia retangular fixa truncava a ponta direita da garra/filhote do Mantis na divisa com o Nórdico. Ambas `01a` e `01b` foram reconstruídas via **extração integral por componentes conexos na imagem cheia** (`px_per_m = 208` / `210`), preservando **100% do Mantis + garra + filhote chibi**, **100% do Arcturiano + cajado + 3 cristais + estola**, e respiro amplo (**`79 px`** em `01a` média, **`177 px`** em `01a` mini, **`70 px`** em `01b` gabarito). Zero pixels truncados.

---

## 3. Frente 3 — Key Art Provisória do Conjunto

### 3.1 Versões Produzidas

- **[`02a-key-art-provisoria-sem-logo.png`](02a-key-art-provisoria-sem-logo.png)** — `2688×1512`, `5,36 MB` (`5.616.641 B`), **pintura MOBA única e contínua v3.3 (22/12/2026)** gerada em **Nano Banana 3 nativo (cota Google AI Ultra 20x)** com **zero inpaint/remendo/borda borrada**, referenciando os **6 `01-turnaround-regua.png` oficiais** + [`../personagens/mantis/aprovados/03-splash-art-acao.png`](../personagens/mantis/aprovados/03-splash-art-acao.png) (pegada do enxame de vários filhotes chibi distintos):
  - [`../personagens/grey/aprovados/01-turnaround-regua.png`](../personagens/grey/aprovados/01-turnaround-regua.png)
  - [`../personagens/reptiliano/aprovados/01-turnaround-regua.png`](../personagens/reptiliano/aprovados/01-turnaround-regua.png)
  - [`../personagens/arcturiano/aprovados/01-turnaround-regua.png`](../personagens/arcturiano/aprovados/01-turnaround-regua.png)
  - [`../personagens/anunaki/aprovados/01-turnaround-regua.png`](../personagens/anunaki/aprovados/01-turnaround-regua.png)
  - [`../personagens/mantis/aprovados/01-turnaround-regua.png`](../personagens/mantis/aprovados/01-turnaround-regua.png)
  - [`../personagens/nordico/aprovados/01-turnaround-regua.png`](../personagens/nordico/aprovados/01-turnaround-regua.png)
  - [`../personagens/mantis/aprovados/03-splash-art-acao.png`](../personagens/mantis/aprovados/03-splash-art-acao.png)
- **[`02b-key-art-provisoria-com-logo-v3.png`](02b-key-art-provisoria-com-logo-v3.png)** — `2688×1512`, `5,57 MB` (`5.836.473 B`), **atualizada na rodada v3.3 (22/12/2026)** atendendo ao feedback direto de Felipe sobre a v3.1 rejeitada:
  1. **Pintura única contínua edge-to-edge (zero manchas/remendos):** substituída integralmente a recomposição procedural da v3.1 (que gerava mancha verde/marrom borrada atrás do Mantis e moldura lateral desfocada) por geração nativa 16:9 (`1344×756` → upscale Lanczos limpo + *unsharp mask* suave para `2688×1512`), com fundo detalhado até as quatro bordas.
  2. **Mantis bípede oficial + enxame real de 4 filhotes chibi distintos:** o Mantis oficial (`01-turnaround-regua.png`, gema oval vertical `#A6E22E` no tórax, zero mancha verde no corpo ou no fundo) salta cercado por **4 filhotes chibi distintos** em poses, ângulos e expressões variadas (substituindo o *1 filhote solitário* da v3.1).
  3. **Aplicação limpa da Logo v3-04 (`logo-v3-04.png`):** recorte RGBA com limpeza de borda por *flood-fill* externo em memória (eliminando o resíduo azul-escuro junto à gema oval `8h`, `interior_holes=0`), posicionado em `x=1172..1591, y=16..460` (`419×444 px`) sobre véu radial escuro suave — **`22 px` verticais livres** acima do topo do halo do Grey (`y=482` em `x≈1179`, folga diagonal ainda maior em relação à esfera superior), **`121 px`** à direita do martelo do Anunaki (`x≤1051`) e **`144 px`** à esquerda do cajado do Arcturiano (`x≥1735`), preservando as **6 gemas horárias (`12h→10h`)**.
  4. **Gemas fiéis aos turnarounds:** triângulo âmbar `#FFB02E` do **Reptiliano** apontando **para CIMA** (nativo da geração), hexágono vertical `#38B6FF` do **Grey** com micro-refinamento geométrico supersampleado dentro do engaste metálico original (zero toque no fundo), gota ciano `#7FE7DC` + **exatamente 3 cristais flutuantes** no **Arcturiano**, quadrado dourado `#D9A441` no cinto do **Anunaki** (ver ressalva menor no martelo), oval vertical `#A6E22E` no **Mantis** e losango vertical `#8B7CFF` desobstruído no peito e rifle do **Nórdico**.
  5. **Backups obrigatórios em `descartes/`:** versões anteriores preservadas em [`descartes/02a-v3-remendo-mancha.png`](descartes/02a-v3-remendo-mancha.png), [`descartes/02b-v3-remendo-mancha.png`](descartes/02b-v3-remendo-mancha.png), [`descartes/02a-v2-mantis-divergente.png`](descartes/02a-v2-mantis-divergente.png), [`descartes/02b-v2-logo-cabeca-grey.png`](descartes/02b-v2-logo-cabeca-grey.png), [`descartes/02a-key-art-v1-filhote-duplicado.png`](descartes/02a-key-art-v1-filhote-duplicado.png) e [`descartes/02b-key-art-v1-sem-emblema-filhote-duplicado.png`](descartes/02b-key-art-v1-sem-emblema-filhote-duplicado.png).

#### Decisão de Identidade — Mantis da Capa × Mantis Interno *(provisória p/ Felipe confirmar)*

- **Oficial:** **Mantis bípede armadurado MOBA** da [`ficha-mantis.md`](../personagens/mantis/ficha-mantis.md) (`#1B3A26` quitina esmeralda, olhos amarelo-limão `#D4F76E`, sorriso afiado travesso, antenas curvas, cristas dorsais translúcidas, lâminas `#A6E22E`, faixa `#3B2F4A`, **gema oval vertical `#A6E22E` no centro do tórax**).
- **Por quê:** é o design que exibe a gema oval no tórax, oferece silhueta MOBA jogável e garante coerência entre turnaround, skins, armas, torres e leitura em tamanho pequeno.
- **Inseto voador gigante** em [`../personagens/mantis/aprovados/03-splash-art-acao.png`](../personagens/mantis/aprovados/03-splash-art-acao.png): exclusivamente a **Nave-Inseto de suporte** (nunca o herói).
- **Enxame de filhotes na key art (v3.3):** **4 filhotes chibi distintos** em poses, ângulos e tamanhos variados ao redor do Mantis (corrigindo o *1 filhote solitário* da v3.1, rejeitado no feedback de 22/12/2026; zero clone duplicado).

### 3.2 Checklist de Composição, Raças, Gemas e Narrativa Visual

Composição em **camadas reais de profundidade — zero fila de formatura**:

| Raça | Posição e profundidade na cena | Gema / Cor oficial | Elementos confirmados em `02a`/`02b` (v3.3) |
|---|---|---|---|
| **Reptiliano** | **1º plano esquerda** (avançando em corrida dinâmica, faíscas e pedras) | `#FFB02E` *(triângulo âmbar p/ **CIMA** — nativo)* | Machado obsidiana/bronze na mão direita, garra em brasa na esquerda, capa vermelha rasgada, cauda espessa |
| **Mantis** | **1º plano centro-direita** (salto diagonal bípede sobre trilha limpa) | `#A6E22E` *(oval vertical no tórax)* | **Mantis bípede oficial**, lâminas bioluminescentes, cristas dorsais translúcidas, faixa `#3B2F4A`, zero mancha e **enxame de 4 filhotes chibi distintos** |
| **Grey** | **Centro-esquerda elevado** (levitando sobre 2 anéis azuis) | `#38B6FF` *(**hexágono vertical** nítido no peito)* | **Halo dorsal de 3 esferas**, **Luva de Pulso** no braço anatômico direito, energia ciano na palma esquerda |
| **Anunaki** | **Plano médio, atrás do Reptiliano/Grey** (sobre platô rochoso) | `#D9A441` *(quadrado grande na fivela do cinto e detalhe no elmo; ver ressalva no martelo)* | Martelo apoiado sobre o ombro direito, ferramentas de engenharia no cinto, barba trançada |
| **Arcturiano** | **Plano alto centro-direita** (levitando sobre anel dourado) | `#7FE7DC` *(gota no broche peitoral e na coroa do cajado)* | Diadema crescente dourado, cajado curvo, estola azul-petróleo assimétrica, pés descalços suspensos e **exatamente 3 cristais flutuantes** |
| **Nórdico** | **Plano médio-frontal direito** (sobre pedra seca plana, em postura de disparo) | `#8B7CFF` *(losango no peito desobstruído + núcleo do rifle)* | Casaco branco de gola alta, meia-capa com forro violeta-aurora iridescente, **Rifle de Luz** de duas mãos disparando feixe e **bota limpa sem lama** |

**Elementos ambientais e de campanha presentes:**
- **3 naves oficiais no céu lateral (fora do topo central):** disco voador metálico clássico com feixe azul à esquerda, nave cristalina/translúcida azulada à esquerda e nave esguia prateada à extrema direita.
- **Terra bipartida ao fundo (alta):** metade esquerda verde e azul limpa / metade direita seca e poluída em cinza-fumaça com pequenos focos de brasa.
- **Vale contínuo edge-to-edge degradando da esquerda para a direita:** floresta primitiva verde e riacho sinuoso à esquerda → clareira/trilha de terra limpa e nítida no centro (sob os 4 filhotes) → ruínas antigas em pedra e **2 humanos primitivos correndo com clavas** à direita.

### 3.3 Ressalvas Honestas de `02a` e `02b` (v3.3)

Para auditoria transparente de Felipe e Brainiac:

1. **Bota frontal do Nórdico *(RESOLVIDO na v3.3)*:** ambas as botas brancas e prateadas pisam firmemente em **pedra seca e limpa**, sem qualquer poça de lama.
2. **Enquadramento da Terra *(nota cinematográfica)*:** a calota superior da Terra é cortada pela borda `y=0` por enquadramento baixo monumental — sem faixa artificial nem bordas borradas.
3. **Cor do lado poluído da Terra *(RESOLVIDO na v3.3)*:** a metade direita puxa claramente para **cinza-fumaça escuro** com pequenos pontos de brasa (contrastando com o azul-verde limpo à esquerda).
4. **Rifle vs. medalha do Nórdico *(RESOLVIDO na v3.3)*:** na nova postura de mira, o **losango violeta `#8B7CFF` no peito** fica **100% descoberto e legível**, acompanhado do núcleo violeta no corpo do rifle.
5. **Triângulo âmbar do Reptiliano *(RESOLVIDO nativamente na v3.3)*:** a gema `#FFB02E` no peitoral aponta **para CIMA**, alinhada a [`gemas-das-seis-racas.md`](../../design-pack/gemas-das-seis-racas.md).
6. **Hexágono do Grey *(RESOLVIDO na v3.3)*:** o núcleo peitoral `#38B6FF` exibe **hexágono vertical nítido** (recebeu micro-refinamento geométrico supersampleado dentro do engaste metálico original após o upscale `2×`, sem tocar em nenhum pixel de fundo).
7. **Cristais do Arcturiano *(RESOLVIDO na v3.3)*:** exibe **exatamente 3 cristais flutuantes** ao redor do herói, batendo com o turnaround oficial.
8. **Lente dupla fina no Nórdico *(ressalva menor aberta)*:** o acessório violeta no rosto aparece como **óculos/lente dupla fina**, em vez de um monóculo isolado apenas no olho direito.
9. **Respiro e borda da Logo v3-04 em `02b` *(RESOLVIDO na v3.3)*:** posicionada em `x=1172..1591, y=16..460`, com **`22 px` verticais livres acima do topo do halo do Grey** (`y=482`), **`121 px`** à direita do martelo e **`144 px`** à esquerda do cajado; resíduo azul-escuro junto à gema `8h` removido por *flood-fill* externo em memória (`interior_holes=0`, sem alterar o arquivo-fonte `logo_v3_04_cut.png`).
10. **Fundo contínuo sob o Mantis e bordas laterais *(RESOLVIDO na v3.3)*:** zero remendo, zero mancha verde/marrom e zero borda desfocada retangular; toda a pintura vai edge-to-edge até `2688×1512`.
11. **Anunaki — losango ornamental na lateral do martelo *(ressalva menor aberta)*:** a fivela grande do cinto exibe claramente o **quadrado dourado `#D9A441`** (e o elmo traz adorno geométrico frontal), porém o núcleo luminoso na lateral da cabeça do martelo aparece rotacionado em **losango ornamental**.
12. **Fivela do cinto do Reptiliano *(menor)*:** conserva um pequeno entalhe geométrico em `V/Y`, sem alterar a gema principal triangular `#FFB02E` do peitoral voltada para cima.

---

## 4. Inventário de Descartes (`descartes/`)

Todos os arquivos abaixo são preservados **apenas como histórico**, separados claramente entre os **2 rascunhos da Key Art provisória do Sprint 6** e os **3 rascunhos legados do Portão 1 / v1**:

### 4.1 Backups das Key Arts v1/v2/v3 e Rascunhos do Sprint 6 (`8` arquivos)

| Arquivo | Dimensões | Tamanho | Motivo do descarte / backup |
|---|---|---|---|
| [`descartes/02a-v3-remendo-mancha.png`](descartes/02a-v3-remendo-mancha.png) | `2688×1512` | `3,85 MB` (`4.040.373 B`) | Backup obrigatório pré-v3.3: pintura tinha **remendo/inpaint procedural com mancha verde/marrom borrada** atrás do Mantis, bordas laterais desfocadas e apenas **1 filhote chibi solitário** (rejeitado por Felipe em 22/12/2026). |
| [`descartes/02b-v3-remendo-mancha.png`](descartes/02b-v3-remendo-mancha.png) | `2688×1512` | `4,18 MB` (`4.378.070 B`) | Backup obrigatório pré-v3.3: versão com logo sobre a base v3.1 remendada/manchada (e detrito azul residual junto à gema `8h`). |
| [`descartes/02a-v2-mantis-divergente.png`](descartes/02a-v2-mantis-divergente.png) | `2688×1512` | `6,41 MB` (`6.718.318 B`) | Backup obrigatório pré-v3.1: trazia Mantis insetoide divergente da ficha, triângulo do Reptiliano p/ baixo e hexágono do Grey arredondado. |
| [`descartes/02b-v2-logo-cabeca-grey.png`](descartes/02b-v2-logo-cabeca-grey.png) | `2688×1512` | `5,45 MB` (`5.719.007 B`) | Backup obrigatório pré-v3.1: Logo v3-04 sobrepunha a esfera superior do halo do Grey (e detrito azul na borda esq.) + Mantis divergente. |
| [`descartes/02a-key-art-v1-filhote-duplicado.png`](descartes/02a-key-art-v1-filhote-duplicado.png) | `1344×756` | `1,76 MB` (`1.847.119 B`) | Backup histórico v1: trazia 2º filhote chibi duplicado e Mantis divergente. |
| [`descartes/02b-key-art-v1-sem-emblema-filhote-duplicado.png`](descartes/02b-key-art-v1-sem-emblema-filhote-duplicado.png) | `1344×756` | `1,78 MB` (`1.862.601 B`) | Backup histórico v1: versão sem emblema completo Logo v3-04 e com filhote duplicado. |
| [`descartes/chrono_coalition_key_art_v1_1797943653057.png`](descartes/chrono_coalition_key_art_v1_1797943653057.png) | `1344×756` | `1,77 MB` (`1.853.354 B`) | **Nórdico fora do turnaround:** empunha **pistola** de uma mão (não o *Rifle de Luz*), veste túnica curta abotoada dupla com dragona e medalha redonda abaixo de fita violeta; traz respingo de lama na bota e borda poluída da Terra mais alaranjada/quente. |
| [`descartes/chrono_coalition_key_art_v2_1797943726325.png`](descartes/chrono_coalition_key_art_v2_1797943726325.png) | `1344×756` | `1,75 MB` (`1.839.087 B`) | Remove o respingo de lama na bota, esfria o topo direito da Terra e adiciona a flor azul à esquerda, mas **mantém o Nórdico com pistola, dragona e medalha redonda** — substituído por [`02a-key-art-provisoria-sem-logo.png`](02a-key-art-provisoria-sem-logo.png), que traz o *Rifle de Luz* de duas mãos e o casaco longo de gola alta. |

### 4.2 Rascunhos Legados do Portão 1 / v1 (`3` arquivos)

Rejeitados anteriormente por **composição em fila de formatura** e **consistência visual antiga** (antes dos turnarounds e da regra das 6 gemas finais):

| Arquivo | Dimensões | Tamanho | Motivo histórico do descarte |
|---|---|---|---|
| [`descartes/key_art_v1_v1_1797902978407.png`](descartes/key_art_v1_v1_1797902978407.png) | `1344×756` | `1,57 MB` (`1.641.209 B`) | Fila horizontal frontal em linha reta; apenas 1 disco voador; sem Terra bipartida nem degradação do vale; designs antigos (Grey sem halo/luva direita, Nórdico sem monóculo/visor, Mantis realista). |
| [`descartes/key_art_v1_v2_1797903002697.png`](descartes/key_art_v1_v2_1797903002697.png) | `1344×756` | `1,53 MB` (`1.603.481 B`) | Fila de formatura sobre platô; apenas 1 nave; ausência da Terra bipartida/contraste do vale; Arcturiano ainda sem cajado/diadema finais e Mantis sem filhotes estilizados oficiais. |
| [`descartes/key_art_v1_v3_1797903022370.png`](descartes/key_art_v1_v3_1797903022370.png) | `1344×756` | `1,64 MB` (`1.724.736 B`) | Mesma limitação de fila lateral com todos na mesma altura de plano; apenas 1 disco voador; sem Terra bipartida; Nórdico com farda antiga e gema ausente/fora do padrão em várias raças. |

---

## 5. Próximo Passo para Aprovação

1. **Felipe + Brainiac** analisam [`01a-teste-seis-sombras-cego.png`](01a-teste-seis-sombras-cego.png) *antes* de abrir o gabarito `<details>` para validar reconhecimento imediato das 6 sombras.
2. Conferem a escala em [`01b-teste-seis-sombras-escala-gabarito.png`](01b-teste-seis-sombras-escala-gabarito.png) e concluem os **portões individuais** dos 6 personagens + escolha final da **Logo v3**.
3. Só após essas aprovações individuais, decidir se [`02a`](02a-key-art-provisoria-sem-logo.png)/[`02b`](02b-key-art-provisoria-com-logo-v3.png) (v3.3 contínua) são promovidas como Key Art final ou recebem retoque pontual nas ressalvas menores da Seção 3.3 (lente dupla fina no Nórdico, losango ornamental na lateral do martelo do Anunaki e fivela `V/Y` do Reptiliano).
