Shader "ChronoCoalition/StylizedFire"
{
    Properties
    {
        _CoreColor ("Core Color", Color) = (1.0, 0.97, 0.80, 1.0)
        _MidColor ("Mid Color", Color) = (1.0, 0.76, 0.15, 1.0)
        _OuterColor ("Outer Color", Color) = (1.0, 0.36, 0.07, 1.0)
        _TipColor ("Tip Color", Color) = (0.78, 0.13, 0.03, 1.0)
        _ScrollSpeed ("Scroll Speed", Float) = 2.6
        _Intensity ("Intensity", Float) = 1.42
        _Alpha ("Alpha", Range(0.0, 1.0)) = 0.94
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
                half4 _OuterColor;
                half4 _TipColor;
                float _ScrollSpeed;
                float _Intensity;
                half _Alpha;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                half3 normalWS    : TEXCOORD2;
                float3 posOS      : TEXCOORD3;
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

            float Fbm2(float2 p)
            {
                float v = ValueNoise2D(p) * 0.62;
                v += ValueNoise2D(p * 2.18 + float2(11.3, 5.7)) * 0.38;
                return v;
            }

            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);

                float3 posOS = input.positionOS.xyz;
                float h = saturate(input.uv.y);
                float t = _Time.y * _ScrollSpeed;

                // Keep base strictly grounded (h*h weight) while upper tongues sway organically
                float swayWeight = h * h;
                float swayX = sin(t * 2.15 + h * 4.6 + posOS.x * 2.8) * 0.068 * swayWeight;
                float swayZ = cos(t * 1.78 + h * 3.9 + posOS.z * 2.8) * 0.055 * swayWeight;
                float breathe = 1.0 + sin(t * 3.1 + h * 5.2) * 0.045 * sin(h * 3.14159265);

                posOS.x = posOS.x * breathe + swayX;
                posOS.z = posOS.z * breathe + swayZ;

                float3 posWS = TransformObjectToWorld(posOS);
                half3 normWS = NormalizeNormalPerVertex(TransformObjectToWorldNormal(input.normalOS));

                output.positionCS = TransformWorldToHClip(posWS);
                output.uv = input.uv;
                output.positionWS = posWS;
                output.normalWS = normWS;
                output.posOS = input.positionOS.xyz;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);

                float h = saturate(input.uv.y);
                float t = _Time.y * _ScrollSpeed;

                // Seamless object-space cylindrical turbulence avoids UV seam on 3D flame blades
                float coordA = input.posOS.x + input.posOS.z * 0.65;
                float coordB = input.posOS.z - input.posOS.x * 0.65;
                float fbmLow = Fbm2(float2(coordA * 3.1 + sin(t * 0.45) * 0.35, h * 3.0 - t * 1.12));
                float fbmHigh = Fbm2(float2(coordB * 5.4 + 7.3, h * 5.2 - t * 1.78));
                float fbmWisps = ValueNoise2D(float2(coordA * 7.8 + 2.1, h * 7.0 - t * 2.35));
                float turb = fbmLow * 0.50 + fbmHigh * 0.32 + fbmWisps * 0.18;

                // Soft Fresnel facing ratio (abs handles Cull Off back faces)
                half3 normWS = normalize(input.normalWS);
                half3 viewDirWS = normalize(GetWorldSpaceViewDir(input.positionWS));
                half ndotv = abs(dot(normWS, viewDirWS));
                half coreFacing = smoothstep(0.08h, 0.78h, ndotv);

                // Side erosion breaks flat silhouette into organic licking fire tongues
                float sideMask = smoothstep(0.05, 0.44, (float)ndotv + (turb - 0.5) * lerp(0.32, 0.68, h));

                // Vertical tongue dissolution: full hot body near base, torn translucent ember wisps at tip
                float heightEnv = 1.0 - smoothstep(0.24, 1.02, h);
                float tongueField = heightEnv * 0.84 + (float)coreFacing * 0.28 + (turb - 0.5) * lerp(0.28, 1.08, h);
                float bodyMask = smoothstep(0.18, 0.56, tongueField);

                float baseSoft = smoothstep(0.0, 0.055, h);
                float tipSoft = 1.0 - smoothstep(0.84, 1.0, h);
                float detachedLick = smoothstep(0.62, 0.88, turb) * smoothstep(0.98, 0.60, h) * 0.45;
                half alphaMask = (half)saturate((bodyMask * sideMask + detachedLick * sideMask) * baseSoft * tipSoft);

                // Hot-to-cool gradient: cream-white core -> vibrant gold -> fiery orange -> crimson-ember tips
                float heat = saturate((1.0 - h * 0.96) * 0.68 + (float)coreFacing * 0.38 + (turb - 0.48) * 0.56);
                half3 col = lerp(_TipColor.rgb, _OuterColor.rgb, (half)smoothstep(0.05, 0.36, heat));
                col = lerp(col, _MidColor.rgb, (half)smoothstep(0.30, 0.62, heat));
                col = lerp(col, _CoreColor.rgb, (half)smoothstep(0.62, 0.92, heat));

                // Keep base edge warm & ember-tinted rather than clipped white ring
                float baseHotCore = (1.0 - smoothstep(0.04, 0.30, h)) * (float)coreFacing;
                col = lerp(col, _CoreColor.rgb, (half)saturate(baseHotCore * 0.22));

                float flicker = 0.92 + 0.08 * sin(_Time.y * (_ScrollSpeed * 3.9) + fbmHigh * 5.2);
                half3 hdrCol = col * (half)(_Intensity * flicker);
                hdrCol = BlendDistanceFog(hdrCol, input.positionCS);
                return half4(hdrCol, saturate(alphaMask * _Alpha));
            }
            ENDHLSL
        }
    }

    FallBack Off
}
