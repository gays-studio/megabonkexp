Shader "Custom/DissolveInstanced_Cutout" {
	Properties {
		_NoiseTexture ("Noise Texture", 2D) = "white" {}
		_Color ("Color", Color) = (1,1,1,1)
		[PerRendererData] _DissolveAmount ("Dissolve Amount", Range(0, 1)) = 0
		[PerRendererData] _DisplacementStrength ("Displacement Strength", Range(0, 1)) = 0.1
	}
	SubShader {
		Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
		LOD 200
		Cull Off

		Pass {
			Name "FORWARD"
			Tags { "LightMode"="ForwardBase" }

			CGPROGRAM
			#pragma target 3.0
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_fwdbase
			#pragma multi_compile_fog
			#pragma multi_compile_instancing
			#include "UnityCG.cginc"
			#include "Lighting.cginc"

			sampler2D _NoiseTexture;
			float4 _NoiseTexture_ST;
			fixed4 _Color;

			UNITY_INSTANCING_BUFFER_START(Props)
				UNITY_DEFINE_INSTANCED_PROP(float, _DissolveAmount)
				UNITY_DEFINE_INSTANCED_PROP(float, _DisplacementStrength)
			UNITY_INSTANCING_BUFFER_END(Props)

			struct appdata {
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				float2 uv : TEXCOORD0;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float3 worldNormal : TEXCOORD1;
				float3 worldPos : TEXCOORD2;
				UNITY_FOG_COORDS(3)
				UNITY_VERTEX_INPUT_INSTANCE_ID
				UNITY_VERTEX_OUTPUT_STEREO
			};

			v2f vert(appdata v) {
				v2f o;
				UNITY_SETUP_INSTANCE_ID(v);
				UNITY_TRANSFER_INSTANCE_ID(v, o);
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
				float disp = UNITY_ACCESS_INSTANCED_PROP(Props, _DisplacementStrength);
				float3 posOS = v.vertex.xyz + normalize(v.normal) * disp;
				o.pos = UnityObjectToClipPos(float4(posOS, 1.0));
				o.uv = TRANSFORM_TEX(v.uv, _NoiseTexture);
				o.worldNormal = UnityObjectToWorldNormal(v.normal);
				o.worldPos = mul(unity_ObjectToWorld, float4(posOS, 1.0)).xyz;
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				UNITY_SETUP_INSTANCE_ID(i);
				float dissolve = UNITY_ACCESS_INSTANCED_PROP(Props, _DissolveAmount);
				float noise = tex2D(_NoiseTexture, i.uv).r;
				float delta = noise - dissolve;
				clip(delta);

				float3 N = normalize(i.worldNormal);
				float3 L = normalize(UnityWorldSpaceLightDir(i.worldPos));
				half ndl = saturate(dot(N, L) * 0.5 + 0.5);
				half3 lit = _Color.rgb * (_LightColor0.rgb * ndl + ShadeSH9(half4(N, 1.0)));
				half edge = 1.0 - smoothstep(0.0, 0.08, delta);
				half3 col = lerp(lit, half3(1.5, 1.5, 1.5), edge * step(0.001, dissolve));
				UNITY_APPLY_FOG(i.fogCoord, col);
				return fixed4(col, _Color.a);
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
