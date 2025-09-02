Shader "Custom/DizzyOverlay"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)
        _BlurAmount ("Blur Amount", Range(0,1)) = 0.5
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        LOD 100
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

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
                float4 screenPos : TEXCOORD1;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _Color;
            float _BlurAmount;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.screenPos = ComputeScreenPos(o.vertex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // Convert to screen UV
                float2 screenUV = i.screenPos.xy / i.screenPos.w;
                
                // Simple blur effect
                fixed4 col = fixed4(0,0,0,0);
                float blur = _BlurAmount * 0.01;
                
                // Sample multiple points for blur
                col += tex2D(_MainTex, screenUV + float2(-blur, -blur));
                col += tex2D(_MainTex, screenUV + float2(-blur, blur));
                col += tex2D(_MainTex, screenUV + float2(blur, -blur));
                col += tex2D(_MainTex, screenUV + float2(blur, blur));
                col *= 0.25;
                
                // Apply color and alpha
                col *= _Color;
                return col;
            }
            ENDCG
        }
    }
} 