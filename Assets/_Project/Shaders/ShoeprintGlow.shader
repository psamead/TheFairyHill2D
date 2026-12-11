Shader "TheFairyHills/Shoeprint Glow"
{
    Properties
    {
        [PerRendererData] _MainTex ("Print sprite", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha

        Pass
        {
            Tags { "LightMode"="Universal2D" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

            struct Attributes { COMMON_2D_INPUTS half4 color : COLOR; };
            struct Varyings { COMMON_2D_OUTPUTS half opacity : COLOR; };
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/2DCommon.hlsl"
            float4 _MainTex_TexelSize;

            Varyings Vert(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                SetUpSpriteInstanceProperties();
                Varyings output = CommonUnlitVertex(input);
                output.opacity = input.color.a * unity_SpriteColor.a;
                return output;
            }

            half Mask(float2 uv)
            {
                return SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv).a;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 uv = input.uv;
                float2 stepUV = _MainTex_TexelSize.xy;
                half ink = Mask(uv);
                half edge = max(max(Mask(uv + float2(stepUV.x, 0)), Mask(uv - float2(stepUV.x, 0))),
                                max(Mask(uv + float2(0, stepUV.y)), Mask(uv - float2(0, stepUV.y))));
                half3 gold = lerp(half3(0.74, 0.22, 0.008), half3(1.0, 0.84, 0.26), smoothstep(0.05, 0.80, ink));
                return half4(gold, input.opacity * saturate(max(ink * 2.2, edge * 0.85)));
            }
            ENDHLSL
        }
    }
}
