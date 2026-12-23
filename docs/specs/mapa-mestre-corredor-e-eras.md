# Spec — Mapa-Mestre do Corredor Base & Variação das 6 Eras (CHRONO COALITION)

> **Status:** **PROVISÓRIO** — aguardando auditoria do Brainiac e aprovação explícita de **Felipe** *(Sprint 9 · 22/12/2026)*. Nenhum valor, layout ou arte abaixo está aprovado em nome do Felipe.  
> **Fontes canônicas:** [`prototipo-greybox-2-semanas.md`](./prototipo-greybox-2-semanas.md) · [`gemas-das-seis-racas.md`](../design-pack/gemas-das-seis-racas.md) · plantas CAD e artes em `docs/arte/mapas/` · fichas em `docs/arte/eras/`.

---

## 1. Princípio de Reaproveitamento e Escopo

**1 único corredor base de `204 m × 36 m` alimenta todas as 6 eras de lançamento.** Geometria estrutural, `NavMesh`, câmera, rampas, slots de construção, bolsões de recuo e tempos de travessia permanecem compartilhados entre as eras; o que varia por era para quebrar rotina **sem inflar custo de produção Unity** são:

1. **Tema visual e estado do rio** (curva silenciosa de degradação ecológica — *Teste do Mudo*).
2. **Prop da Torre Geradora** (no protótipo greybox, **1 único prefab de Grande Fogueira** escalado por `ScriptableObject` em `T1/T2/T3`).
3. **Elenco inimigo e chefe/marco** (reutilizando o mesmo pipeline de agentes e estados diegéticos).
4. **1 Evento Anti-Repetição dinâmico por partida** na faixa `Z = 65..105 m`, com telemetria clara de aviso e contra-jogo.

Todos os números abaixo usam **`1 unidade Unity = 1,0 m`** e devem residir em **`ScriptableObject`s** para ajuste rápido durante playtest sem editar código nem refazer cenas.

---

## 2. Plantas de Referência e Ressalvas Honestas

| Peça | Arquivo (link relativo verificável) | Papel na implementação |
|---|---|---|
| **01a — Planta CAD medida (FONTE DE VERDADE)** | [`../arte/mapas/01a-planta-mestra-medida-unity.png`](../arte/mapas/01a-planta-mestra-medida-unity.png) | Define **todas as coordenadas, dimensões, rampas, `C1..C8`, `R1/R2`, tempos, colliders e câmera** na Unity. |
| **01b — Conceito top-down de arte** | [`../arte/mapas/01b-mapa-mestre-arte-topdown.png`](../arte/mapas/01b-mapa-mestre-arte-topdown.png) | Referência visual de clima, leitura de estrada, rio, fogueiras e arena (sujeita às ressalvas abaixo). |
| **02a — Planta comparativa das 6 eras** | [`../arte/mapas/02a-variacoes-6-eras-planta-comparativa.png`](../arte/mapas/02a-variacoes-6-eras-planta-comparativa.png) | Mapa espacial esquemático dos **6 Eventos Anti-Repetição** e da evolução do rio. |
| **Cartografia ilustrada (`mapa-01..mapa-10`)** | [`../arte/mapas/cartografia-eras/README-cartografia-eras.md`](../arte/mapas/cartografia-eras/README-cartografia-eras.md) | **Referência cartográfica ilustrada complementar** (`2560×1440`, `11,0 px/m`, Bíblia v3.2 `p26, p28, …, p44`, **PROVISÓRIO**) cobrindo Eras 1–10. **Não substitui `01a`**, que permanece como fonte numérica de coordenadas. |

### Pranchas cartográficas ilustradas por era (`mapa-01..mapa-10` · complemento a `01a`)

Guia consolidado, medidas em disco e checklist de reconciliações: [`README-cartografia-eras.md`](../arte/mapas/cartografia-eras/README-cartografia-eras.md) *(Bíblia v3.2: `p26, p28, …, p44`; **PROVISÓRIO**)*.

