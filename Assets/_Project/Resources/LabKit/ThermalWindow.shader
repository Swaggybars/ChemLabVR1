Shader "ChemLabVR/ThermalWindow"
{
    Properties { _Heat ("Heat", Range(0,1)) = 0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float _Heat;
            CBUFFER_END
            struct Vertex {
                float4 position : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct Varyings {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };
            Varyings vert(Vertex v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.position = TransformObjectToHClip(v.position.xyz);
                o.uv = v.uv;
                return o;
            }
            half4 frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float2 p = (i.uv-float2(.5,.27))*float2(1.96,1);
                float ray = dot(p,p);
                half3 color = half3(.003,.008,.018)+half3(.01,.016,.021)*i.uv.y;
                color += _Heat*half3(.94,.18,.017)/(1+24*ray);
                color += _Heat*_Heat*half3(.19,.34,.12)/(1+105*ray);
                return half4(color,1);
            }
            ENDHLSL
        }
    }
}
