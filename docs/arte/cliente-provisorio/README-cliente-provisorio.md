# CHRONO COALITION — Telas Provisórias do Cliente (HUD & Fluxo Principal)

> [!WARNING]
> **STATUS: PROVISÓRIO — AGUARDANDO AUDITORIA PEÇA A PEÇA COM FELIPE + BRAINIAC**  
> As 4 telas desta pasta representam o fluxo principal do cliente e do HUD de partida em **caráter exclusivamente provisório**, criadas para validação visual de leitura, paleta e hierarquia antes da implementação definitiva na Unity. Este conjunto **substitui apenas visualmente** o rascunho v1 [`../cliente-tela-inicial.png`](../cliente-tela-inicial.png) (`1344×756`, `1,32 MB`), **sem apagar nem sobrescrever o arquivo histórico**.

**Referências oficiais:** [`direcao-de-arte-e-identidade.md`](../../design-pack/direcao-de-arte-e-identidade.md) (seções 3.3 e 4) · [`gemas-das-seis-racas.md`](../../design-pack/gemas-das-seis-racas.md) · [`README-escolha-logo-v3.md`](../logo-v3/README-escolha-logo-v3.md) · [`horizontal-v3-01.png`](../logo-v3/horizontal/horizontal-v3-01.png)

---

## 1. Paleta Oficial de Interface e Diretrizes de Acessibilidade

Conforme a seção 3.3 de [`direcao-de-arte-e-identidade.md`](../../design-pack/direcao-de-arte-e-identidade.md), o cliente posiciona o jogador **na ponte de comando da nave-mãe da coalizão** olhando para a Terra:

| Papel na interface | Cor | Hex | Uso esperado |
|---|---|---|---|
| Fundo do cliente | Azul-noite profundo | `#0B1026` | Espaço / plano de fundo de menus e transições |
| Painéis e cartas | Azul-marinho escuro | `#151B3D` | Molduras, cards e caixas arredondadas com leve brilho |
| Bordas estruturais | Azul-ardósia | `#2A3566` | Contorno fino de painéis, barras e divisórias |
| Texto principal | Branco aurora | `#F4F7FF` | Títulos e rótulos de leitura prioritária |
| Texto secundário | Azul-claro suave | `#A9B4D8` | Legendas e informações auxiliares |
| Ação principal (`JOGAR` / avançar) | Verde-limão | `#A6E22E` | CTA primário com texto escuro (cor da vida defendida) |
| Perigo / horda humana | Laranja extração | `#FF7043` | Empurrão humano e alertas (nunca vermelho-sangue) |
| Ouro / recompensa | Dourado quente | `#FFC94D` | Recompensas, destaques e indicadores de valor |
| Energia temporal | Violeta | `#8B7CFF` | Cadeados de eras bloqueadas e energia do anel-relógio |

### Regras de acessibilidade, forma + cor e texto

- **Nunca comunicar só por cor:** todo indicador de raça, poder, bloqueio ou estado combina **cor + silhueta/forma geométrica** para leitura por daltônicos e em miniaturas.
- **Ordem oficial das 6 gemas** (sentido horário `12h → 2h → 4h → 6h → 8h → 10h` em anéis, ou esquerda → direita em seletores):
  1. **Grey:** `#38B6FF` — **Hexágono** (Safira pulso)
  2. **Reptiliano:** `#FFB02E` — **Triângulo apontando para cima** (Âmbar de guerra)
  3. **Arcturiano:** `#7FE7DC` — **Gota** (Opala de luz)
  4. **Anunaki:** `#D9A441` — **Quadrado** (Topázio de fundação)
  5. **Mantis:** `#A6E22E` — **Oval vertical / ovo** (Peridoto vivo)
  6. **Nórdico:** `#8B7CFF` — **Losango vertical** (Ametista aurora)
- **Disciplina de texto zero-garbled:** textos de botões secundários, títulos de era, atributos numéricos e descrições de cartas são **propositalmente omitidos na arte base de IA** e entram como tipografia real na Unity (títulos geométricos pesados em caixa alta; corpo humanista arredondado; números tabulares para dano/recarga).

---

## 2. Inventário das Telas Provisórias e Referências