- **Lançamento (Sprint 9):** [`mapa-01-era-primitiva.png`](../arte/mapas/cartografia-eras/mapa-01-era-primitiva.png) (`p26`) · [`mapa-02-era-egito.png`](../arte/mapas/cartografia-eras/mapa-02-era-egito.png) (`p28`) · [`mapa-03-era-classica.png`](../arte/mapas/cartografia-eras/mapa-03-era-classica.png) (`p30` — *reconciliar escopo enxuto*) · [`mapa-04-era-medieval.png`](../arte/mapas/cartografia-eras/mapa-04-era-medieval.png) (`p32`) · [`mapa-05-era-navegacoes.png`](../arte/mapas/cartografia-eras/mapa-05-era-navegacoes.png) (`p34`) · [`mapa-06-era-industrial.png`](../arte/mapas/cartografia-eras/mapa-06-era-industrial.png) (`p36`)
- **Expansão (provisório):** [`mapa-07-era-guerras.png`](../arte/mapas/cartografia-eras/mapa-07-era-guerras.png) (`p38`) · [`mapa-08-era-atual.png`](../arte/mapas/cartografia-eras/mapa-08-era-atual.png) (`p40` — *reconciliar Sprint 5 vs. Sprint 9*) · [`mapa-09-era-futura-proxima.png`](../arte/mapas/cartografia-eras/mapa-09-era-futura-proxima.png) (`p42`) · [`mapa-10-era-cascata.png`](../arte/mapas/cartografia-eras/mapa-10-era-cascata.png) (`p44`)

### Ressalvas honestas de `01b` (obrigatórias antes do blockout)

1. **Inversão visual do flanco sul (`X = +7..+18 m`):** na ilustração `01b`, a faixa sul voltada para a câmera lê visualmente como um terraço **~1,5 m mais *baixo***, com barranco descendo a partir da estrada principal e 3 rampas inclinadas para baixo. **Na Unity, conforme a planta CAD `01a`, esse flanco DEVE ser `+1,5 m` *elevado*** (`Y = +1,5 m`), garantindo vantagem de linha de tiro/alcance sobre a estrada.
2. **Excesso de discos de construção desenhados:** a inspeção inicial de `01b` registrou **11 discos de construção** na arte em vez dos **8 slots canônicos `C1..C8`** *(na releitura direta do PNG contam-se 9 anéis de encaixe vazios — 2 na borda norte da estrada, 3 na borda sul acima do barranco e 4 no terraço inferior — além das 3 bases de fogueira, do círculo da Âncora e do anel da arena)*. **Em qualquer contagem, a arte diverge da planta CAD:** no greybox e na cena final, **instanciar exclusivamente os 8 slots `C1..C8` de `01a`**.
3. **Ponte de madeira norte como marco cênico:** a ponte de troncos cruza o rio para o norte *(acompanhada de pedras de travessia até uma encosta com caverna)* apenas como **marco visual e orientação espacial** — não cria segunda rota jogável nem abre caminho extra no `NavMesh`.

### Nota honesta sobre `02a`

- O título da prancha `02a` exibe **`180 × 36 m`**, referindo-se apenas ao **corredor jogável (`Z = 0..+180 m`)**. Somando a **Zona B · Base (`Z = -24..0 m`)**, a dimensão total oficial da planta CAD `01a` é **`204 m × 36 m`**.

---

## 3. Coordenadas Exatas Unity (`1 u = 1,0 m` · Alinhadas a `01a`)

Convenção espacial Unity: eixo **`+Z`** = direção de avanço da Coalizão contra a horda humana; eixo **`X`** = largura transversal (`-18 m` norte/rio → `+18 m` sul/flanco elevado); eixo **`Y`** = altura vertical (`Y = 0` no nível da estrada). Coordenadas de planta abaixo estão no formato **`(X, Z)`**.

### 3.1 Dimensões Totais e Faixas Transversais (`X`)

