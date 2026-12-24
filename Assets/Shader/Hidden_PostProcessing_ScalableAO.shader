Shader "Hidden/PostProcessing/ScalableAO"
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
			GpuProgramID 57020

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile _ APPLY_FORWARD_FOG
			#pragma shader_feature FOG_EXP
			#pragma shader_feature FOG_EXP2
			#pragma shader_feature FOG_LINEAR


			#if !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2) && !defined(APPLY_FORWARD_FOG)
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


			float _RenderViewportScaleFactor;
			float4 unity_OrthoParams;
			float4 _ZBufferParams;
			float4 _ProjectionParams;
			float4x4 unity_CameraProjection; // hlslcc_mtx4x4unity_CameraProjection
			float4 _AOParams;
			float4 _ScreenParams;

			static float4 unity_CameraProjection__array[4];
			Texture2D<float4> _CameraDepthNormalsTexture;
			SamplerState sampler_CameraDepthNormalsTexture;
			Texture2D<float4> _CameraDepthTexture;
			SamplerState sampler_CameraDepthTexture;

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
			static float4 fragment_unnamed_44;
			static float2 fragment_unnamed_70;
			static float3 fragment_unnamed_83;
			static float3 fragment_unnamed_98;
			static float fragment_unnamed_107;
			static bool2 fragment_unnamed_147;
			static int2 fragment_unnamed_157;
			static bool2 fragment_unnamed_172;
			static bool fragment_unnamed_205;
			static float fragment_unnamed_210;
			static float3 fragment_unnamed_223;
			static float2 fragment_unnamed_259;
			static int fragment_unnamed_296;
			static float2 fragment_unnamed_331;
			static float fragment_unnamed_344;
			static float fragment_unnamed_355;
			static float4 fragment_unnamed_373;
			static float fragment_unnamed_394;
			static float2 fragment_unnamed_397;
			static float3 fragment_unnamed_432;
			static bool fragment_unnamed_442;
			static float2 fragment_unnamed_458;
			static bool2 fragment_unnamed_549;
			static bool fragment_unnamed_554;
			static int fragment_unnamed_560;
			static int fragment_unnamed_574;
			static int fragment_unnamed_716;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.x;
				fragment_unnamed_9.y = fragment_input_0.y;
				float4 fragment_unnamed_22 = fragment_unnamed_9;
				float2 fragment_unnamed_28 = clamp(fragment_unnamed_22.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_9.x = fragment_unnamed_28.x;
				fragment_unnamed_9.y = fragment_unnamed_28.y;
				float4 fragment_unnamed_33 = fragment_unnamed_9;
				float2 fragment_unnamed_39 = fragment_unnamed_33.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_9.x = fragment_unnamed_39.x;
				fragment_unnamed_9.y = fragment_unnamed_39.y;
				fragment_unnamed_44 = _CameraDepthNormalsTexture.Sample(sampler_CameraDepthNormalsTexture, fragment_unnamed_9.xy);
				float4 fragment_unnamed_54 = fragment_unnamed_44;
				float3 fragment_unnamed_61 = (fragment_unnamed_54.xyz * float3(3.55539989471435546875f, 3.55539989471435546875f, 0.0f)) + float3(-1.777699947357177734375f, -1.777699947357177734375f, 1.0f);
				fragment_unnamed_44.x = fragment_unnamed_61.x;
				fragment_unnamed_44.y = fragment_unnamed_61.y;
				fragment_unnamed_44.z = fragment_unnamed_61.z;
				fragment_unnamed_70.x = dot(fragment_unnamed_44.xyz, fragment_unnamed_44.xyz);
				fragment_unnamed_70.x = 2.0f / fragment_unnamed_70.x;
				float2 fragment_unnamed_88 = fragment_unnamed_44.xy * fragment_unnamed_70.xx;
				fragment_unnamed_83.x = fragment_unnamed_88.x;
				fragment_unnamed_83.y = fragment_unnamed_88.y;
				fragment_unnamed_83.z = fragment_unnamed_70.x + (-1.0f);
				fragment_unnamed_98 = fragment_unnamed_83 * float3(1.0f, 1.0f, -1.0f);
				fragment_unnamed_9 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_9.xy, 0.0f);
				fragment_unnamed_107 = (-unity_OrthoParams.w) + 1.0f;
				fragment_unnamed_9.x *= _ZBufferParams.x;
				fragment_unnamed_70.x = ((-unity_OrthoParams.w) * fragment_unnamed_9.x) + 1.0f;
				fragment_unnamed_9.x = (fragment_unnamed_107 * fragment_unnamed_9.x) + _ZBufferParams.y;
				fragment_unnamed_9.x = fragment_unnamed_70.x / fragment_unnamed_9.x;
				fragment_unnamed_147 = bool4(fragment_input_0.xyxy.x < 0.0f.xxxx.x, fragment_input_0.xyxy.y < 0.0f.xxxx.y, fragment_input_0.xyxy.z < 0.0f.xxxx.z, fragment_input_0.xyxy.w < 0.0f.xxxx.w).xy;
				fragment_unnamed_157.x = int((uint(fragment_unnamed_147.y) * 4294967295u) | (uint(fragment_unnamed_147.x) * 4294967295u));
				fragment_unnamed_172 = bool4(float4(1.0f, 1.0f, 0.0f, 0.0f).x < fragment_input_0.xyxx.x, float4(1.0f, 1.0f, 0.0f, 0.0f).y < fragment_input_0.xyxx.y, float4(1.0f, 1.0f, 0.0f, 0.0f).z < fragment_input_0.xyxx.z, float4(1.0f, 1.0f, 0.0f, 0.0f).w < fragment_input_0.xyxx.w).xy;
				fragment_unnamed_157.y = int((uint(fragment_unnamed_172.y) * 4294967295u) | (uint(fragment_unnamed_172.x) * 4294967295u));
				fragment_unnamed_157 = int2(uint2(fragment_unnamed_157) & uint2(1u, 1u));
				fragment_unnamed_157.x = fragment_unnamed_157.y + fragment_unnamed_157.x;
				fragment_unnamed_70.x = float(fragment_unnamed_157.x);
				fragment_unnamed_205 = 9.9999997473787516355514526367188e-06f >= fragment_unnamed_9.x;
				fragment_unnamed_210 = float(fragment_unnamed_205);
				fragment_unnamed_70.x = fragment_unnamed_210 + fragment_unnamed_70.x;
				fragment_unnamed_70.x *= 100000000.0f;
				fragment_unnamed_223.z = (fragment_unnamed_9.x * _ProjectionParams.z) + fragment_unnamed_70.x;
				float2 fragment_unnamed_238 = (fragment_input_0 * 2.0f.xx) + (-1.0f).xx;
				fragment_unnamed_9.x = fragment_unnamed_238.x;
				fragment_unnamed_9.z = fragment_unnamed_238.y;
				float4 fragment_unnamed_243 = fragment_unnamed_9;
				float2 fragment_unnamed_254 = fragment_unnamed_243.xz + (-unity_CameraProjection__array[2].xy);
				fragment_unnamed_9.x = fragment_unnamed_254.x;
				fragment_unnamed_9.z = fragment_unnamed_254.y;
				fragment_unnamed_259.x = unity_CameraProjection__array[0].x;
				fragment_unnamed_259.y = unity_CameraProjection__array[1].y;
				float4 fragment_unnamed_268 = fragment_unnamed_9;
				float2 fragment_unnamed_271 = fragment_unnamed_268.xz / fragment_unnamed_259;
				fragment_unnamed_9.x = fragment_unnamed_271.x;
				fragment_unnamed_9.z = fragment_unnamed_271.y;
				fragment_unnamed_210 = (-fragment_unnamed_223.z) + 1.0f;
				fragment_unnamed_210 = (unity_OrthoParams.w * fragment_unnamed_210) + fragment_unnamed_223.z;
				float2 fragment_unnamed_291 = fragment_unnamed_210.xx * fragment_unnamed_9.xz;
				fragment_unnamed_223.x = fragment_unnamed_291.x;
				fragment_unnamed_223.y = fragment_unnamed_291.y;
				fragment_unnamed_296 = int(_AOParams.w);
				fragment_unnamed_70 = fragment_input_0 * _AOParams.zz;
				fragment_unnamed_70 *= _ScreenParams.xy;
				fragment_unnamed_70 = floor(fragment_unnamed_70);
				fragment_unnamed_70.x = dot(float2(0.067110560834407806396484375f, 0.005837149918079376220703125f), fragment_unnamed_70);
				fragment_unnamed_70.x = frac(fragment_unnamed_70.x);
				fragment_unnamed_70.x *= 52.98291778564453125f;
				fragment_unnamed_70.x = frac(fragment_unnamed_70.x);
				fragment_unnamed_331.x = 12.98980045318603515625f;
				fragment_unnamed_210 = 0.0f;
				float3 fragment_unnamed_447;
				for (int fragment_unnamed_335 = 0; fragment_unnamed_335 < fragment_unnamed_296; fragment_unnamed_335++)
				{
					fragment_unnamed_344 = float(fragment_unnamed_335);
					fragment_unnamed_331.y = (fragment_input_0.x * 1.0000000133514319600180897396058e-10f) + fragment_unnamed_344;
					fragment_unnamed_355 = fragment_unnamed_331.y * 78.233001708984375f;
					fragment_unnamed_355 = sin(fragment_unnamed_355);
					fragment_unnamed_355 *= 43758.546875f;
					fragment_unnamed_355 = frac(fragment_unnamed_355);
					fragment_unnamed_355 = fragment_unnamed_70.x + fragment_unnamed_355;
					fragment_unnamed_355 = frac(fragment_unnamed_355);
					fragment_unnamed_373.z = (fragment_unnamed_355 * 2.0f) + (-1.0f);
					fragment_unnamed_355 = dot(fragment_unnamed_331, float2(1.0f, 78.233001708984375f));
					fragment_unnamed_355 = sin(fragment_unnamed_355);
					fragment_unnamed_355 *= 43758.546875f;
					fragment_unnamed_355 = frac(fragment_unnamed_355);
					fragment_unnamed_355 = fragment_unnamed_70.x + fragment_unnamed_355;
					fragment_unnamed_355 *= 6.283185482025146484375f;
					fragment_unnamed_394 = sin(fragment_unnamed_355);
					fragment_unnamed_397.x = cos(fragment_unnamed_355);
					fragment_unnamed_355 = ((-fragment_unnamed_373.z) * fragment_unnamed_373.z) + 1.0f;
					fragment_unnamed_355 = sqrt(fragment_unnamed_355);
					fragment_unnamed_397.y = fragment_unnamed_394;
					float2 fragment_unnamed_415 = fragment_unnamed_355.xx * fragment_unnamed_397;
					fragment_unnamed_373.x = fragment_unnamed_415.x;
					fragment_unnamed_373.y = fragment_unnamed_415.y;
					fragment_unnamed_344 += 1.0f;
					fragment_unnamed_344 /= _AOParams.w;
					fragment_unnamed_344 = sqrt(fragment_unnamed_344);
					fragment_unnamed_344 *= _AOParams.y;
					fragment_unnamed_432 = fragment_unnamed_344.xxx * fragment_unnamed_373.xyz;
					fragment_unnamed_344 = dot(-fragment_unnamed_98, fragment_unnamed_432);
					fragment_unnamed_442 = fragment_unnamed_344 >= 0.0f;
					if (fragment_unnamed_442)
					{
						fragment_unnamed_447 = -fragment_unnamed_432;
					}
					else
					{
						fragment_unnamed_447 = fragment_unnamed_432;
					}
					fragment_unnamed_432 = fragment_unnamed_447;
					fragment_unnamed_432 = fragment_unnamed_223 + fragment_unnamed_432;
					fragment_unnamed_458 = fragment_unnamed_432.yy * unity_CameraProjection__array[1].xy;
					fragment_unnamed_458 = (unity_CameraProjection__array[0].xy * fragment_unnamed_432.xx) + fragment_unnamed_458;
					fragment_unnamed_458 = (unity_CameraProjection__array[2].xy * fragment_unnamed_432.zz) + fragment_unnamed_458;
					fragment_unnamed_344 = (-fragment_unnamed_432.z) + 1.0f;
					fragment_unnamed_344 = (unity_OrthoParams.w * fragment_unnamed_344) + fragment_unnamed_432.z;
					fragment_unnamed_458 /= fragment_unnamed_344.xx;
					fragment_unnamed_458 += 1.0f.xx;
					float2 fragment_unnamed_502 = fragment_unnamed_458 * 0.5f.xx;
					fragment_unnamed_432.x = fragment_unnamed_502.x;
					fragment_unnamed_432.y = fragment_unnamed_502.y;
					float3 fragment_unnamed_507 = fragment_unnamed_432;
					float2 fragment_unnamed_511 = clamp(fragment_unnamed_507.xy, 0.0f.xx, 1.0f.xx);
					fragment_unnamed_432.x = fragment_unnamed_511.x;
					fragment_unnamed_432.y = fragment_unnamed_511.y;
					float3 fragment_unnamed_516 = fragment_unnamed_432;
					float2 fragment_unnamed_520 = fragment_unnamed_516.xy * _RenderViewportScaleFactor.xx;
					fragment_unnamed_432.x = fragment_unnamed_520.x;
					fragment_unnamed_432.y = fragment_unnamed_520.y;
					fragment_unnamed_373 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_432.xy, 0.0f);
					fragment_unnamed_344 = fragment_unnamed_373.x * _ZBufferParams.x;
					fragment_unnamed_355 = ((-unity_OrthoParams.w) * fragment_unnamed_344) + 1.0f;
					fragment_unnamed_344 = (fragment_unnamed_107 * fragment_unnamed_344) + _ZBufferParams.y;
					fragment_unnamed_344 = fragment_unnamed_355 / fragment_unnamed_344;
					fragment_unnamed_549 = bool4(fragment_unnamed_458.xyxx.x < 0.0f.xxxx.x, fragment_unnamed_458.xyxx.y < 0.0f.xxxx.y, fragment_unnamed_458.xyxx.z < 0.0f.xxxx.z, fragment_unnamed_458.xyxx.w < 0.0f.xxxx.w).xy;
					fragment_unnamed_554 = fragment_unnamed_549.y || fragment_unnamed_549.x;
					fragment_unnamed_560 = int(fragment_unnamed_554);
					fragment_unnamed_549 = bool4(float4(2.0f, 2.0f, 0.0f, 0.0f).x < fragment_unnamed_458.xyxx.x, float4(2.0f, 2.0f, 0.0f, 0.0f).y < fragment_unnamed_458.xyxx.y, float4(2.0f, 2.0f, 0.0f, 0.0f).z < fragment_unnamed_458.xyxx.z, float4(2.0f, 2.0f, 0.0f, 0.0f).w < fragment_unnamed_458.xyxx.w).xy;
					fragment_unnamed_549.x = fragment_unnamed_549.y || fragment_unnamed_549.x;
					fragment_unnamed_574 = int(fragment_unnamed_549.x);
					fragment_unnamed_560 += fragment_unnamed_574;
					fragment_unnamed_355 = float(fragment_unnamed_560);
					fragment_unnamed_549.x = 9.9999997473787516355514526367188e-06f >= fragment_unnamed_344;
					fragment_unnamed_432.x = float(fragment_unnamed_549.x);
					fragment_unnamed_355 += fragment_unnamed_432.x;
					fragment_unnamed_355 *= 100000000.0f;
					fragment_unnamed_373.z = (fragment_unnamed_344 * _ProjectionParams.z) + fragment_unnamed_355;
					fragment_unnamed_458 += (-unity_CameraProjection__array[2].xy);
					fragment_unnamed_458 += (-1.0f).xx;
					fragment_unnamed_458 /= fragment_unnamed_259;
					fragment_unnamed_344 = (-fragment_unnamed_373.z) + 1.0f;
					fragment_unnamed_344 = (unity_OrthoParams.w * fragment_unnamed_344) + fragment_unnamed_373.z;
					float2 fragment_unnamed_628 = fragment_unnamed_344.xx * fragment_unnamed_458;
					fragment_unnamed_373.x = fragment_unnamed_628.x;
					fragment_unnamed_373.y = fragment_unnamed_628.y;
					fragment_unnamed_432 = (-fragment_unnamed_223) + fragment_unnamed_373.xyz;
					fragment_unnamed_344 = dot(fragment_unnamed_432, fragment_unnamed_98);
					fragment_unnamed_344 = ((-fragment_unnamed_223.z) * 0.00200000009499490261077880859375f) + fragment_unnamed_344;
					fragment_unnamed_344 = max(fragment_unnamed_344, 0.0f);
					fragment_unnamed_355 = dot(fragment_unnamed_432, fragment_unnamed_432);
					fragment_unnamed_355 += 9.9999997473787516355514526367188e-05f;
					fragment_unnamed_344 /= fragment_unnamed_355;
					fragment_unnamed_210 += fragment_unnamed_344;
				}
				fragment_unnamed_9.x = fragment_unnamed_210 * _AOParams.y;
				fragment_unnamed_9.x *= _AOParams.x;
				fragment_unnamed_9.x /= _AOParams.w;
				fragment_unnamed_9.x = max(abs(fragment_unnamed_9.x), 1.1920928955078125e-07f);
				fragment_unnamed_9.x = log2(fragment_unnamed_9.x);
				fragment_unnamed_9.x *= 0.60000002384185791015625f;
				fragment_output_0.x = exp2(fragment_unnamed_9.x);
				float3 fragment_unnamed_708 = (fragment_unnamed_83 * float3(0.5f, 0.5f, -0.5f)) + 0.5f.xxx;
				fragment_output_0.y = fragment_unnamed_708.x;
				fragment_output_0.z = fragment_unnamed_708.y;
				fragment_output_0.w = fragment_unnamed_708.z;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				unity_CameraProjection__array[0] = float4(unity_CameraProjection[0][0], unity_CameraProjection[1][0], unity_CameraProjection[2][0], unity_CameraProjection[3][0]);
				unity_CameraProjection__array[1] = float4(unity_CameraProjection[0][1], unity_CameraProjection[1][1], unity_CameraProjection[2][1], unity_CameraProjection[3][1]);
				unity_CameraProjection__array[2] = float4(unity_CameraProjection[0][2], unity_CameraProjection[1][2], unity_CameraProjection[2][2], unity_CameraProjection[3][2]);
				unity_CameraProjection__array[3] = float4(unity_CameraProjection[0][3], unity_CameraProjection[1][3], unity_CameraProjection[2][3], unity_CameraProjection[3][3]);

				fragment_input_0 = stage_input.fragment_input_0;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				return stage_output;
			}

			#endif // !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2) && !defined(APPLY_FORWARD_FOG)


			#if defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2) && !defined(APPLY_FORWARD_FOG)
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


			float _RenderViewportScaleFactor;
			float4 unity_OrthoParams;
			float4 _ZBufferParams;
			float4 _ProjectionParams;
			float4x4 unity_CameraProjection; // hlslcc_mtx4x4unity_CameraProjection
			float4 _AOParams;
			float4 _ScreenParams;

			static float4 unity_CameraProjection__array[4];
			Texture2D<float4> _CameraDepthNormalsTexture;
			SamplerState sampler_CameraDepthNormalsTexture;
			Texture2D<float4> _CameraDepthTexture;
			SamplerState sampler_CameraDepthTexture;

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
			static float4 fragment_unnamed_44;
			static float2 fragment_unnamed_70;
			static float3 fragment_unnamed_83;
			static float3 fragment_unnamed_98;
			static float fragment_unnamed_107;
			static bool2 fragment_unnamed_147;
			static int2 fragment_unnamed_157;
			static bool2 fragment_unnamed_172;
			static bool fragment_unnamed_205;
			static float fragment_unnamed_210;
			static float3 fragment_unnamed_223;
			static float2 fragment_unnamed_259;
			static int fragment_unnamed_296;
			static float2 fragment_unnamed_331;
			static float fragment_unnamed_344;
			static float fragment_unnamed_355;
			static float4 fragment_unnamed_373;
			static float fragment_unnamed_394;
			static float2 fragment_unnamed_397;
			static float3 fragment_unnamed_432;
			static bool fragment_unnamed_442;
			static float2 fragment_unnamed_458;
			static bool2 fragment_unnamed_549;
			static bool fragment_unnamed_554;
			static int fragment_unnamed_560;
			static int fragment_unnamed_574;
			static int fragment_unnamed_716;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.x;
				fragment_unnamed_9.y = fragment_input_0.y;
				float4 fragment_unnamed_22 = fragment_unnamed_9;
				float2 fragment_unnamed_28 = clamp(fragment_unnamed_22.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_9.x = fragment_unnamed_28.x;
				fragment_unnamed_9.y = fragment_unnamed_28.y;
				float4 fragment_unnamed_33 = fragment_unnamed_9;
				float2 fragment_unnamed_39 = fragment_unnamed_33.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_9.x = fragment_unnamed_39.x;
				fragment_unnamed_9.y = fragment_unnamed_39.y;
				fragment_unnamed_44 = _CameraDepthNormalsTexture.Sample(sampler_CameraDepthNormalsTexture, fragment_unnamed_9.xy);
				float4 fragment_unnamed_54 = fragment_unnamed_44;
				float3 fragment_unnamed_61 = (fragment_unnamed_54.xyz * float3(3.55539989471435546875f, 3.55539989471435546875f, 0.0f)) + float3(-1.777699947357177734375f, -1.777699947357177734375f, 1.0f);
				fragment_unnamed_44.x = fragment_unnamed_61.x;
				fragment_unnamed_44.y = fragment_unnamed_61.y;
				fragment_unnamed_44.z = fragment_unnamed_61.z;
				fragment_unnamed_70.x = dot(fragment_unnamed_44.xyz, fragment_unnamed_44.xyz);
				fragment_unnamed_70.x = 2.0f / fragment_unnamed_70.x;
				float2 fragment_unnamed_88 = fragment_unnamed_44.xy * fragment_unnamed_70.xx;
				fragment_unnamed_83.x = fragment_unnamed_88.x;
				fragment_unnamed_83.y = fragment_unnamed_88.y;
				fragment_unnamed_83.z = fragment_unnamed_70.x + (-1.0f);
				fragment_unnamed_98 = fragment_unnamed_83 * float3(1.0f, 1.0f, -1.0f);
				fragment_unnamed_9 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_9.xy, 0.0f);
				fragment_unnamed_107 = (-unity_OrthoParams.w) + 1.0f;
				fragment_unnamed_9.x *= _ZBufferParams.x;
				fragment_unnamed_70.x = ((-unity_OrthoParams.w) * fragment_unnamed_9.x) + 1.0f;
				fragment_unnamed_9.x = (fragment_unnamed_107 * fragment_unnamed_9.x) + _ZBufferParams.y;
				fragment_unnamed_9.x = fragment_unnamed_70.x / fragment_unnamed_9.x;
				fragment_unnamed_147 = bool4(fragment_input_0.xyxy.x < 0.0f.xxxx.x, fragment_input_0.xyxy.y < 0.0f.xxxx.y, fragment_input_0.xyxy.z < 0.0f.xxxx.z, fragment_input_0.xyxy.w < 0.0f.xxxx.w).xy;
				fragment_unnamed_157.x = int((uint(fragment_unnamed_147.y) * 4294967295u) | (uint(fragment_unnamed_147.x) * 4294967295u));
				fragment_unnamed_172 = bool4(float4(1.0f, 1.0f, 0.0f, 0.0f).x < fragment_input_0.xyxx.x, float4(1.0f, 1.0f, 0.0f, 0.0f).y < fragment_input_0.xyxx.y, float4(1.0f, 1.0f, 0.0f, 0.0f).z < fragment_input_0.xyxx.z, float4(1.0f, 1.0f, 0.0f, 0.0f).w < fragment_input_0.xyxx.w).xy;
				fragment_unnamed_157.y = int((uint(fragment_unnamed_172.y) * 4294967295u) | (uint(fragment_unnamed_172.x) * 4294967295u));
				fragment_unnamed_157 = int2(uint2(fragment_unnamed_157) & uint2(1u, 1u));
				fragment_unnamed_157.x = fragment_unnamed_157.y + fragment_unnamed_157.x;
				fragment_unnamed_70.x = float(fragment_unnamed_157.x);
				fragment_unnamed_205 = 9.9999997473787516355514526367188e-06f >= fragment_unnamed_9.x;
				fragment_unnamed_210 = float(fragment_unnamed_205);
				fragment_unnamed_70.x = fragment_unnamed_210 + fragment_unnamed_70.x;
				fragment_unnamed_70.x *= 100000000.0f;
				fragment_unnamed_223.z = (fragment_unnamed_9.x * _ProjectionParams.z) + fragment_unnamed_70.x;
				float2 fragment_unnamed_238 = (fragment_input_0 * 2.0f.xx) + (-1.0f).xx;
				fragment_unnamed_9.x = fragment_unnamed_238.x;
				fragment_unnamed_9.z = fragment_unnamed_238.y;
				float4 fragment_unnamed_243 = fragment_unnamed_9;
				float2 fragment_unnamed_254 = fragment_unnamed_243.xz + (-unity_CameraProjection__array[2].xy);
				fragment_unnamed_9.x = fragment_unnamed_254.x;
				fragment_unnamed_9.z = fragment_unnamed_254.y;
				fragment_unnamed_259.x = unity_CameraProjection__array[0].x;
				fragment_unnamed_259.y = unity_CameraProjection__array[1].y;
				float4 fragment_unnamed_268 = fragment_unnamed_9;
				float2 fragment_unnamed_271 = fragment_unnamed_268.xz / fragment_unnamed_259;
				fragment_unnamed_9.x = fragment_unnamed_271.x;
				fragment_unnamed_9.z = fragment_unnamed_271.y;
				fragment_unnamed_210 = (-fragment_unnamed_223.z) + 1.0f;
				fragment_unnamed_210 = (unity_OrthoParams.w * fragment_unnamed_210) + fragment_unnamed_223.z;
				float2 fragment_unnamed_291 = fragment_unnamed_210.xx * fragment_unnamed_9.xz;
				fragment_unnamed_223.x = fragment_unnamed_291.x;
				fragment_unnamed_223.y = fragment_unnamed_291.y;
				fragment_unnamed_296 = int(_AOParams.w);
				fragment_unnamed_70 = fragment_input_0 * _AOParams.zz;
				fragment_unnamed_70 *= _ScreenParams.xy;
				fragment_unnamed_70 = floor(fragment_unnamed_70);
				fragment_unnamed_70.x = dot(float2(0.067110560834407806396484375f, 0.005837149918079376220703125f), fragment_unnamed_70);
				fragment_unnamed_70.x = frac(fragment_unnamed_70.x);
				fragment_unnamed_70.x *= 52.98291778564453125f;
				fragment_unnamed_70.x = frac(fragment_unnamed_70.x);
				fragment_unnamed_331.x = 12.98980045318603515625f;
				fragment_unnamed_210 = 0.0f;
				float3 fragment_unnamed_447;
				for (int fragment_unnamed_335 = 0; fragment_unnamed_335 < fragment_unnamed_296; fragment_unnamed_335++)
				{
					fragment_unnamed_344 = float(fragment_unnamed_335);
					fragment_unnamed_331.y = (fragment_input_0.x * 1.0000000133514319600180897396058e-10f) + fragment_unnamed_344;
					fragment_unnamed_355 = fragment_unnamed_331.y * 78.233001708984375f;
					fragment_unnamed_355 = sin(fragment_unnamed_355);
					fragment_unnamed_355 *= 43758.546875f;
					fragment_unnamed_355 = frac(fragment_unnamed_355);
					fragment_unnamed_355 = fragment_unnamed_70.x + fragment_unnamed_355;
					fragment_unnamed_355 = frac(fragment_unnamed_355);
					fragment_unnamed_373.z = (fragment_unnamed_355 * 2.0f) + (-1.0f);
					fragment_unnamed_355 = dot(fragment_unnamed_331, float2(1.0f, 78.233001708984375f));
					fragment_unnamed_355 = sin(fragment_unnamed_355);
					fragment_unnamed_355 *= 43758.546875f;
					fragment_unnamed_355 = frac(fragment_unnamed_355);
					fragment_unnamed_355 = fragment_unnamed_70.x + fragment_unnamed_355;
					fragment_unnamed_355 *= 6.283185482025146484375f;
					fragment_unnamed_394 = sin(fragment_unnamed_355);
					fragment_unnamed_397.x = cos(fragment_unnamed_355);
					fragment_unnamed_355 = ((-fragment_unnamed_373.z) * fragment_unnamed_373.z) + 1.0f;
					fragment_unnamed_355 = sqrt(fragment_unnamed_355);
					fragment_unnamed_397.y = fragment_unnamed_394;
					float2 fragment_unnamed_415 = fragment_unnamed_355.xx * fragment_unnamed_397;
					fragment_unnamed_373.x = fragment_unnamed_415.x;
					fragment_unnamed_373.y = fragment_unnamed_415.y;
					fragment_unnamed_344 += 1.0f;
					fragment_unnamed_344 /= _AOParams.w;
					fragment_unnamed_344 = sqrt(fragment_unnamed_344);
					fragment_unnamed_344 *= _AOParams.y;
					fragment_unnamed_432 = fragment_unnamed_344.xxx * fragment_unnamed_373.xyz;
					fragment_unnamed_344 = dot(-fragment_unnamed_98, fragment_unnamed_432);
					fragment_unnamed_442 = fragment_unnamed_344 >= 0.0f;
					if (fragment_unnamed_442)
					{
						fragment_unnamed_447 = -fragment_unnamed_432;
					}
					else
					{
						fragment_unnamed_447 = fragment_unnamed_432;
					}
					fragment_unnamed_432 = fragment_unnamed_447;
					fragment_unnamed_432 = fragment_unnamed_223 + fragment_unnamed_432;
					fragment_unnamed_458 = fragment_unnamed_432.yy * unity_CameraProjection__array[1].xy;
					fragment_unnamed_458 = (unity_CameraProjection__array[0].xy * fragment_unnamed_432.xx) + fragment_unnamed_458;
					fragment_unnamed_458 = (unity_CameraProjection__array[2].xy * fragment_unnamed_432.zz) + fragment_unnamed_458;
					fragment_unnamed_344 = (-fragment_unnamed_432.z) + 1.0f;
					fragment_unnamed_344 = (unity_OrthoParams.w * fragment_unnamed_344) + fragment_unnamed_432.z;
					fragment_unnamed_458 /= fragment_unnamed_344.xx;
					fragment_unnamed_458 += 1.0f.xx;
					float2 fragment_unnamed_502 = fragment_unnamed_458 * 0.5f.xx;
					fragment_unnamed_432.x = fragment_unnamed_502.x;
					fragment_unnamed_432.y = fragment_unnamed_502.y;
					float3 fragment_unnamed_507 = fragment_unnamed_432;
					float2 fragment_unnamed_511 = clamp(fragment_unnamed_507.xy, 0.0f.xx, 1.0f.xx);
					fragment_unnamed_432.x = fragment_unnamed_511.x;
					fragment_unnamed_432.y = fragment_unnamed_511.y;
					float3 fragment_unnamed_516 = fragment_unnamed_432;
					float2 fragment_unnamed_520 = fragment_unnamed_516.xy * _RenderViewportScaleFactor.xx;
					fragment_unnamed_432.x = fragment_unnamed_520.x;
					fragment_unnamed_432.y = fragment_unnamed_520.y;
					fragment_unnamed_373 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_432.xy, 0.0f);
					fragment_unnamed_344 = fragment_unnamed_373.x * _ZBufferParams.x;
					fragment_unnamed_355 = ((-unity_OrthoParams.w) * fragment_unnamed_344) + 1.0f;
					fragment_unnamed_344 = (fragment_unnamed_107 * fragment_unnamed_344) + _ZBufferParams.y;
					fragment_unnamed_344 = fragment_unnamed_355 / fragment_unnamed_344;
					fragment_unnamed_549 = bool4(fragment_unnamed_458.xyxx.x < 0.0f.xxxx.x, fragment_unnamed_458.xyxx.y < 0.0f.xxxx.y, fragment_unnamed_458.xyxx.z < 0.0f.xxxx.z, fragment_unnamed_458.xyxx.w < 0.0f.xxxx.w).xy;
					fragment_unnamed_554 = fragment_unnamed_549.y || fragment_unnamed_549.x;
					fragment_unnamed_560 = int(fragment_unnamed_554);
					fragment_unnamed_549 = bool4(float4(2.0f, 2.0f, 0.0f, 0.0f).x < fragment_unnamed_458.xyxx.x, float4(2.0f, 2.0f, 0.0f, 0.0f).y < fragment_unnamed_458.xyxx.y, float4(2.0f, 2.0f, 0.0f, 0.0f).z < fragment_unnamed_458.xyxx.z, float4(2.0f, 2.0f, 0.0f, 0.0f).w < fragment_unnamed_458.xyxx.w).xy;
					fragment_unnamed_549.x = fragment_unnamed_549.y || fragment_unnamed_549.x;
					fragment_unnamed_574 = int(fragment_unnamed_549.x);
					fragment_unnamed_560 += fragment_unnamed_574;
					fragment_unnamed_355 = float(fragment_unnamed_560);
					fragment_unnamed_549.x = 9.9999997473787516355514526367188e-06f >= fragment_unnamed_344;
					fragment_unnamed_432.x = float(fragment_unnamed_549.x);
					fragment_unnamed_355 += fragment_unnamed_432.x;
					fragment_unnamed_355 *= 100000000.0f;
					fragment_unnamed_373.z = (fragment_unnamed_344 * _ProjectionParams.z) + fragment_unnamed_355;
					fragment_unnamed_458 += (-unity_CameraProjection__array[2].xy);
					fragment_unnamed_458 += (-1.0f).xx;
					fragment_unnamed_458 /= fragment_unnamed_259;
					fragment_unnamed_344 = (-fragment_unnamed_373.z) + 1.0f;
					fragment_unnamed_344 = (unity_OrthoParams.w * fragment_unnamed_344) + fragment_unnamed_373.z;
					float2 fragment_unnamed_628 = fragment_unnamed_344.xx * fragment_unnamed_458;
					fragment_unnamed_373.x = fragment_unnamed_628.x;
					fragment_unnamed_373.y = fragment_unnamed_628.y;
					fragment_unnamed_432 = (-fragment_unnamed_223) + fragment_unnamed_373.xyz;
					fragment_unnamed_344 = dot(fragment_unnamed_432, fragment_unnamed_98);
					fragment_unnamed_344 = ((-fragment_unnamed_223.z) * 0.00200000009499490261077880859375f) + fragment_unnamed_344;
					fragment_unnamed_344 = max(fragment_unnamed_344, 0.0f);
					fragment_unnamed_355 = dot(fragment_unnamed_432, fragment_unnamed_432);
					fragment_unnamed_355 += 9.9999997473787516355514526367188e-05f;
					fragment_unnamed_344 /= fragment_unnamed_355;
					fragment_unnamed_210 += fragment_unnamed_344;
				}
				fragment_unnamed_9.x = fragment_unnamed_210 * _AOParams.y;
				fragment_unnamed_9.x *= _AOParams.x;
				fragment_unnamed_9.x /= _AOParams.w;
				fragment_unnamed_9.x = max(abs(fragment_unnamed_9.x), 1.1920928955078125e-07f);
				fragment_unnamed_9.x = log2(fragment_unnamed_9.x);
				fragment_unnamed_9.x *= 0.60000002384185791015625f;
				fragment_output_0.x = exp2(fragment_unnamed_9.x);
				float3 fragment_unnamed_708 = (fragment_unnamed_83 * float3(0.5f, 0.5f, -0.5f)) + 0.5f.xxx;
				fragment_output_0.y = fragment_unnamed_708.x;
				fragment_output_0.z = fragment_unnamed_708.y;
				fragment_output_0.w = fragment_unnamed_708.z;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				unity_CameraProjection__array[0] = float4(unity_CameraProjection[0][0], unity_CameraProjection[1][0], unity_CameraProjection[2][0], unity_CameraProjection[3][0]);
				unity_CameraProjection__array[1] = float4(unity_CameraProjection[0][1], unity_CameraProjection[1][1], unity_CameraProjection[2][1], unity_CameraProjection[3][1]);
				unity_CameraProjection__array[2] = float4(unity_CameraProjection[0][2], unity_CameraProjection[1][2], unity_CameraProjection[2][2], unity_CameraProjection[3][2]);
				unity_CameraProjection__array[3] = float4(unity_CameraProjection[0][3], unity_CameraProjection[1][3], unity_CameraProjection[2][3], unity_CameraProjection[3][3]);

				fragment_input_0 = stage_input.fragment_input_0;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				return stage_output;
			}

			#endif // defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2) && !defined(APPLY_FORWARD_FOG)


			#if defined(FOG_EXP) && !defined(FOG_LINEAR) && !defined(FOG_EXP2) && !defined(APPLY_FORWARD_FOG)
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


			float _RenderViewportScaleFactor;
			float4 unity_OrthoParams;
			float4 _ZBufferParams;
			float4 _ProjectionParams;
			float4x4 unity_CameraProjection; // hlslcc_mtx4x4unity_CameraProjection
			float4 _AOParams;
			float4 _ScreenParams;

			static float4 unity_CameraProjection__array[4];
			Texture2D<float4> _CameraDepthNormalsTexture;
			SamplerState sampler_CameraDepthNormalsTexture;
			Texture2D<float4> _CameraDepthTexture;
			SamplerState sampler_CameraDepthTexture;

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
			static float4 fragment_unnamed_44;
			static float2 fragment_unnamed_70;
			static float3 fragment_unnamed_83;
			static float3 fragment_unnamed_98;
			static float fragment_unnamed_107;
			static bool2 fragment_unnamed_147;
			static int2 fragment_unnamed_157;
			static bool2 fragment_unnamed_172;
			static bool fragment_unnamed_205;
			static float fragment_unnamed_210;
			static float3 fragment_unnamed_223;
			static float2 fragment_unnamed_259;
			static int fragment_unnamed_296;
			static float2 fragment_unnamed_331;
			static float fragment_unnamed_344;
			static float fragment_unnamed_355;
			static float4 fragment_unnamed_373;
			static float fragment_unnamed_394;
			static float2 fragment_unnamed_397;
			static float3 fragment_unnamed_432;
			static bool fragment_unnamed_442;
			static float2 fragment_unnamed_458;
			static bool2 fragment_unnamed_549;
			static bool fragment_unnamed_554;
			static int fragment_unnamed_560;
			static int fragment_unnamed_574;
			static int fragment_unnamed_716;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.x;
				fragment_unnamed_9.y = fragment_input_0.y;
				float4 fragment_unnamed_22 = fragment_unnamed_9;
				float2 fragment_unnamed_28 = clamp(fragment_unnamed_22.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_9.x = fragment_unnamed_28.x;
				fragment_unnamed_9.y = fragment_unnamed_28.y;
				float4 fragment_unnamed_33 = fragment_unnamed_9;
				float2 fragment_unnamed_39 = fragment_unnamed_33.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_9.x = fragment_unnamed_39.x;
				fragment_unnamed_9.y = fragment_unnamed_39.y;
				fragment_unnamed_44 = _CameraDepthNormalsTexture.Sample(sampler_CameraDepthNormalsTexture, fragment_unnamed_9.xy);
				float4 fragment_unnamed_54 = fragment_unnamed_44;
				float3 fragment_unnamed_61 = (fragment_unnamed_54.xyz * float3(3.55539989471435546875f, 3.55539989471435546875f, 0.0f)) + float3(-1.777699947357177734375f, -1.777699947357177734375f, 1.0f);
				fragment_unnamed_44.x = fragment_unnamed_61.x;
				fragment_unnamed_44.y = fragment_unnamed_61.y;
				fragment_unnamed_44.z = fragment_unnamed_61.z;
				fragment_unnamed_70.x = dot(fragment_unnamed_44.xyz, fragment_unnamed_44.xyz);
				fragment_unnamed_70.x = 2.0f / fragment_unnamed_70.x;
				float2 fragment_unnamed_88 = fragment_unnamed_44.xy * fragment_unnamed_70.xx;
				fragment_unnamed_83.x = fragment_unnamed_88.x;
				fragment_unnamed_83.y = fragment_unnamed_88.y;
				fragment_unnamed_83.z = fragment_unnamed_70.x + (-1.0f);
				fragment_unnamed_98 = fragment_unnamed_83 * float3(1.0f, 1.0f, -1.0f);
				fragment_unnamed_9 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_9.xy, 0.0f);
				fragment_unnamed_107 = (-unity_OrthoParams.w) + 1.0f;
				fragment_unnamed_9.x *= _ZBufferParams.x;
				fragment_unnamed_70.x = ((-unity_OrthoParams.w) * fragment_unnamed_9.x) + 1.0f;
				fragment_unnamed_9.x = (fragment_unnamed_107 * fragment_unnamed_9.x) + _ZBufferParams.y;
				fragment_unnamed_9.x = fragment_unnamed_70.x / fragment_unnamed_9.x;
				fragment_unnamed_147 = bool4(fragment_input_0.xyxy.x < 0.0f.xxxx.x, fragment_input_0.xyxy.y < 0.0f.xxxx.y, fragment_input_0.xyxy.z < 0.0f.xxxx.z, fragment_input_0.xyxy.w < 0.0f.xxxx.w).xy;
				fragment_unnamed_157.x = int((uint(fragment_unnamed_147.y) * 4294967295u) | (uint(fragment_unnamed_147.x) * 4294967295u));
				fragment_unnamed_172 = bool4(float4(1.0f, 1.0f, 0.0f, 0.0f).x < fragment_input_0.xyxx.x, float4(1.0f, 1.0f, 0.0f, 0.0f).y < fragment_input_0.xyxx.y, float4(1.0f, 1.0f, 0.0f, 0.0f).z < fragment_input_0.xyxx.z, float4(1.0f, 1.0f, 0.0f, 0.0f).w < fragment_input_0.xyxx.w).xy;
				fragment_unnamed_157.y = int((uint(fragment_unnamed_172.y) * 4294967295u) | (uint(fragment_unnamed_172.x) * 4294967295u));
				fragment_unnamed_157 = int2(uint2(fragment_unnamed_157) & uint2(1u, 1u));
				fragment_unnamed_157.x = fragment_unnamed_157.y + fragment_unnamed_157.x;
				fragment_unnamed_70.x = float(fragment_unnamed_157.x);
				fragment_unnamed_205 = 9.9999997473787516355514526367188e-06f >= fragment_unnamed_9.x;
				fragment_unnamed_210 = float(fragment_unnamed_205);
				fragment_unnamed_70.x = fragment_unnamed_210 + fragment_unnamed_70.x;
				fragment_unnamed_70.x *= 100000000.0f;
				fragment_unnamed_223.z = (fragment_unnamed_9.x * _ProjectionParams.z) + fragment_unnamed_70.x;
				float2 fragment_unnamed_238 = (fragment_input_0 * 2.0f.xx) + (-1.0f).xx;
				fragment_unnamed_9.x = fragment_unnamed_238.x;
				fragment_unnamed_9.z = fragment_unnamed_238.y;
				float4 fragment_unnamed_243 = fragment_unnamed_9;
				float2 fragment_unnamed_254 = fragment_unnamed_243.xz + (-unity_CameraProjection__array[2].xy);
				fragment_unnamed_9.x = fragment_unnamed_254.x;
				fragment_unnamed_9.z = fragment_unnamed_254.y;
				fragment_unnamed_259.x = unity_CameraProjection__array[0].x;
				fragment_unnamed_259.y = unity_CameraProjection__array[1].y;
				float4 fragment_unnamed_268 = fragment_unnamed_9;
				float2 fragment_unnamed_271 = fragment_unnamed_268.xz / fragment_unnamed_259;
				fragment_unnamed_9.x = fragment_unnamed_271.x;
				fragment_unnamed_9.z = fragment_unnamed_271.y;
				fragment_unnamed_210 = (-fragment_unnamed_223.z) + 1.0f;
				fragment_unnamed_210 = (unity_OrthoParams.w * fragment_unnamed_210) + fragment_unnamed_223.z;
				float2 fragment_unnamed_291 = fragment_unnamed_210.xx * fragment_unnamed_9.xz;
				fragment_unnamed_223.x = fragment_unnamed_291.x;
				fragment_unnamed_223.y = fragment_unnamed_291.y;
				fragment_unnamed_296 = int(_AOParams.w);
				fragment_unnamed_70 = fragment_input_0 * _AOParams.zz;
				fragment_unnamed_70 *= _ScreenParams.xy;
				fragment_unnamed_70 = floor(fragment_unnamed_70);
				fragment_unnamed_70.x = dot(float2(0.067110560834407806396484375f, 0.005837149918079376220703125f), fragment_unnamed_70);
				fragment_unnamed_70.x = frac(fragment_unnamed_70.x);
				fragment_unnamed_70.x *= 52.98291778564453125f;
				fragment_unnamed_70.x = frac(fragment_unnamed_70.x);
				fragment_unnamed_331.x = 12.98980045318603515625f;
				fragment_unnamed_210 = 0.0f;
				float3 fragment_unnamed_447;
				for (int fragment_unnamed_335 = 0; fragment_unnamed_335 < fragment_unnamed_296; fragment_unnamed_335++)
				{
					fragment_unnamed_344 = float(fragment_unnamed_335);
					fragment_unnamed_331.y = (fragment_input_0.x * 1.0000000133514319600180897396058e-10f) + fragment_unnamed_344;
					fragment_unnamed_355 = fragment_unnamed_331.y * 78.233001708984375f;
					fragment_unnamed_355 = sin(fragment_unnamed_355);
					fragment_unnamed_355 *= 43758.546875f;
					fragment_unnamed_355 = frac(fragment_unnamed_355);
					fragment_unnamed_355 = fragment_unnamed_70.x + fragment_unnamed_355;
					fragment_unnamed_355 = frac(fragment_unnamed_355);
					fragment_unnamed_373.z = (fragment_unnamed_355 * 2.0f) + (-1.0f);
					fragment_unnamed_355 = dot(fragment_unnamed_331, float2(1.0f, 78.233001708984375f));
					fragment_unnamed_355 = sin(fragment_unnamed_355);
					fragment_unnamed_355 *= 43758.546875f;
					fragment_unnamed_355 = frac(fragment_unnamed_355);
					fragment_unnamed_355 = fragment_unnamed_70.x + fragment_unnamed_355;
					fragment_unnamed_355 *= 6.283185482025146484375f;
					fragment_unnamed_394 = sin(fragment_unnamed_355);
					fragment_unnamed_397.x = cos(fragment_unnamed_355);
					fragment_unnamed_355 = ((-fragment_unnamed_373.z) * fragment_unnamed_373.z) + 1.0f;
					fragment_unnamed_355 = sqrt(fragment_unnamed_355);
					fragment_unnamed_397.y = fragment_unnamed_394;
					float2 fragment_unnamed_415 = fragment_unnamed_355.xx * fragment_unnamed_397;
					fragment_unnamed_373.x = fragment_unnamed_415.x;
					fragment_unnamed_373.y = fragment_unnamed_415.y;
					fragment_unnamed_344 += 1.0f;
					fragment_unnamed_344 /= _AOParams.w;
					fragment_unnamed_344 = sqrt(fragment_unnamed_344);
					fragment_unnamed_344 *= _AOParams.y;
					fragment_unnamed_432 = fragment_unnamed_344.xxx * fragment_unnamed_373.xyz;
					fragment_unnamed_344 = dot(-fragment_unnamed_98, fragment_unnamed_432);
					fragment_unnamed_442 = fragment_unnamed_344 >= 0.0f;
					if (fragment_unnamed_442)
					{
						fragment_unnamed_447 = -fragment_unnamed_432;
					}
					else
					{
						fragment_unnamed_447 = fragment_unnamed_432;
					}
					fragment_unnamed_432 = fragment_unnamed_447;
					fragment_unnamed_432 = fragment_unnamed_223 + fragment_unnamed_432;
					fragment_unnamed_458 = fragment_unnamed_432.yy * unity_CameraProjection__array[1].xy;
					fragment_unnamed_458 = (unity_CameraProjection__array[0].xy * fragment_unnamed_432.xx) + fragment_unnamed_458;
					fragment_unnamed_458 = (unity_CameraProjection__array[2].xy * fragment_unnamed_432.zz) + fragment_unnamed_458;
					fragment_unnamed_344 = (-fragment_unnamed_432.z) + 1.0f;
					fragment_unnamed_344 = (unity_OrthoParams.w * fragment_unnamed_344) + fragment_unnamed_432.z;
					fragment_unnamed_458 /= fragment_unnamed_344.xx;
					fragment_unnamed_458 += 1.0f.xx;
					float2 fragment_unnamed_502 = fragment_unnamed_458 * 0.5f.xx;
					fragment_unnamed_432.x = fragment_unnamed_502.x;
					fragment_unnamed_432.y = fragment_unnamed_502.y;
					float3 fragment_unnamed_507 = fragment_unnamed_432;
					float2 fragment_unnamed_511 = clamp(fragment_unnamed_507.xy, 0.0f.xx, 1.0f.xx);
					fragment_unnamed_432.x = fragment_unnamed_511.x;
					fragment_unnamed_432.y = fragment_unnamed_511.y;
					float3 fragment_unnamed_516 = fragment_unnamed_432;
					float2 fragment_unnamed_520 = fragment_unnamed_516.xy * _RenderViewportScaleFactor.xx;
					fragment_unnamed_432.x = fragment_unnamed_520.x;
					fragment_unnamed_432.y = fragment_unnamed_520.y;
					fragment_unnamed_373 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_432.xy, 0.0f);
					fragment_unnamed_344 = fragment_unnamed_373.x * _ZBufferParams.x;
					fragment_unnamed_355 = ((-unity_OrthoParams.w) * fragment_unnamed_344) + 1.0f;
					fragment_unnamed_344 = (fragment_unnamed_107 * fragment_unnamed_344) + _ZBufferParams.y;
					fragment_unnamed_344 = fragment_unnamed_355 / fragment_unnamed_344;
					fragment_unnamed_549 = bool4(fragment_unnamed_458.xyxx.x < 0.0f.xxxx.x, fragment_unnamed_458.xyxx.y < 0.0f.xxxx.y, fragment_unnamed_458.xyxx.z < 0.0f.xxxx.z, fragment_unnamed_458.xyxx.w < 0.0f.xxxx.w).xy;
					fragment_unnamed_554 = fragment_unnamed_549.y || fragment_unnamed_549.x;
					fragment_unnamed_560 = int(fragment_unnamed_554);
					fragment_unnamed_549 = bool4(float4(2.0f, 2.0f, 0.0f, 0.0f).x < fragment_unnamed_458.xyxx.x, float4(2.0f, 2.0f, 0.0f, 0.0f).y < fragment_unnamed_458.xyxx.y, float4(2.0f, 2.0f, 0.0f, 0.0f).z < fragment_unnamed_458.xyxx.z, float4(2.0f, 2.0f, 0.0f, 0.0f).w < fragment_unnamed_458.xyxx.w).xy;
					fragment_unnamed_549.x = fragment_unnamed_549.y || fragment_unnamed_549.x;
					fragment_unnamed_574 = int(fragment_unnamed_549.x);
					fragment_unnamed_560 += fragment_unnamed_574;
					fragment_unnamed_355 = float(fragment_unnamed_560);
					fragment_unnamed_549.x = 9.9999997473787516355514526367188e-06f >= fragment_unnamed_344;
					fragment_unnamed_432.x = float(fragment_unnamed_549.x);
					fragment_unnamed_355 += fragment_unnamed_432.x;
					fragment_unnamed_355 *= 100000000.0f;
					fragment_unnamed_373.z = (fragment_unnamed_344 * _ProjectionParams.z) + fragment_unnamed_355;
					fragment_unnamed_458 += (-unity_CameraProjection__array[2].xy);
					fragment_unnamed_458 += (-1.0f).xx;
					fragment_unnamed_458 /= fragment_unnamed_259;
					fragment_unnamed_344 = (-fragment_unnamed_373.z) + 1.0f;
					fragment_unnamed_344 = (unity_OrthoParams.w * fragment_unnamed_344) + fragment_unnamed_373.z;
					float2 fragment_unnamed_628 = fragment_unnamed_344.xx * fragment_unnamed_458;
					fragment_unnamed_373.x = fragment_unnamed_628.x;
					fragment_unnamed_373.y = fragment_unnamed_628.y;
					fragment_unnamed_432 = (-fragment_unnamed_223) + fragment_unnamed_373.xyz;
					fragment_unnamed_344 = dot(fragment_unnamed_432, fragment_unnamed_98);
					fragment_unnamed_344 = ((-fragment_unnamed_223.z) * 0.00200000009499490261077880859375f) + fragment_unnamed_344;
					fragment_unnamed_344 = max(fragment_unnamed_344, 0.0f);
					fragment_unnamed_355 = dot(fragment_unnamed_432, fragment_unnamed_432);
					fragment_unnamed_355 += 9.9999997473787516355514526367188e-05f;
					fragment_unnamed_344 /= fragment_unnamed_355;
					fragment_unnamed_210 += fragment_unnamed_344;
				}
				fragment_unnamed_9.x = fragment_unnamed_210 * _AOParams.y;
				fragment_unnamed_9.x *= _AOParams.x;
				fragment_unnamed_9.x /= _AOParams.w;
				fragment_unnamed_9.x = max(abs(fragment_unnamed_9.x), 1.1920928955078125e-07f);
				fragment_unnamed_9.x = log2(fragment_unnamed_9.x);
				fragment_unnamed_9.x *= 0.60000002384185791015625f;
				fragment_output_0.x = exp2(fragment_unnamed_9.x);
				float3 fragment_unnamed_708 = (fragment_unnamed_83 * float3(0.5f, 0.5f, -0.5f)) + 0.5f.xxx;
				fragment_output_0.y = fragment_unnamed_708.x;
				fragment_output_0.z = fragment_unnamed_708.y;
				fragment_output_0.w = fragment_unnamed_708.z;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				unity_CameraProjection__array[0] = float4(unity_CameraProjection[0][0], unity_CameraProjection[1][0], unity_CameraProjection[2][0], unity_CameraProjection[3][0]);
				unity_CameraProjection__array[1] = float4(unity_CameraProjection[0][1], unity_CameraProjection[1][1], unity_CameraProjection[2][1], unity_CameraProjection[3][1]);
				unity_CameraProjection__array[2] = float4(unity_CameraProjection[0][2], unity_CameraProjection[1][2], unity_CameraProjection[2][2], unity_CameraProjection[3][2]);
				unity_CameraProjection__array[3] = float4(unity_CameraProjection[0][3], unity_CameraProjection[1][3], unity_CameraProjection[2][3], unity_CameraProjection[3][3]);

				fragment_input_0 = stage_input.fragment_input_0;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				return stage_output;
			}

			#endif // defined(FOG_EXP) && !defined(FOG_LINEAR) && !defined(FOG_EXP2) && !defined(APPLY_FORWARD_FOG)


			#if defined(FOG_EXP2) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(APPLY_FORWARD_FOG)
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


			float _RenderViewportScaleFactor;
			float4 unity_OrthoParams;
			float4 _ZBufferParams;
			float4 _ProjectionParams;
			float4x4 unity_CameraProjection; // hlslcc_mtx4x4unity_CameraProjection
			float4 _AOParams;
			float4 _ScreenParams;

			static float4 unity_CameraProjection__array[4];
			Texture2D<float4> _CameraDepthNormalsTexture;
			SamplerState sampler_CameraDepthNormalsTexture;
			Texture2D<float4> _CameraDepthTexture;
			SamplerState sampler_CameraDepthTexture;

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
			static float4 fragment_unnamed_44;
			static float2 fragment_unnamed_70;
			static float3 fragment_unnamed_83;
			static float3 fragment_unnamed_98;
			static float fragment_unnamed_107;
			static bool2 fragment_unnamed_147;
			static int2 fragment_unnamed_157;
			static bool2 fragment_unnamed_172;
			static bool fragment_unnamed_205;
			static float fragment_unnamed_210;
			static float3 fragment_unnamed_223;
			static float2 fragment_unnamed_259;
			static int fragment_unnamed_296;
			static float2 fragment_unnamed_331;
			static float fragment_unnamed_344;
			static float fragment_unnamed_355;
			static float4 fragment_unnamed_373;
			static float fragment_unnamed_394;
			static float2 fragment_unnamed_397;
			static float3 fragment_unnamed_432;
			static bool fragment_unnamed_442;
			static float2 fragment_unnamed_458;
			static bool2 fragment_unnamed_549;
			static bool fragment_unnamed_554;
			static int fragment_unnamed_560;
			static int fragment_unnamed_574;
			static int fragment_unnamed_716;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.x;
				fragment_unnamed_9.y = fragment_input_0.y;
				float4 fragment_unnamed_22 = fragment_unnamed_9;
				float2 fragment_unnamed_28 = clamp(fragment_unnamed_22.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_9.x = fragment_unnamed_28.x;
				fragment_unnamed_9.y = fragment_unnamed_28.y;
				float4 fragment_unnamed_33 = fragment_unnamed_9;
				float2 fragment_unnamed_39 = fragment_unnamed_33.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_9.x = fragment_unnamed_39.x;
				fragment_unnamed_9.y = fragment_unnamed_39.y;
				fragment_unnamed_44 = _CameraDepthNormalsTexture.Sample(sampler_CameraDepthNormalsTexture, fragment_unnamed_9.xy);
				float4 fragment_unnamed_54 = fragment_unnamed_44;
				float3 fragment_unnamed_61 = (fragment_unnamed_54.xyz * float3(3.55539989471435546875f, 3.55539989471435546875f, 0.0f)) + float3(-1.777699947357177734375f, -1.777699947357177734375f, 1.0f);
				fragment_unnamed_44.x = fragment_unnamed_61.x;
				fragment_unnamed_44.y = fragment_unnamed_61.y;
				fragment_unnamed_44.z = fragment_unnamed_61.z;
				fragment_unnamed_70.x = dot(fragment_unnamed_44.xyz, fragment_unnamed_44.xyz);
				fragment_unnamed_70.x = 2.0f / fragment_unnamed_70.x;
				float2 fragment_unnamed_88 = fragment_unnamed_44.xy * fragment_unnamed_70.xx;
				fragment_unnamed_83.x = fragment_unnamed_88.x;
				fragment_unnamed_83.y = fragment_unnamed_88.y;
				fragment_unnamed_83.z = fragment_unnamed_70.x + (-1.0f);
				fragment_unnamed_98 = fragment_unnamed_83 * float3(1.0f, 1.0f, -1.0f);
				fragment_unnamed_9 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_9.xy, 0.0f);
				fragment_unnamed_107 = (-unity_OrthoParams.w) + 1.0f;
				fragment_unnamed_9.x *= _ZBufferParams.x;
				fragment_unnamed_70.x = ((-unity_OrthoParams.w) * fragment_unnamed_9.x) + 1.0f;
				fragment_unnamed_9.x = (fragment_unnamed_107 * fragment_unnamed_9.x) + _ZBufferParams.y;
				fragment_unnamed_9.x = fragment_unnamed_70.x / fragment_unnamed_9.x;
				fragment_unnamed_147 = bool4(fragment_input_0.xyxy.x < 0.0f.xxxx.x, fragment_input_0.xyxy.y < 0.0f.xxxx.y, fragment_input_0.xyxy.z < 0.0f.xxxx.z, fragment_input_0.xyxy.w < 0.0f.xxxx.w).xy;
				fragment_unnamed_157.x = int((uint(fragment_unnamed_147.y) * 4294967295u) | (uint(fragment_unnamed_147.x) * 4294967295u));
				fragment_unnamed_172 = bool4(float4(1.0f, 1.0f, 0.0f, 0.0f).x < fragment_input_0.xyxx.x, float4(1.0f, 1.0f, 0.0f, 0.0f).y < fragment_input_0.xyxx.y, float4(1.0f, 1.0f, 0.0f, 0.0f).z < fragment_input_0.xyxx.z, float4(1.0f, 1.0f, 0.0f, 0.0f).w < fragment_input_0.xyxx.w).xy;
				fragment_unnamed_157.y = int((uint(fragment_unnamed_172.y) * 4294967295u) | (uint(fragment_unnamed_172.x) * 4294967295u));
				fragment_unnamed_157 = int2(uint2(fragment_unnamed_157) & uint2(1u, 1u));
				fragment_unnamed_157.x = fragment_unnamed_157.y + fragment_unnamed_157.x;
				fragment_unnamed_70.x = float(fragment_unnamed_157.x);
				fragment_unnamed_205 = 9.9999997473787516355514526367188e-06f >= fragment_unnamed_9.x;
				fragment_unnamed_210 = float(fragment_unnamed_205);
				fragment_unnamed_70.x = fragment_unnamed_210 + fragment_unnamed_70.x;
				fragment_unnamed_70.x *= 100000000.0f;
				fragment_unnamed_223.z = (fragment_unnamed_9.x * _ProjectionParams.z) + fragment_unnamed_70.x;
				float2 fragment_unnamed_238 = (fragment_input_0 * 2.0f.xx) + (-1.0f).xx;
				fragment_unnamed_9.x = fragment_unnamed_238.x;
				fragment_unnamed_9.z = fragment_unnamed_238.y;
				float4 fragment_unnamed_243 = fragment_unnamed_9;
				float2 fragment_unnamed_254 = fragment_unnamed_243.xz + (-unity_CameraProjection__array[2].xy);
				fragment_unnamed_9.x = fragment_unnamed_254.x;
				fragment_unnamed_9.z = fragment_unnamed_254.y;
				fragment_unnamed_259.x = unity_CameraProjection__array[0].x;
				fragment_unnamed_259.y = unity_CameraProjection__array[1].y;
				float4 fragment_unnamed_268 = fragment_unnamed_9;
				float2 fragment_unnamed_271 = fragment_unnamed_268.xz / fragment_unnamed_259;
				fragment_unnamed_9.x = fragment_unnamed_271.x;
				fragment_unnamed_9.z = fragment_unnamed_271.y;
				fragment_unnamed_210 = (-fragment_unnamed_223.z) + 1.0f;
				fragment_unnamed_210 = (unity_OrthoParams.w * fragment_unnamed_210) + fragment_unnamed_223.z;
				float2 fragment_unnamed_291 = fragment_unnamed_210.xx * fragment_unnamed_9.xz;
				fragment_unnamed_223.x = fragment_unnamed_291.x;
				fragment_unnamed_223.y = fragment_unnamed_291.y;
				fragment_unnamed_296 = int(_AOParams.w);
				fragment_unnamed_70 = fragment_input_0 * _AOParams.zz;
				fragment_unnamed_70 *= _ScreenParams.xy;
				fragment_unnamed_70 = floor(fragment_unnamed_70);
				fragment_unnamed_70.x = dot(float2(0.067110560834407806396484375f, 0.005837149918079376220703125f), fragment_unnamed_70);
				fragment_unnamed_70.x = frac(fragment_unnamed_70.x);
				fragment_unnamed_70.x *= 52.98291778564453125f;
				fragment_unnamed_70.x = frac(fragment_unnamed_70.x);
				fragment_unnamed_331.x = 12.98980045318603515625f;
				fragment_unnamed_210 = 0.0f;
				float3 fragment_unnamed_447;
				for (int fragment_unnamed_335 = 0; fragment_unnamed_335 < fragment_unnamed_296; fragment_unnamed_335++)
				{
					fragment_unnamed_344 = float(fragment_unnamed_335);
					fragment_unnamed_331.y = (fragment_input_0.x * 1.0000000133514319600180897396058e-10f) + fragment_unnamed_344;
					fragment_unnamed_355 = fragment_unnamed_331.y * 78.233001708984375f;
					fragment_unnamed_355 = sin(fragment_unnamed_355);
					fragment_unnamed_355 *= 43758.546875f;
					fragment_unnamed_355 = frac(fragment_unnamed_355);
					fragment_unnamed_355 = fragment_unnamed_70.x + fragment_unnamed_355;
					fragment_unnamed_355 = frac(fragment_unnamed_355);
					fragment_unnamed_373.z = (fragment_unnamed_355 * 2.0f) + (-1.0f);
					fragment_unnamed_355 = dot(fragment_unnamed_331, float2(1.0f, 78.233001708984375f));
					fragment_unnamed_355 = sin(fragment_unnamed_355);
					fragment_unnamed_355 *= 43758.546875f;
					fragment_unnamed_355 = frac(fragment_unnamed_355);
					fragment_unnamed_355 = fragment_unnamed_70.x + fragment_unnamed_355;
					fragment_unnamed_355 *= 6.283185482025146484375f;
					fragment_unnamed_394 = sin(fragment_unnamed_355);
					fragment_unnamed_397.x = cos(fragment_unnamed_355);
					fragment_unnamed_355 = ((-fragment_unnamed_373.z) * fragment_unnamed_373.z) + 1.0f;
					fragment_unnamed_355 = sqrt(fragment_unnamed_355);
					fragment_unnamed_397.y = fragment_unnamed_394;
					float2 fragment_unnamed_415 = fragment_unnamed_355.xx * fragment_unnamed_397;
					fragment_unnamed_373.x = fragment_unnamed_415.x;
					fragment_unnamed_373.y = fragment_unnamed_415.y;
					fragment_unnamed_344 += 1.0f;
					fragment_unnamed_344 /= _AOParams.w;
					fragment_unnamed_344 = sqrt(fragment_unnamed_344);
					fragment_unnamed_344 *= _AOParams.y;
					fragment_unnamed_432 = fragment_unnamed_344.xxx * fragment_unnamed_373.xyz;
					fragment_unnamed_344 = dot(-fragment_unnamed_98, fragment_unnamed_432);
					fragment_unnamed_442 = fragment_unnamed_344 >= 0.0f;
					if (fragment_unnamed_442)
					{
						fragment_unnamed_447 = -fragment_unnamed_432;
					}
					else
					{
						fragment_unnamed_447 = fragment_unnamed_432;
					}
					fragment_unnamed_432 = fragment_unnamed_447;
					fragment_unnamed_432 = fragment_unnamed_223 + fragment_unnamed_432;
					fragment_unnamed_458 = fragment_unnamed_432.yy * unity_CameraProjection__array[1].xy;
					fragment_unnamed_458 = (unity_CameraProjection__array[0].xy * fragment_unnamed_432.xx) + fragment_unnamed_458;
					fragment_unnamed_458 = (unity_CameraProjection__array[2].xy * fragment_unnamed_432.zz) + fragment_unnamed_458;
					fragment_unnamed_344 = (-fragment_unnamed_432.z) + 1.0f;
					fragment_unnamed_344 = (unity_OrthoParams.w * fragment_unnamed_344) + fragment_unnamed_432.z;
					fragment_unnamed_458 /= fragment_unnamed_344.xx;
					fragment_unnamed_458 += 1.0f.xx;
					float2 fragment_unnamed_502 = fragment_unnamed_458 * 0.5f.xx;
					fragment_unnamed_432.x = fragment_unnamed_502.x;
					fragment_unnamed_432.y = fragment_unnamed_502.y;
					float3 fragment_unnamed_507 = fragment_unnamed_432;
					float2 fragment_unnamed_511 = clamp(fragment_unnamed_507.xy, 0.0f.xx, 1.0f.xx);
					fragment_unnamed_432.x = fragment_unnamed_511.x;
					fragment_unnamed_432.y = fragment_unnamed_511.y;
					float3 fragment_unnamed_516 = fragment_unnamed_432;
					float2 fragment_unnamed_520 = fragment_unnamed_516.xy * _RenderViewportScaleFactor.xx;
					fragment_unnamed_432.x = fragment_unnamed_520.x;
					fragment_unnamed_432.y = fragment_unnamed_520.y;
					fragment_unnamed_373 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_432.xy, 0.0f);
					fragment_unnamed_344 = fragment_unnamed_373.x * _ZBufferParams.x;
					fragment_unnamed_355 = ((-unity_OrthoParams.w) * fragment_unnamed_344) + 1.0f;
					fragment_unnamed_344 = (fragment_unnamed_107 * fragment_unnamed_344) + _ZBufferParams.y;
					fragment_unnamed_344 = fragment_unnamed_355 / fragment_unnamed_344;
					fragment_unnamed_549 = bool4(fragment_unnamed_458.xyxx.x < 0.0f.xxxx.x, fragment_unnamed_458.xyxx.y < 0.0f.xxxx.y, fragment_unnamed_458.xyxx.z < 0.0f.xxxx.z, fragment_unnamed_458.xyxx.w < 0.0f.xxxx.w).xy;
					fragment_unnamed_554 = fragment_unnamed_549.y || fragment_unnamed_549.x;
					fragment_unnamed_560 = int(fragment_unnamed_554);
					fragment_unnamed_549 = bool4(float4(2.0f, 2.0f, 0.0f, 0.0f).x < fragment_unnamed_458.xyxx.x, float4(2.0f, 2.0f, 0.0f, 0.0f).y < fragment_unnamed_458.xyxx.y, float4(2.0f, 2.0f, 0.0f, 0.0f).z < fragment_unnamed_458.xyxx.z, float4(2.0f, 2.0f, 0.0f, 0.0f).w < fragment_unnamed_458.xyxx.w).xy;
					fragment_unnamed_549.x = fragment_unnamed_549.y || fragment_unnamed_549.x;
					fragment_unnamed_574 = int(fragment_unnamed_549.x);
					fragment_unnamed_560 += fragment_unnamed_574;
					fragment_unnamed_355 = float(fragment_unnamed_560);
					fragment_unnamed_549.x = 9.9999997473787516355514526367188e-06f >= fragment_unnamed_344;
					fragment_unnamed_432.x = float(fragment_unnamed_549.x);
					fragment_unnamed_355 += fragment_unnamed_432.x;
					fragment_unnamed_355 *= 100000000.0f;
					fragment_unnamed_373.z = (fragment_unnamed_344 * _ProjectionParams.z) + fragment_unnamed_355;
					fragment_unnamed_458 += (-unity_CameraProjection__array[2].xy);
					fragment_unnamed_458 += (-1.0f).xx;
					fragment_unnamed_458 /= fragment_unnamed_259;
					fragment_unnamed_344 = (-fragment_unnamed_373.z) + 1.0f;
					fragment_unnamed_344 = (unity_OrthoParams.w * fragment_unnamed_344) + fragment_unnamed_373.z;
					float2 fragment_unnamed_628 = fragment_unnamed_344.xx * fragment_unnamed_458;
					fragment_unnamed_373.x = fragment_unnamed_628.x;
					fragment_unnamed_373.y = fragment_unnamed_628.y;
					fragment_unnamed_432 = (-fragment_unnamed_223) + fragment_unnamed_373.xyz;
					fragment_unnamed_344 = dot(fragment_unnamed_432, fragment_unnamed_98);
					fragment_unnamed_344 = ((-fragment_unnamed_223.z) * 0.00200000009499490261077880859375f) + fragment_unnamed_344;
					fragment_unnamed_344 = max(fragment_unnamed_344, 0.0f);
					fragment_unnamed_355 = dot(fragment_unnamed_432, fragment_unnamed_432);
					fragment_unnamed_355 += 9.9999997473787516355514526367188e-05f;
					fragment_unnamed_344 /= fragment_unnamed_355;
					fragment_unnamed_210 += fragment_unnamed_344;
				}
				fragment_unnamed_9.x = fragment_unnamed_210 * _AOParams.y;
				fragment_unnamed_9.x *= _AOParams.x;
				fragment_unnamed_9.x /= _AOParams.w;
				fragment_unnamed_9.x = max(abs(fragment_unnamed_9.x), 1.1920928955078125e-07f);
				fragment_unnamed_9.x = log2(fragment_unnamed_9.x);
				fragment_unnamed_9.x *= 0.60000002384185791015625f;
				fragment_output_0.x = exp2(fragment_unnamed_9.x);
				float3 fragment_unnamed_708 = (fragment_unnamed_83 * float3(0.5f, 0.5f, -0.5f)) + 0.5f.xxx;
				fragment_output_0.y = fragment_unnamed_708.x;
				fragment_output_0.z = fragment_unnamed_708.y;
				fragment_output_0.w = fragment_unnamed_708.z;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				unity_CameraProjection__array[0] = float4(unity_CameraProjection[0][0], unity_CameraProjection[1][0], unity_CameraProjection[2][0], unity_CameraProjection[3][0]);
				unity_CameraProjection__array[1] = float4(unity_CameraProjection[0][1], unity_CameraProjection[1][1], unity_CameraProjection[2][1], unity_CameraProjection[3][1]);
				unity_CameraProjection__array[2] = float4(unity_CameraProjection[0][2], unity_CameraProjection[1][2], unity_CameraProjection[2][2], unity_CameraProjection[3][2]);
				unity_CameraProjection__array[3] = float4(unity_CameraProjection[0][3], unity_CameraProjection[1][3], unity_CameraProjection[2][3], unity_CameraProjection[3][3]);

				fragment_input_0 = stage_input.fragment_input_0;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				return stage_output;
			}

			#endif // defined(FOG_EXP2) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(APPLY_FORWARD_FOG)


			#if defined(APPLY_FORWARD_FOG) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)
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


			float _RenderViewportScaleFactor;
			float4 unity_OrthoParams;
			float4 _ZBufferParams;
			float4 _ProjectionParams;
			float4x4 unity_CameraProjection; // hlslcc_mtx4x4unity_CameraProjection
			float4 _AOParams;
			float4 _ScreenParams;
			float3 _FogParams;

			static float4 unity_CameraProjection__array[4];
			Texture2D<float4> _CameraDepthNormalsTexture;
			SamplerState sampler_CameraDepthNormalsTexture;
			Texture2D<float4> _CameraDepthTexture;
			SamplerState sampler_CameraDepthTexture;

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
			static float4 fragment_unnamed_44;
			static float2 fragment_unnamed_70;
			static float3 fragment_unnamed_83;
			static float4 fragment_unnamed_98;
			static float fragment_unnamed_113;
			static bool2 fragment_unnamed_153;
			static int2 fragment_unnamed_163;
			static bool2 fragment_unnamed_178;
			static bool fragment_unnamed_211;
			static float fragment_unnamed_216;
			static float3 fragment_unnamed_229;
			static float2 fragment_unnamed_265;
			static int fragment_unnamed_302;
			static float2 fragment_unnamed_337;
			static float fragment_unnamed_350;
			static float fragment_unnamed_361;
			static float4 fragment_unnamed_379;
			static float fragment_unnamed_400;
			static float2 fragment_unnamed_403;
			static float3 fragment_unnamed_438;
			static bool fragment_unnamed_449;
			static float2 fragment_unnamed_465;
			static bool2 fragment_unnamed_556;
			static bool fragment_unnamed_561;
			static int fragment_unnamed_567;
			static int fragment_unnamed_581;
			static int fragment_unnamed_776;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.x;
				fragment_unnamed_9.y = fragment_input_0.y;
				float4 fragment_unnamed_22 = fragment_unnamed_9;
				float2 fragment_unnamed_28 = clamp(fragment_unnamed_22.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_9.x = fragment_unnamed_28.x;
				fragment_unnamed_9.y = fragment_unnamed_28.y;
				float4 fragment_unnamed_33 = fragment_unnamed_9;
				float2 fragment_unnamed_39 = fragment_unnamed_33.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_9.x = fragment_unnamed_39.x;
				fragment_unnamed_9.y = fragment_unnamed_39.y;
				fragment_unnamed_44 = _CameraDepthNormalsTexture.Sample(sampler_CameraDepthNormalsTexture, fragment_unnamed_9.xy);
				float4 fragment_unnamed_54 = fragment_unnamed_44;
				float3 fragment_unnamed_61 = (fragment_unnamed_54.xyz * float3(3.55539989471435546875f, 3.55539989471435546875f, 0.0f)) + float3(-1.777699947357177734375f, -1.777699947357177734375f, 1.0f);
				fragment_unnamed_44.x = fragment_unnamed_61.x;
				fragment_unnamed_44.y = fragment_unnamed_61.y;
				fragment_unnamed_44.z = fragment_unnamed_61.z;
				fragment_unnamed_70.x = dot(fragment_unnamed_44.xyz, fragment_unnamed_44.xyz);
				fragment_unnamed_70.x = 2.0f / fragment_unnamed_70.x;
				float2 fragment_unnamed_88 = fragment_unnamed_44.xy * fragment_unnamed_70.xx;
				fragment_unnamed_83.x = fragment_unnamed_88.x;
				fragment_unnamed_83.y = fragment_unnamed_88.y;
				fragment_unnamed_83.z = fragment_unnamed_70.x + (-1.0f);
				float3 fragment_unnamed_101 = fragment_unnamed_83 * float3(1.0f, 1.0f, -1.0f);
				fragment_unnamed_98.x = fragment_unnamed_101.x;
				fragment_unnamed_98.y = fragment_unnamed_101.y;
				fragment_unnamed_98.z = fragment_unnamed_101.z;
				fragment_unnamed_9 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_9.xy, 0.0f);
				fragment_unnamed_113 = (-unity_OrthoParams.w) + 1.0f;
				fragment_unnamed_9.x *= _ZBufferParams.x;
				fragment_unnamed_70.x = ((-unity_OrthoParams.w) * fragment_unnamed_9.x) + 1.0f;
				fragment_unnamed_9.x = (fragment_unnamed_113 * fragment_unnamed_9.x) + _ZBufferParams.y;
				fragment_unnamed_9.x = fragment_unnamed_70.x / fragment_unnamed_9.x;
				fragment_unnamed_153 = bool4(fragment_input_0.xyxy.x < 0.0f.xxxx.x, fragment_input_0.xyxy.y < 0.0f.xxxx.y, fragment_input_0.xyxy.z < 0.0f.xxxx.z, fragment_input_0.xyxy.w < 0.0f.xxxx.w).xy;
				fragment_unnamed_163.x = int((uint(fragment_unnamed_153.y) * 4294967295u) | (uint(fragment_unnamed_153.x) * 4294967295u));
				fragment_unnamed_178 = bool4(float4(1.0f, 1.0f, 0.0f, 0.0f).x < fragment_input_0.xyxx.x, float4(1.0f, 1.0f, 0.0f, 0.0f).y < fragment_input_0.xyxx.y, float4(1.0f, 1.0f, 0.0f, 0.0f).z < fragment_input_0.xyxx.z, float4(1.0f, 1.0f, 0.0f, 0.0f).w < fragment_input_0.xyxx.w).xy;
				fragment_unnamed_163.y = int((uint(fragment_unnamed_178.y) * 4294967295u) | (uint(fragment_unnamed_178.x) * 4294967295u));
				fragment_unnamed_163 = int2(uint2(fragment_unnamed_163) & uint2(1u, 1u));
				fragment_unnamed_163.x = fragment_unnamed_163.y + fragment_unnamed_163.x;
				fragment_unnamed_70.x = float(fragment_unnamed_163.x);
				fragment_unnamed_211 = 9.9999997473787516355514526367188e-06f >= fragment_unnamed_9.x;
				fragment_unnamed_216 = float(fragment_unnamed_211);
				fragment_unnamed_70.x = fragment_unnamed_216 + fragment_unnamed_70.x;
				fragment_unnamed_70.x *= 100000000.0f;
				fragment_unnamed_229.z = (fragment_unnamed_9.x * _ProjectionParams.z) + fragment_unnamed_70.x;
				float2 fragment_unnamed_244 = (fragment_input_0 * 2.0f.xx) + (-1.0f).xx;
				fragment_unnamed_9.x = fragment_unnamed_244.x;
				fragment_unnamed_9.z = fragment_unnamed_244.y;
				float4 fragment_unnamed_249 = fragment_unnamed_9;
				float2 fragment_unnamed_260 = fragment_unnamed_249.xz + (-unity_CameraProjection__array[2].xy);
				fragment_unnamed_9.x = fragment_unnamed_260.x;
				fragment_unnamed_9.z = fragment_unnamed_260.y;
				fragment_unnamed_265.x = unity_CameraProjection__array[0].x;
				fragment_unnamed_265.y = unity_CameraProjection__array[1].y;
				float4 fragment_unnamed_274 = fragment_unnamed_9;
				float2 fragment_unnamed_277 = fragment_unnamed_274.xz / fragment_unnamed_265;
				fragment_unnamed_9.x = fragment_unnamed_277.x;
				fragment_unnamed_9.z = fragment_unnamed_277.y;
				fragment_unnamed_216 = (-fragment_unnamed_229.z) + 1.0f;
				fragment_unnamed_216 = (unity_OrthoParams.w * fragment_unnamed_216) + fragment_unnamed_229.z;
				float2 fragment_unnamed_297 = fragment_unnamed_216.xx * fragment_unnamed_9.xz;
				fragment_unnamed_229.x = fragment_unnamed_297.x;
				fragment_unnamed_229.y = fragment_unnamed_297.y;
				fragment_unnamed_302 = int(_AOParams.w);
				fragment_unnamed_70 = fragment_input_0 * _AOParams.zz;
				fragment_unnamed_70 *= _ScreenParams.xy;
				fragment_unnamed_70 = floor(fragment_unnamed_70);
				fragment_unnamed_70.x = dot(float2(0.067110560834407806396484375f, 0.005837149918079376220703125f), fragment_unnamed_70);
				fragment_unnamed_70.x = frac(fragment_unnamed_70.x);
				fragment_unnamed_70.x *= 52.98291778564453125f;
				fragment_unnamed_70.x = frac(fragment_unnamed_70.x);
				fragment_unnamed_337.x = 12.98980045318603515625f;
				fragment_unnamed_216 = 0.0f;
				float3 fragment_unnamed_454;
				for (int fragment_unnamed_341 = 0; fragment_unnamed_341 < fragment_unnamed_302; fragment_unnamed_341++)
				{
					fragment_unnamed_350 = float(fragment_unnamed_341);
					fragment_unnamed_337.y = (fragment_input_0.x * 1.0000000133514319600180897396058e-10f) + fragment_unnamed_350;
					fragment_unnamed_361 = fragment_unnamed_337.y * 78.233001708984375f;
					fragment_unnamed_361 = sin(fragment_unnamed_361);
					fragment_unnamed_361 *= 43758.546875f;
					fragment_unnamed_361 = frac(fragment_unnamed_361);
					fragment_unnamed_361 = fragment_unnamed_70.x + fragment_unnamed_361;
					fragment_unnamed_361 = frac(fragment_unnamed_361);
					fragment_unnamed_379.z = (fragment_unnamed_361 * 2.0f) + (-1.0f);
					fragment_unnamed_361 = dot(fragment_unnamed_337, float2(1.0f, 78.233001708984375f));
					fragment_unnamed_361 = sin(fragment_unnamed_361);
					fragment_unnamed_361 *= 43758.546875f;
					fragment_unnamed_361 = frac(fragment_unnamed_361);
					fragment_unnamed_361 = fragment_unnamed_70.x + fragment_unnamed_361;
					fragment_unnamed_361 *= 6.283185482025146484375f;
					fragment_unnamed_400 = sin(fragment_unnamed_361);
					fragment_unnamed_403.x = cos(fragment_unnamed_361);
					fragment_unnamed_361 = ((-fragment_unnamed_379.z) * fragment_unnamed_379.z) + 1.0f;
					fragment_unnamed_361 = sqrt(fragment_unnamed_361);
					fragment_unnamed_403.y = fragment_unnamed_400;
					float2 fragment_unnamed_421 = fragment_unnamed_361.xx * fragment_unnamed_403;
					fragment_unnamed_379.x = fragment_unnamed_421.x;
					fragment_unnamed_379.y = fragment_unnamed_421.y;
					fragment_unnamed_350 += 1.0f;
					fragment_unnamed_350 /= _AOParams.w;
					fragment_unnamed_350 = sqrt(fragment_unnamed_350);
					fragment_unnamed_350 *= _AOParams.y;
					fragment_unnamed_438 = fragment_unnamed_350.xxx * fragment_unnamed_379.xyz;
					fragment_unnamed_350 = dot(-fragment_unnamed_98.xyz, fragment_unnamed_438);
					fragment_unnamed_449 = fragment_unnamed_350 >= 0.0f;
					if (fragment_unnamed_449)
					{
						fragment_unnamed_454 = -fragment_unnamed_438;
					}
					else
					{
						fragment_unnamed_454 = fragment_unnamed_438;
					}
					fragment_unnamed_438 = fragment_unnamed_454;
					fragment_unnamed_438 = fragment_unnamed_229 + fragment_unnamed_438;
					fragment_unnamed_465 = fragment_unnamed_438.yy * unity_CameraProjection__array[1].xy;
					fragment_unnamed_465 = (unity_CameraProjection__array[0].xy * fragment_unnamed_438.xx) + fragment_unnamed_465;
					fragment_unnamed_465 = (unity_CameraProjection__array[2].xy * fragment_unnamed_438.zz) + fragment_unnamed_465;
					fragment_unnamed_350 = (-fragment_unnamed_438.z) + 1.0f;
					fragment_unnamed_350 = (unity_OrthoParams.w * fragment_unnamed_350) + fragment_unnamed_438.z;
					fragment_unnamed_465 /= fragment_unnamed_350.xx;
					fragment_unnamed_465 += 1.0f.xx;
					float2 fragment_unnamed_509 = fragment_unnamed_465 * 0.5f.xx;
					fragment_unnamed_438.x = fragment_unnamed_509.x;
					fragment_unnamed_438.y = fragment_unnamed_509.y;
					float3 fragment_unnamed_514 = fragment_unnamed_438;
					float2 fragment_unnamed_518 = clamp(fragment_unnamed_514.xy, 0.0f.xx, 1.0f.xx);
					fragment_unnamed_438.x = fragment_unnamed_518.x;
					fragment_unnamed_438.y = fragment_unnamed_518.y;
					float3 fragment_unnamed_523 = fragment_unnamed_438;
					float2 fragment_unnamed_527 = fragment_unnamed_523.xy * _RenderViewportScaleFactor.xx;
					fragment_unnamed_438.x = fragment_unnamed_527.x;
					fragment_unnamed_438.y = fragment_unnamed_527.y;
					fragment_unnamed_379 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_438.xy, 0.0f);
					fragment_unnamed_350 = fragment_unnamed_379.x * _ZBufferParams.x;
					fragment_unnamed_361 = ((-unity_OrthoParams.w) * fragment_unnamed_350) + 1.0f;
					fragment_unnamed_350 = (fragment_unnamed_113 * fragment_unnamed_350) + _ZBufferParams.y;
					fragment_unnamed_350 = fragment_unnamed_361 / fragment_unnamed_350;
					fragment_unnamed_556 = bool4(fragment_unnamed_465.xyxx.x < 0.0f.xxxx.x, fragment_unnamed_465.xyxx.y < 0.0f.xxxx.y, fragment_unnamed_465.xyxx.z < 0.0f.xxxx.z, fragment_unnamed_465.xyxx.w < 0.0f.xxxx.w).xy;
					fragment_unnamed_561 = fragment_unnamed_556.y || fragment_unnamed_556.x;
					fragment_unnamed_567 = int(fragment_unnamed_561);
					fragment_unnamed_556 = bool4(float4(2.0f, 2.0f, 0.0f, 0.0f).x < fragment_unnamed_465.xyxx.x, float4(2.0f, 2.0f, 0.0f, 0.0f).y < fragment_unnamed_465.xyxx.y, float4(2.0f, 2.0f, 0.0f, 0.0f).z < fragment_unnamed_465.xyxx.z, float4(2.0f, 2.0f, 0.0f, 0.0f).w < fragment_unnamed_465.xyxx.w).xy;
					fragment_unnamed_556.x = fragment_unnamed_556.y || fragment_unnamed_556.x;
					fragment_unnamed_581 = int(fragment_unnamed_556.x);
					fragment_unnamed_567 += fragment_unnamed_581;
					fragment_unnamed_361 = float(fragment_unnamed_567);
					fragment_unnamed_556.x = 9.9999997473787516355514526367188e-06f >= fragment_unnamed_350;
					fragment_unnamed_438.x = float(fragment_unnamed_556.x);
					fragment_unnamed_361 += fragment_unnamed_438.x;
					fragment_unnamed_361 *= 100000000.0f;
					fragment_unnamed_379.z = (fragment_unnamed_350 * _ProjectionParams.z) + fragment_unnamed_361;
					fragment_unnamed_465 += (-unity_CameraProjection__array[2].xy);
					fragment_unnamed_465 += (-1.0f).xx;
					fragment_unnamed_465 /= fragment_unnamed_265;
					fragment_unnamed_350 = (-fragment_unnamed_379.z) + 1.0f;
					fragment_unnamed_350 = (unity_OrthoParams.w * fragment_unnamed_350) + fragment_unnamed_379.z;
					float2 fragment_unnamed_635 = fragment_unnamed_350.xx * fragment_unnamed_465;
					fragment_unnamed_379.x = fragment_unnamed_635.x;
					fragment_unnamed_379.y = fragment_unnamed_635.y;
					fragment_unnamed_438 = (-fragment_unnamed_229) + fragment_unnamed_379.xyz;
					fragment_unnamed_350 = dot(fragment_unnamed_438, fragment_unnamed_98.xyz);
					fragment_unnamed_350 = ((-fragment_unnamed_229.z) * 0.00200000009499490261077880859375f) + fragment_unnamed_350;
					fragment_unnamed_350 = max(fragment_unnamed_350, 0.0f);
					fragment_unnamed_361 = dot(fragment_unnamed_438, fragment_unnamed_438);
					fragment_unnamed_361 += 9.9999997473787516355514526367188e-05f;
					fragment_unnamed_350 /= fragment_unnamed_361;
					fragment_unnamed_216 += fragment_unnamed_350;
				}
				fragment_unnamed_9.x = fragment_unnamed_216 * _AOParams.y;
				fragment_unnamed_9.x *= _AOParams.x;
				fragment_unnamed_9.x /= _AOParams.w;
				fragment_unnamed_9.x = max(abs(fragment_unnamed_9.x), 1.1920928955078125e-07f);
				fragment_unnamed_9.x = log2(fragment_unnamed_9.x);
				fragment_unnamed_9.x *= 0.60000002384185791015625f;
				fragment_unnamed_9.x = exp2(fragment_unnamed_9.x);
				fragment_unnamed_98 = _CameraDepthTexture.Sample(sampler_CameraDepthTexture, fragment_input_1);
				fragment_unnamed_70.x = fragment_unnamed_98.x * _ZBufferParams.x;
				fragment_unnamed_216 = ((-unity_OrthoParams.w) * fragment_unnamed_70.x) + 1.0f;
				fragment_unnamed_113 = (fragment_unnamed_113 * fragment_unnamed_70.x) + _ZBufferParams.y;
				fragment_unnamed_113 = fragment_unnamed_216 / fragment_unnamed_113;
				fragment_unnamed_113 = (fragment_unnamed_113 * _ProjectionParams.z) + (-_ProjectionParams.y);
				fragment_unnamed_113 *= _FogParams.x;
				fragment_unnamed_113 *= (-fragment_unnamed_113);
				fragment_unnamed_113 = exp2(fragment_unnamed_113);
				fragment_output_0.x = fragment_unnamed_113 * fragment_unnamed_9.x;
				float3 fragment_unnamed_768 = (fragment_unnamed_83 * float3(0.5f, 0.5f, -0.5f)) + 0.5f.xxx;
				fragment_output_0.y = fragment_unnamed_768.x;
				fragment_output_0.z = fragment_unnamed_768.y;
				fragment_output_0.w = fragment_unnamed_768.z;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				unity_CameraProjection__array[0] = float4(unity_CameraProjection[0][0], unity_CameraProjection[1][0], unity_CameraProjection[2][0], unity_CameraProjection[3][0]);
				unity_CameraProjection__array[1] = float4(unity_CameraProjection[0][1], unity_CameraProjection[1][1], unity_CameraProjection[2][1], unity_CameraProjection[3][1]);
				unity_CameraProjection__array[2] = float4(unity_CameraProjection[0][2], unity_CameraProjection[1][2], unity_CameraProjection[2][2], unity_CameraProjection[3][2]);
				unity_CameraProjection__array[3] = float4(unity_CameraProjection[0][3], unity_CameraProjection[1][3], unity_CameraProjection[2][3], unity_CameraProjection[3][3]);

				fragment_input_0 = stage_input.fragment_input_0;
				fragment_input_1 = stage_input.fragment_input_1;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				return stage_output;
			}

			#endif // defined(APPLY_FORWARD_FOG) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(APPLY_FORWARD_FOG) && defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)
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


			float _RenderViewportScaleFactor;
			float4 unity_OrthoParams;
			float4 _ZBufferParams;
			float4 _ProjectionParams;
			float4x4 unity_CameraProjection; // hlslcc_mtx4x4unity_CameraProjection
			float4 _AOParams;
			float4 _ScreenParams;
			float3 _FogParams;

			static float4 unity_CameraProjection__array[4];
			Texture2D<float4> _CameraDepthNormalsTexture;
			SamplerState sampler_CameraDepthNormalsTexture;
			Texture2D<float4> _CameraDepthTexture;
			SamplerState sampler_CameraDepthTexture;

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
			static float4 fragment_unnamed_44;
			static float2 fragment_unnamed_70;
			static float3 fragment_unnamed_83;
			static float4 fragment_unnamed_98;
			static float fragment_unnamed_113;
			static bool2 fragment_unnamed_153;
			static int2 fragment_unnamed_163;
			static bool2 fragment_unnamed_178;
			static bool fragment_unnamed_211;
			static float fragment_unnamed_216;
			static float3 fragment_unnamed_229;
			static float2 fragment_unnamed_265;
			static int fragment_unnamed_302;
			static float2 fragment_unnamed_337;
			static float fragment_unnamed_350;
			static float fragment_unnamed_361;
			static float4 fragment_unnamed_379;
			static float fragment_unnamed_400;
			static float2 fragment_unnamed_403;
			static float3 fragment_unnamed_438;
			static bool fragment_unnamed_449;
			static float2 fragment_unnamed_465;
			static bool2 fragment_unnamed_556;
			static bool fragment_unnamed_561;
			static int fragment_unnamed_567;
			static int fragment_unnamed_581;
			static int fragment_unnamed_784;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.x;
				fragment_unnamed_9.y = fragment_input_0.y;
				float4 fragment_unnamed_22 = fragment_unnamed_9;
				float2 fragment_unnamed_28 = clamp(fragment_unnamed_22.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_9.x = fragment_unnamed_28.x;
				fragment_unnamed_9.y = fragment_unnamed_28.y;
				float4 fragment_unnamed_33 = fragment_unnamed_9;
				float2 fragment_unnamed_39 = fragment_unnamed_33.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_9.x = fragment_unnamed_39.x;
				fragment_unnamed_9.y = fragment_unnamed_39.y;
				fragment_unnamed_44 = _CameraDepthNormalsTexture.Sample(sampler_CameraDepthNormalsTexture, fragment_unnamed_9.xy);
				float4 fragment_unnamed_54 = fragment_unnamed_44;
				float3 fragment_unnamed_61 = (fragment_unnamed_54.xyz * float3(3.55539989471435546875f, 3.55539989471435546875f, 0.0f)) + float3(-1.777699947357177734375f, -1.777699947357177734375f, 1.0f);
				fragment_unnamed_44.x = fragment_unnamed_61.x;
				fragment_unnamed_44.y = fragment_unnamed_61.y;
				fragment_unnamed_44.z = fragment_unnamed_61.z;
				fragment_unnamed_70.x = dot(fragment_unnamed_44.xyz, fragment_unnamed_44.xyz);
				fragment_unnamed_70.x = 2.0f / fragment_unnamed_70.x;
				float2 fragment_unnamed_88 = fragment_unnamed_44.xy * fragment_unnamed_70.xx;
				fragment_unnamed_83.x = fragment_unnamed_88.x;
				fragment_unnamed_83.y = fragment_unnamed_88.y;
				fragment_unnamed_83.z = fragment_unnamed_70.x + (-1.0f);
				float3 fragment_unnamed_101 = fragment_unnamed_83 * float3(1.0f, 1.0f, -1.0f);
				fragment_unnamed_98.x = fragment_unnamed_101.x;
				fragment_unnamed_98.y = fragment_unnamed_101.y;
				fragment_unnamed_98.z = fragment_unnamed_101.z;
				fragment_unnamed_9 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_9.xy, 0.0f);
				fragment_unnamed_113 = (-unity_OrthoParams.w) + 1.0f;
				fragment_unnamed_9.x *= _ZBufferParams.x;
				fragment_unnamed_70.x = ((-unity_OrthoParams.w) * fragment_unnamed_9.x) + 1.0f;
				fragment_unnamed_9.x = (fragment_unnamed_113 * fragment_unnamed_9.x) + _ZBufferParams.y;
				fragment_unnamed_9.x = fragment_unnamed_70.x / fragment_unnamed_9.x;
				fragment_unnamed_153 = bool4(fragment_input_0.xyxy.x < 0.0f.xxxx.x, fragment_input_0.xyxy.y < 0.0f.xxxx.y, fragment_input_0.xyxy.z < 0.0f.xxxx.z, fragment_input_0.xyxy.w < 0.0f.xxxx.w).xy;
				fragment_unnamed_163.x = int((uint(fragment_unnamed_153.y) * 4294967295u) | (uint(fragment_unnamed_153.x) * 4294967295u));
				fragment_unnamed_178 = bool4(float4(1.0f, 1.0f, 0.0f, 0.0f).x < fragment_input_0.xyxx.x, float4(1.0f, 1.0f, 0.0f, 0.0f).y < fragment_input_0.xyxx.y, float4(1.0f, 1.0f, 0.0f, 0.0f).z < fragment_input_0.xyxx.z, float4(1.0f, 1.0f, 0.0f, 0.0f).w < fragment_input_0.xyxx.w).xy;
				fragment_unnamed_163.y = int((uint(fragment_unnamed_178.y) * 4294967295u) | (uint(fragment_unnamed_178.x) * 4294967295u));
				fragment_unnamed_163 = int2(uint2(fragment_unnamed_163) & uint2(1u, 1u));
				fragment_unnamed_163.x = fragment_unnamed_163.y + fragment_unnamed_163.x;
				fragment_unnamed_70.x = float(fragment_unnamed_163.x);
				fragment_unnamed_211 = 9.9999997473787516355514526367188e-06f >= fragment_unnamed_9.x;
				fragment_unnamed_216 = float(fragment_unnamed_211);
				fragment_unnamed_70.x = fragment_unnamed_216 + fragment_unnamed_70.x;
				fragment_unnamed_70.x *= 100000000.0f;
				fragment_unnamed_229.z = (fragment_unnamed_9.x * _ProjectionParams.z) + fragment_unnamed_70.x;
				float2 fragment_unnamed_244 = (fragment_input_0 * 2.0f.xx) + (-1.0f).xx;
				fragment_unnamed_9.x = fragment_unnamed_244.x;
				fragment_unnamed_9.z = fragment_unnamed_244.y;
				float4 fragment_unnamed_249 = fragment_unnamed_9;
				float2 fragment_unnamed_260 = fragment_unnamed_249.xz + (-unity_CameraProjection__array[2].xy);
				fragment_unnamed_9.x = fragment_unnamed_260.x;
				fragment_unnamed_9.z = fragment_unnamed_260.y;
				fragment_unnamed_265.x = unity_CameraProjection__array[0].x;
				fragment_unnamed_265.y = unity_CameraProjection__array[1].y;
				float4 fragment_unnamed_274 = fragment_unnamed_9;
				float2 fragment_unnamed_277 = fragment_unnamed_274.xz / fragment_unnamed_265;
				fragment_unnamed_9.x = fragment_unnamed_277.x;
				fragment_unnamed_9.z = fragment_unnamed_277.y;
				fragment_unnamed_216 = (-fragment_unnamed_229.z) + 1.0f;
				fragment_unnamed_216 = (unity_OrthoParams.w * fragment_unnamed_216) + fragment_unnamed_229.z;
				float2 fragment_unnamed_297 = fragment_unnamed_216.xx * fragment_unnamed_9.xz;
				fragment_unnamed_229.x = fragment_unnamed_297.x;
				fragment_unnamed_229.y = fragment_unnamed_297.y;
				fragment_unnamed_302 = int(_AOParams.w);
				fragment_unnamed_70 = fragment_input_0 * _AOParams.zz;
				fragment_unnamed_70 *= _ScreenParams.xy;
				fragment_unnamed_70 = floor(fragment_unnamed_70);
				fragment_unnamed_70.x = dot(float2(0.067110560834407806396484375f, 0.005837149918079376220703125f), fragment_unnamed_70);
				fragment_unnamed_70.x = frac(fragment_unnamed_70.x);
				fragment_unnamed_70.x *= 52.98291778564453125f;
				fragment_unnamed_70.x = frac(fragment_unnamed_70.x);
				fragment_unnamed_337.x = 12.98980045318603515625f;
				fragment_unnamed_216 = 0.0f;
				float3 fragment_unnamed_454;
				for (int fragment_unnamed_341 = 0; fragment_unnamed_341 < fragment_unnamed_302; fragment_unnamed_341++)
				{
					fragment_unnamed_350 = float(fragment_unnamed_341);
					fragment_unnamed_337.y = (fragment_input_0.x * 1.0000000133514319600180897396058e-10f) + fragment_unnamed_350;
					fragment_unnamed_361 = fragment_unnamed_337.y * 78.233001708984375f;
					fragment_unnamed_361 = sin(fragment_unnamed_361);
					fragment_unnamed_361 *= 43758.546875f;
					fragment_unnamed_361 = frac(fragment_unnamed_361);
					fragment_unnamed_361 = fragment_unnamed_70.x + fragment_unnamed_361;
					fragment_unnamed_361 = frac(fragment_unnamed_361);
					fragment_unnamed_379.z = (fragment_unnamed_361 * 2.0f) + (-1.0f);
					fragment_unnamed_361 = dot(fragment_unnamed_337, float2(1.0f, 78.233001708984375f));
					fragment_unnamed_361 = sin(fragment_unnamed_361);
					fragment_unnamed_361 *= 43758.546875f;
					fragment_unnamed_361 = frac(fragment_unnamed_361);
					fragment_unnamed_361 = fragment_unnamed_70.x + fragment_unnamed_361;
					fragment_unnamed_361 *= 6.283185482025146484375f;
					fragment_unnamed_400 = sin(fragment_unnamed_361);
					fragment_unnamed_403.x = cos(fragment_unnamed_361);
					fragment_unnamed_361 = ((-fragment_unnamed_379.z) * fragment_unnamed_379.z) + 1.0f;
					fragment_unnamed_361 = sqrt(fragment_unnamed_361);
					fragment_unnamed_403.y = fragment_unnamed_400;
					float2 fragment_unnamed_421 = fragment_unnamed_361.xx * fragment_unnamed_403;
					fragment_unnamed_379.x = fragment_unnamed_421.x;
					fragment_unnamed_379.y = fragment_unnamed_421.y;
					fragment_unnamed_350 += 1.0f;
					fragment_unnamed_350 /= _AOParams.w;
					fragment_unnamed_350 = sqrt(fragment_unnamed_350);
					fragment_unnamed_350 *= _AOParams.y;
					fragment_unnamed_438 = fragment_unnamed_350.xxx * fragment_unnamed_379.xyz;
					fragment_unnamed_350 = dot(-fragment_unnamed_98.xyz, fragment_unnamed_438);
					fragment_unnamed_449 = fragment_unnamed_350 >= 0.0f;
					if (fragment_unnamed_449)
					{
						fragment_unnamed_454 = -fragment_unnamed_438;
					}
					else
					{
						fragment_unnamed_454 = fragment_unnamed_438;
					}
					fragment_unnamed_438 = fragment_unnamed_454;
					fragment_unnamed_438 = fragment_unnamed_229 + fragment_unnamed_438;
					fragment_unnamed_465 = fragment_unnamed_438.yy * unity_CameraProjection__array[1].xy;
					fragment_unnamed_465 = (unity_CameraProjection__array[0].xy * fragment_unnamed_438.xx) + fragment_unnamed_465;
					fragment_unnamed_465 = (unity_CameraProjection__array[2].xy * fragment_unnamed_438.zz) + fragment_unnamed_465;
					fragment_unnamed_350 = (-fragment_unnamed_438.z) + 1.0f;
					fragment_unnamed_350 = (unity_OrthoParams.w * fragment_unnamed_350) + fragment_unnamed_438.z;
					fragment_unnamed_465 /= fragment_unnamed_350.xx;
					fragment_unnamed_465 += 1.0f.xx;
					float2 fragment_unnamed_509 = fragment_unnamed_465 * 0.5f.xx;
					fragment_unnamed_438.x = fragment_unnamed_509.x;
					fragment_unnamed_438.y = fragment_unnamed_509.y;
					float3 fragment_unnamed_514 = fragment_unnamed_438;
					float2 fragment_unnamed_518 = clamp(fragment_unnamed_514.xy, 0.0f.xx, 1.0f.xx);
					fragment_unnamed_438.x = fragment_unnamed_518.x;
					fragment_unnamed_438.y = fragment_unnamed_518.y;
					float3 fragment_unnamed_523 = fragment_unnamed_438;
					float2 fragment_unnamed_527 = fragment_unnamed_523.xy * _RenderViewportScaleFactor.xx;
					fragment_unnamed_438.x = fragment_unnamed_527.x;
					fragment_unnamed_438.y = fragment_unnamed_527.y;
					fragment_unnamed_379 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_438.xy, 0.0f);
					fragment_unnamed_350 = fragment_unnamed_379.x * _ZBufferParams.x;
					fragment_unnamed_361 = ((-unity_OrthoParams.w) * fragment_unnamed_350) + 1.0f;
					fragment_unnamed_350 = (fragment_unnamed_113 * fragment_unnamed_350) + _ZBufferParams.y;
					fragment_unnamed_350 = fragment_unnamed_361 / fragment_unnamed_350;
					fragment_unnamed_556 = bool4(fragment_unnamed_465.xyxx.x < 0.0f.xxxx.x, fragment_unnamed_465.xyxx.y < 0.0f.xxxx.y, fragment_unnamed_465.xyxx.z < 0.0f.xxxx.z, fragment_unnamed_465.xyxx.w < 0.0f.xxxx.w).xy;
					fragment_unnamed_561 = fragment_unnamed_556.y || fragment_unnamed_556.x;
					fragment_unnamed_567 = int(fragment_unnamed_561);
					fragment_unnamed_556 = bool4(float4(2.0f, 2.0f, 0.0f, 0.0f).x < fragment_unnamed_465.xyxx.x, float4(2.0f, 2.0f, 0.0f, 0.0f).y < fragment_unnamed_465.xyxx.y, float4(2.0f, 2.0f, 0.0f, 0.0f).z < fragment_unnamed_465.xyxx.z, float4(2.0f, 2.0f, 0.0f, 0.0f).w < fragment_unnamed_465.xyxx.w).xy;
					fragment_unnamed_556.x = fragment_unnamed_556.y || fragment_unnamed_556.x;
					fragment_unnamed_581 = int(fragment_unnamed_556.x);
					fragment_unnamed_567 += fragment_unnamed_581;
					fragment_unnamed_361 = float(fragment_unnamed_567);
					fragment_unnamed_556.x = 9.9999997473787516355514526367188e-06f >= fragment_unnamed_350;
					fragment_unnamed_438.x = float(fragment_unnamed_556.x);
					fragment_unnamed_361 += fragment_unnamed_438.x;
					fragment_unnamed_361 *= 100000000.0f;
					fragment_unnamed_379.z = (fragment_unnamed_350 * _ProjectionParams.z) + fragment_unnamed_361;
					fragment_unnamed_465 += (-unity_CameraProjection__array[2].xy);
					fragment_unnamed_465 += (-1.0f).xx;
					fragment_unnamed_465 /= fragment_unnamed_265;
					fragment_unnamed_350 = (-fragment_unnamed_379.z) + 1.0f;
					fragment_unnamed_350 = (unity_OrthoParams.w * fragment_unnamed_350) + fragment_unnamed_379.z;
					float2 fragment_unnamed_635 = fragment_unnamed_350.xx * fragment_unnamed_465;
					fragment_unnamed_379.x = fragment_unnamed_635.x;
					fragment_unnamed_379.y = fragment_unnamed_635.y;
					fragment_unnamed_438 = (-fragment_unnamed_229) + fragment_unnamed_379.xyz;
					fragment_unnamed_350 = dot(fragment_unnamed_438, fragment_unnamed_98.xyz);
					fragment_unnamed_350 = ((-fragment_unnamed_229.z) * 0.00200000009499490261077880859375f) + fragment_unnamed_350;
					fragment_unnamed_350 = max(fragment_unnamed_350, 0.0f);
					fragment_unnamed_361 = dot(fragment_unnamed_438, fragment_unnamed_438);
					fragment_unnamed_361 += 9.9999997473787516355514526367188e-05f;
					fragment_unnamed_350 /= fragment_unnamed_361;
					fragment_unnamed_216 += fragment_unnamed_350;
				}
				fragment_unnamed_9.x = fragment_unnamed_216 * _AOParams.y;
				fragment_unnamed_9.x *= _AOParams.x;
				fragment_unnamed_9.x /= _AOParams.w;
				fragment_unnamed_9.x = max(abs(fragment_unnamed_9.x), 1.1920928955078125e-07f);
				fragment_unnamed_9.x = log2(fragment_unnamed_9.x);
				fragment_unnamed_9.x *= 0.60000002384185791015625f;
				fragment_unnamed_9.x = exp2(fragment_unnamed_9.x);
				fragment_unnamed_98 = _CameraDepthTexture.Sample(sampler_CameraDepthTexture, fragment_input_1);
				fragment_unnamed_70.x = fragment_unnamed_98.x * _ZBufferParams.x;
				fragment_unnamed_216 = ((-unity_OrthoParams.w) * fragment_unnamed_70.x) + 1.0f;
				fragment_unnamed_113 = (fragment_unnamed_113 * fragment_unnamed_70.x) + _ZBufferParams.y;
				fragment_unnamed_113 = fragment_unnamed_216 / fragment_unnamed_113;
				fragment_unnamed_113 = (fragment_unnamed_113 * _ProjectionParams.z) + (-_ProjectionParams.y);
				fragment_unnamed_113 = (-fragment_unnamed_113) + _FogParams.z;
				fragment_unnamed_70.x = (-_FogParams.y) + _FogParams.z;
				fragment_unnamed_113 /= fragment_unnamed_70.x;
				fragment_unnamed_113 = clamp(fragment_unnamed_113, 0.0f, 1.0f);
				fragment_output_0.x = fragment_unnamed_113 * fragment_unnamed_9.x;
				float3 fragment_unnamed_776 = (fragment_unnamed_83 * float3(0.5f, 0.5f, -0.5f)) + 0.5f.xxx;
				fragment_output_0.y = fragment_unnamed_776.x;
				fragment_output_0.z = fragment_unnamed_776.y;
				fragment_output_0.w = fragment_unnamed_776.z;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				unity_CameraProjection__array[0] = float4(unity_CameraProjection[0][0], unity_CameraProjection[1][0], unity_CameraProjection[2][0], unity_CameraProjection[3][0]);
				unity_CameraProjection__array[1] = float4(unity_CameraProjection[0][1], unity_CameraProjection[1][1], unity_CameraProjection[2][1], unity_CameraProjection[3][1]);
				unity_CameraProjection__array[2] = float4(unity_CameraProjection[0][2], unity_CameraProjection[1][2], unity_CameraProjection[2][2], unity_CameraProjection[3][2]);
				unity_CameraProjection__array[3] = float4(unity_CameraProjection[0][3], unity_CameraProjection[1][3], unity_CameraProjection[2][3], unity_CameraProjection[3][3]);

				fragment_input_0 = stage_input.fragment_input_0;
				fragment_input_1 = stage_input.fragment_input_1;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				return stage_output;
			}

			#endif // defined(APPLY_FORWARD_FOG) && defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(APPLY_FORWARD_FOG) && defined(FOG_EXP) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)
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


			float _RenderViewportScaleFactor;
			float4 unity_OrthoParams;
			float4 _ZBufferParams;
			float4 _ProjectionParams;
			float4x4 unity_CameraProjection; // hlslcc_mtx4x4unity_CameraProjection
			float4 _AOParams;
			float4 _ScreenParams;
			float3 _FogParams;

			static float4 unity_CameraProjection__array[4];
			Texture2D<float4> _CameraDepthNormalsTexture;
			SamplerState sampler_CameraDepthNormalsTexture;
			Texture2D<float4> _CameraDepthTexture;
			SamplerState sampler_CameraDepthTexture;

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
			static float4 fragment_unnamed_44;
			static float2 fragment_unnamed_70;
			static float3 fragment_unnamed_83;
			static float4 fragment_unnamed_98;
			static float fragment_unnamed_113;
			static bool2 fragment_unnamed_153;
			static int2 fragment_unnamed_163;
			static bool2 fragment_unnamed_178;
			static bool fragment_unnamed_211;
			static float fragment_unnamed_216;
			static float3 fragment_unnamed_229;
			static float2 fragment_unnamed_265;
			static int fragment_unnamed_302;
			static float2 fragment_unnamed_337;
			static float fragment_unnamed_350;
			static float fragment_unnamed_361;
			static float4 fragment_unnamed_379;
			static float fragment_unnamed_400;
			static float2 fragment_unnamed_403;
			static float3 fragment_unnamed_438;
			static bool fragment_unnamed_449;
			static float2 fragment_unnamed_465;
			static bool2 fragment_unnamed_556;
			static bool fragment_unnamed_561;
			static int fragment_unnamed_567;
			static int fragment_unnamed_581;
			static int fragment_unnamed_775;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.x;
				fragment_unnamed_9.y = fragment_input_0.y;
				float4 fragment_unnamed_22 = fragment_unnamed_9;
				float2 fragment_unnamed_28 = clamp(fragment_unnamed_22.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_9.x = fragment_unnamed_28.x;
				fragment_unnamed_9.y = fragment_unnamed_28.y;
				float4 fragment_unnamed_33 = fragment_unnamed_9;
				float2 fragment_unnamed_39 = fragment_unnamed_33.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_9.x = fragment_unnamed_39.x;
				fragment_unnamed_9.y = fragment_unnamed_39.y;
				fragment_unnamed_44 = _CameraDepthNormalsTexture.Sample(sampler_CameraDepthNormalsTexture, fragment_unnamed_9.xy);
				float4 fragment_unnamed_54 = fragment_unnamed_44;
				float3 fragment_unnamed_61 = (fragment_unnamed_54.xyz * float3(3.55539989471435546875f, 3.55539989471435546875f, 0.0f)) + float3(-1.777699947357177734375f, -1.777699947357177734375f, 1.0f);
				fragment_unnamed_44.x = fragment_unnamed_61.x;
				fragment_unnamed_44.y = fragment_unnamed_61.y;
				fragment_unnamed_44.z = fragment_unnamed_61.z;
				fragment_unnamed_70.x = dot(fragment_unnamed_44.xyz, fragment_unnamed_44.xyz);
				fragment_unnamed_70.x = 2.0f / fragment_unnamed_70.x;
				float2 fragment_unnamed_88 = fragment_unnamed_44.xy * fragment_unnamed_70.xx;
				fragment_unnamed_83.x = fragment_unnamed_88.x;
				fragment_unnamed_83.y = fragment_unnamed_88.y;
				fragment_unnamed_83.z = fragment_unnamed_70.x + (-1.0f);
				float3 fragment_unnamed_101 = fragment_unnamed_83 * float3(1.0f, 1.0f, -1.0f);
				fragment_unnamed_98.x = fragment_unnamed_101.x;
				fragment_unnamed_98.y = fragment_unnamed_101.y;
				fragment_unnamed_98.z = fragment_unnamed_101.z;
				fragment_unnamed_9 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_9.xy, 0.0f);
				fragment_unnamed_113 = (-unity_OrthoParams.w) + 1.0f;
				fragment_unnamed_9.x *= _ZBufferParams.x;
				fragment_unnamed_70.x = ((-unity_OrthoParams.w) * fragment_unnamed_9.x) + 1.0f;
				fragment_unnamed_9.x = (fragment_unnamed_113 * fragment_unnamed_9.x) + _ZBufferParams.y;
				fragment_unnamed_9.x = fragment_unnamed_70.x / fragment_unnamed_9.x;
				fragment_unnamed_153 = bool4(fragment_input_0.xyxy.x < 0.0f.xxxx.x, fragment_input_0.xyxy.y < 0.0f.xxxx.y, fragment_input_0.xyxy.z < 0.0f.xxxx.z, fragment_input_0.xyxy.w < 0.0f.xxxx.w).xy;
				fragment_unnamed_163.x = int((uint(fragment_unnamed_153.y) * 4294967295u) | (uint(fragment_unnamed_153.x) * 4294967295u));
				fragment_unnamed_178 = bool4(float4(1.0f, 1.0f, 0.0f, 0.0f).x < fragment_input_0.xyxx.x, float4(1.0f, 1.0f, 0.0f, 0.0f).y < fragment_input_0.xyxx.y, float4(1.0f, 1.0f, 0.0f, 0.0f).z < fragment_input_0.xyxx.z, float4(1.0f, 1.0f, 0.0f, 0.0f).w < fragment_input_0.xyxx.w).xy;
				fragment_unnamed_163.y = int((uint(fragment_unnamed_178.y) * 4294967295u) | (uint(fragment_unnamed_178.x) * 4294967295u));
				fragment_unnamed_163 = int2(uint2(fragment_unnamed_163) & uint2(1u, 1u));
				fragment_unnamed_163.x = fragment_unnamed_163.y + fragment_unnamed_163.x;
				fragment_unnamed_70.x = float(fragment_unnamed_163.x);
				fragment_unnamed_211 = 9.9999997473787516355514526367188e-06f >= fragment_unnamed_9.x;
				fragment_unnamed_216 = float(fragment_unnamed_211);
				fragment_unnamed_70.x = fragment_unnamed_216 + fragment_unnamed_70.x;
				fragment_unnamed_70.x *= 100000000.0f;
				fragment_unnamed_229.z = (fragment_unnamed_9.x * _ProjectionParams.z) + fragment_unnamed_70.x;
				float2 fragment_unnamed_244 = (fragment_input_0 * 2.0f.xx) + (-1.0f).xx;
				fragment_unnamed_9.x = fragment_unnamed_244.x;
				fragment_unnamed_9.z = fragment_unnamed_244.y;
				float4 fragment_unnamed_249 = fragment_unnamed_9;
				float2 fragment_unnamed_260 = fragment_unnamed_249.xz + (-unity_CameraProjection__array[2].xy);
				fragment_unnamed_9.x = fragment_unnamed_260.x;
				fragment_unnamed_9.z = fragment_unnamed_260.y;
				fragment_unnamed_265.x = unity_CameraProjection__array[0].x;
				fragment_unnamed_265.y = unity_CameraProjection__array[1].y;
				float4 fragment_unnamed_274 = fragment_unnamed_9;
				float2 fragment_unnamed_277 = fragment_unnamed_274.xz / fragment_unnamed_265;
				fragment_unnamed_9.x = fragment_unnamed_277.x;
				fragment_unnamed_9.z = fragment_unnamed_277.y;
				fragment_unnamed_216 = (-fragment_unnamed_229.z) + 1.0f;
				fragment_unnamed_216 = (unity_OrthoParams.w * fragment_unnamed_216) + fragment_unnamed_229.z;
				float2 fragment_unnamed_297 = fragment_unnamed_216.xx * fragment_unnamed_9.xz;
				fragment_unnamed_229.x = fragment_unnamed_297.x;
				fragment_unnamed_229.y = fragment_unnamed_297.y;
				fragment_unnamed_302 = int(_AOParams.w);
				fragment_unnamed_70 = fragment_input_0 * _AOParams.zz;
				fragment_unnamed_70 *= _ScreenParams.xy;
				fragment_unnamed_70 = floor(fragment_unnamed_70);
				fragment_unnamed_70.x = dot(float2(0.067110560834407806396484375f, 0.005837149918079376220703125f), fragment_unnamed_70);
				fragment_unnamed_70.x = frac(fragment_unnamed_70.x);
				fragment_unnamed_70.x *= 52.98291778564453125f;
				fragment_unnamed_70.x = frac(fragment_unnamed_70.x);
				fragment_unnamed_337.x = 12.98980045318603515625f;
				fragment_unnamed_216 = 0.0f;
				float3 fragment_unnamed_454;
				for (int fragment_unnamed_341 = 0; fragment_unnamed_341 < fragment_unnamed_302; fragment_unnamed_341++)
				{
					fragment_unnamed_350 = float(fragment_unnamed_341);
					fragment_unnamed_337.y = (fragment_input_0.x * 1.0000000133514319600180897396058e-10f) + fragment_unnamed_350;
					fragment_unnamed_361 = fragment_unnamed_337.y * 78.233001708984375f;
					fragment_unnamed_361 = sin(fragment_unnamed_361);
					fragment_unnamed_361 *= 43758.546875f;
					fragment_unnamed_361 = frac(fragment_unnamed_361);
					fragment_unnamed_361 = fragment_unnamed_70.x + fragment_unnamed_361;
					fragment_unnamed_361 = frac(fragment_unnamed_361);
					fragment_unnamed_379.z = (fragment_unnamed_361 * 2.0f) + (-1.0f);
					fragment_unnamed_361 = dot(fragment_unnamed_337, float2(1.0f, 78.233001708984375f));
					fragment_unnamed_361 = sin(fragment_unnamed_361);
					fragment_unnamed_361 *= 43758.546875f;
					fragment_unnamed_361 = frac(fragment_unnamed_361);
					fragment_unnamed_361 = fragment_unnamed_70.x + fragment_unnamed_361;
					fragment_unnamed_361 *= 6.283185482025146484375f;
					fragment_unnamed_400 = sin(fragment_unnamed_361);
					fragment_unnamed_403.x = cos(fragment_unnamed_361);
					fragment_unnamed_361 = ((-fragment_unnamed_379.z) * fragment_unnamed_379.z) + 1.0f;
					fragment_unnamed_361 = sqrt(fragment_unnamed_361);
					fragment_unnamed_403.y = fragment_unnamed_400;
					float2 fragment_unnamed_421 = fragment_unnamed_361.xx * fragment_unnamed_403;
					fragment_unnamed_379.x = fragment_unnamed_421.x;
					fragment_unnamed_379.y = fragment_unnamed_421.y;
					fragment_unnamed_350 += 1.0f;
					fragment_unnamed_350 /= _AOParams.w;
					fragment_unnamed_350 = sqrt(fragment_unnamed_350);
					fragment_unnamed_350 *= _AOParams.y;
					fragment_unnamed_438 = fragment_unnamed_350.xxx * fragment_unnamed_379.xyz;
					fragment_unnamed_350 = dot(-fragment_unnamed_98.xyz, fragment_unnamed_438);
					fragment_unnamed_449 = fragment_unnamed_350 >= 0.0f;
					if (fragment_unnamed_449)
					{
						fragment_unnamed_454 = -fragment_unnamed_438;
					}
					else
					{
						fragment_unnamed_454 = fragment_unnamed_438;
					}
					fragment_unnamed_438 = fragment_unnamed_454;
					fragment_unnamed_438 = fragment_unnamed_229 + fragment_unnamed_438;
					fragment_unnamed_465 = fragment_unnamed_438.yy * unity_CameraProjection__array[1].xy;
					fragment_unnamed_465 = (unity_CameraProjection__array[0].xy * fragment_unnamed_438.xx) + fragment_unnamed_465;
					fragment_unnamed_465 = (unity_CameraProjection__array[2].xy * fragment_unnamed_438.zz) + fragment_unnamed_465;
					fragment_unnamed_350 = (-fragment_unnamed_438.z) + 1.0f;
					fragment_unnamed_350 = (unity_OrthoParams.w * fragment_unnamed_350) + fragment_unnamed_438.z;
					fragment_unnamed_465 /= fragment_unnamed_350.xx;
					fragment_unnamed_465 += 1.0f.xx;
					float2 fragment_unnamed_509 = fragment_unnamed_465 * 0.5f.xx;
					fragment_unnamed_438.x = fragment_unnamed_509.x;
					fragment_unnamed_438.y = fragment_unnamed_509.y;
					float3 fragment_unnamed_514 = fragment_unnamed_438;
					float2 fragment_unnamed_518 = clamp(fragment_unnamed_514.xy, 0.0f.xx, 1.0f.xx);
					fragment_unnamed_438.x = fragment_unnamed_518.x;
					fragment_unnamed_438.y = fragment_unnamed_518.y;
					float3 fragment_unnamed_523 = fragment_unnamed_438;
					float2 fragment_unnamed_527 = fragment_unnamed_523.xy * _RenderViewportScaleFactor.xx;
					fragment_unnamed_438.x = fragment_unnamed_527.x;
					fragment_unnamed_438.y = fragment_unnamed_527.y;
					fragment_unnamed_379 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_438.xy, 0.0f);
					fragment_unnamed_350 = fragment_unnamed_379.x * _ZBufferParams.x;
					fragment_unnamed_361 = ((-unity_OrthoParams.w) * fragment_unnamed_350) + 1.0f;
					fragment_unnamed_350 = (fragment_unnamed_113 * fragment_unnamed_350) + _ZBufferParams.y;
					fragment_unnamed_350 = fragment_unnamed_361 / fragment_unnamed_350;
					fragment_unnamed_556 = bool4(fragment_unnamed_465.xyxx.x < 0.0f.xxxx.x, fragment_unnamed_465.xyxx.y < 0.0f.xxxx.y, fragment_unnamed_465.xyxx.z < 0.0f.xxxx.z, fragment_unnamed_465.xyxx.w < 0.0f.xxxx.w).xy;
					fragment_unnamed_561 = fragment_unnamed_556.y || fragment_unnamed_556.x;
					fragment_unnamed_567 = int(fragment_unnamed_561);
					fragment_unnamed_556 = bool4(float4(2.0f, 2.0f, 0.0f, 0.0f).x < fragment_unnamed_465.xyxx.x, float4(2.0f, 2.0f, 0.0f, 0.0f).y < fragment_unnamed_465.xyxx.y, float4(2.0f, 2.0f, 0.0f, 0.0f).z < fragment_unnamed_465.xyxx.z, float4(2.0f, 2.0f, 0.0f, 0.0f).w < fragment_unnamed_465.xyxx.w).xy;
					fragment_unnamed_556.x = fragment_unnamed_556.y || fragment_unnamed_556.x;
					fragment_unnamed_581 = int(fragment_unnamed_556.x);
					fragment_unnamed_567 += fragment_unnamed_581;
					fragment_unnamed_361 = float(fragment_unnamed_567);
					fragment_unnamed_556.x = 9.9999997473787516355514526367188e-06f >= fragment_unnamed_350;
					fragment_unnamed_438.x = float(fragment_unnamed_556.x);
					fragment_unnamed_361 += fragment_unnamed_438.x;
					fragment_unnamed_361 *= 100000000.0f;
					fragment_unnamed_379.z = (fragment_unnamed_350 * _ProjectionParams.z) + fragment_unnamed_361;
					fragment_unnamed_465 += (-unity_CameraProjection__array[2].xy);
					fragment_unnamed_465 += (-1.0f).xx;
					fragment_unnamed_465 /= fragment_unnamed_265;
					fragment_unnamed_350 = (-fragment_unnamed_379.z) + 1.0f;
					fragment_unnamed_350 = (unity_OrthoParams.w * fragment_unnamed_350) + fragment_unnamed_379.z;
					float2 fragment_unnamed_635 = fragment_unnamed_350.xx * fragment_unnamed_465;
					fragment_unnamed_379.x = fragment_unnamed_635.x;
					fragment_unnamed_379.y = fragment_unnamed_635.y;
					fragment_unnamed_438 = (-fragment_unnamed_229) + fragment_unnamed_379.xyz;
					fragment_unnamed_350 = dot(fragment_unnamed_438, fragment_unnamed_98.xyz);
					fragment_unnamed_350 = ((-fragment_unnamed_229.z) * 0.00200000009499490261077880859375f) + fragment_unnamed_350;
					fragment_unnamed_350 = max(fragment_unnamed_350, 0.0f);
					fragment_unnamed_361 = dot(fragment_unnamed_438, fragment_unnamed_438);
					fragment_unnamed_361 += 9.9999997473787516355514526367188e-05f;
					fragment_unnamed_350 /= fragment_unnamed_361;
					fragment_unnamed_216 += fragment_unnamed_350;
				}
				fragment_unnamed_9.x = fragment_unnamed_216 * _AOParams.y;
				fragment_unnamed_9.x *= _AOParams.x;
				fragment_unnamed_9.x /= _AOParams.w;
				fragment_unnamed_9.x = max(abs(fragment_unnamed_9.x), 1.1920928955078125e-07f);
				fragment_unnamed_9.x = log2(fragment_unnamed_9.x);
				fragment_unnamed_9.x *= 0.60000002384185791015625f;
				fragment_unnamed_9.x = exp2(fragment_unnamed_9.x);
				fragment_unnamed_98 = _CameraDepthTexture.Sample(sampler_CameraDepthTexture, fragment_input_1);
				fragment_unnamed_70.x = fragment_unnamed_98.x * _ZBufferParams.x;
				fragment_unnamed_216 = ((-unity_OrthoParams.w) * fragment_unnamed_70.x) + 1.0f;
				fragment_unnamed_113 = (fragment_unnamed_113 * fragment_unnamed_70.x) + _ZBufferParams.y;
				fragment_unnamed_113 = fragment_unnamed_216 / fragment_unnamed_113;
				fragment_unnamed_113 = (fragment_unnamed_113 * _ProjectionParams.z) + (-_ProjectionParams.y);
				fragment_unnamed_113 *= (-_FogParams.x);
				fragment_unnamed_113 = exp2(fragment_unnamed_113);
				fragment_unnamed_113 = min(fragment_unnamed_113, 1.0f);
				fragment_output_0.x = fragment_unnamed_113 * fragment_unnamed_9.x;
				float3 fragment_unnamed_767 = (fragment_unnamed_83 * float3(0.5f, 0.5f, -0.5f)) + 0.5f.xxx;
				fragment_output_0.y = fragment_unnamed_767.x;
				fragment_output_0.z = fragment_unnamed_767.y;
				fragment_output_0.w = fragment_unnamed_767.z;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				unity_CameraProjection__array[0] = float4(unity_CameraProjection[0][0], unity_CameraProjection[1][0], unity_CameraProjection[2][0], unity_CameraProjection[3][0]);
				unity_CameraProjection__array[1] = float4(unity_CameraProjection[0][1], unity_CameraProjection[1][1], unity_CameraProjection[2][1], unity_CameraProjection[3][1]);
				unity_CameraProjection__array[2] = float4(unity_CameraProjection[0][2], unity_CameraProjection[1][2], unity_CameraProjection[2][2], unity_CameraProjection[3][2]);
				unity_CameraProjection__array[3] = float4(unity_CameraProjection[0][3], unity_CameraProjection[1][3], unity_CameraProjection[2][3], unity_CameraProjection[3][3]);

				fragment_input_0 = stage_input.fragment_input_0;
				fragment_input_1 = stage_input.fragment_input_1;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				return stage_output;
			}

			#endif // defined(APPLY_FORWARD_FOG) && defined(FOG_EXP) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)


			#if defined(APPLY_FORWARD_FOG) && defined(FOG_EXP2) && !defined(FOG_LINEAR) && !defined(FOG_EXP)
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


			float _RenderViewportScaleFactor;
			float4 unity_OrthoParams;
			float4 _ZBufferParams;
			float4 _ProjectionParams;
			float4x4 unity_CameraProjection; // hlslcc_mtx4x4unity_CameraProjection
			float4 _AOParams;
			float4 _ScreenParams;
			float3 _FogParams;

			static float4 unity_CameraProjection__array[4];
			Texture2D<float4> _CameraDepthNormalsTexture;
			SamplerState sampler_CameraDepthNormalsTexture;
			Texture2D<float4> _CameraDepthTexture;
			SamplerState sampler_CameraDepthTexture;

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
			static float4 fragment_unnamed_44;
			static float2 fragment_unnamed_70;
			static float3 fragment_unnamed_83;
			static float4 fragment_unnamed_98;
			static float fragment_unnamed_113;
			static bool2 fragment_unnamed_153;
			static int2 fragment_unnamed_163;
			static bool2 fragment_unnamed_178;
			static bool fragment_unnamed_211;
			static float fragment_unnamed_216;
			static float3 fragment_unnamed_229;
			static float2 fragment_unnamed_265;
			static int fragment_unnamed_302;
			static float2 fragment_unnamed_337;
			static float fragment_unnamed_350;
			static float fragment_unnamed_361;
			static float4 fragment_unnamed_379;
			static float fragment_unnamed_400;
			static float2 fragment_unnamed_403;
			static float3 fragment_unnamed_438;
			static bool fragment_unnamed_449;
			static float2 fragment_unnamed_465;
			static bool2 fragment_unnamed_556;
			static bool fragment_unnamed_561;
			static int fragment_unnamed_567;
			static int fragment_unnamed_581;
			static int fragment_unnamed_776;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.x;
				fragment_unnamed_9.y = fragment_input_0.y;
				float4 fragment_unnamed_22 = fragment_unnamed_9;
				float2 fragment_unnamed_28 = clamp(fragment_unnamed_22.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_9.x = fragment_unnamed_28.x;
				fragment_unnamed_9.y = fragment_unnamed_28.y;
				float4 fragment_unnamed_33 = fragment_unnamed_9;
				float2 fragment_unnamed_39 = fragment_unnamed_33.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_9.x = fragment_unnamed_39.x;
				fragment_unnamed_9.y = fragment_unnamed_39.y;
				fragment_unnamed_44 = _CameraDepthNormalsTexture.Sample(sampler_CameraDepthNormalsTexture, fragment_unnamed_9.xy);
				float4 fragment_unnamed_54 = fragment_unnamed_44;
				float3 fragment_unnamed_61 = (fragment_unnamed_54.xyz * float3(3.55539989471435546875f, 3.55539989471435546875f, 0.0f)) + float3(-1.777699947357177734375f, -1.777699947357177734375f, 1.0f);
				fragment_unnamed_44.x = fragment_unnamed_61.x;
				fragment_unnamed_44.y = fragment_unnamed_61.y;
				fragment_unnamed_44.z = fragment_unnamed_61.z;
				fragment_unnamed_70.x = dot(fragment_unnamed_44.xyz, fragment_unnamed_44.xyz);
				fragment_unnamed_70.x = 2.0f / fragment_unnamed_70.x;
				float2 fragment_unnamed_88 = fragment_unnamed_44.xy * fragment_unnamed_70.xx;
				fragment_unnamed_83.x = fragment_unnamed_88.x;
				fragment_unnamed_83.y = fragment_unnamed_88.y;
				fragment_unnamed_83.z = fragment_unnamed_70.x + (-1.0f);
				float3 fragment_unnamed_101 = fragment_unnamed_83 * float3(1.0f, 1.0f, -1.0f);
				fragment_unnamed_98.x = fragment_unnamed_101.x;
				fragment_unnamed_98.y = fragment_unnamed_101.y;
				fragment_unnamed_98.z = fragment_unnamed_101.z;
				fragment_unnamed_9 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_9.xy, 0.0f);
				fragment_unnamed_113 = (-unity_OrthoParams.w) + 1.0f;
				fragment_unnamed_9.x *= _ZBufferParams.x;
				fragment_unnamed_70.x = ((-unity_OrthoParams.w) * fragment_unnamed_9.x) + 1.0f;
				fragment_unnamed_9.x = (fragment_unnamed_113 * fragment_unnamed_9.x) + _ZBufferParams.y;
				fragment_unnamed_9.x = fragment_unnamed_70.x / fragment_unnamed_9.x;
				fragment_unnamed_153 = bool4(fragment_input_0.xyxy.x < 0.0f.xxxx.x, fragment_input_0.xyxy.y < 0.0f.xxxx.y, fragment_input_0.xyxy.z < 0.0f.xxxx.z, fragment_input_0.xyxy.w < 0.0f.xxxx.w).xy;
				fragment_unnamed_163.x = int((uint(fragment_unnamed_153.y) * 4294967295u) | (uint(fragment_unnamed_153.x) * 4294967295u));
				fragment_unnamed_178 = bool4(float4(1.0f, 1.0f, 0.0f, 0.0f).x < fragment_input_0.xyxx.x, float4(1.0f, 1.0f, 0.0f, 0.0f).y < fragment_input_0.xyxx.y, float4(1.0f, 1.0f, 0.0f, 0.0f).z < fragment_input_0.xyxx.z, float4(1.0f, 1.0f, 0.0f, 0.0f).w < fragment_input_0.xyxx.w).xy;
				fragment_unnamed_163.y = int((uint(fragment_unnamed_178.y) * 4294967295u) | (uint(fragment_unnamed_178.x) * 4294967295u));
				fragment_unnamed_163 = int2(uint2(fragment_unnamed_163) & uint2(1u, 1u));
				fragment_unnamed_163.x = fragment_unnamed_163.y + fragment_unnamed_163.x;
				fragment_unnamed_70.x = float(fragment_unnamed_163.x);
				fragment_unnamed_211 = 9.9999997473787516355514526367188e-06f >= fragment_unnamed_9.x;
				fragment_unnamed_216 = float(fragment_unnamed_211);
				fragment_unnamed_70.x = fragment_unnamed_216 + fragment_unnamed_70.x;
				fragment_unnamed_70.x *= 100000000.0f;
				fragment_unnamed_229.z = (fragment_unnamed_9.x * _ProjectionParams.z) + fragment_unnamed_70.x;
				float2 fragment_unnamed_244 = (fragment_input_0 * 2.0f.xx) + (-1.0f).xx;
				fragment_unnamed_9.x = fragment_unnamed_244.x;
				fragment_unnamed_9.z = fragment_unnamed_244.y;
				float4 fragment_unnamed_249 = fragment_unnamed_9;
				float2 fragment_unnamed_260 = fragment_unnamed_249.xz + (-unity_CameraProjection__array[2].xy);
				fragment_unnamed_9.x = fragment_unnamed_260.x;
				fragment_unnamed_9.z = fragment_unnamed_260.y;
				fragment_unnamed_265.x = unity_CameraProjection__array[0].x;
				fragment_unnamed_265.y = unity_CameraProjection__array[1].y;
				float4 fragment_unnamed_274 = fragment_unnamed_9;
				float2 fragment_unnamed_277 = fragment_unnamed_274.xz / fragment_unnamed_265;
				fragment_unnamed_9.x = fragment_unnamed_277.x;
				fragment_unnamed_9.z = fragment_unnamed_277.y;
				fragment_unnamed_216 = (-fragment_unnamed_229.z) + 1.0f;
				fragment_unnamed_216 = (unity_OrthoParams.w * fragment_unnamed_216) + fragment_unnamed_229.z;
				float2 fragment_unnamed_297 = fragment_unnamed_216.xx * fragment_unnamed_9.xz;
				fragment_unnamed_229.x = fragment_unnamed_297.x;
				fragment_unnamed_229.y = fragment_unnamed_297.y;
				fragment_unnamed_302 = int(_AOParams.w);
				fragment_unnamed_70 = fragment_input_0 * _AOParams.zz;
				fragment_unnamed_70 *= _ScreenParams.xy;
				fragment_unnamed_70 = floor(fragment_unnamed_70);
				fragment_unnamed_70.x = dot(float2(0.067110560834407806396484375f, 0.005837149918079376220703125f), fragment_unnamed_70);
				fragment_unnamed_70.x = frac(fragment_unnamed_70.x);
				fragment_unnamed_70.x *= 52.98291778564453125f;
				fragment_unnamed_70.x = frac(fragment_unnamed_70.x);
				fragment_unnamed_337.x = 12.98980045318603515625f;
				fragment_unnamed_216 = 0.0f;
				float3 fragment_unnamed_454;
				for (int fragment_unnamed_341 = 0; fragment_unnamed_341 < fragment_unnamed_302; fragment_unnamed_341++)
				{
					fragment_unnamed_350 = float(fragment_unnamed_341);
					fragment_unnamed_337.y = (fragment_input_0.x * 1.0000000133514319600180897396058e-10f) + fragment_unnamed_350;
					fragment_unnamed_361 = fragment_unnamed_337.y * 78.233001708984375f;
					fragment_unnamed_361 = sin(fragment_unnamed_361);
					fragment_unnamed_361 *= 43758.546875f;
					fragment_unnamed_361 = frac(fragment_unnamed_361);
					fragment_unnamed_361 = fragment_unnamed_70.x + fragment_unnamed_361;
					fragment_unnamed_361 = frac(fragment_unnamed_361);
					fragment_unnamed_379.z = (fragment_unnamed_361 * 2.0f) + (-1.0f);
					fragment_unnamed_361 = dot(fragment_unnamed_337, float2(1.0f, 78.233001708984375f));
					fragment_unnamed_361 = sin(fragment_unnamed_361);
					fragment_unnamed_361 *= 43758.546875f;
					fragment_unnamed_361 = frac(fragment_unnamed_361);
					fragment_unnamed_361 = fragment_unnamed_70.x + fragment_unnamed_361;
					fragment_unnamed_361 *= 6.283185482025146484375f;
					fragment_unnamed_400 = sin(fragment_unnamed_361);
					fragment_unnamed_403.x = cos(fragment_unnamed_361);
					fragment_unnamed_361 = ((-fragment_unnamed_379.z) * fragment_unnamed_379.z) + 1.0f;
					fragment_unnamed_361 = sqrt(fragment_unnamed_361);
					fragment_unnamed_403.y = fragment_unnamed_400;
					float2 fragment_unnamed_421 = fragment_unnamed_361.xx * fragment_unnamed_403;
					fragment_unnamed_379.x = fragment_unnamed_421.x;
					fragment_unnamed_379.y = fragment_unnamed_421.y;
					fragment_unnamed_350 += 1.0f;
					fragment_unnamed_350 /= _AOParams.w;
					fragment_unnamed_350 = sqrt(fragment_unnamed_350);
					fragment_unnamed_350 *= _AOParams.y;
					fragment_unnamed_438 = fragment_unnamed_350.xxx * fragment_unnamed_379.xyz;
					fragment_unnamed_350 = dot(-fragment_unnamed_98.xyz, fragment_unnamed_438);
					fragment_unnamed_449 = fragment_unnamed_350 >= 0.0f;
					if (fragment_unnamed_449)
					{
						fragment_unnamed_454 = -fragment_unnamed_438;
					}
					else
					{
						fragment_unnamed_454 = fragment_unnamed_438;
					}
					fragment_unnamed_438 = fragment_unnamed_454;
					fragment_unnamed_438 = fragment_unnamed_229 + fragment_unnamed_438;
					fragment_unnamed_465 = fragment_unnamed_438.yy * unity_CameraProjection__array[1].xy;
					fragment_unnamed_465 = (unity_CameraProjection__array[0].xy * fragment_unnamed_438.xx) + fragment_unnamed_465;
					fragment_unnamed_465 = (unity_CameraProjection__array[2].xy * fragment_unnamed_438.zz) + fragment_unnamed_465;
					fragment_unnamed_350 = (-fragment_unnamed_438.z) + 1.0f;
					fragment_unnamed_350 = (unity_OrthoParams.w * fragment_unnamed_350) + fragment_unnamed_438.z;
					fragment_unnamed_465 /= fragment_unnamed_350.xx;
					fragment_unnamed_465 += 1.0f.xx;
					float2 fragment_unnamed_509 = fragment_unnamed_465 * 0.5f.xx;
					fragment_unnamed_438.x = fragment_unnamed_509.x;
					fragment_unnamed_438.y = fragment_unnamed_509.y;
					float3 fragment_unnamed_514 = fragment_unnamed_438;
					float2 fragment_unnamed_518 = clamp(fragment_unnamed_514.xy, 0.0f.xx, 1.0f.xx);
					fragment_unnamed_438.x = fragment_unnamed_518.x;
					fragment_unnamed_438.y = fragment_unnamed_518.y;
					float3 fragment_unnamed_523 = fragment_unnamed_438;
					float2 fragment_unnamed_527 = fragment_unnamed_523.xy * _RenderViewportScaleFactor.xx;
					fragment_unnamed_438.x = fragment_unnamed_527.x;
					fragment_unnamed_438.y = fragment_unnamed_527.y;
					fragment_unnamed_379 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_438.xy, 0.0f);
					fragment_unnamed_350 = fragment_unnamed_379.x * _ZBufferParams.x;
					fragment_unnamed_361 = ((-unity_OrthoParams.w) * fragment_unnamed_350) + 1.0f;
					fragment_unnamed_350 = (fragment_unnamed_113 * fragment_unnamed_350) + _ZBufferParams.y;
					fragment_unnamed_350 = fragment_unnamed_361 / fragment_unnamed_350;
					fragment_unnamed_556 = bool4(fragment_unnamed_465.xyxx.x < 0.0f.xxxx.x, fragment_unnamed_465.xyxx.y < 0.0f.xxxx.y, fragment_unnamed_465.xyxx.z < 0.0f.xxxx.z, fragment_unnamed_465.xyxx.w < 0.0f.xxxx.w).xy;
					fragment_unnamed_561 = fragment_unnamed_556.y || fragment_unnamed_556.x;
					fragment_unnamed_567 = int(fragment_unnamed_561);
					fragment_unnamed_556 = bool4(float4(2.0f, 2.0f, 0.0f, 0.0f).x < fragment_unnamed_465.xyxx.x, float4(2.0f, 2.0f, 0.0f, 0.0f).y < fragment_unnamed_465.xyxx.y, float4(2.0f, 2.0f, 0.0f, 0.0f).z < fragment_unnamed_465.xyxx.z, float4(2.0f, 2.0f, 0.0f, 0.0f).w < fragment_unnamed_465.xyxx.w).xy;
					fragment_unnamed_556.x = fragment_unnamed_556.y || fragment_unnamed_556.x;
					fragment_unnamed_581 = int(fragment_unnamed_556.x);
					fragment_unnamed_567 += fragment_unnamed_581;
					fragment_unnamed_361 = float(fragment_unnamed_567);
					fragment_unnamed_556.x = 9.9999997473787516355514526367188e-06f >= fragment_unnamed_350;
					fragment_unnamed_438.x = float(fragment_unnamed_556.x);
					fragment_unnamed_361 += fragment_unnamed_438.x;
					fragment_unnamed_361 *= 100000000.0f;
					fragment_unnamed_379.z = (fragment_unnamed_350 * _ProjectionParams.z) + fragment_unnamed_361;
					fragment_unnamed_465 += (-unity_CameraProjection__array[2].xy);
					fragment_unnamed_465 += (-1.0f).xx;
					fragment_unnamed_465 /= fragment_unnamed_265;
					fragment_unnamed_350 = (-fragment_unnamed_379.z) + 1.0f;
					fragment_unnamed_350 = (unity_OrthoParams.w * fragment_unnamed_350) + fragment_unnamed_379.z;
					float2 fragment_unnamed_635 = fragment_unnamed_350.xx * fragment_unnamed_465;
					fragment_unnamed_379.x = fragment_unnamed_635.x;
					fragment_unnamed_379.y = fragment_unnamed_635.y;
					fragment_unnamed_438 = (-fragment_unnamed_229) + fragment_unnamed_379.xyz;
					fragment_unnamed_350 = dot(fragment_unnamed_438, fragment_unnamed_98.xyz);
					fragment_unnamed_350 = ((-fragment_unnamed_229.z) * 0.00200000009499490261077880859375f) + fragment_unnamed_350;
					fragment_unnamed_350 = max(fragment_unnamed_350, 0.0f);
					fragment_unnamed_361 = dot(fragment_unnamed_438, fragment_unnamed_438);
					fragment_unnamed_361 += 9.9999997473787516355514526367188e-05f;
					fragment_unnamed_350 /= fragment_unnamed_361;
					fragment_unnamed_216 += fragment_unnamed_350;
				}
				fragment_unnamed_9.x = fragment_unnamed_216 * _AOParams.y;
				fragment_unnamed_9.x *= _AOParams.x;
				fragment_unnamed_9.x /= _AOParams.w;
				fragment_unnamed_9.x = max(abs(fragment_unnamed_9.x), 1.1920928955078125e-07f);
				fragment_unnamed_9.x = log2(fragment_unnamed_9.x);
				fragment_unnamed_9.x *= 0.60000002384185791015625f;
				fragment_unnamed_9.x = exp2(fragment_unnamed_9.x);
				fragment_unnamed_98 = _CameraDepthTexture.Sample(sampler_CameraDepthTexture, fragment_input_1);
				fragment_unnamed_70.x = fragment_unnamed_98.x * _ZBufferParams.x;
				fragment_unnamed_216 = ((-unity_OrthoParams.w) * fragment_unnamed_70.x) + 1.0f;
				fragment_unnamed_113 = (fragment_unnamed_113 * fragment_unnamed_70.x) + _ZBufferParams.y;
				fragment_unnamed_113 = fragment_unnamed_216 / fragment_unnamed_113;
				fragment_unnamed_113 = (fragment_unnamed_113 * _ProjectionParams.z) + (-_ProjectionParams.y);
				fragment_unnamed_113 *= _FogParams.x;
				fragment_unnamed_113 *= (-fragment_unnamed_113);
				fragment_unnamed_113 = exp2(fragment_unnamed_113);
				fragment_output_0.x = fragment_unnamed_113 * fragment_unnamed_9.x;
				float3 fragment_unnamed_768 = (fragment_unnamed_83 * float3(0.5f, 0.5f, -0.5f)) + 0.5f.xxx;
				fragment_output_0.y = fragment_unnamed_768.x;
				fragment_output_0.z = fragment_unnamed_768.y;
				fragment_output_0.w = fragment_unnamed_768.z;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				unity_CameraProjection__array[0] = float4(unity_CameraProjection[0][0], unity_CameraProjection[1][0], unity_CameraProjection[2][0], unity_CameraProjection[3][0]);
				unity_CameraProjection__array[1] = float4(unity_CameraProjection[0][1], unity_CameraProjection[1][1], unity_CameraProjection[2][1], unity_CameraProjection[3][1]);
				unity_CameraProjection__array[2] = float4(unity_CameraProjection[0][2], unity_CameraProjection[1][2], unity_CameraProjection[2][2], unity_CameraProjection[3][2]);
				unity_CameraProjection__array[3] = float4(unity_CameraProjection[0][3], unity_CameraProjection[1][3], unity_CameraProjection[2][3], unity_CameraProjection[3][3]);

				fragment_input_0 = stage_input.fragment_input_0;
				fragment_input_1 = stage_input.fragment_input_1;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				return stage_output;
			}

			#endif // defined(APPLY_FORWARD_FOG) && defined(FOG_EXP2) && !defined(FOG_LINEAR) && !defined(FOG_EXP)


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
			GpuProgramID 111070

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile _ APPLY_FORWARD_FOG
			#pragma shader_feature FOG_EXP
			#pragma shader_feature FOG_EXP2
			#pragma shader_feature FOG_LINEAR


			#if !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2) && !defined(APPLY_FORWARD_FOG)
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


			float _RenderViewportScaleFactor;
			float4x4 unity_WorldToCamera; // hlslcc_mtx4x4unity_WorldToCamera
			float4 unity_OrthoParams;
			float4 _ZBufferParams;
			float4 _ProjectionParams;
			float4x4 unity_CameraProjection; // hlslcc_mtx4x4unity_CameraProjection
			float4 _AOParams;
			float4 _ScreenParams;

			static float4 unity_WorldToCamera__array[4];
			static float4 unity_CameraProjection__array[4];
			Texture2D<float4> _CameraGBufferTexture2;
			SamplerState sampler_CameraGBufferTexture2;
			Texture2D<float4> _CameraDepthTexture;
			SamplerState sampler_CameraDepthTexture;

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
			static float4 fragment_unnamed_44;
			static float2 fragment_unnamed_54;
			static bool2 fragment_unnamed_65;
			static float3 fragment_unnamed_93;
			static float fragment_unnamed_144;
			static int2 fragment_unnamed_187;
			static bool2 fragment_unnamed_201;
			static bool fragment_unnamed_234;
			static float fragment_unnamed_239;
			static float2 fragment_unnamed_283;
			static int fragment_unnamed_318;
			static float2 fragment_unnamed_353;
			static float fragment_unnamed_366;
			static float2 fragment_unnamed_377;
			static float4 fragment_unnamed_406;
			static float fragment_unnamed_439;
			static float2 fragment_unnamed_443;
			static float3 fragment_unnamed_482;
			static bool fragment_unnamed_493;
			static bool2 fragment_unnamed_601;
			static int2 fragment_unnamed_606;
			static bool2 fragment_unnamed_618;
			static float fragment_unnamed_652;
			static int fragment_unnamed_790;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.x;
				fragment_unnamed_9.y = fragment_input_0.y;
				float4 fragment_unnamed_22 = fragment_unnamed_9;
				float2 fragment_unnamed_28 = clamp(fragment_unnamed_22.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_9.x = fragment_unnamed_28.x;
				fragment_unnamed_9.y = fragment_unnamed_28.y;
				float4 fragment_unnamed_33 = fragment_unnamed_9;
				float2 fragment_unnamed_39 = fragment_unnamed_33.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_9.x = fragment_unnamed_39.x;
				fragment_unnamed_9.y = fragment_unnamed_39.y;
				fragment_unnamed_44 = _CameraGBufferTexture2.Sample(sampler_CameraGBufferTexture2, fragment_unnamed_9.xy);
				fragment_unnamed_54.x = dot(fragment_unnamed_44.xyz, fragment_unnamed_44.xyz);
				fragment_unnamed_65.x = fragment_unnamed_54.x != 0.0f;
				fragment_unnamed_54.x = fragment_unnamed_65.x ? (-1.0f) : (-0.0f);
				float4 fragment_unnamed_77 = fragment_unnamed_44;
				float3 fragment_unnamed_84 = (fragment_unnamed_77.xyz * 2.0f.xxx) + fragment_unnamed_54.xxx;
				fragment_unnamed_44.x = fragment_unnamed_84.x;
				fragment_unnamed_44.y = fragment_unnamed_84.y;
				fragment_unnamed_44.z = fragment_unnamed_84.z;
				fragment_unnamed_93 = fragment_unnamed_44.yyy * unity_WorldToCamera__array[1].xyz;
				float4 fragment_unnamed_111 = fragment_unnamed_44;
				float3 fragment_unnamed_115 = (unity_WorldToCamera__array[0].xyz * fragment_unnamed_111.xxx) + fragment_unnamed_93;
				fragment_unnamed_44.x = fragment_unnamed_115.x;
				fragment_unnamed_44.y = fragment_unnamed_115.y;
				fragment_unnamed_44.w = fragment_unnamed_115.z;
				float4 fragment_unnamed_127 = fragment_unnamed_44;
				float4 fragment_unnamed_130 = fragment_unnamed_44;
				float3 fragment_unnamed_132 = (unity_WorldToCamera__array[2].xyz * fragment_unnamed_127.zzz) + fragment_unnamed_130.xyw;
				fragment_unnamed_44.x = fragment_unnamed_132.x;
				fragment_unnamed_44.y = fragment_unnamed_132.y;
				fragment_unnamed_44.z = fragment_unnamed_132.z;
				fragment_unnamed_9 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_9.xy, 0.0f);
				fragment_unnamed_144 = (-unity_OrthoParams.w) + 1.0f;
				fragment_unnamed_9.x *= _ZBufferParams.x;
				fragment_unnamed_54.x = ((-unity_OrthoParams.w) * fragment_unnamed_9.x) + 1.0f;
				fragment_unnamed_9.x = (fragment_unnamed_144 * fragment_unnamed_9.x) + _ZBufferParams.y;
				fragment_unnamed_9.x = fragment_unnamed_54.x / fragment_unnamed_9.x;
				fragment_unnamed_65 = bool4(fragment_input_0.xyxy.x < 0.0f.xxxx.x, fragment_input_0.xyxy.y < 0.0f.xxxx.y, fragment_input_0.xyxy.z < 0.0f.xxxx.z, fragment_input_0.xyxy.w < 0.0f.xxxx.w).xy;
				fragment_unnamed_187.x = int((uint(fragment_unnamed_65.y) * 4294967295u) | (uint(fragment_unnamed_65.x) * 4294967295u));
				fragment_unnamed_201 = bool4(float4(1.0f, 1.0f, 0.0f, 0.0f).x < fragment_input_0.xyxx.x, float4(1.0f, 1.0f, 0.0f, 0.0f).y < fragment_input_0.xyxx.y, float4(1.0f, 1.0f, 0.0f, 0.0f).z < fragment_input_0.xyxx.z, float4(1.0f, 1.0f, 0.0f, 0.0f).w < fragment_input_0.xyxx.w).xy;
				fragment_unnamed_187.y = int((uint(fragment_unnamed_201.y) * 4294967295u) | (uint(fragment_unnamed_201.x) * 4294967295u));
				fragment_unnamed_187 = int2(uint2(fragment_unnamed_187) & uint2(1u, 1u));
				fragment_unnamed_187.x = fragment_unnamed_187.y + fragment_unnamed_187.x;
				fragment_unnamed_54.x = float(fragment_unnamed_187.x);
				fragment_unnamed_234 = 9.9999997473787516355514526367188e-06f >= fragment_unnamed_9.x;
				fragment_unnamed_239 = float(fragment_unnamed_234);
				fragment_unnamed_54.x = fragment_unnamed_239 + fragment_unnamed_54.x;
				fragment_unnamed_54.x *= 100000000.0f;
				fragment_unnamed_93.z = (fragment_unnamed_9.x * _ProjectionParams.z) + fragment_unnamed_54.x;
				float2 fragment_unnamed_266 = (fragment_input_0 * 2.0f.xx) + (-1.0f).xx;
				fragment_unnamed_9.x = fragment_unnamed_266.x;
				fragment_unnamed_9.z = fragment_unnamed_266.y;
				float4 fragment_unnamed_271 = fragment_unnamed_9;
				float2 fragment_unnamed_278 = fragment_unnamed_271.xz + (-unity_CameraProjection__array[2].xy);
				fragment_unnamed_9.x = fragment_unnamed_278.x;
				fragment_unnamed_9.z = fragment_unnamed_278.y;
				fragment_unnamed_283.x = unity_CameraProjection__array[0].x;
				fragment_unnamed_283.y = unity_CameraProjection__array[1].y;
				float4 fragment_unnamed_290 = fragment_unnamed_9;
				float2 fragment_unnamed_293 = fragment_unnamed_290.xz / fragment_unnamed_283;
				fragment_unnamed_9.x = fragment_unnamed_293.x;
				fragment_unnamed_9.z = fragment_unnamed_293.y;
				fragment_unnamed_239 = (-fragment_unnamed_93.z) + 1.0f;
				fragment_unnamed_239 = (unity_OrthoParams.w * fragment_unnamed_239) + fragment_unnamed_93.z;
				float2 fragment_unnamed_313 = fragment_unnamed_239.xx * fragment_unnamed_9.xz;
				fragment_unnamed_93.x = fragment_unnamed_313.x;
				fragment_unnamed_93.y = fragment_unnamed_313.y;
				fragment_unnamed_318 = int(_AOParams.w);
				fragment_unnamed_54 = fragment_input_0 * _AOParams.zz;
				fragment_unnamed_54 *= _ScreenParams.xy;
				fragment_unnamed_54 = floor(fragment_unnamed_54);
				fragment_unnamed_54.x = dot(float2(0.067110560834407806396484375f, 0.005837149918079376220703125f), fragment_unnamed_54);
				fragment_unnamed_54.x = frac(fragment_unnamed_54.x);
				fragment_unnamed_54.x *= 52.98291778564453125f;
				fragment_unnamed_54.x = frac(fragment_unnamed_54.x);
				fragment_unnamed_353.x = 12.98980045318603515625f;
				fragment_unnamed_239 = 0.0f;
				float3 fragment_unnamed_498;
				for (int fragment_unnamed_357 = 0; fragment_unnamed_357 < fragment_unnamed_318; fragment_unnamed_357++)
				{
					fragment_unnamed_366 = float(fragment_unnamed_357);
					fragment_unnamed_353.y = (fragment_input_0.x * 1.0000000133514319600180897396058e-10f) + fragment_unnamed_366;
					fragment_unnamed_377.x = fragment_unnamed_353.y * 78.233001708984375f;
					fragment_unnamed_377.x = sin(fragment_unnamed_377.x);
					fragment_unnamed_377.x *= 43758.546875f;
					fragment_unnamed_377.x = frac(fragment_unnamed_377.x);
					fragment_unnamed_377.x = fragment_unnamed_54.x + fragment_unnamed_377.x;
					fragment_unnamed_377.x = frac(fragment_unnamed_377.x);
					fragment_unnamed_406.z = (fragment_unnamed_377.x * 2.0f) + (-1.0f);
					fragment_unnamed_377.x = dot(fragment_unnamed_353, float2(1.0f, 78.233001708984375f));
					fragment_unnamed_377.x = sin(fragment_unnamed_377.x);
					fragment_unnamed_377.x *= 43758.546875f;
					fragment_unnamed_377.x = frac(fragment_unnamed_377.x);
					fragment_unnamed_377.x = fragment_unnamed_54.x + fragment_unnamed_377.x;
					fragment_unnamed_377.x *= 6.283185482025146484375f;
					fragment_unnamed_439 = sin(fragment_unnamed_377.x);
					fragment_unnamed_443.x = cos(fragment_unnamed_377.x);
					fragment_unnamed_377.x = ((-fragment_unnamed_406.z) * fragment_unnamed_406.z) + 1.0f;
					fragment_unnamed_377.x = sqrt(fragment_unnamed_377.x);
					fragment_unnamed_443.y = fragment_unnamed_439;
					float2 fragment_unnamed_465 = fragment_unnamed_377.xx * fragment_unnamed_443;
					fragment_unnamed_406.x = fragment_unnamed_465.x;
					fragment_unnamed_406.y = fragment_unnamed_465.y;
					fragment_unnamed_366 += 1.0f;
					fragment_unnamed_366 /= _AOParams.w;
					fragment_unnamed_366 = sqrt(fragment_unnamed_366);
					fragment_unnamed_366 *= _AOParams.y;
					fragment_unnamed_482 = fragment_unnamed_366.xxx * fragment_unnamed_406.xyz;
					fragment_unnamed_366 = dot(-fragment_unnamed_44.xyz, fragment_unnamed_482);
					fragment_unnamed_493 = fragment_unnamed_366 >= 0.0f;
					if (fragment_unnamed_493)
					{
						fragment_unnamed_498 = -fragment_unnamed_482;
					}
					else
					{
						fragment_unnamed_498 = fragment_unnamed_482;
					}
					fragment_unnamed_482 = fragment_unnamed_498;
					fragment_unnamed_482 = fragment_unnamed_93 + fragment_unnamed_482;
					fragment_unnamed_377 = fragment_unnamed_482.yy * unity_CameraProjection__array[1].xy;
					fragment_unnamed_377 = (unity_CameraProjection__array[0].xy * fragment_unnamed_482.xx) + fragment_unnamed_377;
					fragment_unnamed_377 = (unity_CameraProjection__array[2].xy * fragment_unnamed_482.zz) + fragment_unnamed_377;
					fragment_unnamed_366 = (-fragment_unnamed_482.z) + 1.0f;
					fragment_unnamed_366 = (unity_OrthoParams.w * fragment_unnamed_366) + fragment_unnamed_482.z;
					fragment_unnamed_377 /= fragment_unnamed_366.xx;
					fragment_unnamed_377 += 1.0f.xx;
					float2 fragment_unnamed_552 = fragment_unnamed_377 * 0.5f.xx;
					fragment_unnamed_482.x = fragment_unnamed_552.x;
					fragment_unnamed_482.y = fragment_unnamed_552.y;
					float3 fragment_unnamed_557 = fragment_unnamed_482;
					float2 fragment_unnamed_561 = clamp(fragment_unnamed_557.xy, 0.0f.xx, 1.0f.xx);
					fragment_unnamed_482.x = fragment_unnamed_561.x;
					fragment_unnamed_482.y = fragment_unnamed_561.y;
					float3 fragment_unnamed_566 = fragment_unnamed_482;
					float2 fragment_unnamed_570 = fragment_unnamed_566.xy * _RenderViewportScaleFactor.xx;
					fragment_unnamed_482.x = fragment_unnamed_570.x;
					fragment_unnamed_482.y = fragment_unnamed_570.y;
					fragment_unnamed_406 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_482.xy, 0.0f);
					fragment_unnamed_366 = fragment_unnamed_406.x * _ZBufferParams.x;
					fragment_unnamed_482.x = ((-unity_OrthoParams.w) * fragment_unnamed_366) + 1.0f;
					fragment_unnamed_366 = (fragment_unnamed_144 * fragment_unnamed_366) + _ZBufferParams.y;
					fragment_unnamed_366 = fragment_unnamed_482.x / fragment_unnamed_366;
					fragment_unnamed_601 = bool4(fragment_unnamed_377.xyxx.x < 0.0f.xxxx.x, fragment_unnamed_377.xyxx.y < 0.0f.xxxx.y, fragment_unnamed_377.xyxx.z < 0.0f.xxxx.z, fragment_unnamed_377.xyxx.w < 0.0f.xxxx.w).xy;
					fragment_unnamed_606.x = int((uint(fragment_unnamed_601.y) * 4294967295u) | (uint(fragment_unnamed_601.x) * 4294967295u));
					fragment_unnamed_618 = bool4(2.0f.xxxx.x < fragment_unnamed_377.xyxy.x, 2.0f.xxxx.y < fragment_unnamed_377.xyxy.y, 2.0f.xxxx.z < fragment_unnamed_377.xyxy.z, 2.0f.xxxx.w < fragment_unnamed_377.xyxy.w).xy;
					fragment_unnamed_606.y = int((uint(fragment_unnamed_618.y) * 4294967295u) | (uint(fragment_unnamed_618.x) * 4294967295u));
					fragment_unnamed_606 = int2(uint2(fragment_unnamed_606) & uint2(1u, 1u));
					fragment_unnamed_606.x = fragment_unnamed_606.y + fragment_unnamed_606.x;
					fragment_unnamed_482.x = float(fragment_unnamed_606.x);
					fragment_unnamed_618.x = 9.9999997473787516355514526367188e-06f >= fragment_unnamed_366;
					fragment_unnamed_652 = float(fragment_unnamed_618.x);
					fragment_unnamed_482.x = fragment_unnamed_652 + fragment_unnamed_482.x;
					fragment_unnamed_482.x *= 100000000.0f;
					fragment_unnamed_406.z = (fragment_unnamed_366 * _ProjectionParams.z) + fragment_unnamed_482.x;
					fragment_unnamed_377 += (-unity_CameraProjection__array[2].xy);
					fragment_unnamed_377 += (-1.0f).xx;
					fragment_unnamed_377 /= fragment_unnamed_283;
					fragment_unnamed_366 = (-fragment_unnamed_406.z) + 1.0f;
					fragment_unnamed_366 = (unity_OrthoParams.w * fragment_unnamed_366) + fragment_unnamed_406.z;
					float2 fragment_unnamed_698 = fragment_unnamed_366.xx * fragment_unnamed_377;
					fragment_unnamed_406.x = fragment_unnamed_698.x;
					fragment_unnamed_406.y = fragment_unnamed_698.y;
					fragment_unnamed_482 = (-fragment_unnamed_93) + fragment_unnamed_406.xyz;
					fragment_unnamed_366 = dot(fragment_unnamed_482, fragment_unnamed_44.xyz);
					fragment_unnamed_366 = ((-fragment_unnamed_93.z) * 0.00200000009499490261077880859375f) + fragment_unnamed_366;
					fragment_unnamed_366 = max(fragment_unnamed_366, 0.0f);
					fragment_unnamed_377.x = dot(fragment_unnamed_482, fragment_unnamed_482);
					fragment_unnamed_377.x += 9.9999997473787516355514526367188e-05f;
					fragment_unnamed_366 /= fragment_unnamed_377.x;
					fragment_unnamed_239 += fragment_unnamed_366;
				}
				fragment_unnamed_9.x = fragment_unnamed_239 * _AOParams.y;
				fragment_unnamed_9.x *= _AOParams.x;
				fragment_unnamed_9.x /= _AOParams.w;
				fragment_unnamed_9.x = max(abs(fragment_unnamed_9.x), 1.1920928955078125e-07f);
				fragment_unnamed_9.x = log2(fragment_unnamed_9.x);
				fragment_unnamed_9.x *= 0.60000002384185791015625f;
				fragment_output_0.x = exp2(fragment_unnamed_9.x);
				float3 fragment_unnamed_782 = (fragment_unnamed_44.xyz * 0.5f.xxx) + 0.5f.xxx;
				fragment_output_0.y = fragment_unnamed_782.x;
				fragment_output_0.z = fragment_unnamed_782.y;
				fragment_output_0.w = fragment_unnamed_782.z;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				unity_WorldToCamera__array[0] = float4(unity_WorldToCamera[0][0], unity_WorldToCamera[1][0], unity_WorldToCamera[2][0], unity_WorldToCamera[3][0]);
				unity_WorldToCamera__array[1] = float4(unity_WorldToCamera[0][1], unity_WorldToCamera[1][1], unity_WorldToCamera[2][1], unity_WorldToCamera[3][1]);
				unity_WorldToCamera__array[2] = float4(unity_WorldToCamera[0][2], unity_WorldToCamera[1][2], unity_WorldToCamera[2][2], unity_WorldToCamera[3][2]);
				unity_WorldToCamera__array[3] = float4(unity_WorldToCamera[0][3], unity_WorldToCamera[1][3], unity_WorldToCamera[2][3], unity_WorldToCamera[3][3]);

				unity_CameraProjection__array[0] = float4(unity_CameraProjection[0][0], unity_CameraProjection[1][0], unity_CameraProjection[2][0], unity_CameraProjection[3][0]);
				unity_CameraProjection__array[1] = float4(unity_CameraProjection[0][1], unity_CameraProjection[1][1], unity_CameraProjection[2][1], unity_CameraProjection[3][1]);
				unity_CameraProjection__array[2] = float4(unity_CameraProjection[0][2], unity_CameraProjection[1][2], unity_CameraProjection[2][2], unity_CameraProjection[3][2]);
				unity_CameraProjection__array[3] = float4(unity_CameraProjection[0][3], unity_CameraProjection[1][3], unity_CameraProjection[2][3], unity_CameraProjection[3][3]);

				fragment_input_0 = stage_input.fragment_input_0;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				return stage_output;
			}

			#endif // !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2) && !defined(APPLY_FORWARD_FOG)


			#if defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2) && !defined(APPLY_FORWARD_FOG)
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


			float _RenderViewportScaleFactor;
			float4x4 unity_WorldToCamera; // hlslcc_mtx4x4unity_WorldToCamera
			float4 unity_OrthoParams;
			float4 _ZBufferParams;
			float4 _ProjectionParams;
			float4x4 unity_CameraProjection; // hlslcc_mtx4x4unity_CameraProjection
			float4 _AOParams;
			float4 _ScreenParams;

			static float4 unity_WorldToCamera__array[4];
			static float4 unity_CameraProjection__array[4];
			Texture2D<float4> _CameraGBufferTexture2;
			SamplerState sampler_CameraGBufferTexture2;
			Texture2D<float4> _CameraDepthTexture;
			SamplerState sampler_CameraDepthTexture;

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
			static float4 fragment_unnamed_44;
			static float2 fragment_unnamed_54;
			static bool2 fragment_unnamed_65;
			static float3 fragment_unnamed_93;
			static float fragment_unnamed_144;
			static int2 fragment_unnamed_187;
			static bool2 fragment_unnamed_201;
			static bool fragment_unnamed_234;
			static float fragment_unnamed_239;
			static float2 fragment_unnamed_283;
			static int fragment_unnamed_318;
			static float2 fragment_unnamed_353;
			static float fragment_unnamed_366;
			static float2 fragment_unnamed_377;
			static float4 fragment_unnamed_406;
			static float fragment_unnamed_439;
			static float2 fragment_unnamed_443;
			static float3 fragment_unnamed_482;
			static bool fragment_unnamed_493;
			static bool2 fragment_unnamed_601;
			static int2 fragment_unnamed_606;
			static bool2 fragment_unnamed_618;
			static float fragment_unnamed_652;
			static int fragment_unnamed_790;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.x;
				fragment_unnamed_9.y = fragment_input_0.y;
				float4 fragment_unnamed_22 = fragment_unnamed_9;
				float2 fragment_unnamed_28 = clamp(fragment_unnamed_22.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_9.x = fragment_unnamed_28.x;
				fragment_unnamed_9.y = fragment_unnamed_28.y;
				float4 fragment_unnamed_33 = fragment_unnamed_9;
				float2 fragment_unnamed_39 = fragment_unnamed_33.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_9.x = fragment_unnamed_39.x;
				fragment_unnamed_9.y = fragment_unnamed_39.y;
				fragment_unnamed_44 = _CameraGBufferTexture2.Sample(sampler_CameraGBufferTexture2, fragment_unnamed_9.xy);
				fragment_unnamed_54.x = dot(fragment_unnamed_44.xyz, fragment_unnamed_44.xyz);
				fragment_unnamed_65.x = fragment_unnamed_54.x != 0.0f;
				fragment_unnamed_54.x = fragment_unnamed_65.x ? (-1.0f) : (-0.0f);
				float4 fragment_unnamed_77 = fragment_unnamed_44;
				float3 fragment_unnamed_84 = (fragment_unnamed_77.xyz * 2.0f.xxx) + fragment_unnamed_54.xxx;
				fragment_unnamed_44.x = fragment_unnamed_84.x;
				fragment_unnamed_44.y = fragment_unnamed_84.y;
				fragment_unnamed_44.z = fragment_unnamed_84.z;
				fragment_unnamed_93 = fragment_unnamed_44.yyy * unity_WorldToCamera__array[1].xyz;
				float4 fragment_unnamed_111 = fragment_unnamed_44;
				float3 fragment_unnamed_115 = (unity_WorldToCamera__array[0].xyz * fragment_unnamed_111.xxx) + fragment_unnamed_93;
				fragment_unnamed_44.x = fragment_unnamed_115.x;
				fragment_unnamed_44.y = fragment_unnamed_115.y;
				fragment_unnamed_44.w = fragment_unnamed_115.z;
				float4 fragment_unnamed_127 = fragment_unnamed_44;
				float4 fragment_unnamed_130 = fragment_unnamed_44;
				float3 fragment_unnamed_132 = (unity_WorldToCamera__array[2].xyz * fragment_unnamed_127.zzz) + fragment_unnamed_130.xyw;
				fragment_unnamed_44.x = fragment_unnamed_132.x;
				fragment_unnamed_44.y = fragment_unnamed_132.y;
				fragment_unnamed_44.z = fragment_unnamed_132.z;
				fragment_unnamed_9 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_9.xy, 0.0f);
				fragment_unnamed_144 = (-unity_OrthoParams.w) + 1.0f;
				fragment_unnamed_9.x *= _ZBufferParams.x;
				fragment_unnamed_54.x = ((-unity_OrthoParams.w) * fragment_unnamed_9.x) + 1.0f;
				fragment_unnamed_9.x = (fragment_unnamed_144 * fragment_unnamed_9.x) + _ZBufferParams.y;
				fragment_unnamed_9.x = fragment_unnamed_54.x / fragment_unnamed_9.x;
				fragment_unnamed_65 = bool4(fragment_input_0.xyxy.x < 0.0f.xxxx.x, fragment_input_0.xyxy.y < 0.0f.xxxx.y, fragment_input_0.xyxy.z < 0.0f.xxxx.z, fragment_input_0.xyxy.w < 0.0f.xxxx.w).xy;
				fragment_unnamed_187.x = int((uint(fragment_unnamed_65.y) * 4294967295u) | (uint(fragment_unnamed_65.x) * 4294967295u));
				fragment_unnamed_201 = bool4(float4(1.0f, 1.0f, 0.0f, 0.0f).x < fragment_input_0.xyxx.x, float4(1.0f, 1.0f, 0.0f, 0.0f).y < fragment_input_0.xyxx.y, float4(1.0f, 1.0f, 0.0f, 0.0f).z < fragment_input_0.xyxx.z, float4(1.0f, 1.0f, 0.0f, 0.0f).w < fragment_input_0.xyxx.w).xy;
				fragment_unnamed_187.y = int((uint(fragment_unnamed_201.y) * 4294967295u) | (uint(fragment_unnamed_201.x) * 4294967295u));
				fragment_unnamed_187 = int2(uint2(fragment_unnamed_187) & uint2(1u, 1u));
				fragment_unnamed_187.x = fragment_unnamed_187.y + fragment_unnamed_187.x;
				fragment_unnamed_54.x = float(fragment_unnamed_187.x);
				fragment_unnamed_234 = 9.9999997473787516355514526367188e-06f >= fragment_unnamed_9.x;
				fragment_unnamed_239 = float(fragment_unnamed_234);
				fragment_unnamed_54.x = fragment_unnamed_239 + fragment_unnamed_54.x;
				fragment_unnamed_54.x *= 100000000.0f;
				fragment_unnamed_93.z = (fragment_unnamed_9.x * _ProjectionParams.z) + fragment_unnamed_54.x;
				float2 fragment_unnamed_266 = (fragment_input_0 * 2.0f.xx) + (-1.0f).xx;
				fragment_unnamed_9.x = fragment_unnamed_266.x;
				fragment_unnamed_9.z = fragment_unnamed_266.y;
				float4 fragment_unnamed_271 = fragment_unnamed_9;
				float2 fragment_unnamed_278 = fragment_unnamed_271.xz + (-unity_CameraProjection__array[2].xy);
				fragment_unnamed_9.x = fragment_unnamed_278.x;
				fragment_unnamed_9.z = fragment_unnamed_278.y;
				fragment_unnamed_283.x = unity_CameraProjection__array[0].x;
				fragment_unnamed_283.y = unity_CameraProjection__array[1].y;
				float4 fragment_unnamed_290 = fragment_unnamed_9;
				float2 fragment_unnamed_293 = fragment_unnamed_290.xz / fragment_unnamed_283;
				fragment_unnamed_9.x = fragment_unnamed_293.x;
				fragment_unnamed_9.z = fragment_unnamed_293.y;
				fragment_unnamed_239 = (-fragment_unnamed_93.z) + 1.0f;
				fragment_unnamed_239 = (unity_OrthoParams.w * fragment_unnamed_239) + fragment_unnamed_93.z;
				float2 fragment_unnamed_313 = fragment_unnamed_239.xx * fragment_unnamed_9.xz;
				fragment_unnamed_93.x = fragment_unnamed_313.x;
				fragment_unnamed_93.y = fragment_unnamed_313.y;
				fragment_unnamed_318 = int(_AOParams.w);
				fragment_unnamed_54 = fragment_input_0 * _AOParams.zz;
				fragment_unnamed_54 *= _ScreenParams.xy;
				fragment_unnamed_54 = floor(fragment_unnamed_54);
				fragment_unnamed_54.x = dot(float2(0.067110560834407806396484375f, 0.005837149918079376220703125f), fragment_unnamed_54);
				fragment_unnamed_54.x = frac(fragment_unnamed_54.x);
				fragment_unnamed_54.x *= 52.98291778564453125f;
				fragment_unnamed_54.x = frac(fragment_unnamed_54.x);
				fragment_unnamed_353.x = 12.98980045318603515625f;
				fragment_unnamed_239 = 0.0f;
				float3 fragment_unnamed_498;
				for (int fragment_unnamed_357 = 0; fragment_unnamed_357 < fragment_unnamed_318; fragment_unnamed_357++)
				{
					fragment_unnamed_366 = float(fragment_unnamed_357);
					fragment_unnamed_353.y = (fragment_input_0.x * 1.0000000133514319600180897396058e-10f) + fragment_unnamed_366;
					fragment_unnamed_377.x = fragment_unnamed_353.y * 78.233001708984375f;
					fragment_unnamed_377.x = sin(fragment_unnamed_377.x);
					fragment_unnamed_377.x *= 43758.546875f;
					fragment_unnamed_377.x = frac(fragment_unnamed_377.x);
					fragment_unnamed_377.x = fragment_unnamed_54.x + fragment_unnamed_377.x;
					fragment_unnamed_377.x = frac(fragment_unnamed_377.x);
					fragment_unnamed_406.z = (fragment_unnamed_377.x * 2.0f) + (-1.0f);
					fragment_unnamed_377.x = dot(fragment_unnamed_353, float2(1.0f, 78.233001708984375f));
					fragment_unnamed_377.x = sin(fragment_unnamed_377.x);
					fragment_unnamed_377.x *= 43758.546875f;
					fragment_unnamed_377.x = frac(fragment_unnamed_377.x);
					fragment_unnamed_377.x = fragment_unnamed_54.x + fragment_unnamed_377.x;
					fragment_unnamed_377.x *= 6.283185482025146484375f;
					fragment_unnamed_439 = sin(fragment_unnamed_377.x);
					fragment_unnamed_443.x = cos(fragment_unnamed_377.x);
					fragment_unnamed_377.x = ((-fragment_unnamed_406.z) * fragment_unnamed_406.z) + 1.0f;
					fragment_unnamed_377.x = sqrt(fragment_unnamed_377.x);
					fragment_unnamed_443.y = fragment_unnamed_439;
					float2 fragment_unnamed_465 = fragment_unnamed_377.xx * fragment_unnamed_443;
					fragment_unnamed_406.x = fragment_unnamed_465.x;
					fragment_unnamed_406.y = fragment_unnamed_465.y;
					fragment_unnamed_366 += 1.0f;
					fragment_unnamed_366 /= _AOParams.w;
					fragment_unnamed_366 = sqrt(fragment_unnamed_366);
					fragment_unnamed_366 *= _AOParams.y;
					fragment_unnamed_482 = fragment_unnamed_366.xxx * fragment_unnamed_406.xyz;
					fragment_unnamed_366 = dot(-fragment_unnamed_44.xyz, fragment_unnamed_482);
					fragment_unnamed_493 = fragment_unnamed_366 >= 0.0f;
					if (fragment_unnamed_493)
					{
						fragment_unnamed_498 = -fragment_unnamed_482;
					}
					else
					{
						fragment_unnamed_498 = fragment_unnamed_482;
					}
					fragment_unnamed_482 = fragment_unnamed_498;
					fragment_unnamed_482 = fragment_unnamed_93 + fragment_unnamed_482;
					fragment_unnamed_377 = fragment_unnamed_482.yy * unity_CameraProjection__array[1].xy;
					fragment_unnamed_377 = (unity_CameraProjection__array[0].xy * fragment_unnamed_482.xx) + fragment_unnamed_377;
					fragment_unnamed_377 = (unity_CameraProjection__array[2].xy * fragment_unnamed_482.zz) + fragment_unnamed_377;
					fragment_unnamed_366 = (-fragment_unnamed_482.z) + 1.0f;
					fragment_unnamed_366 = (unity_OrthoParams.w * fragment_unnamed_366) + fragment_unnamed_482.z;
					fragment_unnamed_377 /= fragment_unnamed_366.xx;
					fragment_unnamed_377 += 1.0f.xx;
					float2 fragment_unnamed_552 = fragment_unnamed_377 * 0.5f.xx;
					fragment_unnamed_482.x = fragment_unnamed_552.x;
					fragment_unnamed_482.y = fragment_unnamed_552.y;
					float3 fragment_unnamed_557 = fragment_unnamed_482;
					float2 fragment_unnamed_561 = clamp(fragment_unnamed_557.xy, 0.0f.xx, 1.0f.xx);
					fragment_unnamed_482.x = fragment_unnamed_561.x;
					fragment_unnamed_482.y = fragment_unnamed_561.y;
					float3 fragment_unnamed_566 = fragment_unnamed_482;
					float2 fragment_unnamed_570 = fragment_unnamed_566.xy * _RenderViewportScaleFactor.xx;
					fragment_unnamed_482.x = fragment_unnamed_570.x;
					fragment_unnamed_482.y = fragment_unnamed_570.y;
					fragment_unnamed_406 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_482.xy, 0.0f);
					fragment_unnamed_366 = fragment_unnamed_406.x * _ZBufferParams.x;
					fragment_unnamed_482.x = ((-unity_OrthoParams.w) * fragment_unnamed_366) + 1.0f;
					fragment_unnamed_366 = (fragment_unnamed_144 * fragment_unnamed_366) + _ZBufferParams.y;
					fragment_unnamed_366 = fragment_unnamed_482.x / fragment_unnamed_366;
					fragment_unnamed_601 = bool4(fragment_unnamed_377.xyxx.x < 0.0f.xxxx.x, fragment_unnamed_377.xyxx.y < 0.0f.xxxx.y, fragment_unnamed_377.xyxx.z < 0.0f.xxxx.z, fragment_unnamed_377.xyxx.w < 0.0f.xxxx.w).xy;
					fragment_unnamed_606.x = int((uint(fragment_unnamed_601.y) * 4294967295u) | (uint(fragment_unnamed_601.x) * 4294967295u));
					fragment_unnamed_618 = bool4(2.0f.xxxx.x < fragment_unnamed_377.xyxy.x, 2.0f.xxxx.y < fragment_unnamed_377.xyxy.y, 2.0f.xxxx.z < fragment_unnamed_377.xyxy.z, 2.0f.xxxx.w < fragment_unnamed_377.xyxy.w).xy;
					fragment_unnamed_606.y = int((uint(fragment_unnamed_618.y) * 4294967295u) | (uint(fragment_unnamed_618.x) * 4294967295u));
					fragment_unnamed_606 = int2(uint2(fragment_unnamed_606) & uint2(1u, 1u));
					fragment_unnamed_606.x = fragment_unnamed_606.y + fragment_unnamed_606.x;
					fragment_unnamed_482.x = float(fragment_unnamed_606.x);
					fragment_unnamed_618.x = 9.9999997473787516355514526367188e-06f >= fragment_unnamed_366;
					fragment_unnamed_652 = float(fragment_unnamed_618.x);
					fragment_unnamed_482.x = fragment_unnamed_652 + fragment_unnamed_482.x;
					fragment_unnamed_482.x *= 100000000.0f;
					fragment_unnamed_406.z = (fragment_unnamed_366 * _ProjectionParams.z) + fragment_unnamed_482.x;
					fragment_unnamed_377 += (-unity_CameraProjection__array[2].xy);
					fragment_unnamed_377 += (-1.0f).xx;
					fragment_unnamed_377 /= fragment_unnamed_283;
					fragment_unnamed_366 = (-fragment_unnamed_406.z) + 1.0f;
					fragment_unnamed_366 = (unity_OrthoParams.w * fragment_unnamed_366) + fragment_unnamed_406.z;
					float2 fragment_unnamed_698 = fragment_unnamed_366.xx * fragment_unnamed_377;
					fragment_unnamed_406.x = fragment_unnamed_698.x;
					fragment_unnamed_406.y = fragment_unnamed_698.y;
					fragment_unnamed_482 = (-fragment_unnamed_93) + fragment_unnamed_406.xyz;
					fragment_unnamed_366 = dot(fragment_unnamed_482, fragment_unnamed_44.xyz);
					fragment_unnamed_366 = ((-fragment_unnamed_93.z) * 0.00200000009499490261077880859375f) + fragment_unnamed_366;
					fragment_unnamed_366 = max(fragment_unnamed_366, 0.0f);
					fragment_unnamed_377.x = dot(fragment_unnamed_482, fragment_unnamed_482);
					fragment_unnamed_377.x += 9.9999997473787516355514526367188e-05f;
					fragment_unnamed_366 /= fragment_unnamed_377.x;
					fragment_unnamed_239 += fragment_unnamed_366;
				}
				fragment_unnamed_9.x = fragment_unnamed_239 * _AOParams.y;
				fragment_unnamed_9.x *= _AOParams.x;
				fragment_unnamed_9.x /= _AOParams.w;
				fragment_unnamed_9.x = max(abs(fragment_unnamed_9.x), 1.1920928955078125e-07f);
				fragment_unnamed_9.x = log2(fragment_unnamed_9.x);
				fragment_unnamed_9.x *= 0.60000002384185791015625f;
				fragment_output_0.x = exp2(fragment_unnamed_9.x);
				float3 fragment_unnamed_782 = (fragment_unnamed_44.xyz * 0.5f.xxx) + 0.5f.xxx;
				fragment_output_0.y = fragment_unnamed_782.x;
				fragment_output_0.z = fragment_unnamed_782.y;
				fragment_output_0.w = fragment_unnamed_782.z;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				unity_WorldToCamera__array[0] = float4(unity_WorldToCamera[0][0], unity_WorldToCamera[1][0], unity_WorldToCamera[2][0], unity_WorldToCamera[3][0]);
				unity_WorldToCamera__array[1] = float4(unity_WorldToCamera[0][1], unity_WorldToCamera[1][1], unity_WorldToCamera[2][1], unity_WorldToCamera[3][1]);
				unity_WorldToCamera__array[2] = float4(unity_WorldToCamera[0][2], unity_WorldToCamera[1][2], unity_WorldToCamera[2][2], unity_WorldToCamera[3][2]);
				unity_WorldToCamera__array[3] = float4(unity_WorldToCamera[0][3], unity_WorldToCamera[1][3], unity_WorldToCamera[2][3], unity_WorldToCamera[3][3]);

				unity_CameraProjection__array[0] = float4(unity_CameraProjection[0][0], unity_CameraProjection[1][0], unity_CameraProjection[2][0], unity_CameraProjection[3][0]);
				unity_CameraProjection__array[1] = float4(unity_CameraProjection[0][1], unity_CameraProjection[1][1], unity_CameraProjection[2][1], unity_CameraProjection[3][1]);
				unity_CameraProjection__array[2] = float4(unity_CameraProjection[0][2], unity_CameraProjection[1][2], unity_CameraProjection[2][2], unity_CameraProjection[3][2]);
				unity_CameraProjection__array[3] = float4(unity_CameraProjection[0][3], unity_CameraProjection[1][3], unity_CameraProjection[2][3], unity_CameraProjection[3][3]);

				fragment_input_0 = stage_input.fragment_input_0;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				return stage_output;
			}

			#endif // defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2) && !defined(APPLY_FORWARD_FOG)


			#if defined(FOG_EXP) && !defined(FOG_LINEAR) && !defined(FOG_EXP2) && !defined(APPLY_FORWARD_FOG)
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


			float _RenderViewportScaleFactor;
			float4x4 unity_WorldToCamera; // hlslcc_mtx4x4unity_WorldToCamera
			float4 unity_OrthoParams;
			float4 _ZBufferParams;
			float4 _ProjectionParams;
			float4x4 unity_CameraProjection; // hlslcc_mtx4x4unity_CameraProjection
			float4 _AOParams;
			float4 _ScreenParams;

			static float4 unity_WorldToCamera__array[4];
			static float4 unity_CameraProjection__array[4];
			Texture2D<float4> _CameraGBufferTexture2;
			SamplerState sampler_CameraGBufferTexture2;
			Texture2D<float4> _CameraDepthTexture;
			SamplerState sampler_CameraDepthTexture;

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
			static float4 fragment_unnamed_44;
			static float2 fragment_unnamed_54;
			static bool2 fragment_unnamed_65;
			static float3 fragment_unnamed_93;
			static float fragment_unnamed_144;
			static int2 fragment_unnamed_187;
			static bool2 fragment_unnamed_201;
			static bool fragment_unnamed_234;
			static float fragment_unnamed_239;
			static float2 fragment_unnamed_283;
			static int fragment_unnamed_318;
			static float2 fragment_unnamed_353;
			static float fragment_unnamed_366;
			static float2 fragment_unnamed_377;
			static float4 fragment_unnamed_406;
			static float fragment_unnamed_439;
			static float2 fragment_unnamed_443;
			static float3 fragment_unnamed_482;
			static bool fragment_unnamed_493;
			static bool2 fragment_unnamed_601;
			static int2 fragment_unnamed_606;
			static bool2 fragment_unnamed_618;
			static float fragment_unnamed_652;
			static int fragment_unnamed_790;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.x;
				fragment_unnamed_9.y = fragment_input_0.y;
				float4 fragment_unnamed_22 = fragment_unnamed_9;
				float2 fragment_unnamed_28 = clamp(fragment_unnamed_22.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_9.x = fragment_unnamed_28.x;
				fragment_unnamed_9.y = fragment_unnamed_28.y;
				float4 fragment_unnamed_33 = fragment_unnamed_9;
				float2 fragment_unnamed_39 = fragment_unnamed_33.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_9.x = fragment_unnamed_39.x;
				fragment_unnamed_9.y = fragment_unnamed_39.y;
				fragment_unnamed_44 = _CameraGBufferTexture2.Sample(sampler_CameraGBufferTexture2, fragment_unnamed_9.xy);
				fragment_unnamed_54.x = dot(fragment_unnamed_44.xyz, fragment_unnamed_44.xyz);
				fragment_unnamed_65.x = fragment_unnamed_54.x != 0.0f;
				fragment_unnamed_54.x = fragment_unnamed_65.x ? (-1.0f) : (-0.0f);
				float4 fragment_unnamed_77 = fragment_unnamed_44;
				float3 fragment_unnamed_84 = (fragment_unnamed_77.xyz * 2.0f.xxx) + fragment_unnamed_54.xxx;
				fragment_unnamed_44.x = fragment_unnamed_84.x;
				fragment_unnamed_44.y = fragment_unnamed_84.y;
				fragment_unnamed_44.z = fragment_unnamed_84.z;
				fragment_unnamed_93 = fragment_unnamed_44.yyy * unity_WorldToCamera__array[1].xyz;
				float4 fragment_unnamed_111 = fragment_unnamed_44;
				float3 fragment_unnamed_115 = (unity_WorldToCamera__array[0].xyz * fragment_unnamed_111.xxx) + fragment_unnamed_93;
				fragment_unnamed_44.x = fragment_unnamed_115.x;
				fragment_unnamed_44.y = fragment_unnamed_115.y;
				fragment_unnamed_44.w = fragment_unnamed_115.z;
				float4 fragment_unnamed_127 = fragment_unnamed_44;
				float4 fragment_unnamed_130 = fragment_unnamed_44;
				float3 fragment_unnamed_132 = (unity_WorldToCamera__array[2].xyz * fragment_unnamed_127.zzz) + fragment_unnamed_130.xyw;
				fragment_unnamed_44.x = fragment_unnamed_132.x;
				fragment_unnamed_44.y = fragment_unnamed_132.y;
				fragment_unnamed_44.z = fragment_unnamed_132.z;
				fragment_unnamed_9 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_9.xy, 0.0f);
				fragment_unnamed_144 = (-unity_OrthoParams.w) + 1.0f;
				fragment_unnamed_9.x *= _ZBufferParams.x;
				fragment_unnamed_54.x = ((-unity_OrthoParams.w) * fragment_unnamed_9.x) + 1.0f;
				fragment_unnamed_9.x = (fragment_unnamed_144 * fragment_unnamed_9.x) + _ZBufferParams.y;
				fragment_unnamed_9.x = fragment_unnamed_54.x / fragment_unnamed_9.x;
				fragment_unnamed_65 = bool4(fragment_input_0.xyxy.x < 0.0f.xxxx.x, fragment_input_0.xyxy.y < 0.0f.xxxx.y, fragment_input_0.xyxy.z < 0.0f.xxxx.z, fragment_input_0.xyxy.w < 0.0f.xxxx.w).xy;
				fragment_unnamed_187.x = int((uint(fragment_unnamed_65.y) * 4294967295u) | (uint(fragment_unnamed_65.x) * 4294967295u));
				fragment_unnamed_201 = bool4(float4(1.0f, 1.0f, 0.0f, 0.0f).x < fragment_input_0.xyxx.x, float4(1.0f, 1.0f, 0.0f, 0.0f).y < fragment_input_0.xyxx.y, float4(1.0f, 1.0f, 0.0f, 0.0f).z < fragment_input_0.xyxx.z, float4(1.0f, 1.0f, 0.0f, 0.0f).w < fragment_input_0.xyxx.w).xy;
				fragment_unnamed_187.y = int((uint(fragment_unnamed_201.y) * 4294967295u) | (uint(fragment_unnamed_201.x) * 4294967295u));
				fragment_unnamed_187 = int2(uint2(fragment_unnamed_187) & uint2(1u, 1u));
				fragment_unnamed_187.x = fragment_unnamed_187.y + fragment_unnamed_187.x;
				fragment_unnamed_54.x = float(fragment_unnamed_187.x);
				fragment_unnamed_234 = 9.9999997473787516355514526367188e-06f >= fragment_unnamed_9.x;
				fragment_unnamed_239 = float(fragment_unnamed_234);
				fragment_unnamed_54.x = fragment_unnamed_239 + fragment_unnamed_54.x;
				fragment_unnamed_54.x *= 100000000.0f;
				fragment_unnamed_93.z = (fragment_unnamed_9.x * _ProjectionParams.z) + fragment_unnamed_54.x;
				float2 fragment_unnamed_266 = (fragment_input_0 * 2.0f.xx) + (-1.0f).xx;
				fragment_unnamed_9.x = fragment_unnamed_266.x;
				fragment_unnamed_9.z = fragment_unnamed_266.y;
				float4 fragment_unnamed_271 = fragment_unnamed_9;
				float2 fragment_unnamed_278 = fragment_unnamed_271.xz + (-unity_CameraProjection__array[2].xy);
				fragment_unnamed_9.x = fragment_unnamed_278.x;
				fragment_unnamed_9.z = fragment_unnamed_278.y;
				fragment_unnamed_283.x = unity_CameraProjection__array[0].x;
				fragment_unnamed_283.y = unity_CameraProjection__array[1].y;
				float4 fragment_unnamed_290 = fragment_unnamed_9;
				float2 fragment_unnamed_293 = fragment_unnamed_290.xz / fragment_unnamed_283;
				fragment_unnamed_9.x = fragment_unnamed_293.x;
				fragment_unnamed_9.z = fragment_unnamed_293.y;
				fragment_unnamed_239 = (-fragment_unnamed_93.z) + 1.0f;
				fragment_unnamed_239 = (unity_OrthoParams.w * fragment_unnamed_239) + fragment_unnamed_93.z;
				float2 fragment_unnamed_313 = fragment_unnamed_239.xx * fragment_unnamed_9.xz;
				fragment_unnamed_93.x = fragment_unnamed_313.x;
				fragment_unnamed_93.y = fragment_unnamed_313.y;
				fragment_unnamed_318 = int(_AOParams.w);
				fragment_unnamed_54 = fragment_input_0 * _AOParams.zz;
				fragment_unnamed_54 *= _ScreenParams.xy;
				fragment_unnamed_54 = floor(fragment_unnamed_54);
				fragment_unnamed_54.x = dot(float2(0.067110560834407806396484375f, 0.005837149918079376220703125f), fragment_unnamed_54);
				fragment_unnamed_54.x = frac(fragment_unnamed_54.x);
				fragment_unnamed_54.x *= 52.98291778564453125f;
				fragment_unnamed_54.x = frac(fragment_unnamed_54.x);
				fragment_unnamed_353.x = 12.98980045318603515625f;
				fragment_unnamed_239 = 0.0f;
				float3 fragment_unnamed_498;
				for (int fragment_unnamed_357 = 0; fragment_unnamed_357 < fragment_unnamed_318; fragment_unnamed_357++)
				{
					fragment_unnamed_366 = float(fragment_unnamed_357);
					fragment_unnamed_353.y = (fragment_input_0.x * 1.0000000133514319600180897396058e-10f) + fragment_unnamed_366;
					fragment_unnamed_377.x = fragment_unnamed_353.y * 78.233001708984375f;
					fragment_unnamed_377.x = sin(fragment_unnamed_377.x);
					fragment_unnamed_377.x *= 43758.546875f;
					fragment_unnamed_377.x = frac(fragment_unnamed_377.x);
					fragment_unnamed_377.x = fragment_unnamed_54.x + fragment_unnamed_377.x;
					fragment_unnamed_377.x = frac(fragment_unnamed_377.x);
					fragment_unnamed_406.z = (fragment_unnamed_377.x * 2.0f) + (-1.0f);
					fragment_unnamed_377.x = dot(fragment_unnamed_353, float2(1.0f, 78.233001708984375f));
					fragment_unnamed_377.x = sin(fragment_unnamed_377.x);
					fragment_unnamed_377.x *= 43758.546875f;
					fragment_unnamed_377.x = frac(fragment_unnamed_377.x);
					fragment_unnamed_377.x = fragment_unnamed_54.x + fragment_unnamed_377.x;
					fragment_unnamed_377.x *= 6.283185482025146484375f;
					fragment_unnamed_439 = sin(fragment_unnamed_377.x);
					fragment_unnamed_443.x = cos(fragment_unnamed_377.x);
					fragment_unnamed_377.x = ((-fragment_unnamed_406.z) * fragment_unnamed_406.z) + 1.0f;
					fragment_unnamed_377.x = sqrt(fragment_unnamed_377.x);
					fragment_unnamed_443.y = fragment_unnamed_439;
					float2 fragment_unnamed_465 = fragment_unnamed_377.xx * fragment_unnamed_443;
					fragment_unnamed_406.x = fragment_unnamed_465.x;
					fragment_unnamed_406.y = fragment_unnamed_465.y;
					fragment_unnamed_366 += 1.0f;
					fragment_unnamed_366 /= _AOParams.w;
					fragment_unnamed_366 = sqrt(fragment_unnamed_366);
					fragment_unnamed_366 *= _AOParams.y;
					fragment_unnamed_482 = fragment_unnamed_366.xxx * fragment_unnamed_406.xyz;
					fragment_unnamed_366 = dot(-fragment_unnamed_44.xyz, fragment_unnamed_482);
					fragment_unnamed_493 = fragment_unnamed_366 >= 0.0f;
					if (fragment_unnamed_493)
					{
						fragment_unnamed_498 = -fragment_unnamed_482;
					}
					else
					{
						fragment_unnamed_498 = fragment_unnamed_482;
					}
					fragment_unnamed_482 = fragment_unnamed_498;
					fragment_unnamed_482 = fragment_unnamed_93 + fragment_unnamed_482;
					fragment_unnamed_377 = fragment_unnamed_482.yy * unity_CameraProjection__array[1].xy;
					fragment_unnamed_377 = (unity_CameraProjection__array[0].xy * fragment_unnamed_482.xx) + fragment_unnamed_377;
					fragment_unnamed_377 = (unity_CameraProjection__array[2].xy * fragment_unnamed_482.zz) + fragment_unnamed_377;
					fragment_unnamed_366 = (-fragment_unnamed_482.z) + 1.0f;
					fragment_unnamed_366 = (unity_OrthoParams.w * fragment_unnamed_366) + fragment_unnamed_482.z;
					fragment_unnamed_377 /= fragment_unnamed_366.xx;
					fragment_unnamed_377 += 1.0f.xx;
					float2 fragment_unnamed_552 = fragment_unnamed_377 * 0.5f.xx;
					fragment_unnamed_482.x = fragment_unnamed_552.x;
					fragment_unnamed_482.y = fragment_unnamed_552.y;
					float3 fragment_unnamed_557 = fragment_unnamed_482;
					float2 fragment_unnamed_561 = clamp(fragment_unnamed_557.xy, 0.0f.xx, 1.0f.xx);
					fragment_unnamed_482.x = fragment_unnamed_561.x;
					fragment_unnamed_482.y = fragment_unnamed_561.y;
					float3 fragment_unnamed_566 = fragment_unnamed_482;
					float2 fragment_unnamed_570 = fragment_unnamed_566.xy * _RenderViewportScaleFactor.xx;
					fragment_unnamed_482.x = fragment_unnamed_570.x;
					fragment_unnamed_482.y = fragment_unnamed_570.y;
					fragment_unnamed_406 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_482.xy, 0.0f);
					fragment_unnamed_366 = fragment_unnamed_406.x * _ZBufferParams.x;
					fragment_unnamed_482.x = ((-unity_OrthoParams.w) * fragment_unnamed_366) + 1.0f;
					fragment_unnamed_366 = (fragment_unnamed_144 * fragment_unnamed_366) + _ZBufferParams.y;
					fragment_unnamed_366 = fragment_unnamed_482.x / fragment_unnamed_366;
					fragment_unnamed_601 = bool4(fragment_unnamed_377.xyxx.x < 0.0f.xxxx.x, fragment_unnamed_377.xyxx.y < 0.0f.xxxx.y, fragment_unnamed_377.xyxx.z < 0.0f.xxxx.z, fragment_unnamed_377.xyxx.w < 0.0f.xxxx.w).xy;
					fragment_unnamed_606.x = int((uint(fragment_unnamed_601.y) * 4294967295u) | (uint(fragment_unnamed_601.x) * 4294967295u));
					fragment_unnamed_618 = bool4(2.0f.xxxx.x < fragment_unnamed_377.xyxy.x, 2.0f.xxxx.y < fragment_unnamed_377.xyxy.y, 2.0f.xxxx.z < fragment_unnamed_377.xyxy.z, 2.0f.xxxx.w < fragment_unnamed_377.xyxy.w).xy;
					fragment_unnamed_606.y = int((uint(fragment_unnamed_618.y) * 4294967295u) | (uint(fragment_unnamed_618.x) * 4294967295u));
					fragment_unnamed_606 = int2(uint2(fragment_unnamed_606) & uint2(1u, 1u));
					fragment_unnamed_606.x = fragment_unnamed_606.y + fragment_unnamed_606.x;
					fragment_unnamed_482.x = float(fragment_unnamed_606.x);
					fragment_unnamed_618.x = 9.9999997473787516355514526367188e-06f >= fragment_unnamed_366;
					fragment_unnamed_652 = float(fragment_unnamed_618.x);
					fragment_unnamed_482.x = fragment_unnamed_652 + fragment_unnamed_482.x;
					fragment_unnamed_482.x *= 100000000.0f;
					fragment_unnamed_406.z = (fragment_unnamed_366 * _ProjectionParams.z) + fragment_unnamed_482.x;
					fragment_unnamed_377 += (-unity_CameraProjection__array[2].xy);
					fragment_unnamed_377 += (-1.0f).xx;
					fragment_unnamed_377 /= fragment_unnamed_283;
					fragment_unnamed_366 = (-fragment_unnamed_406.z) + 1.0f;
					fragment_unnamed_366 = (unity_OrthoParams.w * fragment_unnamed_366) + fragment_unnamed_406.z;
					float2 fragment_unnamed_698 = fragment_unnamed_366.xx * fragment_unnamed_377;
					fragment_unnamed_406.x = fragment_unnamed_698.x;
					fragment_unnamed_406.y = fragment_unnamed_698.y;
					fragment_unnamed_482 = (-fragment_unnamed_93) + fragment_unnamed_406.xyz;
					fragment_unnamed_366 = dot(fragment_unnamed_482, fragment_unnamed_44.xyz);
					fragment_unnamed_366 = ((-fragment_unnamed_93.z) * 0.00200000009499490261077880859375f) + fragment_unnamed_366;
					fragment_unnamed_366 = max(fragment_unnamed_366, 0.0f);
					fragment_unnamed_377.x = dot(fragment_unnamed_482, fragment_unnamed_482);
					fragment_unnamed_377.x += 9.9999997473787516355514526367188e-05f;
					fragment_unnamed_366 /= fragment_unnamed_377.x;
					fragment_unnamed_239 += fragment_unnamed_366;
				}
				fragment_unnamed_9.x = fragment_unnamed_239 * _AOParams.y;
				fragment_unnamed_9.x *= _AOParams.x;
				fragment_unnamed_9.x /= _AOParams.w;
				fragment_unnamed_9.x = max(abs(fragment_unnamed_9.x), 1.1920928955078125e-07f);
				fragment_unnamed_9.x = log2(fragment_unnamed_9.x);
				fragment_unnamed_9.x *= 0.60000002384185791015625f;
				fragment_output_0.x = exp2(fragment_unnamed_9.x);
				float3 fragment_unnamed_782 = (fragment_unnamed_44.xyz * 0.5f.xxx) + 0.5f.xxx;
				fragment_output_0.y = fragment_unnamed_782.x;
				fragment_output_0.z = fragment_unnamed_782.y;
				fragment_output_0.w = fragment_unnamed_782.z;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				unity_WorldToCamera__array[0] = float4(unity_WorldToCamera[0][0], unity_WorldToCamera[1][0], unity_WorldToCamera[2][0], unity_WorldToCamera[3][0]);
				unity_WorldToCamera__array[1] = float4(unity_WorldToCamera[0][1], unity_WorldToCamera[1][1], unity_WorldToCamera[2][1], unity_WorldToCamera[3][1]);
				unity_WorldToCamera__array[2] = float4(unity_WorldToCamera[0][2], unity_WorldToCamera[1][2], unity_WorldToCamera[2][2], unity_WorldToCamera[3][2]);
				unity_WorldToCamera__array[3] = float4(unity_WorldToCamera[0][3], unity_WorldToCamera[1][3], unity_WorldToCamera[2][3], unity_WorldToCamera[3][3]);

				unity_CameraProjection__array[0] = float4(unity_CameraProjection[0][0], unity_CameraProjection[1][0], unity_CameraProjection[2][0], unity_CameraProjection[3][0]);
				unity_CameraProjection__array[1] = float4(unity_CameraProjection[0][1], unity_CameraProjection[1][1], unity_CameraProjection[2][1], unity_CameraProjection[3][1]);
				unity_CameraProjection__array[2] = float4(unity_CameraProjection[0][2], unity_CameraProjection[1][2], unity_CameraProjection[2][2], unity_CameraProjection[3][2]);
				unity_CameraProjection__array[3] = float4(unity_CameraProjection[0][3], unity_CameraProjection[1][3], unity_CameraProjection[2][3], unity_CameraProjection[3][3]);

				fragment_input_0 = stage_input.fragment_input_0;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				return stage_output;
			}

			#endif // defined(FOG_EXP) && !defined(FOG_LINEAR) && !defined(FOG_EXP2) && !defined(APPLY_FORWARD_FOG)


			#if defined(FOG_EXP2) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(APPLY_FORWARD_FOG)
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


			float _RenderViewportScaleFactor;
			float4x4 unity_WorldToCamera; // hlslcc_mtx4x4unity_WorldToCamera
			float4 unity_OrthoParams;
			float4 _ZBufferParams;
			float4 _ProjectionParams;
			float4x4 unity_CameraProjection; // hlslcc_mtx4x4unity_CameraProjection
			float4 _AOParams;
			float4 _ScreenParams;

			static float4 unity_WorldToCamera__array[4];
			static float4 unity_CameraProjection__array[4];
			Texture2D<float4> _CameraGBufferTexture2;
			SamplerState sampler_CameraGBufferTexture2;
			Texture2D<float4> _CameraDepthTexture;
			SamplerState sampler_CameraDepthTexture;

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
			static float4 fragment_unnamed_44;
			static float2 fragment_unnamed_54;
			static bool2 fragment_unnamed_65;
			static float3 fragment_unnamed_93;
			static float fragment_unnamed_144;
			static int2 fragment_unnamed_187;
			static bool2 fragment_unnamed_201;
			static bool fragment_unnamed_234;
			static float fragment_unnamed_239;
			static float2 fragment_unnamed_283;
			static int fragment_unnamed_318;
			static float2 fragment_unnamed_353;
			static float fragment_unnamed_366;
			static float2 fragment_unnamed_377;
			static float4 fragment_unnamed_406;
			static float fragment_unnamed_439;
			static float2 fragment_unnamed_443;
			static float3 fragment_unnamed_482;
			static bool fragment_unnamed_493;
			static bool2 fragment_unnamed_601;
			static int2 fragment_unnamed_606;
			static bool2 fragment_unnamed_618;
			static float fragment_unnamed_652;
			static int fragment_unnamed_790;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.x;
				fragment_unnamed_9.y = fragment_input_0.y;
				float4 fragment_unnamed_22 = fragment_unnamed_9;
				float2 fragment_unnamed_28 = clamp(fragment_unnamed_22.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_9.x = fragment_unnamed_28.x;
				fragment_unnamed_9.y = fragment_unnamed_28.y;
				float4 fragment_unnamed_33 = fragment_unnamed_9;
				float2 fragment_unnamed_39 = fragment_unnamed_33.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_9.x = fragment_unnamed_39.x;
				fragment_unnamed_9.y = fragment_unnamed_39.y;
				fragment_unnamed_44 = _CameraGBufferTexture2.Sample(sampler_CameraGBufferTexture2, fragment_unnamed_9.xy);
				fragment_unnamed_54.x = dot(fragment_unnamed_44.xyz, fragment_unnamed_44.xyz);
				fragment_unnamed_65.x = fragment_unnamed_54.x != 0.0f;
				fragment_unnamed_54.x = fragment_unnamed_65.x ? (-1.0f) : (-0.0f);
				float4 fragment_unnamed_77 = fragment_unnamed_44;
				float3 fragment_unnamed_84 = (fragment_unnamed_77.xyz * 2.0f.xxx) + fragment_unnamed_54.xxx;
				fragment_unnamed_44.x = fragment_unnamed_84.x;
				fragment_unnamed_44.y = fragment_unnamed_84.y;
				fragment_unnamed_44.z = fragment_unnamed_84.z;
				fragment_unnamed_93 = fragment_unnamed_44.yyy * unity_WorldToCamera__array[1].xyz;
				float4 fragment_unnamed_111 = fragment_unnamed_44;
				float3 fragment_unnamed_115 = (unity_WorldToCamera__array[0].xyz * fragment_unnamed_111.xxx) + fragment_unnamed_93;
				fragment_unnamed_44.x = fragment_unnamed_115.x;
				fragment_unnamed_44.y = fragment_unnamed_115.y;
				fragment_unnamed_44.w = fragment_unnamed_115.z;
				float4 fragment_unnamed_127 = fragment_unnamed_44;
				float4 fragment_unnamed_130 = fragment_unnamed_44;
				float3 fragment_unnamed_132 = (unity_WorldToCamera__array[2].xyz * fragment_unnamed_127.zzz) + fragment_unnamed_130.xyw;
				fragment_unnamed_44.x = fragment_unnamed_132.x;
				fragment_unnamed_44.y = fragment_unnamed_132.y;
				fragment_unnamed_44.z = fragment_unnamed_132.z;
				fragment_unnamed_9 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_9.xy, 0.0f);
				fragment_unnamed_144 = (-unity_OrthoParams.w) + 1.0f;
				fragment_unnamed_9.x *= _ZBufferParams.x;
				fragment_unnamed_54.x = ((-unity_OrthoParams.w) * fragment_unnamed_9.x) + 1.0f;
				fragment_unnamed_9.x = (fragment_unnamed_144 * fragment_unnamed_9.x) + _ZBufferParams.y;
				fragment_unnamed_9.x = fragment_unnamed_54.x / fragment_unnamed_9.x;
				fragment_unnamed_65 = bool4(fragment_input_0.xyxy.x < 0.0f.xxxx.x, fragment_input_0.xyxy.y < 0.0f.xxxx.y, fragment_input_0.xyxy.z < 0.0f.xxxx.z, fragment_input_0.xyxy.w < 0.0f.xxxx.w).xy;
				fragment_unnamed_187.x = int((uint(fragment_unnamed_65.y) * 4294967295u) | (uint(fragment_unnamed_65.x) * 4294967295u));
				fragment_unnamed_201 = bool4(float4(1.0f, 1.0f, 0.0f, 0.0f).x < fragment_input_0.xyxx.x, float4(1.0f, 1.0f, 0.0f, 0.0f).y < fragment_input_0.xyxx.y, float4(1.0f, 1.0f, 0.0f, 0.0f).z < fragment_input_0.xyxx.z, float4(1.0f, 1.0f, 0.0f, 0.0f).w < fragment_input_0.xyxx.w).xy;
				fragment_unnamed_187.y = int((uint(fragment_unnamed_201.y) * 4294967295u) | (uint(fragment_unnamed_201.x) * 4294967295u));
				fragment_unnamed_187 = int2(uint2(fragment_unnamed_187) & uint2(1u, 1u));
				fragment_unnamed_187.x = fragment_unnamed_187.y + fragment_unnamed_187.x;
				fragment_unnamed_54.x = float(fragment_unnamed_187.x);
				fragment_unnamed_234 = 9.9999997473787516355514526367188e-06f >= fragment_unnamed_9.x;
				fragment_unnamed_239 = float(fragment_unnamed_234);
				fragment_unnamed_54.x = fragment_unnamed_239 + fragment_unnamed_54.x;
				fragment_unnamed_54.x *= 100000000.0f;
				fragment_unnamed_93.z = (fragment_unnamed_9.x * _ProjectionParams.z) + fragment_unnamed_54.x;
				float2 fragment_unnamed_266 = (fragment_input_0 * 2.0f.xx) + (-1.0f).xx;
				fragment_unnamed_9.x = fragment_unnamed_266.x;
				fragment_unnamed_9.z = fragment_unnamed_266.y;
				float4 fragment_unnamed_271 = fragment_unnamed_9;
				float2 fragment_unnamed_278 = fragment_unnamed_271.xz + (-unity_CameraProjection__array[2].xy);
				fragment_unnamed_9.x = fragment_unnamed_278.x;
				fragment_unnamed_9.z = fragment_unnamed_278.y;
				fragment_unnamed_283.x = unity_CameraProjection__array[0].x;
				fragment_unnamed_283.y = unity_CameraProjection__array[1].y;
				float4 fragment_unnamed_290 = fragment_unnamed_9;
				float2 fragment_unnamed_293 = fragment_unnamed_290.xz / fragment_unnamed_283;
				fragment_unnamed_9.x = fragment_unnamed_293.x;
				fragment_unnamed_9.z = fragment_unnamed_293.y;
				fragment_unnamed_239 = (-fragment_unnamed_93.z) + 1.0f;
				fragment_unnamed_239 = (unity_OrthoParams.w * fragment_unnamed_239) + fragment_unnamed_93.z;
				float2 fragment_unnamed_313 = fragment_unnamed_239.xx * fragment_unnamed_9.xz;
				fragment_unnamed_93.x = fragment_unnamed_313.x;
				fragment_unnamed_93.y = fragment_unnamed_313.y;
				fragment_unnamed_318 = int(_AOParams.w);
				fragment_unnamed_54 = fragment_input_0 * _AOParams.zz;
				fragment_unnamed_54 *= _ScreenParams.xy;
				fragment_unnamed_54 = floor(fragment_unnamed_54);
				fragment_unnamed_54.x = dot(float2(0.067110560834407806396484375f, 0.005837149918079376220703125f), fragment_unnamed_54);
				fragment_unnamed_54.x = frac(fragment_unnamed_54.x);
				fragment_unnamed_54.x *= 52.98291778564453125f;
				fragment_unnamed_54.x = frac(fragment_unnamed_54.x);
				fragment_unnamed_353.x = 12.98980045318603515625f;
				fragment_unnamed_239 = 0.0f;
				float3 fragment_unnamed_498;
				for (int fragment_unnamed_357 = 0; fragment_unnamed_357 < fragment_unnamed_318; fragment_unnamed_357++)
				{
					fragment_unnamed_366 = float(fragment_unnamed_357);
					fragment_unnamed_353.y = (fragment_input_0.x * 1.0000000133514319600180897396058e-10f) + fragment_unnamed_366;
					fragment_unnamed_377.x = fragment_unnamed_353.y * 78.233001708984375f;
					fragment_unnamed_377.x = sin(fragment_unnamed_377.x);
					fragment_unnamed_377.x *= 43758.546875f;
					fragment_unnamed_377.x = frac(fragment_unnamed_377.x);
					fragment_unnamed_377.x = fragment_unnamed_54.x + fragment_unnamed_377.x;
					fragment_unnamed_377.x = frac(fragment_unnamed_377.x);
					fragment_unnamed_406.z = (fragment_unnamed_377.x * 2.0f) + (-1.0f);
					fragment_unnamed_377.x = dot(fragment_unnamed_353, float2(1.0f, 78.233001708984375f));
					fragment_unnamed_377.x = sin(fragment_unnamed_377.x);
					fragment_unnamed_377.x *= 43758.546875f;
					fragment_unnamed_377.x = frac(fragment_unnamed_377.x);
					fragment_unnamed_377.x = fragment_unnamed_54.x + fragment_unnamed_377.x;
					fragment_unnamed_377.x *= 6.283185482025146484375f;
					fragment_unnamed_439 = sin(fragment_unnamed_377.x);
					fragment_unnamed_443.x = cos(fragment_unnamed_377.x);
					fragment_unnamed_377.x = ((-fragment_unnamed_406.z) * fragment_unnamed_406.z) + 1.0f;
					fragment_unnamed_377.x = sqrt(fragment_unnamed_377.x);
					fragment_unnamed_443.y = fragment_unnamed_439;
					float2 fragment_unnamed_465 = fragment_unnamed_377.xx * fragment_unnamed_443;
					fragment_unnamed_406.x = fragment_unnamed_465.x;
					fragment_unnamed_406.y = fragment_unnamed_465.y;
					fragment_unnamed_366 += 1.0f;
					fragment_unnamed_366 /= _AOParams.w;
					fragment_unnamed_366 = sqrt(fragment_unnamed_366);
					fragment_unnamed_366 *= _AOParams.y;
					fragment_unnamed_482 = fragment_unnamed_366.xxx * fragment_unnamed_406.xyz;
					fragment_unnamed_366 = dot(-fragment_unnamed_44.xyz, fragment_unnamed_482);
					fragment_unnamed_493 = fragment_unnamed_366 >= 0.0f;
					if (fragment_unnamed_493)
					{
						fragment_unnamed_498 = -fragment_unnamed_482;
					}
					else
					{
						fragment_unnamed_498 = fragment_unnamed_482;
					}
					fragment_unnamed_482 = fragment_unnamed_498;
					fragment_unnamed_482 = fragment_unnamed_93 + fragment_unnamed_482;
					fragment_unnamed_377 = fragment_unnamed_482.yy * unity_CameraProjection__array[1].xy;
					fragment_unnamed_377 = (unity_CameraProjection__array[0].xy * fragment_unnamed_482.xx) + fragment_unnamed_377;
					fragment_unnamed_377 = (unity_CameraProjection__array[2].xy * fragment_unnamed_482.zz) + fragment_unnamed_377;
					fragment_unnamed_366 = (-fragment_unnamed_482.z) + 1.0f;
					fragment_unnamed_366 = (unity_OrthoParams.w * fragment_unnamed_366) + fragment_unnamed_482.z;
					fragment_unnamed_377 /= fragment_unnamed_366.xx;
					fragment_unnamed_377 += 1.0f.xx;
					float2 fragment_unnamed_552 = fragment_unnamed_377 * 0.5f.xx;
					fragment_unnamed_482.x = fragment_unnamed_552.x;
					fragment_unnamed_482.y = fragment_unnamed_552.y;
					float3 fragment_unnamed_557 = fragment_unnamed_482;
					float2 fragment_unnamed_561 = clamp(fragment_unnamed_557.xy, 0.0f.xx, 1.0f.xx);
					fragment_unnamed_482.x = fragment_unnamed_561.x;
					fragment_unnamed_482.y = fragment_unnamed_561.y;
					float3 fragment_unnamed_566 = fragment_unnamed_482;
					float2 fragment_unnamed_570 = fragment_unnamed_566.xy * _RenderViewportScaleFactor.xx;
					fragment_unnamed_482.x = fragment_unnamed_570.x;
					fragment_unnamed_482.y = fragment_unnamed_570.y;
					fragment_unnamed_406 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_482.xy, 0.0f);
					fragment_unnamed_366 = fragment_unnamed_406.x * _ZBufferParams.x;
					fragment_unnamed_482.x = ((-unity_OrthoParams.w) * fragment_unnamed_366) + 1.0f;
					fragment_unnamed_366 = (fragment_unnamed_144 * fragment_unnamed_366) + _ZBufferParams.y;
					fragment_unnamed_366 = fragment_unnamed_482.x / fragment_unnamed_366;
					fragment_unnamed_601 = bool4(fragment_unnamed_377.xyxx.x < 0.0f.xxxx.x, fragment_unnamed_377.xyxx.y < 0.0f.xxxx.y, fragment_unnamed_377.xyxx.z < 0.0f.xxxx.z, fragment_unnamed_377.xyxx.w < 0.0f.xxxx.w).xy;
					fragment_unnamed_606.x = int((uint(fragment_unnamed_601.y) * 4294967295u) | (uint(fragment_unnamed_601.x) * 4294967295u));
					fragment_unnamed_618 = bool4(2.0f.xxxx.x < fragment_unnamed_377.xyxy.x, 2.0f.xxxx.y < fragment_unnamed_377.xyxy.y, 2.0f.xxxx.z < fragment_unnamed_377.xyxy.z, 2.0f.xxxx.w < fragment_unnamed_377.xyxy.w).xy;
					fragment_unnamed_606.y = int((uint(fragment_unnamed_618.y) * 4294967295u) | (uint(fragment_unnamed_618.x) * 4294967295u));
					fragment_unnamed_606 = int2(uint2(fragment_unnamed_606) & uint2(1u, 1u));
					fragment_unnamed_606.x = fragment_unnamed_606.y + fragment_unnamed_606.x;
					fragment_unnamed_482.x = float(fragment_unnamed_606.x);
					fragment_unnamed_618.x = 9.9999997473787516355514526367188e-06f >= fragment_unnamed_366;
					fragment_unnamed_652 = float(fragment_unnamed_618.x);
					fragment_unnamed_482.x = fragment_unnamed_652 + fragment_unnamed_482.x;
					fragment_unnamed_482.x *= 100000000.0f;
					fragment_unnamed_406.z = (fragment_unnamed_366 * _ProjectionParams.z) + fragment_unnamed_482.x;
					fragment_unnamed_377 += (-unity_CameraProjection__array[2].xy);
					fragment_unnamed_377 += (-1.0f).xx;
					fragment_unnamed_377 /= fragment_unnamed_283;
					fragment_unnamed_366 = (-fragment_unnamed_406.z) + 1.0f;
					fragment_unnamed_366 = (unity_OrthoParams.w * fragment_unnamed_366) + fragment_unnamed_406.z;
					float2 fragment_unnamed_698 = fragment_unnamed_366.xx * fragment_unnamed_377;
					fragment_unnamed_406.x = fragment_unnamed_698.x;
					fragment_unnamed_406.y = fragment_unnamed_698.y;
					fragment_unnamed_482 = (-fragment_unnamed_93) + fragment_unnamed_406.xyz;
					fragment_unnamed_366 = dot(fragment_unnamed_482, fragment_unnamed_44.xyz);
					fragment_unnamed_366 = ((-fragment_unnamed_93.z) * 0.00200000009499490261077880859375f) + fragment_unnamed_366;
					fragment_unnamed_366 = max(fragment_unnamed_366, 0.0f);
					fragment_unnamed_377.x = dot(fragment_unnamed_482, fragment_unnamed_482);
					fragment_unnamed_377.x += 9.9999997473787516355514526367188e-05f;
					fragment_unnamed_366 /= fragment_unnamed_377.x;
					fragment_unnamed_239 += fragment_unnamed_366;
				}
				fragment_unnamed_9.x = fragment_unnamed_239 * _AOParams.y;
				fragment_unnamed_9.x *= _AOParams.x;
				fragment_unnamed_9.x /= _AOParams.w;
				fragment_unnamed_9.x = max(abs(fragment_unnamed_9.x), 1.1920928955078125e-07f);
				fragment_unnamed_9.x = log2(fragment_unnamed_9.x);
				fragment_unnamed_9.x *= 0.60000002384185791015625f;
				fragment_output_0.x = exp2(fragment_unnamed_9.x);
				float3 fragment_unnamed_782 = (fragment_unnamed_44.xyz * 0.5f.xxx) + 0.5f.xxx;
				fragment_output_0.y = fragment_unnamed_782.x;
				fragment_output_0.z = fragment_unnamed_782.y;
				fragment_output_0.w = fragment_unnamed_782.z;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				unity_WorldToCamera__array[0] = float4(unity_WorldToCamera[0][0], unity_WorldToCamera[1][0], unity_WorldToCamera[2][0], unity_WorldToCamera[3][0]);
				unity_WorldToCamera__array[1] = float4(unity_WorldToCamera[0][1], unity_WorldToCamera[1][1], unity_WorldToCamera[2][1], unity_WorldToCamera[3][1]);
				unity_WorldToCamera__array[2] = float4(unity_WorldToCamera[0][2], unity_WorldToCamera[1][2], unity_WorldToCamera[2][2], unity_WorldToCamera[3][2]);
				unity_WorldToCamera__array[3] = float4(unity_WorldToCamera[0][3], unity_WorldToCamera[1][3], unity_WorldToCamera[2][3], unity_WorldToCamera[3][3]);

				unity_CameraProjection__array[0] = float4(unity_CameraProjection[0][0], unity_CameraProjection[1][0], unity_CameraProjection[2][0], unity_CameraProjection[3][0]);
				unity_CameraProjection__array[1] = float4(unity_CameraProjection[0][1], unity_CameraProjection[1][1], unity_CameraProjection[2][1], unity_CameraProjection[3][1]);
				unity_CameraProjection__array[2] = float4(unity_CameraProjection[0][2], unity_CameraProjection[1][2], unity_CameraProjection[2][2], unity_CameraProjection[3][2]);
				unity_CameraProjection__array[3] = float4(unity_CameraProjection[0][3], unity_CameraProjection[1][3], unity_CameraProjection[2][3], unity_CameraProjection[3][3]);

				fragment_input_0 = stage_input.fragment_input_0;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				return stage_output;
			}

			#endif // defined(FOG_EXP2) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(APPLY_FORWARD_FOG)


			#if defined(APPLY_FORWARD_FOG) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)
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


			float _RenderViewportScaleFactor;
			float4x4 unity_WorldToCamera; // hlslcc_mtx4x4unity_WorldToCamera
			float4 unity_OrthoParams;
			float4 _ZBufferParams;
			float4 _ProjectionParams;
			float4x4 unity_CameraProjection; // hlslcc_mtx4x4unity_CameraProjection
			float4 _AOParams;
			float4 _ScreenParams;
			float3 _FogParams;

			static float4 unity_WorldToCamera__array[4];
			static float4 unity_CameraProjection__array[4];
			Texture2D<float4> _CameraGBufferTexture2;
			SamplerState sampler_CameraGBufferTexture2;
			Texture2D<float4> _CameraDepthTexture;
			SamplerState sampler_CameraDepthTexture;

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
			static float4 fragment_unnamed_44;
			static float2 fragment_unnamed_54;
			static bool2 fragment_unnamed_65;
			static float4 fragment_unnamed_92;
			static float fragment_unnamed_150;
			static int2 fragment_unnamed_193;
			static bool2 fragment_unnamed_207;
			static bool fragment_unnamed_240;
			static float fragment_unnamed_245;
			static float2 fragment_unnamed_289;
			static int fragment_unnamed_324;
			static float2 fragment_unnamed_359;
			static float fragment_unnamed_372;
			static float2 fragment_unnamed_383;
			static float4 fragment_unnamed_412;
			static float fragment_unnamed_445;
			static float2 fragment_unnamed_449;
			static float3 fragment_unnamed_489;
			static bool fragment_unnamed_500;
			static bool2 fragment_unnamed_609;
			static int2 fragment_unnamed_614;
			static bool2 fragment_unnamed_626;
			static float fragment_unnamed_660;
			static int fragment_unnamed_851;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.x;
				fragment_unnamed_9.y = fragment_input_0.y;
				float4 fragment_unnamed_22 = fragment_unnamed_9;
				float2 fragment_unnamed_28 = clamp(fragment_unnamed_22.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_9.x = fragment_unnamed_28.x;
				fragment_unnamed_9.y = fragment_unnamed_28.y;
				float4 fragment_unnamed_33 = fragment_unnamed_9;
				float2 fragment_unnamed_39 = fragment_unnamed_33.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_9.x = fragment_unnamed_39.x;
				fragment_unnamed_9.y = fragment_unnamed_39.y;
				fragment_unnamed_44 = _CameraGBufferTexture2.Sample(sampler_CameraGBufferTexture2, fragment_unnamed_9.xy);
				fragment_unnamed_54.x = dot(fragment_unnamed_44.xyz, fragment_unnamed_44.xyz);
				fragment_unnamed_65.x = fragment_unnamed_54.x != 0.0f;
				fragment_unnamed_54.x = fragment_unnamed_65.x ? (-1.0f) : (-0.0f);
				float4 fragment_unnamed_77 = fragment_unnamed_44;
				float3 fragment_unnamed_84 = (fragment_unnamed_77.xyz * 2.0f.xxx) + fragment_unnamed_54.xxx;
				fragment_unnamed_44.x = fragment_unnamed_84.x;
				fragment_unnamed_44.y = fragment_unnamed_84.y;
				fragment_unnamed_44.z = fragment_unnamed_84.z;
				float3 fragment_unnamed_105 = fragment_unnamed_44.yyy * unity_WorldToCamera__array[1].xyz;
				fragment_unnamed_92.x = fragment_unnamed_105.x;
				fragment_unnamed_92.y = fragment_unnamed_105.y;
				fragment_unnamed_92.z = fragment_unnamed_105.z;
				float4 fragment_unnamed_116 = fragment_unnamed_44;
				float3 fragment_unnamed_121 = (unity_WorldToCamera__array[0].xyz * fragment_unnamed_116.xxx) + fragment_unnamed_92.xyz;
				fragment_unnamed_44.x = fragment_unnamed_121.x;
				fragment_unnamed_44.y = fragment_unnamed_121.y;
				fragment_unnamed_44.w = fragment_unnamed_121.z;
				float4 fragment_unnamed_133 = fragment_unnamed_44;
				float4 fragment_unnamed_136 = fragment_unnamed_44;
				float3 fragment_unnamed_138 = (unity_WorldToCamera__array[2].xyz * fragment_unnamed_133.zzz) + fragment_unnamed_136.xyw;
				fragment_unnamed_44.x = fragment_unnamed_138.x;
				fragment_unnamed_44.y = fragment_unnamed_138.y;
				fragment_unnamed_44.z = fragment_unnamed_138.z;
				fragment_unnamed_9 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_9.xy, 0.0f);
				fragment_unnamed_150 = (-unity_OrthoParams.w) + 1.0f;
				fragment_unnamed_9.x *= _ZBufferParams.x;
				fragment_unnamed_54.x = ((-unity_OrthoParams.w) * fragment_unnamed_9.x) + 1.0f;
				fragment_unnamed_9.x = (fragment_unnamed_150 * fragment_unnamed_9.x) + _ZBufferParams.y;
				fragment_unnamed_9.x = fragment_unnamed_54.x / fragment_unnamed_9.x;
				fragment_unnamed_65 = bool4(fragment_input_0.xyxy.x < 0.0f.xxxx.x, fragment_input_0.xyxy.y < 0.0f.xxxx.y, fragment_input_0.xyxy.z < 0.0f.xxxx.z, fragment_input_0.xyxy.w < 0.0f.xxxx.w).xy;
				fragment_unnamed_193.x = int((uint(fragment_unnamed_65.y) * 4294967295u) | (uint(fragment_unnamed_65.x) * 4294967295u));
				fragment_unnamed_207 = bool4(float4(1.0f, 1.0f, 0.0f, 0.0f).x < fragment_input_0.xyxx.x, float4(1.0f, 1.0f, 0.0f, 0.0f).y < fragment_input_0.xyxx.y, float4(1.0f, 1.0f, 0.0f, 0.0f).z < fragment_input_0.xyxx.z, float4(1.0f, 1.0f, 0.0f, 0.0f).w < fragment_input_0.xyxx.w).xy;
				fragment_unnamed_193.y = int((uint(fragment_unnamed_207.y) * 4294967295u) | (uint(fragment_unnamed_207.x) * 4294967295u));
				fragment_unnamed_193 = int2(uint2(fragment_unnamed_193) & uint2(1u, 1u));
				fragment_unnamed_193.x = fragment_unnamed_193.y + fragment_unnamed_193.x;
				fragment_unnamed_54.x = float(fragment_unnamed_193.x);
				fragment_unnamed_240 = 9.9999997473787516355514526367188e-06f >= fragment_unnamed_9.x;
				fragment_unnamed_245 = float(fragment_unnamed_240);
				fragment_unnamed_54.x = fragment_unnamed_245 + fragment_unnamed_54.x;
				fragment_unnamed_54.x *= 100000000.0f;
				fragment_unnamed_92.z = (fragment_unnamed_9.x * _ProjectionParams.z) + fragment_unnamed_54.x;
				float2 fragment_unnamed_272 = (fragment_input_0 * 2.0f.xx) + (-1.0f).xx;
				fragment_unnamed_9.x = fragment_unnamed_272.x;
				fragment_unnamed_9.z = fragment_unnamed_272.y;
				float4 fragment_unnamed_277 = fragment_unnamed_9;
				float2 fragment_unnamed_284 = fragment_unnamed_277.xz + (-unity_CameraProjection__array[2].xy);
				fragment_unnamed_9.x = fragment_unnamed_284.x;
				fragment_unnamed_9.z = fragment_unnamed_284.y;
				fragment_unnamed_289.x = unity_CameraProjection__array[0].x;
				fragment_unnamed_289.y = unity_CameraProjection__array[1].y;
				float4 fragment_unnamed_296 = fragment_unnamed_9;
				float2 fragment_unnamed_299 = fragment_unnamed_296.xz / fragment_unnamed_289;
				fragment_unnamed_9.x = fragment_unnamed_299.x;
				fragment_unnamed_9.z = fragment_unnamed_299.y;
				fragment_unnamed_245 = (-fragment_unnamed_92.z) + 1.0f;
				fragment_unnamed_245 = (unity_OrthoParams.w * fragment_unnamed_245) + fragment_unnamed_92.z;
				float2 fragment_unnamed_319 = fragment_unnamed_245.xx * fragment_unnamed_9.xz;
				fragment_unnamed_92.x = fragment_unnamed_319.x;
				fragment_unnamed_92.y = fragment_unnamed_319.y;
				fragment_unnamed_324 = int(_AOParams.w);
				fragment_unnamed_54 = fragment_input_0 * _AOParams.zz;
				fragment_unnamed_54 *= _ScreenParams.xy;
				fragment_unnamed_54 = floor(fragment_unnamed_54);
				fragment_unnamed_54.x = dot(float2(0.067110560834407806396484375f, 0.005837149918079376220703125f), fragment_unnamed_54);
				fragment_unnamed_54.x = frac(fragment_unnamed_54.x);
				fragment_unnamed_54.x *= 52.98291778564453125f;
				fragment_unnamed_54.x = frac(fragment_unnamed_54.x);
				fragment_unnamed_359.x = 12.98980045318603515625f;
				fragment_unnamed_245 = 0.0f;
				float3 fragment_unnamed_505;
				for (int fragment_unnamed_363 = 0; fragment_unnamed_363 < fragment_unnamed_324; fragment_unnamed_363++)
				{
					fragment_unnamed_372 = float(fragment_unnamed_363);
					fragment_unnamed_359.y = (fragment_input_0.x * 1.0000000133514319600180897396058e-10f) + fragment_unnamed_372;
					fragment_unnamed_383.x = fragment_unnamed_359.y * 78.233001708984375f;
					fragment_unnamed_383.x = sin(fragment_unnamed_383.x);
					fragment_unnamed_383.x *= 43758.546875f;
					fragment_unnamed_383.x = frac(fragment_unnamed_383.x);
					fragment_unnamed_383.x = fragment_unnamed_54.x + fragment_unnamed_383.x;
					fragment_unnamed_383.x = frac(fragment_unnamed_383.x);
					fragment_unnamed_412.z = (fragment_unnamed_383.x * 2.0f) + (-1.0f);
					fragment_unnamed_383.x = dot(fragment_unnamed_359, float2(1.0f, 78.233001708984375f));
					fragment_unnamed_383.x = sin(fragment_unnamed_383.x);
					fragment_unnamed_383.x *= 43758.546875f;
					fragment_unnamed_383.x = frac(fragment_unnamed_383.x);
					fragment_unnamed_383.x = fragment_unnamed_54.x + fragment_unnamed_383.x;
					fragment_unnamed_383.x *= 6.283185482025146484375f;
					fragment_unnamed_445 = sin(fragment_unnamed_383.x);
					fragment_unnamed_449.x = cos(fragment_unnamed_383.x);
					fragment_unnamed_383.x = ((-fragment_unnamed_412.z) * fragment_unnamed_412.z) + 1.0f;
					fragment_unnamed_383.x = sqrt(fragment_unnamed_383.x);
					fragment_unnamed_449.y = fragment_unnamed_445;
					float2 fragment_unnamed_471 = fragment_unnamed_383.xx * fragment_unnamed_449;
					fragment_unnamed_412.x = fragment_unnamed_471.x;
					fragment_unnamed_412.y = fragment_unnamed_471.y;
					fragment_unnamed_372 += 1.0f;
					fragment_unnamed_372 /= _AOParams.w;
					fragment_unnamed_372 = sqrt(fragment_unnamed_372);
					fragment_unnamed_372 *= _AOParams.y;
					fragment_unnamed_489 = fragment_unnamed_372.xxx * fragment_unnamed_412.xyz;
					fragment_unnamed_372 = dot(-fragment_unnamed_44.xyz, fragment_unnamed_489);
					fragment_unnamed_500 = fragment_unnamed_372 >= 0.0f;
					if (fragment_unnamed_500)
					{
						fragment_unnamed_505 = -fragment_unnamed_489;
					}
					else
					{
						fragment_unnamed_505 = fragment_unnamed_489;
					}
					fragment_unnamed_489 = fragment_unnamed_505;
					fragment_unnamed_489 = fragment_unnamed_92.xyz + fragment_unnamed_489;
					fragment_unnamed_383 = fragment_unnamed_489.yy * unity_CameraProjection__array[1].xy;
					fragment_unnamed_383 = (unity_CameraProjection__array[0].xy * fragment_unnamed_489.xx) + fragment_unnamed_383;
					fragment_unnamed_383 = (unity_CameraProjection__array[2].xy * fragment_unnamed_489.zz) + fragment_unnamed_383;
					fragment_unnamed_372 = (-fragment_unnamed_489.z) + 1.0f;
					fragment_unnamed_372 = (unity_OrthoParams.w * fragment_unnamed_372) + fragment_unnamed_489.z;
					fragment_unnamed_383 /= fragment_unnamed_372.xx;
					fragment_unnamed_383 += 1.0f.xx;
					float2 fragment_unnamed_560 = fragment_unnamed_383 * 0.5f.xx;
					fragment_unnamed_489.x = fragment_unnamed_560.x;
					fragment_unnamed_489.y = fragment_unnamed_560.y;
					float3 fragment_unnamed_565 = fragment_unnamed_489;
					float2 fragment_unnamed_569 = clamp(fragment_unnamed_565.xy, 0.0f.xx, 1.0f.xx);
					fragment_unnamed_489.x = fragment_unnamed_569.x;
					fragment_unnamed_489.y = fragment_unnamed_569.y;
					float3 fragment_unnamed_574 = fragment_unnamed_489;
					float2 fragment_unnamed_578 = fragment_unnamed_574.xy * _RenderViewportScaleFactor.xx;
					fragment_unnamed_489.x = fragment_unnamed_578.x;
					fragment_unnamed_489.y = fragment_unnamed_578.y;
					fragment_unnamed_412 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_489.xy, 0.0f);
					fragment_unnamed_372 = fragment_unnamed_412.x * _ZBufferParams.x;
					fragment_unnamed_489.x = ((-unity_OrthoParams.w) * fragment_unnamed_372) + 1.0f;
					fragment_unnamed_372 = (fragment_unnamed_150 * fragment_unnamed_372) + _ZBufferParams.y;
					fragment_unnamed_372 = fragment_unnamed_489.x / fragment_unnamed_372;
					fragment_unnamed_609 = bool4(fragment_unnamed_383.xyxx.x < 0.0f.xxxx.x, fragment_unnamed_383.xyxx.y < 0.0f.xxxx.y, fragment_unnamed_383.xyxx.z < 0.0f.xxxx.z, fragment_unnamed_383.xyxx.w < 0.0f.xxxx.w).xy;
					fragment_unnamed_614.x = int((uint(fragment_unnamed_609.y) * 4294967295u) | (uint(fragment_unnamed_609.x) * 4294967295u));
					fragment_unnamed_626 = bool4(2.0f.xxxx.x < fragment_unnamed_383.xyxy.x, 2.0f.xxxx.y < fragment_unnamed_383.xyxy.y, 2.0f.xxxx.z < fragment_unnamed_383.xyxy.z, 2.0f.xxxx.w < fragment_unnamed_383.xyxy.w).xy;
					fragment_unnamed_614.y = int((uint(fragment_unnamed_626.y) * 4294967295u) | (uint(fragment_unnamed_626.x) * 4294967295u));
					fragment_unnamed_614 = int2(uint2(fragment_unnamed_614) & uint2(1u, 1u));
					fragment_unnamed_614.x = fragment_unnamed_614.y + fragment_unnamed_614.x;
					fragment_unnamed_489.x = float(fragment_unnamed_614.x);
					fragment_unnamed_626.x = 9.9999997473787516355514526367188e-06f >= fragment_unnamed_372;
					fragment_unnamed_660 = float(fragment_unnamed_626.x);
					fragment_unnamed_489.x = fragment_unnamed_660 + fragment_unnamed_489.x;
					fragment_unnamed_489.x *= 100000000.0f;
					fragment_unnamed_412.z = (fragment_unnamed_372 * _ProjectionParams.z) + fragment_unnamed_489.x;
					fragment_unnamed_383 += (-unity_CameraProjection__array[2].xy);
					fragment_unnamed_383 += (-1.0f).xx;
					fragment_unnamed_383 /= fragment_unnamed_289;
					fragment_unnamed_372 = (-fragment_unnamed_412.z) + 1.0f;
					fragment_unnamed_372 = (unity_OrthoParams.w * fragment_unnamed_372) + fragment_unnamed_412.z;
					float2 fragment_unnamed_706 = fragment_unnamed_372.xx * fragment_unnamed_383;
					fragment_unnamed_412.x = fragment_unnamed_706.x;
					fragment_unnamed_412.y = fragment_unnamed_706.y;
					fragment_unnamed_489 = (-fragment_unnamed_92.xyz) + fragment_unnamed_412.xyz;
					fragment_unnamed_372 = dot(fragment_unnamed_489, fragment_unnamed_44.xyz);
					fragment_unnamed_372 = ((-fragment_unnamed_92.z) * 0.00200000009499490261077880859375f) + fragment_unnamed_372;
					fragment_unnamed_372 = max(fragment_unnamed_372, 0.0f);
					fragment_unnamed_383.x = dot(fragment_unnamed_489, fragment_unnamed_489);
					fragment_unnamed_383.x += 9.9999997473787516355514526367188e-05f;
					fragment_unnamed_372 /= fragment_unnamed_383.x;
					fragment_unnamed_245 += fragment_unnamed_372;
				}
				fragment_unnamed_9.x = fragment_unnamed_245 * _AOParams.y;
				fragment_unnamed_9.x *= _AOParams.x;
				fragment_unnamed_9.x /= _AOParams.w;
				fragment_unnamed_9.x = max(abs(fragment_unnamed_9.x), 1.1920928955078125e-07f);
				fragment_unnamed_9.x = log2(fragment_unnamed_9.x);
				fragment_unnamed_9.x *= 0.60000002384185791015625f;
				fragment_unnamed_9.x = exp2(fragment_unnamed_9.x);
				fragment_unnamed_92 = _CameraDepthTexture.Sample(sampler_CameraDepthTexture, fragment_input_1);
				fragment_unnamed_54.x = fragment_unnamed_92.x * _ZBufferParams.x;
				fragment_unnamed_245 = ((-unity_OrthoParams.w) * fragment_unnamed_54.x) + 1.0f;
				fragment_unnamed_150 = (fragment_unnamed_150 * fragment_unnamed_54.x) + _ZBufferParams.y;
				fragment_unnamed_150 = fragment_unnamed_245 / fragment_unnamed_150;
				fragment_unnamed_150 = (fragment_unnamed_150 * _ProjectionParams.z) + (-_ProjectionParams.y);
				fragment_unnamed_150 *= _FogParams.x;
				fragment_unnamed_150 *= (-fragment_unnamed_150);
				fragment_unnamed_150 = exp2(fragment_unnamed_150);
				fragment_output_0.x = fragment_unnamed_150 * fragment_unnamed_9.x;
				float3 fragment_unnamed_843 = (fragment_unnamed_44.xyz * 0.5f.xxx) + 0.5f.xxx;
				fragment_output_0.y = fragment_unnamed_843.x;
				fragment_output_0.z = fragment_unnamed_843.y;
				fragment_output_0.w = fragment_unnamed_843.z;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				unity_WorldToCamera__array[0] = float4(unity_WorldToCamera[0][0], unity_WorldToCamera[1][0], unity_WorldToCamera[2][0], unity_WorldToCamera[3][0]);
				unity_WorldToCamera__array[1] = float4(unity_WorldToCamera[0][1], unity_WorldToCamera[1][1], unity_WorldToCamera[2][1], unity_WorldToCamera[3][1]);
				unity_WorldToCamera__array[2] = float4(unity_WorldToCamera[0][2], unity_WorldToCamera[1][2], unity_WorldToCamera[2][2], unity_WorldToCamera[3][2]);
				unity_WorldToCamera__array[3] = float4(unity_WorldToCamera[0][3], unity_WorldToCamera[1][3], unity_WorldToCamera[2][3], unity_WorldToCamera[3][3]);

				unity_CameraProjection__array[0] = float4(unity_CameraProjection[0][0], unity_CameraProjection[1][0], unity_CameraProjection[2][0], unity_CameraProjection[3][0]);
				unity_CameraProjection__array[1] = float4(unity_CameraProjection[0][1], unity_CameraProjection[1][1], unity_CameraProjection[2][1], unity_CameraProjection[3][1]);
				unity_CameraProjection__array[2] = float4(unity_CameraProjection[0][2], unity_CameraProjection[1][2], unity_CameraProjection[2][2], unity_CameraProjection[3][2]);
				unity_CameraProjection__array[3] = float4(unity_CameraProjection[0][3], unity_CameraProjection[1][3], unity_CameraProjection[2][3], unity_CameraProjection[3][3]);

				fragment_input_0 = stage_input.fragment_input_0;
				fragment_input_1 = stage_input.fragment_input_1;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				return stage_output;
			}

			#endif // defined(APPLY_FORWARD_FOG) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(APPLY_FORWARD_FOG) && defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)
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


			float _RenderViewportScaleFactor;
			float4x4 unity_WorldToCamera; // hlslcc_mtx4x4unity_WorldToCamera
			float4 unity_OrthoParams;
			float4 _ZBufferParams;
			float4 _ProjectionParams;
			float4x4 unity_CameraProjection; // hlslcc_mtx4x4unity_CameraProjection
			float4 _AOParams;
			float4 _ScreenParams;
			float3 _FogParams;

			static float4 unity_WorldToCamera__array[4];
			static float4 unity_CameraProjection__array[4];
			Texture2D<float4> _CameraGBufferTexture2;
			SamplerState sampler_CameraGBufferTexture2;
			Texture2D<float4> _CameraDepthTexture;
			SamplerState sampler_CameraDepthTexture;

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
			static float4 fragment_unnamed_44;
			static float2 fragment_unnamed_54;
			static bool2 fragment_unnamed_65;
			static float4 fragment_unnamed_92;
			static float fragment_unnamed_150;
			static int2 fragment_unnamed_193;
			static bool2 fragment_unnamed_207;
			static bool fragment_unnamed_240;
			static float fragment_unnamed_245;
			static float2 fragment_unnamed_289;
			static int fragment_unnamed_324;
			static float2 fragment_unnamed_359;
			static float fragment_unnamed_372;
			static float2 fragment_unnamed_383;
			static float4 fragment_unnamed_412;
			static float fragment_unnamed_445;
			static float2 fragment_unnamed_449;
			static float3 fragment_unnamed_489;
			static bool fragment_unnamed_500;
			static bool2 fragment_unnamed_609;
			static int2 fragment_unnamed_614;
			static bool2 fragment_unnamed_626;
			static float fragment_unnamed_660;
			static int fragment_unnamed_859;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.x;
				fragment_unnamed_9.y = fragment_input_0.y;
				float4 fragment_unnamed_22 = fragment_unnamed_9;
				float2 fragment_unnamed_28 = clamp(fragment_unnamed_22.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_9.x = fragment_unnamed_28.x;
				fragment_unnamed_9.y = fragment_unnamed_28.y;
				float4 fragment_unnamed_33 = fragment_unnamed_9;
				float2 fragment_unnamed_39 = fragment_unnamed_33.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_9.x = fragment_unnamed_39.x;
				fragment_unnamed_9.y = fragment_unnamed_39.y;
				fragment_unnamed_44 = _CameraGBufferTexture2.Sample(sampler_CameraGBufferTexture2, fragment_unnamed_9.xy);
				fragment_unnamed_54.x = dot(fragment_unnamed_44.xyz, fragment_unnamed_44.xyz);
				fragment_unnamed_65.x = fragment_unnamed_54.x != 0.0f;
				fragment_unnamed_54.x = fragment_unnamed_65.x ? (-1.0f) : (-0.0f);
				float4 fragment_unnamed_77 = fragment_unnamed_44;
				float3 fragment_unnamed_84 = (fragment_unnamed_77.xyz * 2.0f.xxx) + fragment_unnamed_54.xxx;
				fragment_unnamed_44.x = fragment_unnamed_84.x;
				fragment_unnamed_44.y = fragment_unnamed_84.y;
				fragment_unnamed_44.z = fragment_unnamed_84.z;
				float3 fragment_unnamed_105 = fragment_unnamed_44.yyy * unity_WorldToCamera__array[1].xyz;
				fragment_unnamed_92.x = fragment_unnamed_105.x;
				fragment_unnamed_92.y = fragment_unnamed_105.y;
				fragment_unnamed_92.z = fragment_unnamed_105.z;
				float4 fragment_unnamed_116 = fragment_unnamed_44;
				float3 fragment_unnamed_121 = (unity_WorldToCamera__array[0].xyz * fragment_unnamed_116.xxx) + fragment_unnamed_92.xyz;
				fragment_unnamed_44.x = fragment_unnamed_121.x;
				fragment_unnamed_44.y = fragment_unnamed_121.y;
				fragment_unnamed_44.w = fragment_unnamed_121.z;
				float4 fragment_unnamed_133 = fragment_unnamed_44;
				float4 fragment_unnamed_136 = fragment_unnamed_44;
				float3 fragment_unnamed_138 = (unity_WorldToCamera__array[2].xyz * fragment_unnamed_133.zzz) + fragment_unnamed_136.xyw;
				fragment_unnamed_44.x = fragment_unnamed_138.x;
				fragment_unnamed_44.y = fragment_unnamed_138.y;
				fragment_unnamed_44.z = fragment_unnamed_138.z;
				fragment_unnamed_9 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_9.xy, 0.0f);
				fragment_unnamed_150 = (-unity_OrthoParams.w) + 1.0f;
				fragment_unnamed_9.x *= _ZBufferParams.x;
				fragment_unnamed_54.x = ((-unity_OrthoParams.w) * fragment_unnamed_9.x) + 1.0f;
				fragment_unnamed_9.x = (fragment_unnamed_150 * fragment_unnamed_9.x) + _ZBufferParams.y;
				fragment_unnamed_9.x = fragment_unnamed_54.x / fragment_unnamed_9.x;
				fragment_unnamed_65 = bool4(fragment_input_0.xyxy.x < 0.0f.xxxx.x, fragment_input_0.xyxy.y < 0.0f.xxxx.y, fragment_input_0.xyxy.z < 0.0f.xxxx.z, fragment_input_0.xyxy.w < 0.0f.xxxx.w).xy;
				fragment_unnamed_193.x = int((uint(fragment_unnamed_65.y) * 4294967295u) | (uint(fragment_unnamed_65.x) * 4294967295u));
				fragment_unnamed_207 = bool4(float4(1.0f, 1.0f, 0.0f, 0.0f).x < fragment_input_0.xyxx.x, float4(1.0f, 1.0f, 0.0f, 0.0f).y < fragment_input_0.xyxx.y, float4(1.0f, 1.0f, 0.0f, 0.0f).z < fragment_input_0.xyxx.z, float4(1.0f, 1.0f, 0.0f, 0.0f).w < fragment_input_0.xyxx.w).xy;
				fragment_unnamed_193.y = int((uint(fragment_unnamed_207.y) * 4294967295u) | (uint(fragment_unnamed_207.x) * 4294967295u));
				fragment_unnamed_193 = int2(uint2(fragment_unnamed_193) & uint2(1u, 1u));
				fragment_unnamed_193.x = fragment_unnamed_193.y + fragment_unnamed_193.x;
				fragment_unnamed_54.x = float(fragment_unnamed_193.x);
				fragment_unnamed_240 = 9.9999997473787516355514526367188e-06f >= fragment_unnamed_9.x;
				fragment_unnamed_245 = float(fragment_unnamed_240);
				fragment_unnamed_54.x = fragment_unnamed_245 + fragment_unnamed_54.x;
				fragment_unnamed_54.x *= 100000000.0f;
				fragment_unnamed_92.z = (fragment_unnamed_9.x * _ProjectionParams.z) + fragment_unnamed_54.x;
				float2 fragment_unnamed_272 = (fragment_input_0 * 2.0f.xx) + (-1.0f).xx;
				fragment_unnamed_9.x = fragment_unnamed_272.x;
				fragment_unnamed_9.z = fragment_unnamed_272.y;
				float4 fragment_unnamed_277 = fragment_unnamed_9;
				float2 fragment_unnamed_284 = fragment_unnamed_277.xz + (-unity_CameraProjection__array[2].xy);
				fragment_unnamed_9.x = fragment_unnamed_284.x;
				fragment_unnamed_9.z = fragment_unnamed_284.y;
				fragment_unnamed_289.x = unity_CameraProjection__array[0].x;
				fragment_unnamed_289.y = unity_CameraProjection__array[1].y;
				float4 fragment_unnamed_296 = fragment_unnamed_9;
				float2 fragment_unnamed_299 = fragment_unnamed_296.xz / fragment_unnamed_289;
				fragment_unnamed_9.x = fragment_unnamed_299.x;
				fragment_unnamed_9.z = fragment_unnamed_299.y;
				fragment_unnamed_245 = (-fragment_unnamed_92.z) + 1.0f;
				fragment_unnamed_245 = (unity_OrthoParams.w * fragment_unnamed_245) + fragment_unnamed_92.z;
				float2 fragment_unnamed_319 = fragment_unnamed_245.xx * fragment_unnamed_9.xz;
				fragment_unnamed_92.x = fragment_unnamed_319.x;
				fragment_unnamed_92.y = fragment_unnamed_319.y;
				fragment_unnamed_324 = int(_AOParams.w);
				fragment_unnamed_54 = fragment_input_0 * _AOParams.zz;
				fragment_unnamed_54 *= _ScreenParams.xy;
				fragment_unnamed_54 = floor(fragment_unnamed_54);
				fragment_unnamed_54.x = dot(float2(0.067110560834407806396484375f, 0.005837149918079376220703125f), fragment_unnamed_54);
				fragment_unnamed_54.x = frac(fragment_unnamed_54.x);
				fragment_unnamed_54.x *= 52.98291778564453125f;
				fragment_unnamed_54.x = frac(fragment_unnamed_54.x);
				fragment_unnamed_359.x = 12.98980045318603515625f;
				fragment_unnamed_245 = 0.0f;
				float3 fragment_unnamed_505;
				for (int fragment_unnamed_363 = 0; fragment_unnamed_363 < fragment_unnamed_324; fragment_unnamed_363++)
				{
					fragment_unnamed_372 = float(fragment_unnamed_363);
					fragment_unnamed_359.y = (fragment_input_0.x * 1.0000000133514319600180897396058e-10f) + fragment_unnamed_372;
					fragment_unnamed_383.x = fragment_unnamed_359.y * 78.233001708984375f;
					fragment_unnamed_383.x = sin(fragment_unnamed_383.x);
					fragment_unnamed_383.x *= 43758.546875f;
					fragment_unnamed_383.x = frac(fragment_unnamed_383.x);
					fragment_unnamed_383.x = fragment_unnamed_54.x + fragment_unnamed_383.x;
					fragment_unnamed_383.x = frac(fragment_unnamed_383.x);
					fragment_unnamed_412.z = (fragment_unnamed_383.x * 2.0f) + (-1.0f);
					fragment_unnamed_383.x = dot(fragment_unnamed_359, float2(1.0f, 78.233001708984375f));
					fragment_unnamed_383.x = sin(fragment_unnamed_383.x);
					fragment_unnamed_383.x *= 43758.546875f;
					fragment_unnamed_383.x = frac(fragment_unnamed_383.x);
					fragment_unnamed_383.x = fragment_unnamed_54.x + fragment_unnamed_383.x;
					fragment_unnamed_383.x *= 6.283185482025146484375f;
					fragment_unnamed_445 = sin(fragment_unnamed_383.x);
					fragment_unnamed_449.x = cos(fragment_unnamed_383.x);
					fragment_unnamed_383.x = ((-fragment_unnamed_412.z) * fragment_unnamed_412.z) + 1.0f;
					fragment_unnamed_383.x = sqrt(fragment_unnamed_383.x);
					fragment_unnamed_449.y = fragment_unnamed_445;
					float2 fragment_unnamed_471 = fragment_unnamed_383.xx * fragment_unnamed_449;
					fragment_unnamed_412.x = fragment_unnamed_471.x;
					fragment_unnamed_412.y = fragment_unnamed_471.y;
					fragment_unnamed_372 += 1.0f;
					fragment_unnamed_372 /= _AOParams.w;
					fragment_unnamed_372 = sqrt(fragment_unnamed_372);
					fragment_unnamed_372 *= _AOParams.y;
					fragment_unnamed_489 = fragment_unnamed_372.xxx * fragment_unnamed_412.xyz;
					fragment_unnamed_372 = dot(-fragment_unnamed_44.xyz, fragment_unnamed_489);
					fragment_unnamed_500 = fragment_unnamed_372 >= 0.0f;
					if (fragment_unnamed_500)
					{
						fragment_unnamed_505 = -fragment_unnamed_489;
					}
					else
					{
						fragment_unnamed_505 = fragment_unnamed_489;
					}
					fragment_unnamed_489 = fragment_unnamed_505;
					fragment_unnamed_489 = fragment_unnamed_92.xyz + fragment_unnamed_489;
					fragment_unnamed_383 = fragment_unnamed_489.yy * unity_CameraProjection__array[1].xy;
					fragment_unnamed_383 = (unity_CameraProjection__array[0].xy * fragment_unnamed_489.xx) + fragment_unnamed_383;
					fragment_unnamed_383 = (unity_CameraProjection__array[2].xy * fragment_unnamed_489.zz) + fragment_unnamed_383;
					fragment_unnamed_372 = (-fragment_unnamed_489.z) + 1.0f;
					fragment_unnamed_372 = (unity_OrthoParams.w * fragment_unnamed_372) + fragment_unnamed_489.z;
					fragment_unnamed_383 /= fragment_unnamed_372.xx;
					fragment_unnamed_383 += 1.0f.xx;
					float2 fragment_unnamed_560 = fragment_unnamed_383 * 0.5f.xx;
					fragment_unnamed_489.x = fragment_unnamed_560.x;
					fragment_unnamed_489.y = fragment_unnamed_560.y;
					float3 fragment_unnamed_565 = fragment_unnamed_489;
					float2 fragment_unnamed_569 = clamp(fragment_unnamed_565.xy, 0.0f.xx, 1.0f.xx);
					fragment_unnamed_489.x = fragment_unnamed_569.x;
					fragment_unnamed_489.y = fragment_unnamed_569.y;
					float3 fragment_unnamed_574 = fragment_unnamed_489;
					float2 fragment_unnamed_578 = fragment_unnamed_574.xy * _RenderViewportScaleFactor.xx;
					fragment_unnamed_489.x = fragment_unnamed_578.x;
					fragment_unnamed_489.y = fragment_unnamed_578.y;
					fragment_unnamed_412 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_489.xy, 0.0f);
					fragment_unnamed_372 = fragment_unnamed_412.x * _ZBufferParams.x;
					fragment_unnamed_489.x = ((-unity_OrthoParams.w) * fragment_unnamed_372) + 1.0f;
					fragment_unnamed_372 = (fragment_unnamed_150 * fragment_unnamed_372) + _ZBufferParams.y;
					fragment_unnamed_372 = fragment_unnamed_489.x / fragment_unnamed_372;
					fragment_unnamed_609 = bool4(fragment_unnamed_383.xyxx.x < 0.0f.xxxx.x, fragment_unnamed_383.xyxx.y < 0.0f.xxxx.y, fragment_unnamed_383.xyxx.z < 0.0f.xxxx.z, fragment_unnamed_383.xyxx.w < 0.0f.xxxx.w).xy;
					fragment_unnamed_614.x = int((uint(fragment_unnamed_609.y) * 4294967295u) | (uint(fragment_unnamed_609.x) * 4294967295u));
					fragment_unnamed_626 = bool4(2.0f.xxxx.x < fragment_unnamed_383.xyxy.x, 2.0f.xxxx.y < fragment_unnamed_383.xyxy.y, 2.0f.xxxx.z < fragment_unnamed_383.xyxy.z, 2.0f.xxxx.w < fragment_unnamed_383.xyxy.w).xy;
					fragment_unnamed_614.y = int((uint(fragment_unnamed_626.y) * 4294967295u) | (uint(fragment_unnamed_626.x) * 4294967295u));
					fragment_unnamed_614 = int2(uint2(fragment_unnamed_614) & uint2(1u, 1u));
					fragment_unnamed_614.x = fragment_unnamed_614.y + fragment_unnamed_614.x;
					fragment_unnamed_489.x = float(fragment_unnamed_614.x);
					fragment_unnamed_626.x = 9.9999997473787516355514526367188e-06f >= fragment_unnamed_372;
					fragment_unnamed_660 = float(fragment_unnamed_626.x);
					fragment_unnamed_489.x = fragment_unnamed_660 + fragment_unnamed_489.x;
					fragment_unnamed_489.x *= 100000000.0f;
					fragment_unnamed_412.z = (fragment_unnamed_372 * _ProjectionParams.z) + fragment_unnamed_489.x;
					fragment_unnamed_383 += (-unity_CameraProjection__array[2].xy);
					fragment_unnamed_383 += (-1.0f).xx;
					fragment_unnamed_383 /= fragment_unnamed_289;
					fragment_unnamed_372 = (-fragment_unnamed_412.z) + 1.0f;
					fragment_unnamed_372 = (unity_OrthoParams.w * fragment_unnamed_372) + fragment_unnamed_412.z;
					float2 fragment_unnamed_706 = fragment_unnamed_372.xx * fragment_unnamed_383;
					fragment_unnamed_412.x = fragment_unnamed_706.x;
					fragment_unnamed_412.y = fragment_unnamed_706.y;
					fragment_unnamed_489 = (-fragment_unnamed_92.xyz) + fragment_unnamed_412.xyz;
					fragment_unnamed_372 = dot(fragment_unnamed_489, fragment_unnamed_44.xyz);
					fragment_unnamed_372 = ((-fragment_unnamed_92.z) * 0.00200000009499490261077880859375f) + fragment_unnamed_372;
					fragment_unnamed_372 = max(fragment_unnamed_372, 0.0f);
					fragment_unnamed_383.x = dot(fragment_unnamed_489, fragment_unnamed_489);
					fragment_unnamed_383.x += 9.9999997473787516355514526367188e-05f;
					fragment_unnamed_372 /= fragment_unnamed_383.x;
					fragment_unnamed_245 += fragment_unnamed_372;
				}
				fragment_unnamed_9.x = fragment_unnamed_245 * _AOParams.y;
				fragment_unnamed_9.x *= _AOParams.x;
				fragment_unnamed_9.x /= _AOParams.w;
				fragment_unnamed_9.x = max(abs(fragment_unnamed_9.x), 1.1920928955078125e-07f);
				fragment_unnamed_9.x = log2(fragment_unnamed_9.x);
				fragment_unnamed_9.x *= 0.60000002384185791015625f;
				fragment_unnamed_9.x = exp2(fragment_unnamed_9.x);
				fragment_unnamed_92 = _CameraDepthTexture.Sample(sampler_CameraDepthTexture, fragment_input_1);
				fragment_unnamed_54.x = fragment_unnamed_92.x * _ZBufferParams.x;
				fragment_unnamed_245 = ((-unity_OrthoParams.w) * fragment_unnamed_54.x) + 1.0f;
				fragment_unnamed_150 = (fragment_unnamed_150 * fragment_unnamed_54.x) + _ZBufferParams.y;
				fragment_unnamed_150 = fragment_unnamed_245 / fragment_unnamed_150;
				fragment_unnamed_150 = (fragment_unnamed_150 * _ProjectionParams.z) + (-_ProjectionParams.y);
				fragment_unnamed_150 = (-fragment_unnamed_150) + _FogParams.z;
				fragment_unnamed_54.x = (-_FogParams.y) + _FogParams.z;
				fragment_unnamed_150 /= fragment_unnamed_54.x;
				fragment_unnamed_150 = clamp(fragment_unnamed_150, 0.0f, 1.0f);
				fragment_output_0.x = fragment_unnamed_150 * fragment_unnamed_9.x;
				float3 fragment_unnamed_851 = (fragment_unnamed_44.xyz * 0.5f.xxx) + 0.5f.xxx;
				fragment_output_0.y = fragment_unnamed_851.x;
				fragment_output_0.z = fragment_unnamed_851.y;
				fragment_output_0.w = fragment_unnamed_851.z;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				unity_WorldToCamera__array[0] = float4(unity_WorldToCamera[0][0], unity_WorldToCamera[1][0], unity_WorldToCamera[2][0], unity_WorldToCamera[3][0]);
				unity_WorldToCamera__array[1] = float4(unity_WorldToCamera[0][1], unity_WorldToCamera[1][1], unity_WorldToCamera[2][1], unity_WorldToCamera[3][1]);
				unity_WorldToCamera__array[2] = float4(unity_WorldToCamera[0][2], unity_WorldToCamera[1][2], unity_WorldToCamera[2][2], unity_WorldToCamera[3][2]);
				unity_WorldToCamera__array[3] = float4(unity_WorldToCamera[0][3], unity_WorldToCamera[1][3], unity_WorldToCamera[2][3], unity_WorldToCamera[3][3]);

				unity_CameraProjection__array[0] = float4(unity_CameraProjection[0][0], unity_CameraProjection[1][0], unity_CameraProjection[2][0], unity_CameraProjection[3][0]);
				unity_CameraProjection__array[1] = float4(unity_CameraProjection[0][1], unity_CameraProjection[1][1], unity_CameraProjection[2][1], unity_CameraProjection[3][1]);
				unity_CameraProjection__array[2] = float4(unity_CameraProjection[0][2], unity_CameraProjection[1][2], unity_CameraProjection[2][2], unity_CameraProjection[3][2]);
				unity_CameraProjection__array[3] = float4(unity_CameraProjection[0][3], unity_CameraProjection[1][3], unity_CameraProjection[2][3], unity_CameraProjection[3][3]);

				fragment_input_0 = stage_input.fragment_input_0;
				fragment_input_1 = stage_input.fragment_input_1;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				return stage_output;
			}

			#endif // defined(APPLY_FORWARD_FOG) && defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(APPLY_FORWARD_FOG) && defined(FOG_EXP) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)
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


			float _RenderViewportScaleFactor;
			float4x4 unity_WorldToCamera; // hlslcc_mtx4x4unity_WorldToCamera
			float4 unity_OrthoParams;
			float4 _ZBufferParams;
			float4 _ProjectionParams;
			float4x4 unity_CameraProjection; // hlslcc_mtx4x4unity_CameraProjection
			float4 _AOParams;
			float4 _ScreenParams;
			float3 _FogParams;

			static float4 unity_WorldToCamera__array[4];
			static float4 unity_CameraProjection__array[4];
			Texture2D<float4> _CameraGBufferTexture2;
			SamplerState sampler_CameraGBufferTexture2;
			Texture2D<float4> _CameraDepthTexture;
			SamplerState sampler_CameraDepthTexture;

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
			static float4 fragment_unnamed_44;
			static float2 fragment_unnamed_54;
			static bool2 fragment_unnamed_65;
			static float4 fragment_unnamed_92;
			static float fragment_unnamed_150;
			static int2 fragment_unnamed_193;
			static bool2 fragment_unnamed_207;
			static bool fragment_unnamed_240;
			static float fragment_unnamed_245;
			static float2 fragment_unnamed_289;
			static int fragment_unnamed_324;
			static float2 fragment_unnamed_359;
			static float fragment_unnamed_372;
			static float2 fragment_unnamed_383;
			static float4 fragment_unnamed_412;
			static float fragment_unnamed_445;
			static float2 fragment_unnamed_449;
			static float3 fragment_unnamed_489;
			static bool fragment_unnamed_500;
			static bool2 fragment_unnamed_609;
			static int2 fragment_unnamed_614;
			static bool2 fragment_unnamed_626;
			static float fragment_unnamed_660;
			static int fragment_unnamed_850;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.x;
				fragment_unnamed_9.y = fragment_input_0.y;
				float4 fragment_unnamed_22 = fragment_unnamed_9;
				float2 fragment_unnamed_28 = clamp(fragment_unnamed_22.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_9.x = fragment_unnamed_28.x;
				fragment_unnamed_9.y = fragment_unnamed_28.y;
				float4 fragment_unnamed_33 = fragment_unnamed_9;
				float2 fragment_unnamed_39 = fragment_unnamed_33.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_9.x = fragment_unnamed_39.x;
				fragment_unnamed_9.y = fragment_unnamed_39.y;
				fragment_unnamed_44 = _CameraGBufferTexture2.Sample(sampler_CameraGBufferTexture2, fragment_unnamed_9.xy);
				fragment_unnamed_54.x = dot(fragment_unnamed_44.xyz, fragment_unnamed_44.xyz);
				fragment_unnamed_65.x = fragment_unnamed_54.x != 0.0f;
				fragment_unnamed_54.x = fragment_unnamed_65.x ? (-1.0f) : (-0.0f);
				float4 fragment_unnamed_77 = fragment_unnamed_44;
				float3 fragment_unnamed_84 = (fragment_unnamed_77.xyz * 2.0f.xxx) + fragment_unnamed_54.xxx;
				fragment_unnamed_44.x = fragment_unnamed_84.x;
				fragment_unnamed_44.y = fragment_unnamed_84.y;
				fragment_unnamed_44.z = fragment_unnamed_84.z;
				float3 fragment_unnamed_105 = fragment_unnamed_44.yyy * unity_WorldToCamera__array[1].xyz;
				fragment_unnamed_92.x = fragment_unnamed_105.x;
				fragment_unnamed_92.y = fragment_unnamed_105.y;
				fragment_unnamed_92.z = fragment_unnamed_105.z;
				float4 fragment_unnamed_116 = fragment_unnamed_44;
				float3 fragment_unnamed_121 = (unity_WorldToCamera__array[0].xyz * fragment_unnamed_116.xxx) + fragment_unnamed_92.xyz;
				fragment_unnamed_44.x = fragment_unnamed_121.x;
				fragment_unnamed_44.y = fragment_unnamed_121.y;
				fragment_unnamed_44.w = fragment_unnamed_121.z;
				float4 fragment_unnamed_133 = fragment_unnamed_44;
				float4 fragment_unnamed_136 = fragment_unnamed_44;
				float3 fragment_unnamed_138 = (unity_WorldToCamera__array[2].xyz * fragment_unnamed_133.zzz) + fragment_unnamed_136.xyw;
				fragment_unnamed_44.x = fragment_unnamed_138.x;
				fragment_unnamed_44.y = fragment_unnamed_138.y;
				fragment_unnamed_44.z = fragment_unnamed_138.z;
				fragment_unnamed_9 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_9.xy, 0.0f);
				fragment_unnamed_150 = (-unity_OrthoParams.w) + 1.0f;
				fragment_unnamed_9.x *= _ZBufferParams.x;
				fragment_unnamed_54.x = ((-unity_OrthoParams.w) * fragment_unnamed_9.x) + 1.0f;
				fragment_unnamed_9.x = (fragment_unnamed_150 * fragment_unnamed_9.x) + _ZBufferParams.y;
				fragment_unnamed_9.x = fragment_unnamed_54.x / fragment_unnamed_9.x;
				fragment_unnamed_65 = bool4(fragment_input_0.xyxy.x < 0.0f.xxxx.x, fragment_input_0.xyxy.y < 0.0f.xxxx.y, fragment_input_0.xyxy.z < 0.0f.xxxx.z, fragment_input_0.xyxy.w < 0.0f.xxxx.w).xy;
				fragment_unnamed_193.x = int((uint(fragment_unnamed_65.y) * 4294967295u) | (uint(fragment_unnamed_65.x) * 4294967295u));
				fragment_unnamed_207 = bool4(float4(1.0f, 1.0f, 0.0f, 0.0f).x < fragment_input_0.xyxx.x, float4(1.0f, 1.0f, 0.0f, 0.0f).y < fragment_input_0.xyxx.y, float4(1.0f, 1.0f, 0.0f, 0.0f).z < fragment_input_0.xyxx.z, float4(1.0f, 1.0f, 0.0f, 0.0f).w < fragment_input_0.xyxx.w).xy;
				fragment_unnamed_193.y = int((uint(fragment_unnamed_207.y) * 4294967295u) | (uint(fragment_unnamed_207.x) * 4294967295u));
				fragment_unnamed_193 = int2(uint2(fragment_unnamed_193) & uint2(1u, 1u));
				fragment_unnamed_193.x = fragment_unnamed_193.y + fragment_unnamed_193.x;
				fragment_unnamed_54.x = float(fragment_unnamed_193.x);
				fragment_unnamed_240 = 9.9999997473787516355514526367188e-06f >= fragment_unnamed_9.x;
				fragment_unnamed_245 = float(fragment_unnamed_240);
				fragment_unnamed_54.x = fragment_unnamed_245 + fragment_unnamed_54.x;
				fragment_unnamed_54.x *= 100000000.0f;
				fragment_unnamed_92.z = (fragment_unnamed_9.x * _ProjectionParams.z) + fragment_unnamed_54.x;
				float2 fragment_unnamed_272 = (fragment_input_0 * 2.0f.xx) + (-1.0f).xx;
				fragment_unnamed_9.x = fragment_unnamed_272.x;
				fragment_unnamed_9.z = fragment_unnamed_272.y;
				float4 fragment_unnamed_277 = fragment_unnamed_9;
				float2 fragment_unnamed_284 = fragment_unnamed_277.xz + (-unity_CameraProjection__array[2].xy);
				fragment_unnamed_9.x = fragment_unnamed_284.x;
				fragment_unnamed_9.z = fragment_unnamed_284.y;
				fragment_unnamed_289.x = unity_CameraProjection__array[0].x;
				fragment_unnamed_289.y = unity_CameraProjection__array[1].y;
				float4 fragment_unnamed_296 = fragment_unnamed_9;
				float2 fragment_unnamed_299 = fragment_unnamed_296.xz / fragment_unnamed_289;
				fragment_unnamed_9.x = fragment_unnamed_299.x;
				fragment_unnamed_9.z = fragment_unnamed_299.y;
				fragment_unnamed_245 = (-fragment_unnamed_92.z) + 1.0f;
				fragment_unnamed_245 = (unity_OrthoParams.w * fragment_unnamed_245) + fragment_unnamed_92.z;
				float2 fragment_unnamed_319 = fragment_unnamed_245.xx * fragment_unnamed_9.xz;
				fragment_unnamed_92.x = fragment_unnamed_319.x;
				fragment_unnamed_92.y = fragment_unnamed_319.y;
				fragment_unnamed_324 = int(_AOParams.w);
				fragment_unnamed_54 = fragment_input_0 * _AOParams.zz;
				fragment_unnamed_54 *= _ScreenParams.xy;
				fragment_unnamed_54 = floor(fragment_unnamed_54);
				fragment_unnamed_54.x = dot(float2(0.067110560834407806396484375f, 0.005837149918079376220703125f), fragment_unnamed_54);
				fragment_unnamed_54.x = frac(fragment_unnamed_54.x);
				fragment_unnamed_54.x *= 52.98291778564453125f;
				fragment_unnamed_54.x = frac(fragment_unnamed_54.x);
				fragment_unnamed_359.x = 12.98980045318603515625f;
				fragment_unnamed_245 = 0.0f;
				float3 fragment_unnamed_505;
				for (int fragment_unnamed_363 = 0; fragment_unnamed_363 < fragment_unnamed_324; fragment_unnamed_363++)
				{
					fragment_unnamed_372 = float(fragment_unnamed_363);
					fragment_unnamed_359.y = (fragment_input_0.x * 1.0000000133514319600180897396058e-10f) + fragment_unnamed_372;
					fragment_unnamed_383.x = fragment_unnamed_359.y * 78.233001708984375f;
					fragment_unnamed_383.x = sin(fragment_unnamed_383.x);
					fragment_unnamed_383.x *= 43758.546875f;
					fragment_unnamed_383.x = frac(fragment_unnamed_383.x);
					fragment_unnamed_383.x = fragment_unnamed_54.x + fragment_unnamed_383.x;
					fragment_unnamed_383.x = frac(fragment_unnamed_383.x);
					fragment_unnamed_412.z = (fragment_unnamed_383.x * 2.0f) + (-1.0f);
					fragment_unnamed_383.x = dot(fragment_unnamed_359, float2(1.0f, 78.233001708984375f));
					fragment_unnamed_383.x = sin(fragment_unnamed_383.x);
					fragment_unnamed_383.x *= 43758.546875f;
					fragment_unnamed_383.x = frac(fragment_unnamed_383.x);
					fragment_unnamed_383.x = fragment_unnamed_54.x + fragment_unnamed_383.x;
					fragment_unnamed_383.x *= 6.283185482025146484375f;
					fragment_unnamed_445 = sin(fragment_unnamed_383.x);
					fragment_unnamed_449.x = cos(fragment_unnamed_383.x);
					fragment_unnamed_383.x = ((-fragment_unnamed_412.z) * fragment_unnamed_412.z) + 1.0f;
					fragment_unnamed_383.x = sqrt(fragment_unnamed_383.x);
					fragment_unnamed_449.y = fragment_unnamed_445;
					float2 fragment_unnamed_471 = fragment_unnamed_383.xx * fragment_unnamed_449;
					fragment_unnamed_412.x = fragment_unnamed_471.x;
					fragment_unnamed_412.y = fragment_unnamed_471.y;
					fragment_unnamed_372 += 1.0f;
					fragment_unnamed_372 /= _AOParams.w;
					fragment_unnamed_372 = sqrt(fragment_unnamed_372);
					fragment_unnamed_372 *= _AOParams.y;
					fragment_unnamed_489 = fragment_unnamed_372.xxx * fragment_unnamed_412.xyz;
					fragment_unnamed_372 = dot(-fragment_unnamed_44.xyz, fragment_unnamed_489);
					fragment_unnamed_500 = fragment_unnamed_372 >= 0.0f;
					if (fragment_unnamed_500)
					{
						fragment_unnamed_505 = -fragment_unnamed_489;
					}
					else
					{
						fragment_unnamed_505 = fragment_unnamed_489;
					}
					fragment_unnamed_489 = fragment_unnamed_505;
					fragment_unnamed_489 = fragment_unnamed_92.xyz + fragment_unnamed_489;
					fragment_unnamed_383 = fragment_unnamed_489.yy * unity_CameraProjection__array[1].xy;
					fragment_unnamed_383 = (unity_CameraProjection__array[0].xy * fragment_unnamed_489.xx) + fragment_unnamed_383;
					fragment_unnamed_383 = (unity_CameraProjection__array[2].xy * fragment_unnamed_489.zz) + fragment_unnamed_383;
					fragment_unnamed_372 = (-fragment_unnamed_489.z) + 1.0f;
					fragment_unnamed_372 = (unity_OrthoParams.w * fragment_unnamed_372) + fragment_unnamed_489.z;
					fragment_unnamed_383 /= fragment_unnamed_372.xx;
					fragment_unnamed_383 += 1.0f.xx;
					float2 fragment_unnamed_560 = fragment_unnamed_383 * 0.5f.xx;
					fragment_unnamed_489.x = fragment_unnamed_560.x;
					fragment_unnamed_489.y = fragment_unnamed_560.y;
					float3 fragment_unnamed_565 = fragment_unnamed_489;
					float2 fragment_unnamed_569 = clamp(fragment_unnamed_565.xy, 0.0f.xx, 1.0f.xx);
					fragment_unnamed_489.x = fragment_unnamed_569.x;
					fragment_unnamed_489.y = fragment_unnamed_569.y;
					float3 fragment_unnamed_574 = fragment_unnamed_489;
					float2 fragment_unnamed_578 = fragment_unnamed_574.xy * _RenderViewportScaleFactor.xx;
					fragment_unnamed_489.x = fragment_unnamed_578.x;
					fragment_unnamed_489.y = fragment_unnamed_578.y;
					fragment_unnamed_412 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_489.xy, 0.0f);
					fragment_unnamed_372 = fragment_unnamed_412.x * _ZBufferParams.x;
					fragment_unnamed_489.x = ((-unity_OrthoParams.w) * fragment_unnamed_372) + 1.0f;
					fragment_unnamed_372 = (fragment_unnamed_150 * fragment_unnamed_372) + _ZBufferParams.y;
					fragment_unnamed_372 = fragment_unnamed_489.x / fragment_unnamed_372;
					fragment_unnamed_609 = bool4(fragment_unnamed_383.xyxx.x < 0.0f.xxxx.x, fragment_unnamed_383.xyxx.y < 0.0f.xxxx.y, fragment_unnamed_383.xyxx.z < 0.0f.xxxx.z, fragment_unnamed_383.xyxx.w < 0.0f.xxxx.w).xy;
					fragment_unnamed_614.x = int((uint(fragment_unnamed_609.y) * 4294967295u) | (uint(fragment_unnamed_609.x) * 4294967295u));
					fragment_unnamed_626 = bool4(2.0f.xxxx.x < fragment_unnamed_383.xyxy.x, 2.0f.xxxx.y < fragment_unnamed_383.xyxy.y, 2.0f.xxxx.z < fragment_unnamed_383.xyxy.z, 2.0f.xxxx.w < fragment_unnamed_383.xyxy.w).xy;
					fragment_unnamed_614.y = int((uint(fragment_unnamed_626.y) * 4294967295u) | (uint(fragment_unnamed_626.x) * 4294967295u));
					fragment_unnamed_614 = int2(uint2(fragment_unnamed_614) & uint2(1u, 1u));
					fragment_unnamed_614.x = fragment_unnamed_614.y + fragment_unnamed_614.x;
					fragment_unnamed_489.x = float(fragment_unnamed_614.x);
					fragment_unnamed_626.x = 9.9999997473787516355514526367188e-06f >= fragment_unnamed_372;
					fragment_unnamed_660 = float(fragment_unnamed_626.x);
					fragment_unnamed_489.x = fragment_unnamed_660 + fragment_unnamed_489.x;
					fragment_unnamed_489.x *= 100000000.0f;
					fragment_unnamed_412.z = (fragment_unnamed_372 * _ProjectionParams.z) + fragment_unnamed_489.x;
					fragment_unnamed_383 += (-unity_CameraProjection__array[2].xy);
					fragment_unnamed_383 += (-1.0f).xx;
					fragment_unnamed_383 /= fragment_unnamed_289;
					fragment_unnamed_372 = (-fragment_unnamed_412.z) + 1.0f;
					fragment_unnamed_372 = (unity_OrthoParams.w * fragment_unnamed_372) + fragment_unnamed_412.z;
					float2 fragment_unnamed_706 = fragment_unnamed_372.xx * fragment_unnamed_383;
					fragment_unnamed_412.x = fragment_unnamed_706.x;
					fragment_unnamed_412.y = fragment_unnamed_706.y;
					fragment_unnamed_489 = (-fragment_unnamed_92.xyz) + fragment_unnamed_412.xyz;
					fragment_unnamed_372 = dot(fragment_unnamed_489, fragment_unnamed_44.xyz);
					fragment_unnamed_372 = ((-fragment_unnamed_92.z) * 0.00200000009499490261077880859375f) + fragment_unnamed_372;
					fragment_unnamed_372 = max(fragment_unnamed_372, 0.0f);
					fragment_unnamed_383.x = dot(fragment_unnamed_489, fragment_unnamed_489);
					fragment_unnamed_383.x += 9.9999997473787516355514526367188e-05f;
					fragment_unnamed_372 /= fragment_unnamed_383.x;
					fragment_unnamed_245 += fragment_unnamed_372;
				}
				fragment_unnamed_9.x = fragment_unnamed_245 * _AOParams.y;
				fragment_unnamed_9.x *= _AOParams.x;
				fragment_unnamed_9.x /= _AOParams.w;
				fragment_unnamed_9.x = max(abs(fragment_unnamed_9.x), 1.1920928955078125e-07f);
				fragment_unnamed_9.x = log2(fragment_unnamed_9.x);
				fragment_unnamed_9.x *= 0.60000002384185791015625f;
				fragment_unnamed_9.x = exp2(fragment_unnamed_9.x);
				fragment_unnamed_92 = _CameraDepthTexture.Sample(sampler_CameraDepthTexture, fragment_input_1);
				fragment_unnamed_54.x = fragment_unnamed_92.x * _ZBufferParams.x;
				fragment_unnamed_245 = ((-unity_OrthoParams.w) * fragment_unnamed_54.x) + 1.0f;
				fragment_unnamed_150 = (fragment_unnamed_150 * fragment_unnamed_54.x) + _ZBufferParams.y;
				fragment_unnamed_150 = fragment_unnamed_245 / fragment_unnamed_150;
				fragment_unnamed_150 = (fragment_unnamed_150 * _ProjectionParams.z) + (-_ProjectionParams.y);
				fragment_unnamed_150 *= (-_FogParams.x);
				fragment_unnamed_150 = exp2(fragment_unnamed_150);
				fragment_unnamed_150 = min(fragment_unnamed_150, 1.0f);
				fragment_output_0.x = fragment_unnamed_150 * fragment_unnamed_9.x;
				float3 fragment_unnamed_842 = (fragment_unnamed_44.xyz * 0.5f.xxx) + 0.5f.xxx;
				fragment_output_0.y = fragment_unnamed_842.x;
				fragment_output_0.z = fragment_unnamed_842.y;
				fragment_output_0.w = fragment_unnamed_842.z;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				unity_WorldToCamera__array[0] = float4(unity_WorldToCamera[0][0], unity_WorldToCamera[1][0], unity_WorldToCamera[2][0], unity_WorldToCamera[3][0]);
				unity_WorldToCamera__array[1] = float4(unity_WorldToCamera[0][1], unity_WorldToCamera[1][1], unity_WorldToCamera[2][1], unity_WorldToCamera[3][1]);
				unity_WorldToCamera__array[2] = float4(unity_WorldToCamera[0][2], unity_WorldToCamera[1][2], unity_WorldToCamera[2][2], unity_WorldToCamera[3][2]);
				unity_WorldToCamera__array[3] = float4(unity_WorldToCamera[0][3], unity_WorldToCamera[1][3], unity_WorldToCamera[2][3], unity_WorldToCamera[3][3]);

				unity_CameraProjection__array[0] = float4(unity_CameraProjection[0][0], unity_CameraProjection[1][0], unity_CameraProjection[2][0], unity_CameraProjection[3][0]);
				unity_CameraProjection__array[1] = float4(unity_CameraProjection[0][1], unity_CameraProjection[1][1], unity_CameraProjection[2][1], unity_CameraProjection[3][1]);
				unity_CameraProjection__array[2] = float4(unity_CameraProjection[0][2], unity_CameraProjection[1][2], unity_CameraProjection[2][2], unity_CameraProjection[3][2]);
				unity_CameraProjection__array[3] = float4(unity_CameraProjection[0][3], unity_CameraProjection[1][3], unity_CameraProjection[2][3], unity_CameraProjection[3][3]);

				fragment_input_0 = stage_input.fragment_input_0;
				fragment_input_1 = stage_input.fragment_input_1;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				return stage_output;
			}

			#endif // defined(APPLY_FORWARD_FOG) && defined(FOG_EXP) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)


			#if defined(APPLY_FORWARD_FOG) && defined(FOG_EXP2) && !defined(FOG_LINEAR) && !defined(FOG_EXP)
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


			float _RenderViewportScaleFactor;
			float4x4 unity_WorldToCamera; // hlslcc_mtx4x4unity_WorldToCamera
			float4 unity_OrthoParams;
			float4 _ZBufferParams;
			float4 _ProjectionParams;
			float4x4 unity_CameraProjection; // hlslcc_mtx4x4unity_CameraProjection
			float4 _AOParams;
			float4 _ScreenParams;
			float3 _FogParams;

			static float4 unity_WorldToCamera__array[4];
			static float4 unity_CameraProjection__array[4];
			Texture2D<float4> _CameraGBufferTexture2;
			SamplerState sampler_CameraGBufferTexture2;
			Texture2D<float4> _CameraDepthTexture;
			SamplerState sampler_CameraDepthTexture;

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
			static float4 fragment_unnamed_44;
			static float2 fragment_unnamed_54;
			static bool2 fragment_unnamed_65;
			static float4 fragment_unnamed_92;
			static float fragment_unnamed_150;
			static int2 fragment_unnamed_193;
			static bool2 fragment_unnamed_207;
			static bool fragment_unnamed_240;
			static float fragment_unnamed_245;
			static float2 fragment_unnamed_289;
			static int fragment_unnamed_324;
			static float2 fragment_unnamed_359;
			static float fragment_unnamed_372;
			static float2 fragment_unnamed_383;
			static float4 fragment_unnamed_412;
			static float fragment_unnamed_445;
			static float2 fragment_unnamed_449;
			static float3 fragment_unnamed_489;
			static bool fragment_unnamed_500;
			static bool2 fragment_unnamed_609;
			static int2 fragment_unnamed_614;
			static bool2 fragment_unnamed_626;
			static float fragment_unnamed_660;
			static int fragment_unnamed_851;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.x;
				fragment_unnamed_9.y = fragment_input_0.y;
				float4 fragment_unnamed_22 = fragment_unnamed_9;
				float2 fragment_unnamed_28 = clamp(fragment_unnamed_22.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_9.x = fragment_unnamed_28.x;
				fragment_unnamed_9.y = fragment_unnamed_28.y;
				float4 fragment_unnamed_33 = fragment_unnamed_9;
				float2 fragment_unnamed_39 = fragment_unnamed_33.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_9.x = fragment_unnamed_39.x;
				fragment_unnamed_9.y = fragment_unnamed_39.y;
				fragment_unnamed_44 = _CameraGBufferTexture2.Sample(sampler_CameraGBufferTexture2, fragment_unnamed_9.xy);
				fragment_unnamed_54.x = dot(fragment_unnamed_44.xyz, fragment_unnamed_44.xyz);
				fragment_unnamed_65.x = fragment_unnamed_54.x != 0.0f;
				fragment_unnamed_54.x = fragment_unnamed_65.x ? (-1.0f) : (-0.0f);
				float4 fragment_unnamed_77 = fragment_unnamed_44;
				float3 fragment_unnamed_84 = (fragment_unnamed_77.xyz * 2.0f.xxx) + fragment_unnamed_54.xxx;
				fragment_unnamed_44.x = fragment_unnamed_84.x;
				fragment_unnamed_44.y = fragment_unnamed_84.y;
				fragment_unnamed_44.z = fragment_unnamed_84.z;
				float3 fragment_unnamed_105 = fragment_unnamed_44.yyy * unity_WorldToCamera__array[1].xyz;
				fragment_unnamed_92.x = fragment_unnamed_105.x;
				fragment_unnamed_92.y = fragment_unnamed_105.y;
				fragment_unnamed_92.z = fragment_unnamed_105.z;
				float4 fragment_unnamed_116 = fragment_unnamed_44;
				float3 fragment_unnamed_121 = (unity_WorldToCamera__array[0].xyz * fragment_unnamed_116.xxx) + fragment_unnamed_92.xyz;
				fragment_unnamed_44.x = fragment_unnamed_121.x;
				fragment_unnamed_44.y = fragment_unnamed_121.y;
				fragment_unnamed_44.w = fragment_unnamed_121.z;
				float4 fragment_unnamed_133 = fragment_unnamed_44;
				float4 fragment_unnamed_136 = fragment_unnamed_44;
				float3 fragment_unnamed_138 = (unity_WorldToCamera__array[2].xyz * fragment_unnamed_133.zzz) + fragment_unnamed_136.xyw;
				fragment_unnamed_44.x = fragment_unnamed_138.x;
				fragment_unnamed_44.y = fragment_unnamed_138.y;
				fragment_unnamed_44.z = fragment_unnamed_138.z;
				fragment_unnamed_9 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_9.xy, 0.0f);
				fragment_unnamed_150 = (-unity_OrthoParams.w) + 1.0f;
				fragment_unnamed_9.x *= _ZBufferParams.x;
				fragment_unnamed_54.x = ((-unity_OrthoParams.w) * fragment_unnamed_9.x) + 1.0f;
				fragment_unnamed_9.x = (fragment_unnamed_150 * fragment_unnamed_9.x) + _ZBufferParams.y;
				fragment_unnamed_9.x = fragment_unnamed_54.x / fragment_unnamed_9.x;
				fragment_unnamed_65 = bool4(fragment_input_0.xyxy.x < 0.0f.xxxx.x, fragment_input_0.xyxy.y < 0.0f.xxxx.y, fragment_input_0.xyxy.z < 0.0f.xxxx.z, fragment_input_0.xyxy.w < 0.0f.xxxx.w).xy;
				fragment_unnamed_193.x = int((uint(fragment_unnamed_65.y) * 4294967295u) | (uint(fragment_unnamed_65.x) * 4294967295u));
				fragment_unnamed_207 = bool4(float4(1.0f, 1.0f, 0.0f, 0.0f).x < fragment_input_0.xyxx.x, float4(1.0f, 1.0f, 0.0f, 0.0f).y < fragment_input_0.xyxx.y, float4(1.0f, 1.0f, 0.0f, 0.0f).z < fragment_input_0.xyxx.z, float4(1.0f, 1.0f, 0.0f, 0.0f).w < fragment_input_0.xyxx.w).xy;
				fragment_unnamed_193.y = int((uint(fragment_unnamed_207.y) * 4294967295u) | (uint(fragment_unnamed_207.x) * 4294967295u));
				fragment_unnamed_193 = int2(uint2(fragment_unnamed_193) & uint2(1u, 1u));
				fragment_unnamed_193.x = fragment_unnamed_193.y + fragment_unnamed_193.x;
				fragment_unnamed_54.x = float(fragment_unnamed_193.x);
				fragment_unnamed_240 = 9.9999997473787516355514526367188e-06f >= fragment_unnamed_9.x;
				fragment_unnamed_245 = float(fragment_unnamed_240);
				fragment_unnamed_54.x = fragment_unnamed_245 + fragment_unnamed_54.x;
				fragment_unnamed_54.x *= 100000000.0f;
				fragment_unnamed_92.z = (fragment_unnamed_9.x * _ProjectionParams.z) + fragment_unnamed_54.x;
				float2 fragment_unnamed_272 = (fragment_input_0 * 2.0f.xx) + (-1.0f).xx;
				fragment_unnamed_9.x = fragment_unnamed_272.x;
				fragment_unnamed_9.z = fragment_unnamed_272.y;
				float4 fragment_unnamed_277 = fragment_unnamed_9;
				float2 fragment_unnamed_284 = fragment_unnamed_277.xz + (-unity_CameraProjection__array[2].xy);
				fragment_unnamed_9.x = fragment_unnamed_284.x;
				fragment_unnamed_9.z = fragment_unnamed_284.y;
				fragment_unnamed_289.x = unity_CameraProjection__array[0].x;
				fragment_unnamed_289.y = unity_CameraProjection__array[1].y;
				float4 fragment_unnamed_296 = fragment_unnamed_9;
				float2 fragment_unnamed_299 = fragment_unnamed_296.xz / fragment_unnamed_289;
				fragment_unnamed_9.x = fragment_unnamed_299.x;
				fragment_unnamed_9.z = fragment_unnamed_299.y;
				fragment_unnamed_245 = (-fragment_unnamed_92.z) + 1.0f;
				fragment_unnamed_245 = (unity_OrthoParams.w * fragment_unnamed_245) + fragment_unnamed_92.z;
				float2 fragment_unnamed_319 = fragment_unnamed_245.xx * fragment_unnamed_9.xz;
				fragment_unnamed_92.x = fragment_unnamed_319.x;
				fragment_unnamed_92.y = fragment_unnamed_319.y;
				fragment_unnamed_324 = int(_AOParams.w);
				fragment_unnamed_54 = fragment_input_0 * _AOParams.zz;
				fragment_unnamed_54 *= _ScreenParams.xy;
				fragment_unnamed_54 = floor(fragment_unnamed_54);
				fragment_unnamed_54.x = dot(float2(0.067110560834407806396484375f, 0.005837149918079376220703125f), fragment_unnamed_54);
				fragment_unnamed_54.x = frac(fragment_unnamed_54.x);
				fragment_unnamed_54.x *= 52.98291778564453125f;
				fragment_unnamed_54.x = frac(fragment_unnamed_54.x);
				fragment_unnamed_359.x = 12.98980045318603515625f;
				fragment_unnamed_245 = 0.0f;
				float3 fragment_unnamed_505;
				for (int fragment_unnamed_363 = 0; fragment_unnamed_363 < fragment_unnamed_324; fragment_unnamed_363++)
				{
					fragment_unnamed_372 = float(fragment_unnamed_363);
					fragment_unnamed_359.y = (fragment_input_0.x * 1.0000000133514319600180897396058e-10f) + fragment_unnamed_372;
					fragment_unnamed_383.x = fragment_unnamed_359.y * 78.233001708984375f;
					fragment_unnamed_383.x = sin(fragment_unnamed_383.x);
					fragment_unnamed_383.x *= 43758.546875f;
					fragment_unnamed_383.x = frac(fragment_unnamed_383.x);
					fragment_unnamed_383.x = fragment_unnamed_54.x + fragment_unnamed_383.x;
					fragment_unnamed_383.x = frac(fragment_unnamed_383.x);
					fragment_unnamed_412.z = (fragment_unnamed_383.x * 2.0f) + (-1.0f);
					fragment_unnamed_383.x = dot(fragment_unnamed_359, float2(1.0f, 78.233001708984375f));
					fragment_unnamed_383.x = sin(fragment_unnamed_383.x);
					fragment_unnamed_383.x *= 43758.546875f;
					fragment_unnamed_383.x = frac(fragment_unnamed_383.x);
					fragment_unnamed_383.x = fragment_unnamed_54.x + fragment_unnamed_383.x;
					fragment_unnamed_383.x *= 6.283185482025146484375f;
					fragment_unnamed_445 = sin(fragment_unnamed_383.x);
					fragment_unnamed_449.x = cos(fragment_unnamed_383.x);
					fragment_unnamed_383.x = ((-fragment_unnamed_412.z) * fragment_unnamed_412.z) + 1.0f;
					fragment_unnamed_383.x = sqrt(fragment_unnamed_383.x);
					fragment_unnamed_449.y = fragment_unnamed_445;
					float2 fragment_unnamed_471 = fragment_unnamed_383.xx * fragment_unnamed_449;
					fragment_unnamed_412.x = fragment_unnamed_471.x;
					fragment_unnamed_412.y = fragment_unnamed_471.y;
					fragment_unnamed_372 += 1.0f;
					fragment_unnamed_372 /= _AOParams.w;
					fragment_unnamed_372 = sqrt(fragment_unnamed_372);
					fragment_unnamed_372 *= _AOParams.y;
					fragment_unnamed_489 = fragment_unnamed_372.xxx * fragment_unnamed_412.xyz;
					fragment_unnamed_372 = dot(-fragment_unnamed_44.xyz, fragment_unnamed_489);
					fragment_unnamed_500 = fragment_unnamed_372 >= 0.0f;
					if (fragment_unnamed_500)
					{
						fragment_unnamed_505 = -fragment_unnamed_489;
					}
					else
					{
						fragment_unnamed_505 = fragment_unnamed_489;
					}
					fragment_unnamed_489 = fragment_unnamed_505;
					fragment_unnamed_489 = fragment_unnamed_92.xyz + fragment_unnamed_489;
					fragment_unnamed_383 = fragment_unnamed_489.yy * unity_CameraProjection__array[1].xy;
					fragment_unnamed_383 = (unity_CameraProjection__array[0].xy * fragment_unnamed_489.xx) + fragment_unnamed_383;
					fragment_unnamed_383 = (unity_CameraProjection__array[2].xy * fragment_unnamed_489.zz) + fragment_unnamed_383;
					fragment_unnamed_372 = (-fragment_unnamed_489.z) + 1.0f;
					fragment_unnamed_372 = (unity_OrthoParams.w * fragment_unnamed_372) + fragment_unnamed_489.z;
					fragment_unnamed_383 /= fragment_unnamed_372.xx;
					fragment_unnamed_383 += 1.0f.xx;
					float2 fragment_unnamed_560 = fragment_unnamed_383 * 0.5f.xx;
					fragment_unnamed_489.x = fragment_unnamed_560.x;
					fragment_unnamed_489.y = fragment_unnamed_560.y;
					float3 fragment_unnamed_565 = fragment_unnamed_489;
					float2 fragment_unnamed_569 = clamp(fragment_unnamed_565.xy, 0.0f.xx, 1.0f.xx);
					fragment_unnamed_489.x = fragment_unnamed_569.x;
					fragment_unnamed_489.y = fragment_unnamed_569.y;
					float3 fragment_unnamed_574 = fragment_unnamed_489;
					float2 fragment_unnamed_578 = fragment_unnamed_574.xy * _RenderViewportScaleFactor.xx;
					fragment_unnamed_489.x = fragment_unnamed_578.x;
					fragment_unnamed_489.y = fragment_unnamed_578.y;
					fragment_unnamed_412 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_unnamed_489.xy, 0.0f);
					fragment_unnamed_372 = fragment_unnamed_412.x * _ZBufferParams.x;
					fragment_unnamed_489.x = ((-unity_OrthoParams.w) * fragment_unnamed_372) + 1.0f;
					fragment_unnamed_372 = (fragment_unnamed_150 * fragment_unnamed_372) + _ZBufferParams.y;
					fragment_unnamed_372 = fragment_unnamed_489.x / fragment_unnamed_372;
					fragment_unnamed_609 = bool4(fragment_unnamed_383.xyxx.x < 0.0f.xxxx.x, fragment_unnamed_383.xyxx.y < 0.0f.xxxx.y, fragment_unnamed_383.xyxx.z < 0.0f.xxxx.z, fragment_unnamed_383.xyxx.w < 0.0f.xxxx.w).xy;
					fragment_unnamed_614.x = int((uint(fragment_unnamed_609.y) * 4294967295u) | (uint(fragment_unnamed_609.x) * 4294967295u));
					fragment_unnamed_626 = bool4(2.0f.xxxx.x < fragment_unnamed_383.xyxy.x, 2.0f.xxxx.y < fragment_unnamed_383.xyxy.y, 2.0f.xxxx.z < fragment_unnamed_383.xyxy.z, 2.0f.xxxx.w < fragment_unnamed_383.xyxy.w).xy;
					fragment_unnamed_614.y = int((uint(fragment_unnamed_626.y) * 4294967295u) | (uint(fragment_unnamed_626.x) * 4294967295u));
					fragment_unnamed_614 = int2(uint2(fragment_unnamed_614) & uint2(1u, 1u));
					fragment_unnamed_614.x = fragment_unnamed_614.y + fragment_unnamed_614.x;
					fragment_unnamed_489.x = float(fragment_unnamed_614.x);
					fragment_unnamed_626.x = 9.9999997473787516355514526367188e-06f >= fragment_unnamed_372;
					fragment_unnamed_660 = float(fragment_unnamed_626.x);
					fragment_unnamed_489.x = fragment_unnamed_660 + fragment_unnamed_489.x;
					fragment_unnamed_489.x *= 100000000.0f;
					fragment_unnamed_412.z = (fragment_unnamed_372 * _ProjectionParams.z) + fragment_unnamed_489.x;
					fragment_unnamed_383 += (-unity_CameraProjection__array[2].xy);
					fragment_unnamed_383 += (-1.0f).xx;
					fragment_unnamed_383 /= fragment_unnamed_289;
					fragment_unnamed_372 = (-fragment_unnamed_412.z) + 1.0f;
					fragment_unnamed_372 = (unity_OrthoParams.w * fragment_unnamed_372) + fragment_unnamed_412.z;
					float2 fragment_unnamed_706 = fragment_unnamed_372.xx * fragment_unnamed_383;
					fragment_unnamed_412.x = fragment_unnamed_706.x;
					fragment_unnamed_412.y = fragment_unnamed_706.y;
					fragment_unnamed_489 = (-fragment_unnamed_92.xyz) + fragment_unnamed_412.xyz;
					fragment_unnamed_372 = dot(fragment_unnamed_489, fragment_unnamed_44.xyz);
					fragment_unnamed_372 = ((-fragment_unnamed_92.z) * 0.00200000009499490261077880859375f) + fragment_unnamed_372;
					fragment_unnamed_372 = max(fragment_unnamed_372, 0.0f);
					fragment_unnamed_383.x = dot(fragment_unnamed_489, fragment_unnamed_489);
					fragment_unnamed_383.x += 9.9999997473787516355514526367188e-05f;
					fragment_unnamed_372 /= fragment_unnamed_383.x;
					fragment_unnamed_245 += fragment_unnamed_372;
				}
				fragment_unnamed_9.x = fragment_unnamed_245 * _AOParams.y;
				fragment_unnamed_9.x *= _AOParams.x;
				fragment_unnamed_9.x /= _AOParams.w;
				fragment_unnamed_9.x = max(abs(fragment_unnamed_9.x), 1.1920928955078125e-07f);
				fragment_unnamed_9.x = log2(fragment_unnamed_9.x);
				fragment_unnamed_9.x *= 0.60000002384185791015625f;
				fragment_unnamed_9.x = exp2(fragment_unnamed_9.x);
				fragment_unnamed_92 = _CameraDepthTexture.Sample(sampler_CameraDepthTexture, fragment_input_1);
				fragment_unnamed_54.x = fragment_unnamed_92.x * _ZBufferParams.x;
				fragment_unnamed_245 = ((-unity_OrthoParams.w) * fragment_unnamed_54.x) + 1.0f;
				fragment_unnamed_150 = (fragment_unnamed_150 * fragment_unnamed_54.x) + _ZBufferParams.y;
				fragment_unnamed_150 = fragment_unnamed_245 / fragment_unnamed_150;
				fragment_unnamed_150 = (fragment_unnamed_150 * _ProjectionParams.z) + (-_ProjectionParams.y);
				fragment_unnamed_150 *= _FogParams.x;
				fragment_unnamed_150 *= (-fragment_unnamed_150);
				fragment_unnamed_150 = exp2(fragment_unnamed_150);
				fragment_output_0.x = fragment_unnamed_150 * fragment_unnamed_9.x;
				float3 fragment_unnamed_843 = (fragment_unnamed_44.xyz * 0.5f.xxx) + 0.5f.xxx;
				fragment_output_0.y = fragment_unnamed_843.x;
				fragment_output_0.z = fragment_unnamed_843.y;
				fragment_output_0.w = fragment_unnamed_843.z;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				unity_WorldToCamera__array[0] = float4(unity_WorldToCamera[0][0], unity_WorldToCamera[1][0], unity_WorldToCamera[2][0], unity_WorldToCamera[3][0]);
				unity_WorldToCamera__array[1] = float4(unity_WorldToCamera[0][1], unity_WorldToCamera[1][1], unity_WorldToCamera[2][1], unity_WorldToCamera[3][1]);
				unity_WorldToCamera__array[2] = float4(unity_WorldToCamera[0][2], unity_WorldToCamera[1][2], unity_WorldToCamera[2][2], unity_WorldToCamera[3][2]);
				unity_WorldToCamera__array[3] = float4(unity_WorldToCamera[0][3], unity_WorldToCamera[1][3], unity_WorldToCamera[2][3], unity_WorldToCamera[3][3]);

				unity_CameraProjection__array[0] = float4(unity_CameraProjection[0][0], unity_CameraProjection[1][0], unity_CameraProjection[2][0], unity_CameraProjection[3][0]);
				unity_CameraProjection__array[1] = float4(unity_CameraProjection[0][1], unity_CameraProjection[1][1], unity_CameraProjection[2][1], unity_CameraProjection[3][1]);
				unity_CameraProjection__array[2] = float4(unity_CameraProjection[0][2], unity_CameraProjection[1][2], unity_CameraProjection[2][2], unity_CameraProjection[3][2]);
				unity_CameraProjection__array[3] = float4(unity_CameraProjection[0][3], unity_CameraProjection[1][3], unity_CameraProjection[2][3], unity_CameraProjection[3][3]);

				fragment_input_0 = stage_input.fragment_input_0;
				fragment_input_1 = stage_input.fragment_input_1;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				return stage_output;
			}

			#endif // defined(APPLY_FORWARD_FOG) && defined(FOG_EXP2) && !defined(FOG_LINEAR) && !defined(FOG_EXP)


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
			GpuProgramID 156526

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


			float4 _MainTex_TexelSize;
			float _RenderViewportScaleFactor;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;
			Texture2D<float4> _CameraDepthNormalsTexture;
			SamplerState sampler_CameraDepthNormalsTexture;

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
			static float4 fragment_unnamed_22;
			static float4 fragment_unnamed_62;
			static float3 fragment_unnamed_77;
			static float4 fragment_unnamed_86;
			static float fragment_unnamed_107;
			static float3 fragment_unnamed_115;
			static float fragment_unnamed_173;
			static float4 fragment_unnamed_202;
			static float fragment_unnamed_236;
			static float3 fragment_unnamed_262;
			static float fragment_unnamed_284;
			static float3 fragment_unnamed_319;
			static float fragment_unnamed_341;

			void frag_main()
			{
				fragment_unnamed_9.x = _MainTex_TexelSize.x;
				fragment_unnamed_9.y = 0.0f;
				fragment_unnamed_22 = ((-fragment_unnamed_9.xyxy) * float4(2.76923084259033203125f, 1.384615421295166015625f, 6.4615383148193359375f, 3.23076915740966796875f)) + fragment_input_0.xyxy;
				fragment_unnamed_22 = clamp(fragment_unnamed_22, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_9 = (fragment_unnamed_9.xyxy * float4(2.76923084259033203125f, 1.384615421295166015625f, 6.4615383148193359375f, 3.23076915740966796875f)) + fragment_input_0.xyxy;
				fragment_unnamed_9 = clamp(fragment_unnamed_9, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_9 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_22 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_62 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_22.xy);
				fragment_unnamed_22 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_22.zw);
				fragment_unnamed_77 = (fragment_unnamed_62.yzw * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_86 = _CameraDepthNormalsTexture.Sample(sampler_CameraDepthNormalsTexture, fragment_input_1);
				float4 fragment_unnamed_92 = fragment_unnamed_86;
				float3 fragment_unnamed_99 = (fragment_unnamed_92.xyz * float3(3.55539989471435546875f, 3.55539989471435546875f, 0.0f)) + float3(-1.777699947357177734375f, -1.777699947357177734375f, 1.0f);
				fragment_unnamed_86.x = fragment_unnamed_99.x;
				fragment_unnamed_86.y = fragment_unnamed_99.y;
				fragment_unnamed_86.z = fragment_unnamed_99.z;
				fragment_unnamed_107 = dot(fragment_unnamed_86.xyz, fragment_unnamed_86.xyz);
				fragment_unnamed_107 = 2.0f / fragment_unnamed_107;
				float2 fragment_unnamed_120 = fragment_unnamed_86.xy * fragment_unnamed_107.xx;
				fragment_unnamed_115.x = fragment_unnamed_120.x;
				fragment_unnamed_115.y = fragment_unnamed_120.y;
				fragment_unnamed_115.z = fragment_unnamed_107 + (-1.0f);
				float3 fragment_unnamed_130 = fragment_unnamed_115 * float3(1.0f, 1.0f, -1.0f);
				fragment_unnamed_86.x = fragment_unnamed_130.x;
				fragment_unnamed_86.y = fragment_unnamed_130.y;
				fragment_unnamed_86.z = fragment_unnamed_130.z;
				float3 fragment_unnamed_145 = (fragment_unnamed_115 * float3(0.5f, 0.5f, -0.5f)) + 0.5f.xxx;
				fragment_output_0.y = fragment_unnamed_145.x;
				fragment_output_0.z = fragment_unnamed_145.y;
				fragment_output_0.w = fragment_unnamed_145.z;
				fragment_unnamed_77.x = dot(fragment_unnamed_86.xyz, fragment_unnamed_77);
				fragment_unnamed_77.x += (-0.800000011920928955078125f);
				fragment_unnamed_77.x *= 5.000000476837158203125f;
				fragment_unnamed_77.x = clamp(fragment_unnamed_77.x, 0.0f, 1.0f);
				fragment_unnamed_173 = (fragment_unnamed_77.x * (-2.0f)) + 3.0f;
				fragment_unnamed_77.x *= fragment_unnamed_77.x;
				fragment_unnamed_77.x *= fragment_unnamed_173;
				fragment_unnamed_77.x *= 0.3162162303924560546875f;
				fragment_unnamed_62.x = fragment_unnamed_77.x * fragment_unnamed_62.x;
				fragment_unnamed_202 = _MainTex.Sample(sampler_MainTex, fragment_input_1);
				fragment_unnamed_62.x = (fragment_unnamed_202.x * 0.2270270287990570068359375f) + fragment_unnamed_62.x;
				fragment_unnamed_202 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.xy);
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.zw);
				fragment_unnamed_115 = (fragment_unnamed_202.yzw * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_173 = dot(fragment_unnamed_86.xyz, fragment_unnamed_115);
				fragment_unnamed_173 += (-0.800000011920928955078125f);
				fragment_unnamed_173 *= 5.000000476837158203125f;
				fragment_unnamed_173 = clamp(fragment_unnamed_173, 0.0f, 1.0f);
				fragment_unnamed_236 = (fragment_unnamed_173 * (-2.0f)) + 3.0f;
				fragment_unnamed_173 *= fragment_unnamed_173;
				fragment_unnamed_173 *= fragment_unnamed_236;
				fragment_unnamed_236 = fragment_unnamed_173 * 0.3162162303924560546875f;
				fragment_unnamed_77.x = (fragment_unnamed_173 * 0.3162162303924560546875f) + fragment_unnamed_77.x;
				fragment_unnamed_62.x = (fragment_unnamed_202.x * fragment_unnamed_236) + fragment_unnamed_62.x;
				fragment_unnamed_262 = (fragment_unnamed_22.yzw * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_262.x = dot(fragment_unnamed_86.xyz, fragment_unnamed_262);
				fragment_unnamed_262.x += (-0.800000011920928955078125f);
				fragment_unnamed_262.x *= 5.000000476837158203125f;
				fragment_unnamed_262.x = clamp(fragment_unnamed_262.x, 0.0f, 1.0f);
				fragment_unnamed_284 = (fragment_unnamed_262.x * (-2.0f)) + 3.0f;
				fragment_unnamed_262.x *= fragment_unnamed_262.x;
				fragment_unnamed_262.x *= fragment_unnamed_284;
				fragment_unnamed_284 = fragment_unnamed_262.x * 0.0702702701091766357421875f;
				fragment_unnamed_262.x = (fragment_unnamed_262.x * 0.0702702701091766357421875f) + fragment_unnamed_77.x;
				fragment_unnamed_22.x = (fragment_unnamed_22.x * fragment_unnamed_284) + fragment_unnamed_62.x;
				fragment_unnamed_319 = (fragment_unnamed_9.yzw * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_319.x = dot(fragment_unnamed_86.xyz, fragment_unnamed_319);
				fragment_unnamed_319.x += (-0.800000011920928955078125f);
				fragment_unnamed_319.x *= 5.000000476837158203125f;
				fragment_unnamed_319.x = clamp(fragment_unnamed_319.x, 0.0f, 1.0f);
				fragment_unnamed_341 = (fragment_unnamed_319.x * (-2.0f)) + 3.0f;
				fragment_unnamed_319.x *= fragment_unnamed_319.x;
				fragment_unnamed_319.x *= fragment_unnamed_341;
				fragment_unnamed_341 = fragment_unnamed_319.x * 0.0702702701091766357421875f;
				fragment_unnamed_319.x = (fragment_unnamed_319.x * 0.0702702701091766357421875f) + fragment_unnamed_262.x;
				fragment_unnamed_319.x += 0.2270270287990570068359375f;
				fragment_unnamed_9.x = (fragment_unnamed_9.x * fragment_unnamed_341) + fragment_unnamed_22.x;
				fragment_output_0.x = fragment_unnamed_9.x / fragment_unnamed_319.x;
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
			GpuProgramID 223823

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


			float4x4 unity_WorldToCamera; // hlslcc_mtx4x4unity_WorldToCamera
			float4 _MainTex_TexelSize;
			float _RenderViewportScaleFactor;

			static float4 unity_WorldToCamera__array[4];
			Texture2D<float4> _CameraGBufferTexture2;
			SamplerState sampler_CameraGBufferTexture2;
			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float2 fragment_input_0;
			static float2 fragment_input_1;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float2 fragment_input_1 : TEXCOORD0; // vs_TEXCOORD0
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float fragment_unnamed_21;
			static bool fragment_unnamed_30;
			static float4 fragment_unnamed_56;
			static float4 fragment_unnamed_115;
			static float4 fragment_unnamed_153;
			static float3 fragment_unnamed_164;
			static float4 fragment_unnamed_203;
			static float fragment_unnamed_244;
			static float3 fragment_unnamed_276;
			static float fragment_unnamed_298;
			static float3 fragment_unnamed_331;
			static float fragment_unnamed_368;

			void frag_main()
			{
				fragment_unnamed_9 = _CameraGBufferTexture2.Sample(sampler_CameraGBufferTexture2, fragment_input_0);
				fragment_unnamed_21 = dot(fragment_unnamed_9.xyz, fragment_unnamed_9.xyz);
				fragment_unnamed_30 = fragment_unnamed_21 != 0.0f;
				fragment_unnamed_21 = fragment_unnamed_30 ? (-1.0f) : (-0.0f);
				float4 fragment_unnamed_38 = fragment_unnamed_9;
				float3 fragment_unnamed_45 = (fragment_unnamed_38.xyz * 2.0f.xxx) + fragment_unnamed_21.xxx;
				fragment_unnamed_9.x = fragment_unnamed_45.x;
				fragment_unnamed_9.y = fragment_unnamed_45.y;
				fragment_unnamed_9.z = fragment_unnamed_45.z;
				float3 fragment_unnamed_69 = fragment_unnamed_9.yyy * unity_WorldToCamera__array[1].xyz;
				fragment_unnamed_56.x = fragment_unnamed_69.x;
				fragment_unnamed_56.y = fragment_unnamed_69.y;
				fragment_unnamed_56.z = fragment_unnamed_69.z;
				float4 fragment_unnamed_80 = fragment_unnamed_9;
				float3 fragment_unnamed_85 = (unity_WorldToCamera__array[0].xyz * fragment_unnamed_80.xxx) + fragment_unnamed_56.xyz;
				fragment_unnamed_9.x = fragment_unnamed_85.x;
				fragment_unnamed_9.y = fragment_unnamed_85.y;
				fragment_unnamed_9.w = fragment_unnamed_85.z;
				float4 fragment_unnamed_97 = fragment_unnamed_9;
				float4 fragment_unnamed_100 = fragment_unnamed_9;
				float3 fragment_unnamed_102 = (unity_WorldToCamera__array[2].xyz * fragment_unnamed_97.zzz) + fragment_unnamed_100.xyw;
				fragment_unnamed_9.x = fragment_unnamed_102.x;
				fragment_unnamed_9.y = fragment_unnamed_102.y;
				fragment_unnamed_9.z = fragment_unnamed_102.z;
				fragment_unnamed_56.x = _MainTex_TexelSize.x;
				fragment_unnamed_56.y = 0.0f;
				fragment_unnamed_115 = ((-fragment_unnamed_56.xyxy) * float4(2.76923084259033203125f, 1.384615421295166015625f, 6.4615383148193359375f, 3.23076915740966796875f)) + fragment_input_1.xyxy;
				fragment_unnamed_115 = clamp(fragment_unnamed_115, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_56 = (fragment_unnamed_56.xyxy * float4(2.76923084259033203125f, 1.384615421295166015625f, 6.4615383148193359375f, 3.23076915740966796875f)) + fragment_input_1.xyxy;
				fragment_unnamed_56 = clamp(fragment_unnamed_56, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_56 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_115 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_153 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_115.xy);
				fragment_unnamed_115 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_115.zw);
				fragment_unnamed_164 = (fragment_unnamed_153.yzw * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_21 = dot(fragment_unnamed_9.xyz, fragment_unnamed_164);
				fragment_unnamed_21 += (-0.800000011920928955078125f);
				fragment_unnamed_21 *= 5.000000476837158203125f;
				fragment_unnamed_21 = clamp(fragment_unnamed_21, 0.0f, 1.0f);
				fragment_unnamed_164.x = (fragment_unnamed_21 * (-2.0f)) + 3.0f;
				fragment_unnamed_21 *= fragment_unnamed_21;
				fragment_unnamed_21 *= fragment_unnamed_164.x;
				fragment_unnamed_21 *= 0.3162162303924560546875f;
				fragment_unnamed_153.x = fragment_unnamed_21 * fragment_unnamed_153.x;
				fragment_unnamed_203 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_153.x = (fragment_unnamed_203.x * 0.2270270287990570068359375f) + fragment_unnamed_153.x;
				fragment_unnamed_203 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_56.xy);
				fragment_unnamed_56 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_56.zw);
				fragment_unnamed_164 = (fragment_unnamed_203.yzw * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_164.x = dot(fragment_unnamed_9.xyz, fragment_unnamed_164);
				fragment_unnamed_164.x += (-0.800000011920928955078125f);
				fragment_unnamed_164.x *= 5.000000476837158203125f;
				fragment_unnamed_164.x = clamp(fragment_unnamed_164.x, 0.0f, 1.0f);
				fragment_unnamed_244 = (fragment_unnamed_164.x * (-2.0f)) + 3.0f;
				fragment_unnamed_164.x *= fragment_unnamed_164.x;
				fragment_unnamed_164.x *= fragment_unnamed_244;
				fragment_unnamed_244 = fragment_unnamed_164.x * 0.3162162303924560546875f;
				fragment_unnamed_21 = (fragment_unnamed_164.x * 0.3162162303924560546875f) + fragment_unnamed_21;
				fragment_unnamed_153.x = (fragment_unnamed_203.x * fragment_unnamed_244) + fragment_unnamed_153.x;
				fragment_unnamed_276 = (fragment_unnamed_115.yzw * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_276.x = dot(fragment_unnamed_9.xyz, fragment_unnamed_276);
				fragment_unnamed_276.x += (-0.800000011920928955078125f);
				fragment_unnamed_276.x *= 5.000000476837158203125f;
				fragment_unnamed_276.x = clamp(fragment_unnamed_276.x, 0.0f, 1.0f);
				fragment_unnamed_298 = (fragment_unnamed_276.x * (-2.0f)) + 3.0f;
				fragment_unnamed_276.x *= fragment_unnamed_276.x;
				fragment_unnamed_276.x *= fragment_unnamed_298;
				fragment_unnamed_298 = fragment_unnamed_276.x * 0.0702702701091766357421875f;
				fragment_unnamed_21 = (fragment_unnamed_276.x * 0.0702702701091766357421875f) + fragment_unnamed_21;
				fragment_unnamed_115.x = (fragment_unnamed_115.x * fragment_unnamed_298) + fragment_unnamed_153.x;
				fragment_unnamed_331 = (fragment_unnamed_56.yzw * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_331.x = dot(fragment_unnamed_9.xyz, fragment_unnamed_331);
				float3 fragment_unnamed_348 = (fragment_unnamed_9.xyz * 0.5f.xxx) + 0.5f.xxx;
				fragment_output_0.y = fragment_unnamed_348.x;
				fragment_output_0.z = fragment_unnamed_348.y;
				fragment_output_0.w = fragment_unnamed_348.z;
				fragment_unnamed_9.x = fragment_unnamed_331.x + (-0.800000011920928955078125f);
				fragment_unnamed_9.x *= 5.000000476837158203125f;
				fragment_unnamed_9.x = clamp(fragment_unnamed_9.x, 0.0f, 1.0f);
				fragment_unnamed_368 = (fragment_unnamed_9.x * (-2.0f)) + 3.0f;
				fragment_unnamed_9.x *= fragment_unnamed_9.x;
				fragment_unnamed_9.x *= fragment_unnamed_368;
				fragment_unnamed_368 = fragment_unnamed_9.x * 0.0702702701091766357421875f;
				fragment_unnamed_9.x = (fragment_unnamed_9.x * 0.0702702701091766357421875f) + fragment_unnamed_21;
				fragment_unnamed_9.x += 0.2270270287990570068359375f;
				fragment_unnamed_368 = (fragment_unnamed_56.x * fragment_unnamed_368) + fragment_unnamed_115.x;
				fragment_output_0.x = fragment_unnamed_368 / fragment_unnamed_9.x;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				unity_WorldToCamera__array[0] = float4(unity_WorldToCamera[0][0], unity_WorldToCamera[1][0], unity_WorldToCamera[2][0], unity_WorldToCamera[3][0]);
				unity_WorldToCamera__array[1] = float4(unity_WorldToCamera[0][1], unity_WorldToCamera[1][1], unity_WorldToCamera[2][1], unity_WorldToCamera[3][1]);
				unity_WorldToCamera__array[2] = float4(unity_WorldToCamera[0][2], unity_WorldToCamera[1][2], unity_WorldToCamera[2][2], unity_WorldToCamera[3][2]);
				unity_WorldToCamera__array[3] = float4(unity_WorldToCamera[0][3], unity_WorldToCamera[1][3], unity_WorldToCamera[2][3], unity_WorldToCamera[3][3]);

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
			GpuProgramID 277943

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


			float4 _MainTex_TexelSize;
			float4 _AOParams;
			float _RenderViewportScaleFactor;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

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
			static float4 fragment_unnamed_29;
			static float4 fragment_unnamed_71;
			static float3 fragment_unnamed_86;
			static float4 fragment_unnamed_95;
			static float3 fragment_unnamed_100;
			static float fragment_unnamed_123;
			static float4 fragment_unnamed_160;
			static float3 fragment_unnamed_169;
			static float fragment_unnamed_183;
			static float3 fragment_unnamed_209;
			static float fragment_unnamed_230;
			static float3 fragment_unnamed_265;
			static float fragment_unnamed_301;

			void frag_main()
			{
				fragment_unnamed_9.x = _MainTex_TexelSize.y / _AOParams.z;
				fragment_unnamed_9.y = 1.384615421295166015625f;
				fragment_unnamed_9.z = 3.23076915740966796875f;
				fragment_unnamed_29 = (float4(-0.0f, -2.76923084259033203125f, -0.0f, -6.4615383148193359375f) * fragment_unnamed_9.yxzx) + fragment_input_0.xyxy;
				fragment_unnamed_29 = clamp(fragment_unnamed_29, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_9 = (float4(0.0f, 2.76923084259033203125f, 0.0f, 6.4615383148193359375f) * fragment_unnamed_9.yxzx) + fragment_input_0.xyxy;
				fragment_unnamed_9 = clamp(fragment_unnamed_9, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_9 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_29 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_71 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_29.xy);
				fragment_unnamed_29 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_29.zw);
				fragment_unnamed_86 = (fragment_unnamed_71.yzw * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_95 = _MainTex.Sample(sampler_MainTex, fragment_input_1);
				fragment_unnamed_100 = (fragment_unnamed_95.yzw * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_86.x = dot(fragment_unnamed_100, fragment_unnamed_86);
				fragment_unnamed_86.x += (-0.800000011920928955078125f);
				fragment_unnamed_86.x *= 5.000000476837158203125f;
				fragment_unnamed_86.x = clamp(fragment_unnamed_86.x, 0.0f, 1.0f);
				fragment_unnamed_123 = (fragment_unnamed_86.x * (-2.0f)) + 3.0f;
				fragment_unnamed_86.x *= fragment_unnamed_86.x;
				fragment_unnamed_86.x *= fragment_unnamed_123;
				fragment_unnamed_86.x *= 0.3162162303924560546875f;
				fragment_unnamed_71.x = fragment_unnamed_86.x * fragment_unnamed_71.x;
				fragment_unnamed_71.x = (fragment_unnamed_95.x * 0.2270270287990570068359375f) + fragment_unnamed_71.x;
				fragment_unnamed_160 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.xy);
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.zw);
				fragment_unnamed_169 = (fragment_unnamed_160.yzw * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_123 = dot(fragment_unnamed_100, fragment_unnamed_169);
				fragment_unnamed_123 += (-0.800000011920928955078125f);
				fragment_unnamed_123 *= 5.000000476837158203125f;
				fragment_unnamed_123 = clamp(fragment_unnamed_123, 0.0f, 1.0f);
				fragment_unnamed_183 = (fragment_unnamed_123 * (-2.0f)) + 3.0f;
				fragment_unnamed_123 *= fragment_unnamed_123;
				fragment_unnamed_123 *= fragment_unnamed_183;
				fragment_unnamed_183 = fragment_unnamed_123 * 0.3162162303924560546875f;
				fragment_unnamed_86.x = (fragment_unnamed_123 * 0.3162162303924560546875f) + fragment_unnamed_86.x;
				fragment_unnamed_71.x = (fragment_unnamed_160.x * fragment_unnamed_183) + fragment_unnamed_71.x;
				fragment_unnamed_209 = (fragment_unnamed_29.yzw * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_209.x = dot(fragment_unnamed_100, fragment_unnamed_209);
				fragment_unnamed_209.x += (-0.800000011920928955078125f);
				fragment_unnamed_209.x *= 5.000000476837158203125f;
				fragment_unnamed_209.x = clamp(fragment_unnamed_209.x, 0.0f, 1.0f);
				fragment_unnamed_230 = (fragment_unnamed_209.x * (-2.0f)) + 3.0f;
				fragment_unnamed_209.x *= fragment_unnamed_209.x;
				fragment_unnamed_209.x *= fragment_unnamed_230;
				fragment_unnamed_230 = fragment_unnamed_209.x * 0.0702702701091766357421875f;
				fragment_unnamed_209.x = (fragment_unnamed_209.x * 0.0702702701091766357421875f) + fragment_unnamed_86.x;
				fragment_unnamed_29.x = (fragment_unnamed_29.x * fragment_unnamed_230) + fragment_unnamed_71.x;
				fragment_unnamed_265 = (fragment_unnamed_9.yzw * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_265.x = dot(fragment_unnamed_100, fragment_unnamed_265);
				float3 fragment_unnamed_280 = (fragment_unnamed_100 * 0.5f.xxx) + 0.5f.xxx;
				fragment_output_0.y = fragment_unnamed_280.x;
				fragment_output_0.z = fragment_unnamed_280.y;
				fragment_output_0.w = fragment_unnamed_280.z;
				fragment_unnamed_265.x += (-0.800000011920928955078125f);
				fragment_unnamed_265.x *= 5.000000476837158203125f;
				fragment_unnamed_265.x = clamp(fragment_unnamed_265.x, 0.0f, 1.0f);
				fragment_unnamed_301 = (fragment_unnamed_265.x * (-2.0f)) + 3.0f;
				fragment_unnamed_265.x *= fragment_unnamed_265.x;
				fragment_unnamed_265.x *= fragment_unnamed_301;
				fragment_unnamed_301 = fragment_unnamed_265.x * 0.0702702701091766357421875f;
				fragment_unnamed_265.x = (fragment_unnamed_265.x * 0.0702702701091766357421875f) + fragment_unnamed_209.x;
				fragment_unnamed_265.x += 0.2270270287990570068359375f;
				fragment_unnamed_9.x = (fragment_unnamed_9.x * fragment_unnamed_301) + fragment_unnamed_29.x;
				fragment_output_0.x = fragment_unnamed_9.x / fragment_unnamed_265.x;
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
			Blend Zero OneMinusSrcColor, Zero OneMinusSrcAlpha
			ZTest Always
			ZWrite Off
			Cull Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 363026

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


			float _RenderViewportScaleFactor;
			float4 _SAOcclusionTexture_TexelSize;
			float4 _AOParams;
			float3 _AOColor;

			Texture2D<float4> _SAOcclusionTexture;
			SamplerState sampler_SAOcclusionTexture;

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
			static float3 fragment_unnamed_54;
			static float4 fragment_unnamed_63;
			static float4 fragment_unnamed_76;
			static float3 fragment_unnamed_108;
			static float fragment_unnamed_131;
			static float4 fragment_unnamed_167;
			static float4 fragment_unnamed_211;
			static float fragment_unnamed_257;
			static float3 fragment_unnamed_328;
			static float fragment_unnamed_349;
			static float fragment_unnamed_360;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.x;
				fragment_unnamed_9.y = fragment_input_0.y;
				float4 fragment_unnamed_22 = fragment_unnamed_9;
				float2 fragment_unnamed_28 = clamp(fragment_unnamed_22.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_9.x = fragment_unnamed_28.x;
				fragment_unnamed_9.y = fragment_unnamed_28.y;
				float4 fragment_unnamed_33 = fragment_unnamed_9;
				float2 fragment_unnamed_39 = fragment_unnamed_33.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_9.x = fragment_unnamed_39.x;
				fragment_unnamed_9.y = fragment_unnamed_39.y;
				fragment_unnamed_9 = _SAOcclusionTexture.Sample(sampler_SAOcclusionTexture, fragment_unnamed_9.xy);
				fragment_unnamed_54 = (fragment_unnamed_9.yzw * 2.0f.xxx) + (-1.0f).xxx;
				float2 fragment_unnamed_71 = _SAOcclusionTexture_TexelSize.xy / _AOParams.zz;
				fragment_unnamed_63.x = fragment_unnamed_71.x;
				fragment_unnamed_63.y = fragment_unnamed_71.y;
				float2 fragment_unnamed_81 = (-fragment_unnamed_63.xy) + fragment_input_0;
				fragment_unnamed_76.x = fragment_unnamed_81.x;
				fragment_unnamed_76.y = fragment_unnamed_81.y;
				float4 fragment_unnamed_86 = fragment_unnamed_76;
				float2 fragment_unnamed_90 = clamp(fragment_unnamed_86.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_76.x = fragment_unnamed_90.x;
				fragment_unnamed_76.y = fragment_unnamed_90.y;
				float4 fragment_unnamed_95 = fragment_unnamed_76;
				float2 fragment_unnamed_99 = fragment_unnamed_95.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_76.x = fragment_unnamed_99.x;
				fragment_unnamed_76.y = fragment_unnamed_99.y;
				fragment_unnamed_76 = _SAOcclusionTexture.Sample(sampler_SAOcclusionTexture, fragment_unnamed_76.xy);
				fragment_unnamed_108 = (fragment_unnamed_76.yzw * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_108.x = dot(fragment_unnamed_54, fragment_unnamed_108);
				fragment_unnamed_108.x += (-0.800000011920928955078125f);
				fragment_unnamed_108.x *= 5.000000476837158203125f;
				fragment_unnamed_108.x = clamp(fragment_unnamed_108.x, 0.0f, 1.0f);
				fragment_unnamed_131 = (fragment_unnamed_108.x * (-2.0f)) + 3.0f;
				fragment_unnamed_108.x *= fragment_unnamed_108.x;
				fragment_unnamed_108.x *= fragment_unnamed_131;
				fragment_unnamed_9.x = (fragment_unnamed_76.x * fragment_unnamed_108.x) + fragment_unnamed_9.x;
				float4 fragment_unnamed_158 = fragment_unnamed_63;
				float2 fragment_unnamed_160 = -fragment_unnamed_158.yx;
				fragment_unnamed_63.z = fragment_unnamed_160.x;
				fragment_unnamed_63.w = fragment_unnamed_160.y;
				fragment_unnamed_167 = fragment_unnamed_63.xzwy + fragment_input_0.xyxy;
				fragment_unnamed_167 = clamp(fragment_unnamed_167, 0.0f.xxxx, 1.0f.xxxx);
				float4 fragment_unnamed_177 = fragment_unnamed_63;
				float2 fragment_unnamed_180 = fragment_unnamed_177.xy + fragment_input_0;
				fragment_unnamed_63.x = fragment_unnamed_180.x;
				fragment_unnamed_63.y = fragment_unnamed_180.y;
				float4 fragment_unnamed_185 = fragment_unnamed_63;
				float2 fragment_unnamed_189 = clamp(fragment_unnamed_185.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_63.x = fragment_unnamed_189.x;
				fragment_unnamed_63.y = fragment_unnamed_189.y;
				float4 fragment_unnamed_194 = fragment_unnamed_63;
				float2 fragment_unnamed_198 = fragment_unnamed_194.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_63.x = fragment_unnamed_198.x;
				fragment_unnamed_63.y = fragment_unnamed_198.y;
				fragment_unnamed_63 = _SAOcclusionTexture.Sample(sampler_SAOcclusionTexture, fragment_unnamed_63.xy);
				fragment_unnamed_167 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_211 = _SAOcclusionTexture.Sample(sampler_SAOcclusionTexture, fragment_unnamed_167.xy);
				fragment_unnamed_167 = _SAOcclusionTexture.Sample(sampler_SAOcclusionTexture, fragment_unnamed_167.zw);
				float3 fragment_unnamed_223 = (fragment_unnamed_211.yzw * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_76.x = fragment_unnamed_223.x;
				fragment_unnamed_76.z = fragment_unnamed_223.y;
				fragment_unnamed_76.w = fragment_unnamed_223.z;
				fragment_unnamed_76.x = dot(fragment_unnamed_54, fragment_unnamed_76.xzw);
				fragment_unnamed_76.x += (-0.800000011920928955078125f);
				fragment_unnamed_76.x *= 5.000000476837158203125f;
				fragment_unnamed_76.x = clamp(fragment_unnamed_76.x, 0.0f, 1.0f);
				fragment_unnamed_131 = (fragment_unnamed_76.x * (-2.0f)) + 3.0f;
				fragment_unnamed_76.x *= fragment_unnamed_76.x;
				fragment_unnamed_257 = fragment_unnamed_76.x * fragment_unnamed_131;
				fragment_unnamed_76.x = (fragment_unnamed_131 * fragment_unnamed_76.x) + fragment_unnamed_108.x;
				fragment_unnamed_9.x = (fragment_unnamed_211.x * fragment_unnamed_257) + fragment_unnamed_9.x;
				fragment_unnamed_108 = (fragment_unnamed_167.yzw * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_108.x = dot(fragment_unnamed_54, fragment_unnamed_108);
				fragment_unnamed_108.x += (-0.800000011920928955078125f);
				fragment_unnamed_108.x *= 5.000000476837158203125f;
				fragment_unnamed_108.x = clamp(fragment_unnamed_108.x, 0.0f, 1.0f);
				fragment_unnamed_131 = (fragment_unnamed_108.x * (-2.0f)) + 3.0f;
				fragment_unnamed_108.x *= fragment_unnamed_108.x;
				fragment_unnamed_257 = fragment_unnamed_108.x * fragment_unnamed_131;
				fragment_unnamed_76.x = (fragment_unnamed_131 * fragment_unnamed_108.x) + fragment_unnamed_76.x;
				fragment_unnamed_9.x = (fragment_unnamed_167.x * fragment_unnamed_257) + fragment_unnamed_9.x;
				fragment_unnamed_328 = (fragment_unnamed_63.yzw * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_54.x = dot(fragment_unnamed_54, fragment_unnamed_328);
				fragment_unnamed_54.x += (-0.800000011920928955078125f);
				fragment_unnamed_54.x *= 5.000000476837158203125f;
				fragment_unnamed_54.x = clamp(fragment_unnamed_54.x, 0.0f, 1.0f);
				fragment_unnamed_349 = (fragment_unnamed_54.x * (-2.0f)) + 3.0f;
				fragment_unnamed_54.x *= fragment_unnamed_54.x;
				fragment_unnamed_360 = fragment_unnamed_54.x * fragment_unnamed_349;
				fragment_unnamed_54.x = (fragment_unnamed_349 * fragment_unnamed_54.x) + fragment_unnamed_76.x;
				fragment_unnamed_54.x += 1.0f;
				fragment_unnamed_9.x = (fragment_unnamed_63.x * fragment_unnamed_360) + fragment_unnamed_9.x;
				fragment_unnamed_9.x /= fragment_unnamed_54.x;
				float3 fragment_unnamed_398 = fragment_unnamed_9.xxx * _AOColor;
				fragment_output_0.x = fragment_unnamed_398.x;
				fragment_output_0.y = fragment_unnamed_398.y;
				fragment_output_0.z = fragment_unnamed_398.z;
				fragment_output_0.w = fragment_unnamed_9.x;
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
			Blend Zero OneMinusSrcColor, Zero OneMinusSrcAlpha
			ZTest Always
			ZWrite Off
			Cull Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 444882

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


			float _RenderViewportScaleFactor;
			float4 _ScreenParams;
			float4 _AOParams;
			float3 _AOColor;

			Texture2D<float4> _SAOcclusionTexture;
			SamplerState sampler_SAOcclusionTexture;

			static float2 fragment_input_0;
			static float4 fragment_output_0;
			static float4 fragment_output_1;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
				float4 fragment_output_1 : SV_Target1;
			};

			static float4 fragment_unnamed_9;
			static float4 fragment_unnamed_52;
			static float4 fragment_unnamed_74;
			static float3 fragment_unnamed_108;
			static float3 fragment_unnamed_116;
			static float fragment_unnamed_139;
			static float4 fragment_unnamed_175;
			static float4 fragment_unnamed_219;
			static float fragment_unnamed_265;
			static float3 fragment_unnamed_336;
			static float fragment_unnamed_357;
			static float fragment_unnamed_368;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.x;
				fragment_unnamed_9.y = fragment_input_0.y;
				float4 fragment_unnamed_22 = fragment_unnamed_9;
				float2 fragment_unnamed_28 = clamp(fragment_unnamed_22.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_9.x = fragment_unnamed_28.x;
				fragment_unnamed_9.y = fragment_unnamed_28.y;
				float4 fragment_unnamed_33 = fragment_unnamed_9;
				float2 fragment_unnamed_39 = fragment_unnamed_33.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_9.x = fragment_unnamed_39.x;
				fragment_unnamed_9.y = fragment_unnamed_39.y;
				fragment_unnamed_9 = _SAOcclusionTexture.Sample(sampler_SAOcclusionTexture, fragment_unnamed_9.xy);
				float2 fragment_unnamed_59 = _ScreenParams.zw + (-1.0f).xx;
				fragment_unnamed_52.x = fragment_unnamed_59.x;
				fragment_unnamed_52.y = fragment_unnamed_59.y;
				float4 fragment_unnamed_64 = fragment_unnamed_52;
				float2 fragment_unnamed_69 = fragment_unnamed_64.xy / _AOParams.zz;
				fragment_unnamed_52.x = fragment_unnamed_69.x;
				fragment_unnamed_52.y = fragment_unnamed_69.y;
				float2 fragment_unnamed_79 = (-fragment_unnamed_52.xy) + fragment_input_0;
				fragment_unnamed_74.x = fragment_unnamed_79.x;
				fragment_unnamed_74.y = fragment_unnamed_79.y;
				float4 fragment_unnamed_84 = fragment_unnamed_74;
				float2 fragment_unnamed_88 = clamp(fragment_unnamed_84.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_74.x = fragment_unnamed_88.x;
				fragment_unnamed_74.y = fragment_unnamed_88.y;
				float4 fragment_unnamed_93 = fragment_unnamed_74;
				float2 fragment_unnamed_97 = fragment_unnamed_93.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_74.x = fragment_unnamed_97.x;
				fragment_unnamed_74.y = fragment_unnamed_97.y;
				fragment_unnamed_74 = _SAOcclusionTexture.Sample(sampler_SAOcclusionTexture, fragment_unnamed_74.xy);
				fragment_unnamed_108 = (fragment_unnamed_74.yzw * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_116 = (fragment_unnamed_9.yzw * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_108.x = dot(fragment_unnamed_116, fragment_unnamed_108);
				fragment_unnamed_108.x += (-0.800000011920928955078125f);
				fragment_unnamed_108.x *= 5.000000476837158203125f;
				fragment_unnamed_108.x = clamp(fragment_unnamed_108.x, 0.0f, 1.0f);
				fragment_unnamed_139 = (fragment_unnamed_108.x * (-2.0f)) + 3.0f;
				fragment_unnamed_108.x *= fragment_unnamed_108.x;
				fragment_unnamed_108.x *= fragment_unnamed_139;
				fragment_unnamed_9.x = (fragment_unnamed_74.x * fragment_unnamed_108.x) + fragment_unnamed_9.x;
				float4 fragment_unnamed_166 = fragment_unnamed_52;
				float2 fragment_unnamed_168 = -fragment_unnamed_166.yx;
				fragment_unnamed_52.z = fragment_unnamed_168.x;
				fragment_unnamed_52.w = fragment_unnamed_168.y;
				fragment_unnamed_175 = fragment_unnamed_52.xzwy + fragment_input_0.xyxy;
				fragment_unnamed_175 = clamp(fragment_unnamed_175, 0.0f.xxxx, 1.0f.xxxx);
				float4 fragment_unnamed_185 = fragment_unnamed_52;
				float2 fragment_unnamed_188 = fragment_unnamed_185.xy + fragment_input_0;
				fragment_unnamed_52.x = fragment_unnamed_188.x;
				fragment_unnamed_52.y = fragment_unnamed_188.y;
				float4 fragment_unnamed_193 = fragment_unnamed_52;
				float2 fragment_unnamed_197 = clamp(fragment_unnamed_193.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_52.x = fragment_unnamed_197.x;
				fragment_unnamed_52.y = fragment_unnamed_197.y;
				float4 fragment_unnamed_202 = fragment_unnamed_52;
				float2 fragment_unnamed_206 = fragment_unnamed_202.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_52.x = fragment_unnamed_206.x;
				fragment_unnamed_52.y = fragment_unnamed_206.y;
				fragment_unnamed_52 = _SAOcclusionTexture.Sample(sampler_SAOcclusionTexture, fragment_unnamed_52.xy);
				fragment_unnamed_175 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_219 = _SAOcclusionTexture.Sample(sampler_SAOcclusionTexture, fragment_unnamed_175.xy);
				fragment_unnamed_175 = _SAOcclusionTexture.Sample(sampler_SAOcclusionTexture, fragment_unnamed_175.zw);
				float3 fragment_unnamed_231 = (fragment_unnamed_219.yzw * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_74.x = fragment_unnamed_231.x;
				fragment_unnamed_74.z = fragment_unnamed_231.y;
				fragment_unnamed_74.w = fragment_unnamed_231.z;
				fragment_unnamed_74.x = dot(fragment_unnamed_116, fragment_unnamed_74.xzw);
				fragment_unnamed_74.x += (-0.800000011920928955078125f);
				fragment_unnamed_74.x *= 5.000000476837158203125f;
				fragment_unnamed_74.x = clamp(fragment_unnamed_74.x, 0.0f, 1.0f);
				fragment_unnamed_139 = (fragment_unnamed_74.x * (-2.0f)) + 3.0f;
				fragment_unnamed_74.x *= fragment_unnamed_74.x;
				fragment_unnamed_265 = fragment_unnamed_74.x * fragment_unnamed_139;
				fragment_unnamed_74.x = (fragment_unnamed_139 * fragment_unnamed_74.x) + fragment_unnamed_108.x;
				fragment_unnamed_9.x = (fragment_unnamed_219.x * fragment_unnamed_265) + fragment_unnamed_9.x;
				fragment_unnamed_108 = (fragment_unnamed_175.yzw * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_108.x = dot(fragment_unnamed_116, fragment_unnamed_108);
				fragment_unnamed_108.x += (-0.800000011920928955078125f);
				fragment_unnamed_108.x *= 5.000000476837158203125f;
				fragment_unnamed_108.x = clamp(fragment_unnamed_108.x, 0.0f, 1.0f);
				fragment_unnamed_139 = (fragment_unnamed_108.x * (-2.0f)) + 3.0f;
				fragment_unnamed_108.x *= fragment_unnamed_108.x;
				fragment_unnamed_265 = fragment_unnamed_108.x * fragment_unnamed_139;
				fragment_unnamed_74.x = (fragment_unnamed_139 * fragment_unnamed_108.x) + fragment_unnamed_74.x;
				fragment_unnamed_9.x = (fragment_unnamed_175.x * fragment_unnamed_265) + fragment_unnamed_9.x;
				fragment_unnamed_336 = (fragment_unnamed_52.yzw * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_116.x = dot(fragment_unnamed_116, fragment_unnamed_336);
				fragment_unnamed_116.x += (-0.800000011920928955078125f);
				fragment_unnamed_116.x *= 5.000000476837158203125f;
				fragment_unnamed_116.x = clamp(fragment_unnamed_116.x, 0.0f, 1.0f);
				fragment_unnamed_357 = (fragment_unnamed_116.x * (-2.0f)) + 3.0f;
				fragment_unnamed_116.x *= fragment_unnamed_116.x;
				fragment_unnamed_368 = fragment_unnamed_116.x * fragment_unnamed_357;
				fragment_unnamed_116.x = (fragment_unnamed_357 * fragment_unnamed_116.x) + fragment_unnamed_74.x;
				fragment_unnamed_116.x += 1.0f;
				fragment_unnamed_9.x = (fragment_unnamed_52.x * fragment_unnamed_368) + fragment_unnamed_9.x;
				fragment_unnamed_9.x /= fragment_unnamed_116.x;
				fragment_output_0.w = fragment_unnamed_9.x;
				float3 fragment_unnamed_411 = fragment_unnamed_9.xxx * _AOColor;
				fragment_output_1.x = fragment_unnamed_411.x;
				fragment_output_1.y = fragment_unnamed_411.y;
				fragment_output_1.z = fragment_unnamed_411.z;
				fragment_output_0.x = 0.0f;
				fragment_output_0.y = 0.0f;
				fragment_output_0.z = 0.0f;
				fragment_output_1.w = 0.0f;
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
			GpuProgramID 459952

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


			float _RenderViewportScaleFactor;
			float4 _SAOcclusionTexture_TexelSize;
			float4 _AOParams;

			Texture2D<float4> _SAOcclusionTexture;
			SamplerState sampler_SAOcclusionTexture;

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
			static float3 fragment_unnamed_54;
			static float4 fragment_unnamed_63;
			static float4 fragment_unnamed_76;
			static float3 fragment_unnamed_108;
			static float fragment_unnamed_131;
			static float fragment_unnamed_144;
			static float4 fragment_unnamed_172;
			static float4 fragment_unnamed_216;
			static float3 fragment_unnamed_332;
			static float fragment_unnamed_353;
			static float fragment_unnamed_364;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.x;
				fragment_unnamed_9.y = fragment_input_0.y;
				float4 fragment_unnamed_22 = fragment_unnamed_9;
				float2 fragment_unnamed_28 = clamp(fragment_unnamed_22.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_9.x = fragment_unnamed_28.x;
				fragment_unnamed_9.y = fragment_unnamed_28.y;
				float4 fragment_unnamed_33 = fragment_unnamed_9;
				float2 fragment_unnamed_39 = fragment_unnamed_33.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_9.x = fragment_unnamed_39.x;
				fragment_unnamed_9.y = fragment_unnamed_39.y;
				fragment_unnamed_9 = _SAOcclusionTexture.Sample(sampler_SAOcclusionTexture, fragment_unnamed_9.xy);
				fragment_unnamed_54 = (fragment_unnamed_9.yzw * 2.0f.xxx) + (-1.0f).xxx;
				float2 fragment_unnamed_71 = _SAOcclusionTexture_TexelSize.xy / _AOParams.zz;
				fragment_unnamed_63.x = fragment_unnamed_71.x;
				fragment_unnamed_63.y = fragment_unnamed_71.y;
				float2 fragment_unnamed_81 = (-fragment_unnamed_63.xy) + fragment_input_0;
				fragment_unnamed_76.x = fragment_unnamed_81.x;
				fragment_unnamed_76.y = fragment_unnamed_81.y;
				float4 fragment_unnamed_86 = fragment_unnamed_76;
				float2 fragment_unnamed_90 = clamp(fragment_unnamed_86.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_76.x = fragment_unnamed_90.x;
				fragment_unnamed_76.y = fragment_unnamed_90.y;
				float4 fragment_unnamed_95 = fragment_unnamed_76;
				float2 fragment_unnamed_99 = fragment_unnamed_95.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_76.x = fragment_unnamed_99.x;
				fragment_unnamed_76.y = fragment_unnamed_99.y;
				fragment_unnamed_76 = _SAOcclusionTexture.Sample(sampler_SAOcclusionTexture, fragment_unnamed_76.xy);
				fragment_unnamed_108 = (fragment_unnamed_76.yzw * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_108.x = dot(fragment_unnamed_54, fragment_unnamed_108);
				fragment_unnamed_108.x += (-0.800000011920928955078125f);
				fragment_unnamed_108.x *= 5.000000476837158203125f;
				fragment_unnamed_108.x = clamp(fragment_unnamed_108.x, 0.0f, 1.0f);
				fragment_unnamed_131 = (fragment_unnamed_108.x * (-2.0f)) + 3.0f;
				fragment_unnamed_108.x *= fragment_unnamed_108.x;
				fragment_unnamed_144 = fragment_unnamed_108.x * fragment_unnamed_131;
				fragment_unnamed_108.x = (fragment_unnamed_131 * fragment_unnamed_108.x) + 1.0f;
				fragment_unnamed_9.x = (fragment_unnamed_76.x * fragment_unnamed_144) + fragment_unnamed_9.x;
				float4 fragment_unnamed_163 = fragment_unnamed_63;
				float2 fragment_unnamed_165 = -fragment_unnamed_163.yx;
				fragment_unnamed_63.z = fragment_unnamed_165.x;
				fragment_unnamed_63.w = fragment_unnamed_165.y;
				fragment_unnamed_172 = fragment_unnamed_63.xzwy + fragment_input_0.xyxy;
				fragment_unnamed_172 = clamp(fragment_unnamed_172, 0.0f.xxxx, 1.0f.xxxx);
				float4 fragment_unnamed_182 = fragment_unnamed_63;
				float2 fragment_unnamed_185 = fragment_unnamed_182.xy + fragment_input_0;
				fragment_unnamed_63.x = fragment_unnamed_185.x;
				fragment_unnamed_63.y = fragment_unnamed_185.y;
				float4 fragment_unnamed_190 = fragment_unnamed_63;
				float2 fragment_unnamed_194 = clamp(fragment_unnamed_190.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_63.x = fragment_unnamed_194.x;
				fragment_unnamed_63.y = fragment_unnamed_194.y;
				float4 fragment_unnamed_199 = fragment_unnamed_63;
				float2 fragment_unnamed_203 = fragment_unnamed_199.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_63.x = fragment_unnamed_203.x;
				fragment_unnamed_63.y = fragment_unnamed_203.y;
				fragment_unnamed_63 = _SAOcclusionTexture.Sample(sampler_SAOcclusionTexture, fragment_unnamed_63.xy);
				fragment_unnamed_172 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_216 = _SAOcclusionTexture.Sample(sampler_SAOcclusionTexture, fragment_unnamed_172.xy);
				fragment_unnamed_172 = _SAOcclusionTexture.Sample(sampler_SAOcclusionTexture, fragment_unnamed_172.zw);
				float3 fragment_unnamed_228 = (fragment_unnamed_216.yzw * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_76.x = fragment_unnamed_228.x;
				fragment_unnamed_76.z = fragment_unnamed_228.y;
				fragment_unnamed_76.w = fragment_unnamed_228.z;
				fragment_unnamed_76.x = dot(fragment_unnamed_54, fragment_unnamed_76.xzw);
				fragment_unnamed_76.x += (-0.800000011920928955078125f);
				fragment_unnamed_76.x *= 5.000000476837158203125f;
				fragment_unnamed_76.x = clamp(fragment_unnamed_76.x, 0.0f, 1.0f);
				fragment_unnamed_131 = (fragment_unnamed_76.x * (-2.0f)) + 3.0f;
				fragment_unnamed_76.x *= fragment_unnamed_76.x;
				fragment_unnamed_144 = fragment_unnamed_76.x * fragment_unnamed_131;
				fragment_unnamed_76.x = (fragment_unnamed_131 * fragment_unnamed_76.x) + fragment_unnamed_108.x;
				fragment_unnamed_9.x = (fragment_unnamed_216.x * fragment_unnamed_144) + fragment_unnamed_9.x;
				fragment_unnamed_108 = (fragment_unnamed_172.yzw * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_108.x = dot(fragment_unnamed_54, fragment_unnamed_108);
				fragment_unnamed_108.x += (-0.800000011920928955078125f);
				fragment_unnamed_108.x *= 5.000000476837158203125f;
				fragment_unnamed_108.x = clamp(fragment_unnamed_108.x, 0.0f, 1.0f);
				fragment_unnamed_131 = (fragment_unnamed_108.x * (-2.0f)) + 3.0f;
				fragment_unnamed_108.x *= fragment_unnamed_108.x;
				fragment_unnamed_144 = fragment_unnamed_108.x * fragment_unnamed_131;
				fragment_unnamed_76.x = (fragment_unnamed_131 * fragment_unnamed_108.x) + fragment_unnamed_76.x;
				fragment_unnamed_9.x = (fragment_unnamed_172.x * fragment_unnamed_144) + fragment_unnamed_9.x;
				fragment_unnamed_332 = (fragment_unnamed_63.yzw * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_54.x = dot(fragment_unnamed_54, fragment_unnamed_332);
				fragment_unnamed_54.x += (-0.800000011920928955078125f);
				fragment_unnamed_54.x *= 5.000000476837158203125f;
				fragment_unnamed_54.x = clamp(fragment_unnamed_54.x, 0.0f, 1.0f);
				fragment_unnamed_353 = (fragment_unnamed_54.x * (-2.0f)) + 3.0f;
				fragment_unnamed_54.x *= fragment_unnamed_54.x;
				fragment_unnamed_364 = fragment_unnamed_54.x * fragment_unnamed_353;
				fragment_unnamed_54.x = (fragment_unnamed_353 * fragment_unnamed_54.x) + fragment_unnamed_76.x;
				fragment_unnamed_9.x = (fragment_unnamed_63.x * fragment_unnamed_364) + fragment_unnamed_9.x;
				fragment_unnamed_9.x /= fragment_unnamed_54.x;
				float3 fragment_unnamed_397 = (-fragment_unnamed_9.xxx) + 1.0f.xxx;
				fragment_output_0.x = fragment_unnamed_397.x;
				fragment_output_0.y = fragment_unnamed_397.y;
				fragment_output_0.z = fragment_unnamed_397.z;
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
