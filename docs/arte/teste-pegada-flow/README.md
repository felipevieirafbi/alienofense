# Teste Preliminar de Pegada — Google Flow (`gflow-cli` · `nano3`)

**Data:** 22/12/2026 (manhã)  
**Autorização:** pedido direto do Felipe antes de prosseguir para novos sprints via alternativa.  
**Regra permanente registrada:** usar sempre o modelo de imagem mais avançado disponível, com **Nano Banana 3** como padrão (modelo inferior apenas como rascunho descartável, nunca em arte de produção).

---

## 1. Parâmetros e Resultado Técnico Confirmado

| Campo | Valor confirmado |
|---|---|
| **Ferramenta / Provider** | MCP `gflow-cli` (`gflow_generate_image`), `provider: "flow"` |
| **Modelo pedido / confirmado** | **`nano3`** (*Nano Banana 3* / `BELUGA_THINKING_MED`) |
| **Rota e janela** | `route: "ui"` · `visibility: "headed"` · `retried: false` · duração **`1m07s`** |
| **Proporção / Quantidade** | `16:9` · `count: 1` |
| **Créditos antes → depois** | **`25.050 → 25.050` (0 créditos Flow/Veo gastos)** |
| **Resolução gerada (Flow)** | **`2720 × 1530 px`** *(4× mais pixels que os `1344 × 756 px` do nativo)* |
| **Referência usada** | [`01-turnaround-regua.png`](../personagens/reptiliano/aprovados/01-turnaround-regua.png) |
| **Prancha-alvo p/ comparação A/B** | [`05a-movimento-locomocao.png`](../personagens/reptiliano/aprovados/05a-movimento-locomocao.png) |
| **Arquivos gerados neste teste** | [`reptiliano-05a-flow-nano3.png`](reptiliano-05a-flow-nano3.png) · [`comparativo-nativo-vs-flow-nano3.png`](comparativo-nativo-vs-flow-nano3.png) |

*(Não foram registrados e-mail pessoal nem IDs/títulos de projetos não relacionados ao jogo neste documento.)*

---

## 2. Prompt Exato Usado

```text
Using the exact character design from the reference turnaround sheet, generate ONE 16:9 widescreen 2x2 locomotion animation sheet on a flat light cool-grey background #E8EEF5 with subtle clean thin panel dividers. Draw the Reptiliano warrior LARGE and consistent across all four panels (~80% panel height), preserving every exact detail: emerald-green golden-sheen scales #2FA84F, asymmetric spiked bone-and-obsidian LEFT shoulder pauldron, RIGHT shoulder torn crimson-rust half-cape, single thick ridged tail per pose, dorsal spine crest, blazing #FFB02E amber energy claws, and the luminous #FFB02E amber-orange TRIANGLE pointing STRICTLY UP dead-center on his chestplate. Exact 4 panels: Top-Left Idle (heavy planted stance sharpening his glowing amber energy claws together with sparks), Top-Right Heavy Walk (forceful armored stride forward cracking dust ripples under his feet), Bottom-Left Charging Run (aggressive forward-leaning sprint with tail and crimson cape streaming back), Bottom-Right Armored Dash (explosive low bull-rush burst with glowing #FFB02E motion trail and kicked-up dust clouds). Stylized painterly MOBA concept art matching the exact linework, shading, and palette of the reference sheet. Strictly ZERO text, ZERO labels, ZERO numbers, ZERO watermarks.
```

---

## 3. Autoavaliação Honesta — Nativo vs. Flow (`nano3`)

| Critério | Nota | Observação técnica lado a lado ([comparativo](comparativo-nativo-vs-flow-nano3.png)) |
|---|---|---|
| **Identidade e anatomia** | **9 / 10** | Rosto, crista dorsal, armadura tribal, garras e cauda única são **100% fiéis** ao turnaround `01` em todos os 4 quadros. *Ressalva menor:* no quadro **inferior esquerdo (Corrida)**, ao correr para a direita, a ombreira grande de espinhos do ombro esquerdo ficou omitida/não visível atrás do peitoral (nos outros 3 quadros — Idle, Andar e Dash — a assimetria ombreira esquerda + capa direita está impecável). Na versão nativa, os 4 quadros correm para a esquerda expondo sempre a ombreira esquerda em primeiro plano. |
| **Gema da raça** | **10 / 10** | Triângulo âmbar **`#FFB02E` apontando para CIMA** presente, reto, luminoso e centralizado no peitoral nos **4/4 quadros**, idêntico ao nativo e à Logo v3. |
| **Traço e linha** | **10 / 10** | Mesma espessura e estilo MOBA pintado/estilizado do `image-generator` nativo — **mais nítido** em zoom graças à saída nativa **`2720 × 1530 px`**. |
| **Paleta e iluminação** | **10 / 10** | Escamas `#2FA84F`, brilho âmbar `#FFB02E`, obsidiana `#1A1E26`, capa `#7A2420` e fundo `#E8EEF5` casam **perfeitamente** com o resto do pacote do Reptiliano. |
| **Textura e acabamento** | **10 / 10** | Escamas, rachaduras, relevos geométricos da armadura, garras e rasgos da capa ficaram **até mais definidos** que na prancha `1344 × 756` do nativo. |
| **Zero texto de IA / artefatos** | **10 / 10** | Zero texto, zero rótulo, zero número, zero marca d'água e zero barra de UI. |

---

## 4. Veredito Técnico e Trade-offs

- **Veredito:** **DEU BOM (aprovável como Camada 2 oficial)** — mesma pegada visual do Antigravity nativo, **0 créditos Flow gastos** e **4× mais resolução (`2720×1530`)**.
- **Trade-offs reais observados:**
  1. **Velocidade e paralelismo:** levou **`1m07s` por imagem** em modo **`ui`/`headed`** (abre janela visível do Chrome para gerar) e deve rodar **1 por vez (sequencial)** — bem mais lento que lotes paralelos de 4–5 do nativo, porém perfeito para não parar a produção durante janelas de `RESOURCE_EXHAUSTED`.
  2. **Detalhe de câmera/assimetria:** como qualquer modelo `nano3`, quando a pose gira para o lado oposto da referência, pode omitir um acessório assimétrico (ex.: ombreira no quadro inferior esquerdo) — exige auditoria visual via `read_file` prancha a prancha, exatamente como já fazemos no nativo.
  3. **Nenhum erro de autenticação:** gerou direto na primeira tentativa (sem precisar de `gflow auth login` adicional agora).

---

## 5. Estado da Fila
- **Nenhuma geração adicional foi disparada.**
- Timer automático da cota nativa do Sprint 3 (`task-977`, `~08:35 -03:00`) segue intacto.
- Sprints enfileirados permanecem preservados aguardando o veredito de **Felipe e Brainiac**.
