Shader "TheFairyHills/S3 Ripple"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Tags { "LightMode"="Universal2D" }
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Varyings { float4 position : SV_POSITION; half4 tint : COLOR; };

            Varyings Vert(float3 position : POSITION, half4 tint : COLOR)
            {
                Varyings output;
                output.position = TransformObjectToHClip(position);
                output.tint = tint;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target { return input.tint; }
            ENDHLSL
        }
    }
}