Todas as imagens do conjunto foram verificadas diretamente em disco (dimensões, modo de cor e tamanho real):

| Arquivo | Dimensões | Tamanho | Modo | Origem / Composição | Função |
|---|---|---|---|---|---|
| [`01-tela-inicial-ponte-provisoria.png`](01-tela-inicial-ponte-provisoria.png) | `1344×756` | `1,48 MB` (`1.556.232 B`) | RGB | Composição PIL sobre `descartes/01-tela-inicial-base-sem-texto.png` + wordmark de `../logo-v3/horizontal/horizontal-v3-01.png` + rótulo `JOGAR` | Tela inicial na ponte da nave-mãe |
| [`02-mapa-de-eras-anel-temporal.png`](02-mapa-de-eras-anel-temporal.png) | `1344×756` | `1,49 MB` (`1.558.855 B`) | RGB | Mockup de interface sem texto | Mapa circular de 10 eras ao redor da Terra |
| [`03-selecao-de-heroi-provisoria.png`](03-selecao-de-heroi-provisoria.png) | `1344×756` | `1,22 MB` (`1.276.373 B`) | RGB | Mockup de interface sem texto | Seleção de herói (exemplo: Grey) |
| [`04-hud-partida-e-draft-poderes.png`](04-hud-partida-e-draft-poderes.png) | `1344×756` | `1,55 MB` (`1.626.380 B`) | RGB | Mockup de interface sem texto (Era 1 Primitiva) | HUD mínimo + overlay de draft de 3 cartas |
| [`descartes/01-tela-inicial-base-sem-texto.png`](descartes/01-tela-inicial-base-sem-texto.png) | `1344×756` | `1,43 MB` (`1.501.032 B`) | RGB | Base limpa sem tipografia nem rótulo no botão | Matriz intermediária da tela `01` |

**Arquivo histórico preservado (não alterado):**

- [`../cliente-tela-inicial.png`](../cliente-tela-inicial.png) — `1344×756`, `1,32 MB` (`1.384.910 B`), rascunho v1 com logo conceitual anterior, fila frontal estática, botão em inglês (`PLAY`) e designs pré-turnaround. Mantido intacto apenas como referência evolutiva.

### Nota técnica da composição de `01` (zero texto garbled de IA)

Para eliminar qualquer erro tipográfico gerado por IA, a tela [`01-tela-inicial-ponte-provisoria.png`](01-tela-inicial-ponte-provisoria.png) foi montada em **Python PIL** diretamente sobre [`descartes/01-tela-inicial-base-sem-texto.png`](descartes/01-tela-inicial-base-sem-texto.png) (comparação pixel a pixel mostra **`6,35%`** dos pixels alterados com diferença `> 5` por canal):

- **Wordmark oficial `CHRONO COALITION`** (`x=450..905`, `y=82..277` — `456×196 px`): extraído exclusivamente de [`../logo-v3/horizontal/horizontal-v3-01.png`](../logo-v3/horizontal/horizontal-v3-01.png), preservando a tipografia metálica azul/dourada oficial sem duplicar o selo do Grey.
- **Botão `JOGAR`** (`x=612..723`, `y=693..716` — `112×24 px`): rótulo nítido em caixa alta escura centralizado sobre a pílula verde-limão `#A6E22E`.
- **Resultado nas 4 telas (`01` a `04`):** **zero texto garbled ou alucinado por IA** em todo o conjunto provisório.

---

## 3. Análise e Auditoria Honesta Peça a Peça

Esta seção registra o que **funciona bem** e os **desvios reais encontrados em inspeção visual direta (com zoom)**, sem omitir falhas antes da revisão de Felipe e Brainiac.

### 3.1 Tela 01 — Ponte de Comando / Tela Inicial ([`01-tela-inicial-ponte-provisoria.png`](01-tela-inicial-ponte-provisoria.png))

