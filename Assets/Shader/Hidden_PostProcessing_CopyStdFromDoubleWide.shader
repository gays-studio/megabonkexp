Shader "Hidden/PostProcessing/CopyStdFromDoubleWide"
{
	Properties
	{
		_MainTex ("", 2D) = "white" {}
	}
	SubShader
	{
		Pass
		{
			ZTest Always
			ZWrite Off
			Cull Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 23016

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag


			float4 _UVScaleOffset;

			static float4 gl_Position;
			static float4 vertex_input_0;
			static float2 vertex_output_0;
			static float2 vertex_input_1;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float2 vertex_input_1 : TEXCOORD0; // in_TEXCOORD0
			};

			struct Vertex_Stage_Output
			{
				float2 vertex_output_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 gl_Position : SV_Position;
			};

			void vert_main()
			{
				float2 vertex_unnamed_26 = (vertex_input_0.xy * 2.0f.xx) + (-1.0f).xx;
				gl_Position.x = vertex_unnamed_26.x;
				gl_Position.y = vertex_unnamed_26.y;
				gl_Position.z = 0.0f;
				gl_Position.w = 1.0f;
				vertex_output_0 = (vertex_input_1 * _UVScaleOffset.xy) + _UVScaleOffset.zw;
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				return stage_output;
			}


			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float4 fragment_output_0;
			static float2 fragment_input_0;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			void frag_main()
			{
				fragment_output_0 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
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
		Pass
		{
			ZTest Always
			ZWrite Off
			Cull Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 72344

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag


			float4 _UVScaleOffset;

			static float4 gl_Position;
			static float4 vertex_input_0;
			static float2 vertex_output_0;
			static float2 vertex_input_1;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float2 vertex_input_1 : TEXCOORD0; // in_TEXCOORD0
			};

			struct Vertex_Stage_Output
			{
				float2 vertex_output_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 gl_Position : SV_Position;
			};

			void vert_main()
			{
				float2 vertex_unnamed_26 = (vertex_input_0.xy * 2.0f.xx) + (-1.0f).xx;
				gl_Position.x = vertex_unnamed_26.x;
				gl_Position.y = vertex_unnamed_26.y;
				gl_Position.z = 0.0f;
				gl_Position.w = 1.0f;
				vertex_output_0 = (vertex_input_1 * _UVScaleOffset.xy) + _UVScaleOffset.zw;
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				return stage_output;
			}


			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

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
			static bool4 fragment_unnamed_23;
			static bool4 fragment_unnamed_28;
			static int4 fragment_unnamed_34;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_23 = bool4(fragment_unnamed_9.x < 0.0f.xxxx.x, fragment_unnamed_9.y < 0.0f.xxxx.y, fragment_unnamed_9.z < 0.0f.xxxx.z, fragment_unnamed_9.w < 0.0f.xxxx.w);
				fragment_unnamed_28 = bool4(0.0f.xxxx.x < fragment_unnamed_9.x, 0.0f.xxxx.y < fragment_unnamed_9.y, 0.0f.xxxx.z < fragment_unnamed_9.z, 0.0f.xxxx.w < fragment_unnamed_9.w);
				fragment_unnamed_34 = int4((uint4(fragment_unnamed_23) * uint4(4294967295u, 4294967295u, 4294967295u, 4294967295u)) | (uint4(fragment_unnamed_28) * uint4(4294967295u, 4294967295u, 4294967295u, 4294967295u)));
				fragment_unnamed_28 = bool4(fragment_unnamed_9.x == 0.0f.xxxx.x, fragment_unnamed_9.y == 0.0f.xxxx.y, fragment_unnamed_9.z == 0.0f.xxxx.z, fragment_unnamed_9.w == 0.0f.xxxx.w);
				fragment_unnamed_34 = int4(uint4(fragment_unnamed_34) | (uint4(fragment_unnamed_28) * uint4(4294967295u, 4294967295u, 4294967295u, 4294967295u)));
				fragment_unnamed_23 = bool4(fragment_unnamed_34.x == int4(0, 0, 0, 0).x, fragment_unnamed_34.y == int4(0, 0, 0, 0).y, fragment_unnamed_34.z == int4(0, 0, 0, 0).z, fragment_unnamed_34.w == int4(0, 0, 0, 0).w);
				fragment_unnamed_23.x = fragment_unnamed_23.y || fragment_unnamed_23.x;
				fragment_unnamed_23.x = fragment_unnamed_23.z || fragment_unnamed_23.x;
				fragment_unnamed_23.x = fragment_unnamed_23.w || fragment_unnamed_23.x;
				fragment_output_0 = fragment_unnamed_23.x ? 0.0f.xxxx : fragment_unnamed_9;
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
