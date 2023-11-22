Shader "Unlit/TestRipple"
{
    Properties
    {
        [PerRendererData]
        _MainTex ("Texture", 2D) = "white" {}
        _RippleTex ("Ripple Texture", 2D) = "white" {}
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

            sampler2D _RippleTex;
            float4 _RippleTex_ST;

            float3 _CameraWorldPosition;
            float _CameraOrthographicSize;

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
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = fixed4(i.uv.x, i.uv.y, 0, 1);

                float ripples = tex2D(_RippleTex, i.uv).r;
                return saturate(ripples);

                col.rgb *= (1 - ripples);

                return saturate(col + ripples);
            }
            ENDCG
        }
    }
}