**O que foi aprovado visualmente no mockup:**
- Composição na ponte da nave-mãe com consoles laterais, Terra bipartida ao centro (metade esquerda verde limpa / metade direita com fumaça e focos de poluição/incêndio), wordmark oficial da Logo v3 e botão `JOGAR` em verde-limão `#A6E22E` flanqueado por 3 ícones limpos (configurações, skins/cabide e globo).
- **As 6 gemas no janelão da ponte estão em ordem horária EXATA** (`12h → 2h → 4h → 6h → 8h → 10h`):
  - `12h`: **Grey** — hexágono azul `#38B6FF`
  - `2h`: **Reptiliano** — triângulo âmbar apontando para cima `#FFB02E`
  - `4h`: **Arcturiano** — gota ciano `#7FE7DC`
  - `6h`: **Anunaki** — quadrado dourado `#D9A441`
  - `8h`: **Mantis** — oval vertical verde-limão `#A6E22E`
  - `10h`: **Nórdico** — losango vertical violeta `#8B7CFF`
- Humor e vida da ponte alinhados à seção 4 da direção de arte (Grey fazendo anotações, Arcturiano levitando, Nórdico ajeitando a gola, Anunaki projetando pirâmide holográfica, Mantis em pose travessa no primeiro plano).

**Achados menores / desvios para corrigir na versão final:**
1. **Triângulo do Reptiliano invertido/inclinado:** tanto a gema `#FFB02E` no peitoral quanto o símbolo na fivela do cinto apontam para **baixo** (com leve inclinação da pose 3/4 de braços cruzados), divergindo da regra oficial de **triângulo apontando para cima**.
2. **Cristal peitoral do Grey parcialmente encoberto:** o tablet luminoso e a mão esquerda passam à frente do peito, escondendo parte da gema hexagonal `#38B6FF` (apesar de o halo dorsal de 3 esferas e a *Luva de Pulso* no braço direito estarem legíveis).
3. **4 cristais no Arcturiano em vez de 3:** há **4 cristais cianos flutuando** ao redor dos ombros (2 à esquerda, 2 à direita), em vez dos **3 cristais** do turnaround oficial.
4. **Escala do Anunaki próxima à do Nórdico no deque:** lado a lado à direita, o Anunaki aparece quase na mesma altura aparente do Nórdico — mais largo e maciço, mas comprimindo a diferença oficial de porte (`2,55 m` vs. `1,95 m`).
5. **Outros detalhes finos observados no zoom:**
   - O **Nórdico** usa visor/óculos fino de duas lentes violeta em vez de monóculo isolado no olho direito, e a medalha peitoral se apresenta pequena e composta abaixo de um discreto emblema losangular; está sem o *Rifle de Luz* (pose de descanso na ponte).
   - O **Mantis** aparece sem os filhotes chibi visíveis e, na postura agachada, a gema oval `#A6E22E` do tórax fica pouco exposta.
   - O **contorno esquerdo da letra `C` de `CHRONO`** encosta/sobrepõe levemente o 4º cristal flutuante (mais à direita) do Arcturiano.
   - A metade poluída da Terra mescla fumaça cinza com pontos alaranjados de incêndio (avaliar se mantém o contraste cinza/fumaça ou calor de extração).

---

### 3.2 Tela 02 — Mapa de Eras em Anel Temporal ([`02-mapa-de-eras-anel-temporal.png`](02-mapa-de-eras-anel-temporal.png))

**O que foi aprovado visualmente no mockup:**
- Fundo `#0B1026` com borda chanfrada discreta, apenas o ícone de voltar (`↩`) no canto superior esquerdo e **zero texto** (pronto para rótulos e tooltip na Unity).
- Terra bipartida ao centro do anel-relógio de bronze e energia ciano, cercada por **10 medalhões circulares em sentido horário** que retratam fielmente a degradação do vale e do rio:
  1. `12h` — **Era 1 (Primitiva):** floresta saturada e rio azul limpo.
  2. `~1h15` — **Era 2 (Egito):** dunas douradas, pirâmide e rio turquesa.
  3. `~2h30` — **Era 3 (Clássica):** aqueduto, colunas de mármore, cais e embarcação.
  4. `~3h45` — **Era 4 (Medieval):** castelo de pedra, roda d'água e rio azul.
  5. `~4h45` — **Era 5 (Navegações):** farol no cais, veleiros e mar azul-esverdeado.
  6. `6h` — **Era 6 (Industrial):** chaminés com fumaça densa, fábricas de tijolo e rio marrom.
  7. `~7h15` — **Era 7 (Guerras):** céu nublado cinza, trincheiras de lama e árvores secas.
  8. `~8h30` — **Era 8 (Atual):** concreto urbano, ponte e canal acinzentado.
  9. `~9h45` — **Era 9 (Futura Próxima — bloqueada):** megacidade escura com luz âmbar e **cadeado temporal violeta `#8B7CFF`**.
  10. `~10h45` — **Era 10 (Cascata — bloqueada):** deserto cinza-azulado quase monocromático com torres/plumas de extração e **cadeado temporal violeta `#8B7CFF`**.

