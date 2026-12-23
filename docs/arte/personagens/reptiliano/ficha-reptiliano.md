# REPTILIANO — Ficha Completa de Personagem (Padrão MOBA · Portão 2)

**Status:** Pronto para **auditoria do Brainiac e aprovação do Felipe** *(Portão 2 — nenhum personagem além do Reptiliano foi iniciado)*  
**Data:** 22/12/2026 *(Sprint 2 · 21–22/12/2026)*  
**Raça:** 02 / 06 — **REPTILIANO** (*"O Tanque / Linha de Frente"*)  
**Paleta da raça:** Verde escamas **`#2FA84F`** · Âmbar de guerra **`#FFB02E`** · Obsidiana **`#1A1E26`** · Capa carmesim-ferrugem **`#7A2420`** *(detalhes em bronze/osso)*  
**Verbo de função:** **SEGURAR**

> **Fala-símbolo:** *"Esse de clava tem coragem."* / *"Atrás de mim, cientista."* / *"Honra não se negocia."*

> **REGRA OBRIGATÓRIA DA GEMA DA RAÇA (ver [gemas-das-seis-racas.md](../../../design-pack/gemas-das-seis-racas.md)):**  
> **Âmbar de guerra (`#FFB02E`) — Triângulo apontando para CIMA**, engastado no centro da armadura peitoral como olho de brasa.  
> O mesmo formato, cor e brilho devem ser **idênticos** na moldura da **Logo v3 (posição 2h)**, **em TODAS as 12 skins**, nas **4 armas**, nas **3 torres** e no dorso da **nave-garra**. Skin pode variar o material ao redor, **nunca** a cor, o formato ou a orientação para cima do triângulo âmbar. Em P&B e em miniatura, a ponta para cima identifica o Reptiliano sozinha.

---

## 1. Direção de Design (Padrão MOBA — Assimetria e Peso de Linha de Frente)

| Pilar | Como foi resolvido no redesign |
|---|---|
| **Silhueta assimétrica única na sombra** | **Ombreira superdimensionada de obsidiana e espinhos de osso SEMPRE no ombro ESQUERDO anatômico** + **capa curta rasgada carmesim-ferrugem `#7A2420` presa no ombro DIREITO** + **crista dorsal** correndo da cabeça ao dorso + **cauda única, longa e rígida**. Testada em preto sólido em [`02-silhueta-preta.png`](aprovados/02-silhueta-preta.png). |
| **Proporção exagerada** | Tronco largo e musculoso em V, antebraços massivos com manoplas blindadas de obsidiana/bronze, pernas curtas e firmes com 3 dedos frontais por pé, focinho crocodiliano largo e mandíbula pesada. |
| **Fonte de poder visível** | **Gema triângulo âmbar `#FFB02E` apontando para cima** no centro do peitoral (olho de brasa) + **3 garras de energia âmbar** projetadas de cada manopla *(nunca azul do Grey)* + fissuras em brasa que acendem nas escamas sob a Passiva/Ultimate. |
| **Postura, peso & rosto** | Guerreiro honrado e impaciente; anda pesado (chão treme de leve) e, parado, afia as garras diante do peito. 6 expressões dedicadas em [`04-expressoes.png`](aprovados/04-expressoes.png): sorriso desafiador, rugido de guerra, irritação/desdém, avaliação séria, *Fúria Primordial* em brasa e choque/surpresa. |
| **Cor em blocos (color blocking)** | Escamas verdes `#2FA84F` com reflexo dourado, placas tribais escuras de obsidiana `#1A1E26` com meandros gravados em bronze, capa rasgada carmesim-ferrugem `#7A2420`, energia e olhos exclusivamente em âmbar `#FFB02E`. |

---

## 2. Identidade, Lore e Atributos

- **Origem / primeiro contato:** Guerreiro territorial antigo; humanos do futuro invadiram um mundo-colônia seu para minerar.
- **Fracasso solo:** Venceu a batalha aberta na linha de frente, mas perdeu o planeta drenado antes de impedir a retirada humana. *(Dívida de honra: "ninguém destrói um mundo sob a minha guarda de novo.")*
- **Arco narrativo (ver [lore-fechada-v1.md](../../../lore/lore-fechada-v1.md)):** Sai da mentira de que *"segurar forte o bastante resolve tudo"* quando o rio turvo da Era 4 reacende a memória da colônia perdida; respeitar a coragem de humanos como Uga e Teobaldo o impede de odiar a espécie. No clímax da Era 10, baixa as garras para proteger o canal de transmissão em vez de golpear o inimigo rendido; no epílogo jogável (*A lição da honra*), torna-se guarda do planeta ensinando humanos a proteger mata e rio — ajoelhado e desajeitado plantando uma muda: *"Proteger também é lutar. Só que devagar."*
- **Atributos** *(escala 0–10 de [`raca-reptiliano.md`](../../../design-pack/raca-reptiliano.md))*:
  - Vida: **10** · Dano: **7** *(de perto)* · Velocidade: **4** · Alcance: **2** · Controle: **5** · Construção: **4**
