Shader "Hidden/PostProcessing/Lut2DBaker"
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
			GpuProgramID 13631

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag


			float _RenderViewportScaleFactor;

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
				float2 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float2 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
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
				vertex_output_0 = vertex_unnamed_38 * _RenderViewportScaleFactor.xx;
				vertex_output_1 = (vertex_input_0.xy * 0.5f.xx) + 0.5f.xx;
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


			float4 _Lut2D_Params;
			float _Brightness;
			float3 _HueSatCon;
			float3 _ColorBalance;
			float3 _ColorFilter;
			float3 _ChannelMixerRed;
			float3 _ChannelMixerGreen;
			float3 _ChannelMixerBlue;
			float3 _Gain;
			float3 _Lift;
			float3 _InvGamma;

			Texture2D<float4> _Curves;
			SamplerState sampler_Curves;

			static float2 fragment_input_0;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float4 fragment_unnamed_28;
			static bool fragment_unnamed_294;
			static float fragment_unnamed_300;
			static float4 fragment_unnamed_309;
			static float4 fragment_unnamed_346;
			static float fragment_unnamed_386;
			static float3 fragment_unnamed_394;
			static float2 fragment_unnamed_418;
			static float4 fragment_unnamed_428;
			static float4 fragment_unnamed_436;
			static bool fragment_unnamed_468;
			static bool fragment_unnamed_483;
			static float2 fragment_unnamed_522;

			void frag_main()
			{
				float2 fragment_unnamed_19 = fragment_input_0 + (-_Lut2D_Params.yz);
				fragment_unnamed_9.y = fragment_unnamed_19.x;
				fragment_unnamed_9.z = fragment_unnamed_19.y;
				fragment_unnamed_28.x = fragment_unnamed_9.y * _Lut2D_Params.x;
				fragment_unnamed_9.x = frac(fragment_unnamed_28.x);
				fragment_unnamed_28.x = fragment_unnamed_9.x / _Lut2D_Params.x;
				fragment_unnamed_9.w = fragment_unnamed_9.y + (-fragment_unnamed_28.x);
				float4 fragment_unnamed_56 = fragment_unnamed_9;
				float3 fragment_unnamed_60 = fragment_unnamed_56.xzw * _Lut2D_Params.www;
				fragment_unnamed_9.x = fragment_unnamed_60.x;
				fragment_unnamed_9.y = fragment_unnamed_60.y;
				fragment_unnamed_9.z = fragment_unnamed_60.z;
				float4 fragment_unnamed_67 = fragment_unnamed_9;
				float3 fragment_unnamed_75 = (fragment_unnamed_67.xyz * _Brightness.xxx) + (-0.21763764321804046630859375f).xxx;
				fragment_unnamed_9.x = fragment_unnamed_75.x;
				fragment_unnamed_9.y = fragment_unnamed_75.y;
				fragment_unnamed_9.z = fragment_unnamed_75.z;
				float4 fragment_unnamed_82 = fragment_unnamed_9;
				float3 fragment_unnamed_91 = (fragment_unnamed_82.xyz * _HueSatCon.zzz) + 0.21763764321804046630859375f.xxx;
				fragment_unnamed_9.x = fragment_unnamed_91.x;
				fragment_unnamed_9.y = fragment_unnamed_91.y;
				fragment_unnamed_9.z = fragment_unnamed_91.z;
				fragment_unnamed_28.x = dot(float3(0.390404999256134033203125f, 0.549941003322601318359375f, 0.008926319889724254608154296875f), fragment_unnamed_9.xyz);
				fragment_unnamed_28.y = dot(float3(0.070841602981090545654296875f, 0.963172018527984619140625f, 0.001357750035822391510009765625f), fragment_unnamed_9.xyz);
				fragment_unnamed_28.z = dot(float3(0.02310819923877716064453125f, 0.1280210018157958984375f, 0.936245024204254150390625f), fragment_unnamed_9.xyz);
				float3 fragment_unnamed_126 = fragment_unnamed_28.xyz * _ColorBalance;
				fragment_unnamed_9.x = fragment_unnamed_126.x;
				fragment_unnamed_9.y = fragment_unnamed_126.y;
				fragment_unnamed_9.z = fragment_unnamed_126.z;
				fragment_unnamed_28.x = dot(float3(2.85846996307373046875f, -1.62879002094268798828125f, -0.0248910002410411834716796875f), fragment_unnamed_9.xyz);
				fragment_unnamed_28.y = dot(float3(-0.21018199622631072998046875f, 1.1582000255584716796875f, 0.0003242809907533228397369384765625f), fragment_unnamed_9.xyz);
				fragment_unnamed_28.z = dot(float3(-0.0418119989335536956787109375f, -0.118169002234935760498046875f, 1.0686700344085693359375f), fragment_unnamed_9.xyz);
				float3 fragment_unnamed_161 = fragment_unnamed_28.xyz * _ColorFilter;
				fragment_unnamed_9.x = fragment_unnamed_161.x;
				fragment_unnamed_9.y = fragment_unnamed_161.y;
				fragment_unnamed_9.z = fragment_unnamed_161.z;
				fragment_unnamed_28.x = dot(fragment_unnamed_9.xyz, _ChannelMixerRed);
				fragment_unnamed_28.y = dot(fragment_unnamed_9.xyz, _ChannelMixerGreen);
				fragment_unnamed_28.z = dot(fragment_unnamed_9.xyz, _ChannelMixerBlue);
				float3 fragment_unnamed_193 = (fragment_unnamed_28.xyz * _Gain) + _Lift;
				fragment_unnamed_9.x = fragment_unnamed_193.x;
				fragment_unnamed_9.y = fragment_unnamed_193.y;
				fragment_unnamed_9.z = fragment_unnamed_193.z;
				float3 fragment_unnamed_203 = log2(abs(fragment_unnamed_9.xyz));
				fragment_unnamed_28.x = fragment_unnamed_203.x;
				fragment_unnamed_28.y = fragment_unnamed_203.y;
				fragment_unnamed_28.z = fragment_unnamed_203.z;
				float4 fragment_unnamed_210 = fragment_unnamed_9;
				float3 fragment_unnamed_217 = (fragment_unnamed_210.xyz * 3.4028234663852885981170418348452e+38f.xxx) + 0.5f.xxx;
				fragment_unnamed_9.x = fragment_unnamed_217.x;
				fragment_unnamed_9.y = fragment_unnamed_217.y;
				fragment_unnamed_9.z = fragment_unnamed_217.z;
				float4 fragment_unnamed_224 = fragment_unnamed_9;
				float3 fragment_unnamed_230 = clamp(fragment_unnamed_224.xyz, 0.0f.xxx, 1.0f.xxx);
				fragment_unnamed_9.x = fragment_unnamed_230.x;
				fragment_unnamed_9.y = fragment_unnamed_230.y;
				fragment_unnamed_9.z = fragment_unnamed_230.z;
				float4 fragment_unnamed_237 = fragment_unnamed_9;
				float3 fragment_unnamed_244 = (fragment_unnamed_237.xyz * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_9.x = fragment_unnamed_244.x;
				fragment_unnamed_9.y = fragment_unnamed_244.y;
				fragment_unnamed_9.z = fragment_unnamed_244.z;
				float4 fragment_unnamed_251 = fragment_unnamed_28;
				float3 fragment_unnamed_255 = fragment_unnamed_251.xyz * _InvGamma;
				fragment_unnamed_28.x = fragment_unnamed_255.x;
				fragment_unnamed_28.y = fragment_unnamed_255.y;
				fragment_unnamed_28.z = fragment_unnamed_255.z;
				float4 fragment_unnamed_262 = fragment_unnamed_28;
				float3 fragment_unnamed_264 = exp2(fragment_unnamed_262.xyz);
				fragment_unnamed_28.x = fragment_unnamed_264.x;
				fragment_unnamed_28.y = fragment_unnamed_264.y;
				fragment_unnamed_28.z = fragment_unnamed_264.z;
				float4 fragment_unnamed_271 = fragment_unnamed_9;
				float3 fragment_unnamed_275 = fragment_unnamed_271.xyz * fragment_unnamed_28.xyz;
				fragment_unnamed_9.x = fragment_unnamed_275.x;
				fragment_unnamed_9.y = fragment_unnamed_275.y;
				fragment_unnamed_9.z = fragment_unnamed_275.z;
				float4 fragment_unnamed_282 = fragment_unnamed_9;
				float3 fragment_unnamed_285 = max(fragment_unnamed_282.xyz, 0.0f.xxx);
				fragment_unnamed_9.x = fragment_unnamed_285.x;
				fragment_unnamed_9.y = fragment_unnamed_285.y;
				fragment_unnamed_9.z = fragment_unnamed_285.z;
				fragment_unnamed_294 = fragment_unnamed_9.y >= fragment_unnamed_9.z;
				fragment_unnamed_300 = float(fragment_unnamed_294);
				fragment_unnamed_28.x = fragment_unnamed_9.zy.x;
				fragment_unnamed_28.y = fragment_unnamed_9.zy.y;
				float2 fragment_unnamed_315 = fragment_unnamed_9.yz + (-fragment_unnamed_28.xy);
				fragment_unnamed_309.x = fragment_unnamed_315.x;
				fragment_unnamed_309.y = fragment_unnamed_315.y;
				fragment_unnamed_28.z = -1.0f;
				fragment_unnamed_28.w = 0.666666686534881591796875f;
				fragment_unnamed_309.z = 1.0f;
				fragment_unnamed_309.w = -1.0f;
				fragment_unnamed_28 = (fragment_unnamed_300.xxxx * fragment_unnamed_309.xywz) + fragment_unnamed_28.xywz;
				fragment_unnamed_294 = fragment_unnamed_9.x >= fragment_unnamed_28.x;
				fragment_unnamed_300 = float(fragment_unnamed_294);
				fragment_unnamed_309.z = fragment_unnamed_28.w;
				fragment_unnamed_28.w = fragment_unnamed_9.x;
				fragment_unnamed_346.x = dot(fragment_unnamed_9.xyz, float3(0.21267290413379669189453125f, 0.715152204036712646484375f, 0.072175003588199615478515625f));
				fragment_unnamed_309.x = fragment_unnamed_28.wyx.x;
				fragment_unnamed_309.y = fragment_unnamed_28.wyx.y;
				fragment_unnamed_309.w = fragment_unnamed_28.wyx.z;
				fragment_unnamed_309 = (-fragment_unnamed_28) + fragment_unnamed_309;
				fragment_unnamed_9 = (fragment_unnamed_300.xxxx * fragment_unnamed_309) + fragment_unnamed_28;
				fragment_unnamed_28.x = min(fragment_unnamed_9.y, fragment_unnamed_9.w);
				fragment_unnamed_28.x = fragment_unnamed_9.x + (-fragment_unnamed_28.x);
				fragment_unnamed_386 = (fragment_unnamed_28.x * 6.0f) + 9.9999997473787516355514526367188e-05f;
				fragment_unnamed_394.x = (-fragment_unnamed_9.y) + fragment_unnamed_9.w;
				fragment_unnamed_394.x /= fragment_unnamed_386;
				fragment_unnamed_394.x += fragment_unnamed_9.z;
				fragment_unnamed_309.x = abs(fragment_unnamed_394.x);
				fragment_unnamed_418.x = fragment_unnamed_309.x + _HueSatCon.x;
				fragment_unnamed_346.y = 0.25f;
				fragment_unnamed_418.y = 0.25f;
				fragment_unnamed_428 = _Curves.SampleLevel(sampler_Curves, fragment_unnamed_418, 0.0f);
				fragment_unnamed_436 = _Curves.SampleLevel(sampler_Curves, fragment_unnamed_346.xy, 0.0f).wxyz;
				fragment_unnamed_436.x = fragment_unnamed_436.x;
				fragment_unnamed_436.x = clamp(fragment_unnamed_436.x, 0.0f, 1.0f);
				fragment_unnamed_428.x = fragment_unnamed_428.x;
				fragment_unnamed_428.x = clamp(fragment_unnamed_428.x, 0.0f, 1.0f);
				fragment_unnamed_394.x = fragment_unnamed_418.x + fragment_unnamed_428.x;
				fragment_unnamed_394 = fragment_unnamed_394.xxx + float3(-0.5f, 0.5f, -1.5f);
				fragment_unnamed_468 = 1.0f < fragment_unnamed_394.x;
				float fragment_unnamed_474;
				if (fragment_unnamed_468)
				{
					fragment_unnamed_474 = fragment_unnamed_394.z;
				}
				else
				{
					fragment_unnamed_474 = fragment_unnamed_394.x;
				}
				fragment_unnamed_300 = fragment_unnamed_474;
				fragment_unnamed_483 = fragment_unnamed_394.x < 0.0f;
				float fragment_unnamed_488;
				if (fragment_unnamed_483)
				{
					fragment_unnamed_488 = fragment_unnamed_394.y;
				}
				else
				{
					fragment_unnamed_488 = fragment_unnamed_300;
				}
				fragment_unnamed_394.x = fragment_unnamed_488;
				fragment_unnamed_394 = fragment_unnamed_394.xxx + float3(1.0f, 0.666666686534881591796875f, 0.3333333432674407958984375f);
				fragment_unnamed_394 = frac(fragment_unnamed_394);
				fragment_unnamed_394 = (fragment_unnamed_394 * 6.0f.xxx) + (-3.0f).xxx;
				fragment_unnamed_394 = abs(fragment_unnamed_394) + (-1.0f).xxx;
				fragment_unnamed_394 = clamp(fragment_unnamed_394, 0.0f.xxx, 1.0f.xxx);
				fragment_unnamed_394 += (-1.0f).xxx;
				fragment_unnamed_386 = fragment_unnamed_9.x + 9.9999997473787516355514526367188e-05f;
				fragment_unnamed_522.x = fragment_unnamed_28.x / fragment_unnamed_386;
				fragment_unnamed_394 = (fragment_unnamed_522.xxx * fragment_unnamed_394) + 1.0f.xxx;
				float3 fragment_unnamed_537 = fragment_unnamed_394 * fragment_unnamed_9.xxx;
				fragment_unnamed_28.x = fragment_unnamed_537.x;
				fragment_unnamed_28.y = fragment_unnamed_537.y;
				fragment_unnamed_28.z = fragment_unnamed_537.z;
				fragment_unnamed_28.x = dot(fragment_unnamed_28.xyz, float3(0.21267290413379669189453125f, 0.715152204036712646484375f, 0.072175003588199615478515625f));
				float4 fragment_unnamed_548 = fragment_unnamed_9;
				float3 fragment_unnamed_555 = (fragment_unnamed_548.xxx * fragment_unnamed_394) + (-fragment_unnamed_28.xxx);
				fragment_unnamed_9.x = fragment_unnamed_555.x;
				fragment_unnamed_9.y = fragment_unnamed_555.y;
				fragment_unnamed_9.z = fragment_unnamed_555.z;
				fragment_unnamed_309.y = 0.25f;
				fragment_unnamed_522.y = 0.25f;
				fragment_unnamed_346 = _Curves.SampleLevel(sampler_Curves, fragment_unnamed_309.xy, 0.0f).yxzw;
				fragment_unnamed_309 = _Curves.SampleLevel(sampler_Curves, fragment_unnamed_522, 0.0f).zxyw;
				fragment_unnamed_309.x = fragment_unnamed_309.x;
				fragment_unnamed_309.x = clamp(fragment_unnamed_309.x, 0.0f, 1.0f);
				fragment_unnamed_346.x = fragment_unnamed_346.x;
				fragment_unnamed_346.x = clamp(fragment_unnamed_346.x, 0.0f, 1.0f);
				fragment_unnamed_300 = fragment_unnamed_346.x + fragment_unnamed_346.x;
				fragment_unnamed_300 = dot(fragment_unnamed_309.xx, fragment_unnamed_300.xx);
				fragment_unnamed_300 *= fragment_unnamed_436.x;
				fragment_unnamed_300 = dot(_HueSatCon.yy, fragment_unnamed_300.xx);
				float4 fragment_unnamed_608 = fragment_unnamed_9;
				float3 fragment_unnamed_613 = (fragment_unnamed_300.xxx * fragment_unnamed_608.xyz) + fragment_unnamed_28.xxx;
				fragment_unnamed_9.x = fragment_unnamed_613.x;
				fragment_unnamed_9.y = fragment_unnamed_613.y;
				fragment_unnamed_9.z = fragment_unnamed_613.z;
				float4 fragment_unnamed_620 = fragment_unnamed_9;
				float3 fragment_unnamed_624 = clamp(fragment_unnamed_620.xyz, 0.0f.xxx, 1.0f.xxx);
				fragment_unnamed_9.x = fragment_unnamed_624.x;
				fragment_unnamed_9.y = fragment_unnamed_624.y;
				fragment_unnamed_9.z = fragment_unnamed_624.z;
				float4 fragment_unnamed_631 = fragment_unnamed_9;
				float3 fragment_unnamed_635 = fragment_unnamed_631.xyz + 0.00390625f.xxx;
				fragment_unnamed_9.x = fragment_unnamed_635.x;
				fragment_unnamed_9.y = fragment_unnamed_635.y;
				fragment_unnamed_9.z = fragment_unnamed_635.z;
				fragment_unnamed_9.w = 0.75f;
				fragment_unnamed_28 = _Curves.Sample(sampler_Curves, fragment_unnamed_9.xw).wxyz;
				fragment_unnamed_28.x = fragment_unnamed_28.x;
				fragment_unnamed_28.x = clamp(fragment_unnamed_28.x, 0.0f, 1.0f);
				fragment_unnamed_309 = _Curves.Sample(sampler_Curves, fragment_unnamed_9.yw);
				fragment_unnamed_9 = _Curves.Sample(sampler_Curves, fragment_unnamed_9.zw);
				fragment_unnamed_28.z = fragment_unnamed_9.w;
				fragment_unnamed_28.z = clamp(fragment_unnamed_28.z, 0.0f, 1.0f);
				fragment_unnamed_28.y = fragment_unnamed_309.w;
				fragment_unnamed_28.y = clamp(fragment_unnamed_28.y, 0.0f, 1.0f);
				float3 fragment_unnamed_680 = fragment_unnamed_28.xyz + 0.00390625f.xxx;
				fragment_unnamed_9.x = fragment_unnamed_680.x;
				fragment_unnamed_9.y = fragment_unnamed_680.y;
				fragment_unnamed_9.z = fragment_unnamed_680.z;
				fragment_unnamed_9.w = 0.75f;
				fragment_unnamed_28 = _Curves.Sample(sampler_Curves, fragment_unnamed_9.xw);
				fragment_output_0.x = fragment_unnamed_28.x;
				fragment_output_0.x = clamp(fragment_output_0.x, 0.0f, 1.0f);
				fragment_unnamed_28 = _Curves.Sample(sampler_Curves, fragment_unnamed_9.yw);
				fragment_unnamed_9 = _Curves.Sample(sampler_Curves, fragment_unnamed_9.zw);
				fragment_output_0.z = fragment_unnamed_9.z;
				fragment_output_0.z = clamp(fragment_output_0.z, 0.0f, 1.0f);
				fragment_output_0.y = fragment_unnamed_28.y;
				fragment_output_0.y = clamp(fragment_output_0.y, 0.0f, 1.0f);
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
			GpuProgramID 130586

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag


			float _RenderViewportScaleFactor;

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
				float2 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float2 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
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
				vertex_output_0 = vertex_unnamed_38 * _RenderViewportScaleFactor.xx;
				vertex_output_1 = (vertex_input_0.xy * 0.5f.xx) + 0.5f.xx;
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


			float4 _UserLut2D_Params;
			float4 _Lut2D_Params;
			float _Brightness;
			float3 _HueSatCon;
			float3 _ColorBalance;
			float3 _ColorFilter;
			float3 _ChannelMixerRed;
			float3 _ChannelMixerGreen;
			float3 _ChannelMixerBlue;
			float3 _Gain;
			float3 _Lift;
			float3 _InvGamma;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;
			Texture2D<float4> _Curves;
			SamplerState sampler_Curves;

			static float2 fragment_input_0;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float4 fragment_unnamed_20;
			static float4 fragment_unnamed_35;
			static float4 fragment_unnamed_72;
			static float fragment_unnamed_84;
			static float2 fragment_unnamed_128;
			static float4 fragment_unnamed_148;
			static bool fragment_unnamed_433;
			static float2 fragment_unnamed_485;
			static float3 fragment_unnamed_526;
			static float fragment_unnamed_534;
			static float4 fragment_unnamed_597;
			static bool fragment_unnamed_658;
			static float fragment_unnamed_662;
			static bool fragment_unnamed_674;

			void frag_main()
			{
				fragment_unnamed_9.x = _UserLut2D_Params.y;
				float2 fragment_unnamed_29 = fragment_input_0 + (-_Lut2D_Params.yz);
				fragment_unnamed_20.y = fragment_unnamed_29.x;
				fragment_unnamed_20.z = fragment_unnamed_29.y;
				fragment_unnamed_35.x = fragment_unnamed_20.y * _Lut2D_Params.x;
				fragment_unnamed_20.x = frac(fragment_unnamed_35.x);
				fragment_unnamed_35.x = fragment_unnamed_20.x / _Lut2D_Params.x;
				fragment_unnamed_20.w = fragment_unnamed_20.y + (-fragment_unnamed_35.x);
				float3 fragment_unnamed_65 = fragment_unnamed_20.xzw * _Lut2D_Params.www;
				fragment_unnamed_35.x = fragment_unnamed_65.x;
				fragment_unnamed_35.y = fragment_unnamed_65.y;
				fragment_unnamed_35.z = fragment_unnamed_65.z;
				float3 fragment_unnamed_77 = fragment_unnamed_35.zxy * _UserLut2D_Params.zzz;
				fragment_unnamed_72.x = fragment_unnamed_77.x;
				fragment_unnamed_72.y = fragment_unnamed_77.y;
				fragment_unnamed_72.z = fragment_unnamed_77.z;
				fragment_unnamed_84 = floor(fragment_unnamed_72.x);
				float2 fragment_unnamed_92 = _UserLut2D_Params.xy * 0.5f.xx;
				fragment_unnamed_72.x = fragment_unnamed_92.x;
				fragment_unnamed_72.w = fragment_unnamed_92.y;
				float4 fragment_unnamed_97 = fragment_unnamed_72;
				float4 fragment_unnamed_102 = fragment_unnamed_72;
				float2 fragment_unnamed_104 = (fragment_unnamed_97.yz * _UserLut2D_Params.xy) + fragment_unnamed_102.xw;
				fragment_unnamed_72.y = fragment_unnamed_104.x;
				fragment_unnamed_72.z = fragment_unnamed_104.y;
				fragment_unnamed_72.x = (fragment_unnamed_84 * _UserLut2D_Params.y) + fragment_unnamed_72.y;
				fragment_unnamed_84 = (fragment_unnamed_35.z * _UserLut2D_Params.z) + (-fragment_unnamed_84);
				fragment_unnamed_9.y = 0.0f;
				fragment_unnamed_128.y = 0.25f;
				float4 fragment_unnamed_131 = fragment_unnamed_9;
				float2 fragment_unnamed_135 = fragment_unnamed_131.xy + fragment_unnamed_72.xz;
				fragment_unnamed_9.x = fragment_unnamed_135.x;
				fragment_unnamed_9.y = fragment_unnamed_135.y;
				fragment_unnamed_72 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_72.xz);
				fragment_unnamed_148 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.xy);
				float4 fragment_unnamed_156 = fragment_unnamed_148;
				float3 fragment_unnamed_158 = (-fragment_unnamed_72.xyz) + fragment_unnamed_156.xyz;
				fragment_unnamed_148.x = fragment_unnamed_158.x;
				fragment_unnamed_148.y = fragment_unnamed_158.y;
				fragment_unnamed_148.z = fragment_unnamed_158.z;
				float4 fragment_unnamed_170 = fragment_unnamed_72;
				float3 fragment_unnamed_172 = (fragment_unnamed_84.xxx * fragment_unnamed_148.xyz) + fragment_unnamed_170.xyz;
				fragment_unnamed_72.x = fragment_unnamed_172.x;
				fragment_unnamed_72.y = fragment_unnamed_172.y;
				fragment_unnamed_72.z = fragment_unnamed_172.z;
				float4 fragment_unnamed_179 = fragment_unnamed_20;
				float3 fragment_unnamed_187 = ((-fragment_unnamed_179.xzw) * _Lut2D_Params.www) + fragment_unnamed_72.xyz;
				fragment_unnamed_20.x = fragment_unnamed_187.x;
				fragment_unnamed_20.y = fragment_unnamed_187.y;
				fragment_unnamed_20.z = fragment_unnamed_187.z;
				float4 fragment_unnamed_196 = fragment_unnamed_20;
				float3 fragment_unnamed_201 = (_UserLut2D_Params.www * fragment_unnamed_196.xyz) + fragment_unnamed_35.xyz;
				fragment_unnamed_20.x = fragment_unnamed_201.x;
				fragment_unnamed_20.y = fragment_unnamed_201.y;
				fragment_unnamed_20.z = fragment_unnamed_201.z;
				float4 fragment_unnamed_208 = fragment_unnamed_20;
				float3 fragment_unnamed_216 = (fragment_unnamed_208.xyz * _Brightness.xxx) + (-0.21763764321804046630859375f).xxx;
				fragment_unnamed_20.x = fragment_unnamed_216.x;
				fragment_unnamed_20.y = fragment_unnamed_216.y;
				fragment_unnamed_20.z = fragment_unnamed_216.z;
				float4 fragment_unnamed_223 = fragment_unnamed_20;
				float3 fragment_unnamed_232 = (fragment_unnamed_223.xyz * _HueSatCon.zzz) + 0.21763764321804046630859375f.xxx;
				fragment_unnamed_20.x = fragment_unnamed_232.x;
				fragment_unnamed_20.y = fragment_unnamed_232.y;
				fragment_unnamed_20.z = fragment_unnamed_232.z;
				fragment_unnamed_35.x = dot(float3(0.390404999256134033203125f, 0.549941003322601318359375f, 0.008926319889724254608154296875f), fragment_unnamed_20.xyz);
				fragment_unnamed_35.y = dot(float3(0.070841602981090545654296875f, 0.963172018527984619140625f, 0.001357750035822391510009765625f), fragment_unnamed_20.xyz);
				fragment_unnamed_35.z = dot(float3(0.02310819923877716064453125f, 0.1280210018157958984375f, 0.936245024204254150390625f), fragment_unnamed_20.xyz);
				float3 fragment_unnamed_267 = fragment_unnamed_35.xyz * _ColorBalance;
				fragment_unnamed_20.x = fragment_unnamed_267.x;
				fragment_unnamed_20.y = fragment_unnamed_267.y;
				fragment_unnamed_20.z = fragment_unnamed_267.z;
				fragment_unnamed_35.x = dot(float3(2.85846996307373046875f, -1.62879002094268798828125f, -0.0248910002410411834716796875f), fragment_unnamed_20.xyz);
				fragment_unnamed_35.y = dot(float3(-0.21018199622631072998046875f, 1.1582000255584716796875f, 0.0003242809907533228397369384765625f), fragment_unnamed_20.xyz);
				fragment_unnamed_35.z = dot(float3(-0.0418119989335536956787109375f, -0.118169002234935760498046875f, 1.0686700344085693359375f), fragment_unnamed_20.xyz);
				float3 fragment_unnamed_302 = fragment_unnamed_35.xyz * _ColorFilter;
				fragment_unnamed_20.x = fragment_unnamed_302.x;
				fragment_unnamed_20.y = fragment_unnamed_302.y;
				fragment_unnamed_20.z = fragment_unnamed_302.z;
				fragment_unnamed_35.x = dot(fragment_unnamed_20.xyz, _ChannelMixerRed);
				fragment_unnamed_35.y = dot(fragment_unnamed_20.xyz, _ChannelMixerGreen);
				fragment_unnamed_35.z = dot(fragment_unnamed_20.xyz, _ChannelMixerBlue);
				float3 fragment_unnamed_334 = (fragment_unnamed_35.xyz * _Gain) + _Lift;
				fragment_unnamed_20.x = fragment_unnamed_334.x;
				fragment_unnamed_20.y = fragment_unnamed_334.y;
				fragment_unnamed_20.z = fragment_unnamed_334.z;
				float3 fragment_unnamed_344 = log2(abs(fragment_unnamed_20.xyz));
				fragment_unnamed_35.x = fragment_unnamed_344.x;
				fragment_unnamed_35.y = fragment_unnamed_344.y;
				fragment_unnamed_35.z = fragment_unnamed_344.z;
				float4 fragment_unnamed_351 = fragment_unnamed_20;
				float3 fragment_unnamed_357 = (fragment_unnamed_351.xyz * 3.4028234663852885981170418348452e+38f.xxx) + 0.5f.xxx;
				fragment_unnamed_20.x = fragment_unnamed_357.x;
				fragment_unnamed_20.y = fragment_unnamed_357.y;
				fragment_unnamed_20.z = fragment_unnamed_357.z;
				float4 fragment_unnamed_364 = fragment_unnamed_20;
				float3 fragment_unnamed_369 = clamp(fragment_unnamed_364.xyz, 0.0f.xxx, 1.0f.xxx);
				fragment_unnamed_20.x = fragment_unnamed_369.x;
				fragment_unnamed_20.y = fragment_unnamed_369.y;
				fragment_unnamed_20.z = fragment_unnamed_369.z;
				float4 fragment_unnamed_376 = fragment_unnamed_20;
				float3 fragment_unnamed_383 = (fragment_unnamed_376.xyz * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_20.x = fragment_unnamed_383.x;
				fragment_unnamed_20.y = fragment_unnamed_383.y;
				fragment_unnamed_20.z = fragment_unnamed_383.z;
				float4 fragment_unnamed_390 = fragment_unnamed_35;
				float3 fragment_unnamed_394 = fragment_unnamed_390.xyz * _InvGamma;
				fragment_unnamed_35.x = fragment_unnamed_394.x;
				fragment_unnamed_35.y = fragment_unnamed_394.y;
				fragment_unnamed_35.z = fragment_unnamed_394.z;
				float4 fragment_unnamed_401 = fragment_unnamed_35;
				float3 fragment_unnamed_403 = exp2(fragment_unnamed_401.xyz);
				fragment_unnamed_35.x = fragment_unnamed_403.x;
				fragment_unnamed_35.y = fragment_unnamed_403.y;
				fragment_unnamed_35.z = fragment_unnamed_403.z;
				float4 fragment_unnamed_410 = fragment_unnamed_20;
				float3 fragment_unnamed_414 = fragment_unnamed_410.xyz * fragment_unnamed_35.xyz;
				fragment_unnamed_20.x = fragment_unnamed_414.x;
				fragment_unnamed_20.y = fragment_unnamed_414.y;
				fragment_unnamed_20.z = fragment_unnamed_414.z;
				float4 fragment_unnamed_421 = fragment_unnamed_20;
				float3 fragment_unnamed_424 = max(fragment_unnamed_421.xyz, 0.0f.xxx);
				fragment_unnamed_20.x = fragment_unnamed_424.x;
				fragment_unnamed_20.y = fragment_unnamed_424.y;
				fragment_unnamed_20.z = fragment_unnamed_424.z;
				fragment_unnamed_433 = fragment_unnamed_20.y >= fragment_unnamed_20.z;
				fragment_unnamed_9.x = float(fragment_unnamed_433);
				fragment_unnamed_35.x = fragment_unnamed_20.zy.x;
				fragment_unnamed_35.y = fragment_unnamed_20.zy.y;
				float2 fragment_unnamed_453 = fragment_unnamed_20.yz + (-fragment_unnamed_35.xy);
				fragment_unnamed_72.x = fragment_unnamed_453.x;
				fragment_unnamed_72.y = fragment_unnamed_453.y;
				fragment_unnamed_35.z = -1.0f;
				fragment_unnamed_35.w = 0.666666686534881591796875f;
				fragment_unnamed_72.z = 1.0f;
				fragment_unnamed_72.w = -1.0f;
				fragment_unnamed_35 = (fragment_unnamed_9.xxxx * fragment_unnamed_72.xywz) + fragment_unnamed_35.xywz;
				fragment_unnamed_433 = fragment_unnamed_20.x >= fragment_unnamed_35.x;
				fragment_unnamed_9.x = float(fragment_unnamed_433);
				fragment_unnamed_72.z = fragment_unnamed_35.w;
				fragment_unnamed_35.w = fragment_unnamed_20.x;
				fragment_unnamed_485.x = dot(fragment_unnamed_20.xyz, float3(0.21267290413379669189453125f, 0.715152204036712646484375f, 0.072175003588199615478515625f));
				fragment_unnamed_72.x = fragment_unnamed_35.wyx.x;
				fragment_unnamed_72.y = fragment_unnamed_35.wyx.y;
				fragment_unnamed_72.w = fragment_unnamed_35.wyx.z;
				fragment_unnamed_72 = (-fragment_unnamed_35) + fragment_unnamed_72;
				fragment_unnamed_35 = (fragment_unnamed_9.xxxx * fragment_unnamed_72) + fragment_unnamed_35;
				fragment_unnamed_9.x = min(fragment_unnamed_35.y, fragment_unnamed_35.w);
				fragment_unnamed_9.x = (-fragment_unnamed_9.x) + fragment_unnamed_35.x;
				fragment_unnamed_526.x = (fragment_unnamed_9.x * 6.0f) + 9.9999997473787516355514526367188e-05f;
				fragment_unnamed_534 = (-fragment_unnamed_35.y) + fragment_unnamed_35.w;
				fragment_unnamed_526.x = fragment_unnamed_534 / fragment_unnamed_526.x;
				fragment_unnamed_526.x += fragment_unnamed_35.z;
				fragment_unnamed_128.x = abs(fragment_unnamed_526.x);
				fragment_unnamed_72 = _Curves.SampleLevel(sampler_Curves, fragment_unnamed_128, 0.0f).yxzw;
				fragment_unnamed_148.x = fragment_unnamed_128.x + _HueSatCon.x;
				fragment_unnamed_72.x = fragment_unnamed_72.x;
				fragment_unnamed_72.x = clamp(fragment_unnamed_72.x, 0.0f, 1.0f);
				fragment_unnamed_526.x = fragment_unnamed_72.x + fragment_unnamed_72.x;
				fragment_unnamed_128.x = fragment_unnamed_35.x + 9.9999997473787516355514526367188e-05f;
				fragment_unnamed_20.x = fragment_unnamed_9.x / fragment_unnamed_128.x;
				fragment_unnamed_20.y = 0.25f;
				fragment_unnamed_485.y = 0.25f;
				fragment_unnamed_72 = _Curves.SampleLevel(sampler_Curves, fragment_unnamed_20.xy, 0.0f).zxyw;
				fragment_unnamed_597 = _Curves.SampleLevel(sampler_Curves, fragment_unnamed_485, 0.0f).wxyz;
				fragment_unnamed_597.x = fragment_unnamed_597.x;
				fragment_unnamed_597.x = clamp(fragment_unnamed_597.x, 0.0f, 1.0f);
				fragment_unnamed_72.x = fragment_unnamed_72.x;
				fragment_unnamed_72.x = clamp(fragment_unnamed_72.x, 0.0f, 1.0f);
				fragment_unnamed_9.x = dot(fragment_unnamed_72.xx, fragment_unnamed_526.xx);
				fragment_unnamed_9.x *= fragment_unnamed_597.x;
				fragment_unnamed_9.x = dot(_HueSatCon.yy, fragment_unnamed_9.xx);
				fragment_unnamed_148.y = 0.25f;
				fragment_unnamed_72 = _Curves.SampleLevel(sampler_Curves, fragment_unnamed_148.xy, 0.0f);
				fragment_unnamed_72.x = fragment_unnamed_72.x;
				fragment_unnamed_72.x = clamp(fragment_unnamed_72.x, 0.0f, 1.0f);
				fragment_unnamed_526.x = fragment_unnamed_148.x + fragment_unnamed_72.x;
				fragment_unnamed_526 = fragment_unnamed_526.xxx + float3(-0.5f, 0.5f, -1.5f);
				fragment_unnamed_658 = 1.0f < fragment_unnamed_526.x;
				float fragment_unnamed_665;
				if (fragment_unnamed_658)
				{
					fragment_unnamed_665 = fragment_unnamed_526.z;
				}
				else
				{
					fragment_unnamed_665 = fragment_unnamed_526.x;
				}
				fragment_unnamed_662 = fragment_unnamed_665;
				fragment_unnamed_674 = fragment_unnamed_526.x < 0.0f;
				float fragment_unnamed_679;
				if (fragment_unnamed_674)
				{
					fragment_unnamed_679 = fragment_unnamed_526.y;
				}
				else
				{
					fragment_unnamed_679 = fragment_unnamed_662;
				}
				fragment_unnamed_526.x = fragment_unnamed_679;
				fragment_unnamed_526 = fragment_unnamed_526.xxx + float3(1.0f, 0.666666686534881591796875f, 0.3333333432674407958984375f);
				fragment_unnamed_526 = frac(fragment_unnamed_526);
				fragment_unnamed_526 = (fragment_unnamed_526 * 6.0f.xxx) + (-3.0f).xxx;
				fragment_unnamed_526 = abs(fragment_unnamed_526) + (-1.0f).xxx;
				fragment_unnamed_526 = clamp(fragment_unnamed_526, 0.0f.xxx, 1.0f.xxx);
				fragment_unnamed_526 += (-1.0f).xxx;
				fragment_unnamed_526 = (fragment_unnamed_20.xxx * fragment_unnamed_526) + 1.0f.xxx;
				float3 fragment_unnamed_719 = fragment_unnamed_526 * fragment_unnamed_35.xxx;
				fragment_unnamed_20.x = fragment_unnamed_719.x;
				fragment_unnamed_20.y = fragment_unnamed_719.y;
				fragment_unnamed_20.z = fragment_unnamed_719.z;
				fragment_unnamed_20.x = dot(fragment_unnamed_20.xyz, float3(0.21267290413379669189453125f, 0.715152204036712646484375f, 0.072175003588199615478515625f));
				fragment_unnamed_526 = (fragment_unnamed_35.xxx * fragment_unnamed_526) + (-fragment_unnamed_20.xxx);
				float4 fragment_unnamed_738 = fragment_unnamed_9;
				float3 fragment_unnamed_744 = (fragment_unnamed_738.xxx * fragment_unnamed_526) + fragment_unnamed_20.xxx;
				fragment_unnamed_9.x = fragment_unnamed_744.x;
				fragment_unnamed_9.y = fragment_unnamed_744.y;
				fragment_unnamed_9.z = fragment_unnamed_744.z;
				float4 fragment_unnamed_751 = fragment_unnamed_9;
				float3 fragment_unnamed_755 = clamp(fragment_unnamed_751.xyz, 0.0f.xxx, 1.0f.xxx);
				fragment_unnamed_9.x = fragment_unnamed_755.x;
				fragment_unnamed_9.y = fragment_unnamed_755.y;
				fragment_unnamed_9.z = fragment_unnamed_755.z;
				float4 fragment_unnamed_762 = fragment_unnamed_9;
				float3 fragment_unnamed_766 = fragment_unnamed_762.xyz + 0.00390625f.xxx;
				fragment_unnamed_9.x = fragment_unnamed_766.x;
				fragment_unnamed_9.y = fragment_unnamed_766.y;
				fragment_unnamed_9.z = fragment_unnamed_766.z;
				fragment_unnamed_9.w = 0.75f;
				fragment_unnamed_20 = _Curves.Sample(sampler_Curves, fragment_unnamed_9.xw).wxyz;
				fragment_unnamed_20.x = fragment_unnamed_20.x;
				fragment_unnamed_20.x = clamp(fragment_unnamed_20.x, 0.0f, 1.0f);
				fragment_unnamed_35 = _Curves.Sample(sampler_Curves, fragment_unnamed_9.yw);
				fragment_unnamed_9 = _Curves.Sample(sampler_Curves, fragment_unnamed_9.zw);
				fragment_unnamed_20.z = fragment_unnamed_9.w;
				fragment_unnamed_20.z = clamp(fragment_unnamed_20.z, 0.0f, 1.0f);
				fragment_unnamed_20.y = fragment_unnamed_35.w;
				fragment_unnamed_20.y = clamp(fragment_unnamed_20.y, 0.0f, 1.0f);
				float3 fragment_unnamed_811 = fragment_unnamed_20.xyz + 0.00390625f.xxx;
				fragment_unnamed_9.x = fragment_unnamed_811.x;
				fragment_unnamed_9.y = fragment_unnamed_811.y;
				fragment_unnamed_9.z = fragment_unnamed_811.z;
				fragment_unnamed_9.w = 0.75f;
				fragment_unnamed_20 = _Curves.Sample(sampler_Curves, fragment_unnamed_9.xw);
				fragment_output_0.x = fragment_unnamed_20.x;
				fragment_output_0.x = clamp(fragment_output_0.x, 0.0f, 1.0f);
				fragment_unnamed_20 = _Curves.Sample(sampler_Curves, fragment_unnamed_9.yw);
				fragment_unnamed_9 = _Curves.Sample(sampler_Curves, fragment_unnamed_9.zw);
				fragment_output_0.z = fragment_unnamed_9.z;
				fragment_output_0.z = clamp(fragment_output_0.z, 0.0f, 1.0f);
				fragment_output_0.y = fragment_unnamed_20.y;
				fragment_output_0.y = clamp(fragment_output_0.y, 0.0f, 1.0f);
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
			GpuProgramID 186025

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag
			#pragma shader_feature TONEMAPPING_ACES
			#pragma shader_feature TONEMAPPING_CUSTOM
			#pragma shader_feature TONEMAPPING_NEUTRAL


			#if !defined(TONEMAPPING_ACES) && !defined(TONEMAPPING_NEUTRAL) && !defined(TONEMAPPING_CUSTOM)
			#define ANY_SHADER_VARIANT_ACTIVE

			float _RenderViewportScaleFactor;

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
				float2 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float2 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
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
				vertex_output_0 = vertex_unnamed_38 * _RenderViewportScaleFactor.xx;
				vertex_output_1 = (vertex_input_0.xy * 0.5f.xx) + 0.5f.xx;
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


			float4 _Lut2D_Params;
			float3 _HueSatCon;
			float3 _ColorBalance;
			float3 _ColorFilter;
			float3 _ChannelMixerRed;
			float3 _ChannelMixerGreen;
			float3 _ChannelMixerBlue;
			float3 _Gain;
			float3 _Lift;
			float3 _InvGamma;

			Texture2D<float4> _Curves;
			SamplerState sampler_Curves;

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
			static float4 fragment_unnamed_28;
			static bool fragment_unnamed_324;
			static float fragment_unnamed_330;
			static float4 fragment_unnamed_339;
			static float4 fragment_unnamed_376;
			static float fragment_unnamed_416;
			static float3 fragment_unnamed_424;
			static float2 fragment_unnamed_448;
			static float4 fragment_unnamed_458;
			static float4 fragment_unnamed_466;
			static bool fragment_unnamed_498;
			static bool fragment_unnamed_513;
			static float2 fragment_unnamed_552;

			void frag_main()
			{
				float2 fragment_unnamed_19 = fragment_input_0 + (-_Lut2D_Params.yz);
				fragment_unnamed_9.y = fragment_unnamed_19.x;
				fragment_unnamed_9.z = fragment_unnamed_19.y;
				fragment_unnamed_28.x = fragment_unnamed_9.y * _Lut2D_Params.x;
				fragment_unnamed_9.x = frac(fragment_unnamed_28.x);
				fragment_unnamed_28.x = fragment_unnamed_9.x / _Lut2D_Params.x;
				fragment_unnamed_9.w = fragment_unnamed_9.y + (-fragment_unnamed_28.x);
				float4 fragment_unnamed_56 = fragment_unnamed_9;
				float3 fragment_unnamed_63 = (fragment_unnamed_56.xzw * _Lut2D_Params.www) + (-0.41358840465545654296875f).xxx;
				fragment_unnamed_9.x = fragment_unnamed_63.x;
				fragment_unnamed_9.y = fragment_unnamed_63.y;
				fragment_unnamed_9.z = fragment_unnamed_63.z;
				float4 fragment_unnamed_70 = fragment_unnamed_9;
				float3 fragment_unnamed_79 = (fragment_unnamed_70.xyz * _HueSatCon.zzz) + 0.0275523960590362548828125f.xxx;
				fragment_unnamed_9.x = fragment_unnamed_79.x;
				fragment_unnamed_9.y = fragment_unnamed_79.y;
				fragment_unnamed_9.z = fragment_unnamed_79.z;
				float4 fragment_unnamed_86 = fragment_unnamed_9;
				float3 fragment_unnamed_90 = fragment_unnamed_86.xyz * 13.6054821014404296875f.xxx;
				fragment_unnamed_9.x = fragment_unnamed_90.x;
				fragment_unnamed_9.y = fragment_unnamed_90.y;
				fragment_unnamed_9.z = fragment_unnamed_90.z;
				float4 fragment_unnamed_97 = fragment_unnamed_9;
				float3 fragment_unnamed_99 = exp2(fragment_unnamed_97.xyz);
				fragment_unnamed_9.x = fragment_unnamed_99.x;
				fragment_unnamed_9.y = fragment_unnamed_99.y;
				fragment_unnamed_9.z = fragment_unnamed_99.z;
				float4 fragment_unnamed_106 = fragment_unnamed_9;
				float3 fragment_unnamed_110 = fragment_unnamed_106.xyz + (-0.04799599945545196533203125f).xxx;
				fragment_unnamed_9.x = fragment_unnamed_110.x;
				fragment_unnamed_9.y = fragment_unnamed_110.y;
				fragment_unnamed_9.z = fragment_unnamed_110.z;
				float4 fragment_unnamed_117 = fragment_unnamed_9;
				float3 fragment_unnamed_121 = fragment_unnamed_117.xyz * 0.17999999225139617919921875f.xxx;
				fragment_unnamed_9.x = fragment_unnamed_121.x;
				fragment_unnamed_9.y = fragment_unnamed_121.y;
				fragment_unnamed_9.z = fragment_unnamed_121.z;
				fragment_unnamed_28.x = dot(float3(0.390404999256134033203125f, 0.549941003322601318359375f, 0.008926319889724254608154296875f), fragment_unnamed_9.xyz);
				fragment_unnamed_28.y = dot(float3(0.070841602981090545654296875f, 0.963172018527984619140625f, 0.001357750035822391510009765625f), fragment_unnamed_9.xyz);
				fragment_unnamed_28.z = dot(float3(0.02310819923877716064453125f, 0.1280210018157958984375f, 0.936245024204254150390625f), fragment_unnamed_9.xyz);
				float3 fragment_unnamed_156 = fragment_unnamed_28.xyz * _ColorBalance;
				fragment_unnamed_9.x = fragment_unnamed_156.x;
				fragment_unnamed_9.y = fragment_unnamed_156.y;
				fragment_unnamed_9.z = fragment_unnamed_156.z;
				fragment_unnamed_28.x = dot(float3(2.85846996307373046875f, -1.62879002094268798828125f, -0.0248910002410411834716796875f), fragment_unnamed_9.xyz);
				fragment_unnamed_28.y = dot(float3(-0.21018199622631072998046875f, 1.1582000255584716796875f, 0.0003242809907533228397369384765625f), fragment_unnamed_9.xyz);
				fragment_unnamed_28.z = dot(float3(-0.0418119989335536956787109375f, -0.118169002234935760498046875f, 1.0686700344085693359375f), fragment_unnamed_9.xyz);
				float3 fragment_unnamed_191 = fragment_unnamed_28.xyz * _ColorFilter;
				fragment_unnamed_9.x = fragment_unnamed_191.x;
				fragment_unnamed_9.y = fragment_unnamed_191.y;
				fragment_unnamed_9.z = fragment_unnamed_191.z;
				fragment_unnamed_28.x = dot(fragment_unnamed_9.xyz, _ChannelMixerRed);
				fragment_unnamed_28.y = dot(fragment_unnamed_9.xyz, _ChannelMixerGreen);
				fragment_unnamed_28.z = dot(fragment_unnamed_9.xyz, _ChannelMixerBlue);
				float3 fragment_unnamed_223 = (fragment_unnamed_28.xyz * _Gain) + _Lift;
				fragment_unnamed_9.x = fragment_unnamed_223.x;
				fragment_unnamed_9.y = fragment_unnamed_223.y;
				fragment_unnamed_9.z = fragment_unnamed_223.z;
				float3 fragment_unnamed_233 = log2(abs(fragment_unnamed_9.xyz));
				fragment_unnamed_28.x = fragment_unnamed_233.x;
				fragment_unnamed_28.y = fragment_unnamed_233.y;
				fragment_unnamed_28.z = fragment_unnamed_233.z;
				float4 fragment_unnamed_240 = fragment_unnamed_9;
				float3 fragment_unnamed_247 = (fragment_unnamed_240.xyz * 3.4028234663852885981170418348452e+38f.xxx) + 0.5f.xxx;
				fragment_unnamed_9.x = fragment_unnamed_247.x;
				fragment_unnamed_9.y = fragment_unnamed_247.y;
				fragment_unnamed_9.z = fragment_unnamed_247.z;
				float4 fragment_unnamed_254 = fragment_unnamed_9;
				float3 fragment_unnamed_260 = clamp(fragment_unnamed_254.xyz, 0.0f.xxx, 1.0f.xxx);
				fragment_unnamed_9.x = fragment_unnamed_260.x;
				fragment_unnamed_9.y = fragment_unnamed_260.y;
				fragment_unnamed_9.z = fragment_unnamed_260.z;
				float4 fragment_unnamed_267 = fragment_unnamed_9;
				float3 fragment_unnamed_274 = (fragment_unnamed_267.xyz * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_9.x = fragment_unnamed_274.x;
				fragment_unnamed_9.y = fragment_unnamed_274.y;
				fragment_unnamed_9.z = fragment_unnamed_274.z;
				float4 fragment_unnamed_281 = fragment_unnamed_28;
				float3 fragment_unnamed_285 = fragment_unnamed_281.xyz * _InvGamma;
				fragment_unnamed_28.x = fragment_unnamed_285.x;
				fragment_unnamed_28.y = fragment_unnamed_285.y;
				fragment_unnamed_28.z = fragment_unnamed_285.z;
				float4 fragment_unnamed_292 = fragment_unnamed_28;
				float3 fragment_unnamed_294 = exp2(fragment_unnamed_292.xyz);
				fragment_unnamed_28.x = fragment_unnamed_294.x;
				fragment_unnamed_28.y = fragment_unnamed_294.y;
				fragment_unnamed_28.z = fragment_unnamed_294.z;
				float4 fragment_unnamed_301 = fragment_unnamed_9;
				float3 fragment_unnamed_305 = fragment_unnamed_301.xyz * fragment_unnamed_28.xyz;
				fragment_unnamed_9.x = fragment_unnamed_305.x;
				fragment_unnamed_9.y = fragment_unnamed_305.y;
				fragment_unnamed_9.z = fragment_unnamed_305.z;
				float4 fragment_unnamed_312 = fragment_unnamed_9;
				float3 fragment_unnamed_315 = max(fragment_unnamed_312.xyz, 0.0f.xxx);
				fragment_unnamed_9.x = fragment_unnamed_315.x;
				fragment_unnamed_9.y = fragment_unnamed_315.y;
				fragment_unnamed_9.z = fragment_unnamed_315.z;
				fragment_unnamed_324 = fragment_unnamed_9.y >= fragment_unnamed_9.z;
				fragment_unnamed_330 = float(fragment_unnamed_324);
				fragment_unnamed_28.x = fragment_unnamed_9.zy.x;
				fragment_unnamed_28.y = fragment_unnamed_9.zy.y;
				float2 fragment_unnamed_345 = fragment_unnamed_9.yz + (-fragment_unnamed_28.xy);
				fragment_unnamed_339.x = fragment_unnamed_345.x;
				fragment_unnamed_339.y = fragment_unnamed_345.y;
				fragment_unnamed_28.z = -1.0f;
				fragment_unnamed_28.w = 0.666666686534881591796875f;
				fragment_unnamed_339.z = 1.0f;
				fragment_unnamed_339.w = -1.0f;
				fragment_unnamed_28 = (fragment_unnamed_330.xxxx * fragment_unnamed_339.xywz) + fragment_unnamed_28.xywz;
				fragment_unnamed_324 = fragment_unnamed_9.x >= fragment_unnamed_28.x;
				fragment_unnamed_330 = float(fragment_unnamed_324);
				fragment_unnamed_339.z = fragment_unnamed_28.w;
				fragment_unnamed_28.w = fragment_unnamed_9.x;
				fragment_unnamed_376.x = dot(fragment_unnamed_9.xyz, float3(0.21267290413379669189453125f, 0.715152204036712646484375f, 0.072175003588199615478515625f));
				fragment_unnamed_339.x = fragment_unnamed_28.wyx.x;
				fragment_unnamed_339.y = fragment_unnamed_28.wyx.y;
				fragment_unnamed_339.w = fragment_unnamed_28.wyx.z;
				fragment_unnamed_339 = (-fragment_unnamed_28) + fragment_unnamed_339;
				fragment_unnamed_9 = (fragment_unnamed_330.xxxx * fragment_unnamed_339) + fragment_unnamed_28;
				fragment_unnamed_28.x = min(fragment_unnamed_9.y, fragment_unnamed_9.w);
				fragment_unnamed_28.x = fragment_unnamed_9.x + (-fragment_unnamed_28.x);
				fragment_unnamed_416 = (fragment_unnamed_28.x * 6.0f) + 9.9999997473787516355514526367188e-05f;
				fragment_unnamed_424.x = (-fragment_unnamed_9.y) + fragment_unnamed_9.w;
				fragment_unnamed_424.x /= fragment_unnamed_416;
				fragment_unnamed_424.x += fragment_unnamed_9.z;
				fragment_unnamed_339.x = abs(fragment_unnamed_424.x);
				fragment_unnamed_448.x = fragment_unnamed_339.x + _HueSatCon.x;
				fragment_unnamed_376.y = 0.25f;
				fragment_unnamed_448.y = 0.25f;
				fragment_unnamed_458 = _Curves.SampleLevel(sampler_Curves, fragment_unnamed_448, 0.0f);
				fragment_unnamed_466 = _Curves.SampleLevel(sampler_Curves, fragment_unnamed_376.xy, 0.0f).wxyz;
				fragment_unnamed_466.x = fragment_unnamed_466.x;
				fragment_unnamed_466.x = clamp(fragment_unnamed_466.x, 0.0f, 1.0f);
				fragment_unnamed_458.x = fragment_unnamed_458.x;
				fragment_unnamed_458.x = clamp(fragment_unnamed_458.x, 0.0f, 1.0f);
				fragment_unnamed_424.x = fragment_unnamed_448.x + fragment_unnamed_458.x;
				fragment_unnamed_424 = fragment_unnamed_424.xxx + float3(-0.5f, 0.5f, -1.5f);
				fragment_unnamed_498 = 1.0f < fragment_unnamed_424.x;
				float fragment_unnamed_504;
				if (fragment_unnamed_498)
				{
					fragment_unnamed_504 = fragment_unnamed_424.z;
				}
				else
				{
					fragment_unnamed_504 = fragment_unnamed_424.x;
				}
				fragment_unnamed_330 = fragment_unnamed_504;
				fragment_unnamed_513 = fragment_unnamed_424.x < 0.0f;
				float fragment_unnamed_518;
				if (fragment_unnamed_513)
				{
					fragment_unnamed_518 = fragment_unnamed_424.y;
				}
				else
				{
					fragment_unnamed_518 = fragment_unnamed_330;
				}
				fragment_unnamed_424.x = fragment_unnamed_518;
				fragment_unnamed_424 = fragment_unnamed_424.xxx + float3(1.0f, 0.666666686534881591796875f, 0.3333333432674407958984375f);
				fragment_unnamed_424 = frac(fragment_unnamed_424);
				fragment_unnamed_424 = (fragment_unnamed_424 * 6.0f.xxx) + (-3.0f).xxx;
				fragment_unnamed_424 = abs(fragment_unnamed_424) + (-1.0f).xxx;
				fragment_unnamed_424 = clamp(fragment_unnamed_424, 0.0f.xxx, 1.0f.xxx);
				fragment_unnamed_424 += (-1.0f).xxx;
				fragment_unnamed_416 = fragment_unnamed_9.x + 9.9999997473787516355514526367188e-05f;
				fragment_unnamed_552.x = fragment_unnamed_28.x / fragment_unnamed_416;
				fragment_unnamed_424 = (fragment_unnamed_552.xxx * fragment_unnamed_424) + 1.0f.xxx;
				float3 fragment_unnamed_567 = fragment_unnamed_424 * fragment_unnamed_9.xxx;
				fragment_unnamed_28.x = fragment_unnamed_567.x;
				fragment_unnamed_28.y = fragment_unnamed_567.y;
				fragment_unnamed_28.z = fragment_unnamed_567.z;
				fragment_unnamed_28.x = dot(fragment_unnamed_28.xyz, float3(0.21267290413379669189453125f, 0.715152204036712646484375f, 0.072175003588199615478515625f));
				float4 fragment_unnamed_578 = fragment_unnamed_9;
				float3 fragment_unnamed_585 = (fragment_unnamed_578.xxx * fragment_unnamed_424) + (-fragment_unnamed_28.xxx);
				fragment_unnamed_9.x = fragment_unnamed_585.x;
				fragment_unnamed_9.y = fragment_unnamed_585.y;
				fragment_unnamed_9.z = fragment_unnamed_585.z;
				fragment_unnamed_339.y = 0.25f;
				fragment_unnamed_552.y = 0.25f;
				fragment_unnamed_376 = _Curves.SampleLevel(sampler_Curves, fragment_unnamed_339.xy, 0.0f).yxzw;
				fragment_unnamed_339 = _Curves.SampleLevel(sampler_Curves, fragment_unnamed_552, 0.0f).zxyw;
				fragment_unnamed_339.x = fragment_unnamed_339.x;
				fragment_unnamed_339.x = clamp(fragment_unnamed_339.x, 0.0f, 1.0f);
				fragment_unnamed_376.x = fragment_unnamed_376.x;
				fragment_unnamed_376.x = clamp(fragment_unnamed_376.x, 0.0f, 1.0f);
				fragment_unnamed_330 = fragment_unnamed_376.x + fragment_unnamed_376.x;
				fragment_unnamed_330 = dot(fragment_unnamed_339.xx, fragment_unnamed_330.xx);
				fragment_unnamed_330 *= fragment_unnamed_466.x;
				fragment_unnamed_330 = dot(_HueSatCon.yy, fragment_unnamed_330.xx);
				float4 fragment_unnamed_638 = fragment_unnamed_9;
				float3 fragment_unnamed_643 = (fragment_unnamed_330.xxx * fragment_unnamed_638.xyz) + fragment_unnamed_28.xxx;
				fragment_unnamed_9.x = fragment_unnamed_643.x;
				fragment_unnamed_9.y = fragment_unnamed_643.y;
				fragment_unnamed_9.z = fragment_unnamed_643.z;
				float3 fragment_unnamed_654 = max(fragment_unnamed_9.xyz, 0.0f.xxx);
				fragment_output_0.x = fragment_unnamed_654.x;
				fragment_output_0.y = fragment_unnamed_654.y;
				fragment_output_0.z = fragment_unnamed_654.z;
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

			#endif // !defined(TONEMAPPING_ACES) && !defined(TONEMAPPING_NEUTRAL) && !defined(TONEMAPPING_CUSTOM)


			#if defined(TONEMAPPING_ACES) && !defined(TONEMAPPING_NEUTRAL) && !defined(TONEMAPPING_CUSTOM)
			#define ANY_SHADER_VARIANT_ACTIVE

			float _RenderViewportScaleFactor;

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
				float2 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float2 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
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
				vertex_output_0 = vertex_unnamed_38 * _RenderViewportScaleFactor.xx;
				vertex_output_1 = (vertex_input_0.xy * 0.5f.xx) + 0.5f.xx;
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


			float4 _Lut2D_Params;
			float3 _HueSatCon;
			float3 _ColorBalance;
			float3 _ColorFilter;
			float3 _ChannelMixerRed;
			float3 _ChannelMixerGreen;
			float3 _ChannelMixerBlue;
			float3 _Gain;
			float3 _Lift;
			float3 _InvGamma;

			Texture2D<float4> _Curves;
			SamplerState sampler_Curves;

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
			static float4 fragment_unnamed_28;
			static float4 fragment_unnamed_203;
			static bool3 fragment_unnamed_216;
			static bool4 fragment_unnamed_308;
			static bool2 fragment_unnamed_331;
			static float3 fragment_unnamed_347;
			static float fragment_unnamed_379;
			static bool fragment_unnamed_649;
			static float fragment_unnamed_655;
			static float4 fragment_unnamed_700;
			static float3 fragment_unnamed_747;
			static float2 fragment_unnamed_772;
			static float4 fragment_unnamed_782;
			static float4 fragment_unnamed_790;
			static bool fragment_unnamed_822;
			static bool fragment_unnamed_836;
			static float2 fragment_unnamed_876;
			static float fragment_unnamed_1278;
			static bool fragment_unnamed_1314;

			void frag_main()
			{
				float2 fragment_unnamed_19 = fragment_input_0 + (-_Lut2D_Params.yz);
				fragment_unnamed_9.y = fragment_unnamed_19.x;
				fragment_unnamed_9.z = fragment_unnamed_19.y;
				fragment_unnamed_28.x = fragment_unnamed_9.y * _Lut2D_Params.x;
				fragment_unnamed_9.x = frac(fragment_unnamed_28.x);
				fragment_unnamed_28.x = fragment_unnamed_9.x / _Lut2D_Params.x;
				fragment_unnamed_9.w = fragment_unnamed_9.y + (-fragment_unnamed_28.x);
				float4 fragment_unnamed_56 = fragment_unnamed_9;
				float3 fragment_unnamed_63 = (fragment_unnamed_56.xzw * _Lut2D_Params.www) + (-0.3860360085964202880859375f).xxx;
				fragment_unnamed_9.x = fragment_unnamed_63.x;
				fragment_unnamed_9.y = fragment_unnamed_63.y;
				fragment_unnamed_9.z = fragment_unnamed_63.z;
				float4 fragment_unnamed_70 = fragment_unnamed_9;
				float3 fragment_unnamed_74 = fragment_unnamed_70.xyz * 13.6054821014404296875f.xxx;
				fragment_unnamed_9.x = fragment_unnamed_74.x;
				fragment_unnamed_9.y = fragment_unnamed_74.y;
				fragment_unnamed_9.z = fragment_unnamed_74.z;
				float4 fragment_unnamed_81 = fragment_unnamed_9;
				float3 fragment_unnamed_83 = exp2(fragment_unnamed_81.xyz);
				fragment_unnamed_9.x = fragment_unnamed_83.x;
				fragment_unnamed_9.y = fragment_unnamed_83.y;
				fragment_unnamed_9.z = fragment_unnamed_83.z;
				float4 fragment_unnamed_90 = fragment_unnamed_9;
				float3 fragment_unnamed_94 = fragment_unnamed_90.xyz + (-0.04799599945545196533203125f).xxx;
				fragment_unnamed_9.x = fragment_unnamed_94.x;
				fragment_unnamed_9.y = fragment_unnamed_94.y;
				fragment_unnamed_9.z = fragment_unnamed_94.z;
				float4 fragment_unnamed_101 = fragment_unnamed_9;
				float3 fragment_unnamed_105 = fragment_unnamed_101.xyz * 0.17999999225139617919921875f.xxx;
				fragment_unnamed_9.x = fragment_unnamed_105.x;
				fragment_unnamed_9.y = fragment_unnamed_105.y;
				fragment_unnamed_9.z = fragment_unnamed_105.z;
				fragment_unnamed_28.x = dot(float3(0.4397009909152984619140625f, 0.3829779922962188720703125f, 0.1773349940776824951171875f), fragment_unnamed_9.xyz);
				fragment_unnamed_28.y = dot(float3(0.08979229629039764404296875f, 0.813422977924346923828125f, 0.09676159918308258056640625f), fragment_unnamed_9.xyz);
				fragment_unnamed_28.z = dot(float3(0.01754399947822093963623046875f, 0.11154399812221527099609375f, 0.870703995227813720703125f), fragment_unnamed_9.xyz);
				float3 fragment_unnamed_140 = max(fragment_unnamed_28.xyz, 0.0f.xxx);
				fragment_unnamed_9.x = fragment_unnamed_140.x;
				fragment_unnamed_9.y = fragment_unnamed_140.y;
				fragment_unnamed_9.z = fragment_unnamed_140.z;
				float4 fragment_unnamed_147 = fragment_unnamed_9;
				float3 fragment_unnamed_151 = min(fragment_unnamed_147.xyz, 65504.0f.xxx);
				fragment_unnamed_9.x = fragment_unnamed_151.x;
				fragment_unnamed_9.y = fragment_unnamed_151.y;
				fragment_unnamed_9.z = fragment_unnamed_151.z;
				float3 fragment_unnamed_165 = (fragment_unnamed_9.xyz * 0.5f.xxx) + 1.5258779967552982270717620849609e-05f.xxx;
				fragment_unnamed_28.x = fragment_unnamed_165.x;
				fragment_unnamed_28.y = fragment_unnamed_165.y;
				fragment_unnamed_28.z = fragment_unnamed_165.z;
				float4 fragment_unnamed_172 = fragment_unnamed_28;
				float3 fragment_unnamed_174 = log2(fragment_unnamed_172.xyz);
				fragment_unnamed_28.x = fragment_unnamed_174.x;
				fragment_unnamed_28.y = fragment_unnamed_174.y;
				fragment_unnamed_28.z = fragment_unnamed_174.z;
				float4 fragment_unnamed_181 = fragment_unnamed_28;
				float3 fragment_unnamed_185 = fragment_unnamed_181.xyz + 9.72000026702880859375f.xxx;
				fragment_unnamed_28.x = fragment_unnamed_185.x;
				fragment_unnamed_28.y = fragment_unnamed_185.y;
				fragment_unnamed_28.z = fragment_unnamed_185.z;
				float4 fragment_unnamed_192 = fragment_unnamed_28;
				float3 fragment_unnamed_196 = fragment_unnamed_192.xyz * 0.057077623903751373291015625f.xxx;
				fragment_unnamed_28.x = fragment_unnamed_196.x;
				fragment_unnamed_28.y = fragment_unnamed_196.y;
				fragment_unnamed_28.z = fragment_unnamed_196.z;
				float3 fragment_unnamed_206 = log2(fragment_unnamed_9.xyz);
				fragment_unnamed_203.x = fragment_unnamed_206.x;
				fragment_unnamed_203.y = fragment_unnamed_206.y;
				fragment_unnamed_203.z = fragment_unnamed_206.z;
				fragment_unnamed_216 = bool4(fragment_unnamed_9.xyzx.x < float4(3.0517570849042385816574096679688e-05f, 3.0517570849042385816574096679688e-05f, 3.0517570849042385816574096679688e-05f, 0.0f).x, fragment_unnamed_9.xyzx.y < float4(3.0517570849042385816574096679688e-05f, 3.0517570849042385816574096679688e-05f, 3.0517570849042385816574096679688e-05f, 0.0f).y, fragment_unnamed_9.xyzx.z < float4(3.0517570849042385816574096679688e-05f, 3.0517570849042385816574096679688e-05f, 3.0517570849042385816574096679688e-05f, 0.0f).z, fragment_unnamed_9.xyzx.w < float4(3.0517570849042385816574096679688e-05f, 3.0517570849042385816574096679688e-05f, 3.0517570849042385816574096679688e-05f, 0.0f).w).xyz;
				float4 fragment_unnamed_224 = fragment_unnamed_203;
				float3 fragment_unnamed_226 = fragment_unnamed_224.xyz + 9.72000026702880859375f.xxx;
				fragment_unnamed_203.x = fragment_unnamed_226.x;
				fragment_unnamed_203.y = fragment_unnamed_226.y;
				fragment_unnamed_203.z = fragment_unnamed_226.z;
				float4 fragment_unnamed_233 = fragment_unnamed_203;
				float3 fragment_unnamed_235 = fragment_unnamed_233.xyz * 0.057077623903751373291015625f.xxx;
				fragment_unnamed_203.x = fragment_unnamed_235.x;
				fragment_unnamed_203.y = fragment_unnamed_235.y;
				fragment_unnamed_203.z = fragment_unnamed_235.z;
				float fragment_unnamed_246;
				if (fragment_unnamed_216.x)
				{
					fragment_unnamed_246 = fragment_unnamed_28.x;
				}
				else
				{
					fragment_unnamed_246 = fragment_unnamed_203.x;
				}
				fragment_unnamed_9.x = fragment_unnamed_246;
				float fragment_unnamed_258;
				if (fragment_unnamed_216.y)
				{
					fragment_unnamed_258 = fragment_unnamed_28.y;
				}
				else
				{
					fragment_unnamed_258 = fragment_unnamed_203.y;
				}
				fragment_unnamed_9.y = fragment_unnamed_258;
				float fragment_unnamed_270;
				if (fragment_unnamed_216.z)
				{
					fragment_unnamed_270 = fragment_unnamed_28.z;
				}
				else
				{
					fragment_unnamed_270 = fragment_unnamed_203.z;
				}
				fragment_unnamed_9.z = fragment_unnamed_270;
				float4 fragment_unnamed_280 = fragment_unnamed_9;
				float3 fragment_unnamed_284 = fragment_unnamed_280.xyz + (-0.41358840465545654296875f).xxx;
				fragment_unnamed_9.x = fragment_unnamed_284.x;
				fragment_unnamed_9.y = fragment_unnamed_284.y;
				fragment_unnamed_9.z = fragment_unnamed_284.z;
				float4 fragment_unnamed_291 = fragment_unnamed_9;
				float3 fragment_unnamed_300 = (fragment_unnamed_291.xyz * _HueSatCon.zzz) + 0.41358840465545654296875f.xxx;
				fragment_unnamed_9.x = fragment_unnamed_300.x;
				fragment_unnamed_9.y = fragment_unnamed_300.y;
				fragment_unnamed_9.z = fragment_unnamed_300.z;
				fragment_unnamed_308 = bool4(fragment_unnamed_9.xxyy.x < float4(-0.3013698756694793701171875f, 1.4679963588714599609375f, -0.3013698756694793701171875f, 1.4679963588714599609375f).x, fragment_unnamed_9.xxyy.y < float4(-0.3013698756694793701171875f, 1.4679963588714599609375f, -0.3013698756694793701171875f, 1.4679963588714599609375f).y, fragment_unnamed_9.xxyy.z < float4(-0.3013698756694793701171875f, 1.4679963588714599609375f, -0.3013698756694793701171875f, 1.4679963588714599609375f).z, fragment_unnamed_9.xxyy.w < float4(-0.3013698756694793701171875f, 1.4679963588714599609375f, -0.3013698756694793701171875f, 1.4679963588714599609375f).w);
				float4 fragment_unnamed_315 = fragment_unnamed_9;
				float3 fragment_unnamed_322 = (fragment_unnamed_315.xyz * 17.520000457763671875f.xxx) + (-9.72000026702880859375f).xxx;
				fragment_unnamed_9.x = fragment_unnamed_322.x;
				fragment_unnamed_9.y = fragment_unnamed_322.y;
				fragment_unnamed_9.w = fragment_unnamed_322.z;
				fragment_unnamed_331 = bool4(fragment_unnamed_9.zzzz.x < float4(-0.3013698756694793701171875f, 1.4679963588714599609375f, 0.0f, 0.0f).x, fragment_unnamed_9.zzzz.y < float4(-0.3013698756694793701171875f, 1.4679963588714599609375f, 0.0f, 0.0f).y, fragment_unnamed_9.zzzz.z < float4(-0.3013698756694793701171875f, 1.4679963588714599609375f, 0.0f, 0.0f).z, fragment_unnamed_9.zzzz.w < float4(-0.3013698756694793701171875f, 1.4679963588714599609375f, 0.0f, 0.0f).w).xy;
				float4 fragment_unnamed_337 = fragment_unnamed_9;
				float3 fragment_unnamed_339 = exp2(fragment_unnamed_337.xyw);
				fragment_unnamed_9.x = fragment_unnamed_339.x;
				fragment_unnamed_9.y = fragment_unnamed_339.y;
				fragment_unnamed_9.z = fragment_unnamed_339.z;
				float fragment_unnamed_350;
				if (fragment_unnamed_308.y)
				{
					fragment_unnamed_350 = fragment_unnamed_9.x;
				}
				else
				{
					fragment_unnamed_350 = 65504.0f;
				}
				fragment_unnamed_347.x = fragment_unnamed_350;
				float fragment_unnamed_360;
				if (fragment_unnamed_308.w)
				{
					fragment_unnamed_360 = fragment_unnamed_9.y;
				}
				else
				{
					fragment_unnamed_360 = 65504.0f;
				}
				fragment_unnamed_347.z = fragment_unnamed_360;
				float4 fragment_unnamed_368 = fragment_unnamed_9;
				float3 fragment_unnamed_372 = fragment_unnamed_368.xyz + (-1.52587890625e-05f).xxx;
				fragment_unnamed_9.x = fragment_unnamed_372.x;
				fragment_unnamed_9.y = fragment_unnamed_372.y;
				fragment_unnamed_9.w = fragment_unnamed_372.z;
				float fragment_unnamed_382;
				if (fragment_unnamed_331.y)
				{
					fragment_unnamed_382 = fragment_unnamed_9.z;
				}
				else
				{
					fragment_unnamed_382 = 65504.0f;
				}
				fragment_unnamed_379 = fragment_unnamed_382;
				float4 fragment_unnamed_389 = fragment_unnamed_9;
				float4 fragment_unnamed_391 = fragment_unnamed_9;
				float3 fragment_unnamed_393 = fragment_unnamed_389.xyw + fragment_unnamed_391.xyw;
				fragment_unnamed_9.x = fragment_unnamed_393.x;
				fragment_unnamed_9.y = fragment_unnamed_393.y;
				fragment_unnamed_9.w = fragment_unnamed_393.z;
				float fragment_unnamed_402;
				if (fragment_unnamed_308.x)
				{
					fragment_unnamed_402 = fragment_unnamed_9.x;
				}
				else
				{
					fragment_unnamed_402 = fragment_unnamed_347.x;
				}
				fragment_unnamed_28.x = fragment_unnamed_402;
				float fragment_unnamed_414;
				if (fragment_unnamed_308.z)
				{
					fragment_unnamed_414 = fragment_unnamed_9.y;
				}
				else
				{
					fragment_unnamed_414 = fragment_unnamed_347.z;
				}
				fragment_unnamed_28.y = fragment_unnamed_414;
				float fragment_unnamed_426;
				if (fragment_unnamed_331.x)
				{
					fragment_unnamed_426 = fragment_unnamed_9.w;
				}
				else
				{
					fragment_unnamed_426 = fragment_unnamed_379;
				}
				fragment_unnamed_28.z = fragment_unnamed_426;
				fragment_unnamed_9.x = dot(float3(1.45143926143646240234375f, -0.236510753631591796875f, -0.214928567409515380859375f), fragment_unnamed_28.xyz);
				fragment_unnamed_9.y = dot(float3(-0.07655377686023712158203125f, 1.1762297153472900390625f, -0.0996759235858917236328125f), fragment_unnamed_28.xyz);
				fragment_unnamed_9.z = dot(float3(0.0083161480724811553955078125f, -0.0060324496589601039886474609375f, 0.99771630764007568359375f), fragment_unnamed_28.xyz);
				fragment_unnamed_28.x = dot(float3(0.390404999256134033203125f, 0.549941003322601318359375f, 0.008926319889724254608154296875f), fragment_unnamed_9.xyz);
				fragment_unnamed_28.y = dot(float3(0.070841602981090545654296875f, 0.963172018527984619140625f, 0.001357750035822391510009765625f), fragment_unnamed_9.xyz);
				fragment_unnamed_28.z = dot(float3(0.02310819923877716064453125f, 0.1280210018157958984375f, 0.936245024204254150390625f), fragment_unnamed_9.xyz);
				float3 fragment_unnamed_487 = fragment_unnamed_28.xyz * _ColorBalance;
				fragment_unnamed_9.x = fragment_unnamed_487.x;
				fragment_unnamed_9.y = fragment_unnamed_487.y;
				fragment_unnamed_9.z = fragment_unnamed_487.z;
				fragment_unnamed_28.x = dot(float3(2.85846996307373046875f, -1.62879002094268798828125f, -0.0248910002410411834716796875f), fragment_unnamed_9.xyz);
				fragment_unnamed_28.y = dot(float3(-0.21018199622631072998046875f, 1.1582000255584716796875f, 0.0003242809907533228397369384765625f), fragment_unnamed_9.xyz);
				fragment_unnamed_28.z = dot(float3(-0.0418119989335536956787109375f, -0.118169002234935760498046875f, 1.0686700344085693359375f), fragment_unnamed_9.xyz);
				float3 fragment_unnamed_522 = fragment_unnamed_28.xyz * _ColorFilter;
				fragment_unnamed_9.x = fragment_unnamed_522.x;
				fragment_unnamed_9.y = fragment_unnamed_522.y;
				fragment_unnamed_9.z = fragment_unnamed_522.z;
				fragment_unnamed_28.x = dot(fragment_unnamed_9.xyz, _ChannelMixerRed);
				fragment_unnamed_28.y = dot(fragment_unnamed_9.xyz, _ChannelMixerGreen);
				fragment_unnamed_28.z = dot(fragment_unnamed_9.xyz, _ChannelMixerBlue);
				float3 fragment_unnamed_554 = (fragment_unnamed_28.xyz * _Gain) + _Lift;
				fragment_unnamed_9.x = fragment_unnamed_554.x;
				fragment_unnamed_9.y = fragment_unnamed_554.y;
				fragment_unnamed_9.z = fragment_unnamed_554.z;
				float3 fragment_unnamed_564 = log2(abs(fragment_unnamed_9.xyz));
				fragment_unnamed_28.x = fragment_unnamed_564.x;
				fragment_unnamed_28.y = fragment_unnamed_564.y;
				fragment_unnamed_28.z = fragment_unnamed_564.z;
				float4 fragment_unnamed_571 = fragment_unnamed_9;
				float3 fragment_unnamed_576 = (fragment_unnamed_571.xyz * 3.4028234663852885981170418348452e+38f.xxx) + 0.5f.xxx;
				fragment_unnamed_9.x = fragment_unnamed_576.x;
				fragment_unnamed_9.y = fragment_unnamed_576.y;
				fragment_unnamed_9.z = fragment_unnamed_576.z;
				float4 fragment_unnamed_583 = fragment_unnamed_9;
				float3 fragment_unnamed_588 = clamp(fragment_unnamed_583.xyz, 0.0f.xxx, 1.0f.xxx);
				fragment_unnamed_9.x = fragment_unnamed_588.x;
				fragment_unnamed_9.y = fragment_unnamed_588.y;
				fragment_unnamed_9.z = fragment_unnamed_588.z;
				float4 fragment_unnamed_595 = fragment_unnamed_9;
				float3 fragment_unnamed_602 = (fragment_unnamed_595.xyz * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_9.x = fragment_unnamed_602.x;
				fragment_unnamed_9.y = fragment_unnamed_602.y;
				fragment_unnamed_9.z = fragment_unnamed_602.z;
				float4 fragment_unnamed_609 = fragment_unnamed_28;
				float3 fragment_unnamed_613 = fragment_unnamed_609.xyz * _InvGamma;
				fragment_unnamed_28.x = fragment_unnamed_613.x;
				fragment_unnamed_28.y = fragment_unnamed_613.y;
				fragment_unnamed_28.z = fragment_unnamed_613.z;
				float4 fragment_unnamed_620 = fragment_unnamed_28;
				float3 fragment_unnamed_622 = exp2(fragment_unnamed_620.xyz);
				fragment_unnamed_28.x = fragment_unnamed_622.x;
				fragment_unnamed_28.y = fragment_unnamed_622.y;
				fragment_unnamed_28.z = fragment_unnamed_622.z;
				float4 fragment_unnamed_629 = fragment_unnamed_9;
				float3 fragment_unnamed_633 = fragment_unnamed_629.xyz * fragment_unnamed_28.xyz;
				fragment_unnamed_9.x = fragment_unnamed_633.x;
				fragment_unnamed_9.y = fragment_unnamed_633.y;
				fragment_unnamed_9.z = fragment_unnamed_633.z;
				float4 fragment_unnamed_640 = fragment_unnamed_9;
				float3 fragment_unnamed_642 = max(fragment_unnamed_640.xyz, 0.0f.xxx);
				fragment_unnamed_9.x = fragment_unnamed_642.x;
				fragment_unnamed_9.y = fragment_unnamed_642.y;
				fragment_unnamed_9.z = fragment_unnamed_642.z;
				fragment_unnamed_649 = fragment_unnamed_9.y >= fragment_unnamed_9.z;
				fragment_unnamed_655 = float(fragment_unnamed_649);
				fragment_unnamed_28.x = fragment_unnamed_9.zy.x;
				fragment_unnamed_28.y = fragment_unnamed_9.zy.y;
				float2 fragment_unnamed_669 = fragment_unnamed_9.yz + (-fragment_unnamed_28.xy);
				fragment_unnamed_203.x = fragment_unnamed_669.x;
				fragment_unnamed_203.y = fragment_unnamed_669.y;
				fragment_unnamed_28.z = -1.0f;
				fragment_unnamed_28.w = 0.666666686534881591796875f;
				fragment_unnamed_203.z = 1.0f;
				fragment_unnamed_203.w = -1.0f;
				fragment_unnamed_28 = (fragment_unnamed_655.xxxx * fragment_unnamed_203.xywz) + fragment_unnamed_28.xywz;
				fragment_unnamed_649 = fragment_unnamed_9.x >= fragment_unnamed_28.x;
				fragment_unnamed_655 = float(fragment_unnamed_649);
				fragment_unnamed_203.z = fragment_unnamed_28.w;
				fragment_unnamed_28.w = fragment_unnamed_9.x;
				fragment_unnamed_700.x = dot(fragment_unnamed_9.xyz, float3(0.21267290413379669189453125f, 0.715152204036712646484375f, 0.072175003588199615478515625f));
				fragment_unnamed_203.x = fragment_unnamed_28.wyx.x;
				fragment_unnamed_203.y = fragment_unnamed_28.wyx.y;
				fragment_unnamed_203.w = fragment_unnamed_28.wyx.z;
				fragment_unnamed_203 = (-fragment_unnamed_28) + fragment_unnamed_203;
				fragment_unnamed_9 = (fragment_unnamed_655.xxxx * fragment_unnamed_203) + fragment_unnamed_28;
				fragment_unnamed_28.x = min(fragment_unnamed_9.y, fragment_unnamed_9.w);
				fragment_unnamed_28.x = fragment_unnamed_9.x + (-fragment_unnamed_28.x);
				fragment_unnamed_347.x = (fragment_unnamed_28.x * 6.0f) + 9.9999997473787516355514526367188e-05f;
				fragment_unnamed_747.x = (-fragment_unnamed_9.y) + fragment_unnamed_9.w;
				fragment_unnamed_747.x /= fragment_unnamed_347.x;
				fragment_unnamed_747.x += fragment_unnamed_9.z;
				fragment_unnamed_203.x = abs(fragment_unnamed_747.x);
				fragment_unnamed_772.x = fragment_unnamed_203.x + _HueSatCon.x;
				fragment_unnamed_700.y = 0.25f;
				fragment_unnamed_772.y = 0.25f;
				fragment_unnamed_782 = _Curves.SampleLevel(sampler_Curves, fragment_unnamed_772, 0.0f);
				fragment_unnamed_790 = _Curves.SampleLevel(sampler_Curves, fragment_unnamed_700.xy, 0.0f).wxyz;
				fragment_unnamed_790.x = fragment_unnamed_790.x;
				fragment_unnamed_790.x = clamp(fragment_unnamed_790.x, 0.0f, 1.0f);
				fragment_unnamed_782.x = fragment_unnamed_782.x;
				fragment_unnamed_782.x = clamp(fragment_unnamed_782.x, 0.0f, 1.0f);
				fragment_unnamed_747.x = fragment_unnamed_772.x + fragment_unnamed_782.x;
				fragment_unnamed_747 = fragment_unnamed_747.xxx + float3(-0.5f, 0.5f, -1.5f);
				fragment_unnamed_822 = 1.0f < fragment_unnamed_747.x;
				float fragment_unnamed_827;
				if (fragment_unnamed_822)
				{
					fragment_unnamed_827 = fragment_unnamed_747.z;
				}
				else
				{
					fragment_unnamed_827 = fragment_unnamed_747.x;
				}
				fragment_unnamed_655 = fragment_unnamed_827;
				fragment_unnamed_836 = fragment_unnamed_747.x < 0.0f;
				float fragment_unnamed_841;
				if (fragment_unnamed_836)
				{
					fragment_unnamed_841 = fragment_unnamed_747.y;
				}
				else
				{
					fragment_unnamed_841 = fragment_unnamed_655;
				}
				fragment_unnamed_747.x = fragment_unnamed_841;
				fragment_unnamed_747 = fragment_unnamed_747.xxx + float3(1.0f, 0.666666686534881591796875f, 0.3333333432674407958984375f);
				fragment_unnamed_747 = frac(fragment_unnamed_747);
				fragment_unnamed_747 = (fragment_unnamed_747 * 6.0f.xxx) + (-3.0f).xxx;
				fragment_unnamed_747 = abs(fragment_unnamed_747) + (-1.0f).xxx;
				fragment_unnamed_747 = clamp(fragment_unnamed_747, 0.0f.xxx, 1.0f.xxx);
				fragment_unnamed_747 += (-1.0f).xxx;
				fragment_unnamed_347.x = fragment_unnamed_9.x + 9.9999997473787516355514526367188e-05f;
				fragment_unnamed_876.x = fragment_unnamed_28.x / fragment_unnamed_347.x;
				fragment_unnamed_747 = (fragment_unnamed_876.xxx * fragment_unnamed_747) + 1.0f.xxx;
				float3 fragment_unnamed_892 = fragment_unnamed_747 * fragment_unnamed_9.xxx;
				fragment_unnamed_28.x = fragment_unnamed_892.x;
				fragment_unnamed_28.y = fragment_unnamed_892.y;
				fragment_unnamed_28.z = fragment_unnamed_892.z;
				fragment_unnamed_28.x = dot(fragment_unnamed_28.xyz, float3(0.21267290413379669189453125f, 0.715152204036712646484375f, 0.072175003588199615478515625f));
				float4 fragment_unnamed_903 = fragment_unnamed_9;
				float3 fragment_unnamed_910 = (fragment_unnamed_903.xxx * fragment_unnamed_747) + (-fragment_unnamed_28.xxx);
				fragment_unnamed_9.x = fragment_unnamed_910.x;
				fragment_unnamed_9.y = fragment_unnamed_910.y;
				fragment_unnamed_9.z = fragment_unnamed_910.z;
				fragment_unnamed_203.y = 0.25f;
				fragment_unnamed_876.y = 0.25f;
				fragment_unnamed_700 = _Curves.SampleLevel(sampler_Curves, fragment_unnamed_203.xy, 0.0f).yxzw;
				fragment_unnamed_203 = _Curves.SampleLevel(sampler_Curves, fragment_unnamed_876, 0.0f).zxyw;
				fragment_unnamed_203.x = fragment_unnamed_203.x;
				fragment_unnamed_203.x = clamp(fragment_unnamed_203.x, 0.0f, 1.0f);
				fragment_unnamed_700.x = fragment_unnamed_700.x;
				fragment_unnamed_700.x = clamp(fragment_unnamed_700.x, 0.0f, 1.0f);
				fragment_unnamed_655 = fragment_unnamed_700.x + fragment_unnamed_700.x;
				fragment_unnamed_655 = dot(fragment_unnamed_203.xx, fragment_unnamed_655.xx);
				fragment_unnamed_655 *= fragment_unnamed_790.x;
				fragment_unnamed_655 = dot(_HueSatCon.yy, fragment_unnamed_655.xx);
				float4 fragment_unnamed_963 = fragment_unnamed_9;
				float3 fragment_unnamed_968 = (fragment_unnamed_655.xxx * fragment_unnamed_963.xyz) + fragment_unnamed_28.xxx;
				fragment_unnamed_9.x = fragment_unnamed_968.x;
				fragment_unnamed_9.y = fragment_unnamed_968.y;
				fragment_unnamed_9.z = fragment_unnamed_968.z;
				fragment_unnamed_347.x = dot(float3(0.695452213287353515625f, 0.140678703784942626953125f, 0.16386906802654266357421875f), fragment_unnamed_9.xyz);
				fragment_unnamed_347.y = dot(float3(0.0447945632040500640869140625f, 0.859671115875244140625f, 0.095534317195415496826171875f), fragment_unnamed_9.xyz);
				fragment_unnamed_347.z = dot(float3(-0.0055258828215301036834716796875f, 0.0040252101607620716094970703125f, 1.00150072574615478515625f), fragment_unnamed_9.xyz);
				float3 fragment_unnamed_1004 = (-fragment_unnamed_347.yxz) + fragment_unnamed_347.zyx;
				fragment_unnamed_9.x = fragment_unnamed_1004.x;
				fragment_unnamed_9.y = fragment_unnamed_1004.y;
				fragment_unnamed_9.z = fragment_unnamed_1004.z;
				float4 fragment_unnamed_1011 = fragment_unnamed_9;
				float2 fragment_unnamed_1015 = fragment_unnamed_1011.xy * fragment_unnamed_347.zy;
				fragment_unnamed_9.x = fragment_unnamed_1015.x;
				fragment_unnamed_9.y = fragment_unnamed_1015.y;
				fragment_unnamed_9.x = fragment_unnamed_9.y + fragment_unnamed_9.x;
				fragment_unnamed_9.x = (fragment_unnamed_347.x * fragment_unnamed_9.z) + fragment_unnamed_9.x;
				fragment_unnamed_9.x = sqrt(fragment_unnamed_9.x);
				fragment_unnamed_747.x = fragment_unnamed_347.y + fragment_unnamed_347.z;
				fragment_unnamed_747.x = fragment_unnamed_347.x + fragment_unnamed_747.x;
				fragment_unnamed_9.x = (fragment_unnamed_9.x * 1.75f) + fragment_unnamed_747.x;
				fragment_unnamed_747.x = fragment_unnamed_9.x * 0.3333333432674407958984375f;
				fragment_unnamed_747.x = 0.07999999821186065673828125f / fragment_unnamed_747.x;
				fragment_unnamed_379 = min(fragment_unnamed_347.y, fragment_unnamed_347.x);
				fragment_unnamed_379 = min(fragment_unnamed_347.z, fragment_unnamed_379);
				fragment_unnamed_379 = max(fragment_unnamed_379, 9.9999997473787516355514526367188e-05f);
				fragment_unnamed_655 = max(fragment_unnamed_347.y, fragment_unnamed_347.x);
				fragment_unnamed_655 = max(fragment_unnamed_347.z, fragment_unnamed_655);
				float2 fragment_unnamed_1092 = max(fragment_unnamed_655.xx, float2(9.9999997473787516355514526367188e-05f, 0.00999999977648258209228515625f));
				fragment_unnamed_203.x = fragment_unnamed_1092.x;
				fragment_unnamed_203.y = fragment_unnamed_1092.y;
				fragment_unnamed_379 = (-fragment_unnamed_379) + fragment_unnamed_203.x;
				fragment_unnamed_747.y = fragment_unnamed_379 / fragment_unnamed_203.y;
				float3 fragment_unnamed_1107 = fragment_unnamed_747;
				float2 fragment_unnamed_1111 = fragment_unnamed_1107.xy + float2(-0.5f, -0.4000000059604644775390625f);
				fragment_unnamed_747.x = fragment_unnamed_1111.x;
				fragment_unnamed_747.z = fragment_unnamed_1111.y;
				fragment_unnamed_28.x = fragment_unnamed_747.z * 2.5f;
				fragment_unnamed_655 = (fragment_unnamed_747.z * asfloat(2139095040)) + 0.5f;
				fragment_unnamed_655 = clamp(fragment_unnamed_655, 0.0f, 1.0f);
				fragment_unnamed_655 = (fragment_unnamed_655 * 2.0f) + (-1.0f);
				fragment_unnamed_28.x = (-abs(fragment_unnamed_28.x)) + 1.0f;
				fragment_unnamed_28.x = max(fragment_unnamed_28.x, 0.0f);
				fragment_unnamed_28.x = ((-fragment_unnamed_28.x) * fragment_unnamed_28.x) + 1.0f;
				fragment_unnamed_655 = (fragment_unnamed_655 * fragment_unnamed_28.x) + 1.0f;
				fragment_unnamed_655 *= 0.02500000037252902984619140625f;
				fragment_unnamed_747.x *= fragment_unnamed_655;
				fragment_unnamed_308.x = fragment_unnamed_9.x >= 0.4799999892711639404296875f;
				fragment_unnamed_216.x = 0.1599999964237213134765625f >= fragment_unnamed_9.x;
				float fragment_unnamed_1176;
				if (fragment_unnamed_308.x)
				{
					fragment_unnamed_1176 = 0.0f;
				}
				else
				{
					fragment_unnamed_1176 = fragment_unnamed_747.x;
				}
				fragment_unnamed_747.x = fragment_unnamed_1176;
				float fragment_unnamed_1186;
				if (fragment_unnamed_216.x)
				{
					fragment_unnamed_1186 = fragment_unnamed_655;
				}
				else
				{
					fragment_unnamed_1186 = fragment_unnamed_747.x;
				}
				fragment_unnamed_9.x = fragment_unnamed_1186;
				fragment_unnamed_9.x += 1.0f;
				float3 fragment_unnamed_1202 = fragment_unnamed_9.xxx * fragment_unnamed_347;
				fragment_unnamed_203.y = fragment_unnamed_1202.x;
				fragment_unnamed_203.z = fragment_unnamed_1202.y;
				fragment_unnamed_203.w = fragment_unnamed_1202.z;
				fragment_unnamed_747.x = ((-fragment_unnamed_347.x) * fragment_unnamed_9.x) + 0.02999999932944774627685546875f;
				fragment_unnamed_655 = (fragment_unnamed_347.y * fragment_unnamed_9.x) + (-fragment_unnamed_203.w);
				fragment_unnamed_655 *= 1.73205077648162841796875f;
				fragment_unnamed_28.x = (fragment_unnamed_203.y * 2.0f) + (-fragment_unnamed_203.z);
				fragment_unnamed_9.x = ((-fragment_unnamed_347.z) * fragment_unnamed_9.x) + fragment_unnamed_28.x;
				fragment_unnamed_28.x = max(abs(fragment_unnamed_9.x), abs(fragment_unnamed_655));
				fragment_unnamed_28.x = 1.0f / fragment_unnamed_28.x;
				fragment_unnamed_347.x = min(abs(fragment_unnamed_9.x), abs(fragment_unnamed_655));
				fragment_unnamed_28.x *= fragment_unnamed_347.x;
				fragment_unnamed_347.x = fragment_unnamed_28.x * fragment_unnamed_28.x;
				fragment_unnamed_1278 = (fragment_unnamed_347.x * 0.02083509974181652069091796875f) + (-0.08513300120830535888671875f);
				fragment_unnamed_1278 = (fragment_unnamed_347.x * fragment_unnamed_1278) + 0.1801410019397735595703125f;
				fragment_unnamed_1278 = (fragment_unnamed_347.x * fragment_unnamed_1278) + (-0.33029949665069580078125f);
				fragment_unnamed_347.x = (fragment_unnamed_347.x * fragment_unnamed_1278) + 0.999866008758544921875f;
				fragment_unnamed_1278 = fragment_unnamed_347.x * fragment_unnamed_28.x;
				fragment_unnamed_1278 = (fragment_unnamed_1278 * (-2.0f)) + 1.57079637050628662109375f;
				fragment_unnamed_1314 = abs(fragment_unnamed_9.x) < abs(fragment_unnamed_655);
				fragment_unnamed_1278 = fragment_unnamed_1314 ? fragment_unnamed_1278 : 0.0f;
				fragment_unnamed_28.x = (fragment_unnamed_28.x * fragment_unnamed_347.x) + fragment_unnamed_1278;
				fragment_unnamed_822 = fragment_unnamed_9.x < (-fragment_unnamed_9.x);
				fragment_unnamed_347.x = fragment_unnamed_822 ? (-3.1415927410125732421875f) : 0.0f;
				fragment_unnamed_28.x = fragment_unnamed_347.x + fragment_unnamed_28.x;
				fragment_unnamed_347.x = min(fragment_unnamed_9.x, fragment_unnamed_655);
				fragment_unnamed_9.x = max(fragment_unnamed_9.x, fragment_unnamed_655);
				fragment_unnamed_216.x = fragment_unnamed_9.x >= (-fragment_unnamed_9.x);
				fragment_unnamed_649 = fragment_unnamed_347.x < (-fragment_unnamed_347.x);
				fragment_unnamed_216.x = fragment_unnamed_216.x && fragment_unnamed_649;
				float fragment_unnamed_1378;
				if (fragment_unnamed_216.x)
				{
					fragment_unnamed_1378 = -fragment_unnamed_28.x;
				}
				else
				{
					fragment_unnamed_1378 = fragment_unnamed_28.x;
				}
				fragment_unnamed_9.x = fragment_unnamed_1378;
				fragment_unnamed_9.x *= 57.295780181884765625f;
				bool2 fragment_unnamed_1399 = bool4(fragment_unnamed_203.zwzz.x == fragment_unnamed_203.yzyy.x, fragment_unnamed_203.zwzz.y == fragment_unnamed_203.yzyy.y, fragment_unnamed_203.zwzz.z == fragment_unnamed_203.yzyy.z, fragment_unnamed_203.zwzz.w == fragment_unnamed_203.yzyy.w).xy;
				fragment_unnamed_308.x = fragment_unnamed_1399.x;
				fragment_unnamed_308.y = fragment_unnamed_1399.y;
				fragment_unnamed_649 = fragment_unnamed_308.y && fragment_unnamed_308.x;
				float fragment_unnamed_1410;
				if (fragment_unnamed_649)
				{
					fragment_unnamed_1410 = 0.0f;
				}
				else
				{
					fragment_unnamed_1410 = fragment_unnamed_9.x;
				}
				fragment_unnamed_9.x = fragment_unnamed_1410;
				fragment_unnamed_649 = fragment_unnamed_9.x < 0.0f;
				fragment_unnamed_28.x = fragment_unnamed_9.x + 360.0f;
				float fragment_unnamed_1427;
				if (fragment_unnamed_649)
				{
					fragment_unnamed_1427 = fragment_unnamed_28.x;
				}
				else
				{
					fragment_unnamed_1427 = fragment_unnamed_9.x;
				}
				fragment_unnamed_9.x = fragment_unnamed_1427;
				fragment_unnamed_649 = 180.0f < fragment_unnamed_9.x;
				float2 fragment_unnamed_1445 = fragment_unnamed_9.xx + float2(360.0f, -360.0f);
				fragment_unnamed_28.x = fragment_unnamed_1445.x;
				fragment_unnamed_28.y = fragment_unnamed_1445.y;
				float fragment_unnamed_1451;
				if (fragment_unnamed_649)
				{
					fragment_unnamed_1451 = fragment_unnamed_28.y;
				}
				else
				{
					fragment_unnamed_1451 = fragment_unnamed_9.x;
				}
				fragment_unnamed_655 = fragment_unnamed_1451;
				fragment_unnamed_216.x = fragment_unnamed_9.x < (-180.0f);
				float fragment_unnamed_1467;
				if (fragment_unnamed_216.x)
				{
					fragment_unnamed_1467 = fragment_unnamed_28.x;
				}
				else
				{
					fragment_unnamed_1467 = fragment_unnamed_655;
				}
				fragment_unnamed_9.x = fragment_unnamed_1467;
				fragment_unnamed_9.x *= 0.01481481455266475677490234375f;
				fragment_unnamed_9.x = (-abs(fragment_unnamed_9.x)) + 1.0f;
				fragment_unnamed_9.x = max(fragment_unnamed_9.x, 0.0f);
				fragment_unnamed_655 = (fragment_unnamed_9.x * (-2.0f)) + 3.0f;
				fragment_unnamed_9.x *= fragment_unnamed_9.x;
				fragment_unnamed_9.x *= fragment_unnamed_655;
				fragment_unnamed_9.x *= fragment_unnamed_9.x;
				fragment_unnamed_9.x = fragment_unnamed_747.y * fragment_unnamed_9.x;
				fragment_unnamed_9.x = fragment_unnamed_747.x * fragment_unnamed_9.x;
				fragment_unnamed_203.x = (fragment_unnamed_9.x * 0.180000007152557373046875f) + fragment_unnamed_203.y;
				fragment_unnamed_9.x = dot(float3(1.45143926143646240234375f, -0.236510753631591796875f, -0.214928567409515380859375f), fragment_unnamed_203.xzw);
				fragment_unnamed_9.y = dot(float3(-0.07655377686023712158203125f, 1.1762297153472900390625f, -0.0996759235858917236328125f), fragment_unnamed_203.xzw);
				fragment_unnamed_9.z = dot(float3(0.0083161480724811553955078125f, -0.0060324496589601039886474609375f, 0.99771630764007568359375f), fragment_unnamed_203.xzw);
				float4 fragment_unnamed_1545 = fragment_unnamed_9;
				float3 fragment_unnamed_1547 = max(fragment_unnamed_1545.xyz, 0.0f.xxx);
				fragment_unnamed_9.x = fragment_unnamed_1547.x;
				fragment_unnamed_9.y = fragment_unnamed_1547.y;
				fragment_unnamed_9.z = fragment_unnamed_1547.z;
				fragment_unnamed_655 = dot(fragment_unnamed_9.xyz, float3(0.2722289860248565673828125f, 0.674081981182098388671875f, 0.0536894984543323516845703125f));
				float4 fragment_unnamed_1564 = fragment_unnamed_9;
				float3 fragment_unnamed_1566 = (-fragment_unnamed_655.xxx) + fragment_unnamed_1564.xyz;
				fragment_unnamed_9.x = fragment_unnamed_1566.x;
				fragment_unnamed_9.y = fragment_unnamed_1566.y;
				fragment_unnamed_9.z = fragment_unnamed_1566.z;
				float4 fragment_unnamed_1573 = fragment_unnamed_9;
				float3 fragment_unnamed_1580 = (fragment_unnamed_1573.xyz * 0.959999978542327880859375f.xxx) + fragment_unnamed_655.xxx;
				fragment_unnamed_9.x = fragment_unnamed_1580.x;
				fragment_unnamed_9.y = fragment_unnamed_1580.y;
				fragment_unnamed_9.z = fragment_unnamed_1580.z;
				float3 fragment_unnamed_1594 = (fragment_unnamed_9.xyz * 278.508514404296875f.xxx) + 10.77719974517822265625f.xxx;
				fragment_unnamed_28.x = fragment_unnamed_1594.x;
				fragment_unnamed_28.y = fragment_unnamed_1594.y;
				fragment_unnamed_28.z = fragment_unnamed_1594.z;
				float4 fragment_unnamed_1603 = fragment_unnamed_28;
				float3 fragment_unnamed_1605 = fragment_unnamed_9.xyz * fragment_unnamed_1603.xyz;
				fragment_unnamed_28.x = fragment_unnamed_1605.x;
				fragment_unnamed_28.y = fragment_unnamed_1605.y;
				fragment_unnamed_28.z = fragment_unnamed_1605.z;
				float3 fragment_unnamed_1619 = (fragment_unnamed_9.xyz * 293.6044921875f.xxx) + 88.71219635009765625f.xxx;
				fragment_unnamed_203.x = fragment_unnamed_1619.x;
				fragment_unnamed_203.y = fragment_unnamed_1619.y;
				fragment_unnamed_203.z = fragment_unnamed_1619.z;
				float4 fragment_unnamed_1626 = fragment_unnamed_9;
				float3 fragment_unnamed_1633 = (fragment_unnamed_1626.xyz * fragment_unnamed_203.xyz) + 80.68890380859375f.xxx;
				fragment_unnamed_9.x = fragment_unnamed_1633.x;
				fragment_unnamed_9.y = fragment_unnamed_1633.y;
				fragment_unnamed_9.z = fragment_unnamed_1633.z;
				float4 fragment_unnamed_1642 = fragment_unnamed_9;
				float3 fragment_unnamed_1644 = fragment_unnamed_28.xyz / fragment_unnamed_1642.xyz;
				fragment_unnamed_9.x = fragment_unnamed_1644.x;
				fragment_unnamed_9.y = fragment_unnamed_1644.y;
				fragment_unnamed_9.z = fragment_unnamed_1644.z;
				fragment_unnamed_28.z = dot(float3(-0.0055746496655046939849853515625f, 0.0040607335977256298065185546875f, 1.01033914089202880859375f), fragment_unnamed_9.xyz);
				fragment_unnamed_28.x = dot(float3(0.662454187870025634765625f, 0.1340042054653167724609375f, 0.1561876833438873291015625f), fragment_unnamed_9.xyz);
				fragment_unnamed_28.y = dot(float3(0.272228717803955078125f, 0.674081742763519287109375f, 0.053689517080783843994140625f), fragment_unnamed_9.xyz);
				fragment_unnamed_9.x = dot(fragment_unnamed_28.xyz, 1.0f.xxx);
				fragment_unnamed_9.x = max(fragment_unnamed_9.x, 9.9999997473787516355514526367188e-05f);
				float4 fragment_unnamed_1685 = fragment_unnamed_9;
				float2 fragment_unnamed_1687 = fragment_unnamed_28.xy / fragment_unnamed_1685.xx;
				fragment_unnamed_9.x = fragment_unnamed_1687.x;
				fragment_unnamed_9.y = fragment_unnamed_1687.y;
				fragment_unnamed_655 = max(fragment_unnamed_28.y, 0.0f);
				fragment_unnamed_655 = min(fragment_unnamed_655, 65504.0f);
				fragment_unnamed_655 = log2(fragment_unnamed_655);
				fragment_unnamed_655 *= 0.981100022792816162109375f;
				fragment_unnamed_28.y = exp2(fragment_unnamed_655);
				fragment_unnamed_655 = (-fragment_unnamed_9.x) + 1.0f;
				fragment_unnamed_9.z = (-fragment_unnamed_9.y) + fragment_unnamed_655;
				fragment_unnamed_747.x = max(fragment_unnamed_9.y, 9.9999997473787516355514526367188e-05f);
				fragment_unnamed_747.x = fragment_unnamed_28.y / fragment_unnamed_747.x;
				float2 fragment_unnamed_1729 = fragment_unnamed_747.xx * fragment_unnamed_9.xz;
				fragment_unnamed_28.x = fragment_unnamed_1729.x;
				fragment_unnamed_28.z = fragment_unnamed_1729.y;
				fragment_unnamed_9.x = dot(float3(1.6410233974456787109375f, -0.324803292751312255859375f, -0.23642469942569732666015625f), fragment_unnamed_28.xyz);
				fragment_unnamed_9.y = dot(float3(-0.663662850856781005859375f, 1.6153316497802734375f, 0.016756348311901092529296875f), fragment_unnamed_28.xyz);
				fragment_unnamed_9.z = dot(float3(0.01172189414501190185546875f, -0.008284442126750946044921875f, 0.98839485645294189453125f), fragment_unnamed_28.xyz);
				fragment_unnamed_655 = dot(fragment_unnamed_9.xyz, float3(0.2722289860248565673828125f, 0.674081981182098388671875f, 0.0536894984543323516845703125f));
				float4 fragment_unnamed_1764 = fragment_unnamed_9;
				float3 fragment_unnamed_1766 = (-fragment_unnamed_655.xxx) + fragment_unnamed_1764.xyz;
				fragment_unnamed_9.x = fragment_unnamed_1766.x;
				fragment_unnamed_9.y = fragment_unnamed_1766.y;
				fragment_unnamed_9.z = fragment_unnamed_1766.z;
				float4 fragment_unnamed_1773 = fragment_unnamed_9;
				float3 fragment_unnamed_1780 = (fragment_unnamed_1773.xyz * 0.930000007152557373046875f.xxx) + fragment_unnamed_655.xxx;
				fragment_unnamed_9.x = fragment_unnamed_1780.x;
				fragment_unnamed_9.y = fragment_unnamed_1780.y;
				fragment_unnamed_9.z = fragment_unnamed_1780.z;
				fragment_unnamed_28.x = dot(float3(0.662454187870025634765625f, 0.1340042054653167724609375f, 0.1561876833438873291015625f), fragment_unnamed_9.xyz);
				fragment_unnamed_28.y = dot(float3(0.272228717803955078125f, 0.674081742763519287109375f, 0.053689517080783843994140625f), fragment_unnamed_9.xyz);
				fragment_unnamed_28.z = dot(float3(-0.0055746496655046939849853515625f, 0.0040607335977256298065185546875f, 1.01033914089202880859375f), fragment_unnamed_9.xyz);
				fragment_unnamed_9.x = dot(float3(0.98722398281097412109375f, -0.0061132698319852352142333984375f, 0.01595330052077770233154296875f), fragment_unnamed_28.xyz);
				fragment_unnamed_9.y = dot(float3(-0.007598360069096088409423828125f, 1.00186002254486083984375f, 0.0053301998414099216461181640625f), fragment_unnamed_28.xyz);
				fragment_unnamed_9.z = dot(float3(0.003072570078074932098388671875f, -0.0050959498621523380279541015625f, 1.0816800594329833984375f), fragment_unnamed_28.xyz);
				fragment_unnamed_28.x = dot(float3(3.2409698963165283203125f, -1.53738319873809814453125f, -0.4986107647418975830078125f), fragment_unnamed_9.xyz);
				fragment_unnamed_28.y = dot(float3(-0.96924364566802978515625f, 1.875967502593994140625f, 0.0415550582110881805419921875f), fragment_unnamed_9.xyz);
				fragment_unnamed_28.z = dot(float3(0.055630080401897430419921875f, -0.2039769589900970458984375f, 1.05697154998779296875f), fragment_unnamed_9.xyz);
				float3 fragment_unnamed_1851 = max(fragment_unnamed_28.xyz, 0.0f.xxx);
				fragment_output_0.x = fragment_unnamed_1851.x;
				fragment_output_0.y = fragment_unnamed_1851.y;
				fragment_output_0.z = fragment_unnamed_1851.z;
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

			#endif // defined(TONEMAPPING_ACES) && !defined(TONEMAPPING_NEUTRAL) && !defined(TONEMAPPING_CUSTOM)


			#if defined(TONEMAPPING_NEUTRAL) && !defined(TONEMAPPING_ACES) && !defined(TONEMAPPING_CUSTOM)
			#define ANY_SHADER_VARIANT_ACTIVE

			float _RenderViewportScaleFactor;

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
				float2 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float2 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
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
				vertex_output_0 = vertex_unnamed_38 * _RenderViewportScaleFactor.xx;
				vertex_output_1 = (vertex_input_0.xy * 0.5f.xx) + 0.5f.xx;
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


			float4 _Lut2D_Params;
			float3 _HueSatCon;
			float3 _ColorBalance;
			float3 _ColorFilter;
			float3 _ChannelMixerRed;
			float3 _ChannelMixerGreen;
			float3 _ChannelMixerBlue;
			float3 _Gain;
			float3 _Lift;
			float3 _InvGamma;

			Texture2D<float4> _Curves;
			SamplerState sampler_Curves;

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
			static float4 fragment_unnamed_28;
			static bool fragment_unnamed_324;
			static float fragment_unnamed_330;
			static float4 fragment_unnamed_339;
			static float4 fragment_unnamed_376;
			static float fragment_unnamed_416;
			static float3 fragment_unnamed_424;
			static float2 fragment_unnamed_448;
			static float4 fragment_unnamed_458;
			static float4 fragment_unnamed_466;
			static bool fragment_unnamed_498;
			static bool fragment_unnamed_513;
			static float2 fragment_unnamed_552;

			void frag_main()
			{
				float2 fragment_unnamed_19 = fragment_input_0 + (-_Lut2D_Params.yz);
				fragment_unnamed_9.y = fragment_unnamed_19.x;
				fragment_unnamed_9.z = fragment_unnamed_19.y;
				fragment_unnamed_28.x = fragment_unnamed_9.y * _Lut2D_Params.x;
				fragment_unnamed_9.x = frac(fragment_unnamed_28.x);
				fragment_unnamed_28.x = fragment_unnamed_9.x / _Lut2D_Params.x;
				fragment_unnamed_9.w = fragment_unnamed_9.y + (-fragment_unnamed_28.x);
				float4 fragment_unnamed_56 = fragment_unnamed_9;
				float3 fragment_unnamed_63 = (fragment_unnamed_56.xzw * _Lut2D_Params.www) + (-0.41358840465545654296875f).xxx;
				fragment_unnamed_9.x = fragment_unnamed_63.x;
				fragment_unnamed_9.y = fragment_unnamed_63.y;
				fragment_unnamed_9.z = fragment_unnamed_63.z;
				float4 fragment_unnamed_70 = fragment_unnamed_9;
				float3 fragment_unnamed_79 = (fragment_unnamed_70.xyz * _HueSatCon.zzz) + 0.0275523960590362548828125f.xxx;
				fragment_unnamed_9.x = fragment_unnamed_79.x;
				fragment_unnamed_9.y = fragment_unnamed_79.y;
				fragment_unnamed_9.z = fragment_unnamed_79.z;
				float4 fragment_unnamed_86 = fragment_unnamed_9;
				float3 fragment_unnamed_90 = fragment_unnamed_86.xyz * 13.6054821014404296875f.xxx;
				fragment_unnamed_9.x = fragment_unnamed_90.x;
				fragment_unnamed_9.y = fragment_unnamed_90.y;
				fragment_unnamed_9.z = fragment_unnamed_90.z;
				float4 fragment_unnamed_97 = fragment_unnamed_9;
				float3 fragment_unnamed_99 = exp2(fragment_unnamed_97.xyz);
				fragment_unnamed_9.x = fragment_unnamed_99.x;
				fragment_unnamed_9.y = fragment_unnamed_99.y;
				fragment_unnamed_9.z = fragment_unnamed_99.z;
				float4 fragment_unnamed_106 = fragment_unnamed_9;
				float3 fragment_unnamed_110 = fragment_unnamed_106.xyz + (-0.04799599945545196533203125f).xxx;
				fragment_unnamed_9.x = fragment_unnamed_110.x;
				fragment_unnamed_9.y = fragment_unnamed_110.y;
				fragment_unnamed_9.z = fragment_unnamed_110.z;
				float4 fragment_unnamed_117 = fragment_unnamed_9;
				float3 fragment_unnamed_121 = fragment_unnamed_117.xyz * 0.17999999225139617919921875f.xxx;
				fragment_unnamed_9.x = fragment_unnamed_121.x;
				fragment_unnamed_9.y = fragment_unnamed_121.y;
				fragment_unnamed_9.z = fragment_unnamed_121.z;
				fragment_unnamed_28.x = dot(float3(0.390404999256134033203125f, 0.549941003322601318359375f, 0.008926319889724254608154296875f), fragment_unnamed_9.xyz);
				fragment_unnamed_28.y = dot(float3(0.070841602981090545654296875f, 0.963172018527984619140625f, 0.001357750035822391510009765625f), fragment_unnamed_9.xyz);
				fragment_unnamed_28.z = dot(float3(0.02310819923877716064453125f, 0.1280210018157958984375f, 0.936245024204254150390625f), fragment_unnamed_9.xyz);
				float3 fragment_unnamed_156 = fragment_unnamed_28.xyz * _ColorBalance;
				fragment_unnamed_9.x = fragment_unnamed_156.x;
				fragment_unnamed_9.y = fragment_unnamed_156.y;
				fragment_unnamed_9.z = fragment_unnamed_156.z;
				fragment_unnamed_28.x = dot(float3(2.85846996307373046875f, -1.62879002094268798828125f, -0.0248910002410411834716796875f), fragment_unnamed_9.xyz);
				fragment_unnamed_28.y = dot(float3(-0.21018199622631072998046875f, 1.1582000255584716796875f, 0.0003242809907533228397369384765625f), fragment_unnamed_9.xyz);
				fragment_unnamed_28.z = dot(float3(-0.0418119989335536956787109375f, -0.118169002234935760498046875f, 1.0686700344085693359375f), fragment_unnamed_9.xyz);
				float3 fragment_unnamed_191 = fragment_unnamed_28.xyz * _ColorFilter;
				fragment_unnamed_9.x = fragment_unnamed_191.x;
				fragment_unnamed_9.y = fragment_unnamed_191.y;
				fragment_unnamed_9.z = fragment_unnamed_191.z;
				fragment_unnamed_28.x = dot(fragment_unnamed_9.xyz, _ChannelMixerRed);
				fragment_unnamed_28.y = dot(fragment_unnamed_9.xyz, _ChannelMixerGreen);
				fragment_unnamed_28.z = dot(fragment_unnamed_9.xyz, _ChannelMixerBlue);
				float3 fragment_unnamed_223 = (fragment_unnamed_28.xyz * _Gain) + _Lift;
				fragment_unnamed_9.x = fragment_unnamed_223.x;
				fragment_unnamed_9.y = fragment_unnamed_223.y;
				fragment_unnamed_9.z = fragment_unnamed_223.z;
				float3 fragment_unnamed_233 = log2(abs(fragment_unnamed_9.xyz));
				fragment_unnamed_28.x = fragment_unnamed_233.x;
				fragment_unnamed_28.y = fragment_unnamed_233.y;
				fragment_unnamed_28.z = fragment_unnamed_233.z;
				float4 fragment_unnamed_240 = fragment_unnamed_9;
				float3 fragment_unnamed_247 = (fragment_unnamed_240.xyz * 3.4028234663852885981170418348452e+38f.xxx) + 0.5f.xxx;
				fragment_unnamed_9.x = fragment_unnamed_247.x;
				fragment_unnamed_9.y = fragment_unnamed_247.y;
				fragment_unnamed_9.z = fragment_unnamed_247.z;
				float4 fragment_unnamed_254 = fragment_unnamed_9;
				float3 fragment_unnamed_260 = clamp(fragment_unnamed_254.xyz, 0.0f.xxx, 1.0f.xxx);
				fragment_unnamed_9.x = fragment_unnamed_260.x;
				fragment_unnamed_9.y = fragment_unnamed_260.y;
				fragment_unnamed_9.z = fragment_unnamed_260.z;
				float4 fragment_unnamed_267 = fragment_unnamed_9;
				float3 fragment_unnamed_274 = (fragment_unnamed_267.xyz * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_9.x = fragment_unnamed_274.x;
				fragment_unnamed_9.y = fragment_unnamed_274.y;
				fragment_unnamed_9.z = fragment_unnamed_274.z;
				float4 fragment_unnamed_281 = fragment_unnamed_28;
				float3 fragment_unnamed_285 = fragment_unnamed_281.xyz * _InvGamma;
				fragment_unnamed_28.x = fragment_unnamed_285.x;
				fragment_unnamed_28.y = fragment_unnamed_285.y;
				fragment_unnamed_28.z = fragment_unnamed_285.z;
				float4 fragment_unnamed_292 = fragment_unnamed_28;
				float3 fragment_unnamed_294 = exp2(fragment_unnamed_292.xyz);
				fragment_unnamed_28.x = fragment_unnamed_294.x;
				fragment_unnamed_28.y = fragment_unnamed_294.y;
				fragment_unnamed_28.z = fragment_unnamed_294.z;
				float4 fragment_unnamed_301 = fragment_unnamed_9;
				float3 fragment_unnamed_305 = fragment_unnamed_301.xyz * fragment_unnamed_28.xyz;
				fragment_unnamed_9.x = fragment_unnamed_305.x;
				fragment_unnamed_9.y = fragment_unnamed_305.y;
				fragment_unnamed_9.z = fragment_unnamed_305.z;
				float4 fragment_unnamed_312 = fragment_unnamed_9;
				float3 fragment_unnamed_315 = max(fragment_unnamed_312.xyz, 0.0f.xxx);
				fragment_unnamed_9.x = fragment_unnamed_315.x;
				fragment_unnamed_9.y = fragment_unnamed_315.y;
				fragment_unnamed_9.z = fragment_unnamed_315.z;
				fragment_unnamed_324 = fragment_unnamed_9.y >= fragment_unnamed_9.z;
				fragment_unnamed_330 = float(fragment_unnamed_324);
				fragment_unnamed_28.x = fragment_unnamed_9.zy.x;
				fragment_unnamed_28.y = fragment_unnamed_9.zy.y;
				float2 fragment_unnamed_345 = fragment_unnamed_9.yz + (-fragment_unnamed_28.xy);
				fragment_unnamed_339.x = fragment_unnamed_345.x;
				fragment_unnamed_339.y = fragment_unnamed_345.y;
				fragment_unnamed_28.z = -1.0f;
				fragment_unnamed_28.w = 0.666666686534881591796875f;
				fragment_unnamed_339.z = 1.0f;
				fragment_unnamed_339.w = -1.0f;
				fragment_unnamed_28 = (fragment_unnamed_330.xxxx * fragment_unnamed_339.xywz) + fragment_unnamed_28.xywz;
				fragment_unnamed_324 = fragment_unnamed_9.x >= fragment_unnamed_28.x;
				fragment_unnamed_330 = float(fragment_unnamed_324);
				fragment_unnamed_339.z = fragment_unnamed_28.w;
				fragment_unnamed_28.w = fragment_unnamed_9.x;
				fragment_unnamed_376.x = dot(fragment_unnamed_9.xyz, float3(0.21267290413379669189453125f, 0.715152204036712646484375f, 0.072175003588199615478515625f));
				fragment_unnamed_339.x = fragment_unnamed_28.wyx.x;
				fragment_unnamed_339.y = fragment_unnamed_28.wyx.y;
				fragment_unnamed_339.w = fragment_unnamed_28.wyx.z;
				fragment_unnamed_339 = (-fragment_unnamed_28) + fragment_unnamed_339;
				fragment_unnamed_9 = (fragment_unnamed_330.xxxx * fragment_unnamed_339) + fragment_unnamed_28;
				fragment_unnamed_28.x = min(fragment_unnamed_9.y, fragment_unnamed_9.w);
				fragment_unnamed_28.x = fragment_unnamed_9.x + (-fragment_unnamed_28.x);
				fragment_unnamed_416 = (fragment_unnamed_28.x * 6.0f) + 9.9999997473787516355514526367188e-05f;
				fragment_unnamed_424.x = (-fragment_unnamed_9.y) + fragment_unnamed_9.w;
				fragment_unnamed_424.x /= fragment_unnamed_416;
				fragment_unnamed_424.x += fragment_unnamed_9.z;
				fragment_unnamed_339.x = abs(fragment_unnamed_424.x);
				fragment_unnamed_448.x = fragment_unnamed_339.x + _HueSatCon.x;
				fragment_unnamed_376.y = 0.25f;
				fragment_unnamed_448.y = 0.25f;
				fragment_unnamed_458 = _Curves.SampleLevel(sampler_Curves, fragment_unnamed_448, 0.0f);
				fragment_unnamed_466 = _Curves.SampleLevel(sampler_Curves, fragment_unnamed_376.xy, 0.0f).wxyz;
				fragment_unnamed_466.x = fragment_unnamed_466.x;
				fragment_unnamed_466.x = clamp(fragment_unnamed_466.x, 0.0f, 1.0f);
				fragment_unnamed_458.x = fragment_unnamed_458.x;
				fragment_unnamed_458.x = clamp(fragment_unnamed_458.x, 0.0f, 1.0f);
				fragment_unnamed_424.x = fragment_unnamed_448.x + fragment_unnamed_458.x;
				fragment_unnamed_424 = fragment_unnamed_424.xxx + float3(-0.5f, 0.5f, -1.5f);
				fragment_unnamed_498 = 1.0f < fragment_unnamed_424.x;
				float fragment_unnamed_504;
				if (fragment_unnamed_498)
				{
					fragment_unnamed_504 = fragment_unnamed_424.z;
				}
				else
				{
					fragment_unnamed_504 = fragment_unnamed_424.x;
				}
				fragment_unnamed_330 = fragment_unnamed_504;
				fragment_unnamed_513 = fragment_unnamed_424.x < 0.0f;
				float fragment_unnamed_518;
				if (fragment_unnamed_513)
				{
					fragment_unnamed_518 = fragment_unnamed_424.y;
				}
				else
				{
					fragment_unnamed_518 = fragment_unnamed_330;
				}
				fragment_unnamed_424.x = fragment_unnamed_518;
				fragment_unnamed_424 = fragment_unnamed_424.xxx + float3(1.0f, 0.666666686534881591796875f, 0.3333333432674407958984375f);
				fragment_unnamed_424 = frac(fragment_unnamed_424);
				fragment_unnamed_424 = (fragment_unnamed_424 * 6.0f.xxx) + (-3.0f).xxx;
				fragment_unnamed_424 = abs(fragment_unnamed_424) + (-1.0f).xxx;
				fragment_unnamed_424 = clamp(fragment_unnamed_424, 0.0f.xxx, 1.0f.xxx);
				fragment_unnamed_424 += (-1.0f).xxx;
				fragment_unnamed_416 = fragment_unnamed_9.x + 9.9999997473787516355514526367188e-05f;
				fragment_unnamed_552.x = fragment_unnamed_28.x / fragment_unnamed_416;
				fragment_unnamed_424 = (fragment_unnamed_552.xxx * fragment_unnamed_424) + 1.0f.xxx;
				float3 fragment_unnamed_567 = fragment_unnamed_424 * fragment_unnamed_9.xxx;
				fragment_unnamed_28.x = fragment_unnamed_567.x;
				fragment_unnamed_28.y = fragment_unnamed_567.y;
				fragment_unnamed_28.z = fragment_unnamed_567.z;
				fragment_unnamed_28.x = dot(fragment_unnamed_28.xyz, float3(0.21267290413379669189453125f, 0.715152204036712646484375f, 0.072175003588199615478515625f));
				float4 fragment_unnamed_578 = fragment_unnamed_9;
				float3 fragment_unnamed_585 = (fragment_unnamed_578.xxx * fragment_unnamed_424) + (-fragment_unnamed_28.xxx);
				fragment_unnamed_9.x = fragment_unnamed_585.x;
				fragment_unnamed_9.y = fragment_unnamed_585.y;
				fragment_unnamed_9.z = fragment_unnamed_585.z;
				fragment_unnamed_339.y = 0.25f;
				fragment_unnamed_552.y = 0.25f;
				fragment_unnamed_376 = _Curves.SampleLevel(sampler_Curves, fragment_unnamed_339.xy, 0.0f).yxzw;
				fragment_unnamed_339 = _Curves.SampleLevel(sampler_Curves, fragment_unnamed_552, 0.0f).zxyw;
				fragment_unnamed_339.x = fragment_unnamed_339.x;
				fragment_unnamed_339.x = clamp(fragment_unnamed_339.x, 0.0f, 1.0f);
				fragment_unnamed_376.x = fragment_unnamed_376.x;
				fragment_unnamed_376.x = clamp(fragment_unnamed_376.x, 0.0f, 1.0f);
				fragment_unnamed_330 = fragment_unnamed_376.x + fragment_unnamed_376.x;
				fragment_unnamed_330 = dot(fragment_unnamed_339.xx, fragment_unnamed_330.xx);
				fragment_unnamed_330 *= fragment_unnamed_466.x;
				fragment_unnamed_330 = dot(_HueSatCon.yy, fragment_unnamed_330.xx);
				float4 fragment_unnamed_638 = fragment_unnamed_9;
				float3 fragment_unnamed_643 = (fragment_unnamed_330.xxx * fragment_unnamed_638.xyz) + fragment_unnamed_28.xxx;
				fragment_unnamed_9.x = fragment_unnamed_643.x;
				fragment_unnamed_9.y = fragment_unnamed_643.y;
				fragment_unnamed_9.z = fragment_unnamed_643.z;
				float4 fragment_unnamed_650 = fragment_unnamed_9;
				float3 fragment_unnamed_652 = max(fragment_unnamed_650.xyz, 0.0f.xxx);
				fragment_unnamed_9.x = fragment_unnamed_652.x;
				fragment_unnamed_9.y = fragment_unnamed_652.y;
				fragment_unnamed_9.z = fragment_unnamed_652.z;
				float3 fragment_unnamed_666 = (fragment_unnamed_9.xyz * 0.2626772224903106689453125f.xxx) + 0.069599993526935577392578125f.xxx;
				fragment_unnamed_28.x = fragment_unnamed_666.x;
				fragment_unnamed_28.y = fragment_unnamed_666.y;
				fragment_unnamed_28.z = fragment_unnamed_666.z;
				float3 fragment_unnamed_677 = fragment_unnamed_9.xyz * 1.31338608264923095703125f.xxx;
				fragment_unnamed_339.x = fragment_unnamed_677.x;
				fragment_unnamed_339.y = fragment_unnamed_677.y;
				fragment_unnamed_339.z = fragment_unnamed_677.z;
				float4 fragment_unnamed_684 = fragment_unnamed_9;
				float3 fragment_unnamed_689 = (fragment_unnamed_684.xyz * 0.2626772224903106689453125f.xxx) + 0.2899999916553497314453125f.xxx;
				fragment_unnamed_9.x = fragment_unnamed_689.x;
				fragment_unnamed_9.y = fragment_unnamed_689.y;
				fragment_unnamed_9.z = fragment_unnamed_689.z;
				float4 fragment_unnamed_698 = fragment_unnamed_9;
				float3 fragment_unnamed_703 = (fragment_unnamed_339.xyz * fragment_unnamed_698.xyz) + 0.081600010395050048828125f.xxx;
				fragment_unnamed_9.x = fragment_unnamed_703.x;
				fragment_unnamed_9.y = fragment_unnamed_703.y;
				fragment_unnamed_9.z = fragment_unnamed_703.z;
				float4 fragment_unnamed_712 = fragment_unnamed_28;
				float3 fragment_unnamed_717 = (fragment_unnamed_339.xyz * fragment_unnamed_712.xyz) + 0.0054399999789893627166748046875f.xxx;
				fragment_unnamed_28.x = fragment_unnamed_717.x;
				fragment_unnamed_28.y = fragment_unnamed_717.y;
				fragment_unnamed_28.z = fragment_unnamed_717.z;
				float4 fragment_unnamed_726 = fragment_unnamed_9;
				float3 fragment_unnamed_728 = fragment_unnamed_28.xyz / fragment_unnamed_726.xyz;
				fragment_unnamed_9.x = fragment_unnamed_728.x;
				fragment_unnamed_9.y = fragment_unnamed_728.y;
				fragment_unnamed_9.z = fragment_unnamed_728.z;
				float4 fragment_unnamed_735 = fragment_unnamed_9;
				float3 fragment_unnamed_739 = fragment_unnamed_735.xyz + (-0.066666662693023681640625f).xxx;
				fragment_unnamed_9.x = fragment_unnamed_739.x;
				fragment_unnamed_9.y = fragment_unnamed_739.y;
				fragment_unnamed_9.z = fragment_unnamed_739.z;
				float4 fragment_unnamed_746 = fragment_unnamed_9;
				float3 fragment_unnamed_748 = fragment_unnamed_746.xyz * 1.31338608264923095703125f.xxx;
				fragment_unnamed_9.x = fragment_unnamed_748.x;
				fragment_unnamed_9.y = fragment_unnamed_748.y;
				fragment_unnamed_9.z = fragment_unnamed_748.z;
				float3 fragment_unnamed_759 = max(fragment_unnamed_9.xyz, 0.0f.xxx);
				fragment_output_0.x = fragment_unnamed_759.x;
				fragment_output_0.y = fragment_unnamed_759.y;
				fragment_output_0.z = fragment_unnamed_759.z;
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

			#endif // defined(TONEMAPPING_NEUTRAL) && !defined(TONEMAPPING_ACES) && !defined(TONEMAPPING_CUSTOM)


			#if defined(TONEMAPPING_CUSTOM) && !defined(TONEMAPPING_ACES) && !defined(TONEMAPPING_NEUTRAL)
			#define ANY_SHADER_VARIANT_ACTIVE

			float _RenderViewportScaleFactor;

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
				float2 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float2 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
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
				vertex_output_0 = vertex_unnamed_38 * _RenderViewportScaleFactor.xx;
				vertex_output_1 = (vertex_input_0.xy * 0.5f.xx) + 0.5f.xx;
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


			float4 _Lut2D_Params;
			float3 _HueSatCon;
			float3 _ColorBalance;
			float3 _ColorFilter;
			float3 _ChannelMixerRed;
			float3 _ChannelMixerGreen;
			float3 _ChannelMixerBlue;
			float3 _Gain;
			float3 _Lift;
			float3 _InvGamma;
			float4 _CustomToneCurve;
			float4 _MidSegmentA;
			float4 _ShoSegmentA;
			float4 _ToeSegmentA;
			float4 _MidSegmentB;
			float4 _ShoSegmentB;
			float4 _ToeSegmentB;

			Texture2D<float4> _Curves;
			SamplerState sampler_Curves;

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
			static float4 fragment_unnamed_28;
			static bool fragment_unnamed_324;
			static float fragment_unnamed_330;
			static float4 fragment_unnamed_339;
			static float4 fragment_unnamed_376;
			static float fragment_unnamed_416;
			static float3 fragment_unnamed_424;
			static float2 fragment_unnamed_448;
			static float4 fragment_unnamed_458;
			static float4 fragment_unnamed_466;
			static bool fragment_unnamed_498;
			static bool fragment_unnamed_513;
			static float2 fragment_unnamed_552;
			static bool2 fragment_unnamed_673;
			static bool4 fragment_unnamed_682;
			static float fragment_unnamed_701;
			static bool fragment_unnamed_717;
			static bool fragment_unnamed_809;

			void frag_main()
			{
				float2 fragment_unnamed_19 = fragment_input_0 + (-_Lut2D_Params.yz);
				fragment_unnamed_9.y = fragment_unnamed_19.x;
				fragment_unnamed_9.z = fragment_unnamed_19.y;
				fragment_unnamed_28.x = fragment_unnamed_9.y * _Lut2D_Params.x;
				fragment_unnamed_9.x = frac(fragment_unnamed_28.x);
				fragment_unnamed_28.x = fragment_unnamed_9.x / _Lut2D_Params.x;
				fragment_unnamed_9.w = fragment_unnamed_9.y + (-fragment_unnamed_28.x);
				float4 fragment_unnamed_56 = fragment_unnamed_9;
				float3 fragment_unnamed_63 = (fragment_unnamed_56.xzw * _Lut2D_Params.www) + (-0.41358840465545654296875f).xxx;
				fragment_unnamed_9.x = fragment_unnamed_63.x;
				fragment_unnamed_9.y = fragment_unnamed_63.y;
				fragment_unnamed_9.z = fragment_unnamed_63.z;
				float4 fragment_unnamed_70 = fragment_unnamed_9;
				float3 fragment_unnamed_79 = (fragment_unnamed_70.xyz * _HueSatCon.zzz) + 0.0275523960590362548828125f.xxx;
				fragment_unnamed_9.x = fragment_unnamed_79.x;
				fragment_unnamed_9.y = fragment_unnamed_79.y;
				fragment_unnamed_9.z = fragment_unnamed_79.z;
				float4 fragment_unnamed_86 = fragment_unnamed_9;
				float3 fragment_unnamed_90 = fragment_unnamed_86.xyz * 13.6054821014404296875f.xxx;
				fragment_unnamed_9.x = fragment_unnamed_90.x;
				fragment_unnamed_9.y = fragment_unnamed_90.y;
				fragment_unnamed_9.z = fragment_unnamed_90.z;
				float4 fragment_unnamed_97 = fragment_unnamed_9;
				float3 fragment_unnamed_99 = exp2(fragment_unnamed_97.xyz);
				fragment_unnamed_9.x = fragment_unnamed_99.x;
				fragment_unnamed_9.y = fragment_unnamed_99.y;
				fragment_unnamed_9.z = fragment_unnamed_99.z;
				float4 fragment_unnamed_106 = fragment_unnamed_9;
				float3 fragment_unnamed_110 = fragment_unnamed_106.xyz + (-0.04799599945545196533203125f).xxx;
				fragment_unnamed_9.x = fragment_unnamed_110.x;
				fragment_unnamed_9.y = fragment_unnamed_110.y;
				fragment_unnamed_9.z = fragment_unnamed_110.z;
				float4 fragment_unnamed_117 = fragment_unnamed_9;
				float3 fragment_unnamed_121 = fragment_unnamed_117.xyz * 0.17999999225139617919921875f.xxx;
				fragment_unnamed_9.x = fragment_unnamed_121.x;
				fragment_unnamed_9.y = fragment_unnamed_121.y;
				fragment_unnamed_9.z = fragment_unnamed_121.z;
				fragment_unnamed_28.x = dot(float3(0.390404999256134033203125f, 0.549941003322601318359375f, 0.008926319889724254608154296875f), fragment_unnamed_9.xyz);
				fragment_unnamed_28.y = dot(float3(0.070841602981090545654296875f, 0.963172018527984619140625f, 0.001357750035822391510009765625f), fragment_unnamed_9.xyz);
				fragment_unnamed_28.z = dot(float3(0.02310819923877716064453125f, 0.1280210018157958984375f, 0.936245024204254150390625f), fragment_unnamed_9.xyz);
				float3 fragment_unnamed_156 = fragment_unnamed_28.xyz * _ColorBalance;
				fragment_unnamed_9.x = fragment_unnamed_156.x;
				fragment_unnamed_9.y = fragment_unnamed_156.y;
				fragment_unnamed_9.z = fragment_unnamed_156.z;
				fragment_unnamed_28.x = dot(float3(2.85846996307373046875f, -1.62879002094268798828125f, -0.0248910002410411834716796875f), fragment_unnamed_9.xyz);
				fragment_unnamed_28.y = dot(float3(-0.21018199622631072998046875f, 1.1582000255584716796875f, 0.0003242809907533228397369384765625f), fragment_unnamed_9.xyz);
				fragment_unnamed_28.z = dot(float3(-0.0418119989335536956787109375f, -0.118169002234935760498046875f, 1.0686700344085693359375f), fragment_unnamed_9.xyz);
				float3 fragment_unnamed_191 = fragment_unnamed_28.xyz * _ColorFilter;
				fragment_unnamed_9.x = fragment_unnamed_191.x;
				fragment_unnamed_9.y = fragment_unnamed_191.y;
				fragment_unnamed_9.z = fragment_unnamed_191.z;
				fragment_unnamed_28.x = dot(fragment_unnamed_9.xyz, _ChannelMixerRed);
				fragment_unnamed_28.y = dot(fragment_unnamed_9.xyz, _ChannelMixerGreen);
				fragment_unnamed_28.z = dot(fragment_unnamed_9.xyz, _ChannelMixerBlue);
				float3 fragment_unnamed_223 = (fragment_unnamed_28.xyz * _Gain) + _Lift;
				fragment_unnamed_9.x = fragment_unnamed_223.x;
				fragment_unnamed_9.y = fragment_unnamed_223.y;
				fragment_unnamed_9.z = fragment_unnamed_223.z;
				float3 fragment_unnamed_233 = log2(abs(fragment_unnamed_9.xyz));
				fragment_unnamed_28.x = fragment_unnamed_233.x;
				fragment_unnamed_28.y = fragment_unnamed_233.y;
				fragment_unnamed_28.z = fragment_unnamed_233.z;
				float4 fragment_unnamed_240 = fragment_unnamed_9;
				float3 fragment_unnamed_247 = (fragment_unnamed_240.xyz * 3.4028234663852885981170418348452e+38f.xxx) + 0.5f.xxx;
				fragment_unnamed_9.x = fragment_unnamed_247.x;
				fragment_unnamed_9.y = fragment_unnamed_247.y;
				fragment_unnamed_9.z = fragment_unnamed_247.z;
				float4 fragment_unnamed_254 = fragment_unnamed_9;
				float3 fragment_unnamed_260 = clamp(fragment_unnamed_254.xyz, 0.0f.xxx, 1.0f.xxx);
				fragment_unnamed_9.x = fragment_unnamed_260.x;
				fragment_unnamed_9.y = fragment_unnamed_260.y;
				fragment_unnamed_9.z = fragment_unnamed_260.z;
				float4 fragment_unnamed_267 = fragment_unnamed_9;
				float3 fragment_unnamed_274 = (fragment_unnamed_267.xyz * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_9.x = fragment_unnamed_274.x;
				fragment_unnamed_9.y = fragment_unnamed_274.y;
				fragment_unnamed_9.z = fragment_unnamed_274.z;
				float4 fragment_unnamed_281 = fragment_unnamed_28;
				float3 fragment_unnamed_285 = fragment_unnamed_281.xyz * _InvGamma;
				fragment_unnamed_28.x = fragment_unnamed_285.x;
				fragment_unnamed_28.y = fragment_unnamed_285.y;
				fragment_unnamed_28.z = fragment_unnamed_285.z;
				float4 fragment_unnamed_292 = fragment_unnamed_28;
				float3 fragment_unnamed_294 = exp2(fragment_unnamed_292.xyz);
				fragment_unnamed_28.x = fragment_unnamed_294.x;
				fragment_unnamed_28.y = fragment_unnamed_294.y;
				fragment_unnamed_28.z = fragment_unnamed_294.z;
				float4 fragment_unnamed_301 = fragment_unnamed_9;
				float3 fragment_unnamed_305 = fragment_unnamed_301.xyz * fragment_unnamed_28.xyz;
				fragment_unnamed_9.x = fragment_unnamed_305.x;
				fragment_unnamed_9.y = fragment_unnamed_305.y;
				fragment_unnamed_9.z = fragment_unnamed_305.z;
				float4 fragment_unnamed_312 = fragment_unnamed_9;
				float3 fragment_unnamed_315 = max(fragment_unnamed_312.xyz, 0.0f.xxx);
				fragment_unnamed_9.x = fragment_unnamed_315.x;
				fragment_unnamed_9.y = fragment_unnamed_315.y;
				fragment_unnamed_9.z = fragment_unnamed_315.z;
				fragment_unnamed_324 = fragment_unnamed_9.y >= fragment_unnamed_9.z;
				fragment_unnamed_330 = float(fragment_unnamed_324);
				fragment_unnamed_28.x = fragment_unnamed_9.zy.x;
				fragment_unnamed_28.y = fragment_unnamed_9.zy.y;
				float2 fragment_unnamed_345 = fragment_unnamed_9.yz + (-fragment_unnamed_28.xy);
				fragment_unnamed_339.x = fragment_unnamed_345.x;
				fragment_unnamed_339.y = fragment_unnamed_345.y;
				fragment_unnamed_28.z = -1.0f;
				fragment_unnamed_28.w = 0.666666686534881591796875f;
				fragment_unnamed_339.z = 1.0f;
				fragment_unnamed_339.w = -1.0f;
				fragment_unnamed_28 = (fragment_unnamed_330.xxxx * fragment_unnamed_339.xywz) + fragment_unnamed_28.xywz;
				fragment_unnamed_324 = fragment_unnamed_9.x >= fragment_unnamed_28.x;
				fragment_unnamed_330 = float(fragment_unnamed_324);
				fragment_unnamed_339.z = fragment_unnamed_28.w;
				fragment_unnamed_28.w = fragment_unnamed_9.x;
				fragment_unnamed_376.x = dot(fragment_unnamed_9.xyz, float3(0.21267290413379669189453125f, 0.715152204036712646484375f, 0.072175003588199615478515625f));
				fragment_unnamed_339.x = fragment_unnamed_28.wyx.x;
				fragment_unnamed_339.y = fragment_unnamed_28.wyx.y;
				fragment_unnamed_339.w = fragment_unnamed_28.wyx.z;
				fragment_unnamed_339 = (-fragment_unnamed_28) + fragment_unnamed_339;
				fragment_unnamed_9 = (fragment_unnamed_330.xxxx * fragment_unnamed_339) + fragment_unnamed_28;
				fragment_unnamed_28.x = min(fragment_unnamed_9.y, fragment_unnamed_9.w);
				fragment_unnamed_28.x = fragment_unnamed_9.x + (-fragment_unnamed_28.x);
				fragment_unnamed_416 = (fragment_unnamed_28.x * 6.0f) + 9.9999997473787516355514526367188e-05f;
				fragment_unnamed_424.x = (-fragment_unnamed_9.y) + fragment_unnamed_9.w;
				fragment_unnamed_424.x /= fragment_unnamed_416;
				fragment_unnamed_424.x += fragment_unnamed_9.z;
				fragment_unnamed_339.x = abs(fragment_unnamed_424.x);
				fragment_unnamed_448.x = fragment_unnamed_339.x + _HueSatCon.x;
				fragment_unnamed_376.y = 0.25f;
				fragment_unnamed_448.y = 0.25f;
				fragment_unnamed_458 = _Curves.SampleLevel(sampler_Curves, fragment_unnamed_448, 0.0f);
				fragment_unnamed_466 = _Curves.SampleLevel(sampler_Curves, fragment_unnamed_376.xy, 0.0f).wxyz;
				fragment_unnamed_466.x = fragment_unnamed_466.x;
				fragment_unnamed_466.x = clamp(fragment_unnamed_466.x, 0.0f, 1.0f);
				fragment_unnamed_458.x = fragment_unnamed_458.x;
				fragment_unnamed_458.x = clamp(fragment_unnamed_458.x, 0.0f, 1.0f);
				fragment_unnamed_424.x = fragment_unnamed_448.x + fragment_unnamed_458.x;
				fragment_unnamed_424 = fragment_unnamed_424.xxx + float3(-0.5f, 0.5f, -1.5f);
				fragment_unnamed_498 = 1.0f < fragment_unnamed_424.x;
				float fragment_unnamed_504;
				if (fragment_unnamed_498)
				{
					fragment_unnamed_504 = fragment_unnamed_424.z;
				}
				else
				{
					fragment_unnamed_504 = fragment_unnamed_424.x;
				}
				fragment_unnamed_330 = fragment_unnamed_504;
				fragment_unnamed_513 = fragment_unnamed_424.x < 0.0f;
				float fragment_unnamed_518;
				if (fragment_unnamed_513)
				{
					fragment_unnamed_518 = fragment_unnamed_424.y;
				}
				else
				{
					fragment_unnamed_518 = fragment_unnamed_330;
				}
				fragment_unnamed_424.x = fragment_unnamed_518;
				fragment_unnamed_424 = fragment_unnamed_424.xxx + float3(1.0f, 0.666666686534881591796875f, 0.3333333432674407958984375f);
				fragment_unnamed_424 = frac(fragment_unnamed_424);
				fragment_unnamed_424 = (fragment_unnamed_424 * 6.0f.xxx) + (-3.0f).xxx;
				fragment_unnamed_424 = abs(fragment_unnamed_424) + (-1.0f).xxx;
				fragment_unnamed_424 = clamp(fragment_unnamed_424, 0.0f.xxx, 1.0f.xxx);
				fragment_unnamed_424 += (-1.0f).xxx;
				fragment_unnamed_416 = fragment_unnamed_9.x + 9.9999997473787516355514526367188e-05f;
				fragment_unnamed_552.x = fragment_unnamed_28.x / fragment_unnamed_416;
				fragment_unnamed_424 = (fragment_unnamed_552.xxx * fragment_unnamed_424) + 1.0f.xxx;
				float3 fragment_unnamed_567 = fragment_unnamed_424 * fragment_unnamed_9.xxx;
				fragment_unnamed_28.x = fragment_unnamed_567.x;
				fragment_unnamed_28.y = fragment_unnamed_567.y;
				fragment_unnamed_28.z = fragment_unnamed_567.z;
				fragment_unnamed_28.x = dot(fragment_unnamed_28.xyz, float3(0.21267290413379669189453125f, 0.715152204036712646484375f, 0.072175003588199615478515625f));
				float4 fragment_unnamed_578 = fragment_unnamed_9;
				float3 fragment_unnamed_585 = (fragment_unnamed_578.xxx * fragment_unnamed_424) + (-fragment_unnamed_28.xxx);
				fragment_unnamed_9.x = fragment_unnamed_585.x;
				fragment_unnamed_9.y = fragment_unnamed_585.y;
				fragment_unnamed_9.z = fragment_unnamed_585.z;
				fragment_unnamed_339.y = 0.25f;
				fragment_unnamed_552.y = 0.25f;
				fragment_unnamed_376 = _Curves.SampleLevel(sampler_Curves, fragment_unnamed_339.xy, 0.0f).yxzw;
				fragment_unnamed_339 = _Curves.SampleLevel(sampler_Curves, fragment_unnamed_552, 0.0f).zxyw;
				fragment_unnamed_339.x = fragment_unnamed_339.x;
				fragment_unnamed_339.x = clamp(fragment_unnamed_339.x, 0.0f, 1.0f);
				fragment_unnamed_376.x = fragment_unnamed_376.x;
				fragment_unnamed_376.x = clamp(fragment_unnamed_376.x, 0.0f, 1.0f);
				fragment_unnamed_330 = fragment_unnamed_376.x + fragment_unnamed_376.x;
				fragment_unnamed_330 = dot(fragment_unnamed_339.xx, fragment_unnamed_330.xx);
				fragment_unnamed_330 *= fragment_unnamed_466.x;
				fragment_unnamed_330 = dot(_HueSatCon.yy, fragment_unnamed_330.xx);
				float4 fragment_unnamed_638 = fragment_unnamed_9;
				float3 fragment_unnamed_643 = (fragment_unnamed_330.xxx * fragment_unnamed_638.xyz) + fragment_unnamed_28.xxx;
				fragment_unnamed_9.x = fragment_unnamed_643.x;
				fragment_unnamed_9.y = fragment_unnamed_643.y;
				fragment_unnamed_9.z = fragment_unnamed_643.z;
				float4 fragment_unnamed_650 = fragment_unnamed_9;
				float3 fragment_unnamed_652 = max(fragment_unnamed_650.xyz, 0.0f.xxx);
				fragment_unnamed_9.x = fragment_unnamed_652.x;
				fragment_unnamed_9.y = fragment_unnamed_652.y;
				fragment_unnamed_9.z = fragment_unnamed_652.z;
				float3 fragment_unnamed_664 = fragment_unnamed_9.xyz * _CustomToneCurve.xxx;
				fragment_unnamed_28.x = fragment_unnamed_664.x;
				fragment_unnamed_28.y = fragment_unnamed_664.y;
				fragment_unnamed_28.z = fragment_unnamed_664.z;
				fragment_unnamed_673 = bool4(fragment_unnamed_28.zzzz.x < _CustomToneCurve.yzyz.x, fragment_unnamed_28.zzzz.y < _CustomToneCurve.yzyz.y, fragment_unnamed_28.zzzz.z < _CustomToneCurve.yzyz.z, fragment_unnamed_28.zzzz.w < _CustomToneCurve.yzyz.w).xy;
				fragment_unnamed_682 = bool4(fragment_unnamed_28.xxyy.x < _CustomToneCurve.yzyz.x, fragment_unnamed_28.xxyy.y < _CustomToneCurve.yzyz.y, fragment_unnamed_28.xxyy.z < _CustomToneCurve.yzyz.z, fragment_unnamed_28.xxyy.w < _CustomToneCurve.yzyz.w);
				fragment_unnamed_376 = fragment_unnamed_673.y ? _MidSegmentA : _ShoSegmentA;
				fragment_unnamed_376 = fragment_unnamed_673.x ? _ToeSegmentA : fragment_unnamed_376;
				fragment_unnamed_701 = (fragment_unnamed_9.z * _CustomToneCurve.x) + (-fragment_unnamed_376.x);
				fragment_unnamed_701 = fragment_unnamed_376.z * fragment_unnamed_701;
				fragment_unnamed_330 = log2(fragment_unnamed_701);
				fragment_unnamed_717 = 0.0f < fragment_unnamed_701;
				float2 fragment_unnamed_723;
				if (fragment_unnamed_673.y)
				{
					fragment_unnamed_723 = _MidSegmentB.xy;
				}
				else
				{
					fragment_unnamed_723 = _ShoSegmentB.xy;
				}
				fragment_unnamed_28.x = fragment_unnamed_723.x;
				fragment_unnamed_28.y = fragment_unnamed_723.y;
				float2 fragment_unnamed_740;
				if (fragment_unnamed_673.x)
				{
					fragment_unnamed_740 = _ToeSegmentB.xy;
				}
				else
				{
					fragment_unnamed_740 = fragment_unnamed_28.xy;
				}
				fragment_unnamed_28.x = fragment_unnamed_740.x;
				fragment_unnamed_28.y = fragment_unnamed_740.y;
				fragment_unnamed_330 *= fragment_unnamed_28.y;
				fragment_unnamed_330 = (fragment_unnamed_330 * 0.693147182464599609375f) + fragment_unnamed_28.x;
				fragment_unnamed_330 *= 1.44269502162933349609375f;
				fragment_unnamed_330 = exp2(fragment_unnamed_330);
				fragment_unnamed_701 = fragment_unnamed_717 ? fragment_unnamed_330 : 0.0f;
				fragment_unnamed_28.z = (fragment_unnamed_701 * fragment_unnamed_376.w) + fragment_unnamed_376.y;
				fragment_unnamed_376 = fragment_unnamed_682.y ? _MidSegmentA : _ShoSegmentA;
				fragment_unnamed_376 = fragment_unnamed_682.x ? _ToeSegmentA : fragment_unnamed_376;
				fragment_unnamed_9.x = (fragment_unnamed_9.x * _CustomToneCurve.x) + (-fragment_unnamed_376.x);
				fragment_unnamed_9.x = fragment_unnamed_376.z * fragment_unnamed_9.x;
				fragment_unnamed_701 = log2(fragment_unnamed_9.x);
				fragment_unnamed_809 = 0.0f < fragment_unnamed_9.x;
				float fragment_unnamed_815;
				if (fragment_unnamed_682.y)
				{
					fragment_unnamed_815 = _MidSegmentB.x;
				}
				else
				{
					fragment_unnamed_815 = _ShoSegmentB.x;
				}
				fragment_unnamed_458.x = fragment_unnamed_815;
				float fragment_unnamed_827;
				if (fragment_unnamed_682.y)
				{
					fragment_unnamed_827 = _MidSegmentB.y;
				}
				else
				{
					fragment_unnamed_827 = _ShoSegmentB.y;
				}
				fragment_unnamed_458.y = fragment_unnamed_827;
				float fragment_unnamed_839;
				if (fragment_unnamed_682.w)
				{
					fragment_unnamed_839 = _MidSegmentB.x;
				}
				else
				{
					fragment_unnamed_839 = _ShoSegmentB.x;
				}
				fragment_unnamed_458.z = fragment_unnamed_839;
				float fragment_unnamed_851;
				if (fragment_unnamed_682.w)
				{
					fragment_unnamed_851 = _MidSegmentB.y;
				}
				else
				{
					fragment_unnamed_851 = _ShoSegmentB.y;
				}
				fragment_unnamed_458.w = fragment_unnamed_851;
				float4 hlslcc_movcTemp = fragment_unnamed_458;
				float fragment_unnamed_866;
				if (fragment_unnamed_682.x)
				{
					fragment_unnamed_866 = _ToeSegmentB.x;
				}
				else
				{
					fragment_unnamed_866 = fragment_unnamed_458.x;
				}
				hlslcc_movcTemp.x = fragment_unnamed_866;
				float fragment_unnamed_878;
				if (fragment_unnamed_682.x)
				{
					fragment_unnamed_878 = _ToeSegmentB.y;
				}
				else
				{
					fragment_unnamed_878 = fragment_unnamed_458.y;
				}
				hlslcc_movcTemp.y = fragment_unnamed_878;
				float fragment_unnamed_890;
				if (fragment_unnamed_682.z)
				{
					fragment_unnamed_890 = _ToeSegmentB.x;
				}
				else
				{
					fragment_unnamed_890 = fragment_unnamed_458.z;
				}
				hlslcc_movcTemp.z = fragment_unnamed_890;
				float fragment_unnamed_902;
				if (fragment_unnamed_682.z)
				{
					fragment_unnamed_902 = _ToeSegmentB.y;
				}
				else
				{
					fragment_unnamed_902 = fragment_unnamed_458.w;
				}
				hlslcc_movcTemp.w = fragment_unnamed_902;
				fragment_unnamed_458 = hlslcc_movcTemp;
				fragment_unnamed_701 *= fragment_unnamed_458.y;
				fragment_unnamed_701 = (fragment_unnamed_701 * 0.693147182464599609375f) + fragment_unnamed_458.x;
				fragment_unnamed_701 *= 1.44269502162933349609375f;
				fragment_unnamed_701 = exp2(fragment_unnamed_701);
				fragment_unnamed_9.x = fragment_unnamed_809 ? fragment_unnamed_701 : 0.0f;
				fragment_unnamed_28.x = (fragment_unnamed_9.x * fragment_unnamed_376.w) + fragment_unnamed_376.y;
				fragment_unnamed_376 = fragment_unnamed_682.w ? _MidSegmentA : _ShoSegmentA;
				fragment_unnamed_339 = fragment_unnamed_682.z ? _ToeSegmentA : fragment_unnamed_376;
				fragment_unnamed_9.x = (fragment_unnamed_9.y * _CustomToneCurve.x) + (-fragment_unnamed_339.x);
				fragment_unnamed_9.x = fragment_unnamed_339.z * fragment_unnamed_9.x;
				fragment_unnamed_424.x = log2(fragment_unnamed_9.x);
				fragment_unnamed_809 = 0.0f < fragment_unnamed_9.x;
				fragment_unnamed_424.x *= fragment_unnamed_458.w;
				fragment_unnamed_424.x = (fragment_unnamed_424.x * 0.693147182464599609375f) + fragment_unnamed_458.z;
				fragment_unnamed_424.x *= 1.44269502162933349609375f;
				fragment_unnamed_424.x = exp2(fragment_unnamed_424.x);
				float fragment_unnamed_994;
				if (fragment_unnamed_809)
				{
					fragment_unnamed_994 = fragment_unnamed_424.x;
				}
				else
				{
					fragment_unnamed_994 = 0.0f;
				}
				fragment_unnamed_9.x = fragment_unnamed_994;
				fragment_unnamed_28.y = (fragment_unnamed_9.x * fragment_unnamed_339.w) + fragment_unnamed_339.y;
				float3 fragment_unnamed_1015 = max(fragment_unnamed_28.xyz, 0.0f.xxx);
				fragment_output_0.x = fragment_unnamed_1015.x;
				fragment_output_0.y = fragment_unnamed_1015.y;
				fragment_output_0.z = fragment_unnamed_1015.z;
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

			#endif // defined(TONEMAPPING_CUSTOM) && !defined(TONEMAPPING_ACES) && !defined(TONEMAPPING_NEUTRAL)


			// Fallback Shader Code
			#ifndef ANY_SHADER_VARIANT_ACTIVE

			// https://docs.unity3d.com/Manual/SL-UnityShaderVariables.html
			float4x4 unity_MatrixMVP;

			struct Vertex_Stage_Input
			{
				float3 pos : POSITION;
			};

			struct Vertex_Stage_Output
			{
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.pos = mul(unity_MatrixMVP, float4(input.pos, 1.0));
				return output;
			}

			float4 frag(Vertex_Stage_Output input) : SV_TARGET
			{
				// Output solid grey color (e.g., 50% grey)
				return float4(0.5, 0.5, 0.5, 1.0); // RGBA
			}

			#endif // !ANY_SHADER_VARIANT_ACTIVE


			ENDHLSL
		}
	}
}
