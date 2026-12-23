---
name: meshy-hero-pipeline
description: Pipeline seguro para gerar, aprovar, baixar e importar modelos 3D do Meshy (heróis, torres, inimigos, props) no Unity 6.7 URP seguindo a Bíblia v3.4. Usar sempre que planejar ou executar geração/importação 3D via Meshy.
---

# Pipeline 3D Meshy → Unity 6.7 URP (`CHRONO COALITION`)

## Regras invioláveis
1. **Orçamento e aprovação peça a peça:** NUNCA chamar ferramentas pagas do Meshy (`text_to_3d_preview`, `text_to_3d_refine`, `image_to_3d`, `texture_model`, `remesh_model`, `rig_model`, `animate_model`, `text_to_motion`, `image_to_relief`, `text_to_image`, `image_to_image`) sem antes:
   - Consultar `get_balance` e `get_account` (leitura gratuita).
   - Apresentar ao **Felipe** a lista peça por peça com custo em créditos, modelo escolhido e referência da Bíblia v3.4.
   - Receber aprovação explícita do Felipe para aquela peça/lote.
2. **Expiração de 3 dias na API do Meshy (REGRA CRÍTICA):** assets gerados via API do Meshy são apagados dos servidores em **3 dias**. Sempre baixar o `.fbx` (e texturas PBR se aplicável) para dentro do projeto (`Assets/Art/Models/<categoria>/<nome>/`) **na mesma sessão** em que foi gerado. Nunca deixar só a URL remota.
3. **Bíblia v3.4 e gemas travadas:** validar silhueta, paleta e **gema racial oficial** (formato + cor em `12h → 10h`) contra `docs/design-pack/gemas-das-seis-racas.md` e `docs/arte/personagens/<raca>/`. Nunca alterar forma ou cor da gema em skins.
4. **Git LFS obrigatório:** confirmar `*.fbx`, `*.glb`, `*.png` rastreados pelo Git LFS em `.gitattributes` antes de adicionar binários novos. Nunca commitar ou dar push sem ordem do Felipe.

## Checklist de importação no Unity 6.7
- **Escala e collider (`1 u = 1 m`):** conferir contra `Assets/Scripts/Core/MapCatalog.cs` e `BiblePalette.cs` (Grey `1,45 m / r=0,45`, Reptiliano `2,25 m / r=0,72`, Arcturiano `2,00 m / r=0,50`, Anunaki `2,55 m / r=0,85`, Mantis `1,75 m / r=0,50`, Nórdico `1,95 m / r=0,48`).
- **Rigging / Animação:** usar `Humanoid` apenas se os ossos passarem validação; caso contrário `Generic`. Verificar `Stand on Ground` e pés sem afundar no chão.
- **Materiais URP:** converter/mapear para `Universal Render Pipeline/Lit`, limitar texturas mobile (`512–1024 px` herói/props, `maxTextureSize` ajustado por plataforma Android/PC) e evitar emissivo alto que estoure no ACES Bloom.
- **Plugin Meshy for Unity vs fallback FBX:** se o plugin Unity apresentar incompatibilidade com `6000.7.1f1`, usar o fallback estável: download direto do `.fbx` via MCP `download_model` para `Assets/Art/Models/` e configuração por script Editor.
- **Validação final:** inspecionar o prefab em cena via `screenshot-review` antes de fechar o portão da peça.
