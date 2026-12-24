Shader "Hidden/PostProcessing/SubpixelMorphologicalAntialiasing"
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
			GpuProgramID 42261

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag


			float4 _MainTex_TexelSize;

			static float4 gl_Position;
			static float3 vertex_input_0;
			static float2 vertex_output_0;
			static float4 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_output_3;

			struct Vertex_Stage_Input
			{
				float3 vertex_input_0 : POSITION0; // in_POSITION0
			};

			struct Vertex_Stage_Output
			{
				float2 vertex_output_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_2 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_3 : TEXCOORD3; // vs_TEXCOORD3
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
				vertex_output_0 = vertex_unnamed_38;
				vertex_output_1 = (_MainTex_TexelSize.xyxy * float4(-1.0f, 0.0f, 0.0f, -1.0f)) + vertex_unnamed_38.xyxy;
				vertex_output_2 = (_MainTex_TexelSize.xyxy * float4(1.0f, 0.0f, 0.0f, 1.0f)) + vertex_unnamed_38.xyxy;
				vertex_output_3 = (_MainTex_TexelSize.xyxy * float4(-2.0f, 0.0f, 0.0f, -2.0f)) + vertex_unnamed_38.xyxy;
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				vertex_input_0 = stage_input.vertex_input_0;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				stage_output.vertex_output_2 = vertex_output_2;
				stage_output.vertex_output_3 = vertex_output_3;
				return stage_output;
			}


			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float2 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_input_2;
			static float4 fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
				float4 fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float4 fragment_unnamed_20;
			static float3 fragment_unnamed_29;
			static float fragment_unnamed_37;
			static float4 fragment_unnamed_55;
			static float4 fragment_unnamed_60;
			static bool2 fragment_unnamed_89;
			static float2 fragment_unnamed_98;
			static bool fragment_unnamed_113;
			static float4 fragment_unnamed_157;
			static float fragment_unnamed_215;
			static float2 fragment_unnamed_273;
			static bool2 fragment_unnamed_279;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_20 = _MainTex.Sample(sampler_MainTex, fragment_input_1.xy);
				fragment_unnamed_29 = fragment_unnamed_9.xyz + (-fragment_unnamed_20.xyz);
				fragment_unnamed_37 = max(abs(fragment_unnamed_29.y), abs(fragment_unnamed_29.x));
				fragment_unnamed_29.x = max(abs(fragment_unnamed_29.z), fragment_unnamed_37);
				fragment_unnamed_55 = _MainTex.Sample(sampler_MainTex, fragment_input_1.zw);
				float3 fragment_unnamed_66 = fragment_unnamed_9.xyz + (-fragment_unnamed_55.xyz);
				fragment_unnamed_60.x = fragment_unnamed_66.x;
				fragment_unnamed_60.y = fragment_unnamed_66.y;
				fragment_unnamed_60.z = fragment_unnamed_66.z;
				fragment_unnamed_37 = max(abs(fragment_unnamed_60.y), abs(fragment_unnamed_60.x));
				fragment_unnamed_29.y = max(abs(fragment_unnamed_60.z), fragment_unnamed_37);
				fragment_unnamed_89 = bool4(fragment_unnamed_29.xyxy.x >= 0.1500000059604644775390625f.xxxx.x, fragment_unnamed_29.xyxy.y >= 0.1500000059604644775390625f.xxxx.y, fragment_unnamed_29.xyxy.z >= 0.1500000059604644775390625f.xxxx.z, fragment_unnamed_29.xyxy.w >= 0.1500000059604644775390625f.xxxx.w).xy;
				fragment_unnamed_98.x = float(fragment_unnamed_89.x);
				fragment_unnamed_98.y = float(fragment_unnamed_89.y);
				fragment_unnamed_37 = dot(fragment_unnamed_98, 1.0f.xx);
				fragment_unnamed_113 = fragment_unnamed_37 == 0.0f;
				if ((int(fragment_unnamed_113) * (-1)) != 0)
				{
					discard;
				}
				fragment_unnamed_60 = _MainTex.Sample(sampler_MainTex, fragment_input_2.xy);
				float4 fragment_unnamed_134 = fragment_unnamed_60;
				float3 fragment_unnamed_137 = fragment_unnamed_9.xyz + (-fragment_unnamed_134.xyz);
				fragment_unnamed_60.x = fragment_unnamed_137.x;
				fragment_unnamed_60.y = fragment_unnamed_137.y;
				fragment_unnamed_60.z = fragment_unnamed_137.z;
				fragment_unnamed_37 = max(abs(fragment_unnamed_60.y), abs(fragment_unnamed_60.x));
				fragment_unnamed_60.x = max(abs(fragment_unnamed_60.z), fragment_unnamed_37);
				fragment_unnamed_157 = _MainTex.Sample(sampler_MainTex, fragment_input_2.zw);
				float4 fragment_unnamed_162 = fragment_unnamed_9;
				float3 fragment_unnamed_167 = fragment_unnamed_162.xyz + (-fragment_unnamed_157.xyz);
				fragment_unnamed_9.x = fragment_unnamed_167.x;
				fragment_unnamed_9.y = fragment_unnamed_167.y;
				fragment_unnamed_9.z = fragment_unnamed_167.z;
				fragment_unnamed_9.x = max(abs(fragment_unnamed_9.y), abs(fragment_unnamed_9.x));
				fragment_unnamed_60.y = max(abs(fragment_unnamed_9.z), fragment_unnamed_9.x);
				float2 fragment_unnamed_193 = max(fragment_unnamed_29.xy, fragment_unnamed_60.xy);
				fragment_unnamed_9.x = fragment_unnamed_193.x;
				fragment_unnamed_9.y = fragment_unnamed_193.y;
				fragment_unnamed_60 = _MainTex.Sample(sampler_MainTex, fragment_input_3.xy);
				float4 fragment_unnamed_203 = fragment_unnamed_20;
				float3 fragment_unnamed_208 = fragment_unnamed_203.xyz + (-fragment_unnamed_60.xyz);
				fragment_unnamed_20.x = fragment_unnamed_208.x;
				fragment_unnamed_20.y = fragment_unnamed_208.y;
				fragment_unnamed_20.z = fragment_unnamed_208.z;
				fragment_unnamed_215 = max(abs(fragment_unnamed_20.y), abs(fragment_unnamed_20.x));
				fragment_unnamed_20.x = max(abs(fragment_unnamed_20.z), fragment_unnamed_215);
				fragment_unnamed_60 = _MainTex.Sample(sampler_MainTex, fragment_input_3.zw);
				float4 fragment_unnamed_233 = fragment_unnamed_55;
				float3 fragment_unnamed_238 = fragment_unnamed_233.xyz + (-fragment_unnamed_60.xyz);
				fragment_unnamed_55.x = fragment_unnamed_238.x;
				fragment_unnamed_55.y = fragment_unnamed_238.y;
				fragment_unnamed_55.z = fragment_unnamed_238.z;
				fragment_unnamed_215 = max(abs(fragment_unnamed_55.y), abs(fragment_unnamed_55.x));
				fragment_unnamed_20.y = max(abs(fragment_unnamed_55.z), fragment_unnamed_215);
				float4 fragment_unnamed_258 = fragment_unnamed_9;
				float2 fragment_unnamed_262 = max(fragment_unnamed_258.xy, fragment_unnamed_20.xy);
				fragment_unnamed_9.x = fragment_unnamed_262.x;
				fragment_unnamed_9.y = fragment_unnamed_262.y;
				fragment_unnamed_9.x = max(fragment_unnamed_9.y, fragment_unnamed_9.x);
				fragment_unnamed_273 = fragment_unnamed_29.xy + fragment_unnamed_29.xy;
				fragment_unnamed_279 = bool4(fragment_unnamed_273.xyxx.x >= fragment_unnamed_9.xxxx.x, fragment_unnamed_273.xyxx.y >= fragment_unnamed_9.xxxx.y, fragment_unnamed_273.xyxx.z >= fragment_unnamed_9.xxxx.z, fragment_unnamed_273.xyxx.w >= fragment_unnamed_9.xxxx.w).xy;
				fragment_unnamed_9.x = float(fragment_unnamed_279.x);
				fragment_unnamed_9.y = float(fragment_unnamed_279.y);
				float4 fragment_unnamed_294 = fragment_unnamed_9;
				float2 fragment_unnamed_297 = fragment_unnamed_294.xy * fragment_unnamed_98;
				fragment_unnamed_9.x = fragment_unnamed_297.x;
				fragment_unnamed_9.y = fragment_unnamed_297.y;
				fragment_output_0.x = fragment_unnamed_9.xy.x;
				fragment_output_0.y = fragment_unnamed_9.xy.y;
				fragment_output_0.z = 0.0f;
				fragment_output_0.w = 0.0f;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				fragment_input_0 = stage_input.fragment_input_0;
				fragment_input_1 = stage_input.fragment_input_1;
				fragment_input_2 = stage_input.fragment_input_2;
				fragment_input_3 = stage_input.fragment_input_3;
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
			GpuProgramID 99379

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag


			float4 _MainTex_TexelSize;

			static float4 gl_Position;
			static float3 vertex_input_0;
			static float2 vertex_output_0;
			static float4 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_output_3;

			struct Vertex_Stage_Input
			{
				float3 vertex_input_0 : POSITION0; // in_POSITION0
			};

			struct Vertex_Stage_Output
			{
				float2 vertex_output_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_2 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_3 : TEXCOORD3; // vs_TEXCOORD3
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
				vertex_output_0 = vertex_unnamed_38;
				vertex_output_1 = (_MainTex_TexelSize.xyxy * float4(-1.0f, 0.0f, 0.0f, -1.0f)) + vertex_unnamed_38.xyxy;
				vertex_output_2 = (_MainTex_TexelSize.xyxy * float4(1.0f, 0.0f, 0.0f, 1.0f)) + vertex_unnamed_38.xyxy;
				vertex_output_3 = (_MainTex_TexelSize.xyxy * float4(-2.0f, 0.0f, 0.0f, -2.0f)) + vertex_unnamed_38.xyxy;
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				vertex_input_0 = stage_input.vertex_input_0;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				stage_output.vertex_output_2 = vertex_output_2;
				stage_output.vertex_output_3 = vertex_output_3;
				return stage_output;
			}


			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float2 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_input_2;
			static float4 fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
				float4 fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float4 fragment_unnamed_20;
			static float3 fragment_unnamed_29;
			static float fragment_unnamed_37;
			static float4 fragment_unnamed_55;
			static float4 fragment_unnamed_60;
			static bool2 fragment_unnamed_89;
			static float2 fragment_unnamed_98;
			static bool fragment_unnamed_113;
			static float4 fragment_unnamed_157;
			static float fragment_unnamed_215;
			static float2 fragment_unnamed_273;
			static bool2 fragment_unnamed_279;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_20 = _MainTex.Sample(sampler_MainTex, fragment_input_1.xy);
				fragment_unnamed_29 = fragment_unnamed_9.xyz + (-fragment_unnamed_20.xyz);
				fragment_unnamed_37 = max(abs(fragment_unnamed_29.y), abs(fragment_unnamed_29.x));
				fragment_unnamed_29.x = max(abs(fragment_unnamed_29.z), fragment_unnamed_37);
				fragment_unnamed_55 = _MainTex.Sample(sampler_MainTex, fragment_input_1.zw);
				float3 fragment_unnamed_66 = fragment_unnamed_9.xyz + (-fragment_unnamed_55.xyz);
				fragment_unnamed_60.x = fragment_unnamed_66.x;
				fragment_unnamed_60.y = fragment_unnamed_66.y;
				fragment_unnamed_60.z = fragment_unnamed_66.z;
				fragment_unnamed_37 = max(abs(fragment_unnamed_60.y), abs(fragment_unnamed_60.x));
				fragment_unnamed_29.y = max(abs(fragment_unnamed_60.z), fragment_unnamed_37);
				fragment_unnamed_89 = bool4(fragment_unnamed_29.xyxy.x >= 0.100000001490116119384765625f.xxxx.x, fragment_unnamed_29.xyxy.y >= 0.100000001490116119384765625f.xxxx.y, fragment_unnamed_29.xyxy.z >= 0.100000001490116119384765625f.xxxx.z, fragment_unnamed_29.xyxy.w >= 0.100000001490116119384765625f.xxxx.w).xy;
				fragment_unnamed_98.x = float(fragment_unnamed_89.x);
				fragment_unnamed_98.y = float(fragment_unnamed_89.y);
				fragment_unnamed_37 = dot(fragment_unnamed_98, 1.0f.xx);
				fragment_unnamed_113 = fragment_unnamed_37 == 0.0f;
				if ((int(fragment_unnamed_113) * (-1)) != 0)
				{
					discard;
				}
				fragment_unnamed_60 = _MainTex.Sample(sampler_MainTex, fragment_input_2.xy);
				float4 fragment_unnamed_134 = fragment_unnamed_60;
				float3 fragment_unnamed_137 = fragment_unnamed_9.xyz + (-fragment_unnamed_134.xyz);
				fragment_unnamed_60.x = fragment_unnamed_137.x;
				fragment_unnamed_60.y = fragment_unnamed_137.y;
				fragment_unnamed_60.z = fragment_unnamed_137.z;
				fragment_unnamed_37 = max(abs(fragment_unnamed_60.y), abs(fragment_unnamed_60.x));
				fragment_unnamed_60.x = max(abs(fragment_unnamed_60.z), fragment_unnamed_37);
				fragment_unnamed_157 = _MainTex.Sample(sampler_MainTex, fragment_input_2.zw);
				float4 fragment_unnamed_162 = fragment_unnamed_9;
				float3 fragment_unnamed_167 = fragment_unnamed_162.xyz + (-fragment_unnamed_157.xyz);
				fragment_unnamed_9.x = fragment_unnamed_167.x;
				fragment_unnamed_9.y = fragment_unnamed_167.y;
				fragment_unnamed_9.z = fragment_unnamed_167.z;
				fragment_unnamed_9.x = max(abs(fragment_unnamed_9.y), abs(fragment_unnamed_9.x));
				fragment_unnamed_60.y = max(abs(fragment_unnamed_9.z), fragment_unnamed_9.x);
				float2 fragment_unnamed_193 = max(fragment_unnamed_29.xy, fragment_unnamed_60.xy);
				fragment_unnamed_9.x = fragment_unnamed_193.x;
				fragment_unnamed_9.y = fragment_unnamed_193.y;
				fragment_unnamed_60 = _MainTex.Sample(sampler_MainTex, fragment_input_3.xy);
				float4 fragment_unnamed_203 = fragment_unnamed_20;
				float3 fragment_unnamed_208 = fragment_unnamed_203.xyz + (-fragment_unnamed_60.xyz);
				fragment_unnamed_20.x = fragment_unnamed_208.x;
				fragment_unnamed_20.y = fragment_unnamed_208.y;
				fragment_unnamed_20.z = fragment_unnamed_208.z;
				fragment_unnamed_215 = max(abs(fragment_unnamed_20.y), abs(fragment_unnamed_20.x));
				fragment_unnamed_20.x = max(abs(fragment_unnamed_20.z), fragment_unnamed_215);
				fragment_unnamed_60 = _MainTex.Sample(sampler_MainTex, fragment_input_3.zw);
				float4 fragment_unnamed_233 = fragment_unnamed_55;
				float3 fragment_unnamed_238 = fragment_unnamed_233.xyz + (-fragment_unnamed_60.xyz);
				fragment_unnamed_55.x = fragment_unnamed_238.x;
				fragment_unnamed_55.y = fragment_unnamed_238.y;
				fragment_unnamed_55.z = fragment_unnamed_238.z;
				fragment_unnamed_215 = max(abs(fragment_unnamed_55.y), abs(fragment_unnamed_55.x));
				fragment_unnamed_20.y = max(abs(fragment_unnamed_55.z), fragment_unnamed_215);
				float4 fragment_unnamed_258 = fragment_unnamed_9;
				float2 fragment_unnamed_262 = max(fragment_unnamed_258.xy, fragment_unnamed_20.xy);
				fragment_unnamed_9.x = fragment_unnamed_262.x;
				fragment_unnamed_9.y = fragment_unnamed_262.y;
				fragment_unnamed_9.x = max(fragment_unnamed_9.y, fragment_unnamed_9.x);
				fragment_unnamed_273 = fragment_unnamed_29.xy + fragment_unnamed_29.xy;
				fragment_unnamed_279 = bool4(fragment_unnamed_273.xyxx.x >= fragment_unnamed_9.xxxx.x, fragment_unnamed_273.xyxx.y >= fragment_unnamed_9.xxxx.y, fragment_unnamed_273.xyxx.z >= fragment_unnamed_9.xxxx.z, fragment_unnamed_273.xyxx.w >= fragment_unnamed_9.xxxx.w).xy;
				fragment_unnamed_9.x = float(fragment_unnamed_279.x);
				fragment_unnamed_9.y = float(fragment_unnamed_279.y);
				float4 fragment_unnamed_294 = fragment_unnamed_9;
				float2 fragment_unnamed_297 = fragment_unnamed_294.xy * fragment_unnamed_98;
				fragment_unnamed_9.x = fragment_unnamed_297.x;
				fragment_unnamed_9.y = fragment_unnamed_297.y;
				fragment_output_0.x = fragment_unnamed_9.xy.x;
				fragment_output_0.y = fragment_unnamed_9.xy.y;
				fragment_output_0.z = 0.0f;
				fragment_output_0.w = 0.0f;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				fragment_input_0 = stage_input.fragment_input_0;
				fragment_input_1 = stage_input.fragment_input_1;
				fragment_input_2 = stage_input.fragment_input_2;
				fragment_input_3 = stage_input.fragment_input_3;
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
			GpuProgramID 163069

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag


			float4 _MainTex_TexelSize;

			static float4 gl_Position;
			static float3 vertex_input_0;
			static float2 vertex_output_0;
			static float4 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_output_3;

			struct Vertex_Stage_Input
			{
				float3 vertex_input_0 : POSITION0; // in_POSITION0
			};

			struct Vertex_Stage_Output
			{
				float2 vertex_output_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_2 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_3 : TEXCOORD3; // vs_TEXCOORD3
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
				vertex_output_0 = vertex_unnamed_38;
				vertex_output_1 = (_MainTex_TexelSize.xyxy * float4(-1.0f, 0.0f, 0.0f, -1.0f)) + vertex_unnamed_38.xyxy;
				vertex_output_2 = (_MainTex_TexelSize.xyxy * float4(1.0f, 0.0f, 0.0f, 1.0f)) + vertex_unnamed_38.xyxy;
				vertex_output_3 = (_MainTex_TexelSize.xyxy * float4(-2.0f, 0.0f, 0.0f, -2.0f)) + vertex_unnamed_38.xyxy;
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				vertex_input_0 = stage_input.vertex_input_0;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				stage_output.vertex_output_2 = vertex_output_2;
				stage_output.vertex_output_3 = vertex_output_3;
				return stage_output;
			}


			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float2 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_input_2;
			static float4 fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
				float4 fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float4 fragment_unnamed_20;
			static float3 fragment_unnamed_29;
			static float fragment_unnamed_37;
			static float4 fragment_unnamed_55;
			static float4 fragment_unnamed_60;
			static bool2 fragment_unnamed_89;
			static float2 fragment_unnamed_98;
			static bool fragment_unnamed_113;
			static float4 fragment_unnamed_157;
			static float fragment_unnamed_215;
			static float2 fragment_unnamed_273;
			static bool2 fragment_unnamed_279;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_20 = _MainTex.Sample(sampler_MainTex, fragment_input_1.xy);
				fragment_unnamed_29 = fragment_unnamed_9.xyz + (-fragment_unnamed_20.xyz);
				fragment_unnamed_37 = max(abs(fragment_unnamed_29.y), abs(fragment_unnamed_29.x));
				fragment_unnamed_29.x = max(abs(fragment_unnamed_29.z), fragment_unnamed_37);
				fragment_unnamed_55 = _MainTex.Sample(sampler_MainTex, fragment_input_1.zw);
				float3 fragment_unnamed_66 = fragment_unnamed_9.xyz + (-fragment_unnamed_55.xyz);
				fragment_unnamed_60.x = fragment_unnamed_66.x;
				fragment_unnamed_60.y = fragment_unnamed_66.y;
				fragment_unnamed_60.z = fragment_unnamed_66.z;
				fragment_unnamed_37 = max(abs(fragment_unnamed_60.y), abs(fragment_unnamed_60.x));
				fragment_unnamed_29.y = max(abs(fragment_unnamed_60.z), fragment_unnamed_37);
				fragment_unnamed_89 = bool4(fragment_unnamed_29.xyxy.x >= 0.100000001490116119384765625f.xxxx.x, fragment_unnamed_29.xyxy.y >= 0.100000001490116119384765625f.xxxx.y, fragment_unnamed_29.xyxy.z >= 0.100000001490116119384765625f.xxxx.z, fragment_unnamed_29.xyxy.w >= 0.100000001490116119384765625f.xxxx.w).xy;
				fragment_unnamed_98.x = float(fragment_unnamed_89.x);
				fragment_unnamed_98.y = float(fragment_unnamed_89.y);
				fragment_unnamed_37 = dot(fragment_unnamed_98, 1.0f.xx);
				fragment_unnamed_113 = fragment_unnamed_37 == 0.0f;
				if ((int(fragment_unnamed_113) * (-1)) != 0)
				{
					discard;
				}
				fragment_unnamed_60 = _MainTex.Sample(sampler_MainTex, fragment_input_2.xy);
				float4 fragment_unnamed_134 = fragment_unnamed_60;
				float3 fragment_unnamed_137 = fragment_unnamed_9.xyz + (-fragment_unnamed_134.xyz);
				fragment_unnamed_60.x = fragment_unnamed_137.x;
				fragment_unnamed_60.y = fragment_unnamed_137.y;
				fragment_unnamed_60.z = fragment_unnamed_137.z;
				fragment_unnamed_37 = max(abs(fragment_unnamed_60.y), abs(fragment_unnamed_60.x));
				fragment_unnamed_60.x = max(abs(fragment_unnamed_60.z), fragment_unnamed_37);
				fragment_unnamed_157 = _MainTex.Sample(sampler_MainTex, fragment_input_2.zw);
				float4 fragment_unnamed_162 = fragment_unnamed_9;
				float3 fragment_unnamed_167 = fragment_unnamed_162.xyz + (-fragment_unnamed_157.xyz);
				fragment_unnamed_9.x = fragment_unnamed_167.x;
				fragment_unnamed_9.y = fragment_unnamed_167.y;
				fragment_unnamed_9.z = fragment_unnamed_167.z;
				fragment_unnamed_9.x = max(abs(fragment_unnamed_9.y), abs(fragment_unnamed_9.x));
				fragment_unnamed_60.y = max(abs(fragment_unnamed_9.z), fragment_unnamed_9.x);
				float2 fragment_unnamed_193 = max(fragment_unnamed_29.xy, fragment_unnamed_60.xy);
				fragment_unnamed_9.x = fragment_unnamed_193.x;
				fragment_unnamed_9.y = fragment_unnamed_193.y;
				fragment_unnamed_60 = _MainTex.Sample(sampler_MainTex, fragment_input_3.xy);
				float4 fragment_unnamed_203 = fragment_unnamed_20;
				float3 fragment_unnamed_208 = fragment_unnamed_203.xyz + (-fragment_unnamed_60.xyz);
				fragment_unnamed_20.x = fragment_unnamed_208.x;
				fragment_unnamed_20.y = fragment_unnamed_208.y;
				fragment_unnamed_20.z = fragment_unnamed_208.z;
				fragment_unnamed_215 = max(abs(fragment_unnamed_20.y), abs(fragment_unnamed_20.x));
				fragment_unnamed_20.x = max(abs(fragment_unnamed_20.z), fragment_unnamed_215);
				fragment_unnamed_60 = _MainTex.Sample(sampler_MainTex, fragment_input_3.zw);
				float4 fragment_unnamed_233 = fragment_unnamed_55;
				float3 fragment_unnamed_238 = fragment_unnamed_233.xyz + (-fragment_unnamed_60.xyz);
				fragment_unnamed_55.x = fragment_unnamed_238.x;
				fragment_unnamed_55.y = fragment_unnamed_238.y;
				fragment_unnamed_55.z = fragment_unnamed_238.z;
				fragment_unnamed_215 = max(abs(fragment_unnamed_55.y), abs(fragment_unnamed_55.x));
				fragment_unnamed_20.y = max(abs(fragment_unnamed_55.z), fragment_unnamed_215);
				float4 fragment_unnamed_258 = fragment_unnamed_9;
				float2 fragment_unnamed_262 = max(fragment_unnamed_258.xy, fragment_unnamed_20.xy);
				fragment_unnamed_9.x = fragment_unnamed_262.x;
				fragment_unnamed_9.y = fragment_unnamed_262.y;
				fragment_unnamed_9.x = max(fragment_unnamed_9.y, fragment_unnamed_9.x);
				fragment_unnamed_273 = fragment_unnamed_29.xy + fragment_unnamed_29.xy;
				fragment_unnamed_279 = bool4(fragment_unnamed_273.xyxx.x >= fragment_unnamed_9.xxxx.x, fragment_unnamed_273.xyxx.y >= fragment_unnamed_9.xxxx.y, fragment_unnamed_273.xyxx.z >= fragment_unnamed_9.xxxx.z, fragment_unnamed_273.xyxx.w >= fragment_unnamed_9.xxxx.w).xy;
				fragment_unnamed_9.x = float(fragment_unnamed_279.x);
				fragment_unnamed_9.y = float(fragment_unnamed_279.y);
				float4 fragment_unnamed_294 = fragment_unnamed_9;
				float2 fragment_unnamed_297 = fragment_unnamed_294.xy * fragment_unnamed_98;
				fragment_unnamed_9.x = fragment_unnamed_297.x;
				fragment_unnamed_9.y = fragment_unnamed_297.y;
				fragment_output_0.x = fragment_unnamed_9.xy.x;
				fragment_output_0.y = fragment_unnamed_9.xy.y;
				fragment_output_0.z = 0.0f;
				fragment_output_0.w = 0.0f;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				fragment_input_0 = stage_input.fragment_input_0;
				fragment_input_1 = stage_input.fragment_input_1;
				fragment_input_2 = stage_input.fragment_input_2;
				fragment_input_3 = stage_input.fragment_input_3;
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
			GpuProgramID 229021

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag


			float4 _MainTex_TexelSize;

			static float4 gl_Position;
			static float3 vertex_input_0;
			static float2 vertex_output_0;
			static float2 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_output_4;

			struct Vertex_Stage_Input
			{
				float3 vertex_input_0 : POSITION0; // in_POSITION0
			};

			struct Vertex_Stage_Output
			{
				float2 vertex_output_0 : TEXCOORD0; // vs_TEXCOORD0
				float2 vertex_output_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_2 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_3 : TEXCOORD3; // vs_TEXCOORD3
				float4 vertex_output_4 : TEXCOORD4; // vs_TEXCOORD4
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_46;
			static float4 vertex_unnamed_62;

			void vert_main()
			{
				gl_Position.x = vertex_input_0.xy.x;
				gl_Position.y = vertex_input_0.xy.y;
				gl_Position.z = 0.0f;
				gl_Position.w = 1.0f;
				vertex_output_0 = (vertex_input_0.xy * 0.5f.xx) + 0.5f.xx;
				vertex_unnamed_46 = vertex_input_0.xyxy + 1.0f.xxxx;
				vertex_unnamed_46 *= 0.5f.xxxx;
				vertex_output_1 = vertex_unnamed_46.zw * _MainTex_TexelSize.zw;
				vertex_unnamed_62 = (_MainTex_TexelSize.xxyy * float4(-0.25f, 1.25f, -0.125f, -0.125f)) + vertex_unnamed_46.zzww;
				vertex_unnamed_46 = (_MainTex_TexelSize.xyxy * float4(-0.125f, -0.25f, -0.125f, 1.25f)) + vertex_unnamed_46;
				vertex_output_2 = vertex_unnamed_62.xzyw;
				vertex_output_3 = vertex_unnamed_46;
				vertex_unnamed_62.z = vertex_unnamed_46.yw.x;
				vertex_unnamed_62.w = vertex_unnamed_46.yw.y;
				vertex_output_4 = (_MainTex_TexelSize.xxyy * float4(-8.0f, 8.0f, -8.0f, 8.0f)) + vertex_unnamed_62;
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				vertex_input_0 = stage_input.vertex_input_0;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				stage_output.vertex_output_2 = vertex_output_2;
				stage_output.vertex_output_3 = vertex_output_3;
				stage_output.vertex_output_4 = vertex_output_4;
				return stage_output;
			}


			float4 _MainTex_TexelSize;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;
			Texture2D<float4> _SearchTex;
			SamplerState sampler_SearchTex;
			Texture2D<float4> _AreaTex;
			SamplerState sampler_AreaTex;

			static float2 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_input_2;
			static float4 fragment_input_3;
			static float2 fragment_input_4;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : TEXCOORD2; // vs_TEXCOORD2
				float4 fragment_input_2 : TEXCOORD4; // vs_TEXCOORD4
				float4 fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
				float2 fragment_input_4 : TEXCOORD1; // vs_TEXCOORD1
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static bool2 fragment_unnamed_23;
			static float4 fragment_unnamed_38;
			static float4 fragment_unnamed_52;
			static bool fragment_unnamed_68;
			static float4 fragment_unnamed_164;
			static float4 fragment_unnamed_172;
			static bool fragment_unnamed_388;
			static bool fragment_unnamed_394;
			static bool fragment_unnamed_488;
			static float fragment_unnamed_543;
			static float2 fragment_unnamed_586;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_23 = bool4(0.0f.xxxx.x < fragment_unnamed_9.yxyy.x, 0.0f.xxxx.y < fragment_unnamed_9.yxyy.y, 0.0f.xxxx.z < fragment_unnamed_9.yxyy.z, 0.0f.xxxx.w < fragment_unnamed_9.yxyy.w).xy;
				if (fragment_unnamed_23.x)
				{
					fragment_unnamed_38.x = fragment_input_1.xy.x;
					fragment_unnamed_38.y = fragment_input_1.xy.y;
					fragment_unnamed_38.z = 1.0f;
					fragment_unnamed_52.x = 0.0f;
					while (true)
					{
						fragment_unnamed_23.x = fragment_input_2.x < fragment_unnamed_38.x;
						fragment_unnamed_68 = 0.828100025653839111328125f < fragment_unnamed_38.z;
						fragment_unnamed_23.x = fragment_unnamed_68 && fragment_unnamed_23.x;
						fragment_unnamed_68 = fragment_unnamed_52.x == 0.0f;
						fragment_unnamed_23.x = fragment_unnamed_68 && fragment_unnamed_23.x;
						if (!fragment_unnamed_23.x)
						{
							break;
						}
						fragment_unnamed_52 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_38.xy, 0.0f);
						float4 fragment_unnamed_104 = fragment_unnamed_38;
						float2 fragment_unnamed_106 = (_MainTex_TexelSize.xy * float2(-2.0f, -0.0f)) + fragment_unnamed_104.xy;
						fragment_unnamed_38.x = fragment_unnamed_106.x;
						fragment_unnamed_38.y = fragment_unnamed_106.y;
						fragment_unnamed_38.z = fragment_unnamed_52.y;
					}
					fragment_unnamed_52.y = fragment_unnamed_38.xz.x;
					fragment_unnamed_52.z = fragment_unnamed_38.xz.y;
					float2 fragment_unnamed_128 = (fragment_unnamed_52.xz * float2(0.5f, -2.0f)) + float2(0.0078125f, 2.03125f);
					fragment_unnamed_9.x = fragment_unnamed_128.x;
					fragment_unnamed_9.z = fragment_unnamed_128.y;
					fragment_unnamed_38 = _SearchTex.SampleLevel(sampler_SearchTex, fragment_unnamed_9.xz, 0.0f);
					fragment_unnamed_9.x = (fragment_unnamed_38.w * (-2.007874011993408203125f)) + 3.25f;
					fragment_unnamed_38.x = (_MainTex_TexelSize.x * fragment_unnamed_9.x) + fragment_unnamed_52.y;
					fragment_unnamed_38.y = fragment_input_3.y;
					fragment_unnamed_52 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_38.xy, 0.0f);
					fragment_unnamed_164.x = fragment_input_1.zw.x;
					fragment_unnamed_164.y = fragment_input_1.zw.y;
					fragment_unnamed_164.z = 1.0f;
					fragment_unnamed_172.x = 0.0f;
					while (true)
					{
						fragment_unnamed_23.x = fragment_unnamed_164.x < fragment_input_2.y;
						fragment_unnamed_68 = 0.828100025653839111328125f < fragment_unnamed_164.z;
						fragment_unnamed_23.x = fragment_unnamed_68 && fragment_unnamed_23.x;
						fragment_unnamed_68 = fragment_unnamed_172.x == 0.0f;
						fragment_unnamed_23.x = fragment_unnamed_68 && fragment_unnamed_23.x;
						if (!fragment_unnamed_23.x)
						{
							break;
						}
						fragment_unnamed_172 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_164.xy, 0.0f);
						float4 fragment_unnamed_216 = fragment_unnamed_164;
						float2 fragment_unnamed_218 = (_MainTex_TexelSize.xy * float2(2.0f, 0.0f)) + fragment_unnamed_216.xy;
						fragment_unnamed_164.x = fragment_unnamed_218.x;
						fragment_unnamed_164.y = fragment_unnamed_218.y;
						fragment_unnamed_164.z = fragment_unnamed_172.y;
					}
					fragment_unnamed_172.y = fragment_unnamed_164.xz.x;
					fragment_unnamed_172.z = fragment_unnamed_164.xz.y;
					float2 fragment_unnamed_237 = (fragment_unnamed_172.xz * float2(0.5f, -2.0f)) + float2(0.5234375f, 2.03125f);
					fragment_unnamed_9.x = fragment_unnamed_237.x;
					fragment_unnamed_9.z = fragment_unnamed_237.y;
					fragment_unnamed_164 = _SearchTex.SampleLevel(sampler_SearchTex, fragment_unnamed_9.xz, 0.0f);
					fragment_unnamed_9.x = (fragment_unnamed_164.w * (-2.007874011993408203125f)) + 3.25f;
					fragment_unnamed_38.z = ((-_MainTex_TexelSize.x) * fragment_unnamed_9.x) + fragment_unnamed_172.y;
					float2 fragment_unnamed_270 = (_MainTex_TexelSize.zz * fragment_unnamed_38.xz) + (-fragment_input_4.xx);
					fragment_unnamed_9.x = fragment_unnamed_270.x;
					fragment_unnamed_9.z = fragment_unnamed_270.y;
					float4 fragment_unnamed_275 = fragment_unnamed_9;
					float2 fragment_unnamed_277 = round(fragment_unnamed_275.xz);
					fragment_unnamed_9.x = fragment_unnamed_277.x;
					fragment_unnamed_9.z = fragment_unnamed_277.y;
					float4 fragment_unnamed_282 = fragment_unnamed_9;
					float2 fragment_unnamed_285 = sqrt(abs(fragment_unnamed_282.xz));
					fragment_unnamed_9.x = fragment_unnamed_285.x;
					fragment_unnamed_9.z = fragment_unnamed_285.y;
					float4 fragment_unnamed_294 = fragment_unnamed_38;
					float2 fragment_unnamed_296 = (_MainTex_TexelSize.xy * float2(1.0f, 0.0f)) + fragment_unnamed_294.zy;
					fragment_unnamed_38.x = fragment_unnamed_296.x;
					fragment_unnamed_38.y = fragment_unnamed_296.y;
					fragment_unnamed_38 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_38.xy, 0.0f).yxzw;
					fragment_unnamed_38.x = fragment_unnamed_52.x;
					float4 fragment_unnamed_309 = fragment_unnamed_38;
					float2 fragment_unnamed_313 = fragment_unnamed_309.xy * 4.0f.xx;
					fragment_unnamed_38.x = fragment_unnamed_313.x;
					fragment_unnamed_38.y = fragment_unnamed_313.y;
					float4 fragment_unnamed_318 = fragment_unnamed_38;
					float2 fragment_unnamed_320 = round(fragment_unnamed_318.xy);
					fragment_unnamed_38.x = fragment_unnamed_320.x;
					fragment_unnamed_38.y = fragment_unnamed_320.y;
					float4 fragment_unnamed_330 = fragment_unnamed_9;
					float2 fragment_unnamed_332 = (fragment_unnamed_38.xy * 16.0f.xx) + fragment_unnamed_330.xz;
					fragment_unnamed_9.x = fragment_unnamed_332.x;
					fragment_unnamed_9.z = fragment_unnamed_332.y;
					float4 fragment_unnamed_337 = fragment_unnamed_9;
					float2 fragment_unnamed_346 = (fragment_unnamed_337.xz * float2(0.0062500000931322574615478515625f, 0.001785714295692741870880126953125f)) + float2(0.00312500004656612873077392578125f, 0.0008928571478463709354400634765625f);
					fragment_unnamed_9.x = fragment_unnamed_346.x;
					fragment_unnamed_9.z = fragment_unnamed_346.y;
					fragment_unnamed_38 = _AreaTex.SampleLevel(sampler_AreaTex, fragment_unnamed_9.xz, 0.0f);
					fragment_output_0.x = fragment_unnamed_38.xy.x;
					fragment_output_0.y = fragment_unnamed_38.xy.y;
				}
				else
				{
					fragment_output_0.x = 0.0f;
					fragment_output_0.y = 0.0f;
				}
				if (fragment_unnamed_23.y)
				{
					fragment_unnamed_9.x = fragment_input_3.xy.x;
					fragment_unnamed_9.y = fragment_input_3.xy.y;
					fragment_unnamed_9.z = 1.0f;
					fragment_unnamed_38.x = 0.0f;
					while (true)
					{
						fragment_unnamed_388 = fragment_input_2.z < fragment_unnamed_9.y;
						fragment_unnamed_394 = 0.828100025653839111328125f < fragment_unnamed_9.z;
						fragment_unnamed_388 = fragment_unnamed_388 && fragment_unnamed_394;
						fragment_unnamed_394 = fragment_unnamed_38.x == 0.0f;
						fragment_unnamed_388 = fragment_unnamed_388 && fragment_unnamed_394;
						if (!fragment_unnamed_388)
						{
							break;
						}
						fragment_unnamed_38 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_9.xy, 0.0f).yxzw;
						float4 fragment_unnamed_421 = fragment_unnamed_9;
						float2 fragment_unnamed_423 = (_MainTex_TexelSize.xy * float2(-0.0f, -2.0f)) + fragment_unnamed_421.xy;
						fragment_unnamed_9.x = fragment_unnamed_423.x;
						fragment_unnamed_9.y = fragment_unnamed_423.y;
						fragment_unnamed_9.z = fragment_unnamed_38.y;
					}
					fragment_unnamed_38.y = fragment_unnamed_9.yz.x;
					fragment_unnamed_38.z = fragment_unnamed_9.yz.y;
					float2 fragment_unnamed_440 = (fragment_unnamed_38.xz * float2(0.5f, -2.0f)) + float2(0.0078125f, 2.03125f);
					fragment_unnamed_9.x = fragment_unnamed_440.x;
					fragment_unnamed_9.y = fragment_unnamed_440.y;
					fragment_unnamed_9 = _SearchTex.SampleLevel(sampler_SearchTex, fragment_unnamed_9.xy, 0.0f);
					fragment_unnamed_9.x = (fragment_unnamed_9.w * (-2.007874011993408203125f)) + 3.25f;
					fragment_unnamed_9.x = (_MainTex_TexelSize.y * fragment_unnamed_9.x) + fragment_unnamed_38.y;
					fragment_unnamed_9.y = fragment_input_1.x;
					fragment_unnamed_38 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_9.yx, 0.0f);
					fragment_unnamed_52.x = fragment_input_3.zw.x;
					fragment_unnamed_52.y = fragment_input_3.zw.y;
					fragment_unnamed_52.z = 1.0f;
					fragment_unnamed_164.x = 0.0f;
					while (true)
					{
						fragment_unnamed_388 = fragment_unnamed_52.y < fragment_input_2.w;
						fragment_unnamed_488 = 0.828100025653839111328125f < fragment_unnamed_52.z;
						fragment_unnamed_388 = fragment_unnamed_388 && fragment_unnamed_488;
						fragment_unnamed_488 = fragment_unnamed_164.x == 0.0f;
						fragment_unnamed_388 = fragment_unnamed_388 && fragment_unnamed_488;
						if (!fragment_unnamed_388)
						{
							break;
						}
						fragment_unnamed_164 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_52.xy, 0.0f).yxzw;
						float4 fragment_unnamed_515 = fragment_unnamed_52;
						float2 fragment_unnamed_517 = (_MainTex_TexelSize.xy * float2(0.0f, 2.0f)) + fragment_unnamed_515.xy;
						fragment_unnamed_52.x = fragment_unnamed_517.x;
						fragment_unnamed_52.y = fragment_unnamed_517.y;
						fragment_unnamed_52.z = fragment_unnamed_164.y;
					}
					fragment_unnamed_164.y = fragment_unnamed_52.yz.x;
					fragment_unnamed_164.z = fragment_unnamed_52.yz.y;
					float2 fragment_unnamed_534 = (fragment_unnamed_164.xz * float2(0.5f, -2.0f)) + float2(0.5234375f, 2.03125f);
					fragment_unnamed_38.x = fragment_unnamed_534.x;
					fragment_unnamed_38.z = fragment_unnamed_534.y;
					fragment_unnamed_52 = _SearchTex.SampleLevel(sampler_SearchTex, fragment_unnamed_38.xz, 0.0f);
					fragment_unnamed_543 = (fragment_unnamed_52.w * (-2.007874011993408203125f)) + 3.25f;
					fragment_unnamed_9.z = ((-_MainTex_TexelSize.y) * fragment_unnamed_543) + fragment_unnamed_164.y;
					float4 fragment_unnamed_559 = fragment_unnamed_9;
					float2 fragment_unnamed_565 = (_MainTex_TexelSize.ww * fragment_unnamed_559.xz) + (-fragment_input_4.yy);
					fragment_unnamed_9.x = fragment_unnamed_565.x;
					fragment_unnamed_9.w = fragment_unnamed_565.y;
					float4 fragment_unnamed_570 = fragment_unnamed_9;
					float2 fragment_unnamed_572 = round(fragment_unnamed_570.xw);
					fragment_unnamed_9.x = fragment_unnamed_572.x;
					fragment_unnamed_9.w = fragment_unnamed_572.y;
					float4 fragment_unnamed_577 = fragment_unnamed_9;
					float2 fragment_unnamed_580 = sqrt(abs(fragment_unnamed_577.xw));
					fragment_unnamed_9.x = fragment_unnamed_580.x;
					fragment_unnamed_9.w = fragment_unnamed_580.y;
					fragment_unnamed_586 = (_MainTex_TexelSize.xy * float2(0.0f, 1.0f)) + fragment_unnamed_9.yz;
					fragment_unnamed_52 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_586, 0.0f);
					fragment_unnamed_52.x = fragment_unnamed_38.y;
					fragment_unnamed_586 = fragment_unnamed_52.xy * 4.0f.xx;
					fragment_unnamed_586 = round(fragment_unnamed_586);
					float4 fragment_unnamed_607 = fragment_unnamed_9;
					float2 fragment_unnamed_609 = (fragment_unnamed_586 * 16.0f.xx) + fragment_unnamed_607.xw;
					fragment_unnamed_9.x = fragment_unnamed_609.x;
					fragment_unnamed_9.y = fragment_unnamed_609.y;
					float4 fragment_unnamed_614 = fragment_unnamed_9;
					float2 fragment_unnamed_617 = (fragment_unnamed_614.xy * float2(0.0062500000931322574615478515625f, 0.001785714295692741870880126953125f)) + float2(0.00312500004656612873077392578125f, 0.0008928571478463709354400634765625f);
					fragment_unnamed_9.x = fragment_unnamed_617.x;
					fragment_unnamed_9.y = fragment_unnamed_617.y;
					fragment_unnamed_9 = _AreaTex.SampleLevel(sampler_AreaTex, fragment_unnamed_9.xy, 0.0f);
					fragment_output_0.z = fragment_unnamed_9.xy.x;
					fragment_output_0.w = fragment_unnamed_9.xy.y;
				}
				else
				{
					fragment_output_0.z = 0.0f;
					fragment_output_0.w = 0.0f;
				}
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				fragment_input_0 = stage_input.fragment_input_0;
				fragment_input_1 = stage_input.fragment_input_1;
				fragment_input_2 = stage_input.fragment_input_2;
				fragment_input_3 = stage_input.fragment_input_3;
				fragment_input_4 = stage_input.fragment_input_4;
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
			GpuProgramID 296700

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag


			float4 _MainTex_TexelSize;

			static float4 gl_Position;
			static float3 vertex_input_0;
			static float2 vertex_output_0;
			static float2 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_output_4;

			struct Vertex_Stage_Input
			{
				float3 vertex_input_0 : POSITION0; // in_POSITION0
			};

			struct Vertex_Stage_Output
			{
				float2 vertex_output_0 : TEXCOORD0; // vs_TEXCOORD0
				float2 vertex_output_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_2 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_3 : TEXCOORD3; // vs_TEXCOORD3
				float4 vertex_output_4 : TEXCOORD4; // vs_TEXCOORD4
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_46;
			static float4 vertex_unnamed_62;

			void vert_main()
			{
				gl_Position.x = vertex_input_0.xy.x;
				gl_Position.y = vertex_input_0.xy.y;
				gl_Position.z = 0.0f;
				gl_Position.w = 1.0f;
				vertex_output_0 = (vertex_input_0.xy * 0.5f.xx) + 0.5f.xx;
				vertex_unnamed_46 = vertex_input_0.xyxy + 1.0f.xxxx;
				vertex_unnamed_46 *= 0.5f.xxxx;
				vertex_output_1 = vertex_unnamed_46.zw * _MainTex_TexelSize.zw;
				vertex_unnamed_62 = (_MainTex_TexelSize.xxyy * float4(-0.25f, 1.25f, -0.125f, -0.125f)) + vertex_unnamed_46.zzww;
				vertex_unnamed_46 = (_MainTex_TexelSize.xyxy * float4(-0.125f, -0.25f, -0.125f, 1.25f)) + vertex_unnamed_46;
				vertex_output_2 = vertex_unnamed_62.xzyw;
				vertex_output_3 = vertex_unnamed_46;
				vertex_unnamed_62.z = vertex_unnamed_46.yw.x;
				vertex_unnamed_62.w = vertex_unnamed_46.yw.y;
				vertex_output_4 = (_MainTex_TexelSize.xxyy * float4(-16.0f, 16.0f, -16.0f, 16.0f)) + vertex_unnamed_62;
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				vertex_input_0 = stage_input.vertex_input_0;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				stage_output.vertex_output_2 = vertex_output_2;
				stage_output.vertex_output_3 = vertex_output_3;
				stage_output.vertex_output_4 = vertex_output_4;
				return stage_output;
			}


			float4 _MainTex_TexelSize;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;
			Texture2D<float4> _SearchTex;
			SamplerState sampler_SearchTex;
			Texture2D<float4> _AreaTex;
			SamplerState sampler_AreaTex;

			static float2 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_input_2;
			static float4 fragment_input_3;
			static float2 fragment_input_4;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : TEXCOORD2; // vs_TEXCOORD2
				float4 fragment_input_2 : TEXCOORD4; // vs_TEXCOORD4
				float4 fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
				float2 fragment_input_4 : TEXCOORD1; // vs_TEXCOORD1
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static bool2 fragment_unnamed_23;
			static float4 fragment_unnamed_38;
			static float4 fragment_unnamed_52;
			static bool fragment_unnamed_68;
			static float4 fragment_unnamed_164;
			static float4 fragment_unnamed_172;
			static bool fragment_unnamed_388;
			static bool fragment_unnamed_394;
			static bool fragment_unnamed_488;
			static float fragment_unnamed_543;
			static float2 fragment_unnamed_586;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_23 = bool4(0.0f.xxxx.x < fragment_unnamed_9.yxyy.x, 0.0f.xxxx.y < fragment_unnamed_9.yxyy.y, 0.0f.xxxx.z < fragment_unnamed_9.yxyy.z, 0.0f.xxxx.w < fragment_unnamed_9.yxyy.w).xy;
				if (fragment_unnamed_23.x)
				{
					fragment_unnamed_38.x = fragment_input_1.xy.x;
					fragment_unnamed_38.y = fragment_input_1.xy.y;
					fragment_unnamed_38.z = 1.0f;
					fragment_unnamed_52.x = 0.0f;
					while (true)
					{
						fragment_unnamed_23.x = fragment_input_2.x < fragment_unnamed_38.x;
						fragment_unnamed_68 = 0.828100025653839111328125f < fragment_unnamed_38.z;
						fragment_unnamed_23.x = fragment_unnamed_68 && fragment_unnamed_23.x;
						fragment_unnamed_68 = fragment_unnamed_52.x == 0.0f;
						fragment_unnamed_23.x = fragment_unnamed_68 && fragment_unnamed_23.x;
						if (!fragment_unnamed_23.x)
						{
							break;
						}
						fragment_unnamed_52 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_38.xy, 0.0f);
						float4 fragment_unnamed_104 = fragment_unnamed_38;
						float2 fragment_unnamed_106 = (_MainTex_TexelSize.xy * float2(-2.0f, -0.0f)) + fragment_unnamed_104.xy;
						fragment_unnamed_38.x = fragment_unnamed_106.x;
						fragment_unnamed_38.y = fragment_unnamed_106.y;
						fragment_unnamed_38.z = fragment_unnamed_52.y;
					}
					fragment_unnamed_52.y = fragment_unnamed_38.xz.x;
					fragment_unnamed_52.z = fragment_unnamed_38.xz.y;
					float2 fragment_unnamed_128 = (fragment_unnamed_52.xz * float2(0.5f, -2.0f)) + float2(0.0078125f, 2.03125f);
					fragment_unnamed_9.x = fragment_unnamed_128.x;
					fragment_unnamed_9.z = fragment_unnamed_128.y;
					fragment_unnamed_38 = _SearchTex.SampleLevel(sampler_SearchTex, fragment_unnamed_9.xz, 0.0f);
					fragment_unnamed_9.x = (fragment_unnamed_38.w * (-2.007874011993408203125f)) + 3.25f;
					fragment_unnamed_38.x = (_MainTex_TexelSize.x * fragment_unnamed_9.x) + fragment_unnamed_52.y;
					fragment_unnamed_38.y = fragment_input_3.y;
					fragment_unnamed_52 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_38.xy, 0.0f);
					fragment_unnamed_164.x = fragment_input_1.zw.x;
					fragment_unnamed_164.y = fragment_input_1.zw.y;
					fragment_unnamed_164.z = 1.0f;
					fragment_unnamed_172.x = 0.0f;
					while (true)
					{
						fragment_unnamed_23.x = fragment_unnamed_164.x < fragment_input_2.y;
						fragment_unnamed_68 = 0.828100025653839111328125f < fragment_unnamed_164.z;
						fragment_unnamed_23.x = fragment_unnamed_68 && fragment_unnamed_23.x;
						fragment_unnamed_68 = fragment_unnamed_172.x == 0.0f;
						fragment_unnamed_23.x = fragment_unnamed_68 && fragment_unnamed_23.x;
						if (!fragment_unnamed_23.x)
						{
							break;
						}
						fragment_unnamed_172 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_164.xy, 0.0f);
						float4 fragment_unnamed_216 = fragment_unnamed_164;
						float2 fragment_unnamed_218 = (_MainTex_TexelSize.xy * float2(2.0f, 0.0f)) + fragment_unnamed_216.xy;
						fragment_unnamed_164.x = fragment_unnamed_218.x;
						fragment_unnamed_164.y = fragment_unnamed_218.y;
						fragment_unnamed_164.z = fragment_unnamed_172.y;
					}
					fragment_unnamed_172.y = fragment_unnamed_164.xz.x;
					fragment_unnamed_172.z = fragment_unnamed_164.xz.y;
					float2 fragment_unnamed_237 = (fragment_unnamed_172.xz * float2(0.5f, -2.0f)) + float2(0.5234375f, 2.03125f);
					fragment_unnamed_9.x = fragment_unnamed_237.x;
					fragment_unnamed_9.z = fragment_unnamed_237.y;
					fragment_unnamed_164 = _SearchTex.SampleLevel(sampler_SearchTex, fragment_unnamed_9.xz, 0.0f);
					fragment_unnamed_9.x = (fragment_unnamed_164.w * (-2.007874011993408203125f)) + 3.25f;
					fragment_unnamed_38.z = ((-_MainTex_TexelSize.x) * fragment_unnamed_9.x) + fragment_unnamed_172.y;
					float2 fragment_unnamed_270 = (_MainTex_TexelSize.zz * fragment_unnamed_38.xz) + (-fragment_input_4.xx);
					fragment_unnamed_9.x = fragment_unnamed_270.x;
					fragment_unnamed_9.z = fragment_unnamed_270.y;
					float4 fragment_unnamed_275 = fragment_unnamed_9;
					float2 fragment_unnamed_277 = round(fragment_unnamed_275.xz);
					fragment_unnamed_9.x = fragment_unnamed_277.x;
					fragment_unnamed_9.z = fragment_unnamed_277.y;
					float4 fragment_unnamed_282 = fragment_unnamed_9;
					float2 fragment_unnamed_285 = sqrt(abs(fragment_unnamed_282.xz));
					fragment_unnamed_9.x = fragment_unnamed_285.x;
					fragment_unnamed_9.z = fragment_unnamed_285.y;
					float4 fragment_unnamed_294 = fragment_unnamed_38;
					float2 fragment_unnamed_296 = (_MainTex_TexelSize.xy * float2(1.0f, 0.0f)) + fragment_unnamed_294.zy;
					fragment_unnamed_38.x = fragment_unnamed_296.x;
					fragment_unnamed_38.y = fragment_unnamed_296.y;
					fragment_unnamed_38 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_38.xy, 0.0f).yxzw;
					fragment_unnamed_38.x = fragment_unnamed_52.x;
					float4 fragment_unnamed_309 = fragment_unnamed_38;
					float2 fragment_unnamed_313 = fragment_unnamed_309.xy * 4.0f.xx;
					fragment_unnamed_38.x = fragment_unnamed_313.x;
					fragment_unnamed_38.y = fragment_unnamed_313.y;
					float4 fragment_unnamed_318 = fragment_unnamed_38;
					float2 fragment_unnamed_320 = round(fragment_unnamed_318.xy);
					fragment_unnamed_38.x = fragment_unnamed_320.x;
					fragment_unnamed_38.y = fragment_unnamed_320.y;
					float4 fragment_unnamed_330 = fragment_unnamed_9;
					float2 fragment_unnamed_332 = (fragment_unnamed_38.xy * 16.0f.xx) + fragment_unnamed_330.xz;
					fragment_unnamed_9.x = fragment_unnamed_332.x;
					fragment_unnamed_9.z = fragment_unnamed_332.y;
					float4 fragment_unnamed_337 = fragment_unnamed_9;
					float2 fragment_unnamed_346 = (fragment_unnamed_337.xz * float2(0.0062500000931322574615478515625f, 0.001785714295692741870880126953125f)) + float2(0.00312500004656612873077392578125f, 0.0008928571478463709354400634765625f);
					fragment_unnamed_9.x = fragment_unnamed_346.x;
					fragment_unnamed_9.z = fragment_unnamed_346.y;
					fragment_unnamed_38 = _AreaTex.SampleLevel(sampler_AreaTex, fragment_unnamed_9.xz, 0.0f);
					fragment_output_0.x = fragment_unnamed_38.xy.x;
					fragment_output_0.y = fragment_unnamed_38.xy.y;
				}
				else
				{
					fragment_output_0.x = 0.0f;
					fragment_output_0.y = 0.0f;
				}
				if (fragment_unnamed_23.y)
				{
					fragment_unnamed_9.x = fragment_input_3.xy.x;
					fragment_unnamed_9.y = fragment_input_3.xy.y;
					fragment_unnamed_9.z = 1.0f;
					fragment_unnamed_38.x = 0.0f;
					while (true)
					{
						fragment_unnamed_388 = fragment_input_2.z < fragment_unnamed_9.y;
						fragment_unnamed_394 = 0.828100025653839111328125f < fragment_unnamed_9.z;
						fragment_unnamed_388 = fragment_unnamed_388 && fragment_unnamed_394;
						fragment_unnamed_394 = fragment_unnamed_38.x == 0.0f;
						fragment_unnamed_388 = fragment_unnamed_388 && fragment_unnamed_394;
						if (!fragment_unnamed_388)
						{
							break;
						}
						fragment_unnamed_38 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_9.xy, 0.0f).yxzw;
						float4 fragment_unnamed_421 = fragment_unnamed_9;
						float2 fragment_unnamed_423 = (_MainTex_TexelSize.xy * float2(-0.0f, -2.0f)) + fragment_unnamed_421.xy;
						fragment_unnamed_9.x = fragment_unnamed_423.x;
						fragment_unnamed_9.y = fragment_unnamed_423.y;
						fragment_unnamed_9.z = fragment_unnamed_38.y;
					}
					fragment_unnamed_38.y = fragment_unnamed_9.yz.x;
					fragment_unnamed_38.z = fragment_unnamed_9.yz.y;
					float2 fragment_unnamed_440 = (fragment_unnamed_38.xz * float2(0.5f, -2.0f)) + float2(0.0078125f, 2.03125f);
					fragment_unnamed_9.x = fragment_unnamed_440.x;
					fragment_unnamed_9.y = fragment_unnamed_440.y;
					fragment_unnamed_9 = _SearchTex.SampleLevel(sampler_SearchTex, fragment_unnamed_9.xy, 0.0f);
					fragment_unnamed_9.x = (fragment_unnamed_9.w * (-2.007874011993408203125f)) + 3.25f;
					fragment_unnamed_9.x = (_MainTex_TexelSize.y * fragment_unnamed_9.x) + fragment_unnamed_38.y;
					fragment_unnamed_9.y = fragment_input_1.x;
					fragment_unnamed_38 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_9.yx, 0.0f);
					fragment_unnamed_52.x = fragment_input_3.zw.x;
					fragment_unnamed_52.y = fragment_input_3.zw.y;
					fragment_unnamed_52.z = 1.0f;
					fragment_unnamed_164.x = 0.0f;
					while (true)
					{
						fragment_unnamed_388 = fragment_unnamed_52.y < fragment_input_2.w;
						fragment_unnamed_488 = 0.828100025653839111328125f < fragment_unnamed_52.z;
						fragment_unnamed_388 = fragment_unnamed_388 && fragment_unnamed_488;
						fragment_unnamed_488 = fragment_unnamed_164.x == 0.0f;
						fragment_unnamed_388 = fragment_unnamed_388 && fragment_unnamed_488;
						if (!fragment_unnamed_388)
						{
							break;
						}
						fragment_unnamed_164 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_52.xy, 0.0f).yxzw;
						float4 fragment_unnamed_515 = fragment_unnamed_52;
						float2 fragment_unnamed_517 = (_MainTex_TexelSize.xy * float2(0.0f, 2.0f)) + fragment_unnamed_515.xy;
						fragment_unnamed_52.x = fragment_unnamed_517.x;
						fragment_unnamed_52.y = fragment_unnamed_517.y;
						fragment_unnamed_52.z = fragment_unnamed_164.y;
					}
					fragment_unnamed_164.y = fragment_unnamed_52.yz.x;
					fragment_unnamed_164.z = fragment_unnamed_52.yz.y;
					float2 fragment_unnamed_534 = (fragment_unnamed_164.xz * float2(0.5f, -2.0f)) + float2(0.5234375f, 2.03125f);
					fragment_unnamed_38.x = fragment_unnamed_534.x;
					fragment_unnamed_38.z = fragment_unnamed_534.y;
					fragment_unnamed_52 = _SearchTex.SampleLevel(sampler_SearchTex, fragment_unnamed_38.xz, 0.0f);
					fragment_unnamed_543 = (fragment_unnamed_52.w * (-2.007874011993408203125f)) + 3.25f;
					fragment_unnamed_9.z = ((-_MainTex_TexelSize.y) * fragment_unnamed_543) + fragment_unnamed_164.y;
					float4 fragment_unnamed_559 = fragment_unnamed_9;
					float2 fragment_unnamed_565 = (_MainTex_TexelSize.ww * fragment_unnamed_559.xz) + (-fragment_input_4.yy);
					fragment_unnamed_9.x = fragment_unnamed_565.x;
					fragment_unnamed_9.w = fragment_unnamed_565.y;
					float4 fragment_unnamed_570 = fragment_unnamed_9;
					float2 fragment_unnamed_572 = round(fragment_unnamed_570.xw);
					fragment_unnamed_9.x = fragment_unnamed_572.x;
					fragment_unnamed_9.w = fragment_unnamed_572.y;
					float4 fragment_unnamed_577 = fragment_unnamed_9;
					float2 fragment_unnamed_580 = sqrt(abs(fragment_unnamed_577.xw));
					fragment_unnamed_9.x = fragment_unnamed_580.x;
					fragment_unnamed_9.w = fragment_unnamed_580.y;
					fragment_unnamed_586 = (_MainTex_TexelSize.xy * float2(0.0f, 1.0f)) + fragment_unnamed_9.yz;
					fragment_unnamed_52 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_586, 0.0f);
					fragment_unnamed_52.x = fragment_unnamed_38.y;
					fragment_unnamed_586 = fragment_unnamed_52.xy * 4.0f.xx;
					fragment_unnamed_586 = round(fragment_unnamed_586);
					float4 fragment_unnamed_607 = fragment_unnamed_9;
					float2 fragment_unnamed_609 = (fragment_unnamed_586 * 16.0f.xx) + fragment_unnamed_607.xw;
					fragment_unnamed_9.x = fragment_unnamed_609.x;
					fragment_unnamed_9.y = fragment_unnamed_609.y;
					float4 fragment_unnamed_614 = fragment_unnamed_9;
					float2 fragment_unnamed_617 = (fragment_unnamed_614.xy * float2(0.0062500000931322574615478515625f, 0.001785714295692741870880126953125f)) + float2(0.00312500004656612873077392578125f, 0.0008928571478463709354400634765625f);
					fragment_unnamed_9.x = fragment_unnamed_617.x;
					fragment_unnamed_9.y = fragment_unnamed_617.y;
					fragment_unnamed_9 = _AreaTex.SampleLevel(sampler_AreaTex, fragment_unnamed_9.xy, 0.0f);
					fragment_output_0.z = fragment_unnamed_9.xy.x;
					fragment_output_0.w = fragment_unnamed_9.xy.y;
				}
				else
				{
					fragment_output_0.z = 0.0f;
					fragment_output_0.w = 0.0f;
				}
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				fragment_input_0 = stage_input.fragment_input_0;
				fragment_input_1 = stage_input.fragment_input_1;
				fragment_input_2 = stage_input.fragment_input_2;
				fragment_input_3 = stage_input.fragment_input_3;
				fragment_input_4 = stage_input.fragment_input_4;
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
			GpuProgramID 362539

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag


			float4 _MainTex_TexelSize;

			static float4 gl_Position;
			static float3 vertex_input_0;
			static float2 vertex_output_0;
			static float2 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_output_4;

			struct Vertex_Stage_Input
			{
				float3 vertex_input_0 : POSITION0; // in_POSITION0
			};

			struct Vertex_Stage_Output
			{
				float2 vertex_output_0 : TEXCOORD0; // vs_TEXCOORD0
				float2 vertex_output_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_2 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_3 : TEXCOORD3; // vs_TEXCOORD3
				float4 vertex_output_4 : TEXCOORD4; // vs_TEXCOORD4
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_46;
			static float4 vertex_unnamed_62;

			void vert_main()
			{
				gl_Position.x = vertex_input_0.xy.x;
				gl_Position.y = vertex_input_0.xy.y;
				gl_Position.z = 0.0f;
				gl_Position.w = 1.0f;
				vertex_output_0 = (vertex_input_0.xy * 0.5f.xx) + 0.5f.xx;
				vertex_unnamed_46 = vertex_input_0.xyxy + 1.0f.xxxx;
				vertex_unnamed_46 *= 0.5f.xxxx;
				vertex_output_1 = vertex_unnamed_46.zw * _MainTex_TexelSize.zw;
				vertex_unnamed_62 = (_MainTex_TexelSize.xxyy * float4(-0.25f, 1.25f, -0.125f, -0.125f)) + vertex_unnamed_46.zzww;
				vertex_unnamed_46 = (_MainTex_TexelSize.xyxy * float4(-0.125f, -0.25f, -0.125f, 1.25f)) + vertex_unnamed_46;
				vertex_output_2 = vertex_unnamed_62.xzyw;
				vertex_output_3 = vertex_unnamed_46;
				vertex_unnamed_62.z = vertex_unnamed_46.yw.x;
				vertex_unnamed_62.w = vertex_unnamed_46.yw.y;
				vertex_output_4 = (_MainTex_TexelSize.xxyy * float4(-32.0f, 32.0f, -32.0f, 32.0f)) + vertex_unnamed_62;
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				vertex_input_0 = stage_input.vertex_input_0;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				stage_output.vertex_output_2 = vertex_output_2;
				stage_output.vertex_output_3 = vertex_output_3;
				stage_output.vertex_output_4 = vertex_output_4;
				return stage_output;
			}


			float4 _MainTex_TexelSize;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;
			Texture2D<float4> _AreaTex;
			SamplerState sampler_AreaTex;
			Texture2D<float4> _SearchTex;
			SamplerState sampler_SearchTex;

			static float2 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_input_2;
			static float4 fragment_input_3;
			static float2 fragment_input_4;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : TEXCOORD2; // vs_TEXCOORD2
				float4 fragment_input_2 : TEXCOORD4; // vs_TEXCOORD4
				float4 fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
				float2 fragment_input_4 : TEXCOORD1; // vs_TEXCOORD1
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static bool fragment_unnamed_22;
			static float4 fragment_unnamed_40;
			static float4 fragment_unnamed_55;
			static float4 fragment_unnamed_61;
			static float4 fragment_unnamed_64;
			static bool fragment_unnamed_76;
			static float3 fragment_unnamed_116;
			static float fragment_unnamed_144;
			static bool fragment_unnamed_150;
			static bool fragment_unnamed_154;
			static float3 fragment_unnamed_269;
			static bool3 fragment_unnamed_291;
			static float3 fragment_unnamed_379;
			static bool fragment_unnamed_396;
			static float2 fragment_unnamed_417;
			static float4 fragment_unnamed_430;
			static bool2 fragment_unnamed_483;
			static bool fragment_unnamed_488;
			static float4 fragment_unnamed_514;
			static float2 fragment_unnamed_519;
			static bool4 fragment_unnamed_960;
			static float fragment_unnamed_1012;
			static bool fragment_unnamed_1104;
			static bool4 fragment_unnamed_1129;
			static bool fragment_unnamed_1222;
			static float2 fragment_unnamed_1444;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_22 = 0.0f < fragment_unnamed_9.y;
				if (fragment_unnamed_22)
				{
					fragment_unnamed_22 = 0.0f < fragment_unnamed_9.x;
					if (fragment_unnamed_22)
					{
						float2 fragment_unnamed_48 = _MainTex_TexelSize.xy * float2(-1.0f, 1.0f);
						fragment_unnamed_40.x = fragment_unnamed_48.x;
						fragment_unnamed_40.y = fragment_unnamed_48.y;
						fragment_unnamed_40.z = 1.0f;
						fragment_unnamed_55.x = fragment_input_0.x;
						fragment_unnamed_55.y = fragment_input_0.y;
						fragment_unnamed_61.x = 0.0f;
						fragment_unnamed_55.z = -1.0f;
						fragment_unnamed_64.x = 1.0f;
						while (true)
						{
							fragment_unnamed_22 = fragment_unnamed_55.z < 7.0f;
							fragment_unnamed_76 = 0.89999997615814208984375f < fragment_unnamed_64.x;
							fragment_unnamed_22 = fragment_unnamed_76 && fragment_unnamed_22;
							if (!fragment_unnamed_22)
							{
								break;
							}
							float4 fragment_unnamed_92 = fragment_unnamed_55;
							float3 fragment_unnamed_94 = fragment_unnamed_40.xyz + fragment_unnamed_92.xyz;
							fragment_unnamed_55.x = fragment_unnamed_94.x;
							fragment_unnamed_55.y = fragment_unnamed_94.y;
							fragment_unnamed_55.z = fragment_unnamed_94.z;
							fragment_unnamed_61 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_55.xy, 0.0f).yxzw;
							fragment_unnamed_64.x = dot(fragment_unnamed_61.yx, 0.5f.xx);
						}
						fragment_unnamed_22 = 0.89999997615814208984375f < fragment_unnamed_61.x;
						fragment_unnamed_116.x = float(fragment_unnamed_22);
						fragment_unnamed_40.x = fragment_unnamed_116.x + fragment_unnamed_55.z;
					}
					else
					{
						fragment_unnamed_40.x = 0.0f;
						fragment_unnamed_64.x = 0.0f;
					}
					float2 fragment_unnamed_132 = _MainTex_TexelSize.xy * float2(1.0f, -1.0f);
					fragment_unnamed_116.x = fragment_unnamed_132.x;
					fragment_unnamed_116.y = fragment_unnamed_132.y;
					fragment_unnamed_116.z = 1.0f;
					fragment_unnamed_55.y = fragment_input_0.x;
					fragment_unnamed_55.z = fragment_input_0.y;
					fragment_unnamed_55.x = -1.0f;
					fragment_unnamed_144 = 1.0f;
					while (true)
					{
						fragment_unnamed_150 = fragment_unnamed_55.x < 7.0f;
						fragment_unnamed_154 = 0.89999997615814208984375f < fragment_unnamed_144;
						fragment_unnamed_150 = fragment_unnamed_154 && fragment_unnamed_150;
						if (!fragment_unnamed_150)
						{
							break;
						}
						float4 fragment_unnamed_167 = fragment_unnamed_55;
						float3 fragment_unnamed_169 = fragment_unnamed_116.zxy + fragment_unnamed_167.xyz;
						fragment_unnamed_55.x = fragment_unnamed_169.x;
						fragment_unnamed_55.y = fragment_unnamed_169.y;
						fragment_unnamed_55.z = fragment_unnamed_169.z;
						fragment_unnamed_61 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_55.yz, 0.0f);
						fragment_unnamed_144 = dot(fragment_unnamed_61.xy, 0.5f.xx);
					}
					fragment_unnamed_64.y = fragment_unnamed_144;
					fragment_unnamed_116.x = fragment_unnamed_40.x + fragment_unnamed_55.x;
					fragment_unnamed_22 = 2.0f < fragment_unnamed_116.x;
					if (fragment_unnamed_22)
					{
						fragment_unnamed_40.y = (-fragment_unnamed_40.x) + 0.25f;
						float2 fragment_unnamed_209 = (fragment_unnamed_55.xx * float2(1.0f, -1.0f)) + float2(0.0f, -0.25f);
						fragment_unnamed_40.z = fragment_unnamed_209.x;
						fragment_unnamed_40.w = fragment_unnamed_209.y;
						fragment_unnamed_55 = (fragment_unnamed_40.yxzw * _MainTex_TexelSize.xyxy) + fragment_input_0.xyxy;
						fragment_unnamed_55 = (_MainTex_TexelSize.xyxy * float4(-1.0f, 0.0f, 1.0f, 0.0f)) + fragment_unnamed_55;
						fragment_unnamed_61 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_55.xy, 0.0f);
						fragment_unnamed_55 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_55.zw, 0.0f);
						fragment_unnamed_61.z = fragment_unnamed_55.x;
						float2 fragment_unnamed_247 = (fragment_unnamed_61.xz * 5.0f.xx) + (-3.75f).xx;
						fragment_unnamed_116.x = fragment_unnamed_247.x;
						fragment_unnamed_116.y = fragment_unnamed_247.y;
						float3 fragment_unnamed_252 = fragment_unnamed_116;
						float2 fragment_unnamed_257 = abs(fragment_unnamed_252.xy) * fragment_unnamed_61.xz;
						fragment_unnamed_116.x = fragment_unnamed_257.x;
						fragment_unnamed_116.y = fragment_unnamed_257.y;
						float3 fragment_unnamed_262 = fragment_unnamed_116;
						float2 fragment_unnamed_264 = round(fragment_unnamed_262.xy);
						fragment_unnamed_116.x = fragment_unnamed_264.x;
						fragment_unnamed_116.y = fragment_unnamed_264.y;
						fragment_unnamed_269.x = round(fragment_unnamed_61.y);
						fragment_unnamed_269.z = round(fragment_unnamed_55.y);
						float3 fragment_unnamed_282 = fragment_unnamed_116;
						float2 fragment_unnamed_284 = (fragment_unnamed_269.xz * 2.0f.xx) + fragment_unnamed_282.xy;
						fragment_unnamed_116.x = fragment_unnamed_284.x;
						fragment_unnamed_116.y = fragment_unnamed_284.y;
						bool2 fragment_unnamed_298 = bool4(fragment_unnamed_64.xxyy.x >= float4(0.89999997615814208984375f, 0.0f, 0.89999997615814208984375f, 0.89999997615814208984375f).x, fragment_unnamed_64.xxyy.y >= float4(0.89999997615814208984375f, 0.0f, 0.89999997615814208984375f, 0.89999997615814208984375f).y, fragment_unnamed_64.xxyy.z >= float4(0.89999997615814208984375f, 0.0f, 0.89999997615814208984375f, 0.89999997615814208984375f).z, fragment_unnamed_64.xxyy.w >= float4(0.89999997615814208984375f, 0.0f, 0.89999997615814208984375f, 0.89999997615814208984375f).w).xz;
						fragment_unnamed_291.x = fragment_unnamed_298.x;
						fragment_unnamed_291.z = fragment_unnamed_298.y;
						float3 hlslcc_movcTemp = fragment_unnamed_116;
						float fragment_unnamed_309;
						if (fragment_unnamed_291.x)
						{
							fragment_unnamed_309 = 0.0f;
						}
						else
						{
							fragment_unnamed_309 = fragment_unnamed_116.x;
						}
						hlslcc_movcTemp.x = fragment_unnamed_309;
						float fragment_unnamed_319;
						if (fragment_unnamed_291.z)
						{
							fragment_unnamed_319 = 0.0f;
						}
						else
						{
							fragment_unnamed_319 = fragment_unnamed_116.y;
						}
						hlslcc_movcTemp.y = fragment_unnamed_319;
						fragment_unnamed_116 = hlslcc_movcTemp;
						float3 fragment_unnamed_328 = fragment_unnamed_116;
						float2 fragment_unnamed_335 = (fragment_unnamed_328.xy * 20.0f.xx) + fragment_unnamed_40.xz;
						fragment_unnamed_116.x = fragment_unnamed_335.x;
						fragment_unnamed_116.y = fragment_unnamed_335.y;
						float3 fragment_unnamed_340 = fragment_unnamed_116;
						float2 fragment_unnamed_349 = (fragment_unnamed_340.xy * float2(0.0062500000931322574615478515625f, 0.001785714295692741870880126953125f)) + float2(0.503125011920928955078125f, 0.0008928571478463709354400634765625f);
						fragment_unnamed_116.x = fragment_unnamed_349.x;
						fragment_unnamed_116.y = fragment_unnamed_349.y;
						fragment_unnamed_40 = _AreaTex.SampleLevel(sampler_AreaTex, fragment_unnamed_116.xy, 0.0f);
					}
					else
					{
						fragment_unnamed_40.x = 0.0f;
						fragment_unnamed_40.y = 0.0f;
					}
					fragment_unnamed_116.x = (_MainTex_TexelSize.x * 0.25f) + fragment_input_0.x;
					float2 fragment_unnamed_373 = -_MainTex_TexelSize.xy;
					fragment_unnamed_55.x = fragment_unnamed_373.x;
					fragment_unnamed_55.y = fragment_unnamed_373.y;
					fragment_unnamed_55.z = 1.0f;
					fragment_unnamed_379.x = fragment_unnamed_116.x;
					fragment_unnamed_379.y = fragment_input_0.y;
					fragment_unnamed_61.x = 1.0f;
					fragment_unnamed_379.z = -1.0f;
					while (true)
					{
						fragment_unnamed_76 = fragment_unnamed_379.z < 7.0f;
						fragment_unnamed_396 = 0.89999997615814208984375f < fragment_unnamed_61.x;
						fragment_unnamed_76 = fragment_unnamed_396 && fragment_unnamed_76;
						if (!fragment_unnamed_76)
						{
							break;
						}
						fragment_unnamed_379 = fragment_unnamed_55.xyz + fragment_unnamed_379;
						fragment_unnamed_64 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_379.xy, 0.0f);
						fragment_unnamed_417.x = (fragment_unnamed_64.x * 5.0f) + (-3.75f);
						fragment_unnamed_417.x = abs(fragment_unnamed_417.x) * fragment_unnamed_64.x;
						fragment_unnamed_430.x = round(fragment_unnamed_417.x);
						fragment_unnamed_430.y = round(fragment_unnamed_64.y);
						fragment_unnamed_61.x = dot(fragment_unnamed_430.xy, 0.5f.xx);
					}
					fragment_unnamed_55.x = fragment_unnamed_379.z;
					fragment_unnamed_417 = (_MainTex_TexelSize.xy * float2(1.0f, 0.0f)) + fragment_input_0;
					fragment_unnamed_64 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_417, 0.0f);
					fragment_unnamed_76 = 0.0f < fragment_unnamed_64.x;
					if (fragment_unnamed_76)
					{
						fragment_unnamed_64.x = _MainTex_TexelSize.xy.x;
						fragment_unnamed_64.y = _MainTex_TexelSize.xy.y;
						fragment_unnamed_64.z = 1.0f;
						fragment_unnamed_430.x = fragment_unnamed_116.x;
						fragment_unnamed_430.y = fragment_input_0.y;
						fragment_unnamed_417.x = 0.0f;
						fragment_unnamed_430.z = -1.0f;
						fragment_unnamed_61.y = 1.0f;
						while (true)
						{
							fragment_unnamed_483.x = fragment_unnamed_430.z < 7.0f;
							fragment_unnamed_488 = 0.89999997615814208984375f < fragment_unnamed_61.y;
							fragment_unnamed_483.x = fragment_unnamed_488 && fragment_unnamed_483.x;
							if (!fragment_unnamed_483.x)
							{
								break;
							}
							float4 fragment_unnamed_505 = fragment_unnamed_430;
							float3 fragment_unnamed_507 = fragment_unnamed_64.xyz + fragment_unnamed_505.xyz;
							fragment_unnamed_430.x = fragment_unnamed_507.x;
							fragment_unnamed_430.y = fragment_unnamed_507.y;
							fragment_unnamed_430.z = fragment_unnamed_507.z;
							fragment_unnamed_514 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_430.xy, 0.0f);
							fragment_unnamed_519.x = (fragment_unnamed_514.x * 5.0f) + (-3.75f);
							fragment_unnamed_519.x = abs(fragment_unnamed_519.x) * fragment_unnamed_514.x;
							fragment_unnamed_417.y = round(fragment_unnamed_519.x);
							fragment_unnamed_417.x = round(fragment_unnamed_514.y);
							fragment_unnamed_61.y = dot(fragment_unnamed_417.yx, 0.5f.xx);
						}
						fragment_unnamed_22 = 0.89999997615814208984375f < fragment_unnamed_417.x;
						fragment_unnamed_116.x = float(fragment_unnamed_22);
						fragment_unnamed_55.z = fragment_unnamed_116.x + fragment_unnamed_430.z;
					}
					else
					{
						fragment_unnamed_55.z = 0.0f;
						fragment_unnamed_61.y = 0.0f;
					}
					fragment_unnamed_116.x = fragment_unnamed_55.z + fragment_unnamed_55.x;
					fragment_unnamed_22 = 2.0f < fragment_unnamed_116.x;
					if (fragment_unnamed_22)
					{
						fragment_unnamed_55.y = -fragment_unnamed_55.x;
						fragment_unnamed_64 = (fragment_unnamed_55.yyzz * _MainTex_TexelSize.xyxy) + fragment_input_0.xyxy;
						fragment_unnamed_430 = (_MainTex_TexelSize.xyxy * float4(-1.0f, 0.0f, 0.0f, -1.0f)) + fragment_unnamed_64.xyxy;
						fragment_unnamed_514 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_430.xy, 0.0f);
						fragment_unnamed_430 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_430.zw, 0.0f).yzxw;
						float2 fragment_unnamed_604 = (_MainTex_TexelSize.xy * float2(1.0f, 0.0f)) + fragment_unnamed_64.zw;
						fragment_unnamed_116.x = fragment_unnamed_604.x;
						fragment_unnamed_116.y = fragment_unnamed_604.y;
						fragment_unnamed_64 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_116.xy, 0.0f);
						fragment_unnamed_430.x = fragment_unnamed_514.y;
						fragment_unnamed_430.y = fragment_unnamed_64.yx.x;
						fragment_unnamed_430.w = fragment_unnamed_64.yx.y;
						float2 fragment_unnamed_627 = (fragment_unnamed_430.xy * 2.0f.xx) + fragment_unnamed_430.zw;
						fragment_unnamed_116.x = fragment_unnamed_627.x;
						fragment_unnamed_116.y = fragment_unnamed_627.y;
						fragment_unnamed_483 = bool4(fragment_unnamed_61.xyxy.x >= 0.89999997615814208984375f.xxxx.x, fragment_unnamed_61.xyxy.y >= 0.89999997615814208984375f.xxxx.y, fragment_unnamed_61.xyxy.z >= 0.89999997615814208984375f.xxxx.z, fragment_unnamed_61.xyxy.w >= 0.89999997615814208984375f.xxxx.w).xy;
						float3 hlslcc_movcTemp_1 = fragment_unnamed_116;
						float fragment_unnamed_641;
						if (fragment_unnamed_483.x)
						{
							fragment_unnamed_641 = 0.0f;
						}
						else
						{
							fragment_unnamed_641 = fragment_unnamed_116.x;
						}
						hlslcc_movcTemp_1.x = fragment_unnamed_641;
						float fragment_unnamed_651;
						if (fragment_unnamed_483.y)
						{
							fragment_unnamed_651 = 0.0f;
						}
						else
						{
							fragment_unnamed_651 = fragment_unnamed_116.y;
						}
						hlslcc_movcTemp_1.y = fragment_unnamed_651;
						fragment_unnamed_116 = hlslcc_movcTemp_1;
						float3 fragment_unnamed_660 = fragment_unnamed_116;
						float2 fragment_unnamed_665 = (fragment_unnamed_660.xy * 20.0f.xx) + fragment_unnamed_55.xz;
						fragment_unnamed_116.x = fragment_unnamed_665.x;
						fragment_unnamed_116.y = fragment_unnamed_665.y;
						float3 fragment_unnamed_670 = fragment_unnamed_116;
						float2 fragment_unnamed_673 = (fragment_unnamed_670.xy * float2(0.0062500000931322574615478515625f, 0.001785714295692741870880126953125f)) + float2(0.503125011920928955078125f, 0.0008928571478463709354400634765625f);
						fragment_unnamed_116.x = fragment_unnamed_673.x;
						fragment_unnamed_116.y = fragment_unnamed_673.y;
						fragment_unnamed_55 = _AreaTex.SampleLevel(sampler_AreaTex, fragment_unnamed_116.xy, 0.0f);
						float4 fragment_unnamed_682 = fragment_unnamed_40;
						float2 fragment_unnamed_686 = fragment_unnamed_682.xy + fragment_unnamed_55.yx;
						fragment_unnamed_40.x = fragment_unnamed_686.x;
						fragment_unnamed_40.y = fragment_unnamed_686.y;
					}
					fragment_unnamed_22 = (-fragment_unnamed_40.y) == fragment_unnamed_40.x;
					if (fragment_unnamed_22)
					{
						fragment_unnamed_55.x = fragment_input_1.xy.x;
						fragment_unnamed_55.y = fragment_input_1.xy.y;
						fragment_unnamed_55.z = 1.0f;
						fragment_unnamed_61.x = 0.0f;
						while (true)
						{
							fragment_unnamed_22 = fragment_input_2.x < fragment_unnamed_55.x;
							fragment_unnamed_76 = 0.828100025653839111328125f < fragment_unnamed_55.z;
							fragment_unnamed_22 = fragment_unnamed_76 && fragment_unnamed_22;
							fragment_unnamed_76 = fragment_unnamed_61.x == 0.0f;
							fragment_unnamed_22 = fragment_unnamed_76 && fragment_unnamed_22;
							if (!fragment_unnamed_22)
							{
								break;
							}
							fragment_unnamed_61 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_55.xy, 0.0f);
							float4 fragment_unnamed_749 = fragment_unnamed_55;
							float2 fragment_unnamed_751 = (_MainTex_TexelSize.xy * float2(-2.0f, -0.0f)) + fragment_unnamed_749.xy;
							fragment_unnamed_55.x = fragment_unnamed_751.x;
							fragment_unnamed_55.y = fragment_unnamed_751.y;
							fragment_unnamed_55.z = fragment_unnamed_61.y;
						}
						fragment_unnamed_61.y = fragment_unnamed_55.xz.x;
						fragment_unnamed_61.z = fragment_unnamed_55.xz.y;
						float2 fragment_unnamed_772 = (fragment_unnamed_61.xz * float2(0.5f, -2.0f)) + float2(0.0078125f, 2.03125f);
						fragment_unnamed_116.x = fragment_unnamed_772.x;
						fragment_unnamed_116.y = fragment_unnamed_772.y;
						fragment_unnamed_55 = _SearchTex.SampleLevel(sampler_SearchTex, fragment_unnamed_116.xy, 0.0f);
						fragment_unnamed_116.x = (fragment_unnamed_55.w * (-2.007874011993408203125f)) + 3.25f;
						fragment_unnamed_55.x = (_MainTex_TexelSize.x * fragment_unnamed_116.x) + fragment_unnamed_61.y;
						fragment_unnamed_55.y = fragment_input_3.y;
						fragment_unnamed_61 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_55.xy, 0.0f);
						fragment_unnamed_64.x = fragment_input_1.zw.x;
						fragment_unnamed_64.y = fragment_input_1.zw.y;
						fragment_unnamed_64.z = 1.0f;
						fragment_unnamed_430.x = 0.0f;
						while (true)
						{
							fragment_unnamed_22 = fragment_unnamed_64.x < fragment_input_2.y;
							fragment_unnamed_76 = 0.828100025653839111328125f < fragment_unnamed_64.z;
							fragment_unnamed_22 = fragment_unnamed_76 && fragment_unnamed_22;
							fragment_unnamed_76 = fragment_unnamed_430.x == 0.0f;
							fragment_unnamed_22 = fragment_unnamed_76 && fragment_unnamed_22;
							if (!fragment_unnamed_22)
							{
								break;
							}
							fragment_unnamed_430 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_64.xy, 0.0f);
							float4 fragment_unnamed_849 = fragment_unnamed_64;
							float2 fragment_unnamed_851 = (_MainTex_TexelSize.xy * float2(2.0f, 0.0f)) + fragment_unnamed_849.xy;
							fragment_unnamed_64.x = fragment_unnamed_851.x;
							fragment_unnamed_64.y = fragment_unnamed_851.y;
							fragment_unnamed_64.z = fragment_unnamed_430.y;
						}
						fragment_unnamed_430.y = fragment_unnamed_64.xz.x;
						fragment_unnamed_430.z = fragment_unnamed_64.xz.y;
						float2 fragment_unnamed_870 = (fragment_unnamed_430.xz * float2(0.5f, -2.0f)) + float2(0.5234375f, 2.03125f);
						fragment_unnamed_116.x = fragment_unnamed_870.x;
						fragment_unnamed_116.y = fragment_unnamed_870.y;
						fragment_unnamed_64 = _SearchTex.SampleLevel(sampler_SearchTex, fragment_unnamed_116.xy, 0.0f);
						fragment_unnamed_116.x = (fragment_unnamed_64.w * (-2.007874011993408203125f)) + 3.25f;
						fragment_unnamed_55.z = ((-_MainTex_TexelSize.x) * fragment_unnamed_116.x) + fragment_unnamed_430.y;
						fragment_unnamed_64 = (_MainTex_TexelSize.zzzz * fragment_unnamed_55.zxzx) + (-fragment_input_4.xxxx);
						fragment_unnamed_64 = round(fragment_unnamed_64);
						float2 fragment_unnamed_909 = sqrt(abs(fragment_unnamed_64.wz));
						fragment_unnamed_116.x = fragment_unnamed_909.x;
						fragment_unnamed_116.y = fragment_unnamed_909.y;
						fragment_unnamed_519 = (_MainTex_TexelSize.xy * float2(1.0f, 0.0f)) + fragment_unnamed_55.zy;
						fragment_unnamed_430 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_519, 0.0f).yxzw;
						fragment_unnamed_430.x = fragment_unnamed_61.x;
						fragment_unnamed_519 = fragment_unnamed_430.xy * 4.0f.xx;
						fragment_unnamed_519 = round(fragment_unnamed_519);
						float3 fragment_unnamed_938 = fragment_unnamed_116;
						float2 fragment_unnamed_940 = (fragment_unnamed_519 * 16.0f.xx) + fragment_unnamed_938.xy;
						fragment_unnamed_116.x = fragment_unnamed_940.x;
						fragment_unnamed_116.y = fragment_unnamed_940.y;
						float3 fragment_unnamed_945 = fragment_unnamed_116;
						float2 fragment_unnamed_950 = (fragment_unnamed_945.xy * float2(0.0062500000931322574615478515625f, 0.001785714295692741870880126953125f)) + float2(0.00312500004656612873077392578125f, 0.0008928571478463709354400634765625f);
						fragment_unnamed_116.x = fragment_unnamed_950.x;
						fragment_unnamed_116.y = fragment_unnamed_950.y;
						fragment_unnamed_61 = _AreaTex.SampleLevel(sampler_AreaTex, fragment_unnamed_116.xy, 0.0f);
						float4 fragment_unnamed_962 = abs(fragment_unnamed_64);
						float4 fragment_unnamed_965 = abs(fragment_unnamed_64.wzwz);
						fragment_unnamed_960 = bool4(fragment_unnamed_962.x >= fragment_unnamed_965.x, fragment_unnamed_962.y >= fragment_unnamed_965.y, fragment_unnamed_962.z >= fragment_unnamed_965.z, fragment_unnamed_962.w >= fragment_unnamed_965.w);
						fragment_unnamed_64.x = float(fragment_unnamed_960.x);
						fragment_unnamed_64.y = float(fragment_unnamed_960.y);
						fragment_unnamed_64.z = fragment_unnamed_960.z ? 0.75f : 0.0f;
						fragment_unnamed_64.w = fragment_unnamed_960.w ? 0.75f : 0.0f;
						fragment_unnamed_116.x = fragment_unnamed_64.y + fragment_unnamed_64.x;
						float3 fragment_unnamed_992 = fragment_unnamed_116;
						float2 fragment_unnamed_994 = fragment_unnamed_64.zw / fragment_unnamed_992.xx;
						fragment_unnamed_116.x = fragment_unnamed_994.x;
						fragment_unnamed_116.y = fragment_unnamed_994.y;
						fragment_unnamed_55.w = fragment_input_0.y;
						fragment_unnamed_519 = (_MainTex_TexelSize.xy * float2(0.0f, 1.0f)) + fragment_unnamed_55.xw;
						fragment_unnamed_64 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_519, 0.0f);
						fragment_unnamed_1012 = ((-fragment_unnamed_116.x) * fragment_unnamed_64.x) + 1.0f;
						fragment_unnamed_519 = fragment_unnamed_55.zw + _MainTex_TexelSize.xy;
						fragment_unnamed_64 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_519, 0.0f);
						fragment_unnamed_64.x = ((-fragment_unnamed_116.y) * fragment_unnamed_64.x) + fragment_unnamed_1012;
						fragment_unnamed_64.x = clamp(fragment_unnamed_64.x, 0.0f, 1.0f);
						fragment_unnamed_55 = (_MainTex_TexelSize.xyxy * float4(0.0f, -2.0f, 1.0f, -2.0f)) + fragment_unnamed_55.xwzw;
						fragment_unnamed_430 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_55.xy, 0.0f);
						fragment_unnamed_116.x = ((-fragment_unnamed_116.x) * fragment_unnamed_430.x) + 1.0f;
						fragment_unnamed_55 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_55.zw, 0.0f);
						fragment_unnamed_64.y = ((-fragment_unnamed_116.y) * fragment_unnamed_55.x) + fragment_unnamed_116.x;
						fragment_unnamed_64.y = clamp(fragment_unnamed_64.y, 0.0f, 1.0f);
						float2 fragment_unnamed_1084 = fragment_unnamed_61.xy * fragment_unnamed_64.xy;
						fragment_output_0.x = fragment_unnamed_1084.x;
						fragment_output_0.y = fragment_unnamed_1084.y;
					}
					else
					{
						fragment_output_0.x = fragment_unnamed_40.xy.x;
						fragment_output_0.y = fragment_unnamed_40.xy.y;
						fragment_unnamed_9.x = 0.0f;
					}
				}
				else
				{
					fragment_output_0.x = 0.0f;
					fragment_output_0.y = 0.0f;
				}
				fragment_unnamed_1104 = 0.0f < fragment_unnamed_9.x;
				if (fragment_unnamed_1104)
				{
					fragment_unnamed_9.x = fragment_input_3.xy.x;
					fragment_unnamed_9.y = fragment_input_3.xy.y;
					fragment_unnamed_9.z = 1.0f;
					fragment_unnamed_40.x = 0.0f;
					while (true)
					{
						fragment_unnamed_396 = fragment_input_2.z < fragment_unnamed_9.y;
						fragment_unnamed_1129.x = 0.828100025653839111328125f < fragment_unnamed_9.z;
						fragment_unnamed_396 = fragment_unnamed_396 && fragment_unnamed_1129.x;
						fragment_unnamed_1129.x = fragment_unnamed_40.x == 0.0f;
						fragment_unnamed_396 = fragment_unnamed_396 && fragment_unnamed_1129.x;
						if (!fragment_unnamed_396)
						{
							break;
						}
						fragment_unnamed_40 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_9.xy, 0.0f).yxzw;
						float4 fragment_unnamed_1160 = fragment_unnamed_9;
						float2 fragment_unnamed_1162 = (_MainTex_TexelSize.xy * float2(-0.0f, -2.0f)) + fragment_unnamed_1160.xy;
						fragment_unnamed_9.x = fragment_unnamed_1162.x;
						fragment_unnamed_9.y = fragment_unnamed_1162.y;
						fragment_unnamed_9.z = fragment_unnamed_40.y;
					}
					fragment_unnamed_40.y = fragment_unnamed_9.yz.x;
					fragment_unnamed_40.z = fragment_unnamed_9.yz.y;
					float2 fragment_unnamed_1179 = (fragment_unnamed_40.xz * float2(0.5f, -2.0f)) + float2(0.0078125f, 2.03125f);
					fragment_unnamed_9.x = fragment_unnamed_1179.x;
					fragment_unnamed_9.y = fragment_unnamed_1179.y;
					fragment_unnamed_9 = _SearchTex.SampleLevel(sampler_SearchTex, fragment_unnamed_9.xy, 0.0f);
					fragment_unnamed_9.x = (fragment_unnamed_9.w * (-2.007874011993408203125f)) + 3.25f;
					fragment_unnamed_9.x = (_MainTex_TexelSize.y * fragment_unnamed_9.x) + fragment_unnamed_40.y;
					fragment_unnamed_9.y = fragment_input_1.x;
					fragment_unnamed_40 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_9.yx, 0.0f);
					fragment_unnamed_55.x = fragment_input_3.zw.x;
					fragment_unnamed_55.y = fragment_input_3.zw.y;
					fragment_unnamed_55.z = 1.0f;
					fragment_unnamed_61.x = 0.0f;
					while (true)
					{
						fragment_unnamed_1222 = fragment_unnamed_55.y < fragment_input_2.w;
						fragment_unnamed_483.x = 0.828100025653839111328125f < fragment_unnamed_55.z;
						fragment_unnamed_1222 = fragment_unnamed_483.x && fragment_unnamed_1222;
						fragment_unnamed_483.x = fragment_unnamed_61.x == 0.0f;
						fragment_unnamed_1222 = fragment_unnamed_483.x && fragment_unnamed_1222;
						if (!fragment_unnamed_1222)
						{
							break;
						}
						fragment_unnamed_61 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_55.xy, 0.0f).yxzw;
						float4 fragment_unnamed_1258 = fragment_unnamed_55;
						float2 fragment_unnamed_1260 = (_MainTex_TexelSize.xy * float2(0.0f, 2.0f)) + fragment_unnamed_1258.xy;
						fragment_unnamed_55.x = fragment_unnamed_1260.x;
						fragment_unnamed_55.y = fragment_unnamed_1260.y;
						fragment_unnamed_55.z = fragment_unnamed_61.y;
					}
					fragment_unnamed_61.y = fragment_unnamed_55.yz.x;
					fragment_unnamed_61.z = fragment_unnamed_55.yz.y;
					float2 fragment_unnamed_1277 = (fragment_unnamed_61.xz * float2(0.5f, -2.0f)) + float2(0.5234375f, 2.03125f);
					fragment_unnamed_40.x = fragment_unnamed_1277.x;
					fragment_unnamed_40.z = fragment_unnamed_1277.y;
					fragment_unnamed_55 = _SearchTex.SampleLevel(sampler_SearchTex, fragment_unnamed_40.xz, 0.0f);
					fragment_unnamed_40.x = (fragment_unnamed_55.w * (-2.007874011993408203125f)) + 3.25f;
					fragment_unnamed_9.z = ((-_MainTex_TexelSize.y) * fragment_unnamed_40.x) + fragment_unnamed_61.y;
					fragment_unnamed_55 = (_MainTex_TexelSize.wwww * fragment_unnamed_9.zxzx) + (-fragment_input_4.yyyy);
					fragment_unnamed_55 = round(fragment_unnamed_55);
					float2 fragment_unnamed_1315 = sqrt(abs(fragment_unnamed_55.wz));
					fragment_unnamed_40.x = fragment_unnamed_1315.x;
					fragment_unnamed_40.z = fragment_unnamed_1315.y;
					float2 fragment_unnamed_1325 = (_MainTex_TexelSize.xy * float2(0.0f, 1.0f)) + fragment_unnamed_9.yz;
					fragment_unnamed_61.x = fragment_unnamed_1325.x;
					fragment_unnamed_61.y = fragment_unnamed_1325.y;
					fragment_unnamed_61 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_61.xy, 0.0f);
					fragment_unnamed_61.x = fragment_unnamed_40.y;
					float2 fragment_unnamed_1339 = fragment_unnamed_61.xy * 4.0f.xx;
					fragment_unnamed_269.x = fragment_unnamed_1339.x;
					fragment_unnamed_269.z = fragment_unnamed_1339.y;
					float3 fragment_unnamed_1344 = fragment_unnamed_269;
					float2 fragment_unnamed_1346 = round(fragment_unnamed_1344.xz);
					fragment_unnamed_269.x = fragment_unnamed_1346.x;
					fragment_unnamed_269.z = fragment_unnamed_1346.y;
					float4 fragment_unnamed_1354 = fragment_unnamed_40;
					float2 fragment_unnamed_1356 = (fragment_unnamed_269.xz * 16.0f.xx) + fragment_unnamed_1354.xz;
					fragment_unnamed_40.x = fragment_unnamed_1356.x;
					fragment_unnamed_40.y = fragment_unnamed_1356.y;
					float4 fragment_unnamed_1361 = fragment_unnamed_40;
					float2 fragment_unnamed_1364 = (fragment_unnamed_1361.xy * float2(0.0062500000931322574615478515625f, 0.001785714295692741870880126953125f)) + float2(0.00312500004656612873077392578125f, 0.0008928571478463709354400634765625f);
					fragment_unnamed_40.x = fragment_unnamed_1364.x;
					fragment_unnamed_40.y = fragment_unnamed_1364.y;
					fragment_unnamed_40 = _AreaTex.SampleLevel(sampler_AreaTex, fragment_unnamed_40.xy, 0.0f);
					float4 fragment_unnamed_1374 = abs(fragment_unnamed_55);
					float4 fragment_unnamed_1377 = abs(fragment_unnamed_55.wzwz);
					fragment_unnamed_1129 = bool4(fragment_unnamed_1374.x >= fragment_unnamed_1377.x, fragment_unnamed_1374.y >= fragment_unnamed_1377.y, fragment_unnamed_1374.z >= fragment_unnamed_1377.z, fragment_unnamed_1374.w >= fragment_unnamed_1377.w);
					fragment_unnamed_55.x = float(fragment_unnamed_1129.x);
					fragment_unnamed_55.y = float(fragment_unnamed_1129.y);
					fragment_unnamed_55.z = fragment_unnamed_1129.z ? 0.75f : 0.0f;
					fragment_unnamed_55.w = fragment_unnamed_1129.w ? 0.75f : 0.0f;
					fragment_unnamed_116.x = fragment_unnamed_55.y + fragment_unnamed_55.x;
					fragment_unnamed_519 = fragment_unnamed_55.zw / fragment_unnamed_116.xx;
					fragment_unnamed_9.w = fragment_input_0.x;
					float2 fragment_unnamed_1414 = (_MainTex_TexelSize.xy * float2(1.0f, 0.0f)) + fragment_unnamed_9.wx;
					fragment_unnamed_55.x = fragment_unnamed_1414.x;
					fragment_unnamed_55.y = fragment_unnamed_1414.y;
					fragment_unnamed_55 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_55.xy, 0.0f);
					fragment_unnamed_116.x = ((-fragment_unnamed_519.x) * fragment_unnamed_55.y) + 1.0f;
					float2 fragment_unnamed_1435 = fragment_unnamed_9.wz + _MainTex_TexelSize.xy;
					fragment_unnamed_55.x = fragment_unnamed_1435.x;
					fragment_unnamed_55.y = fragment_unnamed_1435.y;
					fragment_unnamed_55 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_55.xy, 0.0f);
					fragment_unnamed_1444.x = ((-fragment_unnamed_519.y) * fragment_unnamed_55.y) + fragment_unnamed_116.x;
					fragment_unnamed_1444.x = clamp(fragment_unnamed_1444.x, 0.0f, 1.0f);
					fragment_unnamed_9 = (_MainTex_TexelSize.xyxy * float4(-2.0f, 0.0f, -2.0f, 1.0f)) + fragment_unnamed_9.wxwz;
					fragment_unnamed_61 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_9.xy, 0.0f);
					fragment_unnamed_9.x = ((-fragment_unnamed_519.x) * fragment_unnamed_61.y) + 1.0f;
					fragment_unnamed_61 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_9.zw, 0.0f);
					fragment_unnamed_1444.y = ((-fragment_unnamed_519.y) * fragment_unnamed_61.y) + fragment_unnamed_9.x;
					fragment_unnamed_1444.y = clamp(fragment_unnamed_1444.y, 0.0f, 1.0f);
					float2 fragment_unnamed_1499 = fragment_unnamed_40.xy * fragment_unnamed_1444;
					fragment_output_0.z = fragment_unnamed_1499.x;
					fragment_output_0.w = fragment_unnamed_1499.y;
				}
				else
				{
					fragment_output_0.z = 0.0f;
					fragment_output_0.w = 0.0f;
				}
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				fragment_input_0 = stage_input.fragment_input_0;
				fragment_input_1 = stage_input.fragment_input_1;
				fragment_input_2 = stage_input.fragment_input_2;
				fragment_input_3 = stage_input.fragment_input_3;
				fragment_input_4 = stage_input.fragment_input_4;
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
			GpuProgramID 431434

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag


			float4 _MainTex_TexelSize;

			static float4 gl_Position;
			static float3 vertex_input_0;
			static float2 vertex_output_0;
			static float4 vertex_output_1;

			struct Vertex_Stage_Input
			{
				float3 vertex_input_0 : POSITION0; // in_POSITION0
			};

			struct Vertex_Stage_Output
			{
				float2 vertex_output_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_1 : TEXCOORD1; // vs_TEXCOORD1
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
				vertex_output_0 = vertex_unnamed_38;
				vertex_output_1 = (_MainTex_TexelSize.xyxy * float4(1.0f, 0.0f, 0.0f, 1.0f)) + vertex_unnamed_38.xyxy;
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

			Texture2D<float4> _BlendTex;
			SamplerState sampler_BlendTex;
			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float4 fragment_input_0;
			static float2 fragment_input_1;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float2 fragment_input_1 : TEXCOORD0; // vs_TEXCOORD0
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float4 fragment_unnamed_21;
			static float4 fragment_unnamed_26;
			static bool fragment_unnamed_51;
			static float fragment_unnamed_74;

			void frag_main()
			{
				fragment_unnamed_9 = _BlendTex.Sample(sampler_BlendTex, fragment_input_0.xy);
				fragment_unnamed_21 = _BlendTex.Sample(sampler_BlendTex, fragment_input_0.zw);
				fragment_unnamed_26 = _BlendTex.Sample(sampler_BlendTex, fragment_input_1).ywzx;
				fragment_unnamed_26.x = fragment_unnamed_9.w;
				fragment_unnamed_26.y = fragment_unnamed_21.y;
				fragment_unnamed_9.x = dot(fragment_unnamed_26, 1.0f.xxxx);
				fragment_unnamed_51 = fragment_unnamed_9.x < 9.9999997473787516355514526367188e-06f;
				if (fragment_unnamed_51)
				{
					fragment_output_0 = _MainTex.SampleLevel(sampler_MainTex, fragment_input_1, 0.0f);
				}
				else
				{
					fragment_unnamed_9.x = max(fragment_unnamed_9.w, fragment_unnamed_26.z);
					fragment_unnamed_74 = max(fragment_unnamed_26.w, fragment_unnamed_26.y);
					fragment_unnamed_51 = fragment_unnamed_74 < fragment_unnamed_9.x;
					float fragment_unnamed_86;
					if (fragment_unnamed_51)
					{
						fragment_unnamed_86 = fragment_unnamed_9.w;
					}
					else
					{
						fragment_unnamed_86 = 0.0f;
					}
					fragment_unnamed_21.x = fragment_unnamed_86;
					float fragment_unnamed_95;
					if (fragment_unnamed_51)
					{
						fragment_unnamed_95 = fragment_unnamed_26.z;
					}
					else
					{
						fragment_unnamed_95 = 0.0f;
					}
					fragment_unnamed_21.z = fragment_unnamed_95;
					float2 fragment_unnamed_105;
					if (fragment_unnamed_51)
					{
						fragment_unnamed_105 = 0.0f.xx;
					}
					else
					{
						fragment_unnamed_105 = fragment_unnamed_26.yw;
					}
					fragment_unnamed_21.y = fragment_unnamed_105.x;
					fragment_unnamed_21.w = fragment_unnamed_105.y;
					float fragment_unnamed_118;
					if (fragment_unnamed_51)
					{
						fragment_unnamed_118 = fragment_unnamed_9.w;
					}
					else
					{
						fragment_unnamed_118 = fragment_unnamed_26.y;
					}
					fragment_unnamed_26.x = fragment_unnamed_118;
					float fragment_unnamed_129;
					if (fragment_unnamed_51)
					{
						fragment_unnamed_129 = fragment_unnamed_26.z;
					}
					else
					{
						fragment_unnamed_129 = fragment_unnamed_26.w;
					}
					fragment_unnamed_26.y = fragment_unnamed_129;
					fragment_unnamed_9.x = dot(fragment_unnamed_26.xy, 1.0f.xx);
					float4 fragment_unnamed_146 = fragment_unnamed_9;
					float2 fragment_unnamed_148 = fragment_unnamed_26.xy / fragment_unnamed_146.xx;
					fragment_unnamed_9.x = fragment_unnamed_148.x;
					fragment_unnamed_9.y = fragment_unnamed_148.y;
					fragment_unnamed_26 = _MainTex_TexelSize.xyxy * float4(1.0f, 1.0f, -1.0f, -1.0f);
					fragment_unnamed_21 = (fragment_unnamed_21 * fragment_unnamed_26) + fragment_input_1.xyxy;
					fragment_unnamed_26 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_21.xy, 0.0f);
					fragment_unnamed_21 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_21.zw, 0.0f);
					fragment_unnamed_21 = fragment_unnamed_9.yyyy * fragment_unnamed_21;
					fragment_output_0 = (fragment_unnamed_9.xxxx * fragment_unnamed_26) + fragment_unnamed_21;
				}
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
	}
}
