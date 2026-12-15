Shader "CowardsTale/2D/BillboardGround"
{
    Properties
    {
        [PerRendererData] _MainTex ("Ground Sprite", 2D) = "white" {}
        _StoneSize ("Stone Size XZ", Vector) = (1.52, 1.07, 0, 0)
        _Sunlit ("Sunlit Stone", Color) = (0.77, 0.645, 0.46, 1)
        _Ambient ("Shaded Stone", Color) = (0.36, 0.42, 0.49, 1)
        _Foliage ("Moss", Color) = (0.27, 0.34, 0.24, 1)
        _FocusRange ("Focus Range (World Units)", Range(0.5, 12)) = 4.8
        _EdgeFade ("Edge Fade", Range(0, 1)) = 0.84
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" "DisableBatching"="True" }
        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _Sunlit, _Ambient, _Foliage;
            float4 _StoneSize;
            float _FocusRange, _EdgeFade;
        CBUFFER_END

        struct Attributes
        {
            COMMON_2D_INPUTS
            half4 color : COLOR;
        };

        struct Varyings
        {
            COMMON_2D_OUTPUTS
            float3 lightScreen : TEXCOORD1;
            half4 color : COLOR;
            float2 world : TEXCOORD2;
            float depth : TEXCOORD3;
        };

        Varyings Vert(Attributes input)
        {
            Varyings output = (Varyings)0;
            UNITY_SETUP_INSTANCE_ID(input);
            UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
            SetUpSpriteInstanceProperties();
            float3 pos = TransformObjectToWorld(UnityFlipSprite(input.positionOS, unity_SpriteProps.xy) * 10);
            float3 center = TransformObjectToWorld(float3(0, 0, 0));
            output.positionCS = TransformWorldToHClip(pos);
            output.world = pos.xz;
            output.depth = TransformWorldToViewDir(pos - center).z;
            output.uv = (input.uv - 0.5) * 20;
            output.color = input.color * unity_SpriteColor;
            output.lightScreen = ComputeScreenPos(output.positionCS).xyw;
            return output;
        }
        ENDHLSL

        Pass
        {
            Tags { "LightMode"="Universal2D" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/ShapeLightShared.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/CombinedShapeLightShared.hlsl"
            #include "BillboardLighting.hlsl"

            // 엇갈린 돌의 줄눈과 빛을 받는 모서리. 먼 곳은 가는 선부터 감쇠
            float StoneRelief(float2 world, float blur, float grain)
            {
                float2 tile = world / max(_StoneSize.xy, 0.01) + (grain - 0.5) * 0.044;
                tile.x += 0.5 * (floor(tile.y) - 2 * floor(tile.y * 0.5));
                float tone = CanopyHash(floor(tile));
                float2 local = frac(tile) - 0.5;
                float2 edge = abs(local) - 0.44;
                float bevel = 0.06 - (length(max(edge, 0)) + min(max(edge.x, edge.y), 0));
                float width = 0.006 + blur * 0.06 + min(0.04, fwidth(bevel));
                float joint = 1 - smoothstep(0.01 - width, 0.016 + width, bevel);
                float lip = 1 - smoothstep(0.007, 0.016 + width, abs(bevel - 0.038));
                float side = edge.x > edge.y ? -local.x : -local.y;
                float relief = 0.83 + tone * 0.32 - joint * 0.48 + lip * (0.1 + side * 0.43);
                return lerp(relief, 0.96, blur * 0.86);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 p = input.world;
                // 한 칸은 바닥 충돌체의 반경. 바깥에는 돌 대신 숲 바닥을 채움
                float2 edge = abs(input.uv);
                float border = max(edge.x, edge.y);
                float blur = smoothstep(0.55, 1.4, abs(input.depth) / _FocusRange);
                float grain = SoftNoise(p * 6.4);
                float weather = SoftNoise(p * 1.15 + 4.7);
                float sun = Sunlight(p);
                float relief = StoneRelief(p, blur, grain);
                float trail = abs(p.x + 0.8 * sin(p.y * 0.44)) * 0.42;
                float edgeNoise = weather * 0.15 + grain * 0.08;
                float moss = smoothstep(0.85, 1.13, min(border, trail) + edgeNoise);

                // 빛이 드는 안뜰, 돌 틈의 이끼, 숲 아래 낙엽
                float pool = saturate(1 - 0.55 * dot(edge, edge));
                float3 stone = lerp(_Ambient.rgb, _Sunlit.rgb, pool * (0.28 + 0.72 * sun));
                float3 grass = _Foliage.rgb * (0.61 + 0.7 * sun + 0.4 * weather);
                stone *= relief * (0.83 + 0.26 * weather + (grain - 0.5) * 0.21 * (1 - blur));
                float3 floorColor = lerp(stone, grass, moss);
                // 기울어진 바닥의 원근 보간 후 화면 좌표 복원
                float2 lightingUV = input.lightScreen.xy / input.lightScreen.z;
                float2 screen = lightingUV * 2 - 1;
                floorColor *= 1 - _EdgeFade * smoothstep(0.5, 2.0, dot(screen, screen));
                float mist = smoothstep(6, 23, -input.depth);
                floorColor = lerp(floorColor, float3(0.32, 0.40, 0.43), mist);

                SurfaceData2D surface;
                InputData2D lighting;
                InitializeSurfaceData(floorColor * input.color.rgb, input.color.a, surface);
                InitializeInputData(input.uv, lightingUV, lighting);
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

            half4 FragNormals(Varyings input) : SV_Target
            {
                // 눕힌 바닥 스프라이트의 앞면, 월드 위쪽
                half3 normalWS = TransformObjectToWorldNormal(float3(0, 0, -1));
                return half4(normalWS * 0.5 + 0.5, input.color.a);
            }
            ENDHLSL
        }
    }
}
