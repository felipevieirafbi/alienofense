# Briefing para o Antigravity — CHRONO COALITION (repo Alien Offense)
Data: 21/12/2026 · De: Felipe + Brainiac (Muse) · Para: agente do Antigravity neste repositório

## O que estamos construindo
**CHRONO COALITION** — hero offense co-op (jogável solo), mistura de Enfo's Team Survival com Archero/roguelike de draft de poderes. Tagline: "Save Earth From Humans".

- Seis raças alienígenas (Grey controlador, Reptiliano tanque, Arcturiano suporte, Anunaki engenheiro de cerco, Mantis enxame/assassino, Nórdico atirador) voltam no tempo para **conter** a humanidade era por era, antes que ela drene planetas em cascata no futuro. O alienígena é o mocinho; a humanidade é a horda que evolui. Plot twist revelado pelo cenário: o mesmo vale/rio degrada era a era (natureza limpa → rio poluído → ar de capacete).
- Loop: avançar pelo corredor destruindo torres geradoras de ondas humanas; ao derrubar uma torre, escolher 1 de 3 poderes (draft roguelike da partida); voltar, equipar/comprar armas entre ofensivas; avançar mais fundo. Se avançar demais, os humanos empurram o time de volta e podem destruir construções e chegar à base. Cada raça tem armas, torres/construções colocáveis pelo caminho e nave de sabotagem/suporte.
- Eras (mapa completo 10; lançamento enxuto 6): Primitiva, Egito Antigo, Clássica, Medieval, Navegações/pirata, Industrial, Guerras, Atual, Futuro Próximo, Cascata. Cada era com unidades, torre geradora, líder/chefe próprio e uma novidade mecânica.
- Campanha 2 planejada (DLC): Humano 2.0 (armas com IA) → 3.0 (ciborgue) → 4.0 (rede/chip cerebral) → 5.0 (IA-colmeia). Finais por raça: cada raça reintroduz a humanidade ensinando uma lição (curiosidade, honra, escuta, obra, apetite, vigilância); final verdadeiro junta as seis.
- Tom: humor na superfície, mensagem de carona. Mostrar, não pregar. Skins cosméticas generosas (12 por raça desenhadas), sem pay-to-win.

## Documentos de design já prontos (Brainiac entrega/cola conforme necessário)
conceito, lore completa, ficha profunda das 6 raças (atributos, passiva, 4 habilidades, 4 armas, 3 torres, nave, visual, personalidade, 12 skins), mapa das 10 eras com líderes, campanha 2 Humano 2.0–5.0, finais por raça.

## Ferramentas do Felipe
Google AI Ultra 20x (você), Meshy Premium (assets 3D, uso comercial no plano pago), Unity (a confirmar instalação/versão neste PC — Unity Hub detectado rodando), Brainiac/Muse como copiloto e auditor cruzado. Parceiro de projeto: Pablo Diego (sociedade/plataforma/monetização ainda em definição — não assumir).

## O que precisamos costurar agora (nesta ordem)
1. **Ambiente:** confirmar Unity Hub/Editor instalado neste PC, versão LTS recomendada para o projeto, template (3D), e se falta instalar algo (módulos, Git LFS, VS Code/IDE, pacotes). Nada de instalar sem listar antes o que é, tamanho e por quê.
2. **Arquitetura do protótipo de 2 semanas (greybox, sem arte final):** 1 corredor, 1 herói jogável (sugestão: Reptiliano ou Grey), ondas humanas simples, 1 torre geradora destrutível, escolha 1-de-3 poderes ao derrubar, retorno/equipamento básico. Objetivo: validar se avançar/ser empurrado é divertido. Solo primeiro; co-op/versus depois de validar.
3. **Estrutura do repo:** pastas Unity + docs (specs/tickets/adr/handoffs), .gitignore de Unity, Git LFS para binários/assets, convenções de commit. Skills de agente adaptadas (Tier A) serão instaladas em .agents/skills quando o repo estiver pronto — o Brainiac fornece o pacote.
4. **MCP/skills úteis:** avaliar MCP de Unity (controle do Editor por agente) e o que vale instalar agora vs depois; listar opções com custo/risco antes de instalar qualquer coisa.
5. **Plano em tickets pequenos** do protótipo, com critério de aceite jogável por ticket.

## Regras
- PT-BR em docs e conversa.
- Nada de commit/push/publicação/gasto sem aprovação do Felipe.
- Não ler nem expor .env, chaves ou senhas.
- Escopo honesto: protótipo primeiro, 10 eras e campanha 2 são mapa, não MVP.
- Quando discordar do design por custo técnico, dizer com alternativa concreta.

## Primeira resposta esperada do Antigravity
Diagnóstico do ambiente (Unity/versões/ferramentas presentes e faltantes), proposta de arquitetura do protótipo e lista de tickets — para o Felipe aprovar antes de criar o projeto Unity.
