# Criação de jogo — perguntas para definir com o amigo
Data: 21/12/2026 · Base: 2 áudios do amigo (5min08 + 8min54)

## O que eu entendi dos áudios

Ele apresentou **dois modelos**, não um jogo fechado:

**Modelo A — fantasia tipo Enfo's Team Survival (Warcraft III)**
- Dois times/corredores separados, sem bater direto no adversário; waves de monstros cada vez mais fortes e magias de sabotagem mandadas para o outro lado (spellbringer).
- Começar só com humanos de corpo padrão e especialidades: guerreiro, arqueiro, assassino/ninja, mago, clérigo/paladino e druida que muda de forma (provavelmente mais caro).
- Personagem montável: começa com skill base + especial; ao subir de nível, escolhe entre 3 skills (1 recomendada/sinérgica com a classe + 2 fora da curva), até montar 3–4 skills, podendo upar as que já tem.
- Monetização sem quebrar o balanceamento: vender reroll das opções de skill, skins etc.

**Modelo B — sobrevivência zumbi tipo Dawn of the Dead (mapa de Warcraft)**
- Classes modernas: fuzileiro, médico, engenheiro, sniper; fuzil/metralhadora, recarga/cooldown no lugar de mana, companion acompanhando.
- Hordas em mapa simples, fases de dificuldade crescente, co-op fácil e versus (sabotar/mandar monstros) como camada mais lucrativa e mais trabalhosa.
- Mobile gratuito monetizado com propaganda: dificuldade ajustada (ele falou em machine learning) para o jogador às vezes precisar assistir a anúncio para continuar, microgastos pequenos e assinatura para remover anúncios. Objetivo maior: construir audiência.
- Sprites/modelos de zumbi baratos de variar: 4–5 bases, mudar cor, aura, fogo, misturar membros deformados.

**Contexto dele, dito por ele:** está sem dinheiro, a prioridade dele agora é arrumar emprego/renda de R$ 5–6 mil/mês para respirar; ele mesmo disse que a ideia pode virar só hobby e nunca dar um real, e que os dois têm a vida corrida. Ele tem um site (L96?) que rendeu US$ 1.100 este ano quase sem mexer — audiência é o ativo que ele enxerga.

## Minha leitura para ganhar dinheiro (antes das perguntas)

1. **Não começar pelo versus 6v6 tipo Enfo.** É o formato mais caro de fazer funcionar: matchmaking precisa de população online desde o dia 1 (cold start), balanceamento de dezenas de heróis/skills, anti-cheat e host migration. Sem audiência prévia, o modo morre vazio.
2. **Não apostar tudo em mobile grátis só com anúncio no Brasil.** Rewarded no Android brasileiro paga eCPM na casa de US$ 1,80–3,50; 3 anúncios premiados/dia por jogador ≈ US$ 0,01 de receita por usuário ativo/dia. Para R$ 12 mil/mês brutos para a dupla, a conta pede algo como **2,4 mil a 7,3 mil jogadores ativos por dia** (ARPDAU de US$ 0,03 a US$ 0,01), ou seja, dezenas de milhares de instalações novas por mês, todo mês. Comprar essas instalações não fecha: CPI casual na América Latina fica em US$ 0,15–0,60 e o LTV só de anúncio de um jogador casual fica abaixo disso. Sem canal orgânico forte (viral, influenciador, loja destacando), anúncio sozinho não paga.
3. **Caminho mais defensável com as ferramentas do Felipe** (Google AI Ultra 20x + Antigravity, Meshy Premium, Unity, Brainiac): **PC/Steam, co-op de ondas sobrevivência roguelite, 1–4 jogadores, jogável solo** (companion/bot), preço baixo (US$ 7,99–12,99), demo gratuita para wishlist, DLC/cosmético depois. É o formato de Vampire Survivors/Brotato (US$ 4,99 + DLC) e Deep Rock Galactic: Survivor (US$ 12,99) — compra única, sem servidor caro: multiplayer na Steam pode rodar peer-to-peer pelo relay da Valve sem custo mensal de relay. Conta de referência: a US$ 9,99, o líquido por cópia depois de desconto regional, promoção, reembolso e os 30% da Valve fica em torno de US$ 4,20; **R$ 60 mil brutos para a dupla ≈ 2.600 cópias ≈ 8–9 mil wishlists** (conversão mediana de ~0,10–0,15 cópia por wishlist na primeira semana e ~2,5x disso no primeiro ano). Continua difícil — a mediana de jogo pago na Steam fatura pouco — mas é uma meta alcançável com demo boa + devlog, e cada cópia vale centenas de anúncios mobile.
4. **Síntese que preserva a ideia dele:** núcleo = sobrevivência co-op de ondas (Modelo B) + montagem de personagem por draft de skills com sinergia (a melhor ideia do Modelo A) + classes modernas ou fantasia a definir. O versus de sabotagem estilo Enfo entra como **modo/expansão depois** que houver base de jogadores, não no MVP. Se o protótipo validar no PC, a versão mobile gratuita com anúncio vira um segundo canal reaproveitando o núcleo — aí sim com audiência para monetizar.
5. **Linhas que eu não cruzaria:** mirar criança como público viciado, dificuldade desenhada para frustrar e forçar anúncio/microgasto, loot box. Além do risco de reputação e de loja, no Brasil o ECA Digital (Lei 15.211/2025, em vigor desde 17/03/2026) proíbe loot boxes e publicidade por perfilamento para menores e impõe supervisão parental/moderacão em jogo com interação. Dificuldade dinâmica para manter o jogo divertido e justo: sim. Para espremer pagamento: não.
6. **Custos de entrada são baixos; o custo real é tempo.** Unity Personal é grátis até US$ 200 mil de receita/financiamento em 12 meses. Steam Direct: US$ 100 por jogo, devolvidos após US$ 1.000 de receita bruta ajustada, Valve fica com 30%. Google Play: US$ 25 uma vez, comissão de 15% no primeiro US$ 1 milhão/ano no Brasil. Apple: US$ 99/ano. Meshy Premium: modelos gerados no plano pago são de uso comercial privado, sem precisar creditar — mas a renovação do Felipe em 12/01/2027 sobe para R$ 216/mês, então gerar os assets principais antes ou decidir manter. Na Steam, conteúdo de IA que o jogador vê/ouve (modelos 3D do Meshy, arte, som, texto) precisa ser declarado no Content Survey.

