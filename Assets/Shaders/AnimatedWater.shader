
Shader "Custom/AnimatedWaterURP"
{
    Properties
    {
        _WaterColor ("Water Color", Color) = (0, 0.35, 0.5, 1)
        _PatternColor ("Pattern Color", Color) = (0.05, 0.8, 1, 1)
        _AnimationSpeed ("Animation Speed", Range(0, 3)) = 1
        _PatternIntensity ("Pattern Intensity", Range(0.1, 5)) = 1
        _Scale ("Pattern Scale", Range(0.1, 5)) = 1
        _Glow ("Glow Intensity", Range(0, 5)) = 0
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
        }

        Pass
        {
            Name "ForwardUnlit"
            Tags { "LightMode" = "UniversalForward" }

            Cull Back
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            #define TAU 6.28318530718
            #define MAX_ITER 5

            CBUFFER_START(UnityPerMaterial)
                float4 _WaterColor;
                float4 _PatternColor;
                float _AnimationSpeed;
                float _PatternIntensity;
                float _Scale;
                float _Glow;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS =
                    TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;
                return OUT;
            }

            float3 WaterPattern(float2 uv)
            {
                float time = _Time.y * _AnimationSpeed * 0.5 + 23.0;

                float2 p = uv * TAU * _Scale;
                p -= 250.0;

                float2 i = p;
                float c = 1.0;
                float inten = 0.005;

                [unroll]
                for (int n = 0; n < MAX_ITER; n++)
                {
                    float t = time *
                        (1.0 - (3.5 / (float)(n + 1)));

                    i = p + float2(
                        cos(t - i.x) + sin(t + i.y),
                        sin(t - i.y) + cos(t + i.x)
                    );

                    float sx = sin(i.x + t);
                    float cy = cos(i.y + t);

                    float2 denominator = float2(
                        abs(sx) < 0.0001 ? 0.0001 : sx,
                        abs(cy) < 0.0001 ? 0.0001 : cy
                    );

                    float2 q = p / (denominator / inten);
                    c += rcp(max(length(q), 0.0001));
                }

                c /= (float)MAX_ITER;
                c = 1.17 - pow(abs(c), 1.4);

                float pattern = pow(abs(c), 8.0);
                pattern = saturate(pattern * _PatternIntensity);

                return pattern.xxx;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float3 pattern = WaterPattern(IN.uv);

                float3 water = _WaterColor.rgb;
                float3 detail = _PatternColor.rgb * pattern;

                float3 color = water + detail;
                color += color * _Glow;

                return half4(color, 1.0);
            }

            ENDHLSL
        }
    }
}