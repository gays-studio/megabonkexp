Shader "Projector/Multiply"
{
	Properties
	{
		_ShadowTex ("Cookie", 2D) = "gray" {}
		_FalloffTex ("FallOff", 2D) = "white" {}
	}
	SubShader
	{
		Tags { "QUEUE" = "Transparent" }
		Pass
		{
			Tags { "QUEUE" = "Transparent" }
			Blend DstColor Zero
			ColorMask RGB
			ZWrite Off
			Offset -1, -1
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 62453

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag
			#pragma shader_feature FOG_EXP
			#pragma shader_feature FOG_EXP2
			#pragma shader_feature FOG_LINEAR


			#if !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_Projector; // hlslcc_mtx4x4unity_Projector
			float4x4 unity_ProjectorClip; // hlslcc_mtx4x4unity_ProjectorClip
			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP

			static float4 unity_Projector__array[4];
			static float4 unity_ProjectorClip__array[4];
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
				float4 vertex_output_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_103;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_Projector__array[1];
				vertex_unnamed_9 = (unity_Projector__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_Projector__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_output_0 = (unity_Projector__array[3] * vertex_input_0.wwww) + vertex_unnamed_9;
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ProjectorClip__array[1];
				vertex_unnamed_9 = (unity_ProjectorClip__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ProjectorClip__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_output_1 = (unity_ProjectorClip__array[3] * vertex_input_0.wwww) + vertex_unnamed_9;
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 += unity_ObjectToWorld__array[3];
				vertex_unnamed_103 = vertex_unnamed_9.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_103 = (unity_MatrixVP__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_103;
				vertex_unnamed_103 = (unity_MatrixVP__array[2] * vertex_unnamed_9.zzzz) + vertex_unnamed_103;
				gl_Position = (unity_MatrixVP__array[3] * vertex_unnamed_9.wwww) + vertex_unnamed_103;
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				unity_Projector__array[0] = float4(unity_Projector[0][0], unity_Projector[1][0], unity_Projector[2][0], unity_Projector[3][0]);
				unity_Projector__array[1] = float4(unity_Projector[0][1], unity_Projector[1][1], unity_Projector[2][1], unity_Projector[3][1]);
				unity_Projector__array[2] = float4(unity_Projector[0][2], unity_Projector[1][2], unity_Projector[2][2], unity_Projector[3][2]);
				unity_Projector__array[3] = float4(unity_Projector[0][3], unity_Projector[1][3], unity_Projector[2][3], unity_Projector[3][3]);

				unity_ProjectorClip__array[0] = float4(unity_ProjectorClip[0][0], unity_ProjectorClip[1][0], unity_ProjectorClip[2][0], unity_ProjectorClip[3][0]);
				unity_ProjectorClip__array[1] = float4(unity_ProjectorClip[0][1], unity_ProjectorClip[1][1], unity_ProjectorClip[2][1], unity_ProjectorClip[3][1]);
				unity_ProjectorClip__array[2] = float4(unity_ProjectorClip[0][2], unity_ProjectorClip[1][2], unity_ProjectorClip[2][2], unity_ProjectorClip[3][2]);
				unity_ProjectorClip__array[3] = float4(unity_ProjectorClip[0][3], unity_ProjectorClip[1][3], unity_ProjectorClip[2][3], unity_ProjectorClip[3][3]);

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


			Texture2D<float4> _ShadowTex;
			SamplerState sampler_ShadowTex;
			Texture2D<float4> _FalloffTex;
			SamplerState sampler_FalloffTex;

			static float4 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : TEXCOORD1; // vs_TEXCOORD1
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float4 fragment_unnamed_41;

			void frag_main()
			{
				float2 fragment_unnamed_17 = fragment_input_0.xy / fragment_input_0.ww;
				fragment_unnamed_9.x = fragment_unnamed_17.x;
				fragment_unnamed_9.y = fragment_unnamed_17.y;
				fragment_unnamed_9 = _ShadowTex.Sample(sampler_ShadowTex, fragment_unnamed_9.xy);
				fragment_unnamed_9 = (fragment_unnamed_9 * float4(1.0f, 1.0f, 1.0f, -1.0f)) + float4(-1.0f, -1.0f, -1.0f, 1.0f);
				float2 fragment_unnamed_47 = fragment_input_1.xy / fragment_input_1.ww;
				fragment_unnamed_41.x = fragment_unnamed_47.x;
				fragment_unnamed_41.y = fragment_unnamed_47.y;
				fragment_unnamed_41 = _FalloffTex.Sample(sampler_FalloffTex, fragment_unnamed_41.xy);
				fragment_output_0 = (fragment_unnamed_41.wwww * fragment_unnamed_9) + float4(1.0f, 1.0f, 1.0f, 0.0f);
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

			#endif // !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_Projector; // hlslcc_mtx4x4unity_Projector
			float4x4 unity_ProjectorClip; // hlslcc_mtx4x4unity_ProjectorClip
			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_FogParams;

			static float4 unity_Projector__array[4];
			static float4 unity_ProjectorClip__array[4];
			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_output_0;
			static float4 vertex_output_1;
			static float vertex_output_2;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_1 : TEXCOORD1; // vs_TEXCOORD1
				float vertex_output_2 : TEXCOORD2; // vs_TEXCOORD2
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_103;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_Projector__array[1];
				vertex_unnamed_9 = (unity_Projector__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_Projector__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_output_0 = (unity_Projector__array[3] * vertex_input_0.wwww) + vertex_unnamed_9;
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ProjectorClip__array[1];
				vertex_unnamed_9 = (unity_ProjectorClip__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ProjectorClip__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_output_1 = (unity_ProjectorClip__array[3] * vertex_input_0.wwww) + vertex_unnamed_9;
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 += unity_ObjectToWorld__array[3];
				vertex_unnamed_103 = vertex_unnamed_9.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_103 = (unity_MatrixVP__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_103;
				vertex_unnamed_103 = (unity_MatrixVP__array[2] * vertex_unnamed_9.zzzz) + vertex_unnamed_103;
				vertex_unnamed_9 = (unity_MatrixVP__array[3] * vertex_unnamed_9.wwww) + vertex_unnamed_103;
				vertex_output_2 = (vertex_unnamed_9.z * unity_FogParams.z) + unity_FogParams.w;
				gl_Position = vertex_unnamed_9;
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				unity_Projector__array[0] = float4(unity_Projector[0][0], unity_Projector[1][0], unity_Projector[2][0], unity_Projector[3][0]);
				unity_Projector__array[1] = float4(unity_Projector[0][1], unity_Projector[1][1], unity_Projector[2][1], unity_Projector[3][1]);
				unity_Projector__array[2] = float4(unity_Projector[0][2], unity_Projector[1][2], unity_Projector[2][2], unity_Projector[3][2]);
				unity_Projector__array[3] = float4(unity_Projector[0][3], unity_Projector[1][3], unity_Projector[2][3], unity_Projector[3][3]);

				unity_ProjectorClip__array[0] = float4(unity_ProjectorClip[0][0], unity_ProjectorClip[1][0], unity_ProjectorClip[2][0], unity_ProjectorClip[3][0]);
				unity_ProjectorClip__array[1] = float4(unity_ProjectorClip[0][1], unity_ProjectorClip[1][1], unity_ProjectorClip[2][1], unity_ProjectorClip[3][1]);
				unity_ProjectorClip__array[2] = float4(unity_ProjectorClip[0][2], unity_ProjectorClip[1][2], unity_ProjectorClip[2][2], unity_ProjectorClip[3][2]);
				unity_ProjectorClip__array[3] = float4(unity_ProjectorClip[0][3], unity_ProjectorClip[1][3], unity_ProjectorClip[2][3], unity_ProjectorClip[3][3]);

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
				stage_output.vertex_output_2 = vertex_output_2;
				return stage_output;
			}


			Texture2D<float4> _ShadowTex;
			SamplerState sampler_ShadowTex;
			Texture2D<float4> _FalloffTex;
			SamplerState sampler_FalloffTex;

			static float4 fragment_input_0;
			static float4 fragment_input_1;
			static float fragment_input_2;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : TEXCOORD1; // vs_TEXCOORD1
				float fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float4 fragment_unnamed_41;

			void frag_main()
			{
				float2 fragment_unnamed_17 = fragment_input_0.xy / fragment_input_0.ww;
				fragment_unnamed_9.x = fragment_unnamed_17.x;
				fragment_unnamed_9.y = fragment_unnamed_17.y;
				fragment_unnamed_9 = _ShadowTex.Sample(sampler_ShadowTex, fragment_unnamed_9.xy);
				fragment_unnamed_9 = (fragment_unnamed_9 * float4(1.0f, 1.0f, 1.0f, -1.0f)) + float4(-1.0f, -1.0f, -1.0f, 1.0f);
				float2 fragment_unnamed_47 = fragment_input_1.xy / fragment_input_1.ww;
				fragment_unnamed_41.x = fragment_unnamed_47.x;
				fragment_unnamed_41.y = fragment_unnamed_47.y;
				fragment_unnamed_41 = _FalloffTex.Sample(sampler_FalloffTex, fragment_unnamed_41.xy);
				fragment_unnamed_9 *= fragment_unnamed_41.wwww;
				fragment_unnamed_41.x = fragment_input_2;
				fragment_unnamed_41.x = clamp(fragment_unnamed_41.x, 0.0f, 1.0f);
				float3 fragment_unnamed_79 = (fragment_unnamed_41.xxx * fragment_unnamed_9.xyz) + 1.0f.xxx;
				fragment_output_0.x = fragment_unnamed_79.x;
				fragment_output_0.y = fragment_unnamed_79.y;
				fragment_output_0.z = fragment_unnamed_79.z;
				fragment_output_0.w = fragment_unnamed_9.w;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				fragment_input_0 = stage_input.fragment_input_0;
				fragment_input_1 = stage_input.fragment_input_1;
				fragment_input_2 = stage_input.fragment_input_2;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				return stage_output;
			}

			#endif // defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(FOG_EXP) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_Projector; // hlslcc_mtx4x4unity_Projector
			float4x4 unity_ProjectorClip; // hlslcc_mtx4x4unity_ProjectorClip
			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_FogParams;

			static float4 unity_Projector__array[4];
			static float4 unity_ProjectorClip__array[4];
			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_output_0;
			static float4 vertex_output_1;
			static float vertex_output_2;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_1 : TEXCOORD1; // vs_TEXCOORD1
				float vertex_output_2 : TEXCOORD2; // vs_TEXCOORD2
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_103;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_Projector__array[1];
				vertex_unnamed_9 = (unity_Projector__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_Projector__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_output_0 = (unity_Projector__array[3] * vertex_input_0.wwww) + vertex_unnamed_9;
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ProjectorClip__array[1];
				vertex_unnamed_9 = (unity_ProjectorClip__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ProjectorClip__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_output_1 = (unity_ProjectorClip__array[3] * vertex_input_0.wwww) + vertex_unnamed_9;
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 += unity_ObjectToWorld__array[3];
				vertex_unnamed_103 = vertex_unnamed_9.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_103 = (unity_MatrixVP__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_103;
				vertex_unnamed_103 = (unity_MatrixVP__array[2] * vertex_unnamed_9.zzzz) + vertex_unnamed_103;
				vertex_unnamed_9 = (unity_MatrixVP__array[3] * vertex_unnamed_9.wwww) + vertex_unnamed_103;
				vertex_unnamed_103.x = vertex_unnamed_9.z * unity_FogParams.y;
				gl_Position = vertex_unnamed_9;
				vertex_output_2 = exp2(-vertex_unnamed_103.x);
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				unity_Projector__array[0] = float4(unity_Projector[0][0], unity_Projector[1][0], unity_Projector[2][0], unity_Projector[3][0]);
				unity_Projector__array[1] = float4(unity_Projector[0][1], unity_Projector[1][1], unity_Projector[2][1], unity_Projector[3][1]);
				unity_Projector__array[2] = float4(unity_Projector[0][2], unity_Projector[1][2], unity_Projector[2][2], unity_Projector[3][2]);
				unity_Projector__array[3] = float4(unity_Projector[0][3], unity_Projector[1][3], unity_Projector[2][3], unity_Projector[3][3]);

				unity_ProjectorClip__array[0] = float4(unity_ProjectorClip[0][0], unity_ProjectorClip[1][0], unity_ProjectorClip[2][0], unity_ProjectorClip[3][0]);
				unity_ProjectorClip__array[1] = float4(unity_ProjectorClip[0][1], unity_ProjectorClip[1][1], unity_ProjectorClip[2][1], unity_ProjectorClip[3][1]);
				unity_ProjectorClip__array[2] = float4(unity_ProjectorClip[0][2], unity_ProjectorClip[1][2], unity_ProjectorClip[2][2], unity_ProjectorClip[3][2]);
				unity_ProjectorClip__array[3] = float4(unity_ProjectorClip[0][3], unity_ProjectorClip[1][3], unity_ProjectorClip[2][3], unity_ProjectorClip[3][3]);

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
				stage_output.vertex_output_2 = vertex_output_2;
				return stage_output;
			}


			Texture2D<float4> _ShadowTex;
			SamplerState sampler_ShadowTex;
			Texture2D<float4> _FalloffTex;
			SamplerState sampler_FalloffTex;

			static float4 fragment_input_0;
			static float4 fragment_input_1;
			static float fragment_input_2;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : TEXCOORD1; // vs_TEXCOORD1
				float fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float4 fragment_unnamed_41;

			void frag_main()
			{
				float2 fragment_unnamed_17 = fragment_input_0.xy / fragment_input_0.ww;
				fragment_unnamed_9.x = fragment_unnamed_17.x;
				fragment_unnamed_9.y = fragment_unnamed_17.y;
				fragment_unnamed_9 = _ShadowTex.Sample(sampler_ShadowTex, fragment_unnamed_9.xy);
				fragment_unnamed_9 = (fragment_unnamed_9 * float4(1.0f, 1.0f, 1.0f, -1.0f)) + float4(-1.0f, -1.0f, -1.0f, 1.0f);
				float2 fragment_unnamed_47 = fragment_input_1.xy / fragment_input_1.ww;
				fragment_unnamed_41.x = fragment_unnamed_47.x;
				fragment_unnamed_41.y = fragment_unnamed_47.y;
				fragment_unnamed_41 = _FalloffTex.Sample(sampler_FalloffTex, fragment_unnamed_41.xy);
				fragment_unnamed_9 *= fragment_unnamed_41.wwww;
				fragment_unnamed_41.x = fragment_input_2;
				fragment_unnamed_41.x = clamp(fragment_unnamed_41.x, 0.0f, 1.0f);
				float3 fragment_unnamed_79 = (fragment_unnamed_41.xxx * fragment_unnamed_9.xyz) + 1.0f.xxx;
				fragment_output_0.x = fragment_unnamed_79.x;
				fragment_output_0.y = fragment_unnamed_79.y;
				fragment_output_0.z = fragment_unnamed_79.z;
				fragment_output_0.w = fragment_unnamed_9.w;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				fragment_input_0 = stage_input.fragment_input_0;
				fragment_input_1 = stage_input.fragment_input_1;
				fragment_input_2 = stage_input.fragment_input_2;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				return stage_output;
			}

			#endif // defined(FOG_EXP) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)


			#if defined(FOG_EXP2) && !defined(FOG_LINEAR) && !defined(FOG_EXP)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_Projector; // hlslcc_mtx4x4unity_Projector
			float4x4 unity_ProjectorClip; // hlslcc_mtx4x4unity_ProjectorClip
			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_FogParams;

			static float4 unity_Projector__array[4];
			static float4 unity_ProjectorClip__array[4];
			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_output_0;
			static float4 vertex_output_1;
			static float vertex_output_2;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_1 : TEXCOORD1; // vs_TEXCOORD1
				float vertex_output_2 : TEXCOORD2; // vs_TEXCOORD2
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_103;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_Projector__array[1];
				vertex_unnamed_9 = (unity_Projector__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_Projector__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_output_0 = (unity_Projector__array[3] * vertex_input_0.wwww) + vertex_unnamed_9;
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ProjectorClip__array[1];
				vertex_unnamed_9 = (unity_ProjectorClip__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ProjectorClip__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_output_1 = (unity_ProjectorClip__array[3] * vertex_input_0.wwww) + vertex_unnamed_9;
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 += unity_ObjectToWorld__array[3];
				vertex_unnamed_103 = vertex_unnamed_9.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_103 = (unity_MatrixVP__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_103;
				vertex_unnamed_103 = (unity_MatrixVP__array[2] * vertex_unnamed_9.zzzz) + vertex_unnamed_103;
				vertex_unnamed_9 = (unity_MatrixVP__array[3] * vertex_unnamed_9.wwww) + vertex_unnamed_103;
				vertex_unnamed_103.x = vertex_unnamed_9.z * unity_FogParams.x;
				gl_Position = vertex_unnamed_9;
				vertex_unnamed_9.x = vertex_unnamed_103.x * (-vertex_unnamed_103.x);
				vertex_output_2 = exp2(vertex_unnamed_9.x);
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				unity_Projector__array[0] = float4(unity_Projector[0][0], unity_Projector[1][0], unity_Projector[2][0], unity_Projector[3][0]);
				unity_Projector__array[1] = float4(unity_Projector[0][1], unity_Projector[1][1], unity_Projector[2][1], unity_Projector[3][1]);
				unity_Projector__array[2] = float4(unity_Projector[0][2], unity_Projector[1][2], unity_Projector[2][2], unity_Projector[3][2]);
				unity_Projector__array[3] = float4(unity_Projector[0][3], unity_Projector[1][3], unity_Projector[2][3], unity_Projector[3][3]);

				unity_ProjectorClip__array[0] = float4(unity_ProjectorClip[0][0], unity_ProjectorClip[1][0], unity_ProjectorClip[2][0], unity_ProjectorClip[3][0]);
				unity_ProjectorClip__array[1] = float4(unity_ProjectorClip[0][1], unity_ProjectorClip[1][1], unity_ProjectorClip[2][1], unity_ProjectorClip[3][1]);
				unity_ProjectorClip__array[2] = float4(unity_ProjectorClip[0][2], unity_ProjectorClip[1][2], unity_ProjectorClip[2][2], unity_ProjectorClip[3][2]);
				unity_ProjectorClip__array[3] = float4(unity_ProjectorClip[0][3], unity_ProjectorClip[1][3], unity_ProjectorClip[2][3], unity_ProjectorClip[3][3]);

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
				stage_output.vertex_output_2 = vertex_output_2;
				return stage_output;
			}


			Texture2D<float4> _ShadowTex;
			SamplerState sampler_ShadowTex;
			Texture2D<float4> _FalloffTex;
			SamplerState sampler_FalloffTex;

			static float4 fragment_input_0;
			static float4 fragment_input_1;
			static float fragment_input_2;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : TEXCOORD1; // vs_TEXCOORD1
				float fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float4 fragment_unnamed_41;

			void frag_main()
			{
				float2 fragment_unnamed_17 = fragment_input_0.xy / fragment_input_0.ww;
				fragment_unnamed_9.x = fragment_unnamed_17.x;
				fragment_unnamed_9.y = fragment_unnamed_17.y;
				fragment_unnamed_9 = _ShadowTex.Sample(sampler_ShadowTex, fragment_unnamed_9.xy);
				fragment_unnamed_9 = (fragment_unnamed_9 * float4(1.0f, 1.0f, 1.0f, -1.0f)) + float4(-1.0f, -1.0f, -1.0f, 1.0f);
				float2 fragment_unnamed_47 = fragment_input_1.xy / fragment_input_1.ww;
				fragment_unnamed_41.x = fragment_unnamed_47.x;
				fragment_unnamed_41.y = fragment_unnamed_47.y;
				fragment_unnamed_41 = _FalloffTex.Sample(sampler_FalloffTex, fragment_unnamed_41.xy);
				fragment_unnamed_9 *= fragment_unnamed_41.wwww;
				fragment_unnamed_41.x = fragment_input_2;
				fragment_unnamed_41.x = clamp(fragment_unnamed_41.x, 0.0f, 1.0f);
				float3 fragment_unnamed_79 = (fragment_unnamed_41.xxx * fragment_unnamed_9.xyz) + 1.0f.xxx;
				fragment_output_0.x = fragment_unnamed_79.x;
				fragment_output_0.y = fragment_unnamed_79.y;
				fragment_output_0.z = fragment_unnamed_79.z;
				fragment_output_0.w = fragment_unnamed_9.w;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				fragment_input_0 = stage_input.fragment_input_0;
				fragment_input_1 = stage_input.fragment_input_1;
				fragment_input_2 = stage_input.fragment_input_2;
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
