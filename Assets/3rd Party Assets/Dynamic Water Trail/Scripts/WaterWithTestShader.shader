Shader "Unlit/WaterWithTestShader"
{
    Properties
    {
        [PerRendererData]
        _MainTex ("Texture", 2D) = "white" {}
        _RenderTex ("Render Texture", 2D) = "white" {}
        _RippleColor ("Ripple Color", Color) = (1, 1, 1, 1)
        _Height ("Height", Float) = 0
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
                float4 worldPos : TEXCOORD1;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;

            sampler2D _RenderTex;
            fixed4 _RippleColor;
            float3 _CameraWorldPosition;
            float _CameraOrthographicSize;
            float _Height;
            fixed4 _TestColor;

            float2 GetUV(float4 worldPos)
            {
                float2 uv = worldPos.xz - _CameraWorldPosition.xz;
                uv = uv / (_CameraOrthographicSize * 2);
                uv += 0.5;
                return uv;
            }

            v2f vert (appdata v)
            {
                v2f o;
                o.worldPos = mul(unity_ObjectToWorld, v.vertex);
                float2 uv = GetUV(o.worldPos);
                float ripples = tex2Dlod(_RenderTex, float4(uv.x, uv.y, 0, 0)).b;
                float4 offset = float4(0, ripples * _Height, 0, 0);
                o.vertex = UnityObjectToClipPos(v.vertex + offset);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = fixed4(i.uv.x, i.uv.y, 0, 1);
                col = _TestColor;

                float2 uv = GetUV(i.worldPos);
                float ripples = tex2D(_RenderTex, uv).b;
                col.rgb *= (1 - ripples);

                float4 rippleColored = _RippleColor * ripples;
                return saturate(col + rippleColored);
            }
            ENDCG
        }
    }
}