| Faixa transversal | Intervalo `X` | Largura | Altura `Y` | Função e regras |
|---|---|---|---|---|
| **Rio** (margem norte) | `-18 .. -7 m` | `11 m` | `< 0` (barreira natural) | Margem visual da degradação por era; contém `R1` na borda e a ponte cênica em `Z = 18`. Fora do `NavMesh` principal. |
| **Estrada** (faixa central) | `-7 .. +7 m` | `14 m` *(estreita p/ `10 m` em Z3)* | `0,0 m` | Eixo principal do cabo de guerra, ondas humanas, torres `T1..T3` e auto-ataque. |
| **Flanco Elevado** (margem sul) | `+7 .. +18 m` | `11 m` | **`+1,5 m`** | Vantagem tática de alcance (`+1,5 m`). Conectado à estrada por **3 rampas em `Z = 30`, `Z = 85` e `Z = 135`**. |
| **Total transversal** | **`-18 .. +18 m`** | **`36 m`** | — | Paredes invisíveis em `X = -18 m` e `X = +18 m`. |

### 3.2 Zonas Longitudinais (`Z`)

| Zona | Intervalo `Z` | Comprimento | Papel espacial |
|---|---|---|---|
| **Zona B · Base** | `-24 .. 0 m` | `24 m` | Área segura da Âncora Temporal; **Portão Zero em `Z = 0`** (`12 m` à frente da Âncora). |
| **Zona 1 · Entrada** | `0 .. 55 m` | `55 m` | Abertura, primeira onda, ponte visual, primeiro contato com `C1/C2` e subida para `T1`. |
| **Zona 2 · Coração & Evento** | `55 .. 115 m` | `60 m` | Núcleo tático; abriga a **faixa de Evento Anti-Repetição em `Z = 65..105 m`** (`40 m`), `R1`, `C3/C4/C5` e rampa `Z = 85`. |
| **Zona 3 · Gargalo `10 m`** | `115 .. 160 m` | `45 m` | Estreitamento da largura útil do `NavMesh` de `14 m` para **`10 m`**; pressão máxima até `T3`. |
| **Zona 4 · Arena** | `160 .. 180 m` | `20 m` | Recinto final do Chefe/Marco (`Ø 22 m` centrado em `(0, 172)`). |
| **Total longitudinal** | **`-24 .. +180 m`** | **`204 m`** | Distância entre torres: `T1→T2 = 60 m`, `T2→T3 = 45 m`, `T3→Chefe = 12 m`. |

> **Nota de blockout — borda da Arena:** um círculo de `Ø 22 m` (`r = 11 m`) centrado em `(0, 172)` se estende de `Z = 161` até **`Z = 183 m`**, ultrapassando em `+3 m` a marca nominal `Z = 180 m` (coerente com o desenho da elipse na `01a`). No blockout, confirmar se a parede traseira fecha em `Z = 183 m` ou se o raio útil é comprimido para `8 m` (`Z = 164..180`).

### 3.3 Estruturas, Slots de Construção e Bolsões de Recuo

