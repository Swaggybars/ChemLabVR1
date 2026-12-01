
Shader "Custom/LiquidCutoutURP"
{
    Properties
    {
        _BaseColor ("Liquid Color", Color) = (0.1, 0.5, 0.9, 0.6)
        _PlanePoint ("Cut Plane Position", Vector) = (0, 0, 0, 0)
        _PlaneNormal ("Cut Plane Normal", Vector) = (0, 1, 0, 0)
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
        }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _PlanePoint;
                float4 _PlaneNormal;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;

                VertexPositionInputs positions =
                    GetVertexPositionInputs(input.positionOS.xyz);

                output.positionCS = positions.positionCS;
                output.positionWS = positions.positionWS;

                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float3 normal = normalize(_PlaneNormal.xyz);

                float distanceFromPlane =
                    dot(input.positionWS - _PlanePoint.xyz, normal);

                clip(-distanceFromPlane);

                return _BaseColor;
            }

            ENDHLSL
        }
    }
}