---

## Perguntas para definir com ele — nesta ordem

### Bloco 1 — Sociedade, tempo e dinheiro (definir ANTES de qualquer código)
1. Qual é o seu papel no projeto: ideia/design, programação, arte, marketing/audiência (o site dele entra como canal?), testes? O que você entrega toda semana, concretamente?
2. Quantas horas por semana reais você consegue dedicar, por quantos meses? Se arrumar o emprego que é sua prioridade, o projeto continua, pausa ou morre? E o Felipe, idem.
3. Qual é a meta financeira que faz valer a pena: quanto por mês, em quanto tempo? Se em X meses não der nada, a gente para, pivota ou segue como hobby assumido?
4. Quanto cada um pode gastar/perder no total (Steam US$ 100, contas de loja, Meshy, anúncios de teste)? Quem paga o quê?
5. Como divide a receita: percentual de cada um, considerando que as assinaturas (Ultra, Meshy) e provavelmente a programação com IA são do Felipe? A divisão muda se um entregar menos que o combinado?
6. Quem é dono do quê: nome/marca do jogo, código, assets, contas (Steamworks, Play Console), repositório? Se um sair no meio, o outro pode continuar e vender? Como fica a parte de quem saiu?
7. Quem decide em caso de empate (design, preço, lançamento)? Quem pode vetar gasto?
8. Como recebe: pessoa física de quem, CNPJ/MEI, quem declara e paga imposto (carnê-leão se for PF recebendo do exterior; Steam retém 30% sobre a parte das vendas nos EUA para quem não tem tratado — Brasil não tem)? Vale um acordo escrito simples assinado antes de começar?

### Bloco 2 — Plataforma, público e monetização (uma escolha principal)
9. Plataforma principal do lançamento: **PC/Steam pago**, **mobile grátis com anúncio**, ou web? (Minha recomendação: Steam primeiro, mobile depois se validar. Se ele insistir em mobile primeiro, o teste de retenção/CPI vem antes de produzir conteúdo.)
10. Público: idade, país, idioma de lançamento (PT-BR só ou inglês desde o dia 1 — inglês multiplica o mercado e o eCPM)? Criança está fora como alvo? O público 50+ de celular combina com zumbi/tiro, ou o jogo teria que mudar de tema para ele?
11. De onde vêm os primeiros 1.000 jogadores sem pagar anúncio: site dele, redes sociais de quem, devlog em TikTok/Shorts/YouTube, streamers, demo em festival da Steam? Quem produz esse conteúdo e com que frequência?
12. Monetização aceitável para os dois: preço fechado, DLC de mapa/classe, cosmético/skin, passe, remover anúncios, reroll pago (isso é vantagem dentro da partida — em versus vira pay-to-win; topa limitar a cosmético/conveniência fora do PvP)? Loot box está fora?
13. Qual é o diferencial em uma frase que um jogador repetiria para um amigo? Por que alguém jogaria este e não Vampire Survivors, Brotato ou um survival mobile qualquer?

### Bloco 3 — O jogo (travar o MVP, o resto é depois)
14. Qual modelo é o MVP: sobrevivência co-op de ondas, Enfo versus, ou a síntese (co-op + draft de skills, versus depois)? O que fica **fora** da primeira versão, explicitamente?
15. Solo é obrigatório e divertido sozinho? Co-op de quantos (2? 4?), online, local, ou os dois? Versus entra quando?
16. Câmera e controle: top-down/isométrico 3D, WASD + mouse, twin-stick, ataque automático ou mira manual? Duração de uma partida/run (10, 20, 40 min)? No mobile isso muda tudo — decidir junto com a plataforma.
17. Classes iniciais: quantas e quais (fuzileiro/médico/engenheiro/sniper ou guerreiro/arqueiro/mago/druida)? Companion é personagem jogável, bot de apoio ou pet?
18. Draft de skills: quantas skills no total no MVP, quantas por personagem, como funciona a sinergia/recomendada, reroll é grátis limitado ou pago? Progressão entre runs (meta) existe ou cada run zera?
19. Waves/fases: quantas, tem boss, mapa único ou vários, objetivo além de sobreviver (defender base, escoltar, coletar)? Dificuldade dinâmica ajusta o quê, com que limite de justiça?
20. Tema, nome provisório e lore mínima. Referências são inspiração de mecânica — nada de nome, personagem, arte ou texto de Warcraft/Blizzard ou de outro jogo. Quem escreve e quem aprova?