| Tipo | ID | Coordenadas `(X, Z)` | Dimensão / HP / Regra |
|---|---|---|---|
| **Base / Âncora Temporal** | `ANC` | `(0, -12)` | HP **`1000`**; recuo tático, troca de equipamento e persistência de Fragmentos. |
| **Portão Zero** | `P0` | `Z = 0` | Margem de segurança da Base (`12 m` à frente da Âncora); referência `0 m` da tabela de travessia. |
| **Ponte visual** | `PON` | `Z = 18` *(faixa do rio)* | Marco cênico de orientação atravessando o rio para o norte (sem rota extra no `NavMesh`). |
| **Rampas do flanco `+1,5 m`** | `RP1 / RP2 / RP3` | `Z = 30`, `Z = 85`, `Z = 135` | Ligam a estrada (`Y = 0`) ao flanco elevado (`Y = +1,5 m`) na borda `X = +7`. |
| **Torre Geradora 1** | `T1` | `(0, 55)` | **`Ø 6,0 m`**, alt. `7–9 m`, HP **`450`**. Derrubar dispara Draft 1-de-3 e libera gatilho do evento. |
| **Torre Geradora 2** | `T2` | `(0, 115)` | **`Ø 6,0 m`**, alt. `7–9 m`, HP **`750`**. Derrubar dispara Draft 1-de-3. |
| **Torre Geradora 3** | `T3` | `(0, 160)` | **`Ø 6,0 m`**, alt. `7–9 m`, HP **`1100`**. Derrubar dispara Draft 1-de-3 e abre confronto final. |
| **Chefe / Marco da Era** | `BOSS` | `(0, 172)` | Arena circular **`Ø 22 m`**. |
| **Slot de construção 1** | `C1` | `(-5, 22)` | `r = 2,5 m` (`Ø 5,0 m` reservado) — borda norte da estrada, pós-ponte. |
| **Slot de construção 2** | `C2` | `(6, 38)` | `r = 2,5 m` — borda sul da estrada, após rampa `Z = 30`. |
| **Slot de construção 3** | `C3` | `(-6, 72)` | `r = 2,5 m` — borda norte dentro da faixa de evento. |
| **Slot de construção 4** | `C4` | `(11, 92)` | `r = 2,5 m` — sobre o **flanco elevado (`Y = +1,5 m`)**, *deslocado para longe da rampa `Z = 85`*. |
| **Slot de construção 5** | `C5` | `(0, 100)` | `r = 2,5 m` — centro da estrada, pressão direta antes de `T2`. |
| **Slot de construção 6** | `C6` | `(-5, 130)` | `r = 2,5 m` — borda norte na entrada do gargalo `Z3`. |
| **Slot de construção 7** | `C7` | `(7, 142)` | `r = 2,5 m` — borda sul (`X = +7`), após rampa `Z = 135`. |
| **Slot de construção 8** | `C8` | `(-4, 152)` | `r = 2,5 m` — borda norte na aproximação final de `T3`. |
| **Bolsão de recuo 1** | `R1` | `(-8, 62)` | Margem do rio; **corte de linha de visão vs. projéteis** e abrigo lateral. |
| **Bolsão de recuo 2** | `R2` | `(8, 122)` | Borda do flanco sul; **corte de linha de visão vs. projéteis** na saída de `T2`. |

> **Atenção de blockout para `C6/C7/C8`:** no gargalo `Z3` (`10 m` úteis em `X = -5..+5`), `C6(-5, 130)` e `C8(-4, 152)` tangenciam a borda norte útil, e `C7(7, 142)` repousa exatamente sobre a costura `X = +7` entre estrada e flanco elevado — validar no greybox se a Torre Aliada (`Ø 2,5 m`) não bloqueia passagem de `Mamute/Tanque` (`r = 1,6 m`, `Ø 3,2 m`) nem gera degrau de `NavMesh` em `C7`.

---

## 4. Velocidades, Tempos de Travessia e Escala Unity

### 4.1 Tabela de Tempos de Travessia (sem obstáculos · `01a`)

Os tempos abaixo são os valores de referência da planta `01a`, calculados **a partir do Portão Zero (`Z = 0`)** até `T1 (55 m)`, `T2 (115 m)`, `T3 (160 m)` e `Boss (172 m)`. Para saída da Âncora `(0, -12)`, somar `12 m / Vel.` *(ex.: `+2,0 s` para o Grey)*.

| Unidade / Raça | Vel. | `Base→T1` (`55 m`) | `Base→T2` (`115 m`) | `Base→T3` (`160 m`) | `Base→Boss` (`172 m`) |
|---|---|---|---|---|---|
| **Grey** *(Controlador · hex `#38B6FF`)* | **`6,0 m/s`** | `9,2 s` | `19,2 s` | `26,7 s` | `28,7 s` |
| **Reptiliano** *(Tanque · triângulo `#FFB02E`)* | **`4,8 m/s`** | `11,5 s` | `24,0 s` | `33,3 s` | `35,8 s` |
| **Arcturiano** *(Suporte · gota `#7FE7DC`)* | **`5,5 m/s`** | `10,0 s` | `20,9 s` | `29,1 s` | `31,3 s` |
| **Anunaki** *(Engenheiro · quadrado `#D9A441`)* | **`4,5 m/s`** | `12,2 s` | `25,6 s` | `35,6 s` | `38,2 s` |
| **Mantis** *(Enxame / Assassino\* · oval `#A6E22E`)* | **`7,8 m/s`** | `7,1 s` | `14,7 s` | `20,5 s` | `22,1 s` |
| **Nórdico** *(Atirador · losango `#8B7CFF`)* | **`6,2 m/s`** | `8,9 s` | `18,5 s` | `25,8 s` | `27,7 s` |
| **Horda Humana** *(marcha)* | **`3,2 m/s`** | `17,2 s` | `35,9 s` | `50,0 s` | `53,8 s` |
| **Unidade Rápida** *(ex.: Carro de Guerra)* | **`5,8 m/s`** | `9,5 s` | `19,8 s` | `27,6 s` | `29,7 s` |

