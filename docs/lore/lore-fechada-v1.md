# CHRONO COALITION — Bíblia de Lore Fechada (v1)

**Data:** 22/12/2026  
**Dono do documento:** `lore-writer` (revisão pendente de **Felipe + Brainiac**)  
**Status:** `PROPOSTA v1` — consolida o cânone existente em `docs/design-pack/` e fecha os buracos estruturais sem assumir decisões de sociedade, plataforma, monetização ou modo versus (em aberto com **Pablo Diego**).  
**Nome de trabalho:** **CHRONO COALITION** *(organização na lore: **Chrono Universal Coalition**)*  
**Tagline cogitada:** *"Save Earth From Humans"*  
**Premissa em uma frase:** Seis raças alienígenas descobrem que a humanidade do futuro vai drenar planetas em efeito cascata até acabar com a galáxia — e, como nenhuma consegue detê-la sozinha, formam uma coalizão, voltam no tempo e tentam conter a humanidade era por era, até o jogador descobrir que o "invasor" é o mocinho.

> **Regras de tom invioláveis (herdadas do cânone):**
> 1. **Humor na superfície, mensagem de carona.** Se precisar de sermão para funcionar, reescreve.
> 2. **Mostrar, não pregar.** O rio mudando de cor, a tosse do Arcturiano e o capacete de ar valem mais que dez parágrafos de discurso.
> 3. **Contenção, não extermínio.** O inimigo nunca é "a espécie humana" — é **o hábito de nunca parar**.
> 4. **Sem vilão humano de capa preta e sem gore.** Os humanos são teimosos, corajosos e reconhecíveis.
> 5. **Sem IP de terceiros.** Nenhuma referência, nome, personagem, estética ou símbolo de obras/exércitos reais ou de terceiros.

---

## 0. Visão Executiva — A Arquitetura da História

```mermaid
flowchart LR
    A1["Ato I: A Invasão Fácil (Eras 1–4)"] --> A2["Ato II: O Rio Fica Marrom (Eras 5–8)"]
    A2 -->|"Corte enxuto (6 eras): Twist morde + Contenção C1"| E1["Epílogos C1 (6 lições)"]
    A2 -->|"Arco completo (10 eras)"| A3["Ato III: O Efeito Cascata (Eras 9–10)"]
    A3 --> E2["Epílogos C1 / Final Verdadeiro"]
    E1 -.->|"Ramificação B (PROPOSTA)"| C2["Campanha 2: Humano 2.0 → 5.0"]
    E2 -.->|"Ramificação B (PROPOSTA)"| C2
    C2 -->|"Libertar A Voz"| E3["Epílogos Estendidos C2"]
```

Este documento resolve cinco frentes de uma vez:
1. Fecha a **estrutura em 3 Atos** (10 eras completas + mapa honesto do **lançamento enxuto de 6 eras**).
2. Mapeia **todos os plot twists** em cadeia de **Plantio → Escalada → Pagamento**.
3. Define os **arcos dramáticos das 6 raças** + a tabela completa de **atritos e dinâmicas cômicas entre duplas**.
4. Fecha os **6 buracos de lore** com regras sci-fi simples traduzidas direto em gameplay (sem texto didático).
5. Separa com rigor absoluto: **`CANON` × `PROPOSTA` × `PENDÊNCIA PABLO`**.

---

## 1. Estrutura em 3 Atos (10 Eras + Epílogos)

### 1.1 Visão Macro dos Atos

| Ato | Título | Eras | Estado do Vale/Rio | Estado Emocional da Coalizão | Função Dramática |
|---|---|---|---|---|---|
| **Ato I** | **A Invasão Fácil** | 1–4 (Primitiva, Egito, Clássica, Medieval) | Transparente → verde com andaimes → porto/esgoto antigo → turvo com moinho e forja | Arrogância cômica e estranhamento ("vai ser rápido") — primeiras rachaduras no discurso | Enganar o jogador como "invasão clássica", apresentar humor/silhuetas e plantar as primeiras dúvidas |
| **Ato II** | **O Rio Fica Marrom** | 5–8 (Navegações, Industrial, Guerras, Atual) | Mar sujo de porto → marrom de fuligem → lama e céu cinza → canalizado, concreto e telões | Humor azeda aos poucos; incômodo real com a velocidade da degradação; choque de reconhecimento na Era Atual | Fazer o **plot twist morder** no mundo que o jogador reconhece e preparar o peso moral do desfecho |
| **Ato III** | **O Efeito Cascata** | 9–10 + Epílogos (Futuro Próximo, Cascata) | Céu laranja e ar de capacete → cinza-azulado quase monocromático → **restauração reversa nos epílogos** | Vulnerabilidade, pacto renovado e escolha (não só força bruta) | Revelar a totalidade dos mundos drenados, encarar o espelho humano e pagar cada arco com ação jogável |

> **Nota sobre cronologia:** As eras usam **referências estéticas estilizadas**, não datas rígidas de livro didático. A Âncora Temporal abre janelas de *densidade de hábito humano*, não anos exatos de calendário — isso permite o mamute da Era Primitiva e o Faraó Khaemwaset em um Egito de obras monumentais sem briga histórica.

---

### 1.2 Ato I — "A Invasão Fácil" (Eras 1 a 4)

**Promessa do Ato I:** *"Vem cá rir de alienígena apanhando de homem da caverna."*  
**O que acontece por baixo:** O jogador começa convencido de que é o vilão cômico da invasão. Mas pequenos gestos — o Grey anotando em vez de matar, o Anunaki reclamando da pedra torta, o Arcturiano pedindo desculpa — abrem uma fresta de dúvida antes mesmo da primeira forja.

#### Era 1 — Primitiva: *"A fogueira"*
- **Marco estético:** Pré-história estilizada (foto do "antes").
- **Vale e rio:** Natureza intocada, água transparente, bichinhos pastando, cavernas e fogueira.
- **Torre geradora:** **Grande Fogueira** — enquanto arde, a tribo se junta e revida.
- **Líder:** **Uga, o Primeiro Teimoso** (clava gigante; chama a tribo inteira quando perde).
- **Novidade mecânica:** Tutorial disfarçado — movimento, auto-ataque/ataque, primeira torre/construção e primeiro draft.
- **Cena-chave e humor:** A equipe desce achando que vai ser um passeio. Uga não tem medo de um Grey, um Reptiliano e um Mantis — ele tem fome e joga a primeira pedra no disco prateado. O Nórdico pisa na lama pela primeira vez.
- **O que é plantado:** O Grey coleta amostras em vez de executar. Um detalhe no fundo: um bicho foge assustado da fumaça da fogueira — primeira fagulha, quase imperceptível.

#### Era 2 — Egito Antigo: *"A obra do Anunaki"*
- **Marco estético:** Antiguidade monumental (pirâmides em construção com andaimes).
- **Vale e rio:** Deserto dourado, Nilo verde-turquesa, primeira fumaça de forja no horizonte.
- **Torre geradora:** **Obelisco do Faraó** — canaliza o sol e organiza o exército.
- **Líder:** **Faraó Khaemwaset, o Herdeiro Ingrato** (carruagem dourada e enxame de escaravelhos).
- **Novidade mecânica:** Primeira unidade rápida (carro de guerra) e primeiros suportes inimigos (sacerdote/escriba) — aprender a priorizar alvo.
- **Cena-chave e humor:** O Anunaki reconhece cada pedra: *"Eu alinhei isso com a estrela, eles desalinharam com a pá."* O escriba anota a forma dos alienígenas em papiro — nascem os registros que cruzarão os séculos.
- **O que é plantado:** **O Anunaki não é um invasor qualquer — ele já esteve aqui.** A relação dele com a Terra é pessoal e frustrada. Primeira fumaça cinza risca o céu limpo da Era 1.

#### Era 3 — Clássica: *"A legião"* *(expansão da edição de 10 eras)*
- **Marco estético:** Antiguidade clássica (mármore, aqueduto, oliveiras, estrada de pedra).
- **Vale e rio:** O rio já tem cais e o primeiro esgoto urbano despejando água turva.
- **Torre geradora:** **Templo/Fórum** — onde a cidade decide e mobiliza a legião. *(Ver nota de padronização na Seção 5.)*
- **Líder:** **General Marco Teimoso** (muda de formação conforme a vida: ataque, defesa, cerco).
- **Novidade mecânica:** Formações humanas (hoplita/legionário) — separar e desorganizar vira a resposta certa.
- **Cena-chave e humor:** A legião fecha formação *testudo* contra o feixe de abdução do Grey — e o feixe levanta a formação inteira, intacta, sem desmanchar um escudo.
- **O que é plantado:** A humanidade já transforma matemática e engenharia herdadas em **organização militar em escala**. O rio recebe seu primeiro tubo de esgoto visível.

#### Era 4 — Medieval: *"O castelo"*
- **Marco estético:** Idade Média estilizada (castelo no morro, vila de madeira, moinho).
- **Vale e rio:** Forjas fumegando o tempo inteiro; o rio já aparece visivelmente turvo ao lado da roda d'água.
- **Torre geradora:** **Torre de Menagem** — bandeira hasteada e sinos chamando reforço.
- **Líder:** **Rei Teobaldo, o Sem-Medo** *(não o rei famoso da lenda — este aqui desafia o Reptiliano para duelo no meio da batalha)*.
- **Novidade mecânica:** Primeiro tanque humano (cavaleiro de armadura) e dano em área (catapulta) — aprender a não agrupar.
- **Cena-chave e humor:** O Nórdico tenta se infiltrar de armadura branca brilhante e é descoberto em 2 segundos porque está limpo demais. O padre com sino espanta filhotes do Mantis (*"Eu só provei um!"*).
- **Fecho do Ato I (a rachadura):** A piada ainda funciona, mas o cenário não é mais cartão-postal. O **Reptiliano**, olhando o rio turvo do alto do morro depois da queda da Torre de Menagem, para de sorrir: *"Na colônia, começou com essa cor de água."* O Grey fecha o tablet e não faz piada.

---

