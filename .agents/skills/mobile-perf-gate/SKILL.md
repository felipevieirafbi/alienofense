---
name: mobile-perf-gate
description: Portão de performance mobile-first para Unity 6.7 URP (Android/iOS) com PC como espelho: orçamento de FPS, render scale, sombras, memória, GC alloc e tamanho de build. Usar antes de fechar cada fase ou após adicionar modelos/efeitos.
---

# Portão de Performance Mobile-First (`CHRONO COALITION`)

## Alvos obrigatórios
- **FPS:** `60 FPS` estáveis em cenas de gameplay (`min >= 55 FPS` no espelho PC; orçamento de frame `p95 <= 16,7 ms` em dispositivo alvo médio).
- **URP Mobile (`Assets/Settings/Mobile_RPAsset.asset`):** `renderScale = 0.8`, `MSAA = 1x`, sombras `1024`, distância `45 m`, `1` cascata, `SRP Batcher` ativo e `GPU Instancing` nos materiais repetidos.
- **URP PC (`Assets/Settings/PC_RPAsset.asset`):** espelho de qualidade (`renderScale = 1.0`, `MSAA = 4x`, sombras `2048`, `70 m`, `2` cascatas).
- **UI:** **UI Toolkit é primário** para telas e HUDs novos; evitar `Canvas` uGUI full-screen com `Rebuild` frequente (uGUI apenas world-space).

## Checklist do portão
1. **CPU / Alocações GC:** zero `Find*`, `GetComponent`, `LINQ`, concatenação de strings por frame ou alocação de arrays em `Update`/`LateUpdate`/`FixedUpdate`. Usar `Object Pooling` para inimigos, projéteis e VFX.
2. **Profiling real (sem chutar):** usar `Profile Analyzer` e `Memory Profiler` (e somente cogitar `Burst`/`Jobs` ou `VFX Graph` após profiling provar gargalo!).
3. **Orçamento de arte / texturas:** atlas/sprites compactados (`CompressedHQ` / ASTC no Android), `mipmapEnabled = false` em UI, `maxTextureSize` adequado, zero `Read/Write Enabled` desnecessário.
4. **Tamanho do build:** inspecionar relatório do `BuildPipeline` (e `unity-build-size`) ao adicionar pacotes, modelos Meshy ou áudio; manter assets sob demanda em `Addressables` quando o projeto crescer.
5. **Verificação prática:** rodar smoke build Android APK (`ChronoBuildTools.BuildAndroidSmoke`) e medir FPS limpo fora de captura de vídeo síncrona (`ReadPixels`). Reportar métricas reais (`avg`, `min`, `p95`, `load ms`, tamanho MB) no relatório da fase.
