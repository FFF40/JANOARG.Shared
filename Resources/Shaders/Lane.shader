
Shader "JANOARG/Lane/Default"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _MainTex ("Albedo (RGB)", 2D) = "white" {}
        _FadeStart ("Fade Start Distance", Float) = 10
        _FadeEnd ("Fade End Distance", Float) = 200
    }
    SubShader
    {
        // Plain unlit pass: works under both the Built-in pipeline and URP's
        // SRPDefaultUnlit path. Surface shaders are not supported by SRP, which is
        // why this is a regular vertex/fragment shader.
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        LOD 200

        Pass
        {
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            // make fog work
            #pragma multi_compile_fog

            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            float _FadeStart;
            float _FadeEnd;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float3 worldPos : TEXCOORD1;
                float4 vertex : SV_POSITION;
                UNITY_FOG_COORDS(2)
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                UNITY_TRANSFER_FOG(o, o.vertex);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 c = tex2D(_MainTex, i.uv) * _Color;

                float dist = distance(_WorldSpaceCameraPos, i.worldPos);
                float fadeAlpha = 1 - saturate((dist - _FadeStart) / (_FadeEnd - _FadeStart));

                float alpha = c.a * fadeAlpha;

                // Fog fades the ribbon out with distance, the same way the hit shader does it.
                // fogCoord only exists in the fog-enabled variants; multi_compile_fog also
                // generates FOG_OFF, where UNITY_FOG_COORDS declares nothing.
                // UNITY_TRANSFER_FOG stores the fog factor itself on the mobile/SM2.0 path but
                // the clip-space z on SM3.0, where it has to be converted; reading fogCoord.x
                // raw only lined up by accident under reversed-Z.
                #if defined(FOG_LINEAR) || defined(FOG_EXP) || defined(FOG_EXP2)
                    #if (SHADER_TARGET < 30) || defined(SHADER_API_MOBILE)
                        alpha *= saturate(i.fogCoord.x);
                    #else
                        UNITY_CALC_FOG_FACTOR(i.fogCoord.x);
                        alpha *= saturate(unityFogFactor);
                    #endif
                #endif

                // The far end of every lane fades to alpha 0 but still rasterises and blends.
                // Discard those fragments: for a ZWrite-off transparent pass this is pure
                // fillrate/blend saving right where the lane overdraw is worst.
                clip(alpha - 0.004);

                return fixed4(c.rgb, alpha);
            }
            ENDCG
        }
    }
}