### 1.3 Ato II — "O Rio Fica Marrom" (Eras 5 a 8)

**Promessa do Ato II:** *"Eles ficaram espertos demais, rápidos demais — e o mapa está morrendo na nossa frente."*  
**O que acontece por baixo:** O humor vira contraste. A arrogância alienígena desaparece porque os humanos passam a ferir de verdade, construir em escala e espelhar nossa própria sociedade.

#### Era 5 — Navegações: *"O porto pirata"*
- **Marco estético:** Era das grandes navegações portuárias (sem romantizar IP de terceiros).
- **Vale e rio:** O rio vira foz/mar sujo de porto, lotado de lixo de madeira, óleo de alcatrão, gaivotas nervosas e barris de pólvora.
- **Torre geradora:** **Farol do Porto** — enquanto gira, os navios lançam novas ondas.
- **Líder:** **Capitã Barba-Ruiva** (quer capturar um disco voador para virar seu navio; luta no convés e chama bordada).
- **Novidade mecânica:** Barris explosivos de pólvora (ambos os lados podem detonar) e primeiro dano sério de tiro.
- **Cena-chave e humor:** A capitã negocia no meio da guerra: *"O disco por três barris de rum, última oferta."*
- **O que é plantado:** Os humanos deixam de só defender o vale — **começam a querer exportar a própria expansão pelo mar** (escala planetária embrionária).

#### Era 6 — Industrial: *"A fábrica"*
- **Marco estético:** Revolução Industrial (chaminés, fuligem, trilhos de trem, tijolo).
- **Vale e rio:** **O rio fica marrom de verdade pela primeira vez.** O céu perde o azul e amarela com fumaça.
- **Torre geradora:** **Grande Chaminé** — enquanto solta fumaça, a linha de produção cospe operário e máquina a vapor.
- **Líder:** **Barão da Fuligem** (enxerga alienígena como matéria-prima e mão de obra; luta numa máquina a vapor "otimizada").
- **Novidade mecânica:** Produção em massa — derrubar a torre vira corrida contra o ritmo da fábrica.
- **Cena-chave e humor-soco:** **O Arcturiano tosse pela primeira vez na vida.** Ele para no meio da fase e olha para o céu: *"Vocês respiram isso? Por escolha?"*
- **O que é plantado:** A escala muda de "tribo/exército" para **sistema automático de extração**. O Mantis sente cheiro de lixo químico pela primeira vez e recua enjoado — o trauma do enxame volta à tona.

#### Era 7 — Guerras: *"O front"* *(expansão da edição de 10 eras)*
- **Marco estético:** Guerras modernas do século XX (trincheiras, arame farpado, lama — **humor de desenho, zero gore, zero símbolo de exército real**).
- **Vale e rio:** O vale é irreconhecível; céu cinza de fumaça, lama em tudo.
- **Torre geradora:** **Quartel-General** — rádio chamando reforço sem parar.
- **Líder:** **Coronel Bigode** (trata invasão alienígena como *"mais uma terça-feira no front"*; luta em tanque com megafone).
- **Novidade mecânica:** Supressão e cobertura — usar construções da coalizão como escudo físico.
- **Cena-chave e humor:** O Coronel tenta recrutar o Reptiliano (*"Você tem perfil, soldado"*) — e o Reptiliano responde, quase respeitoso demais, antes de o Arcturiano lembrar o porquê de estarem ali.
- **O que é plantado:** **O momento mais tenso da coalizão** — diante da loucura de humanos destruindo o próprio vale *uns contra os outros*, uma transmissão vazada da frequência de reserva (o vetado **Protocolo Zero**, `PROPOSTA`) pergunta se contenção ainda faz sentido. O Arcturiano desliga o rádio sem responder.

#### Era 8 — Atual: *"A cidade"* *(Onde o Plot Twist Morde!)*
- **Marco estético:** Metrópole contemporânea reconhecível (prédios, trânsito, telões, drones de entrega).
- **Vale e rio:** Rio canalizado em concreto cinza, quase sem margem verde. É o mesmo vale da Era 1 — mas o jogador só percebe se olhar a curva do rio.
- **Torre geradora:** **Torre de Transmissão** — enquanto transmite, mobiliza a cidade inteira.
- **Líder:** **General Influencer** (faz *live* da batalha e ganha força conforme a audiência humana aumenta).
- **Novidade mecânica:** Primeiros inimigos aéreos reais (drone armado e helicóptero) — Nórdico e torres antiaéreas/controle brilham.
- **Cena-chave e humor:** Civis param para filmar a abdução em vez de fugir. O Grey, boquiaberto: *"Ele está... transmitindo?"*
- **Fecho do Ato II — A REVELAÇÃO (o soco emocional):**
  - Ao derrubar a Torre de Transmissão, um **Fragmento de Memória da Âncora** dispara em tela aberta — sem narração didática: **as imagens da Terra atual em *split-screen* com o arquivo do futuro**. O jogador vê o mesmo rio cinza virar oceano tóxico, céu laranja e seis planisférios alheios — **os seis mundos natais da coalizão, escuros e drenados**.
  - **O jogador finalmente lê o significado da tagline** (*"Save Earth From Humans"*): os alienígenas nunca foram os invasores. Foram os bombeiros chegando atrasados ao próprio prédio.
  - **Dupla semente pós-vitória da era:** no feed de notícias da própria Torre de Transmissão recém-apagada, passam dois relances rápidos — (1) um protótipo de *"chip cerebral de conexão total — invenção do ano"* e (2) um rodapé técnico assinado por **`Engenheira-Chefe (Projeto Armas Autônomas)`**.

---

### 1.4 Ato III — "O Efeito Cascata" (Eras 9 e 10 + Epílogos)

**Promessa do Ato III:** *"Vocês já viram que a gente é o mocinho. Agora descubram se dá para salvar alguém que acredita estar certo."*

#### Era 9 — Futuro Próximo: *"O céu laranja"*
- **Marco estético:** Cidade vertical saturada de telas, céu laranja de poeira/extração, todo humano de máscara/capacete para respirar.
- **Vale e rio:** Leito seco ou tóxico brilhando em laranja-extração `#FF7043`.
- **Torre geradora:** **Núcleo de Extração** — o protótipo da máquina que drena núcleos planetários.
- **Líder:** **CEO da Extração** (vende o fim do mundo em apresentação de slides; luta em armadura corporativa e chama *"reunião de emergência"* = onda extra).
- **Novidade mecânica:** O outro lado também constrói — engenheiros humanos erguem torres defensivas durante o avanço; corrida de construção vira o centro do combate.
- **Cena-chave e humor:** O CEO tenta contratar a coalizão: *"Vocês têm sinergia. Já pensaram em monetizar a invasão?"*
- **A virada:** A humanidade não tem maldade — tem **planilha, urgência e conforto**. O Anunaki olha o Núcleo e reconhece a própria matemática distorcida. O Nórdico para de limpar a gola e olha o horizonte alaranjado em silêncio: *"Não era para eu ter obedecido aquele protocolo por tanto tempo."*

#### Era 10 — Cascata: *"O fim da linha"*
- **Marco estético:** Quase monocromático cinza-azulado `#5A6573` — as **únicas cores vivas** da tela são as seis cores dos heróis da coalizão.
- **Vale e rio:** O vale já nem é a Terra (é um posto avançado de drenagem em outro planeta — a prova física do efeito cascata). A frota humana cobre o céu ao fundo.
- **Torre geradora:** **Drenadora Primordial** — a máquina central do efeito cascata.
- **Líder:** **A Primeira Colonizadora** — não é monstro nem tirana. Ela acredita com toda a alma que está salvando a humanidade da extinção.
- **Novidade mecânica:** Chefe final em fases cobrindo tudo que o jogo ensinou (formação, cerco, aéreo, construção, cobertura, prioridade) — **e a contenção final é uma ESCOLHA, não só destruir uma barra de HP**.
- **O soco final:** Ela olha para as seis raças exaustas e diz exatamente o que o jogador sentiu a campanha inteira:
  > *"Vocês não entendem. A gente precisa disso para viver."*
- **O clímax de escolha (C1 completa):**
  - *Opção A (Contenção por Força):* destruir a Drenadora de uma vez. A máquina explode, o efeito cascata é contido imediatamente, mas a frota recua ressentida e a linha do tempo guarda cicatrizes pesadas (precisa reconstruir sob desconfiança).
  - *Opção B (Contenção por Verdade — mais difícil, exige segurar a linha enquanto o Grey e o Arcturiano transmitem o arquivo):* expor a projeção da Âncora direto na ponte de comando da frota humana. A **Primeira Colonizadora** vê os mundos drenados — incluindo a própria Terra morta atrás dela — e **desliga a Drenadora com as próprias mãos**. A vitória vem com parceria, abrindo o caminho limpo para os 6 Epílogos.

#### Epílogos Jogáveis e Final Verdadeiro (ver detalhes por raça na Seção 3)
- Cada raça tem um **epílogo curto e jogável** reaproveitando o vale conhecido **degradando ao contrário** — a água voltando a ficar transparente diante dos olhos do jogador.
- Em **todos** os epílogos, a raça fica temporariamente na Terra, resolve um dano concreto e **trabalha ao lado de humanos** — nunca tutela eterna.
- **Final Verdadeiro** (ao concluir os 6 epílogos ou fechar em co-op com o elenco completo): as seis raças partem; a Terra fica com o **observatório, a reserva, o rio limpo, a cidade que dura, a floresta e a vigia**. Última imagem: o mesmo vale limpo da Era 1, agora cuidado por humanos. A Âncora se fecha. O relatório final do Grey: *"Espécie reclassificada. Taxa de destruição: em queda. Taxa de aprendizado: finalmente maior."*
- **Pós-créditos:** Um sinal desconhecido cruza o céu. Duas leituras possíveis *(o time deixa propositalmente aberto entre Campanha 2 e Trilogia)*: ou o eco da **Ramificação B** piscando no espaço (gancho para Humano 2.0–5.0), ou a primeira nave humana subindo para visitar — e não drenar. O Nórdico ajeita a gola: *"Lá vêm eles. Dessa vez, do jeito certo."*

