# AGENTS.md — CHRONO COALITION (`C:\AlienOffense`)

Contexto do projeto e regras gerais: ver `docs/design-pack/briefing-antigravity.md`.
Estrutura documental: `docs/design-pack/` (design base), `docs/specs/`, `docs/tickets/`, `docs/adr/`, `docs/handoffs/`, `docs/agents/`.

## Agent skills

Skills locais em `.agents/skills/` (Tier A adaptado de github.com/mattpocock/skills, commit fixo — ver `docs/agents/skills-manifest.md`). Carregar a skill pelo caminho do arquivo quando a tarefa casar com ela:

- Decisão/design em aberto → `grilling`; fechando design com registro → `grill-with-docs` + `domain-modeling` (glossário em `GLOSSARY.md`, ADRs em `docs/adr/`, tudo em PT-BR).
- Decisão que depende de outra pessoa → `to-questionnaire`.
- Conversa fechada virando documento → `to-spec` (salva em `docs/specs/`).
- Spec/planos virando trabalho → `to-tickets` (um arquivo por ticket em `docs/tickets/`, dependências explícitas).
- Implementar lógica testável → `tdd` nas costuras combinadas (Unity EditMode para lógica pura; sensação/diversão é playtest).
- Bug difícil ou regressão de performance → `diagnosing-bugs` (redigir segredos sempre).
- Revisar diff antes de commit → `code-review` em dois eixos: padrões e fidelidade à spec.
- Pergunta de design que só jogando responde → `prototype` (cena greybox descartável em `Assets/Prototypes/`).
- Passagem entre agentes/sessões → `handoff` em `docs/handoffs/`.
- Vocabulário de arquitetura/módulos → `codebase-design` (referência, não sessão).

### Regras que valem acima de qualquer skill
1. **Nada de commit, push, publicação em tracker, gasto ou envio externo sem aprovação explícita do Felipe.** Skill nenhuma autoriza isso.
2. Nunca ler, copiar ou expor `.env`, chaves, senhas, certificados ou qualquer segredo. Em diagnóstico, redigir antes de mostrar.
3. Entrevista, glossário, ADRs, specs e tickets em PT-BR, salvo pedido contrário.
4. Economia de cota: rodadas enxutas, subagente paralelo só quando o ganho justificar; modelo do Antigravity é o que o Felipe escolher para o projeto (padrão: Orchestrator Neon High).
5. Referências a outros jogos são inspiração de mecânica: nada de nome, personagem, arte, texto ou asset de terceiros no repo.
6. Atualização das skills é manual: baixar o commit novo, revisar o diff com o Brainiac e só então substituir. Sem auto-update e sem instalador.