- **Fraqueza:** Lento e de curto alcance; atiradores e humanos que mantêm distância o derretem antes de ele encostar. Depende do **Grey** para juntar/desacelerar a horda e do **Arcturiano** para sustentar a linha.

---

## 3. Kit de Combate e Habilidades

Referências visuais em [`05a-movimento-locomocao.png`](aprovados/05a-movimento-locomocao.png), [`05b-movimento-reacao.png`](aprovados/05b-movimento-reacao.png), [`06a-combate-basico-habilidades.png`](aprovados/06a-combate-basico-habilidades.png) e [`06b-combate-furia-ultimate.png`](aprovados/06b-combate-furia-ultimate.png).

| Slot | Nome | Descrição |
|---|---|---|
| **Passiva** | Escamas de Guerra | Reduz o dano recebido (projéteis e golpes ricocheteiam com faíscas); quanto menos vida, mais brasa acende nas escamas e mais dano ele causa (fica perigoso encurralado). |
| **Básico** | Garras de Energia | Combos curtos com as 3 garras âmbar de cada manopla, rasgando em arco à frente dele. |
| **Habilidade 1** | Investida | Avança derrubando humanos no caminho em onda de impacto âmbar; serve para entrar na horda e voltar para defender. |
| **Habilidade 2** | Provocação Ancestral | Rugido com ondas circulares âmbar que obriga os humanos próximos a atacarem ele em vez dos aliados (protege Grey e Arcturiano). |
| **Habilidade 3** | Cauda-Chicote | Gira a cauda única e joga todos ao redor para longe, abrindo espaço em 360°. |
| **Ultimate** | **FÚRIA PRIMORDIAL** | Cresce de porte, escamas e capa entram em brasa âmbar, dano e velocidade sobem e cada golpe/impacto no chão racha o terreno e derruba — por alguns segundos é um exército de um só. |

**Sinergias:** **Grey** (junta e congela para o Reptiliano limpar) · **Arcturiano** (cura + escudo = muralha que não cai) · **Mantis** (Reptiliano segura a frente, enxame come pelas bordas) · **Anunaki** (Reptiliano distrai a horda, Anunaki demole a torre).  
**Poderes roguelike temáticos (draft 1-de-3):** Escamas que refletem projétil · Investida que deixa rastro de fogo · Provocação que também cura · Fúria que dura o dobro · Cauda que puxa humanos para perto em vez de jogar longe.

---

## 4. As 4 Armas Compráveis *(3 níveis cada · skins cosméticas à parte)*

> **Regra de tanque (correção do Felipe em 21/12/2026):** O Reptiliano **NÃO possui arma de alcance médio nem lança**. A **Âncora Ancestral** é estritamente uma **ferramenta de tanque em corrente curta** que fisga e puxa o humano para dentro do alcance das garras.

Todas as 4 armas carregam o **triângulo âmbar `#FFB02E` apontando para cima** (ver [`07a-armas-isoladas.png`](aprovados/07a-armas-isoladas.png) e [`07b-armas-na-mao.png`](aprovados/07b-armas-na-mao.png)):

| # | Arma | Papel | Visual / Silhueta (`07a` e `07b`) |
|---|---|---|---|
| 1 | **Garras de Energia** *(inicial)* | Dano equilibrado de perto | Par de manoplas de obsidiana/bronze com escamas verdes, espinhos de osso, triângulo âmbar no dorso e 3 lâminas de energia `#FFB02E` cada. |
| 2 | **Machado de Obsidiana Cósmica** | Lento, dano enorme em área (bom contra humano grande/chefe) | Machado pesado de duas mãos, lâmina dupla em obsidiana com veias de brasa âmbar, meandros gravados, cabo revestido de escama verde e triângulo âmbar central. |
| 3 | **Âncora Ancestral** | **Ferramenta de tanque em corrente curta:** arremessa, fisga 1 humano e **puxa para perto** *(sem alcance médio / sem lança!)* | Âncora pesada de pedra/metal escuro com ganchos curvos, triângulo âmbar no cruzamento da haste, **corrente curta** de elos metálicos e punho de empunhadura em bronze. |
| 4 | **Escudo de Escamas Vivas** | Quase não causa dano; bloqueia projéteis e devolve parte do impacto (proteção de time) | Escudo largo de escamas verdes vivas emoldurado por obsidiana, bronze e espinhos de osso, com grande triângulo âmbar apontando para cima no centro. |

