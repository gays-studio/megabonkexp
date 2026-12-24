Shader "Custom/Outline Mask"
{
	Properties
	{
		[Enum(UnityEngine.Rendering.CompareFunction)] _ZTest ("ZTest", Float) = 0
	}
	SubShader
	{
		Tags { "QUEUE" = "Transparent+100" "RenderType" = "Transparent" }
		Pass
		{
			Name "Mask"
			Tags { "QUEUE" = "Transparent+100" "RenderType" = "Transparent" }
			ColorMask 0
			ZTest [_ZTest]
			ZWrite Off
			Cull Off
			Stencil
			{
				Ref 1
				Comp Always
				Pass Replace
				Fail Keep
				ZFail Keep
			}
			Fog
			{
				Mode Off
			}
			GpuProgramID 11839

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag
			#pragma shader_feature FOG_EXP
			#pragma shader_feature FOG_EXP2
			#pragma shader_feature FOG_LINEAR


			#if !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 gl_Position;
			static float4 vertex_output_0;
			static float4 vertex_input_0;
			static float3 vertex_input_1;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : COLOR0; // in_COLOR0
				float3 vertex_input_1 : POSITION0; // in_POSITION0
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_20;
			static float4 vertex_unnamed_58;

			void vert_main()
			{
				vertex_output_0 = vertex_input_0;
				vertex_output_0 = clamp(vertex_output_0, 0.0f.xxxx, 1.0f.xxxx);
				vertex_unnamed_20 = vertex_input_1.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_20 = (unity_ObjectToWorld__array[0] * vertex_input_1.xxxx) + vertex_unnamed_20;
				vertex_unnamed_20 = (unity_ObjectToWorld__array[2] * vertex_input_1.zzzz) + vertex_unnamed_20;
				vertex_unnamed_20 += unity_ObjectToWorld__array[3];
				vertex_unnamed_58 = vertex_unnamed_20.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_58 = (unity_MatrixVP__array[0] * vertex_unnamed_20.xxxx) + vertex_unnamed_58;
				vertex_unnamed_58 = (unity_MatrixVP__array[2] * vertex_unnamed_20.zzzz) + vertex_unnamed_58;
				gl_Position = (unity_MatrixVP__array[3] * vertex_unnamed_20.wwww) + vertex_unnamed_58;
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
				vertex_input_1 = stage_input.vertex_input_1;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				return stage_output;
			}


			static float4 fragment_output_0;
			static float4 fragment_input_0;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : COLOR0; // vs_COLOR0
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			void frag_main()
			{
				fragment_output_0 = fragment_input_0;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				fragment_input_0 = stage_input.fragment_input_0;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				return stage_output;
			}

			#endif // !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixV; // hlslcc_mtx4x4unity_MatrixV
			float4 unity_FogParams;
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixV__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 gl_Position;
			static float4 vertex_output_0;
			static float4 vertex_input_0;
			static float3 vertex_input_1;
			static float vertex_output_1;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : COLOR0; // in_COLOR0
				float3 vertex_input_1 : POSITION0; // in_POSITION0
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_20;
			static float4 vertex_unnamed_112;

			void vert_main()
			{
				vertex_output_0 = vertex_input_0;
				vertex_output_0 = clamp(vertex_output_0, 0.0f.xxxx, 1.0f.xxxx);
				float3 vertex_unnamed_37 = unity_ObjectToWorld__array[1].yyy * unity_MatrixV__array[1].xyz;
				vertex_unnamed_20.x = vertex_unnamed_37.x;
				vertex_unnamed_20.y = vertex_unnamed_37.y;
				vertex_unnamed_20.z = vertex_unnamed_37.z;
				float4 vertex_unnamed_56 = vertex_unnamed_20;
				float3 vertex_unnamed_58 = (unity_MatrixV__array[0].xyz * unity_ObjectToWorld__array[1].xxx) + vertex_unnamed_56.xyz;
				vertex_unnamed_20.x = vertex_unnamed_58.x;
				vertex_unnamed_20.y = vertex_unnamed_58.y;
				vertex_unnamed_20.z = vertex_unnamed_58.z;
				float4 vertex_unnamed_73 = vertex_unnamed_20;
				float3 vertex_unnamed_75 = (unity_MatrixV__array[2].xyz * unity_ObjectToWorld__array[1].zzz) + vertex_unnamed_73.xyz;
				vertex_unnamed_20.x = vertex_unnamed_75.x;
				vertex_unnamed_20.y = vertex_unnamed_75.y;
				vertex_unnamed_20.z = vertex_unnamed_75.z;
				float4 vertex_unnamed_90 = vertex_unnamed_20;
				float3 vertex_unnamed_92 = (unity_MatrixV__array[3].xyz * unity_ObjectToWorld__array[1].www) + vertex_unnamed_90.xyz;
				vertex_unnamed_20.x = vertex_unnamed_92.x;
				vertex_unnamed_20.y = vertex_unnamed_92.y;
				vertex_unnamed_20.z = vertex_unnamed_92.z;
				float4 vertex_unnamed_99 = vertex_unnamed_20;
				float3 vertex_unnamed_105 = vertex_unnamed_99.xyz * vertex_input_1.yyy;
				vertex_unnamed_20.x = vertex_unnamed_105.x;
				vertex_unnamed_20.y = vertex_unnamed_105.y;
				vertex_unnamed_20.z = vertex_unnamed_105.z;
				float3 vertex_unnamed_119 = unity_ObjectToWorld__array[0].yyy * unity_MatrixV__array[1].xyz;
				vertex_unnamed_112.x = vertex_unnamed_119.x;
				vertex_unnamed_112.y = vertex_unnamed_119.y;
				vertex_unnamed_112.z = vertex_unnamed_119.z;
				float4 vertex_unnamed_133 = vertex_unnamed_112;
				float3 vertex_unnamed_135 = (unity_MatrixV__array[0].xyz * unity_ObjectToWorld__array[0].xxx) + vertex_unnamed_133.xyz;
				vertex_unnamed_112.x = vertex_unnamed_135.x;
				vertex_unnamed_112.y = vertex_unnamed_135.y;
				vertex_unnamed_112.z = vertex_unnamed_135.z;
				float4 vertex_unnamed_149 = vertex_unnamed_112;
				float3 vertex_unnamed_151 = (unity_MatrixV__array[2].xyz * unity_ObjectToWorld__array[0].zzz) + vertex_unnamed_149.xyz;
				vertex_unnamed_112.x = vertex_unnamed_151.x;
				vertex_unnamed_112.y = vertex_unnamed_151.y;
				vertex_unnamed_112.z = vertex_unnamed_151.z;
				float4 vertex_unnamed_165 = vertex_unnamed_112;
				float3 vertex_unnamed_167 = (unity_MatrixV__array[3].xyz * unity_ObjectToWorld__array[0].www) + vertex_unnamed_165.xyz;
				vertex_unnamed_112.x = vertex_unnamed_167.x;
				vertex_unnamed_112.y = vertex_unnamed_167.y;
				vertex_unnamed_112.z = vertex_unnamed_167.z;
				float4 vertex_unnamed_179 = vertex_unnamed_20;
				float3 vertex_unnamed_181 = (vertex_unnamed_112.xyz * vertex_input_1.xxx) + vertex_unnamed_179.xyz;
				vertex_unnamed_20.x = vertex_unnamed_181.x;
				vertex_unnamed_20.y = vertex_unnamed_181.y;
				vertex_unnamed_20.z = vertex_unnamed_181.z;
				float3 vertex_unnamed_194 = unity_ObjectToWorld__array[2].yyy * unity_MatrixV__array[1].xyz;
				vertex_unnamed_112.x = vertex_unnamed_194.x;
				vertex_unnamed_112.y = vertex_unnamed_194.y;
				vertex_unnamed_112.z = vertex_unnamed_194.z;
				float4 vertex_unnamed_208 = vertex_unnamed_112;
				float3 vertex_unnamed_210 = (unity_MatrixV__array[0].xyz * unity_ObjectToWorld__array[2].xxx) + vertex_unnamed_208.xyz;
				vertex_unnamed_112.x = vertex_unnamed_210.x;
				vertex_unnamed_112.y = vertex_unnamed_210.y;
				vertex_unnamed_112.z = vertex_unnamed_210.z;
				float4 vertex_unnamed_224 = vertex_unnamed_112;
				float3 vertex_unnamed_226 = (unity_MatrixV__array[2].xyz * unity_ObjectToWorld__array[2].zzz) + vertex_unnamed_224.xyz;
				vertex_unnamed_112.x = vertex_unnamed_226.x;
				vertex_unnamed_112.y = vertex_unnamed_226.y;
				vertex_unnamed_112.z = vertex_unnamed_226.z;
				float4 vertex_unnamed_240 = vertex_unnamed_112;
				float3 vertex_unnamed_242 = (unity_MatrixV__array[3].xyz * unity_ObjectToWorld__array[2].www) + vertex_unnamed_240.xyz;
				vertex_unnamed_112.x = vertex_unnamed_242.x;
				vertex_unnamed_112.y = vertex_unnamed_242.y;
				vertex_unnamed_112.z = vertex_unnamed_242.z;
				float4 vertex_unnamed_254 = vertex_unnamed_20;
				float3 vertex_unnamed_256 = (vertex_unnamed_112.xyz * vertex_input_1.zzz) + vertex_unnamed_254.xyz;
				vertex_unnamed_20.x = vertex_unnamed_256.x;
				vertex_unnamed_20.y = vertex_unnamed_256.y;
				vertex_unnamed_20.z = vertex_unnamed_256.z;
				float3 vertex_unnamed_269 = unity_ObjectToWorld__array[3].yyy * unity_MatrixV__array[1].xyz;
				vertex_unnamed_112.x = vertex_unnamed_269.x;
				vertex_unnamed_112.y = vertex_unnamed_269.y;
				vertex_unnamed_112.z = vertex_unnamed_269.z;
				float4 vertex_unnamed_283 = vertex_unnamed_112;
				float3 vertex_unnamed_285 = (unity_MatrixV__array[0].xyz * unity_ObjectToWorld__array[3].xxx) + vertex_unnamed_283.xyz;
				vertex_unnamed_112.x = vertex_unnamed_285.x;
				vertex_unnamed_112.y = vertex_unnamed_285.y;
				vertex_unnamed_112.z = vertex_unnamed_285.z;
				float4 vertex_unnamed_299 = vertex_unnamed_112;
				float3 vertex_unnamed_301 = (unity_MatrixV__array[2].xyz * unity_ObjectToWorld__array[3].zzz) + vertex_unnamed_299.xyz;
				vertex_unnamed_112.x = vertex_unnamed_301.x;
				vertex_unnamed_112.y = vertex_unnamed_301.y;
				vertex_unnamed_112.z = vertex_unnamed_301.z;
				float4 vertex_unnamed_315 = vertex_unnamed_112;
				float3 vertex_unnamed_317 = (unity_MatrixV__array[3].xyz * unity_ObjectToWorld__array[3].www) + vertex_unnamed_315.xyz;
				vertex_unnamed_112.x = vertex_unnamed_317.x;
				vertex_unnamed_112.y = vertex_unnamed_317.y;
				vertex_unnamed_112.z = vertex_unnamed_317.z;
				float4 vertex_unnamed_324 = vertex_unnamed_20;
				float3 vertex_unnamed_328 = vertex_unnamed_324.xyz + vertex_unnamed_112.xyz;
				vertex_unnamed_20.x = vertex_unnamed_328.x;
				vertex_unnamed_20.y = vertex_unnamed_328.y;
				vertex_unnamed_20.z = vertex_unnamed_328.z;
				vertex_unnamed_20.x = dot(vertex_unnamed_20.xyz, vertex_unnamed_20.xyz);
				vertex_unnamed_20.x = sqrt(vertex_unnamed_20.x);
				vertex_output_1 = (vertex_unnamed_20.x * unity_FogParams.z) + unity_FogParams.w;
				vertex_output_1 = clamp(vertex_output_1, 0.0f, 1.0f);
				vertex_unnamed_20 = vertex_input_1.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_20 = (unity_ObjectToWorld__array[0] * vertex_input_1.xxxx) + vertex_unnamed_20;
				vertex_unnamed_20 = (unity_ObjectToWorld__array[2] * vertex_input_1.zzzz) + vertex_unnamed_20;
				vertex_unnamed_20 += unity_ObjectToWorld__array[3];
				vertex_unnamed_112 = vertex_unnamed_20.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_112 = (unity_MatrixVP__array[0] * vertex_unnamed_20.xxxx) + vertex_unnamed_112;
				vertex_unnamed_112 = (unity_MatrixVP__array[2] * vertex_unnamed_20.zzzz) + vertex_unnamed_112;
				gl_Position = (unity_MatrixVP__array[3] * vertex_unnamed_20.wwww) + vertex_unnamed_112;
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				unity_ObjectToWorld__array[0] = float4(unity_ObjectToWorld[0][0], unity_ObjectToWorld[1][0], unity_ObjectToWorld[2][0], unity_ObjectToWorld[3][0]);
				unity_ObjectToWorld__array[1] = float4(unity_ObjectToWorld[0][1], unity_ObjectToWorld[1][1], unity_ObjectToWorld[2][1], unity_ObjectToWorld[3][1]);
				unity_ObjectToWorld__array[2] = float4(unity_ObjectToWorld[0][2], unity_ObjectToWorld[1][2], unity_ObjectToWorld[2][2], unity_ObjectToWorld[3][2]);
				unity_ObjectToWorld__array[3] = float4(unity_ObjectToWorld[0][3], unity_ObjectToWorld[1][3], unity_ObjectToWorld[2][3], unity_ObjectToWorld[3][3]);

				unity_MatrixV__array[0] = float4(unity_MatrixV[0][0], unity_MatrixV[1][0], unity_MatrixV[2][0], unity_MatrixV[3][0]);
				unity_MatrixV__array[1] = float4(unity_MatrixV[0][1], unity_MatrixV[1][1], unity_MatrixV[2][1], unity_MatrixV[3][1]);
				unity_MatrixV__array[2] = float4(unity_MatrixV[0][2], unity_MatrixV[1][2], unity_MatrixV[2][2], unity_MatrixV[3][2]);
				unity_MatrixV__array[3] = float4(unity_MatrixV[0][3], unity_MatrixV[1][3], unity_MatrixV[2][3], unity_MatrixV[3][3]);

				unity_MatrixVP__array[0] = float4(unity_MatrixVP[0][0], unity_MatrixVP[1][0], unity_MatrixVP[2][0], unity_MatrixVP[3][0]);
				unity_MatrixVP__array[1] = float4(unity_MatrixVP[0][1], unity_MatrixVP[1][1], unity_MatrixVP[2][1], unity_MatrixVP[3][1]);
				unity_MatrixVP__array[2] = float4(unity_MatrixVP[0][2], unity_MatrixVP[1][2], unity_MatrixVP[2][2], unity_MatrixVP[3][2]);
				unity_MatrixVP__array[3] = float4(unity_MatrixVP[0][3], unity_MatrixVP[1][3], unity_MatrixVP[2][3], unity_MatrixVP[3][3]);

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				return stage_output;
			}


			float4 unity_FogColor;

			static float4 fragment_input_0;
			static float4 fragment_output_0;
			static float fragment_input_1;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : COLOR0; // vs_COLOR0
				float fragment_input_1 : TEXCOORD0; // vs_TEXCOORD0
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;

			void frag_main()
			{
				fragment_unnamed_9 = fragment_input_0.xyz + (-unity_FogColor.xyz);
				float3 fragment_unnamed_31 = (fragment_input_1.xxx * fragment_unnamed_9) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_31.x;
				fragment_output_0.y = fragment_unnamed_31.y;
				fragment_output_0.z = fragment_unnamed_31.z;
				fragment_output_0.w = fragment_input_0.w;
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

			#endif // defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(FOG_EXP) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixV; // hlslcc_mtx4x4unity_MatrixV
			float4 unity_FogParams;
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixV__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 gl_Position;
			static float4 vertex_output_0;
			static float4 vertex_input_0;
			static float3 vertex_input_1;
			static float vertex_output_1;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : COLOR0; // in_COLOR0
				float3 vertex_input_1 : POSITION0; // in_POSITION0
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_20;
			static float4 vertex_unnamed_112;

			void vert_main()
			{
				vertex_output_0 = vertex_input_0;
				vertex_output_0 = clamp(vertex_output_0, 0.0f.xxxx, 1.0f.xxxx);
				float3 vertex_unnamed_37 = unity_ObjectToWorld__array[1].yyy * unity_MatrixV__array[1].xyz;
				vertex_unnamed_20.x = vertex_unnamed_37.x;
				vertex_unnamed_20.y = vertex_unnamed_37.y;
				vertex_unnamed_20.z = vertex_unnamed_37.z;
				float4 vertex_unnamed_56 = vertex_unnamed_20;
				float3 vertex_unnamed_58 = (unity_MatrixV__array[0].xyz * unity_ObjectToWorld__array[1].xxx) + vertex_unnamed_56.xyz;
				vertex_unnamed_20.x = vertex_unnamed_58.x;
				vertex_unnamed_20.y = vertex_unnamed_58.y;
				vertex_unnamed_20.z = vertex_unnamed_58.z;
				float4 vertex_unnamed_73 = vertex_unnamed_20;
				float3 vertex_unnamed_75 = (unity_MatrixV__array[2].xyz * unity_ObjectToWorld__array[1].zzz) + vertex_unnamed_73.xyz;
				vertex_unnamed_20.x = vertex_unnamed_75.x;
				vertex_unnamed_20.y = vertex_unnamed_75.y;
				vertex_unnamed_20.z = vertex_unnamed_75.z;
				float4 vertex_unnamed_90 = vertex_unnamed_20;
				float3 vertex_unnamed_92 = (unity_MatrixV__array[3].xyz * unity_ObjectToWorld__array[1].www) + vertex_unnamed_90.xyz;
				vertex_unnamed_20.x = vertex_unnamed_92.x;
				vertex_unnamed_20.y = vertex_unnamed_92.y;
				vertex_unnamed_20.z = vertex_unnamed_92.z;
				float4 vertex_unnamed_99 = vertex_unnamed_20;
				float3 vertex_unnamed_105 = vertex_unnamed_99.xyz * vertex_input_1.yyy;
				vertex_unnamed_20.x = vertex_unnamed_105.x;
				vertex_unnamed_20.y = vertex_unnamed_105.y;
				vertex_unnamed_20.z = vertex_unnamed_105.z;
				float3 vertex_unnamed_119 = unity_ObjectToWorld__array[0].yyy * unity_MatrixV__array[1].xyz;
				vertex_unnamed_112.x = vertex_unnamed_119.x;
				vertex_unnamed_112.y = vertex_unnamed_119.y;
				vertex_unnamed_112.z = vertex_unnamed_119.z;
				float4 vertex_unnamed_133 = vertex_unnamed_112;
				float3 vertex_unnamed_135 = (unity_MatrixV__array[0].xyz * unity_ObjectToWorld__array[0].xxx) + vertex_unnamed_133.xyz;
				vertex_unnamed_112.x = vertex_unnamed_135.x;
				vertex_unnamed_112.y = vertex_unnamed_135.y;
				vertex_unnamed_112.z = vertex_unnamed_135.z;
				float4 vertex_unnamed_149 = vertex_unnamed_112;
				float3 vertex_unnamed_151 = (unity_MatrixV__array[2].xyz * unity_ObjectToWorld__array[0].zzz) + vertex_unnamed_149.xyz;
				vertex_unnamed_112.x = vertex_unnamed_151.x;
				vertex_unnamed_112.y = vertex_unnamed_151.y;
				vertex_unnamed_112.z = vertex_unnamed_151.z;
				float4 vertex_unnamed_165 = vertex_unnamed_112;
				float3 vertex_unnamed_167 = (unity_MatrixV__array[3].xyz * unity_ObjectToWorld__array[0].www) + vertex_unnamed_165.xyz;
				vertex_unnamed_112.x = vertex_unnamed_167.x;
				vertex_unnamed_112.y = vertex_unnamed_167.y;
				vertex_unnamed_112.z = vertex_unnamed_167.z;
				float4 vertex_unnamed_179 = vertex_unnamed_20;
				float3 vertex_unnamed_181 = (vertex_unnamed_112.xyz * vertex_input_1.xxx) + vertex_unnamed_179.xyz;
				vertex_unnamed_20.x = vertex_unnamed_181.x;
				vertex_unnamed_20.y = vertex_unnamed_181.y;
				vertex_unnamed_20.z = vertex_unnamed_181.z;
				float3 vertex_unnamed_194 = unity_ObjectToWorld__array[2].yyy * unity_MatrixV__array[1].xyz;
				vertex_unnamed_112.x = vertex_unnamed_194.x;
				vertex_unnamed_112.y = vertex_unnamed_194.y;
				vertex_unnamed_112.z = vertex_unnamed_194.z;
				float4 vertex_unnamed_208 = vertex_unnamed_112;
				float3 vertex_unnamed_210 = (unity_MatrixV__array[0].xyz * unity_ObjectToWorld__array[2].xxx) + vertex_unnamed_208.xyz;
				vertex_unnamed_112.x = vertex_unnamed_210.x;
				vertex_unnamed_112.y = vertex_unnamed_210.y;
				vertex_unnamed_112.z = vertex_unnamed_210.z;
				float4 vertex_unnamed_224 = vertex_unnamed_112;
				float3 vertex_unnamed_226 = (unity_MatrixV__array[2].xyz * unity_ObjectToWorld__array[2].zzz) + vertex_unnamed_224.xyz;
				vertex_unnamed_112.x = vertex_unnamed_226.x;
				vertex_unnamed_112.y = vertex_unnamed_226.y;
				vertex_unnamed_112.z = vertex_unnamed_226.z;
				float4 vertex_unnamed_240 = vertex_unnamed_112;
				float3 vertex_unnamed_242 = (unity_MatrixV__array[3].xyz * unity_ObjectToWorld__array[2].www) + vertex_unnamed_240.xyz;
				vertex_unnamed_112.x = vertex_unnamed_242.x;
				vertex_unnamed_112.y = vertex_unnamed_242.y;
				vertex_unnamed_112.z = vertex_unnamed_242.z;
				float4 vertex_unnamed_254 = vertex_unnamed_20;
				float3 vertex_unnamed_256 = (vertex_unnamed_112.xyz * vertex_input_1.zzz) + vertex_unnamed_254.xyz;
				vertex_unnamed_20.x = vertex_unnamed_256.x;
				vertex_unnamed_20.y = vertex_unnamed_256.y;
				vertex_unnamed_20.z = vertex_unnamed_256.z;
				float3 vertex_unnamed_269 = unity_ObjectToWorld__array[3].yyy * unity_MatrixV__array[1].xyz;
				vertex_unnamed_112.x = vertex_unnamed_269.x;
				vertex_unnamed_112.y = vertex_unnamed_269.y;
				vertex_unnamed_112.z = vertex_unnamed_269.z;
				float4 vertex_unnamed_283 = vertex_unnamed_112;
				float3 vertex_unnamed_285 = (unity_MatrixV__array[0].xyz * unity_ObjectToWorld__array[3].xxx) + vertex_unnamed_283.xyz;
				vertex_unnamed_112.x = vertex_unnamed_285.x;
				vertex_unnamed_112.y = vertex_unnamed_285.y;
				vertex_unnamed_112.z = vertex_unnamed_285.z;
				float4 vertex_unnamed_299 = vertex_unnamed_112;
				float3 vertex_unnamed_301 = (unity_MatrixV__array[2].xyz * unity_ObjectToWorld__array[3].zzz) + vertex_unnamed_299.xyz;
				vertex_unnamed_112.x = vertex_unnamed_301.x;
				vertex_unnamed_112.y = vertex_unnamed_301.y;
				vertex_unnamed_112.z = vertex_unnamed_301.z;
				float4 vertex_unnamed_315 = vertex_unnamed_112;
				float3 vertex_unnamed_317 = (unity_MatrixV__array[3].xyz * unity_ObjectToWorld__array[3].www) + vertex_unnamed_315.xyz;
				vertex_unnamed_112.x = vertex_unnamed_317.x;
				vertex_unnamed_112.y = vertex_unnamed_317.y;
				vertex_unnamed_112.z = vertex_unnamed_317.z;
				float4 vertex_unnamed_324 = vertex_unnamed_20;
				float3 vertex_unnamed_328 = vertex_unnamed_324.xyz + vertex_unnamed_112.xyz;
				vertex_unnamed_20.x = vertex_unnamed_328.x;
				vertex_unnamed_20.y = vertex_unnamed_328.y;
				vertex_unnamed_20.z = vertex_unnamed_328.z;
				vertex_unnamed_20.x = dot(vertex_unnamed_20.xyz, vertex_unnamed_20.xyz);
				vertex_unnamed_20.x = sqrt(vertex_unnamed_20.x);
				vertex_unnamed_20.x *= unity_FogParams.y;
				vertex_unnamed_20.x = exp2(-vertex_unnamed_20.x);
				vertex_output_1 = min(vertex_unnamed_20.x, 1.0f);
				vertex_unnamed_20 = vertex_input_1.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_20 = (unity_ObjectToWorld__array[0] * vertex_input_1.xxxx) + vertex_unnamed_20;
				vertex_unnamed_20 = (unity_ObjectToWorld__array[2] * vertex_input_1.zzzz) + vertex_unnamed_20;
				vertex_unnamed_20 += unity_ObjectToWorld__array[3];
				vertex_unnamed_112 = vertex_unnamed_20.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_112 = (unity_MatrixVP__array[0] * vertex_unnamed_20.xxxx) + vertex_unnamed_112;
				vertex_unnamed_112 = (unity_MatrixVP__array[2] * vertex_unnamed_20.zzzz) + vertex_unnamed_112;
				gl_Position = (unity_MatrixVP__array[3] * vertex_unnamed_20.wwww) + vertex_unnamed_112;
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				unity_ObjectToWorld__array[0] = float4(unity_ObjectToWorld[0][0], unity_ObjectToWorld[1][0], unity_ObjectToWorld[2][0], unity_ObjectToWorld[3][0]);
				unity_ObjectToWorld__array[1] = float4(unity_ObjectToWorld[0][1], unity_ObjectToWorld[1][1], unity_ObjectToWorld[2][1], unity_ObjectToWorld[3][1]);
				unity_ObjectToWorld__array[2] = float4(unity_ObjectToWorld[0][2], unity_ObjectToWorld[1][2], unity_ObjectToWorld[2][2], unity_ObjectToWorld[3][2]);
				unity_ObjectToWorld__array[3] = float4(unity_ObjectToWorld[0][3], unity_ObjectToWorld[1][3], unity_ObjectToWorld[2][3], unity_ObjectToWorld[3][3]);

				unity_MatrixV__array[0] = float4(unity_MatrixV[0][0], unity_MatrixV[1][0], unity_MatrixV[2][0], unity_MatrixV[3][0]);
				unity_MatrixV__array[1] = float4(unity_MatrixV[0][1], unity_MatrixV[1][1], unity_MatrixV[2][1], unity_MatrixV[3][1]);
				unity_MatrixV__array[2] = float4(unity_MatrixV[0][2], unity_MatrixV[1][2], unity_MatrixV[2][2], unity_MatrixV[3][2]);
				unity_MatrixV__array[3] = float4(unity_MatrixV[0][3], unity_MatrixV[1][3], unity_MatrixV[2][3], unity_MatrixV[3][3]);

				unity_MatrixVP__array[0] = float4(unity_MatrixVP[0][0], unity_MatrixVP[1][0], unity_MatrixVP[2][0], unity_MatrixVP[3][0]);
				unity_MatrixVP__array[1] = float4(unity_MatrixVP[0][1], unity_MatrixVP[1][1], unity_MatrixVP[2][1], unity_MatrixVP[3][1]);
				unity_MatrixVP__array[2] = float4(unity_MatrixVP[0][2], unity_MatrixVP[1][2], unity_MatrixVP[2][2], unity_MatrixVP[3][2]);
				unity_MatrixVP__array[3] = float4(unity_MatrixVP[0][3], unity_MatrixVP[1][3], unity_MatrixVP[2][3], unity_MatrixVP[3][3]);

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				return stage_output;
			}


			float4 unity_FogColor;

			static float4 fragment_input_0;
			static float4 fragment_output_0;
			static float fragment_input_1;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : COLOR0; // vs_COLOR0
				float fragment_input_1 : TEXCOORD0; // vs_TEXCOORD0
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;

			void frag_main()
			{
				fragment_unnamed_9 = fragment_input_0.xyz + (-unity_FogColor.xyz);
				float3 fragment_unnamed_31 = (fragment_input_1.xxx * fragment_unnamed_9) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_31.x;
				fragment_output_0.y = fragment_unnamed_31.y;
				fragment_output_0.z = fragment_unnamed_31.z;
				fragment_output_0.w = fragment_input_0.w;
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

			#endif // defined(FOG_EXP) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)


			#if defined(FOG_EXP2) && !defined(FOG_LINEAR) && !defined(FOG_EXP)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixV; // hlslcc_mtx4x4unity_MatrixV
			float4 unity_FogParams;
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixV__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 gl_Position;
			static float4 vertex_output_0;
			static float4 vertex_input_0;
			static float3 vertex_input_1;
			static float vertex_output_1;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : COLOR0; // in_COLOR0
				float3 vertex_input_1 : POSITION0; // in_POSITION0
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_20;
			static float4 vertex_unnamed_112;

			void vert_main()
			{
				vertex_output_0 = vertex_input_0;
				vertex_output_0 = clamp(vertex_output_0, 0.0f.xxxx, 1.0f.xxxx);
				float3 vertex_unnamed_37 = unity_ObjectToWorld__array[1].yyy * unity_MatrixV__array[1].xyz;
				vertex_unnamed_20.x = vertex_unnamed_37.x;
				vertex_unnamed_20.y = vertex_unnamed_37.y;
				vertex_unnamed_20.z = vertex_unnamed_37.z;
				float4 vertex_unnamed_56 = vertex_unnamed_20;
				float3 vertex_unnamed_58 = (unity_MatrixV__array[0].xyz * unity_ObjectToWorld__array[1].xxx) + vertex_unnamed_56.xyz;
				vertex_unnamed_20.x = vertex_unnamed_58.x;
				vertex_unnamed_20.y = vertex_unnamed_58.y;
				vertex_unnamed_20.z = vertex_unnamed_58.z;
				float4 vertex_unnamed_73 = vertex_unnamed_20;
				float3 vertex_unnamed_75 = (unity_MatrixV__array[2].xyz * unity_ObjectToWorld__array[1].zzz) + vertex_unnamed_73.xyz;
				vertex_unnamed_20.x = vertex_unnamed_75.x;
				vertex_unnamed_20.y = vertex_unnamed_75.y;
				vertex_unnamed_20.z = vertex_unnamed_75.z;
				float4 vertex_unnamed_90 = vertex_unnamed_20;
				float3 vertex_unnamed_92 = (unity_MatrixV__array[3].xyz * unity_ObjectToWorld__array[1].www) + vertex_unnamed_90.xyz;
				vertex_unnamed_20.x = vertex_unnamed_92.x;
				vertex_unnamed_20.y = vertex_unnamed_92.y;
				vertex_unnamed_20.z = vertex_unnamed_92.z;
				float4 vertex_unnamed_99 = vertex_unnamed_20;
				float3 vertex_unnamed_105 = vertex_unnamed_99.xyz * vertex_input_1.yyy;
				vertex_unnamed_20.x = vertex_unnamed_105.x;
				vertex_unnamed_20.y = vertex_unnamed_105.y;
				vertex_unnamed_20.z = vertex_unnamed_105.z;
				float3 vertex_unnamed_119 = unity_ObjectToWorld__array[0].yyy * unity_MatrixV__array[1].xyz;
				vertex_unnamed_112.x = vertex_unnamed_119.x;
				vertex_unnamed_112.y = vertex_unnamed_119.y;
				vertex_unnamed_112.z = vertex_unnamed_119.z;
				float4 vertex_unnamed_133 = vertex_unnamed_112;
				float3 vertex_unnamed_135 = (unity_MatrixV__array[0].xyz * unity_ObjectToWorld__array[0].xxx) + vertex_unnamed_133.xyz;
				vertex_unnamed_112.x = vertex_unnamed_135.x;
				vertex_unnamed_112.y = vertex_unnamed_135.y;
				vertex_unnamed_112.z = vertex_unnamed_135.z;
				float4 vertex_unnamed_149 = vertex_unnamed_112;
				float3 vertex_unnamed_151 = (unity_MatrixV__array[2].xyz * unity_ObjectToWorld__array[0].zzz) + vertex_unnamed_149.xyz;
				vertex_unnamed_112.x = vertex_unnamed_151.x;
				vertex_unnamed_112.y = vertex_unnamed_151.y;
				vertex_unnamed_112.z = vertex_unnamed_151.z;
				float4 vertex_unnamed_165 = vertex_unnamed_112;
				float3 vertex_unnamed_167 = (unity_MatrixV__array[3].xyz * unity_ObjectToWorld__array[0].www) + vertex_unnamed_165.xyz;
				vertex_unnamed_112.x = vertex_unnamed_167.x;
				vertex_unnamed_112.y = vertex_unnamed_167.y;
				vertex_unnamed_112.z = vertex_unnamed_167.z;
				float4 vertex_unnamed_179 = vertex_unnamed_20;
				float3 vertex_unnamed_181 = (vertex_unnamed_112.xyz * vertex_input_1.xxx) + vertex_unnamed_179.xyz;
				vertex_unnamed_20.x = vertex_unnamed_181.x;
				vertex_unnamed_20.y = vertex_unnamed_181.y;
				vertex_unnamed_20.z = vertex_unnamed_181.z;
				float3 vertex_unnamed_194 = unity_ObjectToWorld__array[2].yyy * unity_MatrixV__array[1].xyz;
				vertex_unnamed_112.x = vertex_unnamed_194.x;
				vertex_unnamed_112.y = vertex_unnamed_194.y;
				vertex_unnamed_112.z = vertex_unnamed_194.z;
				float4 vertex_unnamed_208 = vertex_unnamed_112;
				float3 vertex_unnamed_210 = (unity_MatrixV__array[0].xyz * unity_ObjectToWorld__array[2].xxx) + vertex_unnamed_208.xyz;
				vertex_unnamed_112.x = vertex_unnamed_210.x;
				vertex_unnamed_112.y = vertex_unnamed_210.y;
				vertex_unnamed_112.z = vertex_unnamed_210.z;
				float4 vertex_unnamed_224 = vertex_unnamed_112;
				float3 vertex_unnamed_226 = (unity_MatrixV__array[2].xyz * unity_ObjectToWorld__array[2].zzz) + vertex_unnamed_224.xyz;
				vertex_unnamed_112.x = vertex_unnamed_226.x;
				vertex_unnamed_112.y = vertex_unnamed_226.y;
				vertex_unnamed_112.z = vertex_unnamed_226.z;
				float4 vertex_unnamed_240 = vertex_unnamed_112;
				float3 vertex_unnamed_242 = (unity_MatrixV__array[3].xyz * unity_ObjectToWorld__array[2].www) + vertex_unnamed_240.xyz;
				vertex_unnamed_112.x = vertex_unnamed_242.x;
				vertex_unnamed_112.y = vertex_unnamed_242.y;
				vertex_unnamed_112.z = vertex_unnamed_242.z;
				float4 vertex_unnamed_254 = vertex_unnamed_20;
				float3 vertex_unnamed_256 = (vertex_unnamed_112.xyz * vertex_input_1.zzz) + vertex_unnamed_254.xyz;
				vertex_unnamed_20.x = vertex_unnamed_256.x;
				vertex_unnamed_20.y = vertex_unnamed_256.y;
				vertex_unnamed_20.z = vertex_unnamed_256.z;
				float3 vertex_unnamed_269 = unity_ObjectToWorld__array[3].yyy * unity_MatrixV__array[1].xyz;
				vertex_unnamed_112.x = vertex_unnamed_269.x;
				vertex_unnamed_112.y = vertex_unnamed_269.y;
				vertex_unnamed_112.z = vertex_unnamed_269.z;
				float4 vertex_unnamed_283 = vertex_unnamed_112;
				float3 vertex_unnamed_285 = (unity_MatrixV__array[0].xyz * unity_ObjectToWorld__array[3].xxx) + vertex_unnamed_283.xyz;
				vertex_unnamed_112.x = vertex_unnamed_285.x;
				vertex_unnamed_112.y = vertex_unnamed_285.y;
				vertex_unnamed_112.z = vertex_unnamed_285.z;
				float4 vertex_unnamed_299 = vertex_unnamed_112;
				float3 vertex_unnamed_301 = (unity_MatrixV__array[2].xyz * unity_ObjectToWorld__array[3].zzz) + vertex_unnamed_299.xyz;
				vertex_unnamed_112.x = vertex_unnamed_301.x;
				vertex_unnamed_112.y = vertex_unnamed_301.y;
				vertex_unnamed_112.z = vertex_unnamed_301.z;
				float4 vertex_unnamed_315 = vertex_unnamed_112;
				float3 vertex_unnamed_317 = (unity_MatrixV__array[3].xyz * unity_ObjectToWorld__array[3].www) + vertex_unnamed_315.xyz;
				vertex_unnamed_112.x = vertex_unnamed_317.x;
				vertex_unnamed_112.y = vertex_unnamed_317.y;
				vertex_unnamed_112.z = vertex_unnamed_317.z;
				float4 vertex_unnamed_324 = vertex_unnamed_20;
				float3 vertex_unnamed_328 = vertex_unnamed_324.xyz + vertex_unnamed_112.xyz;
				vertex_unnamed_20.x = vertex_unnamed_328.x;
				vertex_unnamed_20.y = vertex_unnamed_328.y;
				vertex_unnamed_20.z = vertex_unnamed_328.z;
				vertex_unnamed_20.x = dot(vertex_unnamed_20.xyz, vertex_unnamed_20.xyz);
				vertex_unnamed_20.x = sqrt(vertex_unnamed_20.x);
				vertex_unnamed_20.x *= unity_FogParams.x;
				vertex_unnamed_20.x *= (-vertex_unnamed_20.x);
				vertex_output_1 = exp2(vertex_unnamed_20.x);
				vertex_unnamed_20 = vertex_input_1.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_20 = (unity_ObjectToWorld__array[0] * vertex_input_1.xxxx) + vertex_unnamed_20;
				vertex_unnamed_20 = (unity_ObjectToWorld__array[2] * vertex_input_1.zzzz) + vertex_unnamed_20;
				vertex_unnamed_20 += unity_ObjectToWorld__array[3];
				vertex_unnamed_112 = vertex_unnamed_20.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_112 = (unity_MatrixVP__array[0] * vertex_unnamed_20.xxxx) + vertex_unnamed_112;
				vertex_unnamed_112 = (unity_MatrixVP__array[2] * vertex_unnamed_20.zzzz) + vertex_unnamed_112;
				gl_Position = (unity_MatrixVP__array[3] * vertex_unnamed_20.wwww) + vertex_unnamed_112;
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				unity_ObjectToWorld__array[0] = float4(unity_ObjectToWorld[0][0], unity_ObjectToWorld[1][0], unity_ObjectToWorld[2][0], unity_ObjectToWorld[3][0]);
				unity_ObjectToWorld__array[1] = float4(unity_ObjectToWorld[0][1], unity_ObjectToWorld[1][1], unity_ObjectToWorld[2][1], unity_ObjectToWorld[3][1]);
				unity_ObjectToWorld__array[2] = float4(unity_ObjectToWorld[0][2], unity_ObjectToWorld[1][2], unity_ObjectToWorld[2][2], unity_ObjectToWorld[3][2]);
				unity_ObjectToWorld__array[3] = float4(unity_ObjectToWorld[0][3], unity_ObjectToWorld[1][3], unity_ObjectToWorld[2][3], unity_ObjectToWorld[3][3]);

				unity_MatrixV__array[0] = float4(unity_MatrixV[0][0], unity_MatrixV[1][0], unity_MatrixV[2][0], unity_MatrixV[3][0]);
				unity_MatrixV__array[1] = float4(unity_MatrixV[0][1], unity_MatrixV[1][1], unity_MatrixV[2][1], unity_MatrixV[3][1]);
				unity_MatrixV__array[2] = float4(unity_MatrixV[0][2], unity_MatrixV[1][2], unity_MatrixV[2][2], unity_MatrixV[3][2]);
				unity_MatrixV__array[3] = float4(unity_MatrixV[0][3], unity_MatrixV[1][3], unity_MatrixV[2][3], unity_MatrixV[3][3]);

				unity_MatrixVP__array[0] = float4(unity_MatrixVP[0][0], unity_MatrixVP[1][0], unity_MatrixVP[2][0], unity_MatrixVP[3][0]);
				unity_MatrixVP__array[1] = float4(unity_MatrixVP[0][1], unity_MatrixVP[1][1], unity_MatrixVP[2][1], unity_MatrixVP[3][1]);
				unity_MatrixVP__array[2] = float4(unity_MatrixVP[0][2], unity_MatrixVP[1][2], unity_MatrixVP[2][2], unity_MatrixVP[3][2]);
				unity_MatrixVP__array[3] = float4(unity_MatrixVP[0][3], unity_MatrixVP[1][3], unity_MatrixVP[2][3], unity_MatrixVP[3][3]);

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				return stage_output;
			}


			float4 unity_FogColor;

			static float4 fragment_input_0;
			static float4 fragment_output_0;
			static float fragment_input_1;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : COLOR0; // vs_COLOR0
				float fragment_input_1 : TEXCOORD0; // vs_TEXCOORD0
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;

			void frag_main()
			{
				fragment_unnamed_9 = fragment_input_0.xyz + (-unity_FogColor.xyz);
				float3 fragment_unnamed_31 = (fragment_input_1.xxx * fragment_unnamed_9) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_31.x;
				fragment_output_0.y = fragment_unnamed_31.y;
				fragment_output_0.z = fragment_unnamed_31.z;
				fragment_output_0.w = fragment_input_0.w;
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

			#endif // defined(FOG_EXP2) && !defined(FOG_LINEAR) && !defined(FOG_EXP)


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
