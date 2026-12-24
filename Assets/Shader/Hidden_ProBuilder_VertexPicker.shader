Shader "Hidden/ProBuilder/VertexPicker"
{
	Properties
	{
	}
	SubShader
	{
		Tags { "DisableBatching" = "true" "IGNOREPROJECTOR" = "true" "LIGHTMODE" = "ALWAYS" "ProBuilderPicker" = "VertexPass" "RenderType" = "Transparent" }
		Pass
		{
			Name "Vertices"
			Tags { "DisableBatching" = "true" "IGNOREPROJECTOR" = "true" "LIGHTMODE" = "ALWAYS" "ProBuilderPicker" = "VertexPass" "RenderType" = "Transparent" }
			Cull Off
			Offset -1, -1
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 15116

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag


			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixV; // hlslcc_mtx4x4unity_MatrixV
			float4x4 glstate_matrix_projection; // hlslcc_mtx4x4glstate_matrix_projection
			float4 _ScreenParams;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixV__array[4];
			static float4 glstate_matrix_projection__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float2 vertex_input_1;
			static float2 vertex_output_0;
			static float2 vertex_input_2;
			static float4 vertex_output_1;
			static float4 vertex_input_3;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float2 vertex_input_1 : TEXCOORD1; // in_TEXCOORD1
				float2 vertex_input_2 : TEXCOORD0; // in_TEXCOORD0
				float4 vertex_input_3 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float2 vertex_output_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_1 : COLOR0; // vs_COLOR0
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_46;
			static float vertex_unnamed_110;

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
				vertex_unnamed_110 = (-glstate_matrix_projection__array[3].w) + 1.0f;
				vertex_unnamed_46.x = (vertex_unnamed_110 * (-0.040000021457672119140625f)) + 0.9900000095367431640625f;
				float4 vertex_unnamed_125 = vertex_unnamed_9;
				float3 vertex_unnamed_129 = vertex_unnamed_125.xyz * vertex_unnamed_46.xxx;
				vertex_unnamed_9.x = vertex_unnamed_129.x;
				vertex_unnamed_9.y = vertex_unnamed_129.y;
				vertex_unnamed_9.z = vertex_unnamed_129.z;
				vertex_unnamed_46 = vertex_unnamed_9.yyyy * glstate_matrix_projection__array[1];
				vertex_unnamed_46 = (glstate_matrix_projection__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_46;
				vertex_unnamed_46 = (glstate_matrix_projection__array[2] * vertex_unnamed_9.zzzz) + vertex_unnamed_46;
				vertex_unnamed_46 += glstate_matrix_projection__array[3];
				float2 vertex_unnamed_164 = vertex_unnamed_46.xy / vertex_unnamed_46.ww;
				vertex_unnamed_9.x = vertex_unnamed_164.x;
				vertex_unnamed_9.y = vertex_unnamed_164.y;
				float4 vertex_unnamed_169 = vertex_unnamed_9;
				float2 vertex_unnamed_174 = (vertex_unnamed_169.xy * 0.5f.xx) + 0.5f.xx;
				vertex_unnamed_9.x = vertex_unnamed_174.x;
				vertex_unnamed_9.y = vertex_unnamed_174.y;
				float2 vertex_unnamed_184 = vertex_input_1 * 3.5f.xx;
				vertex_unnamed_46.x = vertex_unnamed_184.x;
				vertex_unnamed_46.y = vertex_unnamed_184.y;
				float4 vertex_unnamed_189 = vertex_unnamed_9;
				float2 vertex_unnamed_197 = (vertex_unnamed_189.xy * _ScreenParams.xy) + vertex_unnamed_46.xy;
				vertex_unnamed_9.x = vertex_unnamed_197.x;
				vertex_unnamed_9.y = vertex_unnamed_197.y;
				float4 vertex_unnamed_202 = vertex_unnamed_9;
				float2 vertex_unnamed_206 = vertex_unnamed_202.xy / _ScreenParams.xy;
				vertex_unnamed_9.x = vertex_unnamed_206.x;
				vertex_unnamed_9.y = vertex_unnamed_206.y;
				float4 vertex_unnamed_211 = vertex_unnamed_9;
				float2 vertex_unnamed_215 = vertex_unnamed_211.xy + (-0.5f).xx;
				vertex_unnamed_9.x = vertex_unnamed_215.x;
				vertex_unnamed_9.y = vertex_unnamed_215.y;
				float4 vertex_unnamed_222 = vertex_unnamed_9;
				float2 vertex_unnamed_224 = vertex_unnamed_46.ww * vertex_unnamed_222.xy;
				vertex_unnamed_9.x = vertex_unnamed_224.x;
				vertex_unnamed_9.y = vertex_unnamed_224.y;
				float2 vertex_unnamed_237 = vertex_unnamed_9.xy + vertex_unnamed_9.xy;
				gl_Position.x = vertex_unnamed_237.x;
				gl_Position.y = vertex_unnamed_237.y;
				gl_Position.z = ((-vertex_unnamed_110) * 9.9999997473787516355514526367188e-05f) + vertex_unnamed_46.z;
				gl_Position.w = vertex_unnamed_46.w;
				vertex_output_0 = vertex_input_2;
				vertex_output_1 = vertex_input_3;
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
				vertex_input_2 = stage_input.vertex_input_2;
				vertex_input_3 = stage_input.vertex_input_3;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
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
