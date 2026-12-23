Shader "ChronoCoalition/PortalVortex"
{
    Properties
    {
        _CoreColor ("Core Color", Color) = (0.85, 0.99, 1.0, 1.0)
        _MidColor ("Mid Color", Color) = (0.0, 0.83, 1.0, 1.0)
        _DeepColor ("Deep Sapphire Color", Color) = (0.11, 0.44, 1.0, 1.0)
        _RimColor ("Rim Color", Color) = (0.17, 0.91, 0.78, 1.0)
        _SwirlSpeed ("Swirl Speed", Float) = 1.65
        _Alpha ("Alpha", Range(0.0, 1.0)) = 0.88
        _IsHalfEllipse ("Half Ellipse Mode", Float) = 0.0
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "IgnoreProjector" = "True"
        }
        LOD 150

        Pass
        {
            Name "UniversalForward"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag

            #pragma multi_compile_fog
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _CoreColor;
                half4 _MidColor;
                half4 _DeepColor;
                half4 _RimColor;
                float _SwirlSpeed;
                half _Alpha;
                float _IsHalfEllipse;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            float Hash21(float2 p)
            {
                p = frac(p * float2(127.1, 311.7));
                p += dot(p, p + 34.23);
                return frac(p.x * p.y);
            }

            float ValueNoise2D(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float a = Hash21(i);
                float b = Hash21(i + float2(1.0, 0.0));
                float c = Hash21(i + float2(0.0, 1.0));
                float d = Hash21(i + float2(1.0, 1.0));
                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);

                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);

                float2 uv = input.uv;
                float t = _Time.y * _SwirlSpeed;
                half halfMode = (half)step(0.5, _IsHalfEllipse);

                // ===========================================================
                // MODE A: Circular Temporal Anchor Vortex (#00D4FF / #1D6FFF / #D8FDFF)
                // ===========================================================
                float2 pCircle = (uv - 0.5) * 2.0;
                float rCircle = length(pCircle);
                float angCircle = atan2(pCircle.y, pCircle.x);

                float swirlC1 = sin(angCircle * 3.0 - rCircle * 7.8 + t * 1.45);
                float swirlC2 = sin(angCircle * 5.0 + rCircle * 5.4 - t * 1.05 + 1.3);
                float swirlC3 = sin(angCircle * 2.0 - rCircle * 11.2 + t * 2.05);

                float2 noiseUvC = float2(angCircle * 1.15 + rCircle * 2.6 - t * 0.42, rCircle * 3.8 - t * 0.65);
                float plasmaC = ValueNoise2D(noiseUvC) * 0.60 + ValueNoise2D(noiseUvC * 2.2 + float2(3.7, 7.1)) * 0.40;

                float armContrastC = saturate(0.28 + swirlC1 * 0.34 + swirlC2 * 0.22 + swirlC3 * 0.16 + (plasmaC - 0.5) * 0.48);
                float crispArmsC = smoothstep(0.30, 0.86, armContrastC);

                float rimDeltaC = (rCircle - 0.89) / 0.085;
                float rimBandC = exp(-(rimDeltaC * rimDeltaC)) * smoothstep(0.74, 0.82, rCircle);
                float coreGlowC = pow(max(saturate(1.0 - rCircle * 1.12), 1e-4), 1.9);

                // Crisp sapphire-to-cyan-to-ice spiral palette (zero milky flat disc)
                half3 sapphire = _DeepColor.rgb;
                half3 cyanBright = half3(0.0h, 0.72h, 0.98h);
                half3 cyanMix = lerp(cyanBright, _MidColor.rgb, 0.35h);
                half3 iceHighlight = _CoreColor.rgb;

                half3 colCircle = lerp(sapphire * 0.72h, cyanMix, (half)saturate(crispArmsC * 0.88 + rimBandC * 0.78));
                colCircle = lerp(colCircle, iceHighlight, (half)saturate(coreGlowC * 0.52 + rimBandC * 0.42 + crispArmsC * coreGlowC * 0.35));
                half3 hdrCircle = colCircle * (half)min(0.84 + coreGlowC * 0.36 + rimBandC * 0.52 + crispArmsC * 0.22, 1.32);

                // Translucent jewel center (0.24..0.48) with crisp saturated outer ring (0.78..0.94)
                half centerAlphaC = (half)(0.24 + crispArmsC * 0.16 + coreGlowC * 0.08);
                half ringAlphaC = (half)(rimBandC * 0.94);
                half alphaMaskC = (half)(1.0 - smoothstep(0.955, 0.995, rCircle));
                half finalAlphaC = saturate(max(centerAlphaC, ringAlphaC) * alphaMaskC * _Alpha);

                // ===========================================================
                // MODE B: Half-Ellipse Gate Zero (03b: clear open center, glowing rim!)
                // ===========================================================
                float2 pArch = float2((uv.x - 0.5) * 2.0, uv.y);
                float rArch = length(pArch);
                float angArch = atan2(pArch.y, pArch.x);

                // Narrow glowing wisps hugging ONLY the inner arch contour (rEdge in [0.85, 0.995])
                float archBandCore = smoothstep(0.85, 0.925, rArch) * (1.0 - smoothstep(0.965, 0.995, rArch));
                float archRimDelta = (rArch - 0.935) / 0.042;
                float archRimGlow = exp(-(archRimDelta * archRimDelta)) * smoothstep(0.84, 0.89, rArch);

                float archSwirlA = sin(angArch * 6.0 - rArch * 18.0 + t * 1.9);
                float archSwirlB = sin(angArch * 10.0 + rArch * 14.0 - t * 1.35 + 1.8);
                float archNoise = ValueNoise2D(float2(angArch * 3.2 - t * 0.55, rArch * 7.5 - t * 0.42));
                float rimFilaments = smoothstep(0.28, 0.82, 0.45 + archSwirlA * 0.30 + archSwirlB * 0.22 + (archNoise - 0.5) * 0.42);

                // Crystal-clear open center veil (0.012..0.025) so winding trail/meadow/river read clearly through the arch
                float veilWave = sin(angArch * 4.0 + rArch * 9.0 - t * 1.1) * 0.5 + 0.5;
                float innerVeil = (0.012 + veilWave * 0.008 + archNoise * 0.007) * smoothstep(0.995, 0.80, rArch);

                // Discreet low threshold mist hugging bottom edge (uv.y < 0.08)
                float baseMistNoise = ValueNoise2D(float2(uv.x * 7.5 + t * 0.35, uv.y * 12.0 - t * 0.9));
                float baseMist = (1.0 - smoothstep(0.0, 0.08, uv.y))
                               * saturate(1.0 - abs(uv.x - 0.5) * 1.92)
                               * (0.45 + 0.55 * baseMistNoise)
                               * smoothstep(0.995, 0.86, rArch);

                half3 tealVibrant = half3(0.078h, 0.847h, 0.627h); // #14D8A0
                half3 tealIce = half3(0.345h, 1.0h, 0.878h);       // #58FFE0
                half3 colArch = lerp(tealVibrant, tealIce, (half)saturate(rimFilaments * 0.65 + archRimGlow * 0.55 + baseMist * 0.35));
                half3 hdrArch = colArch * (half)(0.90 + archRimGlow * 0.48 + rimFilaments * archBandCore * 0.22);

                // Clip cleanly to 0 beyond rArch > 0.995 and below threshold
                float archHardClip = (1.0 - smoothstep(0.96, 0.995, rArch)) * smoothstep(-0.01, 0.03, uv.y);
                float edgeEnergyAlpha = saturate(archBandCore * (0.42 + rimFilaments * 0.52) + archRimGlow * 0.68);
                float archAlphaRaw = saturate(max(innerVeil, max(edgeEnergyAlpha * _Alpha, baseMist * 0.22 * _Alpha)));
                half finalAlphaA = (half)(archAlphaRaw * archHardClip);

                half3 hdrCol = lerp(hdrCircle, hdrArch, halfMode);
                half finalAlpha = lerp(finalAlphaC, finalAlphaA, halfMode);

                hdrCol = BlendDistanceFog(hdrCol, input.positionCS);
                return half4(hdrCol, finalAlpha);
            }
            ENDHLSL
        }
    }

    FallBack Off
}
