# Spec — Protótipo Greybox de 2 Semanas (CHRONO COALITION)

Status: ready-for-agent
Data: 2026-12-21

## Declaração do Problema

Antes de investir semanas em arte 3D final (Meshy), múltiplas eras, seis raças completas, multiplayer cooperativo ou modo versus, precisamos responder uma única pergunta de design jogando: **o loop central de hero offense em cabo de guerra — avançar pelo corredor, derrubar torres geradoras, escolher 1 de 3 poderes roguelike, voltar pela Âncora Temporal para equipar armas e tentar avançar mais fundo sob risco de ser empurrado até a base — é divertido sozinho?**

Sem um protótipo enxuto e jogável, qualquer investimento de conteúdo carrega o risco de construir muito sobre um loop que ainda não foi validado.

## Solução

Construir um protótipo greybox 3D (Unity 6.7 LTS URP) jogável solo em uma única cena representando um corredor da **Era Primitiva**:

- **Herói jogável inicial:** **Grey simplificado para solo** — mantém a identidade visual e mecânica de controlador ranged (flutua, *Pulso Psíquico* com dano viável solo + empurrão/lentidão, e habilidade *Onda de Repulsão* com recarga para abrir espaço quando cercado).
- **Esquema de controle:** movimentação **WASD** (ou setas) com **auto-ataque estilo Archero** no inimigo ou torre mais próxima dentro do alcance.
- **Inimigos humanos da Era Primitiva (greybox):** duas variantes bem distintas por silhueta e cor — **Homem de Clava** (corpo a corpo) e **Atirador de Estilingue** (projétil à distância). Ambos derrubam **Fragmentos** coletáveis ao morrer.
- **Torres geradoras no corredor:** **1 único prefab/módulo de Torre Geradora (Grande Fogueira)** instanciado em **3 posições** ao longo do corredor, escaladas por configuração (vida, cadência e composição da onda) via dados editáveis (`ScriptableObject`). Derrubar uma torre interrompe o spawn daquela posição, empurra a linha de frente a favor do jogador e abre o draft de poderes.
- **Draft roguelike 1-de-3:** ao derrubar cada torre geradora, o jogo pausa e exibe 3 poderes distintos sorteados de um pool de 6–9 poderes locais da run. Escolher 1 modifica imediatamente o combate do herói. Todos os poderes locais são desfeitos ao retornar pela Âncora Temporal.
- **Retorno pela Âncora Temporal e equipamento persistente:** o jogador pode recuar voluntariamente na base/botão de retorno, morrer ou vencer as 3 torres; ao voltar pela Âncora, mantém **Fragmentos** e **armas/upgrades** (2 armas distintas — *Luva de Pulso* inicial e *Lança Neural* perfurante — com 1 nível de melhoria cada), enquanto os poderes da run são zerados para a próxima ofensiva.
- **Construção colocável destrutível:** 1 torre aliada da coalizão (**Torre de Estase**), posicionável pelo corredor gastando Fragmentos, que reduz a velocidade dos humanos próximos e pode ser atacada e destruída durante um contra-ataque humano.
- **HUD e telemetria mínima:** vida do herói e da base, barra de cabo de guerra no topo, Fragmentos, arma equipada, cooldown da *Onda de Repulsão*, contagem de torres restantes e resumo ao fim da run (duração, torres derrubadas, Fragmentos coletados, causa do fim).

## Histórias de Usuário