**Desvio obrigatório para corrigir na UI final:**
- **Os 6 engastes pequenos internos do anel-relógio saíram como gemas genéricas e fora da paleta/ordem oficial.** Na inspeção em zoom, o anel traz 6 pedras lapidadas de formato quase idêntico (octogonal/redondo) nas cores erradas, em sentido horário: verde (`~1h`), azul escuro (`~3h`), âmbar (`~5h`), roxo (`~7h`), ciano (`~9h`) e **um rubi vermelho (`~11h`)** — cor inexistente entre as 6 raças e contrária à direção de arte (que evita vermelho-sangue como cor de sistema).
- **Ação obrigatória na Unity:** substituir esses 6 engastes pelos ícones vetoriais/sprites oficiais de [`gemas-das-seis-racas.md`](../../design-pack/gemas-das-seis-racas.md) em sentido horário exato:
  - `12h`: **#38B6FF** (hexágono)
  - `2h`: **#FFB02E** (triângulo apontando para cima)
  - `4h`: **#7FE7DC** (gota)
  - `6h`: **#D9A441** (quadrado)
  - `8h`: **#A6E22E** (oval vertical)
  - `10h`: **#8B7CFF** (losango vertical)

---

### 3.3 Tela 03 — Seleção de Herói ([`03-selecao-de-heroi-provisoria.png`](03-selecao-de-heroi-provisoria.png))

**O que foi aprovado visualmente no mockup:**
- Paleta fiel (`#0B1026`, `#151B3D`, `#2A3566`), dominância de cor da raça selecionada (**Grey `#38B6FF`**) e botão de ação em verde-limão `#A6E22E`.
- **Grey central fiel ao turnaround:** proporção cabeça grande/corpo fino levitando sobre anéis azuis, halo dorsal de 3 esferas, *Luva de Pulso* correta no braço anatômico direito e sobretudo branco-cinza de gola alta.
- **Painel esquerdo puramente icônico:** emblema hexagonal `#38B6FF`, detalhe isolado da *Luva de Pulso* e detalhe isolado do halo dorsal.
- **Painel direito com 6 barras icônicas de atributos** (vida, energia, velocidade, precisão/alcance, defesa e obra/dano) + **4 ícones de habilidades** em moldura quadrada.
- **Rodapé com as 6 gemas em ordem EXATA (esquerda → direita):**
  1. Grey — Hexágono `#38B6FF` *(ativo com colchetes de seleção)*
  2. Reptiliano — Triângulo âmbar para cima `#FFB02E`
  3. Arcturiano — Gota ciano `#7FE7DC`
  4. Anunaki — Quadrado dourado `#D9A441`
  5. Mantis — Oval vertical verde-limão `#A6E22E`
  6. Nórdico — Losango vertical violeta `#8B7CFF`
- **Botão verde-limão sem rótulo (intencional):** deixado propositalmente em branco para impedir texto distorcido por IA; o rótulo real (`CONFIRMAR` ou `SELECIONAR`) entra como texto nativo na UI da Unity.

**Notas menores para a implementação na Unity:**
- Nome do herói, palavra de função (ex.: `CONTROLAR`, conforme seção 4 da direção de arte) e eventuais rótulos/valores numéricos das barras entram exclusivamente na camada de UI da Unity.
- Na textura final do modelo 3D/ilustração do Grey, garantir nitidez geométrica plana (*flat-glow*) no **hexágono `#38B6FF` peitoral** (no ângulo 3/4 do mockup ele fica pequeno/levemente facetado).

---

