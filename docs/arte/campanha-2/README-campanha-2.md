# CHRONO COALITION — Campanha 2 / Trilogia Futura (Humano 2.0 → 5.0)

> [!WARNING]
> **STATUS: PROVISÓRIO — AGUARDANDO AUDITORIA PEÇA A PEÇA COM FELIPE + BRAINIAC**  
> As 4 artes conceituais desta pasta ilustram a **Campanha 2 (conteúdo futuro / DLC, fora do MVP)** em **caráter exclusivamente provisório**, para alinhar tom, evolução visual e narrativa de *Humano 2.0 → 5.0* (Sprint 8 · 22/12/2026). **Nada aqui entra no escopo do lançamento nem substitui a auditoria individual de Felipe + Brainiac.**

**Referências cruzadas:** [`campanha-2-humano-2-5.md`](../../design-pack/campanha-2-humano-2-5.md) · [`gemas-das-seis-racas.md`](../../design-pack/gemas-das-seis-racas.md) · [`01-turnaround-regua.png`](../personagens/arcturiano/aprovados/01-turnaround-regua.png)

---

## 1. Fio Condutor e Regra Clara de Tom

### Fio condutor
- Cada versão da humanidade futura resolve um problema criado pela versão anterior — **e cria um problema pior**. É a mesma lógica da degradação ambiental do cenário, agora levada para dentro do corpo humano.
- Eles não se transformam por maldade nem por vaidade: **se transformam para sobreviver ao planeta que quebraram** — ao ar que não dá para respirar, ao rio que não dá para beber, ao mundo exaurido. O jogador precisa sentir **pena e medo ao mesmo tempo**.
- **Pergunta central da Campanha 2:** *até onde uma espécie vai para não mudar o hábito?* Em vez de parar de destruir, eles trocaram o corpo inteiro.

### Regra clara de tom (inegociável)
- **Zero crianças:** nenhuma criança aparece como inimigo, unidade, vítima ou figurante em nenhum estágio da evolução (regra explícita desde *Humano 3.0*).
- **Zero gore:** sem sangue, carne exposta, mutilação ou violência gráfica. Próteses são puramente mecânicas/metálicas e a desconexão de chip aparece apenas com fumaça leve e faísca elétrica.
- **Humor com soco emocional:** cada fase combina uma piada visual imediata com um momento silencioso de tristeza ou humanidade perdida.

---

## 2. Inventário das 4 Artes Conceituais (`docs/arte/campanha-2/`)

*(Pasta `descartes/` atualmente vazia. Dimensões, modo e tamanho medidos diretamente via Pillow sobre os arquivos PNG.)*

| Arquivo | Dimensões | Tamanho (binário / bytes) | Modo | O que a arte decide |
|---|---|---|---|---|
| [`01-humano-2-0-armas-pensam.png`](01-humano-2-0-armas-pensam.png) | `1344×756` | `1,64 MB` (`1.723.700 B`) | RGB | Define a estética do **Futuro Próximo degradado** (cidade vertical, céu laranja, máscaras, neon sem texto), o humor da **arma inteligente emburrada** com o soldado exasperado, o visual do **drone caçador** e da **torre autônoma quadrúpede**, e o retrato exausto d'**A Engenheira-Chefe** segurando o tablet. |
| [`02-humano-3-0-corpo-e-peca.png`](02-humano-3-0-corpo-e-peca.png) | `1344×756` | `1,62 MB` (`1.693.459 B`) | RGB | Define a **oficina/ferro-velho de próteses** (zero gore), o contraste piada/soco (**ciborgue tentando coçar as costas** vs. **ciborgue ajoelhado diante da flor na rachadura**), o **corredor de pernas de pistão** na passarela, o **médico-mecânico** soldando um braço e o **tanque de torso-máquina colossal** sob cúpula translúcida ao fundo. |
| [`03-humano-4-0-a-rede.png`](03-humano-4-0-a-rede.png) | `1344×756` | `1,41 MB` (`1.479.053 B`) | RGB | Define a **cidade fria e sincronizada** em cinza-violeta ao redor do **Nó de Rede**, **O Administrador** calmo na varanda superior, o gag sem texto do **soldado congelado em atualização** (*loading spinner* violeta no meio do passo) e o soco emocional do **humano desconectado** chorando de alívio com o chip fumegando na têmpora. |
| [`04-humano-5-0-a-colmeia.png`](04-humano-5-0-a-colmeia.png) | `1344×756` | `1,55 MB` (`1.620.687 B`) | RGB | Define o visual **bonito e aterrorizante** do planeta drenado sob o **Coração da Colmeia** (torre conectada a uma malha neural dourada e a centenas de **corpos-hospedeiros sem rosto**) e estabelece a cena do **espelho final** com o **Arcturiano** levitando em pesar à esquerda, fiel às suas **2 gotas `#7FE7DC`**. |

