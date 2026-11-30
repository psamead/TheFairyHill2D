Shader "The Fairy Hills/First Iron Pulse"
{
    Properties
    {
        [PerRendererData] _MainTex ("Beam mask", 2D) = "white" {}
        [HideInInspector] _PulseHalo ("Radial halo", Float) = 0
        [HideInInspector] _RayTravel ("Reach and seconds since emission", Vector) = (1,0,0,0)
        [HideInInspector] _PulseAge ("Seconds since impact", Float) = -1
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex BeamVertex
            #pragma fragment BeamFragment
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

            struct Attributes { float3 positionOS : POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; };
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                float _PulseAge;
                float _PulseHalo;
                float4 _RayTravel;
            CBUFFER_END

            Varyings BeamVertex(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.uv = input.uv;
                output.color = input.color * unity_SpriteColor;
                return output;
            }

            half4 BeamFragment(Varyings input) : SV_Target
            {
                if (_PulseHalo > 0.5)
                {
                    float2 offset = 2 * input.uv - 1;
                    float r2 = dot(offset, offset);
                    float hot = exp2(-110 * r2);
                    float warm = exp2(-14 * r2);
                    float haze = exp2(-5 * r2) * (1 - smoothstep(0.55, 1, r2));
                    float3 tint = lerp(float3(0.54, 0.70, 1), float3(1, 0.87, 0.48), warm);
                    float rays = 0;
                    if (_PulseHalo > 1.5)
                    {
                        // Two perpendicular tapered strokes produce four tips rotating around the fixed hit.
                        float age = max(0, _PulseAge);
                        float sn, cs;
                        sincos(age * 1.65 + 0.18, sn, cs);
                        float2 p = abs(float2(cs * offset.x - sn * offset.y, sn * offset.x + cs * offset.y));
                        float along = max(p.x, p.y);
                        float across = min(p.x, p.y);
                        float glint = 0.5 + 0.5 * cos(age * 9.5);
                        float extent = 0.62 + 0.30 * max(glint, exp2(-age * 12));
                        float taper = saturate(1 - along / extent);
                        float stroke = 0.004 + 0.04 * taper;
                        float filtered = max(stroke, 0.5 * fwidth(across));
                        rays = taper * (stroke / filtered) * exp2(-across / filtered) * (0.55 + glint);
                        float whiteCore = taper * (1 - smoothstep(0.0, max(0.013, fwidth(across)), across));
                        rays += whiteCore;
                        tint = lerp(tint, float3(1, 1, 1), saturate(whiteCore + rays));
                    }
                    return half4(lerp(tint, float3(1, 0.99, 0.88), hot),
                                 saturate(hot + 0.55 * warm + 0.28 * haze + rays)) * input.color;
                }
                float spread = smoothstep(0, 0.48, _PulseAge);
                float2 maskUV = float2(input.uv.x, 0.5 + (input.uv.y - 0.5) * lerp(1, 1.8, spread));
                half4 mask = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, maskUV);
                // Map the growing ray back to its final length so the crests advance toward the wall.
                float phase = input.uv.x * _RayTravel.x * 3.30 - _RayTravel.y * 2.65;
                float crest = pow(saturate(0.5 + 0.5 * cos(6.2831853 * phase)), 1.6);
                float transmission = lerp(0.14, 1.0, crest);
                if (_PulseAge < 0)
                    return half4(mask.rgb, mask.a * transmission) * input.color;

                float x = input.uv.x;
                float radius = sqrt(max(0.0001, 4 * x * (1 - x)));
                float y = (2 * maskUV.y - 1) / radius;
                float edge = abs(y);
                float core = exp2(-edge * edge * 210);
                float flicker = 0.94 + 0.045 * sin(_PulseAge * 14) + 0.015 * sin(_PulseAge * 31);

                float body = lerp(mask.a, mask.a * (0.27 + 0.22 * exp2(-edge * edge * 10)), spread);
                float opacity = max(core, body) * flicker * lerp(transmission, 0.68 + 0.32 * crest, spread);
                float3 color = lerp(mask.rgb, float3(1, 0.98, 0.83), core);
                // Each head advances in +U. Its tail extends only behind it. The envelope
                // radius brings even the widest orbits back to the common endpoints.
                float totalLight = 0;
                float3 strandLight = 0;
                float aa = max(0.015, fwidth(y));
                [unroll] for (int lane = 0; lane < 12; lane++)
                {
                    float seed = frac(lane * 0.618034 + 0.17);
                    float speed = 0.72 + 0.69 * seed;
                    float progress = frac(_PulseAge * speed + frac(lane * 0.382 + seed * 0.46));
                    float head = progress * 1.28;
                    float behind = head - x;
                    bool mote = lane >= 8;
                    float tail = mote ? 0.04 + 0.03 * seed : 0.16 + 0.15 * seed;
                    float segment = smoothstep(-0.010, 0.010, behind) * pow(saturate(1 - behind / tail), 1.5);
                    float laneY = (0.36 + 0.49 * seed) * sin(x * (6.8 + seed * 3) - _PulseAge * (3.5 + seed) + lane * 2.4);
                    if (lane < 2) laneY *= 0.26;
                    float width = mote ? 0.044 : 0.028 + seed * 0.025;
                    float distance = abs(y - laneY);
                    float filament = 1 - smoothstep(width * 0.4, width + aa, distance);
                    float halo = exp2(-distance * distance * 100) * 0.22;
                    float light = segment * (filament + halo) * smoothstep(0, 0.05, x);
                    float3 tint = lane % 4 == 1 ? float3(0.59, 0.84, 1) :
                                  lane % 4 == 2 ? float3(0.91, 0.98, 0.70) : float3(1, 0.90, 0.62);
                    totalLight += light;
                    strandLight += light * tint;
                }
                float flow = saturate(totalLight) * spread;
                color = lerp(color, strandLight / max(totalLight, 0.0001), flow);
                opacity = lerp(opacity, 1, flow);
                float haze = exp2(-2.5 * edge * edge) * (1 - smoothstep(1.45, 1.8, edge)) * spread;
                float glowAlpha = 0.36 * haze;
                float3 glow = lerp(float3(0.50, 0.69, 1), float3(1, 0.86, 0.57), saturate(1 - edge));
                float combined = opacity + (1 - opacity) * glowAlpha;
                color = (color * opacity + glow * (1 - opacity) * glowAlpha) / max(combined, 0.0001);
                return half4(color, combined) * input.color;
            }
            ENDHLSL
        }
    }
}