\* *Nota de vocabulário:* [`gemas-das-seis-racas.md`](../design-pack/gemas-das-seis-racas.md) define Mantis como **enxame**, enquanto a planta `01a` rotula **Assassino** — reconciliar rótulo único com Felipe/Brainiac na revisão desta spec.  
**Meta de partida solo:** **`5–8 min`** (`1–2` recuos táticos pela Âncora antes de `T3`/Chefe, coerente com [`prototipo-greybox-2-semanas.md`](./prototipo-greybox-2-semanas.md)).

### 4.2 Escala Relativa & Capsule Colliders (Unity)

| Entidade | Altura | Raio / Diâmetro | Observação de colisão |
|---|---|---|---|
| **Grey** | `1,45 m` | `r = 0,45 m` | Flutua levemente sobre a estrada; referência do protótipo solo. |
| **Mantis** | `1,75 m` | `r = 0,50 m` | Silhueta esguia de alta velocidade (`7,8 m/s`). |
| **Nórdico** | `1,95 m` | `r = 0,48 m` | Atirador de porte vertical. |
| **Arcturiano** | `2,00 m` | `r = 0,50 m` | Suporte flutuante/elegante. |
| **Reptiliano** | `2,25 m` | `r = 0,72 m` | Tanque largo; verificar folga ao lado de slots no gargalo `Z3`. |
| **Anunaki** | `2,55 m` | `r = 0,85 m` | Maior herói jogável; define altura mínima livre sob arcos/props. |
| **Humano comum** | `1,55 m` | `r = 0,42 m` | Base para infantaria corpo a corpo e à distância. |
| **Mamute / Tanque** | `3,2 m` | `r = 1,6 m` | Ocupa `3,2 m` de largura (`32%` do gargalo `10 m` em `Z3`). |
| **Torre Aliada** | `2,6–3,8 m` | `Ø 2,5 m` (`r = 1,25 m`) | Ocupa metade do raio de um slot `C1..C8` (`r = 2,5 m`), mantendo legibilidade e passagem. |
| **Torre Geradora** | `7–9 m` | `Ø 6,0 m` (`r = 3,0 m`) | Bloqueia o eixo central em `T1/T2/T3` enquanto viva; colapso libera `NavMesh` ao redor. |

---

## 5. Câmera, NavMesh e Regras Técnicas

| Parâmetro | Valor canônico (`01a`) | Impacto no gameplay |
|---|---|---|
| **Câmera** | Isométrica / elevada **`52°`**, distância **`18 m`**, **`FOV 40°`** | Enquadra corredor transversal + margem de aproximação da horda sem distorção excessiva. |
| **Alcance auto-ataque Grey** | **`11 m`** | Cobre **`78%`** da largura da estrada (`11 / 14 m = 78,6%`), exigindo leve reposicionamento contra alvos na borda oposta. |
| **Vantagem do flanco elevado (`+1,5 m`)** | **`+1,5 m` de alcance** | Eleva Grey para `12,5 m` (`89%` da estrada) e premia uso das rampas `Z = 30, 85, 135` e do slot `C4`. |
| **Largura útil `NavMesh`** | **`14 m`** (`10 m` no gargalo `Z3`) | `Z3` (`115..160 m`) comprime a linha de frente e valoriza empurrão/estase. |
| **Paredes invisíveis** | **`X = -18 m`** e **`X = +18 m`** | Contenção lateral absoluta; rio e encosta impedem escape sem travar câmera. |
| **Bolsões de recuo (`R1/R2`)** | `(-8, 62)` e `(8, 122)` | **Corte de linha de visão vs. projéteis** para alívio contra arqueiros, mosqueteiros, balistas e feixes. |
| **Distância entre torres** | `T1→T2 = 60 m` · `T2→T3 = 45 m` | Ritmo crescente: trecho de evento mais longo antes de `T2`, pressão concentrada no gargalo até `T3`. |
| **Margem de segurança da Base** | Portão Zero em **`Z = 0`** (`12 m` da Âncora) | Permite reação final antes da Âncora (`HP 1000`) cair em contra-ataque humano. |
| **Custo no protótipo greybox** | **1 prefab Fogueira** escalado por `ScriptableObject` | Instanciado em `T1/T2/T3` variando HP, cadência, composição de onda e escala visual. |

