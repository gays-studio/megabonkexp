Shader "TextMeshPro/Distance Field"
{
	Properties
	{
		_FaceTex ("Face Texture", 2D) = "white" {}
		_FaceUVSpeedX ("Face UV Speed X", Range(-5, 5)) = 0
		_FaceUVSpeedY ("Face UV Speed Y", Range(-5, 5)) = 0
		_FaceColor ("Face Color", Color) = (1,1,1,1)
		_FaceDilate ("Face Dilate", Range(-1, 1)) = 0
		_OutlineColor ("Outline Color", Color) = (0,0,0,1)
		_OutlineTex ("Outline Texture", 2D) = "white" {}
		_OutlineUVSpeedX ("Outline UV Speed X", Range(-5, 5)) = 0
		_OutlineUVSpeedY ("Outline UV Speed Y", Range(-5, 5)) = 0
		_OutlineWidth ("Outline Thickness", Range(0, 1)) = 0
		_OutlineSoftness ("Outline Softness", Range(0, 1)) = 0
		_Bevel ("Bevel", Range(0, 1)) = 0.5
		_BevelOffset ("Bevel Offset", Range(-0.5, 0.5)) = 0
		_BevelWidth ("Bevel Width", Range(-0.5, 0.5)) = 0
		_BevelClamp ("Bevel Clamp", Range(0, 1)) = 0
		_BevelRoundness ("Bevel Roundness", Range(0, 1)) = 0
		_LightAngle ("Light Angle", Range(0, 6.2831855)) = 3.1416
		_SpecularColor ("Specular", Color) = (1,1,1,1)
		_SpecularPower ("Specular", Range(0, 4)) = 2
		_Reflectivity ("Reflectivity", Range(5, 15)) = 10
		_Diffuse ("Diffuse", Range(0, 1)) = 0.5
		_Ambient ("Ambient", Range(1, 0)) = 0.5
		_BumpMap ("Normal map", 2D) = "bump" {}
		_BumpOutline ("Bump Outline", Range(0, 1)) = 0
		_BumpFace ("Bump Face", Range(0, 1)) = 0
		_ReflectFaceColor ("Reflection Color", Color) = (0,0,0,1)
		_ReflectOutlineColor ("Reflection Color", Color) = (0,0,0,1)
		_Cube ("Reflection Cubemap", Cube) = "black" {}
		_EnvMatrixRotation ("Texture Rotation", Vector) = (0,0,0,0)
		_UnderlayColor ("Border Color", Color) = (0,0,0,0.5)
		_UnderlayOffsetX ("Border OffsetX", Range(-1, 1)) = 0
		_UnderlayOffsetY ("Border OffsetY", Range(-1, 1)) = 0
		_UnderlayDilate ("Border Dilate", Range(-1, 1)) = 0
		_UnderlaySoftness ("Border Softness", Range(0, 1)) = 0
		_GlowColor ("Color", Color) = (0,1,0,0.5)
		_GlowOffset ("Offset", Range(-1, 1)) = 0
		_GlowInner ("Inner", Range(0, 1)) = 0.05
		_GlowOuter ("Outer", Range(0, 1)) = 0.05
		_GlowPower ("Falloff", Range(1, 0)) = 0.75
		_WeightNormal ("Weight Normal", Float) = 0
		_WeightBold ("Weight Bold", Float) = 0.5
		_ShaderFlags ("Flags", Float) = 0
		_ScaleRatioA ("Scale RatioA", Float) = 1
		_ScaleRatioB ("Scale RatioB", Float) = 1
		_ScaleRatioC ("Scale RatioC", Float) = 1
		_MainTex ("Font Atlas", 2D) = "white" {}
		_TextureWidth ("Texture Width", Float) = 512
		_TextureHeight ("Texture Height", Float) = 512
		_GradientScale ("Gradient Scale", Float) = 5
		_ScaleX ("Scale X", Float) = 1
		_ScaleY ("Scale Y", Float) = 1
		_PerspectiveFilter ("Perspective Correction", Range(0, 1)) = 0.875
		_Sharpness ("Sharpness", Range(-1, 1)) = 0
		_VertexOffsetX ("Vertex OffsetX", Float) = 0
		_VertexOffsetY ("Vertex OffsetY", Float) = 0
		_MaskCoord ("Mask Coordinates", Vector) = (0,0,32767,32767)
		_ClipRect ("Clip Rect", Vector) = (-32767,-32767,32767,32767)
		_MaskSoftnessX ("Mask SoftnessX", Float) = 0
		_MaskSoftnessY ("Mask SoftnessY", Float) = 0
		_StencilComp ("Stencil Comparison", Float) = 8
		_Stencil ("Stencil ID", Float) = 0
		_StencilOp ("Stencil Operation", Float) = 0
		_StencilWriteMask ("Stencil Write Mask", Float) = 255
		_StencilReadMask ("Stencil Read Mask", Float) = 255
		_CullMode ("Cull Mode", Float) = 0
		_ColorMask ("Color Mask", Float) = 15
	}
	SubShader
	{
		Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
		Pass
		{
			Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
			Blend One OneMinusSrcAlpha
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
				Mode Off
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 12376

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile _ UNDERLAY_ON
			#pragma multi_compile _ UNITY_UI_ALPHACLIP
			#pragma multi_compile _ UNITY_UI_CLIP_RECT


			#if !defined(UNDERLAY_ON) && !defined(UNITY_UI_ALPHACLIP) && !defined(UNITY_UI_CLIP_RECT)

			float _VertexOffsetX;
			float _VertexOffsetY;
			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float3 _WorldSpaceCameraPos;
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			int _UIVertexColorAlwaysGammaSpace;
			float4 _ScreenParams;
			float4x4 glstate_matrix_projection; // hlslcc_mtx4x4glstate_matrix_projection
			float _ScaleX;
			float _ScaleY;
			float _GradientScale;
			float _Sharpness;
			float _PerspectiveFilter;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float _WeightNormal;
			float _WeightBold;
			float _FaceDilate;
			float _ScaleRatioA;
			float _OutlineWidth;
			float _OutlineSoftness;
			float4 _ClipRect;
			float _MaskSoftnessX;
			float _MaskSoftnessY;
			float _UIMaskSoftnessX;
			float _UIMaskSoftnessY;
			float4x4 _EnvMatrix; // hlslcc_mtx4x4_EnvMatrix
			float4 _FaceTex_ST;
			float4 _OutlineTex_ST;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 glstate_matrix_projection__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 _EnvMatrix__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_input_1;
			static float4 vertex_output_0;
			static float2 vertex_output_1;
			static float4 vertex_input_2;
			static float3 vertex_input_3;
			static float4 vertex_output_2;
			static float4 vertex_output_3;
			static float3 vertex_output_4;
			static float4 vertex_output_5;
			static float2 vertex_input_4;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float4 vertex_input_1 : COLOR0; // in_COLOR0
				float4 vertex_input_2 : TEXCOORD0; // in_TEXCOORD0
				float3 vertex_input_3 : NORMAL0; // in_NORMAL0
				float2 vertex_input_4 : TEXCOORD1; // in_TEXCOORD1
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float2 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : TEXCOORD2; // vs_TEXCOORD2
				float3 vertex_output_4 : TEXCOORD3; // vs_TEXCOORD3
				float4 vertex_output_5 : TEXCOORD5; // vs_TEXCOORD5
				float4 gl_Position : SV_Position;
			};

			static float3 vertex_unnamed_9;
			static float4 vertex_unnamed_32;
			static float4 vertex_unnamed_61;
			static float4 vertex_unnamed_96;
			static bool3 vertex_unnamed_191;
			static float2 vertex_unnamed_275;
			static float vertex_unnamed_304;
			static float3 vertex_unnamed_317;
			static float vertex_unnamed_334;
			static float3 vertex_unnamed_403;
			static bool vertex_unnamed_421;
			static bool vertex_unnamed_435;

			void vert_main()
			{
				float2 vertex_unnamed_22 = vertex_input_0.xy + float2(_VertexOffsetX, _VertexOffsetY);
				vertex_unnamed_9.x = vertex_unnamed_22.x;
				vertex_unnamed_9.y = vertex_unnamed_22.y;
				vertex_unnamed_32 = vertex_unnamed_9.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_32 = (unity_ObjectToWorld__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_32;
				vertex_unnamed_32 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_32;
				vertex_unnamed_61 = vertex_unnamed_32 + unity_ObjectToWorld__array[3];
				float4 vertex_unnamed_73 = vertex_unnamed_32;
				float3 vertex_unnamed_75 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_73.xyz;
				vertex_unnamed_32.x = vertex_unnamed_75.x;
				vertex_unnamed_32.y = vertex_unnamed_75.y;
				vertex_unnamed_32.z = vertex_unnamed_75.z;
				float4 vertex_unnamed_83 = vertex_unnamed_32;
				float3 vertex_unnamed_89 = (-vertex_unnamed_83.xyz) + _WorldSpaceCameraPos;
				vertex_unnamed_32.x = vertex_unnamed_89.x;
				vertex_unnamed_32.y = vertex_unnamed_89.y;
				vertex_unnamed_32.z = vertex_unnamed_89.z;
				vertex_unnamed_96 = vertex_unnamed_61.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_96 = (unity_MatrixVP__array[0] * vertex_unnamed_61.xxxx) + vertex_unnamed_96;
				vertex_unnamed_96 = (unity_MatrixVP__array[2] * vertex_unnamed_61.zzzz) + vertex_unnamed_96;
				vertex_unnamed_61 = (unity_MatrixVP__array[3] * vertex_unnamed_61.wwww) + vertex_unnamed_96;
				gl_Position = vertex_unnamed_61;
				float3 vertex_unnamed_139 = (vertex_input_1.xyz * 0.26588499546051025390625f.xxx) + 0.736584007740020751953125f.xxx;
				vertex_unnamed_61.x = vertex_unnamed_139.x;
				vertex_unnamed_61.y = vertex_unnamed_139.y;
				vertex_unnamed_61.z = vertex_unnamed_139.z;
				float4 vertex_unnamed_148 = vertex_unnamed_61;
				float3 vertex_unnamed_153 = (vertex_input_1.xyz * vertex_unnamed_148.xyz) + (-0.00980184040963649749755859375f).xxx;
				vertex_unnamed_61.x = vertex_unnamed_153.x;
				vertex_unnamed_61.y = vertex_unnamed_153.y;
				vertex_unnamed_61.z = vertex_unnamed_153.z;
				float4 vertex_unnamed_162 = vertex_unnamed_61;
				float3 vertex_unnamed_167 = (vertex_input_1.xyz * vertex_unnamed_162.xyz) + 0.0031969700939953327178955078125f.xxx;
				vertex_unnamed_61.x = vertex_unnamed_167.x;
				vertex_unnamed_61.y = vertex_unnamed_167.y;
				vertex_unnamed_61.z = vertex_unnamed_167.z;
				float3 vertex_unnamed_181 = (vertex_input_1.xyz * 0.084971003234386444091796875f.xxx) + (-0.0001630290062166750431060791015625f).xxx;
				vertex_unnamed_96.x = vertex_unnamed_181.x;
				vertex_unnamed_96.y = vertex_unnamed_181.y;
				vertex_unnamed_96.z = vertex_unnamed_181.z;
				vertex_unnamed_191 = bool4(vertex_input_1.xyzx.x < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).x, vertex_input_1.xyzx.y < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).y, vertex_input_1.xyzx.z < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).z, vertex_input_1.xyzx.w < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).w).xyz;
				float4 hlslcc_movcTemp = vertex_unnamed_61;
				float vertex_unnamed_207;
				if (vertex_unnamed_191.x)
				{
					vertex_unnamed_207 = vertex_unnamed_96.x;
				}
				else
				{
					vertex_unnamed_207 = vertex_unnamed_61.x;
				}
				hlslcc_movcTemp.x = vertex_unnamed_207;
				float vertex_unnamed_219;
				if (vertex_unnamed_191.y)
				{
					vertex_unnamed_219 = vertex_unnamed_96.y;
				}
				else
				{
					vertex_unnamed_219 = vertex_unnamed_61.y;
				}
				hlslcc_movcTemp.y = vertex_unnamed_219;
				float vertex_unnamed_231;
				if (vertex_unnamed_191.z)
				{
					vertex_unnamed_231 = vertex_unnamed_96.z;
				}
				else
				{
					vertex_unnamed_231 = vertex_unnamed_61.z;
				}
				hlslcc_movcTemp.z = vertex_unnamed_231;
				vertex_unnamed_61 = hlslcc_movcTemp;
				float3 vertex_unnamed_248;
				if (_UIVertexColorAlwaysGammaSpace != 0)
				{
					vertex_unnamed_248 = vertex_unnamed_61.xyz;
				}
				else
				{
					vertex_unnamed_248 = vertex_input_1.xyz;
				}
				vertex_output_0.x = vertex_unnamed_248.x;
				vertex_output_0.y = vertex_unnamed_248.y;
				vertex_output_0.z = vertex_unnamed_248.z;
				vertex_output_0.w = vertex_input_1.w;
				vertex_output_1 = vertex_input_2.xy;
				vertex_unnamed_275 = _ScreenParams.yy * glstate_matrix_projection__array[1].xy;
				vertex_unnamed_275 = (glstate_matrix_projection__array[0].xy * _ScreenParams.xx) + vertex_unnamed_275;
				vertex_unnamed_275 = abs(vertex_unnamed_275) * float2(_ScaleX, _ScaleY);
				vertex_unnamed_275 = vertex_unnamed_61.ww / vertex_unnamed_275;
				vertex_unnamed_304 = dot(vertex_unnamed_275, vertex_unnamed_275);
				vertex_unnamed_304 = rsqrt(vertex_unnamed_304);
				vertex_unnamed_61.x = abs(vertex_input_2.w) * _GradientScale;
				vertex_unnamed_317.x = _Sharpness + 1.0f;
				vertex_unnamed_61.x = vertex_unnamed_317.x * vertex_unnamed_61.x;
				vertex_unnamed_317.x = vertex_unnamed_304 * vertex_unnamed_61.x;
				vertex_unnamed_334 = (-_PerspectiveFilter) + 1.0f;
				vertex_unnamed_334 *= abs(vertex_unnamed_317.x);
				vertex_unnamed_304 = (vertex_unnamed_304 * vertex_unnamed_61.x) + (-vertex_unnamed_334);
				vertex_unnamed_96.x = dot(vertex_input_3, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_96.y = dot(vertex_input_3, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_96.z = dot(vertex_input_3, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_61.x = dot(vertex_unnamed_96.xyz, vertex_unnamed_96.xyz);
				vertex_unnamed_61.x = rsqrt(vertex_unnamed_61.x);
				float4 vertex_unnamed_384 = vertex_unnamed_96;
				float3 vertex_unnamed_386 = vertex_unnamed_61.xxx * vertex_unnamed_384.xyz;
				vertex_unnamed_96.x = vertex_unnamed_386.x;
				vertex_unnamed_96.y = vertex_unnamed_386.y;
				vertex_unnamed_96.z = vertex_unnamed_386.z;
				vertex_unnamed_61.x = dot(vertex_unnamed_32.xyz, vertex_unnamed_32.xyz);
				vertex_unnamed_61.x = rsqrt(vertex_unnamed_61.x);
				vertex_unnamed_403 = vertex_unnamed_32.xyz * vertex_unnamed_61.xxx;
				vertex_unnamed_61.x = dot(vertex_unnamed_96.xyz, vertex_unnamed_403);
				vertex_unnamed_304 = (abs(vertex_unnamed_61.x) * vertex_unnamed_304) + vertex_unnamed_334;
				vertex_unnamed_421 = glstate_matrix_projection__array[3].w == 0.0f;
				float vertex_unnamed_426;
				if (vertex_unnamed_421)
				{
					vertex_unnamed_426 = vertex_unnamed_304;
				}
				else
				{
					vertex_unnamed_426 = vertex_unnamed_317.x;
				}
				vertex_unnamed_317.x = vertex_unnamed_426;
				vertex_unnamed_435 = 0.0f >= vertex_input_2.w;
				vertex_unnamed_304 = float(vertex_unnamed_435);
				vertex_unnamed_61.x = (-_WeightNormal) + _WeightBold;
				vertex_unnamed_304 = (vertex_unnamed_304 * vertex_unnamed_61.x) + _WeightNormal;
				vertex_unnamed_304 = (vertex_unnamed_304 * 0.25f) + _FaceDilate;
				vertex_unnamed_304 *= _ScaleRatioA;
				vertex_unnamed_317.z = vertex_unnamed_304 * 0.5f;
				vertex_output_2.y = vertex_unnamed_317.xz.x;
				vertex_output_2.w = vertex_unnamed_317.xz.y;
				vertex_unnamed_61.x = 0.5f / vertex_unnamed_317.x;
				vertex_unnamed_317.x = ((-_OutlineWidth) * _ScaleRatioA) + 1.0f;
				vertex_unnamed_317.x = ((-_OutlineSoftness) * _ScaleRatioA) + vertex_unnamed_317.x;
				vertex_unnamed_317.x = (vertex_unnamed_317.x * 0.5f) + (-vertex_unnamed_61.x);
				vertex_output_2.x = ((-vertex_unnamed_304) * 0.5f) + vertex_unnamed_317.x;
				vertex_unnamed_304 = ((-vertex_unnamed_304) * 0.5f) + 0.5f;
				vertex_output_2.z = vertex_unnamed_61.x + vertex_unnamed_304;
				vertex_unnamed_61 = max(_ClipRect, (-20000000000.0f).xxxx);
				vertex_unnamed_61 = min(vertex_unnamed_61, 20000000000.0f.xxxx);
				float3 vertex_unnamed_528 = vertex_unnamed_9;
				float2 vertex_unnamed_536 = (vertex_unnamed_528.xy * 2.0f.xx) + (-vertex_unnamed_61.xy);
				vertex_unnamed_9.x = vertex_unnamed_536.x;
				vertex_unnamed_9.y = vertex_unnamed_536.y;
				float2 vertex_unnamed_547 = (-vertex_unnamed_61.zw) + vertex_unnamed_9.xy;
				vertex_output_3.x = vertex_unnamed_547.x;
				vertex_output_3.y = vertex_unnamed_547.y;
				float2 vertex_unnamed_562 = max(float2(_MaskSoftnessX, _MaskSoftnessY), float2(_UIMaskSoftnessX, _UIMaskSoftnessY));
				vertex_unnamed_9.x = vertex_unnamed_562.x;
				vertex_unnamed_9.y = vertex_unnamed_562.y;
				float3 vertex_unnamed_567 = vertex_unnamed_9;
				float2 vertex_unnamed_572 = (vertex_unnamed_567.xy * 0.25f.xx) + vertex_unnamed_275;
				vertex_unnamed_9.x = vertex_unnamed_572.x;
				vertex_unnamed_9.y = vertex_unnamed_572.y;
				float2 vertex_unnamed_579 = 0.25f.xx / vertex_unnamed_9.xy;
				vertex_output_3.z = vertex_unnamed_579.x;
				vertex_output_3.w = vertex_unnamed_579.y;
				vertex_unnamed_9 = vertex_unnamed_32.yyy * _EnvMatrix__array[1].xyz;
				vertex_unnamed_9 = (_EnvMatrix__array[0].xyz * vertex_unnamed_32.xxx) + vertex_unnamed_9;
				vertex_output_4 = (_EnvMatrix__array[2].xyz * vertex_unnamed_32.zzz) + vertex_unnamed_9;
				float2 vertex_unnamed_619 = (vertex_input_4 * _FaceTex_ST.xy) + _FaceTex_ST.zw;
				vertex_output_5.x = vertex_unnamed_619.x;
				vertex_output_5.y = vertex_unnamed_619.y;
				float2 vertex_unnamed_631 = (vertex_input_4 * _OutlineTex_ST.xy) + _OutlineTex_ST.zw;
				vertex_output_5.z = vertex_unnamed_631.x;
				vertex_output_5.w = vertex_unnamed_631.y;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

				_EnvMatrix__array[0] = float4(_EnvMatrix[0][0], _EnvMatrix[1][0], _EnvMatrix[2][0], _EnvMatrix[3][0]);
				_EnvMatrix__array[1] = float4(_EnvMatrix[0][1], _EnvMatrix[1][1], _EnvMatrix[2][1], _EnvMatrix[3][1]);
				_EnvMatrix__array[2] = float4(_EnvMatrix[0][2], _EnvMatrix[1][2], _EnvMatrix[2][2], _EnvMatrix[3][2]);
				_EnvMatrix__array[3] = float4(_EnvMatrix[0][3], _EnvMatrix[1][3], _EnvMatrix[2][3], _EnvMatrix[3][3]);

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vertex_input_2 = stage_input.vertex_input_2;
				vertex_input_3 = stage_input.vertex_input_3;
				vertex_input_4 = stage_input.vertex_input_4;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				stage_output.vertex_output_2 = vertex_output_2;
				stage_output.vertex_output_3 = vertex_output_3;
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				return stage_output;
			}


			float _OutlineWidth;
			float _ScaleRatioA;
			float _OutlineUVSpeedX;
			float _OutlineUVSpeedY;
			float4 _Time;
			float4 _OutlineColor;
			float4 _FaceColor;
			float _FaceUVSpeedX;
			float _FaceUVSpeedY;
			float _OutlineSoftness;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;
			Texture2D<float4> _OutlineTex;
			SamplerState sampler_OutlineTex;
			Texture2D<float4> _FaceTex;
			SamplerState sampler_FaceTex;

			static float2 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_input_2;
			static float4 fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_2 : TEXCOORD5; // vs_TEXCOORD5
				float4 fragment_input_3 : COLOR0; // vs_COLOR0
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float fragment_unnamed_34;
			static bool fragment_unnamed_44;
			static float2 fragment_unnamed_75;
			static float fragment_unnamed_90;
			static float4 fragment_unnamed_127;
			static float3 fragment_unnamed_149;
			static float4 fragment_unnamed_168;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_9.x = fragment_unnamed_9.w + (-fragment_input_1.x);
				fragment_unnamed_34 = (-fragment_unnamed_9.w) + fragment_input_1.z;
				fragment_unnamed_44 = fragment_unnamed_9.x < 0.0f;
				if ((int(fragment_unnamed_44) * (-1)) != 0)
				{
					discard;
				}
				fragment_unnamed_9.x = _OutlineWidth * _ScaleRatioA;
				fragment_unnamed_9.x *= fragment_input_1.y;
				fragment_unnamed_75.x = min(fragment_unnamed_9.x, 1.0f);
				fragment_unnamed_9.x *= 0.5f;
				fragment_unnamed_75.x = sqrt(fragment_unnamed_75.x);
				fragment_unnamed_90 = (fragment_unnamed_34 * fragment_input_1.y) + fragment_unnamed_9.x;
				fragment_unnamed_90 = clamp(fragment_unnamed_90, 0.0f, 1.0f);
				fragment_unnamed_9.x = (fragment_unnamed_34 * fragment_input_1.y) + (-fragment_unnamed_9.x);
				fragment_unnamed_34 = fragment_unnamed_75.x * fragment_unnamed_90;
				fragment_unnamed_75 = (float2(_OutlineUVSpeedX, _OutlineUVSpeedY) * _Time.yy) + fragment_input_2.zw;
				fragment_unnamed_127 = _OutlineTex.Sample(sampler_OutlineTex, fragment_unnamed_75);
				fragment_unnamed_127 *= _OutlineColor;
				float4 fragment_unnamed_137 = fragment_unnamed_127;
				float4 fragment_unnamed_139 = fragment_unnamed_127;
				float3 fragment_unnamed_141 = fragment_unnamed_137.www * fragment_unnamed_139.xyz;
				fragment_unnamed_127.x = fragment_unnamed_141.x;
				fragment_unnamed_127.y = fragment_unnamed_141.y;
				fragment_unnamed_127.z = fragment_unnamed_141.z;
				fragment_unnamed_149 = fragment_input_3.xyz * _FaceColor.xyz;
				fragment_unnamed_75 = (float2(_FaceUVSpeedX, _FaceUVSpeedY) * _Time.yy) + fragment_input_2.xy;
				fragment_unnamed_168 = _FaceTex.Sample(sampler_FaceTex, fragment_unnamed_75);
				fragment_unnamed_149 *= fragment_unnamed_168.xyz;
				fragment_unnamed_168.w *= _FaceColor.w;
				float4 fragment_unnamed_184 = fragment_unnamed_168;
				float3 fragment_unnamed_186 = fragment_unnamed_149 * fragment_unnamed_184.www;
				fragment_unnamed_168.x = fragment_unnamed_186.x;
				fragment_unnamed_168.y = fragment_unnamed_186.y;
				fragment_unnamed_168.z = fragment_unnamed_186.z;
				fragment_unnamed_127 += (-fragment_unnamed_168);
				fragment_unnamed_127 = (fragment_unnamed_34.xxxx * fragment_unnamed_127) + fragment_unnamed_168;
				fragment_unnamed_34 = _OutlineSoftness * _ScaleRatioA;
				fragment_unnamed_75.x = fragment_unnamed_34 * fragment_input_1.y;
				fragment_unnamed_34 = (fragment_unnamed_34 * fragment_input_1.y) + 1.0f;
				fragment_unnamed_9.x = (fragment_unnamed_75.x * 0.5f) + fragment_unnamed_9.x;
				fragment_unnamed_9.x /= fragment_unnamed_34;
				fragment_unnamed_9.x = clamp(fragment_unnamed_9.x, 0.0f, 1.0f);
				fragment_unnamed_9.x = (-fragment_unnamed_9.x) + 1.0f;
				fragment_unnamed_9 = fragment_unnamed_9.xxxx * fragment_unnamed_127;
				fragment_output_0 = fragment_unnamed_9 * fragment_input_3.wwww;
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

			#endif // !defined(UNDERLAY_ON) && !defined(UNITY_UI_ALPHACLIP) && !defined(UNITY_UI_CLIP_RECT)


			#if defined(UNDERLAY_ON) && !defined(UNITY_UI_ALPHACLIP) && !defined(UNITY_UI_CLIP_RECT)

			float _VertexOffsetX;
			float _VertexOffsetY;
			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float3 _WorldSpaceCameraPos;
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			int _UIVertexColorAlwaysGammaSpace;
			float4 _ScreenParams;
			float4x4 glstate_matrix_projection; // hlslcc_mtx4x4glstate_matrix_projection
			float _ScaleX;
			float _ScaleY;
			float _GradientScale;
			float _Sharpness;
			float _PerspectiveFilter;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float _WeightNormal;
			float _WeightBold;
			float _FaceDilate;
			float _ScaleRatioA;
			float _OutlineWidth;
			float _OutlineSoftness;
			float4 _ClipRect;
			float _MaskSoftnessX;
			float _MaskSoftnessY;
			float _UIMaskSoftnessX;
			float _UIMaskSoftnessY;
			float4x4 _EnvMatrix; // hlslcc_mtx4x4_EnvMatrix
			float _UnderlaySoftness;
			float _UnderlayDilate;
			float _UnderlayOffsetX;
			float _UnderlayOffsetY;
			float _ScaleRatioC;
			float _TextureWidth;
			float _TextureHeight;
			float4 _UnderlayColor;
			float4 _FaceTex_ST;
			float4 _OutlineTex_ST;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 glstate_matrix_projection__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 _EnvMatrix__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_input_1;
			static float4 vertex_output_0;
			static float2 vertex_output_1;
			static float4 vertex_input_2;
			static float3 vertex_input_3;
			static float4 vertex_output_2;
			static float4 vertex_output_3;
			static float3 vertex_output_4;
			static float4 vertex_output_5;
			static float4 vertex_output_6;
			static float4 vertex_output_7;
			static float2 vertex_input_4;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float4 vertex_input_1 : COLOR0; // in_COLOR0
				float4 vertex_input_2 : TEXCOORD0; // in_TEXCOORD0
				float3 vertex_input_3 : NORMAL0; // in_NORMAL0
				float2 vertex_input_4 : TEXCOORD1; // in_TEXCOORD1
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float2 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : TEXCOORD2; // vs_TEXCOORD2
				float3 vertex_output_4 : TEXCOORD3; // vs_TEXCOORD3
				float4 vertex_output_5 : TEXCOORD4; // vs_TEXCOORD4
				float4 vertex_output_6 : COLOR1; // vs_COLOR1
				float4 vertex_output_7 : TEXCOORD5; // vs_TEXCOORD5
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_30;
			static float4 vertex_unnamed_59;
			static float4 vertex_unnamed_95;
			static bool3 vertex_unnamed_190;
			static float2 vertex_unnamed_274;
			static float vertex_unnamed_303;
			static float3 vertex_unnamed_317;
			static float vertex_unnamed_334;
			static float3 vertex_unnamed_403;
			static bool vertex_unnamed_421;
			static bool vertex_unnamed_435;
			static float vertex_unnamed_650;

			void vert_main()
			{
				float2 vertex_unnamed_21 = vertex_input_0.xy + float2(_VertexOffsetX, _VertexOffsetY);
				vertex_unnamed_9.x = vertex_unnamed_21.x;
				vertex_unnamed_9.y = vertex_unnamed_21.y;
				vertex_unnamed_30 = vertex_unnamed_9.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_30 = (unity_ObjectToWorld__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_30;
				vertex_unnamed_30 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_30;
				vertex_unnamed_59 = vertex_unnamed_30 + unity_ObjectToWorld__array[3];
				float4 vertex_unnamed_72 = vertex_unnamed_30;
				float3 vertex_unnamed_74 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_72.xyz;
				vertex_unnamed_30.x = vertex_unnamed_74.x;
				vertex_unnamed_30.y = vertex_unnamed_74.y;
				vertex_unnamed_30.z = vertex_unnamed_74.z;
				float4 vertex_unnamed_82 = vertex_unnamed_30;
				float3 vertex_unnamed_88 = (-vertex_unnamed_82.xyz) + _WorldSpaceCameraPos;
				vertex_unnamed_30.x = vertex_unnamed_88.x;
				vertex_unnamed_30.y = vertex_unnamed_88.y;
				vertex_unnamed_30.z = vertex_unnamed_88.z;
				vertex_unnamed_95 = vertex_unnamed_59.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_95 = (unity_MatrixVP__array[0] * vertex_unnamed_59.xxxx) + vertex_unnamed_95;
				vertex_unnamed_95 = (unity_MatrixVP__array[2] * vertex_unnamed_59.zzzz) + vertex_unnamed_95;
				vertex_unnamed_59 = (unity_MatrixVP__array[3] * vertex_unnamed_59.wwww) + vertex_unnamed_95;
				gl_Position = vertex_unnamed_59;
				float3 vertex_unnamed_138 = (vertex_input_1.xyz * 0.26588499546051025390625f.xxx) + 0.736584007740020751953125f.xxx;
				vertex_unnamed_59.x = vertex_unnamed_138.x;
				vertex_unnamed_59.y = vertex_unnamed_138.y;
				vertex_unnamed_59.z = vertex_unnamed_138.z;
				float4 vertex_unnamed_147 = vertex_unnamed_59;
				float3 vertex_unnamed_152 = (vertex_input_1.xyz * vertex_unnamed_147.xyz) + (-0.00980184040963649749755859375f).xxx;
				vertex_unnamed_59.x = vertex_unnamed_152.x;
				vertex_unnamed_59.y = vertex_unnamed_152.y;
				vertex_unnamed_59.z = vertex_unnamed_152.z;
				float4 vertex_unnamed_161 = vertex_unnamed_59;
				float3 vertex_unnamed_166 = (vertex_input_1.xyz * vertex_unnamed_161.xyz) + 0.0031969700939953327178955078125f.xxx;
				vertex_unnamed_59.x = vertex_unnamed_166.x;
				vertex_unnamed_59.y = vertex_unnamed_166.y;
				vertex_unnamed_59.z = vertex_unnamed_166.z;
				float3 vertex_unnamed_180 = (vertex_input_1.xyz * 0.084971003234386444091796875f.xxx) + (-0.0001630290062166750431060791015625f).xxx;
				vertex_unnamed_95.x = vertex_unnamed_180.x;
				vertex_unnamed_95.y = vertex_unnamed_180.y;
				vertex_unnamed_95.z = vertex_unnamed_180.z;
				vertex_unnamed_190 = bool4(vertex_input_1.xyzx.x < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).x, vertex_input_1.xyzx.y < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).y, vertex_input_1.xyzx.z < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).z, vertex_input_1.xyzx.w < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).w).xyz;
				float4 hlslcc_movcTemp = vertex_unnamed_59;
				float vertex_unnamed_206;
				if (vertex_unnamed_190.x)
				{
					vertex_unnamed_206 = vertex_unnamed_95.x;
				}
				else
				{
					vertex_unnamed_206 = vertex_unnamed_59.x;
				}
				hlslcc_movcTemp.x = vertex_unnamed_206;
				float vertex_unnamed_218;
				if (vertex_unnamed_190.y)
				{
					vertex_unnamed_218 = vertex_unnamed_95.y;
				}
				else
				{
					vertex_unnamed_218 = vertex_unnamed_59.y;
				}
				hlslcc_movcTemp.y = vertex_unnamed_218;
				float vertex_unnamed_230;
				if (vertex_unnamed_190.z)
				{
					vertex_unnamed_230 = vertex_unnamed_95.z;
				}
				else
				{
					vertex_unnamed_230 = vertex_unnamed_59.z;
				}
				hlslcc_movcTemp.z = vertex_unnamed_230;
				vertex_unnamed_59 = hlslcc_movcTemp;
				float3 vertex_unnamed_247;
				if (_UIVertexColorAlwaysGammaSpace != 0)
				{
					vertex_unnamed_247 = vertex_unnamed_59.xyz;
				}
				else
				{
					vertex_unnamed_247 = vertex_input_1.xyz;
				}
				vertex_output_0.x = vertex_unnamed_247.x;
				vertex_output_0.y = vertex_unnamed_247.y;
				vertex_output_0.z = vertex_unnamed_247.z;
				vertex_output_0.w = vertex_input_1.w;
				vertex_output_1 = vertex_input_2.xy;
				vertex_unnamed_274 = _ScreenParams.yy * glstate_matrix_projection__array[1].xy;
				vertex_unnamed_274 = (glstate_matrix_projection__array[0].xy * _ScreenParams.xx) + vertex_unnamed_274;
				vertex_unnamed_274 = abs(vertex_unnamed_274) * float2(_ScaleX, _ScaleY);
				vertex_unnamed_274 = vertex_unnamed_59.ww / vertex_unnamed_274;
				vertex_unnamed_303 = dot(vertex_unnamed_274, vertex_unnamed_274);
				vertex_unnamed_303 = rsqrt(vertex_unnamed_303);
				vertex_unnamed_59.x = abs(vertex_input_2.w) * _GradientScale;
				vertex_unnamed_317.x = _Sharpness + 1.0f;
				vertex_unnamed_59.x = vertex_unnamed_317.x * vertex_unnamed_59.x;
				vertex_unnamed_317.x = vertex_unnamed_303 * vertex_unnamed_59.x;
				vertex_unnamed_334 = (-_PerspectiveFilter) + 1.0f;
				vertex_unnamed_334 *= abs(vertex_unnamed_317.x);
				vertex_unnamed_303 = (vertex_unnamed_303 * vertex_unnamed_59.x) + (-vertex_unnamed_334);
				vertex_unnamed_95.x = dot(vertex_input_3, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_95.y = dot(vertex_input_3, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_95.z = dot(vertex_input_3, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_59.x = dot(vertex_unnamed_95.xyz, vertex_unnamed_95.xyz);
				vertex_unnamed_59.x = rsqrt(vertex_unnamed_59.x);
				float4 vertex_unnamed_384 = vertex_unnamed_95;
				float3 vertex_unnamed_386 = vertex_unnamed_59.xxx * vertex_unnamed_384.xyz;
				vertex_unnamed_95.x = vertex_unnamed_386.x;
				vertex_unnamed_95.y = vertex_unnamed_386.y;
				vertex_unnamed_95.z = vertex_unnamed_386.z;
				vertex_unnamed_59.x = dot(vertex_unnamed_30.xyz, vertex_unnamed_30.xyz);
				vertex_unnamed_59.x = rsqrt(vertex_unnamed_59.x);
				vertex_unnamed_403 = vertex_unnamed_30.xyz * vertex_unnamed_59.xxx;
				vertex_unnamed_59.x = dot(vertex_unnamed_95.xyz, vertex_unnamed_403);
				vertex_unnamed_303 = (abs(vertex_unnamed_59.x) * vertex_unnamed_303) + vertex_unnamed_334;
				vertex_unnamed_421 = glstate_matrix_projection__array[3].w == 0.0f;
				float vertex_unnamed_426;
				if (vertex_unnamed_421)
				{
					vertex_unnamed_426 = vertex_unnamed_303;
				}
				else
				{
					vertex_unnamed_426 = vertex_unnamed_317.x;
				}
				vertex_unnamed_317.x = vertex_unnamed_426;
				vertex_unnamed_435 = 0.0f >= vertex_input_2.w;
				vertex_unnamed_303 = float(vertex_unnamed_435);
				vertex_unnamed_59.x = (-_WeightNormal) + _WeightBold;
				vertex_unnamed_303 = (vertex_unnamed_303 * vertex_unnamed_59.x) + _WeightNormal;
				vertex_unnamed_303 = (vertex_unnamed_303 * 0.25f) + _FaceDilate;
				vertex_unnamed_303 *= _ScaleRatioA;
				vertex_unnamed_317.z = vertex_unnamed_303 * 0.5f;
				vertex_output_2.y = vertex_unnamed_317.xz.x;
				vertex_output_2.w = vertex_unnamed_317.xz.y;
				vertex_unnamed_59.x = 0.5f / vertex_unnamed_317.x;
				vertex_unnamed_334 = ((-_OutlineWidth) * _ScaleRatioA) + 1.0f;
				vertex_unnamed_334 = ((-_OutlineSoftness) * _ScaleRatioA) + vertex_unnamed_334;
				vertex_unnamed_334 = (vertex_unnamed_334 * 0.5f) + (-vertex_unnamed_59.x);
				vertex_output_2.x = ((-vertex_unnamed_303) * 0.5f) + vertex_unnamed_334;
				vertex_unnamed_303 = ((-vertex_unnamed_303) * 0.5f) + 0.5f;
				vertex_output_2.z = vertex_unnamed_59.x + vertex_unnamed_303;
				vertex_unnamed_95 = max(_ClipRect, (-20000000000.0f).xxxx);
				vertex_unnamed_95 = min(vertex_unnamed_95, 20000000000.0f.xxxx);
				float4 vertex_unnamed_522 = vertex_unnamed_9;
				float2 vertex_unnamed_530 = (vertex_unnamed_522.xy * 2.0f.xx) + (-vertex_unnamed_95.xy);
				vertex_unnamed_9.x = vertex_unnamed_530.x;
				vertex_unnamed_9.y = vertex_unnamed_530.y;
				float2 vertex_unnamed_541 = (-vertex_unnamed_95.zw) + vertex_unnamed_9.xy;
				vertex_output_3.x = vertex_unnamed_541.x;
				vertex_output_3.y = vertex_unnamed_541.y;
				float2 vertex_unnamed_556 = max(float2(_MaskSoftnessX, _MaskSoftnessY), float2(_UIMaskSoftnessX, _UIMaskSoftnessY));
				vertex_unnamed_9.x = vertex_unnamed_556.x;
				vertex_unnamed_9.y = vertex_unnamed_556.y;
				float4 vertex_unnamed_561 = vertex_unnamed_9;
				float2 vertex_unnamed_566 = (vertex_unnamed_561.xy * 0.25f.xx) + vertex_unnamed_274;
				vertex_unnamed_9.x = vertex_unnamed_566.x;
				vertex_unnamed_9.y = vertex_unnamed_566.y;
				float2 vertex_unnamed_573 = 0.25f.xx / vertex_unnamed_9.xy;
				vertex_output_3.z = vertex_unnamed_573.x;
				vertex_output_3.w = vertex_unnamed_573.y;
				float3 vertex_unnamed_584 = vertex_unnamed_30.yyy * _EnvMatrix__array[1].xyz;
				vertex_unnamed_9.x = vertex_unnamed_584.x;
				vertex_unnamed_9.y = vertex_unnamed_584.y;
				vertex_unnamed_9.z = vertex_unnamed_584.z;
				float4 vertex_unnamed_597 = vertex_unnamed_9;
				float3 vertex_unnamed_599 = (_EnvMatrix__array[0].xyz * vertex_unnamed_30.xxx) + vertex_unnamed_597.xyz;
				vertex_unnamed_9.x = vertex_unnamed_599.x;
				vertex_unnamed_9.y = vertex_unnamed_599.y;
				vertex_unnamed_9.z = vertex_unnamed_599.z;
				vertex_output_4 = (_EnvMatrix__array[2].xyz * vertex_unnamed_30.zzz) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = float4(_UnderlaySoftness, _UnderlayDilate, _UnderlayOffsetX, _UnderlayOffsetY) * _ScaleRatioC.xxxx;
				vertex_unnamed_9.x = (vertex_unnamed_9.x * vertex_unnamed_317.x) + 1.0f;
				vertex_unnamed_9.x = vertex_unnamed_317.x / vertex_unnamed_9.x;
				vertex_unnamed_30.x = (vertex_unnamed_303 * vertex_unnamed_9.x) + (-0.5f);
				vertex_unnamed_650 = vertex_unnamed_9.x * vertex_unnamed_9.y;
				vertex_unnamed_274 = (-vertex_unnamed_9.zw) * _GradientScale.xx;
				vertex_unnamed_274 /= float2(_TextureWidth, _TextureHeight);
				float2 vertex_unnamed_673 = vertex_unnamed_274 + vertex_input_2.xy;
				vertex_output_5.x = vertex_unnamed_673.x;
				vertex_output_5.y = vertex_unnamed_673.y;
				vertex_output_5.z = vertex_unnamed_9.x;
				vertex_output_5.w = ((-vertex_unnamed_650) * 0.5f) + vertex_unnamed_30.x;
				float3 vertex_unnamed_694 = _UnderlayColor.www * _UnderlayColor.xyz;
				vertex_output_6.x = vertex_unnamed_694.x;
				vertex_output_6.y = vertex_unnamed_694.y;
				vertex_output_6.z = vertex_unnamed_694.z;
				vertex_output_6.w = _UnderlayColor.w;
				float2 vertex_unnamed_714 = (vertex_input_4 * _FaceTex_ST.xy) + _FaceTex_ST.zw;
				vertex_output_7.x = vertex_unnamed_714.x;
				vertex_output_7.y = vertex_unnamed_714.y;
				float2 vertex_unnamed_726 = (vertex_input_4 * _OutlineTex_ST.xy) + _OutlineTex_ST.zw;
				vertex_output_7.z = vertex_unnamed_726.x;
				vertex_output_7.w = vertex_unnamed_726.y;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

				_EnvMatrix__array[0] = float4(_EnvMatrix[0][0], _EnvMatrix[1][0], _EnvMatrix[2][0], _EnvMatrix[3][0]);
				_EnvMatrix__array[1] = float4(_EnvMatrix[0][1], _EnvMatrix[1][1], _EnvMatrix[2][1], _EnvMatrix[3][1]);
				_EnvMatrix__array[2] = float4(_EnvMatrix[0][2], _EnvMatrix[1][2], _EnvMatrix[2][2], _EnvMatrix[3][2]);
				_EnvMatrix__array[3] = float4(_EnvMatrix[0][3], _EnvMatrix[1][3], _EnvMatrix[2][3], _EnvMatrix[3][3]);

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vertex_input_2 = stage_input.vertex_input_2;
				vertex_input_3 = stage_input.vertex_input_3;
				vertex_input_4 = stage_input.vertex_input_4;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				stage_output.vertex_output_2 = vertex_output_2;
				stage_output.vertex_output_3 = vertex_output_3;
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				stage_output.vertex_output_6 = vertex_output_6;
				stage_output.vertex_output_7 = vertex_output_7;
				return stage_output;
			}


			float _OutlineUVSpeedX;
			float _OutlineUVSpeedY;
			float4 _Time;
			float4 _OutlineColor;
			float4 _FaceColor;
			float _FaceUVSpeedX;
			float _FaceUVSpeedY;
			float _OutlineWidth;
			float _ScaleRatioA;
			float _OutlineSoftness;

			Texture2D<float4> _OutlineTex;
			SamplerState sampler_OutlineTex;
			Texture2D<float4> _FaceTex;
			SamplerState sampler_FaceTex;
			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float4 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_input_2;
			static float2 fragment_input_3;
			static float4 fragment_input_4;
			static float4 fragment_input_5;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : TEXCOORD5; // vs_TEXCOORD5
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float4 fragment_input_2 : TEXCOORD1; // vs_TEXCOORD1
				float2 fragment_input_3 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_4 : TEXCOORD4; // vs_TEXCOORD4
				float4 fragment_input_5 : COLOR1; // vs_COLOR1
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float4 fragment_unnamed_60;
			static float4 fragment_unnamed_74;
			static float fragment_unnamed_142;
			static float4 fragment_unnamed_154;
			static float fragment_unnamed_161;
			static float fragment_unnamed_168;
			static float fragment_unnamed_247;

			void frag_main()
			{
				float2 fragment_unnamed_26 = (float2(_OutlineUVSpeedX, _OutlineUVSpeedY) * _Time.yy) + fragment_input_0.zw;
				fragment_unnamed_9.x = fragment_unnamed_26.x;
				fragment_unnamed_9.y = fragment_unnamed_26.y;
				fragment_unnamed_9 = _OutlineTex.Sample(sampler_OutlineTex, fragment_unnamed_9.xy);
				fragment_unnamed_9 *= _OutlineColor;
				float4 fragment_unnamed_48 = fragment_unnamed_9;
				float4 fragment_unnamed_50 = fragment_unnamed_9;
				float3 fragment_unnamed_52 = fragment_unnamed_48.www * fragment_unnamed_50.xyz;
				fragment_unnamed_9.x = fragment_unnamed_52.x;
				fragment_unnamed_9.y = fragment_unnamed_52.y;
				fragment_unnamed_9.z = fragment_unnamed_52.z;
				float3 fragment_unnamed_67 = fragment_input_1.xyz * _FaceColor.xyz;
				fragment_unnamed_60.x = fragment_unnamed_67.x;
				fragment_unnamed_60.y = fragment_unnamed_67.y;
				fragment_unnamed_60.z = fragment_unnamed_67.z;
				float2 fragment_unnamed_85 = (float2(_FaceUVSpeedX, _FaceUVSpeedY) * _Time.yy) + fragment_input_0.xy;
				fragment_unnamed_74.x = fragment_unnamed_85.x;
				fragment_unnamed_74.y = fragment_unnamed_85.y;
				fragment_unnamed_74 = _FaceTex.Sample(sampler_FaceTex, fragment_unnamed_74.xy);
				float4 fragment_unnamed_95 = fragment_unnamed_60;
				float3 fragment_unnamed_99 = fragment_unnamed_95.xyz * fragment_unnamed_74.xyz;
				fragment_unnamed_60.x = fragment_unnamed_99.x;
				fragment_unnamed_60.y = fragment_unnamed_99.y;
				fragment_unnamed_60.z = fragment_unnamed_99.z;
				fragment_unnamed_74.w *= _FaceColor.w;
				float4 fragment_unnamed_115 = fragment_unnamed_74;
				float3 fragment_unnamed_117 = fragment_unnamed_60.xyz * fragment_unnamed_115.www;
				fragment_unnamed_74.x = fragment_unnamed_117.x;
				fragment_unnamed_74.y = fragment_unnamed_117.y;
				fragment_unnamed_74.z = fragment_unnamed_117.z;
				fragment_unnamed_9 += (-fragment_unnamed_74);
				fragment_unnamed_60.x = _OutlineWidth * _ScaleRatioA;
				fragment_unnamed_60.x *= fragment_input_2.y;
				fragment_unnamed_142 = min(fragment_unnamed_60.x, 1.0f);
				fragment_unnamed_60.x *= 0.5f;
				fragment_unnamed_142 = sqrt(fragment_unnamed_142);
				fragment_unnamed_154 = _MainTex.Sample(sampler_MainTex, fragment_input_3);
				fragment_unnamed_161 = (-fragment_unnamed_154.w) + fragment_input_2.z;
				fragment_unnamed_168 = (fragment_unnamed_161 * fragment_input_2.y) + fragment_unnamed_60.x;
				fragment_unnamed_168 = clamp(fragment_unnamed_168, 0.0f, 1.0f);
				fragment_unnamed_60.x = (fragment_unnamed_161 * fragment_input_2.y) + (-fragment_unnamed_60.x);
				fragment_unnamed_142 *= fragment_unnamed_168;
				fragment_unnamed_9 = (fragment_unnamed_142.xxxx * fragment_unnamed_9) + fragment_unnamed_74;
				fragment_unnamed_142 = _OutlineSoftness * _ScaleRatioA;
				fragment_unnamed_161 = fragment_unnamed_142 * fragment_input_2.y;
				fragment_unnamed_142 = (fragment_unnamed_142 * fragment_input_2.y) + 1.0f;
				fragment_unnamed_60.x = (fragment_unnamed_161 * 0.5f) + fragment_unnamed_60.x;
				fragment_unnamed_60.x /= fragment_unnamed_142;
				fragment_unnamed_60.x = clamp(fragment_unnamed_60.x, 0.0f, 1.0f);
				fragment_unnamed_60.x = (-fragment_unnamed_60.x) + 1.0f;
				fragment_unnamed_74 = fragment_unnamed_9 * fragment_unnamed_60.xxxx;
				fragment_unnamed_9.x = ((-fragment_unnamed_9.w) * fragment_unnamed_60.x) + 1.0f;
				fragment_unnamed_60 = _MainTex.Sample(sampler_MainTex, fragment_input_4.xy);
				fragment_unnamed_247 = (fragment_unnamed_60.w * fragment_input_4.z) + (-fragment_input_4.w);
				fragment_unnamed_247 = clamp(fragment_unnamed_247, 0.0f, 1.0f);
				fragment_unnamed_60 = fragment_unnamed_247.xxxx * fragment_input_5;
				fragment_unnamed_9 = (fragment_unnamed_60 * fragment_unnamed_9.xxxx) + fragment_unnamed_74;
				fragment_output_0 = fragment_unnamed_9 * fragment_input_1.wwww;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				fragment_input_0 = stage_input.fragment_input_0;
				fragment_input_1 = stage_input.fragment_input_1;
				fragment_input_2 = stage_input.fragment_input_2;
				fragment_input_3 = stage_input.fragment_input_3;
				fragment_input_4 = stage_input.fragment_input_4;
				fragment_input_5 = stage_input.fragment_input_5;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				return stage_output;
			}

			#endif // defined(UNDERLAY_ON) && !defined(UNITY_UI_ALPHACLIP) && !defined(UNITY_UI_CLIP_RECT)


			#if defined(UNITY_UI_ALPHACLIP) && !defined(UNDERLAY_ON) && !defined(UNITY_UI_CLIP_RECT)

			float _VertexOffsetX;
			float _VertexOffsetY;
			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float3 _WorldSpaceCameraPos;
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			int _UIVertexColorAlwaysGammaSpace;
			float4 _ScreenParams;
			float4x4 glstate_matrix_projection; // hlslcc_mtx4x4glstate_matrix_projection
			float _ScaleX;
			float _ScaleY;
			float _GradientScale;
			float _Sharpness;
			float _PerspectiveFilter;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float _WeightNormal;
			float _WeightBold;
			float _FaceDilate;
			float _ScaleRatioA;
			float _OutlineWidth;
			float _OutlineSoftness;
			float4 _ClipRect;
			float _MaskSoftnessX;
			float _MaskSoftnessY;
			float _UIMaskSoftnessX;
			float _UIMaskSoftnessY;
			float4x4 _EnvMatrix; // hlslcc_mtx4x4_EnvMatrix
			float4 _FaceTex_ST;
			float4 _OutlineTex_ST;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 glstate_matrix_projection__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 _EnvMatrix__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_input_1;
			static float4 vertex_output_0;
			static float2 vertex_output_1;
			static float4 vertex_input_2;
			static float3 vertex_input_3;
			static float4 vertex_output_2;
			static float4 vertex_output_3;
			static float3 vertex_output_4;
			static float4 vertex_output_5;
			static float2 vertex_input_4;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float4 vertex_input_1 : COLOR0; // in_COLOR0
				float4 vertex_input_2 : TEXCOORD0; // in_TEXCOORD0
				float3 vertex_input_3 : NORMAL0; // in_NORMAL0
				float2 vertex_input_4 : TEXCOORD1; // in_TEXCOORD1
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float2 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : TEXCOORD2; // vs_TEXCOORD2
				float3 vertex_output_4 : TEXCOORD3; // vs_TEXCOORD3
				float4 vertex_output_5 : TEXCOORD5; // vs_TEXCOORD5
				float4 gl_Position : SV_Position;
			};

			static float3 vertex_unnamed_9;
			static float4 vertex_unnamed_32;
			static float4 vertex_unnamed_61;
			static float4 vertex_unnamed_96;
			static bool3 vertex_unnamed_191;
			static float2 vertex_unnamed_275;
			static float vertex_unnamed_304;
			static float3 vertex_unnamed_317;
			static float vertex_unnamed_334;
			static float3 vertex_unnamed_403;
			static bool vertex_unnamed_421;
			static bool vertex_unnamed_435;

			void vert_main()
			{
				float2 vertex_unnamed_22 = vertex_input_0.xy + float2(_VertexOffsetX, _VertexOffsetY);
				vertex_unnamed_9.x = vertex_unnamed_22.x;
				vertex_unnamed_9.y = vertex_unnamed_22.y;
				vertex_unnamed_32 = vertex_unnamed_9.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_32 = (unity_ObjectToWorld__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_32;
				vertex_unnamed_32 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_32;
				vertex_unnamed_61 = vertex_unnamed_32 + unity_ObjectToWorld__array[3];
				float4 vertex_unnamed_73 = vertex_unnamed_32;
				float3 vertex_unnamed_75 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_73.xyz;
				vertex_unnamed_32.x = vertex_unnamed_75.x;
				vertex_unnamed_32.y = vertex_unnamed_75.y;
				vertex_unnamed_32.z = vertex_unnamed_75.z;
				float4 vertex_unnamed_83 = vertex_unnamed_32;
				float3 vertex_unnamed_89 = (-vertex_unnamed_83.xyz) + _WorldSpaceCameraPos;
				vertex_unnamed_32.x = vertex_unnamed_89.x;
				vertex_unnamed_32.y = vertex_unnamed_89.y;
				vertex_unnamed_32.z = vertex_unnamed_89.z;
				vertex_unnamed_96 = vertex_unnamed_61.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_96 = (unity_MatrixVP__array[0] * vertex_unnamed_61.xxxx) + vertex_unnamed_96;
				vertex_unnamed_96 = (unity_MatrixVP__array[2] * vertex_unnamed_61.zzzz) + vertex_unnamed_96;
				vertex_unnamed_61 = (unity_MatrixVP__array[3] * vertex_unnamed_61.wwww) + vertex_unnamed_96;
				gl_Position = vertex_unnamed_61;
				float3 vertex_unnamed_139 = (vertex_input_1.xyz * 0.26588499546051025390625f.xxx) + 0.736584007740020751953125f.xxx;
				vertex_unnamed_61.x = vertex_unnamed_139.x;
				vertex_unnamed_61.y = vertex_unnamed_139.y;
				vertex_unnamed_61.z = vertex_unnamed_139.z;
				float4 vertex_unnamed_148 = vertex_unnamed_61;
				float3 vertex_unnamed_153 = (vertex_input_1.xyz * vertex_unnamed_148.xyz) + (-0.00980184040963649749755859375f).xxx;
				vertex_unnamed_61.x = vertex_unnamed_153.x;
				vertex_unnamed_61.y = vertex_unnamed_153.y;
				vertex_unnamed_61.z = vertex_unnamed_153.z;
				float4 vertex_unnamed_162 = vertex_unnamed_61;
				float3 vertex_unnamed_167 = (vertex_input_1.xyz * vertex_unnamed_162.xyz) + 0.0031969700939953327178955078125f.xxx;
				vertex_unnamed_61.x = vertex_unnamed_167.x;
				vertex_unnamed_61.y = vertex_unnamed_167.y;
				vertex_unnamed_61.z = vertex_unnamed_167.z;
				float3 vertex_unnamed_181 = (vertex_input_1.xyz * 0.084971003234386444091796875f.xxx) + (-0.0001630290062166750431060791015625f).xxx;
				vertex_unnamed_96.x = vertex_unnamed_181.x;
				vertex_unnamed_96.y = vertex_unnamed_181.y;
				vertex_unnamed_96.z = vertex_unnamed_181.z;
				vertex_unnamed_191 = bool4(vertex_input_1.xyzx.x < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).x, vertex_input_1.xyzx.y < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).y, vertex_input_1.xyzx.z < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).z, vertex_input_1.xyzx.w < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).w).xyz;
				float4 hlslcc_movcTemp = vertex_unnamed_61;
				float vertex_unnamed_207;
				if (vertex_unnamed_191.x)
				{
					vertex_unnamed_207 = vertex_unnamed_96.x;
				}
				else
				{
					vertex_unnamed_207 = vertex_unnamed_61.x;
				}
				hlslcc_movcTemp.x = vertex_unnamed_207;
				float vertex_unnamed_219;
				if (vertex_unnamed_191.y)
				{
					vertex_unnamed_219 = vertex_unnamed_96.y;
				}
				else
				{
					vertex_unnamed_219 = vertex_unnamed_61.y;
				}
				hlslcc_movcTemp.y = vertex_unnamed_219;
				float vertex_unnamed_231;
				if (vertex_unnamed_191.z)
				{
					vertex_unnamed_231 = vertex_unnamed_96.z;
				}
				else
				{
					vertex_unnamed_231 = vertex_unnamed_61.z;
				}
				hlslcc_movcTemp.z = vertex_unnamed_231;
				vertex_unnamed_61 = hlslcc_movcTemp;
				float3 vertex_unnamed_248;
				if (_UIVertexColorAlwaysGammaSpace != 0)
				{
					vertex_unnamed_248 = vertex_unnamed_61.xyz;
				}
				else
				{
					vertex_unnamed_248 = vertex_input_1.xyz;
				}
				vertex_output_0.x = vertex_unnamed_248.x;
				vertex_output_0.y = vertex_unnamed_248.y;
				vertex_output_0.z = vertex_unnamed_248.z;
				vertex_output_0.w = vertex_input_1.w;
				vertex_output_1 = vertex_input_2.xy;
				vertex_unnamed_275 = _ScreenParams.yy * glstate_matrix_projection__array[1].xy;
				vertex_unnamed_275 = (glstate_matrix_projection__array[0].xy * _ScreenParams.xx) + vertex_unnamed_275;
				vertex_unnamed_275 = abs(vertex_unnamed_275) * float2(_ScaleX, _ScaleY);
				vertex_unnamed_275 = vertex_unnamed_61.ww / vertex_unnamed_275;
				vertex_unnamed_304 = dot(vertex_unnamed_275, vertex_unnamed_275);
				vertex_unnamed_304 = rsqrt(vertex_unnamed_304);
				vertex_unnamed_61.x = abs(vertex_input_2.w) * _GradientScale;
				vertex_unnamed_317.x = _Sharpness + 1.0f;
				vertex_unnamed_61.x = vertex_unnamed_317.x * vertex_unnamed_61.x;
				vertex_unnamed_317.x = vertex_unnamed_304 * vertex_unnamed_61.x;
				vertex_unnamed_334 = (-_PerspectiveFilter) + 1.0f;
				vertex_unnamed_334 *= abs(vertex_unnamed_317.x);
				vertex_unnamed_304 = (vertex_unnamed_304 * vertex_unnamed_61.x) + (-vertex_unnamed_334);
				vertex_unnamed_96.x = dot(vertex_input_3, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_96.y = dot(vertex_input_3, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_96.z = dot(vertex_input_3, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_61.x = dot(vertex_unnamed_96.xyz, vertex_unnamed_96.xyz);
				vertex_unnamed_61.x = rsqrt(vertex_unnamed_61.x);
				float4 vertex_unnamed_384 = vertex_unnamed_96;
				float3 vertex_unnamed_386 = vertex_unnamed_61.xxx * vertex_unnamed_384.xyz;
				vertex_unnamed_96.x = vertex_unnamed_386.x;
				vertex_unnamed_96.y = vertex_unnamed_386.y;
				vertex_unnamed_96.z = vertex_unnamed_386.z;
				vertex_unnamed_61.x = dot(vertex_unnamed_32.xyz, vertex_unnamed_32.xyz);
				vertex_unnamed_61.x = rsqrt(vertex_unnamed_61.x);
				vertex_unnamed_403 = vertex_unnamed_32.xyz * vertex_unnamed_61.xxx;
				vertex_unnamed_61.x = dot(vertex_unnamed_96.xyz, vertex_unnamed_403);
				vertex_unnamed_304 = (abs(vertex_unnamed_61.x) * vertex_unnamed_304) + vertex_unnamed_334;
				vertex_unnamed_421 = glstate_matrix_projection__array[3].w == 0.0f;
				float vertex_unnamed_426;
				if (vertex_unnamed_421)
				{
					vertex_unnamed_426 = vertex_unnamed_304;
				}
				else
				{
					vertex_unnamed_426 = vertex_unnamed_317.x;
				}
				vertex_unnamed_317.x = vertex_unnamed_426;
				vertex_unnamed_435 = 0.0f >= vertex_input_2.w;
				vertex_unnamed_304 = float(vertex_unnamed_435);
				vertex_unnamed_61.x = (-_WeightNormal) + _WeightBold;
				vertex_unnamed_304 = (vertex_unnamed_304 * vertex_unnamed_61.x) + _WeightNormal;
				vertex_unnamed_304 = (vertex_unnamed_304 * 0.25f) + _FaceDilate;
				vertex_unnamed_304 *= _ScaleRatioA;
				vertex_unnamed_317.z = vertex_unnamed_304 * 0.5f;
				vertex_output_2.y = vertex_unnamed_317.xz.x;
				vertex_output_2.w = vertex_unnamed_317.xz.y;
				vertex_unnamed_61.x = 0.5f / vertex_unnamed_317.x;
				vertex_unnamed_317.x = ((-_OutlineWidth) * _ScaleRatioA) + 1.0f;
				vertex_unnamed_317.x = ((-_OutlineSoftness) * _ScaleRatioA) + vertex_unnamed_317.x;
				vertex_unnamed_317.x = (vertex_unnamed_317.x * 0.5f) + (-vertex_unnamed_61.x);
				vertex_output_2.x = ((-vertex_unnamed_304) * 0.5f) + vertex_unnamed_317.x;
				vertex_unnamed_304 = ((-vertex_unnamed_304) * 0.5f) + 0.5f;
				vertex_output_2.z = vertex_unnamed_61.x + vertex_unnamed_304;
				vertex_unnamed_61 = max(_ClipRect, (-20000000000.0f).xxxx);
				vertex_unnamed_61 = min(vertex_unnamed_61, 20000000000.0f.xxxx);
				float3 vertex_unnamed_528 = vertex_unnamed_9;
				float2 vertex_unnamed_536 = (vertex_unnamed_528.xy * 2.0f.xx) + (-vertex_unnamed_61.xy);
				vertex_unnamed_9.x = vertex_unnamed_536.x;
				vertex_unnamed_9.y = vertex_unnamed_536.y;
				float2 vertex_unnamed_547 = (-vertex_unnamed_61.zw) + vertex_unnamed_9.xy;
				vertex_output_3.x = vertex_unnamed_547.x;
				vertex_output_3.y = vertex_unnamed_547.y;
				float2 vertex_unnamed_562 = max(float2(_MaskSoftnessX, _MaskSoftnessY), float2(_UIMaskSoftnessX, _UIMaskSoftnessY));
				vertex_unnamed_9.x = vertex_unnamed_562.x;
				vertex_unnamed_9.y = vertex_unnamed_562.y;
				float3 vertex_unnamed_567 = vertex_unnamed_9;
				float2 vertex_unnamed_572 = (vertex_unnamed_567.xy * 0.25f.xx) + vertex_unnamed_275;
				vertex_unnamed_9.x = vertex_unnamed_572.x;
				vertex_unnamed_9.y = vertex_unnamed_572.y;
				float2 vertex_unnamed_579 = 0.25f.xx / vertex_unnamed_9.xy;
				vertex_output_3.z = vertex_unnamed_579.x;
				vertex_output_3.w = vertex_unnamed_579.y;
				vertex_unnamed_9 = vertex_unnamed_32.yyy * _EnvMatrix__array[1].xyz;
				vertex_unnamed_9 = (_EnvMatrix__array[0].xyz * vertex_unnamed_32.xxx) + vertex_unnamed_9;
				vertex_output_4 = (_EnvMatrix__array[2].xyz * vertex_unnamed_32.zzz) + vertex_unnamed_9;
				float2 vertex_unnamed_619 = (vertex_input_4 * _FaceTex_ST.xy) + _FaceTex_ST.zw;
				vertex_output_5.x = vertex_unnamed_619.x;
				vertex_output_5.y = vertex_unnamed_619.y;
				float2 vertex_unnamed_631 = (vertex_input_4 * _OutlineTex_ST.xy) + _OutlineTex_ST.zw;
				vertex_output_5.z = vertex_unnamed_631.x;
				vertex_output_5.w = vertex_unnamed_631.y;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

				_EnvMatrix__array[0] = float4(_EnvMatrix[0][0], _EnvMatrix[1][0], _EnvMatrix[2][0], _EnvMatrix[3][0]);
				_EnvMatrix__array[1] = float4(_EnvMatrix[0][1], _EnvMatrix[1][1], _EnvMatrix[2][1], _EnvMatrix[3][1]);
				_EnvMatrix__array[2] = float4(_EnvMatrix[0][2], _EnvMatrix[1][2], _EnvMatrix[2][2], _EnvMatrix[3][2]);
				_EnvMatrix__array[3] = float4(_EnvMatrix[0][3], _EnvMatrix[1][3], _EnvMatrix[2][3], _EnvMatrix[3][3]);

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vertex_input_2 = stage_input.vertex_input_2;
				vertex_input_3 = stage_input.vertex_input_3;
				vertex_input_4 = stage_input.vertex_input_4;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				stage_output.vertex_output_2 = vertex_output_2;
				stage_output.vertex_output_3 = vertex_output_3;
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				return stage_output;
			}


			float _OutlineWidth;
			float _ScaleRatioA;
			float _OutlineUVSpeedX;
			float _OutlineUVSpeedY;
			float4 _Time;
			float4 _OutlineColor;
			float4 _FaceColor;
			float _FaceUVSpeedX;
			float _FaceUVSpeedY;
			float _OutlineSoftness;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;
			Texture2D<float4> _OutlineTex;
			SamplerState sampler_OutlineTex;
			Texture2D<float4> _FaceTex;
			SamplerState sampler_FaceTex;

			static float2 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_input_2;
			static float4 fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_2 : TEXCOORD5; // vs_TEXCOORD5
				float4 fragment_input_3 : COLOR0; // vs_COLOR0
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float fragment_unnamed_34;
			static bool fragment_unnamed_44;
			static float2 fragment_unnamed_75;
			static float fragment_unnamed_90;
			static float4 fragment_unnamed_127;
			static float3 fragment_unnamed_149;
			static float4 fragment_unnamed_168;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_9.x = fragment_unnamed_9.w + (-fragment_input_1.x);
				fragment_unnamed_34 = (-fragment_unnamed_9.w) + fragment_input_1.z;
				fragment_unnamed_44 = fragment_unnamed_9.x < 0.0f;
				if ((int(fragment_unnamed_44) * (-1)) != 0)
				{
					discard;
				}
				fragment_unnamed_9.x = _OutlineWidth * _ScaleRatioA;
				fragment_unnamed_9.x *= fragment_input_1.y;
				fragment_unnamed_75.x = min(fragment_unnamed_9.x, 1.0f);
				fragment_unnamed_9.x *= 0.5f;
				fragment_unnamed_75.x = sqrt(fragment_unnamed_75.x);
				fragment_unnamed_90 = (fragment_unnamed_34 * fragment_input_1.y) + fragment_unnamed_9.x;
				fragment_unnamed_90 = clamp(fragment_unnamed_90, 0.0f, 1.0f);
				fragment_unnamed_9.x = (fragment_unnamed_34 * fragment_input_1.y) + (-fragment_unnamed_9.x);
				fragment_unnamed_34 = fragment_unnamed_75.x * fragment_unnamed_90;
				fragment_unnamed_75 = (float2(_OutlineUVSpeedX, _OutlineUVSpeedY) * _Time.yy) + fragment_input_2.zw;
				fragment_unnamed_127 = _OutlineTex.Sample(sampler_OutlineTex, fragment_unnamed_75);
				fragment_unnamed_127 *= _OutlineColor;
				float4 fragment_unnamed_137 = fragment_unnamed_127;
				float4 fragment_unnamed_139 = fragment_unnamed_127;
				float3 fragment_unnamed_141 = fragment_unnamed_137.www * fragment_unnamed_139.xyz;
				fragment_unnamed_127.x = fragment_unnamed_141.x;
				fragment_unnamed_127.y = fragment_unnamed_141.y;
				fragment_unnamed_127.z = fragment_unnamed_141.z;
				fragment_unnamed_149 = fragment_input_3.xyz * _FaceColor.xyz;
				fragment_unnamed_75 = (float2(_FaceUVSpeedX, _FaceUVSpeedY) * _Time.yy) + fragment_input_2.xy;
				fragment_unnamed_168 = _FaceTex.Sample(sampler_FaceTex, fragment_unnamed_75);
				fragment_unnamed_149 *= fragment_unnamed_168.xyz;
				fragment_unnamed_168.w *= _FaceColor.w;
				float4 fragment_unnamed_184 = fragment_unnamed_168;
				float3 fragment_unnamed_186 = fragment_unnamed_149 * fragment_unnamed_184.www;
				fragment_unnamed_168.x = fragment_unnamed_186.x;
				fragment_unnamed_168.y = fragment_unnamed_186.y;
				fragment_unnamed_168.z = fragment_unnamed_186.z;
				fragment_unnamed_127 += (-fragment_unnamed_168);
				fragment_unnamed_127 = (fragment_unnamed_34.xxxx * fragment_unnamed_127) + fragment_unnamed_168;
				fragment_unnamed_34 = _OutlineSoftness * _ScaleRatioA;
				fragment_unnamed_75.x = fragment_unnamed_34 * fragment_input_1.y;
				fragment_unnamed_34 = (fragment_unnamed_34 * fragment_input_1.y) + 1.0f;
				fragment_unnamed_9.x = (fragment_unnamed_75.x * 0.5f) + fragment_unnamed_9.x;
				fragment_unnamed_9.x /= fragment_unnamed_34;
				fragment_unnamed_9.x = clamp(fragment_unnamed_9.x, 0.0f, 1.0f);
				fragment_unnamed_9.x = (-fragment_unnamed_9.x) + 1.0f;
				fragment_unnamed_34 = (fragment_unnamed_127.w * fragment_unnamed_9.x) + (-0.001000000047497451305389404296875f);
				fragment_unnamed_127 = fragment_unnamed_9.xxxx * fragment_unnamed_127;
				fragment_output_0 = fragment_unnamed_127 * fragment_input_3.wwww;
				fragment_unnamed_44 = fragment_unnamed_34 < 0.0f;
				if ((int(fragment_unnamed_44) * (-1)) != 0)
				{
					discard;
				}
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

			#endif // defined(UNITY_UI_ALPHACLIP) && !defined(UNDERLAY_ON) && !defined(UNITY_UI_CLIP_RECT)


			#if defined(UNDERLAY_ON) && defined(UNITY_UI_ALPHACLIP) && !defined(UNITY_UI_CLIP_RECT)

			float _VertexOffsetX;
			float _VertexOffsetY;
			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float3 _WorldSpaceCameraPos;
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			int _UIVertexColorAlwaysGammaSpace;
			float4 _ScreenParams;
			float4x4 glstate_matrix_projection; // hlslcc_mtx4x4glstate_matrix_projection
			float _ScaleX;
			float _ScaleY;
			float _GradientScale;
			float _Sharpness;
			float _PerspectiveFilter;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float _WeightNormal;
			float _WeightBold;
			float _FaceDilate;
			float _ScaleRatioA;
			float _OutlineWidth;
			float _OutlineSoftness;
			float4 _ClipRect;
			float _MaskSoftnessX;
			float _MaskSoftnessY;
			float _UIMaskSoftnessX;
			float _UIMaskSoftnessY;
			float4x4 _EnvMatrix; // hlslcc_mtx4x4_EnvMatrix
			float _UnderlaySoftness;
			float _UnderlayDilate;
			float _UnderlayOffsetX;
			float _UnderlayOffsetY;
			float _ScaleRatioC;
			float _TextureWidth;
			float _TextureHeight;
			float4 _UnderlayColor;
			float4 _FaceTex_ST;
			float4 _OutlineTex_ST;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 glstate_matrix_projection__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 _EnvMatrix__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_input_1;
			static float4 vertex_output_0;
			static float2 vertex_output_1;
			static float4 vertex_input_2;
			static float3 vertex_input_3;
			static float4 vertex_output_2;
			static float4 vertex_output_3;
			static float3 vertex_output_4;
			static float4 vertex_output_5;
			static float4 vertex_output_6;
			static float4 vertex_output_7;
			static float2 vertex_input_4;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float4 vertex_input_1 : COLOR0; // in_COLOR0
				float4 vertex_input_2 : TEXCOORD0; // in_TEXCOORD0
				float3 vertex_input_3 : NORMAL0; // in_NORMAL0
				float2 vertex_input_4 : TEXCOORD1; // in_TEXCOORD1
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float2 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : TEXCOORD2; // vs_TEXCOORD2
				float3 vertex_output_4 : TEXCOORD3; // vs_TEXCOORD3
				float4 vertex_output_5 : TEXCOORD4; // vs_TEXCOORD4
				float4 vertex_output_6 : COLOR1; // vs_COLOR1
				float4 vertex_output_7 : TEXCOORD5; // vs_TEXCOORD5
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_30;
			static float4 vertex_unnamed_59;
			static float4 vertex_unnamed_95;
			static bool3 vertex_unnamed_190;
			static float2 vertex_unnamed_274;
			static float vertex_unnamed_303;
			static float3 vertex_unnamed_317;
			static float vertex_unnamed_334;
			static float3 vertex_unnamed_403;
			static bool vertex_unnamed_421;
			static bool vertex_unnamed_435;
			static float vertex_unnamed_650;

			void vert_main()
			{
				float2 vertex_unnamed_21 = vertex_input_0.xy + float2(_VertexOffsetX, _VertexOffsetY);
				vertex_unnamed_9.x = vertex_unnamed_21.x;
				vertex_unnamed_9.y = vertex_unnamed_21.y;
				vertex_unnamed_30 = vertex_unnamed_9.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_30 = (unity_ObjectToWorld__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_30;
				vertex_unnamed_30 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_30;
				vertex_unnamed_59 = vertex_unnamed_30 + unity_ObjectToWorld__array[3];
				float4 vertex_unnamed_72 = vertex_unnamed_30;
				float3 vertex_unnamed_74 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_72.xyz;
				vertex_unnamed_30.x = vertex_unnamed_74.x;
				vertex_unnamed_30.y = vertex_unnamed_74.y;
				vertex_unnamed_30.z = vertex_unnamed_74.z;
				float4 vertex_unnamed_82 = vertex_unnamed_30;
				float3 vertex_unnamed_88 = (-vertex_unnamed_82.xyz) + _WorldSpaceCameraPos;
				vertex_unnamed_30.x = vertex_unnamed_88.x;
				vertex_unnamed_30.y = vertex_unnamed_88.y;
				vertex_unnamed_30.z = vertex_unnamed_88.z;
				vertex_unnamed_95 = vertex_unnamed_59.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_95 = (unity_MatrixVP__array[0] * vertex_unnamed_59.xxxx) + vertex_unnamed_95;
				vertex_unnamed_95 = (unity_MatrixVP__array[2] * vertex_unnamed_59.zzzz) + vertex_unnamed_95;
				vertex_unnamed_59 = (unity_MatrixVP__array[3] * vertex_unnamed_59.wwww) + vertex_unnamed_95;
				gl_Position = vertex_unnamed_59;
				float3 vertex_unnamed_138 = (vertex_input_1.xyz * 0.26588499546051025390625f.xxx) + 0.736584007740020751953125f.xxx;
				vertex_unnamed_59.x = vertex_unnamed_138.x;
				vertex_unnamed_59.y = vertex_unnamed_138.y;
				vertex_unnamed_59.z = vertex_unnamed_138.z;
				float4 vertex_unnamed_147 = vertex_unnamed_59;
				float3 vertex_unnamed_152 = (vertex_input_1.xyz * vertex_unnamed_147.xyz) + (-0.00980184040963649749755859375f).xxx;
				vertex_unnamed_59.x = vertex_unnamed_152.x;
				vertex_unnamed_59.y = vertex_unnamed_152.y;
				vertex_unnamed_59.z = vertex_unnamed_152.z;
				float4 vertex_unnamed_161 = vertex_unnamed_59;
				float3 vertex_unnamed_166 = (vertex_input_1.xyz * vertex_unnamed_161.xyz) + 0.0031969700939953327178955078125f.xxx;
				vertex_unnamed_59.x = vertex_unnamed_166.x;
				vertex_unnamed_59.y = vertex_unnamed_166.y;
				vertex_unnamed_59.z = vertex_unnamed_166.z;
				float3 vertex_unnamed_180 = (vertex_input_1.xyz * 0.084971003234386444091796875f.xxx) + (-0.0001630290062166750431060791015625f).xxx;
				vertex_unnamed_95.x = vertex_unnamed_180.x;
				vertex_unnamed_95.y = vertex_unnamed_180.y;
				vertex_unnamed_95.z = vertex_unnamed_180.z;
				vertex_unnamed_190 = bool4(vertex_input_1.xyzx.x < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).x, vertex_input_1.xyzx.y < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).y, vertex_input_1.xyzx.z < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).z, vertex_input_1.xyzx.w < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).w).xyz;
				float4 hlslcc_movcTemp = vertex_unnamed_59;
				float vertex_unnamed_206;
				if (vertex_unnamed_190.x)
				{
					vertex_unnamed_206 = vertex_unnamed_95.x;
				}
				else
				{
					vertex_unnamed_206 = vertex_unnamed_59.x;
				}
				hlslcc_movcTemp.x = vertex_unnamed_206;
				float vertex_unnamed_218;
				if (vertex_unnamed_190.y)
				{
					vertex_unnamed_218 = vertex_unnamed_95.y;
				}
				else
				{
					vertex_unnamed_218 = vertex_unnamed_59.y;
				}
				hlslcc_movcTemp.y = vertex_unnamed_218;
				float vertex_unnamed_230;
				if (vertex_unnamed_190.z)
				{
					vertex_unnamed_230 = vertex_unnamed_95.z;
				}
				else
				{
					vertex_unnamed_230 = vertex_unnamed_59.z;
				}
				hlslcc_movcTemp.z = vertex_unnamed_230;
				vertex_unnamed_59 = hlslcc_movcTemp;
				float3 vertex_unnamed_247;
				if (_UIVertexColorAlwaysGammaSpace != 0)
				{
					vertex_unnamed_247 = vertex_unnamed_59.xyz;
				}
				else
				{
					vertex_unnamed_247 = vertex_input_1.xyz;
				}
				vertex_output_0.x = vertex_unnamed_247.x;
				vertex_output_0.y = vertex_unnamed_247.y;
				vertex_output_0.z = vertex_unnamed_247.z;
				vertex_output_0.w = vertex_input_1.w;
				vertex_output_1 = vertex_input_2.xy;
				vertex_unnamed_274 = _ScreenParams.yy * glstate_matrix_projection__array[1].xy;
				vertex_unnamed_274 = (glstate_matrix_projection__array[0].xy * _ScreenParams.xx) + vertex_unnamed_274;
				vertex_unnamed_274 = abs(vertex_unnamed_274) * float2(_ScaleX, _ScaleY);
				vertex_unnamed_274 = vertex_unnamed_59.ww / vertex_unnamed_274;
				vertex_unnamed_303 = dot(vertex_unnamed_274, vertex_unnamed_274);
				vertex_unnamed_303 = rsqrt(vertex_unnamed_303);
				vertex_unnamed_59.x = abs(vertex_input_2.w) * _GradientScale;
				vertex_unnamed_317.x = _Sharpness + 1.0f;
				vertex_unnamed_59.x = vertex_unnamed_317.x * vertex_unnamed_59.x;
				vertex_unnamed_317.x = vertex_unnamed_303 * vertex_unnamed_59.x;
				vertex_unnamed_334 = (-_PerspectiveFilter) + 1.0f;
				vertex_unnamed_334 *= abs(vertex_unnamed_317.x);
				vertex_unnamed_303 = (vertex_unnamed_303 * vertex_unnamed_59.x) + (-vertex_unnamed_334);
				vertex_unnamed_95.x = dot(vertex_input_3, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_95.y = dot(vertex_input_3, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_95.z = dot(vertex_input_3, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_59.x = dot(vertex_unnamed_95.xyz, vertex_unnamed_95.xyz);
				vertex_unnamed_59.x = rsqrt(vertex_unnamed_59.x);
				float4 vertex_unnamed_384 = vertex_unnamed_95;
				float3 vertex_unnamed_386 = vertex_unnamed_59.xxx * vertex_unnamed_384.xyz;
				vertex_unnamed_95.x = vertex_unnamed_386.x;
				vertex_unnamed_95.y = vertex_unnamed_386.y;
				vertex_unnamed_95.z = vertex_unnamed_386.z;
				vertex_unnamed_59.x = dot(vertex_unnamed_30.xyz, vertex_unnamed_30.xyz);
				vertex_unnamed_59.x = rsqrt(vertex_unnamed_59.x);
				vertex_unnamed_403 = vertex_unnamed_30.xyz * vertex_unnamed_59.xxx;
				vertex_unnamed_59.x = dot(vertex_unnamed_95.xyz, vertex_unnamed_403);
				vertex_unnamed_303 = (abs(vertex_unnamed_59.x) * vertex_unnamed_303) + vertex_unnamed_334;
				vertex_unnamed_421 = glstate_matrix_projection__array[3].w == 0.0f;
				float vertex_unnamed_426;
				if (vertex_unnamed_421)
				{
					vertex_unnamed_426 = vertex_unnamed_303;
				}
				else
				{
					vertex_unnamed_426 = vertex_unnamed_317.x;
				}
				vertex_unnamed_317.x = vertex_unnamed_426;
				vertex_unnamed_435 = 0.0f >= vertex_input_2.w;
				vertex_unnamed_303 = float(vertex_unnamed_435);
				vertex_unnamed_59.x = (-_WeightNormal) + _WeightBold;
				vertex_unnamed_303 = (vertex_unnamed_303 * vertex_unnamed_59.x) + _WeightNormal;
				vertex_unnamed_303 = (vertex_unnamed_303 * 0.25f) + _FaceDilate;
				vertex_unnamed_303 *= _ScaleRatioA;
				vertex_unnamed_317.z = vertex_unnamed_303 * 0.5f;
				vertex_output_2.y = vertex_unnamed_317.xz.x;
				vertex_output_2.w = vertex_unnamed_317.xz.y;
				vertex_unnamed_59.x = 0.5f / vertex_unnamed_317.x;
				vertex_unnamed_334 = ((-_OutlineWidth) * _ScaleRatioA) + 1.0f;
				vertex_unnamed_334 = ((-_OutlineSoftness) * _ScaleRatioA) + vertex_unnamed_334;
				vertex_unnamed_334 = (vertex_unnamed_334 * 0.5f) + (-vertex_unnamed_59.x);
				vertex_output_2.x = ((-vertex_unnamed_303) * 0.5f) + vertex_unnamed_334;
				vertex_unnamed_303 = ((-vertex_unnamed_303) * 0.5f) + 0.5f;
				vertex_output_2.z = vertex_unnamed_59.x + vertex_unnamed_303;
				vertex_unnamed_95 = max(_ClipRect, (-20000000000.0f).xxxx);
				vertex_unnamed_95 = min(vertex_unnamed_95, 20000000000.0f.xxxx);
				float4 vertex_unnamed_522 = vertex_unnamed_9;
				float2 vertex_unnamed_530 = (vertex_unnamed_522.xy * 2.0f.xx) + (-vertex_unnamed_95.xy);
				vertex_unnamed_9.x = vertex_unnamed_530.x;
				vertex_unnamed_9.y = vertex_unnamed_530.y;
				float2 vertex_unnamed_541 = (-vertex_unnamed_95.zw) + vertex_unnamed_9.xy;
				vertex_output_3.x = vertex_unnamed_541.x;
				vertex_output_3.y = vertex_unnamed_541.y;
				float2 vertex_unnamed_556 = max(float2(_MaskSoftnessX, _MaskSoftnessY), float2(_UIMaskSoftnessX, _UIMaskSoftnessY));
				vertex_unnamed_9.x = vertex_unnamed_556.x;
				vertex_unnamed_9.y = vertex_unnamed_556.y;
				float4 vertex_unnamed_561 = vertex_unnamed_9;
				float2 vertex_unnamed_566 = (vertex_unnamed_561.xy * 0.25f.xx) + vertex_unnamed_274;
				vertex_unnamed_9.x = vertex_unnamed_566.x;
				vertex_unnamed_9.y = vertex_unnamed_566.y;
				float2 vertex_unnamed_573 = 0.25f.xx / vertex_unnamed_9.xy;
				vertex_output_3.z = vertex_unnamed_573.x;
				vertex_output_3.w = vertex_unnamed_573.y;
				float3 vertex_unnamed_584 = vertex_unnamed_30.yyy * _EnvMatrix__array[1].xyz;
				vertex_unnamed_9.x = vertex_unnamed_584.x;
				vertex_unnamed_9.y = vertex_unnamed_584.y;
				vertex_unnamed_9.z = vertex_unnamed_584.z;
				float4 vertex_unnamed_597 = vertex_unnamed_9;
				float3 vertex_unnamed_599 = (_EnvMatrix__array[0].xyz * vertex_unnamed_30.xxx) + vertex_unnamed_597.xyz;
				vertex_unnamed_9.x = vertex_unnamed_599.x;
				vertex_unnamed_9.y = vertex_unnamed_599.y;
				vertex_unnamed_9.z = vertex_unnamed_599.z;
				vertex_output_4 = (_EnvMatrix__array[2].xyz * vertex_unnamed_30.zzz) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = float4(_UnderlaySoftness, _UnderlayDilate, _UnderlayOffsetX, _UnderlayOffsetY) * _ScaleRatioC.xxxx;
				vertex_unnamed_9.x = (vertex_unnamed_9.x * vertex_unnamed_317.x) + 1.0f;
				vertex_unnamed_9.x = vertex_unnamed_317.x / vertex_unnamed_9.x;
				vertex_unnamed_30.x = (vertex_unnamed_303 * vertex_unnamed_9.x) + (-0.5f);
				vertex_unnamed_650 = vertex_unnamed_9.x * vertex_unnamed_9.y;
				vertex_unnamed_274 = (-vertex_unnamed_9.zw) * _GradientScale.xx;
				vertex_unnamed_274 /= float2(_TextureWidth, _TextureHeight);
				float2 vertex_unnamed_673 = vertex_unnamed_274 + vertex_input_2.xy;
				vertex_output_5.x = vertex_unnamed_673.x;
				vertex_output_5.y = vertex_unnamed_673.y;
				vertex_output_5.z = vertex_unnamed_9.x;
				vertex_output_5.w = ((-vertex_unnamed_650) * 0.5f) + vertex_unnamed_30.x;
				float3 vertex_unnamed_694 = _UnderlayColor.www * _UnderlayColor.xyz;
				vertex_output_6.x = vertex_unnamed_694.x;
				vertex_output_6.y = vertex_unnamed_694.y;
				vertex_output_6.z = vertex_unnamed_694.z;
				vertex_output_6.w = _UnderlayColor.w;
				float2 vertex_unnamed_714 = (vertex_input_4 * _FaceTex_ST.xy) + _FaceTex_ST.zw;
				vertex_output_7.x = vertex_unnamed_714.x;
				vertex_output_7.y = vertex_unnamed_714.y;
				float2 vertex_unnamed_726 = (vertex_input_4 * _OutlineTex_ST.xy) + _OutlineTex_ST.zw;
				vertex_output_7.z = vertex_unnamed_726.x;
				vertex_output_7.w = vertex_unnamed_726.y;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

				_EnvMatrix__array[0] = float4(_EnvMatrix[0][0], _EnvMatrix[1][0], _EnvMatrix[2][0], _EnvMatrix[3][0]);
				_EnvMatrix__array[1] = float4(_EnvMatrix[0][1], _EnvMatrix[1][1], _EnvMatrix[2][1], _EnvMatrix[3][1]);
				_EnvMatrix__array[2] = float4(_EnvMatrix[0][2], _EnvMatrix[1][2], _EnvMatrix[2][2], _EnvMatrix[3][2]);
				_EnvMatrix__array[3] = float4(_EnvMatrix[0][3], _EnvMatrix[1][3], _EnvMatrix[2][3], _EnvMatrix[3][3]);

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vertex_input_2 = stage_input.vertex_input_2;
				vertex_input_3 = stage_input.vertex_input_3;
				vertex_input_4 = stage_input.vertex_input_4;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				stage_output.vertex_output_2 = vertex_output_2;
				stage_output.vertex_output_3 = vertex_output_3;
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				stage_output.vertex_output_6 = vertex_output_6;
				stage_output.vertex_output_7 = vertex_output_7;
				return stage_output;
			}


			float _OutlineUVSpeedX;
			float _OutlineUVSpeedY;
			float4 _Time;
			float4 _OutlineColor;
			float4 _FaceColor;
			float _FaceUVSpeedX;
			float _FaceUVSpeedY;
			float _OutlineWidth;
			float _ScaleRatioA;
			float _OutlineSoftness;

			Texture2D<float4> _OutlineTex;
			SamplerState sampler_OutlineTex;
			Texture2D<float4> _FaceTex;
			SamplerState sampler_FaceTex;
			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float4 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_input_2;
			static float2 fragment_input_3;
			static float4 fragment_input_4;
			static float4 fragment_input_5;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : TEXCOORD5; // vs_TEXCOORD5
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float4 fragment_input_2 : TEXCOORD1; // vs_TEXCOORD1
				float2 fragment_input_3 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_4 : TEXCOORD4; // vs_TEXCOORD4
				float4 fragment_input_5 : COLOR1; // vs_COLOR1
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float4 fragment_unnamed_60;
			static float4 fragment_unnamed_74;
			static float fragment_unnamed_142;
			static float4 fragment_unnamed_154;
			static float fragment_unnamed_161;
			static float fragment_unnamed_168;
			static float fragment_unnamed_247;
			static bool fragment_unnamed_283;

			void frag_main()
			{
				float2 fragment_unnamed_26 = (float2(_OutlineUVSpeedX, _OutlineUVSpeedY) * _Time.yy) + fragment_input_0.zw;
				fragment_unnamed_9.x = fragment_unnamed_26.x;
				fragment_unnamed_9.y = fragment_unnamed_26.y;
				fragment_unnamed_9 = _OutlineTex.Sample(sampler_OutlineTex, fragment_unnamed_9.xy);
				fragment_unnamed_9 *= _OutlineColor;
				float4 fragment_unnamed_48 = fragment_unnamed_9;
				float4 fragment_unnamed_50 = fragment_unnamed_9;
				float3 fragment_unnamed_52 = fragment_unnamed_48.www * fragment_unnamed_50.xyz;
				fragment_unnamed_9.x = fragment_unnamed_52.x;
				fragment_unnamed_9.y = fragment_unnamed_52.y;
				fragment_unnamed_9.z = fragment_unnamed_52.z;
				float3 fragment_unnamed_67 = fragment_input_1.xyz * _FaceColor.xyz;
				fragment_unnamed_60.x = fragment_unnamed_67.x;
				fragment_unnamed_60.y = fragment_unnamed_67.y;
				fragment_unnamed_60.z = fragment_unnamed_67.z;
				float2 fragment_unnamed_85 = (float2(_FaceUVSpeedX, _FaceUVSpeedY) * _Time.yy) + fragment_input_0.xy;
				fragment_unnamed_74.x = fragment_unnamed_85.x;
				fragment_unnamed_74.y = fragment_unnamed_85.y;
				fragment_unnamed_74 = _FaceTex.Sample(sampler_FaceTex, fragment_unnamed_74.xy);
				float4 fragment_unnamed_95 = fragment_unnamed_60;
				float3 fragment_unnamed_99 = fragment_unnamed_95.xyz * fragment_unnamed_74.xyz;
				fragment_unnamed_60.x = fragment_unnamed_99.x;
				fragment_unnamed_60.y = fragment_unnamed_99.y;
				fragment_unnamed_60.z = fragment_unnamed_99.z;
				fragment_unnamed_74.w *= _FaceColor.w;
				float4 fragment_unnamed_115 = fragment_unnamed_74;
				float3 fragment_unnamed_117 = fragment_unnamed_60.xyz * fragment_unnamed_115.www;
				fragment_unnamed_74.x = fragment_unnamed_117.x;
				fragment_unnamed_74.y = fragment_unnamed_117.y;
				fragment_unnamed_74.z = fragment_unnamed_117.z;
				fragment_unnamed_9 += (-fragment_unnamed_74);
				fragment_unnamed_60.x = _OutlineWidth * _ScaleRatioA;
				fragment_unnamed_60.x *= fragment_input_2.y;
				fragment_unnamed_142 = min(fragment_unnamed_60.x, 1.0f);
				fragment_unnamed_60.x *= 0.5f;
				fragment_unnamed_142 = sqrt(fragment_unnamed_142);
				fragment_unnamed_154 = _MainTex.Sample(sampler_MainTex, fragment_input_3);
				fragment_unnamed_161 = (-fragment_unnamed_154.w) + fragment_input_2.z;
				fragment_unnamed_168 = (fragment_unnamed_161 * fragment_input_2.y) + fragment_unnamed_60.x;
				fragment_unnamed_168 = clamp(fragment_unnamed_168, 0.0f, 1.0f);
				fragment_unnamed_60.x = (fragment_unnamed_161 * fragment_input_2.y) + (-fragment_unnamed_60.x);
				fragment_unnamed_142 *= fragment_unnamed_168;
				fragment_unnamed_9 = (fragment_unnamed_142.xxxx * fragment_unnamed_9) + fragment_unnamed_74;
				fragment_unnamed_142 = _OutlineSoftness * _ScaleRatioA;
				fragment_unnamed_161 = fragment_unnamed_142 * fragment_input_2.y;
				fragment_unnamed_142 = (fragment_unnamed_142 * fragment_input_2.y) + 1.0f;
				fragment_unnamed_60.x = (fragment_unnamed_161 * 0.5f) + fragment_unnamed_60.x;
				fragment_unnamed_60.x /= fragment_unnamed_142;
				fragment_unnamed_60.x = clamp(fragment_unnamed_60.x, 0.0f, 1.0f);
				fragment_unnamed_60.x = (-fragment_unnamed_60.x) + 1.0f;
				fragment_unnamed_74 = fragment_unnamed_9 * fragment_unnamed_60.xxxx;
				fragment_unnamed_9.x = ((-fragment_unnamed_9.w) * fragment_unnamed_60.x) + 1.0f;
				fragment_unnamed_60 = _MainTex.Sample(sampler_MainTex, fragment_input_4.xy);
				fragment_unnamed_247 = (fragment_unnamed_60.w * fragment_input_4.z) + (-fragment_input_4.w);
				fragment_unnamed_247 = clamp(fragment_unnamed_247, 0.0f, 1.0f);
				fragment_unnamed_60 = fragment_unnamed_247.xxxx * fragment_input_5;
				fragment_unnamed_9 = (fragment_unnamed_60 * fragment_unnamed_9.xxxx) + fragment_unnamed_74;
				fragment_unnamed_60.x = fragment_unnamed_9.w + (-0.001000000047497451305389404296875f);
				fragment_output_0 = fragment_unnamed_9 * fragment_input_1.wwww;
				fragment_unnamed_283 = fragment_unnamed_60.x < 0.0f;
				if ((int(fragment_unnamed_283) * (-1)) != 0)
				{
					discard;
				}
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				fragment_input_0 = stage_input.fragment_input_0;
				fragment_input_1 = stage_input.fragment_input_1;
				fragment_input_2 = stage_input.fragment_input_2;
				fragment_input_3 = stage_input.fragment_input_3;
				fragment_input_4 = stage_input.fragment_input_4;
				fragment_input_5 = stage_input.fragment_input_5;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				return stage_output;
			}

			#endif // defined(UNDERLAY_ON) && defined(UNITY_UI_ALPHACLIP) && !defined(UNITY_UI_CLIP_RECT)


			#if defined(UNITY_UI_CLIP_RECT) && !defined(UNDERLAY_ON) && !defined(UNITY_UI_ALPHACLIP)

			float _VertexOffsetX;
			float _VertexOffsetY;
			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float3 _WorldSpaceCameraPos;
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			int _UIVertexColorAlwaysGammaSpace;
			float4 _ScreenParams;
			float4x4 glstate_matrix_projection; // hlslcc_mtx4x4glstate_matrix_projection
			float _ScaleX;
			float _ScaleY;
			float _GradientScale;
			float _Sharpness;
			float _PerspectiveFilter;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float _WeightNormal;
			float _WeightBold;
			float _FaceDilate;
			float _ScaleRatioA;
			float _OutlineWidth;
			float _OutlineSoftness;
			float4 _ClipRect;
			float _MaskSoftnessX;
			float _MaskSoftnessY;
			float _UIMaskSoftnessX;
			float _UIMaskSoftnessY;
			float4x4 _EnvMatrix; // hlslcc_mtx4x4_EnvMatrix
			float4 _FaceTex_ST;
			float4 _OutlineTex_ST;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 glstate_matrix_projection__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 _EnvMatrix__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_input_1;
			static float4 vertex_output_0;
			static float2 vertex_output_1;
			static float4 vertex_input_2;
			static float3 vertex_input_3;
			static float4 vertex_output_2;
			static float4 vertex_output_3;
			static float3 vertex_output_4;
			static float4 vertex_output_5;
			static float2 vertex_input_4;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float4 vertex_input_1 : COLOR0; // in_COLOR0
				float4 vertex_input_2 : TEXCOORD0; // in_TEXCOORD0
				float3 vertex_input_3 : NORMAL0; // in_NORMAL0
				float2 vertex_input_4 : TEXCOORD1; // in_TEXCOORD1
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float2 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : TEXCOORD2; // vs_TEXCOORD2
				float3 vertex_output_4 : TEXCOORD3; // vs_TEXCOORD3
				float4 vertex_output_5 : TEXCOORD5; // vs_TEXCOORD5
				float4 gl_Position : SV_Position;
			};

			static float3 vertex_unnamed_9;
			static float4 vertex_unnamed_32;
			static float4 vertex_unnamed_61;
			static float4 vertex_unnamed_96;
			static bool3 vertex_unnamed_191;
			static float2 vertex_unnamed_275;
			static float vertex_unnamed_304;
			static float3 vertex_unnamed_317;
			static float vertex_unnamed_334;
			static float3 vertex_unnamed_403;
			static bool vertex_unnamed_421;
			static bool vertex_unnamed_435;

			void vert_main()
			{
				float2 vertex_unnamed_22 = vertex_input_0.xy + float2(_VertexOffsetX, _VertexOffsetY);
				vertex_unnamed_9.x = vertex_unnamed_22.x;
				vertex_unnamed_9.y = vertex_unnamed_22.y;
				vertex_unnamed_32 = vertex_unnamed_9.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_32 = (unity_ObjectToWorld__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_32;
				vertex_unnamed_32 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_32;
				vertex_unnamed_61 = vertex_unnamed_32 + unity_ObjectToWorld__array[3];
				float4 vertex_unnamed_73 = vertex_unnamed_32;
				float3 vertex_unnamed_75 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_73.xyz;
				vertex_unnamed_32.x = vertex_unnamed_75.x;
				vertex_unnamed_32.y = vertex_unnamed_75.y;
				vertex_unnamed_32.z = vertex_unnamed_75.z;
				float4 vertex_unnamed_83 = vertex_unnamed_32;
				float3 vertex_unnamed_89 = (-vertex_unnamed_83.xyz) + _WorldSpaceCameraPos;
				vertex_unnamed_32.x = vertex_unnamed_89.x;
				vertex_unnamed_32.y = vertex_unnamed_89.y;
				vertex_unnamed_32.z = vertex_unnamed_89.z;
				vertex_unnamed_96 = vertex_unnamed_61.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_96 = (unity_MatrixVP__array[0] * vertex_unnamed_61.xxxx) + vertex_unnamed_96;
				vertex_unnamed_96 = (unity_MatrixVP__array[2] * vertex_unnamed_61.zzzz) + vertex_unnamed_96;
				vertex_unnamed_61 = (unity_MatrixVP__array[3] * vertex_unnamed_61.wwww) + vertex_unnamed_96;
				gl_Position = vertex_unnamed_61;
				float3 vertex_unnamed_139 = (vertex_input_1.xyz * 0.26588499546051025390625f.xxx) + 0.736584007740020751953125f.xxx;
				vertex_unnamed_61.x = vertex_unnamed_139.x;
				vertex_unnamed_61.y = vertex_unnamed_139.y;
				vertex_unnamed_61.z = vertex_unnamed_139.z;
				float4 vertex_unnamed_148 = vertex_unnamed_61;
				float3 vertex_unnamed_153 = (vertex_input_1.xyz * vertex_unnamed_148.xyz) + (-0.00980184040963649749755859375f).xxx;
				vertex_unnamed_61.x = vertex_unnamed_153.x;
				vertex_unnamed_61.y = vertex_unnamed_153.y;
				vertex_unnamed_61.z = vertex_unnamed_153.z;
				float4 vertex_unnamed_162 = vertex_unnamed_61;
				float3 vertex_unnamed_167 = (vertex_input_1.xyz * vertex_unnamed_162.xyz) + 0.0031969700939953327178955078125f.xxx;
				vertex_unnamed_61.x = vertex_unnamed_167.x;
				vertex_unnamed_61.y = vertex_unnamed_167.y;
				vertex_unnamed_61.z = vertex_unnamed_167.z;
				float3 vertex_unnamed_181 = (vertex_input_1.xyz * 0.084971003234386444091796875f.xxx) + (-0.0001630290062166750431060791015625f).xxx;
				vertex_unnamed_96.x = vertex_unnamed_181.x;
				vertex_unnamed_96.y = vertex_unnamed_181.y;
				vertex_unnamed_96.z = vertex_unnamed_181.z;
				vertex_unnamed_191 = bool4(vertex_input_1.xyzx.x < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).x, vertex_input_1.xyzx.y < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).y, vertex_input_1.xyzx.z < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).z, vertex_input_1.xyzx.w < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).w).xyz;
				float4 hlslcc_movcTemp = vertex_unnamed_61;
				float vertex_unnamed_207;
				if (vertex_unnamed_191.x)
				{
					vertex_unnamed_207 = vertex_unnamed_96.x;
				}
				else
				{
					vertex_unnamed_207 = vertex_unnamed_61.x;
				}
				hlslcc_movcTemp.x = vertex_unnamed_207;
				float vertex_unnamed_219;
				if (vertex_unnamed_191.y)
				{
					vertex_unnamed_219 = vertex_unnamed_96.y;
				}
				else
				{
					vertex_unnamed_219 = vertex_unnamed_61.y;
				}
				hlslcc_movcTemp.y = vertex_unnamed_219;
				float vertex_unnamed_231;
				if (vertex_unnamed_191.z)
				{
					vertex_unnamed_231 = vertex_unnamed_96.z;
				}
				else
				{
					vertex_unnamed_231 = vertex_unnamed_61.z;
				}
				hlslcc_movcTemp.z = vertex_unnamed_231;
				vertex_unnamed_61 = hlslcc_movcTemp;
				float3 vertex_unnamed_248;
				if (_UIVertexColorAlwaysGammaSpace != 0)
				{
					vertex_unnamed_248 = vertex_unnamed_61.xyz;
				}
				else
				{
					vertex_unnamed_248 = vertex_input_1.xyz;
				}
				vertex_output_0.x = vertex_unnamed_248.x;
				vertex_output_0.y = vertex_unnamed_248.y;
				vertex_output_0.z = vertex_unnamed_248.z;
				vertex_output_0.w = vertex_input_1.w;
				vertex_output_1 = vertex_input_2.xy;
				vertex_unnamed_275 = _ScreenParams.yy * glstate_matrix_projection__array[1].xy;
				vertex_unnamed_275 = (glstate_matrix_projection__array[0].xy * _ScreenParams.xx) + vertex_unnamed_275;
				vertex_unnamed_275 = abs(vertex_unnamed_275) * float2(_ScaleX, _ScaleY);
				vertex_unnamed_275 = vertex_unnamed_61.ww / vertex_unnamed_275;
				vertex_unnamed_304 = dot(vertex_unnamed_275, vertex_unnamed_275);
				vertex_unnamed_304 = rsqrt(vertex_unnamed_304);
				vertex_unnamed_61.x = abs(vertex_input_2.w) * _GradientScale;
				vertex_unnamed_317.x = _Sharpness + 1.0f;
				vertex_unnamed_61.x = vertex_unnamed_317.x * vertex_unnamed_61.x;
				vertex_unnamed_317.x = vertex_unnamed_304 * vertex_unnamed_61.x;
				vertex_unnamed_334 = (-_PerspectiveFilter) + 1.0f;
				vertex_unnamed_334 *= abs(vertex_unnamed_317.x);
				vertex_unnamed_304 = (vertex_unnamed_304 * vertex_unnamed_61.x) + (-vertex_unnamed_334);
				vertex_unnamed_96.x = dot(vertex_input_3, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_96.y = dot(vertex_input_3, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_96.z = dot(vertex_input_3, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_61.x = dot(vertex_unnamed_96.xyz, vertex_unnamed_96.xyz);
				vertex_unnamed_61.x = rsqrt(vertex_unnamed_61.x);
				float4 vertex_unnamed_384 = vertex_unnamed_96;
				float3 vertex_unnamed_386 = vertex_unnamed_61.xxx * vertex_unnamed_384.xyz;
				vertex_unnamed_96.x = vertex_unnamed_386.x;
				vertex_unnamed_96.y = vertex_unnamed_386.y;
				vertex_unnamed_96.z = vertex_unnamed_386.z;
				vertex_unnamed_61.x = dot(vertex_unnamed_32.xyz, vertex_unnamed_32.xyz);
				vertex_unnamed_61.x = rsqrt(vertex_unnamed_61.x);
				vertex_unnamed_403 = vertex_unnamed_32.xyz * vertex_unnamed_61.xxx;
				vertex_unnamed_61.x = dot(vertex_unnamed_96.xyz, vertex_unnamed_403);
				vertex_unnamed_304 = (abs(vertex_unnamed_61.x) * vertex_unnamed_304) + vertex_unnamed_334;
				vertex_unnamed_421 = glstate_matrix_projection__array[3].w == 0.0f;
				float vertex_unnamed_426;
				if (vertex_unnamed_421)
				{
					vertex_unnamed_426 = vertex_unnamed_304;
				}
				else
				{
					vertex_unnamed_426 = vertex_unnamed_317.x;
				}
				vertex_unnamed_317.x = vertex_unnamed_426;
				vertex_unnamed_435 = 0.0f >= vertex_input_2.w;
				vertex_unnamed_304 = float(vertex_unnamed_435);
				vertex_unnamed_61.x = (-_WeightNormal) + _WeightBold;
				vertex_unnamed_304 = (vertex_unnamed_304 * vertex_unnamed_61.x) + _WeightNormal;
				vertex_unnamed_304 = (vertex_unnamed_304 * 0.25f) + _FaceDilate;
				vertex_unnamed_304 *= _ScaleRatioA;
				vertex_unnamed_317.z = vertex_unnamed_304 * 0.5f;
				vertex_output_2.y = vertex_unnamed_317.xz.x;
				vertex_output_2.w = vertex_unnamed_317.xz.y;
				vertex_unnamed_61.x = 0.5f / vertex_unnamed_317.x;
				vertex_unnamed_317.x = ((-_OutlineWidth) * _ScaleRatioA) + 1.0f;
				vertex_unnamed_317.x = ((-_OutlineSoftness) * _ScaleRatioA) + vertex_unnamed_317.x;
				vertex_unnamed_317.x = (vertex_unnamed_317.x * 0.5f) + (-vertex_unnamed_61.x);
				vertex_output_2.x = ((-vertex_unnamed_304) * 0.5f) + vertex_unnamed_317.x;
				vertex_unnamed_304 = ((-vertex_unnamed_304) * 0.5f) + 0.5f;
				vertex_output_2.z = vertex_unnamed_61.x + vertex_unnamed_304;
				vertex_unnamed_61 = max(_ClipRect, (-20000000000.0f).xxxx);
				vertex_unnamed_61 = min(vertex_unnamed_61, 20000000000.0f.xxxx);
				float3 vertex_unnamed_528 = vertex_unnamed_9;
				float2 vertex_unnamed_536 = (vertex_unnamed_528.xy * 2.0f.xx) + (-vertex_unnamed_61.xy);
				vertex_unnamed_9.x = vertex_unnamed_536.x;
				vertex_unnamed_9.y = vertex_unnamed_536.y;
				float2 vertex_unnamed_547 = (-vertex_unnamed_61.zw) + vertex_unnamed_9.xy;
				vertex_output_3.x = vertex_unnamed_547.x;
				vertex_output_3.y = vertex_unnamed_547.y;
				float2 vertex_unnamed_562 = max(float2(_MaskSoftnessX, _MaskSoftnessY), float2(_UIMaskSoftnessX, _UIMaskSoftnessY));
				vertex_unnamed_9.x = vertex_unnamed_562.x;
				vertex_unnamed_9.y = vertex_unnamed_562.y;
				float3 vertex_unnamed_567 = vertex_unnamed_9;
				float2 vertex_unnamed_572 = (vertex_unnamed_567.xy * 0.25f.xx) + vertex_unnamed_275;
				vertex_unnamed_9.x = vertex_unnamed_572.x;
				vertex_unnamed_9.y = vertex_unnamed_572.y;
				float2 vertex_unnamed_579 = 0.25f.xx / vertex_unnamed_9.xy;
				vertex_output_3.z = vertex_unnamed_579.x;
				vertex_output_3.w = vertex_unnamed_579.y;
				vertex_unnamed_9 = vertex_unnamed_32.yyy * _EnvMatrix__array[1].xyz;
				vertex_unnamed_9 = (_EnvMatrix__array[0].xyz * vertex_unnamed_32.xxx) + vertex_unnamed_9;
				vertex_output_4 = (_EnvMatrix__array[2].xyz * vertex_unnamed_32.zzz) + vertex_unnamed_9;
				float2 vertex_unnamed_619 = (vertex_input_4 * _FaceTex_ST.xy) + _FaceTex_ST.zw;
				vertex_output_5.x = vertex_unnamed_619.x;
				vertex_output_5.y = vertex_unnamed_619.y;
				float2 vertex_unnamed_631 = (vertex_input_4 * _OutlineTex_ST.xy) + _OutlineTex_ST.zw;
				vertex_output_5.z = vertex_unnamed_631.x;
				vertex_output_5.w = vertex_unnamed_631.y;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

				_EnvMatrix__array[0] = float4(_EnvMatrix[0][0], _EnvMatrix[1][0], _EnvMatrix[2][0], _EnvMatrix[3][0]);
				_EnvMatrix__array[1] = float4(_EnvMatrix[0][1], _EnvMatrix[1][1], _EnvMatrix[2][1], _EnvMatrix[3][1]);
				_EnvMatrix__array[2] = float4(_EnvMatrix[0][2], _EnvMatrix[1][2], _EnvMatrix[2][2], _EnvMatrix[3][2]);
				_EnvMatrix__array[3] = float4(_EnvMatrix[0][3], _EnvMatrix[1][3], _EnvMatrix[2][3], _EnvMatrix[3][3]);

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vertex_input_2 = stage_input.vertex_input_2;
				vertex_input_3 = stage_input.vertex_input_3;
				vertex_input_4 = stage_input.vertex_input_4;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				stage_output.vertex_output_2 = vertex_output_2;
				stage_output.vertex_output_3 = vertex_output_3;
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				return stage_output;
			}


			float _OutlineWidth;
			float _ScaleRatioA;
			float _OutlineUVSpeedX;
			float _OutlineUVSpeedY;
			float4 _Time;
			float4 _OutlineColor;
			float4 _FaceColor;
			float _FaceUVSpeedX;
			float _FaceUVSpeedY;
			float _OutlineSoftness;
			float4 _ClipRect;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;
			Texture2D<float4> _OutlineTex;
			SamplerState sampler_OutlineTex;
			Texture2D<float4> _FaceTex;
			SamplerState sampler_FaceTex;

			static float2 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_input_2;
			static float4 fragment_input_3;
			static float4 fragment_input_4;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_2 : TEXCOORD5; // vs_TEXCOORD5
				float4 fragment_input_3 : COLOR0; // vs_COLOR0
				float4 fragment_input_4 : TEXCOORD2; // vs_TEXCOORD2
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float fragment_unnamed_34;
			static bool fragment_unnamed_44;
			static float2 fragment_unnamed_75;
			static float fragment_unnamed_90;
			static float4 fragment_unnamed_127;
			static float3 fragment_unnamed_149;
			static float4 fragment_unnamed_168;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_9.x = fragment_unnamed_9.w + (-fragment_input_1.x);
				fragment_unnamed_34 = (-fragment_unnamed_9.w) + fragment_input_1.z;
				fragment_unnamed_44 = fragment_unnamed_9.x < 0.0f;
				if ((int(fragment_unnamed_44) * (-1)) != 0)
				{
					discard;
				}
				fragment_unnamed_9.x = _OutlineWidth * _ScaleRatioA;
				fragment_unnamed_9.x *= fragment_input_1.y;
				fragment_unnamed_75.x = min(fragment_unnamed_9.x, 1.0f);
				fragment_unnamed_9.x *= 0.5f;
				fragment_unnamed_75.x = sqrt(fragment_unnamed_75.x);
				fragment_unnamed_90 = (fragment_unnamed_34 * fragment_input_1.y) + fragment_unnamed_9.x;
				fragment_unnamed_90 = clamp(fragment_unnamed_90, 0.0f, 1.0f);
				fragment_unnamed_9.x = (fragment_unnamed_34 * fragment_input_1.y) + (-fragment_unnamed_9.x);
				fragment_unnamed_34 = fragment_unnamed_75.x * fragment_unnamed_90;
				fragment_unnamed_75 = (float2(_OutlineUVSpeedX, _OutlineUVSpeedY) * _Time.yy) + fragment_input_2.zw;
				fragment_unnamed_127 = _OutlineTex.Sample(sampler_OutlineTex, fragment_unnamed_75);
				fragment_unnamed_127 *= _OutlineColor;
				float4 fragment_unnamed_137 = fragment_unnamed_127;
				float4 fragment_unnamed_139 = fragment_unnamed_127;
				float3 fragment_unnamed_141 = fragment_unnamed_137.www * fragment_unnamed_139.xyz;
				fragment_unnamed_127.x = fragment_unnamed_141.x;
				fragment_unnamed_127.y = fragment_unnamed_141.y;
				fragment_unnamed_127.z = fragment_unnamed_141.z;
				fragment_unnamed_149 = fragment_input_3.xyz * _FaceColor.xyz;
				fragment_unnamed_75 = (float2(_FaceUVSpeedX, _FaceUVSpeedY) * _Time.yy) + fragment_input_2.xy;
				fragment_unnamed_168 = _FaceTex.Sample(sampler_FaceTex, fragment_unnamed_75);
				fragment_unnamed_149 *= fragment_unnamed_168.xyz;
				fragment_unnamed_168.w *= _FaceColor.w;
				float4 fragment_unnamed_184 = fragment_unnamed_168;
				float3 fragment_unnamed_186 = fragment_unnamed_149 * fragment_unnamed_184.www;
				fragment_unnamed_168.x = fragment_unnamed_186.x;
				fragment_unnamed_168.y = fragment_unnamed_186.y;
				fragment_unnamed_168.z = fragment_unnamed_186.z;
				fragment_unnamed_127 += (-fragment_unnamed_168);
				fragment_unnamed_127 = (fragment_unnamed_34.xxxx * fragment_unnamed_127) + fragment_unnamed_168;
				fragment_unnamed_34 = _OutlineSoftness * _ScaleRatioA;
				fragment_unnamed_75.x = fragment_unnamed_34 * fragment_input_1.y;
				fragment_unnamed_34 = (fragment_unnamed_34 * fragment_input_1.y) + 1.0f;
				fragment_unnamed_9.x = (fragment_unnamed_75.x * 0.5f) + fragment_unnamed_9.x;
				fragment_unnamed_9.x /= fragment_unnamed_34;
				fragment_unnamed_9.x = clamp(fragment_unnamed_9.x, 0.0f, 1.0f);
				fragment_unnamed_9.x = (-fragment_unnamed_9.x) + 1.0f;
				fragment_unnamed_9 = fragment_unnamed_9.xxxx * fragment_unnamed_127;
				float2 fragment_unnamed_248 = (-_ClipRect.xy) + _ClipRect.zw;
				fragment_unnamed_127.x = fragment_unnamed_248.x;
				fragment_unnamed_127.y = fragment_unnamed_248.y;
				float4 fragment_unnamed_253 = fragment_unnamed_127;
				float2 fragment_unnamed_260 = fragment_unnamed_253.xy + (-abs(fragment_input_4.xy));
				fragment_unnamed_127.x = fragment_unnamed_260.x;
				fragment_unnamed_127.y = fragment_unnamed_260.y;
				float4 fragment_unnamed_265 = fragment_unnamed_127;
				float2 fragment_unnamed_269 = fragment_unnamed_265.xy * fragment_input_4.zw;
				fragment_unnamed_127.x = fragment_unnamed_269.x;
				fragment_unnamed_127.y = fragment_unnamed_269.y;
				float4 fragment_unnamed_274 = fragment_unnamed_127;
				float2 fragment_unnamed_278 = clamp(fragment_unnamed_274.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_127.x = fragment_unnamed_278.x;
				fragment_unnamed_127.y = fragment_unnamed_278.y;
				fragment_unnamed_127.x = fragment_unnamed_127.y * fragment_unnamed_127.x;
				fragment_unnamed_9 *= fragment_unnamed_127.xxxx;
				fragment_output_0 = fragment_unnamed_9 * fragment_input_3.wwww;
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

			#endif // defined(UNITY_UI_CLIP_RECT) && !defined(UNDERLAY_ON) && !defined(UNITY_UI_ALPHACLIP)


			#if defined(UNDERLAY_ON) && defined(UNITY_UI_CLIP_RECT) && !defined(UNITY_UI_ALPHACLIP)

			float _VertexOffsetX;
			float _VertexOffsetY;
			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float3 _WorldSpaceCameraPos;
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			int _UIVertexColorAlwaysGammaSpace;
			float4 _ScreenParams;
			float4x4 glstate_matrix_projection; // hlslcc_mtx4x4glstate_matrix_projection
			float _ScaleX;
			float _ScaleY;
			float _GradientScale;
			float _Sharpness;
			float _PerspectiveFilter;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float _WeightNormal;
			float _WeightBold;
			float _FaceDilate;
			float _ScaleRatioA;
			float _OutlineWidth;
			float _OutlineSoftness;
			float4 _ClipRect;
			float _MaskSoftnessX;
			float _MaskSoftnessY;
			float _UIMaskSoftnessX;
			float _UIMaskSoftnessY;
			float4x4 _EnvMatrix; // hlslcc_mtx4x4_EnvMatrix
			float _UnderlaySoftness;
			float _UnderlayDilate;
			float _UnderlayOffsetX;
			float _UnderlayOffsetY;
			float _ScaleRatioC;
			float _TextureWidth;
			float _TextureHeight;
			float4 _UnderlayColor;
			float4 _FaceTex_ST;
			float4 _OutlineTex_ST;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 glstate_matrix_projection__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 _EnvMatrix__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_input_1;
			static float4 vertex_output_0;
			static float2 vertex_output_1;
			static float4 vertex_input_2;
			static float3 vertex_input_3;
			static float4 vertex_output_2;
			static float4 vertex_output_3;
			static float3 vertex_output_4;
			static float4 vertex_output_5;
			static float4 vertex_output_6;
			static float4 vertex_output_7;
			static float2 vertex_input_4;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float4 vertex_input_1 : COLOR0; // in_COLOR0
				float4 vertex_input_2 : TEXCOORD0; // in_TEXCOORD0
				float3 vertex_input_3 : NORMAL0; // in_NORMAL0
				float2 vertex_input_4 : TEXCOORD1; // in_TEXCOORD1
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float2 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : TEXCOORD2; // vs_TEXCOORD2
				float3 vertex_output_4 : TEXCOORD3; // vs_TEXCOORD3
				float4 vertex_output_5 : TEXCOORD4; // vs_TEXCOORD4
				float4 vertex_output_6 : COLOR1; // vs_COLOR1
				float4 vertex_output_7 : TEXCOORD5; // vs_TEXCOORD5
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_30;
			static float4 vertex_unnamed_59;
			static float4 vertex_unnamed_95;
			static bool3 vertex_unnamed_190;
			static float2 vertex_unnamed_274;
			static float vertex_unnamed_303;
			static float3 vertex_unnamed_317;
			static float vertex_unnamed_334;
			static float3 vertex_unnamed_403;
			static bool vertex_unnamed_421;
			static bool vertex_unnamed_435;
			static float vertex_unnamed_650;

			void vert_main()
			{
				float2 vertex_unnamed_21 = vertex_input_0.xy + float2(_VertexOffsetX, _VertexOffsetY);
				vertex_unnamed_9.x = vertex_unnamed_21.x;
				vertex_unnamed_9.y = vertex_unnamed_21.y;
				vertex_unnamed_30 = vertex_unnamed_9.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_30 = (unity_ObjectToWorld__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_30;
				vertex_unnamed_30 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_30;
				vertex_unnamed_59 = vertex_unnamed_30 + unity_ObjectToWorld__array[3];
				float4 vertex_unnamed_72 = vertex_unnamed_30;
				float3 vertex_unnamed_74 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_72.xyz;
				vertex_unnamed_30.x = vertex_unnamed_74.x;
				vertex_unnamed_30.y = vertex_unnamed_74.y;
				vertex_unnamed_30.z = vertex_unnamed_74.z;
				float4 vertex_unnamed_82 = vertex_unnamed_30;
				float3 vertex_unnamed_88 = (-vertex_unnamed_82.xyz) + _WorldSpaceCameraPos;
				vertex_unnamed_30.x = vertex_unnamed_88.x;
				vertex_unnamed_30.y = vertex_unnamed_88.y;
				vertex_unnamed_30.z = vertex_unnamed_88.z;
				vertex_unnamed_95 = vertex_unnamed_59.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_95 = (unity_MatrixVP__array[0] * vertex_unnamed_59.xxxx) + vertex_unnamed_95;
				vertex_unnamed_95 = (unity_MatrixVP__array[2] * vertex_unnamed_59.zzzz) + vertex_unnamed_95;
				vertex_unnamed_59 = (unity_MatrixVP__array[3] * vertex_unnamed_59.wwww) + vertex_unnamed_95;
				gl_Position = vertex_unnamed_59;
				float3 vertex_unnamed_138 = (vertex_input_1.xyz * 0.26588499546051025390625f.xxx) + 0.736584007740020751953125f.xxx;
				vertex_unnamed_59.x = vertex_unnamed_138.x;
				vertex_unnamed_59.y = vertex_unnamed_138.y;
				vertex_unnamed_59.z = vertex_unnamed_138.z;
				float4 vertex_unnamed_147 = vertex_unnamed_59;
				float3 vertex_unnamed_152 = (vertex_input_1.xyz * vertex_unnamed_147.xyz) + (-0.00980184040963649749755859375f).xxx;
				vertex_unnamed_59.x = vertex_unnamed_152.x;
				vertex_unnamed_59.y = vertex_unnamed_152.y;
				vertex_unnamed_59.z = vertex_unnamed_152.z;
				float4 vertex_unnamed_161 = vertex_unnamed_59;
				float3 vertex_unnamed_166 = (vertex_input_1.xyz * vertex_unnamed_161.xyz) + 0.0031969700939953327178955078125f.xxx;
				vertex_unnamed_59.x = vertex_unnamed_166.x;
				vertex_unnamed_59.y = vertex_unnamed_166.y;
				vertex_unnamed_59.z = vertex_unnamed_166.z;
				float3 vertex_unnamed_180 = (vertex_input_1.xyz * 0.084971003234386444091796875f.xxx) + (-0.0001630290062166750431060791015625f).xxx;
				vertex_unnamed_95.x = vertex_unnamed_180.x;
				vertex_unnamed_95.y = vertex_unnamed_180.y;
				vertex_unnamed_95.z = vertex_unnamed_180.z;
				vertex_unnamed_190 = bool4(vertex_input_1.xyzx.x < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).x, vertex_input_1.xyzx.y < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).y, vertex_input_1.xyzx.z < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).z, vertex_input_1.xyzx.w < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).w).xyz;
				float4 hlslcc_movcTemp = vertex_unnamed_59;
				float vertex_unnamed_206;
				if (vertex_unnamed_190.x)
				{
					vertex_unnamed_206 = vertex_unnamed_95.x;
				}
				else
				{
					vertex_unnamed_206 = vertex_unnamed_59.x;
				}
				hlslcc_movcTemp.x = vertex_unnamed_206;
				float vertex_unnamed_218;
				if (vertex_unnamed_190.y)
				{
					vertex_unnamed_218 = vertex_unnamed_95.y;
				}
				else
				{
					vertex_unnamed_218 = vertex_unnamed_59.y;
				}
				hlslcc_movcTemp.y = vertex_unnamed_218;
				float vertex_unnamed_230;
				if (vertex_unnamed_190.z)
				{
					vertex_unnamed_230 = vertex_unnamed_95.z;
				}
				else
				{
					vertex_unnamed_230 = vertex_unnamed_59.z;
				}
				hlslcc_movcTemp.z = vertex_unnamed_230;
				vertex_unnamed_59 = hlslcc_movcTemp;
				float3 vertex_unnamed_247;
				if (_UIVertexColorAlwaysGammaSpace != 0)
				{
					vertex_unnamed_247 = vertex_unnamed_59.xyz;
				}
				else
				{
					vertex_unnamed_247 = vertex_input_1.xyz;
				}
				vertex_output_0.x = vertex_unnamed_247.x;
				vertex_output_0.y = vertex_unnamed_247.y;
				vertex_output_0.z = vertex_unnamed_247.z;
				vertex_output_0.w = vertex_input_1.w;
				vertex_output_1 = vertex_input_2.xy;
				vertex_unnamed_274 = _ScreenParams.yy * glstate_matrix_projection__array[1].xy;
				vertex_unnamed_274 = (glstate_matrix_projection__array[0].xy * _ScreenParams.xx) + vertex_unnamed_274;
				vertex_unnamed_274 = abs(vertex_unnamed_274) * float2(_ScaleX, _ScaleY);
				vertex_unnamed_274 = vertex_unnamed_59.ww / vertex_unnamed_274;
				vertex_unnamed_303 = dot(vertex_unnamed_274, vertex_unnamed_274);
				vertex_unnamed_303 = rsqrt(vertex_unnamed_303);
				vertex_unnamed_59.x = abs(vertex_input_2.w) * _GradientScale;
				vertex_unnamed_317.x = _Sharpness + 1.0f;
				vertex_unnamed_59.x = vertex_unnamed_317.x * vertex_unnamed_59.x;
				vertex_unnamed_317.x = vertex_unnamed_303 * vertex_unnamed_59.x;
				vertex_unnamed_334 = (-_PerspectiveFilter) + 1.0f;
				vertex_unnamed_334 *= abs(vertex_unnamed_317.x);
				vertex_unnamed_303 = (vertex_unnamed_303 * vertex_unnamed_59.x) + (-vertex_unnamed_334);
				vertex_unnamed_95.x = dot(vertex_input_3, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_95.y = dot(vertex_input_3, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_95.z = dot(vertex_input_3, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_59.x = dot(vertex_unnamed_95.xyz, vertex_unnamed_95.xyz);
				vertex_unnamed_59.x = rsqrt(vertex_unnamed_59.x);
				float4 vertex_unnamed_384 = vertex_unnamed_95;
				float3 vertex_unnamed_386 = vertex_unnamed_59.xxx * vertex_unnamed_384.xyz;
				vertex_unnamed_95.x = vertex_unnamed_386.x;
				vertex_unnamed_95.y = vertex_unnamed_386.y;
				vertex_unnamed_95.z = vertex_unnamed_386.z;
				vertex_unnamed_59.x = dot(vertex_unnamed_30.xyz, vertex_unnamed_30.xyz);
				vertex_unnamed_59.x = rsqrt(vertex_unnamed_59.x);
				vertex_unnamed_403 = vertex_unnamed_30.xyz * vertex_unnamed_59.xxx;
				vertex_unnamed_59.x = dot(vertex_unnamed_95.xyz, vertex_unnamed_403);
				vertex_unnamed_303 = (abs(vertex_unnamed_59.x) * vertex_unnamed_303) + vertex_unnamed_334;
				vertex_unnamed_421 = glstate_matrix_projection__array[3].w == 0.0f;
				float vertex_unnamed_426;
				if (vertex_unnamed_421)
				{
					vertex_unnamed_426 = vertex_unnamed_303;
				}
				else
				{
					vertex_unnamed_426 = vertex_unnamed_317.x;
				}
				vertex_unnamed_317.x = vertex_unnamed_426;
				vertex_unnamed_435 = 0.0f >= vertex_input_2.w;
				vertex_unnamed_303 = float(vertex_unnamed_435);
				vertex_unnamed_59.x = (-_WeightNormal) + _WeightBold;
				vertex_unnamed_303 = (vertex_unnamed_303 * vertex_unnamed_59.x) + _WeightNormal;
				vertex_unnamed_303 = (vertex_unnamed_303 * 0.25f) + _FaceDilate;
				vertex_unnamed_303 *= _ScaleRatioA;
				vertex_unnamed_317.z = vertex_unnamed_303 * 0.5f;
				vertex_output_2.y = vertex_unnamed_317.xz.x;
				vertex_output_2.w = vertex_unnamed_317.xz.y;
				vertex_unnamed_59.x = 0.5f / vertex_unnamed_317.x;
				vertex_unnamed_334 = ((-_OutlineWidth) * _ScaleRatioA) + 1.0f;
				vertex_unnamed_334 = ((-_OutlineSoftness) * _ScaleRatioA) + vertex_unnamed_334;
				vertex_unnamed_334 = (vertex_unnamed_334 * 0.5f) + (-vertex_unnamed_59.x);
				vertex_output_2.x = ((-vertex_unnamed_303) * 0.5f) + vertex_unnamed_334;
				vertex_unnamed_303 = ((-vertex_unnamed_303) * 0.5f) + 0.5f;
				vertex_output_2.z = vertex_unnamed_59.x + vertex_unnamed_303;
				vertex_unnamed_95 = max(_ClipRect, (-20000000000.0f).xxxx);
				vertex_unnamed_95 = min(vertex_unnamed_95, 20000000000.0f.xxxx);
				float4 vertex_unnamed_522 = vertex_unnamed_9;
				float2 vertex_unnamed_530 = (vertex_unnamed_522.xy * 2.0f.xx) + (-vertex_unnamed_95.xy);
				vertex_unnamed_9.x = vertex_unnamed_530.x;
				vertex_unnamed_9.y = vertex_unnamed_530.y;
				float2 vertex_unnamed_541 = (-vertex_unnamed_95.zw) + vertex_unnamed_9.xy;
				vertex_output_3.x = vertex_unnamed_541.x;
				vertex_output_3.y = vertex_unnamed_541.y;
				float2 vertex_unnamed_556 = max(float2(_MaskSoftnessX, _MaskSoftnessY), float2(_UIMaskSoftnessX, _UIMaskSoftnessY));
				vertex_unnamed_9.x = vertex_unnamed_556.x;
				vertex_unnamed_9.y = vertex_unnamed_556.y;
				float4 vertex_unnamed_561 = vertex_unnamed_9;
				float2 vertex_unnamed_566 = (vertex_unnamed_561.xy * 0.25f.xx) + vertex_unnamed_274;
				vertex_unnamed_9.x = vertex_unnamed_566.x;
				vertex_unnamed_9.y = vertex_unnamed_566.y;
				float2 vertex_unnamed_573 = 0.25f.xx / vertex_unnamed_9.xy;
				vertex_output_3.z = vertex_unnamed_573.x;
				vertex_output_3.w = vertex_unnamed_573.y;
				float3 vertex_unnamed_584 = vertex_unnamed_30.yyy * _EnvMatrix__array[1].xyz;
				vertex_unnamed_9.x = vertex_unnamed_584.x;
				vertex_unnamed_9.y = vertex_unnamed_584.y;
				vertex_unnamed_9.z = vertex_unnamed_584.z;
				float4 vertex_unnamed_597 = vertex_unnamed_9;
				float3 vertex_unnamed_599 = (_EnvMatrix__array[0].xyz * vertex_unnamed_30.xxx) + vertex_unnamed_597.xyz;
				vertex_unnamed_9.x = vertex_unnamed_599.x;
				vertex_unnamed_9.y = vertex_unnamed_599.y;
				vertex_unnamed_9.z = vertex_unnamed_599.z;
				vertex_output_4 = (_EnvMatrix__array[2].xyz * vertex_unnamed_30.zzz) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = float4(_UnderlaySoftness, _UnderlayDilate, _UnderlayOffsetX, _UnderlayOffsetY) * _ScaleRatioC.xxxx;
				vertex_unnamed_9.x = (vertex_unnamed_9.x * vertex_unnamed_317.x) + 1.0f;
				vertex_unnamed_9.x = vertex_unnamed_317.x / vertex_unnamed_9.x;
				vertex_unnamed_30.x = (vertex_unnamed_303 * vertex_unnamed_9.x) + (-0.5f);
				vertex_unnamed_650 = vertex_unnamed_9.x * vertex_unnamed_9.y;
				vertex_unnamed_274 = (-vertex_unnamed_9.zw) * _GradientScale.xx;
				vertex_unnamed_274 /= float2(_TextureWidth, _TextureHeight);
				float2 vertex_unnamed_673 = vertex_unnamed_274 + vertex_input_2.xy;
				vertex_output_5.x = vertex_unnamed_673.x;
				vertex_output_5.y = vertex_unnamed_673.y;
				vertex_output_5.z = vertex_unnamed_9.x;
				vertex_output_5.w = ((-vertex_unnamed_650) * 0.5f) + vertex_unnamed_30.x;
				float3 vertex_unnamed_694 = _UnderlayColor.www * _UnderlayColor.xyz;
				vertex_output_6.x = vertex_unnamed_694.x;
				vertex_output_6.y = vertex_unnamed_694.y;
				vertex_output_6.z = vertex_unnamed_694.z;
				vertex_output_6.w = _UnderlayColor.w;
				float2 vertex_unnamed_714 = (vertex_input_4 * _FaceTex_ST.xy) + _FaceTex_ST.zw;
				vertex_output_7.x = vertex_unnamed_714.x;
				vertex_output_7.y = vertex_unnamed_714.y;
				float2 vertex_unnamed_726 = (vertex_input_4 * _OutlineTex_ST.xy) + _OutlineTex_ST.zw;
				vertex_output_7.z = vertex_unnamed_726.x;
				vertex_output_7.w = vertex_unnamed_726.y;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

				_EnvMatrix__array[0] = float4(_EnvMatrix[0][0], _EnvMatrix[1][0], _EnvMatrix[2][0], _EnvMatrix[3][0]);
				_EnvMatrix__array[1] = float4(_EnvMatrix[0][1], _EnvMatrix[1][1], _EnvMatrix[2][1], _EnvMatrix[3][1]);
				_EnvMatrix__array[2] = float4(_EnvMatrix[0][2], _EnvMatrix[1][2], _EnvMatrix[2][2], _EnvMatrix[3][2]);
				_EnvMatrix__array[3] = float4(_EnvMatrix[0][3], _EnvMatrix[1][3], _EnvMatrix[2][3], _EnvMatrix[3][3]);

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vertex_input_2 = stage_input.vertex_input_2;
				vertex_input_3 = stage_input.vertex_input_3;
				vertex_input_4 = stage_input.vertex_input_4;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				stage_output.vertex_output_2 = vertex_output_2;
				stage_output.vertex_output_3 = vertex_output_3;
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				stage_output.vertex_output_6 = vertex_output_6;
				stage_output.vertex_output_7 = vertex_output_7;
				return stage_output;
			}


			float _OutlineUVSpeedX;
			float _OutlineUVSpeedY;
			float4 _Time;
			float4 _OutlineColor;
			float4 _FaceColor;
			float _FaceUVSpeedX;
			float _FaceUVSpeedY;
			float _OutlineWidth;
			float _ScaleRatioA;
			float _OutlineSoftness;
			float4 _ClipRect;

			Texture2D<float4> _OutlineTex;
			SamplerState sampler_OutlineTex;
			Texture2D<float4> _FaceTex;
			SamplerState sampler_FaceTex;
			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float4 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_input_2;
			static float2 fragment_input_3;
			static float4 fragment_input_4;
			static float4 fragment_input_5;
			static float4 fragment_input_6;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : TEXCOORD5; // vs_TEXCOORD5
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float4 fragment_input_2 : TEXCOORD1; // vs_TEXCOORD1
				float2 fragment_input_3 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_4 : TEXCOORD4; // vs_TEXCOORD4
				float4 fragment_input_5 : COLOR1; // vs_COLOR1
				float4 fragment_input_6 : TEXCOORD2; // vs_TEXCOORD2
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float4 fragment_unnamed_60;
			static float4 fragment_unnamed_74;
			static float fragment_unnamed_142;
			static float4 fragment_unnamed_154;
			static float fragment_unnamed_161;
			static float fragment_unnamed_168;
			static float fragment_unnamed_247;

			void frag_main()
			{
				float2 fragment_unnamed_26 = (float2(_OutlineUVSpeedX, _OutlineUVSpeedY) * _Time.yy) + fragment_input_0.zw;
				fragment_unnamed_9.x = fragment_unnamed_26.x;
				fragment_unnamed_9.y = fragment_unnamed_26.y;
				fragment_unnamed_9 = _OutlineTex.Sample(sampler_OutlineTex, fragment_unnamed_9.xy);
				fragment_unnamed_9 *= _OutlineColor;
				float4 fragment_unnamed_48 = fragment_unnamed_9;
				float4 fragment_unnamed_50 = fragment_unnamed_9;
				float3 fragment_unnamed_52 = fragment_unnamed_48.www * fragment_unnamed_50.xyz;
				fragment_unnamed_9.x = fragment_unnamed_52.x;
				fragment_unnamed_9.y = fragment_unnamed_52.y;
				fragment_unnamed_9.z = fragment_unnamed_52.z;
				float3 fragment_unnamed_67 = fragment_input_1.xyz * _FaceColor.xyz;
				fragment_unnamed_60.x = fragment_unnamed_67.x;
				fragment_unnamed_60.y = fragment_unnamed_67.y;
				fragment_unnamed_60.z = fragment_unnamed_67.z;
				float2 fragment_unnamed_85 = (float2(_FaceUVSpeedX, _FaceUVSpeedY) * _Time.yy) + fragment_input_0.xy;
				fragment_unnamed_74.x = fragment_unnamed_85.x;
				fragment_unnamed_74.y = fragment_unnamed_85.y;
				fragment_unnamed_74 = _FaceTex.Sample(sampler_FaceTex, fragment_unnamed_74.xy);
				float4 fragment_unnamed_95 = fragment_unnamed_60;
				float3 fragment_unnamed_99 = fragment_unnamed_95.xyz * fragment_unnamed_74.xyz;
				fragment_unnamed_60.x = fragment_unnamed_99.x;
				fragment_unnamed_60.y = fragment_unnamed_99.y;
				fragment_unnamed_60.z = fragment_unnamed_99.z;
				fragment_unnamed_74.w *= _FaceColor.w;
				float4 fragment_unnamed_115 = fragment_unnamed_74;
				float3 fragment_unnamed_117 = fragment_unnamed_60.xyz * fragment_unnamed_115.www;
				fragment_unnamed_74.x = fragment_unnamed_117.x;
				fragment_unnamed_74.y = fragment_unnamed_117.y;
				fragment_unnamed_74.z = fragment_unnamed_117.z;
				fragment_unnamed_9 += (-fragment_unnamed_74);
				fragment_unnamed_60.x = _OutlineWidth * _ScaleRatioA;
				fragment_unnamed_60.x *= fragment_input_2.y;
				fragment_unnamed_142 = min(fragment_unnamed_60.x, 1.0f);
				fragment_unnamed_60.x *= 0.5f;
				fragment_unnamed_142 = sqrt(fragment_unnamed_142);
				fragment_unnamed_154 = _MainTex.Sample(sampler_MainTex, fragment_input_3);
				fragment_unnamed_161 = (-fragment_unnamed_154.w) + fragment_input_2.z;
				fragment_unnamed_168 = (fragment_unnamed_161 * fragment_input_2.y) + fragment_unnamed_60.x;
				fragment_unnamed_168 = clamp(fragment_unnamed_168, 0.0f, 1.0f);
				fragment_unnamed_60.x = (fragment_unnamed_161 * fragment_input_2.y) + (-fragment_unnamed_60.x);
				fragment_unnamed_142 *= fragment_unnamed_168;
				fragment_unnamed_9 = (fragment_unnamed_142.xxxx * fragment_unnamed_9) + fragment_unnamed_74;
				fragment_unnamed_142 = _OutlineSoftness * _ScaleRatioA;
				fragment_unnamed_161 = fragment_unnamed_142 * fragment_input_2.y;
				fragment_unnamed_142 = (fragment_unnamed_142 * fragment_input_2.y) + 1.0f;
				fragment_unnamed_60.x = (fragment_unnamed_161 * 0.5f) + fragment_unnamed_60.x;
				fragment_unnamed_60.x /= fragment_unnamed_142;
				fragment_unnamed_60.x = clamp(fragment_unnamed_60.x, 0.0f, 1.0f);
				fragment_unnamed_60.x = (-fragment_unnamed_60.x) + 1.0f;
				fragment_unnamed_74 = fragment_unnamed_9 * fragment_unnamed_60.xxxx;
				fragment_unnamed_9.x = ((-fragment_unnamed_9.w) * fragment_unnamed_60.x) + 1.0f;
				fragment_unnamed_60 = _MainTex.Sample(sampler_MainTex, fragment_input_4.xy);
				fragment_unnamed_247 = (fragment_unnamed_60.w * fragment_input_4.z) + (-fragment_input_4.w);
				fragment_unnamed_247 = clamp(fragment_unnamed_247, 0.0f, 1.0f);
				fragment_unnamed_60 = fragment_unnamed_247.xxxx * fragment_input_5;
				fragment_unnamed_9 = (fragment_unnamed_60 * fragment_unnamed_9.xxxx) + fragment_unnamed_74;
				float2 fragment_unnamed_276 = (-_ClipRect.xy) + _ClipRect.zw;
				fragment_unnamed_60.x = fragment_unnamed_276.x;
				fragment_unnamed_60.y = fragment_unnamed_276.y;
				float4 fragment_unnamed_281 = fragment_unnamed_60;
				float2 fragment_unnamed_288 = fragment_unnamed_281.xy + (-abs(fragment_input_6.xy));
				fragment_unnamed_60.x = fragment_unnamed_288.x;
				fragment_unnamed_60.y = fragment_unnamed_288.y;
				float4 fragment_unnamed_293 = fragment_unnamed_60;
				float2 fragment_unnamed_297 = fragment_unnamed_293.xy * fragment_input_6.zw;
				fragment_unnamed_60.x = fragment_unnamed_297.x;
				fragment_unnamed_60.y = fragment_unnamed_297.y;
				float4 fragment_unnamed_302 = fragment_unnamed_60;
				float2 fragment_unnamed_306 = clamp(fragment_unnamed_302.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_60.x = fragment_unnamed_306.x;
				fragment_unnamed_60.y = fragment_unnamed_306.y;
				fragment_unnamed_60.x = fragment_unnamed_60.y * fragment_unnamed_60.x;
				fragment_unnamed_9 *= fragment_unnamed_60.xxxx;
				fragment_output_0 = fragment_unnamed_9 * fragment_input_1.wwww;
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				fragment_input_0 = stage_input.fragment_input_0;
				fragment_input_1 = stage_input.fragment_input_1;
				fragment_input_2 = stage_input.fragment_input_2;
				fragment_input_3 = stage_input.fragment_input_3;
				fragment_input_4 = stage_input.fragment_input_4;
				fragment_input_5 = stage_input.fragment_input_5;
				fragment_input_6 = stage_input.fragment_input_6;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				return stage_output;
			}

			#endif // defined(UNDERLAY_ON) && defined(UNITY_UI_CLIP_RECT) && !defined(UNITY_UI_ALPHACLIP)


			#if defined(UNITY_UI_ALPHACLIP) && defined(UNITY_UI_CLIP_RECT) && !defined(UNDERLAY_ON)

			float _VertexOffsetX;
			float _VertexOffsetY;
			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float3 _WorldSpaceCameraPos;
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			int _UIVertexColorAlwaysGammaSpace;
			float4 _ScreenParams;
			float4x4 glstate_matrix_projection; // hlslcc_mtx4x4glstate_matrix_projection
			float _ScaleX;
			float _ScaleY;
			float _GradientScale;
			float _Sharpness;
			float _PerspectiveFilter;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float _WeightNormal;
			float _WeightBold;
			float _FaceDilate;
			float _ScaleRatioA;
			float _OutlineWidth;
			float _OutlineSoftness;
			float4 _ClipRect;
			float _MaskSoftnessX;
			float _MaskSoftnessY;
			float _UIMaskSoftnessX;
			float _UIMaskSoftnessY;
			float4x4 _EnvMatrix; // hlslcc_mtx4x4_EnvMatrix
			float4 _FaceTex_ST;
			float4 _OutlineTex_ST;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 glstate_matrix_projection__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 _EnvMatrix__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_input_1;
			static float4 vertex_output_0;
			static float2 vertex_output_1;
			static float4 vertex_input_2;
			static float3 vertex_input_3;
			static float4 vertex_output_2;
			static float4 vertex_output_3;
			static float3 vertex_output_4;
			static float4 vertex_output_5;
			static float2 vertex_input_4;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float4 vertex_input_1 : COLOR0; // in_COLOR0
				float4 vertex_input_2 : TEXCOORD0; // in_TEXCOORD0
				float3 vertex_input_3 : NORMAL0; // in_NORMAL0
				float2 vertex_input_4 : TEXCOORD1; // in_TEXCOORD1
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float2 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : TEXCOORD2; // vs_TEXCOORD2
				float3 vertex_output_4 : TEXCOORD3; // vs_TEXCOORD3
				float4 vertex_output_5 : TEXCOORD5; // vs_TEXCOORD5
				float4 gl_Position : SV_Position;
			};

			static float3 vertex_unnamed_9;
			static float4 vertex_unnamed_32;
			static float4 vertex_unnamed_61;
			static float4 vertex_unnamed_96;
			static bool3 vertex_unnamed_191;
			static float2 vertex_unnamed_275;
			static float vertex_unnamed_304;
			static float3 vertex_unnamed_317;
			static float vertex_unnamed_334;
			static float3 vertex_unnamed_403;
			static bool vertex_unnamed_421;
			static bool vertex_unnamed_435;

			void vert_main()
			{
				float2 vertex_unnamed_22 = vertex_input_0.xy + float2(_VertexOffsetX, _VertexOffsetY);
				vertex_unnamed_9.x = vertex_unnamed_22.x;
				vertex_unnamed_9.y = vertex_unnamed_22.y;
				vertex_unnamed_32 = vertex_unnamed_9.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_32 = (unity_ObjectToWorld__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_32;
				vertex_unnamed_32 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_32;
				vertex_unnamed_61 = vertex_unnamed_32 + unity_ObjectToWorld__array[3];
				float4 vertex_unnamed_73 = vertex_unnamed_32;
				float3 vertex_unnamed_75 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_73.xyz;
				vertex_unnamed_32.x = vertex_unnamed_75.x;
				vertex_unnamed_32.y = vertex_unnamed_75.y;
				vertex_unnamed_32.z = vertex_unnamed_75.z;
				float4 vertex_unnamed_83 = vertex_unnamed_32;
				float3 vertex_unnamed_89 = (-vertex_unnamed_83.xyz) + _WorldSpaceCameraPos;
				vertex_unnamed_32.x = vertex_unnamed_89.x;
				vertex_unnamed_32.y = vertex_unnamed_89.y;
				vertex_unnamed_32.z = vertex_unnamed_89.z;
				vertex_unnamed_96 = vertex_unnamed_61.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_96 = (unity_MatrixVP__array[0] * vertex_unnamed_61.xxxx) + vertex_unnamed_96;
				vertex_unnamed_96 = (unity_MatrixVP__array[2] * vertex_unnamed_61.zzzz) + vertex_unnamed_96;
				vertex_unnamed_61 = (unity_MatrixVP__array[3] * vertex_unnamed_61.wwww) + vertex_unnamed_96;
				gl_Position = vertex_unnamed_61;
				float3 vertex_unnamed_139 = (vertex_input_1.xyz * 0.26588499546051025390625f.xxx) + 0.736584007740020751953125f.xxx;
				vertex_unnamed_61.x = vertex_unnamed_139.x;
				vertex_unnamed_61.y = vertex_unnamed_139.y;
				vertex_unnamed_61.z = vertex_unnamed_139.z;
				float4 vertex_unnamed_148 = vertex_unnamed_61;
				float3 vertex_unnamed_153 = (vertex_input_1.xyz * vertex_unnamed_148.xyz) + (-0.00980184040963649749755859375f).xxx;
				vertex_unnamed_61.x = vertex_unnamed_153.x;
				vertex_unnamed_61.y = vertex_unnamed_153.y;
				vertex_unnamed_61.z = vertex_unnamed_153.z;
				float4 vertex_unnamed_162 = vertex_unnamed_61;
				float3 vertex_unnamed_167 = (vertex_input_1.xyz * vertex_unnamed_162.xyz) + 0.0031969700939953327178955078125f.xxx;
				vertex_unnamed_61.x = vertex_unnamed_167.x;
				vertex_unnamed_61.y = vertex_unnamed_167.y;
				vertex_unnamed_61.z = vertex_unnamed_167.z;
				float3 vertex_unnamed_181 = (vertex_input_1.xyz * 0.084971003234386444091796875f.xxx) + (-0.0001630290062166750431060791015625f).xxx;
				vertex_unnamed_96.x = vertex_unnamed_181.x;
				vertex_unnamed_96.y = vertex_unnamed_181.y;
				vertex_unnamed_96.z = vertex_unnamed_181.z;
				vertex_unnamed_191 = bool4(vertex_input_1.xyzx.x < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).x, vertex_input_1.xyzx.y < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).y, vertex_input_1.xyzx.z < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).z, vertex_input_1.xyzx.w < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).w).xyz;
				float4 hlslcc_movcTemp = vertex_unnamed_61;
				float vertex_unnamed_207;
				if (vertex_unnamed_191.x)
				{
					vertex_unnamed_207 = vertex_unnamed_96.x;
				}
				else
				{
					vertex_unnamed_207 = vertex_unnamed_61.x;
				}
				hlslcc_movcTemp.x = vertex_unnamed_207;
				float vertex_unnamed_219;
				if (vertex_unnamed_191.y)
				{
					vertex_unnamed_219 = vertex_unnamed_96.y;
				}
				else
				{
					vertex_unnamed_219 = vertex_unnamed_61.y;
				}
				hlslcc_movcTemp.y = vertex_unnamed_219;
				float vertex_unnamed_231;
				if (vertex_unnamed_191.z)
				{
					vertex_unnamed_231 = vertex_unnamed_96.z;
				}
				else
				{
					vertex_unnamed_231 = vertex_unnamed_61.z;
				}
				hlslcc_movcTemp.z = vertex_unnamed_231;
				vertex_unnamed_61 = hlslcc_movcTemp;
				float3 vertex_unnamed_248;
				if (_UIVertexColorAlwaysGammaSpace != 0)
				{
					vertex_unnamed_248 = vertex_unnamed_61.xyz;
				}
				else
				{
					vertex_unnamed_248 = vertex_input_1.xyz;
				}
				vertex_output_0.x = vertex_unnamed_248.x;
				vertex_output_0.y = vertex_unnamed_248.y;
				vertex_output_0.z = vertex_unnamed_248.z;
				vertex_output_0.w = vertex_input_1.w;
				vertex_output_1 = vertex_input_2.xy;
				vertex_unnamed_275 = _ScreenParams.yy * glstate_matrix_projection__array[1].xy;
				vertex_unnamed_275 = (glstate_matrix_projection__array[0].xy * _ScreenParams.xx) + vertex_unnamed_275;
				vertex_unnamed_275 = abs(vertex_unnamed_275) * float2(_ScaleX, _ScaleY);
				vertex_unnamed_275 = vertex_unnamed_61.ww / vertex_unnamed_275;
				vertex_unnamed_304 = dot(vertex_unnamed_275, vertex_unnamed_275);
				vertex_unnamed_304 = rsqrt(vertex_unnamed_304);
				vertex_unnamed_61.x = abs(vertex_input_2.w) * _GradientScale;
				vertex_unnamed_317.x = _Sharpness + 1.0f;
				vertex_unnamed_61.x = vertex_unnamed_317.x * vertex_unnamed_61.x;
				vertex_unnamed_317.x = vertex_unnamed_304 * vertex_unnamed_61.x;
				vertex_unnamed_334 = (-_PerspectiveFilter) + 1.0f;
				vertex_unnamed_334 *= abs(vertex_unnamed_317.x);
				vertex_unnamed_304 = (vertex_unnamed_304 * vertex_unnamed_61.x) + (-vertex_unnamed_334);
				vertex_unnamed_96.x = dot(vertex_input_3, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_96.y = dot(vertex_input_3, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_96.z = dot(vertex_input_3, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_61.x = dot(vertex_unnamed_96.xyz, vertex_unnamed_96.xyz);
				vertex_unnamed_61.x = rsqrt(vertex_unnamed_61.x);
				float4 vertex_unnamed_384 = vertex_unnamed_96;
				float3 vertex_unnamed_386 = vertex_unnamed_61.xxx * vertex_unnamed_384.xyz;
				vertex_unnamed_96.x = vertex_unnamed_386.x;
				vertex_unnamed_96.y = vertex_unnamed_386.y;
				vertex_unnamed_96.z = vertex_unnamed_386.z;
				vertex_unnamed_61.x = dot(vertex_unnamed_32.xyz, vertex_unnamed_32.xyz);
				vertex_unnamed_61.x = rsqrt(vertex_unnamed_61.x);
				vertex_unnamed_403 = vertex_unnamed_32.xyz * vertex_unnamed_61.xxx;
				vertex_unnamed_61.x = dot(vertex_unnamed_96.xyz, vertex_unnamed_403);
				vertex_unnamed_304 = (abs(vertex_unnamed_61.x) * vertex_unnamed_304) + vertex_unnamed_334;
				vertex_unnamed_421 = glstate_matrix_projection__array[3].w == 0.0f;
				float vertex_unnamed_426;
				if (vertex_unnamed_421)
				{
					vertex_unnamed_426 = vertex_unnamed_304;
				}
				else
				{
					vertex_unnamed_426 = vertex_unnamed_317.x;
				}
				vertex_unnamed_317.x = vertex_unnamed_426;
				vertex_unnamed_435 = 0.0f >= vertex_input_2.w;
				vertex_unnamed_304 = float(vertex_unnamed_435);
				vertex_unnamed_61.x = (-_WeightNormal) + _WeightBold;
				vertex_unnamed_304 = (vertex_unnamed_304 * vertex_unnamed_61.x) + _WeightNormal;
				vertex_unnamed_304 = (vertex_unnamed_304 * 0.25f) + _FaceDilate;
				vertex_unnamed_304 *= _ScaleRatioA;
				vertex_unnamed_317.z = vertex_unnamed_304 * 0.5f;
				vertex_output_2.y = vertex_unnamed_317.xz.x;
				vertex_output_2.w = vertex_unnamed_317.xz.y;
				vertex_unnamed_61.x = 0.5f / vertex_unnamed_317.x;
				vertex_unnamed_317.x = ((-_OutlineWidth) * _ScaleRatioA) + 1.0f;
				vertex_unnamed_317.x = ((-_OutlineSoftness) * _ScaleRatioA) + vertex_unnamed_317.x;
				vertex_unnamed_317.x = (vertex_unnamed_317.x * 0.5f) + (-vertex_unnamed_61.x);
				vertex_output_2.x = ((-vertex_unnamed_304) * 0.5f) + vertex_unnamed_317.x;
				vertex_unnamed_304 = ((-vertex_unnamed_304) * 0.5f) + 0.5f;
				vertex_output_2.z = vertex_unnamed_61.x + vertex_unnamed_304;
				vertex_unnamed_61 = max(_ClipRect, (-20000000000.0f).xxxx);
				vertex_unnamed_61 = min(vertex_unnamed_61, 20000000000.0f.xxxx);
				float3 vertex_unnamed_528 = vertex_unnamed_9;
				float2 vertex_unnamed_536 = (vertex_unnamed_528.xy * 2.0f.xx) + (-vertex_unnamed_61.xy);
				vertex_unnamed_9.x = vertex_unnamed_536.x;
				vertex_unnamed_9.y = vertex_unnamed_536.y;
				float2 vertex_unnamed_547 = (-vertex_unnamed_61.zw) + vertex_unnamed_9.xy;
				vertex_output_3.x = vertex_unnamed_547.x;
				vertex_output_3.y = vertex_unnamed_547.y;
				float2 vertex_unnamed_562 = max(float2(_MaskSoftnessX, _MaskSoftnessY), float2(_UIMaskSoftnessX, _UIMaskSoftnessY));
				vertex_unnamed_9.x = vertex_unnamed_562.x;
				vertex_unnamed_9.y = vertex_unnamed_562.y;
				float3 vertex_unnamed_567 = vertex_unnamed_9;
				float2 vertex_unnamed_572 = (vertex_unnamed_567.xy * 0.25f.xx) + vertex_unnamed_275;
				vertex_unnamed_9.x = vertex_unnamed_572.x;
				vertex_unnamed_9.y = vertex_unnamed_572.y;
				float2 vertex_unnamed_579 = 0.25f.xx / vertex_unnamed_9.xy;
				vertex_output_3.z = vertex_unnamed_579.x;
				vertex_output_3.w = vertex_unnamed_579.y;
				vertex_unnamed_9 = vertex_unnamed_32.yyy * _EnvMatrix__array[1].xyz;
				vertex_unnamed_9 = (_EnvMatrix__array[0].xyz * vertex_unnamed_32.xxx) + vertex_unnamed_9;
				vertex_output_4 = (_EnvMatrix__array[2].xyz * vertex_unnamed_32.zzz) + vertex_unnamed_9;
				float2 vertex_unnamed_619 = (vertex_input_4 * _FaceTex_ST.xy) + _FaceTex_ST.zw;
				vertex_output_5.x = vertex_unnamed_619.x;
				vertex_output_5.y = vertex_unnamed_619.y;
				float2 vertex_unnamed_631 = (vertex_input_4 * _OutlineTex_ST.xy) + _OutlineTex_ST.zw;
				vertex_output_5.z = vertex_unnamed_631.x;
				vertex_output_5.w = vertex_unnamed_631.y;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

				_EnvMatrix__array[0] = float4(_EnvMatrix[0][0], _EnvMatrix[1][0], _EnvMatrix[2][0], _EnvMatrix[3][0]);
				_EnvMatrix__array[1] = float4(_EnvMatrix[0][1], _EnvMatrix[1][1], _EnvMatrix[2][1], _EnvMatrix[3][1]);
				_EnvMatrix__array[2] = float4(_EnvMatrix[0][2], _EnvMatrix[1][2], _EnvMatrix[2][2], _EnvMatrix[3][2]);
				_EnvMatrix__array[3] = float4(_EnvMatrix[0][3], _EnvMatrix[1][3], _EnvMatrix[2][3], _EnvMatrix[3][3]);

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vertex_input_2 = stage_input.vertex_input_2;
				vertex_input_3 = stage_input.vertex_input_3;
				vertex_input_4 = stage_input.vertex_input_4;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				stage_output.vertex_output_2 = vertex_output_2;
				stage_output.vertex_output_3 = vertex_output_3;
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				return stage_output;
			}


			float _OutlineWidth;
			float _ScaleRatioA;
			float _OutlineUVSpeedX;
			float _OutlineUVSpeedY;
			float4 _Time;
			float4 _OutlineColor;
			float4 _FaceColor;
			float _FaceUVSpeedX;
			float _FaceUVSpeedY;
			float _OutlineSoftness;
			float4 _ClipRect;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;
			Texture2D<float4> _OutlineTex;
			SamplerState sampler_OutlineTex;
			Texture2D<float4> _FaceTex;
			SamplerState sampler_FaceTex;

			static float2 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_input_2;
			static float4 fragment_input_3;
			static float4 fragment_input_4;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_2 : TEXCOORD5; // vs_TEXCOORD5
				float4 fragment_input_3 : COLOR0; // vs_COLOR0
				float4 fragment_input_4 : TEXCOORD2; // vs_TEXCOORD2
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float fragment_unnamed_34;
			static bool fragment_unnamed_44;
			static float2 fragment_unnamed_75;
			static float fragment_unnamed_90;
			static float4 fragment_unnamed_127;
			static float3 fragment_unnamed_149;
			static float4 fragment_unnamed_168;
			static float fragment_unnamed_289;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_9.x = fragment_unnamed_9.w + (-fragment_input_1.x);
				fragment_unnamed_34 = (-fragment_unnamed_9.w) + fragment_input_1.z;
				fragment_unnamed_44 = fragment_unnamed_9.x < 0.0f;
				if ((int(fragment_unnamed_44) * (-1)) != 0)
				{
					discard;
				}
				fragment_unnamed_9.x = _OutlineWidth * _ScaleRatioA;
				fragment_unnamed_9.x *= fragment_input_1.y;
				fragment_unnamed_75.x = min(fragment_unnamed_9.x, 1.0f);
				fragment_unnamed_9.x *= 0.5f;
				fragment_unnamed_75.x = sqrt(fragment_unnamed_75.x);
				fragment_unnamed_90 = (fragment_unnamed_34 * fragment_input_1.y) + fragment_unnamed_9.x;
				fragment_unnamed_90 = clamp(fragment_unnamed_90, 0.0f, 1.0f);
				fragment_unnamed_9.x = (fragment_unnamed_34 * fragment_input_1.y) + (-fragment_unnamed_9.x);
				fragment_unnamed_34 = fragment_unnamed_75.x * fragment_unnamed_90;
				fragment_unnamed_75 = (float2(_OutlineUVSpeedX, _OutlineUVSpeedY) * _Time.yy) + fragment_input_2.zw;
				fragment_unnamed_127 = _OutlineTex.Sample(sampler_OutlineTex, fragment_unnamed_75);
				fragment_unnamed_127 *= _OutlineColor;
				float4 fragment_unnamed_137 = fragment_unnamed_127;
				float4 fragment_unnamed_139 = fragment_unnamed_127;
				float3 fragment_unnamed_141 = fragment_unnamed_137.www * fragment_unnamed_139.xyz;
				fragment_unnamed_127.x = fragment_unnamed_141.x;
				fragment_unnamed_127.y = fragment_unnamed_141.y;
				fragment_unnamed_127.z = fragment_unnamed_141.z;
				fragment_unnamed_149 = fragment_input_3.xyz * _FaceColor.xyz;
				fragment_unnamed_75 = (float2(_FaceUVSpeedX, _FaceUVSpeedY) * _Time.yy) + fragment_input_2.xy;
				fragment_unnamed_168 = _FaceTex.Sample(sampler_FaceTex, fragment_unnamed_75);
				fragment_unnamed_149 *= fragment_unnamed_168.xyz;
				fragment_unnamed_168.w *= _FaceColor.w;
				float4 fragment_unnamed_184 = fragment_unnamed_168;
				float3 fragment_unnamed_186 = fragment_unnamed_149 * fragment_unnamed_184.www;
				fragment_unnamed_168.x = fragment_unnamed_186.x;
				fragment_unnamed_168.y = fragment_unnamed_186.y;
				fragment_unnamed_168.z = fragment_unnamed_186.z;
				fragment_unnamed_127 += (-fragment_unnamed_168);
				fragment_unnamed_127 = (fragment_unnamed_34.xxxx * fragment_unnamed_127) + fragment_unnamed_168;
				fragment_unnamed_34 = _OutlineSoftness * _ScaleRatioA;
				fragment_unnamed_75.x = fragment_unnamed_34 * fragment_input_1.y;
				fragment_unnamed_34 = (fragment_unnamed_34 * fragment_input_1.y) + 1.0f;
				fragment_unnamed_9.x = (fragment_unnamed_75.x * 0.5f) + fragment_unnamed_9.x;
				fragment_unnamed_9.x /= fragment_unnamed_34;
				fragment_unnamed_9.x = clamp(fragment_unnamed_9.x, 0.0f, 1.0f);
				fragment_unnamed_9.x = (-fragment_unnamed_9.x) + 1.0f;
				fragment_unnamed_9 = fragment_unnamed_9.xxxx * fragment_unnamed_127;
				float2 fragment_unnamed_248 = (-_ClipRect.xy) + _ClipRect.zw;
				fragment_unnamed_127.x = fragment_unnamed_248.x;
				fragment_unnamed_127.y = fragment_unnamed_248.y;
				float4 fragment_unnamed_253 = fragment_unnamed_127;
				float2 fragment_unnamed_260 = fragment_unnamed_253.xy + (-abs(fragment_input_4.xy));
				fragment_unnamed_127.x = fragment_unnamed_260.x;
				fragment_unnamed_127.y = fragment_unnamed_260.y;
				float4 fragment_unnamed_265 = fragment_unnamed_127;
				float2 fragment_unnamed_269 = fragment_unnamed_265.xy * fragment_input_4.zw;
				fragment_unnamed_127.x = fragment_unnamed_269.x;
				fragment_unnamed_127.y = fragment_unnamed_269.y;
				float4 fragment_unnamed_274 = fragment_unnamed_127;
				float2 fragment_unnamed_278 = clamp(fragment_unnamed_274.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_127.x = fragment_unnamed_278.x;
				fragment_unnamed_127.y = fragment_unnamed_278.y;
				fragment_unnamed_127.x = fragment_unnamed_127.y * fragment_unnamed_127.x;
				fragment_unnamed_289 = (fragment_unnamed_9.w * fragment_unnamed_127.x) + (-0.001000000047497451305389404296875f);
				fragment_unnamed_9 *= fragment_unnamed_127.xxxx;
				fragment_output_0 = fragment_unnamed_9 * fragment_input_3.wwww;
				fragment_unnamed_44 = fragment_unnamed_289 < 0.0f;
				if ((int(fragment_unnamed_44) * (-1)) != 0)
				{
					discard;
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

			#endif // defined(UNITY_UI_ALPHACLIP) && defined(UNITY_UI_CLIP_RECT) && !defined(UNDERLAY_ON)


			#if defined(UNDERLAY_ON) && defined(UNITY_UI_ALPHACLIP) && defined(UNITY_UI_CLIP_RECT)

			float _VertexOffsetX;
			float _VertexOffsetY;
			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float3 _WorldSpaceCameraPos;
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			int _UIVertexColorAlwaysGammaSpace;
			float4 _ScreenParams;
			float4x4 glstate_matrix_projection; // hlslcc_mtx4x4glstate_matrix_projection
			float _ScaleX;
			float _ScaleY;
			float _GradientScale;
			float _Sharpness;
			float _PerspectiveFilter;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float _WeightNormal;
			float _WeightBold;
			float _FaceDilate;
			float _ScaleRatioA;
			float _OutlineWidth;
			float _OutlineSoftness;
			float4 _ClipRect;
			float _MaskSoftnessX;
			float _MaskSoftnessY;
			float _UIMaskSoftnessX;
			float _UIMaskSoftnessY;
			float4x4 _EnvMatrix; // hlslcc_mtx4x4_EnvMatrix
			float _UnderlaySoftness;
			float _UnderlayDilate;
			float _UnderlayOffsetX;
			float _UnderlayOffsetY;
			float _ScaleRatioC;
			float _TextureWidth;
			float _TextureHeight;
			float4 _UnderlayColor;
			float4 _FaceTex_ST;
			float4 _OutlineTex_ST;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 glstate_matrix_projection__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 _EnvMatrix__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_input_1;
			static float4 vertex_output_0;
			static float2 vertex_output_1;
			static float4 vertex_input_2;
			static float3 vertex_input_3;
			static float4 vertex_output_2;
			static float4 vertex_output_3;
			static float3 vertex_output_4;
			static float4 vertex_output_5;
			static float4 vertex_output_6;
			static float4 vertex_output_7;
			static float2 vertex_input_4;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float4 vertex_input_1 : COLOR0; // in_COLOR0
				float4 vertex_input_2 : TEXCOORD0; // in_TEXCOORD0
				float3 vertex_input_3 : NORMAL0; // in_NORMAL0
				float2 vertex_input_4 : TEXCOORD1; // in_TEXCOORD1
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float2 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : TEXCOORD2; // vs_TEXCOORD2
				float3 vertex_output_4 : TEXCOORD3; // vs_TEXCOORD3
				float4 vertex_output_5 : TEXCOORD4; // vs_TEXCOORD4
				float4 vertex_output_6 : COLOR1; // vs_COLOR1
				float4 vertex_output_7 : TEXCOORD5; // vs_TEXCOORD5
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_30;
			static float4 vertex_unnamed_59;
			static float4 vertex_unnamed_95;
			static bool3 vertex_unnamed_190;
			static float2 vertex_unnamed_274;
			static float vertex_unnamed_303;
			static float3 vertex_unnamed_317;
			static float vertex_unnamed_334;
			static float3 vertex_unnamed_403;
			static bool vertex_unnamed_421;
			static bool vertex_unnamed_435;
			static float vertex_unnamed_650;

			void vert_main()
			{
				float2 vertex_unnamed_21 = vertex_input_0.xy + float2(_VertexOffsetX, _VertexOffsetY);
				vertex_unnamed_9.x = vertex_unnamed_21.x;
				vertex_unnamed_9.y = vertex_unnamed_21.y;
				vertex_unnamed_30 = vertex_unnamed_9.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_30 = (unity_ObjectToWorld__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_30;
				vertex_unnamed_30 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_30;
				vertex_unnamed_59 = vertex_unnamed_30 + unity_ObjectToWorld__array[3];
				float4 vertex_unnamed_72 = vertex_unnamed_30;
				float3 vertex_unnamed_74 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_72.xyz;
				vertex_unnamed_30.x = vertex_unnamed_74.x;
				vertex_unnamed_30.y = vertex_unnamed_74.y;
				vertex_unnamed_30.z = vertex_unnamed_74.z;
				float4 vertex_unnamed_82 = vertex_unnamed_30;
				float3 vertex_unnamed_88 = (-vertex_unnamed_82.xyz) + _WorldSpaceCameraPos;
				vertex_unnamed_30.x = vertex_unnamed_88.x;
				vertex_unnamed_30.y = vertex_unnamed_88.y;
				vertex_unnamed_30.z = vertex_unnamed_88.z;
				vertex_unnamed_95 = vertex_unnamed_59.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_95 = (unity_MatrixVP__array[0] * vertex_unnamed_59.xxxx) + vertex_unnamed_95;
				vertex_unnamed_95 = (unity_MatrixVP__array[2] * vertex_unnamed_59.zzzz) + vertex_unnamed_95;
				vertex_unnamed_59 = (unity_MatrixVP__array[3] * vertex_unnamed_59.wwww) + vertex_unnamed_95;
				gl_Position = vertex_unnamed_59;
				float3 vertex_unnamed_138 = (vertex_input_1.xyz * 0.26588499546051025390625f.xxx) + 0.736584007740020751953125f.xxx;
				vertex_unnamed_59.x = vertex_unnamed_138.x;
				vertex_unnamed_59.y = vertex_unnamed_138.y;
				vertex_unnamed_59.z = vertex_unnamed_138.z;
				float4 vertex_unnamed_147 = vertex_unnamed_59;
				float3 vertex_unnamed_152 = (vertex_input_1.xyz * vertex_unnamed_147.xyz) + (-0.00980184040963649749755859375f).xxx;
				vertex_unnamed_59.x = vertex_unnamed_152.x;
				vertex_unnamed_59.y = vertex_unnamed_152.y;
				vertex_unnamed_59.z = vertex_unnamed_152.z;
				float4 vertex_unnamed_161 = vertex_unnamed_59;
				float3 vertex_unnamed_166 = (vertex_input_1.xyz * vertex_unnamed_161.xyz) + 0.0031969700939953327178955078125f.xxx;
				vertex_unnamed_59.x = vertex_unnamed_166.x;
				vertex_unnamed_59.y = vertex_unnamed_166.y;
				vertex_unnamed_59.z = vertex_unnamed_166.z;
				float3 vertex_unnamed_180 = (vertex_input_1.xyz * 0.084971003234386444091796875f.xxx) + (-0.0001630290062166750431060791015625f).xxx;
				vertex_unnamed_95.x = vertex_unnamed_180.x;
				vertex_unnamed_95.y = vertex_unnamed_180.y;
				vertex_unnamed_95.z = vertex_unnamed_180.z;
				vertex_unnamed_190 = bool4(vertex_input_1.xyzx.x < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).x, vertex_input_1.xyzx.y < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).y, vertex_input_1.xyzx.z < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).z, vertex_input_1.xyzx.w < float4(0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.07254900038242340087890625f, 0.0f).w).xyz;
				float4 hlslcc_movcTemp = vertex_unnamed_59;
				float vertex_unnamed_206;
				if (vertex_unnamed_190.x)
				{
					vertex_unnamed_206 = vertex_unnamed_95.x;
				}
				else
				{
					vertex_unnamed_206 = vertex_unnamed_59.x;
				}
				hlslcc_movcTemp.x = vertex_unnamed_206;
				float vertex_unnamed_218;
				if (vertex_unnamed_190.y)
				{
					vertex_unnamed_218 = vertex_unnamed_95.y;
				}
				else
				{
					vertex_unnamed_218 = vertex_unnamed_59.y;
				}
				hlslcc_movcTemp.y = vertex_unnamed_218;
				float vertex_unnamed_230;
				if (vertex_unnamed_190.z)
				{
					vertex_unnamed_230 = vertex_unnamed_95.z;
				}
				else
				{
					vertex_unnamed_230 = vertex_unnamed_59.z;
				}
				hlslcc_movcTemp.z = vertex_unnamed_230;
				vertex_unnamed_59 = hlslcc_movcTemp;
				float3 vertex_unnamed_247;
				if (_UIVertexColorAlwaysGammaSpace != 0)
				{
					vertex_unnamed_247 = vertex_unnamed_59.xyz;
				}
				else
				{
					vertex_unnamed_247 = vertex_input_1.xyz;
				}
				vertex_output_0.x = vertex_unnamed_247.x;
				vertex_output_0.y = vertex_unnamed_247.y;
				vertex_output_0.z = vertex_unnamed_247.z;
				vertex_output_0.w = vertex_input_1.w;
				vertex_output_1 = vertex_input_2.xy;
				vertex_unnamed_274 = _ScreenParams.yy * glstate_matrix_projection__array[1].xy;
				vertex_unnamed_274 = (glstate_matrix_projection__array[0].xy * _ScreenParams.xx) + vertex_unnamed_274;
				vertex_unnamed_274 = abs(vertex_unnamed_274) * float2(_ScaleX, _ScaleY);
				vertex_unnamed_274 = vertex_unnamed_59.ww / vertex_unnamed_274;
				vertex_unnamed_303 = dot(vertex_unnamed_274, vertex_unnamed_274);
				vertex_unnamed_303 = rsqrt(vertex_unnamed_303);
				vertex_unnamed_59.x = abs(vertex_input_2.w) * _GradientScale;
				vertex_unnamed_317.x = _Sharpness + 1.0f;
				vertex_unnamed_59.x = vertex_unnamed_317.x * vertex_unnamed_59.x;
				vertex_unnamed_317.x = vertex_unnamed_303 * vertex_unnamed_59.x;
				vertex_unnamed_334 = (-_PerspectiveFilter) + 1.0f;
				vertex_unnamed_334 *= abs(vertex_unnamed_317.x);
				vertex_unnamed_303 = (vertex_unnamed_303 * vertex_unnamed_59.x) + (-vertex_unnamed_334);
				vertex_unnamed_95.x = dot(vertex_input_3, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_95.y = dot(vertex_input_3, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_95.z = dot(vertex_input_3, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_59.x = dot(vertex_unnamed_95.xyz, vertex_unnamed_95.xyz);
				vertex_unnamed_59.x = rsqrt(vertex_unnamed_59.x);
				float4 vertex_unnamed_384 = vertex_unnamed_95;
				float3 vertex_unnamed_386 = vertex_unnamed_59.xxx * vertex_unnamed_384.xyz;
				vertex_unnamed_95.x = vertex_unnamed_386.x;
				vertex_unnamed_95.y = vertex_unnamed_386.y;
				vertex_unnamed_95.z = vertex_unnamed_386.z;
				vertex_unnamed_59.x = dot(vertex_unnamed_30.xyz, vertex_unnamed_30.xyz);
				vertex_unnamed_59.x = rsqrt(vertex_unnamed_59.x);
				vertex_unnamed_403 = vertex_unnamed_30.xyz * vertex_unnamed_59.xxx;
				vertex_unnamed_59.x = dot(vertex_unnamed_95.xyz, vertex_unnamed_403);
				vertex_unnamed_303 = (abs(vertex_unnamed_59.x) * vertex_unnamed_303) + vertex_unnamed_334;
				vertex_unnamed_421 = glstate_matrix_projection__array[3].w == 0.0f;
				float vertex_unnamed_426;
				if (vertex_unnamed_421)
				{
					vertex_unnamed_426 = vertex_unnamed_303;
				}
				else
				{
					vertex_unnamed_426 = vertex_unnamed_317.x;
				}
				vertex_unnamed_317.x = vertex_unnamed_426;
				vertex_unnamed_435 = 0.0f >= vertex_input_2.w;
				vertex_unnamed_303 = float(vertex_unnamed_435);
				vertex_unnamed_59.x = (-_WeightNormal) + _WeightBold;
				vertex_unnamed_303 = (vertex_unnamed_303 * vertex_unnamed_59.x) + _WeightNormal;
				vertex_unnamed_303 = (vertex_unnamed_303 * 0.25f) + _FaceDilate;
				vertex_unnamed_303 *= _ScaleRatioA;
				vertex_unnamed_317.z = vertex_unnamed_303 * 0.5f;
				vertex_output_2.y = vertex_unnamed_317.xz.x;
				vertex_output_2.w = vertex_unnamed_317.xz.y;
				vertex_unnamed_59.x = 0.5f / vertex_unnamed_317.x;
				vertex_unnamed_334 = ((-_OutlineWidth) * _ScaleRatioA) + 1.0f;
				vertex_unnamed_334 = ((-_OutlineSoftness) * _ScaleRatioA) + vertex_unnamed_334;
				vertex_unnamed_334 = (vertex_unnamed_334 * 0.5f) + (-vertex_unnamed_59.x);
				vertex_output_2.x = ((-vertex_unnamed_303) * 0.5f) + vertex_unnamed_334;
				vertex_unnamed_303 = ((-vertex_unnamed_303) * 0.5f) + 0.5f;
				vertex_output_2.z = vertex_unnamed_59.x + vertex_unnamed_303;
				vertex_unnamed_95 = max(_ClipRect, (-20000000000.0f).xxxx);
				vertex_unnamed_95 = min(vertex_unnamed_95, 20000000000.0f.xxxx);
				float4 vertex_unnamed_522 = vertex_unnamed_9;
				float2 vertex_unnamed_530 = (vertex_unnamed_522.xy * 2.0f.xx) + (-vertex_unnamed_95.xy);
				vertex_unnamed_9.x = vertex_unnamed_530.x;
				vertex_unnamed_9.y = vertex_unnamed_530.y;
				float2 vertex_unnamed_541 = (-vertex_unnamed_95.zw) + vertex_unnamed_9.xy;
				vertex_output_3.x = vertex_unnamed_541.x;
				vertex_output_3.y = vertex_unnamed_541.y;
				float2 vertex_unnamed_556 = max(float2(_MaskSoftnessX, _MaskSoftnessY), float2(_UIMaskSoftnessX, _UIMaskSoftnessY));
				vertex_unnamed_9.x = vertex_unnamed_556.x;
				vertex_unnamed_9.y = vertex_unnamed_556.y;
				float4 vertex_unnamed_561 = vertex_unnamed_9;
				float2 vertex_unnamed_566 = (vertex_unnamed_561.xy * 0.25f.xx) + vertex_unnamed_274;
				vertex_unnamed_9.x = vertex_unnamed_566.x;
				vertex_unnamed_9.y = vertex_unnamed_566.y;
				float2 vertex_unnamed_573 = 0.25f.xx / vertex_unnamed_9.xy;
				vertex_output_3.z = vertex_unnamed_573.x;
				vertex_output_3.w = vertex_unnamed_573.y;
				float3 vertex_unnamed_584 = vertex_unnamed_30.yyy * _EnvMatrix__array[1].xyz;
				vertex_unnamed_9.x = vertex_unnamed_584.x;
				vertex_unnamed_9.y = vertex_unnamed_584.y;
				vertex_unnamed_9.z = vertex_unnamed_584.z;
				float4 vertex_unnamed_597 = vertex_unnamed_9;
				float3 vertex_unnamed_599 = (_EnvMatrix__array[0].xyz * vertex_unnamed_30.xxx) + vertex_unnamed_597.xyz;
				vertex_unnamed_9.x = vertex_unnamed_599.x;
				vertex_unnamed_9.y = vertex_unnamed_599.y;
				vertex_unnamed_9.z = vertex_unnamed_599.z;
				vertex_output_4 = (_EnvMatrix__array[2].xyz * vertex_unnamed_30.zzz) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = float4(_UnderlaySoftness, _UnderlayDilate, _UnderlayOffsetX, _UnderlayOffsetY) * _ScaleRatioC.xxxx;
				vertex_unnamed_9.x = (vertex_unnamed_9.x * vertex_unnamed_317.x) + 1.0f;
				vertex_unnamed_9.x = vertex_unnamed_317.x / vertex_unnamed_9.x;
				vertex_unnamed_30.x = (vertex_unnamed_303 * vertex_unnamed_9.x) + (-0.5f);
				vertex_unnamed_650 = vertex_unnamed_9.x * vertex_unnamed_9.y;
				vertex_unnamed_274 = (-vertex_unnamed_9.zw) * _GradientScale.xx;
				vertex_unnamed_274 /= float2(_TextureWidth, _TextureHeight);
				float2 vertex_unnamed_673 = vertex_unnamed_274 + vertex_input_2.xy;
				vertex_output_5.x = vertex_unnamed_673.x;
				vertex_output_5.y = vertex_unnamed_673.y;
				vertex_output_5.z = vertex_unnamed_9.x;
				vertex_output_5.w = ((-vertex_unnamed_650) * 0.5f) + vertex_unnamed_30.x;
				float3 vertex_unnamed_694 = _UnderlayColor.www * _UnderlayColor.xyz;
				vertex_output_6.x = vertex_unnamed_694.x;
				vertex_output_6.y = vertex_unnamed_694.y;
				vertex_output_6.z = vertex_unnamed_694.z;
				vertex_output_6.w = _UnderlayColor.w;
				float2 vertex_unnamed_714 = (vertex_input_4 * _FaceTex_ST.xy) + _FaceTex_ST.zw;
				vertex_output_7.x = vertex_unnamed_714.x;
				vertex_output_7.y = vertex_unnamed_714.y;
				float2 vertex_unnamed_726 = (vertex_input_4 * _OutlineTex_ST.xy) + _OutlineTex_ST.zw;
				vertex_output_7.z = vertex_unnamed_726.x;
				vertex_output_7.w = vertex_unnamed_726.y;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

				_EnvMatrix__array[0] = float4(_EnvMatrix[0][0], _EnvMatrix[1][0], _EnvMatrix[2][0], _EnvMatrix[3][0]);
				_EnvMatrix__array[1] = float4(_EnvMatrix[0][1], _EnvMatrix[1][1], _EnvMatrix[2][1], _EnvMatrix[3][1]);
				_EnvMatrix__array[2] = float4(_EnvMatrix[0][2], _EnvMatrix[1][2], _EnvMatrix[2][2], _EnvMatrix[3][2]);
				_EnvMatrix__array[3] = float4(_EnvMatrix[0][3], _EnvMatrix[1][3], _EnvMatrix[2][3], _EnvMatrix[3][3]);

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vertex_input_2 = stage_input.vertex_input_2;
				vertex_input_3 = stage_input.vertex_input_3;
				vertex_input_4 = stage_input.vertex_input_4;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				stage_output.vertex_output_2 = vertex_output_2;
				stage_output.vertex_output_3 = vertex_output_3;
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				stage_output.vertex_output_6 = vertex_output_6;
				stage_output.vertex_output_7 = vertex_output_7;
				return stage_output;
			}


			float _OutlineUVSpeedX;
			float _OutlineUVSpeedY;
			float4 _Time;
			float4 _OutlineColor;
			float4 _FaceColor;
			float _FaceUVSpeedX;
			float _FaceUVSpeedY;
			float _OutlineWidth;
			float _ScaleRatioA;
			float _OutlineSoftness;
			float4 _ClipRect;

			Texture2D<float4> _OutlineTex;
			SamplerState sampler_OutlineTex;
			Texture2D<float4> _FaceTex;
			SamplerState sampler_FaceTex;
			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float4 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_input_2;
			static float2 fragment_input_3;
			static float4 fragment_input_4;
			static float4 fragment_input_5;
			static float4 fragment_input_6;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : TEXCOORD5; // vs_TEXCOORD5
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float4 fragment_input_2 : TEXCOORD1; // vs_TEXCOORD1
				float2 fragment_input_3 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_4 : TEXCOORD4; // vs_TEXCOORD4
				float4 fragment_input_5 : COLOR1; // vs_COLOR1
				float4 fragment_input_6 : TEXCOORD2; // vs_TEXCOORD2
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float4 fragment_unnamed_60;
			static float4 fragment_unnamed_74;
			static float fragment_unnamed_142;
			static float4 fragment_unnamed_154;
			static float fragment_unnamed_161;
			static float fragment_unnamed_168;
			static float fragment_unnamed_247;
			static bool fragment_unnamed_336;

			void frag_main()
			{
				float2 fragment_unnamed_26 = (float2(_OutlineUVSpeedX, _OutlineUVSpeedY) * _Time.yy) + fragment_input_0.zw;
				fragment_unnamed_9.x = fragment_unnamed_26.x;
				fragment_unnamed_9.y = fragment_unnamed_26.y;
				fragment_unnamed_9 = _OutlineTex.Sample(sampler_OutlineTex, fragment_unnamed_9.xy);
				fragment_unnamed_9 *= _OutlineColor;
				float4 fragment_unnamed_48 = fragment_unnamed_9;
				float4 fragment_unnamed_50 = fragment_unnamed_9;
				float3 fragment_unnamed_52 = fragment_unnamed_48.www * fragment_unnamed_50.xyz;
				fragment_unnamed_9.x = fragment_unnamed_52.x;
				fragment_unnamed_9.y = fragment_unnamed_52.y;
				fragment_unnamed_9.z = fragment_unnamed_52.z;
				float3 fragment_unnamed_67 = fragment_input_1.xyz * _FaceColor.xyz;
				fragment_unnamed_60.x = fragment_unnamed_67.x;
				fragment_unnamed_60.y = fragment_unnamed_67.y;
				fragment_unnamed_60.z = fragment_unnamed_67.z;
				float2 fragment_unnamed_85 = (float2(_FaceUVSpeedX, _FaceUVSpeedY) * _Time.yy) + fragment_input_0.xy;
				fragment_unnamed_74.x = fragment_unnamed_85.x;
				fragment_unnamed_74.y = fragment_unnamed_85.y;
				fragment_unnamed_74 = _FaceTex.Sample(sampler_FaceTex, fragment_unnamed_74.xy);
				float4 fragment_unnamed_95 = fragment_unnamed_60;
				float3 fragment_unnamed_99 = fragment_unnamed_95.xyz * fragment_unnamed_74.xyz;
				fragment_unnamed_60.x = fragment_unnamed_99.x;
				fragment_unnamed_60.y = fragment_unnamed_99.y;
				fragment_unnamed_60.z = fragment_unnamed_99.z;
				fragment_unnamed_74.w *= _FaceColor.w;
				float4 fragment_unnamed_115 = fragment_unnamed_74;
				float3 fragment_unnamed_117 = fragment_unnamed_60.xyz * fragment_unnamed_115.www;
				fragment_unnamed_74.x = fragment_unnamed_117.x;
				fragment_unnamed_74.y = fragment_unnamed_117.y;
				fragment_unnamed_74.z = fragment_unnamed_117.z;
				fragment_unnamed_9 += (-fragment_unnamed_74);
				fragment_unnamed_60.x = _OutlineWidth * _ScaleRatioA;
				fragment_unnamed_60.x *= fragment_input_2.y;
				fragment_unnamed_142 = min(fragment_unnamed_60.x, 1.0f);
				fragment_unnamed_60.x *= 0.5f;
				fragment_unnamed_142 = sqrt(fragment_unnamed_142);
				fragment_unnamed_154 = _MainTex.Sample(sampler_MainTex, fragment_input_3);
				fragment_unnamed_161 = (-fragment_unnamed_154.w) + fragment_input_2.z;
				fragment_unnamed_168 = (fragment_unnamed_161 * fragment_input_2.y) + fragment_unnamed_60.x;
				fragment_unnamed_168 = clamp(fragment_unnamed_168, 0.0f, 1.0f);
				fragment_unnamed_60.x = (fragment_unnamed_161 * fragment_input_2.y) + (-fragment_unnamed_60.x);
				fragment_unnamed_142 *= fragment_unnamed_168;
				fragment_unnamed_9 = (fragment_unnamed_142.xxxx * fragment_unnamed_9) + fragment_unnamed_74;
				fragment_unnamed_142 = _OutlineSoftness * _ScaleRatioA;
				fragment_unnamed_161 = fragment_unnamed_142 * fragment_input_2.y;
				fragment_unnamed_142 = (fragment_unnamed_142 * fragment_input_2.y) + 1.0f;
				fragment_unnamed_60.x = (fragment_unnamed_161 * 0.5f) + fragment_unnamed_60.x;
				fragment_unnamed_60.x /= fragment_unnamed_142;
				fragment_unnamed_60.x = clamp(fragment_unnamed_60.x, 0.0f, 1.0f);
				fragment_unnamed_60.x = (-fragment_unnamed_60.x) + 1.0f;
				fragment_unnamed_74 = fragment_unnamed_9 * fragment_unnamed_60.xxxx;
				fragment_unnamed_9.x = ((-fragment_unnamed_9.w) * fragment_unnamed_60.x) + 1.0f;
				fragment_unnamed_60 = _MainTex.Sample(sampler_MainTex, fragment_input_4.xy);
				fragment_unnamed_247 = (fragment_unnamed_60.w * fragment_input_4.z) + (-fragment_input_4.w);
				fragment_unnamed_247 = clamp(fragment_unnamed_247, 0.0f, 1.0f);
				fragment_unnamed_60 = fragment_unnamed_247.xxxx * fragment_input_5;
				fragment_unnamed_9 = (fragment_unnamed_60 * fragment_unnamed_9.xxxx) + fragment_unnamed_74;
				float2 fragment_unnamed_276 = (-_ClipRect.xy) + _ClipRect.zw;
				fragment_unnamed_60.x = fragment_unnamed_276.x;
				fragment_unnamed_60.y = fragment_unnamed_276.y;
				float4 fragment_unnamed_281 = fragment_unnamed_60;
				float2 fragment_unnamed_288 = fragment_unnamed_281.xy + (-abs(fragment_input_6.xy));
				fragment_unnamed_60.x = fragment_unnamed_288.x;
				fragment_unnamed_60.y = fragment_unnamed_288.y;
				float4 fragment_unnamed_293 = fragment_unnamed_60;
				float2 fragment_unnamed_297 = fragment_unnamed_293.xy * fragment_input_6.zw;
				fragment_unnamed_60.x = fragment_unnamed_297.x;
				fragment_unnamed_60.y = fragment_unnamed_297.y;
				float4 fragment_unnamed_302 = fragment_unnamed_60;
				float2 fragment_unnamed_306 = clamp(fragment_unnamed_302.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_60.x = fragment_unnamed_306.x;
				fragment_unnamed_60.y = fragment_unnamed_306.y;
				fragment_unnamed_60.x = fragment_unnamed_60.y * fragment_unnamed_60.x;
				fragment_unnamed_142 = (fragment_unnamed_9.w * fragment_unnamed_60.x) + (-0.001000000047497451305389404296875f);
				fragment_unnamed_9 *= fragment_unnamed_60.xxxx;
				fragment_output_0 = fragment_unnamed_9 * fragment_input_1.wwww;
				fragment_unnamed_336 = fragment_unnamed_142 < 0.0f;
				if ((int(fragment_unnamed_336) * (-1)) != 0)
				{
					discard;
				}
			}

			Fragment_Stage_Output frag(Fragment_Stage_Input stage_input)
			{
				fragment_input_0 = stage_input.fragment_input_0;
				fragment_input_1 = stage_input.fragment_input_1;
				fragment_input_2 = stage_input.fragment_input_2;
				fragment_input_3 = stage_input.fragment_input_3;
				fragment_input_4 = stage_input.fragment_input_4;
				fragment_input_5 = stage_input.fragment_input_5;
				fragment_input_6 = stage_input.fragment_input_6;
				frag_main();
				Fragment_Stage_Output stage_output;
				stage_output.fragment_output_0 = fragment_output_0;
				return stage_output;
			}

			#endif // defined(UNDERLAY_ON) && defined(UNITY_UI_ALPHACLIP) && defined(UNITY_UI_CLIP_RECT)


			ENDHLSL
		}
	}
	FallBack "TextMeshPro/Mobile/Distance Field"
	CustomEditor "TMPro.EditorUtilities.TMP_SDFShaderGUI"
}
