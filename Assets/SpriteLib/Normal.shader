Shader "Aseprite/Normal"
{
    Properties
    {
        _MainTex ("Texture", Any) = "" {}
        _Color("Color", Color) = (1.0, 1.0,1.0,1.0)
        _ZWrite("ZWrite", Float) = 0
        _PixelSnap("Pixel Snap", Float) = 1

    }
    SubShader
    {
        Tags
        {
            "RenderType"="Transparent" "Queue" = "Transparent"
        }
        Lighting Off
        Blend SrcAlpha OneMinusSrcAlpha, One One
        ZWrite [_ZWrite]
        ZTest Always
        Fog
        {
            Mode Off
        }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            fixed4 _Color;
            sampler2D _MainTex;
            uniform half4 _MainTex_ST;

            struct appdata_t
            {
                half4 vertex : POSITION;
                fixed4 color : COLOR;
                half2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                half4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                half2 texcoord : TEXCOORD0;
            };

            v2f vert(appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.color = v.color * _Color;
                o.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);
                // o.texcoord = v.texcoord;
                o.vertex = UnityPixelSnap(o.vertex);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.texcoord) * i.color;
                return col;
            }
            ENDCG
        }
    }
    Fallback Off
}