---

## 6. Variação das 6 Eras & Eventos Anti-Repetição (`Z = 65..105 m`)

- **Gatilho padrão:** ao **derrubar `T1`** **ou** após **`90 s` na Zona 2** *(o que ocorrer primeiro)*.
- **Duração:** **`18–25 s`**.
- **Aviso prévio:** **`3,0 s`** com telégrafo diegético no chão em **laranja extração `#FF7043`**.
- **Reconciliação documental pendente:** a ficha [`ficha-era-3-classica.md`](../arte/eras/era-3-classica/ficha-era-3-classica.md) marca a Era 3 como *"fora do lançamento enxuto de 6 eras"*, enquanto `02a` e este Sprint 9 tratam as **Eras 1–6 em sequência** como as 6 eras de lançamento. Confirmar com Felipe + Brainiac antes do congelamento de escopo.

| Era | Estado do rio (*Teste do Mudo*) | Paleta / Tema | Torre Geradora | Chefe / Marco | Evento (`Z = 65..105 m`) | Mecânica & Contra-jogo | Status da arte do evento |
|---|---|---|---|---|---|---|---|
| **1 — Primitiva** *(ficha: [`era-1`](../arte/eras/era-1-primitiva/ficha-era-1-primitiva.md))* | **Rio cristalino azul** (peixinhos, pedras, veados/coelhos) | Vale limpo, céu azul ~99%, madeira/pedra bruta | **Grande Fogueira** | **Uga, o Primeiro Teimoso** | **Estouro da Manada de Mamutes** | **Mecânica:** 3 mamutes descem `Z = 110 → 45` em 2 faixas pela estrada.<br>**Contra-jogo:** recuar para a margem ou bolsões `R1/R2`. | **OK (v2)** — [`evento-era-1-manada.png`](../arte/mapas/eventos-eras/evento-era-1-manada.png) *(Flow `nano3`, `2720×1530`, diorama flutuante fiel à `01-diorama-vale-primitivo.png`, zero alienígenas fora do modelo, zero texto/gore)*.<br>v1 **DESCARTADA**: [`evento-era-1-v1-aliens-genericos.png`](../arte/mapas/eventos-eras/descartes/evento-era-1-v1-aliens-genericos.png) *(motivo: aliens genéricos fora do modelo — Grey de jaleco sem hexágono/halo e Reptiliano "lagartinho")*. |
| **2 — Egito Antigo** *(ficha: [`era-2`](../arte/eras/era-2-egito/ficha-era-2-egito.md))* | **Nilo verde fértil** (lótus, juncos, 1ª coluna sutil de fumaça de forja) | Arenito dourado, turquesa, pirâmide em construção, esfinges | **Obelisco do Faraó** | **Faraó Khaemwaset, o Herdeiro Ingrato** | **Tempestade de Areia & Raio Solar** | **Mecânica:** Obelisco varre feixe solar cônico no centro sob poeira (aviso `#FF7043`).<br>**Contra-jogo:** abrigar-se nas sombras atrás das esfinges. | **OK** — [`evento-era-2-tempestade-areia.png`](../arte/mapas/eventos-eras/evento-era-2-tempestade-areia.png) |
| **3 — Clássica** *(ficha: [`era-3`](../arte/eras/era-3-classica/ficha-era-3-classica.md))* | **Cais de pedra + 1º esgoto** (pluma turva escurecendo o rio) | Mármore `#EDE6D6`, oliveiras `#7A8B4F`, aqueduto, terracota | **Templo / Fórum** | **General Marco Teimoso** | **Falange Testudo + Balista** | **Mecânica:** bloco frontal de escudos fecha `Z = 80` + chuva de dardos aéreos em círculos `#FF7043`.<br>**Contra-jogo:** flanquear pelo elevado `+1,5 m` / quebrar a formação. | **OK** — [`evento-era-3-testudo-balista.png`](../arte/mapas/eventos-eras/evento-era-3-testudo-balista.png) |
| **4 — Medieval** *(ficha: [`era-4`](../arte/eras/era-4-medieval/ficha-era-4-medieval.md))* | **Moinho meio turvo** (esverdeado-amarronzado opaco) | Castelo de pedra, enxaimel, forja enfumaçada, bandeiras azul/ouro | **Torre de Menagem do Castelo** | **Rei Teobaldo, o Sem-Medo** | **Cheia do Moinho & Catapulta** | **Mecânica:** rio inunda `X = -18..-2 m` empurrando para a direita + arcos de catapulta.<br>**Contra-jogo:** subir rampa ao elevado `+1,5 m` e desviar dos impactos. | **OK** — [`evento-era-4-cheia-catapulta.png`](../arte/mapas/eventos-eras/evento-era-4-cheia-catapulta.png) *(Flow `nano3`, `2720×1530`, full-frame, zero texto/gore)*. |
| **5 — Navegações** *(ficha: [`era-5`](../arte/eras/era-5-navegacoes/ficha-era-5-navegacoes.md))* | **Mar sujo de porto** (óleo, alcatrão, destroços flutuando) | Píer de madeira, cordame, veleiros, barris vermelhos | **Farol do Porto** | **Capitã Barba-Ruiva** | **Barris à Deriva & Bordada de Canhão** | **Mecânica:** barris explosivos + 3 faixas de canhão cruzando o cais (chevrons `#FF7043`).<br>**Contra-jogo:** detonar barris sobre a própria horda humana! | **OK** — [`evento-era-5-bordada-barris.png`](../arte/mapas/eventos-eras/evento-era-5-bordada-barris.png) |
| **6 — Industrial** *(ficha: [`era-6`](../arte/eras/era-6-industrial/ficha-era-6-industrial.md))* | **Rio marrom · fuligem** (barro opaco, céu amarelo/cinza sem azul) | Tijolo vermelho, ferro/latão, chaminés, trilhos a vapor | **Grande Chaminé / Torre da Fábrica** | **Barão da Fuligem** | **Trem Blindado & Nuvem de Fuligem** | **Mecânica:** locomotiva cruza trilho diagonal `Z = 72 → 98` + fumaça cega reduzindo visibilidade.<br>**Contra-jogo:** leitura de timing entre passagens do trem. | **OK** — [`evento-era-6-trem-fuligem.png`](../arte/mapas/eventos-eras/evento-era-6-trem-fuligem.png) *(Flow `nano3`, `2720×1530`, full-frame, zero texto/gore)*. |