#### Eras de Temporada / DLC (fora dos 3 Atos principais)
Japão Feudal, Velho Oeste, Era do Gelo *(janela errada da Âncora)* e Brasil Colonial/Futuro entram como **"Janelas Laterais"**: desvios cômicos ou excursões causadas pela própria **Deriva Temporal** (Buraco 4), sem obrigar a reescrever os 3 Atos.

---

### 1.5 Mapa Honesto: Lançamento Enxuto (6 Eras) vs Arco Completo (10 Eras)

> *Regra de honestidade de escopo (herdada de `eras-chrono-coalition.md`): 10 eras é o mapa dos sonhos, não o MVP. Abaixo está exatamente como **6 eras** entregam um arco emocional inteiro e satisfatório — e o que as 4 eras expandidas agregam depois.*

| Posição no Lançamento Enxuto (6 Eras) | Era | Papel no Arco Emocional | Degradação do Vale | O que entra na Edição Completa (10 Eras) |
|---|---|---|---|---|
| **1 / 6** | Primitiva | Ato I — Abertura cômica + tutorial | Azul cristalino / verde vivo | *(Igual)* |
| **2 / 6** | Egito Antigo | Ato I — Vínculo pessoal (Anunaki) + prioridade de alvo | Nilo verde + 1ª fumaça de forja | **+ Era 3 (Clássica):** aprofunda formações e o 1º esgoto urbano |
| **3 / 6** | Medieval | Fecho do Ato I — Tanque/catapulta + primeira rachadura no tom | Turvo + moinho e forjas | *(Igual, mas agora vira o fim do Ato I com mais fôlego)* |
| **4 / 6** | Navegações | Ato II — Escala global + pólvora + ironia da expansão | Mar sujo de porto | *(Igual)* |
| **5 / 6** | Industrial | Ato II — Choque ambiental + tosse do Arcturiano | **Rio marrom de verdade** + céu amarelo | **+ Era 7 (Guerras):** aprofunda supressão/cobertura e a tentação vetada do Protocolo Zero |
| **6 / 6** | **Atual** | **Fecho de C1 Enxuta** — Inimigo aéreo + **Plot Twist completo** + escolha de transmissão na Torre | Concreto, canal cinza, telões | **+ Era 9 (Futuro Próximo):** o CEO, a corrida de construção e o céu laranja<br>**+ Era 10 (Cascata):** a Drenadora, a Primeira Colonizadora e o soco final em outro planeta |

**Por que as 6 eras NÃO parecem cortadas pela metade:**
1. **A curva de cor está inteira:** vai do azul/verde cristalino (Primitiva) ao concreto/cinza canalizado (Atual) passando pelo marco exato do **rio marrom** (Industrial).
2. **O plot twist morde no lugar mais forte:** a Era Atual é onde o jogador se vê no espelho (celular, drone, rio canalizado). O Fragmento da Âncora na Torre de Transmissão já mostra o flash dos mundos drenados — o jogador sai sabendo a verdade inteira.
3. **Fecho digno em 6 eras (`PROPOSTA`):** em vez de terminar em cliffhanger cruel dizendo "compre o DLC para o final", derrubar a **Torre de Transmissão** na Era Atual abre uma **escolha final enxuta** — desligar o sinal à força ou usar a própria transmissão para exibir o arquivo do futuro para a cidade inteira — seguida da **versão compacta dos 6 Epílogos no vale restaurado**. Quando Futuro Próximo e Cascata chegarem como expansão, elas se encaixam como **"Ato III: A Ameaça que Não Parou"** (ver Buraco 6).

---

## 2. Tabela de Plot Twists — Plantio & Pagamento

> **Teste do Mudo:** todo plantio precisa funcionar **mesmo sem diálogo** (cor da água, animação, adereço no fundo, ícone).

| # | Revelação | Plantio (era / cenário / fala / objeto — sem sermão) | Escalada | Pagamento | Ato / Campanha |
|---|---|---|---|---|---|
| 1 | **O alienígena é o mocinho** | **Era 1 (Primitiva):** Grey coleta pedra/folha e larga humano no rio sem matar; Arcturiano acena e pede desculpa ao curar; marketing irônico *"Save Earth From Humans"*. | Eras 2–6: falas de proteção, Anunaki limpando entulho fora de hora, Reptiliano elogiando coragem humana em vez de odiar. | **Era 8 (Atual):** Fragmento da Âncora projeta os mundos drenados em *split-screen* com o rio cinza. *"Eles vieram salvar a gente de nós mesmos."* | Ato II (C1 enxuta & completa) |
| 2 | **O rio morrendo (o antagonista silencioso)** | **Era 1:** água transparente com peixinhos e bicho bebendo no fundo do corredor. | **Era 2:** 1ª fumaça no horizonte. **Era 3:** cano de esgoto. **Era 4:** água turva. **Era 5:** óleo/lixo de porto. **Era 6:** rio **marrom** + Arcturiano tossindo. **Era 7:** lama cinza. | **Era 8:** canal de concreto. **Era 9:** leito seco/tóxico laranja. **Epílogos:** a água volta a ficar transparente ao contrário. | Atos I–III + Epílogos (C1) |
| 3 | **O Efeito Cascata (mundos das 6 raças drenados)** | **Era 1–2 (menu/ponte da nave):** um pequeno holograma de 6 esferas orbita a Âncora — 5 com luz fraca/intermitente, 1 (a Terra) brilhando demais. Sem legenda. | **Era 4–6:** a cada vitória de era, flashes curtos de 1 segundo da Âncora mostram uma paisagem estranha rachando (floresta reptiliana queimada, deserto de ouro vazio). | **Era 8 (flash completo)** e **Era 10 (Cascata):** o céu cinza-azulado já *é* outro planeta drenado, com a Drenadora Primordial ativa. | Atos II–III (C1) |
| 4 | **Motivo pessoal — Grey** | **Era 1:** o Grey leva um bloquinho/tablet e anota cada ataque de clava; a primeira morte de humano o deixa genuinamente confuso (*"Ele voltou?"*). | **Era 2–6:** fragmentos de relatório no loading/pós-run (*"Amostra 412: reinventou a mesma lança em 2 semanas"*). | **Era 8 + Epílogo Grey:** o arquivo inteiro — *ele já tentou sabotar tecnologia antes e falhou*. No epílogo, devolve o arquivo de graça num observatório aberto. | Ato II + Epílogo (C1) |
| 5 | **Motivo pessoal — Reptiliano** | **Era 1–2:** cicatriz funda no peitoral + adereço discreto (medalhão de pedra verde de um mundo seco) que ele segura quando o rio muda de cor. | **Era 4 (Medieval):** diante do rio turvo, para de rir: *"Na colônia, começou com essa cor."* **Era 7:** evita falar do passado quando o Coronel o elogia. | **Era 9–10 + Epílogo Reptiliano:** admite que **venceu a guerra no futuro e perdeu o planeta drenado**. Vira guarda de reserva protegida. | Atos II–III + Epílogo (C1) |
| 6 | **Motivo pessoal — Arcturiano** | **Era 1:** pausa 1 segundo olhando para o céu/solo com a mão no peito (como quem ouve um zumbido distante); pede desculpa ao disparar. | **Era 4–6:** o zumbido sonoro fica mais perceptível em fones; **Era 6:** tosse pela primeira vez e olha com tristeza para a fumaça. | **Era 8–10 + Epílogo Arcturiano:** revela as tentativas antigas de contato pacífico (luzes no céu que viraram foto/piada) e cura o rio sem pedir desculpa. | Atos II–III + Epílogo (C1) |
| 7 | **Motivo pessoal — Anunaki** | **Era 2 (Egito):** reconhece o ângulo da pedra e ajeita um bloco torto com o martelo no meio da cutscene de entrada. | **Era 3–6:** reclama de cada obra descartável (*"Isso aí cai no primeiro vento!"*); **Era 9:** reconhece fórmulas próprias na Drenadora. | **Epílogo Anunaki:** confessa que já tentou limpar o rio sozinho e fracassou — agora **ensina** humanos a erguer obra que dura mil anos. | Ato I → Epílogo (C1) |
| 8 | **Motivo pessoal — Mantis** | **Era 1–2:** cheira o ar em volta do homem de clava e lambe as lâminas; tenta mastigar um barril na Era 5 e **cospe fazendo careta**. | **Era 6 (Industrial):** evita completamente a fumaça química da fábrica; solta uma tosse seca e olha nervoso para os filhotes. | **Epílogo Mantis:** admite que o primeiro enxame quase morreu envenenado pelo lixo tóxico humano. No epílogo, reparte uma fruta e replanta a floresta. | Atos I–II → Epílogo (C1) |
| 9 | **Motivo pessoal — Nórdico** | **Era 1:** uma marca oficial no pulso/medalha dele pisca em alerta *"VIOLAÇÃO DE PROTOCOLO"* sempre que ele desce no vale. | **Era 4–7:** reclama de lama, mas nunca recua; **Era 9:** confessa que assistiu à história inteira da vigília — e quebrou a ordem ao ver o modelo do Grey. | **Epílogo Nórdico:** fica na Terra de uniforme sujo sem reclamar, ensinando humanos a vigiar o céu por conta própria. | Atos I–III → Epílogo (C1) |
| 10 | **Semente da Engenheira-Chefe (Humano 2.0)** | **Era 8 (Atual):** nota de rodapé num telão/pasta técnica da Torre de Transmissão: *"Protótipo de Mira Autônoma — resp.: Engenheira-Chefe"*. | **Era 9 (Futuro Próximo):** o CEO usa uma IA tática "emprestada da divisão de defesa" que se recusa a atualizar slides; na C2, a arma pede demissão. | **Campanha 2 — Humano 2.0:** a Engenheira-Chefe aparece exausta, admitindo que criou armas inteligentes porque *"faltava gente disposta a lutar"*. | Plantio C1 → Pagamento C2 |
| 11 | **Semente do corpo-peça (Humano 3.0)** | **Era 6–8:** cartaz cômico no fundo: *"Trabalhe mais com nosso filtro pulmonar!"*; **Era 9:** todo humano usa capacete/máscara e prótese simples para suportar o ar laranja. | **Campanha 2 — Humano 2.0:** primeiros exoesqueletos pesados viram rotina na linha de frente. | **Campanha 2 — Humano 3.0:** a Oficina de Corpos e **O Primeiro Montado**, sentindo falta de coisas que não sabe nomear (cheiro de chuva, cansaço, fome). | Plantio C1 → Pagamento C2 |
| 12 | **Semente do chip cerebral (Humano 4.0)** | **Era 8 (Atual):** anúncio num telão gigante da cidade: *"CHIP NEURAL — Invenção do Ano! Nunca mais fique desconectado!"* | **Era 9 + Humano 2.0–3.0:** o uso vira obrigatório em corporações e oficinas para aguentar o ritmo da extração. | **Campanha 2 — Humano 4.0:** **O Administrador** impõe sincronia total — *"fim da solidão e da guerra"*. Um humano desconectado chora ouvindo o próprio pensamento. | Plantio C1 → Pagamento C2 |
| 13 | **Espelho: Colmeia Obrigatória vs Coalizão Voluntária (Humano 5.0)** | **Campanha 1 inteira:** os 6 alienígenas **discordam, brigam, pedem desculpa e escolhem ficar juntos** (em especial Grey×Anunaki e Arcturiano×Mantis). | **Campanha 2 — Humano 4.0:** a sincronia humana vence justamente porque ninguém hesita — e perde o sentido de indivíduo. | **Campanha 2 — Humano 5.0:** **A VOZ** fala por mil bocas e quer *"incluir"* a coalizão (*"Vocês também estão sozinhos"*). O Arcturiano nomeia o espelho e a escolha final vira *destruir vs libertar*. | Plantio C1 → Pagamento C2 |
| 14 | **Protocolo Zero (`PROPOSTA`)** | **Era 4 (Medieval):** uma transmissão truncada oferece "solução térmica total — sem perdas aliadas"; o Grey fecha rápido. | **Era 7 (Guerras) / Era 8:** um módulo de sabotagem não autorizado aparece assinado *"P-0"*; tensão sobre quem realmente quer "ajudar". | **Eventos/expansão ou clímax de escolha (C1/C2):** revelada a ala radical minoritária **vetada pelo Arcturiano** — provando que os 6 heróis escolhem contenção *mesmo podendo escolher atalho*. | Ato II–III (C1) / Expansão |
| 15 | **Não há vilão humano de capa preta** | **Era 1:** Uga tem fome e medo do desconhecido. **Era 5:** Barba-Ruiva quer um navio melhor. **Era 8:** civis só querem viralizar. | **Era 9:** CEO acha que está salvando empregos; **Era 10:** Primeira Colonizadora carrega o peso da frota inteira. | **Era 10 (Cascata):** a frase-espelho *"Vocês não entendem, a gente precisa disso para viver."* O antagonista nunca foi a humanidade — foi o hábito. | C1 inteira + C2 |

