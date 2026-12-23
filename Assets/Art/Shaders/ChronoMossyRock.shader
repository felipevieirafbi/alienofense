Shader "ChronoCoalition/MossyRock"
{
    Properties
    {
        _RockMap ("Rock Map", 2D) = "white" {}
        _MossMap ("Moss Map", 2D) = "white" {}
        _RockTint ("Rock Tint", Color) = (1,1,1,1)
        _MossTint ("Moss Tint", Color) = (0.92, 0.98, 0.84, 1)
        _RockScale ("Rock Scale", Float) = 0.22
        _MossScale ("Moss Scale", Float) = 0.14
        _MossThreshold ("Moss Threshold", Range(0,1)) = 0.48
        _MossBlend ("Moss Blend", Range(0.02, 0.5)) = 0.22
        _Smoothness ("Smoothness", Range(0,1)) = 0.14
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
        }
        LOD 200

        Pass
        {
            Name "UniversalForward"
            Tags { "LightMode" = "UniversalForward" }

            ZWrite On
            ZTest LEqual
            Cull Back

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fog
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_RockMap); SAMPLER(sampler_RockMap);
            TEXTURE2D(_MossMap); SAMPLER(sampler_MossMap);

            CBUFFER_START(UnityPerMaterial)
                half4 _RockTint;
                half4 _MossTint;
                float _RockScale;
                float _MossScale;
                half _MossThreshold;
                half _MossBlend;
                half _Smoothness;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3 normalWS    : TEXCOORD1;
                half3 vertexSH    : TEXCOORD2;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            float Hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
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
                output.vertexSH = SampleSHVertex(normWS);
                output.positionCS = TransformWorldToHClip(posWS);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);

                float3 posWS = input.positionWS;
                half3 normalWS = normalize(input.normalWS);

                // Simplified sharpened triplanar projection prevents stretching on vertical cliffs & caves
                half3 w = abs(normalWS);
                w = w * w * w * w;
                w /= max(w.x + w.y + w.z, 1e-4h);

                half3 rockX = SAMPLE_TEXTURE2D(_RockMap, sampler_RockMap, posWS.zy * _RockScale).rgb;
                half3 rockY = SAMPLE_TEXTURE2D(_RockMap, sampler_RockMap, posWS.xz * _RockScale).rgb;
                half3 rockZ = SAMPLE_TEXTURE2D(_RockMap, sampler_RockMap, posWS.xy * _RockScale).rgb;
                half3 rockCol = (rockX * w.x + rockY * w.y + rockZ * w.z) * _RockTint.rgb;

                // Subtle moss noise breakup on top-facing ledges
                float nMoss = ValueNoise2D(posWS.xz * 0.35 + float2(5.2, 1.8)) - 0.5;
                float nMacro = ValueNoise2D(posWS.xz * 0.08 + float2(2.7, 9.4)) - 0.5;
                half3 mossCol = SAMPLE_TEXTURE2D(_MossMap, sampler_MossMap, posWS.xz * _MossScale).rgb * _MossTint.rgb;

                // Sedimentary horizontal rock stratification + vertical fracture joints (Onda A4)
                float strataWarp = (ValueNoise2D(posWS.xz * 0.22 + float2(3.4, 8.1)) - 0.5) * 0.26;
                float strataY = posWS.y + strataWarp;
                half strataBand = (half)(sin(strataY * 11.5) * 0.5 + 0.5);
                rockCol *= lerp(half3(0.84h, 0.72h, 0.56h), half3(1.14h, 1.05h, 0.90h), strataBand);

                float crevice = pow(max(1.0 - abs(frac(strataY * 2.15) * 2.0 - 1.0), 0.0), 4.0);
                float vCrack = pow(max(1.0 - abs(frac((posWS.z + posWS.x) * 0.52 + nMacro * 1.4) * 2.0 - 1.0), 0.0), 6.0) * 0.55;
                rockCol *= (1.0h - (half)saturate(crevice * 0.48 + vCrack * 0.26));

                half mossMask = smoothstep(_MossThreshold, _MossThreshold + _MossBlend, normalWS.y + (half)(nMoss * 0.14));
                half shelfMask = smoothstep(0.18h, 0.58h, normalWS.y) * (1.0h - mossMask);
                rockCol *= (1.0h + shelfMask * 0.24h);
                half3 albedo = lerp(rockCol, mossCol, mossMask);

                // Subtle macro variation keeps long flank cliffs natural
                albedo *= (half)(1.0 + nMacro * 0.12);

                half3 viewDirWS = normalize(GetWorldSpaceViewDir(posWS));
                float4 shadowCoord = TransformWorldToShadowCoord(posWS, false);
                Light mainLight = GetMainLight(shadowCoord, true, false);
                half shadowAtten = mainLight.shadowAttenuation * mainLight.distanceAttenuation;

                half ndotl = saturate(dot(normalWS, mainLight.direction));
                half3 diffuse = mainLight.color * (ndotl * shadowAtten);
                half3 ambient = SampleSHPixel(input.vertexSH, normalWS);

                half3 halfVec = normalize(mainLight.direction + viewDirWS);
                half specPower = exp2(10.0h * _Smoothness + 1.0h);
                half spec = pow(saturate(dot(normalWS, halfVec)), specPower) * _Smoothness * 0.32h * ndotl * shadowAtten;

                // Subtle warm sky/dirt bounce fill on shaded vertical cliff faces so limestone reads clearly
                half verticalMask = saturate(1.0h - abs(normalWS.y) * 1.15h);
                half3 bounceFill = albedo * half3(0.46h, 0.38h, 0.28h) * verticalMask;

                half3 color = albedo * (ambient + diffuse) + bounceFill + mainLight.color * spec;
                color = BlendDistanceFog(color, input.positionCS);
                return half4(color, 1.0h);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }

            ZWrite On
            ZTest LEqual
            ColorMask 0
            Cull Back

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex ShadowPassVertex
            #pragma fragment ShadowPassFragment

            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;
            float3 _LightPosition;

            CBUFFER_START(UnityPerMaterial)
                half4 _RockTint;
                half4 _MossTint;
                float _RockScale;
                float _MossScale;
                half _MossThreshold;
                half _MossBlend;
                half _Smoothness;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Varyings ShadowPassVertex(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);

                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);

                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                    float3 lightDirectionWS = normalize(_LightPosition - positionWS);
                #else
                    float3 lightDirectionWS = _LightDirection;
                #endif

                float4 positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, lightDirectionWS));
                output.positionCS = ApplyShadowClamping(positionCS);
                return output;
            }

            half4 ShadowPassFragment(Varyings input) : SV_TARGET
            {
                UNITY_SETUP_INSTANCE_ID(input);
                return 0;
            }
            ENDHLSL
        }
    }

    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
