Shader "Custom/Outline Fill"
{
	Properties
	{
		[Enum(UnityEngine.Rendering.CompareFunction)] _ZTest ("ZTest", Float) = 0
		_OutlineColor ("Outline Color", Color) = (1,1,1,1)
		_OutlineWidth ("Outline Width", Range(0, 10)) = 2
	}
	SubShader
	{
		Tags { "DisableBatching" = "true" "QUEUE" = "Transparent+110" "RenderType" = "Transparent" }
		Pass
		{
			Name "Fill"
			Tags { "DisableBatching" = "true" "QUEUE" = "Transparent+110" "RenderType" = "Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha
			ColorMask RGB
			ZTest [_ZTest]
			ZWrite Off
			Cull Off
			Stencil
			{
				Ref 1
				Comp NotEqual
				Pass Keep
				Fail Keep
				ZFail Keep
			}
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 29247

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag


			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4x4 unity_MatrixInvV; // hlslcc_mtx4x4unity_MatrixInvV
			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixV; // hlslcc_mtx4x4unity_MatrixV
			float _OutlineWidth;
			float4x4 glstate_matrix_projection; // hlslcc_mtx4x4glstate_matrix_projection
			float4 _OutlineColor;

			static float4 unity_WorldToObject__array[4];
			static float4 unity_MatrixInvV__array[4];
			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixV__array[4];
			static float4 glstate_matrix_projection__array[4];
			static float4 gl_Position;
			static float3 vertex_input_0;
			static float3 vertex_input_1;
			static float4 vertex_input_2;
			static float4 vertex_output_0;

			struct Vertex_Stage_Input
			{
				float3 vertex_input_0 : TEXCOORD3; // in_TEXCOORD3
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : POSITION0; // in_POSITION0
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float vertex_unnamed_88;
			static bool vertex_unnamed_96;
			static float4 vertex_unnamed_100;
			static float3 vertex_unnamed_124;

			void vert_main()
			{
				float3 vertex_unnamed_27 = unity_WorldToObject__array[1].xyz * unity_MatrixInvV__array[0].yyy;
				vertex_unnamed_9.x = vertex_unnamed_27.x;
				vertex_unnamed_9.y = vertex_unnamed_27.y;
				vertex_unnamed_9.z = vertex_unnamed_27.z;
				float4 vertex_unnamed_45 = vertex_unnamed_9;
				float3 vertex_unnamed_47 = (unity_WorldToObject__array[0].xyz * unity_MatrixInvV__array[0].xxx) + vertex_unnamed_45.xyz;
				vertex_unnamed_9.x = vertex_unnamed_47.x;
				vertex_unnamed_9.y = vertex_unnamed_47.y;
				vertex_unnamed_9.z = vertex_unnamed_47.z;
				float4 vertex_unnamed_62 = vertex_unnamed_9;
				float3 vertex_unnamed_64 = (unity_WorldToObject__array[2].xyz * unity_MatrixInvV__array[0].zzz) + vertex_unnamed_62.xyz;
				vertex_unnamed_9.x = vertex_unnamed_64.x;
				vertex_unnamed_9.y = vertex_unnamed_64.y;
				vertex_unnamed_9.z = vertex_unnamed_64.z;
				float4 vertex_unnamed_79 = vertex_unnamed_9;
				float3 vertex_unnamed_81 = (unity_WorldToObject__array[3].xyz * unity_MatrixInvV__array[0].www) + vertex_unnamed_79.xyz;
				vertex_unnamed_9.x = vertex_unnamed_81.x;
				vertex_unnamed_9.y = vertex_unnamed_81.y;
				vertex_unnamed_9.z = vertex_unnamed_81.z;
				vertex_unnamed_88 = dot(vertex_input_0, vertex_input_0);
				vertex_unnamed_96 = vertex_unnamed_88 != 0.0f;
				float3 vertex_unnamed_103;
				if (vertex_unnamed_96)
				{
					vertex_unnamed_103 = vertex_input_0;
				}
				else
				{
					vertex_unnamed_103 = vertex_input_1;
				}
				vertex_unnamed_100.x = vertex_unnamed_103.x;
				vertex_unnamed_100.y = vertex_unnamed_103.y;
				vertex_unnamed_100.z = vertex_unnamed_103.z;
				vertex_unnamed_9.x = dot(vertex_unnamed_9.xyz, vertex_unnamed_100.xyz);
				vertex_unnamed_124 = unity_WorldToObject__array[1].xyz * unity_MatrixInvV__array[1].yyy;
				vertex_unnamed_124 = (unity_WorldToObject__array[0].xyz * unity_MatrixInvV__array[1].xxx) + vertex_unnamed_124;
				vertex_unnamed_124 = (unity_WorldToObject__array[2].xyz * unity_MatrixInvV__array[1].zzz) + vertex_unnamed_124;
				vertex_unnamed_124 = (unity_WorldToObject__array[3].xyz * unity_MatrixInvV__array[1].www) + vertex_unnamed_124;
				vertex_unnamed_9.y = dot(vertex_unnamed_124, vertex_unnamed_100.xyz);
				vertex_unnamed_124 = unity_WorldToObject__array[1].xyz * unity_MatrixInvV__array[2].yyy;
				vertex_unnamed_124 = (unity_WorldToObject__array[0].xyz * unity_MatrixInvV__array[2].xxx) + vertex_unnamed_124;
				vertex_unnamed_124 = (unity_WorldToObject__array[2].xyz * unity_MatrixInvV__array[2].zzz) + vertex_unnamed_124;
				vertex_unnamed_124 = (unity_WorldToObject__array[3].xyz * unity_MatrixInvV__array[2].www) + vertex_unnamed_124;
				vertex_unnamed_9.z = dot(vertex_unnamed_124, vertex_unnamed_100.xyz);
				vertex_unnamed_88 = dot(vertex_unnamed_9.xyz, vertex_unnamed_9.xyz);
				vertex_unnamed_88 = rsqrt(vertex_unnamed_88);
				float4 vertex_unnamed_212 = vertex_unnamed_9;
				float3 vertex_unnamed_214 = vertex_unnamed_88.xxx * vertex_unnamed_212.xyz;
				vertex_unnamed_9.x = vertex_unnamed_214.x;
				vertex_unnamed_9.y = vertex_unnamed_214.y;
				vertex_unnamed_9.z = vertex_unnamed_214.z;
				vertex_unnamed_100 = vertex_input_2.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_100 = (unity_ObjectToWorld__array[0] * vertex_input_2.xxxx) + vertex_unnamed_100;
				vertex_unnamed_100 = (unity_ObjectToWorld__array[2] * vertex_input_2.zzzz) + vertex_unnamed_100;
				vertex_unnamed_100 += unity_ObjectToWorld__array[3];
				vertex_unnamed_124 = vertex_unnamed_100.yyy * unity_MatrixV__array[1].xyz;
				vertex_unnamed_124 = (unity_MatrixV__array[0].xyz * vertex_unnamed_100.xxx) + vertex_unnamed_124;
				float4 vertex_unnamed_265 = vertex_unnamed_100;
				float3 vertex_unnamed_269 = (unity_MatrixV__array[2].xyz * vertex_unnamed_265.zzz) + vertex_unnamed_124;
				vertex_unnamed_100.x = vertex_unnamed_269.x;
				vertex_unnamed_100.y = vertex_unnamed_269.y;
				vertex_unnamed_100.z = vertex_unnamed_269.z;
				float4 vertex_unnamed_279 = vertex_unnamed_100;
				float4 vertex_unnamed_282 = vertex_unnamed_100;
				float3 vertex_unnamed_284 = (unity_MatrixV__array[3].xyz * vertex_unnamed_279.www) + vertex_unnamed_282.xyz;
				vertex_unnamed_100.x = vertex_unnamed_284.x;
				vertex_unnamed_100.y = vertex_unnamed_284.y;
				vertex_unnamed_100.z = vertex_unnamed_284.z;
				float4 vertex_unnamed_291 = vertex_unnamed_9;
				float3 vertex_unnamed_296 = vertex_unnamed_291.xyz * (-vertex_unnamed_100.zzz);
				vertex_unnamed_9.x = vertex_unnamed_296.x;
				vertex_unnamed_9.y = vertex_unnamed_296.y;
				vertex_unnamed_9.z = vertex_unnamed_296.z;
				float4 vertex_unnamed_303 = vertex_unnamed_9;
				float3 vertex_unnamed_309 = vertex_unnamed_303.xyz * _OutlineWidth.xxx;
				vertex_unnamed_9.x = vertex_unnamed_309.x;
				vertex_unnamed_9.y = vertex_unnamed_309.y;
				vertex_unnamed_9.z = vertex_unnamed_309.z;
				float4 vertex_unnamed_316 = vertex_unnamed_9;
				float3 vertex_unnamed_323 = (vertex_unnamed_316.xyz * 0.001000000047497451305389404296875f.xxx) + vertex_unnamed_100.xyz;
				vertex_unnamed_9.x = vertex_unnamed_323.x;
				vertex_unnamed_9.y = vertex_unnamed_323.y;
				vertex_unnamed_9.z = vertex_unnamed_323.z;
				vertex_unnamed_100 = vertex_unnamed_9.yyyy * glstate_matrix_projection__array[1];
				vertex_unnamed_100 = (glstate_matrix_projection__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_100;
				vertex_unnamed_9 = (glstate_matrix_projection__array[2] * vertex_unnamed_9.zzzz) + vertex_unnamed_100;
				gl_Position = vertex_unnamed_9 + glstate_matrix_projection__array[3];
				vertex_output_0 = _OutlineColor;
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

				unity_MatrixInvV__array[0] = float4(unity_MatrixInvV[0][0], unity_MatrixInvV[1][0], unity_MatrixInvV[2][0], unity_MatrixInvV[3][0]);
				unity_MatrixInvV__array[1] = float4(unity_MatrixInvV[0][1], unity_MatrixInvV[1][1], unity_MatrixInvV[2][1], unity_MatrixInvV[3][1]);
				unity_MatrixInvV__array[2] = float4(unity_MatrixInvV[0][2], unity_MatrixInvV[1][2], unity_MatrixInvV[2][2], unity_MatrixInvV[3][2]);
				unity_MatrixInvV__array[3] = float4(unity_MatrixInvV[0][3], unity_MatrixInvV[1][3], unity_MatrixInvV[2][3], unity_MatrixInvV[3][3]);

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
