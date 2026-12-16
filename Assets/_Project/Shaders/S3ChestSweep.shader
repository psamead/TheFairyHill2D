Shader "FairyHills/S3 Chest Sweep"
{
    Properties { [PerRendererData] _MainTex ("UI", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue"="Overlay" "RenderType"="Transparent" }
        Cull Off ZWrite Off ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float2 _Center;
            float _Age;
            struct Vertex { float4 position : POSITION; float2 uv : TEXCOORD0; };
            struct Pixel { float4 position : SV_POSITION; float2 uv : TEXCOORD0; };
            Pixel vert(Vertex v) { Pixel o; o.position = UnityObjectToClipPos(v.position); o.uv = v.uv; return o; }
            float4 frag(Pixel i) : SV_Target
            {
                // Same screen-height basis and two-beat envelope as ChestMemoryTransition.
                float2 scale = float2(_ScreenParams.x / _ScreenParams.y, 1);
                float2 delta = (i.uv - _Center) * scale;
                float dist = length(delta);
                float reach = length(max(_Center, 1 - _Center) * scale);
                float beats = saturate(_Age / 0.96) * 2;
                float first = pow(saturate(sin(3.14159 * min(beats, 1))), 1.4);
                float second = smoothstep(1, 2, beats);
                float size = 0.22 * first + 0.32 * second;
                float s,c; sincos(_Age * 2.3,s,c);
                float2 a = abs(float2(c * delta.x - s * delta.y,s * delta.x + c * delta.y));
                float along = max(a.x,a.y) / max(size,0.0001);
                float across = min(a.x,a.y) / max(0.0004, size * 0.032 * saturate(1-along));
                float rays = exp(-across*across) * saturate(1-along) * saturate(size*180);
                float halo = exp(-dist / max(0.0001,size * 0.095)) * saturate(size*180);
                float travel = saturate((_Age - 0.68) / (2.06 - 0.68));
                float width = lerp(0.011, 0.13, travel);
                float radius = (reach + 0.14) * pow(travel, 1.36);
                float ring = (1 - smoothstep(0, width, abs(dist - radius))) * smoothstep(0, 0.07, travel);
                float inside = smoothstep(0, width, radius - dist);
                float fade = 1 - smoothstep(2.06, 2.42, _Age);
                float star = saturate(rays + halo);
                float alpha = lerp(1 - 0.48 * inside, 1, max(star, ring));
                float3 tint = lerp(float3(0.15,0.59,0.89) * ring, float3(0.72,0.96,1), star);
                return float4(tint, alpha * fade);
            }
            ENDCG
        }
    }
}