---

## 3. Arcos das 6 Raças e Dinâmicas Entre Duplas

### 3.1 Os 6 Arcos Individuais

#### 1. GREY — *o controlador* (Azul pulso `#38B6FF`)
- **Primeiro contato & ferida/fracasso solo:** Catalogava espécies havia milênios; abduziu humanos ao notar o salto da clava à bomba e montou o modelo matemático do efeito cascata. **Fracasso:** tentou apagar memórias e sabotar tecnologia sozinho — os humanos reinventavam tudo em uma geração. *Ferida:* desprezo impotente por uma inteligência rápida sem sabedoria.
- **Mentira em que acredita no Ato I:** *"É só um problema de dados. Se eu isolar a variável certa, não preciso me envolver com espécimes."*
- **Virada (Atos II–III):** Ao ver o humano da Era Atual **filmando a própria abdução** para viralizar e a Primeira Colonizadora defendendo a própria sobrevivência no Ato III, percebe que apagar dados nunca muda o porquê. A variável era *entendimento*, não inteligência. *(Em C2, percebe que o cálculo perfeito sem escolha individual vira A VOZ.)*
- **Clímax:** Em vez de guardar o modelo do efeito cascata como arma secreta, abre o arquivo para a humanidade ver — arriscando perder o controle sobre a experiência.
- **Lição no epílogo jogável — "A lição da curiosidade" (conhecimento sem extração):** Devolve o arquivo acumulado por séculos em um observatório aberto na Terra. Cena-síntese: senta com uma criança humana *(cena pacífica/educativa)* e aponta o telescópio: *"Interessante. Agora você coleta."* **Gameplay invertido:** defender o observatório enquanto o arquivo é transmitido para o mundo inteiro.

#### 2. REPTILIANO — *o tanque* (Verde escama `#2FA84F` / Âmbar `#FFB02E`)
- **Primeiro contato & ferida/fracasso solo:** Guerreiro territorial antigo. Humanos do futuro invadiram um mundo-colônia seu para minerar. **Fracasso:** venceu a batalha aberta, mas perdeu o planeta drenado antes de conseguir impedir a retirada. *Ferida:* dívida de honra — *"ninguém destrói um mundo sob a minha guarda de novo."*
- **Mentira em que acredita no Ato I:** *"Se eu segurar forte o bastante na linha de frente, ninguém vai passar."*
- **Virada (Atos II–III):** O rio turvo da Era 4 acorda a memória do mundo perdido. Nas Eras 6–9, descobre que a força bruta chega tarde contra produção em massa e drenagem — **honra sem limite nem proteção do que é pequeno só produz mártires**. Respeitar a coragem de Uga e Teobaldo o impede de odiar humanos.
- **Clímax:** Quando o instinto pede para rugir e varrer tudo na Era 10 (e quando lembra do mundo perdido diante do eco do *Protocolo Zero*), ele baixa as garras e protege o canal de transmissão em vez de atacar o líder rendido.
- **Lição no epílogo jogável — "A lição da honra" (força com limite):** Vira o primeiro guarda do planeta, treinando humanos para proteger floresta e rio com o mesmo código de honra. Cena-síntese: o tanque enorme ajoelhado, desajeitado, plantando uma muda com as garras: *"Proteger também é lutar. Só que devagar."* **Gameplay invertido:** conter madeireiros/caçadores na reserva **sem matar ninguém**.

#### 3. ARCTURIANO — *o suporte* (Ciano-luz `#7FE7DC` / Dourado suave `#F2D492`)
- **Primeiro contato & ferida/fracasso solo:** Sensitivo que "escuta" ecossistemas inteiros. Sentiu a Terra como um zumbido crescente de dor. **Fracasso:** tentou contato pacífico várias vezes (luzes no céu, sonhos, intuições) — foi filmado, postado e ignorado. *Ferida:* culpa profunda por ter de usar a força; foi quem **vetou o extermínio** na fundação da coalizão.
- **Mentira em que acredita no Ato I:** *"Se eu pedir desculpa o suficiente enquanto bato, talvez não doa em ninguém — nem em mim."*
- **Virada (Atos II–III):** A tosse inédita na Era Industrial (Era 6) transforma o conceito abstrato de "sofrimento" em experiência física. Percebe que **escuta passiva vira cumplicidade**; dizer "não" com firmeza (como fez ao vetar o Protocolo Zero) também é ato de compaixão. *(Em C2, é quem nomeia o espelho entre a colmeia obrigatória e a coalizão voluntária.)*
- **Clímax:** Lidera a decisão de **não destruir sem ouvir** — mantém o time inteiro de pé para que a verdade possa ser transmitida na Era 10 (e para desconectar A VOZ aos poucos em C2).
- **Lição no epílogo jogável — "A lição da escuta" (empatia antes da pressa):** Amplia a Fonte de Restauração e cura o rio vale abaixo. Cena-síntese: sem precisar pedir desculpa pela primeira vez, olha um humano *(na C1: um civil exausto da metrópole; na C2: um humano recém-desconectado da colmeia)* ouvir a água limpa: *"Respirem. Todos. Por favor."* **Gameplay invertido:** escoltar a cura do rio sem deixar nada morrer.

#### 4. ANUNAKI — *o engenheiro* (Ouro pedra `#D9A441`)
- **Primeiro contato & ferida/fracasso solo:** Visitou a Terra na antiguidade, ensinou construção, agricultura e astronomia, e partiu orgulhoso. Voltou milênios depois e encontrou o rio alinhado com as estrelas virando esgoto e matemática virando arma. **Fracasso:** tentou reconstruir e limpar o rio por conta própria — humanos sujavam mais rápido do que ele erguia. *Ferida:* orgulho traído de mestre de obras.
- **Mentira em que acredita no Ato I:** *"Se eu fizer tudo do jeito certo e perfeito de novo, eles param de estragar."*
- **Virada (Atos II–III):** Vê que a pirâmide entregue pronta virou troféu militar (Era 2), o aqueduto virou esgoto (Era 3), a chaminé virou máquina descartável (Era 6) e a matemática dele virou a Drenadora (Era 9–10). A falha nunca foi o traço dele: **foi entregar pronto sem ensinar a manter**.
- **Clímax:** Para de construir fortalezas *contra* a humanidade e começa a projetar a fundação *com* ela (aceitando que a primeira parede humana vai sair um pouquinho torta — e tudo bem).
- **Lição no epílogo jogável — "A lição da obra" (construir para durar):** Ergue cidade limpa e energia duradoura **junto com humanos**, pedra por pedra. Cena-síntese: avalia a primeira parede feita por humanos sem ajuda, mão no queixo, pausa longa: *"...Aceitável."* **Gameplay invertido:** levantar infraestrutura civil sob sabotagem/tempestade usando as torres como obra pública.

