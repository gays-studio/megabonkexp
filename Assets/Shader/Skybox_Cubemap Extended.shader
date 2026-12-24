Shader "Skybox/Cubemap Extended"
{
	Properties
	{
		[StyledBanner(Skybox Cubemap Extended)] _SkyboxExtended ("< SkyboxExtended >", Float) = 1
		[StyledCategory(Cubemap Settings, 5, 10)] _Cubemapp ("[ Cubemapp ]", Float) = 1
		[StyledTextureSingleLine] [NoScaleOffset] _Tex ("Cubemap (HDR)", Cube) = "black" {}
		[Space(10)] _Exposure ("Cubemap Exposure", Range(0, 8)) = 1
		[Gamma] _TintColor ("Cubemap Tint Color", Color) = (0.5,0.5,0.5,1)
		_CubemapPosition ("Cubemap Position", Float) = 0
		[StyledCategory(Rotation Settings)] _Rotationn ("[ Rotationn ]", Float) = 1
		[Toggle(_ENABLEROTATION_ON)] _EnableRotation ("Enable Rotation", Float) = 0
		[IntRange] [Space(10)] _Rotation ("Rotation", Range(0, 360)) = 0
		_RotationSpeed ("Rotation Speed", Float) = 1
		[StyledCategory(Fog Settings)] _Fogg ("[ Fogg ]", Float) = 1
		[Toggle(_ENABLEFOG_ON)] _EnableFog ("Enable Fog", Float) = 0
		[StyledMessage(Info, The fog color is controlled by the fog color set in the Lighting panel., _EnableFog, 1, 10, 0)] _FogMessage ("# FogMessage", Float) = 0
		[Space(10)] _FogIntensity ("Fog Intensity", Range(0, 1)) = 1
		_FogHeight ("Fog Height", Range(0, 1)) = 1
		_FogSmoothness ("Fog Smoothness", Range(0.01, 1)) = 0.01
		_FogFill ("Fog Fill", Range(0, 1)) = 0.5
		[HideInInspector] _Tex_HDR ("DecodeInstructions", Vector) = (0,0,0,0)
		[ASEEnd] _FogPosition ("Fog Position", Float) = 0
	}
	SubShader
	{
		Tags { "PreviewType" = "Skybox" "QUEUE" = "Background" "RenderType" = "Background" }
		Pass
		{
			Name "Unlit"
			Tags { "PreviewType" = "Skybox" "QUEUE" = "Background" "RenderType" = "Background" }
			ZWrite Off
			Cull Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 2670

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag
			#pragma shader_feature _ENABLEFOG_ON
			#pragma shader_feature _ENABLEROTATION_ON


			#if !defined(_ENABLEFOG_ON) && !defined(_ENABLEROTATION_ON)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_OrthoParams;
			float _CubemapPosition;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_output_0;
			static float4 vertex_output_1;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_1 : TEXCOORD2; // vs_TEXCOORD2
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_46;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 += unity_ObjectToWorld__array[3];
				vertex_unnamed_46 = vertex_unnamed_9.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_46 = (unity_MatrixVP__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_46;
				vertex_unnamed_46 = (unity_MatrixVP__array[2] * vertex_unnamed_9.zzzz) + vertex_unnamed_46;
				gl_Position = (unity_MatrixVP__array[3] * vertex_unnamed_9.wwww) + vertex_unnamed_46;
				vertex_unnamed_9.x = unity_OrthoParams.y / unity_OrthoParams.x;
				vertex_unnamed_9.x += (-1.0f);
				vertex_unnamed_9.x = (unity_OrthoParams.w * vertex_unnamed_9.x) + 1.0f;
				vertex_output_0.y = (vertex_input_0.y * vertex_unnamed_9.x) + (-_CubemapPosition);
				vertex_output_0.x = vertex_input_0.xz.x;
				vertex_output_0.z = vertex_input_0.xz.y;
				vertex_output_0.w = 0.0f;
				vertex_output_1 = vertex_input_0;
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				unity_ObjectToWorld__array[0] = float4(unity_ObjectToWorld[0][0], unity_ObjectToWorld[1][0], unity_ObjectToWorld[2][0], unity_ObjectToWorld[3][0]);
				unity_ObjectToWorld__array[1] = float4(unity_ObjectToWorld[0][1], unity_ObjectToWorld[1][1], unity_ObjectToWorld[2][1], unity_ObjectToWorld[3][1]);
				unity_ObjectToWorld__array[2] = float4(unity_ObjectToWorld[0][2], unity_ObjectToWorld[1][2], unity_ObjectToWorld[2][2], unity_ObjectToWorld[3][2]);
				unity_ObjectToWorld__array[3] = float4(unity_ObjectToWorld[0][3], unity_ObjectToWorld[1][3], unity_ObjectToWorld[2][3], unity_ObjectToWorld[3][3]);

				unity_MatrixVP__array[0] = float4(unity_MatrixVP[0][0], unity_MatrixVP[1][0], unity_MatrixVP[2][0], unity_MatrixVP[3][0]);
				unity_MatrixVP__array[1] = float4(unity_MatrixVP[0][1], unity_MatrixVP[1][1], unity_MatrixVP[2][1], unity_MatrixVP[3][1]);
				unity_MatrixVP__array[2] = float4(unity_MatrixVP[0][2], unity_MatrixVP[1][2], unity_MatrixVP[2][2], unity_MatrixVP[3][2]);
				unity_MatrixVP__array[3] = float4(unity_MatrixVP[0][3], unity_MatrixVP[1][3], unity_MatrixVP[2][3], unity_MatrixVP[3][3]);

				vertex_input_0 = stage_input.vertex_input_0;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				return stage_output;
			}


			float4 _Tex_HDR;
			float4 _TintColor;
			float _Exposure;

			TextureCube<float4> _Tex;
			SamplerState sampler_Tex;

			static float4 fragment_input_0;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float fragment_unnamed_22;

			void frag_main()
			{
				fragment_unnamed_9 = _Tex.Sample(sampler_Tex, fragment_input_0.xyz);
				fragment_unnamed_22 = fragment_unnamed_9.w + (-1.0f);
				fragment_unnamed_22 = (_Tex_HDR.w * fragment_unnamed_22) + 1.0f;
				fragment_unnamed_22 = log2(fragment_unnamed_22);
				fragment_unnamed_22 *= _Tex_HDR.y;
				fragment_unnamed_22 = exp2(fragment_unnamed_22);
				fragment_unnamed_22 *= _Tex_HDR.x;
				float4 fragment_unnamed_52 = fragment_unnamed_9;
				float3 fragment_unnamed_56 = fragment_unnamed_52.xyz * fragment_unnamed_22.xxx;
				fragment_unnamed_9.x = fragment_unnamed_56.x;
				fragment_unnamed_9.y = fragment_unnamed_56.y;
				fragment_unnamed_9.z = fragment_unnamed_56.z;
				float4 fragment_unnamed_64 = fragment_unnamed_9;
				float3 fragment_unnamed_68 = fragment_unnamed_64.xyz * 4.594793796539306640625f.xxx;
				fragment_unnamed_9.x = fragment_unnamed_68.x;
				fragment_unnamed_9.y = fragment_unnamed_68.y;
				fragment_unnamed_9.z = fragment_unnamed_68.z;
				fragment_unnamed_9.w = 0.0f;
				fragment_unnamed_9 *= _TintColor;
				fragment_output_0 = fragment_unnamed_9 * _Exposure.xxxx;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				fragment_input_0 = stage_input.fragment_input_0;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				return stage_output;
			}

			#endif // !defined(_ENABLEFOG_ON) && !defined(_ENABLEROTATION_ON)


			#if defined(_ENABLEFOG_ON) && defined(_ENABLEROTATION_ON)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_OrthoParams;
			float4 _Time;
			float _RotationSpeed;
			float _Rotation;
			float _CubemapPosition;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_output_0;
			static float4 vertex_output_1;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_1 : TEXCOORD2; // vs_TEXCOORD2
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_46;
			static float vertex_unnamed_112;
			static float3 vertex_unnamed_132;
			static float3 vertex_unnamed_136;
			static float3 vertex_unnamed_180;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 += unity_ObjectToWorld__array[3];
				vertex_unnamed_46 = vertex_unnamed_9.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_46 = (unity_MatrixVP__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_46;
				vertex_unnamed_46 = (unity_MatrixVP__array[2] * vertex_unnamed_9.zzzz) + vertex_unnamed_46;
				gl_Position = (unity_MatrixVP__array[3] * vertex_unnamed_9.wwww) + vertex_unnamed_46;
				vertex_unnamed_9.x = unity_OrthoParams.y / unity_OrthoParams.x;
				vertex_unnamed_9.x += (-1.0f);
				vertex_unnamed_9.x = (unity_OrthoParams.w * vertex_unnamed_9.x) + 1.0f;
				vertex_unnamed_9.y = vertex_unnamed_9.x * vertex_input_0.y;
				vertex_unnamed_112 = (_Time.y * _RotationSpeed) + _Rotation;
				vertex_unnamed_112 = ((-vertex_unnamed_112) * 0.01745329238474369049072265625f) + 1.0f;
				vertex_unnamed_46.x = sin(vertex_unnamed_112);
				vertex_unnamed_132.x = cos(vertex_unnamed_112);
				vertex_unnamed_136.x = vertex_input_0.xz.x;
				vertex_unnamed_136.z = vertex_input_0.xz.y;
				vertex_unnamed_136.y = 0.0f;
				vertex_unnamed_9.x = 0.0f;
				vertex_unnamed_9.z = 0.0f;
				float4 vertex_unnamed_153 = vertex_unnamed_9;
				float3 vertex_unnamed_155 = (vertex_unnamed_136 * vertex_unnamed_132.xxx) + vertex_unnamed_153.xyz;
				vertex_unnamed_9.x = vertex_unnamed_155.x;
				vertex_unnamed_9.y = vertex_unnamed_155.y;
				vertex_unnamed_9.z = vertex_unnamed_155.z;
				vertex_unnamed_132.x = 0.0f;
				float2 vertex_unnamed_166 = vertex_input_0.zx * float2(0.0f, 1.0f);
				vertex_unnamed_132.y = vertex_unnamed_166.x;
				vertex_unnamed_132.z = vertex_unnamed_166.y;
				float2 vertex_unnamed_174 = vertex_input_0.zx * float2(1.0f, 0.0f);
				vertex_unnamed_136.x = vertex_unnamed_174.x;
				vertex_unnamed_136.y = vertex_unnamed_174.y;
				vertex_unnamed_136.z = 0.0f;
				vertex_unnamed_180 = (-vertex_unnamed_132) + vertex_unnamed_136;
				float4 vertex_unnamed_189 = vertex_unnamed_9;
				float3 vertex_unnamed_191 = (vertex_unnamed_180 * vertex_unnamed_46.xxx) + vertex_unnamed_189.xyz;
				vertex_unnamed_9.x = vertex_unnamed_191.x;
				vertex_unnamed_9.y = vertex_unnamed_191.y;
				vertex_unnamed_9.z = vertex_unnamed_191.z;
				vertex_output_0.x = vertex_unnamed_9.xz.x;
				vertex_output_0.z = vertex_unnamed_9.xz.y;
				vertex_output_0.y = vertex_unnamed_9.y + (-_CubemapPosition);
				vertex_output_0.w = 0.0f;
				vertex_output_1 = vertex_input_0;
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				unity_ObjectToWorld__array[0] = float4(unity_ObjectToWorld[0][0], unity_ObjectToWorld[1][0], unity_ObjectToWorld[2][0], unity_ObjectToWorld[3][0]);
				unity_ObjectToWorld__array[1] = float4(unity_ObjectToWorld[0][1], unity_ObjectToWorld[1][1], unity_ObjectToWorld[2][1], unity_ObjectToWorld[3][1]);
				unity_ObjectToWorld__array[2] = float4(unity_ObjectToWorld[0][2], unity_ObjectToWorld[1][2], unity_ObjectToWorld[2][2], unity_ObjectToWorld[3][2]);
				unity_ObjectToWorld__array[3] = float4(unity_ObjectToWorld[0][3], unity_ObjectToWorld[1][3], unity_ObjectToWorld[2][3], unity_ObjectToWorld[3][3]);

				unity_MatrixVP__array[0] = float4(unity_MatrixVP[0][0], unity_MatrixVP[1][0], unity_MatrixVP[2][0], unity_MatrixVP[3][0]);
				unity_MatrixVP__array[1] = float4(unity_MatrixVP[0][1], unity_MatrixVP[1][1], unity_MatrixVP[2][1], unity_MatrixVP[3][1]);
				unity_MatrixVP__array[2] = float4(unity_MatrixVP[0][2], unity_MatrixVP[1][2], unity_MatrixVP[2][2], unity_MatrixVP[3][2]);
				unity_MatrixVP__array[3] = float4(unity_MatrixVP[0][3], unity_MatrixVP[1][3], unity_MatrixVP[2][3], unity_MatrixVP[3][3]);

				vertex_input_0 = stage_input.vertex_input_0;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				return stage_output;
			}


			float4 _Tex_HDR;
			float4 _TintColor;
			float _Exposure;
			float4 unity_FogColor;
			float _FogPosition;
			float _FogHeight;
			float _FogSmoothness;
			float _FogFill;
			float _FogIntensity;

			TextureCube<float4> _Tex;
			SamplerState sampler_Tex;

			static float4 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : TEXCOORD2; // vs_TEXCOORD2
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float fragment_unnamed_22;
			static float fragment_unnamed_90;
			static float fragment_unnamed_106;

			void frag_main()
			{
				fragment_unnamed_9 = _Tex.Sample(sampler_Tex, fragment_input_0.xyz);
				fragment_unnamed_22 = fragment_unnamed_9.w + (-1.0f);
				fragment_unnamed_22 = (_Tex_HDR.w * fragment_unnamed_22) + 1.0f;
				fragment_unnamed_22 = log2(fragment_unnamed_22);
				fragment_unnamed_22 *= _Tex_HDR.y;
				fragment_unnamed_22 = exp2(fragment_unnamed_22);
				fragment_unnamed_22 *= _Tex_HDR.x;
				float4 fragment_unnamed_52 = fragment_unnamed_9;
				float3 fragment_unnamed_56 = fragment_unnamed_52.xyz * fragment_unnamed_22.xxx;
				fragment_unnamed_9.x = fragment_unnamed_56.x;
				fragment_unnamed_9.y = fragment_unnamed_56.y;
				fragment_unnamed_9.z = fragment_unnamed_56.z;
				float4 fragment_unnamed_64 = fragment_unnamed_9;
				float3 fragment_unnamed_68 = fragment_unnamed_64.xyz * 4.594793796539306640625f.xxx;
				fragment_unnamed_9.x = fragment_unnamed_68.x;
				fragment_unnamed_9.y = fragment_unnamed_68.y;
				fragment_unnamed_9.z = fragment_unnamed_68.z;
				fragment_unnamed_9.w = 0.0f;
				fragment_unnamed_9 *= _TintColor;
				fragment_unnamed_9 = (fragment_unnamed_9 * _Exposure.xxxx) + (-unity_FogColor);
				fragment_unnamed_90 = fragment_input_1.y + (-_FogPosition);
				fragment_unnamed_90 = abs(fragment_unnamed_90) / _FogHeight;
				fragment_unnamed_90 = log2(fragment_unnamed_90);
				fragment_unnamed_106 = (-_FogSmoothness) + 1.0f;
				fragment_unnamed_90 *= fragment_unnamed_106;
				fragment_unnamed_90 = exp2(fragment_unnamed_90);
				fragment_unnamed_90 = min(fragment_unnamed_90, 1.0f);
				fragment_unnamed_90 = (_FogFill * (-fragment_unnamed_90)) + fragment_unnamed_90;
				fragment_unnamed_90 += (-1.0f);
				fragment_unnamed_90 = (_FogIntensity * fragment_unnamed_90) + 1.0f;
				fragment_output_0 = (fragment_unnamed_90.xxxx * fragment_unnamed_9) + unity_FogColor;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				fragment_input_0 = stage_input.fragment_input_0;
				fragment_input_1 = stage_input.fragment_input_1;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				return stage_output;
			}

			#endif // defined(_ENABLEFOG_ON) && defined(_ENABLEROTATION_ON)


			// Fallback Shader Code
			#ifndef ANY_SHADER_VARIANT_ACTIVE

			// https://docs.unity3d.com/Manual/SL-UnityShaderVariables.html
			float4x4 unity_MatrixMVP;

			struct Vertex_Stage_Input
			{
				float3 pos : POSITION;
			};

			struct Vertex_Stage_Output
			{
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.pos = mul(unity_MatrixMVP, float4(input.pos, 1.0));
				return output;
			}

			float4 frag(Vertex_Stage_Output input) : SV_TARGET
			{
				// Output solid grey color (e.g., 50% grey)
				return float4(0.5, 0.5, 0.5, 1.0); // RGBA
			}

			#endif // !ANY_SHADER_VARIANT_ACTIVE


			ENDHLSL
		}
	}
	FallBack "Skybox/Cubemap"
	CustomEditor "SkyboxExtendedShaderGUI"
}
