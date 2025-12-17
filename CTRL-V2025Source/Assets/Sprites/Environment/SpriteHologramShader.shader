Shader "Custom/SpriteHologram"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint Color", Color) = (0,1,1,1)
        _Alpha ("Alpha", Range(0,1)) = 1
        _NoiseTex ("Noise Texture", 2D) = "white" {}
        _NoiseStrength ("Noise Strength", Range(0,0.3)) = 0.1
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        LOD 100
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        Lighting Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t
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
            sampler2D _NoiseTex;
            float _NoiseStrength;
            float4 _Color;
            float _Alpha;
            float4 _MainTex_ST;

            v2f vert(appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 spriteCol = tex2D(_MainTex, i.uv);

                // Apply strong cyan tint
                spriteCol.rgb = lerp(spriteCol.rgb, _Color.rgb, 0.7);

                // Simple noise glitch
                fixed4 noise = tex2D(_NoiseTex, i.uv * 3 + _Time.y); // scale UV for more variation
                spriteCol.rgb += (noise.rgb - 0.5) * _NoiseStrength;

                spriteCol.a *= _Alpha;
                return spriteCol;
            }
            ENDCG
        }
    }
}
