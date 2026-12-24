Shader "Archanor VFX/Retro Arsenal/Disintegrate" {
	Properties {
		_Tint ("Tint", Color) = (1,1,1,1)
		_ExtraGlow ("Extra Glow", Range(0, 15)) = 0
		_TextureSample ("Texture Sample", 2D) = "white" {}
		_Ramp ("Ramp", 2D) = "white" {}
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
			sampler2D _Ramp;
			fixed4 _Tint;
			half _ExtraGlow;

			struct appdata {
				float4 vertex : POSITION;
				float2 uv : TEXCOORD0;
				fixed4 color : COLOR;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				fixed4 color : COLOR;
				UNITY_FOG_COORDS(1)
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
				o.color = v.color;
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
			}

			half4 frag(v2f i) : SV_Target {
				UNITY_SETUP_INSTANCE_ID(i);
				half4 tex = tex2D(_TextureSample, i.uv);
				half4 ramp = tex2D(_Ramp, float2(saturate(tex.r), 0.5));
				half4 tint = (_Tint.a <= 0.0001 && dot(_Tint.rgb, _Tint.rgb) <= 0.0001) ? half4(1,1,1,1) : _Tint;
				half cutoff = 1.0 - i.color.a;
				half mask = smoothstep(cutoff, cutoff + 0.15, tex.a);
				half4 col = half4(tex.rgb * ramp.rgb * tint.rgb * i.color.rgb * (1.0 + _ExtraGlow), mask * tint.a);
				UNITY_APPLY_FOG(i.fogCoord, col);
				return col;
			}
			ENDCG
		}
	}
}
