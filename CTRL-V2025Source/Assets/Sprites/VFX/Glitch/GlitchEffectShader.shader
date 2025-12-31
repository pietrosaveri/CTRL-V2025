Shader "Unlit/GlitchEffectShader"
{
    Properties
    {
        _MainTex("Texture", 2D) = "white" {}
        _Progress("Wipe Progress", Range(0,1)) = 0
        _EdgeSoftness("Edge Softness", Range(0,0.1)) = 0.02
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Overlay" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off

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
            float _Progress;
            float _EdgeSoftness;

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv;

                // distanza dal bordo più vicino
                float2 d = min(uv, 1.0 - uv);
                float dist = min(d.x, d.y);

                // calcola radius dai bordi verso il centro
                float radius = _Progress * 0.5; // 0->0.5

                // smoothstep per bordo morbido
                float mask = smoothstep(radius, radius - _EdgeSoftness, dist);

                fixed4 col = tex2D(_MainTex, uv);
                col.a *= mask;

                return col;
            }
            ENDCG
        }
    }
}
