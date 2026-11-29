Shader "SnowZippy/World Portal"
{
    Properties
    {
        _PortalView ("World view", 2D) = "black" {}
    }
    SubShader
    {
        Tags { "Queue"="Transparent+15" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_PortalView);
            SAMPLER(sampler_PortalView);

            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 p = input.uv * 2.0 - 1.0;
                float t = _Time.y;
                float a = atan2(p.y, p.x);
                float r = length(p) + 0.016 * sin(a * 9.0 + t * 2.2) + 0.011 * sin(a * 14.0 - t * 2.9);
                float rim = exp(-65.0 * abs(r - 0.79));
                float glow = exp(-12.0 * abs(r - 0.8));
                float vortex = 0.5 + 0.5 * sin(a * 5.0 + r * 26.0 - t * 4.0);
                float3 colorRim = lerp(float3(0.18,0.91,1.0),float3(0.89,0.32,1.0),vortex);
                float2 uv = 0.5 + p * 0.63 + 0.006 * sin(float2(a * 3.0 - t, a * 3.0 + t) + r * 9.0);
                float3 vista = SAMPLE_TEXTURE2D(_PortalView,sampler_PortalView,uv).rgb;
                float opening = 1.0 - smoothstep(0.74,0.80,r);
                float3 color = vista * 0.96;
                color = lerp(color,colorRim, saturate(glow * 0.65 + rim * 0.68));
                color += rim * 0.67 + vortex * glow * 0.11;
                return half4(color,saturate(opening + glow * 0.7 + rim * 0.5) * (1.0 - smoothstep(0.95,1.0,r)));
            }
            ENDHLSL
        }
    }
}