### 3.4 Tela 04 — HUD da Partida & Draft de Poderes ([`04-hud-partida-e-draft-poderes.png`](04-hud-partida-e-draft-poderes.png))

**O que foi aprovado visualmente no mockup:**
- Cenário da Era 1 Primitiva vivo (floresta verde, rio limpo, ponte de toras, paliçada, Grande Fogueira com totens e humanos simpáticos de clava), Grey levitando à esquerda sem minimapa poluindo a tela (alinhado à seção 4: *o corredor é a informação*).
- **HUD mínimo no topo e rodapé:**
  - **Topo central:** barra **cabo de guerra da fronteira** (azul `#38B6FF` vs. laranja extração `#FF7043` com marcador central em losango luminoso) acompanhada por **3 ícones de torre** ao todo (`1` silhueta rachada/destruída com contorno azul à esquerda + `2` torres intactas à direita em laranja `#FF7043` e dourado `#FFC94D`).
  - **Rodapé central:** dock compacto com barra fina de energia/recurso acima e **5 ícones circulares de habilidade/ação** (vórtice, disparo, pulso, onda e nave/abdução).
- **Draft de poderes sobre o anel temporal congelado (3 cartas):**
  - **Carta esquerda (Grey):** **hexágono azul `#38B6FF`** correto no topo (arte: disco/vórtice de abdução).
  - **Carta central (Reptiliano):** **triângulo âmbar apontando para cima `#FFB02E`** correto no topo (arte: escudo de escamas com brasa).
  - **Carta direita (Arcturiano):** **gota ciano `#7FE7DC`** correta no topo (arte: lótus sob cúpula de luz).
- **Áreas inferiores das 3 cartas propositalmente em branco:** moldura de título e caixa de descrição vazias, prontas para receber texto localizado real na Unity (zero erro de IA).

**Notas menores para a implementação na Unity:**
- **Semântica dos 3 ícones de torre:** definir na Unity se o indicador mostra todas as torres restantes humanas em `#FF7043` (com silhuetas apagadas para as já derrubadas) e padronizar a cor da segunda torre intacta (atualmente uma em laranja `#FF7043` e outra em dourado `#FFC94D`).
- **Elementos previstos na direção de arte ainda ausentes no mockup estático:** barras dedicadas de **vida do herói** e **vida da base**, além do **temporizador de 10 segundos** do draft no co-op — todos entram como widgets nativos na Unity.
- **Anel temporal congelado do draft:** utiliza 4 losangos pequenos ornamentais nos pontos cardeais; na versão final, pode reutilizar o anel oficial com as 6 gemas.
- Em escala reduzida no campo de batalha, o hexágono peitoral do Grey fica mínimo/simplificado (garantir leitura na silhueta/aura `#38B6FF` do sprite ou shader em jogo).

---

## 4. Resumo Executivo para a Auditoria (Felipe + Brainiac)

| Tela | Veredito do mockup | Principal ajuste na versão final / Unity |
|---|---|---|
| [`01`](01-tela-inicial-ponte-provisoria.png) | Forte — 6 gemas em ordem exata, logo v3 e `JOGAR` nítidos | Virar triângulo do Reptiliano p/ cima, liberar peito do Grey, ajustar Arcturiano de 4 para 3 cristais, ampliar escala do Anunaki, monóculo do Nórdico e respiro do `C` |
| [`02`](02-mapa-de-eras-anel-temporal.png) | Forte — 10 eras + degradação + cadeados `#8B7CFF` fiéis | **Trocar os 6 engastes internos genéricos (incluindo rubi vermelho)** pelas 6 formas/cores oficiais em `12h → 10h` + inserir rótulos das eras na Unity |
| [`03`](03-selecao-de-heroi-provisoria.png) | Muito forte — Grey fiel, 6 gemas corretas e UI limpa | Inserir rótulo `CONFIRMAR`/`SELECIONAR` no botão verde-limão, nome, função e valores na Unity |
| [`04`](04-hud-partida-e-draft-poderes.png) | Muito forte — HUD limpo e 3 cartas com gemas corretas | Preencher texto das cartas na Unity, adicionar vida do herói/base + timer de 10 s e padronizar cores dos ícones de torre |
