Shader "Hidden/PostProcessing/ScreenSpaceReflections"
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
			GpuProgramID 19038

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag


			static float4 gl_Position;
			static float3 vertex_input_0;
			static float2 vertex_output_0;
			static float2 vertex_output_1;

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

			static float4 vertex_unnamed_38;
			static float4 phase0_Output0_1;

			void vert_main()
			{
				gl_Position.x = vertex_input_0.xy.x;
				gl_Position.y = vertex_input_0.xy.y;
				gl_Position.z = 0.0f;
				gl_Position.w = 1.0f;
				vertex_unnamed_38 = vertex_input_0.xyxy + 1.0f.xxxx;
				phase0_Output0_1 = vertex_unnamed_38 * 0.5f.xxxx;
				vertex_output_0 = phase0_Output0_1.xy;
				vertex_output_1 = phase0_Output0_1.zw;
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				vertex_input_0 = stage_input.vertex_input_0;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				return stage_output;
			}


			float4x4 unity_CameraInvProjection; // hlslcc_mtx4x4unity_CameraInvProjection
			float4 _ZBufferParams;
			float4 _Params;
			float4x4 _ViewMatrix; // hlslcc_mtx4x4_ViewMatrix
			float4 _ProjectionParams;
			float4x4 _ScreenSpaceProjectionMatrix; // hlslcc_mtx4x4_ScreenSpaceProjectionMatrix
			float4 _Test_TexelSize;
			float4 _Params2;
			float3 _WorldSpaceCameraPos;

			static float4 unity_CameraInvProjection__array[4];
			static float4 _ViewMatrix__array[4];
			static float4 _ScreenSpaceProjectionMatrix__array[4];
			Texture2D<float4> _CameraGBufferTexture2;
			SamplerState sampler_CameraGBufferTexture2;
			Texture2D<float4> _CameraDepthTexture;
			SamplerState sampler_CameraDepthTexture;
			Texture2D<float4> _Noise;
			SamplerState sampler_Noise;

			static float2 fragment_input_1;
			static float4 fragment_output_0;
			static float2 fragment_input_0;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float2 fragment_input_1 : TEXCOORD1; // vs_TEXCOORD1
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float fragment_unnamed_21;
			static bool fragment_unnamed_28;
			static float4 fragment_unnamed_47;
			static float4 fragment_unnamed_60;
			static float fragment_unnamed_260;
			static float4 fragment_unnamed_309;
			static float4 fragment_unnamed_373;
			static float4 fragment_unnamed_380;
			static bool fragment_unnamed_405;
			static float fragment_unnamed_413;
			static int fragment_unnamed_463;
			static int fragment_unnamed_470;
			static float2 fragment_unnamed_489;
			static float4 fragment_unnamed_589;
			static float4 fragment_unnamed_591;
			static int fragment_unnamed_597;
			static bool fragment_unnamed_607;
			static float4 fragment_unnamed_613;
			static bool fragment_unnamed_643;
			static bool fragment_unnamed_722;

			void frag_main()
			{
				fragment_unnamed_9 = _CameraGBufferTexture2.Sample(sampler_CameraGBufferTexture2, fragment_input_1);
				fragment_unnamed_21 = dot(fragment_unnamed_9, 1.0f.xxxx);
				fragment_unnamed_28 = fragment_unnamed_21 == 0.0f;
				if (fragment_unnamed_28)
				{
					fragment_output_0 = 0.0f.xxxx;
					return;
				}
				fragment_unnamed_21 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_input_0, 0.0f).x;
				float2 fragment_unnamed_54 = (fragment_input_0 * 2.0f.xx) + (-1.0f).xx;
				fragment_unnamed_47.x = fragment_unnamed_54.x;
				fragment_unnamed_47.y = fragment_unnamed_54.y;
				fragment_unnamed_60.x = fragment_unnamed_47.x * unity_CameraInvProjection__array[0].x;
				fragment_unnamed_60.y = fragment_unnamed_47.y * unity_CameraInvProjection__array[1].y;
				fragment_unnamed_60.z = (fragment_unnamed_21 * unity_CameraInvProjection__array[2].z) + unity_CameraInvProjection__array[3].z;
				fragment_unnamed_21 = (_ZBufferParams.z * fragment_unnamed_21) + _ZBufferParams.w;
				float3 fragment_unnamed_107 = fragment_unnamed_60.xyz / fragment_unnamed_21.xxx;
				fragment_unnamed_47.x = fragment_unnamed_107.x;
				fragment_unnamed_47.y = fragment_unnamed_107.y;
				fragment_unnamed_47.z = fragment_unnamed_107.z;
				fragment_unnamed_28 = fragment_unnamed_47.z < (-_Params.z);
				if (fragment_unnamed_28)
				{
					fragment_output_0 = 0.0f.xxxx;
					return;
				}
				float4 fragment_unnamed_125 = fragment_unnamed_9;
				float3 fragment_unnamed_130 = (fragment_unnamed_125.xyz * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_9.x = fragment_unnamed_130.x;
				fragment_unnamed_9.y = fragment_unnamed_130.y;
				fragment_unnamed_9.z = fragment_unnamed_130.z;
				float3 fragment_unnamed_143 = fragment_unnamed_9.yyy * _ViewMatrix__array[1].xyz;
				fragment_unnamed_60.x = fragment_unnamed_143.x;
				fragment_unnamed_60.y = fragment_unnamed_143.y;
				fragment_unnamed_60.z = fragment_unnamed_143.z;
				float4 fragment_unnamed_153 = fragment_unnamed_9;
				float3 fragment_unnamed_158 = (_ViewMatrix__array[0].xyz * fragment_unnamed_153.xxx) + fragment_unnamed_60.xyz;
				fragment_unnamed_9.x = fragment_unnamed_158.x;
				fragment_unnamed_9.y = fragment_unnamed_158.y;
				fragment_unnamed_9.w = fragment_unnamed_158.z;
				float4 fragment_unnamed_168 = fragment_unnamed_9;
				float4 fragment_unnamed_171 = fragment_unnamed_9;
				float3 fragment_unnamed_173 = (_ViewMatrix__array[2].xyz * fragment_unnamed_168.zzz) + fragment_unnamed_171.xyw;
				fragment_unnamed_9.x = fragment_unnamed_173.x;
				fragment_unnamed_9.y = fragment_unnamed_173.y;
				fragment_unnamed_9.z = fragment_unnamed_173.z;
				fragment_unnamed_21 = dot(fragment_unnamed_47.xyz, fragment_unnamed_47.xyz);
				fragment_unnamed_21 = rsqrt(fragment_unnamed_21);
				float3 fragment_unnamed_191 = fragment_unnamed_21.xxx * fragment_unnamed_47.xyz;
				fragment_unnamed_60.x = fragment_unnamed_191.x;
				fragment_unnamed_60.y = fragment_unnamed_191.y;
				fragment_unnamed_60.z = fragment_unnamed_191.z;
				fragment_unnamed_21 = dot(fragment_unnamed_60.xyz, fragment_unnamed_9.xyz);
				fragment_unnamed_21 += fragment_unnamed_21;
				float4 fragment_unnamed_206 = fragment_unnamed_9;
				float3 fragment_unnamed_214 = (fragment_unnamed_206.xyz * (-fragment_unnamed_21.xxx)) + fragment_unnamed_60.xyz;
				fragment_unnamed_9.x = fragment_unnamed_214.x;
				fragment_unnamed_9.y = fragment_unnamed_214.y;
				fragment_unnamed_9.z = fragment_unnamed_214.z;
				fragment_unnamed_21 = dot(fragment_unnamed_9.xyz, fragment_unnamed_9.xyz);
				fragment_unnamed_21 = rsqrt(fragment_unnamed_21);
				float4 fragment_unnamed_230 = fragment_unnamed_9;
				float3 fragment_unnamed_232 = fragment_unnamed_21.xxx * fragment_unnamed_230.xyz;
				fragment_unnamed_9.x = fragment_unnamed_232.x;
				fragment_unnamed_9.y = fragment_unnamed_232.y;
				fragment_unnamed_9.z = fragment_unnamed_232.z;
				fragment_unnamed_28 = 0.0f < fragment_unnamed_9.z;
				if (fragment_unnamed_28)
				{
					fragment_output_0 = 0.0f.xxxx;
					return;
				}
				fragment_unnamed_21 = (fragment_unnamed_9.z * _Params.z) + fragment_unnamed_47.z;
				fragment_unnamed_28 = (-_ProjectionParams.y) < fragment_unnamed_21;
				fragment_unnamed_260 = (-fragment_unnamed_47.z) + (-_ProjectionParams.y);
				fragment_unnamed_260 /= fragment_unnamed_9.z;
				float fragment_unnamed_274;
				if (fragment_unnamed_28)
				{
					fragment_unnamed_274 = fragment_unnamed_260;
				}
				else
				{
					fragment_unnamed_274 = _Params.z;
				}
				fragment_unnamed_21 = fragment_unnamed_274;
				float4 fragment_unnamed_282 = fragment_unnamed_9;
				float3 fragment_unnamed_289 = (fragment_unnamed_282.xyz * fragment_unnamed_21.xxx) + fragment_unnamed_47.xyz;
				fragment_unnamed_9.x = fragment_unnamed_289.x;
				fragment_unnamed_9.y = fragment_unnamed_289.y;
				fragment_unnamed_9.z = fragment_unnamed_289.z;
				float3 fragment_unnamed_302 = fragment_unnamed_47.zzz * _ScreenSpaceProjectionMatrix__array[2].xyw;
				fragment_unnamed_60.x = fragment_unnamed_302.x;
				fragment_unnamed_60.y = fragment_unnamed_302.y;
				fragment_unnamed_60.z = fragment_unnamed_302.z;
				fragment_unnamed_309.z = (_ScreenSpaceProjectionMatrix__array[0].x * fragment_unnamed_47.x) + fragment_unnamed_60.x;
				fragment_unnamed_309.w = (_ScreenSpaceProjectionMatrix__array[1].y * fragment_unnamed_47.y) + fragment_unnamed_60.y;
				float3 fragment_unnamed_333 = fragment_unnamed_9.zzz * _ScreenSpaceProjectionMatrix__array[2].xyw;
				fragment_unnamed_47.x = fragment_unnamed_333.x;
				fragment_unnamed_47.y = fragment_unnamed_333.y;
				fragment_unnamed_47.w = fragment_unnamed_333.z;
				fragment_unnamed_309.x = (_ScreenSpaceProjectionMatrix__array[0].x * fragment_unnamed_9.x) + fragment_unnamed_47.x;
				fragment_unnamed_309.y = (_ScreenSpaceProjectionMatrix__array[1].y * fragment_unnamed_9.y) + fragment_unnamed_47.y;
				float4 fragment_unnamed_359 = fragment_unnamed_60;
				float2 fragment_unnamed_361 = 1.0f.xx / fragment_unnamed_359.zz;
				fragment_unnamed_60.z = fragment_unnamed_361.x;
				fragment_unnamed_60.w = fragment_unnamed_361.y;
				float2 fragment_unnamed_368 = 1.0f.xx / fragment_unnamed_47.ww;
				fragment_unnamed_60.x = fragment_unnamed_368.x;
				fragment_unnamed_60.y = fragment_unnamed_368.y;
				fragment_unnamed_373.w = fragment_unnamed_47.z * fragment_unnamed_60.w;
				fragment_unnamed_380 = fragment_unnamed_60.wzxy * fragment_unnamed_309.wzxy;
				float2 fragment_unnamed_394 = (fragment_unnamed_309.zw * fragment_unnamed_60.zw) + (-fragment_unnamed_380.zw);
				fragment_unnamed_9.x = fragment_unnamed_394.x;
				fragment_unnamed_9.y = fragment_unnamed_394.y;
				fragment_unnamed_9.x = dot(fragment_unnamed_9.xy, fragment_unnamed_9.xy);
				fragment_unnamed_405 = 9.9999997473787516355514526367188e-05f >= fragment_unnamed_9.x;
				fragment_unnamed_9.x = float(fragment_unnamed_405);
				fragment_unnamed_413 = max(_Test_TexelSize.y, _Test_TexelSize.x);
				float4 fragment_unnamed_420 = fragment_unnamed_9;
				float2 fragment_unnamed_427 = (fragment_unnamed_420.xx * fragment_unnamed_413.xx) + fragment_unnamed_380.wz;
				fragment_unnamed_9.x = fragment_unnamed_427.x;
				fragment_unnamed_9.y = fragment_unnamed_427.y;
				float2 fragment_unnamed_440 = ((-fragment_unnamed_309.wz) * fragment_unnamed_60.wz) + fragment_unnamed_9.xy;
				fragment_unnamed_380.z = fragment_unnamed_440.x;
				fragment_unnamed_380.w = fragment_unnamed_440.y;
				fragment_unnamed_405 = abs(fragment_unnamed_380.w) < abs(fragment_unnamed_380.z);
				float4 fragment_unnamed_454;
				if (fragment_unnamed_405)
				{
					fragment_unnamed_454 = fragment_unnamed_380;
				}
				else
				{
					fragment_unnamed_454 = fragment_unnamed_380.yxwz;
				}
				fragment_unnamed_309 = fragment_unnamed_454;
				fragment_unnamed_463 = int((0.0f < fragment_unnamed_309.z) ? 4294967295u : 0u);
				fragment_unnamed_470 = int((fragment_unnamed_309.z < 0.0f) ? 4294967295u : 0u);
				fragment_unnamed_463 = (-fragment_unnamed_463) + fragment_unnamed_470;
				fragment_unnamed_380.x = float(fragment_unnamed_463);
				fragment_unnamed_413 = fragment_unnamed_380.x / fragment_unnamed_309.z;
				fragment_unnamed_489.x = (fragment_unnamed_9.z * fragment_unnamed_60.y) + (-fragment_unnamed_373.w);
				fragment_unnamed_380.w = fragment_unnamed_413 * fragment_unnamed_489.x;
				fragment_unnamed_380.y = fragment_unnamed_413 * fragment_unnamed_309.w;
				fragment_unnamed_489.x = (-fragment_unnamed_60.w) + fragment_unnamed_60.y;
				fragment_unnamed_380.z = fragment_unnamed_413 * fragment_unnamed_489.x;
				fragment_unnamed_413 = fragment_unnamed_47.z * (-0.00999999977648258209228515625f);
				fragment_unnamed_413 = min(fragment_unnamed_413, 1.0f);
				fragment_unnamed_413 = (-fragment_unnamed_413) + 1.0f;
				float2 fragment_unnamed_535 = fragment_input_0 * _Params2.yy;
				fragment_unnamed_47.x = fragment_unnamed_535.x;
				fragment_unnamed_47.y = fragment_unnamed_535.y;
				fragment_unnamed_47.z = fragment_unnamed_47.y * _Params2.x;
				fragment_unnamed_489 = fragment_unnamed_47.xz + _WorldSpaceCameraPos.xz;
				fragment_unnamed_489.x = _Noise.SampleLevel(sampler_Noise, fragment_unnamed_489, 0.0f).w;
				fragment_unnamed_413 *= _Params2.z;
				fragment_unnamed_47 = fragment_unnamed_413.xxxx * fragment_unnamed_380;
				fragment_unnamed_373.x = fragment_unnamed_309.xy.x;
				fragment_unnamed_373.y = fragment_unnamed_309.xy.y;
				fragment_unnamed_373.z = fragment_unnamed_60.w;
				fragment_unnamed_60 = (fragment_unnamed_47 * fragment_unnamed_489.xxxx) + fragment_unnamed_373;
				fragment_unnamed_309.x = asfloat(-1);
				fragment_unnamed_373.x = 0.0f;
				fragment_unnamed_373.y = 0.0f;
				fragment_unnamed_373.z = 0.0f;
				fragment_unnamed_373.w = 0.0f;
				fragment_unnamed_589 = fragment_unnamed_60;
				fragment_unnamed_591.x = 0.0f;
				fragment_unnamed_591.y = 0.0f;
				fragment_unnamed_591.z = 0.0f;
				fragment_unnamed_591.w = 0.0f;
				fragment_unnamed_489.x = 0.0f;
				fragment_unnamed_470 = 0;
				fragment_unnamed_597 = 0;
				float fragment_unnamed_650;
				float2 fragment_unnamed_662;
				while (true)
				{
					fragment_unnamed_47.x = float(fragment_unnamed_470);
					fragment_unnamed_607 = fragment_unnamed_47.x >= _Params2.w;
					fragment_unnamed_613.x = 0.0f;
					if (fragment_unnamed_607)
					{
						break;
					}
					fragment_unnamed_589 = (fragment_unnamed_380 * fragment_unnamed_413.xxxx) + fragment_unnamed_589;
					float4 fragment_unnamed_625 = fragment_unnamed_47;
					float2 fragment_unnamed_632 = (fragment_unnamed_625.wz * 0.5f.xx) + fragment_unnamed_589.wz;
					fragment_unnamed_47.x = fragment_unnamed_632.x;
					fragment_unnamed_47.y = fragment_unnamed_632.y;
					fragment_unnamed_47.x /= fragment_unnamed_47.y;
					fragment_unnamed_643 = fragment_unnamed_489.x < fragment_unnamed_47.x;
					if (fragment_unnamed_643)
					{
						fragment_unnamed_650 = fragment_unnamed_489.x;
					}
					else
					{
						fragment_unnamed_650 = fragment_unnamed_47.x;
					}
					fragment_unnamed_489.x = fragment_unnamed_650;
					if (fragment_unnamed_405)
					{
						fragment_unnamed_662 = fragment_unnamed_589.yx;
					}
					else
					{
						fragment_unnamed_662 = fragment_unnamed_589.xy;
					}
					fragment_unnamed_47.x = fragment_unnamed_662.x;
					fragment_unnamed_47.y = fragment_unnamed_662.y;
					float2 fragment_unnamed_679 = fragment_unnamed_47.xy * _Test_TexelSize.xy;
					fragment_unnamed_309.y = fragment_unnamed_679.x;
					fragment_unnamed_309.z = fragment_unnamed_679.y;
					fragment_unnamed_47.x = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_309.yz, 0.0f).x;
					fragment_unnamed_47.x = (_ZBufferParams.z * fragment_unnamed_47.x) + _ZBufferParams.w;
					fragment_unnamed_47.x = 1.0f / fragment_unnamed_47.x;
					fragment_unnamed_607 = fragment_unnamed_489.x < (-fragment_unnamed_47.x);
					fragment_unnamed_309.w = asfloat(fragment_unnamed_470 + 1);
					fragment_unnamed_613 = fragment_unnamed_607 ? fragment_unnamed_309 : 0.0f.xxxx;
					fragment_unnamed_373 = fragment_unnamed_613;
					fragment_unnamed_591 = fragment_unnamed_613;
					if (fragment_unnamed_607)
					{
						break;
					}
					fragment_unnamed_722 = fragment_unnamed_607;
					fragment_unnamed_470++;
					fragment_unnamed_373.x = 0.0f;
					fragment_unnamed_373.y = 0.0f;
					fragment_unnamed_373.z = 0.0f;
					fragment_unnamed_373.w = 0.0f;
					fragment_unnamed_591.x = 0.0f;
					fragment_unnamed_591.y = 0.0f;
					fragment_unnamed_591.z = 0.0f;
					fragment_unnamed_591.w = 0.0f;
				}
				fragment_unnamed_9 = (asint(fragment_unnamed_613.x) != 0) ? fragment_unnamed_373 : fragment_unnamed_591;
				fragment_unnamed_21 = float(asint(fragment_unnamed_9.w));
				fragment_output_0.z = fragment_unnamed_21 / _Params2.w;
				fragment_output_0.w = asfloat(asuint(fragment_unnamed_9.x) & 1065353216u);
				fragment_output_0.x = fragment_unnamed_9.yz.x;
				fragment_output_0.y = fragment_unnamed_9.yz.y;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				unity_CameraInvProjection__array[0] = float4(unity_CameraInvProjection[0][0], unity_CameraInvProjection[1][0], unity_CameraInvProjection[2][0], unity_CameraInvProjection[3][0]);
				unity_CameraInvProjection__array[1] = float4(unity_CameraInvProjection[0][1], unity_CameraInvProjection[1][1], unity_CameraInvProjection[2][1], unity_CameraInvProjection[3][1]);
				unity_CameraInvProjection__array[2] = float4(unity_CameraInvProjection[0][2], unity_CameraInvProjection[1][2], unity_CameraInvProjection[2][2], unity_CameraInvProjection[3][2]);
				unity_CameraInvProjection__array[3] = float4(unity_CameraInvProjection[0][3], unity_CameraInvProjection[1][3], unity_CameraInvProjection[2][3], unity_CameraInvProjection[3][3]);

				_ViewMatrix__array[0] = float4(_ViewMatrix[0][0], _ViewMatrix[1][0], _ViewMatrix[2][0], _ViewMatrix[3][0]);
				_ViewMatrix__array[1] = float4(_ViewMatrix[0][1], _ViewMatrix[1][1], _ViewMatrix[2][1], _ViewMatrix[3][1]);
				_ViewMatrix__array[2] = float4(_ViewMatrix[0][2], _ViewMatrix[1][2], _ViewMatrix[2][2], _ViewMatrix[3][2]);
				_ViewMatrix__array[3] = float4(_ViewMatrix[0][3], _ViewMatrix[1][3], _ViewMatrix[2][3], _ViewMatrix[3][3]);

				_ScreenSpaceProjectionMatrix__array[0] = float4(_ScreenSpaceProjectionMatrix[0][0], _ScreenSpaceProjectionMatrix[1][0], _ScreenSpaceProjectionMatrix[2][0], _ScreenSpaceProjectionMatrix[3][0]);
				_ScreenSpaceProjectionMatrix__array[1] = float4(_ScreenSpaceProjectionMatrix[0][1], _ScreenSpaceProjectionMatrix[1][1], _ScreenSpaceProjectionMatrix[2][1], _ScreenSpaceProjectionMatrix[3][1]);
				_ScreenSpaceProjectionMatrix__array[2] = float4(_ScreenSpaceProjectionMatrix[0][2], _ScreenSpaceProjectionMatrix[1][2], _ScreenSpaceProjectionMatrix[2][2], _ScreenSpaceProjectionMatrix[3][2]);
				_ScreenSpaceProjectionMatrix__array[3] = float4(_ScreenSpaceProjectionMatrix[0][3], _ScreenSpaceProjectionMatrix[1][3], _ScreenSpaceProjectionMatrix[2][3], _ScreenSpaceProjectionMatrix[3][3]);

				fragment_input_1 = stage_input.fragment_input_1;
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
			GpuProgramID 97361

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag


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
				float2 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float2 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_38;
			static float4 phase0_Output0_1;

			void vert_main()
			{
				gl_Position.x = vertex_input_0.xy.x;
				gl_Position.y = vertex_input_0.xy.y;
				gl_Position.z = 0.0f;
				gl_Position.w = 1.0f;
				vertex_unnamed_38 = vertex_input_0.xyxy + 1.0f.xxxx;
				phase0_Output0_1 = vertex_unnamed_38 * 0.5f.xxxx;
				vertex_output_1 = phase0_Output0_1.xy;
				vertex_output_0 = phase0_Output0_1.zw;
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


			float4 _Params;
			float4 _MainTex_TexelSize;

			Texture2D<float4> _Test;
			SamplerState sampler_Test;
			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float4 gl_FragCoord;
			static float4 fragment_output_0;
			static float2 fragment_input_0;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 gl_FragCoord : SV_Position;
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static uint4 fragment_unnamed_28;
			static float4 fragment_unnamed_48;
			static bool fragment_unnamed_64;
			static float3 fragment_unnamed_83;
			static float fragment_unnamed_89;
			static float3 fragment_unnamed_98;
			static float fragment_unnamed_118;
			static float fragment_unnamed_173;

			void frag_main()
			{
				float4 hlslcc_FragCoord = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
				uint2 fragment_unnamed_36 = uint2(int2(hlslcc_FragCoord.xy));
				fragment_unnamed_28.x = fragment_unnamed_36.x;
				fragment_unnamed_28.y = fragment_unnamed_36.y;
				fragment_unnamed_28.z = 0u;
				fragment_unnamed_28.w = 0u;
				fragment_unnamed_48 = _Test.Load(int3(int2(fragment_unnamed_28.xy), int(fragment_unnamed_28.w)));
				fragment_unnamed_64 = fragment_unnamed_48.w == 0.0f;
				if (fragment_unnamed_64)
				{
					fragment_output_0 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
					return;
				}
				fragment_unnamed_83 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_48.xy, 0.0f).xyz;
				fragment_unnamed_89 = max(fragment_unnamed_48.y, fragment_unnamed_48.x);
				fragment_unnamed_89 = (-fragment_unnamed_89) + 1.0f;
				fragment_unnamed_98.x = min(fragment_unnamed_48.y, fragment_unnamed_48.x);
				fragment_unnamed_89 = min(fragment_unnamed_89, fragment_unnamed_98.x);
				fragment_unnamed_89 *= 2.1917808055877685546875f;
				fragment_unnamed_89 = clamp(fragment_unnamed_89, 0.0f, 1.0f);
				fragment_unnamed_89 = rsqrt(fragment_unnamed_89);
				fragment_unnamed_89 = 1.0f / fragment_unnamed_89;
				fragment_unnamed_118 = fragment_unnamed_48.w * fragment_unnamed_89;
				float4 fragment_unnamed_123 = fragment_unnamed_48;
				float2 fragment_unnamed_127 = fragment_unnamed_123.xy + (-0.5f).xx;
				fragment_unnamed_48.x = fragment_unnamed_127.x;
				fragment_unnamed_48.y = fragment_unnamed_127.y;
				float2 fragment_unnamed_139 = abs(fragment_unnamed_48.xy) * _Params.xx;
				fragment_unnamed_98.y = fragment_unnamed_139.x;
				fragment_unnamed_98.z = fragment_unnamed_139.y;
				fragment_unnamed_48.x = _MainTex_TexelSize.z * _MainTex_TexelSize.y;
				fragment_unnamed_98.x = fragment_unnamed_48.x * fragment_unnamed_98.y;
				fragment_unnamed_48.x = dot(fragment_unnamed_98.xz, fragment_unnamed_98.xz);
				fragment_unnamed_48.x = (-fragment_unnamed_48.x) + 1.0f;
				fragment_unnamed_48.x = max(fragment_unnamed_48.x, 0.0f);
				fragment_unnamed_173 = fragment_unnamed_48.x * fragment_unnamed_48.x;
				fragment_unnamed_173 *= fragment_unnamed_173;
				fragment_unnamed_48.x = fragment_unnamed_173 * fragment_unnamed_48.x;
				fragment_unnamed_48.x *= fragment_unnamed_118;
				float3 fragment_unnamed_195 = fragment_unnamed_48.xxx * fragment_unnamed_83;
				fragment_output_0.x = fragment_unnamed_195.x;
				fragment_output_0.y = fragment_unnamed_195.y;
				fragment_output_0.z = fragment_unnamed_195.z;
				fragment_output_0.w = fragment_unnamed_48.z;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				gl_FragCoord = stage_input.gl_FragCoord;
				gl_FragCoord.w = 1.0 / gl_FragCoord.w;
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
			GpuProgramID 157759

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag


			static float4 gl_Position;
			static float3 vertex_input_0;
			static float2 vertex_output_0;
			static float2 vertex_output_1;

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

			static float4 vertex_unnamed_38;
			static float4 phase0_Output0_1;

			void vert_main()
			{
				gl_Position.x = vertex_input_0.xy.x;
				gl_Position.y = vertex_input_0.xy.y;
				gl_Position.z = 0.0f;
				gl_Position.w = 1.0f;
				vertex_unnamed_38 = vertex_input_0.xyxy + 1.0f.xxxx;
				phase0_Output0_1 = vertex_unnamed_38 * 0.5f.xxxx;
				vertex_output_0 = phase0_Output0_1.xy;
				vertex_output_1 = phase0_Output0_1.zw;
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				vertex_input_0 = stage_input.vertex_input_0;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				return stage_output;
			}


			float4 _MainTex_TexelSize;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;
			Texture2D<float4> _CameraMotionVectorsTexture;
			SamplerState sampler_CameraMotionVectorsTexture;
			Texture2D<float4> _History;
			SamplerState sampler_History;

			static float2 fragment_input_0;
			static float2 fragment_input_1;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float2 fragment_input_1 : TEXCOORD1; // vs_TEXCOORD1
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float4 fragment_unnamed_37;
			static float4 fragment_unnamed_50;
			static float4 fragment_unnamed_66;
			static float2 fragment_unnamed_88;
			static float4 fragment_unnamed_98;
			static float fragment_unnamed_247;

			void frag_main()
			{
				fragment_unnamed_9.z = 0.0f;
				float3 fragment_unnamed_20 = -_MainTex_TexelSize.xyy;
				fragment_unnamed_9.x = fragment_unnamed_20.x;
				fragment_unnamed_9.y = fragment_unnamed_20.y;
				fragment_unnamed_9.w = fragment_unnamed_20.z;
				fragment_unnamed_9 += fragment_input_0.xyxy;
				fragment_unnamed_37 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_9.xy, 0.0f);
				fragment_unnamed_9 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_9.zw, 0.0f);
				fragment_unnamed_50 = min(fragment_unnamed_9, fragment_unnamed_37);
				fragment_unnamed_9 = max(fragment_unnamed_9, fragment_unnamed_37);
				fragment_unnamed_37 = (_MainTex_TexelSize.xyxy * float4(1.0f, -1.0f, -1.0f, 1.0f)) + fragment_input_0.xyxy;
				fragment_unnamed_66 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_37.xy, 0.0f);
				fragment_unnamed_37 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_37.zw, 0.0f);
				fragment_unnamed_50 = min(fragment_unnamed_50, fragment_unnamed_66);
				fragment_unnamed_9 = max(fragment_unnamed_9, fragment_unnamed_66);
				fragment_unnamed_66.x = -_MainTex_TexelSize.x;
				fragment_unnamed_66.y = 0.0f;
				fragment_unnamed_88.y = 0.0f;
				float4 fragment_unnamed_90 = fragment_unnamed_66;
				float2 fragment_unnamed_93 = fragment_unnamed_90.xy + fragment_input_0;
				fragment_unnamed_66.x = fragment_unnamed_93.x;
				fragment_unnamed_66.y = fragment_unnamed_93.y;
				fragment_unnamed_98 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_66.xy, 0.0f);
				fragment_unnamed_50 = min(fragment_unnamed_50, fragment_unnamed_98);
				fragment_unnamed_9 = max(fragment_unnamed_9, fragment_unnamed_98);
				fragment_unnamed_88.x = _MainTex_TexelSize.x;
				float2 fragment_unnamed_114 = fragment_unnamed_88 + fragment_input_0;
				fragment_unnamed_66.x = fragment_unnamed_114.x;
				fragment_unnamed_66.y = fragment_unnamed_114.y;
				fragment_unnamed_66 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_66.xy, 0.0f);
				fragment_unnamed_50 = min(fragment_unnamed_50, fragment_unnamed_66);
				fragment_unnamed_9 = max(fragment_unnamed_9, fragment_unnamed_66);
				fragment_unnamed_9 = max(fragment_unnamed_37, fragment_unnamed_9);
				fragment_unnamed_37 = min(fragment_unnamed_37, fragment_unnamed_50);
				fragment_unnamed_50.x = 0.0f;
				fragment_unnamed_50.y = _MainTex_TexelSize.y;
				float4 fragment_unnamed_139 = fragment_unnamed_50;
				float2 fragment_unnamed_142 = fragment_unnamed_139.xy + fragment_input_0;
				fragment_unnamed_50.x = fragment_unnamed_142.x;
				fragment_unnamed_50.y = fragment_unnamed_142.y;
				fragment_unnamed_50 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_50.xy, 0.0f);
				fragment_unnamed_37 = min(fragment_unnamed_37, fragment_unnamed_50);
				fragment_unnamed_9 = max(fragment_unnamed_9, fragment_unnamed_50);
				float2 fragment_unnamed_160 = fragment_input_0 + _MainTex_TexelSize.xy;
				fragment_unnamed_50.x = fragment_unnamed_160.x;
				fragment_unnamed_50.y = fragment_unnamed_160.y;
				fragment_unnamed_50 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_50.xy, 0.0f);
				fragment_unnamed_37 = min(fragment_unnamed_37, fragment_unnamed_50);
				fragment_unnamed_9 = max(fragment_unnamed_9, fragment_unnamed_50);
				fragment_unnamed_50 = _MainTex.SampleLevel(sampler_MainTex, fragment_input_1, 0.0f);
				fragment_unnamed_37 = min(fragment_unnamed_37, fragment_unnamed_50);
				float2 fragment_unnamed_186 = _CameraMotionVectorsTexture.SampleLevel(sampler_CameraMotionVectorsTexture, fragment_input_1, 0.0f).xy;
				fragment_unnamed_66.x = fragment_unnamed_186.x;
				fragment_unnamed_66.y = fragment_unnamed_186.y;
				fragment_unnamed_88 = (-fragment_unnamed_66.xy) + fragment_input_0;
				fragment_unnamed_66.x = dot(fragment_unnamed_66.xy, fragment_unnamed_66.xy);
				fragment_unnamed_66.x = sqrt(fragment_unnamed_66.x);
				fragment_unnamed_66.x = ((-_MainTex_TexelSize.z) * 0.00200000009499490261077880859375f) + fragment_unnamed_66.x;
				fragment_unnamed_98 = _History.SampleLevel(sampler_History, fragment_unnamed_88, 0.0f);
				fragment_unnamed_37 = max(fragment_unnamed_37, fragment_unnamed_98);
				fragment_unnamed_9 = max(fragment_unnamed_9, fragment_unnamed_50);
				fragment_unnamed_9 = min(fragment_unnamed_9, fragment_unnamed_37);
				fragment_unnamed_37.x = _MainTex_TexelSize.z * 0.00150000001303851604461669921875f;
				fragment_unnamed_37.x = 1.0f / fragment_unnamed_37.x;
				fragment_unnamed_37.x *= fragment_unnamed_66.x;
				fragment_unnamed_37.x = clamp(fragment_unnamed_37.x, 0.0f, 1.0f);
				fragment_unnamed_247 = (fragment_unnamed_37.x * (-2.0f)) + 3.0f;
				fragment_unnamed_37.x *= fragment_unnamed_37.x;
				fragment_unnamed_37.x *= fragment_unnamed_247;
				fragment_unnamed_37.x = min(fragment_unnamed_37.x, 1.0f);
				fragment_unnamed_50.w = fragment_unnamed_37.x * 0.85000002384185791015625f;
				fragment_unnamed_37 = fragment_unnamed_9 + (-fragment_unnamed_50);
				fragment_unnamed_9.x = (fragment_unnamed_9.w * (-25.0f)) + 0.949999988079071044921875f;
				fragment_unnamed_9.x = max(fragment_unnamed_9.x, 0.699999988079071044921875f);
				fragment_unnamed_9.x = min(fragment_unnamed_9.x, 0.949999988079071044921875f);
				fragment_output_0 = (fragment_unnamed_9.xxxx * fragment_unnamed_37) + fragment_unnamed_50;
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
			GpuProgramID 209716

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag


			static float4 gl_Position;
			static float3 vertex_input_0;
			static float2 vertex_output_0;
			static float2 vertex_output_1;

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

			static float4 vertex_unnamed_38;
			static float4 phase0_Output0_1;

			void vert_main()
			{
				gl_Position.x = vertex_input_0.xy.x;
				gl_Position.y = vertex_input_0.xy.y;
				gl_Position.z = 0.0f;
				gl_Position.w = 1.0f;
				vertex_unnamed_38 = vertex_input_0.xyxy + 1.0f.xxxx;
				phase0_Output0_1 = vertex_unnamed_38 * 0.5f.xxxx;
				vertex_output_0 = phase0_Output0_1.xy;
				vertex_output_1 = phase0_Output0_1.zw;
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				vertex_input_0 = stage_input.vertex_input_0;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				return stage_output;
			}


			float4 _ZBufferParams;
			float4x4 unity_CameraInvProjection; // hlslcc_mtx4x4unity_CameraInvProjection
			float4x4 _InverseViewMatrix; // hlslcc_mtx4x4_InverseViewMatrix
			float4 _Params;

			static float4 unity_CameraInvProjection__array[4];
			static float4 _InverseViewMatrix__array[4];
			Texture2D<float4> _CameraDepthTexture;
			SamplerState sampler_CameraDepthTexture;
			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;
			Texture2D<float4> _CameraGBufferTexture0;
			SamplerState sampler_CameraGBufferTexture0;
			Texture2D<float4> _CameraGBufferTexture1;
			SamplerState sampler_CameraGBufferTexture1;
			Texture2D<float4> _CameraGBufferTexture2;
			SamplerState sampler_CameraGBufferTexture2;
			Texture2D<float4> _Resolve;
			SamplerState sampler_Resolve;
			Texture2D<float4> _CameraReflectionsTexture;
			SamplerState sampler_CameraReflectionsTexture;

			static float4 gl_FragCoord;
			static float2 fragment_input_1;
			static float4 fragment_output_0;
			static float2 fragment_input_0;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float2 fragment_input_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 gl_FragCoord : SV_Position;
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_27;
			static bool fragment_unnamed_62;
			static uint4 fragment_unnamed_79;
			static float fragment_unnamed_95;
			static float4 fragment_unnamed_108;
			static float fragment_unnamed_130;
			static float3 fragment_unnamed_150;
			static float2 fragment_unnamed_158;
			static float4 fragment_unnamed_164;
			static float fragment_unnamed_268;
			static float4 fragment_unnamed_278;
			static float fragment_unnamed_288;
			static float3 fragment_unnamed_324;
			static float fragment_unnamed_341;
			static float fragment_unnamed_430;
			static float fragment_unnamed_449;

			void frag_main()
			{
				float4 hlslcc_FragCoord = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
				fragment_unnamed_27.x = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_input_1, 0.0f).x;
				fragment_unnamed_27.x = (_ZBufferParams.x * fragment_unnamed_27.x) + _ZBufferParams.y;
				fragment_unnamed_27.x = 1.0f / fragment_unnamed_27.x;
				fragment_unnamed_62 = 0.999000012874603271484375f < fragment_unnamed_27.x;
				if (fragment_unnamed_62)
				{
					fragment_output_0 = _MainTex.Sample(sampler_MainTex, fragment_input_1);
					return;
				}
				uint2 fragment_unnamed_86 = uint2(int2(hlslcc_FragCoord.xy));
				fragment_unnamed_79.x = fragment_unnamed_86.x;
				fragment_unnamed_79.y = fragment_unnamed_86.y;
				fragment_unnamed_79.z = 0u;
				fragment_unnamed_79.w = 0u;
				fragment_unnamed_95 = _CameraGBufferTexture0.Load(int3(int2(fragment_unnamed_79.xy), int(fragment_unnamed_79.w))).w;
				fragment_unnamed_108 = _CameraGBufferTexture1.Load(int3(int2(fragment_unnamed_79.xy), int(fragment_unnamed_79.w)));
				fragment_unnamed_27 = _CameraGBufferTexture2.Load(int3(int2(fragment_unnamed_79.xy), int(fragment_unnamed_79.w))).xyz;
				fragment_unnamed_130 = max(fragment_unnamed_108.y, fragment_unnamed_108.x);
				fragment_unnamed_130 = max(fragment_unnamed_108.z, fragment_unnamed_130);
				fragment_unnamed_130 = (-fragment_unnamed_130) + 1.0f;
				fragment_unnamed_27 = (fragment_unnamed_27 * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_150.x = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_input_0, 0.0f).x;
				fragment_unnamed_158 = (fragment_input_0 * 2.0f.xx) + (-1.0f).xx;
				fragment_unnamed_164.x = fragment_unnamed_158.x * unity_CameraInvProjection__array[0].x;
				fragment_unnamed_164.y = fragment_unnamed_158.y * unity_CameraInvProjection__array[1].y;
				fragment_unnamed_164.z = (fragment_unnamed_150.x * unity_CameraInvProjection__array[2].z) + unity_CameraInvProjection__array[3].z;
				fragment_unnamed_150.x = (_ZBufferParams.z * fragment_unnamed_150.x) + _ZBufferParams.w;
				fragment_unnamed_150 = fragment_unnamed_164.xyz / fragment_unnamed_150.xxx;
				fragment_unnamed_164.x = dot(fragment_unnamed_150, fragment_unnamed_150);
				fragment_unnamed_164.x = rsqrt(fragment_unnamed_164.x);
				fragment_unnamed_150 *= fragment_unnamed_164.xxx;
				float3 fragment_unnamed_226 = fragment_unnamed_150.yyy * _InverseViewMatrix__array[1].xyz;
				fragment_unnamed_164.x = fragment_unnamed_226.x;
				fragment_unnamed_164.y = fragment_unnamed_226.y;
				fragment_unnamed_164.z = fragment_unnamed_226.z;
				float4 fragment_unnamed_239 = fragment_unnamed_164;
				float3 fragment_unnamed_241 = (_InverseViewMatrix__array[0].xyz * fragment_unnamed_150.xxx) + fragment_unnamed_239.xyz;
				fragment_unnamed_164.x = fragment_unnamed_241.x;
				fragment_unnamed_164.y = fragment_unnamed_241.y;
				fragment_unnamed_164.z = fragment_unnamed_241.z;
				fragment_unnamed_150 = (_InverseViewMatrix__array[2].xyz * fragment_unnamed_150.zzz) + fragment_unnamed_164.xyz;
				fragment_unnamed_164.x = (-fragment_unnamed_108.w) + 1.0f;
				fragment_unnamed_164.x *= fragment_unnamed_164.x;
				fragment_unnamed_268 = _Params.w + (-1.0f);
				fragment_unnamed_268 = (fragment_unnamed_164.x * fragment_unnamed_268) + 1.0f;
				fragment_unnamed_278 = _Resolve.SampleLevel(sampler_Resolve, fragment_input_1, fragment_unnamed_268);
				fragment_unnamed_268 = dot(-fragment_unnamed_150, fragment_unnamed_27);
				fragment_unnamed_288 = fragment_unnamed_268 + fragment_unnamed_268;
				fragment_unnamed_27 = (fragment_unnamed_27 * (-fragment_unnamed_288.xxx)) + (-fragment_unnamed_150);
				fragment_unnamed_288 = dot(fragment_unnamed_27, fragment_unnamed_27);
				fragment_unnamed_288 = rsqrt(fragment_unnamed_288);
				fragment_unnamed_27 *= fragment_unnamed_288.xxx;
				fragment_unnamed_27.x = dot(-fragment_unnamed_150, fragment_unnamed_27);
				fragment_unnamed_27.x += fragment_unnamed_27.x;
				fragment_unnamed_27.x = clamp(fragment_unnamed_27.x, 0.0f, 1.0f);
				fragment_unnamed_324.x = max(fragment_unnamed_164.x, 0.00200000009499490261077880859375f);
				fragment_unnamed_324.x = (fragment_unnamed_324.x * fragment_unnamed_324.x) + 1.0f;
				fragment_unnamed_324.x = 1.0f / fragment_unnamed_324.x;
				fragment_unnamed_341 = (-fragment_unnamed_130) + fragment_unnamed_108.w;
				fragment_unnamed_341 += 1.0f;
				fragment_unnamed_341 = clamp(fragment_unnamed_341, 0.0f, 1.0f);
				fragment_unnamed_150 = fragment_unnamed_278.xyz * fragment_unnamed_324.xxx;
				fragment_unnamed_324.x = (-abs(fragment_unnamed_268)) + 1.0f;
				fragment_unnamed_130 = fragment_unnamed_324.x * fragment_unnamed_324.x;
				fragment_unnamed_130 *= fragment_unnamed_130;
				fragment_unnamed_324.x *= fragment_unnamed_130;
				float3 fragment_unnamed_379 = (-fragment_unnamed_108.xyz) + fragment_unnamed_341.xxx;
				fragment_unnamed_164.x = fragment_unnamed_379.x;
				fragment_unnamed_164.y = fragment_unnamed_379.y;
				fragment_unnamed_164.z = fragment_unnamed_379.z;
				fragment_unnamed_324 = (fragment_unnamed_324.xxx * fragment_unnamed_164.xyz) + fragment_unnamed_108.xyz;
				float3 fragment_unnamed_398 = _CameraReflectionsTexture.Sample(sampler_CameraReflectionsTexture, fragment_input_1).xyz;
				fragment_unnamed_108.x = fragment_unnamed_398.x;
				fragment_unnamed_108.y = fragment_unnamed_398.y;
				fragment_unnamed_108.z = fragment_unnamed_398.z;
				fragment_unnamed_164 = _MainTex.Sample(sampler_MainTex, fragment_input_1);
				float4 fragment_unnamed_411 = fragment_unnamed_164;
				float3 fragment_unnamed_413 = (-fragment_unnamed_108.xyz) + fragment_unnamed_411.xyz;
				fragment_unnamed_164.x = fragment_unnamed_413.x;
				fragment_unnamed_164.y = fragment_unnamed_413.y;
				fragment_unnamed_164.z = fragment_unnamed_413.z;
				float4 fragment_unnamed_420 = fragment_unnamed_164;
				float3 fragment_unnamed_423 = max(fragment_unnamed_420.xyz, 0.0f.xxx);
				fragment_unnamed_164.x = fragment_unnamed_423.x;
				fragment_unnamed_164.y = fragment_unnamed_423.y;
				fragment_unnamed_164.z = fragment_unnamed_423.z;
				fragment_unnamed_430 = fragment_unnamed_278.w * fragment_unnamed_278.w;
				fragment_unnamed_278.x = fragment_unnamed_430 * 3.0f;
				fragment_unnamed_430 = (fragment_unnamed_430 * 3.0f) + (-0.5f);
				fragment_unnamed_430 += fragment_unnamed_430;
				fragment_unnamed_430 = clamp(fragment_unnamed_430, 0.0f, 1.0f);
				fragment_unnamed_449 = (fragment_unnamed_430 * (-2.0f)) + 3.0f;
				fragment_unnamed_430 *= fragment_unnamed_430;
				fragment_unnamed_430 *= fragment_unnamed_449;
				fragment_unnamed_430 *= fragment_unnamed_278.x;
				fragment_unnamed_430 *= _Params.y;
				fragment_unnamed_430 = clamp(fragment_unnamed_430, 0.0f, 1.0f);
				fragment_unnamed_430 = (-fragment_unnamed_430) + 1.0f;
				fragment_unnamed_27.x *= fragment_unnamed_430;
				fragment_unnamed_324 = (fragment_unnamed_150 * fragment_unnamed_324) + (-fragment_unnamed_108.xyz);
				fragment_unnamed_27 = (fragment_unnamed_27.xxx * fragment_unnamed_324) + fragment_unnamed_108.xyz;
				float3 fragment_unnamed_498 = (fragment_unnamed_27 * fragment_unnamed_95.xxx) + fragment_unnamed_164.xyz;
				fragment_output_0.x = fragment_unnamed_498.x;
				fragment_output_0.y = fragment_unnamed_498.y;
				fragment_output_0.z = fragment_unnamed_498.z;
				fragment_output_0.w = fragment_unnamed_164.w;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				unity_CameraInvProjection__array[0] = float4(unity_CameraInvProjection[0][0], unity_CameraInvProjection[1][0], unity_CameraInvProjection[2][0], unity_CameraInvProjection[3][0]);
				unity_CameraInvProjection__array[1] = float4(unity_CameraInvProjection[0][1], unity_CameraInvProjection[1][1], unity_CameraInvProjection[2][1], unity_CameraInvProjection[3][1]);
				unity_CameraInvProjection__array[2] = float4(unity_CameraInvProjection[0][2], unity_CameraInvProjection[1][2], unity_CameraInvProjection[2][2], unity_CameraInvProjection[3][2]);
				unity_CameraInvProjection__array[3] = float4(unity_CameraInvProjection[0][3], unity_CameraInvProjection[1][3], unity_CameraInvProjection[2][3], unity_CameraInvProjection[3][3]);

				_InverseViewMatrix__array[0] = float4(_InverseViewMatrix[0][0], _InverseViewMatrix[1][0], _InverseViewMatrix[2][0], _InverseViewMatrix[3][0]);
				_InverseViewMatrix__array[1] = float4(_InverseViewMatrix[0][1], _InverseViewMatrix[1][1], _InverseViewMatrix[2][1], _InverseViewMatrix[3][1]);
				_InverseViewMatrix__array[2] = float4(_InverseViewMatrix[0][2], _InverseViewMatrix[1][2], _InverseViewMatrix[2][2], _InverseViewMatrix[3][2]);
				_InverseViewMatrix__array[3] = float4(_InverseViewMatrix[0][3], _InverseViewMatrix[1][3], _InverseViewMatrix[2][3], _InverseViewMatrix[3][3]);

				gl_FragCoord = stage_input.gl_FragCoord;
				gl_FragCoord.w = 1.0 / gl_FragCoord.w;
				fragment_input_1 = stage_input.fragment_input_1;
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
