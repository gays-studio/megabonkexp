Shader "Hidden/PostProcessing/TemporalAntialiasing"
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
			GpuProgramID 18336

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


			float4 _CameraDepthTexture_TexelSize;
			float _RenderViewportScaleFactor;
			float4 _FinalBlendParameters;
			float2 _Jitter;
			float4 _MainTex_TexelSize;
			float _Sharpness;

			Texture2D<float4> _CameraDepthTexture;
			SamplerState sampler_CameraDepthTexture;
			Texture2D<float4> _CameraMotionVectorsTexture;
			SamplerState sampler_CameraMotionVectorsTexture;
			Texture2D<float4> _HistoryTex;
			SamplerState sampler_HistoryTex;
			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float2 fragment_input_0;
			static float4 fragment_output_0;
			static float4 fragment_output_1;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
				float4 fragment_output_1 : SV_Target1;
			};

			static float4 fragment_unnamed_9;
			static float4 fragment_unnamed_57;
			static bool fragment_unnamed_64;
			static float fragment_unnamed_71;
			static float4 fragment_unnamed_109;
			static float4 fragment_unnamed_124;
			static bool fragment_unnamed_233;
			static float2 fragment_unnamed_240;
			static float3 fragment_unnamed_322;
			static float4 fragment_unnamed_401;
			static float4 fragment_unnamed_415;
			static float4 fragment_unnamed_419;

			void frag_main()
			{
				float2 fragment_unnamed_19 = fragment_input_0 + (-_CameraDepthTexture_TexelSize.xy);
				fragment_unnamed_9.x = fragment_unnamed_19.x;
				fragment_unnamed_9.y = fragment_unnamed_19.y;
				float4 fragment_unnamed_28 = fragment_unnamed_9;
				float2 fragment_unnamed_32 = max(fragment_unnamed_28.xy, 0.0f.xx);
				fragment_unnamed_9.x = fragment_unnamed_32.x;
				fragment_unnamed_9.y = fragment_unnamed_32.y;
				float4 fragment_unnamed_37 = fragment_unnamed_9;
				float2 fragment_unnamed_43 = min(fragment_unnamed_37.xy, _RenderViewportScaleFactor.xx);
				fragment_unnamed_9.x = fragment_unnamed_43.x;
				fragment_unnamed_9.y = fragment_unnamed_43.y;
				fragment_unnamed_9 = _CameraDepthTexture.Sample(sampler_CameraDepthTexture, fragment_unnamed_9.xy).yzxw;
				fragment_unnamed_57 = _CameraDepthTexture.Sample(sampler_CameraDepthTexture, fragment_input_0).yzxw;
				fragment_unnamed_64 = fragment_unnamed_9.z >= fragment_unnamed_57.z;
				fragment_unnamed_71 = float(fragment_unnamed_64);
				fragment_unnamed_9.x = -1.0f;
				fragment_unnamed_9.y = -1.0f;
				fragment_unnamed_57.x = 0.0f;
				fragment_unnamed_57.y = 0.0f;
				float4 fragment_unnamed_81 = fragment_unnamed_9;
				float3 fragment_unnamed_86 = fragment_unnamed_81.xyz + (-fragment_unnamed_57.yyz);
				fragment_unnamed_9.x = fragment_unnamed_86.x;
				fragment_unnamed_9.y = fragment_unnamed_86.y;
				fragment_unnamed_9.z = fragment_unnamed_86.z;
				float4 fragment_unnamed_95 = fragment_unnamed_9;
				float3 fragment_unnamed_100 = (fragment_unnamed_71.xxx * fragment_unnamed_95.xyz) + fragment_unnamed_57.xyz;
				fragment_unnamed_9.x = fragment_unnamed_100.x;
				fragment_unnamed_9.y = fragment_unnamed_100.y;
				fragment_unnamed_9.z = fragment_unnamed_100.z;
				fragment_unnamed_57.x = 1.0f;
				fragment_unnamed_57.y = -1.0f;
				fragment_unnamed_109 = (_CameraDepthTexture_TexelSize.xyxy * float4(1.0f, -1.0f, -1.0f, 1.0f)) + fragment_input_0.xyxy;
				fragment_unnamed_109 = max(fragment_unnamed_109, 0.0f.xxxx);
				fragment_unnamed_109 = min(fragment_unnamed_109, _RenderViewportScaleFactor.xxxx);
				fragment_unnamed_124 = _CameraDepthTexture.Sample(sampler_CameraDepthTexture, fragment_unnamed_109.xy);
				fragment_unnamed_109 = _CameraDepthTexture.Sample(sampler_CameraDepthTexture, fragment_unnamed_109.zw).yzxw;
				fragment_unnamed_57.z = fragment_unnamed_124.x;
				fragment_unnamed_64 = fragment_unnamed_124.x >= fragment_unnamed_9.z;
				fragment_unnamed_71 = float(fragment_unnamed_64);
				float4 fragment_unnamed_147 = fragment_unnamed_57;
				float3 fragment_unnamed_149 = (-fragment_unnamed_9.yyz) + fragment_unnamed_147.xyz;
				fragment_unnamed_57.x = fragment_unnamed_149.x;
				fragment_unnamed_57.y = fragment_unnamed_149.y;
				fragment_unnamed_57.z = fragment_unnamed_149.z;
				float4 fragment_unnamed_161 = fragment_unnamed_9;
				float3 fragment_unnamed_163 = (fragment_unnamed_71.xxx * fragment_unnamed_57.xyz) + fragment_unnamed_161.xyz;
				fragment_unnamed_9.x = fragment_unnamed_163.x;
				fragment_unnamed_9.y = fragment_unnamed_163.y;
				fragment_unnamed_9.z = fragment_unnamed_163.z;
				fragment_unnamed_109.x = -1.0f;
				fragment_unnamed_109.y = 1.0f;
				fragment_unnamed_64 = fragment_unnamed_109.z >= fragment_unnamed_9.z;
				fragment_unnamed_71 = float(fragment_unnamed_64);
				float3 fragment_unnamed_184 = (-fragment_unnamed_9.xyz) + fragment_unnamed_109.xyz;
				fragment_unnamed_57.x = fragment_unnamed_184.x;
				fragment_unnamed_57.y = fragment_unnamed_184.y;
				fragment_unnamed_57.z = fragment_unnamed_184.z;
				float4 fragment_unnamed_196 = fragment_unnamed_9;
				float3 fragment_unnamed_198 = (fragment_unnamed_71.xxx * fragment_unnamed_57.xyz) + fragment_unnamed_196.xyz;
				fragment_unnamed_9.x = fragment_unnamed_198.x;
				fragment_unnamed_9.y = fragment_unnamed_198.y;
				fragment_unnamed_9.z = fragment_unnamed_198.z;
				float2 fragment_unnamed_208 = fragment_input_0 + _CameraDepthTexture_TexelSize.xy;
				fragment_unnamed_57.x = fragment_unnamed_208.x;
				fragment_unnamed_57.y = fragment_unnamed_208.y;
				float4 fragment_unnamed_213 = fragment_unnamed_57;
				float2 fragment_unnamed_215 = max(fragment_unnamed_213.xy, 0.0f.xx);
				fragment_unnamed_57.x = fragment_unnamed_215.x;
				fragment_unnamed_57.y = fragment_unnamed_215.y;
				float4 fragment_unnamed_220 = fragment_unnamed_57;
				float2 fragment_unnamed_224 = min(fragment_unnamed_220.xy, _RenderViewportScaleFactor.xx);
				fragment_unnamed_57.x = fragment_unnamed_224.x;
				fragment_unnamed_57.y = fragment_unnamed_224.y;
				fragment_unnamed_57 = _CameraDepthTexture.Sample(sampler_CameraDepthTexture, fragment_unnamed_57.xy);
				fragment_unnamed_233 = fragment_unnamed_57.x >= fragment_unnamed_9.z;
				fragment_unnamed_240.x = float(fragment_unnamed_233);
				float2 fragment_unnamed_248 = (-fragment_unnamed_9.xy) + 1.0f.xx;
				fragment_unnamed_57.x = fragment_unnamed_248.x;
				fragment_unnamed_57.y = fragment_unnamed_248.y;
				float4 fragment_unnamed_258 = fragment_unnamed_9;
				float2 fragment_unnamed_260 = (fragment_unnamed_240.xx * fragment_unnamed_57.xy) + fragment_unnamed_258.xy;
				fragment_unnamed_9.x = fragment_unnamed_260.x;
				fragment_unnamed_9.y = fragment_unnamed_260.y;
				float4 fragment_unnamed_265 = fragment_unnamed_9;
				float2 fragment_unnamed_271 = (fragment_unnamed_265.xy * _CameraDepthTexture_TexelSize.xy) + fragment_input_0;
				fragment_unnamed_9.x = fragment_unnamed_271.x;
				fragment_unnamed_9.y = fragment_unnamed_271.y;
				fragment_unnamed_9 = _CameraMotionVectorsTexture.Sample(sampler_CameraMotionVectorsTexture, fragment_unnamed_9.xy);
				fragment_unnamed_240.x = dot(fragment_unnamed_9.xy, fragment_unnamed_9.xy);
				float4 fragment_unnamed_287 = fragment_unnamed_9;
				float2 fragment_unnamed_291 = (-fragment_unnamed_287.xy) + fragment_input_0;
				fragment_unnamed_9.x = fragment_unnamed_291.x;
				fragment_unnamed_9.y = fragment_unnamed_291.y;
				float4 fragment_unnamed_296 = fragment_unnamed_9;
				float2 fragment_unnamed_298 = max(fragment_unnamed_296.xy, 0.0f.xx);
				fragment_unnamed_9.x = fragment_unnamed_298.x;
				fragment_unnamed_9.y = fragment_unnamed_298.y;
				float4 fragment_unnamed_303 = fragment_unnamed_9;
				float2 fragment_unnamed_307 = min(fragment_unnamed_303.xy, _RenderViewportScaleFactor.xx);
				fragment_unnamed_9.x = fragment_unnamed_307.x;
				fragment_unnamed_9.y = fragment_unnamed_307.y;
				fragment_unnamed_57 = _HistoryTex.Sample(sampler_HistoryTex, fragment_unnamed_9.xy);
				fragment_unnamed_9.x = sqrt(fragment_unnamed_240.x);
				fragment_unnamed_322.x = fragment_unnamed_9.x * 100.0f;
				fragment_unnamed_9.x *= _FinalBlendParameters.z;
				fragment_unnamed_322.x = min(fragment_unnamed_322.x, 1.0f);
				fragment_unnamed_322.x = (fragment_unnamed_322.x * (-3.75f)) + 4.0f;
				fragment_unnamed_240 = fragment_input_0 + (-_Jitter);
				fragment_unnamed_240 = max(fragment_unnamed_240, 0.0f.xx);
				fragment_unnamed_240 = min(fragment_unnamed_240, _RenderViewportScaleFactor.xx);
				float2 fragment_unnamed_366 = ((-_MainTex_TexelSize.xy) * 0.5f.xx) + fragment_unnamed_240;
				fragment_unnamed_109.x = fragment_unnamed_366.x;
				fragment_unnamed_109.y = fragment_unnamed_366.y;
				float4 fragment_unnamed_371 = fragment_unnamed_109;
				float2 fragment_unnamed_373 = max(fragment_unnamed_371.xy, 0.0f.xx);
				fragment_unnamed_109.x = fragment_unnamed_373.x;
				fragment_unnamed_109.y = fragment_unnamed_373.y;
				float4 fragment_unnamed_378 = fragment_unnamed_109;
				float2 fragment_unnamed_382 = min(fragment_unnamed_378.xy, _RenderViewportScaleFactor.xx);
				fragment_unnamed_109.x = fragment_unnamed_382.x;
				fragment_unnamed_109.y = fragment_unnamed_382.y;
				fragment_unnamed_109 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_109.xy);
				float2 fragment_unnamed_396 = (_MainTex_TexelSize.xy * 0.5f.xx) + fragment_unnamed_240;
				fragment_unnamed_124.x = fragment_unnamed_396.x;
				fragment_unnamed_124.y = fragment_unnamed_396.y;
				fragment_unnamed_401 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_240);
				fragment_unnamed_240 = max(fragment_unnamed_124.xy, 0.0f.xx);
				fragment_unnamed_240 = min(fragment_unnamed_240, _RenderViewportScaleFactor.xx);
				fragment_unnamed_124 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_240);
				fragment_unnamed_415 = fragment_unnamed_109 + fragment_unnamed_124;
				fragment_unnamed_419 = fragment_unnamed_401 + fragment_unnamed_401;
				fragment_unnamed_415 = (fragment_unnamed_415 * 4.0f.xxxx) + (-fragment_unnamed_419);
				fragment_unnamed_419 = ((-fragment_unnamed_415) * 0.16666699945926666259765625f.xxxx) + fragment_unnamed_401;
				fragment_unnamed_419 *= _Sharpness.xxxx;
				fragment_unnamed_401 = (fragment_unnamed_419 * 2.7182819843292236328125f.xxxx) + fragment_unnamed_401;
				fragment_unnamed_401 = max(fragment_unnamed_401, 0.0f.xxxx);
				fragment_unnamed_401 = min(fragment_unnamed_401, 65472.0f.xxxx);
				float4 fragment_unnamed_455 = fragment_unnamed_415;
				float3 fragment_unnamed_457 = fragment_unnamed_401.xyz + fragment_unnamed_455.xyz;
				fragment_unnamed_415.x = fragment_unnamed_457.x;
				fragment_unnamed_415.y = fragment_unnamed_457.y;
				fragment_unnamed_415.z = fragment_unnamed_457.z;
				float4 fragment_unnamed_464 = fragment_unnamed_415;
				float3 fragment_unnamed_468 = fragment_unnamed_464.xyz * 0.14285700023174285888671875f.xxx;
				fragment_unnamed_415.x = fragment_unnamed_468.x;
				fragment_unnamed_415.y = fragment_unnamed_468.y;
				fragment_unnamed_415.z = fragment_unnamed_468.z;
				fragment_unnamed_240.x = dot(fragment_unnamed_415.xyz, float3(0.21267290413379669189453125f, 0.715152204036712646484375f, 0.072175003588199615478515625f));
				fragment_unnamed_71 = dot(fragment_unnamed_401.xyz, float3(0.21267290413379669189453125f, 0.715152204036712646484375f, 0.072175003588199615478515625f));
				fragment_unnamed_240.x = (-fragment_unnamed_71) + fragment_unnamed_240.x;
				float3 fragment_unnamed_496 = min(fragment_unnamed_109.xyz, fragment_unnamed_124.xyz);
				fragment_unnamed_415.x = fragment_unnamed_496.x;
				fragment_unnamed_415.y = fragment_unnamed_496.y;
				fragment_unnamed_415.z = fragment_unnamed_496.z;
				float4 fragment_unnamed_503 = fragment_unnamed_109;
				float3 fragment_unnamed_507 = max(fragment_unnamed_503.xyz, fragment_unnamed_124.xyz);
				fragment_unnamed_109.x = fragment_unnamed_507.x;
				fragment_unnamed_109.y = fragment_unnamed_507.y;
				fragment_unnamed_109.z = fragment_unnamed_507.z;
				float4 fragment_unnamed_520 = fragment_unnamed_109;
				float3 fragment_unnamed_522 = (fragment_unnamed_322.xxx * abs(fragment_unnamed_240.xxx)) + fragment_unnamed_520.xyz;
				fragment_unnamed_109.x = fragment_unnamed_522.x;
				fragment_unnamed_109.y = fragment_unnamed_522.y;
				fragment_unnamed_109.z = fragment_unnamed_522.z;
				fragment_unnamed_322 = ((-fragment_unnamed_322.xxx) * abs(fragment_unnamed_240.xxx)) + fragment_unnamed_415.xyz;
				float3 fragment_unnamed_543 = (-fragment_unnamed_322) + fragment_unnamed_109.xyz;
				fragment_unnamed_124.x = fragment_unnamed_543.x;
				fragment_unnamed_124.y = fragment_unnamed_543.y;
				fragment_unnamed_124.z = fragment_unnamed_543.z;
				fragment_unnamed_322 += fragment_unnamed_109.xyz;
				float3 fragment_unnamed_557 = fragment_unnamed_124.xyz * 0.5f.xxx;
				fragment_unnamed_109.x = fragment_unnamed_557.x;
				fragment_unnamed_109.y = fragment_unnamed_557.y;
				fragment_unnamed_109.z = fragment_unnamed_557.z;
				float3 fragment_unnamed_569 = ((-fragment_unnamed_322) * 0.5f.xxx) + fragment_unnamed_57.xyz;
				fragment_unnamed_124.x = fragment_unnamed_569.x;
				fragment_unnamed_124.y = fragment_unnamed_569.y;
				fragment_unnamed_124.z = fragment_unnamed_569.z;
				fragment_unnamed_322 *= 0.5f.xxx;
				float3 fragment_unnamed_582 = fragment_unnamed_124.xyz + 9.9999997473787516355514526367188e-05f.xxx;
				fragment_unnamed_415.x = fragment_unnamed_582.x;
				fragment_unnamed_415.y = fragment_unnamed_582.y;
				fragment_unnamed_415.z = fragment_unnamed_582.z;
				float4 fragment_unnamed_589 = fragment_unnamed_109;
				float3 fragment_unnamed_593 = fragment_unnamed_589.xyz / fragment_unnamed_415.xyz;
				fragment_unnamed_109.x = fragment_unnamed_593.x;
				fragment_unnamed_109.y = fragment_unnamed_593.y;
				fragment_unnamed_109.z = fragment_unnamed_593.z;
				fragment_unnamed_109.x = min(abs(fragment_unnamed_109.y), abs(fragment_unnamed_109.x));
				fragment_unnamed_109.x = min(abs(fragment_unnamed_109.z), fragment_unnamed_109.x);
				fragment_unnamed_109.x = min(fragment_unnamed_109.x, 1.0f);
				float3 fragment_unnamed_625 = (fragment_unnamed_124.xyz * fragment_unnamed_109.xxx) + fragment_unnamed_322;
				fragment_unnamed_57.x = fragment_unnamed_625.x;
				fragment_unnamed_57.y = fragment_unnamed_625.y;
				fragment_unnamed_57.z = fragment_unnamed_625.z;
				fragment_unnamed_57 = (-fragment_unnamed_401) + fragment_unnamed_57;
				fragment_unnamed_322.x = (-_FinalBlendParameters.x) + _FinalBlendParameters.y;
				fragment_unnamed_9.x = (fragment_unnamed_9.x * fragment_unnamed_322.x) + _FinalBlendParameters.x;
				fragment_unnamed_9.x = max(fragment_unnamed_9.x, _FinalBlendParameters.y);
				fragment_unnamed_9.x = min(fragment_unnamed_9.x, _FinalBlendParameters.x);
				fragment_unnamed_9 = (fragment_unnamed_9.xxxx * fragment_unnamed_57) + fragment_unnamed_401;
				fragment_unnamed_9 = max(fragment_unnamed_9, 0.0f.xxxx);
				fragment_unnamed_9 = min(fragment_unnamed_9, 65472.0f.xxxx);
				fragment_output_0 = fragment_unnamed_9;
				fragment_output_1 = fragment_unnamed_9;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				fragment_input_0 = stage_input.fragment_input_0;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				stage_output.fragment_output_1 = fragment_output_1;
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
			GpuProgramID 94246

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


			float2 _Jitter;
			float _RenderViewportScaleFactor;
			float4 _MainTex_TexelSize;
			float _Sharpness;
			float4 _FinalBlendParameters;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;
			Texture2D<float4> _CameraMotionVectorsTexture;
			SamplerState sampler_CameraMotionVectorsTexture;
			Texture2D<float4> _HistoryTex;
			SamplerState sampler_HistoryTex;

			static float2 fragment_input_0;
			static float4 fragment_output_0;
			static float4 fragment_output_1;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
				float4 fragment_output_1 : SV_Target1;
			};

			static float4 fragment_unnamed_9;
			static float2 fragment_unnamed_48;
			static float4 fragment_unnamed_66;
			static float4 fragment_unnamed_80;
			static float4 fragment_unnamed_104;
			static float4 fragment_unnamed_108;
			static float fragment_unnamed_168;
			static float fragment_unnamed_176;
			static float fragment_unnamed_210;
			static float3 fragment_unnamed_250;
			static float3 fragment_unnamed_347;

			void frag_main()
			{
				float2 fragment_unnamed_18 = fragment_input_0 + (-_Jitter);
				fragment_unnamed_9.x = fragment_unnamed_18.x;
				fragment_unnamed_9.y = fragment_unnamed_18.y;
				float4 fragment_unnamed_27 = fragment_unnamed_9;
				float2 fragment_unnamed_31 = max(fragment_unnamed_27.xy, 0.0f.xx);
				fragment_unnamed_9.x = fragment_unnamed_31.x;
				fragment_unnamed_9.y = fragment_unnamed_31.y;
				float4 fragment_unnamed_36 = fragment_unnamed_9;
				float2 fragment_unnamed_42 = min(fragment_unnamed_36.xy, _RenderViewportScaleFactor.xx);
				fragment_unnamed_9.x = fragment_unnamed_42.x;
				fragment_unnamed_9.y = fragment_unnamed_42.y;
				fragment_unnamed_48 = ((-_MainTex_TexelSize.xy) * 0.5f.xx) + fragment_unnamed_9.xy;
				fragment_unnamed_48 = max(fragment_unnamed_48, 0.0f.xx);
				fragment_unnamed_48 = min(fragment_unnamed_48, _RenderViewportScaleFactor.xx);
				fragment_unnamed_66 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_48);
				fragment_unnamed_48 = (_MainTex_TexelSize.xy * 0.5f.xx) + fragment_unnamed_9.xy;
				fragment_unnamed_80 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.xy);
				float2 fragment_unnamed_86 = max(fragment_unnamed_48, 0.0f.xx);
				fragment_unnamed_9.x = fragment_unnamed_86.x;
				fragment_unnamed_9.y = fragment_unnamed_86.y;
				float4 fragment_unnamed_91 = fragment_unnamed_9;
				float2 fragment_unnamed_95 = min(fragment_unnamed_91.xy, _RenderViewportScaleFactor.xx);
				fragment_unnamed_9.x = fragment_unnamed_95.x;
				fragment_unnamed_9.y = fragment_unnamed_95.y;
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.xy);
				fragment_unnamed_104 = fragment_unnamed_9 + fragment_unnamed_66;
				fragment_unnamed_108 = fragment_unnamed_80 + fragment_unnamed_80;
				fragment_unnamed_104 = (fragment_unnamed_104 * 4.0f.xxxx) + (-fragment_unnamed_108);
				fragment_unnamed_108 = ((-fragment_unnamed_104) * 0.16666699945926666259765625f.xxxx) + fragment_unnamed_80;
				fragment_unnamed_108 *= _Sharpness.xxxx;
				fragment_unnamed_80 = (fragment_unnamed_108 * 2.7182819843292236328125f.xxxx) + fragment_unnamed_80;
				fragment_unnamed_80 = max(fragment_unnamed_80, 0.0f.xxxx);
				fragment_unnamed_80 = min(fragment_unnamed_80, 65472.0f.xxxx);
				float4 fragment_unnamed_147 = fragment_unnamed_104;
				float3 fragment_unnamed_149 = fragment_unnamed_80.xyz + fragment_unnamed_147.xyz;
				fragment_unnamed_104.x = fragment_unnamed_149.x;
				fragment_unnamed_104.y = fragment_unnamed_149.y;
				fragment_unnamed_104.z = fragment_unnamed_149.z;
				float4 fragment_unnamed_157 = fragment_unnamed_104;
				float3 fragment_unnamed_161 = fragment_unnamed_157.xyz * 0.14285700023174285888671875f.xxx;
				fragment_unnamed_104.x = fragment_unnamed_161.x;
				fragment_unnamed_104.y = fragment_unnamed_161.y;
				fragment_unnamed_104.z = fragment_unnamed_161.z;
				fragment_unnamed_168 = dot(fragment_unnamed_104.xyz, float3(0.21267290413379669189453125f, 0.715152204036712646484375f, 0.072175003588199615478515625f));
				fragment_unnamed_176 = dot(fragment_unnamed_80.xyz, float3(0.21267290413379669189453125f, 0.715152204036712646484375f, 0.072175003588199615478515625f));
				fragment_unnamed_168 += (-fragment_unnamed_176);
				float3 fragment_unnamed_188 = min(fragment_unnamed_66.xyz, fragment_unnamed_9.xyz);
				fragment_unnamed_104.x = fragment_unnamed_188.x;
				fragment_unnamed_104.y = fragment_unnamed_188.y;
				fragment_unnamed_104.z = fragment_unnamed_188.z;
				float4 fragment_unnamed_195 = fragment_unnamed_9;
				float3 fragment_unnamed_199 = max(fragment_unnamed_195.xyz, fragment_unnamed_66.xyz);
				fragment_unnamed_9.x = fragment_unnamed_199.x;
				fragment_unnamed_9.y = fragment_unnamed_199.y;
				fragment_unnamed_9.z = fragment_unnamed_199.z;
				fragment_unnamed_66 = _CameraMotionVectorsTexture.Sample(sampler_CameraMotionVectorsTexture, fragment_input_0);
				fragment_unnamed_210 = dot(fragment_unnamed_66.xy, fragment_unnamed_66.xy);
				float4 fragment_unnamed_216 = fragment_unnamed_66;
				float2 fragment_unnamed_220 = (-fragment_unnamed_216.xy) + fragment_input_0;
				fragment_unnamed_66.x = fragment_unnamed_220.x;
				fragment_unnamed_66.y = fragment_unnamed_220.y;
				float4 fragment_unnamed_225 = fragment_unnamed_66;
				float2 fragment_unnamed_227 = max(fragment_unnamed_225.xy, 0.0f.xx);
				fragment_unnamed_66.x = fragment_unnamed_227.x;
				fragment_unnamed_66.y = fragment_unnamed_227.y;
				float4 fragment_unnamed_232 = fragment_unnamed_66;
				float2 fragment_unnamed_236 = min(fragment_unnamed_232.xy, _RenderViewportScaleFactor.xx);
				fragment_unnamed_66.x = fragment_unnamed_236.x;
				fragment_unnamed_66.y = fragment_unnamed_236.y;
				fragment_unnamed_108 = _HistoryTex.Sample(sampler_HistoryTex, fragment_unnamed_66.xy);
				fragment_unnamed_66.x = sqrt(fragment_unnamed_210);
				fragment_unnamed_250.x = fragment_unnamed_66.x * 100.0f;
				fragment_unnamed_66.x *= _FinalBlendParameters.z;
				fragment_unnamed_250.x = min(fragment_unnamed_250.x, 1.0f);
				fragment_unnamed_250.x = (fragment_unnamed_250.x * (-3.75f)) + 4.0f;
				float4 fragment_unnamed_281 = fragment_unnamed_104;
				float3 fragment_unnamed_283 = ((-fragment_unnamed_250.xxx) * abs(fragment_unnamed_168.xxx)) + fragment_unnamed_281.xyz;
				fragment_unnamed_104.x = fragment_unnamed_283.x;
				fragment_unnamed_104.y = fragment_unnamed_283.y;
				fragment_unnamed_104.z = fragment_unnamed_283.z;
				float4 fragment_unnamed_296 = fragment_unnamed_9;
				float3 fragment_unnamed_298 = (fragment_unnamed_250.xxx * abs(fragment_unnamed_168.xxx)) + fragment_unnamed_296.xyz;
				fragment_unnamed_9.x = fragment_unnamed_298.x;
				fragment_unnamed_9.y = fragment_unnamed_298.y;
				fragment_unnamed_9.z = fragment_unnamed_298.z;
				fragment_unnamed_250 = (-fragment_unnamed_104.xyz) + fragment_unnamed_9.xyz;
				float4 fragment_unnamed_313 = fragment_unnamed_9;
				float3 fragment_unnamed_315 = fragment_unnamed_104.xyz + fragment_unnamed_313.xyz;
				fragment_unnamed_9.x = fragment_unnamed_315.x;
				fragment_unnamed_9.y = fragment_unnamed_315.y;
				fragment_unnamed_9.z = fragment_unnamed_315.z;
				fragment_unnamed_250 *= 0.5f.xxx;
				float3 fragment_unnamed_331 = ((-fragment_unnamed_9.xyz) * 0.5f.xxx) + fragment_unnamed_108.xyz;
				fragment_unnamed_104.x = fragment_unnamed_331.x;
				fragment_unnamed_104.y = fragment_unnamed_331.y;
				fragment_unnamed_104.z = fragment_unnamed_331.z;
				float4 fragment_unnamed_338 = fragment_unnamed_9;
				float3 fragment_unnamed_340 = fragment_unnamed_338.xyz * 0.5f.xxx;
				fragment_unnamed_9.x = fragment_unnamed_340.x;
				fragment_unnamed_9.y = fragment_unnamed_340.y;
				fragment_unnamed_9.z = fragment_unnamed_340.z;
				fragment_unnamed_347 = fragment_unnamed_104.xyz + 9.9999997473787516355514526367188e-05f.xxx;
				fragment_unnamed_250 /= fragment_unnamed_347;
				fragment_unnamed_168 = min(abs(fragment_unnamed_250.y), abs(fragment_unnamed_250.x));
				fragment_unnamed_168 = min(abs(fragment_unnamed_250.z), fragment_unnamed_168);
				fragment_unnamed_168 = min(fragment_unnamed_168, 1.0f);
				float3 fragment_unnamed_377 = (fragment_unnamed_104.xyz * fragment_unnamed_168.xxx) + fragment_unnamed_9.xyz;
				fragment_unnamed_108.x = fragment_unnamed_377.x;
				fragment_unnamed_108.y = fragment_unnamed_377.y;
				fragment_unnamed_108.z = fragment_unnamed_377.z;
				fragment_unnamed_9 = (-fragment_unnamed_80) + fragment_unnamed_108;
				fragment_unnamed_250.x = (-_FinalBlendParameters.x) + _FinalBlendParameters.y;
				fragment_unnamed_66.x = (fragment_unnamed_66.x * fragment_unnamed_250.x) + _FinalBlendParameters.x;
				fragment_unnamed_66.x = max(fragment_unnamed_66.x, _FinalBlendParameters.y);
				fragment_unnamed_66.x = min(fragment_unnamed_66.x, _FinalBlendParameters.x);
				fragment_unnamed_9 = (fragment_unnamed_66.xxxx * fragment_unnamed_9) + fragment_unnamed_80;
				fragment_unnamed_9 = max(fragment_unnamed_9, 0.0f.xxxx);
				fragment_unnamed_9 = min(fragment_unnamed_9, 65472.0f.xxxx);
				fragment_output_0 = fragment_unnamed_9;
				fragment_output_1 = fragment_unnamed_9;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				fragment_input_0 = stage_input.fragment_input_0;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				stage_output.fragment_output_1 = fragment_output_1;
				return stage_output;
			}


			ENDHLSL
		}
	}
}
