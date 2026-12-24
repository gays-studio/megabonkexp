Shader "Custom/UIRainbowShader"
{
	Properties
	{
		_MainTex ("Texture", 2D) = "white" {}
		_Speed ("Speed", Range(0.1, 10)) = 1
	}
	SubShader
	{
		LOD 100
		Tags { "QUEUE" = "Overlay+100" "RenderType" = "Transparent" }
		Pass
		{
			LOD 100
			Tags { "QUEUE" = "Overlay+100" "RenderType" = "Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha
			ZTest Always
			ZWrite Off
			Cull Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 61078

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag


			float4 _MainTex_ST;
			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 gl_Position;
			static float2 vertex_output_0;
			static float2 vertex_input_0;
			static float4 vertex_input_1;

			struct Vertex_Stage_Input
			{
				float2 vertex_input_0 : TEXCOORD0; // in_TEXCOORD0
				float4 vertex_input_1 : POSITION0; // in_POSITION0
			};

			struct Vertex_Stage_Output
			{
				float2 vertex_output_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_23;
			static float4 vertex_unnamed_59;

			void vert_main()
			{
				vertex_output_0 = (vertex_input_0 * _MainTex_ST.xy) + _MainTex_ST.zw;
				vertex_unnamed_23 = vertex_input_1.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_23 = (unity_ObjectToWorld__array[0] * vertex_input_1.xxxx) + vertex_unnamed_23;
				vertex_unnamed_23 = (unity_ObjectToWorld__array[2] * vertex_input_1.zzzz) + vertex_unnamed_23;
				vertex_unnamed_23 += unity_ObjectToWorld__array[3];
				vertex_unnamed_59 = vertex_unnamed_23.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_59 = (unity_MatrixVP__array[0] * vertex_unnamed_23.xxxx) + vertex_unnamed_59;
				vertex_unnamed_59 = (unity_MatrixVP__array[2] * vertex_unnamed_23.zzzz) + vertex_unnamed_59;
				gl_Position = (unity_MatrixVP__array[3] * vertex_unnamed_23.wwww) + vertex_unnamed_59;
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


			float4 _Time;
			float _Speed;

			static float2 fragment_input_0;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static bool fragment_unnamed_36;
			static bool4 fragment_unnamed_43;

			void frag_main()
			{
				fragment_unnamed_9.x = (_Time.y * _Speed) + fragment_input_0.x;
				fragment_unnamed_9.x = frac(fragment_unnamed_9.x);
				fragment_unnamed_36 = fragment_unnamed_9.x < 0.833329975605010986328125f;
				fragment_unnamed_43 = bool4(fragment_unnamed_9.xxxx.x < float4(0.1666699945926666259765625f, 0.3333300054073333740234375f, 0.5f, 0.666670024394989013671875f).x, fragment_unnamed_9.xxxx.y < float4(0.1666699945926666259765625f, 0.3333300054073333740234375f, 0.5f, 0.666670024394989013671875f).y, fragment_unnamed_9.xxxx.z < float4(0.1666699945926666259765625f, 0.3333300054073333740234375f, 0.5f, 0.666670024394989013671875f).z, fragment_unnamed_9.xxxx.w < float4(0.1666699945926666259765625f, 0.3333300054073333740234375f, 0.5f, 0.666670024394989013671875f).w);
				fragment_unnamed_9 = fragment_unnamed_36 ? float4(0.0f, 1.0f, 1.0f, 1.0f) : float4(1.0f, 0.0f, 1.0f, 1.0f);
				fragment_unnamed_9 = fragment_unnamed_43.w ? float4(0.0f, 1.0f, 0.0f, 1.0f) : fragment_unnamed_9;
				fragment_unnamed_9 = fragment_unnamed_43.z ? float4(1.0f, 1.0f, 0.0f, 1.0f) : fragment_unnamed_9;
				fragment_unnamed_9 = fragment_unnamed_43.y ? float4(1.0f, 0.5f, 0.0f, 1.0f) : fragment_unnamed_9;
				fragment_output_0 = fragment_unnamed_43.x ? float4(1.0f, 0.0f, 0.0f, 1.0f) : fragment_unnamed_9;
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
	FallBack "UI/Default"
}
