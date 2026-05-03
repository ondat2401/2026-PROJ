Shader "Hidden/PostProcess/StaticNoise"
{
    HLSLINCLUDE

    #pragma target 4.5
    #pragma only_renderers d3d11 playstation xboxone xboxseries vulkan metal switch

    #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
    #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"

    struct Attributes
    {
        uint vertexID : SV_VertexID;
        UNITY_VERTEX_INPUT_INSTANCE_ID
    };

    struct Varyings
    {
        float4 positionCS : SV_POSITION;
        float2 texcoord   : TEXCOORD0;
        UNITY_VERTEX_OUTPUT_STEREO
    };

    Varyings Vert(Attributes input)
    {
        Varyings output;
        UNITY_SETUP_INSTANCE_ID(input);
        UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
        output.positionCS = GetFullScreenTriangleVertexPosition(input.vertexID);
        output.texcoord = GetFullScreenTriangleTexCoord(input.vertexID);
        return output;
    }

    TEXTURE2D_X(_InputTexture);
    float _NoiseIntensity;
    float _ScanlineIntensity;
    float _ScanlineSpeed;
    float _DistortionStrength;
    float _DistortionFrequency;
    float _DistortionRate;
    float _Time2;

    // Hash-based noise — nhanh, không cần texture
    float Hash(float2 p)
    {
        float3 p3 = frac(float3(p.xyx) * 0.1031);
        p3 += dot(p3, p3.yzx + 33.33);
        return frac((p3.x + p3.y) * p3.z);
    }

    float4 Frag(Varyings input) : SV_Target
    {
        UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

        float2 uv = input.texcoord;
        float time = _Time2;

        // === VHS Distortion — frequency controls how often it appears ===
        float distortLine = sin(uv.y * 50.0 + time * 3.0) * 0.5 + 0.5;
        // Random pulse based on rate — higher rate = more checks per second
        float pulseRandom = Hash(float2(floor(time * _DistortionRate), 0.0));
        // Frequency controls threshold: 0 = never triggers, 1 = always triggers
        float distortPulse = step(1.0 - _DistortionFrequency, pulseRandom);
        float2 distortedUV = uv;
        distortedUV.x += distortLine * distortPulse * _DistortionStrength;

        // Load pixel
        uint2 positionSS = distortedUV * _ScreenSize.xy;
        positionSS = clamp(positionSS, uint2(0, 0), uint2(_ScreenSize.xy) - 1);
        float4 color = LOAD_TEXTURE2D_X(_InputTexture, positionSS);

        // === Static noise — nhiễu hạt ngẫu nhiên ===
        float noise = Hash(uv * _ScreenSize.xy + time * 1000.0);
        float3 noiseColor = float3(noise, noise, noise);
        color.rgb = lerp(color.rgb, noiseColor, _NoiseIntensity);

        // === Scanlines — dòng quét ngang ===
        float scanline = sin((uv.y * _ScreenSize.y * 0.5) + time * _ScanlineSpeed) * 0.5 + 0.5;
        scanline = pow(scanline, 1.5);
        color.rgb *= lerp(1.0, scanline, _ScanlineIntensity);

        return color;
    }

    ENDHLSL

    SubShader
    {
        Tags { "RenderPipeline" = "HDRenderPipeline" }

        Pass
        {
            Name "StaticNoise"

            ZWrite Off
            ZTest Always
            Blend Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            ENDHLSL
        }
    }

    Fallback Off
}
