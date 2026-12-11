Shader "FairyHills/Chest Memory Transition"
{
    Properties { _MainTex ("Forest frame", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue"="Overlay" "RenderType"="Transparent" }
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float2 _Center;
            float _Age;
            float _WhiteStart;
            float _WhiteProgress;
            struct Vertex { float4 position : POSITION; float2 uv : TEXCOORD0; };
            struct Pixel { float4 position : SV_POSITION; float2 uv : TEXCOORD0; };
            Pixel vert(Vertex v) { Pixel o; o.position = UnityObjectToClipPos(v.position); o.uv = v.uv; return o; }

            float4 frag(Pixel i) : SV_Target
            {
                float2 uv = i.uv;
                float aspect = _ScreenParams.x / _ScreenParams.y;
                float2 delta = (uv - _Center) * float2(aspect, 1);
                float dist = length(delta);
                float reach = length(max(_Center, 1 - _Center) * float2(aspect, 1));
                float beats = saturate(_Age / 0.96) * 2;
                float first = pow(saturate(sin(3.14159 * min(beats, 1))), 1.4);
                float second = smoothstep(1, 2, beats);
                float wave = _WhiteProgress;
                float radius = (reach + 0.16) * wave * wave;
                float softness = lerp(0.012, 0.16, wave);
                float front = exp(-abs(dist - radius) / max(0.018, softness));

                // Defocus grows independently of the two beats. Sample a disk in screen pixels.
                float defocus = saturate((_Age - 0.16) / 2.86);
                float2 blur = abs(_MainTex_TexelSize.xy) * (_ScreenParams.y / 360) * 9 * defocus;
                float3 forest = 0;
                [unroll] for (int k = 0; k < 24; k++)
                {
                    float angle = k * 2.39996;
                    float fraction = (k + 0.5) / 24;
                    float2 tap = float2(cos(angle),sin(angle)) * sqrt(fraction) * blur;
                    float2 streak = (uv - _Center) * fraction * 0.24 * front * sqrt(wave);
                    forest += tex2D(_MainTex,saturate(uv + tap - streak)).rgb / 24;
                }
                // ScreenCapture stores display-encoded pixels in its runtime texture.
                #ifndef UNITY_COLORSPACE_GAMMA
                forest = GammaToLinearSpace(forest);
                #endif
                // A single transparent annulus clears even the farthest corner before white begins.
                float travel = saturate((_Age - 0.68) / (_WhiteStart - 0.68));
                float width = lerp(0.011, 0.13, travel);
                float ringRadius = (reach + 0.14) * pow(travel, 1.36);
                float ring = (1 - smoothstep(0, width, abs(dist - ringRadius)))
                    * smoothstep(0, 0.07, travel);
                float3 color = lerp(forest, float3(1,0.79,0.48), 0.40 * ring);
                float light = (1 - smoothstep(radius - softness,radius + softness,dist))
                    * smoothstep(0, 0.045, wave);
                color = lerp(color,1,light);
                float size = 0.22 * first + 0.32 * second;
                float s,c; sincos(_Age * 2.3,s,c);
                float2 a = abs(float2(c * delta.x - s * delta.y,s * delta.x + c * delta.y));
                float along = max(a.x,a.y) / max(size,0.0001);
                float across = min(a.x,a.y) / max(0.0004, size * 0.032 * saturate(1-along));
                float rays = exp(-across*across) * saturate(1-along) * saturate(size*180);
                float halo = exp(-dist / max(0.0001,size * 0.095)) * saturate(size*180);
                color = lerp(color,float3(1,0.87,0.61),saturate(rays + halo) * (1-smoothstep(0.15,0.72,wave)));
                return float4(color,1);
            }
            ENDCG
        }
    }
}
