Shader "Custom/SpriteHologram"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Hologram Color", Color) = (0.3,0.8,1,1)
        _Alpha ("Alpha", Range(0,1)) = 0.7
        
        // Color blending
        _ColorBlend ("Hologram Color Blend", Range(0,1)) = 0.5
        _Brightness ("Brightness", Range(0.5,2)) = 1.2
        
        // Scanlines
        _ScanlineFrequency ("Scanline Frequency", Range(50,500)) = 200
        _ScanlineSpeed ("Scanline Speed", Range(0,5)) = 1
        _ScanlineIntensity ("Scanline Intensity", Range(0,1)) = 0.2
        
        // Flicker
        _FlickerSpeed ("Flicker Speed", Range(0,20)) = 8
        _FlickerAmount ("Flicker Amount", Range(0,0.3)) = 0.1
        
        // Edge Glow
        _EdgeGlow ("Edge Glow Strength", Range(0,2)) = 1.0
        _EdgeThickness ("Edge Thickness", Range(0,0.5)) = 0.15
        
        // Noise/Glitch
        _NoiseTex ("Noise Texture", 2D) = "white" {}
        _NoiseStrength ("Glitch Strength", Range(0,0.2)) = 0.05
        _GlitchSpeed ("Glitch Speed", Range(0,10)) = 3
        
        // Distortion
        _DistortionAmount ("Distortion Amount", Range(0,0.05)) = 0.01
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        LOD 100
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

            struct appdata_t
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float2 worldPos : TEXCOORD1;
                float4 color : COLOR;
            };

            sampler2D _MainTex;
            sampler2D _NoiseTex;
            float4 _Color;
            float _Alpha;
            float4 _MainTex_ST;
            
            float _ColorBlend;
            float _Brightness;
            float _ScanlineFrequency;
            float _ScanlineSpeed;
            float _ScanlineIntensity;
            float _FlickerSpeed;
            float _FlickerAmount;
            float _EdgeGlow;
            float _EdgeThickness;
            float _NoiseStrength;
            float _GlitchSpeed;
            float _DistortionAmount;

            v2f vert(appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xy;
                o.color = v.color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // Horizontal distortion/waviness
                float distortion = sin(i.uv.y * 20 + _Time.y * 2) * _DistortionAmount;
                float2 distortedUV = i.uv + float2(distortion, 0);
                
                // Sample original sprite
                fixed4 spriteCol = tex2D(_MainTex, distortedUV);
                
                // Discard if transparent
                if (spriteCol.a < 0.01) discard;
                
                // Keep original sprite color and blend with hologram color
                float3 originalColor = spriteCol.rgb;
                float3 hologramTint = lerp(originalColor, _Color.rgb, _ColorBlend);
                
                // Edge detection for glow
                float2 edgeOffset = float2(_EdgeThickness, _EdgeThickness) * 0.1;
                float edgeAlpha = spriteCol.a;
                edgeAlpha -= tex2D(_MainTex, distortedUV + float2(edgeOffset.x, 0)).a * 0.5;
                edgeAlpha -= tex2D(_MainTex, distortedUV - float2(edgeOffset.x, 0)).a * 0.5;
                edgeAlpha -= tex2D(_MainTex, distortedUV + float2(0, edgeOffset.y)).a * 0.5;
                edgeAlpha -= tex2D(_MainTex, distortedUV - float2(0, edgeOffset.y)).a * 0.5;
                edgeAlpha = saturate(abs(edgeAlpha));
                
                // Apply hologram tint with brighter edges
                float3 edgeColor = _Color.rgb * 1.8; // Brighter hologram edges
                spriteCol.rgb = lerp(hologramTint, edgeColor, edgeAlpha * _EdgeGlow);
                
                // Scanlines (horizontal moving lines)
                float scanline = sin((i.worldPos.y + _Time.y * _ScanlineSpeed) * _ScanlineFrequency);
                scanline = scanline * 0.5 + 0.5; // Remap to 0-1
                spriteCol.rgb *= 1.0 - (scanline * _ScanlineIntensity);
                
                // Flickering effect
                float flicker = sin(_Time.y * _FlickerSpeed) * 0.5 + 0.5;
                flicker = lerp(1.0 - _FlickerAmount, 1.0, flicker);
                spriteCol.rgb *= flicker;
                
                // Random glitch noise
                float noiseTime = floor(_Time.y * _GlitchSpeed);
                float2 noiseUV = i.uv * 5 + noiseTime;
                fixed4 noise = tex2D(_NoiseTex, noiseUV);
                spriteCol.rgb += (noise.rgb - 0.5) * _NoiseStrength;
                
                // Occasional horizontal glitch lines
                float glitchLine = step(0.98, frac(sin(i.uv.y * 50 + noiseTime) * 43758.5453));
                spriteCol.rgb += glitchLine * _Color.rgb * 0.3;
                
                // Brightness adjustment
                spriteCol.rgb *= _Brightness;
                
                // Apply vertex color tint (from SpriteRenderer.color)
                spriteCol.rgb *= i.color.rgb;
                
                // Final alpha with flicker
                spriteCol.a *= _Alpha * flicker * i.color.a;
                
                return spriteCol;
            }
            ENDCG
        }
    }
    Fallback "Sprites/Default"
}