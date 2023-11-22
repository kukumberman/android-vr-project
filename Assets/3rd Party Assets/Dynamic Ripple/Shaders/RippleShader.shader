Shader "Unlit/RippleShader"
{
    Properties
    {
        _Damping ("Damping", Float) = 0.99
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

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

            sampler2D _PrevRT;
            sampler2D _CurrentRT;
            float4 _CurrentRT_TexelSize;
            float _Damping;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float3 size = float3(_CurrentRT_TexelSize.xy,0);
                float2 uv = i.uv;

                float p1 = tex2D(_CurrentRT, uv - size.zy).r;
                float p2 = tex2D(_CurrentRT, uv - size.xz).r;
                float p3 = tex2D(_CurrentRT, uv + size.xz).r;
                float p4 = tex2D(_CurrentRT, uv + size.zy).r;

                float p0 = tex2D(_PrevRT, uv).r;

                float d = (p1 + p2 + p3 + p4)/2 - p0;
                d *= _Damping;
                return d;
            }
            ENDCG
        }
    }
}
