Shader "Diesel/Smoke2D"
{
    Properties
    {
        _Radius    ("Радиус", Range(0.05, 1)) = 0.5
        _Roundness ("Объём", Range(0, 1)) = 0.85
        _Density   ("Плотность", Range(0, 4)) = 1.6
        _Softness  ("Мягкость края", Range(0.001, 0.4)) = 0.12
        _LightDir  ("Направление света", Vector) = (0.45, 0.6, 0.66, 0)
        _Ambient   ("Ambient", Range(0, 1)) = 0.35
        _Rim       ("Rim", Range(0, 1)) = 0.35
        _PixelSize ("Пикселизация", Range(1, 32)) = 1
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
            "CanUseSpriteAtlas" = "True"
        }

        Pass
        {
            Name "Smoke2DUnlit"
            Tags { "LightMode" = "SRPDefaultUnlit" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.0

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float  _Radius;
                float  _Roundness;
                float  _Density;
                float  _Softness;
                float4 _LightDir;
                float  _Ambient;
                float  _Rim;
                float  _PixelSize;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half3 lightDir : TEXCOORD1;
                half4 color : COLOR;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                output.color = input.color;
                output.lightDir = (half3)normalize(_LightDir.xyz);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float R = max(_Radius, 0.001);
                float edge = max(_Softness, 0.001);

                float2 puv = input.uv;
                if (_PixelSize > 1.5)
                {
                    float grid = floor(_PixelSize + 0.5);
                    puv = (floor(input.uv * grid) + 0.5) / grid;
                }

                float2 p = (puv - 0.5) / R;
                float rq2 = dot(p, p);

                float outer = 1.0 + edge * 2.0;
                if (rq2 > outer * outer)
                    discard;

                float rq = sqrt(rq2);
                float zs = sqrt(max(0.0, 1.0 - rq2));

                float depth = max(_Roundness, 0.001);
                float body = saturate(zs * depth * _Density * 2.2);
                float cover = saturate(1.0 - (rq - 1.0) / edge);
                half alpha = (half)(body * cover) * input.color.a;

                if (alpha <= 0.002h)
                    discard;

                float3 n = float3(p, zs);
                float invLen = rsqrt(max(dot(n, n), 1e-5));
                half ndl = saturate((half)(dot(n, input.lightDir) * invLen));

                half diffuse = lerp((half)_Ambient, 1.0h, ndl);
                half r = 1.0h - saturate((half)zs);
                half rim = r * r * r * (half)_Rim;

                half3 tint = input.color.rgb;
                half3 rgb = tint * (diffuse + rim);

                return half4(rgb, alpha);
            }
            ENDHLSL
        }
    }

    Fallback Off
}