---

## 5. As 3 Torres / Construções Colocáveis *(escala + estados Íntegra / Rachada / Destruída)*

Regra tática: construções do Reptiliano **seguram território na força** — são as que os humanos mais demoram para derrubar. Todas carregam o **triângulo âmbar `#FFB02E` apontando para cima** como núcleo visível (ver [`08a-torres-escala-comparativa.png`](aprovados/08a-torres-escala-comparativa.png) e [`08b-torres-estados-dano.png`](aprovados/08b-torres-estados-dano.png)).

| # | Construção | Função | Leitura visual de dano (`08b`, zero barra de HP) |
|---|---|---|---|
| 1 | **Muralha Viva** | Parede de escamas que bloqueia o corredor e regenera *(upgrade: espinhos que ferem quem bate)* | Barreira baixa/larga (~1,3× a altura do herói) com escamas, pilastras de obsidiana e espinhos → topo lascado, fumaça e gema trincada → metade superior colapsada em entulho fumegante |
| 2 | **Ninho de Dardos** | Cospe espinhos venenosos nos humanos próximos *(upgrade: cadência e veneno)* | Torre orgânica bulbosa (~1,9×) sobre garras de obsidiana com 4 bocais disparando dardos verde-limão → inclinada com bocais fumegando e gema trincada → tombada de lado no chão, apagada |
| 3 | **Totem de Guerra** | Aliados próximos causam mais dano e não são empurrados *(upgrade: cura devagar)* | Monólito de obsidiana (~2,6×) com presas, faixas carmesim e cristal piramidal/triangular âmbar no topo → inclinado com base trincada e aura apagada → partido e caído no chão sem o cristal |

---

## 6. Nave — Garra Orgânica Verde-Escura *(4 funções, recarga longa)*

Carapaça orgânica de escamas verde-escuras em formato de **garra dupla curva**, veias luminosas verdes, ornamentos bronze/obsidiana gravados, mandíbula frontal e **grande triângulo âmbar `#FFB02E` apontando para cima** incrustado no dorso (ver [`09-nave-sabotagem.png`](aprovados/09-nave-sabotagem.png)):

1. **Sabotagem (versus):** despeja jato/poça ácida verde-limão no corredor adversário que corrói construções e deixa heróis lentos. *(Cena em `09` coerente com a Era Primitiva: paliçada de estacas, torre de vigia de madeira e humanos de clava/tanga.)*
2. **Desembarque:** larga o Reptiliano (ou o time) direto no meio da horda/torre humana, com impacto que derruba em volta.
3. **Bombardeio de Espinhos:** passagem rasante soltando espinhos na horda.
4. **Muralha Orbital:** projeta um escudo temporário sobre a base aliada.

---

## 7. Catálogo das 12 Skins Cosméticas *(zero pay-to-win · silhueta e triângulo `#FFB02E` preservados)*

Diretriz do Felipe (21/12/2026): catálogo generoso de cosméticos como principal aposta de monetização cogitada. **TODAS as 12 skins** mantêm o porte musculoso de tanque, a cauda única, as 3 garras de energia âmbar e o **triângulo âmbar `#FFB02E` apontando para cima** centralizado no peito:

| # | Skin | Prancha | Adaptação temática |
|---|---|---|---|
| 1 | **Armadura Dourada Cerimonial** | `10a` | Placas douradas ornamentadas com esmeraldas nas ombreiras e capa branco-dourada. |
| 2 | **Camuflado de Selva** | `10a` | Ombreiras de folhagem tribal, arnês tático e calça camuflada militar verde-oliva. |
| 3 | **Terno e Gravata** *(piada: "eles estão entre nós")* | `10a` | Terno social cinza-chumbo, camisa branca, gravata vermelha, lenço no bolso e maleta de couro — cauda aparente e triângulo âmbar sobre a gravata. |
| 4 | **Gladiador Romano** | `10a` | Elmo com pluma vermelha, couraça de bronze/couro, saiote de tiras e capa carmesim. |
| 5 | **Xamã Tribal com Pintura de Guerra** | `10a` | Pintura branca corporal, colar de presas, penas coloridas nos ombros, saiote de pele e braçadeiras de osso. |
| 6 | **Escamas Negras de Obsidiana e Lava** | `10a` | Corpo vulcânico de placas negras rachadas por veias incandescentes de lava âmbar-alaranjada. |
| 7 | **Escamas Brancas de Gelo** | `10b` | Escamas branco-gélidas, armadura prata/azul-gelo e cristais de gelo nos ombros e antebraços. |
| 8 | **Motoqueiro de Jaqueta de Couro** | `10b` | Colete de couro preto com tachas, corrente na cintura, óculos escuros e luvas rebitadas. |
| 9 | **Chef de Cozinha** *(humor)* | `10b` | Dólmã branco, avental, chapéu de chef e **cauda enrolada segurando uma frigideira** *(adaptação visual da "panela" citada na ficha original)*. |
| 10 | **Lutador de Sumô** | `10b` | Coque tradicional, faixas nos antebraços, mawashi na cintura e triângulo âmbar preso por cordão no peito. |
| 11 | **Faraó Egípcio** | `10b` | Toucado listrado azul/dourado, colar peitoral ornamentado, braçadeiras douradas e saiote plissado. |
| 12 | **Natalino** *(evento)* | `10b` | Traje vermelho/branco de inverno, cinto de fivela dourada, gorro e **guirlanda iluminada com pisca-pisca e laço vermelho na cauda**. |

