Shader "UI/AnimatedOutline"
{
	Properties
	{
		[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
		_Color ("Outline Color", Color) = (1,1,1,1)
		_BackgroundColor ("Background Color", Color) = (0,0,0,0)
		_Thickness ("Outline Thickness (normalized 0–1)", Range(0.001, 5)) = 0.02
		_TrailLength ("Trail Length", Range(0.01, 1)) = 0.1
		_Speed ("Trail Speed", Float) = 1
		_RectSize ("UI Element Size (pixels)", Vector) = (100,100,0,0)
	}
	SubShader
	{
		LOD 100
		Tags { "AlphaTest" = "true" "CanUseSpriteAtlas" = "true" "IGNOREPROJECTOR" = "true" "PreviewType" = "Plane" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
		Pass
		{
			LOD 100
			Tags { "AlphaTest" = "true" "CanUseSpriteAtlas" = "true" "IGNOREPROJECTOR" = "true" "PreviewType" = "Plane" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha
			ZTest Always
			ZWrite Off
			Cull Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 21445

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag


			float4 _MainTex_ST;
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

			static float4 vertex_unnamed_23;
			static float4 vertex_unnamed_59;

			void vert_main()
			{
				vertex_output_0 = (vertex_input_0 * _MainTex_ST.xy) + _MainTex_ST.zw;
				vertex_unnamed_23 = vertex_input_1.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_23 = (unity_ObjectToWorld__array[0] * vertex_input_1.xxxx) + vertex_unnamed_23;
				vertex_unnamed_23 = (unity_ObjectToWorld__array[2] * vertex_input_1.zzzz) + vertex_unnamed_23;
				vertex_unnamed_23 += unity_ObjectToWorld__array[3];
				vertex_unnamed_59 = vertex_unnamed_23.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_59 = (unity_MatrixVP__array[0] * vertex_unnamed_23.xxxx) + vertex_unnamed_59;
				vertex_unnamed_59 = (unity_MatrixVP__array[2] * vertex_unnamed_23.zzzz) + vertex_unnamed_59;
				gl_Position = (unity_MatrixVP__array[3] * vertex_unnamed_23.wwww) + vertex_unnamed_59;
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


			float _Thickness;
			float4 _RectSize;
			float4 _Time;
			float _Speed;
			float _TrailLength;
			float4 _Color;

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
			static float2 fragment_unnamed_20;
			static bool fragment_unnamed_46;
			static bool fragment_unnamed_64;
			static bool fragment_unnamed_71;
			static bool fragment_unnamed_77;
			static bool fragment_unnamed_81;
			static float fragment_unnamed_90;
			static float fragment_unnamed_97;
			static bool fragment_unnamed_119;
			static bool fragment_unnamed_135;
			static bool fragment_unnamed_139;
			static float fragment_unnamed_148;
			static float fragment_unnamed_158;
			static bool fragment_unnamed_205;
			static float fragment_unnamed_220;
			static float fragment_unnamed_337;

			void frag_main()
			{
				fragment_unnamed_9 = _Thickness.xx / _RectSize.xy;
				fragment_unnamed_20 = (-fragment_input_0) + 1.0f.xx;
				fragment_unnamed_20 = min(fragment_unnamed_20, fragment_input_0);
				fragment_unnamed_20 /= fragment_unnamed_9;
				fragment_unnamed_20.x = min(fragment_unnamed_20.y, fragment_unnamed_20.x);
				fragment_unnamed_46 = 1.0f < fragment_unnamed_20.x;
				if ((int(fragment_unnamed_46) * (-1)) != 0)
				{
					discard;
				}
				fragment_unnamed_20 = (-fragment_unnamed_9) + 1.0f.xx;
				fragment_unnamed_64 = fragment_input_0.y >= fragment_unnamed_20.y;
				fragment_unnamed_71 = fragment_unnamed_9.x < fragment_input_0.x;
				fragment_unnamed_77 = fragment_unnamed_71 && fragment_unnamed_64;
				fragment_unnamed_81 = fragment_input_0.x < fragment_unnamed_20.x;
				fragment_unnamed_77 = fragment_unnamed_81 && fragment_unnamed_77;
				fragment_unnamed_90 = (-fragment_unnamed_9.x) + fragment_input_0.x;
				fragment_unnamed_97 = (-fragment_unnamed_9.x) + fragment_unnamed_20.x;
				fragment_unnamed_90 /= fragment_unnamed_97;
				fragment_unnamed_90 *= 0.25f;
				if (!fragment_unnamed_77)
				{
					fragment_unnamed_77 = fragment_input_0.x >= fragment_unnamed_20.x;
					fragment_unnamed_119 = fragment_unnamed_64 && fragment_unnamed_77;
					fragment_unnamed_90 = fragment_unnamed_119 ? 0.25f : fragment_unnamed_90;
					if (!fragment_unnamed_119)
					{
						fragment_unnamed_119 = fragment_unnamed_9.y < fragment_input_0.y;
						fragment_unnamed_135 = fragment_unnamed_77 && fragment_unnamed_119;
						fragment_unnamed_139 = fragment_input_0.y < fragment_unnamed_20.y;
						fragment_unnamed_135 = fragment_unnamed_135 && fragment_unnamed_139;
						fragment_unnamed_148 = (-fragment_input_0.y) + 1.0f;
						fragment_unnamed_148 = (-fragment_unnamed_9.y) + fragment_unnamed_148;
						fragment_unnamed_158 = (-fragment_unnamed_9.y) + fragment_unnamed_20.y;
						fragment_unnamed_148 /= fragment_unnamed_158;
						fragment_unnamed_148 = (fragment_unnamed_148 * 0.25f) + 0.25f;
						fragment_unnamed_90 = fragment_unnamed_135 ? fragment_unnamed_148 : fragment_unnamed_90;
						if (!fragment_unnamed_135)
						{
							fragment_unnamed_135 = fragment_unnamed_9.y >= fragment_input_0.y;
							fragment_unnamed_77 = fragment_unnamed_77 && fragment_unnamed_135;
							fragment_unnamed_90 = fragment_unnamed_77 ? 0.5f : fragment_unnamed_90;
							if (!fragment_unnamed_77)
							{
								fragment_unnamed_71 = fragment_unnamed_71 && fragment_unnamed_135;
								fragment_unnamed_71 = fragment_unnamed_81 && fragment_unnamed_71;
								if (!fragment_unnamed_71)
								{
									fragment_unnamed_205 = fragment_unnamed_9.x >= fragment_input_0.x;
									fragment_unnamed_77 = fragment_unnamed_135 && fragment_unnamed_205;
									fragment_unnamed_81 = fragment_unnamed_119 && fragment_unnamed_205;
									fragment_unnamed_81 = fragment_unnamed_139 && fragment_unnamed_81;
									fragment_unnamed_220 = (-fragment_unnamed_9.y) + fragment_input_0.y;
									fragment_unnamed_220 /= fragment_unnamed_158;
									fragment_unnamed_220 = (fragment_unnamed_220 * 0.25f) + 0.75f;
									fragment_unnamed_205 = fragment_unnamed_64 && fragment_unnamed_205;
									fragment_unnamed_9.x = fragment_unnamed_205 ? 0.999000012874603271484375f : (-1.0f);
									float fragment_unnamed_244;
									if (fragment_unnamed_81)
									{
										fragment_unnamed_244 = fragment_unnamed_220;
									}
									else
									{
										fragment_unnamed_244 = fragment_unnamed_9.x;
									}
									fragment_unnamed_9.x = fragment_unnamed_244;
									float fragment_unnamed_254;
									if (fragment_unnamed_77)
									{
										fragment_unnamed_254 = 0.75f;
									}
									else
									{
										fragment_unnamed_254 = fragment_unnamed_9.x;
									}
									fragment_unnamed_90 = fragment_unnamed_254;
								}
								else
								{
									fragment_unnamed_9.x = fragment_unnamed_20.x + (-fragment_input_0.x);
									fragment_unnamed_9.x /= fragment_unnamed_97;
									fragment_unnamed_9.x = (fragment_unnamed_9.x * 0.25f) + 0.5f;
									float fragment_unnamed_280;
									if (fragment_unnamed_71)
									{
										fragment_unnamed_280 = fragment_unnamed_9.x;
									}
									else
									{
										fragment_unnamed_280 = fragment_unnamed_90;
									}
									fragment_unnamed_90 = fragment_unnamed_280;
								}
							}
						}
					}
				}
				fragment_unnamed_205 = fragment_unnamed_90 < 0.0f;
				if ((int(fragment_unnamed_205) * (-1)) != 0)
				{
					discard;
				}
				fragment_unnamed_9.x = _Time.y * _Speed;
				fragment_unnamed_9.x = frac(fragment_unnamed_9.x);
				fragment_unnamed_220 = fragment_unnamed_9.x + (-_TrailLength);
				fragment_unnamed_220 = frac(fragment_unnamed_220);
				fragment_unnamed_46 = fragment_unnamed_220 < fragment_unnamed_9.x;
				fragment_unnamed_220 = (-fragment_unnamed_220) + fragment_unnamed_90;
				fragment_unnamed_158 = fragment_unnamed_220 / _TrailLength;
				fragment_unnamed_158 = clamp(fragment_unnamed_158, 0.0f, 1.0f);
				fragment_unnamed_205 = fragment_unnamed_9.x >= fragment_unnamed_90;
				fragment_unnamed_9.x = float(fragment_unnamed_205);
				fragment_unnamed_337 = fragment_unnamed_9.x * fragment_unnamed_158;
				fragment_unnamed_220 += 1.0f;
				fragment_unnamed_220 /= _TrailLength;
				fragment_unnamed_220 = clamp(fragment_unnamed_220, 0.0f, 1.0f);
				fragment_unnamed_9.x *= fragment_unnamed_220;
				fragment_unnamed_9.x = max(fragment_unnamed_9.x, fragment_unnamed_158);
				float fragment_unnamed_360;
				if (fragment_unnamed_46)
				{
					fragment_unnamed_360 = fragment_unnamed_337;
				}
				else
				{
					fragment_unnamed_360 = fragment_unnamed_9.x;
				}
				fragment_unnamed_9.x = fragment_unnamed_360;
				fragment_unnamed_9.x = (fragment_unnamed_9.x * 0.800000011920928955078125f) + 0.20000000298023223876953125f;
				fragment_output_0 = fragment_unnamed_9.xxxx * _Color;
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
