Shader "Diesel/VolumetricClouds_WebGL"
{
    Properties
    {
        _CloudScale      ("Масштаб облаков", Float) = 1.0
        _CloudDetail     ("Детализация", Float) = 1.7
        _CloudSpeed      ("Скорость ветра", Float) = 1.0
        _CloudHeight     ("Высота слоя", Float) = 1.0
        _CloudThickness  ("Толщина слоя", Float) = 2.0
        _CloudCoverage   ("Плотность покрытия", Range(0, 1)) = 0.45
        _CloudDensity    ("Плотность облаков", Float) = 1.0
        _MarchSteps      ("Шагов марча", Range(4, 8)) = 6

        _UseGlobalSun   ("Солнце от DayNightCycle", Range(0, 1)) = 1
        _SunColor       ("Цвет солнца", Color) = (1.00, 0.94, 0.78, 1)
        _SunIntensity   ("Яркость диска", Range(0, 8)) = 3.0
        _SunSize        ("Размер диска", Range(0.002, 0.30)) = 0.05
        _SunGlow        ("Свечение вокруг", Range(0, 3)) = 0.5
        _SunGlowSize    ("Ширина свечения", Range(0.02, 1.50)) = 0.40
        _SunScreenScale ("Отступ диска от края", Range(0.50, 1.00)) = 0.90
        _SunElevation   ("Высота над горизонтом", Range(-0.5, 1.5)) = 0.6

        _MoonColor      ("Цвет луны", Color) = (0.84, 0.88, 1.00, 1)
        _MoonIntensity  ("Яркость диска луны", Range(0, 8)) = 1.7
        _MoonSize       ("Размер диска луны", Range(0.002, 0.30)) = 0.045
        _MoonGlow       ("Свечение вокруг луны", Range(0, 3)) = 0.30
        _MoonGlowSize   ("Ширина свечения луны", Range(0.02, 1.50)) = 0.28

        _BelowFade      ("Глубина затухания под горизонтом", Range(0.05, 1.00)) = 0.45
        _LightAngle      ("Азимут солнца", Float) = 0.6
        _LightScatter    ("Рассеивание", Range(0, 4)) = 1.2
        _FadeStart       ("Начало затухания", Float) = 12.0
        _FadeEnd         ("Конец затухания", Float) = 30.0
        _PixelSize       ("Размер пикселя, экранных px", Range(1, 16)) = 4.0
        _SkyBands        ("Полос неба", Range(2, 128)) = 128.0

        _SkyZenith       ("Небо, зенит", Color) = (0.16, 0.35, 0.62, 1)
        _SkyHorizon      ("Небо, горизонт", Color) = (0.72, 0.82, 0.90, 1)
        _HorizonHeight   ("Высота горизонта", Range(-1, 1)) = 0.4

        _NightStrength   ("Сила ночи", Range(0, 1)) = 1.0
        _NightAmbient    ("Ночная подсветка", Color) = (0.32, 0.32, 0.38, 1)
        _NightZenith     ("Ночь, зенит", Color) = (0.09, 0.098, 0.138, 1)
        _NightHorizon    ("Ночь, горизонт", Color) = (0.205, 0.22, 0.256, 1)
        _TwilightStrength ("Сила заката", Range(0, 1)) = 0.7
        _TwilightColor   ("Цвет заката", Color) = (1.00, 0.62, 0.38, 1)

        _TerrainSpeed    ("Скорость сдвига рельефа", Float) = 0.02
        _TerrainSeed     ("Сид рельефа", Float) = 0.0
        _TerrainBase     ("Базовая линия рельефа", Float) = 0.30
        _TerrainPixel    ("Размер пикселя рельефа, px", Float) = 5.0

        _ParallaxHills   ("Параллакс холмов", Float) = 0.025
        _ParallaxClouds  ("Параллакс облаков", Float) = 0.008
        _ParallaxZoomRef ("Опорный зум для параллакса", Range(0.5, 10)) = 2.5
        _ParallaxFront   ("Параллакс переднего холма", Float) = 0.04

        _HillFadeDepth   ("Глубина затемнения холма", Float) = 0.35
        _HillFadeColor   ("Цвет темноты холма", Color) = (0.05, 0.06, 0.10, 1)

        _FillFreq        ("Частота шума в холме", Float) = 2.0
        _FillSteps       ("Ступеней тона в холме", Float) = 4.0
        _FillDark        ("Тон холма, тень", Float) = 0.84
        _FillLight       ("Тон холма, свет", Float) = 1.16

        _HillNearHeight  ("Высота ближнего холма", Float) = 0.16
        _HillNearScale   ("Масштаб ближнего холма", Float) = 2.4
        _HillNearSpeed   ("Общий множитель скорости холма", Float) = 1.0
        _HillNearRough   ("Изломы ближнего холма", Float) = 0.45
        _HillNearColor   ("Цвет ближнего холма", Color) = (0.28, 0.36, 0.34, 1)
        _HillAlpha       ("Прозрачность ближнего холма", Range(0, 1)) = 1.0

        _TreeDensity   ("Плотность деревьев", Range(0, 1)) = 0.5
        _TreeSectors   ("Секторов деревьев", Range(8, 128)) = 48
        _TreeOffset    ("Сдвиг высоты деревьев", Range(-0.3, 0.3)) = 0.0
        _TreeHeight    ("Высота деревьев", Float) = 0.06
        _TreeWidth     ("Ширина деревьев", Float) = 0.6
        _TreeDark      ("Темнота силуэта", Range(0, 1)) = 0.5
        _TreeAlpha     ("Прозрачность деревьев", Range(0, 1)) = 1.0
        _TreeSeed      ("Сид деревьев", Float) = 0.0

        _FrontBase     ("Базовая линия переднего холма", Float) = 0.22
        _FrontHeight   ("Высота переднего холма", Float) = 0.12
        _FrontScale    ("Масштаб переднего холма", Float) = 1.8
        _FrontRough    ("Изломы переднего холма", Float) = 0.4
        _FrontColor    ("Цвет переднего холма", Color) = (0.33, 0.40, 0.34, 1)
        _FrontHillAlpha ("Прозрачность переднего холма", Range(0, 1)) = 1.0

        _RidgeNoiseSpeed ("Скорость шума силуэта, px/с", Float) = 6.0
        _FillNoiseSpeed  ("Скорость шума заливки, px/с", Float) = 3.0
        _FillNoiseDriftY ("Сдвиг заливки по вертикали, px/с", Float) = 1.5

        _CloudBase       ("Облака, низ", Color) = (0.55, 0.60, 0.68, 1)
        _CloudTop        ("Облака, верх", Color) = (1.00, 1.00, 1.00, 1)
        _CloudLight      ("Облака, свет", Color) = (1.00, 0.95, 0.82, 1)
        _CloudFar        ("Облака вдали", Color) = (0.22, 0.25, 0.33, 1)
        _FarDarken       ("Затемнение вдали", Range(0, 1)) = 0.75

        _NoiseTex        ("Noise Texture (R)", 2D) = "gray" {}
        
        [HideInInspector] _MainTex ("MainTex", 2D) = "white" {}
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "IgnoreProjector"="True" }
        Pass
        {
            Name "CloudsUnlit"
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off ZWrite Off ZTest Always Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.0

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "SkySun.hlsl"

            float _CloudScale, _CloudDetail, _CloudSpeed, _CloudCoverage, _CloudDensity, _CloudHeight, _CloudThickness, _MarchSteps;
            float _LightAngle, _UseGlobalSun, _LightScatter, _SunIntensity, _SunSize, _SunGlow, _SunGlowSize, _SunScreenScale, _SunElevation;
            float _MoonIntensity, _MoonSize, _MoonGlow, _MoonGlowSize, _BelowFade, _FadeStart, _FadeEnd, _HorizonHeight, _PixelSize, _SkyBands;
            float _NightStrength, _TwilightStrength, _TerrainSpeed, _TerrainSeed, _TerrainBase, _TerrainPixel;
            float _ParallaxHills, _ParallaxClouds, _ParallaxZoomRef, _ParallaxFront, _HillFadeDepth;
            float _FillFreq, _FillSteps, _FillDark, _FillLight;
            float _HillNearHeight, _HillNearScale, _HillNearSpeed, _HillNearRough, _HillAlpha;
            float _TreeDensity, _TreeSectors, _TreeOffset, _TreeHeight, _TreeWidth, _TreeDark, _TreeAlpha, _TreeSeed;
            float _FrontBase, _FrontHeight, _FrontScale, _FrontRough, _FrontHillAlpha;
            float _RidgeNoiseSpeed, _FillNoiseSpeed, _FillNoiseDriftY, _FarDarken;
            
            half4 _SunColor, _MoonColor, _SkyZenith, _SkyHorizon, _NightAmbient, _NightZenith, _NightHorizon, _TwilightColor;
            half4 _HillFadeColor, _HillNearColor, _FrontColor, _CloudBase, _CloudTop, _CloudLight, _CloudFar;
            float4 _SkySunAzEl;

            TEXTURE2D(_NoiseTex); SAMPLER(sampler_NoiseTex);
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; float4 screenPos : TEXCOORD0; float2 sunMoonVis : TEXCOORD1; };

            float hash1(float2 p) {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float noise(float2 p) {
                float2 i = floor(p); float2 f = frac(p);
                float2 u = f * f * (3.0 - 2.0 * f);
                float a = hash1(i), b = hash1(i + float2(1,0)), c = hash1(i + float2(0,1)), d = hash1(i + float2(1,1));
                return lerp(lerp(a,b,u.x), lerp(c,d,u.x), u.y);
            }

            float2 ParallaxOffset(float strength) {
                if (strength <= 0.0) return float2(0,0);
                float refOrtho = max(_ParallaxZoomRef, 0.0001);
                float aspect = _ScreenParams.x / max(_ScreenParams.y, 1.0);
                float2 worldToUv = float2(1.0 / (2.0 * refOrtho * aspect), 1.0 / (2.0 * refOrtho));
                float2 offset = _WorldSpaceCameraPos.xy * strength * worldToUv;
                offset.y = clamp(offset.y, -0.06, 0.06);
                return offset;
            }

            float cloudDensity(float3 pos, float time) {
                float2 uv = pos.xz / _CloudScale;
                uv += float2(time * _CloudSpeed * 0.08, time * _CloudSpeed * 0.03);
                uv += ParallaxOffset(_ParallaxClouds);
                
                float n1 = SAMPLE_TEXTURE2D_LOD(_NoiseTex, sampler_NoiseTex, uv * 0.1, 0).r;
                float n2 = SAMPLE_TEXTURE2D_LOD(_NoiseTex, sampler_NoiseTex, uv * _CloudDetail * 0.1 + float2(100,-50), 0).r;
                float n = lerp(n1, n2, 0.35);

                float h = (pos.y - _CloudHeight) / _CloudThickness;
                float profile = smoothstep(0.0, 0.25, h) * (1.0 - smoothstep(0.7, 1.0, h));
                float fade = 1.0 - smoothstep(_FadeStart, _FadeEnd, length(pos));
                return max(smoothstep(_CloudCoverage, 1.0, n) * profile * _CloudDensity * fade, 0.0);
            }

            float sunVisibility(float3 sunDir, float time) {
                float horizon = smoothstep(0.0, 0.15, sunDir.y);
                if (horizon <= 0.001) return 1.0;
                float t = (_CloudHeight + _CloudThickness * 0.5) / max(sunDir.y, 0.01);
                float d = cloudDensity(sunDir * t, time);
                return lerp(1.0, exp(-d * 2.5), horizon);
            }

            float3 skyGradient(float height, float dayBlend) {
                float t = pow(clamp(height, 0.0, 1.0), 0.45);
                float bands = max(2.0, floor(_SkyBands));
                t = clamp(floor(t * bands) / (bands - 1.0), 0.0, 1.0);
                float3 day = lerp(_SkyHorizon.rgb, _SkyZenith.rgb, t);
                float3 night = lerp(_NightHorizon.rgb, _NightZenith.rgb, t);
                return lerp(night, day, clamp(dayBlend, 0.0, 1.0));
            }

            float RidgeLine(float2 p, float baseY, float amp, float scale, float rough, float seed, float drift, float rowStep) {
                float2 q = float2(p.x * scale + drift, seed);
                float n = noise(q + float2(seed, seed * 1.3));
                return floor((baseY + (n - 0.5) * amp) / rowStep) * rowStep;
            }

            float3 HillFill(float2 p, half3 tint, float scale, float seed, float driftX, float driftY) {
                float2 q = float2(p.x * scale + driftX, p.y * scale + driftY);
                float n = clamp(noise(q + float2(seed, seed * 1.3)), 0.0, 1.0);
                float steps = max(_FillSteps, 1.0);
                if (steps > 2.0) n = floor(n * (steps - 1.0) + 0.5) / (steps - 1.0);
                return tint * lerp(_FillDark, _FillLight, n);
            }

            float BelowLine(float v, float edge) { return step(v, edge); }

            float3 FadeBelow(float3 c, float v, float edge, float depth) {
                if (depth <= 0.0) return c;
                float t = saturate((edge - v) / depth);
                float steps = max(_FillSteps, 1.0);
                if (steps > 2.0) t = floor(t * (steps - 1.0) + 0.5) / (steps - 1.0);
                return lerp(c, _HillFadeColor.rgb, t);
            }

            float2 TerrainGrid(float size) { return max(floor(_ScreenParams.xy / max(size, 1.0)), float2(1,1)); }
            float2 SnapPixel(float2 uv, float size) { float2 grid = TerrainGrid(size); return floor(uv * grid) / grid; }
            float PixelDrift(float time, float speedPx, float gridX) { return gridX > 0.0 ? time * speedPx / gridX : 0.0; }
            float TerrainRow(float size) { return 1.0 / max(floor(_ScreenParams.y / max(size, 1.0)), 1.0); }

            float TreeMask(float2 p, float drift, float row) {
                if (_TreeDensity <= 0.001) return 0.0;
                float sectors = max(2.0, floor(_TreeSectors));
                float baseCol = floor(p.x * sectors);
                float mask = 0.0;
                for (int d = -1; d <= 1; d++) {
                    float colIdx = baseCol + (float)d;
                    float r0 = hash1(float2(colIdx, _TreeSeed));
                    if (r0 >= _TreeDensity) continue;
                    float r1 = hash1(float2(colIdx, _TreeSeed + 1.0));
                    float r2 = hash1(float2(colIdx, _TreeSeed + 2.0));
                    float r3 = hash1(float2(colIdx, _TreeSeed + 3.0));
                    
                    float cx = (colIdx + 0.5 + (r1 - 0.5) * 0.6) / sectors;
                    float baseY = RidgeLine(float2(cx, 0.0), _TerrainBase, _HillNearHeight, _HillNearScale, _HillNearRough, _TerrainSeed + 9.0, drift, row) + _TreeOffset;
                    float halfW = max(_TreeWidth, 0.001) * 0.02 * (0.7 + r2 * 0.9);
                    float h = max(_TreeHeight, 0.001) * (0.75 + r3 * 0.5);
                    float t = (p.y - baseY) / h;
                    if (t <= 0.0 || t > 1.0) continue;
                    float halfWAt = max(halfW * lerp(1.0, 0.05, t), 0.001);
                    mask = max(mask, step(abs(p.x - cx), halfWAt));
                }
                return mask;
            }

            Varyings Vert(Attributes input) {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.screenPos = ComputeScreenPos(output.positionCS);
                float sunAzimuth = _UseGlobalSun > 0.5 && _SkySunAzEl.w > 0.5 ? _SkySunAzEl.x : _LightAngle;
                float sunElev = _UseGlobalSun > 0.5 && _SkySunAzEl.w > 0.5 ? _SkySunAzEl.y : _SunElevation;
                float3 sunDir = SkySunDir(sunAzimuth, sunElev);
                output.sunMoonVis.x = sunVisibility(sunDir, _Time.y);
                output.sunMoonVis.y = sunVisibility(-sunDir, _Time.y);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target {
                float2 uv = input.screenPos.xy / input.screenPos.w;
                float aspect = _ScreenParams.x / max(_ScreenParams.y, 1.0);
                float time = _Time.y;
                
                float2 pixelUV = uv;
                if (_PixelSize > 1.0) {
                    float2 grid = max(floor(_ScreenParams.xy / max(_PixelSize, 1.0)), float2(1,1));
                    pixelUV = floor(uv * grid) / grid;
                }

                bool globalSun = _UseGlobalSun > 0.5 && _SkySunAzEl.w > 0.5;
                float sunAzimuth = globalSun ? _SkySunAzEl.x : _LightAngle;
                float sunElev = globalSun ? _SkySunAzEl.y : _SunElevation;
                float3 sunDir = SkySunDir(sunAzimuth, sunElev);
                float dayness = globalSun ? _SkySunAzEl.z : smoothstep(-0.25, 0.35, sunDir.y);
                float nightAmt = (1.0 - dayness) * _NightStrength;
                float3 nightTint = lerp(float3(1,1,1), _NightAmbient.rgb, nightAmt);

                float speedScale = _TerrainSpeed * _HillNearSpeed;
                float row = TerrainRow(_TerrainPixel);
                float2 grid = TerrainGrid(_TerrainPixel);
                float drift = PixelDrift(time, _RidgeNoiseSpeed * speedScale, grid.x);
                float fillX = PixelDrift(time, _FillNoiseSpeed * speedScale, grid.x);
                float fillY = PixelDrift(time, _FillNoiseDriftY * speedScale, grid.y);

                float2 frontPar = ParallaxOffset(_ParallaxFront);
                float2 ftp = uv + frontPar;
                float2 ftpx = SnapPixel(ftp, _TerrainPixel);
                float frontLine = RidgeLine(ftp, _FrontBase, _FrontHeight, _FrontScale, _FrontRough, _TerrainSeed + 53.0, drift, row);
                float frontMask = BelowLine(ftp.y, frontLine) * saturate(_FrontHillAlpha);

                if (frontMask >= 1.0) {
                    float3 frontFill = HillFill(ftpx, _FrontColor.rgb, _FrontScale * _FillFreq, _TerrainSeed + 61.0, fillX, fillY);
                    frontFill = FadeBelow(frontFill, ftpx.y, frontLine, _HillFadeDepth) * nightTint;
                    return half4(frontFill, 1.0);
                }

                float2 hillPar = ParallaxOffset(_ParallaxHills);
                float2 tp = uv + hillPar;
                float2 tpx = SnapPixel(tp, _TerrainPixel);
                float nearLine = RidgeLine(tp, _TerrainBase, _HillNearHeight, _HillNearScale, _HillNearRough, _TerrainSeed + 9.0, drift, row);
                float nearMask = BelowLine(tp.y, nearLine) * saturate(_HillAlpha);

                float3 col = float3(0,0,0);
                if (nearMask < 1.0) {
                    float3 rd = normalize(float3((pixelUV.x * 2.0 - 1.0) * aspect * 0.6, pixelUV.y * 2.0 - 1.0 + _HorizonHeight, 1.0));
                    float twilight = (1.0 - smoothstep(0.0, 0.30, abs(sunDir.y))) * _TwilightStrength;

                    float2 sunUV = float2(sunDir.x, sunDir.y) * 0.5 + 0.5;
                    if (_UseGlobalSun > 0.5) sunUV = 0.5 + (sunUV - 0.5) * _SunScreenScale;
                    float sunDist = length((pixelUV - sunUV) * float2(aspect, 1.0));
                    float disk = 1.0 - smoothstep(_SunSize * 0.65, _SunSize, sunDist);
                    float halo = exp(-sunDist / max(_SunGlowSize, 0.0001));

                    float3 moonDir = -sunDir;
                    float2 moonUV = float2(moonDir.x, moonDir.y) * 0.5 + 0.5;
                    if (_UseGlobalSun > 0.5) moonUV = 0.5 + (moonUV - 0.5) * _SunScreenScale;
                    float moonDist = length((pixelUV - moonUV) * float2(aspect, 1.0));
                    float moonDisk = 1.0 - smoothstep(_MoonSize * 0.65, _MoonSize, moonDist);
                    float moonHalo = exp(-moonDist / max(_MoonGlowSize, 0.0001));

                    float skyHeight = rd.y * 0.5 + 0.5;
                    col = skyGradient(skyHeight, lerp(1.0, dayness, _NightStrength));
                    float horizonMask = 1.0 - smoothstep(0.0, 0.42, skyHeight - 0.5);
                    col = lerp(col, col * _TwilightColor.rgb, twilight * horizonMask);

                    float t0 = _CloudHeight / rd.y;
                    float t1 = (_CloudHeight + _CloudThickness) / rd.y;
                    if (rd.y <= 0.001) { t0 = -1.0; t1 = -1.0; }

                    float transmittance = 1.0;
                    if (t1 > 0.0 && t0 > 0.0) {
                        int steps = clamp((int)_MarchSteps, 1, 8);
                        float stepLength = (t1 - t0) / (float)steps;
                        float3 scattered = float3(0,0,0);


                        for (int i = 0; i < 8; i++) {
                            if (i >= steps) break;
                            float t = t0 + stepLength * ((float)i + 0.5);
                            float3 pos = rd * t;
                            float d = cloudDensity(pos, time);
                            if (d <= 0.001) continue;
                            float light = exp(-d * _LightScatter);
                            float3 ambient = lerp(_CloudBase.rgb, _CloudTop.rgb, light);
                            float3 lit = ambient + _CloudLight.rgb * light * 1.5;
                            lit = lerp(_CloudBase.rgb, lit, 0.7);
                            float haze = smoothstep(_FadeStart, _FadeEnd, length(pos)) * _FarDarken;
                            lit = lerp(lit, _CloudFar.rgb, haze) * nightTint;

                            float a = 1.0 - exp(-d * stepLength * 1.5);
                            scattered += transmittance * a * lit;
                            transmittance *= 1.0 - a;
                            if (transmittance < 0.01) break;
                        }
                        col = col * transmittance + scattered;
                    }

                    float belowDepth = max(_BelowFade, 0.001);
                    float sunUp = 1.0 - smoothstep(0.0, belowDepth, -sunDir.y);
                    float moonUp = 1.0 - smoothstep(0.0, belowDepth, -moonDir.y);
                    col += _SunColor.rgb * (_SunIntensity * disk + _SunGlow * halo) * input.sunMoonVis.x * sunUp;
                    col += _MoonColor.rgb * (_MoonIntensity * moonDisk + _MoonGlow * moonHalo) * input.sunMoonVis.y * moonUp;
                }

                float3 nearFill = float3(0,0,0);
                if (nearMask > 0.0) {
                    nearFill = HillFill(tpx, _HillNearColor.rgb, _HillNearScale * _FillFreq, _TerrainSeed + 31.0, fillX, fillY);
                    nearFill = FadeBelow(nearFill, tpx.y, nearLine, _HillFadeDepth) * nightTint;
                }
                float maxTreeReach = _TerrainBase + _HillNearHeight * 0.6 + _TreeHeight * 1.5 + 0.1;
                if (tpx.y <= maxTreeReach && _TreeAlpha > 0.001) {
                    float treeMask = TreeMask(tpx, drift, row);
                    float treeAlpha = treeMask * saturate(_TreeAlpha);
                    if (treeAlpha > 0.0) {
                        float3 treeBase = nearMask > 0.0 ? nearFill : FadeBelow(HillFill(tpx, _HillNearColor.rgb, _HillNearScale * _FillFreq, _TerrainSeed + 31.0, fillX, fillY), tpx.y, nearLine, _HillFadeDepth) * nightTint;
                        col = lerp(col, treeBase * _TreeDark, treeAlpha);
                    }
                }

                if (nearMask > 0.0) col = lerp(col, nearFill, nearMask);
                if (frontMask > 0.0) {
                    float3 frontFill = HillFill(ftpx, _FrontColor.rgb, _FrontScale * _FillFreq, _TerrainSeed + 61.0, fillX, fillY);
                    frontFill = FadeBelow(frontFill, ftpx.y, frontLine, _HillFadeDepth) * nightTint;
                    col = lerp(col, frontFill, frontMask);
                }

                return half4(col, 1.0);
            }
            ENDHLSL
        }
    }
    Fallback Off
}