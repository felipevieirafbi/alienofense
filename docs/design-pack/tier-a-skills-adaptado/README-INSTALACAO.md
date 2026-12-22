# Tier A adaptado — mattpocock/skills para o repo do jogo

Pacote pronto para instalar **quando o repositório do jogo existir** (decisão do Felipe em 21/12/2026). Avaliação completa em `../avaliacao-mattpocock-skills.md`.

## O que tem aqui
- `.agents/skills/` — 12 skills (11 do Tier A + `codebase-design`, dependência do `tdd`), copiadas do commit fixo e adaptadas ao nosso fluxo.
- `AGENTS-snippet.md` — seção para mesclar no `AGENTS.md` da raiz do repo do jogo.
- `MANIFEST.md` — origem, commit, adaptações feitas e checksums.
- `LICENSE-mattpocock-skills.txt` — licença MIT original, manter no repo.

## Instalação (quando o repo existir)
1. Copiar a pasta `.agents/` deste pacote para a raiz do repo do jogo.
2. Mesclar o conteúdo de `AGENTS-snippet.md` no `AGENTS.md` da raiz (criar se não existir; nunca sobrescrever sem ler o que já está lá).
3. Copiar `MANIFEST.md` para `docs/agents/skills-manifest.md` e `LICENSE-mattpocock-skills.txt` para `docs/agents/`.
4. Criar as pastas `docs/specs/`, `docs/tickets/`, `docs/handoffs/` e `docs/adr/` (podem nascer vazias, com `.gitkeep` se o repo usar).
5. Abrir o repo no Antigravity e testar uma skill de baixo risco primeiro — sugestão: `grill-with-docs` na sessão de fechamento do MVP, conferindo se ele lê `.agents/skills/`, entrevista em PT-BR e gera `GLOSSARY.md`/ADR sem commitar nada.
6. Só depois do teste aprovado pelo Felipe: commit inicial das skills, feito por quem ele aprovar.

## O que foi adaptado (resumo)
- Sem "Skill tool" nem `/setup-matt-pocock-skills`: skills se referenciam por caminho em `.agents/skills/` e a configuração mora no `AGENTS.md`.
- `to-spec`/`to-tickets` salvam em Markdown local (`docs/specs/`, `docs/tickets/`); publicar em tracker externo só com aprovação do Felipe.
- `handoff` salva em `docs/handoffs/` do repo, não em pasta temporária.
- `code-review` roda em dois passes separados, com subagentes só se disponíveis e couber na cota; revisão não commita.
- `prototype` vira cena greybox descartável na Unity; `tdd` ganhou a regra de costuras Unity (EditMode para lógica, playtest para sensação).
- `grill-with-docs` entrevista e documenta em PT-BR, sem commit/publicação automática.

## Atualização futura
Manual e com diff revisado: baixar o repositório upstream, comparar o commit novo com o fixo do `MANIFEST.md`, reaplicar as adaptações e só então substituir. Sem plugin com auto-update e sem `npx skills`.