*(Todos os **6/6 eventos anti-repetição** estão em disco em `docs/arte/mapas/eventos-eras/`; `evento-era-1` v2 foi renderizado como diorama flutuante fiel à `01-diorama-vale-primitivo.png`, enquanto as Eras 2–6 estão em enquadramento full-frame.)*

---

## 7. Loop Espacial do Corredor (Diagrama)

```mermaid
flowchart LR
    BASE["Base (Z = -24..0) · Âncora (0,-12) HP 1000"] --> P0["Portão Zero (Z = 0)"]
    P0 --> Z1["Z1 Entrada (0..55) · C1/C2 · Rampa Z=30"]
    Z1 --> T1["T1 (0,55) HP 450"]
    T1 --> DRAFT1["Draft 1-de-3 (pausa)"]
    DRAFT1 --> Z2["Z2 Coração (55..115) · C3/C4/C5 · R1(-8,62) · Rampa Z=85"]
    T1 -.->|"Gatilho: queda de T1 ou 90 s em Z2"| EVT["Evento Anti-Repetição (Z = 65..105 · 18–25 s · aviso 3,0 s)"]
    EVT -.-> Z2
    Z2 --> T2["T2 (0,115) HP 750"]
    T2 --> DRAFT2["Draft 1-de-3 (pausa)"]
    DRAFT2 --> Z3["Z3 Gargalo 10 m (115..160) · C6/C7/C8 · R2(8,122) · Rampa Z=135"]
    Z3 --> T3["T3 (0,160) HP 1100"]
    T3 --> DRAFT3["Draft 1-de-3 (pausa)"]
    DRAFT3 --> BOSS["Z4 Arena (160..180) · Chefe (0,172) Ø 22 m"]
    BOSS --> RET["Recuo / Retorno pela Âncora (mantém Fragmentos e armas; reseta poderes da run)"]
    Z2 -.->|"Recuo voluntário / morte"| RET
    Z3 -.->|"Recuo voluntário / morte"| RET
    RET --> BASE
```