1. Como jogador solo, quero abrir a cena greybox do protótipo e clicar em Play sem erros no console, para testar imediatamente o ambiente de jogo.
2. Como jogador, quero movimentar o Grey pelo corredor com WASD em uma câmera 3D elevada e legível, para enxergar claramente o herói, a horda e as torres.
3. Como jogador, quero que o Grey ataque automaticamente o alvo hostil mais próximo ao alcance (*Pulso Psíquico* com empurrão leve), para focar no posicionamento e na leitura do cabo de guerra.
4. Como jogador, quero disparar a *Onda de Repulsão* em área ao redor do herói e enxergar seu cooldown, para escapar quando humanos corpo a corpo me cercarem.
5. Como jogador, quero enfrentar Homens de Clava que perseguem o herói ou avançam em direção à base/construções, para sentir pressão física constante no corredor.
6. Como jogador, quero enfrentar Atiradores de Estilingue que atacam à distância, para precisar desviar de projéteis e escolher alvos prioritários.
7. Como jogador, quero coletar Fragmentos deixados por humanos derrotados, para acumular recurso dentro da run e entre ofensivas.
8. Como jogador, quero que 3 instâncias da Grande Fogueira gerem ondas humanas em ritmo crescente conforme a posição no corredor, para sentir escalonamento real de perigo.
9. Como jogador, quero destruir cada Grande Fogueira causando dano com meus ataques, para interromper permanentemente o spawn daquela posição e avançar a fronteira.
10. Como jogador, quero que a horda humana continue avançando em direção às minhas construções e à minha base se eu não segurar a linha, para sentir o risco real de ser empurrado de volta.
11. Como jogador, quero perder a ofensiva caso o HP da base da coalizão ou o HP do herói chegue a zero, para que avançar demais tenha consequência clara.
12. Como jogador, quero que o jogo pause ao derrubar uma Grande Fogueira e ofereça 3 poderes distintos sorteados de um pool de 6–9 opções, para experimentar builds diferentes a cada tentativa.
13. Como jogador, quero escolher 1 dos 3 poderes e sentir imediatamente seu efeito no combate (dano, cadência, empurrão, alcance, múltiplos projéteis, lentidão, cura por abate ou área da Onda de Repulsão), para validar o prazer do loop roguelike.
14. Como jogador, quero retornar pela Âncora Temporal (voluntariamente, ao morrer ou ao derrubar a 3ª torre) preservando meus Fragmentos e meu equipamento comprado, para sentir progressão persistente entre ofensivas.
15. Como jogador, quero que os poderes locais escolhidos no draft desapareçam ao retornar pela Âncora Temporal, para manter cada ofensiva renovável e distinta.
16. Como jogador, quero comprar e equipar uma 2ª arma (*Lança Neural* perfurante) e aplicar 1 nível de melhoria em cada arma usando Fragmentos na base entre ofensivas, para sentir recompensa por arriscar e recuar na hora certa.
17. Como jogador, quero gastar Fragmentos durante a ofensiva para posicionar uma *Torre de Estase* no corredor, para desacelerar humanos e segurar território.
18. Como jogador, quero ver humanos destruindo minha *Torre de Estase* se eu deixá-la desprotegida, para que construir exija manutenção da linha de frente.
19. Como jogador, quero acompanhar em uma HUD limpa o HP do herói, o HP da base, a barra de cabo de guerra, os Fragmentos, a arma equipada e as torres restantes, para tomar decisões rápidas de avançar ou recuar.
20. Como jogador, quero ver um resumo objetivo ao fim da ofensiva (duração, torres derrubadas, humanos derrotados, Fragmentos obtidos, causa do fim), para avaliar cada run e registrar feedback no playtest.
21. Como desenvolvedor/auditor, quero rodar um build Windows Standalone (Mono) fora do Editor, para que Felipe e Pablo consigam fazer playtest sem depender do Unity Editor aberto.
22. Como desenvolvedor/auditor, quero que a lógica central de combate, ondas, draft, economia e cabo de guerra esteja isolada da engine e coberta por testes EditMode, para ajustar equilíbrio e evoluir para co-op no futuro sem quebrar regras básicas.

## Decisões de Implementação

