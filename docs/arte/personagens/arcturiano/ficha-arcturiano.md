# ARCTURIANO — Ficha Completa de Personagem (Padrão MOBA · Portão 2)

**Status:** Pronto para **auditoria do Brainiac e aprovação do Felipe** *(Portão 2 — Sprint 3 concluído; suporte diplomata pacifista em padrão MOBA, 15 pranchas aprovadas + 6 descartes preservados)*  
**Data:** 22/12/2026 *(Sprint 3 · consolidado após geração híbrida Nano Banana 3 nativo + Google Flow `nano3`)*  
**Raça:** 03 / 06 — **ARCTURIANO** (*"O Suporte / Diplomata Pacifista"* — coração da coalizão)  
**Paleta da raça *(5 blocos em `01-turnaround-regua.png`)*:** Opala de luz **`#7FE7DC`** *(ciano-claro/branco)* · Marfim-creme *(túnica)* · Dourado-pérola *(diadema, filigranas, anel de levitação)* · Azul-petróleo *(estola assimétrica)* · Azul-cerúleo luminoso *(pele)*  
**Verbo de função:** **CURAR / PROTEGER** *(energia e suporte)*

> **Falas-símbolo:** *"Sinto muito, é pelo universo."* / *"Podemos conversar sobre isso?"* *(enquanto o cavaleiro bate nele)* / *"Respirem. Todos. Por favor."*

