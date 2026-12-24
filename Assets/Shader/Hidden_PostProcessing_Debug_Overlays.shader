Shader "Hidden/PostProcessing/Debug/Overlays"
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
			GpuProgramID 12243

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


			float4 unity_OrthoParams;
			float4 _ZBufferParams;
			float4 _Params;

			Texture2D<float4> _CameraDepthTexture;
			SamplerState sampler_CameraDepthTexture;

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

			static float fragment_unnamed_8;
			static float4 fragment_unnamed_21;
			static float fragment_unnamed_33;

			void frag_main()
			{
				fragment_unnamed_8 = (-unity_OrthoParams.w) + 1.0f;
				fragment_unnamed_21 = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, fragment_input_0, 0.0f);
				fragment_unnamed_33 = fragment_unnamed_21.x * _ZBufferParams.x;
				fragment_unnamed_8 = (fragment_unnamed_8 * fragment_unnamed_33) + _ZBufferParams.y;
				fragment_unnamed_33 = ((-unity_OrthoParams.w) * fragment_unnamed_33) + 1.0f;
				fragment_unnamed_8 = fragment_unnamed_33 / fragment_unnamed_8;
				fragment_unnamed_8 = (-fragment_unnamed_21.x) + fragment_unnamed_8;
				float3 fragment_unnamed_73 = (_Params.xxx * fragment_unnamed_8.xxx) + fragment_unnamed_21.xxx;
				fragment_output_0.x = fragment_unnamed_73.x;
				fragment_output_0.y = fragment_unnamed_73.y;
				fragment_output_0.z = fragment_unnamed_73.z;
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
			GpuProgramID 102990

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile _ SOURCE_GBUFFER


			#if !defined(SOURCE_GBUFFER)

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


			Texture2D<float4> _CameraDepthNormalsTexture;
			SamplerState sampler_CameraDepthNormalsTexture;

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
			static float fragment_unnamed_42;
			static float3 fragment_unnamed_52;

			void frag_main()
			{
				fragment_unnamed_9 = _CameraDepthNormalsTexture.Sample(sampler_CameraDepthNormalsTexture, fragment_input_0);
				float4 fragment_unnamed_21 = fragment_unnamed_9;
				float3 fragment_unnamed_30 = (fragment_unnamed_21.xyz * float3(3.55539989471435546875f, 3.55539989471435546875f, 0.0f)) + float3(-1.777699947357177734375f, -1.777699947357177734375f, 1.0f);
				fragment_unnamed_9.x = fragment_unnamed_30.x;
				fragment_unnamed_9.y = fragment_unnamed_30.y;
				fragment_unnamed_9.z = fragment_unnamed_30.z;
				fragment_unnamed_42 = dot(fragment_unnamed_9.xyz, fragment_unnamed_9.xyz);
				fragment_unnamed_42 = 2.0f / fragment_unnamed_42;
				float2 fragment_unnamed_57 = fragment_unnamed_9.xy * fragment_unnamed_42.xx;
				fragment_unnamed_52.x = fragment_unnamed_57.x;
				fragment_unnamed_52.y = fragment_unnamed_57.y;
				fragment_unnamed_52.z = fragment_unnamed_42 + (-1.0f);
				float3 fragment_unnamed_70 = fragment_unnamed_52 * float3(1.0f, 1.0f, -1.0f);
				fragment_output_0.x = fragment_unnamed_70.x;
				fragment_output_0.y = fragment_unnamed_70.y;
				fragment_output_0.z = fragment_unnamed_70.z;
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

			#endif // !defined(SOURCE_GBUFFER)


			#if defined(SOURCE_GBUFFER)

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

			static float4 unity_WorldToCamera__array[4];
			Texture2D<float4> _CameraGBufferTexture2;
			SamplerState sampler_CameraGBufferTexture2;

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
			static float3 fragment_unnamed_41;

			void frag_main()
			{
				fragment_unnamed_9 = _CameraGBufferTexture2.Sample(sampler_CameraGBufferTexture2, fragment_input_0);
				float4 fragment_unnamed_21 = fragment_unnamed_9;
				float3 fragment_unnamed_28 = (fragment_unnamed_21.xyz * 2.0f.xxx) + (-1.0f).xxx;
				fragment_unnamed_9.x = fragment_unnamed_28.x;
				fragment_unnamed_9.y = fragment_unnamed_28.y;
				fragment_unnamed_9.z = fragment_unnamed_28.z;
				fragment_unnamed_41 = fragment_unnamed_9.yyy * unity_WorldToCamera__array[1].xyz;
				float4 fragment_unnamed_59 = fragment_unnamed_9;
				float3 fragment_unnamed_63 = (unity_WorldToCamera__array[0].xyz * fragment_unnamed_59.xxx) + fragment_unnamed_41;
				fragment_unnamed_9.x = fragment_unnamed_63.x;
				fragment_unnamed_9.y = fragment_unnamed_63.y;
				fragment_unnamed_9.w = fragment_unnamed_63.z;
				float3 fragment_unnamed_82 = (unity_WorldToCamera__array[2].xyz * fragment_unnamed_9.zzz) + fragment_unnamed_9.xyw;
				fragment_output_0.x = fragment_unnamed_82.x;
				fragment_output_0.y = fragment_unnamed_82.y;
				fragment_output_0.z = fragment_unnamed_82.z;
				fragment_output_0.w = 1.0f;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				unity_WorldToCamera__array[0] = float4(unity_WorldToCamera[0][0], unity_WorldToCamera[1][0], unity_WorldToCamera[2][0], unity_WorldToCamera[3][0]);
				unity_WorldToCamera__array[1] = float4(unity_WorldToCamera[0][1], unity_WorldToCamera[1][1], unity_WorldToCamera[2][1], unity_WorldToCamera[3][1]);
				unity_WorldToCamera__array[2] = float4(unity_WorldToCamera[0][2], unity_WorldToCamera[1][2], unity_WorldToCamera[2][2], unity_WorldToCamera[3][2]);
				unity_WorldToCamera__array[3] = float4(unity_WorldToCamera[0][3], unity_WorldToCamera[1][3], unity_WorldToCamera[2][3], unity_WorldToCamera[3][3]);

				fragment_input_0 = stage_input.fragment_input_0;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				return stage_output;
			}

			#endif // defined(SOURCE_GBUFFER)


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
			GpuProgramID 152398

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
			float4 _Params;
			float4 _MainTex_TexelSize;

			Texture2D<float4> _CameraMotionVectorsTexture;
			SamplerState sampler_CameraMotionVectorsTexture;
			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float4 gl_FragCoord;
			static float2 fragment_input_0;
			static float2 fragment_input_1;
			static float4 fragment_output_0;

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

			static float4 fragment_unnamed_27;
			static float fragment_unnamed_68;
			static float fragment_unnamed_72;
			static float4 fragment_unnamed_80;
			static bool fragment_unnamed_89;
			static float fragment_unnamed_103;
			static bool fragment_unnamed_147;
			static float4 fragment_unnamed_186;
			static bool3 fragment_unnamed_196;
			static float4 fragment_unnamed_273;
			static float3 fragment_unnamed_330;
			static bool3 fragment_unnamed_336;
			static float fragment_unnamed_406;
			static float2 fragment_unnamed_599;
			static float fragment_unnamed_663;
			static bool fragment_unnamed_672;
			static float2 fragment_unnamed_708;

			void frag_main()
			{
				float4 hlslcc_FragCoord = float4(gl_FragCoord.xyz, 1.0f / gl_FragCoord.w);
				fragment_unnamed_27.x = fragment_input_0.x;
				fragment_unnamed_27.y = fragment_input_0.y;
				float4 fragment_unnamed_39 = fragment_unnamed_27;
				float2 fragment_unnamed_44 = clamp(fragment_unnamed_39.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_27.x = fragment_unnamed_44.x;
				fragment_unnamed_27.y = fragment_unnamed_44.y;
				float4 fragment_unnamed_49 = fragment_unnamed_27;
				float2 fragment_unnamed_55 = fragment_unnamed_49.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_27.x = fragment_unnamed_55.x;
				fragment_unnamed_27.y = fragment_unnamed_55.y;
				fragment_unnamed_27 = _CameraMotionVectorsTexture.Sample(sampler_CameraMotionVectorsTexture, fragment_unnamed_27.xy);
				fragment_unnamed_68 = abs(fragment_unnamed_27.y);
				fragment_unnamed_72 = max(fragment_unnamed_68, abs(fragment_unnamed_27.x));
				fragment_unnamed_72 = 1.0f / fragment_unnamed_72;
				fragment_unnamed_80.x = min(fragment_unnamed_68, abs(fragment_unnamed_27.x));
				fragment_unnamed_89 = fragment_unnamed_68 < abs(fragment_unnamed_27.x);
				fragment_unnamed_72 *= fragment_unnamed_80.x;
				fragment_unnamed_80.x = fragment_unnamed_72 * fragment_unnamed_72;
				fragment_unnamed_103 = (fragment_unnamed_80.x * 0.02083509974181652069091796875f) + (-0.08513300120830535888671875f);
				fragment_unnamed_103 = (fragment_unnamed_80.x * fragment_unnamed_103) + 0.1801410019397735595703125f;
				fragment_unnamed_103 = (fragment_unnamed_80.x * fragment_unnamed_103) + (-0.33029949665069580078125f);
				fragment_unnamed_80.x = (fragment_unnamed_80.x * fragment_unnamed_103) + 0.999866008758544921875f;
				fragment_unnamed_103 = fragment_unnamed_72 * fragment_unnamed_80.x;
				fragment_unnamed_103 = (fragment_unnamed_103 * (-2.0f)) + 1.57079637050628662109375f;
				fragment_unnamed_68 = fragment_unnamed_89 ? fragment_unnamed_103 : 0.0f;
				fragment_unnamed_68 = (fragment_unnamed_72 * fragment_unnamed_80.x) + fragment_unnamed_68;
				fragment_unnamed_147 = (-fragment_unnamed_27.y) < fragment_unnamed_27.y;
				fragment_unnamed_72 = fragment_unnamed_147 ? (-3.1415927410125732421875f) : 0.0f;
				fragment_unnamed_68 = fragment_unnamed_72 + fragment_unnamed_68;
				fragment_unnamed_72 = min(-fragment_unnamed_27.y, fragment_unnamed_27.x);
				fragment_unnamed_147 = fragment_unnamed_72 < (-fragment_unnamed_72);
				fragment_unnamed_80.x = max(-fragment_unnamed_27.y, fragment_unnamed_27.x);
				float4 fragment_unnamed_177 = fragment_unnamed_27;
				float2 fragment_unnamed_181 = fragment_unnamed_177.xy * float2(1.0f, -1.0f);
				fragment_unnamed_27.x = fragment_unnamed_181.x;
				fragment_unnamed_27.y = fragment_unnamed_181.y;
				fragment_unnamed_186 = fragment_unnamed_27.xyxy * _Params.xxyy;
				fragment_unnamed_196.x = fragment_unnamed_80.x >= (-fragment_unnamed_80.x);
				fragment_unnamed_196.x = fragment_unnamed_196.x && fragment_unnamed_147;
				float fragment_unnamed_212;
				if (fragment_unnamed_196.x)
				{
					fragment_unnamed_212 = -fragment_unnamed_68;
				}
				else
				{
					fragment_unnamed_212 = fragment_unnamed_68;
				}
				fragment_unnamed_27.x = fragment_unnamed_212;
				fragment_unnamed_27.x = (fragment_unnamed_27.x * 0.3183098733425140380859375f) + 1.0f;
				float4 fragment_unnamed_227 = fragment_unnamed_27;
				float3 fragment_unnamed_235 = (fragment_unnamed_227.xxx * 3.0f.xxx) + float3(-3.0f, -2.0f, -4.0f);
				fragment_unnamed_27.x = fragment_unnamed_235.x;
				fragment_unnamed_27.y = fragment_unnamed_235.y;
				fragment_unnamed_27.z = fragment_unnamed_235.z;
				float4 fragment_unnamed_243 = fragment_unnamed_27;
				float3 fragment_unnamed_250 = (abs(fragment_unnamed_243.xyz) * float3(1.0f, -1.0f, -1.0f)) + float3(-1.0f, 2.0f, 2.0f);
				fragment_unnamed_27.x = fragment_unnamed_250.x;
				fragment_unnamed_27.y = fragment_unnamed_250.y;
				fragment_unnamed_27.z = fragment_unnamed_250.z;
				float4 fragment_unnamed_257 = fragment_unnamed_27;
				float3 fragment_unnamed_261 = clamp(fragment_unnamed_257.xyz, 0.0f.xxx, 1.0f.xxx);
				fragment_unnamed_27.x = fragment_unnamed_261.x;
				fragment_unnamed_27.y = fragment_unnamed_261.y;
				fragment_unnamed_27.z = fragment_unnamed_261.z;
				fragment_unnamed_80 = _MainTex.Sample(sampler_MainTex, fragment_input_1);
				float3 fragment_unnamed_279 = max(abs(fragment_unnamed_80.xyz), 1.1920928955078125e-07f.xxx);
				fragment_unnamed_273.x = fragment_unnamed_279.x;
				fragment_unnamed_273.y = fragment_unnamed_279.y;
				fragment_unnamed_273.z = fragment_unnamed_279.z;
				float4 fragment_unnamed_286 = fragment_unnamed_273;
				float3 fragment_unnamed_288 = log2(fragment_unnamed_286.xyz);
				fragment_unnamed_273.x = fragment_unnamed_288.x;
				fragment_unnamed_273.y = fragment_unnamed_288.y;
				fragment_unnamed_273.z = fragment_unnamed_288.z;
				float4 fragment_unnamed_295 = fragment_unnamed_273;
				float3 fragment_unnamed_299 = fragment_unnamed_295.xyz * 0.4166666567325592041015625f.xxx;
				fragment_unnamed_273.x = fragment_unnamed_299.x;
				fragment_unnamed_273.y = fragment_unnamed_299.y;
				fragment_unnamed_273.z = fragment_unnamed_299.z;
				float4 fragment_unnamed_306 = fragment_unnamed_273;
				float3 fragment_unnamed_308 = exp2(fragment_unnamed_306.xyz);
				fragment_unnamed_273.x = fragment_unnamed_308.x;
				fragment_unnamed_273.y = fragment_unnamed_308.y;
				fragment_unnamed_273.z = fragment_unnamed_308.z;
				float4 fragment_unnamed_315 = fragment_unnamed_273;
				float3 fragment_unnamed_322 = (fragment_unnamed_315.xyz * 1.05499994754791259765625f.xxx) + (-0.054999999701976776123046875f).xxx;
				fragment_unnamed_273.x = fragment_unnamed_322.x;
				fragment_unnamed_273.y = fragment_unnamed_322.y;
				fragment_unnamed_273.z = fragment_unnamed_322.z;
				fragment_unnamed_330 = fragment_unnamed_80.xyz * 12.9200000762939453125f.xxx;
				fragment_unnamed_336 = bool4(float4(0.003130800090730190277099609375f, 0.003130800090730190277099609375f, 0.003130800090730190277099609375f, 0.0f).x >= fragment_unnamed_80.xyzx.x, float4(0.003130800090730190277099609375f, 0.003130800090730190277099609375f, 0.003130800090730190277099609375f, 0.0f).y >= fragment_unnamed_80.xyzx.y, float4(0.003130800090730190277099609375f, 0.003130800090730190277099609375f, 0.003130800090730190277099609375f, 0.0f).z >= fragment_unnamed_80.xyzx.z, float4(0.003130800090730190277099609375f, 0.003130800090730190277099609375f, 0.003130800090730190277099609375f, 0.0f).w >= fragment_unnamed_80.xyzx.w).xyz;
				float fragment_unnamed_346;
				if (fragment_unnamed_336.x)
				{
					fragment_unnamed_346 = fragment_unnamed_330.x;
				}
				else
				{
					fragment_unnamed_346 = fragment_unnamed_273.x;
				}
				fragment_unnamed_80.x = fragment_unnamed_346;
				float fragment_unnamed_358;
				if (fragment_unnamed_336.y)
				{
					fragment_unnamed_358 = fragment_unnamed_330.y;
				}
				else
				{
					fragment_unnamed_358 = fragment_unnamed_273.y;
				}
				fragment_unnamed_80.y = fragment_unnamed_358;
				float fragment_unnamed_370;
				if (fragment_unnamed_336.z)
				{
					fragment_unnamed_370 = fragment_unnamed_330.z;
				}
				else
				{
					fragment_unnamed_370 = fragment_unnamed_273.z;
				}
				fragment_unnamed_80.z = fragment_unnamed_370;
				float4 fragment_unnamed_380 = fragment_unnamed_27;
				float3 fragment_unnamed_385 = fragment_unnamed_380.xyz + (-fragment_unnamed_80.xyz);
				fragment_unnamed_27.x = fragment_unnamed_385.x;
				fragment_unnamed_27.y = fragment_unnamed_385.y;
				fragment_unnamed_27.z = fragment_unnamed_385.z;
				fragment_unnamed_72 = dot(fragment_unnamed_186.xy, fragment_unnamed_186.xy);
				float4 fragment_unnamed_397 = fragment_unnamed_186;
				float2 fragment_unnamed_401 = fragment_unnamed_397.zw * 0.25f.xx;
				fragment_unnamed_186.x = fragment_unnamed_401.x;
				fragment_unnamed_186.y = fragment_unnamed_401.y;
				fragment_unnamed_406 = dot(fragment_unnamed_186.xy, fragment_unnamed_186.xy);
				fragment_unnamed_406 = sqrt(fragment_unnamed_406);
				fragment_unnamed_406 = min(fragment_unnamed_406, 1.0f);
				fragment_unnamed_72 = sqrt(fragment_unnamed_72);
				fragment_unnamed_72 = clamp(fragment_unnamed_72, 0.0f, 1.0f);
				float4 fragment_unnamed_422 = fragment_unnamed_27;
				float3 fragment_unnamed_427 = (fragment_unnamed_72.xxx * fragment_unnamed_422.xyz) + fragment_unnamed_80.xyz;
				fragment_unnamed_27.x = fragment_unnamed_427.x;
				fragment_unnamed_27.y = fragment_unnamed_427.y;
				fragment_unnamed_27.z = fragment_unnamed_427.z;
				float3 fragment_unnamed_438 = fragment_unnamed_27.xyz + 0.054999999701976776123046875f.xxx;
				fragment_unnamed_80.x = fragment_unnamed_438.x;
				fragment_unnamed_80.y = fragment_unnamed_438.y;
				fragment_unnamed_80.z = fragment_unnamed_438.z;
				float4 fragment_unnamed_445 = fragment_unnamed_80;
				float3 fragment_unnamed_449 = fragment_unnamed_445.xyz * 0.947867333889007568359375f.xxx;
				fragment_unnamed_80.x = fragment_unnamed_449.x;
				fragment_unnamed_80.y = fragment_unnamed_449.y;
				fragment_unnamed_80.z = fragment_unnamed_449.z;
				float4 fragment_unnamed_456 = fragment_unnamed_80;
				float3 fragment_unnamed_459 = max(abs(fragment_unnamed_456.xyz), 1.1920928955078125e-07f.xxx);
				fragment_unnamed_80.x = fragment_unnamed_459.x;
				fragment_unnamed_80.y = fragment_unnamed_459.y;
				fragment_unnamed_80.z = fragment_unnamed_459.z;
				float4 fragment_unnamed_466 = fragment_unnamed_80;
				float3 fragment_unnamed_468 = log2(fragment_unnamed_466.xyz);
				fragment_unnamed_80.x = fragment_unnamed_468.x;
				fragment_unnamed_80.y = fragment_unnamed_468.y;
				fragment_unnamed_80.z = fragment_unnamed_468.z;
				float4 fragment_unnamed_475 = fragment_unnamed_80;
				float3 fragment_unnamed_479 = fragment_unnamed_475.xyz * 2.400000095367431640625f.xxx;
				fragment_unnamed_80.x = fragment_unnamed_479.x;
				fragment_unnamed_80.y = fragment_unnamed_479.y;
				fragment_unnamed_80.z = fragment_unnamed_479.z;
				float4 fragment_unnamed_486 = fragment_unnamed_80;
				float3 fragment_unnamed_488 = exp2(fragment_unnamed_486.xyz);
				fragment_unnamed_80.x = fragment_unnamed_488.x;
				fragment_unnamed_80.y = fragment_unnamed_488.y;
				fragment_unnamed_80.z = fragment_unnamed_488.z;
				float3 fragment_unnamed_499 = fragment_unnamed_27.xyz * 0.077399380505084991455078125f.xxx;
				fragment_unnamed_186.x = fragment_unnamed_499.x;
				fragment_unnamed_186.y = fragment_unnamed_499.y;
				fragment_unnamed_186.z = fragment_unnamed_499.z;
				fragment_unnamed_196 = bool4(float4(0.040449999272823333740234375f, 0.040449999272823333740234375f, 0.040449999272823333740234375f, 0.0f).x >= fragment_unnamed_27.xyzx.x, float4(0.040449999272823333740234375f, 0.040449999272823333740234375f, 0.040449999272823333740234375f, 0.0f).y >= fragment_unnamed_27.xyzx.y, float4(0.040449999272823333740234375f, 0.040449999272823333740234375f, 0.040449999272823333740234375f, 0.0f).z >= fragment_unnamed_27.xyzx.z, float4(0.040449999272823333740234375f, 0.040449999272823333740234375f, 0.040449999272823333740234375f, 0.0f).w >= fragment_unnamed_27.xyzx.w).xyz;
				float fragment_unnamed_514;
				if (fragment_unnamed_196.x)
				{
					fragment_unnamed_514 = fragment_unnamed_186.x;
				}
				else
				{
					fragment_unnamed_514 = fragment_unnamed_80.x;
				}
				fragment_unnamed_27.x = fragment_unnamed_514;
				float fragment_unnamed_526;
				if (fragment_unnamed_196.y)
				{
					fragment_unnamed_526 = fragment_unnamed_186.y;
				}
				else
				{
					fragment_unnamed_526 = fragment_unnamed_80.y;
				}
				fragment_unnamed_27.y = fragment_unnamed_526;
				float fragment_unnamed_538;
				if (fragment_unnamed_196.z)
				{
					fragment_unnamed_538 = fragment_unnamed_186.z;
				}
				else
				{
					fragment_unnamed_538 = fragment_unnamed_80.z;
				}
				fragment_unnamed_27.z = fragment_unnamed_538;
				fragment_unnamed_72 = _MainTex_TexelSize.w * _Params.y;
				fragment_unnamed_72 /= _MainTex_TexelSize.z;
				fragment_unnamed_80.y = floor(fragment_unnamed_72);
				fragment_unnamed_80.x = _Params.y;
				float4 fragment_unnamed_566 = fragment_unnamed_80;
				float2 fragment_unnamed_568 = _MainTex_TexelSize.zw / fragment_unnamed_566.xy;
				fragment_unnamed_80.x = fragment_unnamed_568.x;
				fragment_unnamed_80.y = fragment_unnamed_568.y;
				float2 fragment_unnamed_577 = hlslcc_FragCoord.xy / fragment_unnamed_80.xy;
				fragment_unnamed_186.x = fragment_unnamed_577.x;
				fragment_unnamed_186.y = fragment_unnamed_577.y;
				float4 fragment_unnamed_582 = fragment_unnamed_186;
				float2 fragment_unnamed_584 = floor(fragment_unnamed_582.xy);
				fragment_unnamed_186.x = fragment_unnamed_584.x;
				fragment_unnamed_186.y = fragment_unnamed_584.y;
				float4 fragment_unnamed_589 = fragment_unnamed_186;
				float2 fragment_unnamed_593 = fragment_unnamed_589.xy + 0.5f.xx;
				fragment_unnamed_186.x = fragment_unnamed_593.x;
				fragment_unnamed_186.y = fragment_unnamed_593.y;
				fragment_unnamed_599 = fragment_unnamed_80.xy * fragment_unnamed_186.xy;
				float4 fragment_unnamed_605 = fragment_unnamed_186;
				float2 fragment_unnamed_613 = ((-fragment_unnamed_605.xy) * fragment_unnamed_80.xy) + hlslcc_FragCoord.xy;
				fragment_unnamed_186.x = fragment_unnamed_613.x;
				fragment_unnamed_186.y = fragment_unnamed_613.y;
				fragment_unnamed_72 = min(fragment_unnamed_80.y, fragment_unnamed_80.x);
				fragment_unnamed_72 *= 0.707106769084930419921875f;
				float2 fragment_unnamed_629 = fragment_unnamed_599 / _MainTex_TexelSize.zw;
				fragment_unnamed_80.x = fragment_unnamed_629.x;
				fragment_unnamed_80.y = fragment_unnamed_629.y;
				float4 fragment_unnamed_634 = fragment_unnamed_80;
				float2 fragment_unnamed_638 = clamp(fragment_unnamed_634.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_80.x = fragment_unnamed_638.x;
				fragment_unnamed_80.y = fragment_unnamed_638.y;
				float4 fragment_unnamed_643 = fragment_unnamed_80;
				float2 fragment_unnamed_647 = fragment_unnamed_643.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_80.x = fragment_unnamed_647.x;
				fragment_unnamed_80.y = fragment_unnamed_647.y;
				fragment_unnamed_273 = _CameraMotionVectorsTexture.Sample(sampler_CameraMotionVectorsTexture, fragment_unnamed_80.xy);
				float2 fragment_unnamed_658 = fragment_unnamed_273.xy * float2(1.0f, -1.0f);
				fragment_unnamed_80.x = fragment_unnamed_658.x;
				fragment_unnamed_80.y = fragment_unnamed_658.y;
				fragment_unnamed_663 = dot(fragment_unnamed_80.xy, fragment_unnamed_80.xy);
				fragment_unnamed_599.x = rsqrt(fragment_unnamed_663);
				fragment_unnamed_672 = fragment_unnamed_663 != 0.0f;
				float2 fragment_unnamed_679 = fragment_unnamed_80.xy * fragment_unnamed_599.xx;
				fragment_unnamed_273.x = fragment_unnamed_679.x;
				fragment_unnamed_273.y = fragment_unnamed_679.y;
				fragment_unnamed_273.z = -fragment_unnamed_273.y;
				fragment_unnamed_80.x = dot(fragment_unnamed_273.xz, fragment_unnamed_186.xy);
				fragment_unnamed_80.y = dot(fragment_unnamed_273.yx, fragment_unnamed_186.xy);
				fragment_unnamed_186.x = fragment_unnamed_406 * fragment_unnamed_72;
				fragment_unnamed_72 = (fragment_unnamed_72 * fragment_unnamed_406) + (-2.0f);
				fragment_unnamed_708 = ((-fragment_unnamed_186.xx) * float2(0.375f, -0.0625f)) + fragment_unnamed_80.xy;
				float3 fragment_unnamed_723 = fragment_unnamed_186.xxx * float3(0.5f, 0.25f, -0.125f);
				fragment_unnamed_273.x = fragment_unnamed_723.x;
				fragment_unnamed_273.y = fragment_unnamed_723.y;
				fragment_unnamed_273.z = fragment_unnamed_723.z;
				fragment_unnamed_330.x = fragment_unnamed_273.x;
				fragment_unnamed_330.y = 0.0f;
				float2 fragment_unnamed_742 = ((-fragment_unnamed_186.xx) * float2(0.25f, 0.125f)) + fragment_unnamed_330.xy;
				fragment_unnamed_273.x = fragment_unnamed_742.x;
				fragment_unnamed_273.w = fragment_unnamed_742.y;
				float4 fragment_unnamed_747 = fragment_unnamed_273;
				float2 fragment_unnamed_752 = (-fragment_unnamed_747.xw) + fragment_unnamed_330.xy;
				fragment_unnamed_273.x = fragment_unnamed_752.x;
				fragment_unnamed_273.w = fragment_unnamed_752.y;
				fragment_unnamed_406 = dot(fragment_unnamed_273.xw, fragment_unnamed_273.xw);
				fragment_unnamed_406 = sqrt(fragment_unnamed_406);
				float2 fragment_unnamed_768 = fragment_unnamed_273.xw / fragment_unnamed_406.xx;
				fragment_unnamed_330.x = fragment_unnamed_768.x;
				fragment_unnamed_330.y = fragment_unnamed_768.y;
				fragment_unnamed_330.z = -fragment_unnamed_330.x;
				fragment_unnamed_406 = dot(fragment_unnamed_708, fragment_unnamed_330.yz);
				fragment_unnamed_708 = ((-fragment_unnamed_186.xx) * float2(0.375f, 0.0625f)) + fragment_unnamed_80.xy;
				float2 fragment_unnamed_794 = fragment_unnamed_80.xy + float2(1.0f, -0.0f);
				fragment_unnamed_273.x = fragment_unnamed_794.x;
				fragment_unnamed_273.w = fragment_unnamed_794.y;
				fragment_unnamed_80.x = (fragment_unnamed_186.x * (-0.25f)) + fragment_unnamed_80.x;
				fragment_unnamed_103 = dot(-fragment_unnamed_273.yz, -fragment_unnamed_273.yz);
				fragment_unnamed_103 = sqrt(fragment_unnamed_103);
				float2 fragment_unnamed_821 = (-fragment_unnamed_273.yz) / fragment_unnamed_103.xx;
				fragment_unnamed_330.x = fragment_unnamed_821.x;
				fragment_unnamed_330.y = fragment_unnamed_821.y;
				fragment_unnamed_330.z = -fragment_unnamed_330.x;
				fragment_unnamed_103 = dot(fragment_unnamed_708, fragment_unnamed_330.yz);
				fragment_unnamed_103 = max(fragment_unnamed_406, fragment_unnamed_103);
				fragment_unnamed_80.x = max(-fragment_unnamed_80.x, fragment_unnamed_103);
				fragment_unnamed_103 = fragment_unnamed_72 / abs(fragment_unnamed_72);
				fragment_unnamed_406 = fragment_unnamed_103 * fragment_unnamed_273.x;
				fragment_unnamed_103 = (-fragment_unnamed_103) * fragment_unnamed_273.w;
				fragment_unnamed_72 = ((-abs(fragment_unnamed_72)) * 0.5f) + abs(fragment_unnamed_406);
				fragment_unnamed_72 = max(fragment_unnamed_72, abs(fragment_unnamed_103));
				fragment_unnamed_72 = min(fragment_unnamed_72, fragment_unnamed_80.x);
				fragment_unnamed_72 = clamp(fragment_unnamed_72, 0.0f, 1.0f);
				fragment_unnamed_72 = (-fragment_unnamed_72) + 1.0f;
				fragment_unnamed_72 = fragment_unnamed_672 ? fragment_unnamed_72 : 0.0f;
				float3 fragment_unnamed_885 = fragment_unnamed_72.xxx + fragment_unnamed_27.xyz;
				fragment_output_0.x = fragment_unnamed_885.x;
				fragment_output_0.y = fragment_unnamed_885.y;
				fragment_output_0.z = fragment_unnamed_885.z;
				fragment_output_0.w = 1.0f;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				gl_FragCoord = stage_input.gl_FragCoord;
				gl_FragCoord.w = 1.0 / gl_FragCoord.w;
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
			GpuProgramID 256170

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


			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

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
				float4 fragment_unnamed_88 = fragment_unnamed_9;
				fragment_unnamed_9.x = fragment_unnamed_88.xyz.x;
				fragment_unnamed_9.y = fragment_unnamed_88.xyz.y;
				fragment_unnamed_9.z = fragment_unnamed_88.xyz.z;
				float4 fragment_unnamed_97 = fragment_unnamed_9;
				float3 fragment_unnamed_102 = clamp(fragment_unnamed_97.xyz, 0.0f.xxx, 1.0f.xxx);
				fragment_unnamed_9.x = fragment_unnamed_102.x;
				fragment_unnamed_9.y = fragment_unnamed_102.y;
				fragment_unnamed_9.z = fragment_unnamed_102.z;
				float4 fragment_unnamed_109 = fragment_unnamed_9;
				float3 fragment_unnamed_113 = fragment_unnamed_109.xyz * 0.25f.xxx;
				fragment_unnamed_9.x = fragment_unnamed_113.x;
				fragment_unnamed_9.y = fragment_unnamed_113.y;
				fragment_unnamed_9.z = fragment_unnamed_113.z;
				fragment_output_0 = fragment_unnamed_23.x ? float4(1.0f, 0.0f, 1.0f, 1.0f) : fragment_unnamed_9;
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
			GpuProgramID 309114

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


			float4 _Params;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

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
			static float fragment_unnamed_47;
			static float3 fragment_unnamed_65;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				float4 fragment_unnamed_21 = fragment_unnamed_9;
				fragment_unnamed_9.x = fragment_unnamed_21.xyz.x;
				fragment_unnamed_9.y = fragment_unnamed_21.xyz.y;
				fragment_unnamed_9.z = fragment_unnamed_21.xyz.z;
				float4 fragment_unnamed_34 = fragment_unnamed_9;
				float3 fragment_unnamed_40 = clamp(fragment_unnamed_34.xyz, 0.0f.xxx, 1.0f.xxx);
				fragment_unnamed_9.x = fragment_unnamed_40.x;
				fragment_unnamed_9.y = fragment_unnamed_40.y;
				fragment_unnamed_9.z = fragment_unnamed_40.z;
				fragment_unnamed_47 = fragment_unnamed_9.y * (-367.85711669921875f);
				fragment_unnamed_47 = (fragment_unnamed_9.x * (-367.85711669921875f)) + (-fragment_unnamed_47);
				fragment_unnamed_47 = (fragment_unnamed_9.z * 16511.744140625f) + fragment_unnamed_47;
				fragment_unnamed_65.z = fragment_unnamed_47 * 6.0796734032919630408287048339844e-05f;
				fragment_unnamed_65.z = clamp(fragment_unnamed_65.z, 0.0f, 1.0f);
				fragment_unnamed_47 = dot(fragment_unnamed_9.xy, float2(4833.0380859375f, 11677.1962890625f));
				fragment_unnamed_47 *= 6.0796734032919630408287048339844e-05f;
				float2 fragment_unnamed_85 = min(fragment_unnamed_47.xx, 1.0f.xx);
				fragment_unnamed_65.x = fragment_unnamed_85.x;
				fragment_unnamed_65.y = fragment_unnamed_85.y;
				fragment_unnamed_65 = (-fragment_unnamed_9.xyz) + fragment_unnamed_65;
				float3 fragment_unnamed_105 = (_Params.xxx * fragment_unnamed_65) + fragment_unnamed_9.xyz;
				fragment_output_0.x = fragment_unnamed_105.x;
				fragment_output_0.y = fragment_unnamed_105.y;
				fragment_output_0.z = fragment_unnamed_105.z;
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
			GpuProgramID 366627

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


			float4 _Params;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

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
			static float fragment_unnamed_47;
			static float3 fragment_unnamed_65;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				float4 fragment_unnamed_21 = fragment_unnamed_9;
				fragment_unnamed_9.x = fragment_unnamed_21.xyz.x;
				fragment_unnamed_9.y = fragment_unnamed_21.xyz.y;
				fragment_unnamed_9.z = fragment_unnamed_21.xyz.z;
				float4 fragment_unnamed_34 = fragment_unnamed_9;
				float3 fragment_unnamed_40 = clamp(fragment_unnamed_34.xyz, 0.0f.xxx, 1.0f.xxx);
				fragment_unnamed_9.x = fragment_unnamed_40.x;
				fragment_unnamed_9.y = fragment_unnamed_40.y;
				fragment_unnamed_9.z = fragment_unnamed_40.z;
				fragment_unnamed_47 = fragment_unnamed_9.y * 66.0126495361328125f;
				fragment_unnamed_47 = (fragment_unnamed_9.x * 66.0126495361328125f) + (-fragment_unnamed_47);
				fragment_unnamed_47 = (fragment_unnamed_9.z * 16511.744140625f) + fragment_unnamed_47;
				fragment_unnamed_65.z = fragment_unnamed_47 * 6.0796734032919630408287048339844e-05f;
				fragment_unnamed_65.z = clamp(fragment_unnamed_65.z, 0.0f, 1.0f);
				fragment_unnamed_47 = dot(fragment_unnamed_9.xy, float2(1855.9146728515625f, 14655.830078125f));
				fragment_unnamed_47 *= 6.0796734032919630408287048339844e-05f;
				float2 fragment_unnamed_85 = min(fragment_unnamed_47.xx, 1.0f.xx);
				fragment_unnamed_65.x = fragment_unnamed_85.x;
				fragment_unnamed_65.y = fragment_unnamed_85.y;
				fragment_unnamed_65 = (-fragment_unnamed_9.xyz) + fragment_unnamed_65;
				float3 fragment_unnamed_105 = (_Params.xxx * fragment_unnamed_65) + fragment_unnamed_9.xyz;
				fragment_output_0.x = fragment_unnamed_105.x;
				fragment_output_0.y = fragment_unnamed_105.y;
				fragment_output_0.z = fragment_unnamed_105.z;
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
			GpuProgramID 397706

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


			float4 _Params;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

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
			static float fragment_unnamed_47;
			static float4 fragment_unnamed_55;
			static float2 fragment_unnamed_65;
			static float fragment_unnamed_79;
			static bool fragment_unnamed_89;
			static float2 fragment_unnamed_94;
			static float fragment_unnamed_104;
			static float3 fragment_unnamed_131;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				float4 fragment_unnamed_21 = fragment_unnamed_9;
				fragment_unnamed_9.x = fragment_unnamed_21.xyz.x;
				fragment_unnamed_9.y = fragment_unnamed_21.xyz.y;
				fragment_unnamed_9.z = fragment_unnamed_21.xyz.z;
				float4 fragment_unnamed_34 = fragment_unnamed_9;
				float3 fragment_unnamed_40 = clamp(fragment_unnamed_34.xyz, 0.0f.xxx, 1.0f.xxx);
				fragment_unnamed_9.x = fragment_unnamed_40.x;
				fragment_unnamed_9.y = fragment_unnamed_40.y;
				fragment_unnamed_9.z = fragment_unnamed_40.z;
				fragment_unnamed_47 = dot(fragment_unnamed_9.xyz, float3(2.4325101375579833984375f, 11.468845367431640625f, 1.76049244403839111328125f));
				fragment_unnamed_55 = fragment_unnamed_47.xxxx * float4(0.0077822203747928142547607421875f, 5.9847738157259300351142883300781e-05f, -0.00032898582867346704006195068359375f, 0.232164323329925537109375f);
				fragment_unnamed_65 = fragment_unnamed_47.xx * float2(0.1378665268421173095703125f, 0.0093313641846179962158203125f);
				fragment_unnamed_47 = dot(fragment_unnamed_9.xyz, float3(6.501978397369384765625f, 11.0320301055908203125f, 1.2238409519195556640625f));
				fragment_unnamed_79 = fragment_unnamed_47 * 0.0077822203747928142547607421875f;
				fragment_unnamed_55.x /= fragment_unnamed_79;
				fragment_unnamed_89 = fragment_unnamed_55.x < 0.834949016571044921875f;
				fragment_unnamed_94 = (fragment_unnamed_47.xx * float2(-4.5894175855210050940513610839844e-06f, 0.00019840833556372672319412231445312f)) + fragment_unnamed_55.yz;
				fragment_unnamed_104 = (fragment_unnamed_47 * 0.2399325072765350341796875f) + (-fragment_unnamed_55.w);
				fragment_unnamed_94 *= float2(98.8431854248046875f, -58.80513763427734375f);
				float fragment_unnamed_120;
				if (fragment_unnamed_89)
				{
					fragment_unnamed_120 = fragment_unnamed_94.x;
				}
				else
				{
					fragment_unnamed_120 = fragment_unnamed_94.y;
				}
				fragment_unnamed_55.x = fragment_unnamed_120;
				fragment_unnamed_131.x = (fragment_unnamed_55.x * 1.61047399044036865234375f) + fragment_unnamed_104;
				fragment_unnamed_131.x = clamp(fragment_unnamed_131.x, 0.0f, 1.0f);
				fragment_unnamed_94.x = (fragment_unnamed_47 * (-0.050440214574337005615234375f)) + fragment_unnamed_65.x;
				fragment_unnamed_47 = (fragment_unnamed_47 * (-0.00292370258830487728118896484375f)) + (-fragment_unnamed_65.y);
				fragment_unnamed_131.z = (fragment_unnamed_55.x * 14.273845672607421875f) + fragment_unnamed_47;
				fragment_unnamed_131.z = clamp(fragment_unnamed_131.z, 0.0f, 1.0f);
				fragment_unnamed_131.y = ((-fragment_unnamed_55.x) * 2.532641887664794921875f) + fragment_unnamed_94.x;
				fragment_unnamed_131.y = clamp(fragment_unnamed_131.y, 0.0f, 1.0f);
				float3 fragment_unnamed_185 = (-fragment_unnamed_9.xyz) + fragment_unnamed_131;
				fragment_unnamed_55.x = fragment_unnamed_185.x;
				fragment_unnamed_55.y = fragment_unnamed_185.y;
				fragment_unnamed_55.z = fragment_unnamed_185.z;
				float3 fragment_unnamed_203 = (_Params.xxx * fragment_unnamed_55.xyz) + fragment_unnamed_9.xyz;
				fragment_output_0.x = fragment_unnamed_203.x;
				fragment_output_0.y = fragment_unnamed_203.y;
				fragment_output_0.z = fragment_unnamed_203.z;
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
