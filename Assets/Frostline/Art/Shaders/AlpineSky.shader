Shader "Frostline/Alpine Sky"
{
    Properties
    {
        _Zenith ("Zenith", Color) = (0.14,0.41,0.69,1)
        _Horizon ("Horizon", Color) = (0.73,0.89,0.98,1)
        _Sun ("Sun", Color) = (1,0.84,0.69,1)
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Zenith, _Horizon, _Sun;
            CBUFFER_END
            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 ray : TEXCOORD0; };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.ray = input.positionOS.xyz;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 ray = normalize(input.ray);
                float sun = saturate(dot(ray, normalize(float3(-0.31, 0.19, 0.93))));
                float horizonFade = pow(saturate(ray.y * 1.55 + 0.02), 0.55);
                half3 sky = lerp(_Horizon.rgb, _Zenith.rgb, horizonFade);
                sky = lerp(sky, _Sun.rgb, pow(sun, 23) * 0.43);
                sky = lerp(sky, _Sun.rgb, smoothstep(0.99916, 0.99948, sun));
                return half4(sky, 1);
            }
            ENDHLSL
        }
    }
}