---

## 8. Checklist de Blockout Greybox em `Assets/Scenes/`

### Dados (`ScriptableObject`)
- [ ] Criar `CorridorLayoutConfig` com dimensões `204 × 36 m`, faixas `X`, zonas `Z`, `T1/T2/T3`, `BOSS`, `C1..C8`, `R1/R2` e rampas `Z = 30, 85, 135`.
- [ ] Criar `TowerTierConfig` escalando **1 único prefab de Grande Fogueira** para `T1 (HP 450)`, `T2 (HP 750)` e `T3 (HP 1100)` (`Ø 6,0 m`, alt. `7–9 m`).
- [ ] Criar `UnitStatsConfig` (velocidade, altura e raio de `CapsuleCollider`) para Grey, demais raças e horda humana (`3,2 m/s`, `5,8 m/s`, Mamute/Tanque `r = 1,6 m`).
- [ ] Criar `EraEventConfig` com gatilho (`T1` derrubada ou `90 s` em Z2), janela `Z = 65..105 m`, aviso prévio `3,0 s` em `#FF7043` e duração `18–25 s`.

### Geometria e `NavMesh`
- [ ] Montar piso base `Z = -24..+180 m × X = -18..+18 m` (`1 u = 1,0 m`); **flanco sul `+7..+18 m` elevado em `Y = +1,5 m`** *(não seguir inversão visual de `01b`)*.
- [ ] Construir exatamente **3 rampas** em `Z = 30, 85, 135` conectando `Y = 0` a `Y = +1,5 m` com ângulo caminhável.
- [ ] Aplicar estreitamento do gargalo `Z3` (`Z = 115..160 m`) reduzindo largura útil de **`14 m` para `10 m`** e verificar passagem do `Mamute/Tanque (r = 1,6 m)`.
- [ ] Posicionar exclusivamente os **8 slots `C1..C8`** (`r = 2,5 m`) conforme `01a` — **validar especialmente `C4(11, 92)` fora da rampa `Z = 85` e a altura de `C7(7, 142)`**.
- [ ] Posicionar `R1(-8, 62)` e `R2(8, 122)` com geometria bloqueadora de **linha de visão (LoS)** contra projéteis inimigos.
- [ ] Resolver em bloco a borda traseira da Arena (`Z = 180 m` vs. `Z = 183 m` para `Ø 22 m` em `(0, 172)`) e deixar a ponte `Z = 18` **apenas decorativa** (fora do bake).
- [ ] Executar `NavMesh bake` com agentes distintos se necessário (humano comum `r = 0,42 m` vs. Mamute/Tanque `r = 1,6 m`).

### Camadas de colisão, câmera e telemetria de playtest
- [ ] Configurar layers Unity explícitas: `Ground`, `ElevatedFlank`, `InvisibleWall` (`X = -18/+18`), `LoSBlocker` (`R1/R2`), `Hero`, `Enemy`, `BuildSlot`, `EnemyTower`, `AllyTower`, `Projectile`.
- [ ] Configurar câmera elevada em **`52°`**, distância **`18 m`**, **`FOV 40°`**, validando leitura do alcance **`11 m`** do Grey (`78%` da estrada) e **`+1,5 m`** no flanco elevado.
- [ ] Medir em playtest real: travessia `Portão Zero → T1/T2/T3/Boss` (`~9,2 / 19,2 / 26,7 / 28,7 s` para Grey) e duração total solo na meta de **`5–8 min`** com `1–2` recuos táticos.
- [ ] Garantir zero erro no console e nenhuma dependência de arte final Meshy antes da validação do Ticket 10 (*Go/No-Go*).
