Shader "ChemLabVR/BalloonLatex"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Vertex {
                float4 position : POSITION;
                float3 normal : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct Varyings {
                float4 position : SV_POSITION;
                float3 world : TEXCOORD0;
                half3 normal : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };
            Varyings vert(Vertex v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.world = TransformObjectToWorld(v.position.xyz);
                o.position = TransformWorldToHClip(o.world);
                o.normal = TransformObjectToWorldNormal(v.normal);
                return o;
            }
            half4 frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                half3 n = normalize(i.normal);
                half3 v = GetWorldSpaceNormalizeViewDir(i.world);
                half3 l = normalize(half3(-.46h,.88h,-.23h));
                half edge = 1 - saturate(dot(v,n));
                half gloss = saturate(dot(n,normalize(v+l)));
                half3 col = lerp(half3(.21h,.004h,.029h),half3(.95h,.048h,.14h),saturate(.38h+.64h*dot(n,l)));
                col += half3(.25h,.06h,.12h)*edge*edge + .47h*pow(gloss,90.h) + .12h*pow(gloss,12.h);
                return half4(col,1);
            }
            ENDHLSL
        }
    }
}
