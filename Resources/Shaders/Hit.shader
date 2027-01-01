Shader "JANOARG/Hit/Default"
{
    Properties
    {
        _FadeStart ("Fade Start Distance", Float) = 10
        _FadeEnd ("Fade End Distance", Float) = 200
        _Color ("Color", Color) = (1,1,1,1)
        _MainTex ("Texture", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Fade" }
        // Separate alpha blend so this renders correctly into a transparent render target
        // (the options panel preview camera clears its RenderTexture to alpha 0). Straight
        // SrcAlpha/OneMinusSrcAlpha under-accumulates destination alpha there, which the
        // RawImage composite then multiplies in a second time, darkening transparent pixels.
        // Against an opaque destination dstA is already 1 and srcA + 1*(1-srcA) = 1, so this
        // leaves the in-game player unchanged.
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        ZWrite Off
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            // make fog work
            #pragma multi_compile_fog
            #pragma multi_compile_instancing

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                UNITY_FOG_COORDS(1)
                float3 worldPos : TEXCOORD2;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _Color;
            float _FadeStart;
            float _FadeEnd;

            v2f vert (appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                UNITY_TRANSFER_FOG(o,o.vertex); 
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // sample the texture
                fixed4 col = tex2D(_MainTex, i.uv) * _Color;
                // fogCoord only exists in the fog-enabled variants; multi_compile_fog
                // also generates FOG_OFF, where UNITY_FOG_COORDS declares nothing.
                // Visibility the scene fog leaves here, the same value UNITY_APPLY_FOG would
                // use: UNITY_TRANSFER_FOG stores the fog factor itself on the mobile/SM2.0
                // path but the clip-space z on SM3.0, where it has to be converted. Reading
                // fogCoord.x raw only lined up by accident under reversed-Z.
                // The same distance ramp the lane ribbon uses, so a note leaves the screen on the
                // curve of the lane it sits on rather than on the fog alone.
                float dist = distance(_WorldSpaceCameraPos, i.worldPos);
                col.a *= 1 - saturate((dist - _FadeStart) / (_FadeEnd - _FadeStart));

                float fade = 1;
                #if defined(FOG_LINEAR) || defined(FOG_EXP) || defined(FOG_EXP2)
                    #if (SHADER_TARGET < 30) || defined(SHADER_API_MOBILE)
                        fade = saturate(i.fogCoord.x);
                    #else
                        UNITY_CALC_FOG_FACTOR(i.fogCoord.x);
                        fade = saturate(unityFogFactor);
                    #endif
                #endif
                col.a *= fade;
                return col;
            }
            ENDCG
        }
    }
}
