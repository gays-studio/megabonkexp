Shader "Hidden/PostProcessing/Bloom"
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
			GpuProgramID 11398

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
			float4 _Params;
			float4 _Threshold;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;
			Texture2D<float4> _AutoExposureTex;
			SamplerState sampler_AutoExposureTex;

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
			static float4 fragment_unnamed_36;
			static float4 fragment_unnamed_67;
			static float4 fragment_unnamed_133;
			static float4 fragment_unnamed_178;
			static float4 fragment_unnamed_194;
			static float fragment_unnamed_355;
			static float fragment_unnamed_361;

			void frag_main()
			{
				fragment_unnamed_9 = (_MainTex_TexelSize.xyxy * float4(-0.5f, -0.5f, 0.5f, -0.5f)) + fragment_input_0.xyxy;
				fragment_unnamed_9 = clamp(fragment_unnamed_9, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_9 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_36 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.xy);
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.zw);
				fragment_unnamed_9 += fragment_unnamed_36;
				fragment_unnamed_36 = (_MainTex_TexelSize.xyxy * float4(-0.5f, 0.5f, 0.5f, 0.5f)) + fragment_input_0.xyxy;
				fragment_unnamed_36 = clamp(fragment_unnamed_36, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_36 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_67 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_36.xy);
				fragment_unnamed_36 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_36.zw);
				fragment_unnamed_9 += fragment_unnamed_67;
				fragment_unnamed_9 = fragment_unnamed_36 + fragment_unnamed_9;
				float2 fragment_unnamed_86 = fragment_input_0 + (-_MainTex_TexelSize.xy);
				fragment_unnamed_36.x = fragment_unnamed_86.x;
				fragment_unnamed_36.y = fragment_unnamed_86.y;
				float4 fragment_unnamed_95 = fragment_unnamed_36;
				float2 fragment_unnamed_99 = clamp(fragment_unnamed_95.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_36.x = fragment_unnamed_99.x;
				fragment_unnamed_36.y = fragment_unnamed_99.y;
				float4 fragment_unnamed_104 = fragment_unnamed_36;
				float2 fragment_unnamed_108 = fragment_unnamed_104.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_36.x = fragment_unnamed_108.x;
				fragment_unnamed_36.y = fragment_unnamed_108.y;
				fragment_unnamed_36 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_36.xy);
				fragment_unnamed_67 = (_MainTex_TexelSize.xyxy * float4(0.0f, -1.0f, 1.0f, -1.0f)) + fragment_input_0.xyxy;
				fragment_unnamed_67 = clamp(fragment_unnamed_67, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_67 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_133 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_67.xy);
				fragment_unnamed_67 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_67.zw);
				fragment_unnamed_67 += fragment_unnamed_133;
				fragment_unnamed_36 += fragment_unnamed_133;
				fragment_unnamed_133.x = fragment_input_0.x;
				fragment_unnamed_133.y = fragment_input_0.y;
				float4 fragment_unnamed_153 = fragment_unnamed_133;
				float2 fragment_unnamed_157 = clamp(fragment_unnamed_153.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_133.x = fragment_unnamed_157.x;
				fragment_unnamed_133.y = fragment_unnamed_157.y;
				float4 fragment_unnamed_162 = fragment_unnamed_133;
				float2 fragment_unnamed_166 = fragment_unnamed_162.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_133.x = fragment_unnamed_166.x;
				fragment_unnamed_133.y = fragment_unnamed_166.y;
				fragment_unnamed_133 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_133.xy);
				fragment_unnamed_36 += fragment_unnamed_133;
				fragment_unnamed_178 = (_MainTex_TexelSize.xyxy * float4(-1.0f, 0.0f, 1.0f, 0.0f)) + fragment_input_0.xyxy;
				fragment_unnamed_178 = clamp(fragment_unnamed_178, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_178 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_194 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_178.xy);
				fragment_unnamed_178 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_178.zw);
				fragment_unnamed_36 += fragment_unnamed_194;
				fragment_unnamed_194 = fragment_unnamed_133 + fragment_unnamed_194;
				fragment_unnamed_36 *= 0.03125f.xxxx;
				fragment_unnamed_9 = (fragment_unnamed_9 * 0.125f.xxxx) + fragment_unnamed_36;
				fragment_unnamed_36 = fragment_unnamed_67 + fragment_unnamed_178;
				fragment_unnamed_67 = fragment_unnamed_133 + fragment_unnamed_178;
				fragment_unnamed_36 = fragment_unnamed_133 + fragment_unnamed_36;
				fragment_unnamed_9 = (fragment_unnamed_36 * 0.03125f.xxxx) + fragment_unnamed_9;
				fragment_unnamed_36 = (_MainTex_TexelSize.xyxy * float4(-1.0f, 1.0f, 0.0f, 1.0f)) + fragment_input_0.xyxy;
				fragment_unnamed_36 = clamp(fragment_unnamed_36, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_36 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_133 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_36.zw);
				fragment_unnamed_36 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_36.xy);
				fragment_unnamed_178 = fragment_unnamed_133 + fragment_unnamed_194;
				fragment_unnamed_36 += fragment_unnamed_178;
				fragment_unnamed_9 = (fragment_unnamed_36 * 0.03125f.xxxx) + fragment_unnamed_9;
				float2 fragment_unnamed_268 = fragment_input_0 + _MainTex_TexelSize.xy;
				fragment_unnamed_36.x = fragment_unnamed_268.x;
				fragment_unnamed_36.y = fragment_unnamed_268.y;
				float4 fragment_unnamed_273 = fragment_unnamed_36;
				float2 fragment_unnamed_277 = clamp(fragment_unnamed_273.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_36.x = fragment_unnamed_277.x;
				fragment_unnamed_36.y = fragment_unnamed_277.y;
				float4 fragment_unnamed_282 = fragment_unnamed_36;
				float2 fragment_unnamed_286 = fragment_unnamed_282.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_36.x = fragment_unnamed_286.x;
				fragment_unnamed_36.y = fragment_unnamed_286.y;
				fragment_unnamed_36 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_36.xy);
				fragment_unnamed_36 += fragment_unnamed_67;
				fragment_unnamed_36 = fragment_unnamed_133 + fragment_unnamed_36;
				fragment_unnamed_9 = (fragment_unnamed_36 * 0.03125f.xxxx) + fragment_unnamed_9;
				fragment_unnamed_9 = min(fragment_unnamed_9, 65504.0f.xxxx);
				fragment_unnamed_36 = _AutoExposureTex.Sample(sampler_AutoExposureTex, fragment_input_0);
				fragment_unnamed_9 *= fragment_unnamed_36.xxxx;
				fragment_unnamed_9 = min(fragment_unnamed_9, _Params.xxxx);
				fragment_unnamed_36.x = max(fragment_unnamed_9.y, fragment_unnamed_9.x);
				fragment_unnamed_36.x = max(fragment_unnamed_9.z, fragment_unnamed_36.x);
				float4 fragment_unnamed_335 = fragment_unnamed_36;
				float2 fragment_unnamed_341 = fragment_unnamed_335.xx + (-_Threshold.yx);
				fragment_unnamed_36.y = fragment_unnamed_341.x;
				fragment_unnamed_36.z = fragment_unnamed_341.y;
				float4 fragment_unnamed_346 = fragment_unnamed_36;
				float2 fragment_unnamed_350 = max(fragment_unnamed_346.xy, float2(9.9999997473787516355514526367188e-05f, 0.0f));
				fragment_unnamed_36.x = fragment_unnamed_350.x;
				fragment_unnamed_36.y = fragment_unnamed_350.y;
				fragment_unnamed_355 = min(fragment_unnamed_36.y, _Threshold.z);
				fragment_unnamed_361 = fragment_unnamed_355 * _Threshold.w;
				fragment_unnamed_355 *= fragment_unnamed_361;
				fragment_unnamed_355 = max(fragment_unnamed_36.z, fragment_unnamed_355);
				fragment_unnamed_36.x = fragment_unnamed_355 / fragment_unnamed_36.x;
				fragment_output_0 = fragment_unnamed_9 * fragment_unnamed_36.xxxx;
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
			GpuProgramID 101777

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
			float4 _Params;
			float4 _Threshold;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;
			Texture2D<float4> _AutoExposureTex;
			SamplerState sampler_AutoExposureTex;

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
			static float4 fragment_unnamed_35;
			static float4 fragment_unnamed_66;
			static float fragment_unnamed_139;
			static float fragment_unnamed_145;

			void frag_main()
			{
				fragment_unnamed_9 = (_MainTex_TexelSize.xyxy * float4(-1.0f, -1.0f, 1.0f, -1.0f)) + fragment_input_0.xyxy;
				fragment_unnamed_9 = clamp(fragment_unnamed_9, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_9 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_35 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.xy);
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.zw);
				fragment_unnamed_9 += fragment_unnamed_35;
				fragment_unnamed_35 = (_MainTex_TexelSize.xyxy * float4(-1.0f, 1.0f, 1.0f, 1.0f)) + fragment_input_0.xyxy;
				fragment_unnamed_35 = clamp(fragment_unnamed_35, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_35 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_66 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_35.xy);
				fragment_unnamed_35 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_35.zw);
				fragment_unnamed_9 += fragment_unnamed_66;
				fragment_unnamed_9 = fragment_unnamed_35 + fragment_unnamed_9;
				fragment_unnamed_9 *= 0.25f.xxxx;
				fragment_unnamed_9 = min(fragment_unnamed_9, 65504.0f.xxxx);
				fragment_unnamed_35 = _AutoExposureTex.Sample(sampler_AutoExposureTex, fragment_input_0);
				fragment_unnamed_9 *= fragment_unnamed_35.xxxx;
				fragment_unnamed_9 = min(fragment_unnamed_9, _Params.xxxx);
				fragment_unnamed_35.x = max(fragment_unnamed_9.y, fragment_unnamed_9.x);
				fragment_unnamed_35.x = max(fragment_unnamed_9.z, fragment_unnamed_35.x);
				float4 fragment_unnamed_119 = fragment_unnamed_35;
				float2 fragment_unnamed_125 = fragment_unnamed_119.xx + (-_Threshold.yx);
				fragment_unnamed_35.y = fragment_unnamed_125.x;
				fragment_unnamed_35.z = fragment_unnamed_125.y;
				float4 fragment_unnamed_130 = fragment_unnamed_35;
				float2 fragment_unnamed_134 = max(fragment_unnamed_130.xy, float2(9.9999997473787516355514526367188e-05f, 0.0f));
				fragment_unnamed_35.x = fragment_unnamed_134.x;
				fragment_unnamed_35.y = fragment_unnamed_134.y;
				fragment_unnamed_139 = min(fragment_unnamed_35.y, _Threshold.z);
				fragment_unnamed_145 = fragment_unnamed_139 * _Threshold.w;
				fragment_unnamed_139 *= fragment_unnamed_145;
				fragment_unnamed_139 = max(fragment_unnamed_35.z, fragment_unnamed_139);
				fragment_unnamed_35.x = fragment_unnamed_139 / fragment_unnamed_35.x;
				fragment_output_0 = fragment_unnamed_9 * fragment_unnamed_35.xxxx;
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
			GpuProgramID 170092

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
			static float4 fragment_unnamed_36;
			static float4 fragment_unnamed_67;
			static float4 fragment_unnamed_133;
			static float4 fragment_unnamed_178;
			static float4 fragment_unnamed_194;

			void frag_main()
			{
				fragment_unnamed_9 = (_MainTex_TexelSize.xyxy * float4(-0.5f, -0.5f, 0.5f, -0.5f)) + fragment_input_0.xyxy;
				fragment_unnamed_9 = clamp(fragment_unnamed_9, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_9 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_36 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.xy);
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.zw);
				fragment_unnamed_9 += fragment_unnamed_36;
				fragment_unnamed_36 = (_MainTex_TexelSize.xyxy * float4(-0.5f, 0.5f, 0.5f, 0.5f)) + fragment_input_0.xyxy;
				fragment_unnamed_36 = clamp(fragment_unnamed_36, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_36 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_67 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_36.xy);
				fragment_unnamed_36 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_36.zw);
				fragment_unnamed_9 += fragment_unnamed_67;
				fragment_unnamed_9 = fragment_unnamed_36 + fragment_unnamed_9;
				float2 fragment_unnamed_86 = fragment_input_0 + (-_MainTex_TexelSize.xy);
				fragment_unnamed_36.x = fragment_unnamed_86.x;
				fragment_unnamed_36.y = fragment_unnamed_86.y;
				float4 fragment_unnamed_95 = fragment_unnamed_36;
				float2 fragment_unnamed_99 = clamp(fragment_unnamed_95.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_36.x = fragment_unnamed_99.x;
				fragment_unnamed_36.y = fragment_unnamed_99.y;
				float4 fragment_unnamed_104 = fragment_unnamed_36;
				float2 fragment_unnamed_108 = fragment_unnamed_104.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_36.x = fragment_unnamed_108.x;
				fragment_unnamed_36.y = fragment_unnamed_108.y;
				fragment_unnamed_36 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_36.xy);
				fragment_unnamed_67 = (_MainTex_TexelSize.xyxy * float4(0.0f, -1.0f, 1.0f, -1.0f)) + fragment_input_0.xyxy;
				fragment_unnamed_67 = clamp(fragment_unnamed_67, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_67 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_133 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_67.xy);
				fragment_unnamed_67 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_67.zw);
				fragment_unnamed_67 += fragment_unnamed_133;
				fragment_unnamed_36 += fragment_unnamed_133;
				fragment_unnamed_133.x = fragment_input_0.x;
				fragment_unnamed_133.y = fragment_input_0.y;
				float4 fragment_unnamed_153 = fragment_unnamed_133;
				float2 fragment_unnamed_157 = clamp(fragment_unnamed_153.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_133.x = fragment_unnamed_157.x;
				fragment_unnamed_133.y = fragment_unnamed_157.y;
				float4 fragment_unnamed_162 = fragment_unnamed_133;
				float2 fragment_unnamed_166 = fragment_unnamed_162.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_133.x = fragment_unnamed_166.x;
				fragment_unnamed_133.y = fragment_unnamed_166.y;
				fragment_unnamed_133 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_133.xy);
				fragment_unnamed_36 += fragment_unnamed_133;
				fragment_unnamed_178 = (_MainTex_TexelSize.xyxy * float4(-1.0f, 0.0f, 1.0f, 0.0f)) + fragment_input_0.xyxy;
				fragment_unnamed_178 = clamp(fragment_unnamed_178, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_178 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_194 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_178.xy);
				fragment_unnamed_178 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_178.zw);
				fragment_unnamed_36 += fragment_unnamed_194;
				fragment_unnamed_194 = fragment_unnamed_133 + fragment_unnamed_194;
				fragment_unnamed_36 *= 0.03125f.xxxx;
				fragment_unnamed_9 = (fragment_unnamed_9 * 0.125f.xxxx) + fragment_unnamed_36;
				fragment_unnamed_36 = fragment_unnamed_67 + fragment_unnamed_178;
				fragment_unnamed_67 = fragment_unnamed_133 + fragment_unnamed_178;
				fragment_unnamed_36 = fragment_unnamed_133 + fragment_unnamed_36;
				fragment_unnamed_9 = (fragment_unnamed_36 * 0.03125f.xxxx) + fragment_unnamed_9;
				fragment_unnamed_36 = (_MainTex_TexelSize.xyxy * float4(-1.0f, 1.0f, 0.0f, 1.0f)) + fragment_input_0.xyxy;
				fragment_unnamed_36 = clamp(fragment_unnamed_36, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_36 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_133 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_36.zw);
				fragment_unnamed_36 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_36.xy);
				fragment_unnamed_178 = fragment_unnamed_133 + fragment_unnamed_194;
				fragment_unnamed_36 += fragment_unnamed_178;
				fragment_unnamed_9 = (fragment_unnamed_36 * 0.03125f.xxxx) + fragment_unnamed_9;
				float2 fragment_unnamed_268 = fragment_input_0 + _MainTex_TexelSize.xy;
				fragment_unnamed_36.x = fragment_unnamed_268.x;
				fragment_unnamed_36.y = fragment_unnamed_268.y;
				float4 fragment_unnamed_273 = fragment_unnamed_36;
				float2 fragment_unnamed_277 = clamp(fragment_unnamed_273.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_36.x = fragment_unnamed_277.x;
				fragment_unnamed_36.y = fragment_unnamed_277.y;
				float4 fragment_unnamed_282 = fragment_unnamed_36;
				float2 fragment_unnamed_286 = fragment_unnamed_282.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_36.x = fragment_unnamed_286.x;
				fragment_unnamed_36.y = fragment_unnamed_286.y;
				fragment_unnamed_36 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_36.xy);
				fragment_unnamed_36 += fragment_unnamed_67;
				fragment_unnamed_36 = fragment_unnamed_133 + fragment_unnamed_36;
				fragment_output_0 = (fragment_unnamed_36 * 0.03125f.xxxx) + fragment_unnamed_9;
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
			GpuProgramID 251977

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
			static float4 fragment_unnamed_35;
			static float4 fragment_unnamed_66;

			void frag_main()
			{
				fragment_unnamed_9 = (_MainTex_TexelSize.xyxy * float4(-1.0f, -1.0f, 1.0f, -1.0f)) + fragment_input_0.xyxy;
				fragment_unnamed_9 = clamp(fragment_unnamed_9, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_9 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_35 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.xy);
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.zw);
				fragment_unnamed_9 += fragment_unnamed_35;
				fragment_unnamed_35 = (_MainTex_TexelSize.xyxy * float4(-1.0f, 1.0f, 1.0f, 1.0f)) + fragment_input_0.xyxy;
				fragment_unnamed_35 = clamp(fragment_unnamed_35, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_35 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_66 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_35.xy);
				fragment_unnamed_35 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_35.zw);
				fragment_unnamed_9 += fragment_unnamed_66;
				fragment_unnamed_9 = fragment_unnamed_35 + fragment_unnamed_9;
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
			ZTest Always
			ZWrite Off
			Cull Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 310073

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
			float _SampleScale;
			float4 _MainTex_TexelSize;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;
			Texture2D<float4> _BloomTex;
			SamplerState sampler_BloomTex;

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
			static float4 fragment_unnamed_52;
			static float4 fragment_unnamed_65;
			static float4 fragment_unnamed_72;
			static float4 fragment_unnamed_90;
			static float4 fragment_unnamed_154;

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
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.xy);
				fragment_unnamed_52.x = 1.0f;
				fragment_unnamed_52.z = _SampleScale;
				fragment_unnamed_52 = fragment_unnamed_52.xxzz * _MainTex_TexelSize.xyxy;
				fragment_unnamed_65.z = -1.0f;
				fragment_unnamed_65.w = 0.0f;
				fragment_unnamed_65.x = _SampleScale;
				fragment_unnamed_72 = ((-fragment_unnamed_52.xywy) * fragment_unnamed_65.xxwx) + fragment_input_0.xyxy;
				fragment_unnamed_72 = clamp(fragment_unnamed_72, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_72 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_90 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_72.xy);
				fragment_unnamed_72 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_72.zw);
				fragment_unnamed_72 = (fragment_unnamed_72 * 2.0f.xxxx) + fragment_unnamed_90;
				float2 fragment_unnamed_112 = ((-fragment_unnamed_52.zy) * fragment_unnamed_65.zx) + fragment_input_0;
				fragment_unnamed_90.x = fragment_unnamed_112.x;
				fragment_unnamed_90.y = fragment_unnamed_112.y;
				float4 fragment_unnamed_117 = fragment_unnamed_90;
				float2 fragment_unnamed_121 = clamp(fragment_unnamed_117.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_90.x = fragment_unnamed_121.x;
				fragment_unnamed_90.y = fragment_unnamed_121.y;
				float4 fragment_unnamed_126 = fragment_unnamed_90;
				float2 fragment_unnamed_130 = fragment_unnamed_126.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_90.x = fragment_unnamed_130.x;
				fragment_unnamed_90.y = fragment_unnamed_130.y;
				fragment_unnamed_90 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_90.xy);
				fragment_unnamed_72 += fragment_unnamed_90;
				fragment_unnamed_90 = (fragment_unnamed_52.zwxw * fragment_unnamed_65.zwxw) + fragment_input_0.xyxy;
				fragment_unnamed_90 = clamp(fragment_unnamed_90, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_154 = (fragment_unnamed_52.zywy * fragment_unnamed_65.zxwx) + fragment_input_0.xyxy;
				fragment_unnamed_154 = clamp(fragment_unnamed_154, 0.0f.xxxx, 1.0f.xxxx);
				float4 fragment_unnamed_167 = fragment_unnamed_52;
				float2 fragment_unnamed_173 = (fragment_unnamed_167.xy * fragment_unnamed_65.xx) + fragment_input_0;
				fragment_unnamed_52.x = fragment_unnamed_173.x;
				fragment_unnamed_52.y = fragment_unnamed_173.y;
				float4 fragment_unnamed_178 = fragment_unnamed_52;
				float2 fragment_unnamed_182 = clamp(fragment_unnamed_178.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_52.x = fragment_unnamed_182.x;
				fragment_unnamed_52.y = fragment_unnamed_182.y;
				float4 fragment_unnamed_187 = fragment_unnamed_52;
				float2 fragment_unnamed_191 = fragment_unnamed_187.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_52.x = fragment_unnamed_191.x;
				fragment_unnamed_52.y = fragment_unnamed_191.y;
				fragment_unnamed_52 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_52.xy);
				fragment_unnamed_65 = fragment_unnamed_154 * _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_90 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_154 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_90.xy);
				fragment_unnamed_90 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_90.zw);
				fragment_unnamed_72 = (fragment_unnamed_154 * 2.0f.xxxx) + fragment_unnamed_72;
				fragment_unnamed_9 = (fragment_unnamed_9 * 4.0f.xxxx) + fragment_unnamed_72;
				fragment_unnamed_9 = (fragment_unnamed_90 * 2.0f.xxxx) + fragment_unnamed_9;
				fragment_unnamed_72 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_65.xy);
				fragment_unnamed_65 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_65.zw);
				fragment_unnamed_9 += fragment_unnamed_72;
				fragment_unnamed_9 = (fragment_unnamed_65 * 2.0f.xxxx) + fragment_unnamed_9;
				fragment_unnamed_9 = fragment_unnamed_52 + fragment_unnamed_9;
				fragment_unnamed_52 = _BloomTex.Sample(sampler_BloomTex, fragment_input_1);
				fragment_output_0 = (fragment_unnamed_9 * 0.0625f.xxxx) + fragment_unnamed_52;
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
			GpuProgramID 363474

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
			float _SampleScale;
			float _RenderViewportScaleFactor;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;
			Texture2D<float4> _BloomTex;
			SamplerState sampler_BloomTex;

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
			static float4 fragment_unnamed_18;
			static float4 fragment_unnamed_28;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex_TexelSize.xyxy * float4(-1.0f, -1.0f, 1.0f, 1.0f);
				fragment_unnamed_18.x = _SampleScale * 0.5f;
				fragment_unnamed_28 = (fragment_unnamed_9.xyzy * fragment_unnamed_18.xxxx) + fragment_input_0.xyxy;
				fragment_unnamed_28 = clamp(fragment_unnamed_28, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_9 = (fragment_unnamed_9.xwzw * fragment_unnamed_18.xxxx) + fragment_input_0.xyxy;
				fragment_unnamed_9 = clamp(fragment_unnamed_9, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_9 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_18 = fragment_unnamed_28 * _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_28 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_18.xy);
				fragment_unnamed_18 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_18.zw);
				fragment_unnamed_18 += fragment_unnamed_28;
				fragment_unnamed_28 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.xy);
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.zw);
				fragment_unnamed_18 += fragment_unnamed_28;
				fragment_unnamed_9 += fragment_unnamed_18;
				fragment_unnamed_18 = _BloomTex.Sample(sampler_BloomTex, fragment_input_1);
				fragment_output_0 = (fragment_unnamed_9 * 0.25f.xxxx) + fragment_unnamed_18;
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
			GpuProgramID 442770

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
			float4 _Threshold;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;
			Texture2D<float4> _AutoExposureTex;
			SamplerState sampler_AutoExposureTex;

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
			static float4 fragment_unnamed_37;
			static float fragment_unnamed_67;
			static float fragment_unnamed_103;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				float4 fragment_unnamed_21 = fragment_unnamed_9;
				float3 fragment_unnamed_25 = min(fragment_unnamed_21.xyz, 65504.0f.xxx);
				fragment_unnamed_9.x = fragment_unnamed_25.x;
				fragment_unnamed_9.y = fragment_unnamed_25.y;
				fragment_unnamed_9.z = fragment_unnamed_25.z;
				fragment_unnamed_37 = _AutoExposureTex.Sample(sampler_AutoExposureTex, fragment_input_1);
				float4 fragment_unnamed_43 = fragment_unnamed_9;
				float3 fragment_unnamed_47 = fragment_unnamed_43.xyz * fragment_unnamed_37.xxx;
				fragment_unnamed_9.x = fragment_unnamed_47.x;
				fragment_unnamed_9.y = fragment_unnamed_47.y;
				fragment_unnamed_9.z = fragment_unnamed_47.z;
				float4 fragment_unnamed_54 = fragment_unnamed_9;
				float3 fragment_unnamed_60 = min(fragment_unnamed_54.xyz, _Params.xxx);
				fragment_unnamed_9.x = fragment_unnamed_60.x;
				fragment_unnamed_9.y = fragment_unnamed_60.y;
				fragment_unnamed_9.z = fragment_unnamed_60.z;
				fragment_unnamed_67 = max(fragment_unnamed_9.y, fragment_unnamed_9.x);
				fragment_unnamed_67 = max(fragment_unnamed_9.z, fragment_unnamed_67);
				float2 fragment_unnamed_83 = fragment_unnamed_67.xx + (-_Threshold.yx);
				fragment_unnamed_37.x = fragment_unnamed_83.x;
				fragment_unnamed_37.y = fragment_unnamed_83.y;
				fragment_unnamed_67 = max(fragment_unnamed_67, 9.9999997473787516355514526367188e-05f);
				fragment_unnamed_37.x = max(fragment_unnamed_37.x, 0.0f);
				fragment_unnamed_37.x = min(fragment_unnamed_37.x, _Threshold.z);
				fragment_unnamed_103 = fragment_unnamed_37.x * _Threshold.w;
				fragment_unnamed_37.x *= fragment_unnamed_103;
				fragment_unnamed_37.x = max(fragment_unnamed_37.y, fragment_unnamed_37.x);
				fragment_unnamed_67 = fragment_unnamed_37.x / fragment_unnamed_67;
				float3 fragment_unnamed_131 = fragment_unnamed_67.xxx * fragment_unnamed_9.xyz;
				fragment_output_0.x = fragment_unnamed_131.x;
				fragment_output_0.y = fragment_unnamed_131.y;
				fragment_output_0.z = fragment_unnamed_131.z;
				fragment_output_0.w = 1.0f;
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
			GpuProgramID 502013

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
			float _SampleScale;
			float4 _MainTex_TexelSize;
			float4 _ColorIntensity;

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
			static float4 fragment_unnamed_52;
			static float4 fragment_unnamed_65;
			static float4 fragment_unnamed_72;
			static float4 fragment_unnamed_90;
			static float4 fragment_unnamed_171;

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
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.xy);
				fragment_unnamed_52.x = 1.0f;
				fragment_unnamed_52.z = _SampleScale;
				fragment_unnamed_52 = fragment_unnamed_52.xxzz * _MainTex_TexelSize.xyxy;
				fragment_unnamed_65.z = -1.0f;
				fragment_unnamed_65.w = 0.0f;
				fragment_unnamed_65.x = _SampleScale;
				fragment_unnamed_72 = ((-fragment_unnamed_52.xywy) * fragment_unnamed_65.xxwx) + fragment_input_0.xyxy;
				fragment_unnamed_72 = clamp(fragment_unnamed_72, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_72 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_90 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_72.xy);
				fragment_unnamed_72 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_72.zw);
				float4 fragment_unnamed_100 = fragment_unnamed_72;
				float3 fragment_unnamed_107 = (fragment_unnamed_100.xyz * 2.0f.xxx) + fragment_unnamed_90.xyz;
				fragment_unnamed_72.x = fragment_unnamed_107.x;
				fragment_unnamed_72.y = fragment_unnamed_107.y;
				fragment_unnamed_72.z = fragment_unnamed_107.z;
				float2 fragment_unnamed_121 = ((-fragment_unnamed_52.zy) * fragment_unnamed_65.zx) + fragment_input_0;
				fragment_unnamed_90.x = fragment_unnamed_121.x;
				fragment_unnamed_90.y = fragment_unnamed_121.y;
				float4 fragment_unnamed_126 = fragment_unnamed_90;
				float2 fragment_unnamed_130 = clamp(fragment_unnamed_126.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_90.x = fragment_unnamed_130.x;
				fragment_unnamed_90.y = fragment_unnamed_130.y;
				float4 fragment_unnamed_135 = fragment_unnamed_90;
				float2 fragment_unnamed_139 = fragment_unnamed_135.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_90.x = fragment_unnamed_139.x;
				fragment_unnamed_90.y = fragment_unnamed_139.y;
				fragment_unnamed_90 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_90.xy);
				float4 fragment_unnamed_148 = fragment_unnamed_72;
				float3 fragment_unnamed_152 = fragment_unnamed_148.xyz + fragment_unnamed_90.xyz;
				fragment_unnamed_72.x = fragment_unnamed_152.x;
				fragment_unnamed_72.y = fragment_unnamed_152.y;
				fragment_unnamed_72.z = fragment_unnamed_152.z;
				fragment_unnamed_90 = (fragment_unnamed_52.zwxw * fragment_unnamed_65.zwxw) + fragment_input_0.xyxy;
				fragment_unnamed_90 = clamp(fragment_unnamed_90, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_171 = (fragment_unnamed_52.zywy * fragment_unnamed_65.zxwx) + fragment_input_0.xyxy;
				fragment_unnamed_171 = clamp(fragment_unnamed_171, 0.0f.xxxx, 1.0f.xxxx);
				float4 fragment_unnamed_184 = fragment_unnamed_52;
				float2 fragment_unnamed_190 = (fragment_unnamed_184.xy * fragment_unnamed_65.xx) + fragment_input_0;
				fragment_unnamed_52.x = fragment_unnamed_190.x;
				fragment_unnamed_52.y = fragment_unnamed_190.y;
				float4 fragment_unnamed_195 = fragment_unnamed_52;
				float2 fragment_unnamed_199 = clamp(fragment_unnamed_195.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_52.x = fragment_unnamed_199.x;
				fragment_unnamed_52.y = fragment_unnamed_199.y;
				float4 fragment_unnamed_204 = fragment_unnamed_52;
				float2 fragment_unnamed_208 = fragment_unnamed_204.xy * _RenderViewportScaleFactor.xx;
				fragment_unnamed_52.x = fragment_unnamed_208.x;
				fragment_unnamed_52.y = fragment_unnamed_208.y;
				fragment_unnamed_52 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_52.xy);
				fragment_unnamed_65 = fragment_unnamed_171 * _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_90 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_171 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_90.xy);
				fragment_unnamed_90 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_90.zw);
				float4 fragment_unnamed_236 = fragment_unnamed_72;
				float3 fragment_unnamed_238 = (fragment_unnamed_171.xyz * 2.0f.xxx) + fragment_unnamed_236.xyz;
				fragment_unnamed_72.x = fragment_unnamed_238.x;
				fragment_unnamed_72.y = fragment_unnamed_238.y;
				fragment_unnamed_72.z = fragment_unnamed_238.z;
				float4 fragment_unnamed_245 = fragment_unnamed_9;
				float3 fragment_unnamed_252 = (fragment_unnamed_245.xyz * 4.0f.xxx) + fragment_unnamed_72.xyz;
				fragment_unnamed_9.x = fragment_unnamed_252.x;
				fragment_unnamed_9.y = fragment_unnamed_252.y;
				fragment_unnamed_9.z = fragment_unnamed_252.z;
				float4 fragment_unnamed_262 = fragment_unnamed_9;
				float3 fragment_unnamed_264 = (fragment_unnamed_90.xyz * 2.0f.xxx) + fragment_unnamed_262.xyz;
				fragment_unnamed_9.x = fragment_unnamed_264.x;
				fragment_unnamed_9.y = fragment_unnamed_264.y;
				fragment_unnamed_9.z = fragment_unnamed_264.z;
				fragment_unnamed_72 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_65.xy);
				fragment_unnamed_65 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_65.zw);
				float4 fragment_unnamed_279 = fragment_unnamed_9;
				float3 fragment_unnamed_283 = fragment_unnamed_279.xyz + fragment_unnamed_72.xyz;
				fragment_unnamed_9.x = fragment_unnamed_283.x;
				fragment_unnamed_9.y = fragment_unnamed_283.y;
				fragment_unnamed_9.z = fragment_unnamed_283.z;
				float4 fragment_unnamed_293 = fragment_unnamed_9;
				float3 fragment_unnamed_295 = (fragment_unnamed_65.xyz * 2.0f.xxx) + fragment_unnamed_293.xyz;
				fragment_unnamed_9.x = fragment_unnamed_295.x;
				fragment_unnamed_9.y = fragment_unnamed_295.y;
				fragment_unnamed_9.z = fragment_unnamed_295.z;
				float4 fragment_unnamed_304 = fragment_unnamed_9;
				float3 fragment_unnamed_306 = fragment_unnamed_52.xyz + fragment_unnamed_304.xyz;
				fragment_unnamed_9.x = fragment_unnamed_306.x;
				fragment_unnamed_9.y = fragment_unnamed_306.y;
				fragment_unnamed_9.z = fragment_unnamed_306.z;
				float4 fragment_unnamed_313 = fragment_unnamed_9;
				float3 fragment_unnamed_317 = fragment_unnamed_313.xyz * 0.0625f.xxx;
				fragment_unnamed_9.x = fragment_unnamed_317.x;
				fragment_unnamed_9.y = fragment_unnamed_317.y;
				fragment_unnamed_9.z = fragment_unnamed_317.z;
				float4 fragment_unnamed_324 = fragment_unnamed_9;
				float3 fragment_unnamed_329 = fragment_unnamed_324.xyz * _ColorIntensity.www;
				fragment_unnamed_9.x = fragment_unnamed_329.x;
				fragment_unnamed_9.y = fragment_unnamed_329.y;
				fragment_unnamed_9.z = fragment_unnamed_329.z;
				float3 fragment_unnamed_342 = fragment_unnamed_9.xyz * _ColorIntensity.xyz;
				fragment_output_0.x = fragment_unnamed_342.x;
				fragment_output_0.y = fragment_unnamed_342.y;
				fragment_output_0.z = fragment_unnamed_342.z;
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
			GpuProgramID 541095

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
			float _SampleScale;
			float _RenderViewportScaleFactor;
			float4 _ColorIntensity;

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
			static float4 fragment_unnamed_18;
			static float4 fragment_unnamed_28;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex_TexelSize.xyxy * float4(-1.0f, -1.0f, 1.0f, 1.0f);
				fragment_unnamed_18.x = _SampleScale * 0.5f;
				fragment_unnamed_28 = (fragment_unnamed_9.xyzy * fragment_unnamed_18.xxxx) + fragment_input_0.xyxy;
				fragment_unnamed_28 = clamp(fragment_unnamed_28, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_9 = (fragment_unnamed_9.xwzw * fragment_unnamed_18.xxxx) + fragment_input_0.xyxy;
				fragment_unnamed_9 = clamp(fragment_unnamed_9, 0.0f.xxxx, 1.0f.xxxx);
				fragment_unnamed_9 *= _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_18 = fragment_unnamed_28 * _RenderViewportScaleFactor.xxxx;
				fragment_unnamed_28 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_18.xy);
				fragment_unnamed_18 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_18.zw);
				float4 fragment_unnamed_79 = fragment_unnamed_18;
				float3 fragment_unnamed_83 = fragment_unnamed_79.xyz + fragment_unnamed_28.xyz;
				fragment_unnamed_18.x = fragment_unnamed_83.x;
				fragment_unnamed_18.y = fragment_unnamed_83.y;
				fragment_unnamed_18.z = fragment_unnamed_83.z;
				fragment_unnamed_28 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.xy);
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.zw);
				float4 fragment_unnamed_100 = fragment_unnamed_18;
				float3 fragment_unnamed_104 = fragment_unnamed_100.xyz + fragment_unnamed_28.xyz;
				fragment_unnamed_18.x = fragment_unnamed_104.x;
				fragment_unnamed_18.y = fragment_unnamed_104.y;
				fragment_unnamed_18.z = fragment_unnamed_104.z;
				float4 fragment_unnamed_111 = fragment_unnamed_9;
				float3 fragment_unnamed_115 = fragment_unnamed_111.xyz + fragment_unnamed_18.xyz;
				fragment_unnamed_9.x = fragment_unnamed_115.x;
				fragment_unnamed_9.y = fragment_unnamed_115.y;
				fragment_unnamed_9.z = fragment_unnamed_115.z;
				float4 fragment_unnamed_122 = fragment_unnamed_9;
				float3 fragment_unnamed_126 = fragment_unnamed_122.xyz * 0.25f.xxx;
				fragment_unnamed_9.x = fragment_unnamed_126.x;
				fragment_unnamed_9.y = fragment_unnamed_126.y;
				fragment_unnamed_9.z = fragment_unnamed_126.z;
				float4 fragment_unnamed_133 = fragment_unnamed_9;
				float3 fragment_unnamed_138 = fragment_unnamed_133.xyz * _ColorIntensity.www;
				fragment_unnamed_9.x = fragment_unnamed_138.x;
				fragment_unnamed_9.y = fragment_unnamed_138.y;
				fragment_unnamed_9.z = fragment_unnamed_138.z;
				float3 fragment_unnamed_151 = fragment_unnamed_9.xyz * _ColorIntensity.xyz;
				fragment_output_0.x = fragment_unnamed_151.x;
				fragment_output_0.y = fragment_unnamed_151.y;
				fragment_output_0.z = fragment_unnamed_151.z;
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