---

## 8. Índice Completo das 15 Pranchas Aprovadas *(e O Que Cada Uma Decide)*

Todas as **15 pranchas (`01` a `10b`)** têm dimensões **1344×756 (16:9)** e foram geradas via **Nano Banana nativo (cota Google AI Ultra 20x)**, sem chamar `gemini-api` externa por causa do **HTTP 429 (`monthly spending cap`)** da chave de API (ver registro no [briefing do Sprint 2](../../../design-pack/sprint-2-orientacao-antigravity.md)).

| Arquivo | Decisão visual | Resolução / Tamanho | Origem / Motor |
|---|---|---|---|
| [`01-turnaround-regua.png`](aprovados/01-turnaround-regua.png) | Trava 4 vistas alinhadas (Frente, Perfil, Costas, 3/4), régua, paleta de 5 blocos (sem texto), assimetria ombreira esq. / capa dir. e cauda única | 1344×756 · 1,31 MB | Nano Banana nativo (Ultra 20x) |
| [`02-silhueta-preta.png`](aprovados/02-silhueta-preta.png) | Prova leitura instantânea na sombra (frente, 3/4 em investida, pose de rugido) | 1344×756 · 0,76 MB | Nano Banana nativo (Ultra 20x) |
| [`03-splash-art-acao.png`](aprovados/03-splash-art-acao.png) | Splash dramática em cânion primitivo com garras âmbar, torre em chamas e nave-garra sob raios | 1344×756 · 1,55 MB | Nano Banana nativo (Ultra 20x) |
| [`04-expressoes.png`](aprovados/04-expressoes.png) | Grade 3×2 travando 6 expressões (confiança, rugido, irritação, sério, fúria em brasa, surpresa) | 1344×756 · 1,38 MB | Nano Banana nativo (Ultra 20x) |
| [`05a-movimento-locomocao.png`](aprovados/05a-movimento-locomocao.png) | Idle (afiando garras), andar pesado rachando chão, corrida e *Investida* com poeira/rastros | 1344×756 · 1,12 MB | Nano Banana nativo (Ultra 20x) |
| [`05b-movimento-reacao.png`](aprovados/05b-movimento-reacao.png) | Bloqueando impacto, queda/derrapagem em poeira e recuperação cravando garras âmbar no solo | 1344×756 · 1,28 MB | Nano Banana nativo (Ultra 20x) |
| [`06a-combate-basico-habilidades.png`](aprovados/06a-combate-basico-habilidades.png) | *Garras de Energia*, *Investida*, *Provocação Ancestral* e *Cauda-Chicote* contra silhuetas primitivas | 1344×756 · 1,36 MB | Nano Banana nativo (Ultra 20x) |
| [`06b-combate-furia-ultimate.png`](aprovados/06b-combate-furia-ultimate.png) | Passiva *Escamas de Guerra* (projéteis ricocheteando) e Ultimate *FÚRIA PRIMORDIAL* em brasa | 1344×756 · 1,51 MB | Nano Banana nativo (Ultra 20x) |
| [`07a-armas-isoladas.png`](aprovados/07a-armas-isoladas.png) | Design isolado das 4 armas (com triângulo âmbar `#FFB02E` e corrente curta na *Âncora Ancestral*) | 1344×756 · 1,04 MB | Nano Banana nativo (Ultra 20x) |
| [`07b-armas-na-mao.png`](aprovados/07b-armas-na-mao.png) | Escala e empunhadura real das 4 armas — *Âncora* fisgando e puxando humano para perto | 1344×756 · 1,30 MB | Nano Banana nativo (Ultra 20x) |
| [`08a-torres-escala-comparativa.png`](aprovados/08a-torres-escala-comparativa.png) | Escala real das 3 construções íntegras lado a lado com o Reptiliano | 1344×756 · 1,17 MB | Nano Banana nativo (Ultra 20x) |
| [`08b-torres-estados-dano.png`](aprovados/08b-torres-estados-dano.png) | Matriz 3×3: Íntegra → Rachada → Destruída (sem barra de HP) | 1344×756 · 1,12 MB | Nano Banana nativo (Ultra 20x) |
| [`09-nave-sabotagem.png`](aprovados/09-nave-sabotagem.png) | Estudo 3/4 da nave-garra verde-escura + cena de sabotagem ácida em corredor primitivo coerente | 1344×756 · 1,40 MB | Nano Banana nativo (Ultra 20x) |
| [`10a-skins-01-a-06.png`](aprovados/10a-skins-01-a-06.png) | Skins cosméticas 1–6 (inclui *Terno e Gravata*) com triângulo âmbar preservado | 1344×756 · 1,21 MB | Nano Banana nativo (Ultra 20x) |
| [`10b-skins-07-a-12.png`](aprovados/10b-skins-07-a-12.png) | Skins cosméticas 7–12 (inclui *Chef* c/ frigideira e *Natalino* c/ guirlanda na cauda) | 1344×756 · 1,27 MB | Nano Banana nativo (Ultra 20x) |

