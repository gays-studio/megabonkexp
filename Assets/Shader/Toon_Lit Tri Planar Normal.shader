Shader "Toon/Lit Tri Planar Normal" {
	Properties {
		_Color ("Main Color", Color) = (0.5,0.5,0.5,1)
		_MainTex ("Top Texture", 2D) = "white" {}
		_NormalT ("Top Normal", 2D) = "bump" {}
		_MainTexSide ("Side/Bottom Texture", 2D) = "white" {}
		_Normal ("Side/Bottom Normal", 2D) = "bump" {}
		_Ramp ("Toon Ramp (RGB)", 2D) = "gray" {}
		_Noise ("Noise", 2D) = "white" {}
		_Scale ("Top Scale", Range(-2, 2)) = 1
		_SideScale ("Side Scale", Range(-2, 2)) = 1
		_NoiseScale ("Noise Scale", Range(-2, 2)) = 1
		_TopSpread ("TopSpread", Range(-2, 2)) = 1
		_EdgeWidth ("EdgeWidth", Range(0, 0.5)) = 1
		_EdgeColor ("Edge Color", Color) = (0.5,0.5,0.5,1)
		_BelowYTexture ("Below Y Texture", 2D) = "white" {}
		_BelowYBlend ("Below Y Blend Range", Range(0.01, 5)) = 1
		_BelowYThreshold ("Below Y Threshold", Float) = 0
		_OutlineWidth ("Outline Width", Range(0.001, 0.1)) = 0.02
		_OutlineColor ("Outline Color", Color) = (0,0,0,1)
	}
	SubShader {
		Tags { "RenderType"="Opaque" "Queue"="Geometry" }
		LOD 200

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
			#include "AutoLight.cginc"

			fixed4 _Color;
			sampler2D _MainTex;
			sampler2D _NormalT;
			sampler2D _MainTexSide;
			sampler2D _Normal;
			sampler2D _Ramp;
			sampler2D _Noise;
			float _Scale;
			float _SideScale;
			float _NoiseScale;
			float _TopSpread;
			float _EdgeWidth;
			fixed4 _EdgeColor;
			sampler2D _BelowYTexture;
			float _BelowYBlend;
			float _BelowYThreshold;

			struct appdata {
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float3 worldPos : TEXCOORD0;
				float3 worldNormal : TEXCOORD1;
				SHADOW_COORDS(2)
				UNITY_FOG_COORDS(3)
				UNITY_VERTEX_INPUT_INSTANCE_ID
				UNITY_VERTEX_OUTPUT_STEREO
			};

			v2f vert(appdata v) {
				v2f o;
				UNITY_SETUP_INSTANCE_ID(v);
				UNITY_TRANSFER_INSTANCE_ID(v, o);
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
				o.pos = UnityObjectToClipPos(v.vertex);
				o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
				o.worldNormal = UnityObjectToWorldNormal(v.normal);
				TRANSFER_SHADOW(o);
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				UNITY_SETUP_INSTANCE_ID(i);
				float3 wn = normalize(i.worldNormal);
				float3 blend = abs(wn);
				blend = pow(blend, 4.0);
				blend /= max(blend.x + blend.y + blend.z, 1e-4);

				// Tri-planar side & top texture sampling
				fixed3 sideX = tex2D(_MainTexSide, i.worldPos.zy * _SideScale).rgb;
				fixed3 sideZ = tex2D(_MainTexSide, i.worldPos.xy * _SideScale).rgb;
				fixed3 sideY = tex2D(_MainTexSide, i.worldPos.xz * _SideScale).rgb;
				fixed3 sideTex = sideX * blend.x + sideY * blend.y + sideZ * blend.z;

				fixed3 topTex = tex2D(_MainTex, i.worldPos.xz * _Scale).rgb;
				fixed3 belowTex = tex2D(_BelowYTexture, i.worldPos.xz * _Scale).rgb;

				// Noise-modulated top vs side spread
				float noiseVal = tex2D(_Noise, i.worldPos.xz * _NoiseScale).r;
				float topDot = saturate(wn.y * _TopSpread + (noiseVal - 0.5) * 0.35);
				float topMask = smoothstep(0.45, 0.55, topDot);
				float edgeMask = smoothstep(0.45 - _EdgeWidth * 0.5, 0.45, topDot) * (1.0 - topMask);

				fixed3 albedo = lerp(sideTex, topTex, topMask);
				albedo = lerp(albedo, _EdgeColor.rgb, edgeMask * _EdgeColor.a);

				// Height-based below-Y blend
				float belowFactor = 1.0 - saturate((i.worldPos.y - (_BelowYThreshold - _BelowYBlend)) / max(_BelowYBlend * 2.0, 0.01));
				albedo = lerp(albedo, belowTex, belowFactor);
				albedo *= _Color.rgb;

				// Toon directional lighting + shadows + ambient
				float3 L = normalize(UnityWorldSpaceLightDir(i.worldPos));
				UNITY_LIGHT_ATTENUATION(atten, i, i.worldPos);
				half ndl = saturate(dot(wn, L) * 0.5 + 0.5) * atten;
				half toonStep = smoothstep(0.42, 0.52, ndl);
				half3 lightTerm = lerp(half3(0.55, 0.55, 0.58), half3(1.0, 1.0, 1.0), toonStep) * max(_LightColor0.rgb, half3(0.5, 0.5, 0.5));
				half3 ambient = ShadeSH9(half4(wn, 1.0)) * 0.45;

				half3 col = albedo * (lightTerm + ambient);
				UNITY_APPLY_FOG(i.fogCoord, col);
				return fixed4(col, 1.0);
			}
			ENDCG
		}

		Pass {
			Name "SHADOWCASTER"
			Tags { "LightMode"="ShadowCaster" }
			ZWrite On

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_shadowcaster
			#pragma multi_compile_instancing
			#include "UnityCG.cginc"

			struct appdata {
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct v2f {
				V2F_SHADOW_CASTER;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			v2f vert(appdata v) {
				v2f o;
				UNITY_SETUP_INSTANCE_ID(v);
				UNITY_TRANSFER_INSTANCE_ID(v, o);
				TRANSFER_SHADOW_CASTER_NORMALOFFSET(o);
				return o;
			}

			float4 frag(v2f i) : SV_Target {
				SHADOW_CASTER_FRAGMENT(i);
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
