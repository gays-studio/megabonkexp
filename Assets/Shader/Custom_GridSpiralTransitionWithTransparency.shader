Shader "Custom/GridSpiralTransitionWithTransparency"
{
	Properties
	{
		_MainTex ("Texture", 2D) = "white" {}
		_BlockSize ("Block Size", Float) = 0.1
		_Progress ("Transition Progress", Range(0, 1)) = 0
	}
	SubShader
	{
		LOD 100
		Tags { "QUEUE" = "Overlay+101" "RenderType" = "Transparent" }
		Pass
		{
			LOD 100
			Tags { "QUEUE" = "Overlay+101" "RenderType" = "Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha
			ZTest Always
			ZWrite Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 58678

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag


			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 gl_Position;
			static float2 vertex_output_0;
			static float2 vertex_input_0;
			static float4 vertex_input_1;

			struct Vertex_Stage_Input
			{
				float2 vertex_input_0 : TEXCOORD0; // in_TEXCOORD0
				float4 vertex_input_1 : POSITION0; // in_POSITION0
			};

			struct Vertex_Stage_Output
			{
				float2 vertex_output_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_15;
			static float4 vertex_unnamed_52;

			void vert_main()
			{
				vertex_output_0 = vertex_input_0;
				vertex_unnamed_15 = vertex_input_1.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_15 = (unity_ObjectToWorld__array[0] * vertex_input_1.xxxx) + vertex_unnamed_15;
				vertex_unnamed_15 = (unity_ObjectToWorld__array[2] * vertex_input_1.zzzz) + vertex_unnamed_15;
				vertex_unnamed_15 += unity_ObjectToWorld__array[3];
				vertex_unnamed_52 = vertex_unnamed_15.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_52 = (unity_MatrixVP__array[0] * vertex_unnamed_15.xxxx) + vertex_unnamed_52;
				vertex_unnamed_52 = (unity_MatrixVP__array[2] * vertex_unnamed_15.zzzz) + vertex_unnamed_52;
				gl_Position = (unity_MatrixVP__array[3] * vertex_unnamed_15.wwww) + vertex_unnamed_52;
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				unity_ObjectToWorld__array[0] = float4(unity_ObjectToWorld[0][0], unity_ObjectToWorld[1][0], unity_ObjectToWorld[2][0], unity_ObjectToWorld[3][0]);
				unity_ObjectToWorld__array[1] = float4(unity_ObjectToWorld[0][1], unity_ObjectToWorld[1][1], unity_ObjectToWorld[2][1], unity_ObjectToWorld[3][1]);
				unity_ObjectToWorld__array[2] = float4(unity_ObjectToWorld[0][2], unity_ObjectToWorld[1][2], unity_ObjectToWorld[2][2], unity_ObjectToWorld[3][2]);
				unity_ObjectToWorld__array[3] = float4(unity_ObjectToWorld[0][3], unity_ObjectToWorld[1][3], unity_ObjectToWorld[2][3], unity_ObjectToWorld[3][3]);

				unity_MatrixVP__array[0] = float4(unity_MatrixVP[0][0], unity_MatrixVP[1][0], unity_MatrixVP[2][0], unity_MatrixVP[3][0]);
				unity_MatrixVP__array[1] = float4(unity_MatrixVP[0][1], unity_MatrixVP[1][1], unity_MatrixVP[2][1], unity_MatrixVP[3][1]);
				unity_MatrixVP__array[2] = float4(unity_MatrixVP[0][2], unity_MatrixVP[1][2], unity_MatrixVP[2][2], unity_MatrixVP[3][2]);
				unity_MatrixVP__array[3] = float4(unity_MatrixVP[0][3], unity_MatrixVP[1][3], unity_MatrixVP[2][3], unity_MatrixVP[3][3]);

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				return stage_output;
			}


			float _BlockSize;
			float _Progress;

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

			static float fragment_unnamed_8;
			static float2 fragment_unnamed_18;
			static float fragment_unnamed_27;
			static float2 fragment_unnamed_31;
			static float fragment_unnamed_38;
			static float fragment_unnamed_39;
			static float fragment_unnamed_41;
			static float2 fragment_unnamed_43;
			static int fragment_unnamed_47;
			static bool fragment_unnamed_57;
			static bool fragment_unnamed_62;
			static float3 fragment_unnamed_80;
			static int fragment_unnamed_90;
			static bool fragment_unnamed_96;
			static float2 fragment_unnamed_150;
			static float fragment_unnamed_153;
			static int fragment_unnamed_155;
			static bool fragment_unnamed_161;
			static float2 fragment_unnamed_205;
			static float fragment_unnamed_207;
			static int fragment_unnamed_209;
			static bool fragment_unnamed_215;
			static float fragment_unnamed_263;
			static int fragment_unnamed_265;
			static bool fragment_unnamed_271;
			static int fragment_unnamed_316;
			static bool fragment_unnamed_353;

			void frag_main()
			{
				fragment_unnamed_8 = 1.0f / _BlockSize;
				fragment_unnamed_8 = ceil(fragment_unnamed_8);
				fragment_unnamed_18 = fragment_unnamed_8.xx * fragment_input_0;
				fragment_unnamed_18 = floor(fragment_unnamed_18);
				fragment_unnamed_27 = fragment_unnamed_8 + (-1.0f);
				fragment_unnamed_31.x = 0.0f;
				fragment_unnamed_31.y = 0.0f;
				fragment_unnamed_38 = 0.0f;
				fragment_unnamed_39 = fragment_unnamed_27;
				fragment_unnamed_41 = fragment_unnamed_27;
				fragment_unnamed_43.x = 0.0f;
				fragment_unnamed_47 = 0;
				while (true)
				{
					fragment_unnamed_57 = fragment_unnamed_39 >= fragment_unnamed_31.y;
					fragment_unnamed_62 = fragment_unnamed_41 >= fragment_unnamed_38;
					fragment_unnamed_57 = fragment_unnamed_62 && fragment_unnamed_57;
					fragment_unnamed_47 = 0;
					if (!fragment_unnamed_57)
					{
						break;
					}
					fragment_unnamed_57 = fragment_unnamed_18.y == fragment_unnamed_38;
					fragment_unnamed_80.y = fragment_unnamed_43.x;
					fragment_unnamed_80.x = fragment_unnamed_31.x;
					fragment_unnamed_80.z = fragment_unnamed_31.y;
					fragment_unnamed_90 = 0;
					while (true)
					{
						fragment_unnamed_96 = fragment_unnamed_39 < fragment_unnamed_80.z;
						fragment_unnamed_90 = 0;
						if (fragment_unnamed_96)
						{
							break;
						}
						fragment_unnamed_96 = fragment_unnamed_18.x == fragment_unnamed_80.z;
						fragment_unnamed_96 = fragment_unnamed_57 && fragment_unnamed_96;
						if (fragment_unnamed_96)
						{
							float3 fragment_unnamed_116 = fragment_unnamed_80;
							fragment_unnamed_80.x = fragment_unnamed_116.yy.x;
							fragment_unnamed_80.y = fragment_unnamed_116.yy.y;
							fragment_unnamed_90 = -1;
							break;
						}
						fragment_unnamed_80.y += 1.0f;
						fragment_unnamed_80.z += 1.0f;
						fragment_unnamed_90 = int(fragment_unnamed_96);
					}
					fragment_unnamed_31.x = fragment_unnamed_80.x;
					fragment_unnamed_47 = fragment_unnamed_90;
					if (fragment_unnamed_90 != 0)
					{
						break;
					}
					fragment_unnamed_38 += 1.0f;
					fragment_unnamed_57 = fragment_unnamed_18.x == fragment_unnamed_39;
					fragment_unnamed_150 = fragment_unnamed_80.xy;
					fragment_unnamed_153 = fragment_unnamed_38;
					fragment_unnamed_155 = 0;
					while (true)
					{
						fragment_unnamed_161 = fragment_unnamed_41 < fragment_unnamed_153;
						fragment_unnamed_155 = 0;
						if (fragment_unnamed_161)
						{
							break;
						}
						fragment_unnamed_161 = fragment_unnamed_18.y == fragment_unnamed_153;
						fragment_unnamed_161 = fragment_unnamed_57 && fragment_unnamed_161;
						if (fragment_unnamed_161)
						{
							fragment_unnamed_150 = fragment_unnamed_150.yy;
							fragment_unnamed_155 = -1;
							break;
						}
						fragment_unnamed_150.y += 1.0f;
						fragment_unnamed_153 += 1.0f;
						fragment_unnamed_155 = int(fragment_unnamed_161);
					}
					fragment_unnamed_31.x = fragment_unnamed_150.x;
					fragment_unnamed_47 = fragment_unnamed_155;
					if (fragment_unnamed_155 != 0)
					{
						break;
					}
					fragment_unnamed_39 += (-1.0f);
					fragment_unnamed_57 = fragment_unnamed_18.y == fragment_unnamed_41;
					fragment_unnamed_205 = fragment_unnamed_150;
					fragment_unnamed_207 = fragment_unnamed_39;
					fragment_unnamed_209 = 0;
					while (true)
					{
						fragment_unnamed_215 = fragment_unnamed_207 < fragment_unnamed_31.y;
						fragment_unnamed_209 = 0;
						if (fragment_unnamed_215)
						{
							break;
						}
						fragment_unnamed_215 = fragment_unnamed_18.x == fragment_unnamed_207;
						fragment_unnamed_215 = fragment_unnamed_57 && fragment_unnamed_215;
						if (fragment_unnamed_215)
						{
							fragment_unnamed_205 = fragment_unnamed_205.yy;
							fragment_unnamed_209 = -1;
							break;
						}
						fragment_unnamed_205.y += 1.0f;
						fragment_unnamed_207 += (-1.0f);
						fragment_unnamed_209 = int(fragment_unnamed_215);
					}
					fragment_unnamed_31.x = fragment_unnamed_205.x;
					fragment_unnamed_47 = fragment_unnamed_209;
					if (fragment_unnamed_209 != 0)
					{
						break;
					}
					fragment_unnamed_41 += (-1.0f);
					fragment_unnamed_57 = fragment_unnamed_18.x == fragment_unnamed_31.y;
					fragment_unnamed_43 = fragment_unnamed_205.yx;
					fragment_unnamed_263 = fragment_unnamed_41;
					fragment_unnamed_265 = 0;
					while (true)
					{
						fragment_unnamed_271 = fragment_unnamed_263 < fragment_unnamed_38;
						fragment_unnamed_265 = 0;
						if (fragment_unnamed_271)
						{
							break;
						}
						fragment_unnamed_271 = fragment_unnamed_18.y == fragment_unnamed_263;
						fragment_unnamed_271 = fragment_unnamed_57 && fragment_unnamed_271;
						if (fragment_unnamed_271)
						{
							fragment_unnamed_43 = fragment_unnamed_43.xx;
							fragment_unnamed_265 = -1;
							break;
						}
						fragment_unnamed_43.x += 1.0f;
						fragment_unnamed_263 += (-1.0f);
						fragment_unnamed_265 = int(fragment_unnamed_271);
					}
					fragment_unnamed_31.x = fragment_unnamed_43.y;
					fragment_unnamed_47 = fragment_unnamed_265;
					if (fragment_unnamed_265 != 0)
					{
						break;
					}
					fragment_unnamed_31.y += 1.0f;
					fragment_unnamed_31.x = fragment_unnamed_43.y;
					fragment_unnamed_316 = int(uint(fragment_unnamed_265) | uint(fragment_unnamed_209));
					fragment_unnamed_316 = int(uint(fragment_unnamed_316) | uint(fragment_unnamed_155));
					fragment_unnamed_47 = int(uint(fragment_unnamed_316) | uint(fragment_unnamed_90));
				}
				float fragment_unnamed_338;
				if (fragment_unnamed_47 != 0)
				{
					fragment_unnamed_338 = fragment_unnamed_31.x;
				}
				else
				{
					fragment_unnamed_338 = -1.0f;
				}
				fragment_unnamed_18.x = fragment_unnamed_338;
				fragment_unnamed_8 *= fragment_unnamed_8;
				fragment_unnamed_8 *= _Progress;
				fragment_unnamed_353 = fragment_unnamed_18.x < fragment_unnamed_8;
				if (fragment_unnamed_353)
				{
					fragment_output_0 = float4(0.0f, 0.0f, 0.0f, 1.0f);
					return;
				}
				else
				{
					fragment_output_0 = 0.0f.xxxx;
					return;
				}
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
	FallBack "Diffuse"
}
