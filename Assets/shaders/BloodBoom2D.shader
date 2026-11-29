Shader "Diesel/BloodBoom2D"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _BloodColor ("Blood Color", Color) = (0.72, 0.03, 0.04, 1)
        _DarkColor ("Dark Blood Color", Color) = (0.22, 0.01, 0.01, 1)
        _HighlightColor ("Highlight Color", Color) = (0.95, 0.18, 0.16, 1)
        _Progress ("Progress", Float) = 0.35
        _PixelSize ("Pixel Grid", Float) = 48.0
        _NoiseScale ("Noise Scale", Float) = 10.0
        _RayStrength ("Ray Strength", Float) = 0.55
        _Droplets ("Droplets", Float) = 0.45
        _TinyDrops ("Tiny Drops", Float) = 0.35
        _Seed ("Seed", Float) = 1.0
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "IgnoreProjector" = "True"
            "PreviewType" = "Plane"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            Name "BloodBoom2D"
            Tags { "LightMode" = "SRPDefaultUnlit" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.0

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                half4 _BloodColor;
                half4 _DarkColor;
                half4 _HighlightColor;
                float _Progress;
                float _PixelSize;
                float _NoiseScale;
                float _RayStrength;
                float _Droplets;
                float _TinyDrops;
                float _Seed;
            CBUFFER_END

            float Hash1(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float Noise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                float2 u = f * f * (3.0 - 2.0 * f);

                float a = Hash1(i);
                float b = Hash1(i + float2(1.0, 0.0));
                float c = Hash1(i + float2(0.0, 1.0));
                float d = Hash1(i + float2(1.0, 1.0));

                return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
            }

            Varyings Vert(Attributes input)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);

                o.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                o.uv = input.uv;
                o.color = input.color;

                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float grid = max(floor(_PixelSize + 0.5), 2.0);
                float2 pixelId = floor(input.uv * grid);
                float2 puv = (pixelId + 0.5) / grid;

                float2 d = (puv - 0.5) * 2.0;
                float r = length(d);
                float angle = atan2(d.y, d.x);

                float prog = saturate(_Progress);
                if (prog >= 1.0)
                    discard;

                float radius = lerp(0.12, 0.85, prog);

                float rayNoise = Noise(float2(angle * 4.5 + _Seed, r * 1.8 - prog * 2.2));
                float splatNoise = Noise(puv * _NoiseScale + float2(_Seed * 7.3, _Seed * 13.1));
                float detailNoise = Noise(puv * (_NoiseScale * 2.3) + float2(_Seed * 19.7, _Seed * 3.9));

                float burstEdge = radius * (1.0 + (rayNoise - 0.5) * _RayStrength);
                float coreMask = step(r, burstEdge) * step(prog * 0.65, splatNoise + 0.25);

                float midDrops = step(r, radius * 1.15) * step(1.0 - _Droplets * (1.0 - prog * 0.6), splatNoise * 0.7 + detailNoise * 0.3);

                float2 flyPos = d * (1.0 - prog * 0.35);
                float flyRand = Hash1(pixelId + floor(float2(_Seed * 11.0, _Seed * 23.0)));
                float flyZone = step(0.15, r) * step(r, lerp(0.45, 0.98, prog));
                float tinyMask = flyZone * step(1.0 - _TinyDrops * (1.0 - prog * 0.85) * 0.25, flyRand) * step(0.42, detailNoise);

                float mask = max(coreMask, max(midDrops, tinyMask));
                if (mask <= 0.001)
                    discard;

                float hollow = step(prog * 0.6, r + (splatNoise - 0.5) * 0.22);
                if (prog > 0.35 && coreMask > 0.5 && hollow <= 0.001)
                    discard;

                float thickness = saturate(splatNoise * 0.6 + detailNoise * 0.4 - r * 0.25 + coreMask * 0.15);
                float qShade = floor(thickness * 31.0 + 0.5) / 31.0;
                half3 rgb = qShade < 0.75
                    ? lerp(_DarkColor.rgb, _BloodColor.rgb, qShade / 0.75)
                    : lerp(_BloodColor.rgb, _HighlightColor.rgb, (qShade - 0.75) / 0.25);
                rgb *= input.color.rgb;

                float fadeT = smoothstep(0.55, 1.0, prog);
                float quantizedFade = 1.0 - floor(fadeT * 5.0) / 5.0;
                half alpha = quantizedFade * _BloodColor.a * input.color.a;
                if (alpha <= 0.002)
                    discard;

                return half4(rgb, alpha);
            }
            ENDHLSL
        }
    }

    Fallback Off
}
