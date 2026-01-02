Shader "Custom/LedRGBShader"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}

        [Header(RGB Settings)]
        _Speed ("RGB Speed", Range(0, 0.2)) = 0.03
        _Width ("Gradient Width", Range(0.01, 0.5)) = 0.08
        _Saturation ("Saturation", Range(0, 1)) = 0.9
        _Brightness ("Brightness", Range(0, 1)) = 1
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "RenderType"="Transparent"
            "CanUseSpriteAtlas"="True"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        Lighting Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float _Speed;
            float _Width;
            float _Saturation;
            float _Brightness;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
                float3 worldPos : TEXCOORD1;
            };

            float3 HSVtoRGB(float3 c)
            {
                float4 K = float4(1.0, 2.0/3.0, 1.0/3.0, 3.0);
                float3 p = abs(frac(c.xxx + K.xyz) * 6.0 - K.www);
                return c.z * lerp(K.xxx, saturate(p - K.xxx), c.y);
            }

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 tex = tex2D(_MainTex, i.uv) * i.color;
                
                float hue = frac(
                    (i.worldPos.x + i.worldPos.y) * _Width +
                    _Time.y * _Speed
                );

                float3 rgb = HSVtoRGB(float3(hue, _Saturation, _Brightness));

                tex.rgb *= rgb;
                return tex;
            }
            ENDCG
        }
    }
}
