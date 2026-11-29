Shader "Frostline/Frozen Trail"
{
    Properties
    {
        _Ice ("Ice", Color) = (0.26,0.71,0.89,1)
        _Edge ("Edge", Color) = (0.04,0.31,0.52,1)
        _Glint ("Glint", Color) = (0.68,0.96,1,1)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Ice, _Edge, _Glint;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 world : TEXCOORD0; float band : TEXCOORD1; float fog : TEXCOORD2; float top : TEXCOORD3; };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.world = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.world);
                output.band = input.positionOS.x + 0.5;
                output.fog = ComputeFogFactor(output.positionCS.z);
                output.top = input.normalOS.y;
                return output;
            }

            float RandomCell(float2 cell)
            {
                return frac(sin(dot(cell, float2(23.667, 83.123))) * 4375.844);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 p = input.world.xz * float2(0.9, 0.58);
                p.x += p.y * 0.51;
                float2 cell = floor(p);
                float2 tile = frac(p);
                float face = step(1, tile.x + tile.y);
                float facet = RandomCell(cell + face * 0.27);
                float spine = abs(tile.x + tile.y - 1);
                float grain = lerp(0.88, 1.13, facet);
                float crack = (1 - smoothstep(0.004, max(0.017, fwidth(spine) * 1.3), spine)) * step(0.56, facet);
                float width = abs(input.band - 0.5) * 2;
                float lanes = abs(width - 0.32);
                float laneMark = (1 - smoothstep(0.006, 0.015, lanes)) * smoothstep(0.16, 0.22, frac(input.world.z * 0.26));
                float powder = smoothstep(0.90, 0.945, width) - smoothstep(0.975, 0.99, width);
                half3 color = lerp(_Ice.rgb * grain, _Edge.rgb, smoothstep(0.70, 1.0, width) * 0.78);
                color = lerp(color, _Glint.rgb, crack * 0.37 + laneMark * 0.30 + powder * 0.48);
                color = lerp(_Edge.rgb * 0.83, color, saturate(input.top));
                return half4(MixFog(color, input.fog), 1);
            }
            ENDHLSL
        }
    }
}
