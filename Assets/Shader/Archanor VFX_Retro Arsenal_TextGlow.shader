Shader "Archanor VFX/Retro Arsenal/TextGlow" {
	Properties {
		_TextureSample ("Texture Sample", 2D) = "white" {}
		_PanningTexture ("Panning Texture", 2D) = "white" {}
		_CenterGlow ("Center Glow", Range(1, 5)) = 1
		_Speed ("Speed", Vector) = (0,4,0,0)
		[HideInInspector] _texcoord ("", 2D) = "white" {}
		[HideInInspector] __dirty ("", Float) = 1
	}
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
		LOD 200
		Cull Off
		ZWrite Off
		Blend SrcAlpha OneMinusSrcAlpha

		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_fog
			#pragma multi_compile_instancing
			#include "UnityCG.cginc"

			sampler2D _TextureSample;
			float4 _TextureSample_ST;
			sampler2D _PanningTexture;
			float4 _PanningTexture_ST;
			half _CenterGlow;
			float4 _Speed;

			struct appdata {
				float4 vertex : POSITION;
				float2 uv : TEXCOORD0;
				fixed4 color : COLOR;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float2 panUv : TEXCOORD1;
				fixed4 color : COLOR;
				UNITY_FOG_COORDS(2)
				UNITY_VERTEX_INPUT_INSTANCE_ID
				UNITY_VERTEX_OUTPUT_STEREO
			};

			v2f vert(appdata v) {
				v2f o;
				UNITY_SETUP_INSTANCE_ID(v);
				UNITY_TRANSFER_INSTANCE_ID(v, o);
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.uv, _TextureSample);
				o.panUv = TRANSFORM_TEX(v.uv, _PanningTexture) + _Speed.xy * _Time.y;
				o.color = v.color;
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
			}

			half4 frag(v2f i) : SV_Target {
				UNITY_SETUP_INSTANCE_ID(i);
				half4 baseTex = tex2D(_TextureSample, i.uv);
				half4 panTex = tex2D(_PanningTexture, i.panUv);
				half4 col = half4(baseTex.rgb * panTex.rgb * i.color.rgb * _CenterGlow, baseTex.a * i.color.a);
				UNITY_APPLY_FOG(i.fogCoord, col);
				return col;
			}
			ENDCG
		}
	}
}
