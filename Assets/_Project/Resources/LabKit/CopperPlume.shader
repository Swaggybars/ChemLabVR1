Shader "ChemLabVR/CopperPlume"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+4" "RenderType"="Transparent" }
        Pass
        {
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Vertex {
                float4 position : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct Interpolators {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
                UNITY_VERTEX_OUTPUT_STEREO
            };
            Interpolators vert(Vertex v)
            {
                Interpolators o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.position = TransformObjectToHClip(v.position.xyz);
                o.uv = v.uv * 2 - 1;
                o.color = v.color;
                return o;
            }
            half4 frag(Interpolators i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                half r2 = dot(i.uv,i.uv);
                // White particles are small specular bubbles in the solution.
                if (i.color.g>.92h)
                {
                    half edge = smoothstep(.32h,.8h,r2);
                    half shine = 1-smoothstep(.0h,.34h,length(i.uv-half2(-.27h,.36h)));
                    return half4(.83h,.95h,1.h,saturate(.1h+edge+shine)*(1-smoothstep(.68h,1.h,r2))*i.color.a);
                }
                // Smooth, overlapping density kernels avoid opaque clumps and hard edges.
                half density = saturate(1-r2);
                return half4(i.color.rgb,density*density*i.color.a);
            }
            ENDHLSL
        }
    }
}
