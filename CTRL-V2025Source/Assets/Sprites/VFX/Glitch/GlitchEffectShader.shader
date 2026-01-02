Shader "Unlit/GlitchEffectShader"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}   // Main texture
        _Progress ("Progress", Range(0,1)) = 0  // [0,1], 0->min, 1->max
        _GridSize ("Grid Size", Float) = 32     // Grid size
        _Noise ("Irregularity", Range(0,0.2)) = 0.12    // Irregularity to not make a circle
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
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
            };

            sampler2D _MainTex;
            float _Progress;
            float _GridSize;
            float _Noise;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            // Irregularity hash
            float hash(float2 p)
            {
                return frac(sin(dot(p, float2(12.9898,78.233))) * 43758.5453);
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 blockIndex = floor(i.uv * _GridSize);
                float2 blockCenter = (blockIndex + 0.5) / _GridSize;

                float dist = distance(blockCenter, float2(0.5,0.5));
                float normalizedDist = 1.0 - saturate(dist / 0.707);

                // discrete dtep using ceil, not floor
                float discreteDist = ceil(normalizedDist * _GridSize) / _GridSize;

                // noise only if progress > 0, no blocks shown at the start
                float effectiveNoise = (_Progress > 0) ? hash(blockIndex*100)*_Noise : 0.0;

                float threshold = saturate(discreteDist + effectiveNoise);

                float mask = step(threshold, _Progress);

                fixed4 col = tex2D(_MainTex, i.uv);
                col.a *= mask;
                return col;
            }
            ENDCG
        }
    }
}
