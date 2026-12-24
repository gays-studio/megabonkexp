Shader "Kaima/Depth/ForceField" {
	Properties {
		_MainColor ("Main Color", Color) = (1,1,1,1)
		_RimPower ("Rim Power", Range(0, 1)) = 1
		_IntersectionPower ("Intersect Power", Range(0, 1)) = 0
	}
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
		LOD 200
		Cull Back
		ZWrite Off
		Blend SrcAlpha OneMinusSrcAlpha

		Pass {
			CGPROGRAM
			#pragma target 3.0
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_fog
			#pragma multi_compile_instancing
			#include "UnityCG.cginc"

			sampler2D _CameraDepthTexture;
			half4 _MainColor;
			half _RimPower;
			half _IntersectionPower;

			struct appdata {
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct v2f {
				float4 pos : SV_POSITION;
				float3 worldNormal : TEXCOORD0;
				float3 worldPos : TEXCOORD1;
				float4 screenPos : TEXCOORD2;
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
				o.worldNormal = UnityObjectToWorldNormal(v.normal);
				o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
				o.screenPos = ComputeScreenPos(o.pos);
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
			}

			half4 frag(v2f i) : SV_Target {
				UNITY_SETUP_INSTANCE_ID(i);
				float3 N = normalize(i.worldNormal);
				float3 V = normalize(UnityWorldSpaceViewDir(i.worldPos));
				half fresnel = pow(1.0 - saturate(abs(dot(N, V))), lerp(0.5, 4.5, saturate(_RimPower)));

				half intersect = 0.0;
				if (_IntersectionPower > 0.001)
				{
					float sceneZ = LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture, UNITY_PROJ_COORD(i.screenPos)));
					float partZ = i.screenPos.w;
					float diff = saturate(1.0 - abs(sceneZ - partZ) / max(0.05, _IntersectionPower * 2.0));
					intersect = diff * diff;
				}

				half intensity = saturate(fresnel + intersect + 0.08);
				half4 col = half4(_MainColor.rgb * (1.0 + intensity * 0.5), saturate(_MainColor.a * intensity));
				UNITY_APPLY_FOG(i.fogCoord, col);
				return col;
			}
			ENDCG
		}
	}
}