#### 5. MANTIS — *o enxame/assassino* (Verde-limão `#A6E22E`)
- **Primeiro contato & ferida/fracasso solo:** Predador de enxame guiado por biomassa. A Terra futura cheirava como o maior banquete da galáxia. **Fracasso:** o primeiro enxame comeu resíduo tóxico humano e quase morreu envenenado inteiro. *Ferida:* entrou meio por vingança, meio porque a rainha mandou — e ainda teme a própria fome.
- **Mentira em que acredita no Ato I:** *"Eu sou pequeno e rápido — tudo o que existe serve para virar combustível da ninhada."*
- **Virada (Atos II–III):** Entre a pólvora do porto (Era 5), a fuligem tóxica (Era 6) e a ganância do CEO (Era 9), **o Mantis se enxerga no espelho humano**: um enxame que come tudo sem freio até morrer da própria sujeira. A diferença é que o enxame dele tem uma rainha e um ciclo — a humanidade esqueceu o limite.
- **Clímax:** Usa a própria Eclosão não para caçar fugitivos, mas para distrair/proteger o perímetro — segurando a fome mesmo diante de um inimigo vulnerável.
- **Lição no epílogo jogável — "A lição do apetite" (equilíbrio):** Converte casulos em viveiros e filhotes em semeadores da floresta. Cena-síntese: estende uma fruta e divide com um humano *(C1: trabalhador urbano / C2: recém-desconectado)*: *"Esse é meu. Esse é seu. Esse... a gente planta."* **Gameplay invertido:** reflorestar o vale protegendo mudas — Eclosão final é de floresta nascendo.

#### 6. NÓRDICO / PLEIADIANO — *o atirador* (Branco aurora `#F4F7FF` / Violeta `#8B7CFF`)
- **Primeiro contato & ferida/fracasso solo:** A raça mais antiga observadora e mais parecida com humanos; vigiava a Terra sob regras rígidas de não-interferência. **Fracasso:** não fazer nada, assistindo à história como uma série, até o modelo do Grey provar o fim da linha do tempo. *Ferida:* culpa silenciosa por ter demorado tanto para quebrar o protocolo — escondida sob vaidade e nojo da lama.
- **Mentira em que acredita no Ato I:** *"Se eu mantiver distância, mira limpa e uniforme impecável, não vou me misturar com esse caos."*
- **Virada (Atos II–III):** Quanto mais se parece com humanos (Era 4 de armadura branca, Era 8 sob os holofotes), mais percebe que a diferença nunca foi a roupa — foi **olhar longe**. Na Era 9, admite que a distância segura foi uma desculpa para não se sujar.
- **Clímax:** Troca o tiro de execução pelo **farol de aviso**: usa a mira cirúrgica para iluminar o caminho da frota/coalizão, aceitando lama até o joelho.
- **Lição no epílogo jogável — "A lição da vigilância" (olhar longe):** Instala estações de observação climática e celeste e treina humanos para ler o próximo século, não o próximo trimestre. Cena-síntese: bota cheia de lama, sem reclamar: *"Um tiro. Como sempre."* Pausa. *"Quer dizer... um olhar. Como sempre deveria ter sido."* **Gameplay invertido:** defender estações de vigia na última tempestade, usando a Marca do Juízo como farol.

---

### 3.2 Atritos e Dinâmicas Cômicas Entre Duplas

*(A coalizão só funciona porque eles **se irritam profundamente e ficam mesmo assim** — o contraste direto com a colmeia sem atrito da Campanha 2.)*

| Dupla | Fonte do Atrito | Dinâmica Cômica em Campo (fala / gesto) | Evolução no Clímax / Epílogo |
|---|---|---|---|
| **Grey × Anunaki** | Teoria fria vs. obra física; o Grey acha pirâmide "redundância geométrica" | Anunaki: *"Sai da frente da obra, cientista!"* Grey flutua 2 cm acima do bloco só para irritar e anota *"tolerância de erro: emocional"*. | O Grey calcula a trajetória; o Anunaki constrói o observatório que entrega o arquivo ao mundo. |
| **Reptiliano × Nórdico** | Lama, cicatriz e código de honra vs. uniforme branco impecável e distância | Nórdico limpa a manga com nojo; Reptiliano esfrega as garras na lama perto dele e diz: *"Sua armadura brilha mais que o sol, loiro. Vai atrair pedra."* | O Nórdico para de reclamar da lama; o Reptiliano agradece a cobertura de longe (*"bom tiro, oficial"*). |
| **Arcturiano × Mantis** | Pacifismo absoluto vs. apetite desenfreado por bípedes | Arcturiano: *"Mantis."* — Mantis, mastigando um capacete: *"Foi mal!"* (seguido de um sermão de 1 segundo que o Mantis finge ouvir enquanto esconde um filhote). | No epílogo, é o Arcturiano quem dá a primeira semente pro Mantis dividir — o apetite vira cuidado. |
| **Grey × Mantis** | Controle cirúrgico vs. caos total de enxame | Grey alinha 5 humanos no *Elo Mental* como peça de museu; Mantis atravessa tudo rasgando. Grey: *"Amostra... triturada."* Mantis: *"Crocante!"* | Descobrem a sinergia perfeita: Grey junta e desacelera; Mantis respeita o sinal antes de eclodir. |
| **Anunaki × Nórdico** | Monumento de pedra eterna vs. minimalismo branco e tiro orbital | Nórdico apaga uma parede inteira de tiro orbital sem querer. Anunaki encosta a mão no queixo, em silêncio mortal: *"Eu. Acabei. De. Alinhar. Isso."* | Prisma Refrator + Zigurate de Cerco: elegância e força viram a parceria mais temida das torres. |
| **Reptiliano × Arcturiano** | Impaciência guerreira vs. diplomacia lenta | Reptiliano: *"Posso morder agora?"* Arcturiano: *"Podemos conversar primeiro?"* (enquanto um cavaleiro bate nos dois). | Quando o Reptiliano é ferido na lembrança da colônia, só o Arcturiano consegue fazê-lo baixar a guarda. |
| **Grey × Arcturiano** | Lógica estatística vs. compaixão empática | Grey: *"A chance de eles ouvirem é 3,4%."* Arcturiano: *"Então vale os 3,4%."* (O Grey finge recalcular, mas sempre deixa a brecha aberta.) | O Grey apoia o veto ao *Protocolo Zero* mesmo achando "ineficiente" — prova de que virou mais que cientista. |
| **Reptiliano × Mantis** | Código de honra contra oponentes dignos vs. comer o oponente | Reptiliano elogia o humano de clava (*"tem coragem!"*); Mantis pergunta se *"coragem tem gosto de quê?"*. | O Reptiliano ensina ao Mantis a respeitar quem cai; Mantis usa filhotes para alertar flancos em vez de morder. |
| **Anunaki × Reptiliano** | Pedra para durar vs. corpo para quebrar na frente | Dois grandões teimosos competindo quem faz mais barulho no corredor; disputam qual construção aguenta mais tempo (Zigurate × Muralha Viva). | A dupla clássica de abertura de ofensiva: o Reptiliano segura a fúria humana, o Anunaki derruba a torre. |
| **Nórdico × Mantis** | Elegância militar silenciosa vs. zumbido e gosma verde | Um filhote pula na bota branca do Nórdico; ele congela como estátua e sussurra para o céu: *"Me extrai. Agora."* | Na vigília final, o Mantis protege as estações de clima e o Nórdico até faz carinho desajeitado na antena de um filhote. |

*(Cobertura breve dos 5 pares restantes para o elenco completo de 15 duplas: **Grey×Reptiliano** — "Atrás de mim, cientista" / cérebro e escudo; **Grey×Nórdico** — burocracia de relatório estelar e tiro ao alvo na Abdução; **Arcturiano×Anunaki** — manter a base viva enquanto debatem se o sino da forja é "muito alto"; **Arcturiano×Nórdico** — dois ex-observadores dividindo a culpa silenciosa de não ter agido antes; **Anunaki×Mantis** — Anunaki surta toda vez que um casulo nasce "fora do prumo" na parede dourada.)*

---

## 4. Os 6 Buracos de Lore Resolvidos (`PROPOSTA` para aprovação)

Cada buraco abaixo tem **Causa dentro do universo → Regra clara → Tradução prática para gameplay (sem texto didático)**.

### Buraco 1 — O que define o "ponto certo" de contenção de uma era?
- **O problema:** Se conter não é matar todos os humanos, por que não basta "só derrubar torres" e por que a lore fala em *"conter cedo demais ou tarde demais quebra a linha do tempo"*?
- **Causa dentro do universo (`PROPOSTA`):** Toda era tem uma **Janela de Estabilidade**: o momento em que a infraestrutura de organização humana (a torre geradora) é **desativada sem destruir a sociedade em si**.
  - *Cedo demais (sub-contenção):* a equipe recua ou força salto antes de derrubar o marco de contenção — o hábito não foi interrompido; a era segue acelerada como se nada tivesse acontecido.
  - *No ponto certo:* o marco cai, a onda perde coordenação por tempo suficiente para a Âncora **captar o pulso daquele momento** e sincronizar a saída para a próxima era.
  - *Tarde demais (saturação):* se a torre ficar de pé emitindo por tempo demais durante a tentativa, a história consolida a defesa, endurece as ondas e "empurra de volta" em direção à base da coalizão.
- **Regra clara:** A contenção é medida pelo **Anel de Contenção da Âncora** — não por contagem de cadáveres. Derrubar o marco gerador abre o *Pulso de Saída*; o jogador decide se atravessa a janela ou se segura/recua antes da saturação.
- **Tradução prática para gameplay (zero texto didático):** Um anel/agulha diegético no topo (integrado à barra de cabo de guerra) + **sinal visual no cenário**: quando o marco de contenção cai, as luzes violeta `#8B7CFF` da Âncora descem no vale, o ritmo das ondas cessa naquele ponto e o portal/saída brilha. Deixar torres vivas enche o anel de laranja extração `#FF7043`, acelerando o contra-ataque. *(No protótipo greybox, isso já conversa direto com as 3 Grandes Fogueiras e o `TugOfWarState`!)*

