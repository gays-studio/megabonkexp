Shader "Hidden/PostProcessing/Debug/Waveform"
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
			GpuProgramID 16772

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

			struct _WaveformBuffer_type
			{
				uint value[4];
			};

			ByteAddressBuffer fragment_unnamed_73;

			static float4 gl_FragCoord;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float4 gl_FragCoord : SV_Position;
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static uint3 fragment_unnamed_28;
			static float4 fragment_unnamed_42;
			static float3 fragment_unnamed_102;
			static float3 fragment_unnamed_176;

			void frag_main()
			{
				float4 hlslcc_FragCoord = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
				uint2 fragment_unnamed_33 = uint2(hlslcc_FragCoord.xy);
				fragment_unnamed_28.x = fragment_unnamed_33.x;
				fragment_unnamed_28.y = fragment_unnamed_33.y;
				float2 fragment_unnamed_45 = float2(fragment_unnamed_28.xy);
				fragment_unnamed_42.x = fragment_unnamed_45.x;
				fragment_unnamed_42.y = fragment_unnamed_45.y;
				fragment_unnamed_42.x = (fragment_unnamed_42.x * _Params.y) + fragment_unnamed_42.y;
				fragment_unnamed_28.x = uint(fragment_unnamed_42.x);
				fragment_unnamed_28 = uint3(fragment_unnamed_73.Load<uint>(fragment_unnamed_28.x * 16 + 0), fragment_unnamed_73.Load<uint>(fragment_unnamed_28.x * 16 + 4), fragment_unnamed_73.Load<uint>(fragment_unnamed_28.x * 16 + 8));
				float3 fragment_unnamed_93 = float3(fragment_unnamed_28);
				fragment_unnamed_42.x = fragment_unnamed_93.x;
				fragment_unnamed_42.y = fragment_unnamed_93.y;
				fragment_unnamed_42.z = fragment_unnamed_93.z;
				fragment_unnamed_102 = fragment_unnamed_42.yyy * float3(0.0199999995529651641845703125f, 1.10000002384185791015625f, 0.0500000007450580596923828125f);
				float4 fragment_unnamed_110 = fragment_unnamed_42;
				float3 fragment_unnamed_117 = (fragment_unnamed_110.xxx * float3(1.39999997615814208984375f, 0.02999999932944774627685546875f, 0.0199999995529651641845703125f)) + fragment_unnamed_102;
				fragment_unnamed_42.x = fragment_unnamed_117.x;
				fragment_unnamed_42.y = fragment_unnamed_117.y;
				fragment_unnamed_42.w = fragment_unnamed_117.z;
				float4 fragment_unnamed_124 = fragment_unnamed_42;
				float4 fragment_unnamed_131 = fragment_unnamed_42;
				float3 fragment_unnamed_133 = (fragment_unnamed_124.zzz * float3(0.0f, 0.25f, 1.5f)) + fragment_unnamed_131.xyw;
				fragment_unnamed_42.x = fragment_unnamed_133.x;
				fragment_unnamed_42.y = fragment_unnamed_133.y;
				fragment_unnamed_42.z = fragment_unnamed_133.z;
				float4 fragment_unnamed_140 = fragment_unnamed_42;
				float3 fragment_unnamed_147 = (fragment_unnamed_140.xyz * _Params.zzz) + (-0.0040000001899898052215576171875f).xxx;
				fragment_unnamed_42.x = fragment_unnamed_147.x;
				fragment_unnamed_42.y = fragment_unnamed_147.y;
				fragment_unnamed_42.z = fragment_unnamed_147.z;
				float4 fragment_unnamed_154 = fragment_unnamed_42;
				float3 fragment_unnamed_157 = max(fragment_unnamed_154.xyz, 0.0f.xxx);
				fragment_unnamed_42.x = fragment_unnamed_157.x;
				fragment_unnamed_42.y = fragment_unnamed_157.y;
				fragment_unnamed_42.z = fragment_unnamed_157.z;
				fragment_unnamed_102 = (fragment_unnamed_42.xyz * 6.19999980926513671875f.xxx) + 0.5f.xxx;
				fragment_unnamed_102 = fragment_unnamed_42.xyz * fragment_unnamed_102;
				fragment_unnamed_176 = (fragment_unnamed_42.xyz * 6.19999980926513671875f.xxx) + 1.7000000476837158203125f.xxx;
				float4 fragment_unnamed_183 = fragment_unnamed_42;
				float3 fragment_unnamed_189 = (fragment_unnamed_183.xyz * fragment_unnamed_176) + 0.0599999986588954925537109375f.xxx;
				fragment_unnamed_42.x = fragment_unnamed_189.x;
				fragment_unnamed_42.y = fragment_unnamed_189.y;
				fragment_unnamed_42.z = fragment_unnamed_189.z;
				float4 fragment_unnamed_197 = fragment_unnamed_42;
				float3 fragment_unnamed_199 = fragment_unnamed_102 / fragment_unnamed_197.xyz;
				fragment_unnamed_42.x = fragment_unnamed_199.x;
				fragment_unnamed_42.y = fragment_unnamed_199.y;
				fragment_unnamed_42.z = fragment_unnamed_199.z;
				float4 fragment_unnamed_206 = fragment_unnamed_42;
				float4 fragment_unnamed_208 = fragment_unnamed_42;
				float3 fragment_unnamed_210 = fragment_unnamed_206.xyz * fragment_unnamed_208.xyz;
				fragment_unnamed_42.x = fragment_unnamed_210.x;
				fragment_unnamed_42.y = fragment_unnamed_210.y;
				fragment_unnamed_42.z = fragment_unnamed_210.z;
				float3 fragment_unnamed_222 = min(fragment_unnamed_42.xyz, 1.0f.xxx);
				fragment_output_0.x = fragment_unnamed_222.x;
				fragment_output_0.y = fragment_unnamed_222.y;
				fragment_output_0.z = fragment_unnamed_222.z;
				fragment_output_0.w = 1.0f;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				gl_FragCoord = stage_input.gl_FragCoord;
				gl_FragCoord.w = 1.0 / gl_FragCoord.w;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				return stage_output;
			}


			ENDHLSL
		}
	}
}
