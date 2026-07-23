Shader "Custom/ChromaKey"
{
    Properties
    {
        _MainTex ("Webcam Texture", 2D) = "white" {}
        _KeyColor ("Key Color", Color) = (0.0, 1.0, 0.0, 1.0)
        _Similarity ("Similarity", Range(0.0, 1.0)) = 0.4
        _Smoothness ("Smoothness", Range(0.0, 1.0)) = 0.08
        _Spill ("Spill Reduction", Range(0.0, 1.0)) = 0.2
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        LOD 100

        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _KeyColor;
            float _Similarity;
            float _Smoothness;
            float _Spill;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            // RGB to YUV conversion for better chroma distance calculation
            float3 rgb2yuv(float3 rgb)
            {
                float y = 0.299 * rgb.r + 0.587 * rgb.g + 0.114 * rgb.b;
                float u = -0.14713 * rgb.r - 0.28886 * rgb.g + 0.436 * rgb.b;
                float v = 0.615 * rgb.r - 0.51499 * rgb.g - 0.10001 * rgb.b;
                return float3(y, u, v);
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);
                
                float3 yuv_col = rgb2yuv(col.rgb);
                float3 yuv_key = rgb2yuv(_KeyColor.rgb);
                
                // Calculate distance in UV chroma plane (ignores brightness differences)
                float chroma_dist = distance(yuv_col.yz, yuv_key.yz);
                
                // Mask calculation with smoothstep
                float mask = smoothstep(_Similarity, _Similarity + _Smoothness, chroma_dist);
                
                col.a *= mask;
                
                // Spill reduction: reduce the key color component if close to transparency
                if (mask < 1.0)
                {
                    float spill_factor = 1.0 - mask;
                    // Desaturate green towards a neutral mix of red and blue to remove green fringe/glow
                    col.g = lerp(col.g, (col.r + col.b) * 0.5, spill_factor * _Spill);
                }
                
                return col;
            }
            ENDCG
        }
    }
}