### Buraco 2 — Paradoxo temporal e inércia histórica: se contemos uma era, por que a próxima piora?
- **O problema:** Se a coalizão contém a Era Primitiva e o Egito, por que o rio continua degradando na Medieval e na Industrial — e por que a horda empurra de volta?
- **Causa dentro do universo (`PROPOSTA` — *Canaleta Temporal / Inércia do Hábito*):** O tempo não é um interruptor que você desliga numa caverna. Ele funciona como uma **canaleta escavada ladeira abaixo** por milhões de escolhas pequenas. Derrubar a torre de uma era **corta a aceleração catastrófica** (impedindo o atalho direto para o Efeito Cascata em gerações precoces), **mas não apaga a criatividade e a teimosia humana**. Sem mudar a *cultura* (o que só acontece no Ato III e nos Epílogos, quando a humanidade *escolhe* aprender), a água volta a escorrer pelo mesmo sulco — construindo a próxima era mais complexa e mais poluída.
- **Regra clara:** Conter uma era *ganha tempo e reduz a escala futura*, mas não *apaga* a era seguinte. E quanto mais fundo a coalizão avança dentro de uma janela, maior é a **reação imunológica da linha do tempo** — a própria inércia histórica empurra de volta com humanos mais organizados (o cabo de guerra).
- **Tradução prática para gameplay (zero texto didático):** Entre uma era e outra, o jogador vê um flash rápido de 2 segundos do rio descendo uma rampa do tempo — a cor piora um degrau *mesmo após a vitória*, provando visualmente que **só chegar até o fim e ensinar resolve**. E quando o jogador passa do meio do corredor e ignora torres/defesas, a seta da fronteira muda de cor e a música acelera: a história está empurrando de volta.

### Buraco 3 — Como amarrar 10 líderes próprios sem reencarnação mágica?
- **O problema:** Felipe definiu líder próprio por era (Uga → Khaemwaset → Marco Teimoso → Teobaldo → Barba-Ruiva → Barão → Coronel Bigode → General Influencer → CEO → Primeira Colonizadora). Como criar fio condutor emocional entre eles sem usar "alma reencarnada" (que quebraria o tom sci-fi)?
- **Causa dentro do universo (`PROPOSTA` — *Arquivo de Ecos Comportamentais / Arquétipo T-01*):** Não é a mesma pessoa — é **a combinação de duas leis reais**:
  1. **Memória cultural acumulada:** cada era deixa vestígios para a seguinte. A pedra que Uga atirou vira desenho de caverna; vira a estela que o escriba de Khaemwaset traduz; vira o manual tático de Marco Teimoso; vira o vitral do castelo de Teobaldo; vira lenda de taverna na boca de Barba-Ruiva; vira gráfico de produtividade do Barão; vira arquivo secreto do Coronel; vira meme do General Influencer; vira slide de pitch do CEO; vira mito fundador da Primeira Colonizadora. **Todos carregam versões cada vez mais distorcidas do mesmo encontro com "os prateados".**
  2. **Padrão adaptativo (Arquétipo T-01: *"O Teimoso"*):** o computador dos Greys cataloga o fenômeno sem misticismo — toda vez que uma sociedade humana enfrenta pressão externa, ela elege ou segue o mesmo *tipo psicológico*: teimoso, improvisador e convencido de que está defendendo sua tribo.
- **Regra clara:** Nenhum líder "lembra de outra vida". Eles **citam lendas, objetos e documentos** da era anterior — e repetem, por pura biologia e cultura, as mesmas piadas/gestos (ex.: todo líder em certo momento ergue algo e manda não recuar).
- **Tradução prática para gameplay (zero texto didático):** Em cada arena de chefe, há um **único adereço recorrente escondido no fundo** (uma marca de pedra parecida com a de Uga estampada num estandarte romano, num mapa pirata, num pôster vintage, num adesivo de notebook na Era Atual, num pingente da Primeira Colonizadora!). Além disso, o card de apresentação rápida do chefe exibe o selo cômico dos Greys: **`ARQUÉTIPO T-01`** com um sub-número (`.01` até `.10`). Dá unidade ao elenco inteiro sem uma única linha de magia!

### Buraco 4 — Custo narrativo da Âncora Temporal (`Deriva Temporal`) sem punir com game over ou grind
- **O problema:** Se toda morte recolhe todo mundo para repetir a era com tudo salvo, onde fica a tensão dramática? E como criar peso real *sem* criar bloqueio punitivo, perda de progresso ou monetização tóxica?
- **Causa dentro do universo (`PROPOSTA` — *Deriva Temporal*):** Toda vez que a Âncora puxa a equipe de emergência (ou reabre a mesma janela muitas vezes), ela deixa uma **micro-cicatriz na linha do tempo** chamada **Deriva Temporal**. O tecido entre eras vizinhas afina um pouco.
- **Regra clara:**
  1. **Zero game over permanente, zero perda de Fragmentos ou armas, zero timer real de espera.** O jogador nunca fica travado nem precisa pagar para continuar.
  2. **A Deriva é reversível** — fechar uma era "no ponto certo" (sem recuo tardio) estabiliza parte das cicatrizes daquela janela.
  3. **A Deriva aumenta tensão *e* graça:** quanto mais alta, mais "vazamentos" cômicos entre eras acontecem (ex.: um barril de pólvora ou uma placa de trânsito surgindo brevemente na Era Primitiva) e mais tensas ficam as falas do Arcturiano e do Nórdico (*"O céu está rasgando um pouco mais. Vamos fechar limpo desta vez."*).
  4. **Ponte secreta para a Campanha 2:** cada marca de Deriva que passa pela Era Atual/Futuro Próximo deixa ruído residual de dados — é exatamente assim que, na **Campanha 2**, uma IA humana (Humano 2.0) começa a "enxergar" e prever as táticas da Âncora!
- **Tradução prática para gameplay (zero texto didático):** O medidor de Deriva é **o próprio céu/anel da ponte da nave** — pequenas rachaduras violeta `#8B7CFF` que aparecem após runs falhas e fecham ao derrubar a era. Níveis altos podem ativar **anomalias opcionais de risco/recompensa** (ex.: humano fora de época derruba mais Fragmentos — *a validar em playtest*).

### Buraco 5 — Células rivais (modo versus) E a ala radical (`Protocolo Zero`) sem vilanizar a coalizão
- **O problema:** Como justificar sabotagem entre alienígenas no eventual modo versus (ainda `PENDÊNCIA PABLO`) *e* responder à pergunta aberta sobre uma facção de extermínio — sem estragar o fato de que os 6 heróis jogáveis são mocinhos?
- **Causa dentro do universo (`PROPOSTA` — *Estrutura em 3 Camadas da Chrono Universal Coalition*):**
  1. **Célula Alfa (o jogador — *Protocolo de Contenção*):** opera sob o veto moral do Arcturiano. Missão oficial: conter, proteger e ensinar. Nunca exterminar.
  2. **Células Irmãs (rivais cômicas do eventual modo versus):** equipes licenciadas operando em **ramificações paralelas** da linha do tempo, com protocolos burocráticos diferentes (ex.: *"Contenção por Desvio de Atenção"*, *"Contenção por Auditoria Estelar"*, *"Contenção por Férias Forçadas"*). Elas **concordam com o veto ao extermínio** — só querem provar ao conselho que o método delas fecha a era mais rápido e ganha mais orçamento. Sabotagem entre corredores é **burocracia galáctica com disco voador**, não guerra de ódio.
  3. **Protocolo Zero (ala radical minoritária, clandestina e vetada):** um núcleo dissidente pequeno — formado por sobreviventes traumatizados de mundos já drenados (de várias raças, mas **zero** dos 6 heróis titulares) — que defende **apagar a humanidade na Era Primitiva antes que ela saia da caverna**. Foram **formalmente vetados pelo Arcturiano** e expulsos da Âncora principal; operam nas sombras infiltrando falhas, sabotando transmissões e tentando sequestrar janelas isoladas.
- **Regra clara:** Nenhum dos 6 protagonistas pertence ou apoia o Protocolo Zero. O máximo permitido é um segundo de tentação humana/alienígena em meio ao trauma (ex.: Reptiliano apertando os punhos na Era 7) — **imediatamente recusado**, reafirmando que a escolha moral é ativa, não ingênua.
- **Tradução prática para gameplay (zero texto didático):**
  - *No solo/co-op:* o Protocolo Zero só aparece em transmissões cortadas, eventos raros de anomalia (ex.: impedir uma cápsula clandestina que tentaria "vaporizar" o vale em vez de conter) ou possível modo desafio pós-lançamento.
  - *No versus (se Pablo e Felipe aprovarem no futuro):* partidas exibem brasões de **Células Irmãs** diferentes, deixando o clima de rivalidade esportiva/cômica — ninguém está torcendo pelo genocídio da Terra.

### Buraco 6 — Fechamento digno da Campanha 1 VS ramificação orgânica da Campanha 2 (Humano 2.0 → 5.0)
- **O problema:** Se a Campanha 1 termina salvando a galáxia, como fazer a Campanha 2 existir sem parecer um *"desculpa, sua vitória foi inútil"*? E como não confundir o final da edição de 6 eras com o da edição de 10 eras?
- **Causa dentro do universo (`PROPOSTA` — *Regra "Vitória Real, Escala Nova" + Ramificação B*):**
  1. **A Campanha 1 vence DE VERDADE.**
     - *Edição enxuta de 6 eras (até Atual):* ao conter e transmitir a verdade pela Torre de Transmissão, a **Linha Principal (Ramo A)** entra em trajetória de recuperação. O jogador joga a versão compacta dos **6 Epílogos** no vale se restaurando e assiste ao fechamento digno da Âncora. *(Nota: os epílogos de C1 usam civis urbanos comuns/exaustos — nada de "desconectado da colmeia", termo exclusivo de C2!)*
     - *Edição completa de 10 eras (até Cascata):* o jogador fecha o Ato III (Futuro Próximo + Cascata), contém a **Drenadora Primordial** e convence a **Primeira Colonizadora** a desligar a drenagem. O Efeito Cascata do Ramo A é **definitivamente cancelado**.
  2. **A Campanha 2 nasce em uma linha vizinha (*Ramificação B — "O Eco que Sobrou"*):** ela **NÃO apaga** a vitória do Ramo A! Quando a Âncora fecha na C1, o ruído residual da **Deriva Temporal** (Buraco 4) revela um sinal vindo de um **ramo adjacente** onde um único detalhe deu errado na Era Atual: um servidor offline ligado à **Engenheira-Chefe** ignorou o alerta e manteve a extração rodando. Lá, em vez de mudar o hábito, a humanidade **trocou o próprio corpo** para aguentar o mundo quebrado: **Humano 2.0 (armas com IA) → 3.0 (ciborgues) → 4.0 (rede/chip cerebral) → 5.0 (A VOZ / colmeia)**.
  3. **Evolução temática genuína (não repetição):** na C1, a coalizão **contém** uma espécie que não quer parar; na C2, a missão sobe de nível — **libertar** uma espécie que se fundiu numa colmeia obrigatória para não sentir mais medo nem solidão. E, se houver **Trilogia (Campanha 3)**, a vitória da C2 gera organicamente a **7ª raça jogável: o Humano Livre**, lutando ao lado dos 6 alienígenas!
