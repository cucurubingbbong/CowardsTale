Shader "CowardsTale/UI/TitleArtwork"
{
    Properties
    {
        [PerRendererData] _MainTex ("Title Art", 2D) = "white" {}
        [HideInInspector] _ArtState ("Pointer XY, Weight, Seconds", Vector) = (0, 0, 0, 0)
        _Gaze ("Eye Travel", Range(0, 1)) = 1
        _Wind ("Wind Strength", Range(0, 1.5)) = 1
        _WindSpeed ("Wind Speed", Range(0, 2)) = 1
        _LightPosition ("Light UV (Top Left Origin)", Vector) = (0.935, 0.79, 0, 0)
        _LightColor ("Firelight", Color) = (1, 0.685, 0.375, 1)
        _LightStrength ("Light Strength", Range(0, 2)) = 1
        _LightRadius ("Light Radius", Range(0.1, 1)) = 0.58
        _Flicker ("Flicker", Range(0, 1)) = 0.36
        _TitleShade ("Highlight Reduction Behind Title", Range(0, 5)) = 3

        [HideInInspector] _StencilComp ("Stencil Comparison", Float) = 8
        [HideInInspector] _Stencil ("Stencil ID", Float) = 0
        [HideInInspector] _StencilOp ("Stencil Operation", Float) = 0
        [HideInInspector] _StencilWriteMask ("Stencil Write Mask", Float) = 255
        [HideInInspector] _StencilReadMask ("Stencil Read Mask", Float) = 255
        [HideInInspector] _ColorMask ("Color Mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.0
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            struct Attributes
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            struct Varyings
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 localPosition : TEXCOORD1;
                half4 color : COLOR;
                float3 wind : TEXCOORD2;
                float light : TEXCOORD3;
            };

            sampler2D _MainTex;
            float4 _ClipRect, _ArtState;
            float _Gaze, _Wind, _WindSpeed;
            float4 _LightPosition;
            half4 _LightColor;
            float _LightStrength, _LightRadius, _Flicker, _TitleShade;

            // 원화 왼쪽 위 기준 좌표. 해상도와 배경 이동에 무관한 기준 크기
            static const float2 ArtSize = float2(1920, 1080);

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.vertex = UnityObjectToClipPos(input.vertex);
                output.localPosition = input.vertex.xy;
                output.uv = input.uv;
                output.color = input.color;

                // 옷자락 전체에 공통인 바람 주기와 불빛 세기
                float time = _ArtState.w;
                float phase = time * _WindSpeed;
                output.wind = float3(phase * 2.45, phase * 4.1, _Wind * (0.84 + 0.16 * sin(phase * 1.17)));
                float pulse = 0.54 * sin(time * 2.6) + 0.29 * sin(time * 5.7) + 0.17 * sin(time * 9.2);
                output.light = _LightStrength * (1 + pulse * _Flicker);
                return output;
            }

            // 양 끝에서 부드럽게 사라지는 영역
            float Band(float p, float4 edges)
            {
                return smoothstep(edges.x, edges.y, p) * (1 - smoothstep(edges.z, edges.w, p));
            }

            float2 Flutter(float2 p, float3 wind)
            {
                // 어깨에서 왼쪽 망토 끝으로 갈수록 커지는 파동
                float reach = saturate((978 - p.x) / 356);
                float cape = reach * smoothstep(510, 607, p.x)
                    * Band(p.y + 0.31 * (p.x - 700), float4(455, 524, 700, 788));
                float wave = sin(wind.x - 4.6 * reach + p.y * 0.006)
                    + 0.27 * sin(wind.y - 7.3 * reach);
                float2 shift = cape * float2(5 * wave, 18 * wave);

                // 어깨 위로 길게 뻗은 천
                float ribbon = Band(p.x, float4(624, 742, 855, 1184))
                    * Band(p.y, float4(164, 236, 396, 484));
                shift.y += ribbon * 9 * sin(wind.x + p.x * 0.009);

                // 치마의 사선 밑단과 뒤쪽 망토. 허리와 다리 중심부는 고정
                float hem = Band(p.y - 0.67 * (p.x - 820), float4(608, 766, 843, 928))
                    * Band(p.x, float4(680, 755, 1090, 1180));
                float back = smoothstep(763, 1000, p.y) * Band(p.x, float4(1090, 1180, 1320, 1392));
                float fold = sin(wind.x + p.x * 0.012 - p.y * 0.004) + 0.24 * sin(wind.y + p.x * 0.024);
                shift += hem * float2(6, -10) * fold;
                shift += back * float2(13, 5) * sin(wind.x - p.y * 0.009 + 0.8);
                return p - shift * wind.z;
            }

            // 눈꼬리 방향의 좌표축으로 변환
            float2 EyeSpace(float2 delta, float2 axis)
            {
                return float2(dot(delta, axis), dot(delta, float2(-axis.y, axis.x)));
            }

            half3 TrackEye(half3 paint, float2 p, float2 center, float2 axis, float farEye)
            {
                float2 local = EyeSpace(p - center, axis);
                float2 aim = EyeSpace(_ArtState.xy * ArtSize - center, axis);
                aim *= rsqrt(dot(aim, aim) + 110.0 * 110.0);

                // 눈꺼풀 곡선 안쪽만 사용. 원화의 짙은 속눈썹 보존
                float lidX = local.x + lerp(2, 5, farEye);
                float upper = -3.6 + lerp(0.007, 0.019, farEye) * lidX * lidX;
                float lower = 8.7 - lerp(0.021, 0.030, farEye) * local.x * local.x;
                float opening = smoothstep(-0.45, 0.85, min(local.y - upper, lower - local.y));
                opening *= smoothstep(0.012, 0.075, paint.r);

                // 홍채의 붓결은 원화의 왼쪽 눈에서 채취
                float2 offset = float2(lerp(-0.8, -2.6, farEye), 1.4) + aim * float2(7.6, 3.0);
                float2 iris = local - offset;
                float radius = lerp(10.7, 9.0, farEye);
                float distance = length(iris);
                float2 samplePoint = clamp(iris, float2(-8, -3), float2(7, 5));
                float2 brush = float2(1369.6, 344.9) + 0.7071 * float2(samplePoint.x - samplePoint.y, samplePoint.x + samplePoint.y);
                half3 amber = tex2Dlod(_MainTex, float4(brush.x / ArtSize.x, 1 - brush.y / ArtSize.y, 0, 0)).rgb;
                amber *= 0.58 + 0.65 * smoothstep(-3, 6, local.y);
                amber *= 1 - 0.62 * smoothstep(radius - 1.7, radius, distance);
                amber *= 0.32 + 0.68 * smoothstep(2.5, 4, distance);
                float2 glint = iris - float2(-3, -1);
                amber += half3(0.72, 0.54, 0.33) * saturate(1 - dot(glint, glint) * 0.49);
                half3 white = half3(0.68, 0.50, 0.43) * (0.64 + 0.36 * smoothstep(upper, upper + 4, local.y));
                half3 eye = lerp(amber, white, smoothstep(radius - 0.4, radius + 0.6, distance));
                return lerp(paint, eye, opening * _ArtState.z * _Gaze);
            }

            half3 Illuminate(half3 paint, float2 p, float light, float screenX)
            {
                // 오른쪽 불빛의 거리 감쇠와 붓결 경계의 반사광
                float2 toLight = (_LightPosition.xy * ArtSize - p) / (ArtSize.y * _LightRadius);
                float falloff = exp2(-dot(toLight, toLight) * 1.55);
                float luminance = dot(paint, half3(0.2126, 0.7152, 0.0722));
                float2 slope = float2(ddx(luminance), ddy(luminance));
                float rim = saturate(-dot(slope, toLight) * 3.5);
                float3 bounce = 0.038 + paint * 0.64 + rim * 0.47;
                float3 lit = paint + _LightColor.rgb * (falloff * light) * bounce * (1 - saturate(paint));

                // 배경이 움직여도 제목 뒤의 흰 천만 부드럽게 감광
                float shade = 1 - smoothstep(0.39, 0.57, screenX);
                return lit / (1 + _TitleShade * shade * luminance);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 p = float2(input.uv.x, 1 - input.uv.y) * ArtSize;
                float2 art = Flutter(p, input.wind) / ArtSize;
                half4 color = tex2D(_MainTex, float2(art.x, 1 - art.y));
                if (all(abs(p - float2(1371, 343.75)) < 24))
                    color.rgb = TrackEye(color.rgb, p, float2(1371, 343.75), float2(0.7071, 0.7071), 0);
                if (all(abs(p - float2(1437, 406.75)) < 21))
                    color.rgb = TrackEye(color.rgb, p, float2(1437, 406.75), float2(0.891, 0.454), 1);

                color.rgb = Illuminate(color.rgb, p, input.light, input.vertex.x / _ScreenParams.x);
                color *= input.color;
                #ifdef UNITY_UI_CLIP_RECT
                color.a *= UnityGet2DClipping(input.localPosition, _ClipRect);
                #endif
                #ifdef UNITY_UI_ALPHACLIP
                clip(color.a - 0.001);
                #endif
                return color;
            }
            ENDCG
        }
    }
}
