Shader "Hidden/PostProcessing/DepthOfField"
{
	Properties
	{
	}
	SubShader
	{
		Pass
		{
			Name "CoC Calculation"
			ZTest Always
			ZWrite Off
			Cull Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 63569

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


			float4 _ZBufferParams;
			float _Distance;
			float _LensCoeff;
			float _RcpMaxCoC;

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

			static float4 fragment_unnamed_9;
			static float fragment_unnamed_42;

			void frag_main()
			{
				fragment_unnamed_9 = _CameraDepthTexture.Sample(sampler_CameraDepthTexture, fragment_input_0);
				fragment_unnamed_9.x = (_ZBufferParams.z * fragment_unnamed_9.x) + _ZBufferParams.w;
				fragment_unnamed_9.x = 1.0f / fragment_unnamed_9.x;
				fragment_unnamed_42 = fragment_unnamed_9.x + (-_Distance);
				fragment_unnamed_9.x = max(fragment_unnamed_9.x, 9.9999997473787516355514526367188e-05f);
				fragment_unnamed_42 *= _LensCoeff;
				fragment_unnamed_9.x = fragment_unnamed_42 / fragment_unnamed_9.x;
				fragment_unnamed_9.x *= 0.5f;
				fragment_unnamed_9.x = (fragment_unnamed_9.x * _RcpMaxCoC) + 0.5f;
				fragment_output_0 = fragment_unnamed_9.xxxx;
				fragment_output_0 = clamp(fragment_output_0, 0.0f.xxxx, 1.0f.xxxx);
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
			Name "CoC Temporal Filter"
			ZTest Always
			ZWrite Off
			Cull Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 88241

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


			float4 _MainTex_TexelSize;
			float _RenderViewportScaleFactor;
			float3 _TaaParams;

			Texture2D<float4> _CoCTex;
			SamplerState sampler_CoCTex;
			Texture2D<float4> _CameraMotionVectorsTexture;
			SamplerState sampler_CameraMotionVectorsTexture;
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

			static float3 fragment_unnamed_9;
			static float4 fragment_unnamed_29;
			static float fragment_unnamed_52;
			static bool fragment_unnamed_106;
			static float4 fragment_unnamed_111;
			static bool fragment_unnamed_131;
			static float2 fragment_unnamed_138;
			static float2 fragment_unnamed_143;
			static float3 fragment_unnamed_184;
			static bool fragment_unnamed_197;
			static float fragment_unnamed_232;

			void frag_main()
			{
				float2 fragment_unnamed_19 = _MainTex_TexelSize.yy * float2(-0.0f, -1.0f);
				fragment_unnamed_9.x = fragment_unnamed_19.x;
				fragment_unnamed_9.y = fragment_unnamed_19.y;
				fragment_unnamed_29 = ((-_MainTex_TexelSize.xyyy) * float4(1.0f, 0.0f, 0.0f, 1.0f)) + fragment_input_0.xyxy;
				fragment_unnamed_29 = clamp(fragment_unnamed_29, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_29 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_52 = _CoCTex.Sample(sampler_CoCTex, fragment_unnamed_29.xy).x;
				fragment_unnamed_9.z = _CoCTex.Sample(sampler_CoCTex, fragment_unnamed_29.zw).x;
				float2 fragment_unnamed_75 = fragment_input_0 + (-_TaaParams.xy);
				fragment_unnamed_29.x = fragment_unnamed_75.x;
				fragment_unnamed_29.y = fragment_unnamed_75.y;
				float4 fragment_unnamed_80 = fragment_unnamed_29;
				float2 fragment_unnamed_84 = clamp(fragment_unnamed_80.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_29.x = fragment_unnamed_84.x;
				fragment_unnamed_29.y = fragment_unnamed_84.y;
				float4 fragment_unnamed_89 = fragment_unnamed_29;
				float2 fragment_unnamed_93 = fragment_unnamed_89.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_29.x = fragment_unnamed_93.x;
				fragment_unnamed_29.y = fragment_unnamed_93.y;
				fragment_unnamed_29.x = _CoCTex.Sample(sampler_CoCTex, fragment_unnamed_29.xy).x;
				fragment_unnamed_106 = fragment_unnamed_52 < fragment_unnamed_29.x;
				float fragment_unnamed_114;
				if (fragment_unnamed_106)
				{
					fragment_unnamed_114 = fragment_unnamed_52;
				}
				else
				{
					fragment_unnamed_114 = fragment_unnamed_29.x;
				}
				fragment_unnamed_111.z = fragment_unnamed_114;
				fragment_unnamed_52 = max(fragment_unnamed_52, fragment_unnamed_29.x);
				fragment_unnamed_52 = max(fragment_unnamed_9.z, fragment_unnamed_52);
				fragment_unnamed_131 = fragment_unnamed_9.z < fragment_unnamed_111.z;
				fragment_unnamed_138 = _MainTex_TexelSize.xy * float2(1.0f, 0.0f);
				fragment_unnamed_143 = -fragment_unnamed_138;
				float2 fragment_unnamed_148;
				if (fragment_unnamed_106)
				{
					fragment_unnamed_148 = fragment_unnamed_143;
				}
				else
				{
					fragment_unnamed_148 = 0.0f.xx;
				}
				fragment_unnamed_111.x = fragment_unnamed_148.x;
				fragment_unnamed_111.y = fragment_unnamed_148.y;
				float3 fragment_unnamed_161;
				if (fragment_unnamed_131)
				{
					fragment_unnamed_161 = fragment_unnamed_9;
				}
				else
				{
					fragment_unnamed_161 = fragment_unnamed_111.xyz;
				}
				fragment_unnamed_9 = fragment_unnamed_161;
				fragment_unnamed_111 = (_MainTex_TexelSize.yyxy * float4(0.0f, 1.0f, 1.0f, 0.0f)) + fragment_input_0.xyxy;
				fragment_unnamed_111 = clamp(fragment_unnamed_111, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_111 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_184.z = _CoCTex.Sample(sampler_CoCTex, fragment_unnamed_111.xy).x;
				fragment_unnamed_111.x = _CoCTex.Sample(sampler_CoCTex, fragment_unnamed_111.zw).x;
				fragment_unnamed_197 = fragment_unnamed_184.z < fragment_unnamed_9.z;
				float2 fragment_unnamed_206 = _MainTex_TexelSize.yy * float2(0.0f, 1.0f);
				fragment_unnamed_184.x = fragment_unnamed_206.x;
				fragment_unnamed_184.y = fragment_unnamed_206.y;
				fragment_unnamed_52 = max(fragment_unnamed_52, fragment_unnamed_184.z);
				fragment_unnamed_52 = max(fragment_unnamed_111.x, fragment_unnamed_52);
				float3 fragment_unnamed_220;
				if (fragment_unnamed_197)
				{
					fragment_unnamed_220 = fragment_unnamed_184;
				}
				else
				{
					fragment_unnamed_220 = fragment_unnamed_9;
				}
				fragment_unnamed_9 = fragment_unnamed_220;
				fragment_unnamed_106 = fragment_unnamed_111.x < fragment_unnamed_9.z;
				fragment_unnamed_232 = min(fragment_unnamed_111.x, fragment_unnamed_9.z);
				float2 fragment_unnamed_239;
				if (fragment_unnamed_106)
				{
					fragment_unnamed_239 = fragment_unnamed_138;
				}
				else
				{
					fragment_unnamed_239 = fragment_unnamed_9.xy;
				}
				fragment_unnamed_9.x = fragment_unnamed_239.x;
				fragment_unnamed_9.y = fragment_unnamed_239.y;
				float3 fragment_unnamed_251 = fragment_unnamed_9;
				float2 fragment_unnamed_254 = fragment_unnamed_251.xy + fragment_input_0;
				fragment_unnamed_9.x = fragment_unnamed_254.x;
				fragment_unnamed_9.y = fragment_unnamed_254.y;
				float3 fragment_unnamed_259 = fragment_unnamed_9;
				float2 fragment_unnamed_263 = clamp(fragment_unnamed_259.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_9.x = fragment_unnamed_263.x;
				fragment_unnamed_9.y = fragment_unnamed_263.y;
				float3 fragment_unnamed_268 = fragment_unnamed_9;
				float2 fragment_unnamed_272 = fragment_unnamed_268.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_9.x = fragment_unnamed_272.x;
				fragment_unnamed_9.y = fragment_unnamed_272.y;
				float3 fragment_unnamed_279 = fragment_unnamed_9;
				float2 fragment_unnamed_282 = _CameraMotionVectorsTexture.Sample(sampler_CameraMotionVectorsTexture, fragment_unnamed_279.xy).xy;
				fragment_unnamed_9.x = fragment_unnamed_282.x;
				fragment_unnamed_9.y = fragment_unnamed_282.y;
				float3 fragment_unnamed_287 = fragment_unnamed_9;
				float2 fragment_unnamed_291 = (-fragment_unnamed_287.xy) + fragment_input_0;
				fragment_unnamed_9.x = fragment_unnamed_291.x;
				fragment_unnamed_9.y = fragment_unnamed_291.y;
				float3 fragment_unnamed_296 = fragment_unnamed_9;
				float2 fragment_unnamed_300 = clamp(fragment_unnamed_296.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_9.x = fragment_unnamed_300.x;
				fragment_unnamed_9.y = fragment_unnamed_300.y;
				float3 fragment_unnamed_305 = fragment_unnamed_9;
				float2 fragment_unnamed_309 = fragment_unnamed_305.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_9.x = fragment_unnamed_309.x;
				fragment_unnamed_9.y = fragment_unnamed_309.y;
				fragment_unnamed_9.x = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.xy).x;
				fragment_unnamed_9.x = max(fragment_unnamed_232, fragment_unnamed_9.x);
				fragment_unnamed_9.x = min(fragment_unnamed_52, fragment_unnamed_9.x);
				fragment_unnamed_9.x = (-fragment_unnamed_29.x) + fragment_unnamed_9.x;
				fragment_output_0 = (float4(_TaaParams.z, _TaaParams.z, _TaaParams.z, _TaaParams.z) * fragment_unnamed_9.xxxx) + fragment_unnamed_29.xxxx;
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
			Name "Downsample and Prefilter"
			ZTest Always
			ZWrite Off
			Cull Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 185752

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


			float4 _MainTex_TexelSize;
			float _RenderViewportScaleFactor;
			float _MaxCoC;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;
			Texture2D<float4> _CoCTex;
			SamplerState sampler_CoCTex;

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
			static float3 fragment_unnamed_39;
			static float fragment_unnamed_50;
			static float fragment_unnamed_66;
			static float fragment_unnamed_78;
			static float4 fragment_unnamed_87;
			static float fragment_unnamed_110;
			static float3 fragment_unnamed_152;
			static bool fragment_unnamed_265;

			void frag_main()
			{
				fragment_unnamed_9 = ((-_MainTex_TexelSize.xyxy) * float4(0.5f, 0.5f, -0.5f, 0.5f)) + fragment_input_0.xyxy;
				fragment_unnamed_9 = clamp(fragment_unnamed_9, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_9 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_39 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.zw).xyz;
				fragment_unnamed_50 = max(fragment_unnamed_39.y, fragment_unnamed_39.x);
				fragment_unnamed_50 = max(fragment_unnamed_39.z, fragment_unnamed_50);
				fragment_unnamed_50 += 1.0f;
				fragment_unnamed_66 = _CoCTex.Sample(sampler_CoCTex, fragment_unnamed_9.zw).x;
				fragment_unnamed_66 = (fragment_unnamed_66 * 2.0f) + (-1.0f);
				fragment_unnamed_78 = abs(fragment_unnamed_66) / fragment_unnamed_50;
				fragment_unnamed_39 = fragment_unnamed_78.xxx * fragment_unnamed_39;
				float3 fragment_unnamed_92 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.xy).xyz;
				fragment_unnamed_87.x = fragment_unnamed_92.x;
				fragment_unnamed_87.y = fragment_unnamed_92.y;
				fragment_unnamed_87.z = fragment_unnamed_92.z;
				fragment_unnamed_9.x = _CoCTex.Sample(sampler_CoCTex, fragment_unnamed_9.xy).x;
				fragment_unnamed_9.x = (fragment_unnamed_9.x * 2.0f) + (-1.0f);
				fragment_unnamed_110 = max(fragment_unnamed_87.y, fragment_unnamed_87.x);
				fragment_unnamed_110 = max(fragment_unnamed_87.z, fragment_unnamed_110);
				fragment_unnamed_110 += 1.0f;
				fragment_unnamed_110 = abs(fragment_unnamed_9.x) / fragment_unnamed_110;
				fragment_unnamed_39 = (fragment_unnamed_87.xyz * fragment_unnamed_110.xxx) + fragment_unnamed_39;
				fragment_unnamed_110 = fragment_unnamed_78 + fragment_unnamed_110;
				fragment_unnamed_87 = (_MainTex_TexelSize.xyxy * float4(-0.5f, 0.5f, 0.5f, 0.5f)) + fragment_input_0.xyxy;
				fragment_unnamed_87 = clamp(fragment_unnamed_87, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_87 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_152 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_87.xy).xyz;
				fragment_unnamed_78 = max(fragment_unnamed_152.y, fragment_unnamed_152.x);
				fragment_unnamed_78 = max(fragment_unnamed_152.z, fragment_unnamed_78);
				fragment_unnamed_78 += 1.0f;
				fragment_unnamed_50 = _CoCTex.Sample(sampler_CoCTex, fragment_unnamed_87.xy).x;
				fragment_unnamed_50 = (fragment_unnamed_50 * 2.0f) + (-1.0f);
				fragment_unnamed_78 = abs(fragment_unnamed_50) / fragment_unnamed_78;
				fragment_unnamed_39 = (fragment_unnamed_152 * fragment_unnamed_78.xxx) + fragment_unnamed_39;
				fragment_unnamed_110 = fragment_unnamed_78 + fragment_unnamed_110;
				fragment_unnamed_152 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_87.zw).xyz;
				fragment_unnamed_78 = _CoCTex.Sample(sampler_CoCTex, fragment_unnamed_87.zw).x;
				fragment_unnamed_78 = (fragment_unnamed_78 * 2.0f) + (-1.0f);
				fragment_unnamed_87.x = max(fragment_unnamed_152.y, fragment_unnamed_152.x);
				fragment_unnamed_87.x = max(fragment_unnamed_152.z, fragment_unnamed_87.x);
				fragment_unnamed_87.x += 1.0f;
				fragment_unnamed_87.x = abs(fragment_unnamed_78) / fragment_unnamed_87.x;
				fragment_unnamed_39 = (fragment_unnamed_152 * fragment_unnamed_87.xxx) + fragment_unnamed_39;
				fragment_unnamed_110 += fragment_unnamed_87.x;
				fragment_unnamed_110 = max(fragment_unnamed_110, 9.9999997473787516355514526367188e-05f);
				fragment_unnamed_39 /= fragment_unnamed_110.xxx;
				fragment_unnamed_110 = min(fragment_unnamed_66, fragment_unnamed_50);
				fragment_unnamed_66 = max(fragment_unnamed_66, fragment_unnamed_50);
				fragment_unnamed_66 = max(fragment_unnamed_78, fragment_unnamed_66);
				fragment_unnamed_110 = min(fragment_unnamed_78, fragment_unnamed_110);
				fragment_unnamed_110 = min(fragment_unnamed_110, fragment_unnamed_9.x);
				fragment_unnamed_9.x = max(fragment_unnamed_66, fragment_unnamed_9.x);
				fragment_unnamed_265 = fragment_unnamed_9.x < (-fragment_unnamed_110);
				float fragment_unnamed_273;
				if (fragment_unnamed_265)
				{
					fragment_unnamed_273 = fragment_unnamed_110;
				}
				else
				{
					fragment_unnamed_273 = fragment_unnamed_9.x;
				}
				fragment_unnamed_9.x = fragment_unnamed_273;
				fragment_unnamed_9.x *= _MaxCoC;
				fragment_unnamed_110 = _MainTex_TexelSize.y + _MainTex_TexelSize.y;
				fragment_unnamed_110 = 1.0f / fragment_unnamed_110;
				fragment_unnamed_110 *= abs(fragment_unnamed_9.x);
				fragment_unnamed_110 = clamp(fragment_unnamed_110, 0.0f, 1.0f);
				fragment_output_0.w = fragment_unnamed_9.x;
				fragment_unnamed_9.x = (fragment_unnamed_110 * (-2.0f)) + 3.0f;
				fragment_unnamed_110 *= fragment_unnamed_110;
				fragment_unnamed_9.x = fragment_unnamed_110 * fragment_unnamed_9.x;
				float3 fragment_unnamed_326 = fragment_unnamed_9.xxx * fragment_unnamed_39;
				fragment_output_0.x = fragment_unnamed_326.x;
				fragment_output_0.y = fragment_unnamed_326.y;
				fragment_output_0.z = fragment_unnamed_326.z;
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
			Name "Bokeh Filter (small)"
			ZTest Always
			ZWrite Off
			Cull Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 250603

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
			float _MaxCoC;
			float _RcpAspect;
			float _RenderViewportScaleFactor;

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

			static float4 ImmCB_0[16];
			static float4 fragment_unnamed_91;
			static float4 fragment_unnamed_114;
			static float4 fragment_unnamed_117;
			static float4 fragment_unnamed_123;
			static float4 fragment_unnamed_139;
			static float fragment_unnamed_152;
			static float fragment_unnamed_198;
			static bool fragment_unnamed_240;
			static float fragment_unnamed_247;
			static bool fragment_unnamed_276;
			static bool fragment_unnamed_300;
			static float fragment_unnamed_304;
			static int fragment_unnamed_361;
			static bool fragment_unnamed_362;

			void frag_main()
			{
				ImmCB_0[0] = 0.0f.xxxx;
				ImmCB_0[1] = float4(0.545454561710357666015625f, 0.0f, 0.0f, 0.0f);
				ImmCB_0[2] = float4(0.168554723262786865234375f, 0.518758118152618408203125f, 0.0f, 0.0f);
				ImmCB_0[3] = float4(-0.4412820339202880859375f, 0.320610105991363525390625f, 0.0f, 0.0f);
				ImmCB_0[4] = float4(-0.441281974315643310546875f, -0.3206101953983306884765625f, 0.0f, 0.0f);
				ImmCB_0[5] = float4(0.16855479776859283447265625f, -0.518758118152618408203125f, 0.0f, 0.0f);
				ImmCB_0[6] = float4(1.0f, 0.0f, 0.0f, 0.0f);
				ImmCB_0[7] = float4(0.809017002582550048828125f, 0.587785243988037109375f, 0.0f, 0.0f);
				ImmCB_0[8] = float4(0.3090169727802276611328125f, 0.951056540012359619140625f, 0.0f, 0.0f);
				ImmCB_0[9] = float4(-0.3090170323848724365234375f, 0.95105648040771484375f, 0.0f, 0.0f);
				ImmCB_0[10] = float4(-0.80901706218719482421875f, 0.587785184383392333984375f, 0.0f, 0.0f);
				ImmCB_0[11] = float4(-1.0f, 0.0f, 0.0f, 0.0f);
				ImmCB_0[12] = float4(-0.8090169429779052734375f, -0.58778536319732666015625f, 0.0f, 0.0f);
				ImmCB_0[13] = float4(-0.309016644954681396484375f, -0.95105659961700439453125f, 0.0f, 0.0f);
				ImmCB_0[14] = float4(0.309017121791839599609375f, -0.95105648040771484375f, 0.0f, 0.0f);
				ImmCB_0[15] = float4(0.8090169429779052734375f, -0.587785303592681884765625f, 0.0f, 0.0f);
				fragment_unnamed_91 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_91.x = _MainTex_TexelSize.y + _MainTex_TexelSize.y;
				fragment_unnamed_114.w = 1.0f;
				fragment_unnamed_117.x = 0.0f;
				fragment_unnamed_117.y = 0.0f;
				fragment_unnamed_117.z = 0.0f;
				fragment_unnamed_117.w = 0.0f;
				fragment_unnamed_123.x = 0.0f;
				fragment_unnamed_123.y = 0.0f;
				fragment_unnamed_123.z = 0.0f;
				fragment_unnamed_123.w = 0.0f;
				for (int fragment_unnamed_129 = 0; fragment_unnamed_129 < 16; fragment_unnamed_129++)
				{
					float2 fragment_unnamed_147 = _MaxCoC.xx * ImmCB_0[fragment_unnamed_129].xy;
					fragment_unnamed_139.y = fragment_unnamed_147.x;
					fragment_unnamed_139.z = fragment_unnamed_147.y;
					fragment_unnamed_152 = dot(fragment_unnamed_139.yz, fragment_unnamed_139.yz);
					fragment_unnamed_152 = sqrt(fragment_unnamed_152);
					fragment_unnamed_139.x = fragment_unnamed_139.y * _RcpAspect;
					float4 fragment_unnamed_166 = fragment_unnamed_139;
					float2 fragment_unnamed_170 = fragment_unnamed_166.xz + fragment_input_1;
					fragment_unnamed_139.x = fragment_unnamed_170.x;
					fragment_unnamed_139.y = fragment_unnamed_170.y;
					float4 fragment_unnamed_175 = fragment_unnamed_139;
					float2 fragment_unnamed_179 = clamp(fragment_unnamed_175.xy, 0.0f.xx, 1.0f.xx);
					fragment_unnamed_139.x = fragment_unnamed_179.x;
					fragment_unnamed_139.y = fragment_unnamed_179.y;
					float4 fragment_unnamed_184 = fragment_unnamed_139;
					float2 fragment_unnamed_189 = fragment_unnamed_184.xy * _RenderViewportScaleFactor.xx;
					fragment_unnamed_139.x = fragment_unnamed_189.x;
					fragment_unnamed_139.y = fragment_unnamed_189.y;
					fragment_unnamed_139 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_139.xy);
					fragment_unnamed_198 = min(fragment_unnamed_91.w, fragment_unnamed_139.w);
					fragment_unnamed_198 = max(fragment_unnamed_198, 0.0f);
					fragment_unnamed_198 = (-fragment_unnamed_152) + fragment_unnamed_198;
					fragment_unnamed_198 = (_MainTex_TexelSize.y * 2.0f) + fragment_unnamed_198;
					fragment_unnamed_198 /= fragment_unnamed_91.x;
					fragment_unnamed_198 = clamp(fragment_unnamed_198, 0.0f, 1.0f);
					fragment_unnamed_152 = (-fragment_unnamed_152) + (-fragment_unnamed_139.w);
					fragment_unnamed_152 = (_MainTex_TexelSize.y * 2.0f) + fragment_unnamed_152;
					fragment_unnamed_152 /= fragment_unnamed_91.x;
					fragment_unnamed_152 = clamp(fragment_unnamed_152, 0.0f, 1.0f);
					fragment_unnamed_240 = (-fragment_unnamed_139.w) >= _MainTex_TexelSize.y;
					fragment_unnamed_247 = float(fragment_unnamed_240);
					fragment_unnamed_152 *= fragment_unnamed_247;
					fragment_unnamed_114.x = fragment_unnamed_139.xyz.x;
					fragment_unnamed_114.y = fragment_unnamed_139.xyz.y;
					fragment_unnamed_114.z = fragment_unnamed_139.xyz.z;
					fragment_unnamed_117 = (fragment_unnamed_114 * fragment_unnamed_198.xxxx) + fragment_unnamed_117;
					fragment_unnamed_123 = (fragment_unnamed_114 * fragment_unnamed_152.xxxx) + fragment_unnamed_123;
				}
				fragment_unnamed_276 = fragment_unnamed_117.w == 0.0f;
				fragment_unnamed_91.x = float(fragment_unnamed_276);
				fragment_unnamed_91.x += fragment_unnamed_117.w;
				float4 fragment_unnamed_291 = fragment_unnamed_91;
				float3 fragment_unnamed_293 = fragment_unnamed_117.xyz / fragment_unnamed_291.xxx;
				fragment_unnamed_91.x = fragment_unnamed_293.x;
				fragment_unnamed_91.y = fragment_unnamed_293.y;
				fragment_unnamed_91.z = fragment_unnamed_293.z;
				fragment_unnamed_300 = fragment_unnamed_123.w == 0.0f;
				fragment_unnamed_304 = float(fragment_unnamed_300);
				fragment_unnamed_304 += fragment_unnamed_123.w;
				float3 fragment_unnamed_315 = fragment_unnamed_123.xyz / fragment_unnamed_304.xxx;
				fragment_unnamed_114.x = fragment_unnamed_315.x;
				fragment_unnamed_114.y = fragment_unnamed_315.y;
				fragment_unnamed_114.z = fragment_unnamed_315.z;
				fragment_unnamed_304 = fragment_unnamed_123.w * 0.19634954631328582763671875f;
				fragment_unnamed_304 = min(fragment_unnamed_304, 1.0f);
				float4 fragment_unnamed_331 = fragment_unnamed_114;
				float3 fragment_unnamed_333 = (-fragment_unnamed_91.xyz) + fragment_unnamed_331.xyz;
				fragment_unnamed_114.x = fragment_unnamed_333.x;
				fragment_unnamed_114.y = fragment_unnamed_333.y;
				fragment_unnamed_114.z = fragment_unnamed_333.z;
				float3 fragment_unnamed_349 = (fragment_unnamed_304.xxx * fragment_unnamed_114.xyz) + fragment_unnamed_91.xyz;
				fragment_output_0.x = fragment_unnamed_349.x;
				fragment_output_0.y = fragment_unnamed_349.y;
				fragment_output_0.z = fragment_unnamed_349.z;
				fragment_output_0.w = fragment_unnamed_304;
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
			Name "Bokeh Filter (medium)"
			ZTest Always
			ZWrite Off
			Cull Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 290531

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
			float _MaxCoC;
			float _RcpAspect;
			float _RenderViewportScaleFactor;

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

			static float4 ImmCB_0[22];
			static float4 fragment_unnamed_115;
			static float4 fragment_unnamed_138;
			static float4 fragment_unnamed_141;
			static float4 fragment_unnamed_147;
			static float4 fragment_unnamed_163;
			static float fragment_unnamed_176;
			static float fragment_unnamed_222;
			static bool fragment_unnamed_264;
			static float fragment_unnamed_271;
			static bool fragment_unnamed_300;
			static bool fragment_unnamed_324;
			static float fragment_unnamed_328;
			static int fragment_unnamed_385;
			static bool fragment_unnamed_386;

			void frag_main()
			{
				ImmCB_0[0] = 0.0f.xxxx;
				ImmCB_0[1] = float4(0.533333361148834228515625f, 0.0f, 0.0f, 0.0f);
				ImmCB_0[2] = float4(0.3325279057025909423828125f, 0.41697680950164794921875f, 0.0f, 0.0f);
				ImmCB_0[3] = float4(-0.118677847087383270263671875f, 0.5199615955352783203125f, 0.0f, 0.0f);
				ImmCB_0[4] = float4(-0.480516731739044189453125f, 0.23140470683574676513671875f, 0.0f, 0.0f);
				ImmCB_0[5] = float4(-0.480516731739044189453125f, -0.23140467703342437744140625f, 0.0f, 0.0f);
				ImmCB_0[6] = float4(-0.11867763102054595947265625f, -0.519961655139923095703125f, 0.0f, 0.0f);
				ImmCB_0[7] = float4(0.3325278460979461669921875f, -0.4169768989086151123046875f, 0.0f, 0.0f);
				ImmCB_0[8] = float4(1.0f, 0.0f, 0.0f, 0.0f);
				ImmCB_0[9] = float4(0.900968849658966064453125f, 0.4338837563991546630859375f, 0.0f, 0.0f);
				ImmCB_0[10] = float4(0.623489797115325927734375f, 0.7818315029144287109375f, 0.0f, 0.0f);
				ImmCB_0[11] = float4(0.2225209772586822509765625f, 0.9749279022216796875f, 0.0f, 0.0f);
				ImmCB_0[12] = float4(-0.22252094745635986328125f, 0.9749279022216796875f, 0.0f, 0.0f);
				ImmCB_0[13] = float4(-0.62348997592926025390625f, 0.78183138370513916015625f, 0.0f, 0.0f);
				ImmCB_0[14] = float4(-0.900968849658966064453125f, 0.4338838160037994384765625f, 0.0f, 0.0f);
				ImmCB_0[15] = float4(-1.0f, 0.0f, 0.0f, 0.0f);
				ImmCB_0[16] = float4(-0.900968849658966064453125f, -0.4338837563991546630859375f, 0.0f, 0.0f);
				ImmCB_0[17] = float4(-0.6234896183013916015625f, -0.78183162212371826171875f, 0.0f, 0.0f);
				ImmCB_0[18] = float4(-0.22252054512500762939453125f, -0.97492802143096923828125f, 0.0f, 0.0f);
				ImmCB_0[19] = float4(0.22252149879932403564453125f, -0.97492778301239013671875f, 0.0f, 0.0f);
				ImmCB_0[20] = float4(0.623489677906036376953125f, -0.78183162212371826171875f, 0.0f, 0.0f);
				ImmCB_0[21] = float4(0.900968849658966064453125f, -0.4338837563991546630859375f, 0.0f, 0.0f);
				fragment_unnamed_115 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_115.x = _MainTex_TexelSize.y + _MainTex_TexelSize.y;
				fragment_unnamed_138.w = 1.0f;
				fragment_unnamed_141.x = 0.0f;
				fragment_unnamed_141.y = 0.0f;
				fragment_unnamed_141.z = 0.0f;
				fragment_unnamed_141.w = 0.0f;
				fragment_unnamed_147.x = 0.0f;
				fragment_unnamed_147.y = 0.0f;
				fragment_unnamed_147.z = 0.0f;
				fragment_unnamed_147.w = 0.0f;
				for (int fragment_unnamed_153 = 0; fragment_unnamed_153 < 22; fragment_unnamed_153++)
				{
					float2 fragment_unnamed_171 = _MaxCoC.xx * ImmCB_0[fragment_unnamed_153].xy;
					fragment_unnamed_163.y = fragment_unnamed_171.x;
					fragment_unnamed_163.z = fragment_unnamed_171.y;
					fragment_unnamed_176 = dot(fragment_unnamed_163.yz, fragment_unnamed_163.yz);
					fragment_unnamed_176 = sqrt(fragment_unnamed_176);
					fragment_unnamed_163.x = fragment_unnamed_163.y * _RcpAspect;
					float4 fragment_unnamed_190 = fragment_unnamed_163;
					float2 fragment_unnamed_194 = fragment_unnamed_190.xz + fragment_input_1;
					fragment_unnamed_163.x = fragment_unnamed_194.x;
					fragment_unnamed_163.y = fragment_unnamed_194.y;
					float4 fragment_unnamed_199 = fragment_unnamed_163;
					float2 fragment_unnamed_203 = clamp(fragment_unnamed_199.xy, 0.0f.xx, 1.0f.xx);
					fragment_unnamed_163.x = fragment_unnamed_203.x;
					fragment_unnamed_163.y = fragment_unnamed_203.y;
					float4 fragment_unnamed_208 = fragment_unnamed_163;
					float2 fragment_unnamed_213 = fragment_unnamed_208.xy * _RenderViewportScaleFactor.xx;
					fragment_unnamed_163.x = fragment_unnamed_213.x;
					fragment_unnamed_163.y = fragment_unnamed_213.y;
					fragment_unnamed_163 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_163.xy);
					fragment_unnamed_222 = min(fragment_unnamed_115.w, fragment_unnamed_163.w);
					fragment_unnamed_222 = max(fragment_unnamed_222, 0.0f);
					fragment_unnamed_222 = (-fragment_unnamed_176) + fragment_unnamed_222;
					fragment_unnamed_222 = (_MainTex_TexelSize.y * 2.0f) + fragment_unnamed_222;
					fragment_unnamed_222 /= fragment_unnamed_115.x;
					fragment_unnamed_222 = clamp(fragment_unnamed_222, 0.0f, 1.0f);
					fragment_unnamed_176 = (-fragment_unnamed_176) + (-fragment_unnamed_163.w);
					fragment_unnamed_176 = (_MainTex_TexelSize.y * 2.0f) + fragment_unnamed_176;
					fragment_unnamed_176 /= fragment_unnamed_115.x;
					fragment_unnamed_176 = clamp(fragment_unnamed_176, 0.0f, 1.0f);
					fragment_unnamed_264 = (-fragment_unnamed_163.w) >= _MainTex_TexelSize.y;
					fragment_unnamed_271 = float(fragment_unnamed_264);
					fragment_unnamed_176 *= fragment_unnamed_271;
					fragment_unnamed_138.x = fragment_unnamed_163.xyz.x;
					fragment_unnamed_138.y = fragment_unnamed_163.xyz.y;
					fragment_unnamed_138.z = fragment_unnamed_163.xyz.z;
					fragment_unnamed_141 = (fragment_unnamed_138 * fragment_unnamed_222.xxxx) + fragment_unnamed_141;
					fragment_unnamed_147 = (fragment_unnamed_138 * fragment_unnamed_176.xxxx) + fragment_unnamed_147;
				}
				fragment_unnamed_300 = fragment_unnamed_141.w == 0.0f;
				fragment_unnamed_115.x = float(fragment_unnamed_300);
				fragment_unnamed_115.x += fragment_unnamed_141.w;
				float4 fragment_unnamed_315 = fragment_unnamed_115;
				float3 fragment_unnamed_317 = fragment_unnamed_141.xyz / fragment_unnamed_315.xxx;
				fragment_unnamed_115.x = fragment_unnamed_317.x;
				fragment_unnamed_115.y = fragment_unnamed_317.y;
				fragment_unnamed_115.z = fragment_unnamed_317.z;
				fragment_unnamed_324 = fragment_unnamed_147.w == 0.0f;
				fragment_unnamed_328 = float(fragment_unnamed_324);
				fragment_unnamed_328 += fragment_unnamed_147.w;
				float3 fragment_unnamed_339 = fragment_unnamed_147.xyz / fragment_unnamed_328.xxx;
				fragment_unnamed_138.x = fragment_unnamed_339.x;
				fragment_unnamed_138.y = fragment_unnamed_339.y;
				fragment_unnamed_138.z = fragment_unnamed_339.z;
				fragment_unnamed_328 = fragment_unnamed_147.w * 0.14279966056346893310546875f;
				fragment_unnamed_328 = min(fragment_unnamed_328, 1.0f);
				float4 fragment_unnamed_355 = fragment_unnamed_138;
				float3 fragment_unnamed_357 = (-fragment_unnamed_115.xyz) + fragment_unnamed_355.xyz;
				fragment_unnamed_138.x = fragment_unnamed_357.x;
				fragment_unnamed_138.y = fragment_unnamed_357.y;
				fragment_unnamed_138.z = fragment_unnamed_357.z;
				float3 fragment_unnamed_373 = (fragment_unnamed_328.xxx * fragment_unnamed_138.xyz) + fragment_unnamed_115.xyz;
				fragment_output_0.x = fragment_unnamed_373.x;
				fragment_output_0.y = fragment_unnamed_373.y;
				fragment_output_0.z = fragment_unnamed_373.z;
				fragment_output_0.w = fragment_unnamed_328;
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
			Name "Bokeh Filter (large)"
			ZTest Always
			ZWrite Off
			Cull Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 388550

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
			float _MaxCoC;
			float _RcpAspect;
			float _RenderViewportScaleFactor;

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

			static float4 ImmCB_0[43];
			static float4 fragment_unnamed_218;
			static float4 fragment_unnamed_241;
			static float4 fragment_unnamed_244;
			static float4 fragment_unnamed_250;
			static float4 fragment_unnamed_266;
			static float fragment_unnamed_279;
			static float fragment_unnamed_325;
			static bool fragment_unnamed_367;
			static float fragment_unnamed_374;
			static bool fragment_unnamed_403;
			static bool fragment_unnamed_427;
			static float fragment_unnamed_431;
			static int fragment_unnamed_488;
			static bool fragment_unnamed_489;

			void frag_main()
			{
				ImmCB_0[0] = 0.0f.xxxx;
				ImmCB_0[1] = float4(0.36363637447357177734375f, 0.0f, 0.0f, 0.0f);
				ImmCB_0[2] = float4(0.22672356665134429931640625f, 0.2843023836612701416015625f, 0.0f, 0.0f);
				ImmCB_0[3] = float4(-0.080916710197925567626953125f, 0.35451924800872802734375f, 0.0f, 0.0f);
				ImmCB_0[4] = float4(-0.3276250362396240234375f, 0.157775938510894775390625f, 0.0f, 0.0f);
				ImmCB_0[5] = float4(-0.3276250362396240234375f, -0.1577759087085723876953125f, 0.0f, 0.0f);
				ImmCB_0[6] = float4(-0.080916561186313629150390625f, -0.3545192778110504150390625f, 0.0f, 0.0f);
				ImmCB_0[7] = float4(0.2267235219478607177734375f, -0.284302413463592529296875f, 0.0f, 0.0f);
				ImmCB_0[8] = float4(0.681818187236785888671875f, 0.0f, 0.0f, 0.0f);
				ImmCB_0[9] = float4(0.614296972751617431640625f, 0.295829832553863525390625f, 0.0f, 0.0f);
				ImmCB_0[10] = float4(0.4251066744327545166015625f, 0.533066928386688232421875f, 0.0f, 0.0f);
				ImmCB_0[11] = float4(0.1517188549041748046875f, 0.664723575115203857421875f, 0.0f, 0.0f);
				ImmCB_0[12] = float4(-0.1517188251018524169921875f, 0.664723575115203857421875f, 0.0f, 0.0f);
				ImmCB_0[13] = float4(-0.4251067936420440673828125f, 0.53306686878204345703125f, 0.0f, 0.0f);
				ImmCB_0[14] = float4(-0.614296972751617431640625f, 0.2958298623561859130859375f, 0.0f, 0.0f);
				ImmCB_0[15] = float4(-0.681818187236785888671875f, 0.0f, 0.0f, 0.0f);
				ImmCB_0[16] = float4(-0.614296972751617431640625f, -0.295829832553863525390625f, 0.0f, 0.0f);
				ImmCB_0[17] = float4(-0.4251065552234649658203125f, -0.533067047595977783203125f, 0.0f, 0.0f);
				ImmCB_0[18] = float4(-0.151718556880950927734375f, -0.6647236347198486328125f, 0.0f, 0.0f);
				ImmCB_0[19] = float4(0.15171919763088226318359375f, -0.66472351551055908203125f, 0.0f, 0.0f);
				ImmCB_0[20] = float4(0.4251066148281097412109375f, -0.533067047595977783203125f, 0.0f, 0.0f);
				ImmCB_0[21] = float4(0.614296972751617431640625f, -0.295829832553863525390625f, 0.0f, 0.0f);
				ImmCB_0[22] = float4(1.0f, 0.0f, 0.0f, 0.0f);
				ImmCB_0[23] = float4(0.955572783946990966796875f, 0.2947551906108856201171875f, 0.0f, 0.0f);
				ImmCB_0[24] = float4(0.82623875141143798828125f, 0.563320100307464599609375f, 0.0f, 0.0f);
				ImmCB_0[25] = float4(0.623489797115325927734375f, 0.7818315029144287109375f, 0.0f, 0.0f);
				ImmCB_0[26] = float4(0.3653409779071807861328125f, 0.93087375164031982421875f, 0.0f, 0.0f);
				ImmCB_0[27] = float4(0.074730001389980316162109375f, 0.997203826904296875f, 0.0f, 0.0f);
				ImmCB_0[28] = float4(-0.22252094745635986328125f, 0.9749279022216796875f, 0.0f, 0.0f);
				ImmCB_0[29] = float4(-0.500000059604644775390625f, 0.866025388240814208984375f, 0.0f, 0.0f);
				ImmCB_0[30] = float4(-0.733051955699920654296875f, 0.6801726818084716796875f, 0.0f, 0.0f);
				ImmCB_0[31] = float4(-0.900968849658966064453125f, 0.4338838160037994384765625f, 0.0f, 0.0f);
				ImmCB_0[32] = float4(-0.988830864429473876953125f, 0.14904208481311798095703125f, 0.0f, 0.0f);
				ImmCB_0[33] = float4(-0.9888308048248291015625f, -0.14904248714447021484375f, 0.0f, 0.0f);
				ImmCB_0[34] = float4(-0.900968849658966064453125f, -0.4338837563991546630859375f, 0.0f, 0.0f);
				ImmCB_0[35] = float4(-0.733051836490631103515625f, -0.68017280101776123046875f, 0.0f, 0.0f);
				ImmCB_0[36] = float4(-0.4999999105930328369140625f, -0.866025447845458984375f, 0.0f, 0.0f);
				ImmCB_0[37] = float4(-0.222521007061004638671875f, -0.9749279022216796875f, 0.0f, 0.0f);
				ImmCB_0[38] = float4(0.07473029196262359619140625f, -0.997203767299652099609375f, 0.0f, 0.0f);
				ImmCB_0[39] = float4(0.365341484546661376953125f, -0.930873572826385498046875f, 0.0f, 0.0f);
				ImmCB_0[40] = float4(0.623489677906036376953125f, -0.78183162212371826171875f, 0.0f, 0.0f);
				ImmCB_0[41] = float4(0.826238811016082763671875f, -0.563319981098175048828125f, 0.0f, 0.0f);
				ImmCB_0[42] = float4(0.955572903156280517578125f, -0.2947548329830169677734375f, 0.0f, 0.0f);
				fragment_unnamed_218 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_218.x = _MainTex_TexelSize.y + _MainTex_TexelSize.y;
				fragment_unnamed_241.w = 1.0f;
				fragment_unnamed_244.x = 0.0f;
				fragment_unnamed_244.y = 0.0f;
				fragment_unnamed_244.z = 0.0f;
				fragment_unnamed_244.w = 0.0f;
				fragment_unnamed_250.x = 0.0f;
				fragment_unnamed_250.y = 0.0f;
				fragment_unnamed_250.z = 0.0f;
				fragment_unnamed_250.w = 0.0f;
				for (int fragment_unnamed_256 = 0; fragment_unnamed_256 < 43; fragment_unnamed_256++)
				{
					float2 fragment_unnamed_274 = _MaxCoC.xx * ImmCB_0[fragment_unnamed_256].xy;
					fragment_unnamed_266.y = fragment_unnamed_274.x;
					fragment_unnamed_266.z = fragment_unnamed_274.y;
					fragment_unnamed_279 = dot(fragment_unnamed_266.yz, fragment_unnamed_266.yz);
					fragment_unnamed_279 = sqrt(fragment_unnamed_279);
					fragment_unnamed_266.x = fragment_unnamed_266.y * _RcpAspect;
					float4 fragment_unnamed_293 = fragment_unnamed_266;
					float2 fragment_unnamed_297 = fragment_unnamed_293.xz + fragment_input_1;
					fragment_unnamed_266.x = fragment_unnamed_297.x;
					fragment_unnamed_266.y = fragment_unnamed_297.y;
					float4 fragment_unnamed_302 = fragment_unnamed_266;
					float2 fragment_unnamed_306 = clamp(fragment_unnamed_302.xy, 0.0f.xx, 1.0f.xx);
					fragment_unnamed_266.x = fragment_unnamed_306.x;
					fragment_unnamed_266.y = fragment_unnamed_306.y;
					float4 fragment_unnamed_311 = fragment_unnamed_266;
					float2 fragment_unnamed_316 = fragment_unnamed_311.xy * _RenderViewportScaleFactor.xx;
					fragment_unnamed_266.x = fragment_unnamed_316.x;
					fragment_unnamed_266.y = fragment_unnamed_316.y;
					fragment_unnamed_266 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_266.xy);
					fragment_unnamed_325 = min(fragment_unnamed_218.w, fragment_unnamed_266.w);
					fragment_unnamed_325 = max(fragment_unnamed_325, 0.0f);
					fragment_unnamed_325 = (-fragment_unnamed_279) + fragment_unnamed_325;
					fragment_unnamed_325 = (_MainTex_TexelSize.y * 2.0f) + fragment_unnamed_325;
					fragment_unnamed_325 /= fragment_unnamed_218.x;
					fragment_unnamed_325 = clamp(fragment_unnamed_325, 0.0f, 1.0f);
					fragment_unnamed_279 = (-fragment_unnamed_279) + (-fragment_unnamed_266.w);
					fragment_unnamed_279 = (_MainTex_TexelSize.y * 2.0f) + fragment_unnamed_279;
					fragment_unnamed_279 /= fragment_unnamed_218.x;
					fragment_unnamed_279 = clamp(fragment_unnamed_279, 0.0f, 1.0f);
					fragment_unnamed_367 = (-fragment_unnamed_266.w) >= _MainTex_TexelSize.y;
					fragment_unnamed_374 = float(fragment_unnamed_367);
					fragment_unnamed_279 *= fragment_unnamed_374;
					fragment_unnamed_241.x = fragment_unnamed_266.xyz.x;
					fragment_unnamed_241.y = fragment_unnamed_266.xyz.y;
					fragment_unnamed_241.z = fragment_unnamed_266.xyz.z;
					fragment_unnamed_244 = (fragment_unnamed_241 * fragment_unnamed_325.xxxx) + fragment_unnamed_244;
					fragment_unnamed_250 = (fragment_unnamed_241 * fragment_unnamed_279.xxxx) + fragment_unnamed_250;
				}
				fragment_unnamed_403 = fragment_unnamed_244.w == 0.0f;
				fragment_unnamed_218.x = float(fragment_unnamed_403);
				fragment_unnamed_218.x += fragment_unnamed_244.w;
				float4 fragment_unnamed_418 = fragment_unnamed_218;
				float3 fragment_unnamed_420 = fragment_unnamed_244.xyz / fragment_unnamed_418.xxx;
				fragment_unnamed_218.x = fragment_unnamed_420.x;
				fragment_unnamed_218.y = fragment_unnamed_420.y;
				fragment_unnamed_218.z = fragment_unnamed_420.z;
				fragment_unnamed_427 = fragment_unnamed_250.w == 0.0f;
				fragment_unnamed_431 = float(fragment_unnamed_427);
				fragment_unnamed_431 += fragment_unnamed_250.w;
				float3 fragment_unnamed_442 = fragment_unnamed_250.xyz / fragment_unnamed_431.xxx;
				fragment_unnamed_241.x = fragment_unnamed_442.x;
				fragment_unnamed_241.y = fragment_unnamed_442.y;
				fragment_unnamed_241.z = fragment_unnamed_442.z;
				fragment_unnamed_431 = fragment_unnamed_250.w * 0.073060296475887298583984375f;
				fragment_unnamed_431 = min(fragment_unnamed_431, 1.0f);
				float4 fragment_unnamed_458 = fragment_unnamed_241;
				float3 fragment_unnamed_460 = (-fragment_unnamed_218.xyz) + fragment_unnamed_458.xyz;
				fragment_unnamed_241.x = fragment_unnamed_460.x;
				fragment_unnamed_241.y = fragment_unnamed_460.y;
				fragment_unnamed_241.z = fragment_unnamed_460.z;
				float3 fragment_unnamed_476 = (fragment_unnamed_431.xxx * fragment_unnamed_241.xyz) + fragment_unnamed_218.xyz;
				fragment_output_0.x = fragment_unnamed_476.x;
				fragment_output_0.y = fragment_unnamed_476.y;
				fragment_output_0.z = fragment_unnamed_476.z;
				fragment_output_0.w = fragment_unnamed_431;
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
			Name "Bokeh Filter (very large)"
			ZTest Always
			ZWrite Off
			Cull Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 398543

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
			float _MaxCoC;
			float _RcpAspect;
			float _RenderViewportScaleFactor;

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

			static float4 ImmCB_0[71];
			static float4 fragment_unnamed_339;
			static float4 fragment_unnamed_362;
			static float4 fragment_unnamed_365;
			static float4 fragment_unnamed_371;
			static float4 fragment_unnamed_387;
			static float fragment_unnamed_400;
			static float fragment_unnamed_446;
			static bool fragment_unnamed_488;
			static float fragment_unnamed_495;
			static bool fragment_unnamed_524;
			static bool fragment_unnamed_548;
			static float fragment_unnamed_552;
			static int fragment_unnamed_609;
			static bool fragment_unnamed_610;

			void frag_main()
			{
				ImmCB_0[0] = 0.0f.xxxx;
				ImmCB_0[1] = float4(0.27586209774017333984375f, 0.0f, 0.0f, 0.0f);
				ImmCB_0[2] = float4(0.17199720442295074462890625f, 0.215677678585052490234375f, 0.0f, 0.0f);
				ImmCB_0[3] = float4(-0.061385095119476318359375f, 0.2689456641674041748046875f, 0.0f, 0.0f);
				ImmCB_0[4] = float4(-0.24854315817356109619140625f, 0.11969210207462310791015625f, 0.0f, 0.0f);
				ImmCB_0[5] = float4(-0.24854315817356109619140625f, -0.119692079722881317138671875f, 0.0f, 0.0f);
				ImmCB_0[6] = float4(-0.061384983360767364501953125f, -0.2689456939697265625f, 0.0f, 0.0f);
				ImmCB_0[7] = float4(0.17199717462062835693359375f, -0.2156777083873748779296875f, 0.0f, 0.0f);
				ImmCB_0[8] = float4(0.51724135875701904296875f, 0.0f, 0.0f, 0.0f);
				ImmCB_0[9] = float4(0.4660183489322662353515625f, 0.22442261874675750732421875f, 0.0f, 0.0f);
				ImmCB_0[10] = float4(0.3224947154521942138671875f, 0.404395580291748046875f, 0.0f, 0.0f);
				ImmCB_0[11] = float4(0.115097053349018096923828125f, 0.50427305698394775390625f, 0.0f, 0.0f);
				ImmCB_0[12] = float4(-0.115097038447856903076171875f, 0.50427305698394775390625f, 0.0f, 0.0f);
				ImmCB_0[13] = float4(-0.322494804859161376953125f, 0.404395520687103271484375f, 0.0f, 0.0f);
				ImmCB_0[14] = float4(-0.4660183489322662353515625f, 0.22442264854907989501953125f, 0.0f, 0.0f);
				ImmCB_0[15] = float4(-0.51724135875701904296875f, 0.0f, 0.0f, 0.0f);
				ImmCB_0[16] = float4(-0.4660183489322662353515625f, -0.22442261874675750732421875f, 0.0f, 0.0f);
				ImmCB_0[17] = float4(-0.32249462604522705078125f, -0.404395639896392822265625f, 0.0f, 0.0f);
				ImmCB_0[18] = float4(-0.115096829831600189208984375f, -0.504273116588592529296875f, 0.0f, 0.0f);
				ImmCB_0[19] = float4(0.115097321569919586181640625f, -0.504272997379302978515625f, 0.0f, 0.0f);
				ImmCB_0[20] = float4(0.3224946558475494384765625f, -0.404395639896392822265625f, 0.0f, 0.0f);
				ImmCB_0[21] = float4(0.4660183489322662353515625f, -0.22442261874675750732421875f, 0.0f, 0.0f);
				ImmCB_0[22] = float4(0.758620679378509521484375f, 0.0f, 0.0f, 0.0f);
				ImmCB_0[23] = float4(0.72491729259490966796875f, 0.22360737621784210205078125f, 0.0f, 0.0f);
				ImmCB_0[24] = float4(0.626801788806915283203125f, 0.427346289157867431640625f, 0.0f, 0.0f);
				ImmCB_0[25] = float4(0.472992241382598876953125f, 0.59311354160308837890625f, 0.0f, 0.0f);
				ImmCB_0[26] = float4(0.277155220508575439453125f, 0.706180095672607421875f, 0.0f, 0.0f);
				ImmCB_0[27] = float4(0.0566917248070240020751953125f, 0.756499469280242919921875f, 0.0f, 0.0f);
				ImmCB_0[28] = float4(-0.168808996677398681640625f, 0.739600479602813720703125f, 0.0f, 0.0f);
				ImmCB_0[29] = float4(-0.3793103992938995361328125f, 0.656984746456146240234375f, 0.0f, 0.0f);
				ImmCB_0[30] = float4(-0.55610835552215576171875f, 0.515993058681488037109375f, 0.0f, 0.0f);
				ImmCB_0[31] = float4(-0.68349361419677734375f, 0.329153239727020263671875f, 0.0f, 0.0f);
				ImmCB_0[32] = float4(-0.750147521495819091796875f, 0.1130664050579071044921875f, 0.0f, 0.0f);
				ImmCB_0[33] = float4(-0.750147521495819091796875f, -0.113066710531711578369140625f, 0.0f, 0.0f);
				ImmCB_0[34] = float4(-0.68349361419677734375f, -0.32915318012237548828125f, 0.0f, 0.0f);
				ImmCB_0[35] = float4(-0.556108295917510986328125f, -0.515993177890777587890625f, 0.0f, 0.0f);
				ImmCB_0[36] = float4(-0.3793102800846099853515625f, -0.656984806060791015625f, 0.0f, 0.0f);
				ImmCB_0[37] = float4(-0.16880904138088226318359375f, -0.739600479602813720703125f, 0.0f, 0.0f);
				ImmCB_0[38] = float4(0.056691944599151611328125f, -0.75649940967559814453125f, 0.0f, 0.0f);
				ImmCB_0[39] = float4(0.2771556079387664794921875f, -0.706179916858673095703125f, 0.0f, 0.0f);
				ImmCB_0[40] = float4(0.4729921519756317138671875f, -0.5931136608123779296875f, 0.0f, 0.0f);
				ImmCB_0[41] = float4(0.62680184841156005859375f, -0.4273461997509002685546875f, 0.0f, 0.0f);
				ImmCB_0[42] = float4(0.724917352199554443359375f, -0.22360710799694061279296875f, 0.0f, 0.0f);
				ImmCB_0[43] = float4(1.0f, 0.0f, 0.0f, 0.0f);
				ImmCB_0[44] = float4(0.9749279022216796875f, 0.22252093255519866943359375f, 0.0f, 0.0f);
				ImmCB_0[45] = float4(0.900968849658966064453125f, 0.4338837563991546630859375f, 0.0f, 0.0f);
				ImmCB_0[46] = float4(0.7818315029144287109375f, 0.623489797115325927734375f, 0.0f, 0.0f);
				ImmCB_0[47] = float4(0.623489797115325927734375f, 0.7818315029144287109375f, 0.0f, 0.0f);
				ImmCB_0[48] = float4(0.4338836371898651123046875f, 0.90096890926361083984375f, 0.0f, 0.0f);
				ImmCB_0[49] = float4(0.2225209772586822509765625f, 0.9749279022216796875f, 0.0f, 0.0f);
				ImmCB_0[50] = float4(0.0f, 1.0f, 0.0f, 0.0f);
				ImmCB_0[51] = float4(-0.22252094745635986328125f, 0.9749279022216796875f, 0.0f, 0.0f);
				ImmCB_0[52] = float4(-0.433883845806121826171875f, 0.900968849658966064453125f, 0.0f, 0.0f);
				ImmCB_0[53] = float4(-0.62348997592926025390625f, 0.78183138370513916015625f, 0.0f, 0.0f);
				ImmCB_0[54] = float4(-0.781831681728363037109375f, 0.623489558696746826171875f, 0.0f, 0.0f);
				ImmCB_0[55] = float4(-0.900968849658966064453125f, 0.4338838160037994384765625f, 0.0f, 0.0f);
				ImmCB_0[56] = float4(-0.9749279022216796875f, 0.22252093255519866943359375f, 0.0f, 0.0f);
				ImmCB_0[57] = float4(-1.0f, 0.0f, 0.0f, 0.0f);
				ImmCB_0[58] = float4(-0.9749279022216796875f, -0.22252087295055389404296875f, 0.0f, 0.0f);
				ImmCB_0[59] = float4(-0.900968849658966064453125f, -0.4338837563991546630859375f, 0.0f, 0.0f);
				ImmCB_0[60] = float4(-0.78183138370513916015625f, -0.623489916324615478515625f, 0.0f, 0.0f);
				ImmCB_0[61] = float4(-0.6234896183013916015625f, -0.78183162212371826171875f, 0.0f, 0.0f);
				ImmCB_0[62] = float4(-0.4338834583759307861328125f, -0.900969028472900390625f, 0.0f, 0.0f);
				ImmCB_0[63] = float4(-0.22252054512500762939453125f, -0.97492802143096923828125f, 0.0f, 0.0f);
				ImmCB_0[64] = float4(0.0f, -1.0f, 0.0f, 0.0f);
				ImmCB_0[65] = float4(0.22252149879932403564453125f, -0.97492778301239013671875f, 0.0f, 0.0f);
				ImmCB_0[66] = float4(0.433883488178253173828125f, -0.900968968868255615234375f, 0.0f, 0.0f);
				ImmCB_0[67] = float4(0.623489677906036376953125f, -0.78183162212371826171875f, 0.0f, 0.0f);
				ImmCB_0[68] = float4(0.781831443309783935546875f, -0.623489856719970703125f, 0.0f, 0.0f);
				ImmCB_0[69] = float4(0.900968849658966064453125f, -0.4338837563991546630859375f, 0.0f, 0.0f);
				ImmCB_0[70] = float4(0.9749279022216796875f, -0.2225208580493927001953125f, 0.0f, 0.0f);
				fragment_unnamed_339 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_339.x = _MainTex_TexelSize.y + _MainTex_TexelSize.y;
				fragment_unnamed_362.w = 1.0f;
				fragment_unnamed_365.x = 0.0f;
				fragment_unnamed_365.y = 0.0f;
				fragment_unnamed_365.z = 0.0f;
				fragment_unnamed_365.w = 0.0f;
				fragment_unnamed_371.x = 0.0f;
				fragment_unnamed_371.y = 0.0f;
				fragment_unnamed_371.z = 0.0f;
				fragment_unnamed_371.w = 0.0f;
				for (int fragment_unnamed_377 = 0; fragment_unnamed_377 < 71; fragment_unnamed_377++)
				{
					float2 fragment_unnamed_395 = _MaxCoC.xx * ImmCB_0[fragment_unnamed_377].xy;
					fragment_unnamed_387.y = fragment_unnamed_395.x;
					fragment_unnamed_387.z = fragment_unnamed_395.y;
					fragment_unnamed_400 = dot(fragment_unnamed_387.yz, fragment_unnamed_387.yz);
					fragment_unnamed_400 = sqrt(fragment_unnamed_400);
					fragment_unnamed_387.x = fragment_unnamed_387.y * _RcpAspect;
					float4 fragment_unnamed_414 = fragment_unnamed_387;
					float2 fragment_unnamed_418 = fragment_unnamed_414.xz + fragment_input_1;
					fragment_unnamed_387.x = fragment_unnamed_418.x;
					fragment_unnamed_387.y = fragment_unnamed_418.y;
					float4 fragment_unnamed_423 = fragment_unnamed_387;
					float2 fragment_unnamed_427 = clamp(fragment_unnamed_423.xy, 0.0f.xx, 1.0f.xx);
					fragment_unnamed_387.x = fragment_unnamed_427.x;
					fragment_unnamed_387.y = fragment_unnamed_427.y;
					float4 fragment_unnamed_432 = fragment_unnamed_387;
					float2 fragment_unnamed_437 = fragment_unnamed_432.xy * _RenderViewportScaleFactor.xx;
					fragment_unnamed_387.x = fragment_unnamed_437.x;
					fragment_unnamed_387.y = fragment_unnamed_437.y;
					fragment_unnamed_387 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_387.xy);
					fragment_unnamed_446 = min(fragment_unnamed_339.w, fragment_unnamed_387.w);
					fragment_unnamed_446 = max(fragment_unnamed_446, 0.0f);
					fragment_unnamed_446 = (-fragment_unnamed_400) + fragment_unnamed_446;
					fragment_unnamed_446 = (_MainTex_TexelSize.y * 2.0f) + fragment_unnamed_446;
					fragment_unnamed_446 /= fragment_unnamed_339.x;
					fragment_unnamed_446 = clamp(fragment_unnamed_446, 0.0f, 1.0f);
					fragment_unnamed_400 = (-fragment_unnamed_400) + (-fragment_unnamed_387.w);
					fragment_unnamed_400 = (_MainTex_TexelSize.y * 2.0f) + fragment_unnamed_400;
					fragment_unnamed_400 /= fragment_unnamed_339.x;
					fragment_unnamed_400 = clamp(fragment_unnamed_400, 0.0f, 1.0f);
					fragment_unnamed_488 = (-fragment_unnamed_387.w) >= _MainTex_TexelSize.y;
					fragment_unnamed_495 = float(fragment_unnamed_488);
					fragment_unnamed_400 *= fragment_unnamed_495;
					fragment_unnamed_362.x = fragment_unnamed_387.xyz.x;
					fragment_unnamed_362.y = fragment_unnamed_387.xyz.y;
					fragment_unnamed_362.z = fragment_unnamed_387.xyz.z;
					fragment_unnamed_365 = (fragment_unnamed_362 * fragment_unnamed_446.xxxx) + fragment_unnamed_365;
					fragment_unnamed_371 = (fragment_unnamed_362 * fragment_unnamed_400.xxxx) + fragment_unnamed_371;
				}
				fragment_unnamed_524 = fragment_unnamed_365.w == 0.0f;
				fragment_unnamed_339.x = float(fragment_unnamed_524);
				fragment_unnamed_339.x += fragment_unnamed_365.w;
				float4 fragment_unnamed_539 = fragment_unnamed_339;
				float3 fragment_unnamed_541 = fragment_unnamed_365.xyz / fragment_unnamed_539.xxx;
				fragment_unnamed_339.x = fragment_unnamed_541.x;
				fragment_unnamed_339.y = fragment_unnamed_541.y;
				fragment_unnamed_339.z = fragment_unnamed_541.z;
				fragment_unnamed_548 = fragment_unnamed_371.w == 0.0f;
				fragment_unnamed_552 = float(fragment_unnamed_548);
				fragment_unnamed_552 += fragment_unnamed_371.w;
				float3 fragment_unnamed_563 = fragment_unnamed_371.xyz / fragment_unnamed_552.xxx;
				fragment_unnamed_362.x = fragment_unnamed_563.x;
				fragment_unnamed_362.y = fragment_unnamed_563.y;
				fragment_unnamed_362.z = fragment_unnamed_563.z;
				fragment_unnamed_552 = fragment_unnamed_371.w * 0.044247783720493316650390625f;
				fragment_unnamed_552 = min(fragment_unnamed_552, 1.0f);
				float4 fragment_unnamed_579 = fragment_unnamed_362;
				float3 fragment_unnamed_581 = (-fragment_unnamed_339.xyz) + fragment_unnamed_579.xyz;
				fragment_unnamed_362.x = fragment_unnamed_581.x;
				fragment_unnamed_362.y = fragment_unnamed_581.y;
				fragment_unnamed_362.z = fragment_unnamed_581.z;
				float3 fragment_unnamed_597 = (fragment_unnamed_552.xxx * fragment_unnamed_362.xyz) + fragment_unnamed_339.xyz;
				fragment_output_0.x = fragment_unnamed_597.x;
				fragment_output_0.y = fragment_unnamed_597.y;
				fragment_output_0.z = fragment_unnamed_597.z;
				fragment_output_0.w = fragment_unnamed_552;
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
			Name "Postfilter"
			ZTest Always
			ZWrite Off
			Cull Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 468055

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
			static float4 fragment_unnamed_37;
			static float4 fragment_unnamed_68;

			void frag_main()
			{
				fragment_unnamed_9 = ((-_MainTex_TexelSize.xyxy) * float4(0.5f, 0.5f, -0.5f, 0.5f)) + fragment_input_0.xyxy;
				fragment_unnamed_9 = clamp(fragment_unnamed_9, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_9 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_37 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.xy);
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.zw);
				fragment_unnamed_9 += fragment_unnamed_37;
				fragment_unnamed_37 = (_MainTex_TexelSize.xyxy * float4(-0.5f, 0.5f, 0.5f, 0.5f)) + fragment_input_0.xyxy;
				fragment_unnamed_37 = clamp(fragment_unnamed_37, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_37 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_68 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_37.xy);
				fragment_unnamed_37 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_37.zw);
				fragment_unnamed_9 += fragment_unnamed_68;
				fragment_unnamed_9 = fragment_unnamed_37 + fragment_unnamed_9;
				fragment_output_0 = fragment_unnamed_9 * 0.25f.xxxx;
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
			Name "Combine"
			ZTest Always
			ZWrite Off
			Cull Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 566352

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
			float _MaxCoC;

			Texture2D<float4> _CoCTex;
			SamplerState sampler_CoCTex;
			Texture2D<float4> _DepthOfFieldTex;
			SamplerState sampler_DepthOfFieldTex;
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
			static float fragment_unnamed_34;
			static float fragment_unnamed_78;
			static float4 fragment_unnamed_83;
			static float4 fragment_unnamed_117;

			void frag_main()
			{
				fragment_unnamed_9 = _CoCTex.Sample(sampler_CoCTex, fragment_input_0);
				fragment_unnamed_9.x += (-0.5f);
				fragment_unnamed_9.x += fragment_unnamed_9.x;
				fragment_unnamed_34 = _MainTex_TexelSize.y + _MainTex_TexelSize.y;
				fragment_unnamed_9.x = (fragment_unnamed_9.x * _MaxCoC) + (-fragment_unnamed_34);
				fragment_unnamed_34 = 1.0f / fragment_unnamed_34;
				fragment_unnamed_9.x = fragment_unnamed_34 * fragment_unnamed_9.x;
				fragment_unnamed_9.x = clamp(fragment_unnamed_9.x, 0.0f, 1.0f);
				fragment_unnamed_34 = (fragment_unnamed_9.x * (-2.0f)) + 3.0f;
				fragment_unnamed_9.x *= fragment_unnamed_9.x;
				fragment_unnamed_78 = fragment_unnamed_9.x * fragment_unnamed_34;
				fragment_unnamed_83 = _DepthOfFieldTex.Sample(sampler_DepthOfFieldTex, fragment_input_0);
				fragment_unnamed_9.x = (fragment_unnamed_34 * fragment_unnamed_9.x) + fragment_unnamed_83.w;
				fragment_unnamed_9.x = ((-fragment_unnamed_78) * fragment_unnamed_83.w) + fragment_unnamed_9.x;
				fragment_unnamed_34 = max(fragment_unnamed_83.y, fragment_unnamed_83.x);
				fragment_unnamed_83.w = max(fragment_unnamed_83.z, fragment_unnamed_34);
				fragment_unnamed_117 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_83 += (-fragment_unnamed_117);
				fragment_output_0 = (fragment_unnamed_9.xxxx * fragment_unnamed_83) + fragment_unnamed_117;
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
			Name "Debug Overlay"
			ZTest Always
			ZWrite Off
			Cull Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 592355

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


			float4 _ZBufferParams;
			float _Distance;
			float _LensCoeff;

			Texture2D<float4> _CameraDepthTexture;
			SamplerState sampler_CameraDepthTexture;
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
			static float fragment_unnamed_42;
			static float4 fragment_unnamed_89;
			static float fragment_unnamed_121;
			static float3 fragment_unnamed_210;
			static bool3 fragment_unnamed_219;

			void frag_main()
			{
				fragment_unnamed_9 = _CameraDepthTexture.Sample(sampler_CameraDepthTexture, fragment_input_0);
				fragment_unnamed_9.x = (_ZBufferParams.z * fragment_unnamed_9.x) + _ZBufferParams.w;
				fragment_unnamed_9.x = 1.0f / fragment_unnamed_9.x;
				fragment_unnamed_42 = fragment_unnamed_9.x + (-_Distance);
				fragment_unnamed_42 *= _LensCoeff;
				fragment_unnamed_9.x = fragment_unnamed_42 / fragment_unnamed_9.x;
				fragment_unnamed_9.x *= 80.0f;
				fragment_unnamed_42 = fragment_unnamed_9.x;
				fragment_unnamed_42 = clamp(fragment_unnamed_42, 0.0f, 1.0f);
				fragment_unnamed_9.x = -fragment_unnamed_9.x;
				fragment_unnamed_9.x = clamp(fragment_unnamed_9.x, 0.0f, 1.0f);
				float4 fragment_unnamed_77 = fragment_unnamed_9;
				float3 fragment_unnamed_82 = (fragment_unnamed_77.xxx * float3(0.0f, 1.0f, 1.0f)) + float3(1.0f, 0.0f, 0.0f);
				fragment_unnamed_9.x = fragment_unnamed_82.x;
				fragment_unnamed_9.z = fragment_unnamed_82.y;
				fragment_unnamed_9.w = fragment_unnamed_82.z;
				float3 fragment_unnamed_95 = (-fragment_unnamed_9.xww) + 0.4000000059604644775390625f.xxx;
				fragment_unnamed_89.x = fragment_unnamed_95.x;
				fragment_unnamed_89.y = fragment_unnamed_95.y;
				fragment_unnamed_89.z = fragment_unnamed_95.z;
				float4 fragment_unnamed_108 = fragment_unnamed_9;
				float3 fragment_unnamed_110 = (fragment_unnamed_42.xxx * fragment_unnamed_89.xyz) + fragment_unnamed_108.xzw;
				fragment_unnamed_9.x = fragment_unnamed_110.x;
				fragment_unnamed_9.y = fragment_unnamed_110.y;
				fragment_unnamed_9.z = fragment_unnamed_110.z;
				fragment_unnamed_89 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_121 = dot(fragment_unnamed_89.xyz, float3(0.21267290413379669189453125f, 0.715152204036712646484375f, 0.072175003588199615478515625f));
				fragment_unnamed_121 += 0.5f;
				float3 fragment_unnamed_139 = (fragment_unnamed_9.xzz * fragment_unnamed_121.xxx) + 0.054999999701976776123046875f.xxx;
				fragment_unnamed_89.x = fragment_unnamed_139.x;
				fragment_unnamed_89.y = fragment_unnamed_139.y;
				fragment_unnamed_89.z = fragment_unnamed_139.z;
				float4 fragment_unnamed_148 = fragment_unnamed_9;
				float3 fragment_unnamed_150 = fragment_unnamed_121.xxx * fragment_unnamed_148.xyz;
				fragment_unnamed_9.x = fragment_unnamed_150.x;
				fragment_unnamed_9.y = fragment_unnamed_150.y;
				fragment_unnamed_9.z = fragment_unnamed_150.z;
				float4 fragment_unnamed_157 = fragment_unnamed_89;
				float3 fragment_unnamed_161 = fragment_unnamed_157.xyz * 0.947867333889007568359375f.xxx;
				fragment_unnamed_89.x = fragment_unnamed_161.x;
				fragment_unnamed_89.y = fragment_unnamed_161.y;
				fragment_unnamed_89.z = fragment_unnamed_161.z;
				float4 fragment_unnamed_168 = fragment_unnamed_89;
				float3 fragment_unnamed_173 = max(abs(fragment_unnamed_168.xyz), 1.1920928955078125e-07f.xxx);
				fragment_unnamed_89.x = fragment_unnamed_173.x;
				fragment_unnamed_89.y = fragment_unnamed_173.y;
				fragment_unnamed_89.z = fragment_unnamed_173.z;
				float4 fragment_unnamed_180 = fragment_unnamed_89;
				float3 fragment_unnamed_182 = log2(fragment_unnamed_180.xyz);
				fragment_unnamed_89.x = fragment_unnamed_182.x;
				fragment_unnamed_89.y = fragment_unnamed_182.y;
				fragment_unnamed_89.z = fragment_unnamed_182.z;
				float4 fragment_unnamed_189 = fragment_unnamed_89;
				float3 fragment_unnamed_193 = fragment_unnamed_189.xyz * 2.400000095367431640625f.xxx;
				fragment_unnamed_89.x = fragment_unnamed_193.x;
				fragment_unnamed_89.y = fragment_unnamed_193.y;
				fragment_unnamed_89.z = fragment_unnamed_193.z;
				float4 fragment_unnamed_200 = fragment_unnamed_89;
				float3 fragment_unnamed_202 = exp2(fragment_unnamed_200.xyz);
				fragment_unnamed_89.x = fragment_unnamed_202.x;
				fragment_unnamed_89.y = fragment_unnamed_202.y;
				fragment_unnamed_89.z = fragment_unnamed_202.z;
				fragment_unnamed_210 = fragment_unnamed_9.xzz * 0.077399380505084991455078125f.xxx;
				fragment_unnamed_219 = bool4(float4(0.040449999272823333740234375f, 0.040449999272823333740234375f, 0.040449999272823333740234375f, 0.0f).x >= fragment_unnamed_9.xyzx.x, float4(0.040449999272823333740234375f, 0.040449999272823333740234375f, 0.040449999272823333740234375f, 0.0f).y >= fragment_unnamed_9.xyzx.y, float4(0.040449999272823333740234375f, 0.040449999272823333740234375f, 0.040449999272823333740234375f, 0.0f).z >= fragment_unnamed_9.xyzx.z, float4(0.040449999272823333740234375f, 0.040449999272823333740234375f, 0.040449999272823333740234375f, 0.0f).w >= fragment_unnamed_9.xyzx.w).xyz;
				float fragment_unnamed_233;
				if (fragment_unnamed_219.x)
				{
					fragment_unnamed_233 = fragment_unnamed_210.x;
				}
				else
				{
					fragment_unnamed_233 = fragment_unnamed_89.x;
				}
				fragment_output_0.x = fragment_unnamed_233;
				float fragment_unnamed_246;
				if (fragment_unnamed_219.y)
				{
					fragment_unnamed_246 = fragment_unnamed_210.y;
				}
				else
				{
					fragment_unnamed_246 = fragment_unnamed_89.y;
				}
				fragment_output_0.y = fragment_unnamed_246;
				float fragment_unnamed_258;
				if (fragment_unnamed_219.z)
				{
					fragment_unnamed_258 = fragment_unnamed_210.z;
				}
				else
				{
					fragment_unnamed_258 = fragment_unnamed_89.z;
				}
				fragment_output_0.z = fragment_unnamed_258;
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
	SubShader
	{
		Pass
		{
			Name "CoC Calculation"
			ZTest Always
			ZWrite Off
			Cull Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 679650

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


			float4 _ZBufferParams;
			float _Distance;
			float _LensCoeff;
			float _RcpMaxCoC;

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

			static float4 fragment_unnamed_9;
			static float fragment_unnamed_42;

			void frag_main()
			{
				fragment_unnamed_9 = _CameraDepthTexture.Sample(sampler_CameraDepthTexture, fragment_input_0);
				fragment_unnamed_9.x = (_ZBufferParams.z * fragment_unnamed_9.x) + _ZBufferParams.w;
				fragment_unnamed_9.x = 1.0f / fragment_unnamed_9.x;
				fragment_unnamed_42 = fragment_unnamed_9.x + (-_Distance);
				fragment_unnamed_9.x = max(fragment_unnamed_9.x, 9.9999997473787516355514526367188e-05f);
				fragment_unnamed_42 *= _LensCoeff;
				fragment_unnamed_9.x = fragment_unnamed_42 / fragment_unnamed_9.x;
				fragment_unnamed_9.x *= 0.5f;
				fragment_unnamed_9.x = (fragment_unnamed_9.x * _RcpMaxCoC) + 0.5f;
				fragment_output_0 = fragment_unnamed_9.xxxx;
				fragment_output_0 = clamp(fragment_output_0, 0.0f.xxxx, 1.0f.xxxx);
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
			Name "CoC Temporal Filter"
			ZTest Always
			ZWrite Off
			Cull Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 744919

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
			float3 _TaaParams;

			Texture2D<float4> _CoCTex;
			SamplerState sampler_CoCTex;
			Texture2D<float4> _CameraMotionVectorsTexture;
			SamplerState sampler_CameraMotionVectorsTexture;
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

			static float3 fragment_unnamed_9;
			static float4 fragment_unnamed_29;
			static float4 fragment_unnamed_52;
			static float2 fragment_unnamed_66;
			static float4 fragment_unnamed_82;
			static bool fragment_unnamed_88;
			static float4 fragment_unnamed_94;
			static bool fragment_unnamed_120;
			static float fragment_unnamed_232;

			void frag_main()
			{
				float2 fragment_unnamed_19 = _MainTex_TexelSize.yy * float2(-0.0f, -1.0f);
				fragment_unnamed_9.x = fragment_unnamed_19.x;
				fragment_unnamed_9.y = fragment_unnamed_19.y;
				fragment_unnamed_29 = ((-_MainTex_TexelSize.xyyy) * float4(1.0f, 0.0f, 0.0f, 1.0f)) + fragment_input_0.xyxy;
				fragment_unnamed_29 = clamp(fragment_unnamed_29, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_29 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_52 = _CoCTex.Sample(sampler_CoCTex, fragment_unnamed_29.xy);
				fragment_unnamed_29 = _CoCTex.Sample(sampler_CoCTex, fragment_unnamed_29.zw);
				fragment_unnamed_66 = fragment_input_0 + (-_TaaParams.xy);
				fragment_unnamed_66 = clamp(fragment_unnamed_66, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_66 *= _RenderViewportScaleFactor.xx;
				fragment_unnamed_82 = _CoCTex.Sample(sampler_CoCTex, fragment_unnamed_66);
				fragment_unnamed_88 = fragment_unnamed_52.x < fragment_unnamed_82.x;
				float fragment_unnamed_97;
				if (fragment_unnamed_88)
				{
					fragment_unnamed_97 = fragment_unnamed_52.x;
				}
				else
				{
					fragment_unnamed_97 = fragment_unnamed_82.x;
				}
				fragment_unnamed_94.z = fragment_unnamed_97;
				fragment_unnamed_66.x = max(fragment_unnamed_52.x, fragment_unnamed_82.x);
				fragment_unnamed_66.x = max(fragment_unnamed_29.x, fragment_unnamed_66.x);
				fragment_unnamed_120 = fragment_unnamed_29.x < fragment_unnamed_94.z;
				fragment_unnamed_9.z = fragment_unnamed_29.x;
				float2 fragment_unnamed_132 = _MainTex_TexelSize.xy * float2(1.0f, 0.0f);
				fragment_unnamed_29.x = fragment_unnamed_132.x;
				fragment_unnamed_29.w = fragment_unnamed_132.y;
				float2 fragment_unnamed_140 = -fragment_unnamed_29.xw;
				fragment_unnamed_52.x = fragment_unnamed_140.x;
				fragment_unnamed_52.y = fragment_unnamed_140.y;
				float2 fragment_unnamed_147;
				if (fragment_unnamed_88)
				{
					fragment_unnamed_147 = fragment_unnamed_52.xy;
				}
				else
				{
					fragment_unnamed_147 = 0.0f.xx;
				}
				fragment_unnamed_94.x = fragment_unnamed_147.x;
				fragment_unnamed_94.y = fragment_unnamed_147.y;
				float3 fragment_unnamed_161;
				if (fragment_unnamed_120)
				{
					fragment_unnamed_161 = fragment_unnamed_9;
				}
				else
				{
					fragment_unnamed_161 = fragment_unnamed_94.xyz;
				}
				fragment_unnamed_9 = fragment_unnamed_161;
				fragment_unnamed_52 = (_MainTex_TexelSize.yyxy * float4(0.0f, 1.0f, 1.0f, 0.0f)) + fragment_input_0.xyxy;
				fragment_unnamed_52 = clamp(fragment_unnamed_52, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_52 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_94 = _CoCTex.Sample(sampler_CoCTex, fragment_unnamed_52.xy).yzxw;
				fragment_unnamed_52 = _CoCTex.Sample(sampler_CoCTex, fragment_unnamed_52.zw);
				fragment_unnamed_88 = fragment_unnamed_94.z < fragment_unnamed_9.z;
				float2 fragment_unnamed_201 = _MainTex_TexelSize.yy * float2(0.0f, 1.0f);
				fragment_unnamed_94.x = fragment_unnamed_201.x;
				fragment_unnamed_94.y = fragment_unnamed_201.y;
				fragment_unnamed_66.x = max(fragment_unnamed_66.x, fragment_unnamed_94.z);
				fragment_unnamed_66.x = max(fragment_unnamed_52.x, fragment_unnamed_66.x);
				float3 fragment_unnamed_219;
				if (fragment_unnamed_88)
				{
					fragment_unnamed_219 = fragment_unnamed_94.xyz;
				}
				else
				{
					fragment_unnamed_219 = fragment_unnamed_9;
				}
				fragment_unnamed_9 = fragment_unnamed_219;
				fragment_unnamed_88 = fragment_unnamed_52.x < fragment_unnamed_9.z;
				fragment_unnamed_232 = min(fragment_unnamed_52.x, fragment_unnamed_9.z);
				float2 fragment_unnamed_239;
				if (fragment_unnamed_88)
				{
					fragment_unnamed_239 = fragment_unnamed_29.xw;
				}
				else
				{
					fragment_unnamed_239 = fragment_unnamed_9.xy;
				}
				fragment_unnamed_9.x = fragment_unnamed_239.x;
				fragment_unnamed_9.y = fragment_unnamed_239.y;
				float3 fragment_unnamed_252 = fragment_unnamed_9;
				float2 fragment_unnamed_255 = fragment_unnamed_252.xy + fragment_input_0;
				fragment_unnamed_9.x = fragment_unnamed_255.x;
				fragment_unnamed_9.y = fragment_unnamed_255.y;
				float3 fragment_unnamed_260 = fragment_unnamed_9;
				float2 fragment_unnamed_264 = clamp(fragment_unnamed_260.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_9.x = fragment_unnamed_264.x;
				fragment_unnamed_9.y = fragment_unnamed_264.y;
				float3 fragment_unnamed_269 = fragment_unnamed_9;
				float2 fragment_unnamed_273 = fragment_unnamed_269.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_9.x = fragment_unnamed_273.x;
				fragment_unnamed_9.y = fragment_unnamed_273.y;
				fragment_unnamed_52 = _CameraMotionVectorsTexture.Sample(sampler_CameraMotionVectorsTexture, fragment_unnamed_9.xy);
				float2 fragment_unnamed_287 = (-fragment_unnamed_52.xy) + fragment_input_0;
				fragment_unnamed_9.x = fragment_unnamed_287.x;
				fragment_unnamed_9.y = fragment_unnamed_287.y;
				float3 fragment_unnamed_292 = fragment_unnamed_9;
				float2 fragment_unnamed_296 = clamp(fragment_unnamed_292.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_9.x = fragment_unnamed_296.x;
				fragment_unnamed_9.y = fragment_unnamed_296.y;
				float3 fragment_unnamed_301 = fragment_unnamed_9;
				float2 fragment_unnamed_305 = fragment_unnamed_301.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_9.x = fragment_unnamed_305.x;
				fragment_unnamed_9.y = fragment_unnamed_305.y;
				fragment_unnamed_52 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.xy);
				fragment_unnamed_9.x = max(fragment_unnamed_232, fragment_unnamed_52.x);
				fragment_unnamed_9.x = min(fragment_unnamed_66.x, fragment_unnamed_9.x);
				fragment_unnamed_9.x = (-fragment_unnamed_82.x) + fragment_unnamed_9.x;
				fragment_output_0 = (float4(_TaaParams.z, _TaaParams.z, _TaaParams.z, _TaaParams.z) * fragment_unnamed_9.xxxx) + fragment_unnamed_82.xxxx;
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
			Name "Downsample and Prefilter"
			ZTest Always
			ZWrite Off
			Cull Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 821988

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
			float _MaxCoC;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;
			Texture2D<float4> _CoCTex;
			SamplerState sampler_CoCTex;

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
			static float4 fragment_unnamed_37;
			static float fragment_unnamed_47;
			static float4 fragment_unnamed_63;
			static float fragment_unnamed_69;
			static float fragment_unnamed_76;
			static float4 fragment_unnamed_97;
			static float fragment_unnamed_107;
			static float4 fragment_unnamed_171;
			static bool fragment_unnamed_290;

			void frag_main()
			{
				fragment_unnamed_9 = ((-_MainTex_TexelSize.xyxy) * float4(0.5f, 0.5f, -0.5f, 0.5f)) + fragment_input_0.xyxy;
				fragment_unnamed_9 = clamp(fragment_unnamed_9, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_9 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_37 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.zw);
				fragment_unnamed_47 = max(fragment_unnamed_37.y, fragment_unnamed_37.x);
				fragment_unnamed_47 = max(fragment_unnamed_37.z, fragment_unnamed_47);
				fragment_unnamed_47 += 1.0f;
				fragment_unnamed_63 = _CoCTex.Sample(sampler_CoCTex, fragment_unnamed_9.zw);
				fragment_unnamed_69 = (fragment_unnamed_63.x * 2.0f) + (-1.0f);
				fragment_unnamed_76 = abs(fragment_unnamed_69) / fragment_unnamed_47;
				float4 fragment_unnamed_84 = fragment_unnamed_37;
				float3 fragment_unnamed_86 = fragment_unnamed_76.xxx * fragment_unnamed_84.xyz;
				fragment_unnamed_37.x = fragment_unnamed_86.x;
				fragment_unnamed_37.y = fragment_unnamed_86.y;
				fragment_unnamed_37.z = fragment_unnamed_86.z;
				fragment_unnamed_63 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.xy);
				fragment_unnamed_97 = _CoCTex.Sample(sampler_CoCTex, fragment_unnamed_9.xy);
				fragment_unnamed_9.x = (fragment_unnamed_97.x * 2.0f) + (-1.0f);
				fragment_unnamed_107 = max(fragment_unnamed_63.y, fragment_unnamed_63.x);
				fragment_unnamed_107 = max(fragment_unnamed_63.z, fragment_unnamed_107);
				fragment_unnamed_107 += 1.0f;
				fragment_unnamed_107 = abs(fragment_unnamed_9.x) / fragment_unnamed_107;
				float4 fragment_unnamed_129 = fragment_unnamed_37;
				float3 fragment_unnamed_131 = (fragment_unnamed_63.xyz * fragment_unnamed_107.xxx) + fragment_unnamed_129.xyz;
				fragment_unnamed_37.x = fragment_unnamed_131.x;
				fragment_unnamed_37.y = fragment_unnamed_131.y;
				fragment_unnamed_37.z = fragment_unnamed_131.z;
				fragment_unnamed_107 = fragment_unnamed_76 + fragment_unnamed_107;
				fragment_unnamed_63 = (_MainTex_TexelSize.xyxy * float4(-0.5f, 0.5f, 0.5f, 0.5f)) + fragment_input_0.xyxy;
				fragment_unnamed_63 = clamp(fragment_unnamed_63, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_63 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_97 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_63.xy);
				fragment_unnamed_76 = max(fragment_unnamed_97.y, fragment_unnamed_97.x);
				fragment_unnamed_76 = max(fragment_unnamed_97.z, fragment_unnamed_76);
				fragment_unnamed_76 += 1.0f;
				fragment_unnamed_171 = _CoCTex.Sample(sampler_CoCTex, fragment_unnamed_63.xy);
				fragment_unnamed_47 = (fragment_unnamed_171.x * 2.0f) + (-1.0f);
				fragment_unnamed_76 = abs(fragment_unnamed_47) / fragment_unnamed_76;
				float4 fragment_unnamed_189 = fragment_unnamed_37;
				float3 fragment_unnamed_191 = (fragment_unnamed_97.xyz * fragment_unnamed_76.xxx) + fragment_unnamed_189.xyz;
				fragment_unnamed_37.x = fragment_unnamed_191.x;
				fragment_unnamed_37.y = fragment_unnamed_191.y;
				fragment_unnamed_37.z = fragment_unnamed_191.z;
				fragment_unnamed_107 = fragment_unnamed_76 + fragment_unnamed_107;
				fragment_unnamed_97 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_63.zw);
				fragment_unnamed_63 = _CoCTex.Sample(sampler_CoCTex, fragment_unnamed_63.zw);
				fragment_unnamed_76 = (fragment_unnamed_63.x * 2.0f) + (-1.0f);
				fragment_unnamed_63.x = max(fragment_unnamed_97.y, fragment_unnamed_97.x);
				fragment_unnamed_63.x = max(fragment_unnamed_97.z, fragment_unnamed_63.x);
				fragment_unnamed_63.x += 1.0f;
				fragment_unnamed_63.x = abs(fragment_unnamed_76) / fragment_unnamed_63.x;
				float4 fragment_unnamed_240 = fragment_unnamed_37;
				float3 fragment_unnamed_242 = (fragment_unnamed_97.xyz * fragment_unnamed_63.xxx) + fragment_unnamed_240.xyz;
				fragment_unnamed_37.x = fragment_unnamed_242.x;
				fragment_unnamed_37.y = fragment_unnamed_242.y;
				fragment_unnamed_37.z = fragment_unnamed_242.z;
				fragment_unnamed_107 += fragment_unnamed_63.x;
				fragment_unnamed_107 = max(fragment_unnamed_107, 9.9999997473787516355514526367188e-05f);
				float4 fragment_unnamed_256 = fragment_unnamed_37;
				float3 fragment_unnamed_260 = fragment_unnamed_256.xyz / fragment_unnamed_107.xxx;
				fragment_unnamed_37.x = fragment_unnamed_260.x;
				fragment_unnamed_37.y = fragment_unnamed_260.y;
				fragment_unnamed_37.z = fragment_unnamed_260.z;
				fragment_unnamed_107 = min(fragment_unnamed_69, fragment_unnamed_47);
				fragment_unnamed_69 = max(fragment_unnamed_69, fragment_unnamed_47);
				fragment_unnamed_69 = max(fragment_unnamed_76, fragment_unnamed_69);
				fragment_unnamed_107 = min(fragment_unnamed_76, fragment_unnamed_107);
				fragment_unnamed_107 = min(fragment_unnamed_107, fragment_unnamed_9.x);
				fragment_unnamed_9.x = max(fragment_unnamed_69, fragment_unnamed_9.x);
				fragment_unnamed_290 = fragment_unnamed_9.x < (-fragment_unnamed_107);
				float fragment_unnamed_298;
				if (fragment_unnamed_290)
				{
					fragment_unnamed_298 = fragment_unnamed_107;
				}
				else
				{
					fragment_unnamed_298 = fragment_unnamed_9.x;
				}
				fragment_unnamed_9.x = fragment_unnamed_298;
				fragment_unnamed_9.x *= _MaxCoC;
				fragment_unnamed_107 = _MainTex_TexelSize.y + _MainTex_TexelSize.y;
				fragment_unnamed_107 = 1.0f / fragment_unnamed_107;
				fragment_unnamed_107 *= abs(fragment_unnamed_9.x);
				fragment_unnamed_107 = clamp(fragment_unnamed_107, 0.0f, 1.0f);
				fragment_output_0.w = fragment_unnamed_9.x;
				fragment_unnamed_9.x = (fragment_unnamed_107 * (-2.0f)) + 3.0f;
				fragment_unnamed_107 *= fragment_unnamed_107;
				fragment_unnamed_9.x = fragment_unnamed_107 * fragment_unnamed_9.x;
				float3 fragment_unnamed_352 = fragment_unnamed_9.xxx * fragment_unnamed_37.xyz;
				fragment_output_0.x = fragment_unnamed_352.x;
				fragment_output_0.y = fragment_unnamed_352.y;
				fragment_output_0.z = fragment_unnamed_352.z;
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
			Name "Bokeh Filter (small)"
			ZTest Always
			ZWrite Off
			Cull Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 865557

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
			float _MaxCoC;
			float _RcpAspect;
			float _RenderViewportScaleFactor;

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

			static float4 ImmCB_0[16];
			static float4 fragment_unnamed_91;
			static float4 fragment_unnamed_114;
			static float4 fragment_unnamed_117;
			static float4 fragment_unnamed_123;
			static float4 fragment_unnamed_139;
			static float fragment_unnamed_152;
			static float fragment_unnamed_198;
			static bool fragment_unnamed_240;
			static float fragment_unnamed_247;
			static bool fragment_unnamed_276;
			static bool fragment_unnamed_300;
			static float fragment_unnamed_304;
			static int fragment_unnamed_361;
			static bool fragment_unnamed_362;

			void frag_main()
			{
				ImmCB_0[0] = 0.0f.xxxx;
				ImmCB_0[1] = float4(0.545454561710357666015625f, 0.0f, 0.0f, 0.0f);
				ImmCB_0[2] = float4(0.168554723262786865234375f, 0.518758118152618408203125f, 0.0f, 0.0f);
				ImmCB_0[3] = float4(-0.4412820339202880859375f, 0.320610105991363525390625f, 0.0f, 0.0f);
				ImmCB_0[4] = float4(-0.441281974315643310546875f, -0.3206101953983306884765625f, 0.0f, 0.0f);
				ImmCB_0[5] = float4(0.16855479776859283447265625f, -0.518758118152618408203125f, 0.0f, 0.0f);
				ImmCB_0[6] = float4(1.0f, 0.0f, 0.0f, 0.0f);
				ImmCB_0[7] = float4(0.809017002582550048828125f, 0.587785243988037109375f, 0.0f, 0.0f);
				ImmCB_0[8] = float4(0.3090169727802276611328125f, 0.951056540012359619140625f, 0.0f, 0.0f);
				ImmCB_0[9] = float4(-0.3090170323848724365234375f, 0.95105648040771484375f, 0.0f, 0.0f);
				ImmCB_0[10] = float4(-0.80901706218719482421875f, 0.587785184383392333984375f, 0.0f, 0.0f);
				ImmCB_0[11] = float4(-1.0f, 0.0f, 0.0f, 0.0f);
				ImmCB_0[12] = float4(-0.8090169429779052734375f, -0.58778536319732666015625f, 0.0f, 0.0f);
				ImmCB_0[13] = float4(-0.309016644954681396484375f, -0.95105659961700439453125f, 0.0f, 0.0f);
				ImmCB_0[14] = float4(0.309017121791839599609375f, -0.95105648040771484375f, 0.0f, 0.0f);
				ImmCB_0[15] = float4(0.8090169429779052734375f, -0.587785303592681884765625f, 0.0f, 0.0f);
				fragment_unnamed_91 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_91.x = _MainTex_TexelSize.y + _MainTex_TexelSize.y;
				fragment_unnamed_114.w = 1.0f;
				fragment_unnamed_117.x = 0.0f;
				fragment_unnamed_117.y = 0.0f;
				fragment_unnamed_117.z = 0.0f;
				fragment_unnamed_117.w = 0.0f;
				fragment_unnamed_123.x = 0.0f;
				fragment_unnamed_123.y = 0.0f;
				fragment_unnamed_123.z = 0.0f;
				fragment_unnamed_123.w = 0.0f;
				for (int fragment_unnamed_129 = 0; fragment_unnamed_129 < 16; fragment_unnamed_129++)
				{
					float2 fragment_unnamed_147 = _MaxCoC.xx * ImmCB_0[fragment_unnamed_129].xy;
					fragment_unnamed_139.y = fragment_unnamed_147.x;
					fragment_unnamed_139.z = fragment_unnamed_147.y;
					fragment_unnamed_152 = dot(fragment_unnamed_139.yz, fragment_unnamed_139.yz);
					fragment_unnamed_152 = sqrt(fragment_unnamed_152);
					fragment_unnamed_139.x = fragment_unnamed_139.y * _RcpAspect;
					float4 fragment_unnamed_166 = fragment_unnamed_139;
					float2 fragment_unnamed_170 = fragment_unnamed_166.xz + fragment_input_1;
					fragment_unnamed_139.x = fragment_unnamed_170.x;
					fragment_unnamed_139.y = fragment_unnamed_170.y;
					float4 fragment_unnamed_175 = fragment_unnamed_139;
					float2 fragment_unnamed_179 = clamp(fragment_unnamed_175.xy, 0.0f.xx, 1.0f.xx);
					fragment_unnamed_139.x = fragment_unnamed_179.x;
					fragment_unnamed_139.y = fragment_unnamed_179.y;
					float4 fragment_unnamed_184 = fragment_unnamed_139;
					float2 fragment_unnamed_189 = fragment_unnamed_184.xy * _RenderViewportScaleFactor.xx;
					fragment_unnamed_139.x = fragment_unnamed_189.x;
					fragment_unnamed_139.y = fragment_unnamed_189.y;
					fragment_unnamed_139 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_139.xy);
					fragment_unnamed_198 = min(fragment_unnamed_91.w, fragment_unnamed_139.w);
					fragment_unnamed_198 = max(fragment_unnamed_198, 0.0f);
					fragment_unnamed_198 = (-fragment_unnamed_152) + fragment_unnamed_198;
					fragment_unnamed_198 = (_MainTex_TexelSize.y * 2.0f) + fragment_unnamed_198;
					fragment_unnamed_198 /= fragment_unnamed_91.x;
					fragment_unnamed_198 = clamp(fragment_unnamed_198, 0.0f, 1.0f);
					fragment_unnamed_152 = (-fragment_unnamed_152) + (-fragment_unnamed_139.w);
					fragment_unnamed_152 = (_MainTex_TexelSize.y * 2.0f) + fragment_unnamed_152;
					fragment_unnamed_152 /= fragment_unnamed_91.x;
					fragment_unnamed_152 = clamp(fragment_unnamed_152, 0.0f, 1.0f);
					fragment_unnamed_240 = (-fragment_unnamed_139.w) >= _MainTex_TexelSize.y;
					fragment_unnamed_247 = float(fragment_unnamed_240);
					fragment_unnamed_152 *= fragment_unnamed_247;
					fragment_unnamed_114.x = fragment_unnamed_139.xyz.x;
					fragment_unnamed_114.y = fragment_unnamed_139.xyz.y;
					fragment_unnamed_114.z = fragment_unnamed_139.xyz.z;
					fragment_unnamed_117 = (fragment_unnamed_114 * fragment_unnamed_198.xxxx) + fragment_unnamed_117;
					fragment_unnamed_123 = (fragment_unnamed_114 * fragment_unnamed_152.xxxx) + fragment_unnamed_123;
				}
				fragment_unnamed_276 = fragment_unnamed_117.w == 0.0f;
				fragment_unnamed_91.x = float(fragment_unnamed_276);
				fragment_unnamed_91.x += fragment_unnamed_117.w;
				float4 fragment_unnamed_291 = fragment_unnamed_91;
				float3 fragment_unnamed_293 = fragment_unnamed_117.xyz / fragment_unnamed_291.xxx;
				fragment_unnamed_91.x = fragment_unnamed_293.x;
				fragment_unnamed_91.y = fragment_unnamed_293.y;
				fragment_unnamed_91.z = fragment_unnamed_293.z;
				fragment_unnamed_300 = fragment_unnamed_123.w == 0.0f;
				fragment_unnamed_304 = float(fragment_unnamed_300);
				fragment_unnamed_304 += fragment_unnamed_123.w;
				float3 fragment_unnamed_315 = fragment_unnamed_123.xyz / fragment_unnamed_304.xxx;
				fragment_unnamed_114.x = fragment_unnamed_315.x;
				fragment_unnamed_114.y = fragment_unnamed_315.y;
				fragment_unnamed_114.z = fragment_unnamed_315.z;
				fragment_unnamed_304 = fragment_unnamed_123.w * 0.19634954631328582763671875f;
				fragment_unnamed_304 = min(fragment_unnamed_304, 1.0f);
				float4 fragment_unnamed_331 = fragment_unnamed_114;
				float3 fragment_unnamed_333 = (-fragment_unnamed_91.xyz) + fragment_unnamed_331.xyz;
				fragment_unnamed_114.x = fragment_unnamed_333.x;
				fragment_unnamed_114.y = fragment_unnamed_333.y;
				fragment_unnamed_114.z = fragment_unnamed_333.z;
				float3 fragment_unnamed_349 = (fragment_unnamed_304.xxx * fragment_unnamed_114.xyz) + fragment_unnamed_91.xyz;
				fragment_output_0.x = fragment_unnamed_349.x;
				fragment_output_0.y = fragment_unnamed_349.y;
				fragment_output_0.z = fragment_unnamed_349.z;
				fragment_output_0.w = fragment_unnamed_304;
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
			Name "Bokeh Filter (medium)"
			ZTest Always
			ZWrite Off
			Cull Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 936181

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
			float _MaxCoC;
			float _RcpAspect;
			float _RenderViewportScaleFactor;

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

			static float4 ImmCB_0[22];
			static float4 fragment_unnamed_115;
			static float4 fragment_unnamed_138;
			static float4 fragment_unnamed_141;
			static float4 fragment_unnamed_147;
			static float4 fragment_unnamed_163;
			static float fragment_unnamed_176;
			static float fragment_unnamed_222;
			static bool fragment_unnamed_264;
			static float fragment_unnamed_271;
			static bool fragment_unnamed_300;
			static bool fragment_unnamed_324;
			static float fragment_unnamed_328;
			static int fragment_unnamed_385;
			static bool fragment_unnamed_386;

			void frag_main()
			{
				ImmCB_0[0] = 0.0f.xxxx;
				ImmCB_0[1] = float4(0.533333361148834228515625f, 0.0f, 0.0f, 0.0f);
				ImmCB_0[2] = float4(0.3325279057025909423828125f, 0.41697680950164794921875f, 0.0f, 0.0f);
				ImmCB_0[3] = float4(-0.118677847087383270263671875f, 0.5199615955352783203125f, 0.0f, 0.0f);
				ImmCB_0[4] = float4(-0.480516731739044189453125f, 0.23140470683574676513671875f, 0.0f, 0.0f);
				ImmCB_0[5] = float4(-0.480516731739044189453125f, -0.23140467703342437744140625f, 0.0f, 0.0f);
				ImmCB_0[6] = float4(-0.11867763102054595947265625f, -0.519961655139923095703125f, 0.0f, 0.0f);
				ImmCB_0[7] = float4(0.3325278460979461669921875f, -0.4169768989086151123046875f, 0.0f, 0.0f);
				ImmCB_0[8] = float4(1.0f, 0.0f, 0.0f, 0.0f);
				ImmCB_0[9] = float4(0.900968849658966064453125f, 0.4338837563991546630859375f, 0.0f, 0.0f);
				ImmCB_0[10] = float4(0.623489797115325927734375f, 0.7818315029144287109375f, 0.0f, 0.0f);
				ImmCB_0[11] = float4(0.2225209772586822509765625f, 0.9749279022216796875f, 0.0f, 0.0f);
				ImmCB_0[12] = float4(-0.22252094745635986328125f, 0.9749279022216796875f, 0.0f, 0.0f);
				ImmCB_0[13] = float4(-0.62348997592926025390625f, 0.78183138370513916015625f, 0.0f, 0.0f);
				ImmCB_0[14] = float4(-0.900968849658966064453125f, 0.4338838160037994384765625f, 0.0f, 0.0f);
				ImmCB_0[15] = float4(-1.0f, 0.0f, 0.0f, 0.0f);
				ImmCB_0[16] = float4(-0.900968849658966064453125f, -0.4338837563991546630859375f, 0.0f, 0.0f);
				ImmCB_0[17] = float4(-0.6234896183013916015625f, -0.78183162212371826171875f, 0.0f, 0.0f);
				ImmCB_0[18] = float4(-0.22252054512500762939453125f, -0.97492802143096923828125f, 0.0f, 0.0f);
				ImmCB_0[19] = float4(0.22252149879932403564453125f, -0.97492778301239013671875f, 0.0f, 0.0f);
				ImmCB_0[20] = float4(0.623489677906036376953125f, -0.78183162212371826171875f, 0.0f, 0.0f);
				ImmCB_0[21] = float4(0.900968849658966064453125f, -0.4338837563991546630859375f, 0.0f, 0.0f);
				fragment_unnamed_115 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_115.x = _MainTex_TexelSize.y + _MainTex_TexelSize.y;
				fragment_unnamed_138.w = 1.0f;
				fragment_unnamed_141.x = 0.0f;
				fragment_unnamed_141.y = 0.0f;
				fragment_unnamed_141.z = 0.0f;
				fragment_unnamed_141.w = 0.0f;
				fragment_unnamed_147.x = 0.0f;
				fragment_unnamed_147.y = 0.0f;
				fragment_unnamed_147.z = 0.0f;
				fragment_unnamed_147.w = 0.0f;
				for (int fragment_unnamed_153 = 0; fragment_unnamed_153 < 22; fragment_unnamed_153++)
				{
					float2 fragment_unnamed_171 = _MaxCoC.xx * ImmCB_0[fragment_unnamed_153].xy;
					fragment_unnamed_163.y = fragment_unnamed_171.x;
					fragment_unnamed_163.z = fragment_unnamed_171.y;
					fragment_unnamed_176 = dot(fragment_unnamed_163.yz, fragment_unnamed_163.yz);
					fragment_unnamed_176 = sqrt(fragment_unnamed_176);
					fragment_unnamed_163.x = fragment_unnamed_163.y * _RcpAspect;
					float4 fragment_unnamed_190 = fragment_unnamed_163;
					float2 fragment_unnamed_194 = fragment_unnamed_190.xz + fragment_input_1;
					fragment_unnamed_163.x = fragment_unnamed_194.x;
					fragment_unnamed_163.y = fragment_unnamed_194.y;
					float4 fragment_unnamed_199 = fragment_unnamed_163;
					float2 fragment_unnamed_203 = clamp(fragment_unnamed_199.xy, 0.0f.xx, 1.0f.xx);
					fragment_unnamed_163.x = fragment_unnamed_203.x;
					fragment_unnamed_163.y = fragment_unnamed_203.y;
					float4 fragment_unnamed_208 = fragment_unnamed_163;
					float2 fragment_unnamed_213 = fragment_unnamed_208.xy * _RenderViewportScaleFactor.xx;
					fragment_unnamed_163.x = fragment_unnamed_213.x;
					fragment_unnamed_163.y = fragment_unnamed_213.y;
					fragment_unnamed_163 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_163.xy);
					fragment_unnamed_222 = min(fragment_unnamed_115.w, fragment_unnamed_163.w);
					fragment_unnamed_222 = max(fragment_unnamed_222, 0.0f);
					fragment_unnamed_222 = (-fragment_unnamed_176) + fragment_unnamed_222;
					fragment_unnamed_222 = (_MainTex_TexelSize.y * 2.0f) + fragment_unnamed_222;
					fragment_unnamed_222 /= fragment_unnamed_115.x;
					fragment_unnamed_222 = clamp(fragment_unnamed_222, 0.0f, 1.0f);
					fragment_unnamed_176 = (-fragment_unnamed_176) + (-fragment_unnamed_163.w);
					fragment_unnamed_176 = (_MainTex_TexelSize.y * 2.0f) + fragment_unnamed_176;
					fragment_unnamed_176 /= fragment_unnamed_115.x;
					fragment_unnamed_176 = clamp(fragment_unnamed_176, 0.0f, 1.0f);
					fragment_unnamed_264 = (-fragment_unnamed_163.w) >= _MainTex_TexelSize.y;
					fragment_unnamed_271 = float(fragment_unnamed_264);
					fragment_unnamed_176 *= fragment_unnamed_271;
					fragment_unnamed_138.x = fragment_unnamed_163.xyz.x;
					fragment_unnamed_138.y = fragment_unnamed_163.xyz.y;
					fragment_unnamed_138.z = fragment_unnamed_163.xyz.z;
					fragment_unnamed_141 = (fragment_unnamed_138 * fragment_unnamed_222.xxxx) + fragment_unnamed_141;
					fragment_unnamed_147 = (fragment_unnamed_138 * fragment_unnamed_176.xxxx) + fragment_unnamed_147;
				}
				fragment_unnamed_300 = fragment_unnamed_141.w == 0.0f;
				fragment_unnamed_115.x = float(fragment_unnamed_300);
				fragment_unnamed_115.x += fragment_unnamed_141.w;
				float4 fragment_unnamed_315 = fragment_unnamed_115;
				float3 fragment_unnamed_317 = fragment_unnamed_141.xyz / fragment_unnamed_315.xxx;
				fragment_unnamed_115.x = fragment_unnamed_317.x;
				fragment_unnamed_115.y = fragment_unnamed_317.y;
				fragment_unnamed_115.z = fragment_unnamed_317.z;
				fragment_unnamed_324 = fragment_unnamed_147.w == 0.0f;
				fragment_unnamed_328 = float(fragment_unnamed_324);
				fragment_unnamed_328 += fragment_unnamed_147.w;
				float3 fragment_unnamed_339 = fragment_unnamed_147.xyz / fragment_unnamed_328.xxx;
				fragment_unnamed_138.x = fragment_unnamed_339.x;
				fragment_unnamed_138.y = fragment_unnamed_339.y;
				fragment_unnamed_138.z = fragment_unnamed_339.z;
				fragment_unnamed_328 = fragment_unnamed_147.w * 0.14279966056346893310546875f;
				fragment_unnamed_328 = min(fragment_unnamed_328, 1.0f);
				float4 fragment_unnamed_355 = fragment_unnamed_138;
				float3 fragment_unnamed_357 = (-fragment_unnamed_115.xyz) + fragment_unnamed_355.xyz;
				fragment_unnamed_138.x = fragment_unnamed_357.x;
				fragment_unnamed_138.y = fragment_unnamed_357.y;
				fragment_unnamed_138.z = fragment_unnamed_357.z;
				float3 fragment_unnamed_373 = (fragment_unnamed_328.xxx * fragment_unnamed_138.xyz) + fragment_unnamed_115.xyz;
				fragment_output_0.x = fragment_unnamed_373.x;
				fragment_output_0.y = fragment_unnamed_373.y;
				fragment_output_0.z = fragment_unnamed_373.z;
				fragment_output_0.w = fragment_unnamed_328;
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
			Name "Bokeh Filter (large)"
			ZTest Always
			ZWrite Off
			Cull Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 1011862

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
			float _MaxCoC;
			float _RcpAspect;
			float _RenderViewportScaleFactor;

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

			static float4 ImmCB_0[43];
			static float4 fragment_unnamed_218;
			static float4 fragment_unnamed_241;
			static float4 fragment_unnamed_244;
			static float4 fragment_unnamed_250;
			static float4 fragment_unnamed_266;
			static float fragment_unnamed_279;
			static float fragment_unnamed_325;
			static bool fragment_unnamed_367;
			static float fragment_unnamed_374;
			static bool fragment_unnamed_403;
			static bool fragment_unnamed_427;
			static float fragment_unnamed_431;
			static int fragment_unnamed_488;
			static bool fragment_unnamed_489;

			void frag_main()
			{
				ImmCB_0[0] = 0.0f.xxxx;
				ImmCB_0[1] = float4(0.36363637447357177734375f, 0.0f, 0.0f, 0.0f);
				ImmCB_0[2] = float4(0.22672356665134429931640625f, 0.2843023836612701416015625f, 0.0f, 0.0f);
				ImmCB_0[3] = float4(-0.080916710197925567626953125f, 0.35451924800872802734375f, 0.0f, 0.0f);
				ImmCB_0[4] = float4(-0.3276250362396240234375f, 0.157775938510894775390625f, 0.0f, 0.0f);
				ImmCB_0[5] = float4(-0.3276250362396240234375f, -0.1577759087085723876953125f, 0.0f, 0.0f);
				ImmCB_0[6] = float4(-0.080916561186313629150390625f, -0.3545192778110504150390625f, 0.0f, 0.0f);
				ImmCB_0[7] = float4(0.2267235219478607177734375f, -0.284302413463592529296875f, 0.0f, 0.0f);
				ImmCB_0[8] = float4(0.681818187236785888671875f, 0.0f, 0.0f, 0.0f);
				ImmCB_0[9] = float4(0.614296972751617431640625f, 0.295829832553863525390625f, 0.0f, 0.0f);
				ImmCB_0[10] = float4(0.4251066744327545166015625f, 0.533066928386688232421875f, 0.0f, 0.0f);
				ImmCB_0[11] = float4(0.1517188549041748046875f, 0.664723575115203857421875f, 0.0f, 0.0f);
				ImmCB_0[12] = float4(-0.1517188251018524169921875f, 0.664723575115203857421875f, 0.0f, 0.0f);
				ImmCB_0[13] = float4(-0.4251067936420440673828125f, 0.53306686878204345703125f, 0.0f, 0.0f);
				ImmCB_0[14] = float4(-0.614296972751617431640625f, 0.2958298623561859130859375f, 0.0f, 0.0f);
				ImmCB_0[15] = float4(-0.681818187236785888671875f, 0.0f, 0.0f, 0.0f);
				ImmCB_0[16] = float4(-0.614296972751617431640625f, -0.295829832553863525390625f, 0.0f, 0.0f);
				ImmCB_0[17] = float4(-0.4251065552234649658203125f, -0.533067047595977783203125f, 0.0f, 0.0f);
				ImmCB_0[18] = float4(-0.151718556880950927734375f, -0.6647236347198486328125f, 0.0f, 0.0f);
				ImmCB_0[19] = float4(0.15171919763088226318359375f, -0.66472351551055908203125f, 0.0f, 0.0f);
				ImmCB_0[20] = float4(0.4251066148281097412109375f, -0.533067047595977783203125f, 0.0f, 0.0f);
				ImmCB_0[21] = float4(0.614296972751617431640625f, -0.295829832553863525390625f, 0.0f, 0.0f);
				ImmCB_0[22] = float4(1.0f, 0.0f, 0.0f, 0.0f);
				ImmCB_0[23] = float4(0.955572783946990966796875f, 0.2947551906108856201171875f, 0.0f, 0.0f);
				ImmCB_0[24] = float4(0.82623875141143798828125f, 0.563320100307464599609375f, 0.0f, 0.0f);
				ImmCB_0[25] = float4(0.623489797115325927734375f, 0.7818315029144287109375f, 0.0f, 0.0f);
				ImmCB_0[26] = float4(0.3653409779071807861328125f, 0.93087375164031982421875f, 0.0f, 0.0f);
				ImmCB_0[27] = float4(0.074730001389980316162109375f, 0.997203826904296875f, 0.0f, 0.0f);
				ImmCB_0[28] = float4(-0.22252094745635986328125f, 0.9749279022216796875f, 0.0f, 0.0f);
				ImmCB_0[29] = float4(-0.500000059604644775390625f, 0.866025388240814208984375f, 0.0f, 0.0f);
				ImmCB_0[30] = float4(-0.733051955699920654296875f, 0.6801726818084716796875f, 0.0f, 0.0f);
				ImmCB_0[31] = float4(-0.900968849658966064453125f, 0.4338838160037994384765625f, 0.0f, 0.0f);
				ImmCB_0[32] = float4(-0.988830864429473876953125f, 0.14904208481311798095703125f, 0.0f, 0.0f);
				ImmCB_0[33] = float4(-0.9888308048248291015625f, -0.14904248714447021484375f, 0.0f, 0.0f);
				ImmCB_0[34] = float4(-0.900968849658966064453125f, -0.4338837563991546630859375f, 0.0f, 0.0f);
				ImmCB_0[35] = float4(-0.733051836490631103515625f, -0.68017280101776123046875f, 0.0f, 0.0f);
				ImmCB_0[36] = float4(-0.4999999105930328369140625f, -0.866025447845458984375f, 0.0f, 0.0f);
				ImmCB_0[37] = float4(-0.222521007061004638671875f, -0.9749279022216796875f, 0.0f, 0.0f);
				ImmCB_0[38] = float4(0.07473029196262359619140625f, -0.997203767299652099609375f, 0.0f, 0.0f);
				ImmCB_0[39] = float4(0.365341484546661376953125f, -0.930873572826385498046875f, 0.0f, 0.0f);
				ImmCB_0[40] = float4(0.623489677906036376953125f, -0.78183162212371826171875f, 0.0f, 0.0f);
				ImmCB_0[41] = float4(0.826238811016082763671875f, -0.563319981098175048828125f, 0.0f, 0.0f);
				ImmCB_0[42] = float4(0.955572903156280517578125f, -0.2947548329830169677734375f, 0.0f, 0.0f);
				fragment_unnamed_218 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_218.x = _MainTex_TexelSize.y + _MainTex_TexelSize.y;
				fragment_unnamed_241.w = 1.0f;
				fragment_unnamed_244.x = 0.0f;
				fragment_unnamed_244.y = 0.0f;
				fragment_unnamed_244.z = 0.0f;
				fragment_unnamed_244.w = 0.0f;
				fragment_unnamed_250.x = 0.0f;
				fragment_unnamed_250.y = 0.0f;
				fragment_unnamed_250.z = 0.0f;
				fragment_unnamed_250.w = 0.0f;
				for (int fragment_unnamed_256 = 0; fragment_unnamed_256 < 43; fragment_unnamed_256++)
				{
					float2 fragment_unnamed_274 = _MaxCoC.xx * ImmCB_0[fragment_unnamed_256].xy;
					fragment_unnamed_266.y = fragment_unnamed_274.x;
					fragment_unnamed_266.z = fragment_unnamed_274.y;
					fragment_unnamed_279 = dot(fragment_unnamed_266.yz, fragment_unnamed_266.yz);
					fragment_unnamed_279 = sqrt(fragment_unnamed_279);
					fragment_unnamed_266.x = fragment_unnamed_266.y * _RcpAspect;
					float4 fragment_unnamed_293 = fragment_unnamed_266;
					float2 fragment_unnamed_297 = fragment_unnamed_293.xz + fragment_input_1;
					fragment_unnamed_266.x = fragment_unnamed_297.x;
					fragment_unnamed_266.y = fragment_unnamed_297.y;
					float4 fragment_unnamed_302 = fragment_unnamed_266;
					float2 fragment_unnamed_306 = clamp(fragment_unnamed_302.xy, 0.0f.xx, 1.0f.xx);
					fragment_unnamed_266.x = fragment_unnamed_306.x;
					fragment_unnamed_266.y = fragment_unnamed_306.y;
					float4 fragment_unnamed_311 = fragment_unnamed_266;
					float2 fragment_unnamed_316 = fragment_unnamed_311.xy * _RenderViewportScaleFactor.xx;
					fragment_unnamed_266.x = fragment_unnamed_316.x;
					fragment_unnamed_266.y = fragment_unnamed_316.y;
					fragment_unnamed_266 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_266.xy);
					fragment_unnamed_325 = min(fragment_unnamed_218.w, fragment_unnamed_266.w);
					fragment_unnamed_325 = max(fragment_unnamed_325, 0.0f);
					fragment_unnamed_325 = (-fragment_unnamed_279) + fragment_unnamed_325;
					fragment_unnamed_325 = (_MainTex_TexelSize.y * 2.0f) + fragment_unnamed_325;
					fragment_unnamed_325 /= fragment_unnamed_218.x;
					fragment_unnamed_325 = clamp(fragment_unnamed_325, 0.0f, 1.0f);
					fragment_unnamed_279 = (-fragment_unnamed_279) + (-fragment_unnamed_266.w);
					fragment_unnamed_279 = (_MainTex_TexelSize.y * 2.0f) + fragment_unnamed_279;
					fragment_unnamed_279 /= fragment_unnamed_218.x;
					fragment_unnamed_279 = clamp(fragment_unnamed_279, 0.0f, 1.0f);
					fragment_unnamed_367 = (-fragment_unnamed_266.w) >= _MainTex_TexelSize.y;
					fragment_unnamed_374 = float(fragment_unnamed_367);
					fragment_unnamed_279 *= fragment_unnamed_374;
					fragment_unnamed_241.x = fragment_unnamed_266.xyz.x;
					fragment_unnamed_241.y = fragment_unnamed_266.xyz.y;
					fragment_unnamed_241.z = fragment_unnamed_266.xyz.z;
					fragment_unnamed_244 = (fragment_unnamed_241 * fragment_unnamed_325.xxxx) + fragment_unnamed_244;
					fragment_unnamed_250 = (fragment_unnamed_241 * fragment_unnamed_279.xxxx) + fragment_unnamed_250;
				}
				fragment_unnamed_403 = fragment_unnamed_244.w == 0.0f;
				fragment_unnamed_218.x = float(fragment_unnamed_403);
				fragment_unnamed_218.x += fragment_unnamed_244.w;
				float4 fragment_unnamed_418 = fragment_unnamed_218;
				float3 fragment_unnamed_420 = fragment_unnamed_244.xyz / fragment_unnamed_418.xxx;
				fragment_unnamed_218.x = fragment_unnamed_420.x;
				fragment_unnamed_218.y = fragment_unnamed_420.y;
				fragment_unnamed_218.z = fragment_unnamed_420.z;
				fragment_unnamed_427 = fragment_unnamed_250.w == 0.0f;
				fragment_unnamed_431 = float(fragment_unnamed_427);
				fragment_unnamed_431 += fragment_unnamed_250.w;
				float3 fragment_unnamed_442 = fragment_unnamed_250.xyz / fragment_unnamed_431.xxx;
				fragment_unnamed_241.x = fragment_unnamed_442.x;
				fragment_unnamed_241.y = fragment_unnamed_442.y;
				fragment_unnamed_241.z = fragment_unnamed_442.z;
				fragment_unnamed_431 = fragment_unnamed_250.w * 0.073060296475887298583984375f;
				fragment_unnamed_431 = min(fragment_unnamed_431, 1.0f);
				float4 fragment_unnamed_458 = fragment_unnamed_241;
				float3 fragment_unnamed_460 = (-fragment_unnamed_218.xyz) + fragment_unnamed_458.xyz;
				fragment_unnamed_241.x = fragment_unnamed_460.x;
				fragment_unnamed_241.y = fragment_unnamed_460.y;
				fragment_unnamed_241.z = fragment_unnamed_460.z;
				float3 fragment_unnamed_476 = (fragment_unnamed_431.xxx * fragment_unnamed_241.xyz) + fragment_unnamed_218.xyz;
				fragment_output_0.x = fragment_unnamed_476.x;
				fragment_output_0.y = fragment_unnamed_476.y;
				fragment_output_0.z = fragment_unnamed_476.z;
				fragment_output_0.w = fragment_unnamed_431;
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
			Name "Bokeh Filter (very large)"
			ZTest Always
			ZWrite Off
			Cull Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 1051525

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
			float _MaxCoC;
			float _RcpAspect;
			float _RenderViewportScaleFactor;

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

			static float4 ImmCB_0[71];
			static float4 fragment_unnamed_339;
			static float4 fragment_unnamed_362;
			static float4 fragment_unnamed_365;
			static float4 fragment_unnamed_371;
			static float4 fragment_unnamed_387;
			static float fragment_unnamed_400;
			static float fragment_unnamed_446;
			static bool fragment_unnamed_488;
			static float fragment_unnamed_495;
			static bool fragment_unnamed_524;
			static bool fragment_unnamed_548;
			static float fragment_unnamed_552;
			static int fragment_unnamed_609;
			static bool fragment_unnamed_610;

			void frag_main()
			{
				ImmCB_0[0] = 0.0f.xxxx;
				ImmCB_0[1] = float4(0.27586209774017333984375f, 0.0f, 0.0f, 0.0f);
				ImmCB_0[2] = float4(0.17199720442295074462890625f, 0.215677678585052490234375f, 0.0f, 0.0f);
				ImmCB_0[3] = float4(-0.061385095119476318359375f, 0.2689456641674041748046875f, 0.0f, 0.0f);
				ImmCB_0[4] = float4(-0.24854315817356109619140625f, 0.11969210207462310791015625f, 0.0f, 0.0f);
				ImmCB_0[5] = float4(-0.24854315817356109619140625f, -0.119692079722881317138671875f, 0.0f, 0.0f);
				ImmCB_0[6] = float4(-0.061384983360767364501953125f, -0.2689456939697265625f, 0.0f, 0.0f);
				ImmCB_0[7] = float4(0.17199717462062835693359375f, -0.2156777083873748779296875f, 0.0f, 0.0f);
				ImmCB_0[8] = float4(0.51724135875701904296875f, 0.0f, 0.0f, 0.0f);
				ImmCB_0[9] = float4(0.4660183489322662353515625f, 0.22442261874675750732421875f, 0.0f, 0.0f);
				ImmCB_0[10] = float4(0.3224947154521942138671875f, 0.404395580291748046875f, 0.0f, 0.0f);
				ImmCB_0[11] = float4(0.115097053349018096923828125f, 0.50427305698394775390625f, 0.0f, 0.0f);
				ImmCB_0[12] = float4(-0.115097038447856903076171875f, 0.50427305698394775390625f, 0.0f, 0.0f);
				ImmCB_0[13] = float4(-0.322494804859161376953125f, 0.404395520687103271484375f, 0.0f, 0.0f);
				ImmCB_0[14] = float4(-0.4660183489322662353515625f, 0.22442264854907989501953125f, 0.0f, 0.0f);
				ImmCB_0[15] = float4(-0.51724135875701904296875f, 0.0f, 0.0f, 0.0f);
				ImmCB_0[16] = float4(-0.4660183489322662353515625f, -0.22442261874675750732421875f, 0.0f, 0.0f);
				ImmCB_0[17] = float4(-0.32249462604522705078125f, -0.404395639896392822265625f, 0.0f, 0.0f);
				ImmCB_0[18] = float4(-0.115096829831600189208984375f, -0.504273116588592529296875f, 0.0f, 0.0f);
				ImmCB_0[19] = float4(0.115097321569919586181640625f, -0.504272997379302978515625f, 0.0f, 0.0f);
				ImmCB_0[20] = float4(0.3224946558475494384765625f, -0.404395639896392822265625f, 0.0f, 0.0f);
				ImmCB_0[21] = float4(0.4660183489322662353515625f, -0.22442261874675750732421875f, 0.0f, 0.0f);
				ImmCB_0[22] = float4(0.758620679378509521484375f, 0.0f, 0.0f, 0.0f);
				ImmCB_0[23] = float4(0.72491729259490966796875f, 0.22360737621784210205078125f, 0.0f, 0.0f);
				ImmCB_0[24] = float4(0.626801788806915283203125f, 0.427346289157867431640625f, 0.0f, 0.0f);
				ImmCB_0[25] = float4(0.472992241382598876953125f, 0.59311354160308837890625f, 0.0f, 0.0f);
				ImmCB_0[26] = float4(0.277155220508575439453125f, 0.706180095672607421875f, 0.0f, 0.0f);
				ImmCB_0[27] = float4(0.0566917248070240020751953125f, 0.756499469280242919921875f, 0.0f, 0.0f);
				ImmCB_0[28] = float4(-0.168808996677398681640625f, 0.739600479602813720703125f, 0.0f, 0.0f);
				ImmCB_0[29] = float4(-0.3793103992938995361328125f, 0.656984746456146240234375f, 0.0f, 0.0f);
				ImmCB_0[30] = float4(-0.55610835552215576171875f, 0.515993058681488037109375f, 0.0f, 0.0f);
				ImmCB_0[31] = float4(-0.68349361419677734375f, 0.329153239727020263671875f, 0.0f, 0.0f);
				ImmCB_0[32] = float4(-0.750147521495819091796875f, 0.1130664050579071044921875f, 0.0f, 0.0f);
				ImmCB_0[33] = float4(-0.750147521495819091796875f, -0.113066710531711578369140625f, 0.0f, 0.0f);
				ImmCB_0[34] = float4(-0.68349361419677734375f, -0.32915318012237548828125f, 0.0f, 0.0f);
				ImmCB_0[35] = float4(-0.556108295917510986328125f, -0.515993177890777587890625f, 0.0f, 0.0f);
				ImmCB_0[36] = float4(-0.3793102800846099853515625f, -0.656984806060791015625f, 0.0f, 0.0f);
				ImmCB_0[37] = float4(-0.16880904138088226318359375f, -0.739600479602813720703125f, 0.0f, 0.0f);
				ImmCB_0[38] = float4(0.056691944599151611328125f, -0.75649940967559814453125f, 0.0f, 0.0f);
				ImmCB_0[39] = float4(0.2771556079387664794921875f, -0.706179916858673095703125f, 0.0f, 0.0f);
				ImmCB_0[40] = float4(0.4729921519756317138671875f, -0.5931136608123779296875f, 0.0f, 0.0f);
				ImmCB_0[41] = float4(0.62680184841156005859375f, -0.4273461997509002685546875f, 0.0f, 0.0f);
				ImmCB_0[42] = float4(0.724917352199554443359375f, -0.22360710799694061279296875f, 0.0f, 0.0f);
				ImmCB_0[43] = float4(1.0f, 0.0f, 0.0f, 0.0f);
				ImmCB_0[44] = float4(0.9749279022216796875f, 0.22252093255519866943359375f, 0.0f, 0.0f);
				ImmCB_0[45] = float4(0.900968849658966064453125f, 0.4338837563991546630859375f, 0.0f, 0.0f);
				ImmCB_0[46] = float4(0.7818315029144287109375f, 0.623489797115325927734375f, 0.0f, 0.0f);
				ImmCB_0[47] = float4(0.623489797115325927734375f, 0.7818315029144287109375f, 0.0f, 0.0f);
				ImmCB_0[48] = float4(0.4338836371898651123046875f, 0.90096890926361083984375f, 0.0f, 0.0f);
				ImmCB_0[49] = float4(0.2225209772586822509765625f, 0.9749279022216796875f, 0.0f, 0.0f);
				ImmCB_0[50] = float4(0.0f, 1.0f, 0.0f, 0.0f);
				ImmCB_0[51] = float4(-0.22252094745635986328125f, 0.9749279022216796875f, 0.0f, 0.0f);
				ImmCB_0[52] = float4(-0.433883845806121826171875f, 0.900968849658966064453125f, 0.0f, 0.0f);
				ImmCB_0[53] = float4(-0.62348997592926025390625f, 0.78183138370513916015625f, 0.0f, 0.0f);
				ImmCB_0[54] = float4(-0.781831681728363037109375f, 0.623489558696746826171875f, 0.0f, 0.0f);
				ImmCB_0[55] = float4(-0.900968849658966064453125f, 0.4338838160037994384765625f, 0.0f, 0.0f);
				ImmCB_0[56] = float4(-0.9749279022216796875f, 0.22252093255519866943359375f, 0.0f, 0.0f);
				ImmCB_0[57] = float4(-1.0f, 0.0f, 0.0f, 0.0f);
				ImmCB_0[58] = float4(-0.9749279022216796875f, -0.22252087295055389404296875f, 0.0f, 0.0f);
				ImmCB_0[59] = float4(-0.900968849658966064453125f, -0.4338837563991546630859375f, 0.0f, 0.0f);
				ImmCB_0[60] = float4(-0.78183138370513916015625f, -0.623489916324615478515625f, 0.0f, 0.0f);
				ImmCB_0[61] = float4(-0.6234896183013916015625f, -0.78183162212371826171875f, 0.0f, 0.0f);
				ImmCB_0[62] = float4(-0.4338834583759307861328125f, -0.900969028472900390625f, 0.0f, 0.0f);
				ImmCB_0[63] = float4(-0.22252054512500762939453125f, -0.97492802143096923828125f, 0.0f, 0.0f);
				ImmCB_0[64] = float4(0.0f, -1.0f, 0.0f, 0.0f);
				ImmCB_0[65] = float4(0.22252149879932403564453125f, -0.97492778301239013671875f, 0.0f, 0.0f);
				ImmCB_0[66] = float4(0.433883488178253173828125f, -0.900968968868255615234375f, 0.0f, 0.0f);
				ImmCB_0[67] = float4(0.623489677906036376953125f, -0.78183162212371826171875f, 0.0f, 0.0f);
				ImmCB_0[68] = float4(0.781831443309783935546875f, -0.623489856719970703125f, 0.0f, 0.0f);
				ImmCB_0[69] = float4(0.900968849658966064453125f, -0.4338837563991546630859375f, 0.0f, 0.0f);
				ImmCB_0[70] = float4(0.9749279022216796875f, -0.2225208580493927001953125f, 0.0f, 0.0f);
				fragment_unnamed_339 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_339.x = _MainTex_TexelSize.y + _MainTex_TexelSize.y;
				fragment_unnamed_362.w = 1.0f;
				fragment_unnamed_365.x = 0.0f;
				fragment_unnamed_365.y = 0.0f;
				fragment_unnamed_365.z = 0.0f;
				fragment_unnamed_365.w = 0.0f;
				fragment_unnamed_371.x = 0.0f;
				fragment_unnamed_371.y = 0.0f;
				fragment_unnamed_371.z = 0.0f;
				fragment_unnamed_371.w = 0.0f;
				for (int fragment_unnamed_377 = 0; fragment_unnamed_377 < 71; fragment_unnamed_377++)
				{
					float2 fragment_unnamed_395 = _MaxCoC.xx * ImmCB_0[fragment_unnamed_377].xy;
					fragment_unnamed_387.y = fragment_unnamed_395.x;
					fragment_unnamed_387.z = fragment_unnamed_395.y;
					fragment_unnamed_400 = dot(fragment_unnamed_387.yz, fragment_unnamed_387.yz);
					fragment_unnamed_400 = sqrt(fragment_unnamed_400);
					fragment_unnamed_387.x = fragment_unnamed_387.y * _RcpAspect;
					float4 fragment_unnamed_414 = fragment_unnamed_387;
					float2 fragment_unnamed_418 = fragment_unnamed_414.xz + fragment_input_1;
					fragment_unnamed_387.x = fragment_unnamed_418.x;
					fragment_unnamed_387.y = fragment_unnamed_418.y;
					float4 fragment_unnamed_423 = fragment_unnamed_387;
					float2 fragment_unnamed_427 = clamp(fragment_unnamed_423.xy, 0.0f.xx, 1.0f.xx);
					fragment_unnamed_387.x = fragment_unnamed_427.x;
					fragment_unnamed_387.y = fragment_unnamed_427.y;
					float4 fragment_unnamed_432 = fragment_unnamed_387;
					float2 fragment_unnamed_437 = fragment_unnamed_432.xy * _RenderViewportScaleFactor.xx;
					fragment_unnamed_387.x = fragment_unnamed_437.x;
					fragment_unnamed_387.y = fragment_unnamed_437.y;
					fragment_unnamed_387 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_387.xy);
					fragment_unnamed_446 = min(fragment_unnamed_339.w, fragment_unnamed_387.w);
					fragment_unnamed_446 = max(fragment_unnamed_446, 0.0f);
					fragment_unnamed_446 = (-fragment_unnamed_400) + fragment_unnamed_446;
					fragment_unnamed_446 = (_MainTex_TexelSize.y * 2.0f) + fragment_unnamed_446;
					fragment_unnamed_446 /= fragment_unnamed_339.x;
					fragment_unnamed_446 = clamp(fragment_unnamed_446, 0.0f, 1.0f);
					fragment_unnamed_400 = (-fragment_unnamed_400) + (-fragment_unnamed_387.w);
					fragment_unnamed_400 = (_MainTex_TexelSize.y * 2.0f) + fragment_unnamed_400;
					fragment_unnamed_400 /= fragment_unnamed_339.x;
					fragment_unnamed_400 = clamp(fragment_unnamed_400, 0.0f, 1.0f);
					fragment_unnamed_488 = (-fragment_unnamed_387.w) >= _MainTex_TexelSize.y;
					fragment_unnamed_495 = float(fragment_unnamed_488);
					fragment_unnamed_400 *= fragment_unnamed_495;
					fragment_unnamed_362.x = fragment_unnamed_387.xyz.x;
					fragment_unnamed_362.y = fragment_unnamed_387.xyz.y;
					fragment_unnamed_362.z = fragment_unnamed_387.xyz.z;
					fragment_unnamed_365 = (fragment_unnamed_362 * fragment_unnamed_446.xxxx) + fragment_unnamed_365;
					fragment_unnamed_371 = (fragment_unnamed_362 * fragment_unnamed_400.xxxx) + fragment_unnamed_371;
				}
				fragment_unnamed_524 = fragment_unnamed_365.w == 0.0f;
				fragment_unnamed_339.x = float(fragment_unnamed_524);
				fragment_unnamed_339.x += fragment_unnamed_365.w;
				float4 fragment_unnamed_539 = fragment_unnamed_339;
				float3 fragment_unnamed_541 = fragment_unnamed_365.xyz / fragment_unnamed_539.xxx;
				fragment_unnamed_339.x = fragment_unnamed_541.x;
				fragment_unnamed_339.y = fragment_unnamed_541.y;
				fragment_unnamed_339.z = fragment_unnamed_541.z;
				fragment_unnamed_548 = fragment_unnamed_371.w == 0.0f;
				fragment_unnamed_552 = float(fragment_unnamed_548);
				fragment_unnamed_552 += fragment_unnamed_371.w;
				float3 fragment_unnamed_563 = fragment_unnamed_371.xyz / fragment_unnamed_552.xxx;
				fragment_unnamed_362.x = fragment_unnamed_563.x;
				fragment_unnamed_362.y = fragment_unnamed_563.y;
				fragment_unnamed_362.z = fragment_unnamed_563.z;
				fragment_unnamed_552 = fragment_unnamed_371.w * 0.044247783720493316650390625f;
				fragment_unnamed_552 = min(fragment_unnamed_552, 1.0f);
				float4 fragment_unnamed_579 = fragment_unnamed_362;
				float3 fragment_unnamed_581 = (-fragment_unnamed_339.xyz) + fragment_unnamed_579.xyz;
				fragment_unnamed_362.x = fragment_unnamed_581.x;
				fragment_unnamed_362.y = fragment_unnamed_581.y;
				fragment_unnamed_362.z = fragment_unnamed_581.z;
				float3 fragment_unnamed_597 = (fragment_unnamed_552.xxx * fragment_unnamed_362.xyz) + fragment_unnamed_339.xyz;
				fragment_output_0.x = fragment_unnamed_597.x;
				fragment_output_0.y = fragment_unnamed_597.y;
				fragment_output_0.z = fragment_unnamed_597.z;
				fragment_output_0.w = fragment_unnamed_552;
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
			Name "Postfilter"
			ZTest Always
			ZWrite Off
			Cull Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 1149538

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
			static float4 fragment_unnamed_37;
			static float4 fragment_unnamed_68;

			void frag_main()
			{
				fragment_unnamed_9 = ((-_MainTex_TexelSize.xyxy) * float4(0.5f, 0.5f, -0.5f, 0.5f)) + fragment_input_0.xyxy;
				fragment_unnamed_9 = clamp(fragment_unnamed_9, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_9 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_37 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.xy);
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.zw);
				fragment_unnamed_9 += fragment_unnamed_37;
				fragment_unnamed_37 = (_MainTex_TexelSize.xyxy * float4(-0.5f, 0.5f, 0.5f, 0.5f)) + fragment_input_0.xyxy;
				fragment_unnamed_37 = clamp(fragment_unnamed_37, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_37 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_68 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_37.xy);
				fragment_unnamed_37 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_37.zw);
				fragment_unnamed_9 += fragment_unnamed_68;
				fragment_unnamed_9 = fragment_unnamed_37 + fragment_unnamed_9;
				fragment_output_0 = fragment_unnamed_9 * 0.25f.xxxx;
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
			Name "Combine"
			ZTest Always
			ZWrite Off
			Cull Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 1199868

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
			float _MaxCoC;

			Texture2D<float4> _CoCTex;
			SamplerState sampler_CoCTex;
			Texture2D<float4> _DepthOfFieldTex;
			SamplerState sampler_DepthOfFieldTex;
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
			static float fragment_unnamed_34;
			static float fragment_unnamed_78;
			static float4 fragment_unnamed_83;
			static float4 fragment_unnamed_117;

			void frag_main()
			{
				fragment_unnamed_9 = _CoCTex.Sample(sampler_CoCTex, fragment_input_0);
				fragment_unnamed_9.x += (-0.5f);
				fragment_unnamed_9.x += fragment_unnamed_9.x;
				fragment_unnamed_34 = _MainTex_TexelSize.y + _MainTex_TexelSize.y;
				fragment_unnamed_9.x = (fragment_unnamed_9.x * _MaxCoC) + (-fragment_unnamed_34);
				fragment_unnamed_34 = 1.0f / fragment_unnamed_34;
				fragment_unnamed_9.x = fragment_unnamed_34 * fragment_unnamed_9.x;
				fragment_unnamed_9.x = clamp(fragment_unnamed_9.x, 0.0f, 1.0f);
				fragment_unnamed_34 = (fragment_unnamed_9.x * (-2.0f)) + 3.0f;
				fragment_unnamed_9.x *= fragment_unnamed_9.x;
				fragment_unnamed_78 = fragment_unnamed_9.x * fragment_unnamed_34;
				fragment_unnamed_83 = _DepthOfFieldTex.Sample(sampler_DepthOfFieldTex, fragment_input_0);
				fragment_unnamed_9.x = (fragment_unnamed_34 * fragment_unnamed_9.x) + fragment_unnamed_83.w;
				fragment_unnamed_9.x = ((-fragment_unnamed_78) * fragment_unnamed_83.w) + fragment_unnamed_9.x;
				fragment_unnamed_34 = max(fragment_unnamed_83.y, fragment_unnamed_83.x);
				fragment_unnamed_83.w = max(fragment_unnamed_83.z, fragment_unnamed_34);
				fragment_unnamed_117 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_83 += (-fragment_unnamed_117);
				fragment_output_0 = (fragment_unnamed_9.xxxx * fragment_unnamed_83) + fragment_unnamed_117;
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
			Name "Debug Overlay"
			ZTest Always
			ZWrite Off
			Cull Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 1269452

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


			float4 _ZBufferParams;
			float _Distance;
			float _LensCoeff;

			Texture2D<float4> _CameraDepthTexture;
			SamplerState sampler_CameraDepthTexture;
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
			static float fragment_unnamed_42;
			static float4 fragment_unnamed_89;
			static float fragment_unnamed_121;
			static float3 fragment_unnamed_210;
			static bool3 fragment_unnamed_219;

			void frag_main()
			{
				fragment_unnamed_9 = _CameraDepthTexture.Sample(sampler_CameraDepthTexture, fragment_input_0);
				fragment_unnamed_9.x = (_ZBufferParams.z * fragment_unnamed_9.x) + _ZBufferParams.w;
				fragment_unnamed_9.x = 1.0f / fragment_unnamed_9.x;
				fragment_unnamed_42 = fragment_unnamed_9.x + (-_Distance);
				fragment_unnamed_42 *= _LensCoeff;
				fragment_unnamed_9.x = fragment_unnamed_42 / fragment_unnamed_9.x;
				fragment_unnamed_9.x *= 80.0f;
				fragment_unnamed_42 = fragment_unnamed_9.x;
				fragment_unnamed_42 = clamp(fragment_unnamed_42, 0.0f, 1.0f);
				fragment_unnamed_9.x = -fragment_unnamed_9.x;
				fragment_unnamed_9.x = clamp(fragment_unnamed_9.x, 0.0f, 1.0f);
				float4 fragment_unnamed_77 = fragment_unnamed_9;
				float3 fragment_unnamed_82 = (fragment_unnamed_77.xxx * float3(0.0f, 1.0f, 1.0f)) + float3(1.0f, 0.0f, 0.0f);
				fragment_unnamed_9.x = fragment_unnamed_82.x;
				fragment_unnamed_9.z = fragment_unnamed_82.y;
				fragment_unnamed_9.w = fragment_unnamed_82.z;
				float3 fragment_unnamed_95 = (-fragment_unnamed_9.xww) + 0.4000000059604644775390625f.xxx;
				fragment_unnamed_89.x = fragment_unnamed_95.x;
				fragment_unnamed_89.y = fragment_unnamed_95.y;
				fragment_unnamed_89.z = fragment_unnamed_95.z;
				float4 fragment_unnamed_108 = fragment_unnamed_9;
				float3 fragment_unnamed_110 = (fragment_unnamed_42.xxx * fragment_unnamed_89.xyz) + fragment_unnamed_108.xzw;
				fragment_unnamed_9.x = fragment_unnamed_110.x;
				fragment_unnamed_9.y = fragment_unnamed_110.y;
				fragment_unnamed_9.z = fragment_unnamed_110.z;
				fragment_unnamed_89 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_121 = dot(fragment_unnamed_89.xyz, float3(0.21267290413379669189453125f, 0.715152204036712646484375f, 0.072175003588199615478515625f));
				fragment_unnamed_121 += 0.5f;
				float3 fragment_unnamed_139 = (fragment_unnamed_9.xzz * fragment_unnamed_121.xxx) + 0.054999999701976776123046875f.xxx;
				fragment_unnamed_89.x = fragment_unnamed_139.x;
				fragment_unnamed_89.y = fragment_unnamed_139.y;
				fragment_unnamed_89.z = fragment_unnamed_139.z;
				float4 fragment_unnamed_148 = fragment_unnamed_9;
				float3 fragment_unnamed_150 = fragment_unnamed_121.xxx * fragment_unnamed_148.xyz;
				fragment_unnamed_9.x = fragment_unnamed_150.x;
				fragment_unnamed_9.y = fragment_unnamed_150.y;
				fragment_unnamed_9.z = fragment_unnamed_150.z;
				float4 fragment_unnamed_157 = fragment_unnamed_89;
				float3 fragment_unnamed_161 = fragment_unnamed_157.xyz * 0.947867333889007568359375f.xxx;
				fragment_unnamed_89.x = fragment_unnamed_161.x;
				fragment_unnamed_89.y = fragment_unnamed_161.y;
				fragment_unnamed_89.z = fragment_unnamed_161.z;
				float4 fragment_unnamed_168 = fragment_unnamed_89;
				float3 fragment_unnamed_173 = max(abs(fragment_unnamed_168.xyz), 1.1920928955078125e-07f.xxx);
				fragment_unnamed_89.x = fragment_unnamed_173.x;
				fragment_unnamed_89.y = fragment_unnamed_173.y;
				fragment_unnamed_89.z = fragment_unnamed_173.z;
				float4 fragment_unnamed_180 = fragment_unnamed_89;
				float3 fragment_unnamed_182 = log2(fragment_unnamed_180.xyz);
				fragment_unnamed_89.x = fragment_unnamed_182.x;
				fragment_unnamed_89.y = fragment_unnamed_182.y;
				fragment_unnamed_89.z = fragment_unnamed_182.z;
				float4 fragment_unnamed_189 = fragment_unnamed_89;
				float3 fragment_unnamed_193 = fragment_unnamed_189.xyz * 2.400000095367431640625f.xxx;
				fragment_unnamed_89.x = fragment_unnamed_193.x;
				fragment_unnamed_89.y = fragment_unnamed_193.y;
				fragment_unnamed_89.z = fragment_unnamed_193.z;
				float4 fragment_unnamed_200 = fragment_unnamed_89;
				float3 fragment_unnamed_202 = exp2(fragment_unnamed_200.xyz);
				fragment_unnamed_89.x = fragment_unnamed_202.x;
				fragment_unnamed_89.y = fragment_unnamed_202.y;
				fragment_unnamed_89.z = fragment_unnamed_202.z;
				fragment_unnamed_210 = fragment_unnamed_9.xzz * 0.077399380505084991455078125f.xxx;
				fragment_unnamed_219 = bool4(float4(0.040449999272823333740234375f, 0.040449999272823333740234375f, 0.040449999272823333740234375f, 0.0f).x >= fragment_unnamed_9.xyzx.x, float4(0.040449999272823333740234375f, 0.040449999272823333740234375f, 0.040449999272823333740234375f, 0.0f).y >= fragment_unnamed_9.xyzx.y, float4(0.040449999272823333740234375f, 0.040449999272823333740234375f, 0.040449999272823333740234375f, 0.0f).z >= fragment_unnamed_9.xyzx.z, float4(0.040449999272823333740234375f, 0.040449999272823333740234375f, 0.040449999272823333740234375f, 0.0f).w >= fragment_unnamed_9.xyzx.w).xyz;
				float fragment_unnamed_233;
				if (fragment_unnamed_219.x)
				{
					fragment_unnamed_233 = fragment_unnamed_210.x;
				}
				else
				{
					fragment_unnamed_233 = fragment_unnamed_89.x;
				}
				fragment_output_0.x = fragment_unnamed_233;
				float fragment_unnamed_246;
				if (fragment_unnamed_219.y)
				{
					fragment_unnamed_246 = fragment_unnamed_210.y;
				}
				else
				{
					fragment_unnamed_246 = fragment_unnamed_89.y;
				}
				fragment_output_0.y = fragment_unnamed_246;
				float fragment_unnamed_258;
				if (fragment_unnamed_219.z)
				{
					fragment_unnamed_258 = fragment_unnamed_210.z;
				}
				else
				{
					fragment_unnamed_258 = fragment_unnamed_89.z;
				}
				fragment_output_0.z = fragment_unnamed_258;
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
