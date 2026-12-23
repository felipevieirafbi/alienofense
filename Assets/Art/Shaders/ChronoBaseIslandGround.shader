Shader "ChronoCoalition/BaseIslandGround"
{
    Properties
    {
        _GrassMap ("Grass Map", 2D) = "white" {}
        _RoadMap ("Road Map", 2D) = "white" {}
        _PebbleMap ("Pebble Map", 2D) = "white" {}
        _TintGrass ("Grass Tint", Color) = (1,1,1,1)
        _TintRoad ("Road Tint", Color) = (1,1,1,1)
        _MetallicColor ("Metallic Plate Color", Color) = (0.30, 0.36, 0.44, 1)
        _TrimColor ("Metallic Trim Color", Color) = (0.70, 0.77, 0.86, 1)
        _GlowColor ("Glow Energy Color", Color) = (0.0, 0.831, 1.0, 1)
        _AnchorPos ("Anchor XZ", Vector) = (0, -14, 0, 0)
        _HubRadius ("Hub Radius", Float) = 13.2
        _GrassScale ("Grass Scale", Float) = 0.08
        _Smoothness ("Smoothness", Range(0, 1)) = 0.38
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
                half4 _MetallicColor;
                half4 _TrimColor;
                half4 _GlowColor;
                float4 _AnchorPos;
                float _HubRadius;
                float _GrassScale;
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
                float v = ValueNoise2D(p) * 0.62;
                v += ValueNoise2D(p * 2.13 + float2(17.3, 9.2)) * 0.38;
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

            float SmoothMin(float a, float b, float k)
            {
                float h = saturate(0.5 + 0.5 * (b - a) / max(k, 1e-4));
                return lerp(b, a, h) - k * h * (1.0 - h);
            }

            float RingBand(float d, float radius, float halfWidth, float feather)
            {
                return 1.0 - smoothstep(halfWidth - feather, halfWidth + feather, abs(d - radius));
            }

            // Must match ChronoMeshFactory.SampleBaseRiverCenterZ(x) EXACTLY
            float SampleBaseRiverCenterZ(float x)
            {
                return 18.8 - 0.05 * x + 5.6 * sin(x * 0.18 - 2.15) + 1.8 * cos(x * 0.09 + 0.4);
            }

            // Must match ChronoMeshFactory.SampleBaseRiverHalfWidth(x) EXACTLY
            float SampleBaseRiverHalfWidth(float x)
            {
                float hw = 3.15 + 0.48 * sin(x * 0.11 + 0.4) + 0.22 * cos(x * 0.19);
                return clamp(hw, 2.45, 3.85);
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
                float2 anchor = _AnchorPos.xy;
                float hubR = max(_HubRadius, 4.0);
                float t = _Time.y;

                // Broad sunlit/shaded glade patches + moss + clover dapple (zero flat green slab!)
                float nSunGlade = Fbm2(xz * 0.028 + float2(3.7, 19.4));
                float nMacro = Fbm2(xz * 0.068 + float2(6.1, 13.7));
                float nMoss = Fbm2(xz * 0.145 + float2(2.4, 8.9));
                float nClover = ValueNoise2D(xz * 0.56 + float2(9.7, 4.1));
                float nEdge = Fbm2(xz * 0.22 + float2(14.3, 3.7)) - 0.5;
                float nMicro = ValueNoise2D(xz * 1.25 + float2(4.2, 1.9)) - 0.5;

                // -----------------------------------------------------------
                // 1. Lush Organic Island Meadow (light/shadow/moss/clover/wildflowers)
                // -----------------------------------------------------------
                half3 grassA = SAMPLE_TEXTURE2D(_GrassMap, sampler_GrassMap, xz * _GrassScale).rgb;
                half3 grassB = SAMPLE_TEXTURE2D(_GrassMap, sampler_GrassMap, xz * (_GrassScale * 0.42) + float2(0.37, 0.71)).rgb;
                half3 grassBase = lerp(grassA, grassB, 0.36h) * _TintGrass.rgb;

                half3 grassSun = half3(0.50h, 0.75h, 0.25h);    // #80BF40 sunlit clearing
                half3 grassMid = half3(0.30h, 0.56h, 0.20h);    // #4D8F33 lush meadow
                half3 grassShade = half3(0.14h, 0.32h, 0.15h);  // #245226 deep canopy shade
                half3 mossWarm = half3(0.45h, 0.58h, 0.22h);    // #739438 warm olive moss
                half3 cloverRich = half3(0.22h, 0.48h, 0.19h);  // #387A30 clover patch

                half3 biomeTint = lerp(grassShade, grassMid, (half)smoothstep(0.22, 0.55, nSunGlade));
                biomeTint = lerp(biomeTint, grassSun, (half)smoothstep(0.48, 0.82, nMacro * 0.65 + nSunGlade * 0.35));
                biomeTint = lerp(biomeTint, mossWarm, (half)(smoothstep(0.52, 0.84, nMoss) * 0.50));
                half cloverMask = (half)(smoothstep(0.60, 0.86, nClover) * 0.36);
                biomeTint = lerp(biomeTint, cloverRich, cloverMask);

                half3 grassCol = lerp(grassBase, grassBase * biomeTint * 1.88h, 0.72h);

                // Sinuous dirt trail exiting north from hub (0,-2.6), centered cleanly inside Gate Zero (0,0),
                // then curving in an S-bend toward the meandering base river shoreline (SampleBaseRiverCenterZ)
                float dPathN0 = SdSegment(xz, float2(0.0, -2.6), float2(0.15, 2.2));
                float dPathN1 = SdSegment(xz, float2(0.15, 2.2), float2(2.25, 6.2));
                float dPathN2 = SdSegment(xz, float2(2.25, 6.2), float2(-0.65, 10.2));
                float dPathN3 = SdSegment(xz, float2(-0.65, 10.2), float2(2.40, 15.2));
                float dNorthPath = min(min(dPathN0, dPathN1), min(dPathN2, dPathN3));

                // Slightly wider, warmer ochre dirt trail exiting Gate Zero toward meandering river
                float basePathHW = lerp(2.45, 3.15, smoothstep(1.0, 11.0, xz.y));
                float riverCZ = SampleBaseRiverCenterZ(xz.x);
                float riverHW = SampleBaseRiverHalfWidth(xz.x);
                float northPathMask = (1.0 - smoothstep(basePathHW - 0.55 + nEdge * 0.82, basePathHW + 0.82 + nEdge * 0.82, dNorthPath))
                                    * smoothstep(-3.8, -1.8, xz.y)
                                    * (1.0 - smoothstep(riverCZ - riverHW - 0.8, riverCZ - riverHW + 1.8, xz.y));

                half3 roadA = SAMPLE_TEXTURE2D(_RoadMap, sampler_RoadMap, xz * 0.11).rgb;
                half3 roadB = SAMPLE_TEXTURE2D(_RoadMap, sampler_RoadMap, xz * 0.052 + float2(0.21, 0.67)).rgb;
                half northWarm = (half)smoothstep(-0.5, 2.0, xz.y);
                half3 roadTintWarm = lerp(half3(1.12h, 1.01h, 0.86h), half3(1.20h, 1.06h, 0.84h), northWarm);
                half3 roadCol = lerp(roadA, roadB, 0.32h) * _TintRoad.rgb * roadTintWarm;
                half3 pebbleCol = SAMPLE_TEXTURE2D(_PebbleMap, sampler_PebbleMap, xz * 0.18).rgb;

                // Subtle scattered pale pebbles embedded inside north dirt trail
                float2 rpCell = floor(xz * 2.2);
                float2 rpLocal = frac(xz * 2.2) - 0.5;
                float rpSeed = Hash21(rpCell + float2(4.2, 17.8));
                float rpDist = length(rpLocal - float2(Hash21(rpCell + 1.3) - 0.5, Hash21(rpCell + 9.1) - 0.5) * 0.45);
                float rpDot = (1.0 - smoothstep(0.08, 0.18, rpDist)) * step(0.84, rpSeed);
                roadCol = lerp(roadCol, pebbleCol * half3(1.18h, 1.13h, 1.04h), (half)(rpDot * 0.45));

                half3 groundCol = lerp(grassCol, roadCol, (half)northPathMask);
                half pathBorder = (half)(northPathMask * (1.0 - northPathMask) * 4.0);
                // Worn dirt rim AO + scattered stones along path border
                groundCol *= (1.0h - pathBorder * 0.22h);
                groundCol = lerp(groundCol, pebbleCol * half3(0.95h, 0.90h, 0.80h), pathBorder * 0.26h);

                // Soft shoreline sand/pebble tint when ground meets SampleBaseRiverCenterZ
                float riverSouthEdge = riverCZ - riverHW + nEdge * 0.55;
                float riverNorthEdge = riverCZ + riverHW + nEdge * 0.55;
                float bankBand = smoothstep(riverSouthEdge - 2.2, riverSouthEdge + 0.6, xz.y)
                               * (1.0 - smoothstep(riverNorthEdge - 0.6, riverNorthEdge + 2.2, xz.y));
                groundCol = lerp(groundCol, pebbleCol * half3(1.06h, 1.00h, 0.90h), (half)(bankBand * 0.78));

                // Organic warm dirt trail extending south from hub edge to southern spawn (replaces sharp flagstone rectangle)
                float dSouthWalk = SdSegment(xz, float2(0.0, anchor.y - hubR + 0.4), float2(0.0, -31.8));
                float southPathMask = 1.0 - smoothstep(1.35 + nEdge * 0.65, 2.25 + nEdge * 0.65, dSouthWalk);
                float southStoneMask = saturate(southPathMask);

                half3 southRoadTint = roadCol * half3(1.06h, 1.00h, 0.92h);
                half3 southTrailCol = lerp(southRoadTint, pebbleCol * half3(1.04h, 0.98h, 0.88h), (half)(smoothstep(0.45, 0.85, nMoss) * 0.35));

                // 4 discreet rounded stepping stones along the south dirt trail
                float sStep1 = 1.0 - smoothstep(0.55, 0.85, length((xz - float2(-0.35, -28.0)) * float2(0.92, 1.15)));
                float sStep2 = 1.0 - smoothstep(0.50, 0.78, length((xz - float2(0.42, -29.3)) * float2(1.05, 0.90)));
                float sStep3 = 1.0 - smoothstep(0.58, 0.88, length((xz - float2(-0.22, -30.5)) * float2(0.95, 1.10)));
                float sStep4 = 1.0 - smoothstep(0.46, 0.74, length((xz - float2(0.32, -31.5)) * float2(1.10, 0.92)));
                float stepStoneMask = saturate(max(max(sStep1, sStep2), max(sStep3, sStep4)));
                half3 stepStoneCol = pebbleCol * half3(1.18h, 1.14h, 1.05h);

                groundCol = lerp(groundCol, southTrailCol, (half)southStoneMask);
                groundCol = lerp(groundCol, stepStoneCol, (half)(stepStoneMask * southStoneMask * 0.82));
                half southBorderAO = (half)(southStoneMask * (1.0 - southStoneMask) * 4.0);
                groundCol *= (1.0h - southBorderAO * 0.14h);

                // Discreet wildflowers + clover tufts (white / gold / lavender) outside roads, shoreline & metal
                float2 flCell = floor(xz * 1.75);
                float2 flLocal = frac(xz * 1.75) - 0.5;
                float flSeed = Hash21(flCell + float2(7.3, 19.1));
                float flJitterX = (Hash21(flCell + float2(1.7, 5.2)) - 0.5) * 0.48;
                float flJitterY = (Hash21(flCell + float2(9.4, 3.1)) - 0.5) * 0.48;
                float flDist = length(flLocal - float2(flJitterX, flJitterY));
                float flDot = (1.0 - smoothstep(0.055, 0.145, flDist)) * step(0.835, flSeed);
                float flPick = Hash21(flCell + float2(23.1, 11.7));
                half3 flWhite = half3(0.98h, 0.96h, 0.89h);
                half3 flYellow = half3(0.99h, 0.83h, 0.25h);
                half3 flPurple = half3(0.75h, 0.56h, 0.98h);
                half3 flCol = (flPick < 0.42) ? flWhite : ((flPick < 0.78) ? flYellow : flPurple);
                groundCol = lerp(groundCol, flCol, (half)(flDot * (1.0 - northPathMask) * (1.0 - southStoneMask) * (1.0 - bankBand) * 0.90));

                // -----------------------------------------------------------
                // 2. High-Contrast Slate-Silver Metallic Hub + Beveled Rings + #00D4FF Conduits
                // -----------------------------------------------------------
                float2 relHub = xz - anchor;
                float dHub = length(relHub);
                float angHub = atan2(relHub.y, relHub.x); // [-pi, pi]

                float2 l1 = float2(-14.0, -22.0); // Race / Skins (violet)
                float2 l2 = float2( 14.0, -22.0); // Weapons Bench (amber)
                float2 l3 = float2(-15.0,  -8.0); // Ranking / Archive (cyan)
                float2 l4 = float2( 15.0,  -8.0); // Training Dummy (orange)
                float lobeR = 4.4;

                float dL1 = length(xz - l1) - lobeR;
                float dL2 = length(xz - l2) - lobeR;
                float dL3 = length(xz - l3) - lobeR;
                float dL4 = length(xz - l4) - lobeR;

                float bHalfW = 1.68;
                float dB1 = SdSegment(xz, anchor, l1) - bHalfW;
                float dB2 = SdSegment(xz, anchor, l2) - bHalfW;
                float dB3 = SdSegment(xz, anchor, l3) - bHalfW;
                float dB4 = SdSegment(xz, anchor, l4) - bHalfW;

                float dCenter = dHub - hubR;
                float dLobes = min(min(dL1, dL2), min(dL3, dL4));
                float dBridges = min(min(dB1, dB2), min(dB3, dB4));
                float dMetal = SmoothMin(dCenter, SmoothMin(dLobes, dBridges, 0.45), 0.55);

                float metalMask = 1.0 - smoothstep(-0.14, 0.14, dMetal);
                float outerDarkLip = (1.0 - smoothstep(0.0, 0.36, abs(dMetal - 0.14))) * (1.0 - smoothstep(0.45, 0.90, dMetal));
                float junctionAO = (1.0 - smoothstep(-0.05, 1.45, max(0.0, dMetal))) * (1.0 - metalMask);
                float mossCreep = smoothstep(0.52, 0.82, nMoss) * (1.0 - smoothstep(-0.32, 0.25, abs(dMetal))) * 0.44;

                // Brushed slate radial steel panels (12 alternating sectors with deep machined seams)
                float radialStreak = ValueNoise2D(float2(dHub * 2.4, angHub * 4.5)) - 0.5;
                float sectorIdx = floor((angHub + PI) / (TWO_PI / 12.0));
                float sectorAlt = frac(sectorIdx * 0.5) * 2.0;
                float sectorFrac = frac((angHub + PI) / (TWO_PI / 12.0));
                float radialSeamDist = min(sectorFrac, 1.0 - sectorFrac) * (TWO_PI / 12.0) * max(dHub, 0.6);
                float radialSeam = (1.0 - smoothstep(0.035, 0.125, radialSeamDist)) * step(4.0, dHub) * (1.0 - smoothstep(hubR - 0.55, hubR - 0.20, dHub));
                float radialGlow = (1.0 - smoothstep(0.018, 0.068, radialSeamDist))
                                 * step(4.4, dHub) * step(dHub, hubR - 1.05)
                                 * (1.0 - step(0.1, frac(sectorIdx / 3.0)));

                // Paired dark groove + bright brushed-silver chamfered concentric rings
                float ringLightA = RingBand(dHub, 4.18, 0.22, 0.05);
                float ringDarkA  = RingBand(dHub, 3.88, 0.14, 0.04);
                float ringLightB = RingBand(dHub, 6.45, 0.22, 0.05);
                float ringDarkB  = RingBand(dHub, 6.18, 0.13, 0.04);
                float ringLightC = RingBand(dHub, 9.35, 0.26, 0.06);
                float ringDarkC  = RingBand(dHub, 9.02, 0.15, 0.04);
                float ringLightD = RingBand(dHub, hubR - 0.48, 0.40, 0.08);
                float ringDarkD  = RingBand(dHub, hubR - 0.88, 0.14, 0.04);

                // Razor-sharp #00D4FF cyan emissive conduits
                float ringGlow1 = RingBand(dHub, 4.50, 0.068, 0.024);
                float ringGlow2 = RingBand(dHub, 6.76, 0.058, 0.022);
                float ringGlow3 = RingBand(dHub, 9.68, 0.064, 0.024);
                float ringGlowOuter = RingBand(dHub, hubR - 1.08, 0.060, 0.024);

                half3 plateDark = _MetallicColor.rgb * 0.56h;
                half3 plateMid = _MetallicColor.rgb * (half)(0.92 + sectorAlt * 0.14 + radialStreak * 0.08 + nMicro * 0.04);
                half3 metalCol = plateMid;

                // Recessed dark slate deck bands between chamfered rings
                half innerDeck = (half)(smoothstep(4.2, 4.5, dHub) * (1.0 - smoothstep(6.1, 6.4, dHub)));
                half outerDeck = (half)(smoothstep(9.5, 9.8, dHub) * (1.0 - smoothstep(hubR - 1.0, hubR - 0.65, dHub)));
                metalCol = lerp(metalCol, plateDark * 0.82h, innerDeck * 0.55h + outerDeck * 0.42h);

                // Dark chamfer grooves then bright silver highlights
                half grooveMask = (half)saturate(max(max(ringDarkA, ringDarkB), max(ringDarkC, ringDarkD)));
                metalCol = lerp(metalCol, plateDark * 0.42h, grooveMask * 0.85h);

                half trimMask = (half)saturate(max(max(ringLightA, ringLightB), max(ringLightC, ringLightD)));
                metalCol = lerp(metalCol, _TrimColor.rgb, trimMask * 0.88h);

                // Deep radial panel seams
                metalCol = lerp(metalCol, plateDark * 0.36h, (half)(radialSeam * 0.85));

                // Lobe plates & chamfered dual rings matching 03b stations
                float dLobeMinEdge = min(min(abs(dL1 + 0.36), abs(dL2 + 0.36)), min(abs(dL3 + 0.36), abs(dL4 + 0.36)));
                float dLobeGroove = min(min(abs(dL1 + 0.64), abs(dL2 + 0.64)), min(abs(dL3 + 0.64), abs(dL4 + 0.64)));
                metalCol = lerp(metalCol, plateDark * 0.44h, (half)((1.0 - smoothstep(0.08, 0.16, dLobeGroove)) * 0.72));
                metalCol = lerp(metalCol, _TrimColor.rgb, (half)((1.0 - smoothstep(0.16, 0.29, dLobeMinEdge)) * 0.90));

                // Radial bridge beveled edges & central glowing conduit
                float dBridgeCenterLine = min(min(abs(dB1 + bHalfW), abs(dB2 + bHalfW)), min(abs(dB3 + bHalfW), abs(dB4 + bHalfW)));
                float bridgeTrim = (1.0 - smoothstep(0.12, 0.26, abs(dBridges + 0.22))) * step(hubR - 0.6, dHub) * step(0.15, dLobes);
                float bridgeGlow = (1.0 - smoothstep(0.042, 0.095, dBridgeCenterLine)) * step(hubR - 0.7, dHub) * step(0.25, dLobes);
                metalCol = lerp(metalCol, _TrimColor.rgb, (half)(bridgeTrim * 0.88));

                // Darkened beveled edge meeting the grass
                float edgeDarken = (1.0 - smoothstep(-0.34, 0.08, dMetal)) * smoothstep(-0.58, -0.02, dMetal);
                metalCol = lerp(metalCol, plateDark * 0.36h, (half)(edgeDarken * 0.65));

                // Crisp emissive conduits (#00D4FF cyan core + station-matched lobe accents)
                float pulse = 0.92 + 0.08 * sin(t * 1.9);
                half3 cyanGlow = _GlowColor.rgb * (half)(pulse * 1.28);
                half3 violetAccent = half3(0.68h, 0.42h, 1.0h) * (half)((0.94 + 0.06 * sin(t * 2.1 + 1.1)) * 1.18);
                half3 amberAccent = half3(1.0h, 0.72h, 0.22h) * (half)((0.94 + 0.06 * sin(t * 2.3 + 2.2)) * 1.18);
                half3 orangeAccent = half3(1.0h, 0.50h, 0.16h) * (half)((0.94 + 0.06 * sin(t * 2.0 + 3.4)) * 1.18);

                half gL1 = (half)((1.0 - smoothstep(0.042, 0.095, abs(dL1 + 0.84))) * step(dL1, 0.2));
                half gL2 = (half)((1.0 - smoothstep(0.042, 0.095, abs(dL2 + 0.84))) * step(dL2, 0.2));
                half gL3 = (half)((1.0 - smoothstep(0.042, 0.095, abs(dL3 + 0.84))) * step(dL3, 0.2));
                half gL4 = (half)((1.0 - smoothstep(0.042, 0.095, abs(dL4 + 0.84))) * step(dL4, 0.2));

                float hubGlowMask = saturate(max(max(ringGlow1, ringGlow2), max(ringGlow3, ringGlowOuter)));
                hubGlowMask = max(hubGlowMask, radialGlow * 0.95);
                hubGlowMask = max(hubGlowMask, bridgeGlow * 0.98);
                half3 emissive = cyanGlow * (half)hubGlowMask;
                emissive += violetAccent * gL1;
                emissive += amberAccent * gL2;
                emissive += cyanGlow * (gL3 * 0.92h);
                emissive += orangeAccent * gL4;
                emissive *= (half)saturate(metalMask);
                emissive *= (half)(1.0 - mossCreep * 0.72);

                groundCol *= (half)(1.0 - junctionAO * 0.36);
                half3 albedo = lerp(groundCol, metalCol, (half)metalMask);
                albedo = lerp(albedo, plateDark * 0.32h, (half)(outerDarkLip * 0.74));
                albedo = lerp(albedo, mossWarm * 0.76h, (half)(mossCreep * 0.78));

                // Gentle broad sunlight cloud sweep across island
                albedo *= (half)(0.92 + nSunGlade * 0.16);

                // -----------------------------------------------------------
                // 3. Mobile-safe Metallic / Roughness Lighting + Micro-Normal Terrain Relief
                // -----------------------------------------------------------
                half3 normalWS = normalize(input.normalWS);
                float hC = Fbm2(xz * 0.24 + float2(5.1, 11.3));
                float hX = Fbm2((xz + float2(0.35, 0.0)) * 0.24 + float2(5.1, 11.3));
                float hZ = Fbm2((xz + float2(0.0, 0.35)) * 0.24 + float2(5.1, 11.3));
                float reliefWeight = (1.0 - metalMask) * (1.0 - southStoneMask * 0.75);
                normalWS = normalize(normalWS + half3((half)((hC - hX) * 0.52 * reliefWeight), 0.0h, (half)((hC - hZ) * 0.52 * reliefWeight)));
                half3 viewDirWS = normalize(GetWorldSpaceViewDir(input.positionWS));

                float4 shadowCoord = TransformWorldToShadowCoord(input.positionWS, false);
                Light mainLight = GetMainLight(shadowCoord, true, false);
                half shadowAtten = mainLight.shadowAttenuation * mainLight.distanceAttenuation;

                half ndotl = saturate(dot(normalWS, mainLight.direction));
                half ndotv = saturate(dot(normalWS, viewDirWS));

                half metallicMask = (half)saturate(metalMask * (1.0 - mossCreep * 0.85));
                half effSmoothness = lerp(0.12h, max(_Smoothness, 0.50h), metallicMask);
                half effMetallic = lerp(0.0h, 0.74h, metallicMask);

                half3 diffuseAlbedo = albedo * (1.0h - effMetallic * 0.56h);
                half3 specColor = lerp(half3(0.04h, 0.04h, 0.04h), lerp(_TrimColor.rgb, albedo, 0.40h), effMetallic);

                half3 diffuse = mainLight.color * (ndotl * shadowAtten);
                half3 ambient = SampleSHPixel(input.vertexSH, normalWS);

                half3 halfVec = normalize(mainLight.direction + viewDirWS);
                half specPower = exp2(10.0h * effSmoothness + 1.5h);
                half specTerm = pow(max(saturate(dot(normalWS, halfVec)), 1e-4h), specPower) * lerp(0.22h, 1.05h, effSmoothness);
                half3 spec = mainLight.color * specColor * (specTerm * ndotl * shadowAtten);

                // Cool metallic Fresnel rim sheen distinguishing bevels from grass
                half fresnel = pow(max(1.0h - ndotv, 1e-4h), 3.8h) * effMetallic * 0.42h;
                half3 sheen = lerp(ambient, _TrimColor.rgb, 0.62h) * fresnel;

                half3 color = diffuseAlbedo * (ambient + diffuse) + spec + sheen + emissive;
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
                half4 _MetallicColor;
                half4 _TrimColor;
                half4 _GlowColor;
                float4 _AnchorPos;
                float _HubRadius;
                float _GrassScale;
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
