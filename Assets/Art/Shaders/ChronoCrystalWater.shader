Shader "ChronoCoalition/CrystalWater"
{
    Properties
    {
        _CausticsMap ("Caustics Map", 2D) = "black" {}
        _ShallowColor ("Shallow Color", Color) = (0.12, 0.83, 0.87, 0.42)
        _DeepColor ("Deep Color", Color) = (0.03, 0.36, 0.46, 0.74)
        _FoamColor ("Foam Color", Color) = (0.96, 0.995, 1.0, 0.94)
        _CausticsSpeed ("Caustics Speed", Vector) = (0.04, -0.09, -0.06, -0.05)
        _CausticsScale ("Caustics Scale", Float) = 0.14
        _CausticsStrength ("Caustics Strength", Float) = 0.72
        _FoamWidth ("Foam Width", Range(0.02, 0.35)) = 0.19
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
        LOD 200

        Pass
        {
            Name "UniversalForward"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag

            #pragma multi_compile_fog
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_CausticsMap); SAMPLER(sampler_CausticsMap);

            CBUFFER_START(UnityPerMaterial)
                half4 _ShallowColor;
                half4 _DeepColor;
                half4 _FoamColor;
                float4 _CausticsSpeed;
                float _CausticsScale;
                half _CausticsStrength;
                half _FoamWidth;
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
                float3 positionWS : TEXCOORD0;
                half3 normalWS    : TEXCOORD1;
                float2 uv         : TEXCOORD2;
                half3 vertexSH    : TEXCOORD3;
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

                float3 posWS = TransformObjectToWorld(input.positionOS.xyz);
                half3 normWS = NormalizeNormalPerVertex(TransformObjectToWorldNormal(input.normalOS));

                output.positionWS = posWS;
                output.normalWS = normWS;
                output.uv = input.uv;
                output.vertexSH = SampleSHVertex(normWS);
                output.positionCS = TransformWorldToHClip(posWS);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);

                float2 xz = input.positionWS.xz;
                float t = _Time.y;

                // Bank depth gradient using UV.x so transparency reveals bed pebbles along every bend
                half edge = (half)min(input.uv.x, 1.0 - input.uv.x);
                half depthMask = smoothstep(0.04h, 0.40h, edge);
                half4 waterBase = lerp(_ShallowColor, _DeepColor, depthMask);

                // Two counter-scrolling caustic layers sharpened for vibrant turquoise-to-emerald shimmer
                float2 uvC1 = xz * _CausticsScale + t * _CausticsSpeed.xy;
                float2 uvC2 = xz * (_CausticsScale * 1.43) + t * _CausticsSpeed.zw + float2(0.37, 0.61);
                half4 c1 = SAMPLE_TEXTURE2D(_CausticsMap, sampler_CausticsMap, uvC1);
                half4 c2 = SAMPLE_TEXTURE2D(_CausticsMap, sampler_CausticsMap, uvC2);
                half rawCaustic = saturate(c1.a * 0.64h + c2.a * 0.58h);
                half sharpCaustic = smoothstep(0.16h, 0.86h, rawCaustic);
                half causticIntensity = saturate(lerp(rawCaustic, sharpCaustic, 0.62h) * _CausticsStrength);
                half3 causticRgb = lerp(c1.rgb, c2.rgb, 0.5h) * (causticIntensity * lerp(1.22h, 0.88h, depthMask));

                // Defined organic shoreline foam ribbons following curved UV.x + UV.y flow without stretching
                float foamFlow1 = ValueNoise2D(float2(input.uv.x * 8.5, input.uv.y * 6.2 - t * 0.68));
                float foamFlow2 = ValueNoise2D(float2(input.uv.x * 14.0 + 3.1, input.uv.y * 10.5 - t * 0.94));
                float foamWorld = ValueNoise2D(xz * 1.85 + float2(t * 0.22, -t * 0.78));
                half foamNoise = (half)(foamFlow1 * 0.46 + foamFlow2 * 0.28 + foamWorld * 0.26 - 0.5);

                half foamThreshold = _FoamWidth + foamNoise * 0.088h;
                half shoreFoam = (1.0h - smoothstep(foamThreshold * 0.16h, foamThreshold * 0.82h, edge)) * smoothstep(0.28h, 0.62h, (half)foamFlow1 + (0.28h - edge));
                // Crisp undulating white crest hugging every bend of the ribbon
                half crestDelta = (edge - foamThreshold * 0.54h) / 0.028h;
                half crestBand = exp(-(crestDelta * crestDelta));
                half crestLine = smoothstep(0.36h, 0.78h, (half)(foamFlow2 * 0.6 + foamWorld * 0.4)) * crestBand * 0.86h;
                // Secondary broken curl ribbon slightly further offshore
                half curlDelta = (edge - foamThreshold * 1.18h) / 0.026h;
                half curlBand = exp(-(curlDelta * curlDelta));
                half curlLine = smoothstep(0.60h, 0.88h, (half)foamFlow1) * curlBand * 0.52h;

                half totalFoam = saturate(shoreFoam * 0.82h + crestLine + curlLine);

                // Soft shimmering water normal for crisp sunlight specular glint
                float rx = sin(xz.x * 1.7 + xz.y * 0.9 - t * 1.9) * 0.065;
                float rz = cos(xz.y * 1.4 - xz.x * 0.8 - t * 1.5) * 0.065;
                half3 rippleNormal = normalize(input.normalWS + half3((half)rx, 0.0h, (half)rz));

                Light mainLight = GetMainLight();
                half3 viewDirWS = normalize(GetWorldSpaceViewDir(input.positionWS));
                half3 halfVec = normalize(mainLight.direction + viewDirWS);
                half ndotl = saturate(dot(rippleNormal, mainLight.direction));
                half spec = pow(max(saturate(dot(rippleNormal, halfVec)), 1e-4h), 58.0h) * 0.76h * (0.45h + 0.55h * ndotl);

                // Subtle Fresnel lift at grazing angles while preserving shallow clarity
                half fresnel = pow(max(1.0h - saturate(dot(rippleNormal, viewDirWS)), 1e-4h), 3.2h) * lerp(0.14h, 0.28h, depthMask);

                half3 ambient = SampleSHPixel(input.vertexSH, input.normalWS);
                half3 litTint = ambient * 0.40h + mainLight.color * (0.70h + 0.24h * ndotl);
                half3 color = waterBase.rgb * litTint + causticRgb + mainLight.color * spec;
                color = lerp(color, _FoamColor.rgb, totalFoam * _FoamColor.a);

                half baseAlpha = lerp(waterBase.a, waterBase.a + causticIntensity * 0.14h, depthMask);
                half alpha = saturate(max(baseAlpha + fresnel, totalFoam * _FoamColor.a));
                color = BlendDistanceFog(color, input.positionCS);
                return half4(color, alpha);
            }
            ENDHLSL
        }
    }

    FallBack Off
}
