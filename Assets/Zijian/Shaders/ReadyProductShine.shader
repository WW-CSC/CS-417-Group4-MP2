Shader "Zijian/Ready Product UV Shine"
{
    Properties
    {
        [PerRendererData] _MainTex ("Emoji Sprite", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _ShineTex ("Shine Band", 2D) = "white" {}
        _ShineSpeed ("UV Scroll Speed", Range(0,1)) = .35
        _ShineStrength ("Shine Strength", Range(0,1)) = .65
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "CanUseSpriteAtlas"="False" }
        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off
            ZWrite Off
            ZTest [unity_GUIZTestMode]
            Blend SrcAlpha OneMinusSrcAlpha
            ColorMask [_ColorMask]
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            TEXTURE2D(_ShineTex); SAMPLER(sampler_ShineTex);
            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float _ShineSpeed;
                half _ShineStrength;
                float4 _ClipRect;
            CBUFFER_END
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
                float2 localPosition : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };
            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                output.color = input.color * _Color;
                output.localPosition = input.positionOS.xy;
                return output;
            }
            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                half4 color = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv) * input.color;
                // The sprite stays still. A second texture slides diagonally over
                // its UVs; original sprite alpha keeps all surrounding pixels clear.
                float2 shineUV = float2(input.uv.x + input.uv.y * .35 - _Time.y * _ShineSpeed, .5);
                half band = SAMPLE_TEXTURE2D(_ShineTex, sampler_ShineTex, shineUV).a;
                color.rgb = lerp(color.rgb, half3(1,1,.82), saturate(band * _ShineStrength));
                #ifdef UNITY_UI_CLIP_RECT
                    float2 inside = step(_ClipRect.xy, input.localPosition) * step(input.localPosition, _ClipRect.zw);
                    color.a *= inside.x * inside.y;
                #endif
                #ifdef UNITY_UI_ALPHACLIP
                    clip(color.a - .001h);
                #endif
                return color;
            }
            ENDHLSL
        }
    }
}
