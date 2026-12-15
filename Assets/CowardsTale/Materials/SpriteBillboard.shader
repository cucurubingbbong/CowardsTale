Shader "CowardsTale/2D/SpriteBillboard"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        [PerRendererData] _NormalMap ("Sprite Normal", 2D) = "bump" {}
        _NormalStrength ("Normal Strength", Range(0, 2)) = 1
        [PerRendererData] _GroundShadow ("Ground Shadow", Float) = 0
        [PerRendererData] _OutlineWidth ("Selection Outline (px)", Float) = 0
        _SunDirection ("Direction To Sun (World XYZ)", Vector) = (-0.57, 1, -0.46, 0)
        _ShadeColor ("Shade Tint", Color) = (0.77, 0.8, 0.93, 1)
        _RimColor ("Rim Light", Color) = (1, 0.86, 0.66, 1)
        _RimWidth ("Rim Width (UV)", Range(0, 0.015)) = 0.003
        _RimStrength ("Rim Strength", Range(0, 1)) = 0.35
        _ShadowColor ("Ground Shadow", Color) = (0.075, 0.064, 0.14, 0.64)
        _ShadowFade ("Shadow Fade", Range(0, 1)) = 0.55
        _Height ("Shading Height (World Units)", Range(0.1, 10)) = 3.2
    }

    SubShader
    {
        // 정점의 원점과 축이 필요하므로 CPU에서 메시를 합치지 않음
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" "DisableBatching"="True" }
        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

        #include "BillboardLighting.hlsl"

        TEXTURE2D(_MainTex);
        SAMPLER(sampler_MainTex);

        CBUFFER_START(UnityPerMaterial)
            float4 _SunDirection;
            half4 _ShadeColor, _RimColor, _ShadowColor;
            float _NormalStrength, _OutlineWidth;
            float _RimWidth, _RimStrength, _ShadowFade, _Height, _GroundShadow;
        CBUFFER_END

        struct Attributes
        {
            COMMON_2D_INPUTS
            half4 color : COLOR;
        };

        struct Varyings
        {
            COMMON_2D_LIT_OUTPUTS
            half4 color : COLOR;
            float2 rimOffset : TEXCOORD2;
            half height : TEXCOORD3;
            half sun : TEXCOORD4;
            half4 normalAxes : TEXCOORD5;
        };

        // 월드 Y축에 대한 두 축의 기울기에서 로컬 Z 회전만 추출
        float2 RollAxes(float3 right, float3 up)
        {
            float2 roll = float2(up.y, right.y);
            return dot(roll, roll) > 0.00001 ? normalize(roll) : float2(1, 0);
        }

        // 빛 반대쪽으로 눕힌 실루엣. 카메라가 돌아도 바닥의 투영 방향은 고정
        float3 ProjectShadow(float3 pivot, float2 offset)
        {
            float2 ray = -_SunDirection.xz / max(0.05, _SunDirection.y);
            float reach = length(ray);
            float2 along = reach > 0.0001 ? ray / reach : float2(0, 1);
            float2 across = float2(along.y, -along.x);
            pivot.xz += across * offset.x + along * (offset.y * min(reach, 1));
            return pivot;
        }

        Varyings Vert(Attributes input)
        {
            Varyings output = (Varyings)0;
            UNITY_SETUP_INSTANCE_ID(input);
            UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
            SetUpSpriteInstanceProperties();

            // 스프라이트의 발 피벗, 크기, 좌우 반전과 연출 기울기 보존
            float3 pivot = TransformObjectToWorld(float3(0, 0, 0));
            float3 right = TransformObjectToWorldDir(float3(1, 0, 0), false);
            float3 up = TransformObjectToWorldDir(float3(0, 1, 0), false);
            float2 scale = max(float2(length(right), length(up)), 0.00001);
            float2 roll = RollAxes(right / scale.x, up / scale.y);
            float2 local = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy).xy * scale;
            float2 offset = local.x * roll + local.y * float2(-roll.y, roll.x);

            if (_GroundShadow > 0.5)
            {
                output.positionCS = TransformWorldToHClip(ProjectShadow(pivot, offset));
            }
            else
            {
                // 피벗의 깊이는 유지하고 정점 간격만 카메라의 오른쪽과 위쪽에 배치
                float3 view = TransformWorldToView(pivot);
                view.xy += offset;
                output.positionCS = TransformWViewToHClip(view);
                float2 light = TransformWorldToViewDir(SafeNormalize(_SunDirection.xyz)).xy;
                output.rimOffset = float2(dot(light, roll), dot(light, float2(-roll.y, roll.x)))
                    * unity_SpriteProps.xy * _RimWidth;
            }

            output.normalAxes = half4(roll, unity_SpriteProps.xy);
            output.color = input.color * unity_SpriteColor;
            output.uv = input.uv;
            output.sun = Sunlight(pivot.xz);
            output.height = saturate(local.y / _Height);
            output.lightingUV = ComputeScreenPos(output.positionCS / output.positionCS.w).xy;
            return output;
        }
        ENDHLSL

        Pass
        {
            Tags { "LightMode"="Universal2D" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/ShapeLightShared.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/CombinedShapeLightShared.hlsl"

            half4 Frag(Varyings input) : SV_Target
            {
                half4 paint = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv) * input.color;
                if (_GroundShadow > 0.5)
                    return half4(_ShadowColor.rgb, paint.a * _ShadowColor.a * (1 - _ShadowFade * input.height) * lerp(0.62, 1, input.sun));

                // 빌보드 외곽의 빈 픽셀에만 화면 두께 기준으로 노란 테두리 표시
                if (_OutlineWidth > 0 && paint.a < 0.5)
                {
                    float2 radius = fwidth(input.uv) * _OutlineWidth;
                    half border = 0;
                    const float2 directions[8] = {
                        float2(1,0), float2(-1,0), float2(0,1), float2(0,-1),
                        float2(.707,.707), float2(.707,-.707), float2(-.707,.707), float2(-.707,-.707)
                    };
                    [unroll] for (int i = 0; i < 8; i++)
                        border = max(border, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv + radius * directions[i]).a);
                    return half4(1, .76, .025, border * input.color.a);
                }

                // 광원 쪽 알파 경계의 반사광과 발밑 음영
                half edge = 1 - SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv + input.rimOffset).a;
                paint.rgb *= lerp(_ShadeColor.rgb, 1, smoothstep(0, 0.85, input.height));
                paint.rgb *= lerp(half3(0.76, 0.82, 0.96), half3(1.12, 1.04, 0.96), input.sun);
                paint.rgb += edge * _RimColor.rgb * _RimStrength * input.height * input.sun;

                // 씬에 배치한 URP 2D 조명 반영
                SurfaceData2D surface;
                InputData2D lighting;
                InitializeSurfaceData(paint.rgb, paint.a, surface);
                InitializeInputData(input.uv, input.lightingUV, lighting);
                return CombinedShapeLightShared(surface, lighting);
            }
            ENDHLSL
        }

        Pass
        {
            Tags { "LightMode"="NormalsRendering" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment FragNormals
            #pragma multi_compile_instancing

            TEXTURE2D(_NormalMap);
            SAMPLER(sampler_NormalMap);

            half4 FragNormals(Varyings input) : SV_Target
            {
                // 바닥 그림자는 노멀 버퍼에서 제외
                clip(0.5 - _GroundShadow);
                half alpha = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv).a * input.color.a;
                half3 normal = UnpackNormal(SAMPLE_TEXTURE2D(_NormalMap, sampler_NormalMap, input.uv));

                // 스프라이트 반전과 기울기를 빌보드와 같은 순서로 적용
                half2 right = input.normalAxes.xy;
                half2 up = half2(-right.y, right.x);
                normal.xy *= input.normalAxes.zw * _NormalStrength;
                normal.xy = right * normal.x + up * normal.y;

                // 화면 정면을 향하는 노멀을 URP 2D의 월드 방향으로 변환
                half3 normalWS = TransformViewToWorldDir(normal, true);
                return half4(normalWS * 0.5 + 0.5, alpha);
            }
            ENDHLSL
        }
    }
}
