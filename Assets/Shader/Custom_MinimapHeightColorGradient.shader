Shader "Custom/MinimapHeightColorGradient"
{
	Properties
	{
		_Color ("Color", Color) = (1,1,1,1)
		_MaxColor ("Color in Maxmal", Color) = (0,0,0,0)
		_MinDistance ("Min Distance", Float) = 100
		_MaxDistance ("Max Distance", Float) = 1000
	}
	SubShader
	{
		Tags { "QUEUE" = "Background" "RenderType" = "Opaque" }
		Pass
		{
			Name "FORWARD"
			Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Background" "RenderType" = "Opaque" "SHADOWSUPPORT" = "true" }
			ZWrite Off
			Cull Back
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			fixed4 _Color;
			fixed4 _MaxColor;
			float _MinDistance;
			float _MaxDistance;

			struct appdata
			{
				float4 vertex : POSITION;
				float4 color : COLOR;
			};

			struct v2f
			{
				float4 pos : SV_POSITION;
				float height : TEXCOORD0;
			};

			v2f vert(appdata v)
			{
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				float3 worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
				o.height = worldPos.y;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				float t = (i.height - _MinDistance) / (_MaxDistance - _MinDistance);
				fixed3 col = lerp(_Color.rgb, _MaxColor.rgb, t);
				return fixed4(col, 1.0);
			}
			ENDCG
		}
	}
	FallBack "Diffuse"
}
