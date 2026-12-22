# Avaliação — github.com/mattpocock/skills
Data: 21/12/2026 · Commit conferido: `6634aff3416b6cd9cc6ac825ab68349096ff35eb` (19/12/2026) · Versão 1.3.2 · Licença MIT

## Veredito
**Sim, vale usar — mas seletivo e adaptado, não instalar o pacote inteiro.**
São 39 skills no repositório (19 de engenharia, 7 de produtividade, 9 em andamento, 3 miscelânea, mais a de setup). O valor para nós não é "mais um agente que coda", e sim disciplina de processo para o Antigravity/Gemini não sair codando desalinhado: entrevistar antes, glossário do domínio, spec, tickets em fatias verticais, TDD, diagnóstico com loop de feedback e revisão em dois eixos. Isso conversa direto com o jeito que Felipe já trabalha: auditoria cruzada Brainiac ⇄ Antigravity, conta conferida, nada enviado sem aprovação.

Quase tudo é Markdown puro. Nos diretórios de skills há só 3 arquivos shell (template de wizard, template de loop de diagnóstico e um bloqueador de git perigoso específico de Claude Code). Mesmo assim: **fixar o commit, copiar manualmente as skills escolhidas e revisar diff antes de atualizar** — nada de plugin com auto-update dentro de fluxo confiável, e nada de rodar instalador `npx skills` sem necessidade.

## Compatibilidade
- O README traz instalação para Claude Code, Codex, Copilot, Gemini CLI (`gemini skills install ... --path skills/engineering` e `skills/productivity`) e outros agentes via `npx skills`.
- O formato é o padrão `.agents/skills/<nome>/SKILL.md`, que é o mesmo caminho que já usamos nas skills do workspace do Antigravity (`.agents/skills/`). Ou seja: dá para colocar as escolhidas no repositório do jogo e o Antigravity enxergar.
- Ressalvas de adaptação: várias skills falam em "Skill tool", invocação por `/nome`, `disable-model-invocation` e subagentes paralelos — conceitos de Claude Code/Codex que não mapeiam 1:1 no Antigravity nem no Brainiac. Funcionam como instrução de processo, mas precisam de teste real no repo do jogo antes de virar regra.
- A skill `setup-matt-pocock-skills` escreve configuração no repo (issue tracker, labels de triagem, onde ficam `GLOSSARY.md` e ADRs, seção em `AGENTS.md`). Rodar uma vez por repositório, com revisão do que ela escreveu.
- A skill `implement` manda commitar ao final e revisar depois. **Adaptar para a nossa regra:** commit/push/publicar spec em tracker só com aprovação do Felipe, como já vale no LicitaChina.

## Shortlist recomendada

### Tier A — instalar/adaptar já no repo do jogo
| Skill | Para quê, no nosso caso |
|---|---|
| `grilling` + `grill-with-docs` + `domain-modeling` | Entrevista por rodadas até fechar a árvore de decisões, gerando glossário (`GLOSSARY.md`) e ADRs. É exatamente a conversa com o amigo e o fechamento do MVP — wave, draft, sinergia, companion precisam virar linguagem única entre Felipe, amigo, Brainiac e Antigravity. |
| `to-questionnaire` | Transformar decisão que depende de outra pessoa em questionário assíncrono. Foi o que fizemos manualmente hoje para o amigo; a skill padroniza. |
| `to-spec` | Virar a conversa fechada em spec sem reentrevistar. Usar para o documento do MVP depois das respostas do amigo. Adaptar: publicar no tracker só com aprovação. |
| `to-tickets` | Quebrar a spec em fatias verticais (tracer bullets) com dependências explícitas. Ideal para o protótipo de 2 semanas: movimento → tiro → wave → draft → companion, cada fatia jogável. |
| `tdd` | Red-green-refactor em costuras combinadas. Na Unity: lógica pura testável (dano, escalonamento de wave, draft/sinergia, economia) em EditMode; sensação de jogo e arte ficam fora de TDD. |
| `diagnosing-bugs` | Loop disciplinado: reproduzir → minimizar → hipótese → instrumentar → corrigir → teste de regressão, com redação de segredos. Serve para bug de Unity e para regressão de performance com muitas unidades na tela. |
| `code-review` | Revisão em dois eixos separados: padrões do repo e fidelidade à spec. É a nossa auditoria cruzada formalizada; rodar no diff antes de qualquer commit aprovado. |
| `handoff` | Documento de passagem entre agentes/sessões sem duplicar o que já está em spec/ADR/commit, com redação de dados sensíveis. Útil Brainiac ⇄ Antigravity ⇄ Gemini. Adaptar destino: nosso workspace, não pasta temporária. |
| `prototype` | Protótipo descartável para responder uma pergunta de design. Adaptar: na Unity é cena greybox descartável, não HTML; a regra "descartável desde o dia 1, sem polimento, capturar a decisão" é a parte valiosa. |

