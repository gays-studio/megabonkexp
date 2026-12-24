Shader "Hidden/ProBuilder/EdgePicker"
{
	Properties
	{
	}
	SubShader
	{
		Tags { "DisableBatching" = "true" "IGNOREPROJECTOR" = "true" "LIGHTMODE" = "ALWAYS" "ProBuilderPicker" = "EdgePass" }
		Pass
		{
			Name "Edges"
			Tags { "DisableBatching" = "true" "IGNOREPROJECTOR" = "true" "LIGHTMODE" = "ALWAYS" "ProBuilderPicker" = "EdgePass" }
			Cull Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 38951

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag


			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixV; // hlslcc_mtx4x4unity_MatrixV
			float4 unity_OrthoParams;
			float4x4 glstate_matrix_projection; // hlslcc_mtx4x4glstate_matrix_projection

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixV__array[4];
			static float4 glstate_matrix_projection__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_output_0;
			static float4 vertex_input_1;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float4 vertex_input_1 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_46;
			static float vertex_unnamed_137;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 += unity_ObjectToWorld__array[3];
				float3 vertex_unnamed_54 = vertex_unnamed_9.yyy * unity_MatrixV__array[1].xyz;
				vertex_unnamed_46.x = vertex_unnamed_54.x;
				vertex_unnamed_46.y = vertex_unnamed_54.y;
				vertex_unnamed_46.z = vertex_unnamed_54.z;
				float4 vertex_unnamed_71 = vertex_unnamed_46;
				float3 vertex_unnamed_73 = (unity_MatrixV__array[0].xyz * vertex_unnamed_9.xxx) + vertex_unnamed_71.xyz;
				vertex_unnamed_46.x = vertex_unnamed_73.x;
				vertex_unnamed_46.y = vertex_unnamed_73.y;
				vertex_unnamed_46.z = vertex_unnamed_73.z;
				float4 vertex_unnamed_83 = vertex_unnamed_9;
				float3 vertex_unnamed_88 = (unity_MatrixV__array[2].xyz * vertex_unnamed_83.zzz) + vertex_unnamed_46.xyz;
				vertex_unnamed_9.x = vertex_unnamed_88.x;
				vertex_unnamed_9.y = vertex_unnamed_88.y;
				vertex_unnamed_9.z = vertex_unnamed_88.z;
				float4 vertex_unnamed_98 = vertex_unnamed_9;
				float4 vertex_unnamed_101 = vertex_unnamed_9;
				float3 vertex_unnamed_103 = (unity_MatrixV__array[3].xyz * vertex_unnamed_98.www) + vertex_unnamed_101.xyz;
				vertex_unnamed_9.x = vertex_unnamed_103.x;
				vertex_unnamed_9.y = vertex_unnamed_103.y;
				vertex_unnamed_9.z = vertex_unnamed_103.z;
				float2 vertex_unnamed_121 = (unity_OrthoParams.ww * float2(0.0099999904632568359375f, -0.050000011920928955078125f)) + float2(0.9900000095367431640625f, 1.0f);
				vertex_unnamed_46.x = vertex_unnamed_121.x;
				vertex_unnamed_46.y = vertex_unnamed_121.y;
				float4 vertex_unnamed_126 = vertex_unnamed_9;
				float3 vertex_unnamed_130 = vertex_unnamed_126.xyz * vertex_unnamed_46.xxx;
				vertex_unnamed_9.x = vertex_unnamed_130.x;
				vertex_unnamed_9.y = vertex_unnamed_130.y;
				vertex_unnamed_9.z = vertex_unnamed_130.z;
				vertex_unnamed_137 = vertex_unnamed_46.y * vertex_unnamed_9.z;
				vertex_unnamed_46 = vertex_unnamed_9.yyyy * glstate_matrix_projection__array[1];
				vertex_unnamed_46 = (glstate_matrix_projection__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_46;
				vertex_unnamed_9 = (glstate_matrix_projection__array[2] * vertex_unnamed_137.xxxx) + vertex_unnamed_46;
				gl_Position = vertex_unnamed_9 + glstate_matrix_projection__array[3];
				vertex_output_0 = vertex_input_1;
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

				glstate_matrix_projection__array[0] = float4(glstate_matrix_projection[0][0], glstate_matrix_projection[1][0], glstate_matrix_projection[2][0], glstate_matrix_projection[3][0]);
				glstate_matrix_projection__array[1] = float4(glstate_matrix_projection[0][1], glstate_matrix_projection[1][1], glstate_matrix_projection[2][1], glstate_matrix_projection[3][1]);
				glstate_matrix_projection__array[2] = float4(glstate_matrix_projection[0][2], glstate_matrix_projection[1][2], glstate_matrix_projection[2][2], glstate_matrix_projection[3][2]);
				glstate_matrix_projection__array[3] = float4(glstate_matrix_projection[0][3], glstate_matrix_projection[1][3], glstate_matrix_projection[2][3], glstate_matrix_projection[3][3]);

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


			ENDHLSL
		}
	}
}
