# Auditoria Bíblia v3 provisória — página a página
Data: 22/12/2026 ~14:48–15:xx BRT · Auditor: Brainiac · Status: provisório, nada aprovado em nome de Felipe
Arquivo: `C:\AlienOffense\docs\chrono-coalition-biblia-v3-provisoria.pdf` (92.045.516 bytes, 40 spreads 16:9, otimizado de ~213 MB)
Avaliação de Felipe: bem melhor que a v2, mas muito ajuste fino. Não divulgar.

## Limite de acesso (honesto)
- PDF tem 92 MB, acima do limite de upload de 50 MB do canal do PC; previews `biblia_v3_p*.png` não foram localizados em `C:\AlienOffense` (busca recursiva sem resultado; fonte HTML também não localizada — provável pasta oculta/temp do Antigravity).
- Felipe estava usando o Galaxy Book (outro app em frente); ativar o Antigravity foi recusado por `foreground_required`. Não forcei, não fechei nada.
- Auditoria abaixo combina: (1) pontos diretos de Felipe ao folhear a v3, (2) pranchas/assets-fonte conferidos visualmente, (3) defeitos já registrados nas rodadas (logo v3, Nórdico, eras, cliente). Numeração de spread segue a ordem temática conhecida (p03 logo horizontal, p36 cliente, p37 Campanha 2 grade 2×2 confirmados em rodada anterior); onde o número exato não foi confirmado, a correção vale para a página do tema, e o Antigravity deve confirmar a numeração ao exportar previews.
- Ação obrigatória do Antigravity: exportar previews JPG de todos os 40 spreads (≤1 MB cada) para `docs\arte\biblia-v3-previews\` e devolver a lista página→tema, para conferência visual completa do Brainiac/Felipe antes de fechar a v3.1.

## Veredito geral
Estrutura editorial nasceu (recorte/montagem, não mais quadradão colado), mas o acabamento ainda é de rascunho montado: capa mal composta, sistema tipográfico fraco/inconsistente, fundos genéricos que brigam com a arte, imagens apagadas nos atos, gráficos de stats que não batem com os números, e recortes com halo/franja/fundo vazando repetidos em armas, torres e skins. É ajuste fino página a página, não refazer do zero — exceto capa e página dos seis heróis, que pedem recomposição.

## Defeitos sistêmicos (valem para o livro inteiro)
1. **Tipografia sem sistema:** títulos, subtítulos, corpo, legenda e número parecem fontes/pesos diferentes por página; hierarquia fraca, tracking irregular, caixa alta sem respiro. Correção: definir 1 família display geométrica pesada (títulos, caixa alta, leve inclinação ofensiva) + 1 humanista arredondada (corpo/legenda), escala fixa (ex.: título 44/36, subtítulo 20, corpo 13–14, legenda 10, número tabular), mesma grade/margem/baseline nos 40 spreads. Nada de texto sobre arte sem véu/painel.
2. **Fundos que não ajudam:** fundo chapado/genérico ou cena tratada demais/apagada, sem profundidade nem cor de raça/era; arte recortada flutua sem sombra de contato. Correção: fundo azul-noite #0B1026 com vinheta + brilho da cor da raça/era atrás do personagem, painel #151B3D borda #2A3566 para ficha, sombra de contato/elipse no chão, rio/vale dessaturando por era. Fundo nunca compete em saturação com o herói.
3. **Recorte com franja:** halo claro (fundo branco da prancha vazando), serrilhado em capa/cabelo/antena/cauda, pedaço de prancha vizinha, sombra cinza residual. Correção: refazer máscara RGBA com decontaminação de borda, feather 1–2 px, conferir em fundo escuro E claro a 200%, descartar recorte que não limpar. Vale armas, torres, skins, turnaround, expressões.
4. **Gráfico ≠ número:** barras/pips de stats não proporcionais (Grey vida 4/dano 5 parecendo zero). Correção: escala única 0–10 em todas as fichas, barra preenchida = valor/10, número ao lado, cor da raça, grade de fundo visível; conferir as 6 fichas com tabela-fonte única.
5. **Gema e identidade:** conferir em toda página gema idêntica à do corpo — Grey hexágono azul #38B6FF, Reptiliano triângulo âmbar #FFB02E p/ cima, Arcturiano gota ciano #7FE7DC, Anunaki quadrado dourado #D9A441 visível, Mantis oval verde-limão #A6E22E, Nórdico losango violeta #8B7CFF limpo. Skin muda material, nunca cor/formato. Anel-halo do Grey intacto e separado da moldura.
6. **Contraste/apagado:** imagem com véu cinza, preto lavado, saturação baixa onde devia vender emoção (atos, key art, finais). Correção: curva de contraste + saturação seletiva do herói, preto profundo no fundo, sem estourar neon (Atual).
7. **Peso do PDF:** 92 MB ainda é pesado para circular; meta ≤35 MB sem perder nitidez (JPEG qualidade 82–88 nas cenas, PNG só onde alfa importa, downscale para 1920×1080 por spread).

## Página a página (40 spreads)
Legenda: ✅ bom/manter · ❌ ruim · 🔧 correção concreta.

### Abertura e conceito
- **p01 Capa:** ❌ logo tampando a cabeça do Grey de fundo, mal posicionada (Felipe); composição briga logo×personagem. 🔧 Recompor: key art limpa (02a sem logo) como fundo, Grey de fundo deslocado p/ não ficar atrás do emblema, logo high-end (Grey+moldura 6 gemas) no terço superior ou inferior com respiro, tagline *Save Earth From Humans* legível, véu escuro atrás do logo. Teste: capa lê a 10% de zoom.
- **p02 Sumário / o jogo em uma página:** ❌ tipografia fraca, fundo sem graça (padrão Felipe). 🔧 Grade editorial, loop em 4 ícones (ofensiva→torre→draft→retorno), promessa em 1 frase grande, sumário com número de página real.
- **p03 Logo/identidade:** ✅ logo horizontal íntegra (polimento anterior). ❌ principais v3 01/02 escondem quadrado do Anunaki; símbolo 02 é o mais legível. 🔧 Mostrar símbolo 02 grande + horizontal + teste 64/32 px + P&B; não usar principal que esconde gema como hero.
- **p04 Loop/mecânica:** ❌ risco de diagrama genérico/fundo apagado. 🔧 Corredor 204×36 m em planta estilizada, setas de ofensiva/retorno, draft 1-de-3 com cartas na cor das raças.

### História — três atos
- **p05 Ato 1 (invasão que parece invasão):** ❌ imagem apagada (Felipe). 🔧 Saturação/contraste, vale primitivo vivo, humor legível, pistas do twist em legenda curta.
- **p06 Ato 2 (vale adoece):** ❌ apagada; degradação precisa ser visível. 🔧 Mesmo enquadramento do Ato 1 com rio escurecendo/fumaça — antes/depois comparável.
- **p07 Ato 3 (contenção):** ❌ apagada onde devia emocionar. 🔧 Cascata cinza com luz da coalizão como única cor viva, título forte.
- **p08 Seis heróis da coalizão:** ✅ ideia aprovada por Felipe. ❌ só sombras/silhuetas. 🔧 Recompor com os seis personagens lado a lado em cor, escala consistente, gema visível em cada um, nome+função embaixo (CONTROLAR/SEGURAR/SUSTENTAR/CONSTRUIR/MULTIPLICAR/APAGAR); silhueta pequena pode ficar como selo secundário, não como arte principal.

### Fichas das seis raças (splash + stats)
Padrão p/ p09–p14: splash recortada grande, painel de ficha, stats 0–10 proporcionais, gema em destaque, arco em 1 linha.
- **p09 Grey:** ❌ gráfico vida 4/dano 5 parecendo zero (Felipe). 🔧 Refazer barras proporcionais; conferir hexágono no peito, anel-halo intacto, luva tecnológica.
- **p10 Reptiliano:** ❌ conferir triângulo p/ cima (ressalva herdada: apontando p/ baixo em alguma arte). 🔧 Corrigir orientação da gema em todas as aparições; âncora ancestral, sem arma de médio alcance.
- **p11 Arcturiano:** ❌ bonito demais/pouco jogável, tiara/pés descalços variam. 🔧 Manto curto, botas/levitação clara, cajado maior, gota no cajado+broche.
- **p12 Anunaki:** ❌ quadrado dourado some/escondido; falta tech visível. 🔧 Quadrado grande na fivela/elmo, elemento tecnológico de obra, martelo com gema.
- **p13 Mantis:** ❌ filhote duplicado já corrigido na key art — conferir ficha; decisão pendente se filhote entra na lore. 🔧 Um filhote só, oval no tórax, lâminas sem franja.
- **p14 Nórdico:** ❌ elo fraco, cara de elfo humano; gema já corrigida p/ losango limpo. 🔧 Pele perolada/azulada, olhos maiores sem branco, losango limpo em tudo, inpaint macio perto casaco/cinto (06a/06b) refazer.

### Turnaround, armas, torres, skins (por raça)
Padrão: fundo de prancha claro NÃO pode vazar; alinhar pés na mesma baseline; escala/régua consistente.
- **p15–p20 Turnaround+expressões (6 raças):** ✅ silhuetas fortes (Reptiliano muralha, Anunaki prédio, Mantis tesoura, Arcturiano vela). ❌ recorte com halo, expressões com fundo vazando, Arcturiano pés/tiara inconsistentes, Nórdico humano demais. 🔧 Remascarar, baseline única, sombra de contato, conferir gema em frente/lado/costas.
- **p21–p26 Armas isoladas + na mão (07a/07b):** ❌ mal encaixadas/recortadas (Felipe): arma flutuando, escala errada na mão, franja, fundo de prancha. 🔧 Isolar cada arma com alfa limpo, grade 2×2 alinhada, versão na mão com pegada/escala conferida, nome+função em legenda; armas do Nórdico/Prisma isoladas exatas (polimento anterior manter).
- **p27–p32 Torres e construíveis (08a/08b + estados de dano):** ✅ parte boa. ❌ parte com recorte malfeito (Felipe), tower_states 3×3 sem corte manter, escala comparativa confusa. 🔧 Remascarar torres, mesma escala/base, estados de dano em sequência legível, gema-núcleo visível, legenda de função/vida.
- **p33–p35 Skins 01–12 (10a/10b, agrupadas):** ❌ mesmo defeito de recorte; risco de gema sumir/mudar cor, skin repetida. 🔧 12 skins por raça em grade limpa, gema idêntica em todas, sem repetida, nome da skin; descartar skin que quebra silhueta/gema.

### Eras, mapas, cliente
- **Eras (dioramas/eventos):** ✅ Primitiva/Egito ilha flutuante fortes; rio conta a história. ❌ dois estilos (ilha vs cena), Atual com neon/outdoors exagerados e saturada demais p/ era degradada, Medieval/Navegações mais apagadas. 🔧 Unificar em ilha flutuante, Atual dessaturada sem neon gritante, eventos 1–6 com mesmo tratamento, líder+unidades+torre por era sem prancha colada.
- **Mapas:** ✅ plantas medidas (01a/02a/03a) e specs. ❌ planta técnica seca demais p/ bíblia visual; arte topdown/isométrica com fundo/encaixe a conferir. 🔧 Planta + arte lado a lado, dimensões legíveis, início da coalizão e posicionamento por era marcados.
- **p36 Cliente/menus:** ✅ 8 telas, art-05 loja com 6 gemas certas, art-08 resultado limpa. ❌ art-05..08 renderizadas via HTML/CSS+recortes (não Flow) — conferir pegada visual igual às art-01..04; enquadramento 16:9 integral manter. 🔧 Mesmo tratamento de cor/UI nas 8, sem versus, tipografia do sistema novo.

### Campanha 2, finais, fecho
- **p37 Campanha 2 (Humano 2.0–5.0):** ✅ grade 2×2 sem cortes. ❌ conferir evolução legível e fundo harmônico. 🔧 Escala crescente, legenda de cada estágio, colmeia como clímax.
- **p38 Finais por raça:** ✅ vinhetas do rio voltando. ❌ risco apagado igual aos atos. 🔧 Contraste/saturação, rio limpo como fio visual, final verdadeiro em destaque maior.
- **p39 Identidade/apêndice canon×proposta:** ❌ tipografia/fundo fracos. 🔧 Paleta com hex, gemas em P&B pequeno, o que falta decidir com Pablo em lista honesta.
- **p40 Contracapa/fecho:** 🔧 Logo símbolo 02 + tagline + vale restaurado, sem texto miúdo; crédito provisório sem prometer aprovação.

## Prioridade de correção (ordem p/ Antigravity)
1. Capa recomposta (logo fora da cabeça do Grey) + p08 seis heróis em cor lado a lado.
2. Sistema tipográfico + fundos/painéis/sombra de contato nos 40 spreads.
3. Stats proporcionais 0–10 nas 6 fichas (tabela-fonte única).
4. Remascaramento armas/torres/skins/turnaround (halo/franja/fundo vazando) com conferência 200% fundo escuro/claro.
5. Atos/finais: contraste/saturação, antes/depois do vale.
6. Eras: unificar ilha flutuante, Atual dessaturada; cliente art-05..08 mesma pegada.
7. Gemas/identidade em tudo (triângulo p/ cima, quadrado visível, losango limpo, anel-halo intacto).
8. Exportar previews JPG 40 spreads + PDF ≤35 MB, reportar com evidência página a página.
Sem commit/push/publicação/divulgação; nada aprovado em nome de Felipe; Flow/Nano Banana 3 só se precisar gerar arte nova, mesma pegada.

## Adendo 14:50 — Mantis da capa × Mantis interno (ponto de Felipe)
- **Observação de Felipe:** o Mantis da capa, na parte de cima, é diferente do Mantis desenhado mais abaixo na Bíblia.
- **Versão interna (ficha/turnaround/splash/skins, conferida visualmente):** herói bípede jogável tipo Kha'Zix — quitina verde-escura segmentada, olhos amarelo-limão grandes, antenas longas curvadas, asas translúcidas nas costas, lâminas verde-limão nos antebraços, faixa escura na cintura, sorriso afiado e **gema oval verde-limão #A6E22E no centro do tórax**. Silhueta legível de longe e coerente entre turnaround, splash, combate e skins. Problema menor: splash traz também um inseto voador gigante (tipo mosca) e vários filhotes — se esse inseto for lido como "o Mantis", confunde a identidade; filhote deve ser pequeno e secundário.
- **Versão da capa (parte de cima):** diverge da interna (leitura mais inseto/criatura, sem a mesma silhueta bípede/gema/figurino da ficha). Não pode coexistir: capa é a promessa, ficha é o personagem jogável — se diferem, o jogador compra um e recebe outro.
- **Decisão (provisória, p/ Felipe confirmar): oficial é a versão interna bípede da ficha.** Por quê: é a que tem gema oval no tórax, silhueta MOBA jogável, coerência com turnaround/skins/armas/torres e leitura em tamanho pequeno. A da capa sai.
- **Correção mandada ao Antigravity:** unificar capa, key art 02a/02b, p08 seis heróis, cliente e qualquer aparição no Mantis bípede oficial (mesma cabeça/antenas/asas/lâminas/faixa/gema); inseto voador gigante, se ficar, vira unidade/enxame nomeada — nunca o herói; filhote um só e pequeno. Registrar decisão+porquê na ficha do Mantis e no README do conjunto. Se regenerar capa via Flow/Nano Banana 3, usar turnaround+splash como referência e conferir gema/silhueta antes de compor.

## Amostra visual assets personagens (39 imagens conferidas)
Causa-raiz do recorte malfeito: PNGs RGB sem alfa (1344×756, fundo chapado), grade inconsistente (Arcturiano/Nórdico sem divisória), escala 07a≠07b, painéis 07b/08a contaminados com cenário/alvo/minion, 08b menor com vazio, régua/paleta vazando em crop. Correção estrutural: prancha inteira onde não há grade; máscara+margem uniforme onde recortar; gabarito fixo escala 07a=07b, divisória em todas, sem prop no painel.
- Grey: 07b canhões encolhem, hexágono vira ponto redondo; 10b fundo escuro e gema some (pior skins); 08a bom.
- Reptiliano: melhor gema 12/12; 07b âncora com humano extra, escudo com hastes cortadas; 08a muro baixo + projétil verde fora da identidade.
- Arcturiano: 07a pior caso (cajado truncado/varinha, sem grade); 07b orbe tapa broche; 08a obelisco flutua sobre base; skins sem divisória.
- Anunaki: martelo turnaround gigante vs 07a; luva sem quadrado; 07b com humanos/castelo, mão fora do gatilho; 08a pseudo-texto ilegível nas torres; skins operário/pijama/robô sem quadrado/identidade.
- Mantis: oval 12/12; minion contamina turnaround; 07b com cavaleiro/minions; 08a três ovais diluem gema; skins-espécie (abelha/borboleta/joaninha) decidir se intencional.
- Nórdico: 07a sem grade/escala, railgun na borda; branco-sobre-claro lavado, medalha pequena; rifle vira espada-lâmina; fundo de prancha mais escuro p/ raça inteira.
Não vistos >3MB: grey 01, nordico 01, nordico 08a — exportar cópia reduzida.
Prioridade: Arcturiano 07a + Grey 10b; painéis contaminados 07b; pranchas sem grade inteiras/refeitas; escala 07a=07b e 08b ampliado; gema legível Grey/Nórdico.

## Amostra visual cliente/mapas/campanha/finais/eras
- Cliente art-01 é referência de conjunto: seis lado a lado legíveis, logo sem tampar; corrigir Terra fotográfica, Mantis pequeno/agachado, Arcturiano encostado na logo. art-02 sem rótulo/número nas eras, neon ciano excessivo. art-03/04 zero texto real; art-05..08 wireframe com barras cinza no lugar da tipografia — compor texto real sobre esqueleto, não gerar imagem nova. art-06 ranking só 5 heróis (falta Arcturiano); art-08 não diz vitória/derrota.
- Mapas plantas 01a/02a/03a excelentes, entram como estão (recolher elipse boss). Arte 01b/03b diurna pastel fora da paleta, sem escala com corredor 204m: recolorir crepúsculo azul-noite ou rebaixar a referência de layout. Eventos: herói silhueta genérica/clones, cenário saturado; herói em cor cheia, cenário dessaturado, faixa de aviso.
- Campanha 2: narrativa/dessaturação boas; tirar rosto cartoon da arma, letreiros neon ilegíveis, braços do robô, rede da colmeia p/ violeta #8B7CFF.
- Finais: emoção e gemas consistentes; fundos pastorais saturados engolem Reptiliano/Mantis (verde), Anunaki (dourado), Nórdico lavado; grade fim de tarde/azul-noite só no fundo, vinheta p/ texto; filhotes chibi e maçã vermelha do Mantis roubam foco.
- Seis sombras: silhuetas distintas, mas fundo branco, ordem embaralhada 01a, escala engana (halo/cajado estouram rótulo), Nórdico genérico. Principal = coloridos lado a lado ordem da logo; sombras apêndice técnico fundo #151B3D.
- Eras: rio conta história; era1 saturada, era8 neon coração/estrela exagerado, era9 laranja saturado, enquadramento inconsistente ilha×cena. Grade única dessaturando, outdoors sóbrios, moldura azul-noite padrão.
Não vistos >3MB: key art 02a/02b, eventos 1/4/6 — exportar cópia reduzida.

## Adendo 14:52 — duas versões sempre (regra de Felipe)
Felipe gostou muito da qualidade/altíssima definição da v3, mas achou pesada p/ abrir no celular (92 MB). Regra permanente: toda Bíblia sai em **duas versões da mesma fonte** —
1. **Master/top alta definição** (`...-master.pdf`): qualidade máxima, guardada, p/ auditoria/impressão.
2. **Leve p/ compartilhar** (`...-leve.pdf`): WhatsApp/Telegram, abrir rápido no celular, meta prática ≤15–20 MB (confortável no WhatsApp), sem perder legibilidade nem quebrar recorte/transparência (achatar alfa sobre fundo final, JPEG/WebP qualidade alta nas cenas, texto vetorial quando possível, 1600–1920 px de largura por spread).
Reportar tamanho das duas e validar a leve abrindo/renderizando páginas (capa, ficha, skins, cliente) antes de entregar. Nenhuma das duas divulgada sem Felipe aprovar.
