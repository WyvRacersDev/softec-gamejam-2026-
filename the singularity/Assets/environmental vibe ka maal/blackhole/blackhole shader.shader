Shader "Custom/BlackHoleURP"
{
    Properties
    {
        _Center ("Center", Vector) = (0.5, 0.5, 0, 0)
        _Radius ("Radius", Float) = 0.2
        _Strength ("Distortion Strength", Float) = 0.05
        _Softness ("Edge Softness", Float) = 0.05
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }

        Pass
        {
            Name "ForwardLit"
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            float4 _Center;
            float _Radius;
            float _Strength;
            float _Softness;

            TEXTURE2D(_CameraOpaqueTexture);
            SAMPLER(sampler_CameraOpaqueTexture);

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float4 screenPos : TEXCOORD0;
            };

            Varyings vert (Attributes v)
            {
                Varyings o;
                o.positionHCS = TransformObjectToHClip(v.positionOS);
                o.screenPos = ComputeScreenPos(o.positionHCS);
                return o;
            }

            half4 frag (Varyings i) : SV_Target
            {
                // Screen UV
                float2 uv = i.screenPos.xy / i.screenPos.w;

                // Direction from center
                float2 dir = uv - _Center.xy;

                // Distance
                float dist = length(dir);

                // Normalize direction
                float2 direction = normalize(dir + 1e-5);

                // Distortion (gravity effect)
                float distortion = _Strength / max(dist, 0.001);
                float2 distortedUV = uv - direction * distortion;

                // Sample screen
                float4 col = SAMPLE_TEXTURE2D(_CameraOpaqueTexture, sampler_CameraOpaqueTexture, distortedUV);

                // Black hole mask
                float mask = smoothstep(_Radius, _Radius - _Softness, dist);

                // Final color
                float4 finalColor = lerp(col, float4(0,0,0,1), mask);

                return finalColor;
            }

            ENDHLSL
        }
    }
}