### Tier B — usar quando o projeto crescer
- `wayfinder`: mapear trabalho maior que uma sessão como tickets de decisão. Bom para o versus Enfo como expansão, não para o MVP.
- `improve-codebase-architecture` + `codebase-design`: varredura periódica de arquitetura/módulos profundos. Depois que houver código de verdade.
- `research`: investigação com fontes primárias salva em Markdown citado. O Brainiac já faz isso; padronizar formato pode ajudar.
- `triage`: máquina de estados de issues. Só se o tracker virar o centro do projeto.
- `retro`: melhorar o ambiente do agente após sessão. Útil ocasionalmente, com teto de tokens.
- `teach`, `wait-what`, `writing-for-agents`: produtividade pontual.

### Pular
- Tudo em `skills/in-progress/` (inclusive `software-factory` e `claude-handoff`): não é o conjunto estável.
- `misc/`: `migrate-to-shoehorn` e `scaffold-exercises` são TypeScript/curso, fora do nosso caso; `git-guardrails-claude-code` é específico de Claude Code.
- `implement-spec` (subagentes paralelos implementando a spec inteira) e `wizard` no início: queimam cota do Ultra e tiram controle justamente onde Felipe quer aprovação. Reavaliar depois do protótipo validado.
- `ask-matt`: roteador das próprias skills; desnecessário se a shortlist for nossa.

## Regras de adaptação para o nosso fluxo
1. Fixar commit (`6634aff`) e copiar só o Tier A para `.agents/skills/` do repo do jogo; atualização é manual, com diff revisado pelo Brainiac.
2. Nenhuma skill autoriza commit, push, publicação em tracker, gasto ou envio externo sem aprovação do Felipe — sobrescrever isso no `AGENTS.md` do repo.
3. Glossário e ADRs em português, termos do jogo definidos uma vez e usados por todos.
4. TDD só nas costuras combinadas de lógica; playtest decide sensação/diversão.
5. Teto de tokens: `grilling` em rodadas enxutas, nada de subagente paralelo por padrão; Orchestrator Neon High como já é regra do Felipe no Antigravity.
6. Não instalar no LicitaChina sem teste prévio no repo do jogo — lá o fluxo já está fechado e auditado; skill nova entra primeiro onde o risco é baixo.

## Como isso entra no próximo passo do jogo
1. Respostas do amigo → sessão `grill-with-docs` com Felipe (e amigo, se ele topar) fechando MVP, glossário e 3–5 ADRs (plataforma, monetização, solo/co-op, câmera/controle, fora do MVP).
2. `to-spec` gera a spec do MVP; Felipe aprova.
3. `to-tickets` quebra em fatias do protótipo de 2 semanas.
4. Antigravity implementa fatia a fatia com `tdd` nas costuras de lógica; Brainiac audita com `code-review` em dois eixos antes de commit.
5. Playtest decide continuar, pivotar ou matar — com número, não esperança.
