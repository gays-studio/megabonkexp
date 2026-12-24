Shader "BadDog/BGForceField"
{
	Properties
	{
		[HDR] _EmissionColor ("Emission Color", Color) = (0.5,0.5,0.5,0)
		_Metallic ("Metallic", Range(0, 1)) = 0
		_Smoothness ("Smoothness", Range(0, 1)) = 0.5
		_DepthOffset ("Depth Offset", Float) = 0.5
		_FresnelPower ("Fresnel Power", Float) = 1
		_ScrollSpeed ("Scroll Speed", Float) = 1
		_PatternTex ("Pattern Tex", 2D) = "white" {}
		_PatternOffsetU ("Pattern Offset U", Float) = 0.1
		_PatternOffsetV ("Pattern Offset V", Float) = 0.1
		_AlphaStrength ("Alpha Strength", Range(0, 10)) = 1
	}
	SubShader
	{
		LOD 200
		Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
		Pass
		{
			Name "FORWARD"
			LOD 200
			Tags { "IGNOREPROJECTOR" = "true" "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha
			ColorMask RGB
			ZWrite Off
			Cull Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 25316

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag
			#pragma shader_feature DIRECTIONAL
			#pragma multi_compile _ LIGHTPROBE_SH


			#if defined(DIRECTIONAL) && !defined(LIGHTPROBE_SH)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 _PatternTex_ST;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4 _ProjectionParams;
			float4 unity_SHBr;
			float4 unity_SHBg;
			float4 unity_SHBb;
			float4 unity_SHC;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float3 vertex_output_0;
			static float2 vertex_output_1;
			static float4 vertex_input_1;
			static float3 vertex_input_2;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float3 vertex_output_4;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float4 vertex_input_1 : TEXCOORD0; // in_TEXCOORD0
				float3 vertex_input_2 : NORMAL0; // in_NORMAL0
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD2; // vs_TEXCOORD2
				float2 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : TEXCOORD3; // vs_TEXCOORD3
				float3 vertex_output_4 : TEXCOORD4; // vs_TEXCOORD4
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float vertex_unnamed_131;
			static float4 vertex_unnamed_161;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_output_0 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_9 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_9;
				gl_Position = vertex_unnamed_9;
				vertex_output_1 = (vertex_input_1.xy * _PatternTex_ST.xy) + _PatternTex_ST.zw;
				vertex_unnamed_41.x = dot(vertex_input_2, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_2, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_2, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_131 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_131 = rsqrt(vertex_unnamed_131);
				float4 vertex_unnamed_141 = vertex_unnamed_41;
				float3 vertex_unnamed_143 = vertex_unnamed_131.xxx * vertex_unnamed_141.xyz;
				vertex_unnamed_41.x = vertex_unnamed_143.x;
				vertex_unnamed_41.y = vertex_unnamed_143.y;
				vertex_unnamed_41.z = vertex_unnamed_143.z;
				vertex_output_2 = vertex_unnamed_41.xyz;
				vertex_unnamed_9.y *= _ProjectionParams.x;
				float3 vertex_unnamed_166 = vertex_unnamed_9.xwy * 0.5f.xxx;
				vertex_unnamed_161.x = vertex_unnamed_166.x;
				vertex_unnamed_161.z = vertex_unnamed_166.y;
				vertex_unnamed_161.w = vertex_unnamed_166.z;
				vertex_output_3.z = vertex_unnamed_9.zw.x;
				vertex_output_3.w = vertex_unnamed_9.zw.y;
				float2 vertex_unnamed_186 = vertex_unnamed_161.zz + vertex_unnamed_161.xw;
				vertex_output_3.x = vertex_unnamed_186.x;
				vertex_output_3.y = vertex_unnamed_186.y;
				vertex_unnamed_9.x = vertex_unnamed_41.y * vertex_unnamed_41.y;
				vertex_unnamed_9.x = (vertex_unnamed_41.x * vertex_unnamed_41.x) + (-vertex_unnamed_9.x);
				vertex_unnamed_41 = vertex_unnamed_41.yzzx * vertex_unnamed_41.xyzz;
				vertex_unnamed_161.x = dot(unity_SHBr, vertex_unnamed_41);
				vertex_unnamed_161.y = dot(unity_SHBg, vertex_unnamed_41);
				vertex_unnamed_161.z = dot(unity_SHBb, vertex_unnamed_41);
				vertex_output_4 = (unity_SHC.xyz * vertex_unnamed_9.xxx) + vertex_unnamed_161.xyz;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vertex_input_2 = stage_input.vertex_input_2;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				stage_output.vertex_output_2 = vertex_output_2;
				stage_output.vertex_output_3 = vertex_output_3;
				stage_output.vertex_output_4 = vertex_output_4;
				return stage_output;
			}


			float3 _WorldSpaceCameraPos;
			float4 _ZBufferParams;
			float _DepthOffset;
			float _FresnelPower;
			float4 _Time;
			float _PatternOffsetU;
			float _PatternOffsetV;
			float _ScrollSpeed;
			float _AlphaStrength;
			float4 unity_ProbeVolumeParams;
			float4x4 unity_ProbeVolumeWorldToObject; // hlslcc_mtx4x4unity_ProbeVolumeWorldToObject
			float3 unity_ProbeVolumeMin;
			float3 unity_ProbeVolumeSizeInv;
			float4 unity_OcclusionMaskSelector;
			float _Smoothness;
			float4 _LightColor0;
			float4 unity_SpecCube0_ProbePosition;
			float4 unity_SpecCube0_BoxMax;
			float4 unity_SpecCube0_BoxMin;
			float4 unity_SpecCube0_HDR;
			float4 unity_SpecCube1_ProbePosition;
			float4 unity_SpecCube1_BoxMax;
			float4 unity_SpecCube1_BoxMin;
			float4 unity_SpecCube1_HDR;
			float _Metallic;
			float4 _WorldSpaceLightPos0;
			float4 _EmissionColor;

			static float4 unity_ProbeVolumeWorldToObject__array[4];
			Texture2D<float4> _CameraDepthTexture;
			SamplerState sampler_CameraDepthTexture;
			Texture2D<float4> _PatternTex;
			SamplerState sampler_PatternTex;
			Texture3D<float4> unity_ProbeVolumeSH;
			SamplerState samplerunity_ProbeVolumeSH;
			TextureCube<float4> unity_SpecCube0;
			SamplerState samplerunity_SpecCube0;
			TextureCube<float4> unity_SpecCube1;
			SamplerState samplerunity_SpecCube1;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float3 fragment_input_2;
			static float2 fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD2; // vs_TEXCOORD2
				float4 fragment_input_1 : TEXCOORD3; // vs_TEXCOORD3
				float3 fragment_input_2 : TEXCOORD1; // vs_TEXCOORD1
				float2 fragment_input_3 : TEXCOORD0; // vs_TEXCOORD0
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float fragment_unnamed_19;
			static float3 fragment_unnamed_25;
			static float4 fragment_unnamed_32;
			static float fragment_unnamed_56;
			static float3 fragment_unnamed_102;
			static float2 fragment_unnamed_109;
			static bool fragment_unnamed_124;
			static float4 fragment_unnamed_173;
			static bool fragment_unnamed_197;
			static float4 fragment_unnamed_394;
			static float3 fragment_unnamed_405;
			static float4 fragment_unnamed_416;
			static bool3 fragment_unnamed_442;
			static float fragment_unnamed_547;
			static bool fragment_unnamed_575;
			static float fragment_unnamed_590;
			static float3 fragment_unnamed_606;
			static float3 fragment_unnamed_617;
			static bool3 fragment_unnamed_628;
			static float fragment_unnamed_797;
			static float3 fragment_unnamed_812;
			static float fragment_unnamed_824;
			static float fragment_unnamed_829;
			static bool fragment_unnamed_916;

			void frag_main()
			{
				fragment_unnamed_9 = (-fragment_input_0) + _WorldSpaceCameraPos;
				fragment_unnamed_19 = dot(fragment_unnamed_9, fragment_unnamed_9);
				fragment_unnamed_19 = rsqrt(fragment_unnamed_19);
				fragment_unnamed_25 = fragment_unnamed_19.xxx * fragment_unnamed_9;
				float2 fragment_unnamed_40 = fragment_input_1.xy / fragment_input_1.ww;
				fragment_unnamed_32.x = fragment_unnamed_40.x;
				fragment_unnamed_32.y = fragment_unnamed_40.y;
				fragment_unnamed_32 = _CameraDepthTexture.Sample(sampler_CameraDepthTexture, fragment_unnamed_32.xy);
				fragment_unnamed_56 = (_ZBufferParams.z * fragment_unnamed_32.x) + _ZBufferParams.w;
				fragment_unnamed_56 = 1.0f / fragment_unnamed_56;
				fragment_unnamed_32.x = fragment_input_1.w + (-_DepthOffset);
				fragment_unnamed_56 += (-fragment_unnamed_32.x);
				fragment_unnamed_56 = (-abs(fragment_unnamed_56)) + 1.0f;
				fragment_unnamed_56 = max(fragment_unnamed_56, 0.0f);
				fragment_unnamed_32.x = (fragment_unnamed_56 * (-2.0f)) + 3.0f;
				fragment_unnamed_56 *= fragment_unnamed_56;
				fragment_unnamed_102.x = dot(fragment_unnamed_25, fragment_input_2);
				fragment_unnamed_109.x = fragment_unnamed_102.x;
				fragment_unnamed_109.x = clamp(fragment_unnamed_109.x, 0.0f, 1.0f);
				fragment_unnamed_109.x = (-fragment_unnamed_109.x) + 1.0f;
				fragment_unnamed_124 = fragment_unnamed_102.x < 0.0f;
				fragment_unnamed_102.x = float(fragment_unnamed_124);
				fragment_unnamed_102.x = (fragment_unnamed_102.x * (-fragment_unnamed_109.x)) + fragment_unnamed_109.x;
				fragment_unnamed_102.x = log2(fragment_unnamed_102.x);
				fragment_unnamed_102.x *= _FresnelPower;
				fragment_unnamed_102.x = exp2(fragment_unnamed_102.x);
				fragment_unnamed_109 = _Time.yy * float2(_PatternOffsetU, _PatternOffsetV);
				fragment_unnamed_109 = (fragment_unnamed_109 * _ScrollSpeed.xx) + fragment_input_3;
				fragment_unnamed_173 = _PatternTex.Sample(sampler_PatternTex, fragment_unnamed_109);
				fragment_unnamed_56 = (fragment_unnamed_32.x * fragment_unnamed_56) + fragment_unnamed_102.x;
				fragment_unnamed_56 = fragment_unnamed_173.x * fragment_unnamed_56;
				fragment_output_0.w = fragment_unnamed_56 * _AlphaStrength;
				fragment_unnamed_197 = unity_ProbeVolumeParams.x == 1.0f;
				if (fragment_unnamed_197)
				{
					fragment_unnamed_197 = unity_ProbeVolumeParams.y == 1.0f;
					float3 fragment_unnamed_219 = fragment_input_0.yyy * unity_ProbeVolumeWorldToObject__array[1].xyz;
					fragment_unnamed_32.x = fragment_unnamed_219.x;
					fragment_unnamed_32.y = fragment_unnamed_219.y;
					fragment_unnamed_32.z = fragment_unnamed_219.z;
					float4 fragment_unnamed_233 = fragment_unnamed_32;
					float3 fragment_unnamed_235 = (unity_ProbeVolumeWorldToObject__array[0].xyz * fragment_input_0.xxx) + fragment_unnamed_233.xyz;
					fragment_unnamed_32.x = fragment_unnamed_235.x;
					fragment_unnamed_32.y = fragment_unnamed_235.y;
					fragment_unnamed_32.z = fragment_unnamed_235.z;
					float4 fragment_unnamed_249 = fragment_unnamed_32;
					float3 fragment_unnamed_251 = (unity_ProbeVolumeWorldToObject__array[2].xyz * fragment_input_0.zzz) + fragment_unnamed_249.xyz;
					fragment_unnamed_32.x = fragment_unnamed_251.x;
					fragment_unnamed_32.y = fragment_unnamed_251.y;
					fragment_unnamed_32.z = fragment_unnamed_251.z;
					float4 fragment_unnamed_258 = fragment_unnamed_32;
					float3 fragment_unnamed_264 = fragment_unnamed_258.xyz + unity_ProbeVolumeWorldToObject__array[3].xyz;
					fragment_unnamed_32.x = fragment_unnamed_264.x;
					fragment_unnamed_32.y = fragment_unnamed_264.y;
					fragment_unnamed_32.z = fragment_unnamed_264.z;
					float3 fragment_unnamed_273;
					if (fragment_unnamed_197)
					{
						fragment_unnamed_273 = fragment_unnamed_32.xyz;
					}
					else
					{
						fragment_unnamed_273 = fragment_input_0;
					}
					fragment_unnamed_32.x = fragment_unnamed_273.x;
					fragment_unnamed_32.y = fragment_unnamed_273.y;
					fragment_unnamed_32.z = fragment_unnamed_273.z;
					float4 fragment_unnamed_287 = fragment_unnamed_32;
					float3 fragment_unnamed_292 = fragment_unnamed_287.xyz + (-unity_ProbeVolumeMin);
					fragment_unnamed_32.x = fragment_unnamed_292.x;
					fragment_unnamed_32.y = fragment_unnamed_292.y;
					fragment_unnamed_32.z = fragment_unnamed_292.z;
					float4 fragment_unnamed_299 = fragment_unnamed_32;
					float3 fragment_unnamed_303 = fragment_unnamed_299.xyz * unity_ProbeVolumeSizeInv;
					fragment_unnamed_32.y = fragment_unnamed_303.x;
					fragment_unnamed_32.z = fragment_unnamed_303.y;
					fragment_unnamed_32.w = fragment_unnamed_303.z;
					fragment_unnamed_56 = (fragment_unnamed_32.y * 0.25f) + 0.75f;
					fragment_unnamed_102.x = (unity_ProbeVolumeParams.z * 0.5f) + 0.75f;
					fragment_unnamed_32.x = max(fragment_unnamed_56, fragment_unnamed_102.x);
					fragment_unnamed_32 = unity_ProbeVolumeSH.Sample(samplerunity_ProbeVolumeSH, fragment_unnamed_32.xzw);
				}
				else
				{
					fragment_unnamed_32.x = 1.0f;
					fragment_unnamed_32.y = 1.0f;
					fragment_unnamed_32.z = 1.0f;
					fragment_unnamed_32.w = 1.0f;
				}
				fragment_unnamed_56 = dot(fragment_unnamed_32, unity_OcclusionMaskSelector);
				fragment_unnamed_56 = clamp(fragment_unnamed_56, 0.0f, 1.0f);
				fragment_unnamed_32.x = (-_Smoothness) + 1.0f;
				fragment_unnamed_102.x = dot(-fragment_unnamed_25, fragment_input_2);
				fragment_unnamed_102.x += fragment_unnamed_102.x;
				fragment_unnamed_102 = (fragment_input_2 * (-fragment_unnamed_102.xxx)) + (-fragment_unnamed_25);
				float3 fragment_unnamed_375 = fragment_unnamed_56.xxx * _LightColor0.xyz;
				fragment_unnamed_173.x = fragment_unnamed_375.x;
				fragment_unnamed_173.y = fragment_unnamed_375.y;
				fragment_unnamed_173.z = fragment_unnamed_375.z;
				fragment_unnamed_197 = 0.0f < unity_SpecCube0_ProbePosition.w;
				if (fragment_unnamed_197)
				{
					fragment_unnamed_56 = dot(fragment_unnamed_102, fragment_unnamed_102);
					fragment_unnamed_56 = rsqrt(fragment_unnamed_56);
					float3 fragment_unnamed_398 = fragment_unnamed_56.xxx * fragment_unnamed_102;
					fragment_unnamed_394.x = fragment_unnamed_398.x;
					fragment_unnamed_394.y = fragment_unnamed_398.y;
					fragment_unnamed_394.z = fragment_unnamed_398.z;
					fragment_unnamed_405 = (-fragment_input_0) + unity_SpecCube0_BoxMax.xyz;
					fragment_unnamed_405 /= fragment_unnamed_394.xyz;
					float3 fragment_unnamed_422 = (-fragment_input_0) + unity_SpecCube0_BoxMin.xyz;
					fragment_unnamed_416.x = fragment_unnamed_422.x;
					fragment_unnamed_416.y = fragment_unnamed_422.y;
					fragment_unnamed_416.z = fragment_unnamed_422.z;
					float4 fragment_unnamed_429 = fragment_unnamed_416;
					float3 fragment_unnamed_433 = fragment_unnamed_429.xyz / fragment_unnamed_394.xyz;
					fragment_unnamed_416.x = fragment_unnamed_433.x;
					fragment_unnamed_416.y = fragment_unnamed_433.y;
					fragment_unnamed_416.z = fragment_unnamed_433.z;
					fragment_unnamed_442 = bool4(0.0f.xxxx.x < fragment_unnamed_394.xyzx.x, 0.0f.xxxx.y < fragment_unnamed_394.xyzx.y, 0.0f.xxxx.z < fragment_unnamed_394.xyzx.z, 0.0f.xxxx.w < fragment_unnamed_394.xyzx.w).xyz;
					float3 hlslcc_movcTemp = fragment_unnamed_405;
					float fragment_unnamed_454;
					if (fragment_unnamed_442.x)
					{
						fragment_unnamed_454 = fragment_unnamed_405.x;
					}
					else
					{
						fragment_unnamed_454 = fragment_unnamed_416.x;
					}
					hlslcc_movcTemp.x = fragment_unnamed_454;
					float fragment_unnamed_466;
					if (fragment_unnamed_442.y)
					{
						fragment_unnamed_466 = fragment_unnamed_405.y;
					}
					else
					{
						fragment_unnamed_466 = fragment_unnamed_416.y;
					}
					hlslcc_movcTemp.y = fragment_unnamed_466;
					float fragment_unnamed_478;
					if (fragment_unnamed_442.z)
					{
						fragment_unnamed_478 = fragment_unnamed_405.z;
					}
					else
					{
						fragment_unnamed_478 = fragment_unnamed_416.z;
					}
					hlslcc_movcTemp.z = fragment_unnamed_478;
					fragment_unnamed_405 = hlslcc_movcTemp;
					fragment_unnamed_56 = min(fragment_unnamed_405.y, fragment_unnamed_405.x);
					fragment_unnamed_56 = min(fragment_unnamed_405.z, fragment_unnamed_56);
					fragment_unnamed_405 = fragment_input_0 + (-unity_SpecCube0_ProbePosition.xyz);
					float4 fragment_unnamed_503 = fragment_unnamed_394;
					float3 fragment_unnamed_509 = (fragment_unnamed_503.xyz * fragment_unnamed_56.xxx) + fragment_unnamed_405;
					fragment_unnamed_394.x = fragment_unnamed_509.x;
					fragment_unnamed_394.y = fragment_unnamed_509.y;
					fragment_unnamed_394.z = fragment_unnamed_509.z;
				}
				else
				{
					fragment_unnamed_394.x = fragment_unnamed_102.x;
					fragment_unnamed_394.y = fragment_unnamed_102.y;
					fragment_unnamed_394.z = fragment_unnamed_102.z;
				}
				fragment_unnamed_56 = ((-fragment_unnamed_32.x) * 0.699999988079071044921875f) + 1.7000000476837158203125f;
				fragment_unnamed_56 *= fragment_unnamed_32.x;
				fragment_unnamed_56 *= 6.0f;
				fragment_unnamed_394 = unity_SpecCube0.SampleLevel(samplerunity_SpecCube0, fragment_unnamed_394.xyz, fragment_unnamed_56);
				fragment_unnamed_547 = fragment_unnamed_394.w + (-1.0f);
				fragment_unnamed_547 = (unity_SpecCube0_HDR.w * fragment_unnamed_547) + 1.0f;
				fragment_unnamed_547 = log2(fragment_unnamed_547);
				fragment_unnamed_547 *= unity_SpecCube0_HDR.y;
				fragment_unnamed_547 = exp2(fragment_unnamed_547);
				fragment_unnamed_547 *= unity_SpecCube0_HDR.x;
				fragment_unnamed_405 = fragment_unnamed_394.xyz * fragment_unnamed_547.xxx;
				fragment_unnamed_575 = unity_SpecCube0_BoxMin.w < 0.999989986419677734375f;
				if (fragment_unnamed_575)
				{
					fragment_unnamed_575 = 0.0f < unity_SpecCube1_ProbePosition.w;
					if (fragment_unnamed_575)
					{
						fragment_unnamed_590 = dot(fragment_unnamed_102, fragment_unnamed_102);
						fragment_unnamed_590 = rsqrt(fragment_unnamed_590);
						float3 fragment_unnamed_599 = fragment_unnamed_102 * fragment_unnamed_590.xxx;
						fragment_unnamed_416.x = fragment_unnamed_599.x;
						fragment_unnamed_416.y = fragment_unnamed_599.y;
						fragment_unnamed_416.z = fragment_unnamed_599.z;
						fragment_unnamed_606 = (-fragment_input_0) + unity_SpecCube1_BoxMax.xyz;
						fragment_unnamed_606 /= fragment_unnamed_416.xyz;
						fragment_unnamed_617 = (-fragment_input_0) + unity_SpecCube1_BoxMin.xyz;
						fragment_unnamed_617 /= fragment_unnamed_416.xyz;
						fragment_unnamed_628 = bool4(0.0f.xxxx.x < fragment_unnamed_416.xyzx.x, 0.0f.xxxx.y < fragment_unnamed_416.xyzx.y, 0.0f.xxxx.z < fragment_unnamed_416.xyzx.z, 0.0f.xxxx.w < fragment_unnamed_416.xyzx.w).xyz;
						float3 hlslcc_movcTemp_1 = fragment_unnamed_606;
						float fragment_unnamed_637;
						if (fragment_unnamed_628.x)
						{
							fragment_unnamed_637 = fragment_unnamed_606.x;
						}
						else
						{
							fragment_unnamed_637 = fragment_unnamed_617.x;
						}
						hlslcc_movcTemp_1.x = fragment_unnamed_637;
						float fragment_unnamed_649;
						if (fragment_unnamed_628.y)
						{
							fragment_unnamed_649 = fragment_unnamed_606.y;
						}
						else
						{
							fragment_unnamed_649 = fragment_unnamed_617.y;
						}
						hlslcc_movcTemp_1.y = fragment_unnamed_649;
						float fragment_unnamed_661;
						if (fragment_unnamed_628.z)
						{
							fragment_unnamed_661 = fragment_unnamed_606.z;
						}
						else
						{
							fragment_unnamed_661 = fragment_unnamed_617.z;
						}
						hlslcc_movcTemp_1.z = fragment_unnamed_661;
						fragment_unnamed_606 = hlslcc_movcTemp_1;
						fragment_unnamed_590 = min(fragment_unnamed_606.y, fragment_unnamed_606.x);
						fragment_unnamed_590 = min(fragment_unnamed_606.z, fragment_unnamed_590);
						fragment_unnamed_606 = fragment_input_0 + (-unity_SpecCube1_ProbePosition.xyz);
						fragment_unnamed_102 = (fragment_unnamed_416.xyz * fragment_unnamed_590.xxx) + fragment_unnamed_606;
					}
					fragment_unnamed_416 = unity_SpecCube1.SampleLevel(samplerunity_SpecCube1, fragment_unnamed_102, fragment_unnamed_56);
					fragment_unnamed_56 = fragment_unnamed_416.w + (-1.0f);
					fragment_unnamed_56 = (unity_SpecCube1_HDR.w * fragment_unnamed_56) + 1.0f;
					fragment_unnamed_56 = log2(fragment_unnamed_56);
					fragment_unnamed_56 *= unity_SpecCube1_HDR.y;
					fragment_unnamed_56 = exp2(fragment_unnamed_56);
					fragment_unnamed_56 *= unity_SpecCube1_HDR.x;
					fragment_unnamed_102 = fragment_unnamed_416.xyz * fragment_unnamed_56.xxx;
					float4 fragment_unnamed_726 = fragment_unnamed_394;
					float3 fragment_unnamed_731 = (fragment_unnamed_547.xxx * fragment_unnamed_726.xyz) + (-fragment_unnamed_102);
					fragment_unnamed_394.x = fragment_unnamed_731.x;
					fragment_unnamed_394.y = fragment_unnamed_731.y;
					fragment_unnamed_394.z = fragment_unnamed_731.z;
					fragment_unnamed_405 = (unity_SpecCube0_BoxMin.www * fragment_unnamed_394.xyz) + fragment_unnamed_102;
				}
				fragment_unnamed_56 = dot(fragment_input_2, fragment_input_2);
				fragment_unnamed_56 = rsqrt(fragment_unnamed_56);
				fragment_unnamed_102 = fragment_unnamed_56.xxx * fragment_input_2;
				fragment_unnamed_56 = (_Metallic * (-0.039999999105930328369140625f)) + 0.039999999105930328369140625f;
				fragment_unnamed_547 = ((-_Metallic) * 0.959999978542327880859375f) + 0.959999978542327880859375f;
				fragment_unnamed_9 = (fragment_unnamed_9 * fragment_unnamed_19.xxx) + _WorldSpaceLightPos0.xyz;
				fragment_unnamed_19 = dot(fragment_unnamed_9, fragment_unnamed_9);
				fragment_unnamed_19 = max(fragment_unnamed_19, 0.001000000047497451305389404296875f);
				fragment_unnamed_19 = rsqrt(fragment_unnamed_19);
				fragment_unnamed_9 = fragment_unnamed_19.xxx * fragment_unnamed_9;
				fragment_unnamed_19 = dot(fragment_unnamed_102, fragment_unnamed_25);
				fragment_unnamed_25.x = dot(fragment_unnamed_102, _WorldSpaceLightPos0.xyz);
				fragment_unnamed_25.x = clamp(fragment_unnamed_25.x, 0.0f, 1.0f);
				fragment_unnamed_797 = dot(fragment_unnamed_102, fragment_unnamed_9);
				fragment_unnamed_797 = clamp(fragment_unnamed_797, 0.0f, 1.0f);
				fragment_unnamed_9.x = dot(_WorldSpaceLightPos0.xyz, fragment_unnamed_9);
				fragment_unnamed_9.x = clamp(fragment_unnamed_9.x, 0.0f, 1.0f);
				fragment_unnamed_812.x = fragment_unnamed_32.x * fragment_unnamed_32.x;
				fragment_unnamed_812.x = max(fragment_unnamed_812.x, 0.00200000009499490261077880859375f);
				fragment_unnamed_824 = (-fragment_unnamed_812.x) + 1.0f;
				fragment_unnamed_829 = (abs(fragment_unnamed_19) * fragment_unnamed_824) + fragment_unnamed_812.x;
				fragment_unnamed_824 = (fragment_unnamed_25.x * fragment_unnamed_824) + fragment_unnamed_812.x;
				fragment_unnamed_824 *= abs(fragment_unnamed_19);
				fragment_unnamed_824 = (fragment_unnamed_25.x * fragment_unnamed_829) + fragment_unnamed_824;
				fragment_unnamed_824 += 9.9999997473787516355514526367188e-06f;
				fragment_unnamed_824 = 0.5f / fragment_unnamed_824;
				fragment_unnamed_829 = fragment_unnamed_812.x * fragment_unnamed_812.x;
				fragment_unnamed_32.x = (fragment_unnamed_797 * fragment_unnamed_829) + (-fragment_unnamed_797);
				fragment_unnamed_797 = (fragment_unnamed_32.x * fragment_unnamed_797) + 1.0f;
				fragment_unnamed_829 *= 0.3183098733425140380859375f;
				fragment_unnamed_797 = (fragment_unnamed_797 * fragment_unnamed_797) + 1.0000000116860974230803549289703e-07f;
				fragment_unnamed_797 = fragment_unnamed_829 / fragment_unnamed_797;
				fragment_unnamed_824 *= fragment_unnamed_797;
				fragment_unnamed_824 *= 3.1415927410125732421875f;
				fragment_unnamed_824 = fragment_unnamed_25.x * fragment_unnamed_824;
				fragment_unnamed_824 = max(fragment_unnamed_824, 0.0f);
				fragment_unnamed_812.x = (fragment_unnamed_812.x * fragment_unnamed_812.x) + 1.0f;
				fragment_unnamed_812.x = 1.0f / fragment_unnamed_812.x;
				fragment_unnamed_25.x = dot(fragment_unnamed_56.xxx, fragment_unnamed_56.xxx);
				fragment_unnamed_916 = fragment_unnamed_25.x != 0.0f;
				fragment_unnamed_25.x = float(fragment_unnamed_916);
				fragment_unnamed_824 *= fragment_unnamed_25.x;
				fragment_unnamed_25.x = (-fragment_unnamed_547) + 1.0f;
				fragment_unnamed_25.x += _Smoothness;
				fragment_unnamed_25.x = clamp(fragment_unnamed_25.x, 0.0f, 1.0f);
				float3 fragment_unnamed_944 = fragment_unnamed_173.xyz * fragment_unnamed_824.xxx;
				fragment_unnamed_32.x = fragment_unnamed_944.x;
				fragment_unnamed_32.y = fragment_unnamed_944.y;
				fragment_unnamed_32.z = fragment_unnamed_944.z;
				fragment_unnamed_9.x = (-fragment_unnamed_9.x) + 1.0f;
				fragment_unnamed_824 = fragment_unnamed_9.x * fragment_unnamed_9.x;
				fragment_unnamed_824 *= fragment_unnamed_824;
				fragment_unnamed_9.x *= fragment_unnamed_824;
				fragment_unnamed_824 = (-fragment_unnamed_56) + 1.0f;
				fragment_unnamed_9.x = (fragment_unnamed_824 * fragment_unnamed_9.x) + fragment_unnamed_56;
				float3 fragment_unnamed_982 = fragment_unnamed_405 * fragment_unnamed_812.xxx;
				fragment_unnamed_173.x = fragment_unnamed_982.x;
				fragment_unnamed_173.y = fragment_unnamed_982.y;
				fragment_unnamed_173.z = fragment_unnamed_982.z;
				fragment_unnamed_812.x = (-abs(fragment_unnamed_19)) + 1.0f;
				fragment_unnamed_824 = fragment_unnamed_812.x * fragment_unnamed_812.x;
				fragment_unnamed_824 *= fragment_unnamed_824;
				fragment_unnamed_812.x *= fragment_unnamed_824;
				fragment_unnamed_824 = (-fragment_unnamed_56) + fragment_unnamed_25.x;
				fragment_unnamed_812.x = (fragment_unnamed_812.x * fragment_unnamed_824) + fragment_unnamed_56;
				fragment_unnamed_812 = fragment_unnamed_812.xxx * fragment_unnamed_173.xyz;
				fragment_unnamed_9 = (fragment_unnamed_32.xyz * fragment_unnamed_9.xxx) + fragment_unnamed_812;
				float3 fragment_unnamed_1035 = fragment_unnamed_9 + _EmissionColor.xyz;
				fragment_output_0.x = fragment_unnamed_1035.x;
				fragment_output_0.y = fragment_unnamed_1035.y;
				fragment_output_0.z = fragment_unnamed_1035.z;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				unity_ProbeVolumeWorldToObject__array[0] = float4(unity_ProbeVolumeWorldToObject[0][0], unity_ProbeVolumeWorldToObject[1][0], unity_ProbeVolumeWorldToObject[2][0], unity_ProbeVolumeWorldToObject[3][0]);
				unity_ProbeVolumeWorldToObject__array[1] = float4(unity_ProbeVolumeWorldToObject[0][1], unity_ProbeVolumeWorldToObject[1][1], unity_ProbeVolumeWorldToObject[2][1], unity_ProbeVolumeWorldToObject[3][1]);
				unity_ProbeVolumeWorldToObject__array[2] = float4(unity_ProbeVolumeWorldToObject[0][2], unity_ProbeVolumeWorldToObject[1][2], unity_ProbeVolumeWorldToObject[2][2], unity_ProbeVolumeWorldToObject[3][2]);
				unity_ProbeVolumeWorldToObject__array[3] = float4(unity_ProbeVolumeWorldToObject[0][3], unity_ProbeVolumeWorldToObject[1][3], unity_ProbeVolumeWorldToObject[2][3], unity_ProbeVolumeWorldToObject[3][3]);

				fragment_input_0 = stage_input.fragment_input_0;
				fragment_input_1 = stage_input.fragment_input_1;
				fragment_input_2 = stage_input.fragment_input_2;
				fragment_input_3 = stage_input.fragment_input_3;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				return stage_output;
			}

			#endif // defined(DIRECTIONAL) && !defined(LIGHTPROBE_SH)


			#if defined(DIRECTIONAL) && defined(LIGHTPROBE_SH)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 _PatternTex_ST;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4 _ProjectionParams;
			float4 unity_SHBr;
			float4 unity_SHBg;
			float4 unity_SHBb;
			float4 unity_SHC;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float3 vertex_output_0;
			static float2 vertex_output_1;
			static float4 vertex_input_1;
			static float3 vertex_input_2;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float3 vertex_output_4;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float4 vertex_input_1 : TEXCOORD0; // in_TEXCOORD0
				float3 vertex_input_2 : NORMAL0; // in_NORMAL0
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD2; // vs_TEXCOORD2
				float2 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : TEXCOORD3; // vs_TEXCOORD3
				float3 vertex_output_4 : TEXCOORD4; // vs_TEXCOORD4
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float vertex_unnamed_131;
			static float4 vertex_unnamed_161;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_output_0 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_9 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_9;
				gl_Position = vertex_unnamed_9;
				vertex_output_1 = (vertex_input_1.xy * _PatternTex_ST.xy) + _PatternTex_ST.zw;
				vertex_unnamed_41.x = dot(vertex_input_2, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_2, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_2, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_131 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_131 = rsqrt(vertex_unnamed_131);
				float4 vertex_unnamed_141 = vertex_unnamed_41;
				float3 vertex_unnamed_143 = vertex_unnamed_131.xxx * vertex_unnamed_141.xyz;
				vertex_unnamed_41.x = vertex_unnamed_143.x;
				vertex_unnamed_41.y = vertex_unnamed_143.y;
				vertex_unnamed_41.z = vertex_unnamed_143.z;
				vertex_output_2 = vertex_unnamed_41.xyz;
				vertex_unnamed_9.y *= _ProjectionParams.x;
				float3 vertex_unnamed_166 = vertex_unnamed_9.xwy * 0.5f.xxx;
				vertex_unnamed_161.x = vertex_unnamed_166.x;
				vertex_unnamed_161.z = vertex_unnamed_166.y;
				vertex_unnamed_161.w = vertex_unnamed_166.z;
				vertex_output_3.z = vertex_unnamed_9.zw.x;
				vertex_output_3.w = vertex_unnamed_9.zw.y;
				float2 vertex_unnamed_186 = vertex_unnamed_161.zz + vertex_unnamed_161.xw;
				vertex_output_3.x = vertex_unnamed_186.x;
				vertex_output_3.y = vertex_unnamed_186.y;
				vertex_unnamed_9.x = vertex_unnamed_41.y * vertex_unnamed_41.y;
				vertex_unnamed_9.x = (vertex_unnamed_41.x * vertex_unnamed_41.x) + (-vertex_unnamed_9.x);
				vertex_unnamed_41 = vertex_unnamed_41.yzzx * vertex_unnamed_41.xyzz;
				vertex_unnamed_161.x = dot(unity_SHBr, vertex_unnamed_41);
				vertex_unnamed_161.y = dot(unity_SHBg, vertex_unnamed_41);
				vertex_unnamed_161.z = dot(unity_SHBb, vertex_unnamed_41);
				vertex_output_4 = (unity_SHC.xyz * vertex_unnamed_9.xxx) + vertex_unnamed_161.xyz;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vertex_input_2 = stage_input.vertex_input_2;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				stage_output.vertex_output_2 = vertex_output_2;
				stage_output.vertex_output_3 = vertex_output_3;
				stage_output.vertex_output_4 = vertex_output_4;
				return stage_output;
			}


			float3 _WorldSpaceCameraPos;
			float4 _ZBufferParams;
			float _DepthOffset;
			float _FresnelPower;
			float4 _Time;
			float _PatternOffsetU;
			float _PatternOffsetV;
			float _ScrollSpeed;
			float _AlphaStrength;
			float4 unity_ProbeVolumeParams;
			float4x4 unity_ProbeVolumeWorldToObject; // hlslcc_mtx4x4unity_ProbeVolumeWorldToObject
			float3 unity_ProbeVolumeMin;
			float3 unity_ProbeVolumeSizeInv;
			float4 unity_OcclusionMaskSelector;
			float _Smoothness;
			float4 _LightColor0;
			float4 unity_SpecCube0_ProbePosition;
			float4 unity_SpecCube0_BoxMax;
			float4 unity_SpecCube0_BoxMin;
			float4 unity_SpecCube0_HDR;
			float4 unity_SpecCube1_ProbePosition;
			float4 unity_SpecCube1_BoxMax;
			float4 unity_SpecCube1_BoxMin;
			float4 unity_SpecCube1_HDR;
			float _Metallic;
			float4 _WorldSpaceLightPos0;
			float4 _EmissionColor;

			static float4 unity_ProbeVolumeWorldToObject__array[4];
			Texture2D<float4> _CameraDepthTexture;
			SamplerState sampler_CameraDepthTexture;
			Texture2D<float4> _PatternTex;
			SamplerState sampler_PatternTex;
			Texture3D<float4> unity_ProbeVolumeSH;
			SamplerState samplerunity_ProbeVolumeSH;
			TextureCube<float4> unity_SpecCube0;
			SamplerState samplerunity_SpecCube0;
			TextureCube<float4> unity_SpecCube1;
			SamplerState samplerunity_SpecCube1;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float3 fragment_input_2;
			static float2 fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD2; // vs_TEXCOORD2
				float4 fragment_input_1 : TEXCOORD3; // vs_TEXCOORD3
				float3 fragment_input_2 : TEXCOORD1; // vs_TEXCOORD1
				float2 fragment_input_3 : TEXCOORD0; // vs_TEXCOORD0
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float fragment_unnamed_19;
			static float3 fragment_unnamed_25;
			static float4 fragment_unnamed_32;
			static float fragment_unnamed_56;
			static float3 fragment_unnamed_102;
			static float2 fragment_unnamed_109;
			static bool fragment_unnamed_124;
			static float4 fragment_unnamed_173;
			static bool fragment_unnamed_197;
			static float4 fragment_unnamed_394;
			static float3 fragment_unnamed_405;
			static float4 fragment_unnamed_416;
			static bool3 fragment_unnamed_442;
			static float fragment_unnamed_547;
			static bool fragment_unnamed_575;
			static float fragment_unnamed_590;
			static float3 fragment_unnamed_606;
			static float3 fragment_unnamed_617;
			static bool3 fragment_unnamed_628;
			static float fragment_unnamed_797;
			static float3 fragment_unnamed_812;
			static float fragment_unnamed_824;
			static float fragment_unnamed_829;
			static bool fragment_unnamed_916;

			void frag_main()
			{
				fragment_unnamed_9 = (-fragment_input_0) + _WorldSpaceCameraPos;
				fragment_unnamed_19 = dot(fragment_unnamed_9, fragment_unnamed_9);
				fragment_unnamed_19 = rsqrt(fragment_unnamed_19);
				fragment_unnamed_25 = fragment_unnamed_19.xxx * fragment_unnamed_9;
				float2 fragment_unnamed_40 = fragment_input_1.xy / fragment_input_1.ww;
				fragment_unnamed_32.x = fragment_unnamed_40.x;
				fragment_unnamed_32.y = fragment_unnamed_40.y;
				fragment_unnamed_32 = _CameraDepthTexture.Sample(sampler_CameraDepthTexture, fragment_unnamed_32.xy);
				fragment_unnamed_56 = (_ZBufferParams.z * fragment_unnamed_32.x) + _ZBufferParams.w;
				fragment_unnamed_56 = 1.0f / fragment_unnamed_56;
				fragment_unnamed_32.x = fragment_input_1.w + (-_DepthOffset);
				fragment_unnamed_56 += (-fragment_unnamed_32.x);
				fragment_unnamed_56 = (-abs(fragment_unnamed_56)) + 1.0f;
				fragment_unnamed_56 = max(fragment_unnamed_56, 0.0f);
				fragment_unnamed_32.x = (fragment_unnamed_56 * (-2.0f)) + 3.0f;
				fragment_unnamed_56 *= fragment_unnamed_56;
				fragment_unnamed_102.x = dot(fragment_unnamed_25, fragment_input_2);
				fragment_unnamed_109.x = fragment_unnamed_102.x;
				fragment_unnamed_109.x = clamp(fragment_unnamed_109.x, 0.0f, 1.0f);
				fragment_unnamed_109.x = (-fragment_unnamed_109.x) + 1.0f;
				fragment_unnamed_124 = fragment_unnamed_102.x < 0.0f;
				fragment_unnamed_102.x = float(fragment_unnamed_124);
				fragment_unnamed_102.x = (fragment_unnamed_102.x * (-fragment_unnamed_109.x)) + fragment_unnamed_109.x;
				fragment_unnamed_102.x = log2(fragment_unnamed_102.x);
				fragment_unnamed_102.x *= _FresnelPower;
				fragment_unnamed_102.x = exp2(fragment_unnamed_102.x);
				fragment_unnamed_109 = _Time.yy * float2(_PatternOffsetU, _PatternOffsetV);
				fragment_unnamed_109 = (fragment_unnamed_109 * _ScrollSpeed.xx) + fragment_input_3;
				fragment_unnamed_173 = _PatternTex.Sample(sampler_PatternTex, fragment_unnamed_109);
				fragment_unnamed_56 = (fragment_unnamed_32.x * fragment_unnamed_56) + fragment_unnamed_102.x;
				fragment_unnamed_56 = fragment_unnamed_173.x * fragment_unnamed_56;
				fragment_output_0.w = fragment_unnamed_56 * _AlphaStrength;
				fragment_unnamed_197 = unity_ProbeVolumeParams.x == 1.0f;
				if (fragment_unnamed_197)
				{
					fragment_unnamed_197 = unity_ProbeVolumeParams.y == 1.0f;
					float3 fragment_unnamed_219 = fragment_input_0.yyy * unity_ProbeVolumeWorldToObject__array[1].xyz;
					fragment_unnamed_32.x = fragment_unnamed_219.x;
					fragment_unnamed_32.y = fragment_unnamed_219.y;
					fragment_unnamed_32.z = fragment_unnamed_219.z;
					float4 fragment_unnamed_233 = fragment_unnamed_32;
					float3 fragment_unnamed_235 = (unity_ProbeVolumeWorldToObject__array[0].xyz * fragment_input_0.xxx) + fragment_unnamed_233.xyz;
					fragment_unnamed_32.x = fragment_unnamed_235.x;
					fragment_unnamed_32.y = fragment_unnamed_235.y;
					fragment_unnamed_32.z = fragment_unnamed_235.z;
					float4 fragment_unnamed_249 = fragment_unnamed_32;
					float3 fragment_unnamed_251 = (unity_ProbeVolumeWorldToObject__array[2].xyz * fragment_input_0.zzz) + fragment_unnamed_249.xyz;
					fragment_unnamed_32.x = fragment_unnamed_251.x;
					fragment_unnamed_32.y = fragment_unnamed_251.y;
					fragment_unnamed_32.z = fragment_unnamed_251.z;
					float4 fragment_unnamed_258 = fragment_unnamed_32;
					float3 fragment_unnamed_264 = fragment_unnamed_258.xyz + unity_ProbeVolumeWorldToObject__array[3].xyz;
					fragment_unnamed_32.x = fragment_unnamed_264.x;
					fragment_unnamed_32.y = fragment_unnamed_264.y;
					fragment_unnamed_32.z = fragment_unnamed_264.z;
					float3 fragment_unnamed_273;
					if (fragment_unnamed_197)
					{
						fragment_unnamed_273 = fragment_unnamed_32.xyz;
					}
					else
					{
						fragment_unnamed_273 = fragment_input_0;
					}
					fragment_unnamed_32.x = fragment_unnamed_273.x;
					fragment_unnamed_32.y = fragment_unnamed_273.y;
					fragment_unnamed_32.z = fragment_unnamed_273.z;
					float4 fragment_unnamed_287 = fragment_unnamed_32;
					float3 fragment_unnamed_292 = fragment_unnamed_287.xyz + (-unity_ProbeVolumeMin);
					fragment_unnamed_32.x = fragment_unnamed_292.x;
					fragment_unnamed_32.y = fragment_unnamed_292.y;
					fragment_unnamed_32.z = fragment_unnamed_292.z;
					float4 fragment_unnamed_299 = fragment_unnamed_32;
					float3 fragment_unnamed_303 = fragment_unnamed_299.xyz * unity_ProbeVolumeSizeInv;
					fragment_unnamed_32.y = fragment_unnamed_303.x;
					fragment_unnamed_32.z = fragment_unnamed_303.y;
					fragment_unnamed_32.w = fragment_unnamed_303.z;
					fragment_unnamed_56 = (fragment_unnamed_32.y * 0.25f) + 0.75f;
					fragment_unnamed_102.x = (unity_ProbeVolumeParams.z * 0.5f) + 0.75f;
					fragment_unnamed_32.x = max(fragment_unnamed_56, fragment_unnamed_102.x);
					fragment_unnamed_32 = unity_ProbeVolumeSH.Sample(samplerunity_ProbeVolumeSH, fragment_unnamed_32.xzw);
				}
				else
				{
					fragment_unnamed_32.x = 1.0f;
					fragment_unnamed_32.y = 1.0f;
					fragment_unnamed_32.z = 1.0f;
					fragment_unnamed_32.w = 1.0f;
				}
				fragment_unnamed_56 = dot(fragment_unnamed_32, unity_OcclusionMaskSelector);
				fragment_unnamed_56 = clamp(fragment_unnamed_56, 0.0f, 1.0f);
				fragment_unnamed_32.x = (-_Smoothness) + 1.0f;
				fragment_unnamed_102.x = dot(-fragment_unnamed_25, fragment_input_2);
				fragment_unnamed_102.x += fragment_unnamed_102.x;
				fragment_unnamed_102 = (fragment_input_2 * (-fragment_unnamed_102.xxx)) + (-fragment_unnamed_25);
				float3 fragment_unnamed_375 = fragment_unnamed_56.xxx * _LightColor0.xyz;
				fragment_unnamed_173.x = fragment_unnamed_375.x;
				fragment_unnamed_173.y = fragment_unnamed_375.y;
				fragment_unnamed_173.z = fragment_unnamed_375.z;
				fragment_unnamed_197 = 0.0f < unity_SpecCube0_ProbePosition.w;
				if (fragment_unnamed_197)
				{
					fragment_unnamed_56 = dot(fragment_unnamed_102, fragment_unnamed_102);
					fragment_unnamed_56 = rsqrt(fragment_unnamed_56);
					float3 fragment_unnamed_398 = fragment_unnamed_56.xxx * fragment_unnamed_102;
					fragment_unnamed_394.x = fragment_unnamed_398.x;
					fragment_unnamed_394.y = fragment_unnamed_398.y;
					fragment_unnamed_394.z = fragment_unnamed_398.z;
					fragment_unnamed_405 = (-fragment_input_0) + unity_SpecCube0_BoxMax.xyz;
					fragment_unnamed_405 /= fragment_unnamed_394.xyz;
					float3 fragment_unnamed_422 = (-fragment_input_0) + unity_SpecCube0_BoxMin.xyz;
					fragment_unnamed_416.x = fragment_unnamed_422.x;
					fragment_unnamed_416.y = fragment_unnamed_422.y;
					fragment_unnamed_416.z = fragment_unnamed_422.z;
					float4 fragment_unnamed_429 = fragment_unnamed_416;
					float3 fragment_unnamed_433 = fragment_unnamed_429.xyz / fragment_unnamed_394.xyz;
					fragment_unnamed_416.x = fragment_unnamed_433.x;
					fragment_unnamed_416.y = fragment_unnamed_433.y;
					fragment_unnamed_416.z = fragment_unnamed_433.z;
					fragment_unnamed_442 = bool4(0.0f.xxxx.x < fragment_unnamed_394.xyzx.x, 0.0f.xxxx.y < fragment_unnamed_394.xyzx.y, 0.0f.xxxx.z < fragment_unnamed_394.xyzx.z, 0.0f.xxxx.w < fragment_unnamed_394.xyzx.w).xyz;
					float3 hlslcc_movcTemp = fragment_unnamed_405;
					float fragment_unnamed_454;
					if (fragment_unnamed_442.x)
					{
						fragment_unnamed_454 = fragment_unnamed_405.x;
					}
					else
					{
						fragment_unnamed_454 = fragment_unnamed_416.x;
					}
					hlslcc_movcTemp.x = fragment_unnamed_454;
					float fragment_unnamed_466;
					if (fragment_unnamed_442.y)
					{
						fragment_unnamed_466 = fragment_unnamed_405.y;
					}
					else
					{
						fragment_unnamed_466 = fragment_unnamed_416.y;
					}
					hlslcc_movcTemp.y = fragment_unnamed_466;
					float fragment_unnamed_478;
					if (fragment_unnamed_442.z)
					{
						fragment_unnamed_478 = fragment_unnamed_405.z;
					}
					else
					{
						fragment_unnamed_478 = fragment_unnamed_416.z;
					}
					hlslcc_movcTemp.z = fragment_unnamed_478;
					fragment_unnamed_405 = hlslcc_movcTemp;
					fragment_unnamed_56 = min(fragment_unnamed_405.y, fragment_unnamed_405.x);
					fragment_unnamed_56 = min(fragment_unnamed_405.z, fragment_unnamed_56);
					fragment_unnamed_405 = fragment_input_0 + (-unity_SpecCube0_ProbePosition.xyz);
					float4 fragment_unnamed_503 = fragment_unnamed_394;
					float3 fragment_unnamed_509 = (fragment_unnamed_503.xyz * fragment_unnamed_56.xxx) + fragment_unnamed_405;
					fragment_unnamed_394.x = fragment_unnamed_509.x;
					fragment_unnamed_394.y = fragment_unnamed_509.y;
					fragment_unnamed_394.z = fragment_unnamed_509.z;
				}
				else
				{
					fragment_unnamed_394.x = fragment_unnamed_102.x;
					fragment_unnamed_394.y = fragment_unnamed_102.y;
					fragment_unnamed_394.z = fragment_unnamed_102.z;
				}
				fragment_unnamed_56 = ((-fragment_unnamed_32.x) * 0.699999988079071044921875f) + 1.7000000476837158203125f;
				fragment_unnamed_56 *= fragment_unnamed_32.x;
				fragment_unnamed_56 *= 6.0f;
				fragment_unnamed_394 = unity_SpecCube0.SampleLevel(samplerunity_SpecCube0, fragment_unnamed_394.xyz, fragment_unnamed_56);
				fragment_unnamed_547 = fragment_unnamed_394.w + (-1.0f);
				fragment_unnamed_547 = (unity_SpecCube0_HDR.w * fragment_unnamed_547) + 1.0f;
				fragment_unnamed_547 = log2(fragment_unnamed_547);
				fragment_unnamed_547 *= unity_SpecCube0_HDR.y;
				fragment_unnamed_547 = exp2(fragment_unnamed_547);
				fragment_unnamed_547 *= unity_SpecCube0_HDR.x;
				fragment_unnamed_405 = fragment_unnamed_394.xyz * fragment_unnamed_547.xxx;
				fragment_unnamed_575 = unity_SpecCube0_BoxMin.w < 0.999989986419677734375f;
				if (fragment_unnamed_575)
				{
					fragment_unnamed_575 = 0.0f < unity_SpecCube1_ProbePosition.w;
					if (fragment_unnamed_575)
					{
						fragment_unnamed_590 = dot(fragment_unnamed_102, fragment_unnamed_102);
						fragment_unnamed_590 = rsqrt(fragment_unnamed_590);
						float3 fragment_unnamed_599 = fragment_unnamed_102 * fragment_unnamed_590.xxx;
						fragment_unnamed_416.x = fragment_unnamed_599.x;
						fragment_unnamed_416.y = fragment_unnamed_599.y;
						fragment_unnamed_416.z = fragment_unnamed_599.z;
						fragment_unnamed_606 = (-fragment_input_0) + unity_SpecCube1_BoxMax.xyz;
						fragment_unnamed_606 /= fragment_unnamed_416.xyz;
						fragment_unnamed_617 = (-fragment_input_0) + unity_SpecCube1_BoxMin.xyz;
						fragment_unnamed_617 /= fragment_unnamed_416.xyz;
						fragment_unnamed_628 = bool4(0.0f.xxxx.x < fragment_unnamed_416.xyzx.x, 0.0f.xxxx.y < fragment_unnamed_416.xyzx.y, 0.0f.xxxx.z < fragment_unnamed_416.xyzx.z, 0.0f.xxxx.w < fragment_unnamed_416.xyzx.w).xyz;
						float3 hlslcc_movcTemp_1 = fragment_unnamed_606;
						float fragment_unnamed_637;
						if (fragment_unnamed_628.x)
						{
							fragment_unnamed_637 = fragment_unnamed_606.x;
						}
						else
						{
							fragment_unnamed_637 = fragment_unnamed_617.x;
						}
						hlslcc_movcTemp_1.x = fragment_unnamed_637;
						float fragment_unnamed_649;
						if (fragment_unnamed_628.y)
						{
							fragment_unnamed_649 = fragment_unnamed_606.y;
						}
						else
						{
							fragment_unnamed_649 = fragment_unnamed_617.y;
						}
						hlslcc_movcTemp_1.y = fragment_unnamed_649;
						float fragment_unnamed_661;
						if (fragment_unnamed_628.z)
						{
							fragment_unnamed_661 = fragment_unnamed_606.z;
						}
						else
						{
							fragment_unnamed_661 = fragment_unnamed_617.z;
						}
						hlslcc_movcTemp_1.z = fragment_unnamed_661;
						fragment_unnamed_606 = hlslcc_movcTemp_1;
						fragment_unnamed_590 = min(fragment_unnamed_606.y, fragment_unnamed_606.x);
						fragment_unnamed_590 = min(fragment_unnamed_606.z, fragment_unnamed_590);
						fragment_unnamed_606 = fragment_input_0 + (-unity_SpecCube1_ProbePosition.xyz);
						fragment_unnamed_102 = (fragment_unnamed_416.xyz * fragment_unnamed_590.xxx) + fragment_unnamed_606;
					}
					fragment_unnamed_416 = unity_SpecCube1.SampleLevel(samplerunity_SpecCube1, fragment_unnamed_102, fragment_unnamed_56);
					fragment_unnamed_56 = fragment_unnamed_416.w + (-1.0f);
					fragment_unnamed_56 = (unity_SpecCube1_HDR.w * fragment_unnamed_56) + 1.0f;
					fragment_unnamed_56 = log2(fragment_unnamed_56);
					fragment_unnamed_56 *= unity_SpecCube1_HDR.y;
					fragment_unnamed_56 = exp2(fragment_unnamed_56);
					fragment_unnamed_56 *= unity_SpecCube1_HDR.x;
					fragment_unnamed_102 = fragment_unnamed_416.xyz * fragment_unnamed_56.xxx;
					float4 fragment_unnamed_726 = fragment_unnamed_394;
					float3 fragment_unnamed_731 = (fragment_unnamed_547.xxx * fragment_unnamed_726.xyz) + (-fragment_unnamed_102);
					fragment_unnamed_394.x = fragment_unnamed_731.x;
					fragment_unnamed_394.y = fragment_unnamed_731.y;
					fragment_unnamed_394.z = fragment_unnamed_731.z;
					fragment_unnamed_405 = (unity_SpecCube0_BoxMin.www * fragment_unnamed_394.xyz) + fragment_unnamed_102;
				}
				fragment_unnamed_56 = dot(fragment_input_2, fragment_input_2);
				fragment_unnamed_56 = rsqrt(fragment_unnamed_56);
				fragment_unnamed_102 = fragment_unnamed_56.xxx * fragment_input_2;
				fragment_unnamed_56 = (_Metallic * (-0.039999999105930328369140625f)) + 0.039999999105930328369140625f;
				fragment_unnamed_547 = ((-_Metallic) * 0.959999978542327880859375f) + 0.959999978542327880859375f;
				fragment_unnamed_9 = (fragment_unnamed_9 * fragment_unnamed_19.xxx) + _WorldSpaceLightPos0.xyz;
				fragment_unnamed_19 = dot(fragment_unnamed_9, fragment_unnamed_9);
				fragment_unnamed_19 = max(fragment_unnamed_19, 0.001000000047497451305389404296875f);
				fragment_unnamed_19 = rsqrt(fragment_unnamed_19);
				fragment_unnamed_9 = fragment_unnamed_19.xxx * fragment_unnamed_9;
				fragment_unnamed_19 = dot(fragment_unnamed_102, fragment_unnamed_25);
				fragment_unnamed_25.x = dot(fragment_unnamed_102, _WorldSpaceLightPos0.xyz);
				fragment_unnamed_25.x = clamp(fragment_unnamed_25.x, 0.0f, 1.0f);
				fragment_unnamed_797 = dot(fragment_unnamed_102, fragment_unnamed_9);
				fragment_unnamed_797 = clamp(fragment_unnamed_797, 0.0f, 1.0f);
				fragment_unnamed_9.x = dot(_WorldSpaceLightPos0.xyz, fragment_unnamed_9);
				fragment_unnamed_9.x = clamp(fragment_unnamed_9.x, 0.0f, 1.0f);
				fragment_unnamed_812.x = fragment_unnamed_32.x * fragment_unnamed_32.x;
				fragment_unnamed_812.x = max(fragment_unnamed_812.x, 0.00200000009499490261077880859375f);
				fragment_unnamed_824 = (-fragment_unnamed_812.x) + 1.0f;
				fragment_unnamed_829 = (abs(fragment_unnamed_19) * fragment_unnamed_824) + fragment_unnamed_812.x;
				fragment_unnamed_824 = (fragment_unnamed_25.x * fragment_unnamed_824) + fragment_unnamed_812.x;
				fragment_unnamed_824 *= abs(fragment_unnamed_19);
				fragment_unnamed_824 = (fragment_unnamed_25.x * fragment_unnamed_829) + fragment_unnamed_824;
				fragment_unnamed_824 += 9.9999997473787516355514526367188e-06f;
				fragment_unnamed_824 = 0.5f / fragment_unnamed_824;
				fragment_unnamed_829 = fragment_unnamed_812.x * fragment_unnamed_812.x;
				fragment_unnamed_32.x = (fragment_unnamed_797 * fragment_unnamed_829) + (-fragment_unnamed_797);
				fragment_unnamed_797 = (fragment_unnamed_32.x * fragment_unnamed_797) + 1.0f;
				fragment_unnamed_829 *= 0.3183098733425140380859375f;
				fragment_unnamed_797 = (fragment_unnamed_797 * fragment_unnamed_797) + 1.0000000116860974230803549289703e-07f;
				fragment_unnamed_797 = fragment_unnamed_829 / fragment_unnamed_797;
				fragment_unnamed_824 *= fragment_unnamed_797;
				fragment_unnamed_824 *= 3.1415927410125732421875f;
				fragment_unnamed_824 = fragment_unnamed_25.x * fragment_unnamed_824;
				fragment_unnamed_824 = max(fragment_unnamed_824, 0.0f);
				fragment_unnamed_812.x = (fragment_unnamed_812.x * fragment_unnamed_812.x) + 1.0f;
				fragment_unnamed_812.x = 1.0f / fragment_unnamed_812.x;
				fragment_unnamed_25.x = dot(fragment_unnamed_56.xxx, fragment_unnamed_56.xxx);
				fragment_unnamed_916 = fragment_unnamed_25.x != 0.0f;
				fragment_unnamed_25.x = float(fragment_unnamed_916);
				fragment_unnamed_824 *= fragment_unnamed_25.x;
				fragment_unnamed_25.x = (-fragment_unnamed_547) + 1.0f;
				fragment_unnamed_25.x += _Smoothness;
				fragment_unnamed_25.x = clamp(fragment_unnamed_25.x, 0.0f, 1.0f);
				float3 fragment_unnamed_944 = fragment_unnamed_173.xyz * fragment_unnamed_824.xxx;
				fragment_unnamed_32.x = fragment_unnamed_944.x;
				fragment_unnamed_32.y = fragment_unnamed_944.y;
				fragment_unnamed_32.z = fragment_unnamed_944.z;
				fragment_unnamed_9.x = (-fragment_unnamed_9.x) + 1.0f;
				fragment_unnamed_824 = fragment_unnamed_9.x * fragment_unnamed_9.x;
				fragment_unnamed_824 *= fragment_unnamed_824;
				fragment_unnamed_9.x *= fragment_unnamed_824;
				fragment_unnamed_824 = (-fragment_unnamed_56) + 1.0f;
				fragment_unnamed_9.x = (fragment_unnamed_824 * fragment_unnamed_9.x) + fragment_unnamed_56;
				float3 fragment_unnamed_982 = fragment_unnamed_405 * fragment_unnamed_812.xxx;
				fragment_unnamed_173.x = fragment_unnamed_982.x;
				fragment_unnamed_173.y = fragment_unnamed_982.y;
				fragment_unnamed_173.z = fragment_unnamed_982.z;
				fragment_unnamed_812.x = (-abs(fragment_unnamed_19)) + 1.0f;
				fragment_unnamed_824 = fragment_unnamed_812.x * fragment_unnamed_812.x;
				fragment_unnamed_824 *= fragment_unnamed_824;
				fragment_unnamed_812.x *= fragment_unnamed_824;
				fragment_unnamed_824 = (-fragment_unnamed_56) + fragment_unnamed_25.x;
				fragment_unnamed_812.x = (fragment_unnamed_812.x * fragment_unnamed_824) + fragment_unnamed_56;
				fragment_unnamed_812 = fragment_unnamed_812.xxx * fragment_unnamed_173.xyz;
				fragment_unnamed_9 = (fragment_unnamed_32.xyz * fragment_unnamed_9.xxx) + fragment_unnamed_812;
				float3 fragment_unnamed_1035 = fragment_unnamed_9 + _EmissionColor.xyz;
				fragment_output_0.x = fragment_unnamed_1035.x;
				fragment_output_0.y = fragment_unnamed_1035.y;
				fragment_output_0.z = fragment_unnamed_1035.z;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				unity_ProbeVolumeWorldToObject__array[0] = float4(unity_ProbeVolumeWorldToObject[0][0], unity_ProbeVolumeWorldToObject[1][0], unity_ProbeVolumeWorldToObject[2][0], unity_ProbeVolumeWorldToObject[3][0]);
				unity_ProbeVolumeWorldToObject__array[1] = float4(unity_ProbeVolumeWorldToObject[0][1], unity_ProbeVolumeWorldToObject[1][1], unity_ProbeVolumeWorldToObject[2][1], unity_ProbeVolumeWorldToObject[3][1]);
				unity_ProbeVolumeWorldToObject__array[2] = float4(unity_ProbeVolumeWorldToObject[0][2], unity_ProbeVolumeWorldToObject[1][2], unity_ProbeVolumeWorldToObject[2][2], unity_ProbeVolumeWorldToObject[3][2]);
				unity_ProbeVolumeWorldToObject__array[3] = float4(unity_ProbeVolumeWorldToObject[0][3], unity_ProbeVolumeWorldToObject[1][3], unity_ProbeVolumeWorldToObject[2][3], unity_ProbeVolumeWorldToObject[3][3]);

				fragment_input_0 = stage_input.fragment_input_0;
				fragment_input_1 = stage_input.fragment_input_1;
				fragment_input_2 = stage_input.fragment_input_2;
				fragment_input_3 = stage_input.fragment_input_3;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				return stage_output;
			}

			#endif // defined(DIRECTIONAL) && defined(LIGHTPROBE_SH)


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
}