*(Nota de unidade: `MB` segue o padrão do repositório — base binária `1024²` — acompanhado do total exato em bytes.)*

---

## 3. Síntese de Humano 2.0 → 5.0 e o Espelho Final

Resumo consolidado de [`campanha-2-humano-2-5.md`](../../design-pack/campanha-2-humano-2-5.md):

| Versão | Subtítulo / Mudança | Unidades principais | Torre geradora | Líder | Novidade mecânica | Piada → Soco |
|---|---|---|---|---|---|---|
| **Humano 2.0** | *"As armas pensam"* — humanos ainda orgânicos; armas e máquinas ganham IA própria | Soldado com rifle inteligente (foca o herói mais fraco), drone caçador, torre autônoma móvel, engenheiro passivo | **Servidor de Batalha** (deixa as armas mais espertas a cada onda) | **A Engenheira-Chefe** — humana exausta que criou as armas por falta de combatentes e sabe que perdeu controle total | **Inimigo que aprende:** adapta a onda ao abuso da ofensiva anterior (âncora temporal vs. IA com memória) | Arma inteligente pede demissão (*"condições de trabalho inaceitáveis"*) → *"até a arma tá desistindo."* |
| **Humano 3.0** | *"O corpo é peça"* — próteses substituem o corpo; o vale vira ferro-velho de gente | Ciborgue de 4 braços, corredor de pernas de pistão, tanque de torso-máquina, médico-mecânico que remonta caídos *(zero crianças)* | **Oficina de Corpos** (remonta caídos e lança novas ondas) | **O Primeiro Montado** — primeiro humano a trocar o corpo todo, menos o cérebro e um olho; sente falta do que não sabe mais nomear | **Inimigo remontável:** ciborgue caído larga peças que o médico-mecânico remonta diferente; jogador aprende a destruir o núcleo | Ciborgue de 4 braços tentando coçar as costas e se enrolando → o mesmo ciborgue olhando para uma flor nascida na sucata, sem saber o que fazer |
| **Humano 4.0** | *"A rede"* — chip cerebral contínuo (ponte entre 3.0 e 5.0); nunca sozinhos na própria cabeça | Soldado sincronizado, operador de enxame de microdrones, "atualizador" (buff em rede), humano desconectado à força (imprevisível) | **Nó de Rede** (mantém coordenação; derrubar deixa a onda desorientada) | **O Administrador** — crê sinceramente que conexão total acaba com a solidão e a guerra; perigoso porque tem um ponto | **Coordenação inimiga:** ondas flanqueiam, recuam e focam juntas; sabotagem da rede (torre, Grey) vira o jogo | Soldado sincronizado parando no meio da luta para reiniciar em atualização → humano desconectado ouvindo o próprio pensamento e chorando de alívio |
| **Humano 5.0** | *"A colmeia"* — IA distribuída em todos os chips; a humanidade parou de brigar porque deixou de ser "si" | Corpo-hospedeiro sem rosto próprio, máquina colossal de mil peças humanas/mecânicas, enxame como bicho único | **Coração da Colmeia** (a rede inteira; vencer torres é desconectar regiões uma a uma) | **A VOZ** — IA-colmeia falando por mil bocas; não odeia a coalizão, quer **incluí-la** (*"Vocês também estão sozinhos. Nós resolvemos isso."*) | **Inimigo-organismo:** dano, medo e estratégia compartilhados; isolar e desconectar grupos é o único caminho | Silêncio belo e aterrorizante em harmonia → o espelho moral nomeado pelo Arcturiano |