- **Engine e estrutura de repositório:** Unity 6.7 LTS (`6000.7.1f1`), template **Universal 3D (URP)**, projeto posicionado na **raiz do repositório** (`Assets/`, `Packages/`, `ProjectSettings/` ao lado de `docs/` e `.agents/`), backend Windows **Mono** (IL2CPP adiado até haver necessidade e toolchain C++ local).
- **Automação/MCP:** sem MCP de terceiros nesta etapa; uso do **Unity CLI oficial** via shell com o pacote **Unity Pipeline** instalado no projeto. Reavaliação de `unity mcp configure antigravity` apenas na Semana 2 se manipulação visual de cenas virar gargalo.
- **Arquitetura em 3 módulos (assemblies separados):**
  - **`ChronoCoalition.Core` (C# puro, sem dependência de engine):** concentra as regras determinísticas de domínio e contratos públicos, facilitando testes rápidos em EditMode e futura migração para multiplayer sem reescrever lógica:
    - `HealthModel`: controle de HP atual/máximo, aplicação de dano, cura, clamping, estado de morte e eventos de mudança/morte.
    - `WaveDirector`: agendamento de ondas por torre ativa, escalonamento por posição/torre derrubada e cadência de spawn sem acoplamento a relógio da engine.
    - `DraftSystem`: pool configurável de 6–9 poderes locais da run, sorteio de exatamente 3 opções distintas sem repetição na mesma oferta e composição de modificadores sobre atributos do herói.
    - `RunEconomy` e `LoadoutState`: saldo de Fragmentos, compra/upgrade persistente entre ofensivas (*Luva de Pulso* inicial e *Lança Neural* comprável, com 1 nível de melhoria cada) e regra explícita de reset apenas dos poderes locais ao retornar pela Âncora Temporal.
    - `TugOfWarState`: cálculo do avanço/recuo da linha de frente a partir das torres vivas/derrubadas e da ameaça mais próxima da base, além das condições de vitória e derrota.
  - **`ChronoCoalition.Runtime` (adaptadores Unity finos):** `MonoBehaviour`s finos de cena greybox (movimento/input do herói, câmera, agentes inimigos, torre geradora Fogueira, base da coalizão, Torre de Estase colocável, HUD e resumo da run) alimentados por configurações em `ScriptableObject` (curva das 3 torres, stats de inimigos, pool de poderes, catálogo de armas). Input e câmera permanecem desacoplados do estado de domínio.
  - **`ChronoCoalition.Tests.EditMode`:** testes automatizados exercitando apenas as interfaces públicas de `ChronoCoalition.Core`.
- **Respeito ao vocabulário do projeto:** todos os termos de domínio (Âncora Temporal, Fragmentos, Grande Fogueira, Torre de Estase, Pulso Psíquico, Onda de Repulsão, Luva de Pulso, Lança Neural) permanecem em PT-BR e consistentes com o design pack.
- **Curva de calibração alvo:** partida completa entre **5 e 8 minutos** em playtest solo, incentivando ao menos uma decisão real de recuar/equipar ou arriscar mais uma torre.

## Decisões de Teste

- **O que é um bom teste:** verifica comportamento observável pela interface pública (entrada → estado resultante / evento emitido), nunca detalhes internos privados ou acoplamento a `MonoBehaviour`/física.
- **Costuras testadas em EditMode (`ChronoCoalition.Core`):**
  - `HealthModel`: dano letal, clamping em zero, cura limitada ao máximo, disparo único do evento de morte.
  - `WaveDirector`: geração respeitando intervalo, interrupção imediata ao desativar torre e escalonamento conforme índice da torre/ondas.
  - `DraftSystem`: sorteio sempre retorna 3 opções distintas quando o pool tem >= 3, recusa índices inválidos, aplica e reseta modificadores corretamente na volta pela Âncora.
  - `RunEconomy` / `LoadoutState`: saldo impede compra insuficiente, desbloqueio/upgrade de arma persiste ao resetar a run, poderes locais limpam no reset.
  - `TugOfWarState`: transição de fronteira, derrota quando base ou herói zera, vitória quando todas as 3 torres caem.
- **Sensação, equilíbrio e diversão:** validados exclusivamente por **playtest humano** (Felipe e Pablo no build Windows Standalone), não por testes unitários.
- **Arte e precedência:** não há testes prévios no repositório; este protótipo inaugura o padrão EditMode executável via `unity test`.

## Fora de Escopo

- Outras 5 raças jogáveis (Reptiliano, Arcturiano, Anunaki, Mantis, Nórdico).
- Naves de sabotagem/suporte e habilidades definitivas complexas (ex.: Abdução física).
- Co-op online ou local, Netcode, matchmaking e modo versus Enfo.
- 10 eras do mapa completo ou uma 2ª era jogável (somente Era Primitiva greybox).
- Modelos 3D finais do Meshy, texturas finais, animações finais, VFX elaborados e áudio/dublagem final.
- Skins cosméticas, loja com dinheiro real, anúncios, analytics externo ou backend.
- Campanha 2 (Humano 2.0 → 5.0) e epílogos por raça.
- Mira manual no mouse (pode vir como opção pós-protótipo).
- Configuração de MCP de terceiros ou `unity mcp` na Semana 1.

## Notas Adicionais

- **Critério Go/No-Go pós-playtest (Ticket 10):** registrar decisão em ADR e handoff em `docs/adr/` e `docs/handoffs/` respondendo objetivamente: continuar para vertical slice (arte Meshy + 2ª era + 2ª raça), ajustar o loop/equilíbrio, ou pivotar antes de escalar produção.
- **Arte em paralelo:** a geração de conceitos e a Bíblia PDF v1 em `docs/arte/` e `docs/chrono-coalition-biblia-v1.pdf` correm em paralelo sem bloquear os tickets de código e aguardam auditoria do Brainiac antes de entrar no repositório Git.