### Bloco 4 — Produção com as ferramentas que temos
21. Quem programa na Unity e qual o nível de cada um? O fluxo seria Antigravity/Gemini escrevendo código C# com revisão, Brainiac orquestrando e auditando, Felipe testando no PC. Quem testa toda semana e reporta bug?
22. Visual: 3D estilizado low-poly gerado no Meshy (aproveita o Premium e a ponte Meshy→Unity) ou sprite 2D? Estilo de referência, paleta, nível de gore/terror (isso define classificação etária e loja).
23. Som e música: gerado por IA, biblioteca licenciada, quem faz? Voz/dublagem está fora do MVP?
24. Aparelho alvo mínimo: PC fraco de que ano / celular Android de que faixa? Isso trava quantidade de inimigos na tela e qualidade dos modelos.
25. Cronograma de validação: protótipo jogável (greybox) em ~2 semanas, vertical slice em 4–6, demo para 10–20 playtesters de fora. Quais números decidem continuar, pivotar ou matar (diversão relatada, % que joga a segunda run, wishlist/dia, retenção D1 se mobile)?
26. Contas e acessos: repositório GitHub de quem, quem tem acesso ao projeto Unity, backup, quem guarda as chaves. Nada de senha compartilhada em chat.

### Pode decidir depois (não trava o início)
- Nome final e logo, lore completa, novas raças/classes, druida e formas, modo versus completo, passe de batalha, localização além de PT/EN, console, merchandising, publisher.

---

## Mensagem pronta para mandar para ele

> Cara, ouvi os dois áudios com calma e botei o Brainiac pra destrinchar comigo. A ideia tem duas versões na sua cabeça: o Enfo de fantasia com draft de skills e o survival zumbi co-op com anúncio no mobile. Antes de a gente escrever uma linha de código, preciso fechar contigo umas definições — principalmente porque você mesmo falou que sua prioridade agora é renda/emprego e que isso pode virar só hobby. Quero que a gente entre sabendo o tamanho do compromisso.
>
> Minha leitura inicial: versus 6v6 de cara é o caminho mais caro e depende de ter gente online desde o dia 1; mobile só com anúncio no Brasil paga muito pouco por jogador e exige dezenas de milhares de instalações por mês. O caminho que eu enxergo com o que eu já tenho (Google AI Ultra, Meshy Premium, Unity e o Brainiac programando comigo) é: survival co-op de ondas no PC/Steam, jogável solo, preço baixo, com a montagem de personagem por escolha de skills que você descreveu — e o versus de sabotagem estilo Enfo como expansão depois que tiver base. Mobile grátis com anúncio pode vir depois reaproveitando o núcleo.
>
> Pra decidir junto, me responde, nem que seja por áudio:
> 1) Quantas horas por semana você consegue dedicar de verdade, e por quantos meses? Se arrumar emprego, continua?
> 2) Qual seu papel: design, código, arte, divulgação/audiência? Seu site entra como canal?
> 3) Quanto você precisa que isso renda por mês pra valer a pena, e em quanto tempo a gente desiste se não der?
> 4) Quanto cada um pode gastar no projeto? Como a gente divide a receita e quem é dono do jogo/código/contas se um sair?
> 5) Você topa Steam/PC primeiro, ou faz questão de mobile grátis com anúncio como plataforma principal? Por quê?
> 6) Público: adulto gamer de PC, pessoal 50+ de celular, outro? Criança como alvo eu não topo.
> 7) Monetização: preço fechado + DLC/cosmético, ou anúncio + remover anúncio? Reroll pago em versus pra mim é pay-to-win, topa limitar?
> 8) MVP: quantas classes, co-op de quantos, partida de quantos minutos, câmera de cima com mira manual ou ataque automático?
> 9) Tema final: zumbi/apocalipse moderno ou fantasia? Nome provisório?
> 10) Topa a gente fazer um protótipo jogável em 2 semanas e só continuar se 10–20 pessoas de fora jogarem e quiserem jogar de novo?
>
> Com isso respondido eu monto o plano de produção e a gente começa pelo protótipo, sem gastar quase nada até validar.

## Próximo passo sugerido depois das respostas dele
1. Acordo escrito simples (divisão, IP, saída, decisão) — 1 página.
2. Documento de design de 2–3 páginas do MVP travado.
3. Protótipo greybox na Unity: 1 mapa, 1 classe, movimento + tiro/ataque, 5 waves, draft de skills funcionando, companion simples. Sem arte final.
4. Playtest fechado e decisão go/no-go com número, não com esperança.
