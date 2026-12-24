Shader "Hidden/PostProcessing/Debug/Vectorscope"
{
	Properties
	{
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
			GpuProgramID 51702

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag


			float _RenderViewportScaleFactor;

			static float4 gl_Position;
			static float3 vertex_input_0;
			static float2 vertex_output_1;
			static float2 vertex_output_0;

			struct Vertex_Stage_Input
			{
				float3 vertex_input_0 : POSITION0; // in_POSITION0
			};

			struct Vertex_Stage_Output
			{
				float2 vertex_output_0 : TEXCOORD0; // vs_TEXCOORD0
				float2 vertex_output_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 gl_Position : SV_Position;
			};

			static float2 vertex_unnamed_38;

			void vert_main()
			{
				gl_Position.x = vertex_input_0.xy.x;
				gl_Position.y = vertex_input_0.xy.y;
				gl_Position.z = 0.0f;
				gl_Position.w = 1.0f;
				vertex_unnamed_38 = vertex_input_0.xy + 1.0f.xx;
				vertex_unnamed_38 *= 0.5f.xx;
				vertex_output_1 = vertex_unnamed_38 * _RenderViewportScaleFactor.xx;
				vertex_output_0 = (vertex_input_0.xy * 0.5f.xx) + 0.5f.xx;
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				vertex_input_0 = stage_input.vertex_input_0;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_1 = vertex_output_1;
				stage_output.vertex_output_0 = vertex_output_0;
				return stage_output;
			}


			float3 _Params;

			struct _VectorscopeBuffer_type
			{
				uint value[1];
			};

			ByteAddressBuffer fragment_unnamed_65;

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
			static float2 fragment_unnamed_25;
			static uint2 fragment_unnamed_37;
			static float3 fragment_unnamed_92;
			static float fragment_unnamed_105;

			void frag_main()
			{
				fragment_unnamed_9 = (fragment_input_0.xyxy * float4(-1.0f, 1.0f, -1.0f, 1.0f)) + float4(0.5f, -0.5f, 1.0f, 0.0f);
				fragment_unnamed_25 = fragment_unnamed_9.zw * _Params.xy;
				fragment_unnamed_37 = uint2(fragment_unnamed_25);
				fragment_unnamed_25 = float2(fragment_unnamed_37);
				fragment_unnamed_25.x = (fragment_unnamed_25.y * _Params.x) + fragment_unnamed_25.x;
				fragment_unnamed_37.x = uint(fragment_unnamed_25.x);
				fragment_unnamed_37.x = fragment_unnamed_65.Load<uint>(fragment_unnamed_37.x * 4 + 0);
				fragment_unnamed_25.x = float(fragment_unnamed_37.x);
				fragment_unnamed_25.x = (fragment_unnamed_25.x * _Params.z) + (-0.0040000001899898052215576171875f);
				fragment_unnamed_25.x = max(fragment_unnamed_25.x, 0.0f);
				float2 fragment_unnamed_100 = (fragment_unnamed_25.xx * 6.19999980926513671875f.xx) + float2(0.5f, 1.7000000476837158203125f);
				fragment_unnamed_92.x = fragment_unnamed_100.x;
				fragment_unnamed_92.y = fragment_unnamed_100.y;
				fragment_unnamed_105 = fragment_unnamed_25.x * fragment_unnamed_92.x;
				fragment_unnamed_25.x = (fragment_unnamed_25.x * fragment_unnamed_92.y) + 0.0599999986588954925537109375f;
				fragment_unnamed_25.x = fragment_unnamed_105 / fragment_unnamed_25.x;
				fragment_unnamed_25.x *= fragment_unnamed_25.x;
				fragment_unnamed_25.x = min(fragment_unnamed_25.x, 1.0f);
				fragment_unnamed_9.x = ((-fragment_unnamed_9.x) * 0.3440000116825103759765625f) + 0.5f;
				fragment_unnamed_92.y = ((-fragment_unnamed_9.y) * 0.7139999866485595703125f) + fragment_unnamed_9.x;
				float2 fragment_unnamed_159 = (fragment_input_0.yx * float2(1.40299999713897705078125f, 1.7730000019073486328125f)) + float2(-0.201499998569488525390625f, -0.38650000095367431640625f);
				fragment_unnamed_92.x = fragment_unnamed_159.x;
				fragment_unnamed_92.z = fragment_unnamed_159.y;
				float3 fragment_unnamed_172 = (fragment_unnamed_25.xxx * (-fragment_unnamed_92)) + fragment_unnamed_92;
				fragment_output_0.x = fragment_unnamed_172.x;
				fragment_output_0.y = fragment_unnamed_172.y;
				fragment_output_0.z = fragment_unnamed_172.z;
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