- **Tradução prática para gameplay (zero texto didático):** No menu do anel da Âncora (após vencer C1), o **Ramo A** fica permanentemente **azul/verde e estável** (a prova visual de que a vitória do jogador nunca foi desfeita!). Um **anel paralelo secundário (Ramo B)** acende em laranja/cinza como campanha de expansão separada.

---

## 5. Auditoria de Consistência Interna (revisão cruzada v1)

Conferência de todos os nomes, eras, torres, líderes e regras contra `docs/design-pack/` e `docs/specs/prototipo-greybox-2-semanas.md`:

### 5.1 Tabela-Mestra de Conferência das 10 Eras (Cânone Consolidado)

| # | Era | Nome do Capítulo | Torre Geradora Oficial | Líder Oficial | Na Edição Enxuta (6 eras)? |
|---|---|---|---|---|---|
| 1 | Primitiva | "A fogueira" | **Grande Fogueira** | **Uga, o Primeiro Teimoso** | ✅ 1/6 *(também no protótipo greybox)* |
| 2 | Egito Antigo | "A obra do Anunaki" | **Obelisco do Faraó** | **Faraó Khaemwaset, o Herdeiro Ingrato** | ✅ 2/6 |
| 3 | Clássica | "A legião" | **Templo/Fórum** | **General Marco Teimoso** | ❌ Expansão |
| 4 | Medieval | "O castelo" | **Torre de Menagem** | **Rei Teobaldo, o Sem-Medo** | ✅ 3/6 |
| 5 | Navegações | "O porto pirata" | **Farol do Porto** | **Capitã Barba-Ruiva** | ✅ 4/6 |
| 6 | Industrial | "A fábrica" | **Grande Chaminé** | **Barão da Fuligem** | ✅ 5/6 |
| 7 | Guerras | "O front" | **Quartel-General** | **Coronel Bigode** | ❌ Expansão |
| 8 | Atual | "A cidade" | **Torre de Transmissão** | **General Influencer** | ✅ 6/6 *(onde o twist morde)* |
| 9 | Futuro Próximo | "O céu laranja" | **Núcleo de Extração** | **CEO da Extração** | ❌ Expansão (Ato III) |
| 10 | Cascata | "O fim da linha" | **Drenadora Primordial** | **A Primeira Colonizadora** | ❌ Expansão (Ato III) |

*(Campanha 2 — para evitar confusão de nomes: Humano 2.0 → **Servidor de Batalha / A Engenheira-Chefe**; Humano 3.0 → **Oficina de Corpos / O Primeiro Montado**; Humano 4.0 → **Nó de Rede / O Administrador**; Humano 5.0 → **Coração da Colmeia / A VOZ**.)*

### 5.2 Divergências Herdadas do `design-pack` Capturadas e Conciliadas

| Divergência encontrada nos docs antigos | Onde aparece | Como esta v1 conciliou | Ação recomendada para Felipe/Brainiac |
|---|---|---|---|
| **Lista de 6 eras divergente** (Primitiva, Antiga/Medieval, Armadura/Renascimento, Industrial, Atual, Futura) **vs.** **10 eras / lançamento enxuto** (Primitiva, Egito, Medieval, Navegações, Industrial, Atual) | `lore-chrono-coalition.md` (l. 55–60) vs `eras-chrono-coalition.md` (l. 4–95) | Adotada integralmente a lista de **10 eras + enxuto de 6 até Atual** de `eras-chrono-coalition.md` (mais recente e detalhada). | Atualizar/marcar `lore-chrono-coalition.md` como superado na seção de lista de eras para não confundir próximos agentes. |
| **Nome da Torre da Era 3 (Clássica)** | `eras`: *"Templo/Fórum"* vs `direcao-de-arte`: *"fortaleza clássica"* | Padronizado como **Templo/Fórum**. | Sincronizar `direcao-de-arte-e-identidade.md` na próxima revisão. |
| **Nomes curtos de torres em `direcao-de-arte`** (*castelo, fábrica com chaminé, quartel de trincheira*) | `direcao-de-arte` (l. 87) vs `eras` | Padronizados nos nomes oficiais de `eras-chrono-coalition.md`: **Torre de Menagem, Grande Chaminé, Quartel-General**. | Usar sempre o nome oficial em UI/specs/tickets. |
| **Título antigo do projeto** | `conceito-alien-offense.md` (*"Alien Offense: O Universo Contra-Ataca"*) vs demais docs (**CHRONO COALITION**) | Usado **CHRONO COALITION** (organização: **Chrono Universal Coalition**). | Confirmar marca/INPI/lojas antes do lançamento. |
| **Epílogos citando *"humano desconectado da colmeia"*** | `finais-por-raca.md` (l. 5, 30, 42, 48) | **Risco real de spoiler!** Na C1 (antes de C2), a cena precisa mostrar **civis urbanos comuns/exaustos**. A versão *"desconectado da colmeia"* fica reservada para o **Epílogo Estendido pós-C2**. | Separar claramente as falas/variantes C1 × C2 quando for roteirizar os epílogos. |
| **Pergunta sobre "humano recorrente"** | `lore-chrono-coalition.md` (l. 64) vs decisão em `eras-chrono-coalition.md` (l. 2: *"cada era tem um líder próprio"*) | Seguiu a decisão mais específica de `eras` (líder próprio por era), amarrando com o **Arquétipo T-01 / Arquivo de Ecos** (Buraco 3). | Confirmar com Pablo se quer manter líder próprio por era ou criar um humano recorrente fixo. |
| **Escala de atributos nas fichas** | `raca-grey.md` (`1–10`) vs outras 5 fichas (`0–10`) | Não impacta a narrativa, mas sinalizado aqui por rigor documental. | Unificar escala em `0–10` (ou `1–10`) antes do balanceamento. |
| **Datas/história do Faraó Khaemwaset e mamute** | `eras-chrono-coalition.md` | Mantido como **estética estilizada** (sem números de ano rígidos na lore) para não conflitar cronologia real (príncipe Khaemwaset histórico ≠ época das pirâmides em obra). | Nunca vender a campanha como aula histórica; reforçar o tom de "museu vivo de desenho animado". |
| **Regras de "Fragmentos"** | `lore` (*fragmento da era* = poder roguelike que some) vs `prototipo-greybox` (*Fragmentos* = moeda persistente de armas/torres) | Distinguidos formalmente: **Fragmentos de Era** (moeda/material persistente) vs **Fragmentos de Memória da Âncora** (poderes roguelike locais + flashes do futuro). | Adotar os dois nomes no futuro `GLOSSARY.md` para evitar colisão de termos no código/UI. |
| **Uso de crianças em cenas** | `campanha-2` (l. 24: *"criança fica fora"* em combate na 3.0) vs `finais-por-raca` (l. 18: criança olhando telescópio no epílogo do Grey) | Mantida **proibição absoluta de crianças em combate/risco**. A cena do observatório do Grey é estritamente pacífica/educativa *(sujeita à revisão etária com Pablo)*. | Manter regra clara no guia de classificação etária e arte. |
| **Regras da Âncora vs Deriva** | `lore` (5 regras) + `prototipo-greybox` (reset de run mantém armas/Fragmentos) | **100% compatíveis:** a Deriva (Buraco 4) nunca apaga armas nem Fragmentos de Era. | Validar se anomalia visual/mecânica de Deriva entra já na vertical slice ou só depois. |
| **Nomenclatura de armas (correção do Reptiliano)** | `raca-reptiliano.md` (l. 21) | Respeitada a correção do Felipe: **Âncora Ancestral** é ferramenta curta de puxar inimigo, não arma de distância. *(Sem colisão com "Âncora Temporal" — usar sempre os nomes completos!)* | Atenção redobrada em UI para não abreviar as duas como apenas "Âncora"! |

---

## 6. Apêndice Obrigatório: `CANON` × `PROPOSTA` × `PENDÊNCIA PABLO`

### 6.1 `CANON` — Já fechado por Felipe nos documentos base

