Shader "Doom/PixelLighting"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)
        _Emission ("Emission", Range(0,2)) = 0
        _PixelSize ("Pixel Size", Range(1, 32)) = 4
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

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
            fixed4 _Color;
            float _Emission;
            float _PixelSize;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // Pixelation effect
                float2 pixelUV = floor(i.uv * (1.0 / _PixelSize) * _ScreenParams.xy) * _PixelSize / _ScreenParams.xy;
                
                fixed4 col = tex2D(_MainTex, pixelUV) * _Color;
                
                // Simple lighting based on emission
                col.rgb += col.rgb * _Emission * 0.5;
                
                return col;
            }
            ENDCG
        }
    }
}
