// Simple URP lit shader that supports AR Foundation hard occlusion (XR_HARD_OCCLUSION keyword set by ARShaderOcclusion).
// Fragments that are behind the real-world environment depth are discarded, so real objects and hands occlude them.
Shader "XRShowcase/OcclusionLit"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (1, 1, 1, 1)
        _EmissionColor ("Emission", Color) = (0, 0, 0, 0)
        _OcclusionBias ("Occlusion Bias (NDC)", Float) = 0.0015
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile _ XR_HARD_OCCLUSION XR_SOFT_OCCLUSION

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _EmissionColor;
                float _OcclusionBias;
            CBUFFER_END

            #if defined(XR_HARD_OCCLUSION) || defined(XR_SOFT_OCCLUSION)
            TEXTURE2D_ARRAY(_EnvironmentDepthTexture);
            SAMPLER(sampler_EnvironmentDepthTexture);
            float4x4 _EnvironmentDepthProjectionMatrices[2];
            #endif

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                VertexPositionInputs pos = GetVertexPositionInputs(input.positionOS.xyz);
                output.positionCS = pos.positionCS;
                output.positionWS = pos.positionWS;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                #if defined(XR_HARD_OCCLUSION) || defined(XR_SOFT_OCCLUSION)
                {
                    uint eye = 0;
                    #if defined(UNITY_STEREO_INSTANCING_ENABLED) || defined(UNITY_STEREO_MULTIVIEW_ENABLED)
                    eye = unity_StereoEyeIndex;
                    #endif
                    float4 depthSpace = mul(_EnvironmentDepthProjectionMatrices[eye], float4(input.positionWS, 1.0));
                    float2 uv = (depthSpace.xy / depthSpace.w + 1.0) * 0.5;
                    if (all(uv > 0.0) && all(uv < 1.0))
                    {
                        float envDepth = SAMPLE_TEXTURE2D_ARRAY(_EnvironmentDepthTexture, sampler_EnvironmentDepthTexture, uv, eye).r;
                        float fragDepth = (depthSpace.z / depthSpace.w) * 0.5 + 0.5;
                        clip(envDepth + _OcclusionBias - fragDepth);
                    }
                }
                #endif

                Light mainLight = GetMainLight();
                float3 n = normalize(input.normalWS);
                half ndotl = saturate(dot(n, mainLight.direction));
                half3 ambient = SampleSH(n);
                half3 color = _BaseColor.rgb * (ambient + mainLight.color * ndotl) + _EmissionColor.rgb;
                return half4(color, 1.0);
            }
            ENDHLSL
        }
    }

    FallBack "Universal Render Pipeline/Unlit"
}