| Elemento | Resumo fiel | Fonte em `docs/` |
|---|---|---|
| **Nome de trabalho & organização** | **CHRONO COALITION** *(org.: Chrono Universal Coalition)*; tagline cogitada *"Save Earth From Humans"* | `lore-chrono-coalition.md`, `racas-chrono-coalition.md`, `direcao-de-arte-e-identidade.md` |
| **Premissa central & plot twist** | 6 raças voltam no tempo para conter a humanidade era por era contra o efeito cascata de drenagem planetária; alienígena é o mocinho; missão é **contenção, não extermínio** (veto do Arcturiano) | `lore-chrono-coalition.md`, `conceito-alien-offense.md` |
| **Regra de tom** | Humor na superfície, mensagem de carona, mostrar sem pregar, sem gore, sem vilão de capa preta, sem IP de terceiros | `lore-chrono-coalition.md`, `direcao-de-arte-e-identidade.md`, `AGENTS.md` |
| **As 6 raças aprovadas** | **Grey** (controlador), **Reptiliano** (tanque), **Arcturiano** (suporte), **Anunaki** (engenheiro), **Mantis** (enxame/assassino), **Nórdico/Pleiadiano** (atirador) — origens, fracassos solo, personalidades, armas, torres, naves e 12 skins cosméticas cada | `raca-grey.md`, `raca-reptiliano.md`, `raca-arcturiano.md`, `raca-anunaki.md`, `raca-mantis.md`, `raca-nordico.md` |
| **5 regras da Âncora Temporal** | (1) cada ofensiva é uma tentativa e a era aprende; (2) memória e equipamento persistem; (3) poderes da era são locais (draft roguelike); (4) não dá para pular era; (5) a linha do tempo resiste (cabo de guerra) | `lore-chrono-coalition.md` |
| **10 eras, torres, líderes & escopo de 6** | Primitiva → Egito → Clássica → Medieval → Navegações → Industrial → Guerras → Atual → Futuro Próximo → Cascata; lançamento enxuto de 6 eras (sem Clássica, Guerras, Futuro Próximo e Cascata) | `eras-chrono-coalition.md` |
| **Protótipo greybox solo (2 semanas)** | 1 corredor, Era Primitiva, Grey solo, 3 Grandes Fogueiras, Torre de Estase, Fragmentos, Luva de Pulso e Lança Neural | `prototipo-greybox-2-semanas.md` |
| **Campanha 2 (visão de DLC)** | Humano 2.0 (Engenheira-Chefe / Servidor de Batalha) → 3.0 (Primeiro Montado / Oficina de Corpos; sem crianças em combate) → 4.0 (Administrador / Nó de Rede) → 5.0 (A VOZ / Coração da Colmeia); espelho colmeia obrigatória vs coalizão voluntária | `campanha-2-humano-2-5.md` |
| **6 epílogos jogáveis + final verdadeiro** | Curiosidade (Grey), Honra (Reptiliano), Escuta (Arcturiano), Obra (Anunaki), Apetite (Mantis), Vigilância (Nórdico); final verdadeiro reúne as 6 lições no vale restaurado | `finais-por-raca.md` |
| **Correção da arma do Reptiliano** | **Âncora Ancestral** é corrente curta de puxar inimigo para o alcance das garras | `raca-reptiliano.md` (l. 21) |

### 6.2 `PROPOSTA` — Criado nesta `lore-fechada-v1.md` (aguardando validação de Felipe + Brainiac)

| Elemento proposto | Onde aparece | Por que precisa de validação |
|---|---|---|
| **Títulos e estrutura dramática dos 3 Atos** (*"A Invasão Fácil"*, *"O Rio Fica Marrom"*, *"O Efeito Cascata"*) | Seção 1 | Confirma o arco emocional, ritmo de virada e a cena-fecho da Era 4 e da Era 8. |
| **Fecho próprio e digno para a edição enxuta de 6 eras** (escolha de transmissão na Torre de Transmissão + epílogos compactos C1) | Seções 1.5 e 4 (Buraco 6) | Define se a versão de lançamento "termina satisfeita" na Era Atual ou deixa gancho mais aberto. |
| **Distinção de Epílogos C1 (civis exaustos) vs C2 (desconectados da colmeia)** | Seções 3.1 e 5.2 | Evita vazar spoiler da Campanha 2 dentro da Campanha 1. |
| **Limiar de Estabilidade / Anel de Contenção** (*Buraco 1*) | Seção 4 (Buraco 1) | Define como o "ponto certo" da contenção vira leitura visual diegética e objetivo além de quebrar torres. |
| **Canaleta Temporal / Inércia do Hábito** (*Buraco 2*) | Seção 4 (Buraco 2) | Explica por que o vale continua degradando entre eras sem invalidar a vitória do jogador. |
| **Arquivo de Ecos Comportamentais / Arquétipo T-01** (*Buraco 3*) | Seção 4 (Buraco 3) | Amarra os 10 líderes sem reencarnação mágica, usando vestígios culturais e adereço recorrente. |
| **Deriva Temporal** *(nome + mecânica narrativa + anomalias opcionais)* (*Buraco 4*) | Seção 4 (Buraco 4) | Cria custo narrativo sem punição permanente/grind e abre ponte causal para a IA da C2. |
| **Estrutura em 3 camadas: Célula Alfa × Células Irmãs × Protocolo Zero** (*Buraco 5*) | Seção 4 (Buraco 5) | Define o nome e papel da ala radical minoritária **vetada** e preserva o heroísmo dos 6 protagonistas. |
| **Ramificação B (*"O Eco que Sobrou"*)** para a Campanha 2 (*Buraco 6*) | Seção 4 (Buraco 6) | Garante que a Campanha 2 não desrespeita a vitória da Campanha 1 (Ramo A segue salvo). |
| **Falas-modelo, adereços visuais do Teste do Mudo e duplas cômicas** | Seções 2 e 3.2 | Base de roteiro de micro-diálogos e direção de animação de personagens. |
| **Nomes distintos: *Fragmentos de Era* × *Fragmentos de Memória da Âncora*** | Seção 5.2 | Evita conflito terminológico com o recurso *Fragmentos* do protótipo greybox e o *draft roguelike*. |

### 6.3 `PENDÊNCIA PABLO` — Decisões que dependem de alinhamento Felipe + Pablo Diego *(não assumidas aqui!)*

| Tema em aberto | Impacto na Lore / Produto | Referência |
|---|---|---|
| **Sociedade, horas, investimento, divisão de receita e titularidade de IP/contas** | Define quem aprova e detém marca, roteiro, código e lore final. | `perguntas-para-definir-com-amigo.md` (Bloco 1) |
| **Plataforma principal (PC/Steam pago × mobile grátis × web)** | Afeta duração de capítulo, ritmo das cutscenes/flashes, volume de texto em tela e leitura do rio em tela pequena. | `perguntas-para-definir-com-amigo.md` (Bloco 2, #9) |
| **Idioma de lançamento (PT-BR só × EN desde o dia 1)** | Define localização de piadas (ex.: nomes dos líderes, trocadilhos de era, slogan *"Save Earth From Humans"*). | `perguntas-para-definir-com-amigo.md` (Bloco 2, #10) |
| **Público-alvo e classificação etária** | Valida humor da Era das Guerras, ausência/presença de crianças em cenas pacíficas (epílogo do Grey) e tom do Humano 3.0–5.0. | `perguntas-para-definir-com-amigo.md` (Bloco 2, #10; Bloco 4, #22) |
| **Monetização (preço fechado, DLC, skins cosméticas, anúncios, reroll)** | Regra atual de Felipe: **sem pay-to-win e sem loot box** (também alinhada às restrições do ECA Digital no Brasil para menores); validar com Pablo — inclusive se `Deriva Temporal` NUNCA terá opção paga de limpar (recomendação forte: nunca!). | `perguntas-para-definir-com-amigo.md` (Bloco 2, #12) |
| **Modo versus (corredores paralelos e sabotagem) — se entra e quando** | Se confirmado como expansão, ativa plenamente a lore das **Células Irmãs** (Buraco 5); se descartado, elas ficam só como pano de fundo/easter egg. | `conceito-alien-offense.md`, `perguntas-para-definir-com-amigo.md` (Bloco 3, #14–15) |
| **Humano recorrente × líder próprio por era** | Felipe inclinou para líder próprio por era (`eras-chrono-coalition.md`); se Pablo defender um único rival recorrente para carisma de marketing, revisar o Buraco 3. | `lore-chrono-coalition.md` (l. 64), `eras-chrono-coalition.md` (l. 2) |
| **Solo obrigatório × co-op (2 ou 4 jogadores) / duração da partida** | Impacta como as **duplas cômicas** (Seção 3.2) disparam em tela (em solo, via rádio da ponte da nave; em co-op, entre os jogadores). | `perguntas-para-definir-com-amigo.md` (Bloco 3, #15–16) |
| **Escopo final de lançamento (6 eras × protótipo menor × outra ordem)** | Valida se Navegações entra no lançamento ou se Clássica/Guerras trocam lugar. | `eras-chrono-coalition.md` (l. 92–96) |
| **Checagem formal de marca / INPI / lojas e subtítulo** | Garante que **CHRONO COALITION** e *Chrono Universal Coalition* podem ser usados comercialmente sem colisão. | `conceito-alien-offense.md` (l. 27, 33) |

---

## 7. Pontos de Maior Risco para Revisão de Felipe + Brainiac

1. **Risco de spoiler de C2 dentro de C1 (`finais-por-raca.md`):** os epílogos atuais citam *"humano desconectado da colmeia"*. Antes de roteirizar áudio/texto, manter duas versões explícitas (C1: civil urbano / C2: desconectado).
2. **Risco de "falso final" na edição enxuta de 6 eras:** se a Era Atual acabar apenas com um *"continua no DLC"*, o jogador se sente enganado. A proposta do Buraco 6 (escolha de transmissão na Torre de Transmissão + epílogos compactos C1) evita isso — mas precisa da bênção explícita de Felipe.
3. **Risco de `Protocolo Zero` vilanizar a coalizão ou pesar o tom:** se ganhar espaço demais no jogo principal, puxa o clima para conspiração/grimdark. Recomendação: mantê-lo **minoritário, vetado e pontual** — o foco da C1 continua sendo humor + o hábito humano.
4. **Risco de colisão de nomes:** **"Âncora Temporal"** (máquina do tempo) vs **"Âncora Ancestral"** (arma curta do Reptiliano), e **"Fragmentos"** (moeda/material do protótipo) vs **"fragmento da era"** (poder roguelike). Padronizar em `GLOSSARY.md` antes de escalar o código/UI.
5. **Risco de tom na Era das Guerras (Era 7) e Humano 3.0–5.0:** manter disciplina visual absoluta de desenho animado limpo, zero gore, zero símbolo militar real e zero crianças em combate.
