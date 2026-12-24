Shader "Projector/AdditiveTint"
{
	Properties
	{
		_Color ("Tint Color", Color) = (1,1,1,1)
		_Attenuation ("Falloff", Range(0, 1)) = 1
		_ShadowTex ("Cookie", 2D) = "gray" {}
	}
	SubShader
	{
		Tags { "QUEUE" = "Overlay" }
		Pass
		{
			Tags { "QUEUE" = "Overlay" }
			Blend SrcAlpha One
			ColorMask RGB
			ZWrite Off
			Offset -1, -1
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 21143

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag


			float4x4 unity_Projector; // hlslcc_mtx4x4unity_Projector
			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP

			static float4 unity_Projector__array[4];
			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_output_0;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_75;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_Projector__array[1];
				vertex_unnamed_9 = (unity_Projector__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_Projector__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_output_0 = (unity_Projector__array[3] * vertex_input_0.wwww) + vertex_unnamed_9;
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 += unity_ObjectToWorld__array[3];
				vertex_unnamed_75 = vertex_unnamed_9.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_75 = (unity_MatrixVP__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_75;
				vertex_unnamed_75 = (unity_MatrixVP__array[2] * vertex_unnamed_9.zzzz) + vertex_unnamed_75;
				gl_Position = (unity_MatrixVP__array[3] * vertex_unnamed_9.wwww) + vertex_unnamed_75;
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				unity_Projector__array[0] = float4(unity_Projector[0][0], unity_Projector[1][0], unity_Projector[2][0], unity_Projector[3][0]);
				unity_Projector__array[1] = float4(unity_Projector[0][1], unity_Projector[1][1], unity_Projector[2][1], unity_Projector[3][1]);
				unity_Projector__array[2] = float4(unity_Projector[0][2], unity_Projector[1][2], unity_Projector[2][2], unity_Projector[3][2]);
				unity_Projector__array[3] = float4(unity_Projector[0][3], unity_Projector[1][3], unity_Projector[2][3], unity_Projector[3][3]);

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
				return stage_output;
			}


			float4 _Color;
			float _Attenuation;

			Texture2D<float4> _ShadowTex;
			SamplerState sampler_ShadowTex;

			static float4 fragment_input_0;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float fragment_unnamed_40;

			void frag_main()
			{
				float2 fragment_unnamed_17 = fragment_input_0.xy / fragment_input_0.ww;
				fragment_unnamed_9.x = fragment_unnamed_17.x;
				fragment_unnamed_9.y = fragment_unnamed_17.y;
				fragment_unnamed_9 = _ShadowTex.Sample(sampler_ShadowTex, fragment_unnamed_9.xy);
				fragment_unnamed_9 = fragment_unnamed_9.wwww * _Color;
				fragment_unnamed_40 = (-abs(fragment_input_0.z)) + _Attenuation;
				fragment_unnamed_40 += 1.0f;
				fragment_unnamed_40 = clamp(fragment_unnamed_40, 0.0f, 1.0f);
				fragment_output_0 = fragment_unnamed_9 * fragment_unnamed_40.xxxx;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				fragment_input_0 = stage_input.fragment_input_0;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				return stage_output;
			}


			ENDHLSL
		}
	}
}
