Shader "CowardsTale/2D/Woodland"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        [Toggle(_CONTACT)] _Contact ("Ground Contact", Float) = 0
        _MistColor ("Distant Trees", Color) = (0.62, 0.72, 0.75, 1)
        _MistRange ("Fade Start / End", Vector) = (19, 39, 0, 0)
        _Ink ("Outline", Color) = (0.145, 0.126, 0.18, 1)
        [Header(Wind)]
        _WindStrength ("Tip Travel / Height", Range(0, 0.35)) = 0
        _WindSpeed ("Sway Speed", Range(0, 6)) = 2
        _WindStart ("Fixed Base", Range(0, 0.8)) = 0.1
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" "DisableBatching"="True" }
        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha

        Pass
        {
            Tags { "LightMode"="Universal2D" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma shader_feature_local _CONTACT
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
            #include "BillboardLighting.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_TexelSize, _MistRange;
                half4 _MistColor, _Ink;
                float _Contact;
                float _WindStrength, _WindSpeed, _WindStart;
            CBUFFER_END

            struct Attributes
            {
                COMMON_2D_INPUTS
                half4 color : COLOR;
            };

            struct Varyings
            {
                COMMON_2D_OUTPUTS
                half4 color : COLOR;
                half3 light : TEXCOORD1;
            };

            // 같은 돌풍이 숲을 가로지르고 개체마다 다른 속도로 잦아듦
            float2 WindOffset(float2 root, float2 vertex, float2 size)
            {
                float height = saturate((vertex.y - _WindStart) / (1 - _WindStart));
                float seed = CanopyHash(root);
                float time = _Time.y;
                float distanceAlongWind = dot(root, float2(0.63, 0.32));
                float gust = 0.68 + 0.32 * sin(time * 0.73 - distanceAlongWind * 0.38);
                float wave = sin(time * 1.72 - distanceAlongWind);
                float sway = time * _WindSpeed * lerp(0.85, 1.15, seed) + seed * TWO_PI;

                // 줄기 아래는 고정하고 바깥쪽 잎 끝에만 작은 떨림 추가
                float flutter = sin(2.3 * sway + vertex.x * 4.0 + height);
                float lean = _WindStrength * gust * height
                    * (0.65 * wave + 0.35 * sin(sway) + 0.13 * height * flutter);
                return float2(lean * size.y, -lean * (0.4 * vertex.x * size.x + 0.5 * lean * size.y));
            }

            Varyings Vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                SetUpSpriteInstanceProperties();
                float3 vertex = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);
                output.color = input.color * unity_SpriteColor;
                output.uv = input.uv;

                #if defined(_CONTACT)
                    output.positionCS = TransformObjectToHClip(vertex);
                #else
                    // 나무와 풀은 아래쪽 피벗을 고정하고 화면의 가로, 세로축으로 세움
                    float3 pivot = TransformObjectToWorld(float3(0, 0, 0));
                    float3 view = TransformWorldToView(pivot);
                    float2 size = float2(length(TransformObjectToWorldDir(float3(1, 0, 0), false)),
                                         length(TransformObjectToWorldDir(float3(0, 1, 0), false)));
                    view.xy += vertex.xy * size;
                    if (_WindStrength > 0)
                        view.xy += WindOffset(pivot.xz, vertex.xy, size);
                    output.positionCS = TransformWViewToHClip(view);
                    output.light.x = Sunlight(pivot.xz);
                    output.light.y = smoothstep(_MistRange.x, _MistRange.y, -view.z);
                    output.light.z = saturate(vertex.y);
                #endif
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                #if defined(_CONTACT)
                    // 바닥에 닿는 작은 타원형 그늘
                    float2 uv = input.uv * 2 - 1;
                    return half4(input.color.rgb, input.color.a * (1 - smoothstep(0.12, 1, dot(uv, uv))));
                #else
                    // 원본 명암을 유지하면서 스프라이트 색으로 팔레트 통일
                    half4 paint = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                    half value = sqrt(max(paint.r, max(paint.g, paint.b)));
                    half light = 0.12 + 0.35 * smoothstep(0.19, 0.31, value)
                        + 0.29 * smoothstep(0.38, 0.52, value) + value * 0.58;
                    // 바위와 잎의 밝은 면, 어두운 면 분리
                    light *= lerp(1, 0.40 + 0.62 * smoothstep(0.72, 0.96, value), smoothstep(0.54, 0.68, value));
                    half3 color = input.color.rgb * light * lerp(0.56, 1.12, input.light.z);
                    color *= lerp(half3(0.67, 0.79, 0.93), half3(1.21, 1.1, 0.89), input.light.x);
                    // 따뜻한 색의 줄기와 짙은 외곽선
                    half bark = step(0.018, paint.r - paint.g) * (1 - smoothstep(0.25, 0.49, value));
                    color = lerp(color, half3(0.23, 0.12, 0.067) * value, bark);
                    float2 px = _MainTex_TexelSize.xy * 1.04;
                    half edge = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv + px).a
                        * SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv - px).a;
                    color = lerp(_Ink.rgb, color, lerp(0.13, 1, edge));
                    color = lerp(color, _MistColor.rgb, input.light.y * 0.96);
                    return half4(color, paint.a * input.color.a);
                #endif
            }
            ENDHLSL
        }
    }
}
