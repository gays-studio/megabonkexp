Shader "Unlit/MapWithFog"
{
	Properties
	{
		_MainTex ("Map", 2D) = "white" {}
		_FogTex ("Fog Mask", 2D) = "white" {}
		_FogNoise ("Fog Noise", 2D) = "gray" {}
		_FogColor ("Fog Color", Color) = (0,0,0,1)
		_FogIntensity ("Fog Intensity", Range(0, 1)) = 0.6
		_FogSpeed ("Fog Scroll Speed", Vector) = (0.02,0.01,0,0)
	}
	SubShader
	{
		Tags { "QUEUE" = "Transparent+50" "RenderType" = "Transparent" }
		Pass
		{
			Tags { "QUEUE" = "Transparent+50" "RenderType" = "Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha
			ZTest Always
			ZWrite Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 34177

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


			float4 _FogSpeed;
			float4 _Time;
			float4 _FogColor;
			float _FogIntensity;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;
			Texture2D<float4> _FogNoise;
			SamplerState sampler_FogNoise;
			Texture2D<float4> _FogTex;
			SamplerState sampler_FogTex;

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
			static float4 fragment_unnamed_20;
			static float4 fragment_unnamed_73;
			static float fragment_unnamed_92;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				float2 fragment_unnamed_30 = (_FogSpeed.xy * _Time.yy) + fragment_input_0;
				fragment_unnamed_20.x = fragment_unnamed_30.x;
				fragment_unnamed_20.y = fragment_unnamed_30.y;
				fragment_unnamed_20 = _FogNoise.Sample(sampler_FogNoise, fragment_unnamed_20.xy);
				float4 fragment_unnamed_45 = fragment_unnamed_20;
				float3 fragment_unnamed_53 = (fragment_unnamed_45.xxx * 0.100000001490116119384765625f.xxx) + _FogColor.xyz;
				fragment_unnamed_20.x = fragment_unnamed_53.x;
				fragment_unnamed_20.y = fragment_unnamed_53.y;
				fragment_unnamed_20.z = fragment_unnamed_53.z;
				float4 fragment_unnamed_61 = fragment_unnamed_9;
				float3 fragment_unnamed_66 = fragment_unnamed_61.xyz + (-fragment_unnamed_20.xyz);
				fragment_unnamed_9.x = fragment_unnamed_66.x;
				fragment_unnamed_9.y = fragment_unnamed_66.y;
				fragment_unnamed_9.z = fragment_unnamed_66.z;
				fragment_unnamed_73 = _FogTex.Sample(sampler_FogTex, fragment_input_0);
				float4 fragment_unnamed_80 = fragment_unnamed_9;
				float3 fragment_unnamed_85 = (fragment_unnamed_73.xxx * fragment_unnamed_80.xyz) + fragment_unnamed_20.xyz;
				fragment_unnamed_9.x = fragment_unnamed_85.x;
				fragment_unnamed_9.y = fragment_unnamed_85.y;
				fragment_unnamed_9.z = fragment_unnamed_85.z;
				fragment_unnamed_92 = (-fragment_unnamed_73.x) + 1.0f;
				fragment_unnamed_92 *= _FogIntensity;
				float3 fragment_unnamed_108 = (-fragment_unnamed_9.xyz) + _FogColor.xyz;
				fragment_unnamed_20.x = fragment_unnamed_108.x;
				fragment_unnamed_20.y = fragment_unnamed_108.y;
				fragment_unnamed_20.z = fragment_unnamed_108.z;
				float3 fragment_unnamed_124 = (fragment_unnamed_92.xxx * fragment_unnamed_20.xyz) + fragment_unnamed_9.xyz;
				fragment_output_0.x = fragment_unnamed_124.x;
				fragment_output_0.y = fragment_unnamed_124.y;
				fragment_output_0.z = fragment_unnamed_124.z;
				fragment_output_0.w = 1.0f;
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
