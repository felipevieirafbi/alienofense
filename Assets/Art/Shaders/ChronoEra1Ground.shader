Shader "ChronoCoalition/Era1Ground"
{
    Properties
    {
        _GrassMap ("Grass Map", 2D) = "white" {}
        _RoadMap ("Road Map", 2D) = "white" {}
        _PebbleMap ("Pebble Map", 2D) = "white" {}
        _TintGrass ("Grass Tint", Color) = (1,1,1,1)
        _TintRoad ("Road Tint", Color) = (1,1,1,1)
        _GrassScale ("Grass Scale", Float) = 0.08
        _RoadScale ("Road Scale", Float) = 0.10
        _PebbleScale ("Pebble Scale", Float) = 0.16
        _RoadEdgeNoise ("Road Edge Noise", Float) = 2.45
        _MacroStrength ("Macro Variation", Float) = 0.16
        _Smoothness ("Smoothness", Range(0,1)) = 0.12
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

            TEXTURE2D(_GrassMap);   SAMPLER(sampler_GrassMap);
            TEXTURE2D(_RoadMap);    SAMPLER(sampler_RoadMap);
            TEXTURE2D(_PebbleMap);  SAMPLER(sampler_PebbleMap);

            CBUFFER_START(UnityPerMaterial)
                half4 _TintGrass;
                half4 _TintRoad;
                float _GrassScale;
                float _RoadScale;
                float _PebbleScale;
                float _RoadEdgeNoise;
                float _MacroStrength;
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

            float Fbm2(float2 p)
            {
                float v = ValueNoise2D(p) * 0.65;
                v += ValueNoise2D(p * 2.17 + float2(17.3, 9.2)) * 0.35;
                return v;
            }

            float SdSegment(float2 p, float2 a, float2 b)
            {
                float2 pa = p - a;
                float2 ba = b - a;
                float denom = max(dot(ba, ba), 1e-5);
                float h = saturate(dot(pa, ba) / denom);
                return length(pa - ba * h);
            }

            float EnvZero(float z, float center, float sigma)
            {
                float d = (z - center) / sigma;
                float k = min(d * d, 20.0);
                return saturate(1.0 - exp(-k));
            }

            // Must match ChronoMeshFactory.SampleEra1RiverCenterX(z) EXACTLY
            float SampleEra1RiverCenterX(float z)
            {
                return -14.15 + 2.25 * sin(z * 0.078 + 0.85) + 0.85 * cos(z * 0.042 - 0.35);
            }

            // Must match ChronoMeshFactory.SampleEra1RiverHalfWidth(z) EXACTLY
            float SampleEra1RiverHalfWidth(float z)
            {
                float baseW = 5.20 + 0.95 * sin(z * 0.095 + 0.25) + 0.45 * cos(z * 0.175 + 0.50);
                float bridgeDb = (z - 18.0) / 9.5;
                float r1Db = (z - 62.0) / 11.0;
                float pinch = max(1.15 * exp(-(bridgeDb * bridgeDb)), 0.55 * exp(-(r1Db * r1Db)));
                float cx = SampleEra1RiverCenterX(z);
                float hw = max(baseW - pinch, -11.80 - cx);

                float maxE = -6.65 - cx;
                float maxW = cx - (-23.50);
                float softMax = min(maxE, maxW);

                const float k = 0.35;
                float h = saturate(0.5 + 0.5 * (softMax - hw) / k);
                float sm = lerp(softMax, hw, h) - k * h * (1.0 - h);
                return clamp(sm, 3.60, 6.40);
            }

            // Strong visible S-meander (±2.60 m) converging smoothly to 0.0 at Z=0, T1(55), T2(115), T3(160), Arena(172)
            float SampleMainRoadCenterX(float z, float chokeFactor)
            {
                float sCurve = sin(z * 0.112) * 2.15 + sin((z - 55.0) * 0.104) * 0.55;
                float env = EnvZero(z, 0.0, 7.0)
                          * EnvZero(z, 55.0, 8.5)
                          * EnvZero(z, 115.0, 8.5)
                          * EnvZero(z, 160.0, 7.5)
                          * EnvZero(z, 172.0, 9.0);
                float damp = 1.0 - chokeFactor * 0.30;
                return clamp(sCurve * env * damp, -2.60, 2.60);
            }

            float BranchDirtMask(float2 p, float2 a, float2 b, float halfW, float edgeWarp)
            {
                float d = SdSegment(p, a, b);
                return 1.0 - smoothstep(halfW - 0.62 + edgeWarp * 0.55, halfW + 0.78 + edgeWarp * 0.55, d);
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

                float2 xz = input.positionWS.xz;
                float nEdge = Fbm2(xz * 0.16) - 0.5;
                float nDetail = ValueNoise2D(xz * 0.48 + float2(3.1, 7.7)) - 0.5;
                float nMacro = Fbm2(xz * 0.030 + float2(11.4, 5.2));
                float nSunGlade = Fbm2(xz * 0.056 + float2(2.7, 16.3));
                float nMoss = Fbm2(xz * 0.14 + float2(2.3, 8.8));
                float nClover = ValueNoise2D(xz * 0.52 + float2(8.4, 3.3));

                // Dual-scale breakup reduces visible tiling over the 204 m valley
                half3 grassA = SAMPLE_TEXTURE2D(_GrassMap, sampler_GrassMap, xz * _GrassScale).rgb;
                half3 grassB = SAMPLE_TEXTURE2D(_GrassMap, sampler_GrassMap, xz * (_GrassScale * 0.42) + float2(0.37, 0.71)).rgb;
                half3 grassTex = lerp(grassA, grassB, 0.36h) * _TintGrass.rgb;

                // Rich multi-tone sunlit meadow palette (sunlight/shade/moss/clover)
                half3 grassSun = half3(0.50h, 0.74h, 0.25h);    // #80BD40
                half3 grassMid = half3(0.30h, 0.56h, 0.20h);    // #4D8F33
                half3 grassShade = half3(0.15h, 0.34h, 0.16h);  // #265729
                half3 mossWarm = half3(0.45h, 0.58h, 0.22h);    // #739438
                half3 cloverRich = half3(0.22h, 0.47h, 0.19h);  // #387830

                half3 biomeTint = lerp(grassShade, grassMid, (half)smoothstep(0.22, 0.56, nMacro));
                biomeTint = lerp(biomeTint, grassSun, (half)smoothstep(0.46, 0.82, nSunGlade * 0.65 + nMacro * 0.35));
                biomeTint = lerp(biomeTint, mossWarm, (half)(smoothstep(0.52, 0.86, nMoss) * 0.48));
                biomeTint = lerp(biomeTint, cloverRich, (half)(smoothstep(0.62, 0.88, nClover) * 0.32));
                half3 grassCol = lerp(grassTex, grassTex * biomeTint * 1.84h, 0.70h);

                half3 roadA = SAMPLE_TEXTURE2D(_RoadMap, sampler_RoadMap, xz * _RoadScale).rgb;
                half3 roadB = SAMPLE_TEXTURE2D(_RoadMap, sampler_RoadMap, xz * (_RoadScale * 0.51) + float2(0.19, 0.63)).rgb;
                half3 roadCol = lerp(roadA, roadB, 0.30h) * _TintRoad.rgb * half3(1.04h, 0.98h, 0.90h);

                half3 pebbleCol = SAMPLE_TEXTURE2D(_PebbleMap, sampler_PebbleMap, xz * _PebbleScale).rgb;

                // Subtle pale stones scattered inside the winding dirt trail
                float2 rsCell = floor(xz * 2.05);
                float2 rsLocal = frac(xz * 2.05) - 0.5;
                float rsSeed = Hash21(rsCell + float2(5.1, 14.3));
                float rsDist = length(rsLocal - float2(Hash21(rsCell + 2.2) - 0.5, Hash21(rsCell + 8.7) - 0.5) * 0.46);
                float rsDot = (1.0 - smoothstep(0.075, 0.175, rsDist)) * step(0.835, rsSeed);
                roadCol = lerp(roadCol, pebbleCol * half3(1.22h, 1.16h, 1.06h), (half)(rsDot * 0.48));

                // Narrower sinuous S-curve main trail (breaks straight wide highway look!)
                float chokeIn = smoothstep(106.0, 120.0, xz.y);
                float chokeOut = 1.0 - smoothstep(154.0, 166.0, xz.y);
                float chokeFactor = chokeIn * chokeOut;
                float halfWidth = lerp(3.15, 2.75, chokeFactor);

                float roadCenterX = SampleMainRoadCenterX(xz.y, chokeFactor);
                float edgeWarp = (nEdge * 0.88 + nDetail * 0.42) * _RoadEdgeNoise;

                float distFromCenter = abs(xz.x - roadCenterX);
                float corridorMask = 1.0 - smoothstep(halfWidth - 1.05 + edgeWarp, halfWidth + 0.85 + edgeWarp, distFromCenter);
                float roadStart = smoothstep(-2.0, 3.2, xz.y);
                float roadEnd = 1.0 - smoothstep(171.0, 184.0, xz.y);
                float corridorRoad = corridorMask * roadStart * roadEnd;

                // Circular Boss Arena disc (r = 10.6) at (0, 172)
                float arenaDist = length(xz - float2(0.0, 172.0));
                float arenaRoad = 1.0 - smoothstep(8.8 + edgeWarp * 0.52, 11.4 + edgeWarp * 0.52, arenaDist);

                // Generous organic dirt clearings around the 3 generator bonfires T1(0,55), T2(0,115), T3(0,160)
                float dT1 = length(xz - float2(0.0, 55.0));
                float dT2 = length(xz - float2(0.0, 115.0));
                float dT3 = length(xz - float2(0.0, 160.0));
                float clearingT1 = 1.0 - smoothstep(3.6 + edgeWarp * 0.45, 5.4 + edgeWarp * 0.45, dT1);
                float clearingT2 = 1.0 - smoothstep(3.8 + edgeWarp * 0.45, 5.6 + edgeWarp * 0.45, dT2);
                float clearingT3 = 1.0 - smoothstep(4.0 + edgeWarp * 0.45, 5.9 + edgeWarp * 0.45, dT3);
                float bonfireClearings = max(max(clearingT1, clearingT2), clearingT3);

                // Organic dirt branches to bridge, 3 ramps, caves, and C1..C8 build slots
                float branches = 0.0;
                // Bridge (-7.0, 18.0)
                branches = max(branches, BranchDirtMask(xz, float2(SampleMainRoadCenterX(18.0, 0.0), 18.0), float2(-7.0, 18.0), 2.15, edgeWarp));
                // 3 Elevated Flank Ramps (extended cleanly onto +1.5 m flank so dirt blends organically up RP1..RP3)
                branches = max(branches, BranchDirtMask(xz, float2(SampleMainRoadCenterX(30.0, 0.0), 30.0), float2(11.8, 30.0), 2.45, edgeWarp));
                branches = max(branches, BranchDirtMask(xz, float2(SampleMainRoadCenterX(85.0, 0.0), 85.0), float2(11.8, 85.0), 2.45, edgeWarp));
                branches = max(branches, BranchDirtMask(xz, float2(SampleMainRoadCenterX(135.0, 1.0), 135.0), float2(11.8, 135.0), 2.45, edgeWarp));

                // Cave approaches & clearings (Cave_SouthFlankEntrance (17.2, 48), BossArenaMonument (0, 185), west caves (-20.5, 34) / (-21, 98))
                branches = max(branches, BranchDirtMask(xz, float2(8.2, 30.0), float2(13.8, 42.0), 1.65, edgeWarp));
                branches = max(branches, BranchDirtMask(xz, float2(13.8, 42.0), float2(16.8, 47.5), 1.85, edgeWarp));
                branches = max(branches, BranchDirtMask(xz, float2(0.0, 174.0), float2(0.0, 184.5), 2.65, edgeWarp));
                float cavePadDist = min(length(xz - float2(-19.5, 34.0)), length(xz - float2(-20.0, 98.0)));
                cavePadDist = min(cavePadDist, length(xz - float2(16.2, 47.5)));
                branches = max(branches, 1.0 - smoothstep(2.4 + edgeWarp * 0.4, 4.2 + edgeWarp * 0.4, cavePadDist));

                // 8 Build Slots C1..C8 with readable spurs + circular dirt clearings
                branches = max(branches, BranchDirtMask(xz, float2(SampleMainRoadCenterX(22.0, 0.0), 22.0), float2(-4.35, 22.0), 1.55, edgeWarp));
                branches = max(branches, BranchDirtMask(xz, float2(SampleMainRoadCenterX(38.0, 0.0), 38.0), float2(4.35, 38.0), 1.55, edgeWarp));
                branches = max(branches, BranchDirtMask(xz, float2(SampleMainRoadCenterX(72.0, 0.0), 72.0), float2(-4.35, 72.0), 1.55, edgeWarp));
                branches = max(branches, BranchDirtMask(xz, float2(8.2, 85.0), float2(11.0, 92.0), 1.65, edgeWarp));
                branches = max(branches, BranchDirtMask(xz, float2(SampleMainRoadCenterX(100.0, 0.0), 100.0), float2(0.0, 100.0), 1.60, edgeWarp));
                branches = max(branches, BranchDirtMask(xz, float2(SampleMainRoadCenterX(130.0, 1.0), 130.0), float2(-3.2, 130.0), 1.55, edgeWarp));
                branches = max(branches, BranchDirtMask(xz, float2(8.2, 135.0), float2(10.0, 142.0), 1.65, edgeWarp));
                branches = max(branches, BranchDirtMask(xz, float2(SampleMainRoadCenterX(152.0, 1.0), 152.0), float2(-3.2, 152.0), 1.55, edgeWarp));

                float padDist = length(xz - float2(-4.35, 22.0));
                padDist = min(padDist, length(xz - float2(4.35, 38.0)));
                padDist = min(padDist, length(xz - float2(-4.35, 72.0)));
                padDist = min(padDist, length(xz - float2(11.0, 92.0)));
                padDist = min(padDist, length(xz - float2(0.0, 100.0)));
                padDist = min(padDist, length(xz - float2(-3.2, 130.0)));
                padDist = min(padDist, length(xz - float2(10.0, 142.0)));
                padDist = min(padDist, length(xz - float2(-3.2, 152.0)));
                branches = max(branches, 1.0 - smoothstep(1.85 + edgeWarp * 0.42, 3.15 + edgeWarp * 0.42, padDist));

                float roadMask = saturate(max(max(corridorRoad, arenaRoad), max(branches, bonfireClearings)));
                float zoneBGuard = smoothstep(-1.2, 1.4, xz.y);
                roadMask *= zoneBGuard;

                // Subtle wildflowers across sunlit grass away from dirt & river bank
                float2 flCell = floor(xz * 1.65);
                float2 flLocal = frac(xz * 1.65) - 0.5;
                float flSeed = Hash21(flCell + float2(13.7, 4.9));
                float flOffX = (Hash21(flCell + float2(3.1, 8.2)) - 0.5) * 0.48;
                float flOffY = (Hash21(flCell + float2(6.4, 2.3)) - 0.5) * 0.48;
                float flDot = (1.0 - smoothstep(0.055, 0.14, length(flLocal - float2(flOffX, flOffY)))) * step(0.87, flSeed);
                float flPick = Hash21(flCell + float2(21.3, 15.1));
                half3 flCol = (flPick < 0.44) ? half3(0.98h, 0.96h, 0.88h) : ((flPick < 0.78) ? half3(0.99h, 0.84h, 0.28h) : half3(0.75h, 0.58h, 0.96h));
                grassCol = lerp(grassCol, flCol, (half)(flDot * 0.85));

                // River shoreline pebble/sand band EXACTLY synchronized with ChronoMeshFactory.SampleEra1RiverCenterX/HalfWidth
                float curveShift = max(0.0, xz.y - 196.0) * 0.324;
                float rCenter = SampleEra1RiverCenterX(min(xz.y, 196.0)) - curveShift;
                float rHalfW = SampleEra1RiverHalfWidth(min(xz.y, 196.0));
                float eastBank = rCenter + rHalfW + (nEdge * 0.58 + nDetail * 0.24);
                float westBank = rCenter - rHalfW + (nEdge * 0.58 - nDetail * 0.24);

                float inEast = 1.0 - smoothstep(eastBank - 0.85, eastBank + 1.45, xz.x);
                float inWest = smoothstep(westBank - 1.45, westBank + 0.85, xz.x);
                float bankBand = inEast * inWest * smoothstep(-2.0, 2.5, xz.y);
                bankBand *= (1.0 - smoothstep(235.0, 260.0, xz.y));

                // Soft shoreline rim AO just outside both wet margins
                float dEastRim = abs(xz.x - (eastBank + 0.65));
                float dWestRim = abs(xz.x - (westBank - 0.65));
                float bankAO = (1.0 - smoothstep(0.0, 1.8, min(dEastRim, dWestRim))) * smoothstep(-1.0, 3.0, xz.y) * (1.0 - smoothstep(220.0, 250.0, xz.y));

                half3 albedo = lerp(grassCol, roadCol, (half)roadMask);

                // Moss & trampled soil tufts breaking up the border of the trail
                half rimBand = (half)(roadMask * (1.0 - roadMask) * 4.0);
                half borderMoss = (half)(rimBand * smoothstep(0.45, 0.82, nMoss) * 0.42);
                albedo = lerp(albedo, mossWarm * 0.72h, borderMoss);
                albedo = lerp(albedo, pebbleCol * half3(1.06h, 1.00h, 0.91h), (half)(bankBand * 0.86));

                // Warm scorched-earth & ember halos under generator towers T1(0,55), T2(0,115), T3(0,160)
                float scorchT1 = 1.0 - smoothstep(2.0, 6.8, dT1);
                float scorchT2 = 1.0 - smoothstep(2.2, 7.2, dT2);
                float scorchT3 = 1.0 - smoothstep(2.4, 7.6, dT3);
                float scorchMask = saturate(max(max(scorchT1 * 0.82, scorchT2 * 0.92), scorchT3 * 0.98));

                float heatT1 = (1.0 - smoothstep(1.0, 5.4, dT1)) * 0.64;
                float heatT2 = (1.0 - smoothstep(1.1, 5.8, dT2)) * 0.80;
                float heatT3 = (1.0 - smoothstep(1.2, 6.3, dT3)) * 0.98;
                float heatPulse = 0.88 + 0.12 * sin(_Time.y * 3.1 + nDetail * 4.0);
                float heatMask = saturate(max(max(heatT1, heatT2), heatT3)) * heatPulse;

                half3 scorchCol = half3(0.24h, 0.13h, 0.07h);
                albedo = lerp(albedo, scorchCol, (half)(scorchMask * 0.78));
                half3 emberGlow = half3(0.98h, 0.34h, 0.08h) * (half)(heatMask * 0.38);

                // Subtle AO along the eastern cliff base (X ~ 5.8..7.2, Z in 0..175), broken cleanly at the 3 ramps
                float rampGap = max(
                    1.0 - smoothstep(2.2, 4.2, abs(xz.y - 30.0)),
                    max(
                        1.0 - smoothstep(2.2, 4.2, abs(xz.y - 85.0)),
                        1.0 - smoothstep(2.2, 4.2, abs(xz.y - 135.0))));
                float cliffBand = (1.0 - smoothstep(0.0, 1.55, abs(xz.x - 6.65)))
                                * smoothstep(0.0, 4.0, xz.y)
                                * (1.0 - smoothstep(171.0, 176.0, xz.y))
                                * (1.0 - rampGap)
                                * (1.0 - smoothstep(0.4, 1.2, input.positionWS.y));

                half macroMul = (half)(1.0 + (nMacro - 0.5) * 2.0 * _MacroStrength);
                albedo *= macroMul;

                half rimShadow = rimBand * 0.24h;
                half totalAO = (half)saturate(rimShadow + bankAO * 0.24 + cliffBand * 0.32);
                albedo *= (1.0h - totalAO);

                half3 normalWS = normalize(input.normalWS);
                half3 viewDirWS = normalize(GetWorldSpaceViewDir(input.positionWS));

                float4 shadowCoord = TransformWorldToShadowCoord(input.positionWS, false);
                Light mainLight = GetMainLight(shadowCoord, true, false);
                half shadowAtten = mainLight.shadowAttenuation * mainLight.distanceAttenuation;

                half ndotl = saturate(dot(normalWS, mainLight.direction));
                half3 diffuse = mainLight.color * (ndotl * shadowAtten);
                half3 ambient = SampleSHPixel(input.vertexSH, normalWS);

                half3 halfVec = normalize(mainLight.direction + viewDirWS);
                half specPower = exp2(10.0h * _Smoothness + 1.0h);
                half specTerm = pow(max(saturate(dot(normalWS, halfVec)), 1e-4h), specPower) * _Smoothness * 0.35h;
                half3 spec = mainLight.color * (specTerm * ndotl * shadowAtten);

                half3 color = albedo * (ambient + diffuse) + spec + emberGlow;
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
                half4 _TintGrass;
                half4 _TintRoad;
                float _GrassScale;
                float _RoadScale;
                float _PebbleScale;
                float _RoadEdgeNoise;
                float _MacroStrength;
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