**Descartes preservados em [`descartes/`](descartes/):**
- [`00-concept-v1.png`](descartes/00-concept-v1.png) — **vencedor / base do turnaround**: melhor assimetria MOBA (ombreira de osso/obsidiana à esquerda, capa curta carmesim à direita, triângulo âmbar apontando para cima, cauda única).
- [`00-concept-v2.png`](descartes/00-concept-v2.png) — descartado: ombreiras quase simétricas, enfraquecendo a leitura rápida na silhueta.
- [`00-concept-v3.png`](descartes/00-concept-v3.png) — descartado: armadura simétrica carregada de runas laranja e **duas pontas de cauda** saindo atrás (erro anatômico).
- [`03-splash-candidata-v1.png`](descartes/03-splash-candidata-v1.png) — candidata forte, porém preterida por [`03-splash-art-acao.png`](aprovados/03-splash-art-acao.png), que trouxe céu de tempestade/raios, arco de corte âmbar e contraste dramático superiores.

**Notas honestas para auditoria / passagem ao Meshy:**
- **`02-silhueta-preta.png`:** existem finas linhas brancas internas de separação entre membro, capa e cauda (o preenchimento não é 100% contínuo em 3 pontos), embora a leitura geral da silhueta permaneça intacta e imediata. O 3º passe para eliminar esses filetes bateu **HTTP 503**.
- **`08b-torres-estados-dano.png`:** primeira passada aprovada e limpa para os 3 estados de cada torre. Um 2º passe opcional para colapsar ainda mais o topo da *Muralha Viva* destruída bateu **`RESOURCE_EXHAUSTED`** de cota de imagem (reset estimado em ~2h56m).
- **`01-turnaround-regua.png` (Meshy 3D):** consistente nas 4 vistas — ombreira esquerda com espinhos no lado anatômico correto em todas as vistas, capa curta carmesim do lado direito e cauda única. Na geração 3D no Meshy, **travar rigorosamente a assimetria** (sem espelhar a ombreira/capa) e **manter a ponta do triângulo âmbar `#FFB02E` sempre apontando para CIMA** no peitoral *(o pequeno detalhe triangular nas manoplas de `01` varia ligeiramente de ângulo frente a `07a` — padronizar para cima no 3D se desejado)*.
- **Skins `10a`/`10b` (consistência):** para sustentar o humor/tema de fantasias como *Terno e Gravata*, *Chef*, *Sumô*, *Faraó* e *Natalino*, a ombreira de espinhos e/ou capa são substituídas pelo traje temático (e *Gelo* troca os espinhos por cristais), mas **todas as 12** preservam a musculatura de tanque, cauda única, 3 garras âmbar e o triângulo âmbar `#FFB02E` apontando para cima no peito.
- **Motor / cota:** todas as pranchas `01` a `10b` foram geradas na cota nativa **Google AI Ultra 20x** sem chamar `gemini-api` externa (HTTP 429 `monthly spending cap`). Caso Felipe queira upgrade futuro para `2K` nativo após liberar o spend cap da API, basta re-executar ou aplicar upscale nas pranchas aprovadas.
