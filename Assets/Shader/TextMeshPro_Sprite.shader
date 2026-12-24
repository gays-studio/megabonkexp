Shader "TextMeshPro/Sprite"
{
	Properties
	{
		_MainTex ("Sprite Texture", 2D) = "white" {}
		_Color ("Tint", Color) = (1,1,1,1)
		_StencilComp ("Stencil Comparison", Float) = 8
		_Stencil ("Stencil ID", Float) = 0
		_StencilOp ("Stencil Operation", Float) = 0
		_StencilWriteMask ("Stencil Write Mask", Float) = 255
		_StencilReadMask ("Stencil Read Mask", Float) = 255
		_CullMode ("Cull Mode", Float) = 0
		_ColorMask ("Color Mask", Float) = 15
		_ClipRect ("Clip Rect", Vector) = (-32767,-32767,32767,32767)
		[Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
	}
	SubShader
	{
		Tags { "CanUseSpriteAtlas" = "true" "IGNOREPROJECTOR" = "true" "PreviewType" = "Plane" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
		Pass
		{
			Name "Default"
			Tags { "CanUseSpriteAtlas" = "true" "IGNOREPROJECTOR" = "true" "PreviewType" = "Plane" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha
			ColorMask [_ColorMask]
			ZTest [unity_GUIZTestMode]
			ZWrite Off
			Cull [_CullMode]
			Stencil
			{
				Ref [_Stencil]
				ReadMask [_StencilReadMask]
				WriteMask [_StencilWriteMask]
				Comp [_StencilComp]
				Pass [_StencilOp]
				Fail Keep
				ZFail Keep
			}
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 5353

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile _ UNITY_UI_ALPHACLIP
			#pragma multi_compile _ UNITY_UI_CLIP_RECT


			#if !defined(UNITY_UI_ALPHACLIP) && !defined(UNITY_UI_CLIP_RECT)

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			int _UIVertexColorAlwaysGammaSpace;
			float4 _Color;
			float4 _MainTex_ST;
			float4 _ScreenParams;
			float4x4 glstate_matrix_projection; // hlslcc_mtx4x4glstate_matrix_projection
			float _UIMaskSoftnessX;
			float _UIMaskSoftnessY;
			float4 _ClipRect;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 glstate_matrix_projection__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_input_1;
			static float4 vertex_output_0;
			static float2 vertex_output_1;
			static float2 vertex_input_2;
			static float4 vertex_output_2;
			static float4 vertex_output_3;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float4 vertex_input_1 : COLOR0; // in_COLOR0
				float2 vertex_input_2 : TEXCOORD0; // in_TEXCOORD0
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float2 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : TEXCOORD2; // vs_TEXCOORD2
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_46;
			static bool3 vertex_unnamed_146;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 += unity_ObjectToWorld__array[3];
				vertex_unnamed_46 = vertex_unnamed_9.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_46 = (unity_MatrixVP__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_46;
				vertex_unnamed_46 = (unity_MatrixVP__array[2] * vertex_unnamed_9.zzzz) + vertex_unnamed_46;
				vertex_unnamed_9 = (unity_MatrixVP__array[3] * vertex_unnamed_9.wwww) + vertex_unnamed_46;
				gl_Position = vertex_unnamed_9;
				float3 vertex_unnamed_91 = (vertex_input_1.xyz * 0.26588499546051025390625f.xxx) + 0.736584007740020751953125f.xxx;
				vertex_unnamed_9.x = vertex_unnamed_91.x;
				vertex_unnamed_9.y = vertex_unnamed_91.y;
				vertex_unnamed_9.z = vertex_unnamed_91.z;
				float4 vertex_unnamed_103 = vertex_unnamed_9;
				float3 vertex_unnamed_108 = (vertex_input_1.xyz * vertex_unnamed_103.xyz) + (-0.00980184040963649749755859375f).xxx;
				vertex_unnamed_9.x = vertex_unnamed_108.x;
				vertex_unnamed_9.y = vertex_unnamed_108.y;
				vertex_unnamed_9.z = vertex_unnamed_108.z;
				float4 vertex_unnamed_117 = vertex_unnamed_9;
				float3 vertex_unnamed_122 = (vertex_input_1.xyz * vertex_unnamed_117.xyz) + 0.0031969700939953327178955078125f.xxx;
				vertex_unnamed_9.x = vertex_unnamed_122.x;
				vertex_unnamed_9.y = vertex_unnamed_122.y;
				vertex_unnamed_9.z = vertex_unnamed_122.z;
				float3 vertex_unnamed_136 = (vertex_input_1.xyz * 0.084971003234386444091796875f.xxx) + (-0.0001630290062166750431060791015625f).xxx;
				vertex_unnamed_46.x = vertex_unnamed_136.x;
				vertex_unnamed_46.y = vertex_unnamed_136.y;
				vertex_unnamed_46.z = vertex_unnamed_136.z;
				vertex_unnamed_146 = bool4(vertex_input_1.xyzx.x < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).x, vertex_input_1.xyzx.y < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).y, vertex_input_1.xyzx.z < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).z, vertex_input_1.xyzx.w < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).w).xyz;
				float4 hlslcc_movcTemp = vertex_unnamed_9;
				float vertex_unnamed_162;
				if (vertex_unnamed_146.x)
				{
					vertex_unnamed_162 = vertex_unnamed_46.x;
				}
				else
				{
					vertex_unnamed_162 = vertex_unnamed_9.x;
				}
				hlslcc_movcTemp.x = vertex_unnamed_162;
				float vertex_unnamed_174;
				if (vertex_unnamed_146.y)
				{
					vertex_unnamed_174 = vertex_unnamed_46.y;
				}
				else
				{
					vertex_unnamed_174 = vertex_unnamed_9.y;
				}
				hlslcc_movcTemp.y = vertex_unnamed_174;
				float vertex_unnamed_186;
				if (vertex_unnamed_146.z)
				{
					vertex_unnamed_186 = vertex_unnamed_46.z;
				}
				else
				{
					vertex_unnamed_186 = vertex_unnamed_9.z;
				}
				hlslcc_movcTemp.z = vertex_unnamed_186;
				vertex_unnamed_9 = hlslcc_movcTemp;
				float3 vertex_unnamed_202;
				if (_UIVertexColorAlwaysGammaSpace != 0)
				{
					vertex_unnamed_202 = vertex_unnamed_9.xyz;
				}
				else
				{
					vertex_unnamed_202 = vertex_input_1.xyz;
				}
				vertex_unnamed_46.x = vertex_unnamed_202.x;
				vertex_unnamed_46.y = vertex_unnamed_202.y;
				vertex_unnamed_46.z = vertex_unnamed_202.z;
				vertex_unnamed_46.w = vertex_input_1.w;
				vertex_output_0 = vertex_unnamed_46 * _Color;
				vertex_output_1 = (vertex_input_2 * _MainTex_ST.xy) + _MainTex_ST.zw;
				vertex_output_2 = vertex_input_0;
				float2 vertex_unnamed_249 = _ScreenParams.yy * glstate_matrix_projection__array[1].xy;
				vertex_unnamed_9.x = vertex_unnamed_249.x;
				vertex_unnamed_9.y = vertex_unnamed_249.y;
				float4 vertex_unnamed_260 = vertex_unnamed_9;
				float2 vertex_unnamed_262 = (glstate_matrix_projection__array[0].xy * _ScreenParams.xx) + vertex_unnamed_260.xy;
				vertex_unnamed_9.x = vertex_unnamed_262.x;
				vertex_unnamed_9.y = vertex_unnamed_262.y;
				float4 vertex_unnamed_267 = vertex_unnamed_9;
				float4 vertex_unnamed_269 = vertex_unnamed_9;
				float2 vertex_unnamed_272 = vertex_unnamed_267.ww / abs(vertex_unnamed_269.xy);
				vertex_unnamed_9.x = vertex_unnamed_272.x;
				vertex_unnamed_9.y = vertex_unnamed_272.y;
				float4 vertex_unnamed_286 = vertex_unnamed_9;
				float2 vertex_unnamed_289 = (float2(_UIMaskSoftnessX, _UIMaskSoftnessY) * 0.25f.xx) + abs(vertex_unnamed_286.xy);
				vertex_unnamed_9.x = vertex_unnamed_289.x;
				vertex_unnamed_9.y = vertex_unnamed_289.y;
				float2 vertex_unnamed_297 = 0.25f.xx / vertex_unnamed_9.xy;
				vertex_output_3.z = vertex_unnamed_297.x;
				vertex_output_3.w = vertex_unnamed_297.y;
				vertex_unnamed_9 = max(_ClipRect, (-20000000000.0f).xxxx);
				vertex_unnamed_9 = min(vertex_unnamed_9, 20000000000.0f.xxxx);
				float4 vertex_unnamed_317 = vertex_unnamed_9;
				float2 vertex_unnamed_320 = (vertex_input_0.xy * 2.0f.xx) + (-vertex_unnamed_317.xy);
				vertex_unnamed_9.x = vertex_unnamed_320.x;
				vertex_unnamed_9.y = vertex_unnamed_320.y;
				float2 vertex_unnamed_330 = (-vertex_unnamed_9.zw) + vertex_unnamed_9.xy;
				vertex_output_3.x = vertex_unnamed_330.x;
				vertex_output_3.y = vertex_unnamed_330.y;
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

				glstate_matrix_projection__array[0] = float4(glstate_matrix_projection[0][0], glstate_matrix_projection[1][0], glstate_matrix_projection[2][0], glstate_matrix_projection[3][0]);
				glstate_matrix_projection__array[1] = float4(glstate_matrix_projection[0][1], glstate_matrix_projection[1][1], glstate_matrix_projection[2][1], glstate_matrix_projection[3][1]);
				glstate_matrix_projection__array[2] = float4(glstate_matrix_projection[0][2], glstate_matrix_projection[1][2], glstate_matrix_projection[2][2], glstate_matrix_projection[3][2]);
				glstate_matrix_projection__array[3] = float4(glstate_matrix_projection[0][3], glstate_matrix_projection[1][3], glstate_matrix_projection[2][3], glstate_matrix_projection[3][3]);

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vertex_input_2 = stage_input.vertex_input_2;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				stage_output.vertex_output_2 = vertex_output_2;
				stage_output.vertex_output_3 = vertex_output_3;
				return stage_output;
			}


			float4 _TextureSampleAdd;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float2 fragment_input_0;
			static float4 fragment_output_0;
			static float4 fragment_input_1;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_9 += _TextureSampleAdd;
				fragment_output_0 = fragment_unnamed_9 * fragment_input_1;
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

			#endif // !defined(UNITY_UI_ALPHACLIP) && !defined(UNITY_UI_CLIP_RECT)


			#if defined(UNITY_UI_ALPHACLIP) && !defined(UNITY_UI_CLIP_RECT)

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			int _UIVertexColorAlwaysGammaSpace;
			float4 _Color;
			float4 _MainTex_ST;
			float4 _ScreenParams;
			float4x4 glstate_matrix_projection; // hlslcc_mtx4x4glstate_matrix_projection
			float _UIMaskSoftnessX;
			float _UIMaskSoftnessY;
			float4 _ClipRect;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 glstate_matrix_projection__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_input_1;
			static float4 vertex_output_0;
			static float2 vertex_output_1;
			static float2 vertex_input_2;
			static float4 vertex_output_2;
			static float4 vertex_output_3;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float4 vertex_input_1 : COLOR0; // in_COLOR0
				float2 vertex_input_2 : TEXCOORD0; // in_TEXCOORD0
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float2 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : TEXCOORD2; // vs_TEXCOORD2
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_46;
			static bool3 vertex_unnamed_146;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 += unity_ObjectToWorld__array[3];
				vertex_unnamed_46 = vertex_unnamed_9.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_46 = (unity_MatrixVP__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_46;
				vertex_unnamed_46 = (unity_MatrixVP__array[2] * vertex_unnamed_9.zzzz) + vertex_unnamed_46;
				vertex_unnamed_9 = (unity_MatrixVP__array[3] * vertex_unnamed_9.wwww) + vertex_unnamed_46;
				gl_Position = vertex_unnamed_9;
				float3 vertex_unnamed_91 = (vertex_input_1.xyz * 0.26588499546051025390625f.xxx) + 0.736584007740020751953125f.xxx;
				vertex_unnamed_9.x = vertex_unnamed_91.x;
				vertex_unnamed_9.y = vertex_unnamed_91.y;
				vertex_unnamed_9.z = vertex_unnamed_91.z;
				float4 vertex_unnamed_103 = vertex_unnamed_9;
				float3 vertex_unnamed_108 = (vertex_input_1.xyz * vertex_unnamed_103.xyz) + (-0.00980184040963649749755859375f).xxx;
				vertex_unnamed_9.x = vertex_unnamed_108.x;
				vertex_unnamed_9.y = vertex_unnamed_108.y;
				vertex_unnamed_9.z = vertex_unnamed_108.z;
				float4 vertex_unnamed_117 = vertex_unnamed_9;
				float3 vertex_unnamed_122 = (vertex_input_1.xyz * vertex_unnamed_117.xyz) + 0.0031969700939953327178955078125f.xxx;
				vertex_unnamed_9.x = vertex_unnamed_122.x;
				vertex_unnamed_9.y = vertex_unnamed_122.y;
				vertex_unnamed_9.z = vertex_unnamed_122.z;
				float3 vertex_unnamed_136 = (vertex_input_1.xyz * 0.084971003234386444091796875f.xxx) + (-0.0001630290062166750431060791015625f).xxx;
				vertex_unnamed_46.x = vertex_unnamed_136.x;
				vertex_unnamed_46.y = vertex_unnamed_136.y;
				vertex_unnamed_46.z = vertex_unnamed_136.z;
				vertex_unnamed_146 = bool4(vertex_input_1.xyzx.x < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).x, vertex_input_1.xyzx.y < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).y, vertex_input_1.xyzx.z < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).z, vertex_input_1.xyzx.w < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).w).xyz;
				float4 hlslcc_movcTemp = vertex_unnamed_9;
				float vertex_unnamed_162;
				if (vertex_unnamed_146.x)
				{
					vertex_unnamed_162 = vertex_unnamed_46.x;
				}
				else
				{
					vertex_unnamed_162 = vertex_unnamed_9.x;
				}
				hlslcc_movcTemp.x = vertex_unnamed_162;
				float vertex_unnamed_174;
				if (vertex_unnamed_146.y)
				{
					vertex_unnamed_174 = vertex_unnamed_46.y;
				}
				else
				{
					vertex_unnamed_174 = vertex_unnamed_9.y;
				}
				hlslcc_movcTemp.y = vertex_unnamed_174;
				float vertex_unnamed_186;
				if (vertex_unnamed_146.z)
				{
					vertex_unnamed_186 = vertex_unnamed_46.z;
				}
				else
				{
					vertex_unnamed_186 = vertex_unnamed_9.z;
				}
				hlslcc_movcTemp.z = vertex_unnamed_186;
				vertex_unnamed_9 = hlslcc_movcTemp;
				float3 vertex_unnamed_202;
				if (_UIVertexColorAlwaysGammaSpace != 0)
				{
					vertex_unnamed_202 = vertex_unnamed_9.xyz;
				}
				else
				{
					vertex_unnamed_202 = vertex_input_1.xyz;
				}
				vertex_unnamed_46.x = vertex_unnamed_202.x;
				vertex_unnamed_46.y = vertex_unnamed_202.y;
				vertex_unnamed_46.z = vertex_unnamed_202.z;
				vertex_unnamed_46.w = vertex_input_1.w;
				vertex_output_0 = vertex_unnamed_46 * _Color;
				vertex_output_1 = (vertex_input_2 * _MainTex_ST.xy) + _MainTex_ST.zw;
				vertex_output_2 = vertex_input_0;
				float2 vertex_unnamed_249 = _ScreenParams.yy * glstate_matrix_projection__array[1].xy;
				vertex_unnamed_9.x = vertex_unnamed_249.x;
				vertex_unnamed_9.y = vertex_unnamed_249.y;
				float4 vertex_unnamed_260 = vertex_unnamed_9;
				float2 vertex_unnamed_262 = (glstate_matrix_projection__array[0].xy * _ScreenParams.xx) + vertex_unnamed_260.xy;
				vertex_unnamed_9.x = vertex_unnamed_262.x;
				vertex_unnamed_9.y = vertex_unnamed_262.y;
				float4 vertex_unnamed_267 = vertex_unnamed_9;
				float4 vertex_unnamed_269 = vertex_unnamed_9;
				float2 vertex_unnamed_272 = vertex_unnamed_267.ww / abs(vertex_unnamed_269.xy);
				vertex_unnamed_9.x = vertex_unnamed_272.x;
				vertex_unnamed_9.y = vertex_unnamed_272.y;
				float4 vertex_unnamed_286 = vertex_unnamed_9;
				float2 vertex_unnamed_289 = (float2(_UIMaskSoftnessX, _UIMaskSoftnessY) * 0.25f.xx) + abs(vertex_unnamed_286.xy);
				vertex_unnamed_9.x = vertex_unnamed_289.x;
				vertex_unnamed_9.y = vertex_unnamed_289.y;
				float2 vertex_unnamed_297 = 0.25f.xx / vertex_unnamed_9.xy;
				vertex_output_3.z = vertex_unnamed_297.x;
				vertex_output_3.w = vertex_unnamed_297.y;
				vertex_unnamed_9 = max(_ClipRect, (-20000000000.0f).xxxx);
				vertex_unnamed_9 = min(vertex_unnamed_9, 20000000000.0f.xxxx);
				float4 vertex_unnamed_317 = vertex_unnamed_9;
				float2 vertex_unnamed_320 = (vertex_input_0.xy * 2.0f.xx) + (-vertex_unnamed_317.xy);
				vertex_unnamed_9.x = vertex_unnamed_320.x;
				vertex_unnamed_9.y = vertex_unnamed_320.y;
				float2 vertex_unnamed_330 = (-vertex_unnamed_9.zw) + vertex_unnamed_9.xy;
				vertex_output_3.x = vertex_unnamed_330.x;
				vertex_output_3.y = vertex_unnamed_330.y;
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

				glstate_matrix_projection__array[0] = float4(glstate_matrix_projection[0][0], glstate_matrix_projection[1][0], glstate_matrix_projection[2][0], glstate_matrix_projection[3][0]);
				glstate_matrix_projection__array[1] = float4(glstate_matrix_projection[0][1], glstate_matrix_projection[1][1], glstate_matrix_projection[2][1], glstate_matrix_projection[3][1]);
				glstate_matrix_projection__array[2] = float4(glstate_matrix_projection[0][2], glstate_matrix_projection[1][2], glstate_matrix_projection[2][2], glstate_matrix_projection[3][2]);
				glstate_matrix_projection__array[3] = float4(glstate_matrix_projection[0][3], glstate_matrix_projection[1][3], glstate_matrix_projection[2][3], glstate_matrix_projection[3][3]);

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vertex_input_2 = stage_input.vertex_input_2;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				stage_output.vertex_output_2 = vertex_output_2;
				stage_output.vertex_output_3 = vertex_output_3;
				return stage_output;
			}


			float4 _TextureSampleAdd;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float2 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float fragment_unnamed_26;
			static bool fragment_unnamed_47;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_9 += _TextureSampleAdd;
				fragment_unnamed_26 = (fragment_unnamed_9.w * fragment_input_1.w) + (-0.001000000047497451305389404296875f);
				fragment_unnamed_9 *= fragment_input_1;
				fragment_output_0 = fragment_unnamed_9;
				fragment_unnamed_47 = fragment_unnamed_26 < 0.0f;
				if ((int(fragment_unnamed_47) * (-1)) != 0)
				{
					discard;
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

			#endif // defined(UNITY_UI_ALPHACLIP) && !defined(UNITY_UI_CLIP_RECT)


			#if defined(UNITY_UI_CLIP_RECT) && !defined(UNITY_UI_ALPHACLIP)

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			int _UIVertexColorAlwaysGammaSpace;
			float4 _Color;
			float4 _MainTex_ST;
			float4 _ScreenParams;
			float4x4 glstate_matrix_projection; // hlslcc_mtx4x4glstate_matrix_projection
			float _UIMaskSoftnessX;
			float _UIMaskSoftnessY;
			float4 _ClipRect;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 glstate_matrix_projection__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_input_1;
			static float4 vertex_output_0;
			static float2 vertex_output_1;
			static float2 vertex_input_2;
			static float4 vertex_output_2;
			static float4 vertex_output_3;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float4 vertex_input_1 : COLOR0; // in_COLOR0
				float2 vertex_input_2 : TEXCOORD0; // in_TEXCOORD0
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float2 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : TEXCOORD2; // vs_TEXCOORD2
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_46;
			static bool3 vertex_unnamed_146;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 += unity_ObjectToWorld__array[3];
				vertex_unnamed_46 = vertex_unnamed_9.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_46 = (unity_MatrixVP__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_46;
				vertex_unnamed_46 = (unity_MatrixVP__array[2] * vertex_unnamed_9.zzzz) + vertex_unnamed_46;
				vertex_unnamed_9 = (unity_MatrixVP__array[3] * vertex_unnamed_9.wwww) + vertex_unnamed_46;
				gl_Position = vertex_unnamed_9;
				float3 vertex_unnamed_91 = (vertex_input_1.xyz * 0.26588499546051025390625f.xxx) + 0.736584007740020751953125f.xxx;
				vertex_unnamed_9.x = vertex_unnamed_91.x;
				vertex_unnamed_9.y = vertex_unnamed_91.y;
				vertex_unnamed_9.z = vertex_unnamed_91.z;
				float4 vertex_unnamed_103 = vertex_unnamed_9;
				float3 vertex_unnamed_108 = (vertex_input_1.xyz * vertex_unnamed_103.xyz) + (-0.00980184040963649749755859375f).xxx;
				vertex_unnamed_9.x = vertex_unnamed_108.x;
				vertex_unnamed_9.y = vertex_unnamed_108.y;
				vertex_unnamed_9.z = vertex_unnamed_108.z;
				float4 vertex_unnamed_117 = vertex_unnamed_9;
				float3 vertex_unnamed_122 = (vertex_input_1.xyz * vertex_unnamed_117.xyz) + 0.0031969700939953327178955078125f.xxx;
				vertex_unnamed_9.x = vertex_unnamed_122.x;
				vertex_unnamed_9.y = vertex_unnamed_122.y;
				vertex_unnamed_9.z = vertex_unnamed_122.z;
				float3 vertex_unnamed_136 = (vertex_input_1.xyz * 0.084971003234386444091796875f.xxx) + (-0.0001630290062166750431060791015625f).xxx;
				vertex_unnamed_46.x = vertex_unnamed_136.x;
				vertex_unnamed_46.y = vertex_unnamed_136.y;
				vertex_unnamed_46.z = vertex_unnamed_136.z;
				vertex_unnamed_146 = bool4(vertex_input_1.xyzx.x < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).x, vertex_input_1.xyzx.y < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).y, vertex_input_1.xyzx.z < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).z, vertex_input_1.xyzx.w < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).w).xyz;
				float4 hlslcc_movcTemp = vertex_unnamed_9;
				float vertex_unnamed_162;
				if (vertex_unnamed_146.x)
				{
					vertex_unnamed_162 = vertex_unnamed_46.x;
				}
				else
				{
					vertex_unnamed_162 = vertex_unnamed_9.x;
				}
				hlslcc_movcTemp.x = vertex_unnamed_162;
				float vertex_unnamed_174;
				if (vertex_unnamed_146.y)
				{
					vertex_unnamed_174 = vertex_unnamed_46.y;
				}
				else
				{
					vertex_unnamed_174 = vertex_unnamed_9.y;
				}
				hlslcc_movcTemp.y = vertex_unnamed_174;
				float vertex_unnamed_186;
				if (vertex_unnamed_146.z)
				{
					vertex_unnamed_186 = vertex_unnamed_46.z;
				}
				else
				{
					vertex_unnamed_186 = vertex_unnamed_9.z;
				}
				hlslcc_movcTemp.z = vertex_unnamed_186;
				vertex_unnamed_9 = hlslcc_movcTemp;
				float3 vertex_unnamed_202;
				if (_UIVertexColorAlwaysGammaSpace != 0)
				{
					vertex_unnamed_202 = vertex_unnamed_9.xyz;
				}
				else
				{
					vertex_unnamed_202 = vertex_input_1.xyz;
				}
				vertex_unnamed_46.x = vertex_unnamed_202.x;
				vertex_unnamed_46.y = vertex_unnamed_202.y;
				vertex_unnamed_46.z = vertex_unnamed_202.z;
				vertex_unnamed_46.w = vertex_input_1.w;
				vertex_output_0 = vertex_unnamed_46 * _Color;
				vertex_output_1 = (vertex_input_2 * _MainTex_ST.xy) + _MainTex_ST.zw;
				vertex_output_2 = vertex_input_0;
				float2 vertex_unnamed_249 = _ScreenParams.yy * glstate_matrix_projection__array[1].xy;
				vertex_unnamed_9.x = vertex_unnamed_249.x;
				vertex_unnamed_9.y = vertex_unnamed_249.y;
				float4 vertex_unnamed_260 = vertex_unnamed_9;
				float2 vertex_unnamed_262 = (glstate_matrix_projection__array[0].xy * _ScreenParams.xx) + vertex_unnamed_260.xy;
				vertex_unnamed_9.x = vertex_unnamed_262.x;
				vertex_unnamed_9.y = vertex_unnamed_262.y;
				float4 vertex_unnamed_267 = vertex_unnamed_9;
				float4 vertex_unnamed_269 = vertex_unnamed_9;
				float2 vertex_unnamed_272 = vertex_unnamed_267.ww / abs(vertex_unnamed_269.xy);
				vertex_unnamed_9.x = vertex_unnamed_272.x;
				vertex_unnamed_9.y = vertex_unnamed_272.y;
				float4 vertex_unnamed_286 = vertex_unnamed_9;
				float2 vertex_unnamed_289 = (float2(_UIMaskSoftnessX, _UIMaskSoftnessY) * 0.25f.xx) + abs(vertex_unnamed_286.xy);
				vertex_unnamed_9.x = vertex_unnamed_289.x;
				vertex_unnamed_9.y = vertex_unnamed_289.y;
				float2 vertex_unnamed_297 = 0.25f.xx / vertex_unnamed_9.xy;
				vertex_output_3.z = vertex_unnamed_297.x;
				vertex_output_3.w = vertex_unnamed_297.y;
				vertex_unnamed_9 = max(_ClipRect, (-20000000000.0f).xxxx);
				vertex_unnamed_9 = min(vertex_unnamed_9, 20000000000.0f.xxxx);
				float4 vertex_unnamed_317 = vertex_unnamed_9;
				float2 vertex_unnamed_320 = (vertex_input_0.xy * 2.0f.xx) + (-vertex_unnamed_317.xy);
				vertex_unnamed_9.x = vertex_unnamed_320.x;
				vertex_unnamed_9.y = vertex_unnamed_320.y;
				float2 vertex_unnamed_330 = (-vertex_unnamed_9.zw) + vertex_unnamed_9.xy;
				vertex_output_3.x = vertex_unnamed_330.x;
				vertex_output_3.y = vertex_unnamed_330.y;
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

				glstate_matrix_projection__array[0] = float4(glstate_matrix_projection[0][0], glstate_matrix_projection[1][0], glstate_matrix_projection[2][0], glstate_matrix_projection[3][0]);
				glstate_matrix_projection__array[1] = float4(glstate_matrix_projection[0][1], glstate_matrix_projection[1][1], glstate_matrix_projection[2][1], glstate_matrix_projection[3][1]);
				glstate_matrix_projection__array[2] = float4(glstate_matrix_projection[0][2], glstate_matrix_projection[1][2], glstate_matrix_projection[2][2], glstate_matrix_projection[3][2]);
				glstate_matrix_projection__array[3] = float4(glstate_matrix_projection[0][3], glstate_matrix_projection[1][3], glstate_matrix_projection[2][3], glstate_matrix_projection[3][3]);

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vertex_input_2 = stage_input.vertex_input_2;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				stage_output.vertex_output_2 = vertex_output_2;
				stage_output.vertex_output_3 = vertex_output_3;
				return stage_output;
			}


			float4 _ClipRect;
			float4 _TextureSampleAdd;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float4 fragment_input_0;
			static float2 fragment_input_1;
			static float4 fragment_input_2;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : TEXCOORD2; // vs_TEXCOORD2
				float2 fragment_input_1 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_2 : COLOR0; // vs_COLOR0
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float2 fragment_unnamed_9;
			static float4 fragment_unnamed_48;

			void frag_main()
			{
				fragment_unnamed_9 = (-_ClipRect.xy) + _ClipRect.zw;
				fragment_unnamed_9 += (-abs(fragment_input_0.xy));
				fragment_unnamed_9 *= fragment_input_0.zw;
				fragment_unnamed_9 = clamp(fragment_unnamed_9, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_9.x = fragment_unnamed_9.y * fragment_unnamed_9.x;
				fragment_unnamed_48 = _MainTex.Sample(sampler_MainTex, fragment_input_1);
				fragment_unnamed_48 += _TextureSampleAdd;
				fragment_unnamed_48 *= fragment_input_2;
				fragment_output_0 = fragment_unnamed_9.xxxx * fragment_unnamed_48;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				fragment_input_0 = stage_input.fragment_input_0;
				fragment_input_1 = stage_input.fragment_input_1;
				fragment_input_2 = stage_input.fragment_input_2;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				return stage_output;
			}

			#endif // defined(UNITY_UI_CLIP_RECT) && !defined(UNITY_UI_ALPHACLIP)


			#if defined(UNITY_UI_ALPHACLIP) && defined(UNITY_UI_CLIP_RECT)

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			int _UIVertexColorAlwaysGammaSpace;
			float4 _Color;
			float4 _MainTex_ST;
			float4 _ScreenParams;
			float4x4 glstate_matrix_projection; // hlslcc_mtx4x4glstate_matrix_projection
			float _UIMaskSoftnessX;
			float _UIMaskSoftnessY;
			float4 _ClipRect;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 glstate_matrix_projection__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_input_1;
			static float4 vertex_output_0;
			static float2 vertex_output_1;
			static float2 vertex_input_2;
			static float4 vertex_output_2;
			static float4 vertex_output_3;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float4 vertex_input_1 : COLOR0; // in_COLOR0
				float2 vertex_input_2 : TEXCOORD0; // in_TEXCOORD0
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float2 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : TEXCOORD2; // vs_TEXCOORD2
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_46;
			static bool3 vertex_unnamed_146;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 += unity_ObjectToWorld__array[3];
				vertex_unnamed_46 = vertex_unnamed_9.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_46 = (unity_MatrixVP__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_46;
				vertex_unnamed_46 = (unity_MatrixVP__array[2] * vertex_unnamed_9.zzzz) + vertex_unnamed_46;
				vertex_unnamed_9 = (unity_MatrixVP__array[3] * vertex_unnamed_9.wwww) + vertex_unnamed_46;
				gl_Position = vertex_unnamed_9;
				float3 vertex_unnamed_91 = (vertex_input_1.xyz * 0.26588499546051025390625f.xxx) + 0.736584007740020751953125f.xxx;
				vertex_unnamed_9.x = vertex_unnamed_91.x;
				vertex_unnamed_9.y = vertex_unnamed_91.y;
				vertex_unnamed_9.z = vertex_unnamed_91.z;
				float4 vertex_unnamed_103 = vertex_unnamed_9;
				float3 vertex_unnamed_108 = (vertex_input_1.xyz * vertex_unnamed_103.xyz) + (-0.00980184040963649749755859375f).xxx;
				vertex_unnamed_9.x = vertex_unnamed_108.x;
				vertex_unnamed_9.y = vertex_unnamed_108.y;
				vertex_unnamed_9.z = vertex_unnamed_108.z;
				float4 vertex_unnamed_117 = vertex_unnamed_9;
				float3 vertex_unnamed_122 = (vertex_input_1.xyz * vertex_unnamed_117.xyz) + 0.0031969700939953327178955078125f.xxx;
				vertex_unnamed_9.x = vertex_unnamed_122.x;
				vertex_unnamed_9.y = vertex_unnamed_122.y;
				vertex_unnamed_9.z = vertex_unnamed_122.z;
				float3 vertex_unnamed_136 = (vertex_input_1.xyz * 0.084971003234386444091796875f.xxx) + (-0.0001630290062166750431060791015625f).xxx;
				vertex_unnamed_46.x = vertex_unnamed_136.x;
				vertex_unnamed_46.y = vertex_unnamed_136.y;
				vertex_unnamed_46.z = vertex_unnamed_136.z;
				vertex_unnamed_146 = bool4(vertex_input_1.xyzx.x < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).x, vertex_input_1.xyzx.y < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).y, vertex_input_1.xyzx.z < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).z, vertex_input_1.xyzx.w < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).w).xyz;
				float4 hlslcc_movcTemp = vertex_unnamed_9;
				float vertex_unnamed_162;
				if (vertex_unnamed_146.x)
				{
					vertex_unnamed_162 = vertex_unnamed_46.x;
				}
				else
				{
					vertex_unnamed_162 = vertex_unnamed_9.x;
				}
				hlslcc_movcTemp.x = vertex_unnamed_162;
				float vertex_unnamed_174;
				if (vertex_unnamed_146.y)
				{
					vertex_unnamed_174 = vertex_unnamed_46.y;
				}
				else
				{
					vertex_unnamed_174 = vertex_unnamed_9.y;
				}
				hlslcc_movcTemp.y = vertex_unnamed_174;
				float vertex_unnamed_186;
				if (vertex_unnamed_146.z)
				{
					vertex_unnamed_186 = vertex_unnamed_46.z;
				}
				else
				{
					vertex_unnamed_186 = vertex_unnamed_9.z;
				}
				hlslcc_movcTemp.z = vertex_unnamed_186;
				vertex_unnamed_9 = hlslcc_movcTemp;
				float3 vertex_unnamed_202;
				if (_UIVertexColorAlwaysGammaSpace != 0)
				{
					vertex_unnamed_202 = vertex_unnamed_9.xyz;
				}
				else
				{
					vertex_unnamed_202 = vertex_input_1.xyz;
				}
				vertex_unnamed_46.x = vertex_unnamed_202.x;
				vertex_unnamed_46.y = vertex_unnamed_202.y;
				vertex_unnamed_46.z = vertex_unnamed_202.z;
				vertex_unnamed_46.w = vertex_input_1.w;
				vertex_output_0 = vertex_unnamed_46 * _Color;
				vertex_output_1 = (vertex_input_2 * _MainTex_ST.xy) + _MainTex_ST.zw;
				vertex_output_2 = vertex_input_0;
				float2 vertex_unnamed_249 = _ScreenParams.yy * glstate_matrix_projection__array[1].xy;
				vertex_unnamed_9.x = vertex_unnamed_249.x;
				vertex_unnamed_9.y = vertex_unnamed_249.y;
				float4 vertex_unnamed_260 = vertex_unnamed_9;
				float2 vertex_unnamed_262 = (glstate_matrix_projection__array[0].xy * _ScreenParams.xx) + vertex_unnamed_260.xy;
				vertex_unnamed_9.x = vertex_unnamed_262.x;
				vertex_unnamed_9.y = vertex_unnamed_262.y;
				float4 vertex_unnamed_267 = vertex_unnamed_9;
				float4 vertex_unnamed_269 = vertex_unnamed_9;
				float2 vertex_unnamed_272 = vertex_unnamed_267.ww / abs(vertex_unnamed_269.xy);
				vertex_unnamed_9.x = vertex_unnamed_272.x;
				vertex_unnamed_9.y = vertex_unnamed_272.y;
				float4 vertex_unnamed_286 = vertex_unnamed_9;
				float2 vertex_unnamed_289 = (float2(_UIMaskSoftnessX, _UIMaskSoftnessY) * 0.25f.xx) + abs(vertex_unnamed_286.xy);
				vertex_unnamed_9.x = vertex_unnamed_289.x;
				vertex_unnamed_9.y = vertex_unnamed_289.y;
				float2 vertex_unnamed_297 = 0.25f.xx / vertex_unnamed_9.xy;
				vertex_output_3.z = vertex_unnamed_297.x;
				vertex_output_3.w = vertex_unnamed_297.y;
				vertex_unnamed_9 = max(_ClipRect, (-20000000000.0f).xxxx);
				vertex_unnamed_9 = min(vertex_unnamed_9, 20000000000.0f.xxxx);
				float4 vertex_unnamed_317 = vertex_unnamed_9;
				float2 vertex_unnamed_320 = (vertex_input_0.xy * 2.0f.xx) + (-vertex_unnamed_317.xy);
				vertex_unnamed_9.x = vertex_unnamed_320.x;
				vertex_unnamed_9.y = vertex_unnamed_320.y;
				float2 vertex_unnamed_330 = (-vertex_unnamed_9.zw) + vertex_unnamed_9.xy;
				vertex_output_3.x = vertex_unnamed_330.x;
				vertex_output_3.y = vertex_unnamed_330.y;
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

				glstate_matrix_projection__array[0] = float4(glstate_matrix_projection[0][0], glstate_matrix_projection[1][0], glstate_matrix_projection[2][0], glstate_matrix_projection[3][0]);
				glstate_matrix_projection__array[1] = float4(glstate_matrix_projection[0][1], glstate_matrix_projection[1][1], glstate_matrix_projection[2][1], glstate_matrix_projection[3][1]);
				glstate_matrix_projection__array[2] = float4(glstate_matrix_projection[0][2], glstate_matrix_projection[1][2], glstate_matrix_projection[2][2], glstate_matrix_projection[3][2]);
				glstate_matrix_projection__array[3] = float4(glstate_matrix_projection[0][3], glstate_matrix_projection[1][3], glstate_matrix_projection[2][3], glstate_matrix_projection[3][3]);

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vertex_input_2 = stage_input.vertex_input_2;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				stage_output.vertex_output_2 = vertex_output_2;
				stage_output.vertex_output_3 = vertex_output_3;
				return stage_output;
			}


			float4 _ClipRect;
			float4 _TextureSampleAdd;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float4 fragment_input_0;
			static float2 fragment_input_1;
			static float4 fragment_input_2;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : TEXCOORD2; // vs_TEXCOORD2
				float2 fragment_input_1 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_2 : COLOR0; // vs_COLOR0
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float2 fragment_unnamed_9;
			static float4 fragment_unnamed_48;
			static float fragment_unnamed_66;
			static bool fragment_unnamed_84;

			void frag_main()
			{
				fragment_unnamed_9 = (-_ClipRect.xy) + _ClipRect.zw;
				fragment_unnamed_9 += (-abs(fragment_input_0.xy));
				fragment_unnamed_9 *= fragment_input_0.zw;
				fragment_unnamed_9 = clamp(fragment_unnamed_9, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_9.x = fragment_unnamed_9.y * fragment_unnamed_9.x;
				fragment_unnamed_48 = _MainTex.Sample(sampler_MainTex, fragment_input_1);
				fragment_unnamed_48 += _TextureSampleAdd;
				fragment_unnamed_48 *= fragment_input_2;
				fragment_unnamed_66 = (fragment_unnamed_48.w * fragment_unnamed_9.x) + (-0.001000000047497451305389404296875f);
				fragment_unnamed_48 = fragment_unnamed_9.xxxx * fragment_unnamed_48;
				fragment_output_0 = fragment_unnamed_48;
				fragment_unnamed_84 = fragment_unnamed_66 < 0.0f;
				if ((int(fragment_unnamed_84) * (-1)) != 0)
				{
					discard;
				}
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				fragment_input_0 = stage_input.fragment_input_0;
				fragment_input_1 = stage_input.fragment_input_1;
				fragment_input_2 = stage_input.fragment_input_2;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				return stage_output;
			}

			#endif // defined(UNITY_UI_ALPHACLIP) && defined(UNITY_UI_CLIP_RECT)


			ENDHLSL
		}
	}
}
