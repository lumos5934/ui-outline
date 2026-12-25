Shader "LLib/UIOutline"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _OutlineColor ("Color", Color) = (1,1,1,1)
        _Cutoff ("Cutoff", Float) = 0.5
        _StencilComp ("Comp", Float) = 8
        _StencilOp ("Op", Float) = 0
        _ColorMask ("ColorMask", Float) = 15
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Stencil
        {
            Ref 128
            ReadMask 128
            WriteMask 128
            Comp [_StencilComp]
            Pass [_StencilOp]
        }

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            half4 _TextureSampleAdd;
            half4 _OutlineColor;
            float4 _ClipRect;
            float _Cutoff;

            struct Attributes
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
                float2 local : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.position = TransformObjectToHClip(input.vertex.xyz);
                output.color = input.color;
                output.uv = input.uv;
                output.local = input.vertex.xy;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half alpha = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv).a + _TextureSampleAdd.a;
                clip(alpha - _Cutoff);

                half4 color = _OutlineColor;
                color.a *= input.color.a;

                #ifdef UNITY_UI_CLIP_RECT
                float2 inside = step(_ClipRect.xy, input.local) * step(input.local, _ClipRect.zw);
                color.a *= inside.x * inside.y;
                #endif

                return color;
            }
            ENDHLSL
        }
    }
}