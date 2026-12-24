Shader "Hidden/PostProcessing/MotionBlur"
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
			GpuProgramID 46440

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


			float _VelocityScale;
			float4 _CameraMotionVectorsTexture_TexelSize;
			float _RcpMaxBlurRadius;
			float4 unity_OrthoParams;
			float4 _ZBufferParams;

			Texture2D<float4> _CameraMotionVectorsTexture;
			SamplerState sampler_CameraMotionVectorsTexture;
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

			static float2 fragment_unnamed_9;
			static float4 fragment_unnamed_28;
			static float fragment_unnamed_42;
			static float fragment_unnamed_87;

			void frag_main()
			{
				fragment_unnamed_9.x = _VelocityScale * 0.5f;
				fragment_unnamed_9 = fragment_unnamed_9.xx * _CameraMotionVectorsTexture_TexelSize.zw;
				fragment_unnamed_28 = _CameraMotionVectorsTexture.Sample(sampler_CameraMotionVectorsTexture, fragment_input_0);
				fragment_unnamed_9 *= fragment_unnamed_28.xy;
				fragment_unnamed_42 = dot(fragment_unnamed_9, fragment_unnamed_9);
				fragment_unnamed_42 = sqrt(fragment_unnamed_42);
				fragment_unnamed_42 *= _RcpMaxBlurRadius;
				fragment_unnamed_42 = max(fragment_unnamed_42, 1.0f);
				fragment_unnamed_9 /= fragment_unnamed_42.xx;
				fragment_unnamed_9 = (fragment_unnamed_9 * _RcpMaxBlurRadius.xx) + 1.0f.xx;
				float2 fragment_unnamed_69 = fragment_unnamed_9 * 0.5f.xx;
				fragment_output_0.x = fragment_unnamed_69.x;
				fragment_output_0.y = fragment_unnamed_69.y;
				fragment_unnamed_9.x = (-unity_OrthoParams.w) + 1.0f;
				fragment_unnamed_28 = _CameraDepthTexture.Sample(sampler_CameraDepthTexture, fragment_input_0);
				fragment_unnamed_87 = fragment_unnamed_28.x * _ZBufferParams.x;
				fragment_unnamed_9.x = (fragment_unnamed_9.x * fragment_unnamed_87) + _ZBufferParams.y;
				fragment_unnamed_87 = ((-unity_OrthoParams.w) * fragment_unnamed_87) + 1.0f;
				fragment_output_0.z = fragment_unnamed_87 / fragment_unnamed_9.x;
				fragment_output_0.w = 0.0f;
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
			GpuProgramID 112244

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
			float _MaxBlurRadius;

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
			static float4 fragment_unnamed_24;
			static float fragment_unnamed_75;
			static bool fragment_unnamed_83;
			static float fragment_unnamed_103;
			static float4 fragment_unnamed_116;
			static float fragment_unnamed_145;
			static bool fragment_unnamed_151;

			void frag_main()
			{
				fragment_unnamed_9 = (_MainTex_TexelSize.xyxy * float4(-0.5f, -0.5f, 0.5f, -0.5f)) + fragment_input_0.xyxy;
				fragment_unnamed_24 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.xy);
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.zw);
				float4 fragment_unnamed_37 = fragment_unnamed_9;
				float2 fragment_unnamed_44 = (fragment_unnamed_37.xy * 2.0f.xx) + (-1.0f).xx;
				fragment_unnamed_9.x = fragment_unnamed_44.x;
				fragment_unnamed_9.y = fragment_unnamed_44.y;
				float2 fragment_unnamed_56 = (fragment_unnamed_24.xy * 2.0f.xx) + (-1.0f).xx;
				fragment_unnamed_9.z = fragment_unnamed_56.x;
				fragment_unnamed_9.w = fragment_unnamed_56.y;
				fragment_unnamed_9 *= _MaxBlurRadius.xxxx;
				fragment_unnamed_24.x = dot(fragment_unnamed_9.zw, fragment_unnamed_9.zw);
				fragment_unnamed_75 = dot(fragment_unnamed_9.xy, fragment_unnamed_9.xy);
				fragment_unnamed_83 = fragment_unnamed_24.x < fragment_unnamed_75;
				float2 fragment_unnamed_90;
				if (fragment_unnamed_83)
				{
					fragment_unnamed_90 = fragment_unnamed_9.xy;
				}
				else
				{
					fragment_unnamed_90 = fragment_unnamed_9.zw;
				}
				fragment_unnamed_9.x = fragment_unnamed_90.x;
				fragment_unnamed_9.y = fragment_unnamed_90.y;
				fragment_unnamed_103 = dot(fragment_unnamed_9.xy, fragment_unnamed_9.xy);
				fragment_unnamed_24 = (_MainTex_TexelSize.xyxy * float4(-0.5f, 0.5f, 0.5f, 0.5f)) + fragment_input_0.xyxy;
				fragment_unnamed_116 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_24.xy);
				fragment_unnamed_24 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_24.zw);
				float4 fragment_unnamed_125 = fragment_unnamed_24;
				float2 fragment_unnamed_128 = (fragment_unnamed_125.xy * 2.0f.xx) + (-1.0f).xx;
				fragment_unnamed_24.x = fragment_unnamed_128.x;
				fragment_unnamed_24.y = fragment_unnamed_128.y;
				float2 fragment_unnamed_136 = (fragment_unnamed_116.xy * 2.0f.xx) + (-1.0f).xx;
				fragment_unnamed_24.z = fragment_unnamed_136.x;
				fragment_unnamed_24.w = fragment_unnamed_136.y;
				fragment_unnamed_24 *= _MaxBlurRadius.xxxx;
				fragment_unnamed_145 = dot(fragment_unnamed_24.zw, fragment_unnamed_24.zw);
				fragment_unnamed_151 = fragment_unnamed_103 < fragment_unnamed_145;
				float2 fragment_unnamed_156;
				if (fragment_unnamed_151)
				{
					fragment_unnamed_156 = fragment_unnamed_24.zw;
				}
				else
				{
					fragment_unnamed_156 = fragment_unnamed_9.xy;
				}
				fragment_unnamed_9.x = fragment_unnamed_156.x;
				fragment_unnamed_9.y = fragment_unnamed_156.y;
				fragment_unnamed_103 = dot(fragment_unnamed_9.xy, fragment_unnamed_9.xy);
				fragment_unnamed_145 = dot(fragment_unnamed_24.xy, fragment_unnamed_24.xy);
				fragment_unnamed_151 = fragment_unnamed_103 < fragment_unnamed_145;
				float2 fragment_unnamed_185;
				if (fragment_unnamed_151)
				{
					fragment_unnamed_185 = fragment_unnamed_24.xy;
				}
				else
				{
					fragment_unnamed_185 = fragment_unnamed_9.xy;
				}
				fragment_output_0.x = fragment_unnamed_185.x;
				fragment_output_0.y = fragment_unnamed_185.y;
				fragment_output_0.z = 0.0f;
				fragment_output_0.w = 0.0f;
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
			GpuProgramID 173868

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
			static float4 fragment_unnamed_24;
			static float fragment_unnamed_38;
			static float fragment_unnamed_44;
			static bool fragment_unnamed_52;
			static float4 fragment_unnamed_86;

			void frag_main()
			{
				fragment_unnamed_9 = (_MainTex_TexelSize.xyxy * float4(-0.5f, -0.5f, 0.5f, -0.5f)) + fragment_input_0.xyxy;
				fragment_unnamed_24 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.xy);
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.zw);
				fragment_unnamed_38 = dot(fragment_unnamed_24.xy, fragment_unnamed_24.xy);
				fragment_unnamed_44 = dot(fragment_unnamed_9.xy, fragment_unnamed_9.xy);
				fragment_unnamed_52 = fragment_unnamed_38 < fragment_unnamed_44;
				float2 fragment_unnamed_58;
				if (fragment_unnamed_52)
				{
					fragment_unnamed_58 = fragment_unnamed_9.xy;
				}
				else
				{
					fragment_unnamed_58 = fragment_unnamed_24.xy;
				}
				fragment_unnamed_9.x = fragment_unnamed_58.x;
				fragment_unnamed_9.y = fragment_unnamed_58.y;
				fragment_unnamed_38 = dot(fragment_unnamed_9.xy, fragment_unnamed_9.xy);
				fragment_unnamed_24 = (_MainTex_TexelSize.xyxy * float4(-0.5f, 0.5f, 0.5f, 0.5f)) + fragment_input_0.xyxy;
				fragment_unnamed_86 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_24.xy);
				fragment_unnamed_24 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_24.zw);
				fragment_unnamed_44 = dot(fragment_unnamed_86.xy, fragment_unnamed_86.xy);
				fragment_unnamed_52 = fragment_unnamed_38 < fragment_unnamed_44;
				float2 fragment_unnamed_104;
				if (fragment_unnamed_52)
				{
					fragment_unnamed_104 = fragment_unnamed_86.xy;
				}
				else
				{
					fragment_unnamed_104 = fragment_unnamed_9.xy;
				}
				fragment_unnamed_9.x = fragment_unnamed_104.x;
				fragment_unnamed_9.y = fragment_unnamed_104.y;
				fragment_unnamed_38 = dot(fragment_unnamed_9.xy, fragment_unnamed_9.xy);
				fragment_unnamed_44 = dot(fragment_unnamed_24.xy, fragment_unnamed_24.xy);
				fragment_unnamed_52 = fragment_unnamed_38 < fragment_unnamed_44;
				float2 fragment_unnamed_133;
				if (fragment_unnamed_52)
				{
					fragment_unnamed_133 = fragment_unnamed_24.xy;
				}
				else
				{
					fragment_unnamed_133 = fragment_unnamed_9.xy;
				}
				fragment_output_0.x = fragment_unnamed_133.x;
				fragment_output_0.y = fragment_unnamed_133.y;
				fragment_output_0.z = 0.0f;
				fragment_output_0.w = 0.0f;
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
			GpuProgramID 235972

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
			float2 _TileMaxOffs;
			int _TileMaxLoop;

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

			static float2 fragment_unnamed_9;
			static float4 fragment_unnamed_32;
			static float2 fragment_unnamed_45;
			static float2 fragment_unnamed_63;
			static float2 fragment_unnamed_74;
			static float2 fragment_unnamed_85;
			static float4 fragment_unnamed_96;
			static float fragment_unnamed_108;
			static bool fragment_unnamed_115;
			static int fragment_unnamed_151;
			static bool fragment_unnamed_152;
			static int fragment_unnamed_153;

			void frag_main()
			{
				fragment_unnamed_9 = (_MainTex_TexelSize.xy * float2(_TileMaxOffs.x, _TileMaxOffs.y)) + fragment_input_0;
				fragment_unnamed_32.y = 0.0f;
				fragment_unnamed_32.z = 0.0f;
				fragment_unnamed_32.x = _MainTex_TexelSize.xy.x;
				fragment_unnamed_32.w = _MainTex_TexelSize.xy.y;
				fragment_unnamed_45.x = 0.0f;
				fragment_unnamed_45.y = 0.0f;
				float2 fragment_unnamed_122;
				for (int fragment_unnamed_50 = 0; fragment_unnamed_50 < _TileMaxLoop; fragment_unnamed_50++)
				{
					fragment_unnamed_63.x = float(fragment_unnamed_50);
					fragment_unnamed_63 = (fragment_unnamed_32.xy * fragment_unnamed_63.xx) + fragment_unnamed_9;
					fragment_unnamed_74 = fragment_unnamed_45;
					for (int fragment_unnamed_76 = 0; fragment_unnamed_76 < _TileMaxLoop; fragment_unnamed_76++)
					{
						fragment_unnamed_85.x = float(fragment_unnamed_76);
						fragment_unnamed_85 = (fragment_unnamed_32.zw * fragment_unnamed_85.xx) + fragment_unnamed_63;
						fragment_unnamed_96 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_85);
						fragment_unnamed_85.x = dot(fragment_unnamed_74, fragment_unnamed_74);
						fragment_unnamed_108 = dot(fragment_unnamed_96.xy, fragment_unnamed_96.xy);
						fragment_unnamed_115 = fragment_unnamed_85.x < fragment_unnamed_108;
						if (fragment_unnamed_115)
						{
							fragment_unnamed_122 = fragment_unnamed_96.xy;
						}
						else
						{
							fragment_unnamed_122 = fragment_unnamed_74;
						}
						fragment_unnamed_74 = fragment_unnamed_122;
					}
					fragment_unnamed_45 = fragment_unnamed_74;
				}
				fragment_output_0.x = fragment_unnamed_45.x;
				fragment_output_0.y = fragment_unnamed_45.y;
				fragment_output_0.z = 0.0f;
				fragment_output_0.w = 0.0f;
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
			GpuProgramID 275397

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
			static float4 fragment_unnamed_24;
			static float fragment_unnamed_38;
			static float fragment_unnamed_44;
			static bool fragment_unnamed_52;
			static float4 fragment_unnamed_87;
			static float2 fragment_unnamed_132;
			static bool fragment_unnamed_142;
			static float4 fragment_unnamed_173;

			void frag_main()
			{
				fragment_unnamed_9 = (_MainTex_TexelSize.yyxy * float4(0.0f, 1.0f, 1.0f, 1.0f)) + fragment_input_0.xyxy;
				fragment_unnamed_24 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.xy);
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_9.zw);
				fragment_unnamed_38 = dot(fragment_unnamed_24.xy, fragment_unnamed_24.xy);
				fragment_unnamed_44 = dot(fragment_unnamed_9.xy, fragment_unnamed_9.xy);
				fragment_unnamed_52 = fragment_unnamed_38 < fragment_unnamed_44;
				float2 fragment_unnamed_58;
				if (fragment_unnamed_52)
				{
					fragment_unnamed_58 = fragment_unnamed_9.xy;
				}
				else
				{
					fragment_unnamed_58 = fragment_unnamed_24.xy;
				}
				fragment_unnamed_9.x = fragment_unnamed_58.x;
				fragment_unnamed_9.y = fragment_unnamed_58.y;
				fragment_unnamed_38 = dot(fragment_unnamed_9.xy, fragment_unnamed_9.xy);
				fragment_unnamed_24 = (_MainTex_TexelSize.xyxy * float4(1.0f, 0.0f, -1.0f, 1.0f)) + fragment_input_0.xyxy;
				fragment_unnamed_87 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_24.zw);
				fragment_unnamed_24 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_24.xy);
				fragment_unnamed_44 = dot(fragment_unnamed_87.xy, fragment_unnamed_87.xy);
				fragment_unnamed_52 = fragment_unnamed_44 < fragment_unnamed_38;
				float2 fragment_unnamed_105;
				if (fragment_unnamed_52)
				{
					fragment_unnamed_105 = fragment_unnamed_9.xy;
				}
				else
				{
					fragment_unnamed_105 = fragment_unnamed_87.xy;
				}
				fragment_unnamed_9.x = fragment_unnamed_105.x;
				fragment_unnamed_9.y = fragment_unnamed_105.y;
				fragment_unnamed_38 = dot(fragment_unnamed_9.xy, fragment_unnamed_9.xy);
				fragment_unnamed_44 = dot(fragment_unnamed_24.xy, fragment_unnamed_24.xy);
				fragment_unnamed_87 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_132 = fragment_unnamed_87.xy * 1.0099999904632568359375f.xx;
				fragment_unnamed_87.x = dot(fragment_unnamed_132, fragment_unnamed_132);
				fragment_unnamed_142 = fragment_unnamed_87.x < fragment_unnamed_44;
				float2 fragment_unnamed_148;
				if (fragment_unnamed_142)
				{
					fragment_unnamed_148 = fragment_unnamed_24.xy;
				}
				else
				{
					fragment_unnamed_148 = fragment_unnamed_132;
				}
				fragment_unnamed_24.x = fragment_unnamed_148.x;
				fragment_unnamed_24.y = fragment_unnamed_148.y;
				fragment_unnamed_44 = dot(fragment_unnamed_24.xy, fragment_unnamed_24.xy);
				fragment_unnamed_87 = ((-_MainTex_TexelSize.xyxy) * float4(-1.0f, 1.0f, 1.0f, 0.0f)) + fragment_input_0.xyxy;
				fragment_unnamed_173 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_87.zw);
				fragment_unnamed_87 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_87.xy);
				fragment_unnamed_132.x = dot(fragment_unnamed_173.xy, fragment_unnamed_173.xy);
				fragment_unnamed_142 = fragment_unnamed_132.x < fragment_unnamed_44;
				float2 fragment_unnamed_193;
				if (fragment_unnamed_142)
				{
					fragment_unnamed_193 = fragment_unnamed_24.xy;
				}
				else
				{
					fragment_unnamed_193 = fragment_unnamed_173.xy;
				}
				fragment_unnamed_24.x = fragment_unnamed_193.x;
				fragment_unnamed_24.y = fragment_unnamed_193.y;
				fragment_unnamed_44 = dot(fragment_unnamed_24.xy, fragment_unnamed_24.xy);
				fragment_unnamed_52 = fragment_unnamed_44 < fragment_unnamed_38;
				float2 fragment_unnamed_215;
				if (fragment_unnamed_52)
				{
					fragment_unnamed_215 = fragment_unnamed_9.xy;
				}
				else
				{
					fragment_unnamed_215 = fragment_unnamed_24.xy;
				}
				fragment_unnamed_9.x = fragment_unnamed_215.x;
				fragment_unnamed_9.y = fragment_unnamed_215.y;
				fragment_unnamed_38 = dot(fragment_unnamed_9.xy, fragment_unnamed_9.xy);
				fragment_unnamed_44 = dot(fragment_unnamed_87.xy, fragment_unnamed_87.xy);
				fragment_unnamed_24 = ((-_MainTex_TexelSize.xyyy) * float4(1.0f, 1.0f, 0.0f, 1.0f)) + fragment_input_0.xyxy;
				fragment_unnamed_173 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_24.zw);
				fragment_unnamed_24 = _MainTex.Sample(sampler_MainTex, fragment_unnamed_24.xy);
				fragment_unnamed_132.x = dot(fragment_unnamed_173.xy, fragment_unnamed_173.xy);
				fragment_unnamed_142 = fragment_unnamed_132.x < fragment_unnamed_44;
				float2 fragment_unnamed_265;
				if (fragment_unnamed_142)
				{
					fragment_unnamed_265 = fragment_unnamed_87.xy;
				}
				else
				{
					fragment_unnamed_265 = fragment_unnamed_173.xy;
				}
				fragment_unnamed_132 = fragment_unnamed_265;
				fragment_unnamed_44 = dot(fragment_unnamed_132, fragment_unnamed_132);
				fragment_unnamed_87.x = dot(fragment_unnamed_24.xy, fragment_unnamed_24.xy);
				fragment_unnamed_142 = fragment_unnamed_87.x < fragment_unnamed_44;
				float2 fragment_unnamed_288;
				if (fragment_unnamed_142)
				{
					fragment_unnamed_288 = fragment_unnamed_132;
				}
				else
				{
					fragment_unnamed_288 = fragment_unnamed_24.xy;
				}
				fragment_unnamed_24.x = fragment_unnamed_288.x;
				fragment_unnamed_24.y = fragment_unnamed_288.y;
				fragment_unnamed_44 = dot(fragment_unnamed_24.xy, fragment_unnamed_24.xy);
				fragment_unnamed_52 = fragment_unnamed_44 < fragment_unnamed_38;
				float2 fragment_unnamed_309;
				if (fragment_unnamed_52)
				{
					fragment_unnamed_309 = fragment_unnamed_9.xy;
				}
				else
				{
					fragment_unnamed_309 = fragment_unnamed_24.xy;
				}
				fragment_unnamed_9.x = fragment_unnamed_309.x;
				fragment_unnamed_9.y = fragment_unnamed_309.y;
				float2 fragment_unnamed_328 = fragment_unnamed_9.xy * 0.990099012851715087890625f.xx;
				fragment_output_0.x = fragment_unnamed_328.x;
				fragment_output_0.y = fragment_unnamed_328.y;
				fragment_output_0.z = 0.0f;
				fragment_output_0.w = 0.0f;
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
			GpuProgramID 372051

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


			float4 _ScreenParams;
			float2 _NeighborMaxTex_TexelSize;
			float _MaxBlurRadius;
			float _LoopCount;
			float4 _MainTex_TexelSize;
			float2 _VelocityTex_TexelSize;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;
			Texture2D<float4> _NeighborMaxTex;
			SamplerState sampler_NeighborMaxTex;
			Texture2D<float4> _VelocityTex;
			SamplerState sampler_VelocityTex;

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
			static float4 fragment_unnamed_20;
			static float4 fragment_unnamed_77;
			static float fragment_unnamed_120;
			static bool fragment_unnamed_130;
			static float fragment_unnamed_165;
			static float3 fragment_unnamed_175;
			static float fragment_unnamed_190;
			static bool fragment_unnamed_196;
			static float2 fragment_unnamed_241;
			static float fragment_unnamed_268;
			static float4 fragment_unnamed_274;
			static float4 fragment_unnamed_277;
			static float fragment_unnamed_282;
			static float fragment_unnamed_284;
			static float fragment_unnamed_285;
			static bool2 fragment_unnamed_296;
			static float3 fragment_unnamed_307;
			static float fragment_unnamed_345;
			static float4 fragment_unnamed_373;
			static float4 fragment_unnamed_401;
			static float fragment_unnamed_423;
			static float fragment_unnamed_461;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				float2 fragment_unnamed_25 = fragment_input_0 + float2(2.0f, 0.0f);
				fragment_unnamed_20.x = fragment_unnamed_25.x;
				fragment_unnamed_20.y = fragment_unnamed_25.y;
				float4 fragment_unnamed_34 = fragment_unnamed_20;
				float2 fragment_unnamed_40 = fragment_unnamed_34.xy * _ScreenParams.xy;
				fragment_unnamed_20.x = fragment_unnamed_40.x;
				fragment_unnamed_20.y = fragment_unnamed_40.y;
				float4 fragment_unnamed_45 = fragment_unnamed_20;
				float2 fragment_unnamed_47 = floor(fragment_unnamed_45.xy);
				fragment_unnamed_20.x = fragment_unnamed_47.x;
				fragment_unnamed_20.y = fragment_unnamed_47.y;
				fragment_unnamed_20.x = dot(float2(0.067110560834407806396484375f, 0.005837149918079376220703125f), fragment_unnamed_20.xy);
				fragment_unnamed_20.x = frac(fragment_unnamed_20.x);
				fragment_unnamed_20.x *= 52.98291778564453125f;
				fragment_unnamed_20.x = frac(fragment_unnamed_20.x);
				fragment_unnamed_20.x *= 6.283185482025146484375f;
				fragment_unnamed_77.x = cos(fragment_unnamed_20.x);
				fragment_unnamed_20.x = sin(fragment_unnamed_20.x);
				fragment_unnamed_77.y = fragment_unnamed_20.x;
				float2 fragment_unnamed_99 = fragment_unnamed_77.xy * float2(_NeighborMaxTex_TexelSize.x, _NeighborMaxTex_TexelSize.y);
				fragment_unnamed_20.x = fragment_unnamed_99.x;
				fragment_unnamed_20.y = fragment_unnamed_99.y;
				float4 fragment_unnamed_104 = fragment_unnamed_20;
				float2 fragment_unnamed_110 = (fragment_unnamed_104.xy * 0.25f.xx) + fragment_input_0;
				fragment_unnamed_20.x = fragment_unnamed_110.x;
				fragment_unnamed_20.y = fragment_unnamed_110.y;
				fragment_unnamed_20 = _NeighborMaxTex.Sample(sampler_NeighborMaxTex, fragment_unnamed_20.xy);
				fragment_unnamed_120 = dot(fragment_unnamed_20.xy, fragment_unnamed_20.xy);
				fragment_unnamed_120 = sqrt(fragment_unnamed_120);
				fragment_unnamed_130 = fragment_unnamed_120 < 2.0f;
				if (fragment_unnamed_130)
				{
					fragment_output_0 = fragment_unnamed_9;
					return;
				}
				fragment_unnamed_77 = _VelocityTex.SampleLevel(sampler_VelocityTex, fragment_input_0, 0.0f);
				float4 fragment_unnamed_144 = fragment_unnamed_77;
				float2 fragment_unnamed_150 = (fragment_unnamed_144.xy * 2.0f.xx) + (-1.0f).xx;
				fragment_unnamed_77.x = fragment_unnamed_150.x;
				fragment_unnamed_77.y = fragment_unnamed_150.y;
				float4 fragment_unnamed_155 = fragment_unnamed_77;
				float2 fragment_unnamed_160 = fragment_unnamed_155.xy * _MaxBlurRadius.xx;
				fragment_unnamed_77.x = fragment_unnamed_160.x;
				fragment_unnamed_77.y = fragment_unnamed_160.y;
				fragment_unnamed_165 = dot(fragment_unnamed_77.xy, fragment_unnamed_77.xy);
				fragment_unnamed_165 = sqrt(fragment_unnamed_165);
				float2 fragment_unnamed_181 = max(fragment_unnamed_165.xx, float2(0.5f, 1.0f));
				fragment_unnamed_175.x = fragment_unnamed_181.x;
				fragment_unnamed_175.y = fragment_unnamed_181.y;
				fragment_unnamed_165 = 1.0f / fragment_unnamed_77.z;
				fragment_unnamed_190 = fragment_unnamed_175.x + fragment_unnamed_175.x;
				fragment_unnamed_196 = fragment_unnamed_120 < fragment_unnamed_190;
				fragment_unnamed_175.x = fragment_unnamed_120 / fragment_unnamed_175.x;
				float4 fragment_unnamed_205 = fragment_unnamed_77;
				float2 fragment_unnamed_209 = fragment_unnamed_205.xy * fragment_unnamed_175.xx;
				fragment_unnamed_77.x = fragment_unnamed_209.x;
				fragment_unnamed_77.y = fragment_unnamed_209.y;
				float2 fragment_unnamed_216;
				if (fragment_unnamed_196)
				{
					fragment_unnamed_216 = fragment_unnamed_77.xy;
				}
				else
				{
					fragment_unnamed_216 = fragment_unnamed_20.xy;
				}
				fragment_unnamed_77.x = fragment_unnamed_216.x;
				fragment_unnamed_77.y = fragment_unnamed_216.y;
				fragment_unnamed_190 = fragment_unnamed_120 * 0.5f;
				fragment_unnamed_190 = min(fragment_unnamed_190, _LoopCount);
				fragment_unnamed_190 = floor(fragment_unnamed_190);
				fragment_unnamed_175.x = 1.0f / fragment_unnamed_190;
				fragment_unnamed_241 = fragment_input_0 * _ScreenParams.xy;
				fragment_unnamed_241 = floor(fragment_unnamed_241);
				fragment_unnamed_241.x = dot(float2(0.067110560834407806396484375f, 0.005837149918079376220703125f), fragment_unnamed_241);
				fragment_unnamed_175.z = frac(fragment_unnamed_241.x);
				fragment_unnamed_241 = fragment_unnamed_175.zx * float2(52.98291778564453125f, 0.25f);
				fragment_unnamed_241.x = frac(fragment_unnamed_241.x);
				fragment_unnamed_241.x += (-0.5f);
				fragment_unnamed_268 = ((-fragment_unnamed_175.x) * 0.5f) + 1.0f;
				fragment_unnamed_274.w = 1.0f;
				fragment_unnamed_277.x = 0.0f;
				fragment_unnamed_277.y = 0.0f;
				fragment_unnamed_277.z = 0.0f;
				fragment_unnamed_277.w = 0.0f;
				fragment_unnamed_282 = fragment_unnamed_268;
				fragment_unnamed_284 = 0.0f;
				fragment_unnamed_285 = fragment_unnamed_175.y;
				float2 fragment_unnamed_332;
				float fragment_unnamed_349;
				float fragment_unnamed_509;
				while (true)
				{
					fragment_unnamed_296.x = fragment_unnamed_241.y >= fragment_unnamed_282;
					if (fragment_unnamed_296.x)
					{
						break;
					}
					float2 fragment_unnamed_311 = fragment_unnamed_284.xx * float2(0.25f, 0.5f);
					fragment_unnamed_307.x = fragment_unnamed_311.x;
					fragment_unnamed_307.y = fragment_unnamed_311.y;
					float3 fragment_unnamed_316 = fragment_unnamed_307;
					float2 fragment_unnamed_318 = frac(fragment_unnamed_316.xy);
					fragment_unnamed_307.x = fragment_unnamed_318.x;
					fragment_unnamed_307.y = fragment_unnamed_318.y;
					fragment_unnamed_296 = bool4(float4(0.499000012874603271484375f, 0.499000012874603271484375f, 0.0f, 0.0f).x < fragment_unnamed_307.xyxx.x, float4(0.499000012874603271484375f, 0.499000012874603271484375f, 0.0f, 0.0f).y < fragment_unnamed_307.xyxx.y, float4(0.499000012874603271484375f, 0.499000012874603271484375f, 0.0f, 0.0f).z < fragment_unnamed_307.xyxx.z, float4(0.499000012874603271484375f, 0.499000012874603271484375f, 0.0f, 0.0f).w < fragment_unnamed_307.xyxx.w).xy;
					if (fragment_unnamed_296.x)
					{
						fragment_unnamed_332 = fragment_unnamed_77.xy;
					}
					else
					{
						fragment_unnamed_332 = fragment_unnamed_20.xy;
					}
					fragment_unnamed_307.x = fragment_unnamed_332.x;
					fragment_unnamed_307.z = fragment_unnamed_332.y;
					if (fragment_unnamed_296.y)
					{
						fragment_unnamed_349 = -fragment_unnamed_282;
					}
					else
					{
						fragment_unnamed_349 = fragment_unnamed_282;
					}
					fragment_unnamed_345 = fragment_unnamed_349;
					fragment_unnamed_345 = (fragment_unnamed_241.x * fragment_unnamed_175.x) + fragment_unnamed_345;
					float3 fragment_unnamed_366 = fragment_unnamed_307;
					float2 fragment_unnamed_368 = fragment_unnamed_345.xx * fragment_unnamed_366.xz;
					fragment_unnamed_307.x = fragment_unnamed_368.x;
					fragment_unnamed_307.z = fragment_unnamed_368.y;
					float2 fragment_unnamed_381 = (fragment_unnamed_307.xz * _MainTex_TexelSize.xy) + fragment_input_0;
					fragment_unnamed_373.x = fragment_unnamed_381.x;
					fragment_unnamed_373.y = fragment_unnamed_381.y;
					float3 fragment_unnamed_386 = fragment_unnamed_307;
					float2 fragment_unnamed_392 = (fragment_unnamed_386.xz * _VelocityTex_TexelSize) + fragment_input_0;
					fragment_unnamed_307.x = fragment_unnamed_392.x;
					fragment_unnamed_307.z = fragment_unnamed_392.y;
					fragment_unnamed_373 = _MainTex.SampleLevel(sampler_MainTex, fragment_unnamed_373.xy, 0.0f);
					fragment_unnamed_401 = _VelocityTex.SampleLevel(sampler_VelocityTex, fragment_unnamed_307.xz, 0.0f);
					float2 fragment_unnamed_409 = (fragment_unnamed_401.xy * 2.0f.xx) + (-1.0f).xx;
					fragment_unnamed_307.x = fragment_unnamed_409.x;
					fragment_unnamed_307.z = fragment_unnamed_409.y;
					float3 fragment_unnamed_414 = fragment_unnamed_307;
					float2 fragment_unnamed_418 = fragment_unnamed_414.xz * _MaxBlurRadius.xx;
					fragment_unnamed_307.x = fragment_unnamed_418.x;
					fragment_unnamed_307.z = fragment_unnamed_418.y;
					fragment_unnamed_423 = fragment_unnamed_77.z + (-fragment_unnamed_401.z);
					fragment_unnamed_423 = fragment_unnamed_165 * fragment_unnamed_423;
					fragment_unnamed_423 *= 20.0f;
					fragment_unnamed_423 = clamp(fragment_unnamed_423, 0.0f, 1.0f);
					fragment_unnamed_307.x = dot(fragment_unnamed_307.xz, fragment_unnamed_307.xz);
					fragment_unnamed_307.x = sqrt(fragment_unnamed_307.x);
					fragment_unnamed_307.x = (-fragment_unnamed_285) + fragment_unnamed_307.x;
					fragment_unnamed_307.x = (fragment_unnamed_423 * fragment_unnamed_307.x) + fragment_unnamed_285;
					fragment_unnamed_461 = ((-fragment_unnamed_120) * abs(fragment_unnamed_345)) + fragment_unnamed_307.x;
					fragment_unnamed_461 = clamp(fragment_unnamed_461, 0.0f, 1.0f);
					fragment_unnamed_461 /= fragment_unnamed_307.x;
					fragment_unnamed_345 = (-fragment_unnamed_282) + 1.2000000476837158203125f;
					fragment_unnamed_461 = fragment_unnamed_345 * fragment_unnamed_461;
					fragment_unnamed_274.x = fragment_unnamed_373.xyz.x;
					fragment_unnamed_274.y = fragment_unnamed_373.xyz.y;
					fragment_unnamed_274.z = fragment_unnamed_373.xyz.z;
					fragment_unnamed_277 = (fragment_unnamed_274 * fragment_unnamed_461.xxxx) + fragment_unnamed_277;
					fragment_unnamed_285 = max(fragment_unnamed_285, fragment_unnamed_307.x);
					fragment_unnamed_274.x = (-fragment_unnamed_175.x) + fragment_unnamed_282;
					if (fragment_unnamed_296.y)
					{
						fragment_unnamed_509 = fragment_unnamed_274.x;
					}
					else
					{
						fragment_unnamed_509 = fragment_unnamed_282;
					}
					fragment_unnamed_282 = fragment_unnamed_509;
					fragment_unnamed_284 += 1.0f;
				}
				fragment_unnamed_20.x = dot(fragment_unnamed_285.xx, fragment_unnamed_190.xx);
				fragment_unnamed_20.x = 1.2000000476837158203125f / fragment_unnamed_20.x;
				fragment_unnamed_77.x = fragment_unnamed_9.xyz.x;
				fragment_unnamed_77.y = fragment_unnamed_9.xyz.y;
				fragment_unnamed_77.z = fragment_unnamed_9.xyz.z;
				fragment_unnamed_77.w = 1.0f;
				fragment_unnamed_20 = (fragment_unnamed_77 * fragment_unnamed_20.xxxx) + fragment_unnamed_277;
				float3 fragment_unnamed_548 = fragment_unnamed_20.xyz / fragment_unnamed_20.www;
				fragment_output_0.x = fragment_unnamed_548.x;
				fragment_output_0.y = fragment_unnamed_548.y;
				fragment_output_0.z = fragment_unnamed_548.z;
				fragment_output_0.w = fragment_unnamed_9.w;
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