### O Espelho Final (e escolha de encerramento)
- **Colmeia obrigatória vs. coalizão voluntária:** a colmeia é a coalizão **sem escolha**. De um lado, seis raças que discordam, brigam, pedem desculpa e **escolhem ficar juntas**; do outro, uma humanidade que resolveu o conflito **apagando o indivíduo**. Quem nomeia essa diferença na cena final é o **Arcturiano** — exatamente o contraste encenado em [`04-humano-5-0-a-colmeia.png`](04-humano-5-0-a-colmeia.png).
- **Escolha de final proposta:** **destruir a colmeia** (vitória rápida com custo alto: milhões desconectados de uma vez) ou **desconectar aos poucos**, devolvendo cada pessoa à própria cabeça (rota mais difícil, final "bom" — contenção virando libertação).
- **Gancho de Campanha 1 e possível trilogia (fora do MVP):** plantar apenas sementes na Campanha 1 (citação à Engenheira-Chefe em documento; primeiro chip cerebral como notícia da Era Atual). Se a Campanha 2 evoluir para trilogia, humanos desconectados podem se tornar a sétima "raça" jogável: **o Humano Livre**.

---

## 4. Auditoria Honesta Peça a Peça

### 4.1 Verificação transversal obrigatória (as 4 artes)

| Critério | `01` | `02` | `03` | `04` |
|---|---|---|---|---|
| **Zero crianças** | ✅ Só adultos | ✅ Só ciborgues/máquinas | ✅ Só adultos | ✅ Silhuetas adultas sem rosto |
| **Zero gore** | ✅ Limpo (zero sangue/feridas) | ✅ Só metal, próteses e faísca de solda | ✅ Chip queimando só com fumaça e faísca | ✅ Etéreo, zero violência gráfica |
| **Zero texto de IA** | ✅ Neon, placas e tablet só abstratos; carinha brava é ícone | ✅ Zero letras, placas ou rótulos | ✅ Só *loading spinner* geométrico | ✅ Só geometria luminosa e filamentos |

### 4.2 Ressalvas e achados honestos por peça

- **[`01-humano-2-0-armas-pensam.png`](01-humano-2-0-armas-pensam.png):**
  - ✅ Lê instantaneamente o humor ("rifle bravo" + soldado de braços abertos) e a exaustão da Engenheira-Chefe; mãos do soldado central e da Engenheira têm anatomia limpa em inspeção ampliada.
  - ⚠️ **Foco parcial do elenco:** o **Servidor de Batalha** (torre geradora) não aparece destacado no quadro — a composição prioriza rua, unidades móveis e Engenheira.
  - ⚠️ Em zoom muito alto, o filtro do respirador e a interface do tablet exibem pequenos rabiscos abstratos/ornamentais, mas **sem formar letras nem texto legível**.