> **REGRA OBRIGATÓRIA DA GEMA DA RAÇA (ver [gemas-das-seis-racas.md](../../../design-pack/gemas-das-seis-racas.md)):**  
> **Opala de luz (`#7FE7DC`) — formato GOTA** *(base arredondada, topo pontudo; ciano-claro/branco)*, engastada em **DOIS lugares obrigatórios** em todas as artes e skins:  
> 1. **Broche no centro do peito / gola da túnica**  
> 2. **Pendurada / encaixada na coroa do cajado ou arma**  
>
> O mesmo formato gota, cor `#7FE7DC` e brilho devem ser **idênticos** na moldura da **Logo v3 — posição 4h** *(sentido horário após Grey 12h e Reptiliano 2h)*, **em TODAS as 12 skins**, nas **4 armas** *(núcleo visível)*, nas **3 torres** *(núcleo central + engastes menores)* e na **Nave-Luz azul translúcida**. Skin pode variar o figurino e o material ao redor, **nunca** a cor ciano-clara nem o formato gota *(ver exceção pontual auditada na Skin #12 e descartes `10a-skins-v2` / `v3` nas Seções 7 e 9)*. Em P&B e em miniatura, a gota identifica o Arcturiano sozinha — lágrima, cura, cristal flutuante e serenidade.

---

## 1. Direção de Design e Travas de Identidade Visual (`01-turnaround-regua.png`)

Travas obrigatórias para passagem ao 3D / animação, registradas nas 4 vistas alinhadas (Frente, Perfil, Costas, 3/4) de [`01-turnaround-regua.png`](aprovados/01-turnaround-regua.png):

| Pilar | Trava visual canônica |
|---|---|
| **Cabeça e rosto *(nunca "manequim azul careca")*** | **Careca** (sem cabelo — descartes `v2` e `v3` corrigiram desvio élfico), com **diadema crescente dourado-pérola** de duas pontas curvas para cima e **ponto/gema azul na testa** (com detalhe ciano pontudo também na nuca), **orelhas pontudas**, **olhos calorosos expressivos** e pele **azul-cerúlea luminosa**. |
| **Silhueta esguia e graciosa** | Humanoide alto, calmo e levitante — **pés descalços** flutuando sobre um **anel dourado luminoso** rente ao chão, sem calçados no visual base. Testada em preto sólido em [`02-silhueta-preta.png`](aprovados/02-silhueta-preta.png) (levitação, meditação de pernas cruzadas e conjuração). |
| **Túnica e estola assimétrica** | **Túnica longa marfim-creme** com **filigranas douradas** e **mangas largas**, combinada com **estola azul-petróleo assimétrica** descendo do **ombro direito anatômico ao quadril esquerdo anatômico**, terminando em **duas caudas fluidas** atrás do corpo. |
| **Cristais orbitais** | **3 cristais opala flutuando ao redor dos ombros** *(iridescentes ciano-lilás-claro; 2 do lado esquerdo anatômico e 1 do direito na vista 3/4)*, girando suavemente na meditação e reagindo às expressões e movimentos. |
| **Arma base e dupla gota** | **Cajado de Cristal curvo** *(haste torcida marfim/dourada)* na mão direita anatômica, portando a **gota `#7FE7DC`** suspensa na coroa crescente — repetida no **broche central do peito/gola**. |
| **Postura, ritmo & rosto** | Movimentos lentos, fluentes e diplomáticos; parado, medita de olhos fechados com os cristais girando. 6 expressões travadas em [`04-expressoes.png`](aprovados/04-expressoes.png): sorriso empático gentil, constrangimento suando frio pedindo desculpa, meditação serena de olhos fechados, desaprovação cansada, **tosse com lágrima na fumaça da Era 6** e determinação radiante de olhos iluminados/halo dourado. |

---

## 2. Identidade, Lore e Atributos

- **Função no time:** Suporte puro — cura, escudo e recarga de energia. Sem ele a ofensiva não sustenta: é quem mantém o tanque vivo e o controlador jogando. Coração da coalizão.
- **Origem / primeiro contato:** Sensitivo que "escuta" ecossistemas inteiros; sentiu a Terra como um zumbido crescente de dor.
- **Fracasso solo:** Tentou contato pacífico várias vezes (luzes no céu, sonhos, intuições) — foi filmado, postado e ignorado. *(Ferida: culpa profunda por ter de usar a força; foi quem **vetou o extermínio** na fundação da coalizão.)*
- **Arco narrativo (ver [lore-fechada-v1.md](../../../lore/lore-fechada-v1.md)):** Sai da mentira do Ato I de que *"se eu pedir desculpa o suficiente enquanto bato, talvez não doa em ninguém — nem em mim"*. Na **Era 6 (Industrial)**, tosse pela primeira vez na vida diante da fumaça da fábrica (*"Vocês respiram isso? Por escolha?"*), transformando a dor abstrata em experiência física. Descobre que escuta passiva vira cumplicidade e que dizer "não" com firmeza (como no veto ao *Protocolo Zero*) também é compaixão. No clímax, lidera a decisão de **não destruir sem ouvir**, mantendo o time inteiro de pé para transmitir a verdade. No epílogo jogável (*A lição da escuta*), amplia a *Fonte de Restauração* e cura o rio vale abaixo; sem precisar pedir desculpa pela primeira vez, observa um humano ouvir a água limpa: *"Respirem. Todos. Por favor."*
- **Atributos** *(escala 0–10 de [`raca-arcturiano.md`](../../../design-pack/raca-arcturiano.md))*:
  - Vida: **5** · Dano: **3** · Velocidade: **5** · Alcance: **7** · Cura: **10** · Construção: **6**
- **Fraqueza:** Dano baixo e corpo frágil; se for focado, cai e o time desmonta. Precisa do **Reptiliano** provocando na frente e do **Grey** controlando quem chega perto.
- **Personalidade:** Diplomata pacifista obrigado a lutar; pede desculpa enquanto ataca e tenta conversar com a horda mesmo sob golpe.

---

## 3. Kit de Combate e Habilidades

Referências visuais em [`05a-movimento-locomocao.png`](aprovados/05a-movimento-locomocao.png), [`05b-movimento-reacao.png`](aprovados/05b-movimento-reacao.png), [`06a-combate-basico-habilidades.png`](aprovados/06a-combate-basico-habilidades.png) e [`06b-combate-passiva-ultimate.png`](aprovados/06b-combate-passiva-ultimate.png).

| Slot | Nome | Descrição |
|---|---|---|
| **Passiva** | Aura de Serenidade | Aliados próximos regeneram vida devagar e sofrem menos efeitos de controle (lentidão, empurrão). *(Em `06b`, painel esquerdo: aura circular de pétalas de lótus ciano-douradas em volta de 2 aliados — ver nota sobre postura ereta na Seção 9.)* |
| **Básico** | Luz Restauradora | Feixe do cajado que **cura aliado** ou **causa dano leve em humano**, conforme o alvo. *(Em `06a`, quadro 1: feixe dourado-ciano curando silhueta aliada e pulso leve assustando inimigo.)* |
| **Habilidade 1** | Cúpula de Luz | Escudo em área que bloqueia projéteis humanos (flecha, bala, plasma conforme a era). *(Em `06a`, quadro 2: cúpula translúcida barrando 3 flechas com faíscas; também protagoniza [`03-splash-art-acao.png`](aprovados/03-splash-art-acao.png).)* |
| **Habilidade 2** | Transfusão de Energia | Transfere vida/energia dele para um aliado, ou drena energia da horda para recarregar o time. *(Em `06a`, quadro 3: dupla hélice ciano-dourada saindo do broche/mão até o tanque aliado.)* |
| **Habilidade 3** | Purificação | Remove veneno, fogo e lentidão dos aliados e empurra humanos próximos com uma onda de luz. *(Em `06a`, quadro 4: anéis concêntricos de luz dissipando névoa tóxica verde e afastando 2 humanos.)* |
| **Ultimate** | **RENASCIMENTO** | Revive aliados caídos na área e cura todo o time de uma vez, com um clarão que cega os humanos por instantes. É o botão que vira partida perdida. *(Em `06b`, painel direito: explosão radial dourado-ciano reerguendo 2 aliados em pilares de luz enquanto 2 humanos cobrem os olhos.)* |

**Sinergias:**
- **Reptiliano:** cura + provocação = muralha que não cai.
- **Grey:** o Grey segura e congela a horda enquanto o Arcturiano mantém todo mundo vivo atrás.
- **Mantis:** filhotes curados em área viram enxame quase imortal.
- **Anunaki:** *Obelisco de Energia* acelera a demolição e o reparo das construções (*Fonte de Restauração* + *Forja Portátil* sustentam a base).

**Poderes roguelike temáticos (draft 1-de-3):** Cura que também causa dano em humanos · Cúpula que devolve projétil · Renascimento com escudo extra · Aura que acelera aliados · Cristais que curam sozinhos quem passar perto.

---

## 4. As 4 Armas Compráveis *(3 níveis cada · skins cosméticas à parte)*

Todas as 4 armas carregam a **gota opala `#7FE7DC`** como núcleo visível (ver [`07a-armas-isoladas.png`](aprovados/07a-armas-isoladas.png) e [`07b-armas-na-mao.png`](aprovados/07b-armas-na-mao.png)):

| # | Arma | Papel | Visual / Silhueta (`07a` e `07b`) |
|---|---|---|---|
| 1 | **Cajado de Cristal** *(inicial)* | Cura e dano equilibrados | Haste torcida marfim/dourada com coroa crescente segurando a **gota `#7FE7DC`** flutuante. *(Proporção levemente compactada em `07a`, corrigida para escala inteira em `07b`.)* |
| 2 | **Cetro do Amanhecer** | Cura forte em um aliado só; feito para manter o tanque vivo | Haste curta ornamentada com **coroa de pétalas de lótus** marfim/douradas, **gota `#7FE7DC`** central e arco dourado radiante *(coroa generosa para legibilidade MOBA)*. |
| 3 | **Orbe de Harmonia** | Cura em área menor, mas atinge o time todo; bom com time agrupado | **Esfera armilar** de anéis dourados runados orbitando uma **gota `#7FE7DC`** central com 3 mini-cristais em volta; em `07b`, paira diante do torso entre as duas mãos abertas emitindo ondas. |
| 4 | **Sino de Frequência** | Quase não cura, mas cada toque empurra e deixa humanos lentos; suporte ofensivo para jogar junto com o Grey | Haste com moldura dourada aberta em arco abrigando **sino floral** cujo badalo é uma **gota `#7FE7DC`**, emitindo anéis sonoros ciano-dourados em `07b`. |

---

## 5. As 3 Torres Construtíveis *(escala + matriz 3×3 sem barra de HP)*

Princípio tático: **construção do Arcturiano transforma território conquistado em base sustentável** — é onde o time recua para respirar entre ofensivas. Todas portam a **gota opala `#7FE7DC`** como núcleo visível (ver [`08a-torres-escala-comparativa.png`](aprovados/08a-torres-escala-comparativa.png) e [`08b-torres-estados-dano.png`](aprovados/08b-torres-estados-dano.png)):

| # | Torre | Função | Leitura visual de dano (`08b`, zero barra de HP) |
|---|---|---|---|
| 1 | **Fonte de Restauração** | Cura aliados e construções próximas continuamente *(upgrade: aumenta raio e cura)* | 3 níveis de bacias em pétalas de lótus jorrando água ciano-dourada sob **gota `#7FE7DC`** no topo → rachaduras, fumaça, gema escurecida/trincada e filete fraco → bacias tombadas em escombros com cristal apagado |
| 2 | **Obelisco de Energia** | Habilidades dos aliados próximos recarregam mais rápido *(upgrade: também reduz recarga da nave)* | Pilar esguio marfim/dourado flutuando sobre base de lótus, anéis dourados orbitando o núcleo gota `#7FE7DC` e engaste liso menor na base → inclinado/rachado com fumaça e anéis tortos → base partida, anéis quebrados e cristal apagado no chão |
| 3 | **Santuário de Luz** | Área onde aliados não podem ser empurrados nem controlados e humanos entram lentos *(upgrade: adiciona escudo periódico)* | Pavilhão aberto de arcos marfim/dourados com 4 engastes menores de gota lisa `#7FE7DC`, lótus luminoso no ápice e pedestal central com gota `#7FE7DC` → colunas lascadas, fumaça e gema escurecida → pilares partidos, pedestal caído e cúpula colapsada |

---

## 6. Nave — Nave-Luz Azul Translúcida *(4 funções, recarga longa)*

Casco orgânico em **formato de cápsula/gota de luz azul translúcida** envolto em **nervuras/filigranas douradas**, com gotas `#7FE7DC` engastadas na carapaça, **sem som de motor** (apenas um acorde harmônico) e deixando **rastro de partículas douradas** (ver [`09-nave-sabotagem.png`](aprovados/09-nave-sabotagem.png)):

1. **Sabotagem (versus):** clarão que embaralha/cega a tela do adversário por alguns segundos, sem dano — sabotagem elegante, combina com ele. *(Cena em `09`: sobrevoo em templo egípcio da Era 2 emitindo anéis de luz que desconcertam 3 guardas humanos; um derruba lança e escudo.)*
2. **Chuva de Restauração:** sobrevoa o time aliado curando todos e removendo efeitos negativos.
3. **Evacuação de Luz:** teleporta aliados caídos de volta à base, já revividos com pouca vida.
4. **Farol da Coalizão:** marca todos os humanos e a torre geradora no mapa para o time inteiro por um tempo.

---

## 7. Catálogo das 12 Skins Cosméticas *(zero pay-to-win · verificação honesta da gota `#7FE7DC`)*

Geradas em **Google Flow (`gflow-cli`, modelo `nano3`, 0 créditos Flow, `2720×1530`)**: [`10a-skins-01-a-06.png`](aprovados/10a-skins-01-a-06.png) e [`10b-skins-07-a-12.png`](aprovados/10b-skins-07-a-12.png).

| # | Skin | Prancha / Posição | Adaptação temática | Verificação da Gota `#7FE7DC` (peito + arma) |
|---|---|---|---|---|
| 1 | **Monge Zen** | `10a` · topo esq. | Manto laranja-açafrão, colar de contas, cajado de bambu, 3 flores de lótus flutuando, pés descalços | **OK (2/2):** broche gota no peito + gota no topo do cajado de bambu |
| 2 | **Anjo de Asas de Luz** | `10a` · topo centro | Asas branco-douradas luminosas, auréola, túnica cerimonial, cajado alado, pés descalços | **OK (2/2):** broche gota no peito + gota na coroa alada |
| 3 | **Médico de Campo** | `10a` · topo dir. | Jaleco branco, pijama cirúrgico verde-água, estetoscópio, suporte de soro, 3 cápsulas ciano flutuando, pés descalços; **sem Cruz Vermelha real** | **OK (2/2):** broche gota no peito + bolsa de soro em gota `#7FE7DC` |
| 4 | **Guru Hippie** | `10a` · baixo esq. | Óculos redondos coloridos, coroa e colar de flores, túnica tie-dye, cajado de galho com brotos, 3 florzinhas, pés descalços | **OK (2/2):** broche gota no peito + gota no galho do cajado |
| 5 | **Cristal Vivo** | `10a` · baixo centro | Corpo inteiro facetado de ametista violeta, cajado violeta, pés descalços *(ver nota: **4 fragmentos** nos ombros em vez de 3)* | **OK (2/2):** gota ciano `#7FE7DC` no peito + gota no cajado violeta |
| 6 | **Dourado Cerimonial** | `10a` · baixo dir. | Túnica branca com ornamentos dourados, coroa solar dourada, cajado cerimonial, 3 estrelas douradas, pés descalços | **OK (2/2):** broche gota no peito + gota no cajado dourado |
| 7 | **Pijama de Nuvem** *(humor)* | `10b` · topo esq. | Pijama azul de nuvens e estrelas, touca de dormir, **pantufas de nuvem**, cajado de lua crescente, 3 nuvenzinhas | **OK (2/2):** gota sobre estrela no peito + gota dentro da lua crescente |
| 8 | **Bombeiro** | `10b` · topo centro | Uniforme vermelho/amarelo, capacete de bombeiro, esguicho/mangueira, 3 gotas d'água flutuando, **pés descalços** | **OK (2/2):** broche gota no peito + jato em forma de gota `#7FE7DC` no esguicho |
| 9 | **Papai Noel Magro e Azul** *(evento)* | `10b` · topo dir. | Gorro e casaco vermelho/branco, **botas marrons**, cajado bengala doce, 3 presentes/flocos flutuando | **OK (2/2):** gota em floco dourado no peito + gota na bengala |
| 10 | **DJ de Festa Rave** | `10b` · baixo esq. | Fones neon sobre o diadema, jaqueta com equalizador luminoso, **tênis esportivos**, microfone-cajado, hologramas sonoros | **OK (2/2):** gota no peito + gota no topo do microfone-cajado |
| 11 | **Estátua de Mármore Viva** | `10b` · baixo centro | Mármore branco com veios dourados, **pés descalços**, coluna clássica como cajado, 3 lascas de mármore *(**coroa de louros** no lugar do diadema crescente)* | **OK (2/2):** broche gota no peito + gota emoldurada por louros no cajado |
| 12 | **Astronauta Retrô** | `10b` · baixo dir. | Capacete bolha transparente, traje creme/turquesa, **botas espaciais**, antena atômica, 3 mini-planetas anelados | **Ressalva (1/2 pura):** cajado preserva **gota `#7FE7DC` nítida**, mas o peito traz **medalhão de planeta/oval ciano com anel** *(ajustar se desejar gota pontuda pura)* |

---

## 8. Inventário Completo das 15 Pranchas Aprovadas *(e O Que Cada Uma Decide)*

Todas as **15 pranchas** abaixo residem em [`aprovados/`](aprovados/), com dimensões e tamanhos reais medidos diretamente nos arquivos:

| Arquivo | Decisão visual | Resolução / Tamanho | Motor utilizado |
|---|---|---|---|
| [`01-turnaround-regua.png`](aprovados/01-turnaround-regua.png) | Trava 4 vistas alinhadas (Frente, Perfil, Costas, 3/4), régua, paleta de 5 blocos (sem texto), diadema crescente + ponto azul na testa, estola azul-petróleo assimétrica, 3 cristais, anel dourado e Cajado de Cristal | 1344×756 · 1,23 MB | Nano Banana 3 nativo (`image-generator`) |
| [`02-silhueta-preta.png`](aprovados/02-silhueta-preta.png) | Prova leitura instantânea em preto sólido nas 3 poses (levitação c/ cajado, meditação de pernas cruzadas, conjuração de braços abertos) | 1344×756 · 0,78 MB | Nano Banana 3 nativo (`image-generator`) |
| [`03-splash-art-acao.png`](aprovados/03-splash-art-acao.png) | Splash em templo egípcio (Era 2) com *Cúpula de Luz* aparando flechas, 2 guardas egípcios fiéis (khopesh + arco) e Nave-Luz ao fundo sem aletas de foguete — *ver nota de auditoria* | 1344×756 · 1,59 MB | Nano Banana 3 nativo (`image-generator`) |
| [`04-expressoes.png`](aprovados/04-expressoes.png) | Grade 3×2 travando 6 expressões: gentil, suando frio pedindo desculpa, meditação, cansado, **tosse com lágrima (Era 6)** e radiante/halo dourado | 1344×756 · 1,32 MB | Nano Banana 3 nativo (`image-generator`) |
| [`05a-movimento-locomocao.png`](aprovados/05a-movimento-locomocao.png) | Idle meditando de pernas cruzadas, caminhada/flutuação calma, avanço gracioso e dash/deslize luminoso com rastro etéreo | 1344×756 · 1,07 MB | Nano Banana 3 nativo (`image-generator`) |
| [`05b-movimento-reacao.png`](aprovados/05b-movimento-reacao.png) | Dano/recuo com impacto no braço esquerdo, queda de joelhos serena/abatida apoiando o cajado e recuperação flutuando sobre lótus dourado | 1344×756 · 1,15 MB | Nano Banana 3 nativo (`image-generator`) |
| [`06a-combate-basico-habilidades.png`](aprovados/06a-combate-basico-habilidades.png) | *Luz Restauradora*, *Cúpula de Luz*, *Transfusão de Energia* (em tanque aliado) e *Purificação* (dissipando névoa verde) — *ver nota de auditoria* | 1344×756 · 1,12 MB | Nano Banana 3 nativo (`image-generator`) |
| [`06b-combate-passiva-ultimate.png`](aprovados/06b-combate-passiva-ultimate.png) | Passiva *Aura de Serenidade* (ereto sobre mandala de lótus — *ver nota*) e Ultimate *RENASCIMENTO* revivendo 2 aliados e cegando 2 humanos | 2720×1530 · 3,09 MB | Google Flow (`gflow-cli`, modelo `nano3`, **0 créditos Flow**) |
| [`07a-armas-isoladas.png`](aprovados/07a-armas-isoladas.png) | Design isolado das 4 armas com gota `#7FE7DC` (*Cajado*, *Cetro do Amanhecer*, *Orbe de Harmonia*, *Sino de Frequência*) — *ver nota de escala* | 1344×756 · 0,69 MB | Nano Banana 3 nativo (`image-generator`) |
| [`07b-armas-na-mao.png`](aprovados/07b-armas-na-mao.png) | Escala corrigida e uso em campo das 4 armas (inclui *Orbe* pairando entre as mãos e ondas sonoras do *Sino*) | 1344×756 · 0,99 MB | Nano Banana 3 nativo (`image-generator`) |
| [`08a-torres-escala-comparativa.png`](aprovados/08a-torres-escala-comparativa.png) | Escala comparativa das 3 torres íntegras ao lado do Arcturiano (*Fonte*, *Obelisco*, *Santuário*) — *ver nota de facetamento* | 1344×756 · 1,15 MB | Nano Banana 3 nativo (`image-generator`) |
| [`08b-torres-estados-dano.png`](aprovados/08b-torres-estados-dano.png) | Matriz 3×3 sem barra de HP: Íntegra → Rachada/Escurecida → Destruída em escombros | 1344×756 · 0,96 MB | Nano Banana 3 nativo (`image-generator`) |
| [`09-nave-sabotagem.png`](aprovados/09-nave-sabotagem.png) | Estudo 3/4 da Nave-Luz (cápsula azul translúcida + filigranas douradas) + sabotagem de clarão cegando 3 guardas egípcios (Era 2) | 1344×756 · 1,30 MB | Nano Banana 3 nativo (`image-generator`) |
| [`10a-skins-01-a-06.png`](aprovados/10a-skins-01-a-06.png) | Skins 1–6 (*Monge Zen*, *Anjo*, *Médico sem Cruz Vermelha*, *Guru Hippie*, *Cristal Vivo*, *Dourado Cerimonial*) — **12/12 gotas `#7FE7DC`** | 2720×1530 · 2,16 MB | Google Flow (`gflow-cli`, modelo `nano3`, **0 créditos Flow**) |
| [`10b-skins-07-a-12.png`](aprovados/10b-skins-07-a-12.png) | Skins 7–12 (*Pijama*, *Bombeiro*, *Papai Noel*, *DJ Rave*, *Estátua de Mármore*, *Astronauta Retrô*) — *ver ressalva #12 e calçados* | 2720×1530 · 2,33 MB | Google Flow (`gflow-cli`, modelo `nano3`, **0 créditos Flow**) |

---

## 9. Descartes Preservados e Auditoria Honesta

### Descartes preservados em [`descartes/`](descartes/)

| Arquivo | Resolução / Tamanho | Destino / Motivo honesto |
|---|---|---|
| [`00-concept-v1.png`](descartes/00-concept-v1.png) | 864×1152 · 1,08 MB | **Vencedor de direção** — careca com diadema crescente dourado-pérola e detalhe azul na testa, túnica marfim-creme, estola azul-petróleo assimétrica e 3 cristais; usado para travar `01-turnaround-regua.png`. |
| [`00-concept-v2.png`](descartes/00-concept-v2.png) | 864×1152 · 1,10 MB | **Descartado** — cabelo prateado élfico longo, halo solar atrás da cabeça e ombreiras de pétalas pesadas *(desvia do cânone "sem cabelo")*. |
| [`00-concept-v3.png`](descartes/00-concept-v3.png) | 864×1152 · 1,07 MB | **Descartado** — cabelo prateado élfico, diadema alado e cajado-harpa *(desvia do cânone "sem cabelo")*. |
| [`03-splash-art-v1-rascunho.png`](descartes/03-splash-art-v1-rascunho.png) | 1344×756 · 1,55 MB | **Rascunho intermediário** — guardas com elmo greco-romano destoando do templo egípcio e Nave-Luz com aletas salientes de foguete; substituído pelo [`03-splash-art-acao.png`](aprovados/03-splash-art-acao.png) final (armadura egípcia fiel e Nave-Luz orgânica sem aletas de foguete). |
| [`10a-skins-v2-faltam-gemas.png`](descartes/10a-skins-v2-faltam-gemas.png) | 1344×756 · 1,09 MB | **Descartado** — faltava gota `#7FE7DC` em *Médico de Campo* *(peito com estrela, bolsa sem formato gota puro)* e *Guru Hippie* *(medalhão de paz e cajado em espiral sem gota)*. |
| [`10a-skins-v3-faltam-gemas.png`](descartes/10a-skins-v3-faltam-gemas.png) | 1344×756 · 1,05 MB | **Descartado** — ainda faltava gota `#7FE7DC` no peito de *Monge Zen* e *Médico de Campo* *(também exibindo cruz no jaleco)* e no cajado/peito de *Guru Hippie*; substituído por [`10a-skins-01-a-06.png`](aprovados/10a-skins-01-a-06.png) via Google Flow (`gflow-cli`, modelo `nano3`, 0 créditos), com 12/12 gotas. |

### Auditoria honesta (ressalvas pontuais para passagem ao 3D / Unity)

- **`03-splash-art-acao.png`:** leve sobreposição visual de trajetória de flecha próxima ao guarda de khopesh/arqueiro *(uma flecha em voo cruza diante do guarda em direção ao impacto na cúpula)* — esteticamente legível.
- **`06a-combate-basico-habilidades.png`:** no quadro 4 (*Purificação*), o humano intermediário apresenta tom de cinza levemente próximo à silhueta aliada dos outros quadros, embora a pose cômica de susto deixe claro que está sendo empurrado.
- **`06b-combate-passiva-ultimate.png`:** no painel esquerdo (*Aura de Serenidade*), o Arcturiano paira ereto e sereno sobre a mandala de lótus em vez de sentado de pernas cruzadas — a pose de meditação sentada está devidamente travada em [`05a-movimento-locomocao.png`](aprovados/05a-movimento-locomocao.png) e na silhueta central de [`02-silhueta-preta.png`](aprovados/02-silhueta-preta.png).
- **`07a-armas-isoladas.png` e `07b-armas-na-mao.png`:** proporção compactada do *Cajado de Cristal* em `07a` *(ajustada corretamente para escala inteira em `07b`)*; *Cetro do Amanhecer* com coroa de lótus generosa para legibilidade MOBA.
- **`08a-torres-escala-comparativa.png` e `08b-torres-estados-dano.png`:** os núcleos maiores das 3 torres puxam ligeiramente para cristal gota-facetado; os engastes menores nos pilares do *Santuário* e na base do *Obelisco* preservam a gota perfeitamente lisa.
- **`09-nave-sabotagem.png`:** o estudo 3/4 exibe duas pequenas quilhas curvas traseiras integradas às nervuras douradas da cápsula translúcida — visualmente coesas e mais discretas que as aletas de foguete descartadas em `03-splash-art-v1-rascunho.png`.
- **`10a-skins-01-a-06.png`:** **12/12 gotas `#7FE7DC`** presentes e nítidas; Skin #5 (*Cristal Vivo*) exibe **4 fragmentos de ametista** nos ombros em vez de 3; Skin #3 (*Médico de Campo*) **não usa Cruz Vermelha real** *(estetoscópio + bolsa de soro em gota `#7FE7DC` + cápsulas ciano)*.
- **`10b-skins-07-a-12.png`:** 12/12 gotas na maioria, com ressalva honesta na **Skin #12 (*Astronauta Retrô*)**, cujo emblema peitoral é um **medalhão de planeta/oval ciano com anel** em vez de gota pontuda pura *(o cajado preserva a gota `#7FE7DC` nítida)*, e na **Skin #11 (*Estátua de Mármore Viva*)**, que substitui o diadema crescente por **coroa de louros esculpida**; **Skins #7** *(pantufas de nuvem)*, **#9** *(botas)*, **#10** *(tênis)* e **#12** *(botas)* usam calçados, enquanto **#8 (*Bombeiro*)** e **#11 (*Estátua de Mármore Viva*)** mantêm pés descalços *(assim como todas as 6 skins de `10a`)*.
- **Motores registrados:** **12 pranchas** geradas via **Nano Banana 3 nativo (`image-generator`)** (`1344×756`) e **3 pranchas** (`06b`, `10a`, `10b`) geradas via **Google Flow (`gflow-cli`, modelo `nano3`, 0 créditos)** (`2720×1530`).
