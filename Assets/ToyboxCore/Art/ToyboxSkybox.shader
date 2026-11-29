Shader "Toybox/GradientSkybox"
{
    Properties
    {
        _TopColor ("Top Color", Color) = (0.56, 0.85, 1, 1)
        _HorizonColor ("Horizon Color", Color) = (1, 0.84, 0.96, 1)
        _BottomColor ("Bottom Color", Color) = (0.62, 0.95, 0.88, 1)
        _Exponent ("Horizon Falloff", Range(0.2, 6)) = 1.4
        _SunColor ("Sun Color", Color) = (1, 0.97, 0.86, 1)
        _SunSize ("Sun Size", Range(0, 0.4)) = 0.055
        _SunDirection ("Sun Direction", Vector) = (0.35, 0.55, -0.75, 0)
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _TopColor;
            fixed4 _HorizonColor;
            fixed4 _BottomColor;
            fixed4 _SunColor;
            float _Exponent;
            float _SunSize;
            float4 _SunDirection;

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 dir : TEXCOORD0;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.dir = v.vertex.xyz;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float3 dir = normalize(i.dir);
                float horizon = pow(saturate(1.0 - abs(dir.y)), _Exponent);

                fixed3 sky = lerp(_TopColor.rgb, _HorizonColor.rgb, horizon);
                sky = lerp(sky, _BottomColor.rgb, saturate(-dir.y * 2.0));

                float sunDot = saturate(dot(dir, normalize(_SunDirection.xyz)));
                float sun = smoothstep(1.0 - _SunSize, 1.0, sunDot);
                float halo = pow(sunDot, 32.0) * 0.35;

                fixed3 col = sky + _SunColor.rgb * (sun * 1.2 + halo);
                return fixed4(col, 1);
            }
            ENDCG
        }
    }
    Fallback Off
}
