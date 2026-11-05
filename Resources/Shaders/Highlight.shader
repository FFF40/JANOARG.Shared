Shader "JANOARG/Highlight/Default"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _MainTex ("Texture", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
        // Alpha blended, not additive: charts run on both dark and light backgrounds
        // (13 of 38 have a background brighter than 0.5 luminance), and adding light
        // on a near-white field just clips to white and destroys the note's colour.
        // Separate alpha blend, carried over from Hit.shader: the highlight and its glow
        // also render into the options panel preview camera's RenderTexture, which is
        // cleared to alpha 0. Straight SrcAlpha/OneMinusSrcAlpha under-accumulates the
        // destination alpha there and the RawImage composite multiplies it in a second
        // time, darkening the glow. Against an opaque destination dstA is already 1 and
        // srcA + 1*(1-srcA) = 1, so the in-game player is unchanged.
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        ZWrite Off
        Cull Off
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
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
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _Color;

            v2f vert (appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                UNITY_TRANSFER_FOG(o,o.vertex);
                return o;
            }

            // The fog coordinate is the project's lane fade: linear 0-200, matching the
            // 200 unit cull distance in LanePlayer, so it ramps across the whole visible
            // lane rather than only at spawn. Without it the highlight pops in while the
            // note it belongs to fades.
            // The 1.2x is deliberate and preserved from the original Hit shader: it puts
            // the highlight at full opacity within z <= 33 while the note carries on
            // ramping, so the cue stays stronger than the note it marks.
            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv) * _Color;

                float fade = 1;
                #if defined(FOG_LINEAR) || defined(FOG_EXP) || defined(FOG_EXP2)
                    fade = min(max(i.fogCoord.x, 0) * 1.2, 1);
                #endif
                col.a *= fade;

                return col;
            }
            ENDCG
        }
    }
}
