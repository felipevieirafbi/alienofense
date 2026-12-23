---
name: screenshot-review
description: Auditoria visual rigorosa de screenshots e frames de vídeo da Unity contra a Bíblia v3.4 (logo oficial, 6 gemas, paleta, recortes, enquadramento MOBA, ausência de HUD overlap e texto técnico). Usar em todo portão visual de fase.
---

# Auditoria Visual contra a Bíblia v3.4 (`CHRONO COALITION`)

## Referência máxima
- **Logo oficial única:** `docs/arte/logo-v3/principais/logo-v3-04.png` (anel dourado grosso, Grey no centro, Terra atrás, 6 gemas `12h→10h`). Nunca substituir por `logo-referencia-brainiac.png`, `simbolo-v3-02.png` ou `horizontal-v3-01.png`.
- **6 Gemas travadas (`docs/design-pack/gemas-das-seis-racas.md`):**
  - `12h` Grey: hexágono `#38B6FF`
  - `2h` Reptiliano: triângulo p/ cima `#FFB02E`
  - `4h` Arcturiano: gota `#7FE7DC`
  - `6h` Anunaki: quadrado `#D9A441`
  - `8h` Mantis: oval vertical `#A6E22E`
  - `10h` Nórdico: losango vertical `#8B7CFF`
- **Acessibilidade:** toda gema e estado deve ser legível em **cor E em preto e branco** (forma distinta).

## Protocolo de inspeção (`read_file`)
1. Abrir **todos** os PNGs finais em resolução `high` ou `medium` (nunca aprovar sem ver a imagem real).
2. Extrair frames espaçados do vídeo MP4 (em diretório `scratch/`, nunca dentro do repo) e inspecionar movimento, transições e enquadramento.
3. **Checklist obrigatório por imagem:**
   - Zero shader magenta, textura faltando ou malha invertida.
   - Zero logo cobrindo rosto/arma de herói ou competindo com key art.
   - Zero botão chapado berrante fora do sistema obsidiana + moldura dourada.
   - Zero texto técnico/placeholder vazando na UI (`BiblePalette.*`, `TODO`, `Lorem`, nomes de classe).
   - Zero rótulo 3D sobrepondo gemas, chamas, personagem ou vazando atrás de painéis HUD/bordas da tela.
   - Zero slot (`C1..C8`) ou prop recortando parede/flanco elevado `+1,5 m`.
   - Zero árvore/rocha genérica primitiva ou corte reto artificial de rio/horizonte.
   - Presença MOBA clara do personagem jogável no enquadramento.
4. **Honestidade absoluta:** separar claramente `PASS`, `PASS com ressalva menor` e `FAIL`, listando defeitos reais sem maquiar. Tudo sai como `PROVISÓRIO` até aprovação explícita do Felipe.