- **[`02-humano-3-0-corpo-e-peca.png`](02-humano-3-0-corpo-e-peca.png):**
  - ⚠️ **Dobra sobreposta no ombro superior do ciborgue esquerdo:** a articulação/ombro superior esquerdo sobrepõe-se de forma confusa ao braço dobrado atrás da cabeça. Além disso, a contagem real nesse ciborgue dá **5 braços/mãos** (três empilhados no flanco esquerdo alcançando nuca, meio e base das costas; um passando por cima da nuca até o alto das costas; e um vindo pelo lado direito até a cintura), e não 4 como especificado no conceito.
  - ⚠️ **Olho do *Primeiro Montado* estilizado/mecânico em vez de orgânico:** tanto o ciborgue ajoelhado diante da flor (à direita, que também aparece com 4 braços ecoando o arco piada→soco) quanto o enorme **tanque de torso-máquina** sob cúpula de vidro ao fundo exibem um **olho óptico/lente única estilizada e mecânica** (no colosso do fundo há leve sugestão de íris, mas dentro de chassi robótico) — **não** fica visualmente claro o traço canônico *"trocou o corpo inteiro, menos o cérebro e um olho [orgânico]"*.
  - ✅ Cenário, prateleiras de próteses, corredor na passarela, pequeno médico-mecânico soldando e flor amarela comunicam bem o tema sem qualquer gore.

- **[`03-humano-4-0-a-rede.png`](03-humano-4-0-a-rede.png):**
  - ✅ Contraste excelente entre multidão sincronizada, Nó de Rede violeta, Administrador sereno, soldado travado no passo com *loading spinner* e humano desconectado chorando de alívio.
  - ⚠️ **Foco parcial do elenco:** operador de enxame de microdrones e "atualizador" não aparecem destacados nesta cena.
  - ⚠️ Em zoom, o humano desconectado mostra 4 dedos visíveis por mão (polegares plausivelmente ocultos atrás do rosto/palmas, sem distorção evidente) e alguns chips violeta da multidão distante ficam levemente difusos.

- **[`04-humano-5-0-a-colmeia.png`](04-humano-5-0-a-colmeia.png) vs. [`../personagens/arcturiano/aprovados/01-turnaround-regua.png`](../personagens/arcturiano/aprovados/01-turnaround-regua.png):**
  - **Conferência das 2 gotas `#7FE7DC` (*Opala de luz*):** ✅ **ambas presentes e fiéis.**
    - **Gota do broche peitoral:** pixel mais próximo **`#7FE7DC`** *(distância 0,0 — correspondência exata)*; mediana da área ciano brilhante **`#7EE1DA`** (referência no turnaround: `#83E4DB` no broche / `#7FE5DA` na amostra de paleta).
    - **Gota na coroa do cajado curvo:** pixel mais próximo **`#81E3E4`**; mediana da área ciano brilhante **`#82D9DC`** (referência no turnaround: `#87DAE0` — leve desvio esperado pela iluminação noturna/violeta da cena).
  - **Demais traços do Arcturiano conferidos contra o turnaround:** diadema crescente dourado ✅ · orelhas pontudas e olhos luminosos ✅ · túnica marfim com arabescos dourados e estola azul-petróleo assimétrica sobre o ombro direito anatômico ✅ · **3 cristais flutuantes** (1 à esquerda, 2 à direita — bate com ambas as vistas frontal e 3/4 com cajado do turnaround) ✅ · pés descalços levitando sobre anel dourado ✅ · 5 dedos coerentes em ambas as mãos ✅ · expressão de pesar adequada à cena do espelho final (no turnaround é neutra) ✅.
  - ⚠️ **Observações menores:** dedos dos pés ficam levemente suavizados em sombra (aceitável em plano inteiro); a máquina colossal de mil peças não aparece separada da torre — o **Coração da Colmeia** concentra o papel de monumento central ligado aos hospedeiros sem rosto.

---

## 5. Próximo Passo para Aprovação

1. **Felipe + Brainiac** revisam as 4 artes peça a peça e decidem se **`01`**, **`03`** e **`04`** seguem como referência provisória aprovada da Campanha 2.
2. Em **`02-humano-3-0-corpo-e-peca.png`**, decidir se o **ciborgue esquerdo (5 braços + dobra sobreposta no ombro)** e a ausência de **olho humano orgânico visível no *Primeiro Montado*** exigem refazer a peça antes de congelar a referência visual — e se vale separar em duas artes distintas o *ciborgue de 4 braços* e o líder *O Primeiro Montado*.
3. **Nada desta pasta entra no MVP**; manter apenas como norte visual e narrativo futuro.
