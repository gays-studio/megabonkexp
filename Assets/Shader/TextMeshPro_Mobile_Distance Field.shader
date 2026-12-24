Shader "TextMeshPro/Mobile/Distance Field"
{
	Properties
	{
		_FaceColor ("Face Color", Color) = (1,1,1,1)
		_FaceDilate ("Face Dilate", Range(-1, 1)) = 0
		_OutlineColor ("Outline Color", Color) = (0,0,0,1)
		_OutlineWidth ("Outline Thickness", Range(0, 1)) = 0
		_OutlineSoftness ("Outline Softness", Range(0, 1)) = 0
		_UnderlayColor ("Border Color", Color) = (0,0,0,0.5)
		_UnderlayOffsetX ("Border OffsetX", Range(-1, 1)) = 0
		_UnderlayOffsetY ("Border OffsetY", Range(-1, 1)) = 0
		_UnderlayDilate ("Border Dilate", Range(-1, 1)) = 0
		_UnderlaySoftness ("Border Softness", Range(0, 1)) = 0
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
			GpuProgramID 55499

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile _ OUTLINE_ON
			#pragma multi_compile _ UNDERLAY_ON
			#pragma multi_compile _ UNITY_UI_ALPHACLIP
			#pragma multi_compile _ UNITY_UI_CLIP_RECT


			#if !defined(OUTLINE_ON) && !defined(UNDERLAY_ON) && !defined(UNITY_UI_ALPHACLIP) && !defined(UNITY_UI_CLIP_RECT)

			float _VertexOffsetX;
			float _VertexOffsetY;
			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 _ScreenParams;
			float4x4 glstate_matrix_projection; // hlslcc_mtx4x4glstate_matrix_projection
			float _ScaleX;
			float _ScaleY;
			float _GradientScale;
			float _Sharpness;
			float _PerspectiveFilter;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float3 _WorldSpaceCameraPos;
			float _WeightNormal;
			float _WeightBold;
			float _FaceDilate;
			float _ScaleRatioA;
			float _OutlineSoftness;
			float _OutlineWidth;
			int _UIVertexColorAlwaysGammaSpace;
			float4 _FaceColor;
			float4 _OutlineColor;
			float4 _ClipRect;
			float _MaskSoftnessX;
			float _UIMaskSoftnessX;
			float _MaskSoftnessY;
			float _UIMaskSoftnessY;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 glstate_matrix_projection__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_input_1;
			static float3 vertex_input_2;
			static float4 vertex_input_3;
			static float4 vertex_output_0;
			static float4 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_output_4;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : TEXCOORD0; // in_TEXCOORD0
				float4 vertex_input_1 : POSITION0; // in_POSITION0
				float3 vertex_input_2 : NORMAL0; // in_NORMAL0
				float4 vertex_input_3 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float4 vertex_output_1 : COLOR1; // vs_COLOR1
				float4 vertex_output_2 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_3 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static bool vertex_unnamed_17;
			static float4 vertex_unnamed_31;
			static float3 vertex_unnamed_37;
			static float vertex_unnamed_46;
			static float4 vertex_unnamed_62;
			static float4 vertex_unnamed_75;
			static float4 vertex_unnamed_108;
			static float2 vertex_unnamed_137;
			static float2 vertex_unnamed_140;
			static float2 vertex_unnamed_149;
			static float vertex_unnamed_174;
			static float vertex_unnamed_196;
			static bool vertex_unnamed_211;
			static float4 vertex_unnamed_314;
			static float vertex_unnamed_448;
			static bool vertex_unnamed_568;
			static int vertex_unnamed_579;
			static int vertex_unnamed_582;
			static float4 vertex_unnamed_653;
			static bool3 vertex_unnamed_736;
			static float2 vertex_unnamed_888;

			void vert_main()
			{
				vertex_unnamed_9.x = 0.0f;
				vertex_unnamed_17 = vertex_unnamed_9.x >= vertex_input_0.w;
				vertex_unnamed_9.x = float(vertex_unnamed_17);
				vertex_unnamed_31 = vertex_input_1.zwxy;
				vertex_unnamed_37.x = vertex_unnamed_31.z + _VertexOffsetX;
				vertex_unnamed_46 = vertex_unnamed_31.w + _VertexOffsetY;
				vertex_unnamed_37.x = vertex_unnamed_37.x;
				vertex_unnamed_37.y = vertex_unnamed_46;
				vertex_unnamed_37.z = vertex_unnamed_31.x;
				vertex_unnamed_37 = vertex_unnamed_37;
				vertex_unnamed_62 = vertex_unnamed_37.xxxx * unity_ObjectToWorld__array[0];
				vertex_unnamed_75 = vertex_unnamed_37.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = vertex_unnamed_37.zzzz * unity_ObjectToWorld__array[2];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = unity_ObjectToWorld__array[3] * 1.0f.xxxx;
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = vertex_unnamed_62.xxxx * unity_MatrixVP__array[0];
				vertex_unnamed_108 = vertex_unnamed_62.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_108 = vertex_unnamed_62.zzzz * unity_MatrixVP__array[2];
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_62 = vertex_unnamed_62.wwww * unity_MatrixVP__array[3];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_62 = vertex_unnamed_62;
				vertex_unnamed_62 = vertex_unnamed_62;
				vertex_unnamed_137 = vertex_unnamed_62.ww;
				vertex_unnamed_140 = _ScreenParams.xx * glstate_matrix_projection__array[0].xy;
				vertex_unnamed_149 = _ScreenParams.yy * glstate_matrix_projection__array[1].xy;
				vertex_unnamed_140 += vertex_unnamed_149;
				vertex_unnamed_149 = -vertex_unnamed_140;
				vertex_unnamed_140 = max(vertex_unnamed_140, vertex_unnamed_149);
				vertex_unnamed_140 *= float2(_ScaleX, _ScaleY);
				vertex_unnamed_137 /= vertex_unnamed_140;
				vertex_unnamed_174 = dot(vertex_unnamed_137, vertex_unnamed_137);
				vertex_unnamed_174 = rsqrt(vertex_unnamed_174);
				vertex_unnamed_140.x = -vertex_input_0.w;
				vertex_unnamed_140.x = max(vertex_unnamed_140.x, vertex_input_0.w);
				vertex_unnamed_140.x *= _GradientScale;
				vertex_unnamed_196 = 1.0f;
				vertex_unnamed_196 += _Sharpness;
				vertex_unnamed_140.x = vertex_unnamed_196 * vertex_unnamed_140.x;
				vertex_unnamed_174 *= vertex_unnamed_140.x;
				vertex_unnamed_140.x = 0.0f;
				vertex_unnamed_211 = vertex_unnamed_140.x == glstate_matrix_projection__array[3].w;
				if (vertex_unnamed_211)
				{
					vertex_unnamed_140.x = -vertex_unnamed_174;
					vertex_unnamed_140.x = max(vertex_unnamed_174, vertex_unnamed_140.x);
					vertex_unnamed_196 = 1.0f;
					vertex_unnamed_149.x = -_PerspectiveFilter;
					vertex_unnamed_196 += vertex_unnamed_149.x;
					vertex_unnamed_140.x = vertex_unnamed_196 * vertex_unnamed_140.x;
					vertex_unnamed_75.x = vertex_input_2.x;
					vertex_unnamed_75.y = vertex_input_2.y;
					vertex_unnamed_75.z = vertex_input_2.z;
					vertex_unnamed_108.x = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[0].xyz);
					vertex_unnamed_108.y = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[1].xyz);
					vertex_unnamed_108.z = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[2].xyz);
					vertex_unnamed_196 = dot(vertex_unnamed_108.xyz, vertex_unnamed_108.xyz);
					vertex_unnamed_196 = rsqrt(vertex_unnamed_196);
					float3 vertex_unnamed_283 = vertex_unnamed_196.xxx * vertex_unnamed_108.xyz;
					vertex_unnamed_75.x = vertex_unnamed_283.x;
					vertex_unnamed_75.y = vertex_unnamed_283.y;
					vertex_unnamed_75.z = vertex_unnamed_283.z;
					vertex_unnamed_37.x = vertex_unnamed_37.x;
					vertex_unnamed_37.y = vertex_unnamed_37.y;
					float4 vertex_unnamed_296 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_296.xy.x;
					vertex_unnamed_31.y = vertex_unnamed_296.xy.y;
					float3 vertex_unnamed_307 = vertex_unnamed_37.xxx * unity_ObjectToWorld__array[0].xyz;
					vertex_unnamed_108.x = vertex_unnamed_307.x;
					vertex_unnamed_108.y = vertex_unnamed_307.y;
					vertex_unnamed_108.z = vertex_unnamed_307.z;
					float3 vertex_unnamed_320 = vertex_unnamed_37.yyy * unity_ObjectToWorld__array[1].xyz;
					vertex_unnamed_314.x = vertex_unnamed_320.x;
					vertex_unnamed_314.y = vertex_unnamed_320.y;
					vertex_unnamed_314.z = vertex_unnamed_320.z;
					float4 vertex_unnamed_327 = vertex_unnamed_108;
					float3 vertex_unnamed_331 = vertex_unnamed_327.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_331.x;
					vertex_unnamed_108.y = vertex_unnamed_331.y;
					vertex_unnamed_108.z = vertex_unnamed_331.z;
					float3 vertex_unnamed_343 = vertex_unnamed_31.xxx * unity_ObjectToWorld__array[2].xyz;
					vertex_unnamed_314.x = vertex_unnamed_343.x;
					vertex_unnamed_314.y = vertex_unnamed_343.y;
					vertex_unnamed_314.z = vertex_unnamed_343.z;
					float4 vertex_unnamed_350 = vertex_unnamed_108;
					float3 vertex_unnamed_354 = vertex_unnamed_350.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_354.x;
					vertex_unnamed_108.y = vertex_unnamed_354.y;
					vertex_unnamed_108.z = vertex_unnamed_354.z;
					float4 vertex_unnamed_361 = vertex_unnamed_31;
					float3 vertex_unnamed_366 = vertex_unnamed_361.yyy * unity_ObjectToWorld__array[3].xyz;
					vertex_unnamed_31.x = vertex_unnamed_366.x;
					vertex_unnamed_31.y = vertex_unnamed_366.y;
					vertex_unnamed_31.w = vertex_unnamed_366.z;
					float4 vertex_unnamed_373 = vertex_unnamed_31;
					float3 vertex_unnamed_377 = vertex_unnamed_373.xyw + vertex_unnamed_108.xyz;
					vertex_unnamed_31.x = vertex_unnamed_377.x;
					vertex_unnamed_31.y = vertex_unnamed_377.y;
					vertex_unnamed_31.w = vertex_unnamed_377.z;
					float4 vertex_unnamed_384 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_384.xyw.x;
					vertex_unnamed_31.y = vertex_unnamed_384.xyw.y;
					vertex_unnamed_31.w = vertex_unnamed_384.xyw.z;
					float4 vertex_unnamed_392 = vertex_unnamed_31;
					float3 vertex_unnamed_394 = -vertex_unnamed_392.xyw;
					vertex_unnamed_31.x = vertex_unnamed_394.x;
					vertex_unnamed_31.y = vertex_unnamed_394.y;
					vertex_unnamed_31.w = vertex_unnamed_394.z;
					float4 vertex_unnamed_401 = vertex_unnamed_31;
					float3 vertex_unnamed_406 = vertex_unnamed_401.xyw + _WorldSpaceCameraPos;
					vertex_unnamed_31.x = vertex_unnamed_406.x;
					vertex_unnamed_31.y = vertex_unnamed_406.y;
					vertex_unnamed_31.w = vertex_unnamed_406.z;
					float4 vertex_unnamed_413 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_413.xyw.x;
					vertex_unnamed_31.y = vertex_unnamed_413.xyw.y;
					vertex_unnamed_31.w = vertex_unnamed_413.xyw.z;
					vertex_unnamed_149.x = dot(vertex_unnamed_31.xyw, vertex_unnamed_31.xyw);
					vertex_unnamed_149.x = rsqrt(vertex_unnamed_149.x);
					float4 vertex_unnamed_431 = vertex_unnamed_31;
					float3 vertex_unnamed_435 = vertex_unnamed_431.xyw * vertex_unnamed_149.xxx;
					vertex_unnamed_31.x = vertex_unnamed_435.x;
					vertex_unnamed_31.y = vertex_unnamed_435.y;
					vertex_unnamed_31.w = vertex_unnamed_435.z;
					vertex_unnamed_31.x = dot(vertex_unnamed_75.xyz, vertex_unnamed_31.xyw);
					vertex_unnamed_448 = -vertex_unnamed_31.x;
					vertex_unnamed_31.x = max(vertex_unnamed_448, vertex_unnamed_31.x);
					vertex_unnamed_448 = -vertex_unnamed_140.x;
					vertex_unnamed_448 = vertex_unnamed_174 + vertex_unnamed_448;
					vertex_unnamed_31.x = vertex_unnamed_448 * vertex_unnamed_31.x;
					vertex_unnamed_174 = vertex_unnamed_31.x + vertex_unnamed_140.x;
				}
				vertex_unnamed_31.x = -_WeightNormal;
				vertex_unnamed_31.x += _WeightBold;
				vertex_unnamed_9.x *= vertex_unnamed_31.x;
				vertex_unnamed_9.x += _WeightNormal;
				vertex_unnamed_9.x /= 4.0f;
				vertex_unnamed_9.x += _FaceDilate;
				vertex_unnamed_9.x *= _ScaleRatioA;
				vertex_unnamed_9.x *= 0.5f;
				vertex_unnamed_31.x = 1.0f;
				vertex_unnamed_448 = _OutlineSoftness * _ScaleRatioA;
				vertex_unnamed_448 = vertex_unnamed_174 * vertex_unnamed_448;
				vertex_unnamed_31.x = vertex_unnamed_448 + vertex_unnamed_31.x;
				vertex_unnamed_31.x = vertex_unnamed_174 / vertex_unnamed_31.x;
				vertex_unnamed_9.x = -vertex_unnamed_9.x;
				vertex_unnamed_9.x += 0.5f;
				vertex_unnamed_9.x = vertex_unnamed_31.x * vertex_unnamed_9.x;
				vertex_unnamed_174 = -0.5f;
				vertex_unnamed_196 = vertex_unnamed_174 + vertex_unnamed_9.x;
				vertex_unnamed_9.x = _OutlineWidth * _ScaleRatioA;
				vertex_unnamed_9.x *= 0.5f;
				vertex_unnamed_9.x = vertex_unnamed_31.x * vertex_unnamed_9.x;
				int4 vertex_unnamed_574 = _UIVertexColorAlwaysGammaSpace.xxxx;
				vertex_unnamed_568 = any(bool4(int4(0, 0, 0, 0).x != vertex_unnamed_574.x, int4(0, 0, 0, 0).y != vertex_unnamed_574.y, int4(0, 0, 0, 0).z != vertex_unnamed_574.z, int4(0, 0, 0, 0).w != vertex_unnamed_574.w));
				vertex_unnamed_579 = 0;
				vertex_unnamed_579 = ~vertex_unnamed_579;
				vertex_unnamed_582 = vertex_unnamed_568 ? vertex_unnamed_579 : 0;
				if (vertex_unnamed_582 != 0)
				{
					vertex_unnamed_75.x = vertex_input_3.xyz.x;
					vertex_unnamed_75.y = vertex_input_3.xyz.y;
					vertex_unnamed_75.z = vertex_input_3.xyz.z;
					vertex_unnamed_108.x = 0.084971003234386444091796875f;
					vertex_unnamed_108.y = 0.084971003234386444091796875f;
					vertex_unnamed_108.z = 0.084971003234386444091796875f;
					float4 vertex_unnamed_605 = vertex_unnamed_108;
					float3 vertex_unnamed_607 = vertex_unnamed_75.xyz * vertex_unnamed_605.xyz;
					vertex_unnamed_108.x = vertex_unnamed_607.x;
					vertex_unnamed_108.y = vertex_unnamed_607.y;
					vertex_unnamed_108.z = vertex_unnamed_607.z;
					vertex_unnamed_314.x = 0.0001630290062166750431060791015625f;
					vertex_unnamed_314.y = 0.0001630290062166750431060791015625f;
					vertex_unnamed_314.z = 0.0001630290062166750431060791015625f;
					float4 vertex_unnamed_618 = vertex_unnamed_314;
					float3 vertex_unnamed_620 = -vertex_unnamed_618.xyz;
					vertex_unnamed_314.x = vertex_unnamed_620.x;
					vertex_unnamed_314.y = vertex_unnamed_620.y;
					vertex_unnamed_314.z = vertex_unnamed_620.z;
					float4 vertex_unnamed_627 = vertex_unnamed_108;
					float3 vertex_unnamed_631 = vertex_unnamed_627.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_631.x;
					vertex_unnamed_108.y = vertex_unnamed_631.y;
					vertex_unnamed_108.z = vertex_unnamed_631.z;
					vertex_unnamed_314.x = 0.26588499546051025390625f;
					vertex_unnamed_314.y = 0.26588499546051025390625f;
					vertex_unnamed_314.z = 0.26588499546051025390625f;
					float4 vertex_unnamed_644 = vertex_unnamed_314;
					float3 vertex_unnamed_646 = vertex_unnamed_75.xyz * vertex_unnamed_644.xyz;
					vertex_unnamed_314.x = vertex_unnamed_646.x;
					vertex_unnamed_314.y = vertex_unnamed_646.y;
					vertex_unnamed_314.z = vertex_unnamed_646.z;
					vertex_unnamed_653.x = 0.736584007740020751953125f;
					vertex_unnamed_653.y = 0.736584007740020751953125f;
					vertex_unnamed_653.z = 0.736584007740020751953125f;
					float4 vertex_unnamed_658 = vertex_unnamed_314;
					float3 vertex_unnamed_662 = vertex_unnamed_658.xyz + vertex_unnamed_653.xyz;
					vertex_unnamed_314.x = vertex_unnamed_662.x;
					vertex_unnamed_314.y = vertex_unnamed_662.y;
					vertex_unnamed_314.z = vertex_unnamed_662.z;
					float4 vertex_unnamed_671 = vertex_unnamed_314;
					float3 vertex_unnamed_673 = vertex_unnamed_75.xyz * vertex_unnamed_671.xyz;
					vertex_unnamed_314.x = vertex_unnamed_673.x;
					vertex_unnamed_314.y = vertex_unnamed_673.y;
					vertex_unnamed_314.z = vertex_unnamed_673.z;
					vertex_unnamed_653.x = 0.00980184040963649749755859375f;
					vertex_unnamed_653.y = 0.00980184040963649749755859375f;
					vertex_unnamed_653.z = 0.00980184040963649749755859375f;
					float4 vertex_unnamed_684 = vertex_unnamed_653;
					float3 vertex_unnamed_686 = -vertex_unnamed_684.xyz;
					vertex_unnamed_653.x = vertex_unnamed_686.x;
					vertex_unnamed_653.y = vertex_unnamed_686.y;
					vertex_unnamed_653.z = vertex_unnamed_686.z;
					float4 vertex_unnamed_693 = vertex_unnamed_314;
					float3 vertex_unnamed_697 = vertex_unnamed_693.xyz + vertex_unnamed_653.xyz;
					vertex_unnamed_314.x = vertex_unnamed_697.x;
					vertex_unnamed_314.y = vertex_unnamed_697.y;
					vertex_unnamed_314.z = vertex_unnamed_697.z;
					float4 vertex_unnamed_706 = vertex_unnamed_314;
					float3 vertex_unnamed_708 = vertex_unnamed_75.xyz * vertex_unnamed_706.xyz;
					vertex_unnamed_314.x = vertex_unnamed_708.x;
					vertex_unnamed_314.y = vertex_unnamed_708.y;
					vertex_unnamed_314.z = vertex_unnamed_708.z;
					vertex_unnamed_653.x = 0.0031969700939953327178955078125f;
					vertex_unnamed_653.y = 0.0031969700939953327178955078125f;
					vertex_unnamed_653.z = 0.0031969700939953327178955078125f;
					float4 vertex_unnamed_719 = vertex_unnamed_314;
					float3 vertex_unnamed_723 = vertex_unnamed_719.xyz + vertex_unnamed_653.xyz;
					vertex_unnamed_314.x = vertex_unnamed_723.x;
					vertex_unnamed_314.y = vertex_unnamed_723.y;
					vertex_unnamed_314.z = vertex_unnamed_723.z;
					vertex_unnamed_653.x = 0.07254900038242340087890625f;
					vertex_unnamed_653.y = 0.07254900038242340087890625f;
					vertex_unnamed_653.z = 0.07254900038242340087890625f;
					vertex_unnamed_736 = bool4(vertex_unnamed_75.xyzx.x < vertex_unnamed_653.xyzx.x, vertex_unnamed_75.xyzx.y < vertex_unnamed_653.xyzx.y, vertex_unnamed_75.xyzx.z < vertex_unnamed_653.xyzx.z, vertex_unnamed_75.xyzx.w < vertex_unnamed_653.xyzx.w).xyz;
					float vertex_unnamed_746;
					if (vertex_unnamed_736.x)
					{
						vertex_unnamed_746 = vertex_unnamed_108.x;
					}
					else
					{
						vertex_unnamed_746 = vertex_unnamed_314.x;
					}
					vertex_unnamed_75.x = vertex_unnamed_746;
					float vertex_unnamed_758;
					if (vertex_unnamed_736.y)
					{
						vertex_unnamed_758 = vertex_unnamed_108.y;
					}
					else
					{
						vertex_unnamed_758 = vertex_unnamed_314.y;
					}
					vertex_unnamed_75.y = vertex_unnamed_758;
					float vertex_unnamed_770;
					if (vertex_unnamed_736.z)
					{
						vertex_unnamed_770 = vertex_unnamed_108.z;
					}
					else
					{
						vertex_unnamed_770 = vertex_unnamed_314.z;
					}
					vertex_unnamed_75.z = vertex_unnamed_770;
					float4 vertex_unnamed_780 = vertex_unnamed_75;
					vertex_unnamed_75.x = vertex_unnamed_780.xyz.x;
					vertex_unnamed_75.y = vertex_unnamed_780.xyz.y;
					vertex_unnamed_75.z = vertex_unnamed_780.xyz.z;
				}
				else
				{
					vertex_unnamed_75.x = vertex_input_3.xyz.x;
					vertex_unnamed_75.y = vertex_input_3.xyz.y;
					vertex_unnamed_75.z = vertex_input_3.xyz.z;
				}
				vertex_unnamed_75.w = vertex_input_3.w;
				vertex_unnamed_108 = vertex_unnamed_75 * _FaceColor;
				float4 vertex_unnamed_804 = vertex_unnamed_108;
				float4 vertex_unnamed_806 = vertex_unnamed_108;
				float3 vertex_unnamed_808 = vertex_unnamed_804.www * vertex_unnamed_806.xyz;
				vertex_unnamed_108.x = vertex_unnamed_808.x;
				vertex_unnamed_108.y = vertex_unnamed_808.y;
				vertex_unnamed_108.z = vertex_unnamed_808.z;
				vertex_unnamed_314 = _OutlineColor.wxyz;
				vertex_unnamed_75.w *= vertex_unnamed_314.x;
				float4 vertex_unnamed_824 = vertex_unnamed_75;
				float3 vertex_unnamed_828 = vertex_unnamed_824.www * vertex_unnamed_314.yzw;
				vertex_unnamed_75.x = vertex_unnamed_828.x;
				vertex_unnamed_75.y = vertex_unnamed_828.y;
				vertex_unnamed_75.z = vertex_unnamed_828.z;
				vertex_unnamed_174 = 2.0f;
				vertex_unnamed_174 *= vertex_unnamed_9.x;
				vertex_unnamed_174 = min(vertex_unnamed_174, 1.0f);
				vertex_unnamed_174 = sqrt(vertex_unnamed_174);
				vertex_unnamed_314 = -vertex_unnamed_108;
				vertex_unnamed_75 += vertex_unnamed_314;
				vertex_unnamed_75 = vertex_unnamed_174.xxxx * vertex_unnamed_75;
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_314 = max(_ClipRect, (-20000000000.0f).xxxx);
				vertex_unnamed_314 = min(vertex_unnamed_314, 20000000000.0f.xxxx);
				vertex_unnamed_149 = -vertex_unnamed_314.xy;
				vertex_unnamed_149 += vertex_unnamed_37.xy;
				float2 vertex_unnamed_874 = -vertex_unnamed_314.xy;
				vertex_unnamed_653.x = vertex_unnamed_874.x;
				vertex_unnamed_653.y = vertex_unnamed_874.y;
				float4 vertex_unnamed_881 = vertex_unnamed_653;
				float2 vertex_unnamed_883 = vertex_unnamed_314.zw + vertex_unnamed_881.xy;
				vertex_unnamed_653.x = vertex_unnamed_883.x;
				vertex_unnamed_653.y = vertex_unnamed_883.y;
				vertex_unnamed_888 = vertex_unnamed_149 / vertex_unnamed_653.xy;
				vertex_unnamed_62 = vertex_unnamed_62;
				float4 vertex_unnamed_894 = vertex_unnamed_108;
				vertex_unnamed_108.x = vertex_unnamed_894.xyz.x;
				vertex_unnamed_108.y = vertex_unnamed_894.xyz.y;
				vertex_unnamed_108.z = vertex_unnamed_894.xyz.z;
				vertex_unnamed_108.w = vertex_unnamed_108.w;
				vertex_unnamed_75 = vertex_unnamed_75;
				vertex_unnamed_653.x = vertex_input_0.xy.x;
				vertex_unnamed_653.y = vertex_input_0.xy.y;
				vertex_unnamed_653.z = vertex_unnamed_888.x;
				vertex_unnamed_653.w = vertex_unnamed_888.y;
				vertex_unnamed_174 = -vertex_unnamed_9.x;
				vertex_unnamed_31.y = vertex_unnamed_174 + vertex_unnamed_196;
				vertex_unnamed_31.z = vertex_unnamed_9.x + vertex_unnamed_196;
				vertex_unnamed_31.x = vertex_unnamed_31.x;
				vertex_unnamed_31.w = vertex_unnamed_196;
				vertex_unnamed_149.x = max(_MaskSoftnessX, _UIMaskSoftnessX);
				vertex_unnamed_149.y = max(_MaskSoftnessY, _UIMaskSoftnessY);
				vertex_unnamed_9.x = 2.0f;
				vertex_unnamed_9.w = 2.0f;
				float4 vertex_unnamed_951 = vertex_unnamed_9;
				float2 vertex_unnamed_955 = vertex_unnamed_951.xw * vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_955.x;
				vertex_unnamed_9.w = vertex_unnamed_955.y;
				float2 vertex_unnamed_962 = -vertex_unnamed_314.xy;
				vertex_unnamed_37.x = vertex_unnamed_962.x;
				vertex_unnamed_37.y = vertex_unnamed_962.y;
				float4 vertex_unnamed_967 = vertex_unnamed_9;
				float2 vertex_unnamed_971 = vertex_unnamed_967.xw + vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_971.x;
				vertex_unnamed_9.w = vertex_unnamed_971.y;
				float2 vertex_unnamed_978 = -vertex_unnamed_314.zw;
				vertex_unnamed_37.x = vertex_unnamed_978.x;
				vertex_unnamed_37.y = vertex_unnamed_978.y;
				float2 vertex_unnamed_987 = vertex_unnamed_9.xw + vertex_unnamed_37.xy;
				vertex_unnamed_314.x = vertex_unnamed_987.x;
				vertex_unnamed_314.y = vertex_unnamed_987.y;
				vertex_unnamed_9.x = 0.25f;
				vertex_unnamed_9.w = 0.25f;
				float4 vertex_unnamed_996 = vertex_unnamed_9;
				float2 vertex_unnamed_998 = vertex_unnamed_149 * vertex_unnamed_996.xw;
				vertex_unnamed_9.x = vertex_unnamed_998.x;
				vertex_unnamed_9.w = vertex_unnamed_998.y;
				float4 vertex_unnamed_1004 = vertex_unnamed_9;
				float2 vertex_unnamed_1006 = vertex_unnamed_137 + vertex_unnamed_1004.xw;
				vertex_unnamed_9.x = vertex_unnamed_1006.x;
				vertex_unnamed_9.y = vertex_unnamed_1006.y;
				float2 vertex_unnamed_1014 = 0.25f.xx / vertex_unnamed_9.xy;
				vertex_unnamed_314.z = vertex_unnamed_1014.x;
				vertex_unnamed_314.w = vertex_unnamed_1014.y;
				gl_Position = vertex_unnamed_62;
				vertex_output_0 = vertex_unnamed_108;
				vertex_output_1 = vertex_unnamed_75;
				vertex_output_2 = vertex_unnamed_653;
				vertex_output_3 = vertex_unnamed_31;
				vertex_output_4 = vertex_unnamed_314;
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

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vertex_input_2 = stage_input.vertex_input_2;
				vertex_input_3 = stage_input.vertex_input_3;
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


			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float4 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_input_2;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_2 : COLOR0; // vs_COLOR0
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float fragment_unnamed_36;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0.xy);
				fragment_unnamed_9.x = fragment_input_1.x;
				fragment_unnamed_9.x *= fragment_unnamed_9.w;
				fragment_unnamed_36 = -fragment_input_1.w;
				fragment_unnamed_9.x = fragment_unnamed_36 + fragment_unnamed_9.x;
				fragment_unnamed_9.x = max(fragment_unnamed_9.x, 0.0f);
				fragment_unnamed_9.x = min(fragment_unnamed_9.x, 1.0f);
				fragment_unnamed_9 = fragment_unnamed_9.xxxx * fragment_input_2;
				fragment_output_0 = fragment_unnamed_9;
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

			#endif // !defined(OUTLINE_ON) && !defined(UNDERLAY_ON) && !defined(UNITY_UI_ALPHACLIP) && !defined(UNITY_UI_CLIP_RECT)


			#if defined(OUTLINE_ON) && !defined(UNDERLAY_ON) && !defined(UNITY_UI_ALPHACLIP) && !defined(UNITY_UI_CLIP_RECT)

			float _VertexOffsetX;
			float _VertexOffsetY;
			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 _ScreenParams;
			float4x4 glstate_matrix_projection; // hlslcc_mtx4x4glstate_matrix_projection
			float _ScaleX;
			float _ScaleY;
			float _GradientScale;
			float _Sharpness;
			float _PerspectiveFilter;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float3 _WorldSpaceCameraPos;
			float _WeightNormal;
			float _WeightBold;
			float _FaceDilate;
			float _ScaleRatioA;
			float _OutlineSoftness;
			float _OutlineWidth;
			int _UIVertexColorAlwaysGammaSpace;
			float4 _FaceColor;
			float4 _OutlineColor;
			float4 _ClipRect;
			float _MaskSoftnessX;
			float _UIMaskSoftnessX;
			float _MaskSoftnessY;
			float _UIMaskSoftnessY;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 glstate_matrix_projection__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_input_1;
			static float3 vertex_input_2;
			static float4 vertex_input_3;
			static float4 vertex_output_0;
			static float4 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_output_4;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : TEXCOORD0; // in_TEXCOORD0
				float4 vertex_input_1 : POSITION0; // in_POSITION0
				float3 vertex_input_2 : NORMAL0; // in_NORMAL0
				float4 vertex_input_3 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float4 vertex_output_1 : COLOR1; // vs_COLOR1
				float4 vertex_output_2 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_3 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static bool vertex_unnamed_17;
			static float4 vertex_unnamed_31;
			static float3 vertex_unnamed_37;
			static float vertex_unnamed_46;
			static float4 vertex_unnamed_62;
			static float4 vertex_unnamed_75;
			static float4 vertex_unnamed_108;
			static float2 vertex_unnamed_137;
			static float2 vertex_unnamed_140;
			static float2 vertex_unnamed_149;
			static float vertex_unnamed_174;
			static float vertex_unnamed_196;
			static bool vertex_unnamed_211;
			static float4 vertex_unnamed_314;
			static float vertex_unnamed_448;
			static bool vertex_unnamed_568;
			static int vertex_unnamed_579;
			static int vertex_unnamed_582;
			static float4 vertex_unnamed_653;
			static bool3 vertex_unnamed_736;
			static float2 vertex_unnamed_888;

			void vert_main()
			{
				vertex_unnamed_9.x = 0.0f;
				vertex_unnamed_17 = vertex_unnamed_9.x >= vertex_input_0.w;
				vertex_unnamed_9.x = float(vertex_unnamed_17);
				vertex_unnamed_31 = vertex_input_1.zwxy;
				vertex_unnamed_37.x = vertex_unnamed_31.z + _VertexOffsetX;
				vertex_unnamed_46 = vertex_unnamed_31.w + _VertexOffsetY;
				vertex_unnamed_37.x = vertex_unnamed_37.x;
				vertex_unnamed_37.y = vertex_unnamed_46;
				vertex_unnamed_37.z = vertex_unnamed_31.x;
				vertex_unnamed_37 = vertex_unnamed_37;
				vertex_unnamed_62 = vertex_unnamed_37.xxxx * unity_ObjectToWorld__array[0];
				vertex_unnamed_75 = vertex_unnamed_37.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = vertex_unnamed_37.zzzz * unity_ObjectToWorld__array[2];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = unity_ObjectToWorld__array[3] * 1.0f.xxxx;
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = vertex_unnamed_62.xxxx * unity_MatrixVP__array[0];
				vertex_unnamed_108 = vertex_unnamed_62.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_108 = vertex_unnamed_62.zzzz * unity_MatrixVP__array[2];
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_62 = vertex_unnamed_62.wwww * unity_MatrixVP__array[3];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_62 = vertex_unnamed_62;
				vertex_unnamed_62 = vertex_unnamed_62;
				vertex_unnamed_137 = vertex_unnamed_62.ww;
				vertex_unnamed_140 = _ScreenParams.xx * glstate_matrix_projection__array[0].xy;
				vertex_unnamed_149 = _ScreenParams.yy * glstate_matrix_projection__array[1].xy;
				vertex_unnamed_140 += vertex_unnamed_149;
				vertex_unnamed_149 = -vertex_unnamed_140;
				vertex_unnamed_140 = max(vertex_unnamed_140, vertex_unnamed_149);
				vertex_unnamed_140 *= float2(_ScaleX, _ScaleY);
				vertex_unnamed_137 /= vertex_unnamed_140;
				vertex_unnamed_174 = dot(vertex_unnamed_137, vertex_unnamed_137);
				vertex_unnamed_174 = rsqrt(vertex_unnamed_174);
				vertex_unnamed_140.x = -vertex_input_0.w;
				vertex_unnamed_140.x = max(vertex_unnamed_140.x, vertex_input_0.w);
				vertex_unnamed_140.x *= _GradientScale;
				vertex_unnamed_196 = 1.0f;
				vertex_unnamed_196 += _Sharpness;
				vertex_unnamed_140.x = vertex_unnamed_196 * vertex_unnamed_140.x;
				vertex_unnamed_174 *= vertex_unnamed_140.x;
				vertex_unnamed_140.x = 0.0f;
				vertex_unnamed_211 = vertex_unnamed_140.x == glstate_matrix_projection__array[3].w;
				if (vertex_unnamed_211)
				{
					vertex_unnamed_140.x = -vertex_unnamed_174;
					vertex_unnamed_140.x = max(vertex_unnamed_174, vertex_unnamed_140.x);
					vertex_unnamed_196 = 1.0f;
					vertex_unnamed_149.x = -_PerspectiveFilter;
					vertex_unnamed_196 += vertex_unnamed_149.x;
					vertex_unnamed_140.x = vertex_unnamed_196 * vertex_unnamed_140.x;
					vertex_unnamed_75.x = vertex_input_2.x;
					vertex_unnamed_75.y = vertex_input_2.y;
					vertex_unnamed_75.z = vertex_input_2.z;
					vertex_unnamed_108.x = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[0].xyz);
					vertex_unnamed_108.y = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[1].xyz);
					vertex_unnamed_108.z = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[2].xyz);
					vertex_unnamed_196 = dot(vertex_unnamed_108.xyz, vertex_unnamed_108.xyz);
					vertex_unnamed_196 = rsqrt(vertex_unnamed_196);
					float3 vertex_unnamed_283 = vertex_unnamed_196.xxx * vertex_unnamed_108.xyz;
					vertex_unnamed_75.x = vertex_unnamed_283.x;
					vertex_unnamed_75.y = vertex_unnamed_283.y;
					vertex_unnamed_75.z = vertex_unnamed_283.z;
					vertex_unnamed_37.x = vertex_unnamed_37.x;
					vertex_unnamed_37.y = vertex_unnamed_37.y;
					float4 vertex_unnamed_296 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_296.xy.x;
					vertex_unnamed_31.y = vertex_unnamed_296.xy.y;
					float3 vertex_unnamed_307 = vertex_unnamed_37.xxx * unity_ObjectToWorld__array[0].xyz;
					vertex_unnamed_108.x = vertex_unnamed_307.x;
					vertex_unnamed_108.y = vertex_unnamed_307.y;
					vertex_unnamed_108.z = vertex_unnamed_307.z;
					float3 vertex_unnamed_320 = vertex_unnamed_37.yyy * unity_ObjectToWorld__array[1].xyz;
					vertex_unnamed_314.x = vertex_unnamed_320.x;
					vertex_unnamed_314.y = vertex_unnamed_320.y;
					vertex_unnamed_314.z = vertex_unnamed_320.z;
					float4 vertex_unnamed_327 = vertex_unnamed_108;
					float3 vertex_unnamed_331 = vertex_unnamed_327.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_331.x;
					vertex_unnamed_108.y = vertex_unnamed_331.y;
					vertex_unnamed_108.z = vertex_unnamed_331.z;
					float3 vertex_unnamed_343 = vertex_unnamed_31.xxx * unity_ObjectToWorld__array[2].xyz;
					vertex_unnamed_314.x = vertex_unnamed_343.x;
					vertex_unnamed_314.y = vertex_unnamed_343.y;
					vertex_unnamed_314.z = vertex_unnamed_343.z;
					float4 vertex_unnamed_350 = vertex_unnamed_108;
					float3 vertex_unnamed_354 = vertex_unnamed_350.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_354.x;
					vertex_unnamed_108.y = vertex_unnamed_354.y;
					vertex_unnamed_108.z = vertex_unnamed_354.z;
					float4 vertex_unnamed_361 = vertex_unnamed_31;
					float3 vertex_unnamed_366 = vertex_unnamed_361.yyy * unity_ObjectToWorld__array[3].xyz;
					vertex_unnamed_31.x = vertex_unnamed_366.x;
					vertex_unnamed_31.y = vertex_unnamed_366.y;
					vertex_unnamed_31.w = vertex_unnamed_366.z;
					float4 vertex_unnamed_373 = vertex_unnamed_31;
					float3 vertex_unnamed_377 = vertex_unnamed_373.xyw + vertex_unnamed_108.xyz;
					vertex_unnamed_31.x = vertex_unnamed_377.x;
					vertex_unnamed_31.y = vertex_unnamed_377.y;
					vertex_unnamed_31.w = vertex_unnamed_377.z;
					float4 vertex_unnamed_384 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_384.xyw.x;
					vertex_unnamed_31.y = vertex_unnamed_384.xyw.y;
					vertex_unnamed_31.w = vertex_unnamed_384.xyw.z;
					float4 vertex_unnamed_392 = vertex_unnamed_31;
					float3 vertex_unnamed_394 = -vertex_unnamed_392.xyw;
					vertex_unnamed_31.x = vertex_unnamed_394.x;
					vertex_unnamed_31.y = vertex_unnamed_394.y;
					vertex_unnamed_31.w = vertex_unnamed_394.z;
					float4 vertex_unnamed_401 = vertex_unnamed_31;
					float3 vertex_unnamed_406 = vertex_unnamed_401.xyw + _WorldSpaceCameraPos;
					vertex_unnamed_31.x = vertex_unnamed_406.x;
					vertex_unnamed_31.y = vertex_unnamed_406.y;
					vertex_unnamed_31.w = vertex_unnamed_406.z;
					float4 vertex_unnamed_413 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_413.xyw.x;
					vertex_unnamed_31.y = vertex_unnamed_413.xyw.y;
					vertex_unnamed_31.w = vertex_unnamed_413.xyw.z;
					vertex_unnamed_149.x = dot(vertex_unnamed_31.xyw, vertex_unnamed_31.xyw);
					vertex_unnamed_149.x = rsqrt(vertex_unnamed_149.x);
					float4 vertex_unnamed_431 = vertex_unnamed_31;
					float3 vertex_unnamed_435 = vertex_unnamed_431.xyw * vertex_unnamed_149.xxx;
					vertex_unnamed_31.x = vertex_unnamed_435.x;
					vertex_unnamed_31.y = vertex_unnamed_435.y;
					vertex_unnamed_31.w = vertex_unnamed_435.z;
					vertex_unnamed_31.x = dot(vertex_unnamed_75.xyz, vertex_unnamed_31.xyw);
					vertex_unnamed_448 = -vertex_unnamed_31.x;
					vertex_unnamed_31.x = max(vertex_unnamed_448, vertex_unnamed_31.x);
					vertex_unnamed_448 = -vertex_unnamed_140.x;
					vertex_unnamed_448 = vertex_unnamed_174 + vertex_unnamed_448;
					vertex_unnamed_31.x = vertex_unnamed_448 * vertex_unnamed_31.x;
					vertex_unnamed_174 = vertex_unnamed_31.x + vertex_unnamed_140.x;
				}
				vertex_unnamed_31.x = -_WeightNormal;
				vertex_unnamed_31.x += _WeightBold;
				vertex_unnamed_9.x *= vertex_unnamed_31.x;
				vertex_unnamed_9.x += _WeightNormal;
				vertex_unnamed_9.x /= 4.0f;
				vertex_unnamed_9.x += _FaceDilate;
				vertex_unnamed_9.x *= _ScaleRatioA;
				vertex_unnamed_9.x *= 0.5f;
				vertex_unnamed_31.x = 1.0f;
				vertex_unnamed_448 = _OutlineSoftness * _ScaleRatioA;
				vertex_unnamed_448 = vertex_unnamed_174 * vertex_unnamed_448;
				vertex_unnamed_31.x = vertex_unnamed_448 + vertex_unnamed_31.x;
				vertex_unnamed_31.x = vertex_unnamed_174 / vertex_unnamed_31.x;
				vertex_unnamed_9.x = -vertex_unnamed_9.x;
				vertex_unnamed_9.x += 0.5f;
				vertex_unnamed_9.x = vertex_unnamed_31.x * vertex_unnamed_9.x;
				vertex_unnamed_174 = -0.5f;
				vertex_unnamed_196 = vertex_unnamed_174 + vertex_unnamed_9.x;
				vertex_unnamed_9.x = _OutlineWidth * _ScaleRatioA;
				vertex_unnamed_9.x *= 0.5f;
				vertex_unnamed_9.x = vertex_unnamed_31.x * vertex_unnamed_9.x;
				int4 vertex_unnamed_574 = _UIVertexColorAlwaysGammaSpace.xxxx;
				vertex_unnamed_568 = any(bool4(int4(0, 0, 0, 0).x != vertex_unnamed_574.x, int4(0, 0, 0, 0).y != vertex_unnamed_574.y, int4(0, 0, 0, 0).z != vertex_unnamed_574.z, int4(0, 0, 0, 0).w != vertex_unnamed_574.w));
				vertex_unnamed_579 = 0;
				vertex_unnamed_579 = ~vertex_unnamed_579;
				vertex_unnamed_582 = vertex_unnamed_568 ? vertex_unnamed_579 : 0;
				if (vertex_unnamed_582 != 0)
				{
					vertex_unnamed_75.x = vertex_input_3.xyz.x;
					vertex_unnamed_75.y = vertex_input_3.xyz.y;
					vertex_unnamed_75.z = vertex_input_3.xyz.z;
					vertex_unnamed_108.x = 0.084971003234386444091796875f;
					vertex_unnamed_108.y = 0.084971003234386444091796875f;
					vertex_unnamed_108.z = 0.084971003234386444091796875f;
					float4 vertex_unnamed_605 = vertex_unnamed_108;
					float3 vertex_unnamed_607 = vertex_unnamed_75.xyz * vertex_unnamed_605.xyz;
					vertex_unnamed_108.x = vertex_unnamed_607.x;
					vertex_unnamed_108.y = vertex_unnamed_607.y;
					vertex_unnamed_108.z = vertex_unnamed_607.z;
					vertex_unnamed_314.x = 0.0001630290062166750431060791015625f;
					vertex_unnamed_314.y = 0.0001630290062166750431060791015625f;
					vertex_unnamed_314.z = 0.0001630290062166750431060791015625f;
					float4 vertex_unnamed_618 = vertex_unnamed_314;
					float3 vertex_unnamed_620 = -vertex_unnamed_618.xyz;
					vertex_unnamed_314.x = vertex_unnamed_620.x;
					vertex_unnamed_314.y = vertex_unnamed_620.y;
					vertex_unnamed_314.z = vertex_unnamed_620.z;
					float4 vertex_unnamed_627 = vertex_unnamed_108;
					float3 vertex_unnamed_631 = vertex_unnamed_627.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_631.x;
					vertex_unnamed_108.y = vertex_unnamed_631.y;
					vertex_unnamed_108.z = vertex_unnamed_631.z;
					vertex_unnamed_314.x = 0.26588499546051025390625f;
					vertex_unnamed_314.y = 0.26588499546051025390625f;
					vertex_unnamed_314.z = 0.26588499546051025390625f;
					float4 vertex_unnamed_644 = vertex_unnamed_314;
					float3 vertex_unnamed_646 = vertex_unnamed_75.xyz * vertex_unnamed_644.xyz;
					vertex_unnamed_314.x = vertex_unnamed_646.x;
					vertex_unnamed_314.y = vertex_unnamed_646.y;
					vertex_unnamed_314.z = vertex_unnamed_646.z;
					vertex_unnamed_653.x = 0.736584007740020751953125f;
					vertex_unnamed_653.y = 0.736584007740020751953125f;
					vertex_unnamed_653.z = 0.736584007740020751953125f;
					float4 vertex_unnamed_658 = vertex_unnamed_314;
					float3 vertex_unnamed_662 = vertex_unnamed_658.xyz + vertex_unnamed_653.xyz;
					vertex_unnamed_314.x = vertex_unnamed_662.x;
					vertex_unnamed_314.y = vertex_unnamed_662.y;
					vertex_unnamed_314.z = vertex_unnamed_662.z;
					float4 vertex_unnamed_671 = vertex_unnamed_314;
					float3 vertex_unnamed_673 = vertex_unnamed_75.xyz * vertex_unnamed_671.xyz;
					vertex_unnamed_314.x = vertex_unnamed_673.x;
					vertex_unnamed_314.y = vertex_unnamed_673.y;
					vertex_unnamed_314.z = vertex_unnamed_673.z;
					vertex_unnamed_653.x = 0.00980184040963649749755859375f;
					vertex_unnamed_653.y = 0.00980184040963649749755859375f;
					vertex_unnamed_653.z = 0.00980184040963649749755859375f;
					float4 vertex_unnamed_684 = vertex_unnamed_653;
					float3 vertex_unnamed_686 = -vertex_unnamed_684.xyz;
					vertex_unnamed_653.x = vertex_unnamed_686.x;
					vertex_unnamed_653.y = vertex_unnamed_686.y;
					vertex_unnamed_653.z = vertex_unnamed_686.z;
					float4 vertex_unnamed_693 = vertex_unnamed_314;
					float3 vertex_unnamed_697 = vertex_unnamed_693.xyz + vertex_unnamed_653.xyz;
					vertex_unnamed_314.x = vertex_unnamed_697.x;
					vertex_unnamed_314.y = vertex_unnamed_697.y;
					vertex_unnamed_314.z = vertex_unnamed_697.z;
					float4 vertex_unnamed_706 = vertex_unnamed_314;
					float3 vertex_unnamed_708 = vertex_unnamed_75.xyz * vertex_unnamed_706.xyz;
					vertex_unnamed_314.x = vertex_unnamed_708.x;
					vertex_unnamed_314.y = vertex_unnamed_708.y;
					vertex_unnamed_314.z = vertex_unnamed_708.z;
					vertex_unnamed_653.x = 0.0031969700939953327178955078125f;
					vertex_unnamed_653.y = 0.0031969700939953327178955078125f;
					vertex_unnamed_653.z = 0.0031969700939953327178955078125f;
					float4 vertex_unnamed_719 = vertex_unnamed_314;
					float3 vertex_unnamed_723 = vertex_unnamed_719.xyz + vertex_unnamed_653.xyz;
					vertex_unnamed_314.x = vertex_unnamed_723.x;
					vertex_unnamed_314.y = vertex_unnamed_723.y;
					vertex_unnamed_314.z = vertex_unnamed_723.z;
					vertex_unnamed_653.x = 0.07254900038242340087890625f;
					vertex_unnamed_653.y = 0.07254900038242340087890625f;
					vertex_unnamed_653.z = 0.07254900038242340087890625f;
					vertex_unnamed_736 = bool4(vertex_unnamed_75.xyzx.x < vertex_unnamed_653.xyzx.x, vertex_unnamed_75.xyzx.y < vertex_unnamed_653.xyzx.y, vertex_unnamed_75.xyzx.z < vertex_unnamed_653.xyzx.z, vertex_unnamed_75.xyzx.w < vertex_unnamed_653.xyzx.w).xyz;
					float vertex_unnamed_746;
					if (vertex_unnamed_736.x)
					{
						vertex_unnamed_746 = vertex_unnamed_108.x;
					}
					else
					{
						vertex_unnamed_746 = vertex_unnamed_314.x;
					}
					vertex_unnamed_75.x = vertex_unnamed_746;
					float vertex_unnamed_758;
					if (vertex_unnamed_736.y)
					{
						vertex_unnamed_758 = vertex_unnamed_108.y;
					}
					else
					{
						vertex_unnamed_758 = vertex_unnamed_314.y;
					}
					vertex_unnamed_75.y = vertex_unnamed_758;
					float vertex_unnamed_770;
					if (vertex_unnamed_736.z)
					{
						vertex_unnamed_770 = vertex_unnamed_108.z;
					}
					else
					{
						vertex_unnamed_770 = vertex_unnamed_314.z;
					}
					vertex_unnamed_75.z = vertex_unnamed_770;
					float4 vertex_unnamed_780 = vertex_unnamed_75;
					vertex_unnamed_75.x = vertex_unnamed_780.xyz.x;
					vertex_unnamed_75.y = vertex_unnamed_780.xyz.y;
					vertex_unnamed_75.z = vertex_unnamed_780.xyz.z;
				}
				else
				{
					vertex_unnamed_75.x = vertex_input_3.xyz.x;
					vertex_unnamed_75.y = vertex_input_3.xyz.y;
					vertex_unnamed_75.z = vertex_input_3.xyz.z;
				}
				vertex_unnamed_75.w = vertex_input_3.w;
				vertex_unnamed_108 = vertex_unnamed_75 * _FaceColor;
				float4 vertex_unnamed_804 = vertex_unnamed_108;
				float4 vertex_unnamed_806 = vertex_unnamed_108;
				float3 vertex_unnamed_808 = vertex_unnamed_804.www * vertex_unnamed_806.xyz;
				vertex_unnamed_108.x = vertex_unnamed_808.x;
				vertex_unnamed_108.y = vertex_unnamed_808.y;
				vertex_unnamed_108.z = vertex_unnamed_808.z;
				vertex_unnamed_314 = _OutlineColor.wxyz;
				vertex_unnamed_75.w *= vertex_unnamed_314.x;
				float4 vertex_unnamed_824 = vertex_unnamed_75;
				float3 vertex_unnamed_828 = vertex_unnamed_824.www * vertex_unnamed_314.yzw;
				vertex_unnamed_75.x = vertex_unnamed_828.x;
				vertex_unnamed_75.y = vertex_unnamed_828.y;
				vertex_unnamed_75.z = vertex_unnamed_828.z;
				vertex_unnamed_174 = 2.0f;
				vertex_unnamed_174 *= vertex_unnamed_9.x;
				vertex_unnamed_174 = min(vertex_unnamed_174, 1.0f);
				vertex_unnamed_174 = sqrt(vertex_unnamed_174);
				vertex_unnamed_314 = -vertex_unnamed_108;
				vertex_unnamed_75 += vertex_unnamed_314;
				vertex_unnamed_75 = vertex_unnamed_174.xxxx * vertex_unnamed_75;
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_314 = max(_ClipRect, (-20000000000.0f).xxxx);
				vertex_unnamed_314 = min(vertex_unnamed_314, 20000000000.0f.xxxx);
				vertex_unnamed_149 = -vertex_unnamed_314.xy;
				vertex_unnamed_149 += vertex_unnamed_37.xy;
				float2 vertex_unnamed_874 = -vertex_unnamed_314.xy;
				vertex_unnamed_653.x = vertex_unnamed_874.x;
				vertex_unnamed_653.y = vertex_unnamed_874.y;
				float4 vertex_unnamed_881 = vertex_unnamed_653;
				float2 vertex_unnamed_883 = vertex_unnamed_314.zw + vertex_unnamed_881.xy;
				vertex_unnamed_653.x = vertex_unnamed_883.x;
				vertex_unnamed_653.y = vertex_unnamed_883.y;
				vertex_unnamed_888 = vertex_unnamed_149 / vertex_unnamed_653.xy;
				vertex_unnamed_62 = vertex_unnamed_62;
				float4 vertex_unnamed_894 = vertex_unnamed_108;
				vertex_unnamed_108.x = vertex_unnamed_894.xyz.x;
				vertex_unnamed_108.y = vertex_unnamed_894.xyz.y;
				vertex_unnamed_108.z = vertex_unnamed_894.xyz.z;
				vertex_unnamed_108.w = vertex_unnamed_108.w;
				vertex_unnamed_75 = vertex_unnamed_75;
				vertex_unnamed_653.x = vertex_input_0.xy.x;
				vertex_unnamed_653.y = vertex_input_0.xy.y;
				vertex_unnamed_653.z = vertex_unnamed_888.x;
				vertex_unnamed_653.w = vertex_unnamed_888.y;
				vertex_unnamed_174 = -vertex_unnamed_9.x;
				vertex_unnamed_31.y = vertex_unnamed_174 + vertex_unnamed_196;
				vertex_unnamed_31.z = vertex_unnamed_9.x + vertex_unnamed_196;
				vertex_unnamed_31.x = vertex_unnamed_31.x;
				vertex_unnamed_31.w = vertex_unnamed_196;
				vertex_unnamed_149.x = max(_MaskSoftnessX, _UIMaskSoftnessX);
				vertex_unnamed_149.y = max(_MaskSoftnessY, _UIMaskSoftnessY);
				vertex_unnamed_9.x = 2.0f;
				vertex_unnamed_9.w = 2.0f;
				float4 vertex_unnamed_951 = vertex_unnamed_9;
				float2 vertex_unnamed_955 = vertex_unnamed_951.xw * vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_955.x;
				vertex_unnamed_9.w = vertex_unnamed_955.y;
				float2 vertex_unnamed_962 = -vertex_unnamed_314.xy;
				vertex_unnamed_37.x = vertex_unnamed_962.x;
				vertex_unnamed_37.y = vertex_unnamed_962.y;
				float4 vertex_unnamed_967 = vertex_unnamed_9;
				float2 vertex_unnamed_971 = vertex_unnamed_967.xw + vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_971.x;
				vertex_unnamed_9.w = vertex_unnamed_971.y;
				float2 vertex_unnamed_978 = -vertex_unnamed_314.zw;
				vertex_unnamed_37.x = vertex_unnamed_978.x;
				vertex_unnamed_37.y = vertex_unnamed_978.y;
				float2 vertex_unnamed_987 = vertex_unnamed_9.xw + vertex_unnamed_37.xy;
				vertex_unnamed_314.x = vertex_unnamed_987.x;
				vertex_unnamed_314.y = vertex_unnamed_987.y;
				vertex_unnamed_9.x = 0.25f;
				vertex_unnamed_9.w = 0.25f;
				float4 vertex_unnamed_996 = vertex_unnamed_9;
				float2 vertex_unnamed_998 = vertex_unnamed_149 * vertex_unnamed_996.xw;
				vertex_unnamed_9.x = vertex_unnamed_998.x;
				vertex_unnamed_9.w = vertex_unnamed_998.y;
				float4 vertex_unnamed_1004 = vertex_unnamed_9;
				float2 vertex_unnamed_1006 = vertex_unnamed_137 + vertex_unnamed_1004.xw;
				vertex_unnamed_9.x = vertex_unnamed_1006.x;
				vertex_unnamed_9.y = vertex_unnamed_1006.y;
				float2 vertex_unnamed_1014 = 0.25f.xx / vertex_unnamed_9.xy;
				vertex_unnamed_314.z = vertex_unnamed_1014.x;
				vertex_unnamed_314.w = vertex_unnamed_1014.y;
				gl_Position = vertex_unnamed_62;
				vertex_output_0 = vertex_unnamed_108;
				vertex_output_1 = vertex_unnamed_75;
				vertex_output_2 = vertex_unnamed_653;
				vertex_output_3 = vertex_unnamed_31;
				vertex_output_4 = vertex_unnamed_314;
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

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vertex_input_2 = stage_input.vertex_input_2;
				vertex_input_3 = stage_input.vertex_input_3;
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


			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float4 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_input_2;
			static float4 fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_2 : COLOR1; // vs_COLOR1
				float4 fragment_input_3 : COLOR0; // vs_COLOR0
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float fragment_unnamed_36;
			static float4 fragment_unnamed_51;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0.xy);
				fragment_unnamed_9.x = fragment_input_1.x;
				fragment_unnamed_9.x *= fragment_unnamed_9.w;
				fragment_unnamed_36 = -fragment_input_1.z;
				fragment_unnamed_36 += fragment_unnamed_9.x;
				fragment_unnamed_36 = max(fragment_unnamed_36, 0.0f);
				fragment_unnamed_36 = min(fragment_unnamed_36, 1.0f);
				fragment_unnamed_51 = -fragment_input_2;
				fragment_unnamed_51 += fragment_input_3;
				fragment_unnamed_51 = fragment_unnamed_36.xxxx * fragment_unnamed_51;
				fragment_unnamed_51 += fragment_input_2;
				fragment_unnamed_36 = -fragment_input_1.y;
				fragment_unnamed_9.x = fragment_unnamed_36 + fragment_unnamed_9.x;
				fragment_unnamed_9.x = max(fragment_unnamed_9.x, 0.0f);
				fragment_unnamed_9.x = min(fragment_unnamed_9.x, 1.0f);
				fragment_unnamed_9 = fragment_unnamed_9.xxxx * fragment_unnamed_51;
				fragment_output_0 = fragment_unnamed_9;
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

			#endif // defined(OUTLINE_ON) && !defined(UNDERLAY_ON) && !defined(UNITY_UI_ALPHACLIP) && !defined(UNITY_UI_CLIP_RECT)


			#if defined(UNDERLAY_ON) && !defined(OUTLINE_ON) && !defined(UNITY_UI_ALPHACLIP) && !defined(UNITY_UI_CLIP_RECT)

			float _VertexOffsetX;
			float _VertexOffsetY;
			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 _ScreenParams;
			float4x4 glstate_matrix_projection; // hlslcc_mtx4x4glstate_matrix_projection
			float _ScaleX;
			float _ScaleY;
			float _GradientScale;
			float _Sharpness;
			float _PerspectiveFilter;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float3 _WorldSpaceCameraPos;
			float _WeightNormal;
			float _WeightBold;
			float _FaceDilate;
			float _ScaleRatioA;
			float _OutlineSoftness;
			float _OutlineWidth;
			int _UIVertexColorAlwaysGammaSpace;
			float4 _FaceColor;
			float4 _OutlineColor;
			float _UnderlaySoftness;
			float _ScaleRatioC;
			float _UnderlayDilate;
			float _UnderlayOffsetX;
			float _TextureWidth;
			float _UnderlayOffsetY;
			float _TextureHeight;
			float4 _ClipRect;
			float _MaskSoftnessX;
			float _UIMaskSoftnessX;
			float _MaskSoftnessY;
			float _UIMaskSoftnessY;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 glstate_matrix_projection__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_input_1;
			static float3 vertex_input_2;
			static float4 vertex_input_3;
			static float4 vertex_output_0;
			static float4 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_output_4;
			static float4 vertex_output_5;
			static float2 vertex_output_6;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : TEXCOORD0; // in_TEXCOORD0
				float4 vertex_input_1 : POSITION0; // in_POSITION0
				float3 vertex_input_2 : NORMAL0; // in_NORMAL0
				float4 vertex_input_3 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float4 vertex_output_1 : COLOR1; // vs_COLOR1
				float4 vertex_output_2 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_3 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD3; // vs_TEXCOORD3
				float2 vertex_output_6 : TEXCOORD4; // vs_TEXCOORD4
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static bool vertex_unnamed_17;
			static float4 vertex_unnamed_31;
			static float3 vertex_unnamed_37;
			static float vertex_unnamed_46;
			static float4 vertex_unnamed_62;
			static float4 vertex_unnamed_75;
			static float4 vertex_unnamed_108;
			static float2 vertex_unnamed_137;
			static float2 vertex_unnamed_140;
			static float2 vertex_unnamed_149;
			static float vertex_unnamed_174;
			static float vertex_unnamed_196;
			static bool vertex_unnamed_211;
			static float4 vertex_unnamed_314;
			static float vertex_unnamed_448;
			static float vertex_unnamed_549;
			static bool vertex_unnamed_570;
			static int vertex_unnamed_581;
			static int vertex_unnamed_584;
			static float3 vertex_unnamed_655;
			static bool3 vertex_unnamed_728;
			static float vertex_unnamed_896;
			static float vertex_unnamed_935;
			static float4 vertex_unnamed_946;
			static float2 vertex_unnamed_972;
			static float2 vertex_unnamed_980;
			static float4 vertex_unnamed_998;

			void vert_main()
			{
				vertex_unnamed_9.x = 0.0f;
				vertex_unnamed_17 = vertex_unnamed_9.x >= vertex_input_0.w;
				vertex_unnamed_9.x = float(vertex_unnamed_17);
				vertex_unnamed_31 = vertex_input_1.zwxy;
				vertex_unnamed_37.x = vertex_unnamed_31.z + _VertexOffsetX;
				vertex_unnamed_46 = vertex_unnamed_31.w + _VertexOffsetY;
				vertex_unnamed_37.x = vertex_unnamed_37.x;
				vertex_unnamed_37.y = vertex_unnamed_46;
				vertex_unnamed_37.z = vertex_unnamed_31.x;
				vertex_unnamed_37 = vertex_unnamed_37;
				vertex_unnamed_62 = vertex_unnamed_37.xxxx * unity_ObjectToWorld__array[0];
				vertex_unnamed_75 = vertex_unnamed_37.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = vertex_unnamed_37.zzzz * unity_ObjectToWorld__array[2];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = unity_ObjectToWorld__array[3] * 1.0f.xxxx;
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = vertex_unnamed_62.xxxx * unity_MatrixVP__array[0];
				vertex_unnamed_108 = vertex_unnamed_62.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_108 = vertex_unnamed_62.zzzz * unity_MatrixVP__array[2];
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_62 = vertex_unnamed_62.wwww * unity_MatrixVP__array[3];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_62 = vertex_unnamed_62;
				vertex_unnamed_62 = vertex_unnamed_62;
				vertex_unnamed_137 = vertex_unnamed_62.ww;
				vertex_unnamed_140 = _ScreenParams.xx * glstate_matrix_projection__array[0].xy;
				vertex_unnamed_149 = _ScreenParams.yy * glstate_matrix_projection__array[1].xy;
				vertex_unnamed_140 += vertex_unnamed_149;
				vertex_unnamed_149 = -vertex_unnamed_140;
				vertex_unnamed_140 = max(vertex_unnamed_140, vertex_unnamed_149);
				vertex_unnamed_140 *= float2(_ScaleX, _ScaleY);
				vertex_unnamed_137 /= vertex_unnamed_140;
				vertex_unnamed_174 = dot(vertex_unnamed_137, vertex_unnamed_137);
				vertex_unnamed_174 = rsqrt(vertex_unnamed_174);
				vertex_unnamed_140.x = -vertex_input_0.w;
				vertex_unnamed_140.x = max(vertex_unnamed_140.x, vertex_input_0.w);
				vertex_unnamed_140.x *= _GradientScale;
				vertex_unnamed_196 = 1.0f;
				vertex_unnamed_196 += _Sharpness;
				vertex_unnamed_140.x = vertex_unnamed_196 * vertex_unnamed_140.x;
				vertex_unnamed_174 *= vertex_unnamed_140.x;
				vertex_unnamed_140.x = 0.0f;
				vertex_unnamed_211 = vertex_unnamed_140.x == glstate_matrix_projection__array[3].w;
				if (vertex_unnamed_211)
				{
					vertex_unnamed_140.x = -vertex_unnamed_174;
					vertex_unnamed_140.x = max(vertex_unnamed_174, vertex_unnamed_140.x);
					vertex_unnamed_196 = 1.0f;
					vertex_unnamed_149.x = -_PerspectiveFilter;
					vertex_unnamed_196 += vertex_unnamed_149.x;
					vertex_unnamed_140.x = vertex_unnamed_196 * vertex_unnamed_140.x;
					vertex_unnamed_75.x = vertex_input_2.x;
					vertex_unnamed_75.y = vertex_input_2.y;
					vertex_unnamed_75.z = vertex_input_2.z;
					vertex_unnamed_108.x = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[0].xyz);
					vertex_unnamed_108.y = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[1].xyz);
					vertex_unnamed_108.z = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[2].xyz);
					vertex_unnamed_196 = dot(vertex_unnamed_108.xyz, vertex_unnamed_108.xyz);
					vertex_unnamed_196 = rsqrt(vertex_unnamed_196);
					float3 vertex_unnamed_283 = vertex_unnamed_196.xxx * vertex_unnamed_108.xyz;
					vertex_unnamed_75.x = vertex_unnamed_283.x;
					vertex_unnamed_75.y = vertex_unnamed_283.y;
					vertex_unnamed_75.z = vertex_unnamed_283.z;
					vertex_unnamed_37.x = vertex_unnamed_37.x;
					vertex_unnamed_37.y = vertex_unnamed_37.y;
					float4 vertex_unnamed_296 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_296.xy.x;
					vertex_unnamed_31.y = vertex_unnamed_296.xy.y;
					float3 vertex_unnamed_307 = vertex_unnamed_37.xxx * unity_ObjectToWorld__array[0].xyz;
					vertex_unnamed_108.x = vertex_unnamed_307.x;
					vertex_unnamed_108.y = vertex_unnamed_307.y;
					vertex_unnamed_108.z = vertex_unnamed_307.z;
					float3 vertex_unnamed_320 = vertex_unnamed_37.yyy * unity_ObjectToWorld__array[1].xyz;
					vertex_unnamed_314.x = vertex_unnamed_320.x;
					vertex_unnamed_314.y = vertex_unnamed_320.y;
					vertex_unnamed_314.z = vertex_unnamed_320.z;
					float4 vertex_unnamed_327 = vertex_unnamed_108;
					float3 vertex_unnamed_331 = vertex_unnamed_327.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_331.x;
					vertex_unnamed_108.y = vertex_unnamed_331.y;
					vertex_unnamed_108.z = vertex_unnamed_331.z;
					float3 vertex_unnamed_343 = vertex_unnamed_31.xxx * unity_ObjectToWorld__array[2].xyz;
					vertex_unnamed_314.x = vertex_unnamed_343.x;
					vertex_unnamed_314.y = vertex_unnamed_343.y;
					vertex_unnamed_314.z = vertex_unnamed_343.z;
					float4 vertex_unnamed_350 = vertex_unnamed_108;
					float3 vertex_unnamed_354 = vertex_unnamed_350.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_354.x;
					vertex_unnamed_108.y = vertex_unnamed_354.y;
					vertex_unnamed_108.z = vertex_unnamed_354.z;
					float4 vertex_unnamed_361 = vertex_unnamed_31;
					float3 vertex_unnamed_366 = vertex_unnamed_361.yyy * unity_ObjectToWorld__array[3].xyz;
					vertex_unnamed_31.x = vertex_unnamed_366.x;
					vertex_unnamed_31.y = vertex_unnamed_366.y;
					vertex_unnamed_31.w = vertex_unnamed_366.z;
					float4 vertex_unnamed_373 = vertex_unnamed_31;
					float3 vertex_unnamed_377 = vertex_unnamed_373.xyw + vertex_unnamed_108.xyz;
					vertex_unnamed_31.x = vertex_unnamed_377.x;
					vertex_unnamed_31.y = vertex_unnamed_377.y;
					vertex_unnamed_31.w = vertex_unnamed_377.z;
					float4 vertex_unnamed_384 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_384.xyw.x;
					vertex_unnamed_31.y = vertex_unnamed_384.xyw.y;
					vertex_unnamed_31.w = vertex_unnamed_384.xyw.z;
					float4 vertex_unnamed_392 = vertex_unnamed_31;
					float3 vertex_unnamed_394 = -vertex_unnamed_392.xyw;
					vertex_unnamed_31.x = vertex_unnamed_394.x;
					vertex_unnamed_31.y = vertex_unnamed_394.y;
					vertex_unnamed_31.w = vertex_unnamed_394.z;
					float4 vertex_unnamed_401 = vertex_unnamed_31;
					float3 vertex_unnamed_406 = vertex_unnamed_401.xyw + _WorldSpaceCameraPos;
					vertex_unnamed_31.x = vertex_unnamed_406.x;
					vertex_unnamed_31.y = vertex_unnamed_406.y;
					vertex_unnamed_31.w = vertex_unnamed_406.z;
					float4 vertex_unnamed_413 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_413.xyw.x;
					vertex_unnamed_31.y = vertex_unnamed_413.xyw.y;
					vertex_unnamed_31.w = vertex_unnamed_413.xyw.z;
					vertex_unnamed_149.x = dot(vertex_unnamed_31.xyw, vertex_unnamed_31.xyw);
					vertex_unnamed_149.x = rsqrt(vertex_unnamed_149.x);
					float4 vertex_unnamed_431 = vertex_unnamed_31;
					float3 vertex_unnamed_435 = vertex_unnamed_431.xyw * vertex_unnamed_149.xxx;
					vertex_unnamed_31.x = vertex_unnamed_435.x;
					vertex_unnamed_31.y = vertex_unnamed_435.y;
					vertex_unnamed_31.w = vertex_unnamed_435.z;
					vertex_unnamed_31.x = dot(vertex_unnamed_75.xyz, vertex_unnamed_31.xyw);
					vertex_unnamed_448 = -vertex_unnamed_31.x;
					vertex_unnamed_31.x = max(vertex_unnamed_448, vertex_unnamed_31.x);
					vertex_unnamed_448 = -vertex_unnamed_140.x;
					vertex_unnamed_448 = vertex_unnamed_174 + vertex_unnamed_448;
					vertex_unnamed_31.x = vertex_unnamed_448 * vertex_unnamed_31.x;
					vertex_unnamed_174 = vertex_unnamed_31.x + vertex_unnamed_140.x;
				}
				vertex_unnamed_31.x = -_WeightNormal;
				vertex_unnamed_31.x += _WeightBold;
				vertex_unnamed_9.x *= vertex_unnamed_31.x;
				vertex_unnamed_9.x += _WeightNormal;
				vertex_unnamed_9.x /= 4.0f;
				vertex_unnamed_9.x += _FaceDilate;
				vertex_unnamed_9.x *= _ScaleRatioA;
				vertex_unnamed_9.x *= 0.5f;
				vertex_unnamed_174 = vertex_unnamed_174;
				vertex_unnamed_31.x = 1.0f;
				vertex_unnamed_448 = _OutlineSoftness * _ScaleRatioA;
				vertex_unnamed_448 = vertex_unnamed_174 * vertex_unnamed_448;
				vertex_unnamed_31.x = vertex_unnamed_448 + vertex_unnamed_31.x;
				vertex_unnamed_31.x = vertex_unnamed_174 / vertex_unnamed_31.x;
				vertex_unnamed_149.x = -vertex_unnamed_9.x;
				vertex_unnamed_149.x += 0.5f;
				vertex_unnamed_149.x = vertex_unnamed_31.x * vertex_unnamed_149.x;
				vertex_unnamed_549 = -0.5f;
				vertex_unnamed_196 = vertex_unnamed_549 + vertex_unnamed_149.x;
				vertex_unnamed_149.x = _OutlineWidth * _ScaleRatioA;
				vertex_unnamed_149.x *= 0.5f;
				vertex_unnamed_149.x = vertex_unnamed_31.x * vertex_unnamed_149.x;
				int4 vertex_unnamed_576 = _UIVertexColorAlwaysGammaSpace.xxxx;
				vertex_unnamed_570 = any(bool4(int4(0, 0, 0, 0).x != vertex_unnamed_576.x, int4(0, 0, 0, 0).y != vertex_unnamed_576.y, int4(0, 0, 0, 0).z != vertex_unnamed_576.z, int4(0, 0, 0, 0).w != vertex_unnamed_576.w));
				vertex_unnamed_581 = 0;
				vertex_unnamed_581 = ~vertex_unnamed_581;
				vertex_unnamed_584 = vertex_unnamed_570 ? vertex_unnamed_581 : 0;
				if (vertex_unnamed_584 != 0)
				{
					vertex_unnamed_75.x = vertex_input_3.xyz.x;
					vertex_unnamed_75.y = vertex_input_3.xyz.y;
					vertex_unnamed_75.z = vertex_input_3.xyz.z;
					vertex_unnamed_108.x = 0.084971003234386444091796875f;
					vertex_unnamed_108.y = 0.084971003234386444091796875f;
					vertex_unnamed_108.z = 0.084971003234386444091796875f;
					float4 vertex_unnamed_607 = vertex_unnamed_108;
					float3 vertex_unnamed_609 = vertex_unnamed_75.xyz * vertex_unnamed_607.xyz;
					vertex_unnamed_108.x = vertex_unnamed_609.x;
					vertex_unnamed_108.y = vertex_unnamed_609.y;
					vertex_unnamed_108.z = vertex_unnamed_609.z;
					vertex_unnamed_314.x = 0.0001630290062166750431060791015625f;
					vertex_unnamed_314.y = 0.0001630290062166750431060791015625f;
					vertex_unnamed_314.z = 0.0001630290062166750431060791015625f;
					float4 vertex_unnamed_620 = vertex_unnamed_314;
					float3 vertex_unnamed_622 = -vertex_unnamed_620.xyz;
					vertex_unnamed_314.x = vertex_unnamed_622.x;
					vertex_unnamed_314.y = vertex_unnamed_622.y;
					vertex_unnamed_314.z = vertex_unnamed_622.z;
					float4 vertex_unnamed_629 = vertex_unnamed_108;
					float3 vertex_unnamed_633 = vertex_unnamed_629.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_633.x;
					vertex_unnamed_108.y = vertex_unnamed_633.y;
					vertex_unnamed_108.z = vertex_unnamed_633.z;
					vertex_unnamed_314.x = 0.26588499546051025390625f;
					vertex_unnamed_314.y = 0.26588499546051025390625f;
					vertex_unnamed_314.z = 0.26588499546051025390625f;
					float4 vertex_unnamed_646 = vertex_unnamed_314;
					float3 vertex_unnamed_648 = vertex_unnamed_75.xyz * vertex_unnamed_646.xyz;
					vertex_unnamed_314.x = vertex_unnamed_648.x;
					vertex_unnamed_314.y = vertex_unnamed_648.y;
					vertex_unnamed_314.z = vertex_unnamed_648.z;
					vertex_unnamed_655.x = 0.736584007740020751953125f;
					vertex_unnamed_655.y = 0.736584007740020751953125f;
					vertex_unnamed_655.z = 0.736584007740020751953125f;
					float4 vertex_unnamed_660 = vertex_unnamed_314;
					float3 vertex_unnamed_663 = vertex_unnamed_660.xyz + vertex_unnamed_655;
					vertex_unnamed_314.x = vertex_unnamed_663.x;
					vertex_unnamed_314.y = vertex_unnamed_663.y;
					vertex_unnamed_314.z = vertex_unnamed_663.z;
					float4 vertex_unnamed_672 = vertex_unnamed_314;
					float3 vertex_unnamed_674 = vertex_unnamed_75.xyz * vertex_unnamed_672.xyz;
					vertex_unnamed_314.x = vertex_unnamed_674.x;
					vertex_unnamed_314.y = vertex_unnamed_674.y;
					vertex_unnamed_314.z = vertex_unnamed_674.z;
					vertex_unnamed_655.x = 0.00980184040963649749755859375f;
					vertex_unnamed_655.y = 0.00980184040963649749755859375f;
					vertex_unnamed_655.z = 0.00980184040963649749755859375f;
					vertex_unnamed_655 = -vertex_unnamed_655;
					float4 vertex_unnamed_687 = vertex_unnamed_314;
					float3 vertex_unnamed_690 = vertex_unnamed_687.xyz + vertex_unnamed_655;
					vertex_unnamed_314.x = vertex_unnamed_690.x;
					vertex_unnamed_314.y = vertex_unnamed_690.y;
					vertex_unnamed_314.z = vertex_unnamed_690.z;
					float4 vertex_unnamed_699 = vertex_unnamed_314;
					float3 vertex_unnamed_701 = vertex_unnamed_75.xyz * vertex_unnamed_699.xyz;
					vertex_unnamed_314.x = vertex_unnamed_701.x;
					vertex_unnamed_314.y = vertex_unnamed_701.y;
					vertex_unnamed_314.z = vertex_unnamed_701.z;
					vertex_unnamed_655.x = 0.0031969700939953327178955078125f;
					vertex_unnamed_655.y = 0.0031969700939953327178955078125f;
					vertex_unnamed_655.z = 0.0031969700939953327178955078125f;
					float4 vertex_unnamed_712 = vertex_unnamed_314;
					float3 vertex_unnamed_715 = vertex_unnamed_712.xyz + vertex_unnamed_655;
					vertex_unnamed_314.x = vertex_unnamed_715.x;
					vertex_unnamed_314.y = vertex_unnamed_715.y;
					vertex_unnamed_314.z = vertex_unnamed_715.z;
					vertex_unnamed_655.x = 0.07254900038242340087890625f;
					vertex_unnamed_655.y = 0.07254900038242340087890625f;
					vertex_unnamed_655.z = 0.07254900038242340087890625f;
					vertex_unnamed_728 = bool4(vertex_unnamed_75.xyzx.x < vertex_unnamed_655.xyzx.x, vertex_unnamed_75.xyzx.y < vertex_unnamed_655.xyzx.y, vertex_unnamed_75.xyzx.z < vertex_unnamed_655.xyzx.z, vertex_unnamed_75.xyzx.w < vertex_unnamed_655.xyzx.w).xyz;
					float vertex_unnamed_738;
					if (vertex_unnamed_728.x)
					{
						vertex_unnamed_738 = vertex_unnamed_108.x;
					}
					else
					{
						vertex_unnamed_738 = vertex_unnamed_314.x;
					}
					vertex_unnamed_75.x = vertex_unnamed_738;
					float vertex_unnamed_750;
					if (vertex_unnamed_728.y)
					{
						vertex_unnamed_750 = vertex_unnamed_108.y;
					}
					else
					{
						vertex_unnamed_750 = vertex_unnamed_314.y;
					}
					vertex_unnamed_75.y = vertex_unnamed_750;
					float vertex_unnamed_762;
					if (vertex_unnamed_728.z)
					{
						vertex_unnamed_762 = vertex_unnamed_108.z;
					}
					else
					{
						vertex_unnamed_762 = vertex_unnamed_314.z;
					}
					vertex_unnamed_75.z = vertex_unnamed_762;
					float4 vertex_unnamed_772 = vertex_unnamed_75;
					vertex_unnamed_75.x = vertex_unnamed_772.xyz.x;
					vertex_unnamed_75.y = vertex_unnamed_772.xyz.y;
					vertex_unnamed_75.z = vertex_unnamed_772.xyz.z;
				}
				else
				{
					vertex_unnamed_75.x = vertex_input_3.xyz.x;
					vertex_unnamed_75.y = vertex_input_3.xyz.y;
					vertex_unnamed_75.z = vertex_input_3.xyz.z;
				}
				vertex_unnamed_75.w = 1.0f;
				vertex_unnamed_108 = vertex_unnamed_75 * _FaceColor;
				float4 vertex_unnamed_794 = vertex_unnamed_108;
				float4 vertex_unnamed_796 = vertex_unnamed_108;
				float3 vertex_unnamed_798 = vertex_unnamed_794.www * vertex_unnamed_796.xyz;
				vertex_unnamed_108.x = vertex_unnamed_798.x;
				vertex_unnamed_108.y = vertex_unnamed_798.y;
				vertex_unnamed_108.z = vertex_unnamed_798.z;
				vertex_unnamed_314 = _OutlineColor.wxyz;
				vertex_unnamed_75.w *= vertex_unnamed_314.x;
				float4 vertex_unnamed_814 = vertex_unnamed_75;
				float3 vertex_unnamed_818 = vertex_unnamed_814.www * vertex_unnamed_314.yzw;
				vertex_unnamed_75.x = vertex_unnamed_818.x;
				vertex_unnamed_75.y = vertex_unnamed_818.y;
				vertex_unnamed_75.z = vertex_unnamed_818.z;
				vertex_unnamed_549 = 2.0f;
				vertex_unnamed_549 *= vertex_unnamed_149.x;
				vertex_unnamed_549 = min(vertex_unnamed_549, 1.0f);
				vertex_unnamed_549 = sqrt(vertex_unnamed_549);
				vertex_unnamed_314 = -vertex_unnamed_108;
				vertex_unnamed_75 += vertex_unnamed_314;
				vertex_unnamed_75 = vertex_unnamed_549.xxxx * vertex_unnamed_75;
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_549 = 1.0f;
				vertex_unnamed_314.x = _UnderlaySoftness * _ScaleRatioC;
				vertex_unnamed_314.x = vertex_unnamed_174 * vertex_unnamed_314.x;
				vertex_unnamed_549 += vertex_unnamed_314.x;
				vertex_unnamed_314.x = vertex_unnamed_174 / vertex_unnamed_549;
				vertex_unnamed_9.x = -vertex_unnamed_9.x;
				vertex_unnamed_9.x += 0.5f;
				vertex_unnamed_9.x = vertex_unnamed_314.x * vertex_unnamed_9.x;
				vertex_unnamed_174 = -0.5f;
				vertex_unnamed_9.x = vertex_unnamed_174 + vertex_unnamed_9.x;
				vertex_unnamed_174 = _UnderlayDilate * _ScaleRatioC;
				vertex_unnamed_174 *= 0.5f;
				vertex_unnamed_174 = vertex_unnamed_314.x * vertex_unnamed_174;
				vertex_unnamed_174 = -vertex_unnamed_174;
				vertex_unnamed_896 = vertex_unnamed_174 + vertex_unnamed_9.x;
				vertex_unnamed_9.x = _UnderlayOffsetX * _ScaleRatioC;
				vertex_unnamed_9.x = -vertex_unnamed_9.x;
				vertex_unnamed_9.x *= _GradientScale;
				vertex_unnamed_655.x = vertex_unnamed_9.x / _TextureWidth;
				vertex_unnamed_9.x = _UnderlayOffsetY * _ScaleRatioC;
				vertex_unnamed_9.x = -vertex_unnamed_9.x;
				vertex_unnamed_9.x *= _GradientScale;
				vertex_unnamed_935 = vertex_unnamed_9.x / _TextureHeight;
				vertex_unnamed_655.x = vertex_unnamed_655.x;
				vertex_unnamed_655.y = vertex_unnamed_935;
				vertex_unnamed_946 = max(_ClipRect, (-20000000000.0f).xxxx);
				vertex_unnamed_946 = min(vertex_unnamed_946, 20000000000.0f.xxxx);
				float2 vertex_unnamed_958 = -vertex_unnamed_946.xy;
				vertex_unnamed_9.x = vertex_unnamed_958.x;
				vertex_unnamed_9.w = vertex_unnamed_958.y;
				float4 vertex_unnamed_963 = vertex_unnamed_9;
				float2 vertex_unnamed_967 = vertex_unnamed_963.xw + vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_967.x;
				vertex_unnamed_9.w = vertex_unnamed_967.y;
				vertex_unnamed_972 = -vertex_unnamed_946.xy;
				vertex_unnamed_972 += vertex_unnamed_946.zw;
				vertex_unnamed_980 = vertex_unnamed_9.xw / vertex_unnamed_972;
				vertex_unnamed_62 = vertex_unnamed_62;
				float4 vertex_unnamed_986 = vertex_unnamed_108;
				vertex_unnamed_108.x = vertex_unnamed_986.xyz.x;
				vertex_unnamed_108.y = vertex_unnamed_986.xyz.y;
				vertex_unnamed_108.z = vertex_unnamed_986.xyz.z;
				vertex_unnamed_108.w = vertex_unnamed_108.w;
				vertex_unnamed_75 = vertex_unnamed_75;
				vertex_unnamed_998.x = vertex_input_0.xy.x;
				vertex_unnamed_998.y = vertex_input_0.xy.y;
				vertex_unnamed_998.z = vertex_unnamed_980.x;
				vertex_unnamed_998.w = vertex_unnamed_980.y;
				vertex_unnamed_9.x = -vertex_unnamed_149.x;
				vertex_unnamed_31.y = vertex_unnamed_9.x + vertex_unnamed_196;
				vertex_unnamed_31.z = vertex_unnamed_196 + vertex_unnamed_149.x;
				vertex_unnamed_31.x = vertex_unnamed_31.x;
				vertex_unnamed_31.w = vertex_unnamed_196;
				vertex_unnamed_149.x = max(_MaskSoftnessX, _UIMaskSoftnessX);
				vertex_unnamed_149.y = max(_MaskSoftnessY, _UIMaskSoftnessY);
				vertex_unnamed_9.x = 2.0f;
				vertex_unnamed_9.w = 2.0f;
				float4 vertex_unnamed_1046 = vertex_unnamed_9;
				float2 vertex_unnamed_1050 = vertex_unnamed_1046.xw * vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_1050.x;
				vertex_unnamed_9.w = vertex_unnamed_1050.y;
				float2 vertex_unnamed_1057 = -vertex_unnamed_946.xy;
				vertex_unnamed_37.x = vertex_unnamed_1057.x;
				vertex_unnamed_37.y = vertex_unnamed_1057.y;
				float4 vertex_unnamed_1062 = vertex_unnamed_9;
				float2 vertex_unnamed_1066 = vertex_unnamed_1062.xw + vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_1066.x;
				vertex_unnamed_9.w = vertex_unnamed_1066.y;
				float2 vertex_unnamed_1073 = -vertex_unnamed_946.zw;
				vertex_unnamed_37.x = vertex_unnamed_1073.x;
				vertex_unnamed_37.y = vertex_unnamed_1073.y;
				float2 vertex_unnamed_1082 = vertex_unnamed_9.xw + vertex_unnamed_37.xy;
				vertex_unnamed_946.x = vertex_unnamed_1082.x;
				vertex_unnamed_946.y = vertex_unnamed_1082.y;
				vertex_unnamed_9.x = 0.25f;
				vertex_unnamed_9.w = 0.25f;
				float4 vertex_unnamed_1091 = vertex_unnamed_9;
				float2 vertex_unnamed_1093 = vertex_unnamed_149 * vertex_unnamed_1091.xw;
				vertex_unnamed_9.x = vertex_unnamed_1093.x;
				vertex_unnamed_9.w = vertex_unnamed_1093.y;
				float4 vertex_unnamed_1099 = vertex_unnamed_9;
				float2 vertex_unnamed_1101 = vertex_unnamed_137 + vertex_unnamed_1099.xw;
				vertex_unnamed_9.x = vertex_unnamed_1101.x;
				vertex_unnamed_9.y = vertex_unnamed_1101.y;
				float2 vertex_unnamed_1109 = 0.25f.xx / vertex_unnamed_9.xy;
				vertex_unnamed_946.z = vertex_unnamed_1109.x;
				vertex_unnamed_946.w = vertex_unnamed_1109.y;
				float2 vertex_unnamed_1118 = vertex_unnamed_655.xy + vertex_input_0.xy;
				vertex_unnamed_9.x = vertex_unnamed_1118.x;
				vertex_unnamed_9.y = vertex_unnamed_1118.y;
				vertex_unnamed_9.z = vertex_input_3.w;
				vertex_unnamed_9.w = 0.0f;
				vertex_unnamed_314.x = vertex_unnamed_314.x;
				vertex_unnamed_314.y = vertex_unnamed_896;
				gl_Position = vertex_unnamed_62;
				vertex_output_0 = vertex_unnamed_108;
				vertex_output_1 = vertex_unnamed_75;
				vertex_output_2 = vertex_unnamed_998;
				vertex_output_3 = vertex_unnamed_31;
				vertex_output_4 = vertex_unnamed_946;
				vertex_output_5 = vertex_unnamed_9;
				vertex_output_6 = vertex_unnamed_314.xy;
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

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vertex_input_2 = stage_input.vertex_input_2;
				vertex_input_3 = stage_input.vertex_input_3;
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
				return stage_output;
			}


			float4 _UnderlayColor;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float4 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_input_2;
			static float4 fragment_input_3;
			static float2 fragment_input_4;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_2 : COLOR0; // vs_COLOR0
				float4 fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
				float2 fragment_input_4 : TEXCOORD4; // vs_TEXCOORD4
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float fragment_unnamed_36;
			static float4 fragment_unnamed_60;
			static float4 fragment_unnamed_77;
			static float fragment_unnamed_98;
			static float fragment_unnamed_119;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0.xy);
				fragment_unnamed_9.x = fragment_input_1.x;
				fragment_unnamed_9.x *= fragment_unnamed_9.w;
				fragment_unnamed_36 = -fragment_input_1.w;
				fragment_unnamed_9.x = fragment_unnamed_36 + fragment_unnamed_9.x;
				fragment_unnamed_9.x = max(fragment_unnamed_9.x, 0.0f);
				fragment_unnamed_9.x = min(fragment_unnamed_9.x, 1.0f);
				fragment_unnamed_9 = fragment_unnamed_9.xxxx * fragment_input_2;
				fragment_unnamed_60 = _MainTex.Sample(sampler_MainTex, fragment_input_3.xy);
				fragment_unnamed_60.x = fragment_input_4.x;
				fragment_unnamed_60.x *= fragment_unnamed_60.w;
				float3 fragment_unnamed_85 = _UnderlayColor.www * _UnderlayColor.xyz;
				fragment_unnamed_77.x = fragment_unnamed_85.x;
				fragment_unnamed_77.y = fragment_unnamed_85.y;
				fragment_unnamed_77.z = fragment_unnamed_85.z;
				fragment_unnamed_77.w = _UnderlayColor.w;
				fragment_unnamed_98 = -fragment_input_4.y;
				fragment_unnamed_60.x = fragment_unnamed_98 + fragment_unnamed_60.x;
				fragment_unnamed_60.x = max(fragment_unnamed_60.x, 0.0f);
				fragment_unnamed_60 = min(fragment_unnamed_60.xxxx, 1.0f.xxxx);
				fragment_unnamed_60 *= fragment_unnamed_77;
				fragment_unnamed_77.x = 1.0f;
				fragment_unnamed_119 = -fragment_unnamed_9.w;
				fragment_unnamed_77 = fragment_unnamed_119.xxxx + fragment_unnamed_77.xxxx;
				fragment_unnamed_60 *= fragment_unnamed_77;
				fragment_unnamed_9 = fragment_unnamed_60 + fragment_unnamed_9;
				fragment_unnamed_9 *= fragment_input_3.zzzz;
				fragment_output_0 = fragment_unnamed_9;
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

			#endif // defined(UNDERLAY_ON) && !defined(OUTLINE_ON) && !defined(UNITY_UI_ALPHACLIP) && !defined(UNITY_UI_CLIP_RECT)


			#if defined(OUTLINE_ON) && defined(UNDERLAY_ON) && !defined(UNITY_UI_ALPHACLIP) && !defined(UNITY_UI_CLIP_RECT)

			float _VertexOffsetX;
			float _VertexOffsetY;
			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 _ScreenParams;
			float4x4 glstate_matrix_projection; // hlslcc_mtx4x4glstate_matrix_projection
			float _ScaleX;
			float _ScaleY;
			float _GradientScale;
			float _Sharpness;
			float _PerspectiveFilter;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float3 _WorldSpaceCameraPos;
			float _WeightNormal;
			float _WeightBold;
			float _FaceDilate;
			float _ScaleRatioA;
			float _OutlineSoftness;
			float _OutlineWidth;
			int _UIVertexColorAlwaysGammaSpace;
			float4 _FaceColor;
			float4 _OutlineColor;
			float _UnderlaySoftness;
			float _ScaleRatioC;
			float _UnderlayDilate;
			float _UnderlayOffsetX;
			float _TextureWidth;
			float _UnderlayOffsetY;
			float _TextureHeight;
			float4 _ClipRect;
			float _MaskSoftnessX;
			float _UIMaskSoftnessX;
			float _MaskSoftnessY;
			float _UIMaskSoftnessY;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 glstate_matrix_projection__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_input_1;
			static float3 vertex_input_2;
			static float4 vertex_input_3;
			static float4 vertex_output_0;
			static float4 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_output_4;
			static float4 vertex_output_5;
			static float2 vertex_output_6;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : TEXCOORD0; // in_TEXCOORD0
				float4 vertex_input_1 : POSITION0; // in_POSITION0
				float3 vertex_input_2 : NORMAL0; // in_NORMAL0
				float4 vertex_input_3 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float4 vertex_output_1 : COLOR1; // vs_COLOR1
				float4 vertex_output_2 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_3 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD3; // vs_TEXCOORD3
				float2 vertex_output_6 : TEXCOORD4; // vs_TEXCOORD4
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static bool vertex_unnamed_17;
			static float4 vertex_unnamed_31;
			static float3 vertex_unnamed_37;
			static float vertex_unnamed_46;
			static float4 vertex_unnamed_62;
			static float4 vertex_unnamed_75;
			static float4 vertex_unnamed_108;
			static float2 vertex_unnamed_137;
			static float2 vertex_unnamed_140;
			static float2 vertex_unnamed_149;
			static float vertex_unnamed_174;
			static float vertex_unnamed_196;
			static bool vertex_unnamed_211;
			static float4 vertex_unnamed_314;
			static float vertex_unnamed_448;
			static float vertex_unnamed_549;
			static bool vertex_unnamed_570;
			static int vertex_unnamed_581;
			static int vertex_unnamed_584;
			static float3 vertex_unnamed_655;
			static bool3 vertex_unnamed_728;
			static float vertex_unnamed_896;
			static float vertex_unnamed_935;
			static float4 vertex_unnamed_946;
			static float2 vertex_unnamed_972;
			static float2 vertex_unnamed_980;
			static float4 vertex_unnamed_998;

			void vert_main()
			{
				vertex_unnamed_9.x = 0.0f;
				vertex_unnamed_17 = vertex_unnamed_9.x >= vertex_input_0.w;
				vertex_unnamed_9.x = float(vertex_unnamed_17);
				vertex_unnamed_31 = vertex_input_1.zwxy;
				vertex_unnamed_37.x = vertex_unnamed_31.z + _VertexOffsetX;
				vertex_unnamed_46 = vertex_unnamed_31.w + _VertexOffsetY;
				vertex_unnamed_37.x = vertex_unnamed_37.x;
				vertex_unnamed_37.y = vertex_unnamed_46;
				vertex_unnamed_37.z = vertex_unnamed_31.x;
				vertex_unnamed_37 = vertex_unnamed_37;
				vertex_unnamed_62 = vertex_unnamed_37.xxxx * unity_ObjectToWorld__array[0];
				vertex_unnamed_75 = vertex_unnamed_37.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = vertex_unnamed_37.zzzz * unity_ObjectToWorld__array[2];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = unity_ObjectToWorld__array[3] * 1.0f.xxxx;
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = vertex_unnamed_62.xxxx * unity_MatrixVP__array[0];
				vertex_unnamed_108 = vertex_unnamed_62.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_108 = vertex_unnamed_62.zzzz * unity_MatrixVP__array[2];
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_62 = vertex_unnamed_62.wwww * unity_MatrixVP__array[3];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_62 = vertex_unnamed_62;
				vertex_unnamed_62 = vertex_unnamed_62;
				vertex_unnamed_137 = vertex_unnamed_62.ww;
				vertex_unnamed_140 = _ScreenParams.xx * glstate_matrix_projection__array[0].xy;
				vertex_unnamed_149 = _ScreenParams.yy * glstate_matrix_projection__array[1].xy;
				vertex_unnamed_140 += vertex_unnamed_149;
				vertex_unnamed_149 = -vertex_unnamed_140;
				vertex_unnamed_140 = max(vertex_unnamed_140, vertex_unnamed_149);
				vertex_unnamed_140 *= float2(_ScaleX, _ScaleY);
				vertex_unnamed_137 /= vertex_unnamed_140;
				vertex_unnamed_174 = dot(vertex_unnamed_137, vertex_unnamed_137);
				vertex_unnamed_174 = rsqrt(vertex_unnamed_174);
				vertex_unnamed_140.x = -vertex_input_0.w;
				vertex_unnamed_140.x = max(vertex_unnamed_140.x, vertex_input_0.w);
				vertex_unnamed_140.x *= _GradientScale;
				vertex_unnamed_196 = 1.0f;
				vertex_unnamed_196 += _Sharpness;
				vertex_unnamed_140.x = vertex_unnamed_196 * vertex_unnamed_140.x;
				vertex_unnamed_174 *= vertex_unnamed_140.x;
				vertex_unnamed_140.x = 0.0f;
				vertex_unnamed_211 = vertex_unnamed_140.x == glstate_matrix_projection__array[3].w;
				if (vertex_unnamed_211)
				{
					vertex_unnamed_140.x = -vertex_unnamed_174;
					vertex_unnamed_140.x = max(vertex_unnamed_174, vertex_unnamed_140.x);
					vertex_unnamed_196 = 1.0f;
					vertex_unnamed_149.x = -_PerspectiveFilter;
					vertex_unnamed_196 += vertex_unnamed_149.x;
					vertex_unnamed_140.x = vertex_unnamed_196 * vertex_unnamed_140.x;
					vertex_unnamed_75.x = vertex_input_2.x;
					vertex_unnamed_75.y = vertex_input_2.y;
					vertex_unnamed_75.z = vertex_input_2.z;
					vertex_unnamed_108.x = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[0].xyz);
					vertex_unnamed_108.y = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[1].xyz);
					vertex_unnamed_108.z = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[2].xyz);
					vertex_unnamed_196 = dot(vertex_unnamed_108.xyz, vertex_unnamed_108.xyz);
					vertex_unnamed_196 = rsqrt(vertex_unnamed_196);
					float3 vertex_unnamed_283 = vertex_unnamed_196.xxx * vertex_unnamed_108.xyz;
					vertex_unnamed_75.x = vertex_unnamed_283.x;
					vertex_unnamed_75.y = vertex_unnamed_283.y;
					vertex_unnamed_75.z = vertex_unnamed_283.z;
					vertex_unnamed_37.x = vertex_unnamed_37.x;
					vertex_unnamed_37.y = vertex_unnamed_37.y;
					float4 vertex_unnamed_296 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_296.xy.x;
					vertex_unnamed_31.y = vertex_unnamed_296.xy.y;
					float3 vertex_unnamed_307 = vertex_unnamed_37.xxx * unity_ObjectToWorld__array[0].xyz;
					vertex_unnamed_108.x = vertex_unnamed_307.x;
					vertex_unnamed_108.y = vertex_unnamed_307.y;
					vertex_unnamed_108.z = vertex_unnamed_307.z;
					float3 vertex_unnamed_320 = vertex_unnamed_37.yyy * unity_ObjectToWorld__array[1].xyz;
					vertex_unnamed_314.x = vertex_unnamed_320.x;
					vertex_unnamed_314.y = vertex_unnamed_320.y;
					vertex_unnamed_314.z = vertex_unnamed_320.z;
					float4 vertex_unnamed_327 = vertex_unnamed_108;
					float3 vertex_unnamed_331 = vertex_unnamed_327.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_331.x;
					vertex_unnamed_108.y = vertex_unnamed_331.y;
					vertex_unnamed_108.z = vertex_unnamed_331.z;
					float3 vertex_unnamed_343 = vertex_unnamed_31.xxx * unity_ObjectToWorld__array[2].xyz;
					vertex_unnamed_314.x = vertex_unnamed_343.x;
					vertex_unnamed_314.y = vertex_unnamed_343.y;
					vertex_unnamed_314.z = vertex_unnamed_343.z;
					float4 vertex_unnamed_350 = vertex_unnamed_108;
					float3 vertex_unnamed_354 = vertex_unnamed_350.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_354.x;
					vertex_unnamed_108.y = vertex_unnamed_354.y;
					vertex_unnamed_108.z = vertex_unnamed_354.z;
					float4 vertex_unnamed_361 = vertex_unnamed_31;
					float3 vertex_unnamed_366 = vertex_unnamed_361.yyy * unity_ObjectToWorld__array[3].xyz;
					vertex_unnamed_31.x = vertex_unnamed_366.x;
					vertex_unnamed_31.y = vertex_unnamed_366.y;
					vertex_unnamed_31.w = vertex_unnamed_366.z;
					float4 vertex_unnamed_373 = vertex_unnamed_31;
					float3 vertex_unnamed_377 = vertex_unnamed_373.xyw + vertex_unnamed_108.xyz;
					vertex_unnamed_31.x = vertex_unnamed_377.x;
					vertex_unnamed_31.y = vertex_unnamed_377.y;
					vertex_unnamed_31.w = vertex_unnamed_377.z;
					float4 vertex_unnamed_384 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_384.xyw.x;
					vertex_unnamed_31.y = vertex_unnamed_384.xyw.y;
					vertex_unnamed_31.w = vertex_unnamed_384.xyw.z;
					float4 vertex_unnamed_392 = vertex_unnamed_31;
					float3 vertex_unnamed_394 = -vertex_unnamed_392.xyw;
					vertex_unnamed_31.x = vertex_unnamed_394.x;
					vertex_unnamed_31.y = vertex_unnamed_394.y;
					vertex_unnamed_31.w = vertex_unnamed_394.z;
					float4 vertex_unnamed_401 = vertex_unnamed_31;
					float3 vertex_unnamed_406 = vertex_unnamed_401.xyw + _WorldSpaceCameraPos;
					vertex_unnamed_31.x = vertex_unnamed_406.x;
					vertex_unnamed_31.y = vertex_unnamed_406.y;
					vertex_unnamed_31.w = vertex_unnamed_406.z;
					float4 vertex_unnamed_413 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_413.xyw.x;
					vertex_unnamed_31.y = vertex_unnamed_413.xyw.y;
					vertex_unnamed_31.w = vertex_unnamed_413.xyw.z;
					vertex_unnamed_149.x = dot(vertex_unnamed_31.xyw, vertex_unnamed_31.xyw);
					vertex_unnamed_149.x = rsqrt(vertex_unnamed_149.x);
					float4 vertex_unnamed_431 = vertex_unnamed_31;
					float3 vertex_unnamed_435 = vertex_unnamed_431.xyw * vertex_unnamed_149.xxx;
					vertex_unnamed_31.x = vertex_unnamed_435.x;
					vertex_unnamed_31.y = vertex_unnamed_435.y;
					vertex_unnamed_31.w = vertex_unnamed_435.z;
					vertex_unnamed_31.x = dot(vertex_unnamed_75.xyz, vertex_unnamed_31.xyw);
					vertex_unnamed_448 = -vertex_unnamed_31.x;
					vertex_unnamed_31.x = max(vertex_unnamed_448, vertex_unnamed_31.x);
					vertex_unnamed_448 = -vertex_unnamed_140.x;
					vertex_unnamed_448 = vertex_unnamed_174 + vertex_unnamed_448;
					vertex_unnamed_31.x = vertex_unnamed_448 * vertex_unnamed_31.x;
					vertex_unnamed_174 = vertex_unnamed_31.x + vertex_unnamed_140.x;
				}
				vertex_unnamed_31.x = -_WeightNormal;
				vertex_unnamed_31.x += _WeightBold;
				vertex_unnamed_9.x *= vertex_unnamed_31.x;
				vertex_unnamed_9.x += _WeightNormal;
				vertex_unnamed_9.x /= 4.0f;
				vertex_unnamed_9.x += _FaceDilate;
				vertex_unnamed_9.x *= _ScaleRatioA;
				vertex_unnamed_9.x *= 0.5f;
				vertex_unnamed_174 = vertex_unnamed_174;
				vertex_unnamed_31.x = 1.0f;
				vertex_unnamed_448 = _OutlineSoftness * _ScaleRatioA;
				vertex_unnamed_448 = vertex_unnamed_174 * vertex_unnamed_448;
				vertex_unnamed_31.x = vertex_unnamed_448 + vertex_unnamed_31.x;
				vertex_unnamed_31.x = vertex_unnamed_174 / vertex_unnamed_31.x;
				vertex_unnamed_149.x = -vertex_unnamed_9.x;
				vertex_unnamed_149.x += 0.5f;
				vertex_unnamed_149.x = vertex_unnamed_31.x * vertex_unnamed_149.x;
				vertex_unnamed_549 = -0.5f;
				vertex_unnamed_196 = vertex_unnamed_549 + vertex_unnamed_149.x;
				vertex_unnamed_149.x = _OutlineWidth * _ScaleRatioA;
				vertex_unnamed_149.x *= 0.5f;
				vertex_unnamed_149.x = vertex_unnamed_31.x * vertex_unnamed_149.x;
				int4 vertex_unnamed_576 = _UIVertexColorAlwaysGammaSpace.xxxx;
				vertex_unnamed_570 = any(bool4(int4(0, 0, 0, 0).x != vertex_unnamed_576.x, int4(0, 0, 0, 0).y != vertex_unnamed_576.y, int4(0, 0, 0, 0).z != vertex_unnamed_576.z, int4(0, 0, 0, 0).w != vertex_unnamed_576.w));
				vertex_unnamed_581 = 0;
				vertex_unnamed_581 = ~vertex_unnamed_581;
				vertex_unnamed_584 = vertex_unnamed_570 ? vertex_unnamed_581 : 0;
				if (vertex_unnamed_584 != 0)
				{
					vertex_unnamed_75.x = vertex_input_3.xyz.x;
					vertex_unnamed_75.y = vertex_input_3.xyz.y;
					vertex_unnamed_75.z = vertex_input_3.xyz.z;
					vertex_unnamed_108.x = 0.084971003234386444091796875f;
					vertex_unnamed_108.y = 0.084971003234386444091796875f;
					vertex_unnamed_108.z = 0.084971003234386444091796875f;
					float4 vertex_unnamed_607 = vertex_unnamed_108;
					float3 vertex_unnamed_609 = vertex_unnamed_75.xyz * vertex_unnamed_607.xyz;
					vertex_unnamed_108.x = vertex_unnamed_609.x;
					vertex_unnamed_108.y = vertex_unnamed_609.y;
					vertex_unnamed_108.z = vertex_unnamed_609.z;
					vertex_unnamed_314.x = 0.0001630290062166750431060791015625f;
					vertex_unnamed_314.y = 0.0001630290062166750431060791015625f;
					vertex_unnamed_314.z = 0.0001630290062166750431060791015625f;
					float4 vertex_unnamed_620 = vertex_unnamed_314;
					float3 vertex_unnamed_622 = -vertex_unnamed_620.xyz;
					vertex_unnamed_314.x = vertex_unnamed_622.x;
					vertex_unnamed_314.y = vertex_unnamed_622.y;
					vertex_unnamed_314.z = vertex_unnamed_622.z;
					float4 vertex_unnamed_629 = vertex_unnamed_108;
					float3 vertex_unnamed_633 = vertex_unnamed_629.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_633.x;
					vertex_unnamed_108.y = vertex_unnamed_633.y;
					vertex_unnamed_108.z = vertex_unnamed_633.z;
					vertex_unnamed_314.x = 0.26588499546051025390625f;
					vertex_unnamed_314.y = 0.26588499546051025390625f;
					vertex_unnamed_314.z = 0.26588499546051025390625f;
					float4 vertex_unnamed_646 = vertex_unnamed_314;
					float3 vertex_unnamed_648 = vertex_unnamed_75.xyz * vertex_unnamed_646.xyz;
					vertex_unnamed_314.x = vertex_unnamed_648.x;
					vertex_unnamed_314.y = vertex_unnamed_648.y;
					vertex_unnamed_314.z = vertex_unnamed_648.z;
					vertex_unnamed_655.x = 0.736584007740020751953125f;
					vertex_unnamed_655.y = 0.736584007740020751953125f;
					vertex_unnamed_655.z = 0.736584007740020751953125f;
					float4 vertex_unnamed_660 = vertex_unnamed_314;
					float3 vertex_unnamed_663 = vertex_unnamed_660.xyz + vertex_unnamed_655;
					vertex_unnamed_314.x = vertex_unnamed_663.x;
					vertex_unnamed_314.y = vertex_unnamed_663.y;
					vertex_unnamed_314.z = vertex_unnamed_663.z;
					float4 vertex_unnamed_672 = vertex_unnamed_314;
					float3 vertex_unnamed_674 = vertex_unnamed_75.xyz * vertex_unnamed_672.xyz;
					vertex_unnamed_314.x = vertex_unnamed_674.x;
					vertex_unnamed_314.y = vertex_unnamed_674.y;
					vertex_unnamed_314.z = vertex_unnamed_674.z;
					vertex_unnamed_655.x = 0.00980184040963649749755859375f;
					vertex_unnamed_655.y = 0.00980184040963649749755859375f;
					vertex_unnamed_655.z = 0.00980184040963649749755859375f;
					vertex_unnamed_655 = -vertex_unnamed_655;
					float4 vertex_unnamed_687 = vertex_unnamed_314;
					float3 vertex_unnamed_690 = vertex_unnamed_687.xyz + vertex_unnamed_655;
					vertex_unnamed_314.x = vertex_unnamed_690.x;
					vertex_unnamed_314.y = vertex_unnamed_690.y;
					vertex_unnamed_314.z = vertex_unnamed_690.z;
					float4 vertex_unnamed_699 = vertex_unnamed_314;
					float3 vertex_unnamed_701 = vertex_unnamed_75.xyz * vertex_unnamed_699.xyz;
					vertex_unnamed_314.x = vertex_unnamed_701.x;
					vertex_unnamed_314.y = vertex_unnamed_701.y;
					vertex_unnamed_314.z = vertex_unnamed_701.z;
					vertex_unnamed_655.x = 0.0031969700939953327178955078125f;
					vertex_unnamed_655.y = 0.0031969700939953327178955078125f;
					vertex_unnamed_655.z = 0.0031969700939953327178955078125f;
					float4 vertex_unnamed_712 = vertex_unnamed_314;
					float3 vertex_unnamed_715 = vertex_unnamed_712.xyz + vertex_unnamed_655;
					vertex_unnamed_314.x = vertex_unnamed_715.x;
					vertex_unnamed_314.y = vertex_unnamed_715.y;
					vertex_unnamed_314.z = vertex_unnamed_715.z;
					vertex_unnamed_655.x = 0.07254900038242340087890625f;
					vertex_unnamed_655.y = 0.07254900038242340087890625f;
					vertex_unnamed_655.z = 0.07254900038242340087890625f;
					vertex_unnamed_728 = bool4(vertex_unnamed_75.xyzx.x < vertex_unnamed_655.xyzx.x, vertex_unnamed_75.xyzx.y < vertex_unnamed_655.xyzx.y, vertex_unnamed_75.xyzx.z < vertex_unnamed_655.xyzx.z, vertex_unnamed_75.xyzx.w < vertex_unnamed_655.xyzx.w).xyz;
					float vertex_unnamed_738;
					if (vertex_unnamed_728.x)
					{
						vertex_unnamed_738 = vertex_unnamed_108.x;
					}
					else
					{
						vertex_unnamed_738 = vertex_unnamed_314.x;
					}
					vertex_unnamed_75.x = vertex_unnamed_738;
					float vertex_unnamed_750;
					if (vertex_unnamed_728.y)
					{
						vertex_unnamed_750 = vertex_unnamed_108.y;
					}
					else
					{
						vertex_unnamed_750 = vertex_unnamed_314.y;
					}
					vertex_unnamed_75.y = vertex_unnamed_750;
					float vertex_unnamed_762;
					if (vertex_unnamed_728.z)
					{
						vertex_unnamed_762 = vertex_unnamed_108.z;
					}
					else
					{
						vertex_unnamed_762 = vertex_unnamed_314.z;
					}
					vertex_unnamed_75.z = vertex_unnamed_762;
					float4 vertex_unnamed_772 = vertex_unnamed_75;
					vertex_unnamed_75.x = vertex_unnamed_772.xyz.x;
					vertex_unnamed_75.y = vertex_unnamed_772.xyz.y;
					vertex_unnamed_75.z = vertex_unnamed_772.xyz.z;
				}
				else
				{
					vertex_unnamed_75.x = vertex_input_3.xyz.x;
					vertex_unnamed_75.y = vertex_input_3.xyz.y;
					vertex_unnamed_75.z = vertex_input_3.xyz.z;
				}
				vertex_unnamed_75.w = 1.0f;
				vertex_unnamed_108 = vertex_unnamed_75 * _FaceColor;
				float4 vertex_unnamed_794 = vertex_unnamed_108;
				float4 vertex_unnamed_796 = vertex_unnamed_108;
				float3 vertex_unnamed_798 = vertex_unnamed_794.www * vertex_unnamed_796.xyz;
				vertex_unnamed_108.x = vertex_unnamed_798.x;
				vertex_unnamed_108.y = vertex_unnamed_798.y;
				vertex_unnamed_108.z = vertex_unnamed_798.z;
				vertex_unnamed_314 = _OutlineColor.wxyz;
				vertex_unnamed_75.w *= vertex_unnamed_314.x;
				float4 vertex_unnamed_814 = vertex_unnamed_75;
				float3 vertex_unnamed_818 = vertex_unnamed_814.www * vertex_unnamed_314.yzw;
				vertex_unnamed_75.x = vertex_unnamed_818.x;
				vertex_unnamed_75.y = vertex_unnamed_818.y;
				vertex_unnamed_75.z = vertex_unnamed_818.z;
				vertex_unnamed_549 = 2.0f;
				vertex_unnamed_549 *= vertex_unnamed_149.x;
				vertex_unnamed_549 = min(vertex_unnamed_549, 1.0f);
				vertex_unnamed_549 = sqrt(vertex_unnamed_549);
				vertex_unnamed_314 = -vertex_unnamed_108;
				vertex_unnamed_75 += vertex_unnamed_314;
				vertex_unnamed_75 = vertex_unnamed_549.xxxx * vertex_unnamed_75;
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_549 = 1.0f;
				vertex_unnamed_314.x = _UnderlaySoftness * _ScaleRatioC;
				vertex_unnamed_314.x = vertex_unnamed_174 * vertex_unnamed_314.x;
				vertex_unnamed_549 += vertex_unnamed_314.x;
				vertex_unnamed_314.x = vertex_unnamed_174 / vertex_unnamed_549;
				vertex_unnamed_9.x = -vertex_unnamed_9.x;
				vertex_unnamed_9.x += 0.5f;
				vertex_unnamed_9.x = vertex_unnamed_314.x * vertex_unnamed_9.x;
				vertex_unnamed_174 = -0.5f;
				vertex_unnamed_9.x = vertex_unnamed_174 + vertex_unnamed_9.x;
				vertex_unnamed_174 = _UnderlayDilate * _ScaleRatioC;
				vertex_unnamed_174 *= 0.5f;
				vertex_unnamed_174 = vertex_unnamed_314.x * vertex_unnamed_174;
				vertex_unnamed_174 = -vertex_unnamed_174;
				vertex_unnamed_896 = vertex_unnamed_174 + vertex_unnamed_9.x;
				vertex_unnamed_9.x = _UnderlayOffsetX * _ScaleRatioC;
				vertex_unnamed_9.x = -vertex_unnamed_9.x;
				vertex_unnamed_9.x *= _GradientScale;
				vertex_unnamed_655.x = vertex_unnamed_9.x / _TextureWidth;
				vertex_unnamed_9.x = _UnderlayOffsetY * _ScaleRatioC;
				vertex_unnamed_9.x = -vertex_unnamed_9.x;
				vertex_unnamed_9.x *= _GradientScale;
				vertex_unnamed_935 = vertex_unnamed_9.x / _TextureHeight;
				vertex_unnamed_655.x = vertex_unnamed_655.x;
				vertex_unnamed_655.y = vertex_unnamed_935;
				vertex_unnamed_946 = max(_ClipRect, (-20000000000.0f).xxxx);
				vertex_unnamed_946 = min(vertex_unnamed_946, 20000000000.0f.xxxx);
				float2 vertex_unnamed_958 = -vertex_unnamed_946.xy;
				vertex_unnamed_9.x = vertex_unnamed_958.x;
				vertex_unnamed_9.w = vertex_unnamed_958.y;
				float4 vertex_unnamed_963 = vertex_unnamed_9;
				float2 vertex_unnamed_967 = vertex_unnamed_963.xw + vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_967.x;
				vertex_unnamed_9.w = vertex_unnamed_967.y;
				vertex_unnamed_972 = -vertex_unnamed_946.xy;
				vertex_unnamed_972 += vertex_unnamed_946.zw;
				vertex_unnamed_980 = vertex_unnamed_9.xw / vertex_unnamed_972;
				vertex_unnamed_62 = vertex_unnamed_62;
				float4 vertex_unnamed_986 = vertex_unnamed_108;
				vertex_unnamed_108.x = vertex_unnamed_986.xyz.x;
				vertex_unnamed_108.y = vertex_unnamed_986.xyz.y;
				vertex_unnamed_108.z = vertex_unnamed_986.xyz.z;
				vertex_unnamed_108.w = vertex_unnamed_108.w;
				vertex_unnamed_75 = vertex_unnamed_75;
				vertex_unnamed_998.x = vertex_input_0.xy.x;
				vertex_unnamed_998.y = vertex_input_0.xy.y;
				vertex_unnamed_998.z = vertex_unnamed_980.x;
				vertex_unnamed_998.w = vertex_unnamed_980.y;
				vertex_unnamed_9.x = -vertex_unnamed_149.x;
				vertex_unnamed_31.y = vertex_unnamed_9.x + vertex_unnamed_196;
				vertex_unnamed_31.z = vertex_unnamed_196 + vertex_unnamed_149.x;
				vertex_unnamed_31.x = vertex_unnamed_31.x;
				vertex_unnamed_31.w = vertex_unnamed_196;
				vertex_unnamed_149.x = max(_MaskSoftnessX, _UIMaskSoftnessX);
				vertex_unnamed_149.y = max(_MaskSoftnessY, _UIMaskSoftnessY);
				vertex_unnamed_9.x = 2.0f;
				vertex_unnamed_9.w = 2.0f;
				float4 vertex_unnamed_1046 = vertex_unnamed_9;
				float2 vertex_unnamed_1050 = vertex_unnamed_1046.xw * vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_1050.x;
				vertex_unnamed_9.w = vertex_unnamed_1050.y;
				float2 vertex_unnamed_1057 = -vertex_unnamed_946.xy;
				vertex_unnamed_37.x = vertex_unnamed_1057.x;
				vertex_unnamed_37.y = vertex_unnamed_1057.y;
				float4 vertex_unnamed_1062 = vertex_unnamed_9;
				float2 vertex_unnamed_1066 = vertex_unnamed_1062.xw + vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_1066.x;
				vertex_unnamed_9.w = vertex_unnamed_1066.y;
				float2 vertex_unnamed_1073 = -vertex_unnamed_946.zw;
				vertex_unnamed_37.x = vertex_unnamed_1073.x;
				vertex_unnamed_37.y = vertex_unnamed_1073.y;
				float2 vertex_unnamed_1082 = vertex_unnamed_9.xw + vertex_unnamed_37.xy;
				vertex_unnamed_946.x = vertex_unnamed_1082.x;
				vertex_unnamed_946.y = vertex_unnamed_1082.y;
				vertex_unnamed_9.x = 0.25f;
				vertex_unnamed_9.w = 0.25f;
				float4 vertex_unnamed_1091 = vertex_unnamed_9;
				float2 vertex_unnamed_1093 = vertex_unnamed_149 * vertex_unnamed_1091.xw;
				vertex_unnamed_9.x = vertex_unnamed_1093.x;
				vertex_unnamed_9.w = vertex_unnamed_1093.y;
				float4 vertex_unnamed_1099 = vertex_unnamed_9;
				float2 vertex_unnamed_1101 = vertex_unnamed_137 + vertex_unnamed_1099.xw;
				vertex_unnamed_9.x = vertex_unnamed_1101.x;
				vertex_unnamed_9.y = vertex_unnamed_1101.y;
				float2 vertex_unnamed_1109 = 0.25f.xx / vertex_unnamed_9.xy;
				vertex_unnamed_946.z = vertex_unnamed_1109.x;
				vertex_unnamed_946.w = vertex_unnamed_1109.y;
				float2 vertex_unnamed_1118 = vertex_unnamed_655.xy + vertex_input_0.xy;
				vertex_unnamed_9.x = vertex_unnamed_1118.x;
				vertex_unnamed_9.y = vertex_unnamed_1118.y;
				vertex_unnamed_9.z = vertex_input_3.w;
				vertex_unnamed_9.w = 0.0f;
				vertex_unnamed_314.x = vertex_unnamed_314.x;
				vertex_unnamed_314.y = vertex_unnamed_896;
				gl_Position = vertex_unnamed_62;
				vertex_output_0 = vertex_unnamed_108;
				vertex_output_1 = vertex_unnamed_75;
				vertex_output_2 = vertex_unnamed_998;
				vertex_output_3 = vertex_unnamed_31;
				vertex_output_4 = vertex_unnamed_946;
				vertex_output_5 = vertex_unnamed_9;
				vertex_output_6 = vertex_unnamed_314.xy;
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

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vertex_input_2 = stage_input.vertex_input_2;
				vertex_input_3 = stage_input.vertex_input_3;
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
				return stage_output;
			}


			float4 _UnderlayColor;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float4 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_input_2;
			static float4 fragment_input_3;
			static float4 fragment_input_4;
			static float2 fragment_input_5;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_2 : COLOR1; // vs_COLOR1
				float4 fragment_input_3 : COLOR0; // vs_COLOR0
				float4 fragment_input_4 : TEXCOORD3; // vs_TEXCOORD3
				float2 fragment_input_5 : TEXCOORD4; // vs_TEXCOORD4
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float fragment_unnamed_36;
			static float4 fragment_unnamed_51;
			static float4 fragment_unnamed_103;
			static float fragment_unnamed_122;
			static float fragment_unnamed_143;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0.xy);
				fragment_unnamed_9.x = fragment_input_1.x;
				fragment_unnamed_9.x *= fragment_unnamed_9.w;
				fragment_unnamed_36 = -fragment_input_1.z;
				fragment_unnamed_36 += fragment_unnamed_9.x;
				fragment_unnamed_36 = max(fragment_unnamed_36, 0.0f);
				fragment_unnamed_36 = min(fragment_unnamed_36, 1.0f);
				fragment_unnamed_51 = -fragment_input_2;
				fragment_unnamed_51 += fragment_input_3;
				fragment_unnamed_51 = fragment_unnamed_36.xxxx * fragment_unnamed_51;
				fragment_unnamed_51 += fragment_input_2;
				fragment_unnamed_36 = -fragment_input_1.y;
				fragment_unnamed_9.x = fragment_unnamed_36 + fragment_unnamed_9.x;
				fragment_unnamed_9.x = max(fragment_unnamed_9.x, 0.0f);
				fragment_unnamed_9.x = min(fragment_unnamed_9.x, 1.0f);
				fragment_unnamed_9 = fragment_unnamed_9.xxxx * fragment_unnamed_51;
				fragment_unnamed_51 = _MainTex.Sample(sampler_MainTex, fragment_input_4.xy);
				fragment_unnamed_51.x = fragment_input_5.x;
				fragment_unnamed_51.x *= fragment_unnamed_51.w;
				float3 fragment_unnamed_111 = _UnderlayColor.www * _UnderlayColor.xyz;
				fragment_unnamed_103.x = fragment_unnamed_111.x;
				fragment_unnamed_103.y = fragment_unnamed_111.y;
				fragment_unnamed_103.z = fragment_unnamed_111.z;
				fragment_unnamed_103.w = _UnderlayColor.w;
				fragment_unnamed_122 = -fragment_input_5.y;
				fragment_unnamed_51.x = fragment_unnamed_122 + fragment_unnamed_51.x;
				fragment_unnamed_51.x = max(fragment_unnamed_51.x, 0.0f);
				fragment_unnamed_51 = min(fragment_unnamed_51.xxxx, 1.0f.xxxx);
				fragment_unnamed_51 *= fragment_unnamed_103;
				fragment_unnamed_103.x = 1.0f;
				fragment_unnamed_143 = -fragment_unnamed_9.w;
				fragment_unnamed_103 = fragment_unnamed_143.xxxx + fragment_unnamed_103.xxxx;
				fragment_unnamed_51 *= fragment_unnamed_103;
				fragment_unnamed_9 = fragment_unnamed_51 + fragment_unnamed_9;
				fragment_unnamed_9 *= fragment_input_4.zzzz;
				fragment_output_0 = fragment_unnamed_9;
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

			#endif // defined(OUTLINE_ON) && defined(UNDERLAY_ON) && !defined(UNITY_UI_ALPHACLIP) && !defined(UNITY_UI_CLIP_RECT)


			#if defined(UNITY_UI_ALPHACLIP) && !defined(OUTLINE_ON) && !defined(UNDERLAY_ON) && !defined(UNITY_UI_CLIP_RECT)

			float _VertexOffsetX;
			float _VertexOffsetY;
			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 _ScreenParams;
			float4x4 glstate_matrix_projection; // hlslcc_mtx4x4glstate_matrix_projection
			float _ScaleX;
			float _ScaleY;
			float _GradientScale;
			float _Sharpness;
			float _PerspectiveFilter;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float3 _WorldSpaceCameraPos;
			float _WeightNormal;
			float _WeightBold;
			float _FaceDilate;
			float _ScaleRatioA;
			float _OutlineSoftness;
			float _OutlineWidth;
			int _UIVertexColorAlwaysGammaSpace;
			float4 _FaceColor;
			float4 _OutlineColor;
			float4 _ClipRect;
			float _MaskSoftnessX;
			float _UIMaskSoftnessX;
			float _MaskSoftnessY;
			float _UIMaskSoftnessY;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 glstate_matrix_projection__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_input_1;
			static float3 vertex_input_2;
			static float4 vertex_input_3;
			static float4 vertex_output_0;
			static float4 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_output_4;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : TEXCOORD0; // in_TEXCOORD0
				float4 vertex_input_1 : POSITION0; // in_POSITION0
				float3 vertex_input_2 : NORMAL0; // in_NORMAL0
				float4 vertex_input_3 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float4 vertex_output_1 : COLOR1; // vs_COLOR1
				float4 vertex_output_2 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_3 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static bool vertex_unnamed_17;
			static float4 vertex_unnamed_31;
			static float3 vertex_unnamed_37;
			static float vertex_unnamed_46;
			static float4 vertex_unnamed_62;
			static float4 vertex_unnamed_75;
			static float4 vertex_unnamed_108;
			static float2 vertex_unnamed_137;
			static float2 vertex_unnamed_140;
			static float2 vertex_unnamed_149;
			static float vertex_unnamed_174;
			static float vertex_unnamed_196;
			static bool vertex_unnamed_211;
			static float4 vertex_unnamed_314;
			static float vertex_unnamed_448;
			static bool vertex_unnamed_568;
			static int vertex_unnamed_579;
			static int vertex_unnamed_582;
			static float4 vertex_unnamed_653;
			static bool3 vertex_unnamed_736;
			static float2 vertex_unnamed_888;

			void vert_main()
			{
				vertex_unnamed_9.x = 0.0f;
				vertex_unnamed_17 = vertex_unnamed_9.x >= vertex_input_0.w;
				vertex_unnamed_9.x = float(vertex_unnamed_17);
				vertex_unnamed_31 = vertex_input_1.zwxy;
				vertex_unnamed_37.x = vertex_unnamed_31.z + _VertexOffsetX;
				vertex_unnamed_46 = vertex_unnamed_31.w + _VertexOffsetY;
				vertex_unnamed_37.x = vertex_unnamed_37.x;
				vertex_unnamed_37.y = vertex_unnamed_46;
				vertex_unnamed_37.z = vertex_unnamed_31.x;
				vertex_unnamed_37 = vertex_unnamed_37;
				vertex_unnamed_62 = vertex_unnamed_37.xxxx * unity_ObjectToWorld__array[0];
				vertex_unnamed_75 = vertex_unnamed_37.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = vertex_unnamed_37.zzzz * unity_ObjectToWorld__array[2];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = unity_ObjectToWorld__array[3] * 1.0f.xxxx;
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = vertex_unnamed_62.xxxx * unity_MatrixVP__array[0];
				vertex_unnamed_108 = vertex_unnamed_62.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_108 = vertex_unnamed_62.zzzz * unity_MatrixVP__array[2];
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_62 = vertex_unnamed_62.wwww * unity_MatrixVP__array[3];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_62 = vertex_unnamed_62;
				vertex_unnamed_62 = vertex_unnamed_62;
				vertex_unnamed_137 = vertex_unnamed_62.ww;
				vertex_unnamed_140 = _ScreenParams.xx * glstate_matrix_projection__array[0].xy;
				vertex_unnamed_149 = _ScreenParams.yy * glstate_matrix_projection__array[1].xy;
				vertex_unnamed_140 += vertex_unnamed_149;
				vertex_unnamed_149 = -vertex_unnamed_140;
				vertex_unnamed_140 = max(vertex_unnamed_140, vertex_unnamed_149);
				vertex_unnamed_140 *= float2(_ScaleX, _ScaleY);
				vertex_unnamed_137 /= vertex_unnamed_140;
				vertex_unnamed_174 = dot(vertex_unnamed_137, vertex_unnamed_137);
				vertex_unnamed_174 = rsqrt(vertex_unnamed_174);
				vertex_unnamed_140.x = -vertex_input_0.w;
				vertex_unnamed_140.x = max(vertex_unnamed_140.x, vertex_input_0.w);
				vertex_unnamed_140.x *= _GradientScale;
				vertex_unnamed_196 = 1.0f;
				vertex_unnamed_196 += _Sharpness;
				vertex_unnamed_140.x = vertex_unnamed_196 * vertex_unnamed_140.x;
				vertex_unnamed_174 *= vertex_unnamed_140.x;
				vertex_unnamed_140.x = 0.0f;
				vertex_unnamed_211 = vertex_unnamed_140.x == glstate_matrix_projection__array[3].w;
				if (vertex_unnamed_211)
				{
					vertex_unnamed_140.x = -vertex_unnamed_174;
					vertex_unnamed_140.x = max(vertex_unnamed_174, vertex_unnamed_140.x);
					vertex_unnamed_196 = 1.0f;
					vertex_unnamed_149.x = -_PerspectiveFilter;
					vertex_unnamed_196 += vertex_unnamed_149.x;
					vertex_unnamed_140.x = vertex_unnamed_196 * vertex_unnamed_140.x;
					vertex_unnamed_75.x = vertex_input_2.x;
					vertex_unnamed_75.y = vertex_input_2.y;
					vertex_unnamed_75.z = vertex_input_2.z;
					vertex_unnamed_108.x = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[0].xyz);
					vertex_unnamed_108.y = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[1].xyz);
					vertex_unnamed_108.z = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[2].xyz);
					vertex_unnamed_196 = dot(vertex_unnamed_108.xyz, vertex_unnamed_108.xyz);
					vertex_unnamed_196 = rsqrt(vertex_unnamed_196);
					float3 vertex_unnamed_283 = vertex_unnamed_196.xxx * vertex_unnamed_108.xyz;
					vertex_unnamed_75.x = vertex_unnamed_283.x;
					vertex_unnamed_75.y = vertex_unnamed_283.y;
					vertex_unnamed_75.z = vertex_unnamed_283.z;
					vertex_unnamed_37.x = vertex_unnamed_37.x;
					vertex_unnamed_37.y = vertex_unnamed_37.y;
					float4 vertex_unnamed_296 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_296.xy.x;
					vertex_unnamed_31.y = vertex_unnamed_296.xy.y;
					float3 vertex_unnamed_307 = vertex_unnamed_37.xxx * unity_ObjectToWorld__array[0].xyz;
					vertex_unnamed_108.x = vertex_unnamed_307.x;
					vertex_unnamed_108.y = vertex_unnamed_307.y;
					vertex_unnamed_108.z = vertex_unnamed_307.z;
					float3 vertex_unnamed_320 = vertex_unnamed_37.yyy * unity_ObjectToWorld__array[1].xyz;
					vertex_unnamed_314.x = vertex_unnamed_320.x;
					vertex_unnamed_314.y = vertex_unnamed_320.y;
					vertex_unnamed_314.z = vertex_unnamed_320.z;
					float4 vertex_unnamed_327 = vertex_unnamed_108;
					float3 vertex_unnamed_331 = vertex_unnamed_327.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_331.x;
					vertex_unnamed_108.y = vertex_unnamed_331.y;
					vertex_unnamed_108.z = vertex_unnamed_331.z;
					float3 vertex_unnamed_343 = vertex_unnamed_31.xxx * unity_ObjectToWorld__array[2].xyz;
					vertex_unnamed_314.x = vertex_unnamed_343.x;
					vertex_unnamed_314.y = vertex_unnamed_343.y;
					vertex_unnamed_314.z = vertex_unnamed_343.z;
					float4 vertex_unnamed_350 = vertex_unnamed_108;
					float3 vertex_unnamed_354 = vertex_unnamed_350.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_354.x;
					vertex_unnamed_108.y = vertex_unnamed_354.y;
					vertex_unnamed_108.z = vertex_unnamed_354.z;
					float4 vertex_unnamed_361 = vertex_unnamed_31;
					float3 vertex_unnamed_366 = vertex_unnamed_361.yyy * unity_ObjectToWorld__array[3].xyz;
					vertex_unnamed_31.x = vertex_unnamed_366.x;
					vertex_unnamed_31.y = vertex_unnamed_366.y;
					vertex_unnamed_31.w = vertex_unnamed_366.z;
					float4 vertex_unnamed_373 = vertex_unnamed_31;
					float3 vertex_unnamed_377 = vertex_unnamed_373.xyw + vertex_unnamed_108.xyz;
					vertex_unnamed_31.x = vertex_unnamed_377.x;
					vertex_unnamed_31.y = vertex_unnamed_377.y;
					vertex_unnamed_31.w = vertex_unnamed_377.z;
					float4 vertex_unnamed_384 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_384.xyw.x;
					vertex_unnamed_31.y = vertex_unnamed_384.xyw.y;
					vertex_unnamed_31.w = vertex_unnamed_384.xyw.z;
					float4 vertex_unnamed_392 = vertex_unnamed_31;
					float3 vertex_unnamed_394 = -vertex_unnamed_392.xyw;
					vertex_unnamed_31.x = vertex_unnamed_394.x;
					vertex_unnamed_31.y = vertex_unnamed_394.y;
					vertex_unnamed_31.w = vertex_unnamed_394.z;
					float4 vertex_unnamed_401 = vertex_unnamed_31;
					float3 vertex_unnamed_406 = vertex_unnamed_401.xyw + _WorldSpaceCameraPos;
					vertex_unnamed_31.x = vertex_unnamed_406.x;
					vertex_unnamed_31.y = vertex_unnamed_406.y;
					vertex_unnamed_31.w = vertex_unnamed_406.z;
					float4 vertex_unnamed_413 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_413.xyw.x;
					vertex_unnamed_31.y = vertex_unnamed_413.xyw.y;
					vertex_unnamed_31.w = vertex_unnamed_413.xyw.z;
					vertex_unnamed_149.x = dot(vertex_unnamed_31.xyw, vertex_unnamed_31.xyw);
					vertex_unnamed_149.x = rsqrt(vertex_unnamed_149.x);
					float4 vertex_unnamed_431 = vertex_unnamed_31;
					float3 vertex_unnamed_435 = vertex_unnamed_431.xyw * vertex_unnamed_149.xxx;
					vertex_unnamed_31.x = vertex_unnamed_435.x;
					vertex_unnamed_31.y = vertex_unnamed_435.y;
					vertex_unnamed_31.w = vertex_unnamed_435.z;
					vertex_unnamed_31.x = dot(vertex_unnamed_75.xyz, vertex_unnamed_31.xyw);
					vertex_unnamed_448 = -vertex_unnamed_31.x;
					vertex_unnamed_31.x = max(vertex_unnamed_448, vertex_unnamed_31.x);
					vertex_unnamed_448 = -vertex_unnamed_140.x;
					vertex_unnamed_448 = vertex_unnamed_174 + vertex_unnamed_448;
					vertex_unnamed_31.x = vertex_unnamed_448 * vertex_unnamed_31.x;
					vertex_unnamed_174 = vertex_unnamed_31.x + vertex_unnamed_140.x;
				}
				vertex_unnamed_31.x = -_WeightNormal;
				vertex_unnamed_31.x += _WeightBold;
				vertex_unnamed_9.x *= vertex_unnamed_31.x;
				vertex_unnamed_9.x += _WeightNormal;
				vertex_unnamed_9.x /= 4.0f;
				vertex_unnamed_9.x += _FaceDilate;
				vertex_unnamed_9.x *= _ScaleRatioA;
				vertex_unnamed_9.x *= 0.5f;
				vertex_unnamed_31.x = 1.0f;
				vertex_unnamed_448 = _OutlineSoftness * _ScaleRatioA;
				vertex_unnamed_448 = vertex_unnamed_174 * vertex_unnamed_448;
				vertex_unnamed_31.x = vertex_unnamed_448 + vertex_unnamed_31.x;
				vertex_unnamed_31.x = vertex_unnamed_174 / vertex_unnamed_31.x;
				vertex_unnamed_9.x = -vertex_unnamed_9.x;
				vertex_unnamed_9.x += 0.5f;
				vertex_unnamed_9.x = vertex_unnamed_31.x * vertex_unnamed_9.x;
				vertex_unnamed_174 = -0.5f;
				vertex_unnamed_196 = vertex_unnamed_174 + vertex_unnamed_9.x;
				vertex_unnamed_9.x = _OutlineWidth * _ScaleRatioA;
				vertex_unnamed_9.x *= 0.5f;
				vertex_unnamed_9.x = vertex_unnamed_31.x * vertex_unnamed_9.x;
				int4 vertex_unnamed_574 = _UIVertexColorAlwaysGammaSpace.xxxx;
				vertex_unnamed_568 = any(bool4(int4(0, 0, 0, 0).x != vertex_unnamed_574.x, int4(0, 0, 0, 0).y != vertex_unnamed_574.y, int4(0, 0, 0, 0).z != vertex_unnamed_574.z, int4(0, 0, 0, 0).w != vertex_unnamed_574.w));
				vertex_unnamed_579 = 0;
				vertex_unnamed_579 = ~vertex_unnamed_579;
				vertex_unnamed_582 = vertex_unnamed_568 ? vertex_unnamed_579 : 0;
				if (vertex_unnamed_582 != 0)
				{
					vertex_unnamed_75.x = vertex_input_3.xyz.x;
					vertex_unnamed_75.y = vertex_input_3.xyz.y;
					vertex_unnamed_75.z = vertex_input_3.xyz.z;
					vertex_unnamed_108.x = 0.084971003234386444091796875f;
					vertex_unnamed_108.y = 0.084971003234386444091796875f;
					vertex_unnamed_108.z = 0.084971003234386444091796875f;
					float4 vertex_unnamed_605 = vertex_unnamed_108;
					float3 vertex_unnamed_607 = vertex_unnamed_75.xyz * vertex_unnamed_605.xyz;
					vertex_unnamed_108.x = vertex_unnamed_607.x;
					vertex_unnamed_108.y = vertex_unnamed_607.y;
					vertex_unnamed_108.z = vertex_unnamed_607.z;
					vertex_unnamed_314.x = 0.0001630290062166750431060791015625f;
					vertex_unnamed_314.y = 0.0001630290062166750431060791015625f;
					vertex_unnamed_314.z = 0.0001630290062166750431060791015625f;
					float4 vertex_unnamed_618 = vertex_unnamed_314;
					float3 vertex_unnamed_620 = -vertex_unnamed_618.xyz;
					vertex_unnamed_314.x = vertex_unnamed_620.x;
					vertex_unnamed_314.y = vertex_unnamed_620.y;
					vertex_unnamed_314.z = vertex_unnamed_620.z;
					float4 vertex_unnamed_627 = vertex_unnamed_108;
					float3 vertex_unnamed_631 = vertex_unnamed_627.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_631.x;
					vertex_unnamed_108.y = vertex_unnamed_631.y;
					vertex_unnamed_108.z = vertex_unnamed_631.z;
					vertex_unnamed_314.x = 0.26588499546051025390625f;
					vertex_unnamed_314.y = 0.26588499546051025390625f;
					vertex_unnamed_314.z = 0.26588499546051025390625f;
					float4 vertex_unnamed_644 = vertex_unnamed_314;
					float3 vertex_unnamed_646 = vertex_unnamed_75.xyz * vertex_unnamed_644.xyz;
					vertex_unnamed_314.x = vertex_unnamed_646.x;
					vertex_unnamed_314.y = vertex_unnamed_646.y;
					vertex_unnamed_314.z = vertex_unnamed_646.z;
					vertex_unnamed_653.x = 0.736584007740020751953125f;
					vertex_unnamed_653.y = 0.736584007740020751953125f;
					vertex_unnamed_653.z = 0.736584007740020751953125f;
					float4 vertex_unnamed_658 = vertex_unnamed_314;
					float3 vertex_unnamed_662 = vertex_unnamed_658.xyz + vertex_unnamed_653.xyz;
					vertex_unnamed_314.x = vertex_unnamed_662.x;
					vertex_unnamed_314.y = vertex_unnamed_662.y;
					vertex_unnamed_314.z = vertex_unnamed_662.z;
					float4 vertex_unnamed_671 = vertex_unnamed_314;
					float3 vertex_unnamed_673 = vertex_unnamed_75.xyz * vertex_unnamed_671.xyz;
					vertex_unnamed_314.x = vertex_unnamed_673.x;
					vertex_unnamed_314.y = vertex_unnamed_673.y;
					vertex_unnamed_314.z = vertex_unnamed_673.z;
					vertex_unnamed_653.x = 0.00980184040963649749755859375f;
					vertex_unnamed_653.y = 0.00980184040963649749755859375f;
					vertex_unnamed_653.z = 0.00980184040963649749755859375f;
					float4 vertex_unnamed_684 = vertex_unnamed_653;
					float3 vertex_unnamed_686 = -vertex_unnamed_684.xyz;
					vertex_unnamed_653.x = vertex_unnamed_686.x;
					vertex_unnamed_653.y = vertex_unnamed_686.y;
					vertex_unnamed_653.z = vertex_unnamed_686.z;
					float4 vertex_unnamed_693 = vertex_unnamed_314;
					float3 vertex_unnamed_697 = vertex_unnamed_693.xyz + vertex_unnamed_653.xyz;
					vertex_unnamed_314.x = vertex_unnamed_697.x;
					vertex_unnamed_314.y = vertex_unnamed_697.y;
					vertex_unnamed_314.z = vertex_unnamed_697.z;
					float4 vertex_unnamed_706 = vertex_unnamed_314;
					float3 vertex_unnamed_708 = vertex_unnamed_75.xyz * vertex_unnamed_706.xyz;
					vertex_unnamed_314.x = vertex_unnamed_708.x;
					vertex_unnamed_314.y = vertex_unnamed_708.y;
					vertex_unnamed_314.z = vertex_unnamed_708.z;
					vertex_unnamed_653.x = 0.0031969700939953327178955078125f;
					vertex_unnamed_653.y = 0.0031969700939953327178955078125f;
					vertex_unnamed_653.z = 0.0031969700939953327178955078125f;
					float4 vertex_unnamed_719 = vertex_unnamed_314;
					float3 vertex_unnamed_723 = vertex_unnamed_719.xyz + vertex_unnamed_653.xyz;
					vertex_unnamed_314.x = vertex_unnamed_723.x;
					vertex_unnamed_314.y = vertex_unnamed_723.y;
					vertex_unnamed_314.z = vertex_unnamed_723.z;
					vertex_unnamed_653.x = 0.07254900038242340087890625f;
					vertex_unnamed_653.y = 0.07254900038242340087890625f;
					vertex_unnamed_653.z = 0.07254900038242340087890625f;
					vertex_unnamed_736 = bool4(vertex_unnamed_75.xyzx.x < vertex_unnamed_653.xyzx.x, vertex_unnamed_75.xyzx.y < vertex_unnamed_653.xyzx.y, vertex_unnamed_75.xyzx.z < vertex_unnamed_653.xyzx.z, vertex_unnamed_75.xyzx.w < vertex_unnamed_653.xyzx.w).xyz;
					float vertex_unnamed_746;
					if (vertex_unnamed_736.x)
					{
						vertex_unnamed_746 = vertex_unnamed_108.x;
					}
					else
					{
						vertex_unnamed_746 = vertex_unnamed_314.x;
					}
					vertex_unnamed_75.x = vertex_unnamed_746;
					float vertex_unnamed_758;
					if (vertex_unnamed_736.y)
					{
						vertex_unnamed_758 = vertex_unnamed_108.y;
					}
					else
					{
						vertex_unnamed_758 = vertex_unnamed_314.y;
					}
					vertex_unnamed_75.y = vertex_unnamed_758;
					float vertex_unnamed_770;
					if (vertex_unnamed_736.z)
					{
						vertex_unnamed_770 = vertex_unnamed_108.z;
					}
					else
					{
						vertex_unnamed_770 = vertex_unnamed_314.z;
					}
					vertex_unnamed_75.z = vertex_unnamed_770;
					float4 vertex_unnamed_780 = vertex_unnamed_75;
					vertex_unnamed_75.x = vertex_unnamed_780.xyz.x;
					vertex_unnamed_75.y = vertex_unnamed_780.xyz.y;
					vertex_unnamed_75.z = vertex_unnamed_780.xyz.z;
				}
				else
				{
					vertex_unnamed_75.x = vertex_input_3.xyz.x;
					vertex_unnamed_75.y = vertex_input_3.xyz.y;
					vertex_unnamed_75.z = vertex_input_3.xyz.z;
				}
				vertex_unnamed_75.w = vertex_input_3.w;
				vertex_unnamed_108 = vertex_unnamed_75 * _FaceColor;
				float4 vertex_unnamed_804 = vertex_unnamed_108;
				float4 vertex_unnamed_806 = vertex_unnamed_108;
				float3 vertex_unnamed_808 = vertex_unnamed_804.www * vertex_unnamed_806.xyz;
				vertex_unnamed_108.x = vertex_unnamed_808.x;
				vertex_unnamed_108.y = vertex_unnamed_808.y;
				vertex_unnamed_108.z = vertex_unnamed_808.z;
				vertex_unnamed_314 = _OutlineColor.wxyz;
				vertex_unnamed_75.w *= vertex_unnamed_314.x;
				float4 vertex_unnamed_824 = vertex_unnamed_75;
				float3 vertex_unnamed_828 = vertex_unnamed_824.www * vertex_unnamed_314.yzw;
				vertex_unnamed_75.x = vertex_unnamed_828.x;
				vertex_unnamed_75.y = vertex_unnamed_828.y;
				vertex_unnamed_75.z = vertex_unnamed_828.z;
				vertex_unnamed_174 = 2.0f;
				vertex_unnamed_174 *= vertex_unnamed_9.x;
				vertex_unnamed_174 = min(vertex_unnamed_174, 1.0f);
				vertex_unnamed_174 = sqrt(vertex_unnamed_174);
				vertex_unnamed_314 = -vertex_unnamed_108;
				vertex_unnamed_75 += vertex_unnamed_314;
				vertex_unnamed_75 = vertex_unnamed_174.xxxx * vertex_unnamed_75;
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_314 = max(_ClipRect, (-20000000000.0f).xxxx);
				vertex_unnamed_314 = min(vertex_unnamed_314, 20000000000.0f.xxxx);
				vertex_unnamed_149 = -vertex_unnamed_314.xy;
				vertex_unnamed_149 += vertex_unnamed_37.xy;
				float2 vertex_unnamed_874 = -vertex_unnamed_314.xy;
				vertex_unnamed_653.x = vertex_unnamed_874.x;
				vertex_unnamed_653.y = vertex_unnamed_874.y;
				float4 vertex_unnamed_881 = vertex_unnamed_653;
				float2 vertex_unnamed_883 = vertex_unnamed_314.zw + vertex_unnamed_881.xy;
				vertex_unnamed_653.x = vertex_unnamed_883.x;
				vertex_unnamed_653.y = vertex_unnamed_883.y;
				vertex_unnamed_888 = vertex_unnamed_149 / vertex_unnamed_653.xy;
				vertex_unnamed_62 = vertex_unnamed_62;
				float4 vertex_unnamed_894 = vertex_unnamed_108;
				vertex_unnamed_108.x = vertex_unnamed_894.xyz.x;
				vertex_unnamed_108.y = vertex_unnamed_894.xyz.y;
				vertex_unnamed_108.z = vertex_unnamed_894.xyz.z;
				vertex_unnamed_108.w = vertex_unnamed_108.w;
				vertex_unnamed_75 = vertex_unnamed_75;
				vertex_unnamed_653.x = vertex_input_0.xy.x;
				vertex_unnamed_653.y = vertex_input_0.xy.y;
				vertex_unnamed_653.z = vertex_unnamed_888.x;
				vertex_unnamed_653.w = vertex_unnamed_888.y;
				vertex_unnamed_174 = -vertex_unnamed_9.x;
				vertex_unnamed_31.y = vertex_unnamed_174 + vertex_unnamed_196;
				vertex_unnamed_31.z = vertex_unnamed_9.x + vertex_unnamed_196;
				vertex_unnamed_31.x = vertex_unnamed_31.x;
				vertex_unnamed_31.w = vertex_unnamed_196;
				vertex_unnamed_149.x = max(_MaskSoftnessX, _UIMaskSoftnessX);
				vertex_unnamed_149.y = max(_MaskSoftnessY, _UIMaskSoftnessY);
				vertex_unnamed_9.x = 2.0f;
				vertex_unnamed_9.w = 2.0f;
				float4 vertex_unnamed_951 = vertex_unnamed_9;
				float2 vertex_unnamed_955 = vertex_unnamed_951.xw * vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_955.x;
				vertex_unnamed_9.w = vertex_unnamed_955.y;
				float2 vertex_unnamed_962 = -vertex_unnamed_314.xy;
				vertex_unnamed_37.x = vertex_unnamed_962.x;
				vertex_unnamed_37.y = vertex_unnamed_962.y;
				float4 vertex_unnamed_967 = vertex_unnamed_9;
				float2 vertex_unnamed_971 = vertex_unnamed_967.xw + vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_971.x;
				vertex_unnamed_9.w = vertex_unnamed_971.y;
				float2 vertex_unnamed_978 = -vertex_unnamed_314.zw;
				vertex_unnamed_37.x = vertex_unnamed_978.x;
				vertex_unnamed_37.y = vertex_unnamed_978.y;
				float2 vertex_unnamed_987 = vertex_unnamed_9.xw + vertex_unnamed_37.xy;
				vertex_unnamed_314.x = vertex_unnamed_987.x;
				vertex_unnamed_314.y = vertex_unnamed_987.y;
				vertex_unnamed_9.x = 0.25f;
				vertex_unnamed_9.w = 0.25f;
				float4 vertex_unnamed_996 = vertex_unnamed_9;
				float2 vertex_unnamed_998 = vertex_unnamed_149 * vertex_unnamed_996.xw;
				vertex_unnamed_9.x = vertex_unnamed_998.x;
				vertex_unnamed_9.w = vertex_unnamed_998.y;
				float4 vertex_unnamed_1004 = vertex_unnamed_9;
				float2 vertex_unnamed_1006 = vertex_unnamed_137 + vertex_unnamed_1004.xw;
				vertex_unnamed_9.x = vertex_unnamed_1006.x;
				vertex_unnamed_9.y = vertex_unnamed_1006.y;
				float2 vertex_unnamed_1014 = 0.25f.xx / vertex_unnamed_9.xy;
				vertex_unnamed_314.z = vertex_unnamed_1014.x;
				vertex_unnamed_314.w = vertex_unnamed_1014.y;
				gl_Position = vertex_unnamed_62;
				vertex_output_0 = vertex_unnamed_108;
				vertex_output_1 = vertex_unnamed_75;
				vertex_output_2 = vertex_unnamed_653;
				vertex_output_3 = vertex_unnamed_31;
				vertex_output_4 = vertex_unnamed_314;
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

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vertex_input_2 = stage_input.vertex_input_2;
				vertex_input_3 = stage_input.vertex_input_3;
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


			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float4 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_input_2;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_2 : COLOR0; // vs_COLOR0
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float fragment_unnamed_36;
			static float fragment_unnamed_60;
			static bool fragment_unnamed_70;
			static int fragment_unnamed_75;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0.xy);
				fragment_unnamed_9.x = fragment_input_1.x;
				fragment_unnamed_9.x *= fragment_unnamed_9.w;
				fragment_unnamed_36 = -fragment_input_1.w;
				fragment_unnamed_9.x = fragment_unnamed_36 + fragment_unnamed_9.x;
				fragment_unnamed_9.x = max(fragment_unnamed_9.x, 0.0f);
				fragment_unnamed_9.x = min(fragment_unnamed_9.x, 1.0f);
				fragment_unnamed_9 = fragment_unnamed_9.xxxx * fragment_input_2;
				fragment_unnamed_60 = 0.001000000047497451305389404296875f;
				fragment_unnamed_60 = -fragment_unnamed_60;
				fragment_unnamed_60 = fragment_unnamed_9.w + fragment_unnamed_60;
				fragment_unnamed_70 = fragment_unnamed_60 < 0.0f;
				fragment_unnamed_75 = fragment_unnamed_70 ? (-1) : 0;
				if (fragment_unnamed_75 != 0)
				{
					discard;
				}
				fragment_output_0 = fragment_unnamed_9;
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

			#endif // defined(UNITY_UI_ALPHACLIP) && !defined(OUTLINE_ON) && !defined(UNDERLAY_ON) && !defined(UNITY_UI_CLIP_RECT)


			#if defined(OUTLINE_ON) && defined(UNITY_UI_ALPHACLIP) && !defined(UNDERLAY_ON) && !defined(UNITY_UI_CLIP_RECT)

			float _VertexOffsetX;
			float _VertexOffsetY;
			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 _ScreenParams;
			float4x4 glstate_matrix_projection; // hlslcc_mtx4x4glstate_matrix_projection
			float _ScaleX;
			float _ScaleY;
			float _GradientScale;
			float _Sharpness;
			float _PerspectiveFilter;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float3 _WorldSpaceCameraPos;
			float _WeightNormal;
			float _WeightBold;
			float _FaceDilate;
			float _ScaleRatioA;
			float _OutlineSoftness;
			float _OutlineWidth;
			int _UIVertexColorAlwaysGammaSpace;
			float4 _FaceColor;
			float4 _OutlineColor;
			float4 _ClipRect;
			float _MaskSoftnessX;
			float _UIMaskSoftnessX;
			float _MaskSoftnessY;
			float _UIMaskSoftnessY;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 glstate_matrix_projection__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_input_1;
			static float3 vertex_input_2;
			static float4 vertex_input_3;
			static float4 vertex_output_0;
			static float4 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_output_4;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : TEXCOORD0; // in_TEXCOORD0
				float4 vertex_input_1 : POSITION0; // in_POSITION0
				float3 vertex_input_2 : NORMAL0; // in_NORMAL0
				float4 vertex_input_3 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float4 vertex_output_1 : COLOR1; // vs_COLOR1
				float4 vertex_output_2 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_3 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static bool vertex_unnamed_17;
			static float4 vertex_unnamed_31;
			static float3 vertex_unnamed_37;
			static float vertex_unnamed_46;
			static float4 vertex_unnamed_62;
			static float4 vertex_unnamed_75;
			static float4 vertex_unnamed_108;
			static float2 vertex_unnamed_137;
			static float2 vertex_unnamed_140;
			static float2 vertex_unnamed_149;
			static float vertex_unnamed_174;
			static float vertex_unnamed_196;
			static bool vertex_unnamed_211;
			static float4 vertex_unnamed_314;
			static float vertex_unnamed_448;
			static bool vertex_unnamed_568;
			static int vertex_unnamed_579;
			static int vertex_unnamed_582;
			static float4 vertex_unnamed_653;
			static bool3 vertex_unnamed_736;
			static float2 vertex_unnamed_888;

			void vert_main()
			{
				vertex_unnamed_9.x = 0.0f;
				vertex_unnamed_17 = vertex_unnamed_9.x >= vertex_input_0.w;
				vertex_unnamed_9.x = float(vertex_unnamed_17);
				vertex_unnamed_31 = vertex_input_1.zwxy;
				vertex_unnamed_37.x = vertex_unnamed_31.z + _VertexOffsetX;
				vertex_unnamed_46 = vertex_unnamed_31.w + _VertexOffsetY;
				vertex_unnamed_37.x = vertex_unnamed_37.x;
				vertex_unnamed_37.y = vertex_unnamed_46;
				vertex_unnamed_37.z = vertex_unnamed_31.x;
				vertex_unnamed_37 = vertex_unnamed_37;
				vertex_unnamed_62 = vertex_unnamed_37.xxxx * unity_ObjectToWorld__array[0];
				vertex_unnamed_75 = vertex_unnamed_37.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = vertex_unnamed_37.zzzz * unity_ObjectToWorld__array[2];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = unity_ObjectToWorld__array[3] * 1.0f.xxxx;
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = vertex_unnamed_62.xxxx * unity_MatrixVP__array[0];
				vertex_unnamed_108 = vertex_unnamed_62.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_108 = vertex_unnamed_62.zzzz * unity_MatrixVP__array[2];
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_62 = vertex_unnamed_62.wwww * unity_MatrixVP__array[3];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_62 = vertex_unnamed_62;
				vertex_unnamed_62 = vertex_unnamed_62;
				vertex_unnamed_137 = vertex_unnamed_62.ww;
				vertex_unnamed_140 = _ScreenParams.xx * glstate_matrix_projection__array[0].xy;
				vertex_unnamed_149 = _ScreenParams.yy * glstate_matrix_projection__array[1].xy;
				vertex_unnamed_140 += vertex_unnamed_149;
				vertex_unnamed_149 = -vertex_unnamed_140;
				vertex_unnamed_140 = max(vertex_unnamed_140, vertex_unnamed_149);
				vertex_unnamed_140 *= float2(_ScaleX, _ScaleY);
				vertex_unnamed_137 /= vertex_unnamed_140;
				vertex_unnamed_174 = dot(vertex_unnamed_137, vertex_unnamed_137);
				vertex_unnamed_174 = rsqrt(vertex_unnamed_174);
				vertex_unnamed_140.x = -vertex_input_0.w;
				vertex_unnamed_140.x = max(vertex_unnamed_140.x, vertex_input_0.w);
				vertex_unnamed_140.x *= _GradientScale;
				vertex_unnamed_196 = 1.0f;
				vertex_unnamed_196 += _Sharpness;
				vertex_unnamed_140.x = vertex_unnamed_196 * vertex_unnamed_140.x;
				vertex_unnamed_174 *= vertex_unnamed_140.x;
				vertex_unnamed_140.x = 0.0f;
				vertex_unnamed_211 = vertex_unnamed_140.x == glstate_matrix_projection__array[3].w;
				if (vertex_unnamed_211)
				{
					vertex_unnamed_140.x = -vertex_unnamed_174;
					vertex_unnamed_140.x = max(vertex_unnamed_174, vertex_unnamed_140.x);
					vertex_unnamed_196 = 1.0f;
					vertex_unnamed_149.x = -_PerspectiveFilter;
					vertex_unnamed_196 += vertex_unnamed_149.x;
					vertex_unnamed_140.x = vertex_unnamed_196 * vertex_unnamed_140.x;
					vertex_unnamed_75.x = vertex_input_2.x;
					vertex_unnamed_75.y = vertex_input_2.y;
					vertex_unnamed_75.z = vertex_input_2.z;
					vertex_unnamed_108.x = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[0].xyz);
					vertex_unnamed_108.y = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[1].xyz);
					vertex_unnamed_108.z = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[2].xyz);
					vertex_unnamed_196 = dot(vertex_unnamed_108.xyz, vertex_unnamed_108.xyz);
					vertex_unnamed_196 = rsqrt(vertex_unnamed_196);
					float3 vertex_unnamed_283 = vertex_unnamed_196.xxx * vertex_unnamed_108.xyz;
					vertex_unnamed_75.x = vertex_unnamed_283.x;
					vertex_unnamed_75.y = vertex_unnamed_283.y;
					vertex_unnamed_75.z = vertex_unnamed_283.z;
					vertex_unnamed_37.x = vertex_unnamed_37.x;
					vertex_unnamed_37.y = vertex_unnamed_37.y;
					float4 vertex_unnamed_296 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_296.xy.x;
					vertex_unnamed_31.y = vertex_unnamed_296.xy.y;
					float3 vertex_unnamed_307 = vertex_unnamed_37.xxx * unity_ObjectToWorld__array[0].xyz;
					vertex_unnamed_108.x = vertex_unnamed_307.x;
					vertex_unnamed_108.y = vertex_unnamed_307.y;
					vertex_unnamed_108.z = vertex_unnamed_307.z;
					float3 vertex_unnamed_320 = vertex_unnamed_37.yyy * unity_ObjectToWorld__array[1].xyz;
					vertex_unnamed_314.x = vertex_unnamed_320.x;
					vertex_unnamed_314.y = vertex_unnamed_320.y;
					vertex_unnamed_314.z = vertex_unnamed_320.z;
					float4 vertex_unnamed_327 = vertex_unnamed_108;
					float3 vertex_unnamed_331 = vertex_unnamed_327.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_331.x;
					vertex_unnamed_108.y = vertex_unnamed_331.y;
					vertex_unnamed_108.z = vertex_unnamed_331.z;
					float3 vertex_unnamed_343 = vertex_unnamed_31.xxx * unity_ObjectToWorld__array[2].xyz;
					vertex_unnamed_314.x = vertex_unnamed_343.x;
					vertex_unnamed_314.y = vertex_unnamed_343.y;
					vertex_unnamed_314.z = vertex_unnamed_343.z;
					float4 vertex_unnamed_350 = vertex_unnamed_108;
					float3 vertex_unnamed_354 = vertex_unnamed_350.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_354.x;
					vertex_unnamed_108.y = vertex_unnamed_354.y;
					vertex_unnamed_108.z = vertex_unnamed_354.z;
					float4 vertex_unnamed_361 = vertex_unnamed_31;
					float3 vertex_unnamed_366 = vertex_unnamed_361.yyy * unity_ObjectToWorld__array[3].xyz;
					vertex_unnamed_31.x = vertex_unnamed_366.x;
					vertex_unnamed_31.y = vertex_unnamed_366.y;
					vertex_unnamed_31.w = vertex_unnamed_366.z;
					float4 vertex_unnamed_373 = vertex_unnamed_31;
					float3 vertex_unnamed_377 = vertex_unnamed_373.xyw + vertex_unnamed_108.xyz;
					vertex_unnamed_31.x = vertex_unnamed_377.x;
					vertex_unnamed_31.y = vertex_unnamed_377.y;
					vertex_unnamed_31.w = vertex_unnamed_377.z;
					float4 vertex_unnamed_384 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_384.xyw.x;
					vertex_unnamed_31.y = vertex_unnamed_384.xyw.y;
					vertex_unnamed_31.w = vertex_unnamed_384.xyw.z;
					float4 vertex_unnamed_392 = vertex_unnamed_31;
					float3 vertex_unnamed_394 = -vertex_unnamed_392.xyw;
					vertex_unnamed_31.x = vertex_unnamed_394.x;
					vertex_unnamed_31.y = vertex_unnamed_394.y;
					vertex_unnamed_31.w = vertex_unnamed_394.z;
					float4 vertex_unnamed_401 = vertex_unnamed_31;
					float3 vertex_unnamed_406 = vertex_unnamed_401.xyw + _WorldSpaceCameraPos;
					vertex_unnamed_31.x = vertex_unnamed_406.x;
					vertex_unnamed_31.y = vertex_unnamed_406.y;
					vertex_unnamed_31.w = vertex_unnamed_406.z;
					float4 vertex_unnamed_413 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_413.xyw.x;
					vertex_unnamed_31.y = vertex_unnamed_413.xyw.y;
					vertex_unnamed_31.w = vertex_unnamed_413.xyw.z;
					vertex_unnamed_149.x = dot(vertex_unnamed_31.xyw, vertex_unnamed_31.xyw);
					vertex_unnamed_149.x = rsqrt(vertex_unnamed_149.x);
					float4 vertex_unnamed_431 = vertex_unnamed_31;
					float3 vertex_unnamed_435 = vertex_unnamed_431.xyw * vertex_unnamed_149.xxx;
					vertex_unnamed_31.x = vertex_unnamed_435.x;
					vertex_unnamed_31.y = vertex_unnamed_435.y;
					vertex_unnamed_31.w = vertex_unnamed_435.z;
					vertex_unnamed_31.x = dot(vertex_unnamed_75.xyz, vertex_unnamed_31.xyw);
					vertex_unnamed_448 = -vertex_unnamed_31.x;
					vertex_unnamed_31.x = max(vertex_unnamed_448, vertex_unnamed_31.x);
					vertex_unnamed_448 = -vertex_unnamed_140.x;
					vertex_unnamed_448 = vertex_unnamed_174 + vertex_unnamed_448;
					vertex_unnamed_31.x = vertex_unnamed_448 * vertex_unnamed_31.x;
					vertex_unnamed_174 = vertex_unnamed_31.x + vertex_unnamed_140.x;
				}
				vertex_unnamed_31.x = -_WeightNormal;
				vertex_unnamed_31.x += _WeightBold;
				vertex_unnamed_9.x *= vertex_unnamed_31.x;
				vertex_unnamed_9.x += _WeightNormal;
				vertex_unnamed_9.x /= 4.0f;
				vertex_unnamed_9.x += _FaceDilate;
				vertex_unnamed_9.x *= _ScaleRatioA;
				vertex_unnamed_9.x *= 0.5f;
				vertex_unnamed_31.x = 1.0f;
				vertex_unnamed_448 = _OutlineSoftness * _ScaleRatioA;
				vertex_unnamed_448 = vertex_unnamed_174 * vertex_unnamed_448;
				vertex_unnamed_31.x = vertex_unnamed_448 + vertex_unnamed_31.x;
				vertex_unnamed_31.x = vertex_unnamed_174 / vertex_unnamed_31.x;
				vertex_unnamed_9.x = -vertex_unnamed_9.x;
				vertex_unnamed_9.x += 0.5f;
				vertex_unnamed_9.x = vertex_unnamed_31.x * vertex_unnamed_9.x;
				vertex_unnamed_174 = -0.5f;
				vertex_unnamed_196 = vertex_unnamed_174 + vertex_unnamed_9.x;
				vertex_unnamed_9.x = _OutlineWidth * _ScaleRatioA;
				vertex_unnamed_9.x *= 0.5f;
				vertex_unnamed_9.x = vertex_unnamed_31.x * vertex_unnamed_9.x;
				int4 vertex_unnamed_574 = _UIVertexColorAlwaysGammaSpace.xxxx;
				vertex_unnamed_568 = any(bool4(int4(0, 0, 0, 0).x != vertex_unnamed_574.x, int4(0, 0, 0, 0).y != vertex_unnamed_574.y, int4(0, 0, 0, 0).z != vertex_unnamed_574.z, int4(0, 0, 0, 0).w != vertex_unnamed_574.w));
				vertex_unnamed_579 = 0;
				vertex_unnamed_579 = ~vertex_unnamed_579;
				vertex_unnamed_582 = vertex_unnamed_568 ? vertex_unnamed_579 : 0;
				if (vertex_unnamed_582 != 0)
				{
					vertex_unnamed_75.x = vertex_input_3.xyz.x;
					vertex_unnamed_75.y = vertex_input_3.xyz.y;
					vertex_unnamed_75.z = vertex_input_3.xyz.z;
					vertex_unnamed_108.x = 0.084971003234386444091796875f;
					vertex_unnamed_108.y = 0.084971003234386444091796875f;
					vertex_unnamed_108.z = 0.084971003234386444091796875f;
					float4 vertex_unnamed_605 = vertex_unnamed_108;
					float3 vertex_unnamed_607 = vertex_unnamed_75.xyz * vertex_unnamed_605.xyz;
					vertex_unnamed_108.x = vertex_unnamed_607.x;
					vertex_unnamed_108.y = vertex_unnamed_607.y;
					vertex_unnamed_108.z = vertex_unnamed_607.z;
					vertex_unnamed_314.x = 0.0001630290062166750431060791015625f;
					vertex_unnamed_314.y = 0.0001630290062166750431060791015625f;
					vertex_unnamed_314.z = 0.0001630290062166750431060791015625f;
					float4 vertex_unnamed_618 = vertex_unnamed_314;
					float3 vertex_unnamed_620 = -vertex_unnamed_618.xyz;
					vertex_unnamed_314.x = vertex_unnamed_620.x;
					vertex_unnamed_314.y = vertex_unnamed_620.y;
					vertex_unnamed_314.z = vertex_unnamed_620.z;
					float4 vertex_unnamed_627 = vertex_unnamed_108;
					float3 vertex_unnamed_631 = vertex_unnamed_627.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_631.x;
					vertex_unnamed_108.y = vertex_unnamed_631.y;
					vertex_unnamed_108.z = vertex_unnamed_631.z;
					vertex_unnamed_314.x = 0.26588499546051025390625f;
					vertex_unnamed_314.y = 0.26588499546051025390625f;
					vertex_unnamed_314.z = 0.26588499546051025390625f;
					float4 vertex_unnamed_644 = vertex_unnamed_314;
					float3 vertex_unnamed_646 = vertex_unnamed_75.xyz * vertex_unnamed_644.xyz;
					vertex_unnamed_314.x = vertex_unnamed_646.x;
					vertex_unnamed_314.y = vertex_unnamed_646.y;
					vertex_unnamed_314.z = vertex_unnamed_646.z;
					vertex_unnamed_653.x = 0.736584007740020751953125f;
					vertex_unnamed_653.y = 0.736584007740020751953125f;
					vertex_unnamed_653.z = 0.736584007740020751953125f;
					float4 vertex_unnamed_658 = vertex_unnamed_314;
					float3 vertex_unnamed_662 = vertex_unnamed_658.xyz + vertex_unnamed_653.xyz;
					vertex_unnamed_314.x = vertex_unnamed_662.x;
					vertex_unnamed_314.y = vertex_unnamed_662.y;
					vertex_unnamed_314.z = vertex_unnamed_662.z;
					float4 vertex_unnamed_671 = vertex_unnamed_314;
					float3 vertex_unnamed_673 = vertex_unnamed_75.xyz * vertex_unnamed_671.xyz;
					vertex_unnamed_314.x = vertex_unnamed_673.x;
					vertex_unnamed_314.y = vertex_unnamed_673.y;
					vertex_unnamed_314.z = vertex_unnamed_673.z;
					vertex_unnamed_653.x = 0.00980184040963649749755859375f;
					vertex_unnamed_653.y = 0.00980184040963649749755859375f;
					vertex_unnamed_653.z = 0.00980184040963649749755859375f;
					float4 vertex_unnamed_684 = vertex_unnamed_653;
					float3 vertex_unnamed_686 = -vertex_unnamed_684.xyz;
					vertex_unnamed_653.x = vertex_unnamed_686.x;
					vertex_unnamed_653.y = vertex_unnamed_686.y;
					vertex_unnamed_653.z = vertex_unnamed_686.z;
					float4 vertex_unnamed_693 = vertex_unnamed_314;
					float3 vertex_unnamed_697 = vertex_unnamed_693.xyz + vertex_unnamed_653.xyz;
					vertex_unnamed_314.x = vertex_unnamed_697.x;
					vertex_unnamed_314.y = vertex_unnamed_697.y;
					vertex_unnamed_314.z = vertex_unnamed_697.z;
					float4 vertex_unnamed_706 = vertex_unnamed_314;
					float3 vertex_unnamed_708 = vertex_unnamed_75.xyz * vertex_unnamed_706.xyz;
					vertex_unnamed_314.x = vertex_unnamed_708.x;
					vertex_unnamed_314.y = vertex_unnamed_708.y;
					vertex_unnamed_314.z = vertex_unnamed_708.z;
					vertex_unnamed_653.x = 0.0031969700939953327178955078125f;
					vertex_unnamed_653.y = 0.0031969700939953327178955078125f;
					vertex_unnamed_653.z = 0.0031969700939953327178955078125f;
					float4 vertex_unnamed_719 = vertex_unnamed_314;
					float3 vertex_unnamed_723 = vertex_unnamed_719.xyz + vertex_unnamed_653.xyz;
					vertex_unnamed_314.x = vertex_unnamed_723.x;
					vertex_unnamed_314.y = vertex_unnamed_723.y;
					vertex_unnamed_314.z = vertex_unnamed_723.z;
					vertex_unnamed_653.x = 0.07254900038242340087890625f;
					vertex_unnamed_653.y = 0.07254900038242340087890625f;
					vertex_unnamed_653.z = 0.07254900038242340087890625f;
					vertex_unnamed_736 = bool4(vertex_unnamed_75.xyzx.x < vertex_unnamed_653.xyzx.x, vertex_unnamed_75.xyzx.y < vertex_unnamed_653.xyzx.y, vertex_unnamed_75.xyzx.z < vertex_unnamed_653.xyzx.z, vertex_unnamed_75.xyzx.w < vertex_unnamed_653.xyzx.w).xyz;
					float vertex_unnamed_746;
					if (vertex_unnamed_736.x)
					{
						vertex_unnamed_746 = vertex_unnamed_108.x;
					}
					else
					{
						vertex_unnamed_746 = vertex_unnamed_314.x;
					}
					vertex_unnamed_75.x = vertex_unnamed_746;
					float vertex_unnamed_758;
					if (vertex_unnamed_736.y)
					{
						vertex_unnamed_758 = vertex_unnamed_108.y;
					}
					else
					{
						vertex_unnamed_758 = vertex_unnamed_314.y;
					}
					vertex_unnamed_75.y = vertex_unnamed_758;
					float vertex_unnamed_770;
					if (vertex_unnamed_736.z)
					{
						vertex_unnamed_770 = vertex_unnamed_108.z;
					}
					else
					{
						vertex_unnamed_770 = vertex_unnamed_314.z;
					}
					vertex_unnamed_75.z = vertex_unnamed_770;
					float4 vertex_unnamed_780 = vertex_unnamed_75;
					vertex_unnamed_75.x = vertex_unnamed_780.xyz.x;
					vertex_unnamed_75.y = vertex_unnamed_780.xyz.y;
					vertex_unnamed_75.z = vertex_unnamed_780.xyz.z;
				}
				else
				{
					vertex_unnamed_75.x = vertex_input_3.xyz.x;
					vertex_unnamed_75.y = vertex_input_3.xyz.y;
					vertex_unnamed_75.z = vertex_input_3.xyz.z;
				}
				vertex_unnamed_75.w = vertex_input_3.w;
				vertex_unnamed_108 = vertex_unnamed_75 * _FaceColor;
				float4 vertex_unnamed_804 = vertex_unnamed_108;
				float4 vertex_unnamed_806 = vertex_unnamed_108;
				float3 vertex_unnamed_808 = vertex_unnamed_804.www * vertex_unnamed_806.xyz;
				vertex_unnamed_108.x = vertex_unnamed_808.x;
				vertex_unnamed_108.y = vertex_unnamed_808.y;
				vertex_unnamed_108.z = vertex_unnamed_808.z;
				vertex_unnamed_314 = _OutlineColor.wxyz;
				vertex_unnamed_75.w *= vertex_unnamed_314.x;
				float4 vertex_unnamed_824 = vertex_unnamed_75;
				float3 vertex_unnamed_828 = vertex_unnamed_824.www * vertex_unnamed_314.yzw;
				vertex_unnamed_75.x = vertex_unnamed_828.x;
				vertex_unnamed_75.y = vertex_unnamed_828.y;
				vertex_unnamed_75.z = vertex_unnamed_828.z;
				vertex_unnamed_174 = 2.0f;
				vertex_unnamed_174 *= vertex_unnamed_9.x;
				vertex_unnamed_174 = min(vertex_unnamed_174, 1.0f);
				vertex_unnamed_174 = sqrt(vertex_unnamed_174);
				vertex_unnamed_314 = -vertex_unnamed_108;
				vertex_unnamed_75 += vertex_unnamed_314;
				vertex_unnamed_75 = vertex_unnamed_174.xxxx * vertex_unnamed_75;
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_314 = max(_ClipRect, (-20000000000.0f).xxxx);
				vertex_unnamed_314 = min(vertex_unnamed_314, 20000000000.0f.xxxx);
				vertex_unnamed_149 = -vertex_unnamed_314.xy;
				vertex_unnamed_149 += vertex_unnamed_37.xy;
				float2 vertex_unnamed_874 = -vertex_unnamed_314.xy;
				vertex_unnamed_653.x = vertex_unnamed_874.x;
				vertex_unnamed_653.y = vertex_unnamed_874.y;
				float4 vertex_unnamed_881 = vertex_unnamed_653;
				float2 vertex_unnamed_883 = vertex_unnamed_314.zw + vertex_unnamed_881.xy;
				vertex_unnamed_653.x = vertex_unnamed_883.x;
				vertex_unnamed_653.y = vertex_unnamed_883.y;
				vertex_unnamed_888 = vertex_unnamed_149 / vertex_unnamed_653.xy;
				vertex_unnamed_62 = vertex_unnamed_62;
				float4 vertex_unnamed_894 = vertex_unnamed_108;
				vertex_unnamed_108.x = vertex_unnamed_894.xyz.x;
				vertex_unnamed_108.y = vertex_unnamed_894.xyz.y;
				vertex_unnamed_108.z = vertex_unnamed_894.xyz.z;
				vertex_unnamed_108.w = vertex_unnamed_108.w;
				vertex_unnamed_75 = vertex_unnamed_75;
				vertex_unnamed_653.x = vertex_input_0.xy.x;
				vertex_unnamed_653.y = vertex_input_0.xy.y;
				vertex_unnamed_653.z = vertex_unnamed_888.x;
				vertex_unnamed_653.w = vertex_unnamed_888.y;
				vertex_unnamed_174 = -vertex_unnamed_9.x;
				vertex_unnamed_31.y = vertex_unnamed_174 + vertex_unnamed_196;
				vertex_unnamed_31.z = vertex_unnamed_9.x + vertex_unnamed_196;
				vertex_unnamed_31.x = vertex_unnamed_31.x;
				vertex_unnamed_31.w = vertex_unnamed_196;
				vertex_unnamed_149.x = max(_MaskSoftnessX, _UIMaskSoftnessX);
				vertex_unnamed_149.y = max(_MaskSoftnessY, _UIMaskSoftnessY);
				vertex_unnamed_9.x = 2.0f;
				vertex_unnamed_9.w = 2.0f;
				float4 vertex_unnamed_951 = vertex_unnamed_9;
				float2 vertex_unnamed_955 = vertex_unnamed_951.xw * vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_955.x;
				vertex_unnamed_9.w = vertex_unnamed_955.y;
				float2 vertex_unnamed_962 = -vertex_unnamed_314.xy;
				vertex_unnamed_37.x = vertex_unnamed_962.x;
				vertex_unnamed_37.y = vertex_unnamed_962.y;
				float4 vertex_unnamed_967 = vertex_unnamed_9;
				float2 vertex_unnamed_971 = vertex_unnamed_967.xw + vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_971.x;
				vertex_unnamed_9.w = vertex_unnamed_971.y;
				float2 vertex_unnamed_978 = -vertex_unnamed_314.zw;
				vertex_unnamed_37.x = vertex_unnamed_978.x;
				vertex_unnamed_37.y = vertex_unnamed_978.y;
				float2 vertex_unnamed_987 = vertex_unnamed_9.xw + vertex_unnamed_37.xy;
				vertex_unnamed_314.x = vertex_unnamed_987.x;
				vertex_unnamed_314.y = vertex_unnamed_987.y;
				vertex_unnamed_9.x = 0.25f;
				vertex_unnamed_9.w = 0.25f;
				float4 vertex_unnamed_996 = vertex_unnamed_9;
				float2 vertex_unnamed_998 = vertex_unnamed_149 * vertex_unnamed_996.xw;
				vertex_unnamed_9.x = vertex_unnamed_998.x;
				vertex_unnamed_9.w = vertex_unnamed_998.y;
				float4 vertex_unnamed_1004 = vertex_unnamed_9;
				float2 vertex_unnamed_1006 = vertex_unnamed_137 + vertex_unnamed_1004.xw;
				vertex_unnamed_9.x = vertex_unnamed_1006.x;
				vertex_unnamed_9.y = vertex_unnamed_1006.y;
				float2 vertex_unnamed_1014 = 0.25f.xx / vertex_unnamed_9.xy;
				vertex_unnamed_314.z = vertex_unnamed_1014.x;
				vertex_unnamed_314.w = vertex_unnamed_1014.y;
				gl_Position = vertex_unnamed_62;
				vertex_output_0 = vertex_unnamed_108;
				vertex_output_1 = vertex_unnamed_75;
				vertex_output_2 = vertex_unnamed_653;
				vertex_output_3 = vertex_unnamed_31;
				vertex_output_4 = vertex_unnamed_314;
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

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vertex_input_2 = stage_input.vertex_input_2;
				vertex_input_3 = stage_input.vertex_input_3;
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


			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float4 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_input_2;
			static float4 fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_2 : COLOR1; // vs_COLOR1
				float4 fragment_input_3 : COLOR0; // vs_COLOR0
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float fragment_unnamed_36;
			static float4 fragment_unnamed_51;
			static bool fragment_unnamed_101;
			static int fragment_unnamed_107;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0.xy);
				fragment_unnamed_9.x = fragment_input_1.x;
				fragment_unnamed_9.x *= fragment_unnamed_9.w;
				fragment_unnamed_36 = -fragment_input_1.z;
				fragment_unnamed_36 += fragment_unnamed_9.x;
				fragment_unnamed_36 = max(fragment_unnamed_36, 0.0f);
				fragment_unnamed_36 = min(fragment_unnamed_36, 1.0f);
				fragment_unnamed_51 = -fragment_input_2;
				fragment_unnamed_51 += fragment_input_3;
				fragment_unnamed_51 = fragment_unnamed_36.xxxx * fragment_unnamed_51;
				fragment_unnamed_51 += fragment_input_2;
				fragment_unnamed_36 = -fragment_input_1.y;
				fragment_unnamed_9.x = fragment_unnamed_36 + fragment_unnamed_9.x;
				fragment_unnamed_9.x = max(fragment_unnamed_9.x, 0.0f);
				fragment_unnamed_9.x = min(fragment_unnamed_9.x, 1.0f);
				fragment_unnamed_9 = fragment_unnamed_9.xxxx * fragment_unnamed_51;
				fragment_unnamed_51.x = 0.001000000047497451305389404296875f;
				fragment_unnamed_51.x = -fragment_unnamed_51.x;
				fragment_unnamed_51.x = fragment_unnamed_9.w + fragment_unnamed_51.x;
				fragment_unnamed_101 = fragment_unnamed_51.x < 0.0f;
				fragment_unnamed_107 = fragment_unnamed_101 ? (-1) : 0;
				if (fragment_unnamed_107 != 0)
				{
					discard;
				}
				fragment_output_0 = fragment_unnamed_9;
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

			#endif // defined(OUTLINE_ON) && defined(UNITY_UI_ALPHACLIP) && !defined(UNDERLAY_ON) && !defined(UNITY_UI_CLIP_RECT)


			#if defined(UNDERLAY_ON) && defined(UNITY_UI_ALPHACLIP) && !defined(OUTLINE_ON) && !defined(UNITY_UI_CLIP_RECT)

			float _VertexOffsetX;
			float _VertexOffsetY;
			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 _ScreenParams;
			float4x4 glstate_matrix_projection; // hlslcc_mtx4x4glstate_matrix_projection
			float _ScaleX;
			float _ScaleY;
			float _GradientScale;
			float _Sharpness;
			float _PerspectiveFilter;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float3 _WorldSpaceCameraPos;
			float _WeightNormal;
			float _WeightBold;
			float _FaceDilate;
			float _ScaleRatioA;
			float _OutlineSoftness;
			float _OutlineWidth;
			int _UIVertexColorAlwaysGammaSpace;
			float4 _FaceColor;
			float4 _OutlineColor;
			float _UnderlaySoftness;
			float _ScaleRatioC;
			float _UnderlayDilate;
			float _UnderlayOffsetX;
			float _TextureWidth;
			float _UnderlayOffsetY;
			float _TextureHeight;
			float4 _ClipRect;
			float _MaskSoftnessX;
			float _UIMaskSoftnessX;
			float _MaskSoftnessY;
			float _UIMaskSoftnessY;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 glstate_matrix_projection__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_input_1;
			static float3 vertex_input_2;
			static float4 vertex_input_3;
			static float4 vertex_output_0;
			static float4 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_output_4;
			static float4 vertex_output_5;
			static float2 vertex_output_6;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : TEXCOORD0; // in_TEXCOORD0
				float4 vertex_input_1 : POSITION0; // in_POSITION0
				float3 vertex_input_2 : NORMAL0; // in_NORMAL0
				float4 vertex_input_3 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float4 vertex_output_1 : COLOR1; // vs_COLOR1
				float4 vertex_output_2 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_3 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD3; // vs_TEXCOORD3
				float2 vertex_output_6 : TEXCOORD4; // vs_TEXCOORD4
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static bool vertex_unnamed_17;
			static float4 vertex_unnamed_31;
			static float3 vertex_unnamed_37;
			static float vertex_unnamed_46;
			static float4 vertex_unnamed_62;
			static float4 vertex_unnamed_75;
			static float4 vertex_unnamed_108;
			static float2 vertex_unnamed_137;
			static float2 vertex_unnamed_140;
			static float2 vertex_unnamed_149;
			static float vertex_unnamed_174;
			static float vertex_unnamed_196;
			static bool vertex_unnamed_211;
			static float4 vertex_unnamed_314;
			static float vertex_unnamed_448;
			static float vertex_unnamed_549;
			static bool vertex_unnamed_570;
			static int vertex_unnamed_581;
			static int vertex_unnamed_584;
			static float3 vertex_unnamed_655;
			static bool3 vertex_unnamed_728;
			static float vertex_unnamed_896;
			static float vertex_unnamed_935;
			static float4 vertex_unnamed_946;
			static float2 vertex_unnamed_972;
			static float2 vertex_unnamed_980;
			static float4 vertex_unnamed_998;

			void vert_main()
			{
				vertex_unnamed_9.x = 0.0f;
				vertex_unnamed_17 = vertex_unnamed_9.x >= vertex_input_0.w;
				vertex_unnamed_9.x = float(vertex_unnamed_17);
				vertex_unnamed_31 = vertex_input_1.zwxy;
				vertex_unnamed_37.x = vertex_unnamed_31.z + _VertexOffsetX;
				vertex_unnamed_46 = vertex_unnamed_31.w + _VertexOffsetY;
				vertex_unnamed_37.x = vertex_unnamed_37.x;
				vertex_unnamed_37.y = vertex_unnamed_46;
				vertex_unnamed_37.z = vertex_unnamed_31.x;
				vertex_unnamed_37 = vertex_unnamed_37;
				vertex_unnamed_62 = vertex_unnamed_37.xxxx * unity_ObjectToWorld__array[0];
				vertex_unnamed_75 = vertex_unnamed_37.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = vertex_unnamed_37.zzzz * unity_ObjectToWorld__array[2];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = unity_ObjectToWorld__array[3] * 1.0f.xxxx;
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = vertex_unnamed_62.xxxx * unity_MatrixVP__array[0];
				vertex_unnamed_108 = vertex_unnamed_62.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_108 = vertex_unnamed_62.zzzz * unity_MatrixVP__array[2];
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_62 = vertex_unnamed_62.wwww * unity_MatrixVP__array[3];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_62 = vertex_unnamed_62;
				vertex_unnamed_62 = vertex_unnamed_62;
				vertex_unnamed_137 = vertex_unnamed_62.ww;
				vertex_unnamed_140 = _ScreenParams.xx * glstate_matrix_projection__array[0].xy;
				vertex_unnamed_149 = _ScreenParams.yy * glstate_matrix_projection__array[1].xy;
				vertex_unnamed_140 += vertex_unnamed_149;
				vertex_unnamed_149 = -vertex_unnamed_140;
				vertex_unnamed_140 = max(vertex_unnamed_140, vertex_unnamed_149);
				vertex_unnamed_140 *= float2(_ScaleX, _ScaleY);
				vertex_unnamed_137 /= vertex_unnamed_140;
				vertex_unnamed_174 = dot(vertex_unnamed_137, vertex_unnamed_137);
				vertex_unnamed_174 = rsqrt(vertex_unnamed_174);
				vertex_unnamed_140.x = -vertex_input_0.w;
				vertex_unnamed_140.x = max(vertex_unnamed_140.x, vertex_input_0.w);
				vertex_unnamed_140.x *= _GradientScale;
				vertex_unnamed_196 = 1.0f;
				vertex_unnamed_196 += _Sharpness;
				vertex_unnamed_140.x = vertex_unnamed_196 * vertex_unnamed_140.x;
				vertex_unnamed_174 *= vertex_unnamed_140.x;
				vertex_unnamed_140.x = 0.0f;
				vertex_unnamed_211 = vertex_unnamed_140.x == glstate_matrix_projection__array[3].w;
				if (vertex_unnamed_211)
				{
					vertex_unnamed_140.x = -vertex_unnamed_174;
					vertex_unnamed_140.x = max(vertex_unnamed_174, vertex_unnamed_140.x);
					vertex_unnamed_196 = 1.0f;
					vertex_unnamed_149.x = -_PerspectiveFilter;
					vertex_unnamed_196 += vertex_unnamed_149.x;
					vertex_unnamed_140.x = vertex_unnamed_196 * vertex_unnamed_140.x;
					vertex_unnamed_75.x = vertex_input_2.x;
					vertex_unnamed_75.y = vertex_input_2.y;
					vertex_unnamed_75.z = vertex_input_2.z;
					vertex_unnamed_108.x = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[0].xyz);
					vertex_unnamed_108.y = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[1].xyz);
					vertex_unnamed_108.z = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[2].xyz);
					vertex_unnamed_196 = dot(vertex_unnamed_108.xyz, vertex_unnamed_108.xyz);
					vertex_unnamed_196 = rsqrt(vertex_unnamed_196);
					float3 vertex_unnamed_283 = vertex_unnamed_196.xxx * vertex_unnamed_108.xyz;
					vertex_unnamed_75.x = vertex_unnamed_283.x;
					vertex_unnamed_75.y = vertex_unnamed_283.y;
					vertex_unnamed_75.z = vertex_unnamed_283.z;
					vertex_unnamed_37.x = vertex_unnamed_37.x;
					vertex_unnamed_37.y = vertex_unnamed_37.y;
					float4 vertex_unnamed_296 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_296.xy.x;
					vertex_unnamed_31.y = vertex_unnamed_296.xy.y;
					float3 vertex_unnamed_307 = vertex_unnamed_37.xxx * unity_ObjectToWorld__array[0].xyz;
					vertex_unnamed_108.x = vertex_unnamed_307.x;
					vertex_unnamed_108.y = vertex_unnamed_307.y;
					vertex_unnamed_108.z = vertex_unnamed_307.z;
					float3 vertex_unnamed_320 = vertex_unnamed_37.yyy * unity_ObjectToWorld__array[1].xyz;
					vertex_unnamed_314.x = vertex_unnamed_320.x;
					vertex_unnamed_314.y = vertex_unnamed_320.y;
					vertex_unnamed_314.z = vertex_unnamed_320.z;
					float4 vertex_unnamed_327 = vertex_unnamed_108;
					float3 vertex_unnamed_331 = vertex_unnamed_327.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_331.x;
					vertex_unnamed_108.y = vertex_unnamed_331.y;
					vertex_unnamed_108.z = vertex_unnamed_331.z;
					float3 vertex_unnamed_343 = vertex_unnamed_31.xxx * unity_ObjectToWorld__array[2].xyz;
					vertex_unnamed_314.x = vertex_unnamed_343.x;
					vertex_unnamed_314.y = vertex_unnamed_343.y;
					vertex_unnamed_314.z = vertex_unnamed_343.z;
					float4 vertex_unnamed_350 = vertex_unnamed_108;
					float3 vertex_unnamed_354 = vertex_unnamed_350.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_354.x;
					vertex_unnamed_108.y = vertex_unnamed_354.y;
					vertex_unnamed_108.z = vertex_unnamed_354.z;
					float4 vertex_unnamed_361 = vertex_unnamed_31;
					float3 vertex_unnamed_366 = vertex_unnamed_361.yyy * unity_ObjectToWorld__array[3].xyz;
					vertex_unnamed_31.x = vertex_unnamed_366.x;
					vertex_unnamed_31.y = vertex_unnamed_366.y;
					vertex_unnamed_31.w = vertex_unnamed_366.z;
					float4 vertex_unnamed_373 = vertex_unnamed_31;
					float3 vertex_unnamed_377 = vertex_unnamed_373.xyw + vertex_unnamed_108.xyz;
					vertex_unnamed_31.x = vertex_unnamed_377.x;
					vertex_unnamed_31.y = vertex_unnamed_377.y;
					vertex_unnamed_31.w = vertex_unnamed_377.z;
					float4 vertex_unnamed_384 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_384.xyw.x;
					vertex_unnamed_31.y = vertex_unnamed_384.xyw.y;
					vertex_unnamed_31.w = vertex_unnamed_384.xyw.z;
					float4 vertex_unnamed_392 = vertex_unnamed_31;
					float3 vertex_unnamed_394 = -vertex_unnamed_392.xyw;
					vertex_unnamed_31.x = vertex_unnamed_394.x;
					vertex_unnamed_31.y = vertex_unnamed_394.y;
					vertex_unnamed_31.w = vertex_unnamed_394.z;
					float4 vertex_unnamed_401 = vertex_unnamed_31;
					float3 vertex_unnamed_406 = vertex_unnamed_401.xyw + _WorldSpaceCameraPos;
					vertex_unnamed_31.x = vertex_unnamed_406.x;
					vertex_unnamed_31.y = vertex_unnamed_406.y;
					vertex_unnamed_31.w = vertex_unnamed_406.z;
					float4 vertex_unnamed_413 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_413.xyw.x;
					vertex_unnamed_31.y = vertex_unnamed_413.xyw.y;
					vertex_unnamed_31.w = vertex_unnamed_413.xyw.z;
					vertex_unnamed_149.x = dot(vertex_unnamed_31.xyw, vertex_unnamed_31.xyw);
					vertex_unnamed_149.x = rsqrt(vertex_unnamed_149.x);
					float4 vertex_unnamed_431 = vertex_unnamed_31;
					float3 vertex_unnamed_435 = vertex_unnamed_431.xyw * vertex_unnamed_149.xxx;
					vertex_unnamed_31.x = vertex_unnamed_435.x;
					vertex_unnamed_31.y = vertex_unnamed_435.y;
					vertex_unnamed_31.w = vertex_unnamed_435.z;
					vertex_unnamed_31.x = dot(vertex_unnamed_75.xyz, vertex_unnamed_31.xyw);
					vertex_unnamed_448 = -vertex_unnamed_31.x;
					vertex_unnamed_31.x = max(vertex_unnamed_448, vertex_unnamed_31.x);
					vertex_unnamed_448 = -vertex_unnamed_140.x;
					vertex_unnamed_448 = vertex_unnamed_174 + vertex_unnamed_448;
					vertex_unnamed_31.x = vertex_unnamed_448 * vertex_unnamed_31.x;
					vertex_unnamed_174 = vertex_unnamed_31.x + vertex_unnamed_140.x;
				}
				vertex_unnamed_31.x = -_WeightNormal;
				vertex_unnamed_31.x += _WeightBold;
				vertex_unnamed_9.x *= vertex_unnamed_31.x;
				vertex_unnamed_9.x += _WeightNormal;
				vertex_unnamed_9.x /= 4.0f;
				vertex_unnamed_9.x += _FaceDilate;
				vertex_unnamed_9.x *= _ScaleRatioA;
				vertex_unnamed_9.x *= 0.5f;
				vertex_unnamed_174 = vertex_unnamed_174;
				vertex_unnamed_31.x = 1.0f;
				vertex_unnamed_448 = _OutlineSoftness * _ScaleRatioA;
				vertex_unnamed_448 = vertex_unnamed_174 * vertex_unnamed_448;
				vertex_unnamed_31.x = vertex_unnamed_448 + vertex_unnamed_31.x;
				vertex_unnamed_31.x = vertex_unnamed_174 / vertex_unnamed_31.x;
				vertex_unnamed_149.x = -vertex_unnamed_9.x;
				vertex_unnamed_149.x += 0.5f;
				vertex_unnamed_149.x = vertex_unnamed_31.x * vertex_unnamed_149.x;
				vertex_unnamed_549 = -0.5f;
				vertex_unnamed_196 = vertex_unnamed_549 + vertex_unnamed_149.x;
				vertex_unnamed_149.x = _OutlineWidth * _ScaleRatioA;
				vertex_unnamed_149.x *= 0.5f;
				vertex_unnamed_149.x = vertex_unnamed_31.x * vertex_unnamed_149.x;
				int4 vertex_unnamed_576 = _UIVertexColorAlwaysGammaSpace.xxxx;
				vertex_unnamed_570 = any(bool4(int4(0, 0, 0, 0).x != vertex_unnamed_576.x, int4(0, 0, 0, 0).y != vertex_unnamed_576.y, int4(0, 0, 0, 0).z != vertex_unnamed_576.z, int4(0, 0, 0, 0).w != vertex_unnamed_576.w));
				vertex_unnamed_581 = 0;
				vertex_unnamed_581 = ~vertex_unnamed_581;
				vertex_unnamed_584 = vertex_unnamed_570 ? vertex_unnamed_581 : 0;
				if (vertex_unnamed_584 != 0)
				{
					vertex_unnamed_75.x = vertex_input_3.xyz.x;
					vertex_unnamed_75.y = vertex_input_3.xyz.y;
					vertex_unnamed_75.z = vertex_input_3.xyz.z;
					vertex_unnamed_108.x = 0.084971003234386444091796875f;
					vertex_unnamed_108.y = 0.084971003234386444091796875f;
					vertex_unnamed_108.z = 0.084971003234386444091796875f;
					float4 vertex_unnamed_607 = vertex_unnamed_108;
					float3 vertex_unnamed_609 = vertex_unnamed_75.xyz * vertex_unnamed_607.xyz;
					vertex_unnamed_108.x = vertex_unnamed_609.x;
					vertex_unnamed_108.y = vertex_unnamed_609.y;
					vertex_unnamed_108.z = vertex_unnamed_609.z;
					vertex_unnamed_314.x = 0.0001630290062166750431060791015625f;
					vertex_unnamed_314.y = 0.0001630290062166750431060791015625f;
					vertex_unnamed_314.z = 0.0001630290062166750431060791015625f;
					float4 vertex_unnamed_620 = vertex_unnamed_314;
					float3 vertex_unnamed_622 = -vertex_unnamed_620.xyz;
					vertex_unnamed_314.x = vertex_unnamed_622.x;
					vertex_unnamed_314.y = vertex_unnamed_622.y;
					vertex_unnamed_314.z = vertex_unnamed_622.z;
					float4 vertex_unnamed_629 = vertex_unnamed_108;
					float3 vertex_unnamed_633 = vertex_unnamed_629.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_633.x;
					vertex_unnamed_108.y = vertex_unnamed_633.y;
					vertex_unnamed_108.z = vertex_unnamed_633.z;
					vertex_unnamed_314.x = 0.26588499546051025390625f;
					vertex_unnamed_314.y = 0.26588499546051025390625f;
					vertex_unnamed_314.z = 0.26588499546051025390625f;
					float4 vertex_unnamed_646 = vertex_unnamed_314;
					float3 vertex_unnamed_648 = vertex_unnamed_75.xyz * vertex_unnamed_646.xyz;
					vertex_unnamed_314.x = vertex_unnamed_648.x;
					vertex_unnamed_314.y = vertex_unnamed_648.y;
					vertex_unnamed_314.z = vertex_unnamed_648.z;
					vertex_unnamed_655.x = 0.736584007740020751953125f;
					vertex_unnamed_655.y = 0.736584007740020751953125f;
					vertex_unnamed_655.z = 0.736584007740020751953125f;
					float4 vertex_unnamed_660 = vertex_unnamed_314;
					float3 vertex_unnamed_663 = vertex_unnamed_660.xyz + vertex_unnamed_655;
					vertex_unnamed_314.x = vertex_unnamed_663.x;
					vertex_unnamed_314.y = vertex_unnamed_663.y;
					vertex_unnamed_314.z = vertex_unnamed_663.z;
					float4 vertex_unnamed_672 = vertex_unnamed_314;
					float3 vertex_unnamed_674 = vertex_unnamed_75.xyz * vertex_unnamed_672.xyz;
					vertex_unnamed_314.x = vertex_unnamed_674.x;
					vertex_unnamed_314.y = vertex_unnamed_674.y;
					vertex_unnamed_314.z = vertex_unnamed_674.z;
					vertex_unnamed_655.x = 0.00980184040963649749755859375f;
					vertex_unnamed_655.y = 0.00980184040963649749755859375f;
					vertex_unnamed_655.z = 0.00980184040963649749755859375f;
					vertex_unnamed_655 = -vertex_unnamed_655;
					float4 vertex_unnamed_687 = vertex_unnamed_314;
					float3 vertex_unnamed_690 = vertex_unnamed_687.xyz + vertex_unnamed_655;
					vertex_unnamed_314.x = vertex_unnamed_690.x;
					vertex_unnamed_314.y = vertex_unnamed_690.y;
					vertex_unnamed_314.z = vertex_unnamed_690.z;
					float4 vertex_unnamed_699 = vertex_unnamed_314;
					float3 vertex_unnamed_701 = vertex_unnamed_75.xyz * vertex_unnamed_699.xyz;
					vertex_unnamed_314.x = vertex_unnamed_701.x;
					vertex_unnamed_314.y = vertex_unnamed_701.y;
					vertex_unnamed_314.z = vertex_unnamed_701.z;
					vertex_unnamed_655.x = 0.0031969700939953327178955078125f;
					vertex_unnamed_655.y = 0.0031969700939953327178955078125f;
					vertex_unnamed_655.z = 0.0031969700939953327178955078125f;
					float4 vertex_unnamed_712 = vertex_unnamed_314;
					float3 vertex_unnamed_715 = vertex_unnamed_712.xyz + vertex_unnamed_655;
					vertex_unnamed_314.x = vertex_unnamed_715.x;
					vertex_unnamed_314.y = vertex_unnamed_715.y;
					vertex_unnamed_314.z = vertex_unnamed_715.z;
					vertex_unnamed_655.x = 0.07254900038242340087890625f;
					vertex_unnamed_655.y = 0.07254900038242340087890625f;
					vertex_unnamed_655.z = 0.07254900038242340087890625f;
					vertex_unnamed_728 = bool4(vertex_unnamed_75.xyzx.x < vertex_unnamed_655.xyzx.x, vertex_unnamed_75.xyzx.y < vertex_unnamed_655.xyzx.y, vertex_unnamed_75.xyzx.z < vertex_unnamed_655.xyzx.z, vertex_unnamed_75.xyzx.w < vertex_unnamed_655.xyzx.w).xyz;
					float vertex_unnamed_738;
					if (vertex_unnamed_728.x)
					{
						vertex_unnamed_738 = vertex_unnamed_108.x;
					}
					else
					{
						vertex_unnamed_738 = vertex_unnamed_314.x;
					}
					vertex_unnamed_75.x = vertex_unnamed_738;
					float vertex_unnamed_750;
					if (vertex_unnamed_728.y)
					{
						vertex_unnamed_750 = vertex_unnamed_108.y;
					}
					else
					{
						vertex_unnamed_750 = vertex_unnamed_314.y;
					}
					vertex_unnamed_75.y = vertex_unnamed_750;
					float vertex_unnamed_762;
					if (vertex_unnamed_728.z)
					{
						vertex_unnamed_762 = vertex_unnamed_108.z;
					}
					else
					{
						vertex_unnamed_762 = vertex_unnamed_314.z;
					}
					vertex_unnamed_75.z = vertex_unnamed_762;
					float4 vertex_unnamed_772 = vertex_unnamed_75;
					vertex_unnamed_75.x = vertex_unnamed_772.xyz.x;
					vertex_unnamed_75.y = vertex_unnamed_772.xyz.y;
					vertex_unnamed_75.z = vertex_unnamed_772.xyz.z;
				}
				else
				{
					vertex_unnamed_75.x = vertex_input_3.xyz.x;
					vertex_unnamed_75.y = vertex_input_3.xyz.y;
					vertex_unnamed_75.z = vertex_input_3.xyz.z;
				}
				vertex_unnamed_75.w = 1.0f;
				vertex_unnamed_108 = vertex_unnamed_75 * _FaceColor;
				float4 vertex_unnamed_794 = vertex_unnamed_108;
				float4 vertex_unnamed_796 = vertex_unnamed_108;
				float3 vertex_unnamed_798 = vertex_unnamed_794.www * vertex_unnamed_796.xyz;
				vertex_unnamed_108.x = vertex_unnamed_798.x;
				vertex_unnamed_108.y = vertex_unnamed_798.y;
				vertex_unnamed_108.z = vertex_unnamed_798.z;
				vertex_unnamed_314 = _OutlineColor.wxyz;
				vertex_unnamed_75.w *= vertex_unnamed_314.x;
				float4 vertex_unnamed_814 = vertex_unnamed_75;
				float3 vertex_unnamed_818 = vertex_unnamed_814.www * vertex_unnamed_314.yzw;
				vertex_unnamed_75.x = vertex_unnamed_818.x;
				vertex_unnamed_75.y = vertex_unnamed_818.y;
				vertex_unnamed_75.z = vertex_unnamed_818.z;
				vertex_unnamed_549 = 2.0f;
				vertex_unnamed_549 *= vertex_unnamed_149.x;
				vertex_unnamed_549 = min(vertex_unnamed_549, 1.0f);
				vertex_unnamed_549 = sqrt(vertex_unnamed_549);
				vertex_unnamed_314 = -vertex_unnamed_108;
				vertex_unnamed_75 += vertex_unnamed_314;
				vertex_unnamed_75 = vertex_unnamed_549.xxxx * vertex_unnamed_75;
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_549 = 1.0f;
				vertex_unnamed_314.x = _UnderlaySoftness * _ScaleRatioC;
				vertex_unnamed_314.x = vertex_unnamed_174 * vertex_unnamed_314.x;
				vertex_unnamed_549 += vertex_unnamed_314.x;
				vertex_unnamed_314.x = vertex_unnamed_174 / vertex_unnamed_549;
				vertex_unnamed_9.x = -vertex_unnamed_9.x;
				vertex_unnamed_9.x += 0.5f;
				vertex_unnamed_9.x = vertex_unnamed_314.x * vertex_unnamed_9.x;
				vertex_unnamed_174 = -0.5f;
				vertex_unnamed_9.x = vertex_unnamed_174 + vertex_unnamed_9.x;
				vertex_unnamed_174 = _UnderlayDilate * _ScaleRatioC;
				vertex_unnamed_174 *= 0.5f;
				vertex_unnamed_174 = vertex_unnamed_314.x * vertex_unnamed_174;
				vertex_unnamed_174 = -vertex_unnamed_174;
				vertex_unnamed_896 = vertex_unnamed_174 + vertex_unnamed_9.x;
				vertex_unnamed_9.x = _UnderlayOffsetX * _ScaleRatioC;
				vertex_unnamed_9.x = -vertex_unnamed_9.x;
				vertex_unnamed_9.x *= _GradientScale;
				vertex_unnamed_655.x = vertex_unnamed_9.x / _TextureWidth;
				vertex_unnamed_9.x = _UnderlayOffsetY * _ScaleRatioC;
				vertex_unnamed_9.x = -vertex_unnamed_9.x;
				vertex_unnamed_9.x *= _GradientScale;
				vertex_unnamed_935 = vertex_unnamed_9.x / _TextureHeight;
				vertex_unnamed_655.x = vertex_unnamed_655.x;
				vertex_unnamed_655.y = vertex_unnamed_935;
				vertex_unnamed_946 = max(_ClipRect, (-20000000000.0f).xxxx);
				vertex_unnamed_946 = min(vertex_unnamed_946, 20000000000.0f.xxxx);
				float2 vertex_unnamed_958 = -vertex_unnamed_946.xy;
				vertex_unnamed_9.x = vertex_unnamed_958.x;
				vertex_unnamed_9.w = vertex_unnamed_958.y;
				float4 vertex_unnamed_963 = vertex_unnamed_9;
				float2 vertex_unnamed_967 = vertex_unnamed_963.xw + vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_967.x;
				vertex_unnamed_9.w = vertex_unnamed_967.y;
				vertex_unnamed_972 = -vertex_unnamed_946.xy;
				vertex_unnamed_972 += vertex_unnamed_946.zw;
				vertex_unnamed_980 = vertex_unnamed_9.xw / vertex_unnamed_972;
				vertex_unnamed_62 = vertex_unnamed_62;
				float4 vertex_unnamed_986 = vertex_unnamed_108;
				vertex_unnamed_108.x = vertex_unnamed_986.xyz.x;
				vertex_unnamed_108.y = vertex_unnamed_986.xyz.y;
				vertex_unnamed_108.z = vertex_unnamed_986.xyz.z;
				vertex_unnamed_108.w = vertex_unnamed_108.w;
				vertex_unnamed_75 = vertex_unnamed_75;
				vertex_unnamed_998.x = vertex_input_0.xy.x;
				vertex_unnamed_998.y = vertex_input_0.xy.y;
				vertex_unnamed_998.z = vertex_unnamed_980.x;
				vertex_unnamed_998.w = vertex_unnamed_980.y;
				vertex_unnamed_9.x = -vertex_unnamed_149.x;
				vertex_unnamed_31.y = vertex_unnamed_9.x + vertex_unnamed_196;
				vertex_unnamed_31.z = vertex_unnamed_196 + vertex_unnamed_149.x;
				vertex_unnamed_31.x = vertex_unnamed_31.x;
				vertex_unnamed_31.w = vertex_unnamed_196;
				vertex_unnamed_149.x = max(_MaskSoftnessX, _UIMaskSoftnessX);
				vertex_unnamed_149.y = max(_MaskSoftnessY, _UIMaskSoftnessY);
				vertex_unnamed_9.x = 2.0f;
				vertex_unnamed_9.w = 2.0f;
				float4 vertex_unnamed_1046 = vertex_unnamed_9;
				float2 vertex_unnamed_1050 = vertex_unnamed_1046.xw * vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_1050.x;
				vertex_unnamed_9.w = vertex_unnamed_1050.y;
				float2 vertex_unnamed_1057 = -vertex_unnamed_946.xy;
				vertex_unnamed_37.x = vertex_unnamed_1057.x;
				vertex_unnamed_37.y = vertex_unnamed_1057.y;
				float4 vertex_unnamed_1062 = vertex_unnamed_9;
				float2 vertex_unnamed_1066 = vertex_unnamed_1062.xw + vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_1066.x;
				vertex_unnamed_9.w = vertex_unnamed_1066.y;
				float2 vertex_unnamed_1073 = -vertex_unnamed_946.zw;
				vertex_unnamed_37.x = vertex_unnamed_1073.x;
				vertex_unnamed_37.y = vertex_unnamed_1073.y;
				float2 vertex_unnamed_1082 = vertex_unnamed_9.xw + vertex_unnamed_37.xy;
				vertex_unnamed_946.x = vertex_unnamed_1082.x;
				vertex_unnamed_946.y = vertex_unnamed_1082.y;
				vertex_unnamed_9.x = 0.25f;
				vertex_unnamed_9.w = 0.25f;
				float4 vertex_unnamed_1091 = vertex_unnamed_9;
				float2 vertex_unnamed_1093 = vertex_unnamed_149 * vertex_unnamed_1091.xw;
				vertex_unnamed_9.x = vertex_unnamed_1093.x;
				vertex_unnamed_9.w = vertex_unnamed_1093.y;
				float4 vertex_unnamed_1099 = vertex_unnamed_9;
				float2 vertex_unnamed_1101 = vertex_unnamed_137 + vertex_unnamed_1099.xw;
				vertex_unnamed_9.x = vertex_unnamed_1101.x;
				vertex_unnamed_9.y = vertex_unnamed_1101.y;
				float2 vertex_unnamed_1109 = 0.25f.xx / vertex_unnamed_9.xy;
				vertex_unnamed_946.z = vertex_unnamed_1109.x;
				vertex_unnamed_946.w = vertex_unnamed_1109.y;
				float2 vertex_unnamed_1118 = vertex_unnamed_655.xy + vertex_input_0.xy;
				vertex_unnamed_9.x = vertex_unnamed_1118.x;
				vertex_unnamed_9.y = vertex_unnamed_1118.y;
				vertex_unnamed_9.z = vertex_input_3.w;
				vertex_unnamed_9.w = 0.0f;
				vertex_unnamed_314.x = vertex_unnamed_314.x;
				vertex_unnamed_314.y = vertex_unnamed_896;
				gl_Position = vertex_unnamed_62;
				vertex_output_0 = vertex_unnamed_108;
				vertex_output_1 = vertex_unnamed_75;
				vertex_output_2 = vertex_unnamed_998;
				vertex_output_3 = vertex_unnamed_31;
				vertex_output_4 = vertex_unnamed_946;
				vertex_output_5 = vertex_unnamed_9;
				vertex_output_6 = vertex_unnamed_314.xy;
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

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vertex_input_2 = stage_input.vertex_input_2;
				vertex_input_3 = stage_input.vertex_input_3;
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
				return stage_output;
			}


			float4 _UnderlayColor;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float4 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_input_2;
			static float4 fragment_input_3;
			static float2 fragment_input_4;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_2 : COLOR0; // vs_COLOR0
				float4 fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
				float2 fragment_input_4 : TEXCOORD4; // vs_TEXCOORD4
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float fragment_unnamed_36;
			static float4 fragment_unnamed_60;
			static float4 fragment_unnamed_77;
			static float fragment_unnamed_98;
			static float fragment_unnamed_119;
			static bool fragment_unnamed_152;
			static int fragment_unnamed_158;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0.xy);
				fragment_unnamed_9.x = fragment_input_1.x;
				fragment_unnamed_9.x *= fragment_unnamed_9.w;
				fragment_unnamed_36 = -fragment_input_1.w;
				fragment_unnamed_9.x = fragment_unnamed_36 + fragment_unnamed_9.x;
				fragment_unnamed_9.x = max(fragment_unnamed_9.x, 0.0f);
				fragment_unnamed_9.x = min(fragment_unnamed_9.x, 1.0f);
				fragment_unnamed_9 = fragment_unnamed_9.xxxx * fragment_input_2;
				fragment_unnamed_60 = _MainTex.Sample(sampler_MainTex, fragment_input_3.xy);
				fragment_unnamed_60.x = fragment_input_4.x;
				fragment_unnamed_60.x *= fragment_unnamed_60.w;
				float3 fragment_unnamed_85 = _UnderlayColor.www * _UnderlayColor.xyz;
				fragment_unnamed_77.x = fragment_unnamed_85.x;
				fragment_unnamed_77.y = fragment_unnamed_85.y;
				fragment_unnamed_77.z = fragment_unnamed_85.z;
				fragment_unnamed_77.w = _UnderlayColor.w;
				fragment_unnamed_98 = -fragment_input_4.y;
				fragment_unnamed_60.x = fragment_unnamed_98 + fragment_unnamed_60.x;
				fragment_unnamed_60.x = max(fragment_unnamed_60.x, 0.0f);
				fragment_unnamed_60 = min(fragment_unnamed_60.xxxx, 1.0f.xxxx);
				fragment_unnamed_60 *= fragment_unnamed_77;
				fragment_unnamed_77.x = 1.0f;
				fragment_unnamed_119 = -fragment_unnamed_9.w;
				fragment_unnamed_77 = fragment_unnamed_119.xxxx + fragment_unnamed_77.xxxx;
				fragment_unnamed_60 *= fragment_unnamed_77;
				fragment_unnamed_9 = fragment_unnamed_60 + fragment_unnamed_9;
				fragment_unnamed_9 *= fragment_input_3.zzzz;
				fragment_unnamed_60.x = 0.001000000047497451305389404296875f;
				fragment_unnamed_60.x = -fragment_unnamed_60.x;
				fragment_unnamed_60.x = fragment_unnamed_9.w + fragment_unnamed_60.x;
				fragment_unnamed_152 = fragment_unnamed_60.x < 0.0f;
				fragment_unnamed_158 = fragment_unnamed_152 ? (-1) : 0;
				if (fragment_unnamed_158 != 0)
				{
					discard;
				}
				fragment_output_0 = fragment_unnamed_9;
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

			#endif // defined(UNDERLAY_ON) && defined(UNITY_UI_ALPHACLIP) && !defined(OUTLINE_ON) && !defined(UNITY_UI_CLIP_RECT)


			#if defined(OUTLINE_ON) && defined(UNDERLAY_ON) && defined(UNITY_UI_ALPHACLIP) && !defined(UNITY_UI_CLIP_RECT)

			float _VertexOffsetX;
			float _VertexOffsetY;
			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 _ScreenParams;
			float4x4 glstate_matrix_projection; // hlslcc_mtx4x4glstate_matrix_projection
			float _ScaleX;
			float _ScaleY;
			float _GradientScale;
			float _Sharpness;
			float _PerspectiveFilter;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float3 _WorldSpaceCameraPos;
			float _WeightNormal;
			float _WeightBold;
			float _FaceDilate;
			float _ScaleRatioA;
			float _OutlineSoftness;
			float _OutlineWidth;
			int _UIVertexColorAlwaysGammaSpace;
			float4 _FaceColor;
			float4 _OutlineColor;
			float _UnderlaySoftness;
			float _ScaleRatioC;
			float _UnderlayDilate;
			float _UnderlayOffsetX;
			float _TextureWidth;
			float _UnderlayOffsetY;
			float _TextureHeight;
			float4 _ClipRect;
			float _MaskSoftnessX;
			float _UIMaskSoftnessX;
			float _MaskSoftnessY;
			float _UIMaskSoftnessY;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 glstate_matrix_projection__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_input_1;
			static float3 vertex_input_2;
			static float4 vertex_input_3;
			static float4 vertex_output_0;
			static float4 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_output_4;
			static float4 vertex_output_5;
			static float2 vertex_output_6;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : TEXCOORD0; // in_TEXCOORD0
				float4 vertex_input_1 : POSITION0; // in_POSITION0
				float3 vertex_input_2 : NORMAL0; // in_NORMAL0
				float4 vertex_input_3 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float4 vertex_output_1 : COLOR1; // vs_COLOR1
				float4 vertex_output_2 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_3 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD3; // vs_TEXCOORD3
				float2 vertex_output_6 : TEXCOORD4; // vs_TEXCOORD4
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static bool vertex_unnamed_17;
			static float4 vertex_unnamed_31;
			static float3 vertex_unnamed_37;
			static float vertex_unnamed_46;
			static float4 vertex_unnamed_62;
			static float4 vertex_unnamed_75;
			static float4 vertex_unnamed_108;
			static float2 vertex_unnamed_137;
			static float2 vertex_unnamed_140;
			static float2 vertex_unnamed_149;
			static float vertex_unnamed_174;
			static float vertex_unnamed_196;
			static bool vertex_unnamed_211;
			static float4 vertex_unnamed_314;
			static float vertex_unnamed_448;
			static float vertex_unnamed_549;
			static bool vertex_unnamed_570;
			static int vertex_unnamed_581;
			static int vertex_unnamed_584;
			static float3 vertex_unnamed_655;
			static bool3 vertex_unnamed_728;
			static float vertex_unnamed_896;
			static float vertex_unnamed_935;
			static float4 vertex_unnamed_946;
			static float2 vertex_unnamed_972;
			static float2 vertex_unnamed_980;
			static float4 vertex_unnamed_998;

			void vert_main()
			{
				vertex_unnamed_9.x = 0.0f;
				vertex_unnamed_17 = vertex_unnamed_9.x >= vertex_input_0.w;
				vertex_unnamed_9.x = float(vertex_unnamed_17);
				vertex_unnamed_31 = vertex_input_1.zwxy;
				vertex_unnamed_37.x = vertex_unnamed_31.z + _VertexOffsetX;
				vertex_unnamed_46 = vertex_unnamed_31.w + _VertexOffsetY;
				vertex_unnamed_37.x = vertex_unnamed_37.x;
				vertex_unnamed_37.y = vertex_unnamed_46;
				vertex_unnamed_37.z = vertex_unnamed_31.x;
				vertex_unnamed_37 = vertex_unnamed_37;
				vertex_unnamed_62 = vertex_unnamed_37.xxxx * unity_ObjectToWorld__array[0];
				vertex_unnamed_75 = vertex_unnamed_37.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = vertex_unnamed_37.zzzz * unity_ObjectToWorld__array[2];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = unity_ObjectToWorld__array[3] * 1.0f.xxxx;
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = vertex_unnamed_62.xxxx * unity_MatrixVP__array[0];
				vertex_unnamed_108 = vertex_unnamed_62.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_108 = vertex_unnamed_62.zzzz * unity_MatrixVP__array[2];
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_62 = vertex_unnamed_62.wwww * unity_MatrixVP__array[3];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_62 = vertex_unnamed_62;
				vertex_unnamed_62 = vertex_unnamed_62;
				vertex_unnamed_137 = vertex_unnamed_62.ww;
				vertex_unnamed_140 = _ScreenParams.xx * glstate_matrix_projection__array[0].xy;
				vertex_unnamed_149 = _ScreenParams.yy * glstate_matrix_projection__array[1].xy;
				vertex_unnamed_140 += vertex_unnamed_149;
				vertex_unnamed_149 = -vertex_unnamed_140;
				vertex_unnamed_140 = max(vertex_unnamed_140, vertex_unnamed_149);
				vertex_unnamed_140 *= float2(_ScaleX, _ScaleY);
				vertex_unnamed_137 /= vertex_unnamed_140;
				vertex_unnamed_174 = dot(vertex_unnamed_137, vertex_unnamed_137);
				vertex_unnamed_174 = rsqrt(vertex_unnamed_174);
				vertex_unnamed_140.x = -vertex_input_0.w;
				vertex_unnamed_140.x = max(vertex_unnamed_140.x, vertex_input_0.w);
				vertex_unnamed_140.x *= _GradientScale;
				vertex_unnamed_196 = 1.0f;
				vertex_unnamed_196 += _Sharpness;
				vertex_unnamed_140.x = vertex_unnamed_196 * vertex_unnamed_140.x;
				vertex_unnamed_174 *= vertex_unnamed_140.x;
				vertex_unnamed_140.x = 0.0f;
				vertex_unnamed_211 = vertex_unnamed_140.x == glstate_matrix_projection__array[3].w;
				if (vertex_unnamed_211)
				{
					vertex_unnamed_140.x = -vertex_unnamed_174;
					vertex_unnamed_140.x = max(vertex_unnamed_174, vertex_unnamed_140.x);
					vertex_unnamed_196 = 1.0f;
					vertex_unnamed_149.x = -_PerspectiveFilter;
					vertex_unnamed_196 += vertex_unnamed_149.x;
					vertex_unnamed_140.x = vertex_unnamed_196 * vertex_unnamed_140.x;
					vertex_unnamed_75.x = vertex_input_2.x;
					vertex_unnamed_75.y = vertex_input_2.y;
					vertex_unnamed_75.z = vertex_input_2.z;
					vertex_unnamed_108.x = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[0].xyz);
					vertex_unnamed_108.y = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[1].xyz);
					vertex_unnamed_108.z = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[2].xyz);
					vertex_unnamed_196 = dot(vertex_unnamed_108.xyz, vertex_unnamed_108.xyz);
					vertex_unnamed_196 = rsqrt(vertex_unnamed_196);
					float3 vertex_unnamed_283 = vertex_unnamed_196.xxx * vertex_unnamed_108.xyz;
					vertex_unnamed_75.x = vertex_unnamed_283.x;
					vertex_unnamed_75.y = vertex_unnamed_283.y;
					vertex_unnamed_75.z = vertex_unnamed_283.z;
					vertex_unnamed_37.x = vertex_unnamed_37.x;
					vertex_unnamed_37.y = vertex_unnamed_37.y;
					float4 vertex_unnamed_296 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_296.xy.x;
					vertex_unnamed_31.y = vertex_unnamed_296.xy.y;
					float3 vertex_unnamed_307 = vertex_unnamed_37.xxx * unity_ObjectToWorld__array[0].xyz;
					vertex_unnamed_108.x = vertex_unnamed_307.x;
					vertex_unnamed_108.y = vertex_unnamed_307.y;
					vertex_unnamed_108.z = vertex_unnamed_307.z;
					float3 vertex_unnamed_320 = vertex_unnamed_37.yyy * unity_ObjectToWorld__array[1].xyz;
					vertex_unnamed_314.x = vertex_unnamed_320.x;
					vertex_unnamed_314.y = vertex_unnamed_320.y;
					vertex_unnamed_314.z = vertex_unnamed_320.z;
					float4 vertex_unnamed_327 = vertex_unnamed_108;
					float3 vertex_unnamed_331 = vertex_unnamed_327.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_331.x;
					vertex_unnamed_108.y = vertex_unnamed_331.y;
					vertex_unnamed_108.z = vertex_unnamed_331.z;
					float3 vertex_unnamed_343 = vertex_unnamed_31.xxx * unity_ObjectToWorld__array[2].xyz;
					vertex_unnamed_314.x = vertex_unnamed_343.x;
					vertex_unnamed_314.y = vertex_unnamed_343.y;
					vertex_unnamed_314.z = vertex_unnamed_343.z;
					float4 vertex_unnamed_350 = vertex_unnamed_108;
					float3 vertex_unnamed_354 = vertex_unnamed_350.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_354.x;
					vertex_unnamed_108.y = vertex_unnamed_354.y;
					vertex_unnamed_108.z = vertex_unnamed_354.z;
					float4 vertex_unnamed_361 = vertex_unnamed_31;
					float3 vertex_unnamed_366 = vertex_unnamed_361.yyy * unity_ObjectToWorld__array[3].xyz;
					vertex_unnamed_31.x = vertex_unnamed_366.x;
					vertex_unnamed_31.y = vertex_unnamed_366.y;
					vertex_unnamed_31.w = vertex_unnamed_366.z;
					float4 vertex_unnamed_373 = vertex_unnamed_31;
					float3 vertex_unnamed_377 = vertex_unnamed_373.xyw + vertex_unnamed_108.xyz;
					vertex_unnamed_31.x = vertex_unnamed_377.x;
					vertex_unnamed_31.y = vertex_unnamed_377.y;
					vertex_unnamed_31.w = vertex_unnamed_377.z;
					float4 vertex_unnamed_384 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_384.xyw.x;
					vertex_unnamed_31.y = vertex_unnamed_384.xyw.y;
					vertex_unnamed_31.w = vertex_unnamed_384.xyw.z;
					float4 vertex_unnamed_392 = vertex_unnamed_31;
					float3 vertex_unnamed_394 = -vertex_unnamed_392.xyw;
					vertex_unnamed_31.x = vertex_unnamed_394.x;
					vertex_unnamed_31.y = vertex_unnamed_394.y;
					vertex_unnamed_31.w = vertex_unnamed_394.z;
					float4 vertex_unnamed_401 = vertex_unnamed_31;
					float3 vertex_unnamed_406 = vertex_unnamed_401.xyw + _WorldSpaceCameraPos;
					vertex_unnamed_31.x = vertex_unnamed_406.x;
					vertex_unnamed_31.y = vertex_unnamed_406.y;
					vertex_unnamed_31.w = vertex_unnamed_406.z;
					float4 vertex_unnamed_413 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_413.xyw.x;
					vertex_unnamed_31.y = vertex_unnamed_413.xyw.y;
					vertex_unnamed_31.w = vertex_unnamed_413.xyw.z;
					vertex_unnamed_149.x = dot(vertex_unnamed_31.xyw, vertex_unnamed_31.xyw);
					vertex_unnamed_149.x = rsqrt(vertex_unnamed_149.x);
					float4 vertex_unnamed_431 = vertex_unnamed_31;
					float3 vertex_unnamed_435 = vertex_unnamed_431.xyw * vertex_unnamed_149.xxx;
					vertex_unnamed_31.x = vertex_unnamed_435.x;
					vertex_unnamed_31.y = vertex_unnamed_435.y;
					vertex_unnamed_31.w = vertex_unnamed_435.z;
					vertex_unnamed_31.x = dot(vertex_unnamed_75.xyz, vertex_unnamed_31.xyw);
					vertex_unnamed_448 = -vertex_unnamed_31.x;
					vertex_unnamed_31.x = max(vertex_unnamed_448, vertex_unnamed_31.x);
					vertex_unnamed_448 = -vertex_unnamed_140.x;
					vertex_unnamed_448 = vertex_unnamed_174 + vertex_unnamed_448;
					vertex_unnamed_31.x = vertex_unnamed_448 * vertex_unnamed_31.x;
					vertex_unnamed_174 = vertex_unnamed_31.x + vertex_unnamed_140.x;
				}
				vertex_unnamed_31.x = -_WeightNormal;
				vertex_unnamed_31.x += _WeightBold;
				vertex_unnamed_9.x *= vertex_unnamed_31.x;
				vertex_unnamed_9.x += _WeightNormal;
				vertex_unnamed_9.x /= 4.0f;
				vertex_unnamed_9.x += _FaceDilate;
				vertex_unnamed_9.x *= _ScaleRatioA;
				vertex_unnamed_9.x *= 0.5f;
				vertex_unnamed_174 = vertex_unnamed_174;
				vertex_unnamed_31.x = 1.0f;
				vertex_unnamed_448 = _OutlineSoftness * _ScaleRatioA;
				vertex_unnamed_448 = vertex_unnamed_174 * vertex_unnamed_448;
				vertex_unnamed_31.x = vertex_unnamed_448 + vertex_unnamed_31.x;
				vertex_unnamed_31.x = vertex_unnamed_174 / vertex_unnamed_31.x;
				vertex_unnamed_149.x = -vertex_unnamed_9.x;
				vertex_unnamed_149.x += 0.5f;
				vertex_unnamed_149.x = vertex_unnamed_31.x * vertex_unnamed_149.x;
				vertex_unnamed_549 = -0.5f;
				vertex_unnamed_196 = vertex_unnamed_549 + vertex_unnamed_149.x;
				vertex_unnamed_149.x = _OutlineWidth * _ScaleRatioA;
				vertex_unnamed_149.x *= 0.5f;
				vertex_unnamed_149.x = vertex_unnamed_31.x * vertex_unnamed_149.x;
				int4 vertex_unnamed_576 = _UIVertexColorAlwaysGammaSpace.xxxx;
				vertex_unnamed_570 = any(bool4(int4(0, 0, 0, 0).x != vertex_unnamed_576.x, int4(0, 0, 0, 0).y != vertex_unnamed_576.y, int4(0, 0, 0, 0).z != vertex_unnamed_576.z, int4(0, 0, 0, 0).w != vertex_unnamed_576.w));
				vertex_unnamed_581 = 0;
				vertex_unnamed_581 = ~vertex_unnamed_581;
				vertex_unnamed_584 = vertex_unnamed_570 ? vertex_unnamed_581 : 0;
				if (vertex_unnamed_584 != 0)
				{
					vertex_unnamed_75.x = vertex_input_3.xyz.x;
					vertex_unnamed_75.y = vertex_input_3.xyz.y;
					vertex_unnamed_75.z = vertex_input_3.xyz.z;
					vertex_unnamed_108.x = 0.084971003234386444091796875f;
					vertex_unnamed_108.y = 0.084971003234386444091796875f;
					vertex_unnamed_108.z = 0.084971003234386444091796875f;
					float4 vertex_unnamed_607 = vertex_unnamed_108;
					float3 vertex_unnamed_609 = vertex_unnamed_75.xyz * vertex_unnamed_607.xyz;
					vertex_unnamed_108.x = vertex_unnamed_609.x;
					vertex_unnamed_108.y = vertex_unnamed_609.y;
					vertex_unnamed_108.z = vertex_unnamed_609.z;
					vertex_unnamed_314.x = 0.0001630290062166750431060791015625f;
					vertex_unnamed_314.y = 0.0001630290062166750431060791015625f;
					vertex_unnamed_314.z = 0.0001630290062166750431060791015625f;
					float4 vertex_unnamed_620 = vertex_unnamed_314;
					float3 vertex_unnamed_622 = -vertex_unnamed_620.xyz;
					vertex_unnamed_314.x = vertex_unnamed_622.x;
					vertex_unnamed_314.y = vertex_unnamed_622.y;
					vertex_unnamed_314.z = vertex_unnamed_622.z;
					float4 vertex_unnamed_629 = vertex_unnamed_108;
					float3 vertex_unnamed_633 = vertex_unnamed_629.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_633.x;
					vertex_unnamed_108.y = vertex_unnamed_633.y;
					vertex_unnamed_108.z = vertex_unnamed_633.z;
					vertex_unnamed_314.x = 0.26588499546051025390625f;
					vertex_unnamed_314.y = 0.26588499546051025390625f;
					vertex_unnamed_314.z = 0.26588499546051025390625f;
					float4 vertex_unnamed_646 = vertex_unnamed_314;
					float3 vertex_unnamed_648 = vertex_unnamed_75.xyz * vertex_unnamed_646.xyz;
					vertex_unnamed_314.x = vertex_unnamed_648.x;
					vertex_unnamed_314.y = vertex_unnamed_648.y;
					vertex_unnamed_314.z = vertex_unnamed_648.z;
					vertex_unnamed_655.x = 0.736584007740020751953125f;
					vertex_unnamed_655.y = 0.736584007740020751953125f;
					vertex_unnamed_655.z = 0.736584007740020751953125f;
					float4 vertex_unnamed_660 = vertex_unnamed_314;
					float3 vertex_unnamed_663 = vertex_unnamed_660.xyz + vertex_unnamed_655;
					vertex_unnamed_314.x = vertex_unnamed_663.x;
					vertex_unnamed_314.y = vertex_unnamed_663.y;
					vertex_unnamed_314.z = vertex_unnamed_663.z;
					float4 vertex_unnamed_672 = vertex_unnamed_314;
					float3 vertex_unnamed_674 = vertex_unnamed_75.xyz * vertex_unnamed_672.xyz;
					vertex_unnamed_314.x = vertex_unnamed_674.x;
					vertex_unnamed_314.y = vertex_unnamed_674.y;
					vertex_unnamed_314.z = vertex_unnamed_674.z;
					vertex_unnamed_655.x = 0.00980184040963649749755859375f;
					vertex_unnamed_655.y = 0.00980184040963649749755859375f;
					vertex_unnamed_655.z = 0.00980184040963649749755859375f;
					vertex_unnamed_655 = -vertex_unnamed_655;
					float4 vertex_unnamed_687 = vertex_unnamed_314;
					float3 vertex_unnamed_690 = vertex_unnamed_687.xyz + vertex_unnamed_655;
					vertex_unnamed_314.x = vertex_unnamed_690.x;
					vertex_unnamed_314.y = vertex_unnamed_690.y;
					vertex_unnamed_314.z = vertex_unnamed_690.z;
					float4 vertex_unnamed_699 = vertex_unnamed_314;
					float3 vertex_unnamed_701 = vertex_unnamed_75.xyz * vertex_unnamed_699.xyz;
					vertex_unnamed_314.x = vertex_unnamed_701.x;
					vertex_unnamed_314.y = vertex_unnamed_701.y;
					vertex_unnamed_314.z = vertex_unnamed_701.z;
					vertex_unnamed_655.x = 0.0031969700939953327178955078125f;
					vertex_unnamed_655.y = 0.0031969700939953327178955078125f;
					vertex_unnamed_655.z = 0.0031969700939953327178955078125f;
					float4 vertex_unnamed_712 = vertex_unnamed_314;
					float3 vertex_unnamed_715 = vertex_unnamed_712.xyz + vertex_unnamed_655;
					vertex_unnamed_314.x = vertex_unnamed_715.x;
					vertex_unnamed_314.y = vertex_unnamed_715.y;
					vertex_unnamed_314.z = vertex_unnamed_715.z;
					vertex_unnamed_655.x = 0.07254900038242340087890625f;
					vertex_unnamed_655.y = 0.07254900038242340087890625f;
					vertex_unnamed_655.z = 0.07254900038242340087890625f;
					vertex_unnamed_728 = bool4(vertex_unnamed_75.xyzx.x < vertex_unnamed_655.xyzx.x, vertex_unnamed_75.xyzx.y < vertex_unnamed_655.xyzx.y, vertex_unnamed_75.xyzx.z < vertex_unnamed_655.xyzx.z, vertex_unnamed_75.xyzx.w < vertex_unnamed_655.xyzx.w).xyz;
					float vertex_unnamed_738;
					if (vertex_unnamed_728.x)
					{
						vertex_unnamed_738 = vertex_unnamed_108.x;
					}
					else
					{
						vertex_unnamed_738 = vertex_unnamed_314.x;
					}
					vertex_unnamed_75.x = vertex_unnamed_738;
					float vertex_unnamed_750;
					if (vertex_unnamed_728.y)
					{
						vertex_unnamed_750 = vertex_unnamed_108.y;
					}
					else
					{
						vertex_unnamed_750 = vertex_unnamed_314.y;
					}
					vertex_unnamed_75.y = vertex_unnamed_750;
					float vertex_unnamed_762;
					if (vertex_unnamed_728.z)
					{
						vertex_unnamed_762 = vertex_unnamed_108.z;
					}
					else
					{
						vertex_unnamed_762 = vertex_unnamed_314.z;
					}
					vertex_unnamed_75.z = vertex_unnamed_762;
					float4 vertex_unnamed_772 = vertex_unnamed_75;
					vertex_unnamed_75.x = vertex_unnamed_772.xyz.x;
					vertex_unnamed_75.y = vertex_unnamed_772.xyz.y;
					vertex_unnamed_75.z = vertex_unnamed_772.xyz.z;
				}
				else
				{
					vertex_unnamed_75.x = vertex_input_3.xyz.x;
					vertex_unnamed_75.y = vertex_input_3.xyz.y;
					vertex_unnamed_75.z = vertex_input_3.xyz.z;
				}
				vertex_unnamed_75.w = 1.0f;
				vertex_unnamed_108 = vertex_unnamed_75 * _FaceColor;
				float4 vertex_unnamed_794 = vertex_unnamed_108;
				float4 vertex_unnamed_796 = vertex_unnamed_108;
				float3 vertex_unnamed_798 = vertex_unnamed_794.www * vertex_unnamed_796.xyz;
				vertex_unnamed_108.x = vertex_unnamed_798.x;
				vertex_unnamed_108.y = vertex_unnamed_798.y;
				vertex_unnamed_108.z = vertex_unnamed_798.z;
				vertex_unnamed_314 = _OutlineColor.wxyz;
				vertex_unnamed_75.w *= vertex_unnamed_314.x;
				float4 vertex_unnamed_814 = vertex_unnamed_75;
				float3 vertex_unnamed_818 = vertex_unnamed_814.www * vertex_unnamed_314.yzw;
				vertex_unnamed_75.x = vertex_unnamed_818.x;
				vertex_unnamed_75.y = vertex_unnamed_818.y;
				vertex_unnamed_75.z = vertex_unnamed_818.z;
				vertex_unnamed_549 = 2.0f;
				vertex_unnamed_549 *= vertex_unnamed_149.x;
				vertex_unnamed_549 = min(vertex_unnamed_549, 1.0f);
				vertex_unnamed_549 = sqrt(vertex_unnamed_549);
				vertex_unnamed_314 = -vertex_unnamed_108;
				vertex_unnamed_75 += vertex_unnamed_314;
				vertex_unnamed_75 = vertex_unnamed_549.xxxx * vertex_unnamed_75;
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_549 = 1.0f;
				vertex_unnamed_314.x = _UnderlaySoftness * _ScaleRatioC;
				vertex_unnamed_314.x = vertex_unnamed_174 * vertex_unnamed_314.x;
				vertex_unnamed_549 += vertex_unnamed_314.x;
				vertex_unnamed_314.x = vertex_unnamed_174 / vertex_unnamed_549;
				vertex_unnamed_9.x = -vertex_unnamed_9.x;
				vertex_unnamed_9.x += 0.5f;
				vertex_unnamed_9.x = vertex_unnamed_314.x * vertex_unnamed_9.x;
				vertex_unnamed_174 = -0.5f;
				vertex_unnamed_9.x = vertex_unnamed_174 + vertex_unnamed_9.x;
				vertex_unnamed_174 = _UnderlayDilate * _ScaleRatioC;
				vertex_unnamed_174 *= 0.5f;
				vertex_unnamed_174 = vertex_unnamed_314.x * vertex_unnamed_174;
				vertex_unnamed_174 = -vertex_unnamed_174;
				vertex_unnamed_896 = vertex_unnamed_174 + vertex_unnamed_9.x;
				vertex_unnamed_9.x = _UnderlayOffsetX * _ScaleRatioC;
				vertex_unnamed_9.x = -vertex_unnamed_9.x;
				vertex_unnamed_9.x *= _GradientScale;
				vertex_unnamed_655.x = vertex_unnamed_9.x / _TextureWidth;
				vertex_unnamed_9.x = _UnderlayOffsetY * _ScaleRatioC;
				vertex_unnamed_9.x = -vertex_unnamed_9.x;
				vertex_unnamed_9.x *= _GradientScale;
				vertex_unnamed_935 = vertex_unnamed_9.x / _TextureHeight;
				vertex_unnamed_655.x = vertex_unnamed_655.x;
				vertex_unnamed_655.y = vertex_unnamed_935;
				vertex_unnamed_946 = max(_ClipRect, (-20000000000.0f).xxxx);
				vertex_unnamed_946 = min(vertex_unnamed_946, 20000000000.0f.xxxx);
				float2 vertex_unnamed_958 = -vertex_unnamed_946.xy;
				vertex_unnamed_9.x = vertex_unnamed_958.x;
				vertex_unnamed_9.w = vertex_unnamed_958.y;
				float4 vertex_unnamed_963 = vertex_unnamed_9;
				float2 vertex_unnamed_967 = vertex_unnamed_963.xw + vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_967.x;
				vertex_unnamed_9.w = vertex_unnamed_967.y;
				vertex_unnamed_972 = -vertex_unnamed_946.xy;
				vertex_unnamed_972 += vertex_unnamed_946.zw;
				vertex_unnamed_980 = vertex_unnamed_9.xw / vertex_unnamed_972;
				vertex_unnamed_62 = vertex_unnamed_62;
				float4 vertex_unnamed_986 = vertex_unnamed_108;
				vertex_unnamed_108.x = vertex_unnamed_986.xyz.x;
				vertex_unnamed_108.y = vertex_unnamed_986.xyz.y;
				vertex_unnamed_108.z = vertex_unnamed_986.xyz.z;
				vertex_unnamed_108.w = vertex_unnamed_108.w;
				vertex_unnamed_75 = vertex_unnamed_75;
				vertex_unnamed_998.x = vertex_input_0.xy.x;
				vertex_unnamed_998.y = vertex_input_0.xy.y;
				vertex_unnamed_998.z = vertex_unnamed_980.x;
				vertex_unnamed_998.w = vertex_unnamed_980.y;
				vertex_unnamed_9.x = -vertex_unnamed_149.x;
				vertex_unnamed_31.y = vertex_unnamed_9.x + vertex_unnamed_196;
				vertex_unnamed_31.z = vertex_unnamed_196 + vertex_unnamed_149.x;
				vertex_unnamed_31.x = vertex_unnamed_31.x;
				vertex_unnamed_31.w = vertex_unnamed_196;
				vertex_unnamed_149.x = max(_MaskSoftnessX, _UIMaskSoftnessX);
				vertex_unnamed_149.y = max(_MaskSoftnessY, _UIMaskSoftnessY);
				vertex_unnamed_9.x = 2.0f;
				vertex_unnamed_9.w = 2.0f;
				float4 vertex_unnamed_1046 = vertex_unnamed_9;
				float2 vertex_unnamed_1050 = vertex_unnamed_1046.xw * vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_1050.x;
				vertex_unnamed_9.w = vertex_unnamed_1050.y;
				float2 vertex_unnamed_1057 = -vertex_unnamed_946.xy;
				vertex_unnamed_37.x = vertex_unnamed_1057.x;
				vertex_unnamed_37.y = vertex_unnamed_1057.y;
				float4 vertex_unnamed_1062 = vertex_unnamed_9;
				float2 vertex_unnamed_1066 = vertex_unnamed_1062.xw + vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_1066.x;
				vertex_unnamed_9.w = vertex_unnamed_1066.y;
				float2 vertex_unnamed_1073 = -vertex_unnamed_946.zw;
				vertex_unnamed_37.x = vertex_unnamed_1073.x;
				vertex_unnamed_37.y = vertex_unnamed_1073.y;
				float2 vertex_unnamed_1082 = vertex_unnamed_9.xw + vertex_unnamed_37.xy;
				vertex_unnamed_946.x = vertex_unnamed_1082.x;
				vertex_unnamed_946.y = vertex_unnamed_1082.y;
				vertex_unnamed_9.x = 0.25f;
				vertex_unnamed_9.w = 0.25f;
				float4 vertex_unnamed_1091 = vertex_unnamed_9;
				float2 vertex_unnamed_1093 = vertex_unnamed_149 * vertex_unnamed_1091.xw;
				vertex_unnamed_9.x = vertex_unnamed_1093.x;
				vertex_unnamed_9.w = vertex_unnamed_1093.y;
				float4 vertex_unnamed_1099 = vertex_unnamed_9;
				float2 vertex_unnamed_1101 = vertex_unnamed_137 + vertex_unnamed_1099.xw;
				vertex_unnamed_9.x = vertex_unnamed_1101.x;
				vertex_unnamed_9.y = vertex_unnamed_1101.y;
				float2 vertex_unnamed_1109 = 0.25f.xx / vertex_unnamed_9.xy;
				vertex_unnamed_946.z = vertex_unnamed_1109.x;
				vertex_unnamed_946.w = vertex_unnamed_1109.y;
				float2 vertex_unnamed_1118 = vertex_unnamed_655.xy + vertex_input_0.xy;
				vertex_unnamed_9.x = vertex_unnamed_1118.x;
				vertex_unnamed_9.y = vertex_unnamed_1118.y;
				vertex_unnamed_9.z = vertex_input_3.w;
				vertex_unnamed_9.w = 0.0f;
				vertex_unnamed_314.x = vertex_unnamed_314.x;
				vertex_unnamed_314.y = vertex_unnamed_896;
				gl_Position = vertex_unnamed_62;
				vertex_output_0 = vertex_unnamed_108;
				vertex_output_1 = vertex_unnamed_75;
				vertex_output_2 = vertex_unnamed_998;
				vertex_output_3 = vertex_unnamed_31;
				vertex_output_4 = vertex_unnamed_946;
				vertex_output_5 = vertex_unnamed_9;
				vertex_output_6 = vertex_unnamed_314.xy;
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

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vertex_input_2 = stage_input.vertex_input_2;
				vertex_input_3 = stage_input.vertex_input_3;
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
				return stage_output;
			}


			float4 _UnderlayColor;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float4 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_input_2;
			static float4 fragment_input_3;
			static float4 fragment_input_4;
			static float2 fragment_input_5;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_2 : COLOR1; // vs_COLOR1
				float4 fragment_input_3 : COLOR0; // vs_COLOR0
				float4 fragment_input_4 : TEXCOORD3; // vs_TEXCOORD3
				float2 fragment_input_5 : TEXCOORD4; // vs_TEXCOORD4
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float fragment_unnamed_36;
			static float4 fragment_unnamed_51;
			static float4 fragment_unnamed_103;
			static float fragment_unnamed_122;
			static float fragment_unnamed_143;
			static bool fragment_unnamed_176;
			static int fragment_unnamed_182;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0.xy);
				fragment_unnamed_9.x = fragment_input_1.x;
				fragment_unnamed_9.x *= fragment_unnamed_9.w;
				fragment_unnamed_36 = -fragment_input_1.z;
				fragment_unnamed_36 += fragment_unnamed_9.x;
				fragment_unnamed_36 = max(fragment_unnamed_36, 0.0f);
				fragment_unnamed_36 = min(fragment_unnamed_36, 1.0f);
				fragment_unnamed_51 = -fragment_input_2;
				fragment_unnamed_51 += fragment_input_3;
				fragment_unnamed_51 = fragment_unnamed_36.xxxx * fragment_unnamed_51;
				fragment_unnamed_51 += fragment_input_2;
				fragment_unnamed_36 = -fragment_input_1.y;
				fragment_unnamed_9.x = fragment_unnamed_36 + fragment_unnamed_9.x;
				fragment_unnamed_9.x = max(fragment_unnamed_9.x, 0.0f);
				fragment_unnamed_9.x = min(fragment_unnamed_9.x, 1.0f);
				fragment_unnamed_9 = fragment_unnamed_9.xxxx * fragment_unnamed_51;
				fragment_unnamed_51 = _MainTex.Sample(sampler_MainTex, fragment_input_4.xy);
				fragment_unnamed_51.x = fragment_input_5.x;
				fragment_unnamed_51.x *= fragment_unnamed_51.w;
				float3 fragment_unnamed_111 = _UnderlayColor.www * _UnderlayColor.xyz;
				fragment_unnamed_103.x = fragment_unnamed_111.x;
				fragment_unnamed_103.y = fragment_unnamed_111.y;
				fragment_unnamed_103.z = fragment_unnamed_111.z;
				fragment_unnamed_103.w = _UnderlayColor.w;
				fragment_unnamed_122 = -fragment_input_5.y;
				fragment_unnamed_51.x = fragment_unnamed_122 + fragment_unnamed_51.x;
				fragment_unnamed_51.x = max(fragment_unnamed_51.x, 0.0f);
				fragment_unnamed_51 = min(fragment_unnamed_51.xxxx, 1.0f.xxxx);
				fragment_unnamed_51 *= fragment_unnamed_103;
				fragment_unnamed_103.x = 1.0f;
				fragment_unnamed_143 = -fragment_unnamed_9.w;
				fragment_unnamed_103 = fragment_unnamed_143.xxxx + fragment_unnamed_103.xxxx;
				fragment_unnamed_51 *= fragment_unnamed_103;
				fragment_unnamed_9 = fragment_unnamed_51 + fragment_unnamed_9;
				fragment_unnamed_9 *= fragment_input_4.zzzz;
				fragment_unnamed_51.x = 0.001000000047497451305389404296875f;
				fragment_unnamed_51.x = -fragment_unnamed_51.x;
				fragment_unnamed_51.x = fragment_unnamed_9.w + fragment_unnamed_51.x;
				fragment_unnamed_176 = fragment_unnamed_51.x < 0.0f;
				fragment_unnamed_182 = fragment_unnamed_176 ? (-1) : 0;
				if (fragment_unnamed_182 != 0)
				{
					discard;
				}
				fragment_output_0 = fragment_unnamed_9;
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

			#endif // defined(OUTLINE_ON) && defined(UNDERLAY_ON) && defined(UNITY_UI_ALPHACLIP) && !defined(UNITY_UI_CLIP_RECT)


			#if defined(UNITY_UI_CLIP_RECT) && !defined(OUTLINE_ON) && !defined(UNDERLAY_ON) && !defined(UNITY_UI_ALPHACLIP)

			float _VertexOffsetX;
			float _VertexOffsetY;
			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 _ScreenParams;
			float4x4 glstate_matrix_projection; // hlslcc_mtx4x4glstate_matrix_projection
			float _ScaleX;
			float _ScaleY;
			float _GradientScale;
			float _Sharpness;
			float _PerspectiveFilter;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float3 _WorldSpaceCameraPos;
			float _WeightNormal;
			float _WeightBold;
			float _FaceDilate;
			float _ScaleRatioA;
			float _OutlineSoftness;
			float _OutlineWidth;
			int _UIVertexColorAlwaysGammaSpace;
			float4 _FaceColor;
			float4 _OutlineColor;
			float4 _ClipRect;
			float _MaskSoftnessX;
			float _UIMaskSoftnessX;
			float _MaskSoftnessY;
			float _UIMaskSoftnessY;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 glstate_matrix_projection__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_input_1;
			static float3 vertex_input_2;
			static float4 vertex_input_3;
			static float4 vertex_output_0;
			static float4 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_output_4;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : TEXCOORD0; // in_TEXCOORD0
				float4 vertex_input_1 : POSITION0; // in_POSITION0
				float3 vertex_input_2 : NORMAL0; // in_NORMAL0
				float4 vertex_input_3 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float4 vertex_output_1 : COLOR1; // vs_COLOR1
				float4 vertex_output_2 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_3 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static bool vertex_unnamed_17;
			static float4 vertex_unnamed_31;
			static float3 vertex_unnamed_37;
			static float vertex_unnamed_46;
			static float4 vertex_unnamed_62;
			static float4 vertex_unnamed_75;
			static float4 vertex_unnamed_108;
			static float2 vertex_unnamed_137;
			static float2 vertex_unnamed_140;
			static float2 vertex_unnamed_149;
			static float vertex_unnamed_174;
			static float vertex_unnamed_196;
			static bool vertex_unnamed_211;
			static float4 vertex_unnamed_314;
			static float vertex_unnamed_448;
			static bool vertex_unnamed_568;
			static int vertex_unnamed_579;
			static int vertex_unnamed_582;
			static float4 vertex_unnamed_653;
			static bool3 vertex_unnamed_736;
			static float2 vertex_unnamed_888;

			void vert_main()
			{
				vertex_unnamed_9.x = 0.0f;
				vertex_unnamed_17 = vertex_unnamed_9.x >= vertex_input_0.w;
				vertex_unnamed_9.x = float(vertex_unnamed_17);
				vertex_unnamed_31 = vertex_input_1.zwxy;
				vertex_unnamed_37.x = vertex_unnamed_31.z + _VertexOffsetX;
				vertex_unnamed_46 = vertex_unnamed_31.w + _VertexOffsetY;
				vertex_unnamed_37.x = vertex_unnamed_37.x;
				vertex_unnamed_37.y = vertex_unnamed_46;
				vertex_unnamed_37.z = vertex_unnamed_31.x;
				vertex_unnamed_37 = vertex_unnamed_37;
				vertex_unnamed_62 = vertex_unnamed_37.xxxx * unity_ObjectToWorld__array[0];
				vertex_unnamed_75 = vertex_unnamed_37.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = vertex_unnamed_37.zzzz * unity_ObjectToWorld__array[2];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = unity_ObjectToWorld__array[3] * 1.0f.xxxx;
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = vertex_unnamed_62.xxxx * unity_MatrixVP__array[0];
				vertex_unnamed_108 = vertex_unnamed_62.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_108 = vertex_unnamed_62.zzzz * unity_MatrixVP__array[2];
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_62 = vertex_unnamed_62.wwww * unity_MatrixVP__array[3];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_62 = vertex_unnamed_62;
				vertex_unnamed_62 = vertex_unnamed_62;
				vertex_unnamed_137 = vertex_unnamed_62.ww;
				vertex_unnamed_140 = _ScreenParams.xx * glstate_matrix_projection__array[0].xy;
				vertex_unnamed_149 = _ScreenParams.yy * glstate_matrix_projection__array[1].xy;
				vertex_unnamed_140 += vertex_unnamed_149;
				vertex_unnamed_149 = -vertex_unnamed_140;
				vertex_unnamed_140 = max(vertex_unnamed_140, vertex_unnamed_149);
				vertex_unnamed_140 *= float2(_ScaleX, _ScaleY);
				vertex_unnamed_137 /= vertex_unnamed_140;
				vertex_unnamed_174 = dot(vertex_unnamed_137, vertex_unnamed_137);
				vertex_unnamed_174 = rsqrt(vertex_unnamed_174);
				vertex_unnamed_140.x = -vertex_input_0.w;
				vertex_unnamed_140.x = max(vertex_unnamed_140.x, vertex_input_0.w);
				vertex_unnamed_140.x *= _GradientScale;
				vertex_unnamed_196 = 1.0f;
				vertex_unnamed_196 += _Sharpness;
				vertex_unnamed_140.x = vertex_unnamed_196 * vertex_unnamed_140.x;
				vertex_unnamed_174 *= vertex_unnamed_140.x;
				vertex_unnamed_140.x = 0.0f;
				vertex_unnamed_211 = vertex_unnamed_140.x == glstate_matrix_projection__array[3].w;
				if (vertex_unnamed_211)
				{
					vertex_unnamed_140.x = -vertex_unnamed_174;
					vertex_unnamed_140.x = max(vertex_unnamed_174, vertex_unnamed_140.x);
					vertex_unnamed_196 = 1.0f;
					vertex_unnamed_149.x = -_PerspectiveFilter;
					vertex_unnamed_196 += vertex_unnamed_149.x;
					vertex_unnamed_140.x = vertex_unnamed_196 * vertex_unnamed_140.x;
					vertex_unnamed_75.x = vertex_input_2.x;
					vertex_unnamed_75.y = vertex_input_2.y;
					vertex_unnamed_75.z = vertex_input_2.z;
					vertex_unnamed_108.x = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[0].xyz);
					vertex_unnamed_108.y = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[1].xyz);
					vertex_unnamed_108.z = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[2].xyz);
					vertex_unnamed_196 = dot(vertex_unnamed_108.xyz, vertex_unnamed_108.xyz);
					vertex_unnamed_196 = rsqrt(vertex_unnamed_196);
					float3 vertex_unnamed_283 = vertex_unnamed_196.xxx * vertex_unnamed_108.xyz;
					vertex_unnamed_75.x = vertex_unnamed_283.x;
					vertex_unnamed_75.y = vertex_unnamed_283.y;
					vertex_unnamed_75.z = vertex_unnamed_283.z;
					vertex_unnamed_37.x = vertex_unnamed_37.x;
					vertex_unnamed_37.y = vertex_unnamed_37.y;
					float4 vertex_unnamed_296 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_296.xy.x;
					vertex_unnamed_31.y = vertex_unnamed_296.xy.y;
					float3 vertex_unnamed_307 = vertex_unnamed_37.xxx * unity_ObjectToWorld__array[0].xyz;
					vertex_unnamed_108.x = vertex_unnamed_307.x;
					vertex_unnamed_108.y = vertex_unnamed_307.y;
					vertex_unnamed_108.z = vertex_unnamed_307.z;
					float3 vertex_unnamed_320 = vertex_unnamed_37.yyy * unity_ObjectToWorld__array[1].xyz;
					vertex_unnamed_314.x = vertex_unnamed_320.x;
					vertex_unnamed_314.y = vertex_unnamed_320.y;
					vertex_unnamed_314.z = vertex_unnamed_320.z;
					float4 vertex_unnamed_327 = vertex_unnamed_108;
					float3 vertex_unnamed_331 = vertex_unnamed_327.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_331.x;
					vertex_unnamed_108.y = vertex_unnamed_331.y;
					vertex_unnamed_108.z = vertex_unnamed_331.z;
					float3 vertex_unnamed_343 = vertex_unnamed_31.xxx * unity_ObjectToWorld__array[2].xyz;
					vertex_unnamed_314.x = vertex_unnamed_343.x;
					vertex_unnamed_314.y = vertex_unnamed_343.y;
					vertex_unnamed_314.z = vertex_unnamed_343.z;
					float4 vertex_unnamed_350 = vertex_unnamed_108;
					float3 vertex_unnamed_354 = vertex_unnamed_350.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_354.x;
					vertex_unnamed_108.y = vertex_unnamed_354.y;
					vertex_unnamed_108.z = vertex_unnamed_354.z;
					float4 vertex_unnamed_361 = vertex_unnamed_31;
					float3 vertex_unnamed_366 = vertex_unnamed_361.yyy * unity_ObjectToWorld__array[3].xyz;
					vertex_unnamed_31.x = vertex_unnamed_366.x;
					vertex_unnamed_31.y = vertex_unnamed_366.y;
					vertex_unnamed_31.w = vertex_unnamed_366.z;
					float4 vertex_unnamed_373 = vertex_unnamed_31;
					float3 vertex_unnamed_377 = vertex_unnamed_373.xyw + vertex_unnamed_108.xyz;
					vertex_unnamed_31.x = vertex_unnamed_377.x;
					vertex_unnamed_31.y = vertex_unnamed_377.y;
					vertex_unnamed_31.w = vertex_unnamed_377.z;
					float4 vertex_unnamed_384 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_384.xyw.x;
					vertex_unnamed_31.y = vertex_unnamed_384.xyw.y;
					vertex_unnamed_31.w = vertex_unnamed_384.xyw.z;
					float4 vertex_unnamed_392 = vertex_unnamed_31;
					float3 vertex_unnamed_394 = -vertex_unnamed_392.xyw;
					vertex_unnamed_31.x = vertex_unnamed_394.x;
					vertex_unnamed_31.y = vertex_unnamed_394.y;
					vertex_unnamed_31.w = vertex_unnamed_394.z;
					float4 vertex_unnamed_401 = vertex_unnamed_31;
					float3 vertex_unnamed_406 = vertex_unnamed_401.xyw + _WorldSpaceCameraPos;
					vertex_unnamed_31.x = vertex_unnamed_406.x;
					vertex_unnamed_31.y = vertex_unnamed_406.y;
					vertex_unnamed_31.w = vertex_unnamed_406.z;
					float4 vertex_unnamed_413 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_413.xyw.x;
					vertex_unnamed_31.y = vertex_unnamed_413.xyw.y;
					vertex_unnamed_31.w = vertex_unnamed_413.xyw.z;
					vertex_unnamed_149.x = dot(vertex_unnamed_31.xyw, vertex_unnamed_31.xyw);
					vertex_unnamed_149.x = rsqrt(vertex_unnamed_149.x);
					float4 vertex_unnamed_431 = vertex_unnamed_31;
					float3 vertex_unnamed_435 = vertex_unnamed_431.xyw * vertex_unnamed_149.xxx;
					vertex_unnamed_31.x = vertex_unnamed_435.x;
					vertex_unnamed_31.y = vertex_unnamed_435.y;
					vertex_unnamed_31.w = vertex_unnamed_435.z;
					vertex_unnamed_31.x = dot(vertex_unnamed_75.xyz, vertex_unnamed_31.xyw);
					vertex_unnamed_448 = -vertex_unnamed_31.x;
					vertex_unnamed_31.x = max(vertex_unnamed_448, vertex_unnamed_31.x);
					vertex_unnamed_448 = -vertex_unnamed_140.x;
					vertex_unnamed_448 = vertex_unnamed_174 + vertex_unnamed_448;
					vertex_unnamed_31.x = vertex_unnamed_448 * vertex_unnamed_31.x;
					vertex_unnamed_174 = vertex_unnamed_31.x + vertex_unnamed_140.x;
				}
				vertex_unnamed_31.x = -_WeightNormal;
				vertex_unnamed_31.x += _WeightBold;
				vertex_unnamed_9.x *= vertex_unnamed_31.x;
				vertex_unnamed_9.x += _WeightNormal;
				vertex_unnamed_9.x /= 4.0f;
				vertex_unnamed_9.x += _FaceDilate;
				vertex_unnamed_9.x *= _ScaleRatioA;
				vertex_unnamed_9.x *= 0.5f;
				vertex_unnamed_31.x = 1.0f;
				vertex_unnamed_448 = _OutlineSoftness * _ScaleRatioA;
				vertex_unnamed_448 = vertex_unnamed_174 * vertex_unnamed_448;
				vertex_unnamed_31.x = vertex_unnamed_448 + vertex_unnamed_31.x;
				vertex_unnamed_31.x = vertex_unnamed_174 / vertex_unnamed_31.x;
				vertex_unnamed_9.x = -vertex_unnamed_9.x;
				vertex_unnamed_9.x += 0.5f;
				vertex_unnamed_9.x = vertex_unnamed_31.x * vertex_unnamed_9.x;
				vertex_unnamed_174 = -0.5f;
				vertex_unnamed_196 = vertex_unnamed_174 + vertex_unnamed_9.x;
				vertex_unnamed_9.x = _OutlineWidth * _ScaleRatioA;
				vertex_unnamed_9.x *= 0.5f;
				vertex_unnamed_9.x = vertex_unnamed_31.x * vertex_unnamed_9.x;
				int4 vertex_unnamed_574 = _UIVertexColorAlwaysGammaSpace.xxxx;
				vertex_unnamed_568 = any(bool4(int4(0, 0, 0, 0).x != vertex_unnamed_574.x, int4(0, 0, 0, 0).y != vertex_unnamed_574.y, int4(0, 0, 0, 0).z != vertex_unnamed_574.z, int4(0, 0, 0, 0).w != vertex_unnamed_574.w));
				vertex_unnamed_579 = 0;
				vertex_unnamed_579 = ~vertex_unnamed_579;
				vertex_unnamed_582 = vertex_unnamed_568 ? vertex_unnamed_579 : 0;
				if (vertex_unnamed_582 != 0)
				{
					vertex_unnamed_75.x = vertex_input_3.xyz.x;
					vertex_unnamed_75.y = vertex_input_3.xyz.y;
					vertex_unnamed_75.z = vertex_input_3.xyz.z;
					vertex_unnamed_108.x = 0.084971003234386444091796875f;
					vertex_unnamed_108.y = 0.084971003234386444091796875f;
					vertex_unnamed_108.z = 0.084971003234386444091796875f;
					float4 vertex_unnamed_605 = vertex_unnamed_108;
					float3 vertex_unnamed_607 = vertex_unnamed_75.xyz * vertex_unnamed_605.xyz;
					vertex_unnamed_108.x = vertex_unnamed_607.x;
					vertex_unnamed_108.y = vertex_unnamed_607.y;
					vertex_unnamed_108.z = vertex_unnamed_607.z;
					vertex_unnamed_314.x = 0.0001630290062166750431060791015625f;
					vertex_unnamed_314.y = 0.0001630290062166750431060791015625f;
					vertex_unnamed_314.z = 0.0001630290062166750431060791015625f;
					float4 vertex_unnamed_618 = vertex_unnamed_314;
					float3 vertex_unnamed_620 = -vertex_unnamed_618.xyz;
					vertex_unnamed_314.x = vertex_unnamed_620.x;
					vertex_unnamed_314.y = vertex_unnamed_620.y;
					vertex_unnamed_314.z = vertex_unnamed_620.z;
					float4 vertex_unnamed_627 = vertex_unnamed_108;
					float3 vertex_unnamed_631 = vertex_unnamed_627.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_631.x;
					vertex_unnamed_108.y = vertex_unnamed_631.y;
					vertex_unnamed_108.z = vertex_unnamed_631.z;
					vertex_unnamed_314.x = 0.26588499546051025390625f;
					vertex_unnamed_314.y = 0.26588499546051025390625f;
					vertex_unnamed_314.z = 0.26588499546051025390625f;
					float4 vertex_unnamed_644 = vertex_unnamed_314;
					float3 vertex_unnamed_646 = vertex_unnamed_75.xyz * vertex_unnamed_644.xyz;
					vertex_unnamed_314.x = vertex_unnamed_646.x;
					vertex_unnamed_314.y = vertex_unnamed_646.y;
					vertex_unnamed_314.z = vertex_unnamed_646.z;
					vertex_unnamed_653.x = 0.736584007740020751953125f;
					vertex_unnamed_653.y = 0.736584007740020751953125f;
					vertex_unnamed_653.z = 0.736584007740020751953125f;
					float4 vertex_unnamed_658 = vertex_unnamed_314;
					float3 vertex_unnamed_662 = vertex_unnamed_658.xyz + vertex_unnamed_653.xyz;
					vertex_unnamed_314.x = vertex_unnamed_662.x;
					vertex_unnamed_314.y = vertex_unnamed_662.y;
					vertex_unnamed_314.z = vertex_unnamed_662.z;
					float4 vertex_unnamed_671 = vertex_unnamed_314;
					float3 vertex_unnamed_673 = vertex_unnamed_75.xyz * vertex_unnamed_671.xyz;
					vertex_unnamed_314.x = vertex_unnamed_673.x;
					vertex_unnamed_314.y = vertex_unnamed_673.y;
					vertex_unnamed_314.z = vertex_unnamed_673.z;
					vertex_unnamed_653.x = 0.00980184040963649749755859375f;
					vertex_unnamed_653.y = 0.00980184040963649749755859375f;
					vertex_unnamed_653.z = 0.00980184040963649749755859375f;
					float4 vertex_unnamed_684 = vertex_unnamed_653;
					float3 vertex_unnamed_686 = -vertex_unnamed_684.xyz;
					vertex_unnamed_653.x = vertex_unnamed_686.x;
					vertex_unnamed_653.y = vertex_unnamed_686.y;
					vertex_unnamed_653.z = vertex_unnamed_686.z;
					float4 vertex_unnamed_693 = vertex_unnamed_314;
					float3 vertex_unnamed_697 = vertex_unnamed_693.xyz + vertex_unnamed_653.xyz;
					vertex_unnamed_314.x = vertex_unnamed_697.x;
					vertex_unnamed_314.y = vertex_unnamed_697.y;
					vertex_unnamed_314.z = vertex_unnamed_697.z;
					float4 vertex_unnamed_706 = vertex_unnamed_314;
					float3 vertex_unnamed_708 = vertex_unnamed_75.xyz * vertex_unnamed_706.xyz;
					vertex_unnamed_314.x = vertex_unnamed_708.x;
					vertex_unnamed_314.y = vertex_unnamed_708.y;
					vertex_unnamed_314.z = vertex_unnamed_708.z;
					vertex_unnamed_653.x = 0.0031969700939953327178955078125f;
					vertex_unnamed_653.y = 0.0031969700939953327178955078125f;
					vertex_unnamed_653.z = 0.0031969700939953327178955078125f;
					float4 vertex_unnamed_719 = vertex_unnamed_314;
					float3 vertex_unnamed_723 = vertex_unnamed_719.xyz + vertex_unnamed_653.xyz;
					vertex_unnamed_314.x = vertex_unnamed_723.x;
					vertex_unnamed_314.y = vertex_unnamed_723.y;
					vertex_unnamed_314.z = vertex_unnamed_723.z;
					vertex_unnamed_653.x = 0.07254900038242340087890625f;
					vertex_unnamed_653.y = 0.07254900038242340087890625f;
					vertex_unnamed_653.z = 0.07254900038242340087890625f;
					vertex_unnamed_736 = bool4(vertex_unnamed_75.xyzx.x < vertex_unnamed_653.xyzx.x, vertex_unnamed_75.xyzx.y < vertex_unnamed_653.xyzx.y, vertex_unnamed_75.xyzx.z < vertex_unnamed_653.xyzx.z, vertex_unnamed_75.xyzx.w < vertex_unnamed_653.xyzx.w).xyz;
					float vertex_unnamed_746;
					if (vertex_unnamed_736.x)
					{
						vertex_unnamed_746 = vertex_unnamed_108.x;
					}
					else
					{
						vertex_unnamed_746 = vertex_unnamed_314.x;
					}
					vertex_unnamed_75.x = vertex_unnamed_746;
					float vertex_unnamed_758;
					if (vertex_unnamed_736.y)
					{
						vertex_unnamed_758 = vertex_unnamed_108.y;
					}
					else
					{
						vertex_unnamed_758 = vertex_unnamed_314.y;
					}
					vertex_unnamed_75.y = vertex_unnamed_758;
					float vertex_unnamed_770;
					if (vertex_unnamed_736.z)
					{
						vertex_unnamed_770 = vertex_unnamed_108.z;
					}
					else
					{
						vertex_unnamed_770 = vertex_unnamed_314.z;
					}
					vertex_unnamed_75.z = vertex_unnamed_770;
					float4 vertex_unnamed_780 = vertex_unnamed_75;
					vertex_unnamed_75.x = vertex_unnamed_780.xyz.x;
					vertex_unnamed_75.y = vertex_unnamed_780.xyz.y;
					vertex_unnamed_75.z = vertex_unnamed_780.xyz.z;
				}
				else
				{
					vertex_unnamed_75.x = vertex_input_3.xyz.x;
					vertex_unnamed_75.y = vertex_input_3.xyz.y;
					vertex_unnamed_75.z = vertex_input_3.xyz.z;
				}
				vertex_unnamed_75.w = vertex_input_3.w;
				vertex_unnamed_108 = vertex_unnamed_75 * _FaceColor;
				float4 vertex_unnamed_804 = vertex_unnamed_108;
				float4 vertex_unnamed_806 = vertex_unnamed_108;
				float3 vertex_unnamed_808 = vertex_unnamed_804.www * vertex_unnamed_806.xyz;
				vertex_unnamed_108.x = vertex_unnamed_808.x;
				vertex_unnamed_108.y = vertex_unnamed_808.y;
				vertex_unnamed_108.z = vertex_unnamed_808.z;
				vertex_unnamed_314 = _OutlineColor.wxyz;
				vertex_unnamed_75.w *= vertex_unnamed_314.x;
				float4 vertex_unnamed_824 = vertex_unnamed_75;
				float3 vertex_unnamed_828 = vertex_unnamed_824.www * vertex_unnamed_314.yzw;
				vertex_unnamed_75.x = vertex_unnamed_828.x;
				vertex_unnamed_75.y = vertex_unnamed_828.y;
				vertex_unnamed_75.z = vertex_unnamed_828.z;
				vertex_unnamed_174 = 2.0f;
				vertex_unnamed_174 *= vertex_unnamed_9.x;
				vertex_unnamed_174 = min(vertex_unnamed_174, 1.0f);
				vertex_unnamed_174 = sqrt(vertex_unnamed_174);
				vertex_unnamed_314 = -vertex_unnamed_108;
				vertex_unnamed_75 += vertex_unnamed_314;
				vertex_unnamed_75 = vertex_unnamed_174.xxxx * vertex_unnamed_75;
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_314 = max(_ClipRect, (-20000000000.0f).xxxx);
				vertex_unnamed_314 = min(vertex_unnamed_314, 20000000000.0f.xxxx);
				vertex_unnamed_149 = -vertex_unnamed_314.xy;
				vertex_unnamed_149 += vertex_unnamed_37.xy;
				float2 vertex_unnamed_874 = -vertex_unnamed_314.xy;
				vertex_unnamed_653.x = vertex_unnamed_874.x;
				vertex_unnamed_653.y = vertex_unnamed_874.y;
				float4 vertex_unnamed_881 = vertex_unnamed_653;
				float2 vertex_unnamed_883 = vertex_unnamed_314.zw + vertex_unnamed_881.xy;
				vertex_unnamed_653.x = vertex_unnamed_883.x;
				vertex_unnamed_653.y = vertex_unnamed_883.y;
				vertex_unnamed_888 = vertex_unnamed_149 / vertex_unnamed_653.xy;
				vertex_unnamed_62 = vertex_unnamed_62;
				float4 vertex_unnamed_894 = vertex_unnamed_108;
				vertex_unnamed_108.x = vertex_unnamed_894.xyz.x;
				vertex_unnamed_108.y = vertex_unnamed_894.xyz.y;
				vertex_unnamed_108.z = vertex_unnamed_894.xyz.z;
				vertex_unnamed_108.w = vertex_unnamed_108.w;
				vertex_unnamed_75 = vertex_unnamed_75;
				vertex_unnamed_653.x = vertex_input_0.xy.x;
				vertex_unnamed_653.y = vertex_input_0.xy.y;
				vertex_unnamed_653.z = vertex_unnamed_888.x;
				vertex_unnamed_653.w = vertex_unnamed_888.y;
				vertex_unnamed_174 = -vertex_unnamed_9.x;
				vertex_unnamed_31.y = vertex_unnamed_174 + vertex_unnamed_196;
				vertex_unnamed_31.z = vertex_unnamed_9.x + vertex_unnamed_196;
				vertex_unnamed_31.x = vertex_unnamed_31.x;
				vertex_unnamed_31.w = vertex_unnamed_196;
				vertex_unnamed_149.x = max(_MaskSoftnessX, _UIMaskSoftnessX);
				vertex_unnamed_149.y = max(_MaskSoftnessY, _UIMaskSoftnessY);
				vertex_unnamed_9.x = 2.0f;
				vertex_unnamed_9.w = 2.0f;
				float4 vertex_unnamed_951 = vertex_unnamed_9;
				float2 vertex_unnamed_955 = vertex_unnamed_951.xw * vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_955.x;
				vertex_unnamed_9.w = vertex_unnamed_955.y;
				float2 vertex_unnamed_962 = -vertex_unnamed_314.xy;
				vertex_unnamed_37.x = vertex_unnamed_962.x;
				vertex_unnamed_37.y = vertex_unnamed_962.y;
				float4 vertex_unnamed_967 = vertex_unnamed_9;
				float2 vertex_unnamed_971 = vertex_unnamed_967.xw + vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_971.x;
				vertex_unnamed_9.w = vertex_unnamed_971.y;
				float2 vertex_unnamed_978 = -vertex_unnamed_314.zw;
				vertex_unnamed_37.x = vertex_unnamed_978.x;
				vertex_unnamed_37.y = vertex_unnamed_978.y;
				float2 vertex_unnamed_987 = vertex_unnamed_9.xw + vertex_unnamed_37.xy;
				vertex_unnamed_314.x = vertex_unnamed_987.x;
				vertex_unnamed_314.y = vertex_unnamed_987.y;
				vertex_unnamed_9.x = 0.25f;
				vertex_unnamed_9.w = 0.25f;
				float4 vertex_unnamed_996 = vertex_unnamed_9;
				float2 vertex_unnamed_998 = vertex_unnamed_149 * vertex_unnamed_996.xw;
				vertex_unnamed_9.x = vertex_unnamed_998.x;
				vertex_unnamed_9.w = vertex_unnamed_998.y;
				float4 vertex_unnamed_1004 = vertex_unnamed_9;
				float2 vertex_unnamed_1006 = vertex_unnamed_137 + vertex_unnamed_1004.xw;
				vertex_unnamed_9.x = vertex_unnamed_1006.x;
				vertex_unnamed_9.y = vertex_unnamed_1006.y;
				float2 vertex_unnamed_1014 = 0.25f.xx / vertex_unnamed_9.xy;
				vertex_unnamed_314.z = vertex_unnamed_1014.x;
				vertex_unnamed_314.w = vertex_unnamed_1014.y;
				gl_Position = vertex_unnamed_62;
				vertex_output_0 = vertex_unnamed_108;
				vertex_output_1 = vertex_unnamed_75;
				vertex_output_2 = vertex_unnamed_653;
				vertex_output_3 = vertex_unnamed_31;
				vertex_output_4 = vertex_unnamed_314;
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

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vertex_input_2 = stage_input.vertex_input_2;
				vertex_input_3 = stage_input.vertex_input_3;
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


			float4 _ClipRect;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float4 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_input_2;
			static float4 fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_2 : COLOR0; // vs_COLOR0
				float4 fragment_input_3 : TEXCOORD2; // vs_TEXCOORD2
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float fragment_unnamed_36;
			static float2 fragment_unnamed_61;
			static float2 fragment_unnamed_71;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0.xy);
				fragment_unnamed_9.x = fragment_input_1.x;
				fragment_unnamed_9.x *= fragment_unnamed_9.w;
				fragment_unnamed_36 = -fragment_input_1.w;
				fragment_unnamed_9.x = fragment_unnamed_36 + fragment_unnamed_9.x;
				fragment_unnamed_9.x = max(fragment_unnamed_9.x, 0.0f);
				fragment_unnamed_9.x = min(fragment_unnamed_9.x, 1.0f);
				fragment_unnamed_9 = fragment_unnamed_9.xxxx * fragment_input_2;
				fragment_unnamed_61 = -_ClipRect.xy;
				fragment_unnamed_61 += _ClipRect.zw;
				fragment_unnamed_71 = -fragment_input_3.xy;
				fragment_unnamed_71 = max(fragment_unnamed_71, fragment_input_3.xy);
				fragment_unnamed_71 = -fragment_unnamed_71;
				fragment_unnamed_61 = fragment_unnamed_71 + fragment_unnamed_61;
				fragment_unnamed_71 = fragment_input_3.zw;
				fragment_unnamed_61 = fragment_unnamed_71 * fragment_unnamed_61;
				fragment_unnamed_61 = max(fragment_unnamed_61, 0.0f.xx);
				fragment_unnamed_61 = min(fragment_unnamed_61, 1.0f.xx);
				fragment_unnamed_61.x = fragment_unnamed_61.y * fragment_unnamed_61.x;
				fragment_unnamed_9 *= fragment_unnamed_61.xxxx;
				fragment_output_0 = fragment_unnamed_9;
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

			#endif // defined(UNITY_UI_CLIP_RECT) && !defined(OUTLINE_ON) && !defined(UNDERLAY_ON) && !defined(UNITY_UI_ALPHACLIP)


			#if defined(OUTLINE_ON) && defined(UNITY_UI_CLIP_RECT) && !defined(UNDERLAY_ON) && !defined(UNITY_UI_ALPHACLIP)

			float _VertexOffsetX;
			float _VertexOffsetY;
			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 _ScreenParams;
			float4x4 glstate_matrix_projection; // hlslcc_mtx4x4glstate_matrix_projection
			float _ScaleX;
			float _ScaleY;
			float _GradientScale;
			float _Sharpness;
			float _PerspectiveFilter;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float3 _WorldSpaceCameraPos;
			float _WeightNormal;
			float _WeightBold;
			float _FaceDilate;
			float _ScaleRatioA;
			float _OutlineSoftness;
			float _OutlineWidth;
			int _UIVertexColorAlwaysGammaSpace;
			float4 _FaceColor;
			float4 _OutlineColor;
			float4 _ClipRect;
			float _MaskSoftnessX;
			float _UIMaskSoftnessX;
			float _MaskSoftnessY;
			float _UIMaskSoftnessY;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 glstate_matrix_projection__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_input_1;
			static float3 vertex_input_2;
			static float4 vertex_input_3;
			static float4 vertex_output_0;
			static float4 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_output_4;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : TEXCOORD0; // in_TEXCOORD0
				float4 vertex_input_1 : POSITION0; // in_POSITION0
				float3 vertex_input_2 : NORMAL0; // in_NORMAL0
				float4 vertex_input_3 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float4 vertex_output_1 : COLOR1; // vs_COLOR1
				float4 vertex_output_2 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_3 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static bool vertex_unnamed_17;
			static float4 vertex_unnamed_31;
			static float3 vertex_unnamed_37;
			static float vertex_unnamed_46;
			static float4 vertex_unnamed_62;
			static float4 vertex_unnamed_75;
			static float4 vertex_unnamed_108;
			static float2 vertex_unnamed_137;
			static float2 vertex_unnamed_140;
			static float2 vertex_unnamed_149;
			static float vertex_unnamed_174;
			static float vertex_unnamed_196;
			static bool vertex_unnamed_211;
			static float4 vertex_unnamed_314;
			static float vertex_unnamed_448;
			static bool vertex_unnamed_568;
			static int vertex_unnamed_579;
			static int vertex_unnamed_582;
			static float4 vertex_unnamed_653;
			static bool3 vertex_unnamed_736;
			static float2 vertex_unnamed_888;

			void vert_main()
			{
				vertex_unnamed_9.x = 0.0f;
				vertex_unnamed_17 = vertex_unnamed_9.x >= vertex_input_0.w;
				vertex_unnamed_9.x = float(vertex_unnamed_17);
				vertex_unnamed_31 = vertex_input_1.zwxy;
				vertex_unnamed_37.x = vertex_unnamed_31.z + _VertexOffsetX;
				vertex_unnamed_46 = vertex_unnamed_31.w + _VertexOffsetY;
				vertex_unnamed_37.x = vertex_unnamed_37.x;
				vertex_unnamed_37.y = vertex_unnamed_46;
				vertex_unnamed_37.z = vertex_unnamed_31.x;
				vertex_unnamed_37 = vertex_unnamed_37;
				vertex_unnamed_62 = vertex_unnamed_37.xxxx * unity_ObjectToWorld__array[0];
				vertex_unnamed_75 = vertex_unnamed_37.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = vertex_unnamed_37.zzzz * unity_ObjectToWorld__array[2];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = unity_ObjectToWorld__array[3] * 1.0f.xxxx;
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = vertex_unnamed_62.xxxx * unity_MatrixVP__array[0];
				vertex_unnamed_108 = vertex_unnamed_62.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_108 = vertex_unnamed_62.zzzz * unity_MatrixVP__array[2];
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_62 = vertex_unnamed_62.wwww * unity_MatrixVP__array[3];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_62 = vertex_unnamed_62;
				vertex_unnamed_62 = vertex_unnamed_62;
				vertex_unnamed_137 = vertex_unnamed_62.ww;
				vertex_unnamed_140 = _ScreenParams.xx * glstate_matrix_projection__array[0].xy;
				vertex_unnamed_149 = _ScreenParams.yy * glstate_matrix_projection__array[1].xy;
				vertex_unnamed_140 += vertex_unnamed_149;
				vertex_unnamed_149 = -vertex_unnamed_140;
				vertex_unnamed_140 = max(vertex_unnamed_140, vertex_unnamed_149);
				vertex_unnamed_140 *= float2(_ScaleX, _ScaleY);
				vertex_unnamed_137 /= vertex_unnamed_140;
				vertex_unnamed_174 = dot(vertex_unnamed_137, vertex_unnamed_137);
				vertex_unnamed_174 = rsqrt(vertex_unnamed_174);
				vertex_unnamed_140.x = -vertex_input_0.w;
				vertex_unnamed_140.x = max(vertex_unnamed_140.x, vertex_input_0.w);
				vertex_unnamed_140.x *= _GradientScale;
				vertex_unnamed_196 = 1.0f;
				vertex_unnamed_196 += _Sharpness;
				vertex_unnamed_140.x = vertex_unnamed_196 * vertex_unnamed_140.x;
				vertex_unnamed_174 *= vertex_unnamed_140.x;
				vertex_unnamed_140.x = 0.0f;
				vertex_unnamed_211 = vertex_unnamed_140.x == glstate_matrix_projection__array[3].w;
				if (vertex_unnamed_211)
				{
					vertex_unnamed_140.x = -vertex_unnamed_174;
					vertex_unnamed_140.x = max(vertex_unnamed_174, vertex_unnamed_140.x);
					vertex_unnamed_196 = 1.0f;
					vertex_unnamed_149.x = -_PerspectiveFilter;
					vertex_unnamed_196 += vertex_unnamed_149.x;
					vertex_unnamed_140.x = vertex_unnamed_196 * vertex_unnamed_140.x;
					vertex_unnamed_75.x = vertex_input_2.x;
					vertex_unnamed_75.y = vertex_input_2.y;
					vertex_unnamed_75.z = vertex_input_2.z;
					vertex_unnamed_108.x = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[0].xyz);
					vertex_unnamed_108.y = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[1].xyz);
					vertex_unnamed_108.z = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[2].xyz);
					vertex_unnamed_196 = dot(vertex_unnamed_108.xyz, vertex_unnamed_108.xyz);
					vertex_unnamed_196 = rsqrt(vertex_unnamed_196);
					float3 vertex_unnamed_283 = vertex_unnamed_196.xxx * vertex_unnamed_108.xyz;
					vertex_unnamed_75.x = vertex_unnamed_283.x;
					vertex_unnamed_75.y = vertex_unnamed_283.y;
					vertex_unnamed_75.z = vertex_unnamed_283.z;
					vertex_unnamed_37.x = vertex_unnamed_37.x;
					vertex_unnamed_37.y = vertex_unnamed_37.y;
					float4 vertex_unnamed_296 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_296.xy.x;
					vertex_unnamed_31.y = vertex_unnamed_296.xy.y;
					float3 vertex_unnamed_307 = vertex_unnamed_37.xxx * unity_ObjectToWorld__array[0].xyz;
					vertex_unnamed_108.x = vertex_unnamed_307.x;
					vertex_unnamed_108.y = vertex_unnamed_307.y;
					vertex_unnamed_108.z = vertex_unnamed_307.z;
					float3 vertex_unnamed_320 = vertex_unnamed_37.yyy * unity_ObjectToWorld__array[1].xyz;
					vertex_unnamed_314.x = vertex_unnamed_320.x;
					vertex_unnamed_314.y = vertex_unnamed_320.y;
					vertex_unnamed_314.z = vertex_unnamed_320.z;
					float4 vertex_unnamed_327 = vertex_unnamed_108;
					float3 vertex_unnamed_331 = vertex_unnamed_327.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_331.x;
					vertex_unnamed_108.y = vertex_unnamed_331.y;
					vertex_unnamed_108.z = vertex_unnamed_331.z;
					float3 vertex_unnamed_343 = vertex_unnamed_31.xxx * unity_ObjectToWorld__array[2].xyz;
					vertex_unnamed_314.x = vertex_unnamed_343.x;
					vertex_unnamed_314.y = vertex_unnamed_343.y;
					vertex_unnamed_314.z = vertex_unnamed_343.z;
					float4 vertex_unnamed_350 = vertex_unnamed_108;
					float3 vertex_unnamed_354 = vertex_unnamed_350.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_354.x;
					vertex_unnamed_108.y = vertex_unnamed_354.y;
					vertex_unnamed_108.z = vertex_unnamed_354.z;
					float4 vertex_unnamed_361 = vertex_unnamed_31;
					float3 vertex_unnamed_366 = vertex_unnamed_361.yyy * unity_ObjectToWorld__array[3].xyz;
					vertex_unnamed_31.x = vertex_unnamed_366.x;
					vertex_unnamed_31.y = vertex_unnamed_366.y;
					vertex_unnamed_31.w = vertex_unnamed_366.z;
					float4 vertex_unnamed_373 = vertex_unnamed_31;
					float3 vertex_unnamed_377 = vertex_unnamed_373.xyw + vertex_unnamed_108.xyz;
					vertex_unnamed_31.x = vertex_unnamed_377.x;
					vertex_unnamed_31.y = vertex_unnamed_377.y;
					vertex_unnamed_31.w = vertex_unnamed_377.z;
					float4 vertex_unnamed_384 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_384.xyw.x;
					vertex_unnamed_31.y = vertex_unnamed_384.xyw.y;
					vertex_unnamed_31.w = vertex_unnamed_384.xyw.z;
					float4 vertex_unnamed_392 = vertex_unnamed_31;
					float3 vertex_unnamed_394 = -vertex_unnamed_392.xyw;
					vertex_unnamed_31.x = vertex_unnamed_394.x;
					vertex_unnamed_31.y = vertex_unnamed_394.y;
					vertex_unnamed_31.w = vertex_unnamed_394.z;
					float4 vertex_unnamed_401 = vertex_unnamed_31;
					float3 vertex_unnamed_406 = vertex_unnamed_401.xyw + _WorldSpaceCameraPos;
					vertex_unnamed_31.x = vertex_unnamed_406.x;
					vertex_unnamed_31.y = vertex_unnamed_406.y;
					vertex_unnamed_31.w = vertex_unnamed_406.z;
					float4 vertex_unnamed_413 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_413.xyw.x;
					vertex_unnamed_31.y = vertex_unnamed_413.xyw.y;
					vertex_unnamed_31.w = vertex_unnamed_413.xyw.z;
					vertex_unnamed_149.x = dot(vertex_unnamed_31.xyw, vertex_unnamed_31.xyw);
					vertex_unnamed_149.x = rsqrt(vertex_unnamed_149.x);
					float4 vertex_unnamed_431 = vertex_unnamed_31;
					float3 vertex_unnamed_435 = vertex_unnamed_431.xyw * vertex_unnamed_149.xxx;
					vertex_unnamed_31.x = vertex_unnamed_435.x;
					vertex_unnamed_31.y = vertex_unnamed_435.y;
					vertex_unnamed_31.w = vertex_unnamed_435.z;
					vertex_unnamed_31.x = dot(vertex_unnamed_75.xyz, vertex_unnamed_31.xyw);
					vertex_unnamed_448 = -vertex_unnamed_31.x;
					vertex_unnamed_31.x = max(vertex_unnamed_448, vertex_unnamed_31.x);
					vertex_unnamed_448 = -vertex_unnamed_140.x;
					vertex_unnamed_448 = vertex_unnamed_174 + vertex_unnamed_448;
					vertex_unnamed_31.x = vertex_unnamed_448 * vertex_unnamed_31.x;
					vertex_unnamed_174 = vertex_unnamed_31.x + vertex_unnamed_140.x;
				}
				vertex_unnamed_31.x = -_WeightNormal;
				vertex_unnamed_31.x += _WeightBold;
				vertex_unnamed_9.x *= vertex_unnamed_31.x;
				vertex_unnamed_9.x += _WeightNormal;
				vertex_unnamed_9.x /= 4.0f;
				vertex_unnamed_9.x += _FaceDilate;
				vertex_unnamed_9.x *= _ScaleRatioA;
				vertex_unnamed_9.x *= 0.5f;
				vertex_unnamed_31.x = 1.0f;
				vertex_unnamed_448 = _OutlineSoftness * _ScaleRatioA;
				vertex_unnamed_448 = vertex_unnamed_174 * vertex_unnamed_448;
				vertex_unnamed_31.x = vertex_unnamed_448 + vertex_unnamed_31.x;
				vertex_unnamed_31.x = vertex_unnamed_174 / vertex_unnamed_31.x;
				vertex_unnamed_9.x = -vertex_unnamed_9.x;
				vertex_unnamed_9.x += 0.5f;
				vertex_unnamed_9.x = vertex_unnamed_31.x * vertex_unnamed_9.x;
				vertex_unnamed_174 = -0.5f;
				vertex_unnamed_196 = vertex_unnamed_174 + vertex_unnamed_9.x;
				vertex_unnamed_9.x = _OutlineWidth * _ScaleRatioA;
				vertex_unnamed_9.x *= 0.5f;
				vertex_unnamed_9.x = vertex_unnamed_31.x * vertex_unnamed_9.x;
				int4 vertex_unnamed_574 = _UIVertexColorAlwaysGammaSpace.xxxx;
				vertex_unnamed_568 = any(bool4(int4(0, 0, 0, 0).x != vertex_unnamed_574.x, int4(0, 0, 0, 0).y != vertex_unnamed_574.y, int4(0, 0, 0, 0).z != vertex_unnamed_574.z, int4(0, 0, 0, 0).w != vertex_unnamed_574.w));
				vertex_unnamed_579 = 0;
				vertex_unnamed_579 = ~vertex_unnamed_579;
				vertex_unnamed_582 = vertex_unnamed_568 ? vertex_unnamed_579 : 0;
				if (vertex_unnamed_582 != 0)
				{
					vertex_unnamed_75.x = vertex_input_3.xyz.x;
					vertex_unnamed_75.y = vertex_input_3.xyz.y;
					vertex_unnamed_75.z = vertex_input_3.xyz.z;
					vertex_unnamed_108.x = 0.084971003234386444091796875f;
					vertex_unnamed_108.y = 0.084971003234386444091796875f;
					vertex_unnamed_108.z = 0.084971003234386444091796875f;
					float4 vertex_unnamed_605 = vertex_unnamed_108;
					float3 vertex_unnamed_607 = vertex_unnamed_75.xyz * vertex_unnamed_605.xyz;
					vertex_unnamed_108.x = vertex_unnamed_607.x;
					vertex_unnamed_108.y = vertex_unnamed_607.y;
					vertex_unnamed_108.z = vertex_unnamed_607.z;
					vertex_unnamed_314.x = 0.0001630290062166750431060791015625f;
					vertex_unnamed_314.y = 0.0001630290062166750431060791015625f;
					vertex_unnamed_314.z = 0.0001630290062166750431060791015625f;
					float4 vertex_unnamed_618 = vertex_unnamed_314;
					float3 vertex_unnamed_620 = -vertex_unnamed_618.xyz;
					vertex_unnamed_314.x = vertex_unnamed_620.x;
					vertex_unnamed_314.y = vertex_unnamed_620.y;
					vertex_unnamed_314.z = vertex_unnamed_620.z;
					float4 vertex_unnamed_627 = vertex_unnamed_108;
					float3 vertex_unnamed_631 = vertex_unnamed_627.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_631.x;
					vertex_unnamed_108.y = vertex_unnamed_631.y;
					vertex_unnamed_108.z = vertex_unnamed_631.z;
					vertex_unnamed_314.x = 0.26588499546051025390625f;
					vertex_unnamed_314.y = 0.26588499546051025390625f;
					vertex_unnamed_314.z = 0.26588499546051025390625f;
					float4 vertex_unnamed_644 = vertex_unnamed_314;
					float3 vertex_unnamed_646 = vertex_unnamed_75.xyz * vertex_unnamed_644.xyz;
					vertex_unnamed_314.x = vertex_unnamed_646.x;
					vertex_unnamed_314.y = vertex_unnamed_646.y;
					vertex_unnamed_314.z = vertex_unnamed_646.z;
					vertex_unnamed_653.x = 0.736584007740020751953125f;
					vertex_unnamed_653.y = 0.736584007740020751953125f;
					vertex_unnamed_653.z = 0.736584007740020751953125f;
					float4 vertex_unnamed_658 = vertex_unnamed_314;
					float3 vertex_unnamed_662 = vertex_unnamed_658.xyz + vertex_unnamed_653.xyz;
					vertex_unnamed_314.x = vertex_unnamed_662.x;
					vertex_unnamed_314.y = vertex_unnamed_662.y;
					vertex_unnamed_314.z = vertex_unnamed_662.z;
					float4 vertex_unnamed_671 = vertex_unnamed_314;
					float3 vertex_unnamed_673 = vertex_unnamed_75.xyz * vertex_unnamed_671.xyz;
					vertex_unnamed_314.x = vertex_unnamed_673.x;
					vertex_unnamed_314.y = vertex_unnamed_673.y;
					vertex_unnamed_314.z = vertex_unnamed_673.z;
					vertex_unnamed_653.x = 0.00980184040963649749755859375f;
					vertex_unnamed_653.y = 0.00980184040963649749755859375f;
					vertex_unnamed_653.z = 0.00980184040963649749755859375f;
					float4 vertex_unnamed_684 = vertex_unnamed_653;
					float3 vertex_unnamed_686 = -vertex_unnamed_684.xyz;
					vertex_unnamed_653.x = vertex_unnamed_686.x;
					vertex_unnamed_653.y = vertex_unnamed_686.y;
					vertex_unnamed_653.z = vertex_unnamed_686.z;
					float4 vertex_unnamed_693 = vertex_unnamed_314;
					float3 vertex_unnamed_697 = vertex_unnamed_693.xyz + vertex_unnamed_653.xyz;
					vertex_unnamed_314.x = vertex_unnamed_697.x;
					vertex_unnamed_314.y = vertex_unnamed_697.y;
					vertex_unnamed_314.z = vertex_unnamed_697.z;
					float4 vertex_unnamed_706 = vertex_unnamed_314;
					float3 vertex_unnamed_708 = vertex_unnamed_75.xyz * vertex_unnamed_706.xyz;
					vertex_unnamed_314.x = vertex_unnamed_708.x;
					vertex_unnamed_314.y = vertex_unnamed_708.y;
					vertex_unnamed_314.z = vertex_unnamed_708.z;
					vertex_unnamed_653.x = 0.0031969700939953327178955078125f;
					vertex_unnamed_653.y = 0.0031969700939953327178955078125f;
					vertex_unnamed_653.z = 0.0031969700939953327178955078125f;
					float4 vertex_unnamed_719 = vertex_unnamed_314;
					float3 vertex_unnamed_723 = vertex_unnamed_719.xyz + vertex_unnamed_653.xyz;
					vertex_unnamed_314.x = vertex_unnamed_723.x;
					vertex_unnamed_314.y = vertex_unnamed_723.y;
					vertex_unnamed_314.z = vertex_unnamed_723.z;
					vertex_unnamed_653.x = 0.07254900038242340087890625f;
					vertex_unnamed_653.y = 0.07254900038242340087890625f;
					vertex_unnamed_653.z = 0.07254900038242340087890625f;
					vertex_unnamed_736 = bool4(vertex_unnamed_75.xyzx.x < vertex_unnamed_653.xyzx.x, vertex_unnamed_75.xyzx.y < vertex_unnamed_653.xyzx.y, vertex_unnamed_75.xyzx.z < vertex_unnamed_653.xyzx.z, vertex_unnamed_75.xyzx.w < vertex_unnamed_653.xyzx.w).xyz;
					float vertex_unnamed_746;
					if (vertex_unnamed_736.x)
					{
						vertex_unnamed_746 = vertex_unnamed_108.x;
					}
					else
					{
						vertex_unnamed_746 = vertex_unnamed_314.x;
					}
					vertex_unnamed_75.x = vertex_unnamed_746;
					float vertex_unnamed_758;
					if (vertex_unnamed_736.y)
					{
						vertex_unnamed_758 = vertex_unnamed_108.y;
					}
					else
					{
						vertex_unnamed_758 = vertex_unnamed_314.y;
					}
					vertex_unnamed_75.y = vertex_unnamed_758;
					float vertex_unnamed_770;
					if (vertex_unnamed_736.z)
					{
						vertex_unnamed_770 = vertex_unnamed_108.z;
					}
					else
					{
						vertex_unnamed_770 = vertex_unnamed_314.z;
					}
					vertex_unnamed_75.z = vertex_unnamed_770;
					float4 vertex_unnamed_780 = vertex_unnamed_75;
					vertex_unnamed_75.x = vertex_unnamed_780.xyz.x;
					vertex_unnamed_75.y = vertex_unnamed_780.xyz.y;
					vertex_unnamed_75.z = vertex_unnamed_780.xyz.z;
				}
				else
				{
					vertex_unnamed_75.x = vertex_input_3.xyz.x;
					vertex_unnamed_75.y = vertex_input_3.xyz.y;
					vertex_unnamed_75.z = vertex_input_3.xyz.z;
				}
				vertex_unnamed_75.w = vertex_input_3.w;
				vertex_unnamed_108 = vertex_unnamed_75 * _FaceColor;
				float4 vertex_unnamed_804 = vertex_unnamed_108;
				float4 vertex_unnamed_806 = vertex_unnamed_108;
				float3 vertex_unnamed_808 = vertex_unnamed_804.www * vertex_unnamed_806.xyz;
				vertex_unnamed_108.x = vertex_unnamed_808.x;
				vertex_unnamed_108.y = vertex_unnamed_808.y;
				vertex_unnamed_108.z = vertex_unnamed_808.z;
				vertex_unnamed_314 = _OutlineColor.wxyz;
				vertex_unnamed_75.w *= vertex_unnamed_314.x;
				float4 vertex_unnamed_824 = vertex_unnamed_75;
				float3 vertex_unnamed_828 = vertex_unnamed_824.www * vertex_unnamed_314.yzw;
				vertex_unnamed_75.x = vertex_unnamed_828.x;
				vertex_unnamed_75.y = vertex_unnamed_828.y;
				vertex_unnamed_75.z = vertex_unnamed_828.z;
				vertex_unnamed_174 = 2.0f;
				vertex_unnamed_174 *= vertex_unnamed_9.x;
				vertex_unnamed_174 = min(vertex_unnamed_174, 1.0f);
				vertex_unnamed_174 = sqrt(vertex_unnamed_174);
				vertex_unnamed_314 = -vertex_unnamed_108;
				vertex_unnamed_75 += vertex_unnamed_314;
				vertex_unnamed_75 = vertex_unnamed_174.xxxx * vertex_unnamed_75;
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_314 = max(_ClipRect, (-20000000000.0f).xxxx);
				vertex_unnamed_314 = min(vertex_unnamed_314, 20000000000.0f.xxxx);
				vertex_unnamed_149 = -vertex_unnamed_314.xy;
				vertex_unnamed_149 += vertex_unnamed_37.xy;
				float2 vertex_unnamed_874 = -vertex_unnamed_314.xy;
				vertex_unnamed_653.x = vertex_unnamed_874.x;
				vertex_unnamed_653.y = vertex_unnamed_874.y;
				float4 vertex_unnamed_881 = vertex_unnamed_653;
				float2 vertex_unnamed_883 = vertex_unnamed_314.zw + vertex_unnamed_881.xy;
				vertex_unnamed_653.x = vertex_unnamed_883.x;
				vertex_unnamed_653.y = vertex_unnamed_883.y;
				vertex_unnamed_888 = vertex_unnamed_149 / vertex_unnamed_653.xy;
				vertex_unnamed_62 = vertex_unnamed_62;
				float4 vertex_unnamed_894 = vertex_unnamed_108;
				vertex_unnamed_108.x = vertex_unnamed_894.xyz.x;
				vertex_unnamed_108.y = vertex_unnamed_894.xyz.y;
				vertex_unnamed_108.z = vertex_unnamed_894.xyz.z;
				vertex_unnamed_108.w = vertex_unnamed_108.w;
				vertex_unnamed_75 = vertex_unnamed_75;
				vertex_unnamed_653.x = vertex_input_0.xy.x;
				vertex_unnamed_653.y = vertex_input_0.xy.y;
				vertex_unnamed_653.z = vertex_unnamed_888.x;
				vertex_unnamed_653.w = vertex_unnamed_888.y;
				vertex_unnamed_174 = -vertex_unnamed_9.x;
				vertex_unnamed_31.y = vertex_unnamed_174 + vertex_unnamed_196;
				vertex_unnamed_31.z = vertex_unnamed_9.x + vertex_unnamed_196;
				vertex_unnamed_31.x = vertex_unnamed_31.x;
				vertex_unnamed_31.w = vertex_unnamed_196;
				vertex_unnamed_149.x = max(_MaskSoftnessX, _UIMaskSoftnessX);
				vertex_unnamed_149.y = max(_MaskSoftnessY, _UIMaskSoftnessY);
				vertex_unnamed_9.x = 2.0f;
				vertex_unnamed_9.w = 2.0f;
				float4 vertex_unnamed_951 = vertex_unnamed_9;
				float2 vertex_unnamed_955 = vertex_unnamed_951.xw * vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_955.x;
				vertex_unnamed_9.w = vertex_unnamed_955.y;
				float2 vertex_unnamed_962 = -vertex_unnamed_314.xy;
				vertex_unnamed_37.x = vertex_unnamed_962.x;
				vertex_unnamed_37.y = vertex_unnamed_962.y;
				float4 vertex_unnamed_967 = vertex_unnamed_9;
				float2 vertex_unnamed_971 = vertex_unnamed_967.xw + vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_971.x;
				vertex_unnamed_9.w = vertex_unnamed_971.y;
				float2 vertex_unnamed_978 = -vertex_unnamed_314.zw;
				vertex_unnamed_37.x = vertex_unnamed_978.x;
				vertex_unnamed_37.y = vertex_unnamed_978.y;
				float2 vertex_unnamed_987 = vertex_unnamed_9.xw + vertex_unnamed_37.xy;
				vertex_unnamed_314.x = vertex_unnamed_987.x;
				vertex_unnamed_314.y = vertex_unnamed_987.y;
				vertex_unnamed_9.x = 0.25f;
				vertex_unnamed_9.w = 0.25f;
				float4 vertex_unnamed_996 = vertex_unnamed_9;
				float2 vertex_unnamed_998 = vertex_unnamed_149 * vertex_unnamed_996.xw;
				vertex_unnamed_9.x = vertex_unnamed_998.x;
				vertex_unnamed_9.w = vertex_unnamed_998.y;
				float4 vertex_unnamed_1004 = vertex_unnamed_9;
				float2 vertex_unnamed_1006 = vertex_unnamed_137 + vertex_unnamed_1004.xw;
				vertex_unnamed_9.x = vertex_unnamed_1006.x;
				vertex_unnamed_9.y = vertex_unnamed_1006.y;
				float2 vertex_unnamed_1014 = 0.25f.xx / vertex_unnamed_9.xy;
				vertex_unnamed_314.z = vertex_unnamed_1014.x;
				vertex_unnamed_314.w = vertex_unnamed_1014.y;
				gl_Position = vertex_unnamed_62;
				vertex_output_0 = vertex_unnamed_108;
				vertex_output_1 = vertex_unnamed_75;
				vertex_output_2 = vertex_unnamed_653;
				vertex_output_3 = vertex_unnamed_31;
				vertex_output_4 = vertex_unnamed_314;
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

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vertex_input_2 = stage_input.vertex_input_2;
				vertex_input_3 = stage_input.vertex_input_3;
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


			float4 _ClipRect;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float4 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_input_2;
			static float4 fragment_input_3;
			static float4 fragment_input_4;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_2 : COLOR1; // vs_COLOR1
				float4 fragment_input_3 : COLOR0; // vs_COLOR0
				float4 fragment_input_4 : TEXCOORD2; // vs_TEXCOORD2
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float fragment_unnamed_36;
			static float4 fragment_unnamed_51;
			static float2 fragment_unnamed_106;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0.xy);
				fragment_unnamed_9.x = fragment_input_1.x;
				fragment_unnamed_9.x *= fragment_unnamed_9.w;
				fragment_unnamed_36 = -fragment_input_1.z;
				fragment_unnamed_36 += fragment_unnamed_9.x;
				fragment_unnamed_36 = max(fragment_unnamed_36, 0.0f);
				fragment_unnamed_36 = min(fragment_unnamed_36, 1.0f);
				fragment_unnamed_51 = -fragment_input_2;
				fragment_unnamed_51 += fragment_input_3;
				fragment_unnamed_51 = fragment_unnamed_36.xxxx * fragment_unnamed_51;
				fragment_unnamed_51 += fragment_input_2;
				fragment_unnamed_36 = -fragment_input_1.y;
				fragment_unnamed_9.x = fragment_unnamed_36 + fragment_unnamed_9.x;
				fragment_unnamed_9.x = max(fragment_unnamed_9.x, 0.0f);
				fragment_unnamed_9.x = min(fragment_unnamed_9.x, 1.0f);
				fragment_unnamed_9 = fragment_unnamed_9.xxxx * fragment_unnamed_51;
				float2 fragment_unnamed_91 = -_ClipRect.xy;
				fragment_unnamed_51.x = fragment_unnamed_91.x;
				fragment_unnamed_51.y = fragment_unnamed_91.y;
				float4 fragment_unnamed_96 = fragment_unnamed_51;
				float2 fragment_unnamed_100 = fragment_unnamed_96.xy + _ClipRect.zw;
				fragment_unnamed_51.x = fragment_unnamed_100.x;
				fragment_unnamed_51.y = fragment_unnamed_100.y;
				fragment_unnamed_106 = -fragment_input_4.xy;
				fragment_unnamed_106 = max(fragment_unnamed_106, fragment_input_4.xy);
				fragment_unnamed_106 = -fragment_unnamed_106;
				float4 fragment_unnamed_118 = fragment_unnamed_51;
				float2 fragment_unnamed_120 = fragment_unnamed_106 + fragment_unnamed_118.xy;
				fragment_unnamed_51.x = fragment_unnamed_120.x;
				fragment_unnamed_51.y = fragment_unnamed_120.y;
				fragment_unnamed_106 = fragment_input_4.zw;
				float4 fragment_unnamed_128 = fragment_unnamed_51;
				float2 fragment_unnamed_130 = fragment_unnamed_106 * fragment_unnamed_128.xy;
				fragment_unnamed_51.x = fragment_unnamed_130.x;
				fragment_unnamed_51.y = fragment_unnamed_130.y;
				float4 fragment_unnamed_135 = fragment_unnamed_51;
				float2 fragment_unnamed_138 = max(fragment_unnamed_135.xy, 0.0f.xx);
				fragment_unnamed_51.x = fragment_unnamed_138.x;
				fragment_unnamed_51.y = fragment_unnamed_138.y;
				float4 fragment_unnamed_143 = fragment_unnamed_51;
				float2 fragment_unnamed_146 = min(fragment_unnamed_143.xy, 1.0f.xx);
				fragment_unnamed_51.x = fragment_unnamed_146.x;
				fragment_unnamed_51.y = fragment_unnamed_146.y;
				fragment_unnamed_51.x = fragment_unnamed_51.y * fragment_unnamed_51.x;
				fragment_unnamed_9 *= fragment_unnamed_51.xxxx;
				fragment_output_0 = fragment_unnamed_9;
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

			#endif // defined(OUTLINE_ON) && defined(UNITY_UI_CLIP_RECT) && !defined(UNDERLAY_ON) && !defined(UNITY_UI_ALPHACLIP)


			#if defined(UNDERLAY_ON) && defined(UNITY_UI_CLIP_RECT) && !defined(OUTLINE_ON) && !defined(UNITY_UI_ALPHACLIP)

			float _VertexOffsetX;
			float _VertexOffsetY;
			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 _ScreenParams;
			float4x4 glstate_matrix_projection; // hlslcc_mtx4x4glstate_matrix_projection
			float _ScaleX;
			float _ScaleY;
			float _GradientScale;
			float _Sharpness;
			float _PerspectiveFilter;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float3 _WorldSpaceCameraPos;
			float _WeightNormal;
			float _WeightBold;
			float _FaceDilate;
			float _ScaleRatioA;
			float _OutlineSoftness;
			float _OutlineWidth;
			int _UIVertexColorAlwaysGammaSpace;
			float4 _FaceColor;
			float4 _OutlineColor;
			float _UnderlaySoftness;
			float _ScaleRatioC;
			float _UnderlayDilate;
			float _UnderlayOffsetX;
			float _TextureWidth;
			float _UnderlayOffsetY;
			float _TextureHeight;
			float4 _ClipRect;
			float _MaskSoftnessX;
			float _UIMaskSoftnessX;
			float _MaskSoftnessY;
			float _UIMaskSoftnessY;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 glstate_matrix_projection__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_input_1;
			static float3 vertex_input_2;
			static float4 vertex_input_3;
			static float4 vertex_output_0;
			static float4 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_output_4;
			static float4 vertex_output_5;
			static float2 vertex_output_6;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : TEXCOORD0; // in_TEXCOORD0
				float4 vertex_input_1 : POSITION0; // in_POSITION0
				float3 vertex_input_2 : NORMAL0; // in_NORMAL0
				float4 vertex_input_3 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float4 vertex_output_1 : COLOR1; // vs_COLOR1
				float4 vertex_output_2 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_3 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD3; // vs_TEXCOORD3
				float2 vertex_output_6 : TEXCOORD4; // vs_TEXCOORD4
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static bool vertex_unnamed_17;
			static float4 vertex_unnamed_31;
			static float3 vertex_unnamed_37;
			static float vertex_unnamed_46;
			static float4 vertex_unnamed_62;
			static float4 vertex_unnamed_75;
			static float4 vertex_unnamed_108;
			static float2 vertex_unnamed_137;
			static float2 vertex_unnamed_140;
			static float2 vertex_unnamed_149;
			static float vertex_unnamed_174;
			static float vertex_unnamed_196;
			static bool vertex_unnamed_211;
			static float4 vertex_unnamed_314;
			static float vertex_unnamed_448;
			static float vertex_unnamed_549;
			static bool vertex_unnamed_570;
			static int vertex_unnamed_581;
			static int vertex_unnamed_584;
			static float3 vertex_unnamed_655;
			static bool3 vertex_unnamed_728;
			static float vertex_unnamed_896;
			static float vertex_unnamed_935;
			static float4 vertex_unnamed_946;
			static float2 vertex_unnamed_972;
			static float2 vertex_unnamed_980;
			static float4 vertex_unnamed_998;

			void vert_main()
			{
				vertex_unnamed_9.x = 0.0f;
				vertex_unnamed_17 = vertex_unnamed_9.x >= vertex_input_0.w;
				vertex_unnamed_9.x = float(vertex_unnamed_17);
				vertex_unnamed_31 = vertex_input_1.zwxy;
				vertex_unnamed_37.x = vertex_unnamed_31.z + _VertexOffsetX;
				vertex_unnamed_46 = vertex_unnamed_31.w + _VertexOffsetY;
				vertex_unnamed_37.x = vertex_unnamed_37.x;
				vertex_unnamed_37.y = vertex_unnamed_46;
				vertex_unnamed_37.z = vertex_unnamed_31.x;
				vertex_unnamed_37 = vertex_unnamed_37;
				vertex_unnamed_62 = vertex_unnamed_37.xxxx * unity_ObjectToWorld__array[0];
				vertex_unnamed_75 = vertex_unnamed_37.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = vertex_unnamed_37.zzzz * unity_ObjectToWorld__array[2];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = unity_ObjectToWorld__array[3] * 1.0f.xxxx;
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = vertex_unnamed_62.xxxx * unity_MatrixVP__array[0];
				vertex_unnamed_108 = vertex_unnamed_62.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_108 = vertex_unnamed_62.zzzz * unity_MatrixVP__array[2];
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_62 = vertex_unnamed_62.wwww * unity_MatrixVP__array[3];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_62 = vertex_unnamed_62;
				vertex_unnamed_62 = vertex_unnamed_62;
				vertex_unnamed_137 = vertex_unnamed_62.ww;
				vertex_unnamed_140 = _ScreenParams.xx * glstate_matrix_projection__array[0].xy;
				vertex_unnamed_149 = _ScreenParams.yy * glstate_matrix_projection__array[1].xy;
				vertex_unnamed_140 += vertex_unnamed_149;
				vertex_unnamed_149 = -vertex_unnamed_140;
				vertex_unnamed_140 = max(vertex_unnamed_140, vertex_unnamed_149);
				vertex_unnamed_140 *= float2(_ScaleX, _ScaleY);
				vertex_unnamed_137 /= vertex_unnamed_140;
				vertex_unnamed_174 = dot(vertex_unnamed_137, vertex_unnamed_137);
				vertex_unnamed_174 = rsqrt(vertex_unnamed_174);
				vertex_unnamed_140.x = -vertex_input_0.w;
				vertex_unnamed_140.x = max(vertex_unnamed_140.x, vertex_input_0.w);
				vertex_unnamed_140.x *= _GradientScale;
				vertex_unnamed_196 = 1.0f;
				vertex_unnamed_196 += _Sharpness;
				vertex_unnamed_140.x = vertex_unnamed_196 * vertex_unnamed_140.x;
				vertex_unnamed_174 *= vertex_unnamed_140.x;
				vertex_unnamed_140.x = 0.0f;
				vertex_unnamed_211 = vertex_unnamed_140.x == glstate_matrix_projection__array[3].w;
				if (vertex_unnamed_211)
				{
					vertex_unnamed_140.x = -vertex_unnamed_174;
					vertex_unnamed_140.x = max(vertex_unnamed_174, vertex_unnamed_140.x);
					vertex_unnamed_196 = 1.0f;
					vertex_unnamed_149.x = -_PerspectiveFilter;
					vertex_unnamed_196 += vertex_unnamed_149.x;
					vertex_unnamed_140.x = vertex_unnamed_196 * vertex_unnamed_140.x;
					vertex_unnamed_75.x = vertex_input_2.x;
					vertex_unnamed_75.y = vertex_input_2.y;
					vertex_unnamed_75.z = vertex_input_2.z;
					vertex_unnamed_108.x = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[0].xyz);
					vertex_unnamed_108.y = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[1].xyz);
					vertex_unnamed_108.z = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[2].xyz);
					vertex_unnamed_196 = dot(vertex_unnamed_108.xyz, vertex_unnamed_108.xyz);
					vertex_unnamed_196 = rsqrt(vertex_unnamed_196);
					float3 vertex_unnamed_283 = vertex_unnamed_196.xxx * vertex_unnamed_108.xyz;
					vertex_unnamed_75.x = vertex_unnamed_283.x;
					vertex_unnamed_75.y = vertex_unnamed_283.y;
					vertex_unnamed_75.z = vertex_unnamed_283.z;
					vertex_unnamed_37.x = vertex_unnamed_37.x;
					vertex_unnamed_37.y = vertex_unnamed_37.y;
					float4 vertex_unnamed_296 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_296.xy.x;
					vertex_unnamed_31.y = vertex_unnamed_296.xy.y;
					float3 vertex_unnamed_307 = vertex_unnamed_37.xxx * unity_ObjectToWorld__array[0].xyz;
					vertex_unnamed_108.x = vertex_unnamed_307.x;
					vertex_unnamed_108.y = vertex_unnamed_307.y;
					vertex_unnamed_108.z = vertex_unnamed_307.z;
					float3 vertex_unnamed_320 = vertex_unnamed_37.yyy * unity_ObjectToWorld__array[1].xyz;
					vertex_unnamed_314.x = vertex_unnamed_320.x;
					vertex_unnamed_314.y = vertex_unnamed_320.y;
					vertex_unnamed_314.z = vertex_unnamed_320.z;
					float4 vertex_unnamed_327 = vertex_unnamed_108;
					float3 vertex_unnamed_331 = vertex_unnamed_327.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_331.x;
					vertex_unnamed_108.y = vertex_unnamed_331.y;
					vertex_unnamed_108.z = vertex_unnamed_331.z;
					float3 vertex_unnamed_343 = vertex_unnamed_31.xxx * unity_ObjectToWorld__array[2].xyz;
					vertex_unnamed_314.x = vertex_unnamed_343.x;
					vertex_unnamed_314.y = vertex_unnamed_343.y;
					vertex_unnamed_314.z = vertex_unnamed_343.z;
					float4 vertex_unnamed_350 = vertex_unnamed_108;
					float3 vertex_unnamed_354 = vertex_unnamed_350.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_354.x;
					vertex_unnamed_108.y = vertex_unnamed_354.y;
					vertex_unnamed_108.z = vertex_unnamed_354.z;
					float4 vertex_unnamed_361 = vertex_unnamed_31;
					float3 vertex_unnamed_366 = vertex_unnamed_361.yyy * unity_ObjectToWorld__array[3].xyz;
					vertex_unnamed_31.x = vertex_unnamed_366.x;
					vertex_unnamed_31.y = vertex_unnamed_366.y;
					vertex_unnamed_31.w = vertex_unnamed_366.z;
					float4 vertex_unnamed_373 = vertex_unnamed_31;
					float3 vertex_unnamed_377 = vertex_unnamed_373.xyw + vertex_unnamed_108.xyz;
					vertex_unnamed_31.x = vertex_unnamed_377.x;
					vertex_unnamed_31.y = vertex_unnamed_377.y;
					vertex_unnamed_31.w = vertex_unnamed_377.z;
					float4 vertex_unnamed_384 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_384.xyw.x;
					vertex_unnamed_31.y = vertex_unnamed_384.xyw.y;
					vertex_unnamed_31.w = vertex_unnamed_384.xyw.z;
					float4 vertex_unnamed_392 = vertex_unnamed_31;
					float3 vertex_unnamed_394 = -vertex_unnamed_392.xyw;
					vertex_unnamed_31.x = vertex_unnamed_394.x;
					vertex_unnamed_31.y = vertex_unnamed_394.y;
					vertex_unnamed_31.w = vertex_unnamed_394.z;
					float4 vertex_unnamed_401 = vertex_unnamed_31;
					float3 vertex_unnamed_406 = vertex_unnamed_401.xyw + _WorldSpaceCameraPos;
					vertex_unnamed_31.x = vertex_unnamed_406.x;
					vertex_unnamed_31.y = vertex_unnamed_406.y;
					vertex_unnamed_31.w = vertex_unnamed_406.z;
					float4 vertex_unnamed_413 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_413.xyw.x;
					vertex_unnamed_31.y = vertex_unnamed_413.xyw.y;
					vertex_unnamed_31.w = vertex_unnamed_413.xyw.z;
					vertex_unnamed_149.x = dot(vertex_unnamed_31.xyw, vertex_unnamed_31.xyw);
					vertex_unnamed_149.x = rsqrt(vertex_unnamed_149.x);
					float4 vertex_unnamed_431 = vertex_unnamed_31;
					float3 vertex_unnamed_435 = vertex_unnamed_431.xyw * vertex_unnamed_149.xxx;
					vertex_unnamed_31.x = vertex_unnamed_435.x;
					vertex_unnamed_31.y = vertex_unnamed_435.y;
					vertex_unnamed_31.w = vertex_unnamed_435.z;
					vertex_unnamed_31.x = dot(vertex_unnamed_75.xyz, vertex_unnamed_31.xyw);
					vertex_unnamed_448 = -vertex_unnamed_31.x;
					vertex_unnamed_31.x = max(vertex_unnamed_448, vertex_unnamed_31.x);
					vertex_unnamed_448 = -vertex_unnamed_140.x;
					vertex_unnamed_448 = vertex_unnamed_174 + vertex_unnamed_448;
					vertex_unnamed_31.x = vertex_unnamed_448 * vertex_unnamed_31.x;
					vertex_unnamed_174 = vertex_unnamed_31.x + vertex_unnamed_140.x;
				}
				vertex_unnamed_31.x = -_WeightNormal;
				vertex_unnamed_31.x += _WeightBold;
				vertex_unnamed_9.x *= vertex_unnamed_31.x;
				vertex_unnamed_9.x += _WeightNormal;
				vertex_unnamed_9.x /= 4.0f;
				vertex_unnamed_9.x += _FaceDilate;
				vertex_unnamed_9.x *= _ScaleRatioA;
				vertex_unnamed_9.x *= 0.5f;
				vertex_unnamed_174 = vertex_unnamed_174;
				vertex_unnamed_31.x = 1.0f;
				vertex_unnamed_448 = _OutlineSoftness * _ScaleRatioA;
				vertex_unnamed_448 = vertex_unnamed_174 * vertex_unnamed_448;
				vertex_unnamed_31.x = vertex_unnamed_448 + vertex_unnamed_31.x;
				vertex_unnamed_31.x = vertex_unnamed_174 / vertex_unnamed_31.x;
				vertex_unnamed_149.x = -vertex_unnamed_9.x;
				vertex_unnamed_149.x += 0.5f;
				vertex_unnamed_149.x = vertex_unnamed_31.x * vertex_unnamed_149.x;
				vertex_unnamed_549 = -0.5f;
				vertex_unnamed_196 = vertex_unnamed_549 + vertex_unnamed_149.x;
				vertex_unnamed_149.x = _OutlineWidth * _ScaleRatioA;
				vertex_unnamed_149.x *= 0.5f;
				vertex_unnamed_149.x = vertex_unnamed_31.x * vertex_unnamed_149.x;
				int4 vertex_unnamed_576 = _UIVertexColorAlwaysGammaSpace.xxxx;
				vertex_unnamed_570 = any(bool4(int4(0, 0, 0, 0).x != vertex_unnamed_576.x, int4(0, 0, 0, 0).y != vertex_unnamed_576.y, int4(0, 0, 0, 0).z != vertex_unnamed_576.z, int4(0, 0, 0, 0).w != vertex_unnamed_576.w));
				vertex_unnamed_581 = 0;
				vertex_unnamed_581 = ~vertex_unnamed_581;
				vertex_unnamed_584 = vertex_unnamed_570 ? vertex_unnamed_581 : 0;
				if (vertex_unnamed_584 != 0)
				{
					vertex_unnamed_75.x = vertex_input_3.xyz.x;
					vertex_unnamed_75.y = vertex_input_3.xyz.y;
					vertex_unnamed_75.z = vertex_input_3.xyz.z;
					vertex_unnamed_108.x = 0.084971003234386444091796875f;
					vertex_unnamed_108.y = 0.084971003234386444091796875f;
					vertex_unnamed_108.z = 0.084971003234386444091796875f;
					float4 vertex_unnamed_607 = vertex_unnamed_108;
					float3 vertex_unnamed_609 = vertex_unnamed_75.xyz * vertex_unnamed_607.xyz;
					vertex_unnamed_108.x = vertex_unnamed_609.x;
					vertex_unnamed_108.y = vertex_unnamed_609.y;
					vertex_unnamed_108.z = vertex_unnamed_609.z;
					vertex_unnamed_314.x = 0.0001630290062166750431060791015625f;
					vertex_unnamed_314.y = 0.0001630290062166750431060791015625f;
					vertex_unnamed_314.z = 0.0001630290062166750431060791015625f;
					float4 vertex_unnamed_620 = vertex_unnamed_314;
					float3 vertex_unnamed_622 = -vertex_unnamed_620.xyz;
					vertex_unnamed_314.x = vertex_unnamed_622.x;
					vertex_unnamed_314.y = vertex_unnamed_622.y;
					vertex_unnamed_314.z = vertex_unnamed_622.z;
					float4 vertex_unnamed_629 = vertex_unnamed_108;
					float3 vertex_unnamed_633 = vertex_unnamed_629.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_633.x;
					vertex_unnamed_108.y = vertex_unnamed_633.y;
					vertex_unnamed_108.z = vertex_unnamed_633.z;
					vertex_unnamed_314.x = 0.26588499546051025390625f;
					vertex_unnamed_314.y = 0.26588499546051025390625f;
					vertex_unnamed_314.z = 0.26588499546051025390625f;
					float4 vertex_unnamed_646 = vertex_unnamed_314;
					float3 vertex_unnamed_648 = vertex_unnamed_75.xyz * vertex_unnamed_646.xyz;
					vertex_unnamed_314.x = vertex_unnamed_648.x;
					vertex_unnamed_314.y = vertex_unnamed_648.y;
					vertex_unnamed_314.z = vertex_unnamed_648.z;
					vertex_unnamed_655.x = 0.736584007740020751953125f;
					vertex_unnamed_655.y = 0.736584007740020751953125f;
					vertex_unnamed_655.z = 0.736584007740020751953125f;
					float4 vertex_unnamed_660 = vertex_unnamed_314;
					float3 vertex_unnamed_663 = vertex_unnamed_660.xyz + vertex_unnamed_655;
					vertex_unnamed_314.x = vertex_unnamed_663.x;
					vertex_unnamed_314.y = vertex_unnamed_663.y;
					vertex_unnamed_314.z = vertex_unnamed_663.z;
					float4 vertex_unnamed_672 = vertex_unnamed_314;
					float3 vertex_unnamed_674 = vertex_unnamed_75.xyz * vertex_unnamed_672.xyz;
					vertex_unnamed_314.x = vertex_unnamed_674.x;
					vertex_unnamed_314.y = vertex_unnamed_674.y;
					vertex_unnamed_314.z = vertex_unnamed_674.z;
					vertex_unnamed_655.x = 0.00980184040963649749755859375f;
					vertex_unnamed_655.y = 0.00980184040963649749755859375f;
					vertex_unnamed_655.z = 0.00980184040963649749755859375f;
					vertex_unnamed_655 = -vertex_unnamed_655;
					float4 vertex_unnamed_687 = vertex_unnamed_314;
					float3 vertex_unnamed_690 = vertex_unnamed_687.xyz + vertex_unnamed_655;
					vertex_unnamed_314.x = vertex_unnamed_690.x;
					vertex_unnamed_314.y = vertex_unnamed_690.y;
					vertex_unnamed_314.z = vertex_unnamed_690.z;
					float4 vertex_unnamed_699 = vertex_unnamed_314;
					float3 vertex_unnamed_701 = vertex_unnamed_75.xyz * vertex_unnamed_699.xyz;
					vertex_unnamed_314.x = vertex_unnamed_701.x;
					vertex_unnamed_314.y = vertex_unnamed_701.y;
					vertex_unnamed_314.z = vertex_unnamed_701.z;
					vertex_unnamed_655.x = 0.0031969700939953327178955078125f;
					vertex_unnamed_655.y = 0.0031969700939953327178955078125f;
					vertex_unnamed_655.z = 0.0031969700939953327178955078125f;
					float4 vertex_unnamed_712 = vertex_unnamed_314;
					float3 vertex_unnamed_715 = vertex_unnamed_712.xyz + vertex_unnamed_655;
					vertex_unnamed_314.x = vertex_unnamed_715.x;
					vertex_unnamed_314.y = vertex_unnamed_715.y;
					vertex_unnamed_314.z = vertex_unnamed_715.z;
					vertex_unnamed_655.x = 0.07254900038242340087890625f;
					vertex_unnamed_655.y = 0.07254900038242340087890625f;
					vertex_unnamed_655.z = 0.07254900038242340087890625f;
					vertex_unnamed_728 = bool4(vertex_unnamed_75.xyzx.x < vertex_unnamed_655.xyzx.x, vertex_unnamed_75.xyzx.y < vertex_unnamed_655.xyzx.y, vertex_unnamed_75.xyzx.z < vertex_unnamed_655.xyzx.z, vertex_unnamed_75.xyzx.w < vertex_unnamed_655.xyzx.w).xyz;
					float vertex_unnamed_738;
					if (vertex_unnamed_728.x)
					{
						vertex_unnamed_738 = vertex_unnamed_108.x;
					}
					else
					{
						vertex_unnamed_738 = vertex_unnamed_314.x;
					}
					vertex_unnamed_75.x = vertex_unnamed_738;
					float vertex_unnamed_750;
					if (vertex_unnamed_728.y)
					{
						vertex_unnamed_750 = vertex_unnamed_108.y;
					}
					else
					{
						vertex_unnamed_750 = vertex_unnamed_314.y;
					}
					vertex_unnamed_75.y = vertex_unnamed_750;
					float vertex_unnamed_762;
					if (vertex_unnamed_728.z)
					{
						vertex_unnamed_762 = vertex_unnamed_108.z;
					}
					else
					{
						vertex_unnamed_762 = vertex_unnamed_314.z;
					}
					vertex_unnamed_75.z = vertex_unnamed_762;
					float4 vertex_unnamed_772 = vertex_unnamed_75;
					vertex_unnamed_75.x = vertex_unnamed_772.xyz.x;
					vertex_unnamed_75.y = vertex_unnamed_772.xyz.y;
					vertex_unnamed_75.z = vertex_unnamed_772.xyz.z;
				}
				else
				{
					vertex_unnamed_75.x = vertex_input_3.xyz.x;
					vertex_unnamed_75.y = vertex_input_3.xyz.y;
					vertex_unnamed_75.z = vertex_input_3.xyz.z;
				}
				vertex_unnamed_75.w = 1.0f;
				vertex_unnamed_108 = vertex_unnamed_75 * _FaceColor;
				float4 vertex_unnamed_794 = vertex_unnamed_108;
				float4 vertex_unnamed_796 = vertex_unnamed_108;
				float3 vertex_unnamed_798 = vertex_unnamed_794.www * vertex_unnamed_796.xyz;
				vertex_unnamed_108.x = vertex_unnamed_798.x;
				vertex_unnamed_108.y = vertex_unnamed_798.y;
				vertex_unnamed_108.z = vertex_unnamed_798.z;
				vertex_unnamed_314 = _OutlineColor.wxyz;
				vertex_unnamed_75.w *= vertex_unnamed_314.x;
				float4 vertex_unnamed_814 = vertex_unnamed_75;
				float3 vertex_unnamed_818 = vertex_unnamed_814.www * vertex_unnamed_314.yzw;
				vertex_unnamed_75.x = vertex_unnamed_818.x;
				vertex_unnamed_75.y = vertex_unnamed_818.y;
				vertex_unnamed_75.z = vertex_unnamed_818.z;
				vertex_unnamed_549 = 2.0f;
				vertex_unnamed_549 *= vertex_unnamed_149.x;
				vertex_unnamed_549 = min(vertex_unnamed_549, 1.0f);
				vertex_unnamed_549 = sqrt(vertex_unnamed_549);
				vertex_unnamed_314 = -vertex_unnamed_108;
				vertex_unnamed_75 += vertex_unnamed_314;
				vertex_unnamed_75 = vertex_unnamed_549.xxxx * vertex_unnamed_75;
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_549 = 1.0f;
				vertex_unnamed_314.x = _UnderlaySoftness * _ScaleRatioC;
				vertex_unnamed_314.x = vertex_unnamed_174 * vertex_unnamed_314.x;
				vertex_unnamed_549 += vertex_unnamed_314.x;
				vertex_unnamed_314.x = vertex_unnamed_174 / vertex_unnamed_549;
				vertex_unnamed_9.x = -vertex_unnamed_9.x;
				vertex_unnamed_9.x += 0.5f;
				vertex_unnamed_9.x = vertex_unnamed_314.x * vertex_unnamed_9.x;
				vertex_unnamed_174 = -0.5f;
				vertex_unnamed_9.x = vertex_unnamed_174 + vertex_unnamed_9.x;
				vertex_unnamed_174 = _UnderlayDilate * _ScaleRatioC;
				vertex_unnamed_174 *= 0.5f;
				vertex_unnamed_174 = vertex_unnamed_314.x * vertex_unnamed_174;
				vertex_unnamed_174 = -vertex_unnamed_174;
				vertex_unnamed_896 = vertex_unnamed_174 + vertex_unnamed_9.x;
				vertex_unnamed_9.x = _UnderlayOffsetX * _ScaleRatioC;
				vertex_unnamed_9.x = -vertex_unnamed_9.x;
				vertex_unnamed_9.x *= _GradientScale;
				vertex_unnamed_655.x = vertex_unnamed_9.x / _TextureWidth;
				vertex_unnamed_9.x = _UnderlayOffsetY * _ScaleRatioC;
				vertex_unnamed_9.x = -vertex_unnamed_9.x;
				vertex_unnamed_9.x *= _GradientScale;
				vertex_unnamed_935 = vertex_unnamed_9.x / _TextureHeight;
				vertex_unnamed_655.x = vertex_unnamed_655.x;
				vertex_unnamed_655.y = vertex_unnamed_935;
				vertex_unnamed_946 = max(_ClipRect, (-20000000000.0f).xxxx);
				vertex_unnamed_946 = min(vertex_unnamed_946, 20000000000.0f.xxxx);
				float2 vertex_unnamed_958 = -vertex_unnamed_946.xy;
				vertex_unnamed_9.x = vertex_unnamed_958.x;
				vertex_unnamed_9.w = vertex_unnamed_958.y;
				float4 vertex_unnamed_963 = vertex_unnamed_9;
				float2 vertex_unnamed_967 = vertex_unnamed_963.xw + vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_967.x;
				vertex_unnamed_9.w = vertex_unnamed_967.y;
				vertex_unnamed_972 = -vertex_unnamed_946.xy;
				vertex_unnamed_972 += vertex_unnamed_946.zw;
				vertex_unnamed_980 = vertex_unnamed_9.xw / vertex_unnamed_972;
				vertex_unnamed_62 = vertex_unnamed_62;
				float4 vertex_unnamed_986 = vertex_unnamed_108;
				vertex_unnamed_108.x = vertex_unnamed_986.xyz.x;
				vertex_unnamed_108.y = vertex_unnamed_986.xyz.y;
				vertex_unnamed_108.z = vertex_unnamed_986.xyz.z;
				vertex_unnamed_108.w = vertex_unnamed_108.w;
				vertex_unnamed_75 = vertex_unnamed_75;
				vertex_unnamed_998.x = vertex_input_0.xy.x;
				vertex_unnamed_998.y = vertex_input_0.xy.y;
				vertex_unnamed_998.z = vertex_unnamed_980.x;
				vertex_unnamed_998.w = vertex_unnamed_980.y;
				vertex_unnamed_9.x = -vertex_unnamed_149.x;
				vertex_unnamed_31.y = vertex_unnamed_9.x + vertex_unnamed_196;
				vertex_unnamed_31.z = vertex_unnamed_196 + vertex_unnamed_149.x;
				vertex_unnamed_31.x = vertex_unnamed_31.x;
				vertex_unnamed_31.w = vertex_unnamed_196;
				vertex_unnamed_149.x = max(_MaskSoftnessX, _UIMaskSoftnessX);
				vertex_unnamed_149.y = max(_MaskSoftnessY, _UIMaskSoftnessY);
				vertex_unnamed_9.x = 2.0f;
				vertex_unnamed_9.w = 2.0f;
				float4 vertex_unnamed_1046 = vertex_unnamed_9;
				float2 vertex_unnamed_1050 = vertex_unnamed_1046.xw * vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_1050.x;
				vertex_unnamed_9.w = vertex_unnamed_1050.y;
				float2 vertex_unnamed_1057 = -vertex_unnamed_946.xy;
				vertex_unnamed_37.x = vertex_unnamed_1057.x;
				vertex_unnamed_37.y = vertex_unnamed_1057.y;
				float4 vertex_unnamed_1062 = vertex_unnamed_9;
				float2 vertex_unnamed_1066 = vertex_unnamed_1062.xw + vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_1066.x;
				vertex_unnamed_9.w = vertex_unnamed_1066.y;
				float2 vertex_unnamed_1073 = -vertex_unnamed_946.zw;
				vertex_unnamed_37.x = vertex_unnamed_1073.x;
				vertex_unnamed_37.y = vertex_unnamed_1073.y;
				float2 vertex_unnamed_1082 = vertex_unnamed_9.xw + vertex_unnamed_37.xy;
				vertex_unnamed_946.x = vertex_unnamed_1082.x;
				vertex_unnamed_946.y = vertex_unnamed_1082.y;
				vertex_unnamed_9.x = 0.25f;
				vertex_unnamed_9.w = 0.25f;
				float4 vertex_unnamed_1091 = vertex_unnamed_9;
				float2 vertex_unnamed_1093 = vertex_unnamed_149 * vertex_unnamed_1091.xw;
				vertex_unnamed_9.x = vertex_unnamed_1093.x;
				vertex_unnamed_9.w = vertex_unnamed_1093.y;
				float4 vertex_unnamed_1099 = vertex_unnamed_9;
				float2 vertex_unnamed_1101 = vertex_unnamed_137 + vertex_unnamed_1099.xw;
				vertex_unnamed_9.x = vertex_unnamed_1101.x;
				vertex_unnamed_9.y = vertex_unnamed_1101.y;
				float2 vertex_unnamed_1109 = 0.25f.xx / vertex_unnamed_9.xy;
				vertex_unnamed_946.z = vertex_unnamed_1109.x;
				vertex_unnamed_946.w = vertex_unnamed_1109.y;
				float2 vertex_unnamed_1118 = vertex_unnamed_655.xy + vertex_input_0.xy;
				vertex_unnamed_9.x = vertex_unnamed_1118.x;
				vertex_unnamed_9.y = vertex_unnamed_1118.y;
				vertex_unnamed_9.z = vertex_input_3.w;
				vertex_unnamed_9.w = 0.0f;
				vertex_unnamed_314.x = vertex_unnamed_314.x;
				vertex_unnamed_314.y = vertex_unnamed_896;
				gl_Position = vertex_unnamed_62;
				vertex_output_0 = vertex_unnamed_108;
				vertex_output_1 = vertex_unnamed_75;
				vertex_output_2 = vertex_unnamed_998;
				vertex_output_3 = vertex_unnamed_31;
				vertex_output_4 = vertex_unnamed_946;
				vertex_output_5 = vertex_unnamed_9;
				vertex_output_6 = vertex_unnamed_314.xy;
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

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vertex_input_2 = stage_input.vertex_input_2;
				vertex_input_3 = stage_input.vertex_input_3;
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
				return stage_output;
			}


			float4 _UnderlayColor;
			float4 _ClipRect;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float4 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_input_2;
			static float4 fragment_input_3;
			static float2 fragment_input_4;
			static float4 fragment_input_5;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_2 : COLOR0; // vs_COLOR0
				float4 fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
				float2 fragment_input_4 : TEXCOORD4; // vs_TEXCOORD4
				float4 fragment_input_5 : TEXCOORD2; // vs_TEXCOORD2
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float fragment_unnamed_36;
			static float4 fragment_unnamed_60;
			static float4 fragment_unnamed_77;
			static float fragment_unnamed_98;
			static float fragment_unnamed_119;
			static float2 fragment_unnamed_152;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0.xy);
				fragment_unnamed_9.x = fragment_input_1.x;
				fragment_unnamed_9.x *= fragment_unnamed_9.w;
				fragment_unnamed_36 = -fragment_input_1.w;
				fragment_unnamed_9.x = fragment_unnamed_36 + fragment_unnamed_9.x;
				fragment_unnamed_9.x = max(fragment_unnamed_9.x, 0.0f);
				fragment_unnamed_9.x = min(fragment_unnamed_9.x, 1.0f);
				fragment_unnamed_9 = fragment_unnamed_9.xxxx * fragment_input_2;
				fragment_unnamed_60 = _MainTex.Sample(sampler_MainTex, fragment_input_3.xy);
				fragment_unnamed_60.x = fragment_input_4.x;
				fragment_unnamed_60.x *= fragment_unnamed_60.w;
				float3 fragment_unnamed_85 = _UnderlayColor.www * _UnderlayColor.xyz;
				fragment_unnamed_77.x = fragment_unnamed_85.x;
				fragment_unnamed_77.y = fragment_unnamed_85.y;
				fragment_unnamed_77.z = fragment_unnamed_85.z;
				fragment_unnamed_77.w = _UnderlayColor.w;
				fragment_unnamed_98 = -fragment_input_4.y;
				fragment_unnamed_60.x = fragment_unnamed_98 + fragment_unnamed_60.x;
				fragment_unnamed_60.x = max(fragment_unnamed_60.x, 0.0f);
				fragment_unnamed_60 = min(fragment_unnamed_60.xxxx, 1.0f.xxxx);
				fragment_unnamed_60 *= fragment_unnamed_77;
				fragment_unnamed_77.x = 1.0f;
				fragment_unnamed_119 = -fragment_unnamed_9.w;
				fragment_unnamed_77 = fragment_unnamed_119.xxxx + fragment_unnamed_77.xxxx;
				fragment_unnamed_60 *= fragment_unnamed_77;
				fragment_unnamed_9 = fragment_unnamed_60 + fragment_unnamed_9;
				float2 fragment_unnamed_137 = -_ClipRect.xy;
				fragment_unnamed_60.x = fragment_unnamed_137.x;
				fragment_unnamed_60.y = fragment_unnamed_137.y;
				float4 fragment_unnamed_142 = fragment_unnamed_60;
				float2 fragment_unnamed_146 = fragment_unnamed_142.xy + _ClipRect.zw;
				fragment_unnamed_60.x = fragment_unnamed_146.x;
				fragment_unnamed_60.y = fragment_unnamed_146.y;
				fragment_unnamed_152 = -fragment_input_5.xy;
				fragment_unnamed_152 = max(fragment_unnamed_152, fragment_input_5.xy);
				fragment_unnamed_152 = -fragment_unnamed_152;
				float4 fragment_unnamed_164 = fragment_unnamed_60;
				float2 fragment_unnamed_166 = fragment_unnamed_152 + fragment_unnamed_164.xy;
				fragment_unnamed_60.x = fragment_unnamed_166.x;
				fragment_unnamed_60.y = fragment_unnamed_166.y;
				fragment_unnamed_152 = fragment_input_5.zw;
				float4 fragment_unnamed_174 = fragment_unnamed_60;
				float2 fragment_unnamed_176 = fragment_unnamed_152 * fragment_unnamed_174.xy;
				fragment_unnamed_60.x = fragment_unnamed_176.x;
				fragment_unnamed_60.y = fragment_unnamed_176.y;
				float4 fragment_unnamed_181 = fragment_unnamed_60;
				float2 fragment_unnamed_184 = max(fragment_unnamed_181.xy, 0.0f.xx);
				fragment_unnamed_60.x = fragment_unnamed_184.x;
				fragment_unnamed_60.y = fragment_unnamed_184.y;
				float4 fragment_unnamed_189 = fragment_unnamed_60;
				float2 fragment_unnamed_192 = min(fragment_unnamed_189.xy, 1.0f.xx);
				fragment_unnamed_60.x = fragment_unnamed_192.x;
				fragment_unnamed_60.y = fragment_unnamed_192.y;
				fragment_unnamed_60.x = fragment_unnamed_60.y * fragment_unnamed_60.x;
				fragment_unnamed_9 *= fragment_unnamed_60.xxxx;
				fragment_unnamed_9 *= fragment_input_3.zzzz;
				fragment_output_0 = fragment_unnamed_9;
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

			#endif // defined(UNDERLAY_ON) && defined(UNITY_UI_CLIP_RECT) && !defined(OUTLINE_ON) && !defined(UNITY_UI_ALPHACLIP)


			#if defined(OUTLINE_ON) && defined(UNDERLAY_ON) && defined(UNITY_UI_CLIP_RECT) && !defined(UNITY_UI_ALPHACLIP)

			float _VertexOffsetX;
			float _VertexOffsetY;
			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 _ScreenParams;
			float4x4 glstate_matrix_projection; // hlslcc_mtx4x4glstate_matrix_projection
			float _ScaleX;
			float _ScaleY;
			float _GradientScale;
			float _Sharpness;
			float _PerspectiveFilter;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float3 _WorldSpaceCameraPos;
			float _WeightNormal;
			float _WeightBold;
			float _FaceDilate;
			float _ScaleRatioA;
			float _OutlineSoftness;
			float _OutlineWidth;
			int _UIVertexColorAlwaysGammaSpace;
			float4 _FaceColor;
			float4 _OutlineColor;
			float _UnderlaySoftness;
			float _ScaleRatioC;
			float _UnderlayDilate;
			float _UnderlayOffsetX;
			float _TextureWidth;
			float _UnderlayOffsetY;
			float _TextureHeight;
			float4 _ClipRect;
			float _MaskSoftnessX;
			float _UIMaskSoftnessX;
			float _MaskSoftnessY;
			float _UIMaskSoftnessY;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 glstate_matrix_projection__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_input_1;
			static float3 vertex_input_2;
			static float4 vertex_input_3;
			static float4 vertex_output_0;
			static float4 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_output_4;
			static float4 vertex_output_5;
			static float2 vertex_output_6;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : TEXCOORD0; // in_TEXCOORD0
				float4 vertex_input_1 : POSITION0; // in_POSITION0
				float3 vertex_input_2 : NORMAL0; // in_NORMAL0
				float4 vertex_input_3 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float4 vertex_output_1 : COLOR1; // vs_COLOR1
				float4 vertex_output_2 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_3 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD3; // vs_TEXCOORD3
				float2 vertex_output_6 : TEXCOORD4; // vs_TEXCOORD4
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static bool vertex_unnamed_17;
			static float4 vertex_unnamed_31;
			static float3 vertex_unnamed_37;
			static float vertex_unnamed_46;
			static float4 vertex_unnamed_62;
			static float4 vertex_unnamed_75;
			static float4 vertex_unnamed_108;
			static float2 vertex_unnamed_137;
			static float2 vertex_unnamed_140;
			static float2 vertex_unnamed_149;
			static float vertex_unnamed_174;
			static float vertex_unnamed_196;
			static bool vertex_unnamed_211;
			static float4 vertex_unnamed_314;
			static float vertex_unnamed_448;
			static float vertex_unnamed_549;
			static bool vertex_unnamed_570;
			static int vertex_unnamed_581;
			static int vertex_unnamed_584;
			static float3 vertex_unnamed_655;
			static bool3 vertex_unnamed_728;
			static float vertex_unnamed_896;
			static float vertex_unnamed_935;
			static float4 vertex_unnamed_946;
			static float2 vertex_unnamed_972;
			static float2 vertex_unnamed_980;
			static float4 vertex_unnamed_998;

			void vert_main()
			{
				vertex_unnamed_9.x = 0.0f;
				vertex_unnamed_17 = vertex_unnamed_9.x >= vertex_input_0.w;
				vertex_unnamed_9.x = float(vertex_unnamed_17);
				vertex_unnamed_31 = vertex_input_1.zwxy;
				vertex_unnamed_37.x = vertex_unnamed_31.z + _VertexOffsetX;
				vertex_unnamed_46 = vertex_unnamed_31.w + _VertexOffsetY;
				vertex_unnamed_37.x = vertex_unnamed_37.x;
				vertex_unnamed_37.y = vertex_unnamed_46;
				vertex_unnamed_37.z = vertex_unnamed_31.x;
				vertex_unnamed_37 = vertex_unnamed_37;
				vertex_unnamed_62 = vertex_unnamed_37.xxxx * unity_ObjectToWorld__array[0];
				vertex_unnamed_75 = vertex_unnamed_37.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = vertex_unnamed_37.zzzz * unity_ObjectToWorld__array[2];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = unity_ObjectToWorld__array[3] * 1.0f.xxxx;
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = vertex_unnamed_62.xxxx * unity_MatrixVP__array[0];
				vertex_unnamed_108 = vertex_unnamed_62.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_108 = vertex_unnamed_62.zzzz * unity_MatrixVP__array[2];
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_62 = vertex_unnamed_62.wwww * unity_MatrixVP__array[3];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_62 = vertex_unnamed_62;
				vertex_unnamed_62 = vertex_unnamed_62;
				vertex_unnamed_137 = vertex_unnamed_62.ww;
				vertex_unnamed_140 = _ScreenParams.xx * glstate_matrix_projection__array[0].xy;
				vertex_unnamed_149 = _ScreenParams.yy * glstate_matrix_projection__array[1].xy;
				vertex_unnamed_140 += vertex_unnamed_149;
				vertex_unnamed_149 = -vertex_unnamed_140;
				vertex_unnamed_140 = max(vertex_unnamed_140, vertex_unnamed_149);
				vertex_unnamed_140 *= float2(_ScaleX, _ScaleY);
				vertex_unnamed_137 /= vertex_unnamed_140;
				vertex_unnamed_174 = dot(vertex_unnamed_137, vertex_unnamed_137);
				vertex_unnamed_174 = rsqrt(vertex_unnamed_174);
				vertex_unnamed_140.x = -vertex_input_0.w;
				vertex_unnamed_140.x = max(vertex_unnamed_140.x, vertex_input_0.w);
				vertex_unnamed_140.x *= _GradientScale;
				vertex_unnamed_196 = 1.0f;
				vertex_unnamed_196 += _Sharpness;
				vertex_unnamed_140.x = vertex_unnamed_196 * vertex_unnamed_140.x;
				vertex_unnamed_174 *= vertex_unnamed_140.x;
				vertex_unnamed_140.x = 0.0f;
				vertex_unnamed_211 = vertex_unnamed_140.x == glstate_matrix_projection__array[3].w;
				if (vertex_unnamed_211)
				{
					vertex_unnamed_140.x = -vertex_unnamed_174;
					vertex_unnamed_140.x = max(vertex_unnamed_174, vertex_unnamed_140.x);
					vertex_unnamed_196 = 1.0f;
					vertex_unnamed_149.x = -_PerspectiveFilter;
					vertex_unnamed_196 += vertex_unnamed_149.x;
					vertex_unnamed_140.x = vertex_unnamed_196 * vertex_unnamed_140.x;
					vertex_unnamed_75.x = vertex_input_2.x;
					vertex_unnamed_75.y = vertex_input_2.y;
					vertex_unnamed_75.z = vertex_input_2.z;
					vertex_unnamed_108.x = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[0].xyz);
					vertex_unnamed_108.y = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[1].xyz);
					vertex_unnamed_108.z = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[2].xyz);
					vertex_unnamed_196 = dot(vertex_unnamed_108.xyz, vertex_unnamed_108.xyz);
					vertex_unnamed_196 = rsqrt(vertex_unnamed_196);
					float3 vertex_unnamed_283 = vertex_unnamed_196.xxx * vertex_unnamed_108.xyz;
					vertex_unnamed_75.x = vertex_unnamed_283.x;
					vertex_unnamed_75.y = vertex_unnamed_283.y;
					vertex_unnamed_75.z = vertex_unnamed_283.z;
					vertex_unnamed_37.x = vertex_unnamed_37.x;
					vertex_unnamed_37.y = vertex_unnamed_37.y;
					float4 vertex_unnamed_296 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_296.xy.x;
					vertex_unnamed_31.y = vertex_unnamed_296.xy.y;
					float3 vertex_unnamed_307 = vertex_unnamed_37.xxx * unity_ObjectToWorld__array[0].xyz;
					vertex_unnamed_108.x = vertex_unnamed_307.x;
					vertex_unnamed_108.y = vertex_unnamed_307.y;
					vertex_unnamed_108.z = vertex_unnamed_307.z;
					float3 vertex_unnamed_320 = vertex_unnamed_37.yyy * unity_ObjectToWorld__array[1].xyz;
					vertex_unnamed_314.x = vertex_unnamed_320.x;
					vertex_unnamed_314.y = vertex_unnamed_320.y;
					vertex_unnamed_314.z = vertex_unnamed_320.z;
					float4 vertex_unnamed_327 = vertex_unnamed_108;
					float3 vertex_unnamed_331 = vertex_unnamed_327.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_331.x;
					vertex_unnamed_108.y = vertex_unnamed_331.y;
					vertex_unnamed_108.z = vertex_unnamed_331.z;
					float3 vertex_unnamed_343 = vertex_unnamed_31.xxx * unity_ObjectToWorld__array[2].xyz;
					vertex_unnamed_314.x = vertex_unnamed_343.x;
					vertex_unnamed_314.y = vertex_unnamed_343.y;
					vertex_unnamed_314.z = vertex_unnamed_343.z;
					float4 vertex_unnamed_350 = vertex_unnamed_108;
					float3 vertex_unnamed_354 = vertex_unnamed_350.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_354.x;
					vertex_unnamed_108.y = vertex_unnamed_354.y;
					vertex_unnamed_108.z = vertex_unnamed_354.z;
					float4 vertex_unnamed_361 = vertex_unnamed_31;
					float3 vertex_unnamed_366 = vertex_unnamed_361.yyy * unity_ObjectToWorld__array[3].xyz;
					vertex_unnamed_31.x = vertex_unnamed_366.x;
					vertex_unnamed_31.y = vertex_unnamed_366.y;
					vertex_unnamed_31.w = vertex_unnamed_366.z;
					float4 vertex_unnamed_373 = vertex_unnamed_31;
					float3 vertex_unnamed_377 = vertex_unnamed_373.xyw + vertex_unnamed_108.xyz;
					vertex_unnamed_31.x = vertex_unnamed_377.x;
					vertex_unnamed_31.y = vertex_unnamed_377.y;
					vertex_unnamed_31.w = vertex_unnamed_377.z;
					float4 vertex_unnamed_384 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_384.xyw.x;
					vertex_unnamed_31.y = vertex_unnamed_384.xyw.y;
					vertex_unnamed_31.w = vertex_unnamed_384.xyw.z;
					float4 vertex_unnamed_392 = vertex_unnamed_31;
					float3 vertex_unnamed_394 = -vertex_unnamed_392.xyw;
					vertex_unnamed_31.x = vertex_unnamed_394.x;
					vertex_unnamed_31.y = vertex_unnamed_394.y;
					vertex_unnamed_31.w = vertex_unnamed_394.z;
					float4 vertex_unnamed_401 = vertex_unnamed_31;
					float3 vertex_unnamed_406 = vertex_unnamed_401.xyw + _WorldSpaceCameraPos;
					vertex_unnamed_31.x = vertex_unnamed_406.x;
					vertex_unnamed_31.y = vertex_unnamed_406.y;
					vertex_unnamed_31.w = vertex_unnamed_406.z;
					float4 vertex_unnamed_413 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_413.xyw.x;
					vertex_unnamed_31.y = vertex_unnamed_413.xyw.y;
					vertex_unnamed_31.w = vertex_unnamed_413.xyw.z;
					vertex_unnamed_149.x = dot(vertex_unnamed_31.xyw, vertex_unnamed_31.xyw);
					vertex_unnamed_149.x = rsqrt(vertex_unnamed_149.x);
					float4 vertex_unnamed_431 = vertex_unnamed_31;
					float3 vertex_unnamed_435 = vertex_unnamed_431.xyw * vertex_unnamed_149.xxx;
					vertex_unnamed_31.x = vertex_unnamed_435.x;
					vertex_unnamed_31.y = vertex_unnamed_435.y;
					vertex_unnamed_31.w = vertex_unnamed_435.z;
					vertex_unnamed_31.x = dot(vertex_unnamed_75.xyz, vertex_unnamed_31.xyw);
					vertex_unnamed_448 = -vertex_unnamed_31.x;
					vertex_unnamed_31.x = max(vertex_unnamed_448, vertex_unnamed_31.x);
					vertex_unnamed_448 = -vertex_unnamed_140.x;
					vertex_unnamed_448 = vertex_unnamed_174 + vertex_unnamed_448;
					vertex_unnamed_31.x = vertex_unnamed_448 * vertex_unnamed_31.x;
					vertex_unnamed_174 = vertex_unnamed_31.x + vertex_unnamed_140.x;
				}
				vertex_unnamed_31.x = -_WeightNormal;
				vertex_unnamed_31.x += _WeightBold;
				vertex_unnamed_9.x *= vertex_unnamed_31.x;
				vertex_unnamed_9.x += _WeightNormal;
				vertex_unnamed_9.x /= 4.0f;
				vertex_unnamed_9.x += _FaceDilate;
				vertex_unnamed_9.x *= _ScaleRatioA;
				vertex_unnamed_9.x *= 0.5f;
				vertex_unnamed_174 = vertex_unnamed_174;
				vertex_unnamed_31.x = 1.0f;
				vertex_unnamed_448 = _OutlineSoftness * _ScaleRatioA;
				vertex_unnamed_448 = vertex_unnamed_174 * vertex_unnamed_448;
				vertex_unnamed_31.x = vertex_unnamed_448 + vertex_unnamed_31.x;
				vertex_unnamed_31.x = vertex_unnamed_174 / vertex_unnamed_31.x;
				vertex_unnamed_149.x = -vertex_unnamed_9.x;
				vertex_unnamed_149.x += 0.5f;
				vertex_unnamed_149.x = vertex_unnamed_31.x * vertex_unnamed_149.x;
				vertex_unnamed_549 = -0.5f;
				vertex_unnamed_196 = vertex_unnamed_549 + vertex_unnamed_149.x;
				vertex_unnamed_149.x = _OutlineWidth * _ScaleRatioA;
				vertex_unnamed_149.x *= 0.5f;
				vertex_unnamed_149.x = vertex_unnamed_31.x * vertex_unnamed_149.x;
				int4 vertex_unnamed_576 = _UIVertexColorAlwaysGammaSpace.xxxx;
				vertex_unnamed_570 = any(bool4(int4(0, 0, 0, 0).x != vertex_unnamed_576.x, int4(0, 0, 0, 0).y != vertex_unnamed_576.y, int4(0, 0, 0, 0).z != vertex_unnamed_576.z, int4(0, 0, 0, 0).w != vertex_unnamed_576.w));
				vertex_unnamed_581 = 0;
				vertex_unnamed_581 = ~vertex_unnamed_581;
				vertex_unnamed_584 = vertex_unnamed_570 ? vertex_unnamed_581 : 0;
				if (vertex_unnamed_584 != 0)
				{
					vertex_unnamed_75.x = vertex_input_3.xyz.x;
					vertex_unnamed_75.y = vertex_input_3.xyz.y;
					vertex_unnamed_75.z = vertex_input_3.xyz.z;
					vertex_unnamed_108.x = 0.084971003234386444091796875f;
					vertex_unnamed_108.y = 0.084971003234386444091796875f;
					vertex_unnamed_108.z = 0.084971003234386444091796875f;
					float4 vertex_unnamed_607 = vertex_unnamed_108;
					float3 vertex_unnamed_609 = vertex_unnamed_75.xyz * vertex_unnamed_607.xyz;
					vertex_unnamed_108.x = vertex_unnamed_609.x;
					vertex_unnamed_108.y = vertex_unnamed_609.y;
					vertex_unnamed_108.z = vertex_unnamed_609.z;
					vertex_unnamed_314.x = 0.0001630290062166750431060791015625f;
					vertex_unnamed_314.y = 0.0001630290062166750431060791015625f;
					vertex_unnamed_314.z = 0.0001630290062166750431060791015625f;
					float4 vertex_unnamed_620 = vertex_unnamed_314;
					float3 vertex_unnamed_622 = -vertex_unnamed_620.xyz;
					vertex_unnamed_314.x = vertex_unnamed_622.x;
					vertex_unnamed_314.y = vertex_unnamed_622.y;
					vertex_unnamed_314.z = vertex_unnamed_622.z;
					float4 vertex_unnamed_629 = vertex_unnamed_108;
					float3 vertex_unnamed_633 = vertex_unnamed_629.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_633.x;
					vertex_unnamed_108.y = vertex_unnamed_633.y;
					vertex_unnamed_108.z = vertex_unnamed_633.z;
					vertex_unnamed_314.x = 0.26588499546051025390625f;
					vertex_unnamed_314.y = 0.26588499546051025390625f;
					vertex_unnamed_314.z = 0.26588499546051025390625f;
					float4 vertex_unnamed_646 = vertex_unnamed_314;
					float3 vertex_unnamed_648 = vertex_unnamed_75.xyz * vertex_unnamed_646.xyz;
					vertex_unnamed_314.x = vertex_unnamed_648.x;
					vertex_unnamed_314.y = vertex_unnamed_648.y;
					vertex_unnamed_314.z = vertex_unnamed_648.z;
					vertex_unnamed_655.x = 0.736584007740020751953125f;
					vertex_unnamed_655.y = 0.736584007740020751953125f;
					vertex_unnamed_655.z = 0.736584007740020751953125f;
					float4 vertex_unnamed_660 = vertex_unnamed_314;
					float3 vertex_unnamed_663 = vertex_unnamed_660.xyz + vertex_unnamed_655;
					vertex_unnamed_314.x = vertex_unnamed_663.x;
					vertex_unnamed_314.y = vertex_unnamed_663.y;
					vertex_unnamed_314.z = vertex_unnamed_663.z;
					float4 vertex_unnamed_672 = vertex_unnamed_314;
					float3 vertex_unnamed_674 = vertex_unnamed_75.xyz * vertex_unnamed_672.xyz;
					vertex_unnamed_314.x = vertex_unnamed_674.x;
					vertex_unnamed_314.y = vertex_unnamed_674.y;
					vertex_unnamed_314.z = vertex_unnamed_674.z;
					vertex_unnamed_655.x = 0.00980184040963649749755859375f;
					vertex_unnamed_655.y = 0.00980184040963649749755859375f;
					vertex_unnamed_655.z = 0.00980184040963649749755859375f;
					vertex_unnamed_655 = -vertex_unnamed_655;
					float4 vertex_unnamed_687 = vertex_unnamed_314;
					float3 vertex_unnamed_690 = vertex_unnamed_687.xyz + vertex_unnamed_655;
					vertex_unnamed_314.x = vertex_unnamed_690.x;
					vertex_unnamed_314.y = vertex_unnamed_690.y;
					vertex_unnamed_314.z = vertex_unnamed_690.z;
					float4 vertex_unnamed_699 = vertex_unnamed_314;
					float3 vertex_unnamed_701 = vertex_unnamed_75.xyz * vertex_unnamed_699.xyz;
					vertex_unnamed_314.x = vertex_unnamed_701.x;
					vertex_unnamed_314.y = vertex_unnamed_701.y;
					vertex_unnamed_314.z = vertex_unnamed_701.z;
					vertex_unnamed_655.x = 0.0031969700939953327178955078125f;
					vertex_unnamed_655.y = 0.0031969700939953327178955078125f;
					vertex_unnamed_655.z = 0.0031969700939953327178955078125f;
					float4 vertex_unnamed_712 = vertex_unnamed_314;
					float3 vertex_unnamed_715 = vertex_unnamed_712.xyz + vertex_unnamed_655;
					vertex_unnamed_314.x = vertex_unnamed_715.x;
					vertex_unnamed_314.y = vertex_unnamed_715.y;
					vertex_unnamed_314.z = vertex_unnamed_715.z;
					vertex_unnamed_655.x = 0.07254900038242340087890625f;
					vertex_unnamed_655.y = 0.07254900038242340087890625f;
					vertex_unnamed_655.z = 0.07254900038242340087890625f;
					vertex_unnamed_728 = bool4(vertex_unnamed_75.xyzx.x < vertex_unnamed_655.xyzx.x, vertex_unnamed_75.xyzx.y < vertex_unnamed_655.xyzx.y, vertex_unnamed_75.xyzx.z < vertex_unnamed_655.xyzx.z, vertex_unnamed_75.xyzx.w < vertex_unnamed_655.xyzx.w).xyz;
					float vertex_unnamed_738;
					if (vertex_unnamed_728.x)
					{
						vertex_unnamed_738 = vertex_unnamed_108.x;
					}
					else
					{
						vertex_unnamed_738 = vertex_unnamed_314.x;
					}
					vertex_unnamed_75.x = vertex_unnamed_738;
					float vertex_unnamed_750;
					if (vertex_unnamed_728.y)
					{
						vertex_unnamed_750 = vertex_unnamed_108.y;
					}
					else
					{
						vertex_unnamed_750 = vertex_unnamed_314.y;
					}
					vertex_unnamed_75.y = vertex_unnamed_750;
					float vertex_unnamed_762;
					if (vertex_unnamed_728.z)
					{
						vertex_unnamed_762 = vertex_unnamed_108.z;
					}
					else
					{
						vertex_unnamed_762 = vertex_unnamed_314.z;
					}
					vertex_unnamed_75.z = vertex_unnamed_762;
					float4 vertex_unnamed_772 = vertex_unnamed_75;
					vertex_unnamed_75.x = vertex_unnamed_772.xyz.x;
					vertex_unnamed_75.y = vertex_unnamed_772.xyz.y;
					vertex_unnamed_75.z = vertex_unnamed_772.xyz.z;
				}
				else
				{
					vertex_unnamed_75.x = vertex_input_3.xyz.x;
					vertex_unnamed_75.y = vertex_input_3.xyz.y;
					vertex_unnamed_75.z = vertex_input_3.xyz.z;
				}
				vertex_unnamed_75.w = 1.0f;
				vertex_unnamed_108 = vertex_unnamed_75 * _FaceColor;
				float4 vertex_unnamed_794 = vertex_unnamed_108;
				float4 vertex_unnamed_796 = vertex_unnamed_108;
				float3 vertex_unnamed_798 = vertex_unnamed_794.www * vertex_unnamed_796.xyz;
				vertex_unnamed_108.x = vertex_unnamed_798.x;
				vertex_unnamed_108.y = vertex_unnamed_798.y;
				vertex_unnamed_108.z = vertex_unnamed_798.z;
				vertex_unnamed_314 = _OutlineColor.wxyz;
				vertex_unnamed_75.w *= vertex_unnamed_314.x;
				float4 vertex_unnamed_814 = vertex_unnamed_75;
				float3 vertex_unnamed_818 = vertex_unnamed_814.www * vertex_unnamed_314.yzw;
				vertex_unnamed_75.x = vertex_unnamed_818.x;
				vertex_unnamed_75.y = vertex_unnamed_818.y;
				vertex_unnamed_75.z = vertex_unnamed_818.z;
				vertex_unnamed_549 = 2.0f;
				vertex_unnamed_549 *= vertex_unnamed_149.x;
				vertex_unnamed_549 = min(vertex_unnamed_549, 1.0f);
				vertex_unnamed_549 = sqrt(vertex_unnamed_549);
				vertex_unnamed_314 = -vertex_unnamed_108;
				vertex_unnamed_75 += vertex_unnamed_314;
				vertex_unnamed_75 = vertex_unnamed_549.xxxx * vertex_unnamed_75;
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_549 = 1.0f;
				vertex_unnamed_314.x = _UnderlaySoftness * _ScaleRatioC;
				vertex_unnamed_314.x = vertex_unnamed_174 * vertex_unnamed_314.x;
				vertex_unnamed_549 += vertex_unnamed_314.x;
				vertex_unnamed_314.x = vertex_unnamed_174 / vertex_unnamed_549;
				vertex_unnamed_9.x = -vertex_unnamed_9.x;
				vertex_unnamed_9.x += 0.5f;
				vertex_unnamed_9.x = vertex_unnamed_314.x * vertex_unnamed_9.x;
				vertex_unnamed_174 = -0.5f;
				vertex_unnamed_9.x = vertex_unnamed_174 + vertex_unnamed_9.x;
				vertex_unnamed_174 = _UnderlayDilate * _ScaleRatioC;
				vertex_unnamed_174 *= 0.5f;
				vertex_unnamed_174 = vertex_unnamed_314.x * vertex_unnamed_174;
				vertex_unnamed_174 = -vertex_unnamed_174;
				vertex_unnamed_896 = vertex_unnamed_174 + vertex_unnamed_9.x;
				vertex_unnamed_9.x = _UnderlayOffsetX * _ScaleRatioC;
				vertex_unnamed_9.x = -vertex_unnamed_9.x;
				vertex_unnamed_9.x *= _GradientScale;
				vertex_unnamed_655.x = vertex_unnamed_9.x / _TextureWidth;
				vertex_unnamed_9.x = _UnderlayOffsetY * _ScaleRatioC;
				vertex_unnamed_9.x = -vertex_unnamed_9.x;
				vertex_unnamed_9.x *= _GradientScale;
				vertex_unnamed_935 = vertex_unnamed_9.x / _TextureHeight;
				vertex_unnamed_655.x = vertex_unnamed_655.x;
				vertex_unnamed_655.y = vertex_unnamed_935;
				vertex_unnamed_946 = max(_ClipRect, (-20000000000.0f).xxxx);
				vertex_unnamed_946 = min(vertex_unnamed_946, 20000000000.0f.xxxx);
				float2 vertex_unnamed_958 = -vertex_unnamed_946.xy;
				vertex_unnamed_9.x = vertex_unnamed_958.x;
				vertex_unnamed_9.w = vertex_unnamed_958.y;
				float4 vertex_unnamed_963 = vertex_unnamed_9;
				float2 vertex_unnamed_967 = vertex_unnamed_963.xw + vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_967.x;
				vertex_unnamed_9.w = vertex_unnamed_967.y;
				vertex_unnamed_972 = -vertex_unnamed_946.xy;
				vertex_unnamed_972 += vertex_unnamed_946.zw;
				vertex_unnamed_980 = vertex_unnamed_9.xw / vertex_unnamed_972;
				vertex_unnamed_62 = vertex_unnamed_62;
				float4 vertex_unnamed_986 = vertex_unnamed_108;
				vertex_unnamed_108.x = vertex_unnamed_986.xyz.x;
				vertex_unnamed_108.y = vertex_unnamed_986.xyz.y;
				vertex_unnamed_108.z = vertex_unnamed_986.xyz.z;
				vertex_unnamed_108.w = vertex_unnamed_108.w;
				vertex_unnamed_75 = vertex_unnamed_75;
				vertex_unnamed_998.x = vertex_input_0.xy.x;
				vertex_unnamed_998.y = vertex_input_0.xy.y;
				vertex_unnamed_998.z = vertex_unnamed_980.x;
				vertex_unnamed_998.w = vertex_unnamed_980.y;
				vertex_unnamed_9.x = -vertex_unnamed_149.x;
				vertex_unnamed_31.y = vertex_unnamed_9.x + vertex_unnamed_196;
				vertex_unnamed_31.z = vertex_unnamed_196 + vertex_unnamed_149.x;
				vertex_unnamed_31.x = vertex_unnamed_31.x;
				vertex_unnamed_31.w = vertex_unnamed_196;
				vertex_unnamed_149.x = max(_MaskSoftnessX, _UIMaskSoftnessX);
				vertex_unnamed_149.y = max(_MaskSoftnessY, _UIMaskSoftnessY);
				vertex_unnamed_9.x = 2.0f;
				vertex_unnamed_9.w = 2.0f;
				float4 vertex_unnamed_1046 = vertex_unnamed_9;
				float2 vertex_unnamed_1050 = vertex_unnamed_1046.xw * vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_1050.x;
				vertex_unnamed_9.w = vertex_unnamed_1050.y;
				float2 vertex_unnamed_1057 = -vertex_unnamed_946.xy;
				vertex_unnamed_37.x = vertex_unnamed_1057.x;
				vertex_unnamed_37.y = vertex_unnamed_1057.y;
				float4 vertex_unnamed_1062 = vertex_unnamed_9;
				float2 vertex_unnamed_1066 = vertex_unnamed_1062.xw + vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_1066.x;
				vertex_unnamed_9.w = vertex_unnamed_1066.y;
				float2 vertex_unnamed_1073 = -vertex_unnamed_946.zw;
				vertex_unnamed_37.x = vertex_unnamed_1073.x;
				vertex_unnamed_37.y = vertex_unnamed_1073.y;
				float2 vertex_unnamed_1082 = vertex_unnamed_9.xw + vertex_unnamed_37.xy;
				vertex_unnamed_946.x = vertex_unnamed_1082.x;
				vertex_unnamed_946.y = vertex_unnamed_1082.y;
				vertex_unnamed_9.x = 0.25f;
				vertex_unnamed_9.w = 0.25f;
				float4 vertex_unnamed_1091 = vertex_unnamed_9;
				float2 vertex_unnamed_1093 = vertex_unnamed_149 * vertex_unnamed_1091.xw;
				vertex_unnamed_9.x = vertex_unnamed_1093.x;
				vertex_unnamed_9.w = vertex_unnamed_1093.y;
				float4 vertex_unnamed_1099 = vertex_unnamed_9;
				float2 vertex_unnamed_1101 = vertex_unnamed_137 + vertex_unnamed_1099.xw;
				vertex_unnamed_9.x = vertex_unnamed_1101.x;
				vertex_unnamed_9.y = vertex_unnamed_1101.y;
				float2 vertex_unnamed_1109 = 0.25f.xx / vertex_unnamed_9.xy;
				vertex_unnamed_946.z = vertex_unnamed_1109.x;
				vertex_unnamed_946.w = vertex_unnamed_1109.y;
				float2 vertex_unnamed_1118 = vertex_unnamed_655.xy + vertex_input_0.xy;
				vertex_unnamed_9.x = vertex_unnamed_1118.x;
				vertex_unnamed_9.y = vertex_unnamed_1118.y;
				vertex_unnamed_9.z = vertex_input_3.w;
				vertex_unnamed_9.w = 0.0f;
				vertex_unnamed_314.x = vertex_unnamed_314.x;
				vertex_unnamed_314.y = vertex_unnamed_896;
				gl_Position = vertex_unnamed_62;
				vertex_output_0 = vertex_unnamed_108;
				vertex_output_1 = vertex_unnamed_75;
				vertex_output_2 = vertex_unnamed_998;
				vertex_output_3 = vertex_unnamed_31;
				vertex_output_4 = vertex_unnamed_946;
				vertex_output_5 = vertex_unnamed_9;
				vertex_output_6 = vertex_unnamed_314.xy;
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

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vertex_input_2 = stage_input.vertex_input_2;
				vertex_input_3 = stage_input.vertex_input_3;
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
				return stage_output;
			}


			float4 _UnderlayColor;
			float4 _ClipRect;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float4 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_input_2;
			static float4 fragment_input_3;
			static float4 fragment_input_4;
			static float2 fragment_input_5;
			static float4 fragment_input_6;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_2 : COLOR1; // vs_COLOR1
				float4 fragment_input_3 : COLOR0; // vs_COLOR0
				float4 fragment_input_4 : TEXCOORD3; // vs_TEXCOORD3
				float2 fragment_input_5 : TEXCOORD4; // vs_TEXCOORD4
				float4 fragment_input_6 : TEXCOORD2; // vs_TEXCOORD2
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float fragment_unnamed_36;
			static float4 fragment_unnamed_51;
			static float4 fragment_unnamed_103;
			static float fragment_unnamed_122;
			static float fragment_unnamed_143;
			static float2 fragment_unnamed_176;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0.xy);
				fragment_unnamed_9.x = fragment_input_1.x;
				fragment_unnamed_9.x *= fragment_unnamed_9.w;
				fragment_unnamed_36 = -fragment_input_1.z;
				fragment_unnamed_36 += fragment_unnamed_9.x;
				fragment_unnamed_36 = max(fragment_unnamed_36, 0.0f);
				fragment_unnamed_36 = min(fragment_unnamed_36, 1.0f);
				fragment_unnamed_51 = -fragment_input_2;
				fragment_unnamed_51 += fragment_input_3;
				fragment_unnamed_51 = fragment_unnamed_36.xxxx * fragment_unnamed_51;
				fragment_unnamed_51 += fragment_input_2;
				fragment_unnamed_36 = -fragment_input_1.y;
				fragment_unnamed_9.x = fragment_unnamed_36 + fragment_unnamed_9.x;
				fragment_unnamed_9.x = max(fragment_unnamed_9.x, 0.0f);
				fragment_unnamed_9.x = min(fragment_unnamed_9.x, 1.0f);
				fragment_unnamed_9 = fragment_unnamed_9.xxxx * fragment_unnamed_51;
				fragment_unnamed_51 = _MainTex.Sample(sampler_MainTex, fragment_input_4.xy);
				fragment_unnamed_51.x = fragment_input_5.x;
				fragment_unnamed_51.x *= fragment_unnamed_51.w;
				float3 fragment_unnamed_111 = _UnderlayColor.www * _UnderlayColor.xyz;
				fragment_unnamed_103.x = fragment_unnamed_111.x;
				fragment_unnamed_103.y = fragment_unnamed_111.y;
				fragment_unnamed_103.z = fragment_unnamed_111.z;
				fragment_unnamed_103.w = _UnderlayColor.w;
				fragment_unnamed_122 = -fragment_input_5.y;
				fragment_unnamed_51.x = fragment_unnamed_122 + fragment_unnamed_51.x;
				fragment_unnamed_51.x = max(fragment_unnamed_51.x, 0.0f);
				fragment_unnamed_51 = min(fragment_unnamed_51.xxxx, 1.0f.xxxx);
				fragment_unnamed_51 *= fragment_unnamed_103;
				fragment_unnamed_103.x = 1.0f;
				fragment_unnamed_143 = -fragment_unnamed_9.w;
				fragment_unnamed_103 = fragment_unnamed_143.xxxx + fragment_unnamed_103.xxxx;
				fragment_unnamed_51 *= fragment_unnamed_103;
				fragment_unnamed_9 = fragment_unnamed_51 + fragment_unnamed_9;
				float2 fragment_unnamed_161 = -_ClipRect.xy;
				fragment_unnamed_51.x = fragment_unnamed_161.x;
				fragment_unnamed_51.y = fragment_unnamed_161.y;
				float4 fragment_unnamed_166 = fragment_unnamed_51;
				float2 fragment_unnamed_170 = fragment_unnamed_166.xy + _ClipRect.zw;
				fragment_unnamed_51.x = fragment_unnamed_170.x;
				fragment_unnamed_51.y = fragment_unnamed_170.y;
				fragment_unnamed_176 = -fragment_input_6.xy;
				fragment_unnamed_176 = max(fragment_unnamed_176, fragment_input_6.xy);
				fragment_unnamed_176 = -fragment_unnamed_176;
				float4 fragment_unnamed_188 = fragment_unnamed_51;
				float2 fragment_unnamed_190 = fragment_unnamed_176 + fragment_unnamed_188.xy;
				fragment_unnamed_51.x = fragment_unnamed_190.x;
				fragment_unnamed_51.y = fragment_unnamed_190.y;
				fragment_unnamed_176 = fragment_input_6.zw;
				float4 fragment_unnamed_198 = fragment_unnamed_51;
				float2 fragment_unnamed_200 = fragment_unnamed_176 * fragment_unnamed_198.xy;
				fragment_unnamed_51.x = fragment_unnamed_200.x;
				fragment_unnamed_51.y = fragment_unnamed_200.y;
				float4 fragment_unnamed_205 = fragment_unnamed_51;
				float2 fragment_unnamed_208 = max(fragment_unnamed_205.xy, 0.0f.xx);
				fragment_unnamed_51.x = fragment_unnamed_208.x;
				fragment_unnamed_51.y = fragment_unnamed_208.y;
				float4 fragment_unnamed_213 = fragment_unnamed_51;
				float2 fragment_unnamed_216 = min(fragment_unnamed_213.xy, 1.0f.xx);
				fragment_unnamed_51.x = fragment_unnamed_216.x;
				fragment_unnamed_51.y = fragment_unnamed_216.y;
				fragment_unnamed_51.x = fragment_unnamed_51.y * fragment_unnamed_51.x;
				fragment_unnamed_9 *= fragment_unnamed_51.xxxx;
				fragment_unnamed_9 *= fragment_input_4.zzzz;
				fragment_output_0 = fragment_unnamed_9;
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

			#endif // defined(OUTLINE_ON) && defined(UNDERLAY_ON) && defined(UNITY_UI_CLIP_RECT) && !defined(UNITY_UI_ALPHACLIP)


			#if defined(UNITY_UI_ALPHACLIP) && defined(UNITY_UI_CLIP_RECT) && !defined(OUTLINE_ON) && !defined(UNDERLAY_ON)

			float _VertexOffsetX;
			float _VertexOffsetY;
			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 _ScreenParams;
			float4x4 glstate_matrix_projection; // hlslcc_mtx4x4glstate_matrix_projection
			float _ScaleX;
			float _ScaleY;
			float _GradientScale;
			float _Sharpness;
			float _PerspectiveFilter;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float3 _WorldSpaceCameraPos;
			float _WeightNormal;
			float _WeightBold;
			float _FaceDilate;
			float _ScaleRatioA;
			float _OutlineSoftness;
			float _OutlineWidth;
			int _UIVertexColorAlwaysGammaSpace;
			float4 _FaceColor;
			float4 _OutlineColor;
			float4 _ClipRect;
			float _MaskSoftnessX;
			float _UIMaskSoftnessX;
			float _MaskSoftnessY;
			float _UIMaskSoftnessY;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 glstate_matrix_projection__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_input_1;
			static float3 vertex_input_2;
			static float4 vertex_input_3;
			static float4 vertex_output_0;
			static float4 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_output_4;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : TEXCOORD0; // in_TEXCOORD0
				float4 vertex_input_1 : POSITION0; // in_POSITION0
				float3 vertex_input_2 : NORMAL0; // in_NORMAL0
				float4 vertex_input_3 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float4 vertex_output_1 : COLOR1; // vs_COLOR1
				float4 vertex_output_2 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_3 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static bool vertex_unnamed_17;
			static float4 vertex_unnamed_31;
			static float3 vertex_unnamed_37;
			static float vertex_unnamed_46;
			static float4 vertex_unnamed_62;
			static float4 vertex_unnamed_75;
			static float4 vertex_unnamed_108;
			static float2 vertex_unnamed_137;
			static float2 vertex_unnamed_140;
			static float2 vertex_unnamed_149;
			static float vertex_unnamed_174;
			static float vertex_unnamed_196;
			static bool vertex_unnamed_211;
			static float4 vertex_unnamed_314;
			static float vertex_unnamed_448;
			static bool vertex_unnamed_568;
			static int vertex_unnamed_579;
			static int vertex_unnamed_582;
			static float4 vertex_unnamed_653;
			static bool3 vertex_unnamed_736;
			static float2 vertex_unnamed_888;

			void vert_main()
			{
				vertex_unnamed_9.x = 0.0f;
				vertex_unnamed_17 = vertex_unnamed_9.x >= vertex_input_0.w;
				vertex_unnamed_9.x = float(vertex_unnamed_17);
				vertex_unnamed_31 = vertex_input_1.zwxy;
				vertex_unnamed_37.x = vertex_unnamed_31.z + _VertexOffsetX;
				vertex_unnamed_46 = vertex_unnamed_31.w + _VertexOffsetY;
				vertex_unnamed_37.x = vertex_unnamed_37.x;
				vertex_unnamed_37.y = vertex_unnamed_46;
				vertex_unnamed_37.z = vertex_unnamed_31.x;
				vertex_unnamed_37 = vertex_unnamed_37;
				vertex_unnamed_62 = vertex_unnamed_37.xxxx * unity_ObjectToWorld__array[0];
				vertex_unnamed_75 = vertex_unnamed_37.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = vertex_unnamed_37.zzzz * unity_ObjectToWorld__array[2];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = unity_ObjectToWorld__array[3] * 1.0f.xxxx;
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = vertex_unnamed_62.xxxx * unity_MatrixVP__array[0];
				vertex_unnamed_108 = vertex_unnamed_62.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_108 = vertex_unnamed_62.zzzz * unity_MatrixVP__array[2];
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_62 = vertex_unnamed_62.wwww * unity_MatrixVP__array[3];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_62 = vertex_unnamed_62;
				vertex_unnamed_62 = vertex_unnamed_62;
				vertex_unnamed_137 = vertex_unnamed_62.ww;
				vertex_unnamed_140 = _ScreenParams.xx * glstate_matrix_projection__array[0].xy;
				vertex_unnamed_149 = _ScreenParams.yy * glstate_matrix_projection__array[1].xy;
				vertex_unnamed_140 += vertex_unnamed_149;
				vertex_unnamed_149 = -vertex_unnamed_140;
				vertex_unnamed_140 = max(vertex_unnamed_140, vertex_unnamed_149);
				vertex_unnamed_140 *= float2(_ScaleX, _ScaleY);
				vertex_unnamed_137 /= vertex_unnamed_140;
				vertex_unnamed_174 = dot(vertex_unnamed_137, vertex_unnamed_137);
				vertex_unnamed_174 = rsqrt(vertex_unnamed_174);
				vertex_unnamed_140.x = -vertex_input_0.w;
				vertex_unnamed_140.x = max(vertex_unnamed_140.x, vertex_input_0.w);
				vertex_unnamed_140.x *= _GradientScale;
				vertex_unnamed_196 = 1.0f;
				vertex_unnamed_196 += _Sharpness;
				vertex_unnamed_140.x = vertex_unnamed_196 * vertex_unnamed_140.x;
				vertex_unnamed_174 *= vertex_unnamed_140.x;
				vertex_unnamed_140.x = 0.0f;
				vertex_unnamed_211 = vertex_unnamed_140.x == glstate_matrix_projection__array[3].w;
				if (vertex_unnamed_211)
				{
					vertex_unnamed_140.x = -vertex_unnamed_174;
					vertex_unnamed_140.x = max(vertex_unnamed_174, vertex_unnamed_140.x);
					vertex_unnamed_196 = 1.0f;
					vertex_unnamed_149.x = -_PerspectiveFilter;
					vertex_unnamed_196 += vertex_unnamed_149.x;
					vertex_unnamed_140.x = vertex_unnamed_196 * vertex_unnamed_140.x;
					vertex_unnamed_75.x = vertex_input_2.x;
					vertex_unnamed_75.y = vertex_input_2.y;
					vertex_unnamed_75.z = vertex_input_2.z;
					vertex_unnamed_108.x = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[0].xyz);
					vertex_unnamed_108.y = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[1].xyz);
					vertex_unnamed_108.z = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[2].xyz);
					vertex_unnamed_196 = dot(vertex_unnamed_108.xyz, vertex_unnamed_108.xyz);
					vertex_unnamed_196 = rsqrt(vertex_unnamed_196);
					float3 vertex_unnamed_283 = vertex_unnamed_196.xxx * vertex_unnamed_108.xyz;
					vertex_unnamed_75.x = vertex_unnamed_283.x;
					vertex_unnamed_75.y = vertex_unnamed_283.y;
					vertex_unnamed_75.z = vertex_unnamed_283.z;
					vertex_unnamed_37.x = vertex_unnamed_37.x;
					vertex_unnamed_37.y = vertex_unnamed_37.y;
					float4 vertex_unnamed_296 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_296.xy.x;
					vertex_unnamed_31.y = vertex_unnamed_296.xy.y;
					float3 vertex_unnamed_307 = vertex_unnamed_37.xxx * unity_ObjectToWorld__array[0].xyz;
					vertex_unnamed_108.x = vertex_unnamed_307.x;
					vertex_unnamed_108.y = vertex_unnamed_307.y;
					vertex_unnamed_108.z = vertex_unnamed_307.z;
					float3 vertex_unnamed_320 = vertex_unnamed_37.yyy * unity_ObjectToWorld__array[1].xyz;
					vertex_unnamed_314.x = vertex_unnamed_320.x;
					vertex_unnamed_314.y = vertex_unnamed_320.y;
					vertex_unnamed_314.z = vertex_unnamed_320.z;
					float4 vertex_unnamed_327 = vertex_unnamed_108;
					float3 vertex_unnamed_331 = vertex_unnamed_327.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_331.x;
					vertex_unnamed_108.y = vertex_unnamed_331.y;
					vertex_unnamed_108.z = vertex_unnamed_331.z;
					float3 vertex_unnamed_343 = vertex_unnamed_31.xxx * unity_ObjectToWorld__array[2].xyz;
					vertex_unnamed_314.x = vertex_unnamed_343.x;
					vertex_unnamed_314.y = vertex_unnamed_343.y;
					vertex_unnamed_314.z = vertex_unnamed_343.z;
					float4 vertex_unnamed_350 = vertex_unnamed_108;
					float3 vertex_unnamed_354 = vertex_unnamed_350.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_354.x;
					vertex_unnamed_108.y = vertex_unnamed_354.y;
					vertex_unnamed_108.z = vertex_unnamed_354.z;
					float4 vertex_unnamed_361 = vertex_unnamed_31;
					float3 vertex_unnamed_366 = vertex_unnamed_361.yyy * unity_ObjectToWorld__array[3].xyz;
					vertex_unnamed_31.x = vertex_unnamed_366.x;
					vertex_unnamed_31.y = vertex_unnamed_366.y;
					vertex_unnamed_31.w = vertex_unnamed_366.z;
					float4 vertex_unnamed_373 = vertex_unnamed_31;
					float3 vertex_unnamed_377 = vertex_unnamed_373.xyw + vertex_unnamed_108.xyz;
					vertex_unnamed_31.x = vertex_unnamed_377.x;
					vertex_unnamed_31.y = vertex_unnamed_377.y;
					vertex_unnamed_31.w = vertex_unnamed_377.z;
					float4 vertex_unnamed_384 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_384.xyw.x;
					vertex_unnamed_31.y = vertex_unnamed_384.xyw.y;
					vertex_unnamed_31.w = vertex_unnamed_384.xyw.z;
					float4 vertex_unnamed_392 = vertex_unnamed_31;
					float3 vertex_unnamed_394 = -vertex_unnamed_392.xyw;
					vertex_unnamed_31.x = vertex_unnamed_394.x;
					vertex_unnamed_31.y = vertex_unnamed_394.y;
					vertex_unnamed_31.w = vertex_unnamed_394.z;
					float4 vertex_unnamed_401 = vertex_unnamed_31;
					float3 vertex_unnamed_406 = vertex_unnamed_401.xyw + _WorldSpaceCameraPos;
					vertex_unnamed_31.x = vertex_unnamed_406.x;
					vertex_unnamed_31.y = vertex_unnamed_406.y;
					vertex_unnamed_31.w = vertex_unnamed_406.z;
					float4 vertex_unnamed_413 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_413.xyw.x;
					vertex_unnamed_31.y = vertex_unnamed_413.xyw.y;
					vertex_unnamed_31.w = vertex_unnamed_413.xyw.z;
					vertex_unnamed_149.x = dot(vertex_unnamed_31.xyw, vertex_unnamed_31.xyw);
					vertex_unnamed_149.x = rsqrt(vertex_unnamed_149.x);
					float4 vertex_unnamed_431 = vertex_unnamed_31;
					float3 vertex_unnamed_435 = vertex_unnamed_431.xyw * vertex_unnamed_149.xxx;
					vertex_unnamed_31.x = vertex_unnamed_435.x;
					vertex_unnamed_31.y = vertex_unnamed_435.y;
					vertex_unnamed_31.w = vertex_unnamed_435.z;
					vertex_unnamed_31.x = dot(vertex_unnamed_75.xyz, vertex_unnamed_31.xyw);
					vertex_unnamed_448 = -vertex_unnamed_31.x;
					vertex_unnamed_31.x = max(vertex_unnamed_448, vertex_unnamed_31.x);
					vertex_unnamed_448 = -vertex_unnamed_140.x;
					vertex_unnamed_448 = vertex_unnamed_174 + vertex_unnamed_448;
					vertex_unnamed_31.x = vertex_unnamed_448 * vertex_unnamed_31.x;
					vertex_unnamed_174 = vertex_unnamed_31.x + vertex_unnamed_140.x;
				}
				vertex_unnamed_31.x = -_WeightNormal;
				vertex_unnamed_31.x += _WeightBold;
				vertex_unnamed_9.x *= vertex_unnamed_31.x;
				vertex_unnamed_9.x += _WeightNormal;
				vertex_unnamed_9.x /= 4.0f;
				vertex_unnamed_9.x += _FaceDilate;
				vertex_unnamed_9.x *= _ScaleRatioA;
				vertex_unnamed_9.x *= 0.5f;
				vertex_unnamed_31.x = 1.0f;
				vertex_unnamed_448 = _OutlineSoftness * _ScaleRatioA;
				vertex_unnamed_448 = vertex_unnamed_174 * vertex_unnamed_448;
				vertex_unnamed_31.x = vertex_unnamed_448 + vertex_unnamed_31.x;
				vertex_unnamed_31.x = vertex_unnamed_174 / vertex_unnamed_31.x;
				vertex_unnamed_9.x = -vertex_unnamed_9.x;
				vertex_unnamed_9.x += 0.5f;
				vertex_unnamed_9.x = vertex_unnamed_31.x * vertex_unnamed_9.x;
				vertex_unnamed_174 = -0.5f;
				vertex_unnamed_196 = vertex_unnamed_174 + vertex_unnamed_9.x;
				vertex_unnamed_9.x = _OutlineWidth * _ScaleRatioA;
				vertex_unnamed_9.x *= 0.5f;
				vertex_unnamed_9.x = vertex_unnamed_31.x * vertex_unnamed_9.x;
				int4 vertex_unnamed_574 = _UIVertexColorAlwaysGammaSpace.xxxx;
				vertex_unnamed_568 = any(bool4(int4(0, 0, 0, 0).x != vertex_unnamed_574.x, int4(0, 0, 0, 0).y != vertex_unnamed_574.y, int4(0, 0, 0, 0).z != vertex_unnamed_574.z, int4(0, 0, 0, 0).w != vertex_unnamed_574.w));
				vertex_unnamed_579 = 0;
				vertex_unnamed_579 = ~vertex_unnamed_579;
				vertex_unnamed_582 = vertex_unnamed_568 ? vertex_unnamed_579 : 0;
				if (vertex_unnamed_582 != 0)
				{
					vertex_unnamed_75.x = vertex_input_3.xyz.x;
					vertex_unnamed_75.y = vertex_input_3.xyz.y;
					vertex_unnamed_75.z = vertex_input_3.xyz.z;
					vertex_unnamed_108.x = 0.084971003234386444091796875f;
					vertex_unnamed_108.y = 0.084971003234386444091796875f;
					vertex_unnamed_108.z = 0.084971003234386444091796875f;
					float4 vertex_unnamed_605 = vertex_unnamed_108;
					float3 vertex_unnamed_607 = vertex_unnamed_75.xyz * vertex_unnamed_605.xyz;
					vertex_unnamed_108.x = vertex_unnamed_607.x;
					vertex_unnamed_108.y = vertex_unnamed_607.y;
					vertex_unnamed_108.z = vertex_unnamed_607.z;
					vertex_unnamed_314.x = 0.0001630290062166750431060791015625f;
					vertex_unnamed_314.y = 0.0001630290062166750431060791015625f;
					vertex_unnamed_314.z = 0.0001630290062166750431060791015625f;
					float4 vertex_unnamed_618 = vertex_unnamed_314;
					float3 vertex_unnamed_620 = -vertex_unnamed_618.xyz;
					vertex_unnamed_314.x = vertex_unnamed_620.x;
					vertex_unnamed_314.y = vertex_unnamed_620.y;
					vertex_unnamed_314.z = vertex_unnamed_620.z;
					float4 vertex_unnamed_627 = vertex_unnamed_108;
					float3 vertex_unnamed_631 = vertex_unnamed_627.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_631.x;
					vertex_unnamed_108.y = vertex_unnamed_631.y;
					vertex_unnamed_108.z = vertex_unnamed_631.z;
					vertex_unnamed_314.x = 0.26588499546051025390625f;
					vertex_unnamed_314.y = 0.26588499546051025390625f;
					vertex_unnamed_314.z = 0.26588499546051025390625f;
					float4 vertex_unnamed_644 = vertex_unnamed_314;
					float3 vertex_unnamed_646 = vertex_unnamed_75.xyz * vertex_unnamed_644.xyz;
					vertex_unnamed_314.x = vertex_unnamed_646.x;
					vertex_unnamed_314.y = vertex_unnamed_646.y;
					vertex_unnamed_314.z = vertex_unnamed_646.z;
					vertex_unnamed_653.x = 0.736584007740020751953125f;
					vertex_unnamed_653.y = 0.736584007740020751953125f;
					vertex_unnamed_653.z = 0.736584007740020751953125f;
					float4 vertex_unnamed_658 = vertex_unnamed_314;
					float3 vertex_unnamed_662 = vertex_unnamed_658.xyz + vertex_unnamed_653.xyz;
					vertex_unnamed_314.x = vertex_unnamed_662.x;
					vertex_unnamed_314.y = vertex_unnamed_662.y;
					vertex_unnamed_314.z = vertex_unnamed_662.z;
					float4 vertex_unnamed_671 = vertex_unnamed_314;
					float3 vertex_unnamed_673 = vertex_unnamed_75.xyz * vertex_unnamed_671.xyz;
					vertex_unnamed_314.x = vertex_unnamed_673.x;
					vertex_unnamed_314.y = vertex_unnamed_673.y;
					vertex_unnamed_314.z = vertex_unnamed_673.z;
					vertex_unnamed_653.x = 0.00980184040963649749755859375f;
					vertex_unnamed_653.y = 0.00980184040963649749755859375f;
					vertex_unnamed_653.z = 0.00980184040963649749755859375f;
					float4 vertex_unnamed_684 = vertex_unnamed_653;
					float3 vertex_unnamed_686 = -vertex_unnamed_684.xyz;
					vertex_unnamed_653.x = vertex_unnamed_686.x;
					vertex_unnamed_653.y = vertex_unnamed_686.y;
					vertex_unnamed_653.z = vertex_unnamed_686.z;
					float4 vertex_unnamed_693 = vertex_unnamed_314;
					float3 vertex_unnamed_697 = vertex_unnamed_693.xyz + vertex_unnamed_653.xyz;
					vertex_unnamed_314.x = vertex_unnamed_697.x;
					vertex_unnamed_314.y = vertex_unnamed_697.y;
					vertex_unnamed_314.z = vertex_unnamed_697.z;
					float4 vertex_unnamed_706 = vertex_unnamed_314;
					float3 vertex_unnamed_708 = vertex_unnamed_75.xyz * vertex_unnamed_706.xyz;
					vertex_unnamed_314.x = vertex_unnamed_708.x;
					vertex_unnamed_314.y = vertex_unnamed_708.y;
					vertex_unnamed_314.z = vertex_unnamed_708.z;
					vertex_unnamed_653.x = 0.0031969700939953327178955078125f;
					vertex_unnamed_653.y = 0.0031969700939953327178955078125f;
					vertex_unnamed_653.z = 0.0031969700939953327178955078125f;
					float4 vertex_unnamed_719 = vertex_unnamed_314;
					float3 vertex_unnamed_723 = vertex_unnamed_719.xyz + vertex_unnamed_653.xyz;
					vertex_unnamed_314.x = vertex_unnamed_723.x;
					vertex_unnamed_314.y = vertex_unnamed_723.y;
					vertex_unnamed_314.z = vertex_unnamed_723.z;
					vertex_unnamed_653.x = 0.07254900038242340087890625f;
					vertex_unnamed_653.y = 0.07254900038242340087890625f;
					vertex_unnamed_653.z = 0.07254900038242340087890625f;
					vertex_unnamed_736 = bool4(vertex_unnamed_75.xyzx.x < vertex_unnamed_653.xyzx.x, vertex_unnamed_75.xyzx.y < vertex_unnamed_653.xyzx.y, vertex_unnamed_75.xyzx.z < vertex_unnamed_653.xyzx.z, vertex_unnamed_75.xyzx.w < vertex_unnamed_653.xyzx.w).xyz;
					float vertex_unnamed_746;
					if (vertex_unnamed_736.x)
					{
						vertex_unnamed_746 = vertex_unnamed_108.x;
					}
					else
					{
						vertex_unnamed_746 = vertex_unnamed_314.x;
					}
					vertex_unnamed_75.x = vertex_unnamed_746;
					float vertex_unnamed_758;
					if (vertex_unnamed_736.y)
					{
						vertex_unnamed_758 = vertex_unnamed_108.y;
					}
					else
					{
						vertex_unnamed_758 = vertex_unnamed_314.y;
					}
					vertex_unnamed_75.y = vertex_unnamed_758;
					float vertex_unnamed_770;
					if (vertex_unnamed_736.z)
					{
						vertex_unnamed_770 = vertex_unnamed_108.z;
					}
					else
					{
						vertex_unnamed_770 = vertex_unnamed_314.z;
					}
					vertex_unnamed_75.z = vertex_unnamed_770;
					float4 vertex_unnamed_780 = vertex_unnamed_75;
					vertex_unnamed_75.x = vertex_unnamed_780.xyz.x;
					vertex_unnamed_75.y = vertex_unnamed_780.xyz.y;
					vertex_unnamed_75.z = vertex_unnamed_780.xyz.z;
				}
				else
				{
					vertex_unnamed_75.x = vertex_input_3.xyz.x;
					vertex_unnamed_75.y = vertex_input_3.xyz.y;
					vertex_unnamed_75.z = vertex_input_3.xyz.z;
				}
				vertex_unnamed_75.w = vertex_input_3.w;
				vertex_unnamed_108 = vertex_unnamed_75 * _FaceColor;
				float4 vertex_unnamed_804 = vertex_unnamed_108;
				float4 vertex_unnamed_806 = vertex_unnamed_108;
				float3 vertex_unnamed_808 = vertex_unnamed_804.www * vertex_unnamed_806.xyz;
				vertex_unnamed_108.x = vertex_unnamed_808.x;
				vertex_unnamed_108.y = vertex_unnamed_808.y;
				vertex_unnamed_108.z = vertex_unnamed_808.z;
				vertex_unnamed_314 = _OutlineColor.wxyz;
				vertex_unnamed_75.w *= vertex_unnamed_314.x;
				float4 vertex_unnamed_824 = vertex_unnamed_75;
				float3 vertex_unnamed_828 = vertex_unnamed_824.www * vertex_unnamed_314.yzw;
				vertex_unnamed_75.x = vertex_unnamed_828.x;
				vertex_unnamed_75.y = vertex_unnamed_828.y;
				vertex_unnamed_75.z = vertex_unnamed_828.z;
				vertex_unnamed_174 = 2.0f;
				vertex_unnamed_174 *= vertex_unnamed_9.x;
				vertex_unnamed_174 = min(vertex_unnamed_174, 1.0f);
				vertex_unnamed_174 = sqrt(vertex_unnamed_174);
				vertex_unnamed_314 = -vertex_unnamed_108;
				vertex_unnamed_75 += vertex_unnamed_314;
				vertex_unnamed_75 = vertex_unnamed_174.xxxx * vertex_unnamed_75;
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_314 = max(_ClipRect, (-20000000000.0f).xxxx);
				vertex_unnamed_314 = min(vertex_unnamed_314, 20000000000.0f.xxxx);
				vertex_unnamed_149 = -vertex_unnamed_314.xy;
				vertex_unnamed_149 += vertex_unnamed_37.xy;
				float2 vertex_unnamed_874 = -vertex_unnamed_314.xy;
				vertex_unnamed_653.x = vertex_unnamed_874.x;
				vertex_unnamed_653.y = vertex_unnamed_874.y;
				float4 vertex_unnamed_881 = vertex_unnamed_653;
				float2 vertex_unnamed_883 = vertex_unnamed_314.zw + vertex_unnamed_881.xy;
				vertex_unnamed_653.x = vertex_unnamed_883.x;
				vertex_unnamed_653.y = vertex_unnamed_883.y;
				vertex_unnamed_888 = vertex_unnamed_149 / vertex_unnamed_653.xy;
				vertex_unnamed_62 = vertex_unnamed_62;
				float4 vertex_unnamed_894 = vertex_unnamed_108;
				vertex_unnamed_108.x = vertex_unnamed_894.xyz.x;
				vertex_unnamed_108.y = vertex_unnamed_894.xyz.y;
				vertex_unnamed_108.z = vertex_unnamed_894.xyz.z;
				vertex_unnamed_108.w = vertex_unnamed_108.w;
				vertex_unnamed_75 = vertex_unnamed_75;
				vertex_unnamed_653.x = vertex_input_0.xy.x;
				vertex_unnamed_653.y = vertex_input_0.xy.y;
				vertex_unnamed_653.z = vertex_unnamed_888.x;
				vertex_unnamed_653.w = vertex_unnamed_888.y;
				vertex_unnamed_174 = -vertex_unnamed_9.x;
				vertex_unnamed_31.y = vertex_unnamed_174 + vertex_unnamed_196;
				vertex_unnamed_31.z = vertex_unnamed_9.x + vertex_unnamed_196;
				vertex_unnamed_31.x = vertex_unnamed_31.x;
				vertex_unnamed_31.w = vertex_unnamed_196;
				vertex_unnamed_149.x = max(_MaskSoftnessX, _UIMaskSoftnessX);
				vertex_unnamed_149.y = max(_MaskSoftnessY, _UIMaskSoftnessY);
				vertex_unnamed_9.x = 2.0f;
				vertex_unnamed_9.w = 2.0f;
				float4 vertex_unnamed_951 = vertex_unnamed_9;
				float2 vertex_unnamed_955 = vertex_unnamed_951.xw * vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_955.x;
				vertex_unnamed_9.w = vertex_unnamed_955.y;
				float2 vertex_unnamed_962 = -vertex_unnamed_314.xy;
				vertex_unnamed_37.x = vertex_unnamed_962.x;
				vertex_unnamed_37.y = vertex_unnamed_962.y;
				float4 vertex_unnamed_967 = vertex_unnamed_9;
				float2 vertex_unnamed_971 = vertex_unnamed_967.xw + vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_971.x;
				vertex_unnamed_9.w = vertex_unnamed_971.y;
				float2 vertex_unnamed_978 = -vertex_unnamed_314.zw;
				vertex_unnamed_37.x = vertex_unnamed_978.x;
				vertex_unnamed_37.y = vertex_unnamed_978.y;
				float2 vertex_unnamed_987 = vertex_unnamed_9.xw + vertex_unnamed_37.xy;
				vertex_unnamed_314.x = vertex_unnamed_987.x;
				vertex_unnamed_314.y = vertex_unnamed_987.y;
				vertex_unnamed_9.x = 0.25f;
				vertex_unnamed_9.w = 0.25f;
				float4 vertex_unnamed_996 = vertex_unnamed_9;
				float2 vertex_unnamed_998 = vertex_unnamed_149 * vertex_unnamed_996.xw;
				vertex_unnamed_9.x = vertex_unnamed_998.x;
				vertex_unnamed_9.w = vertex_unnamed_998.y;
				float4 vertex_unnamed_1004 = vertex_unnamed_9;
				float2 vertex_unnamed_1006 = vertex_unnamed_137 + vertex_unnamed_1004.xw;
				vertex_unnamed_9.x = vertex_unnamed_1006.x;
				vertex_unnamed_9.y = vertex_unnamed_1006.y;
				float2 vertex_unnamed_1014 = 0.25f.xx / vertex_unnamed_9.xy;
				vertex_unnamed_314.z = vertex_unnamed_1014.x;
				vertex_unnamed_314.w = vertex_unnamed_1014.y;
				gl_Position = vertex_unnamed_62;
				vertex_output_0 = vertex_unnamed_108;
				vertex_output_1 = vertex_unnamed_75;
				vertex_output_2 = vertex_unnamed_653;
				vertex_output_3 = vertex_unnamed_31;
				vertex_output_4 = vertex_unnamed_314;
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

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vertex_input_2 = stage_input.vertex_input_2;
				vertex_input_3 = stage_input.vertex_input_3;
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


			float4 _ClipRect;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float4 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_input_2;
			static float4 fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_2 : COLOR0; // vs_COLOR0
				float4 fragment_input_3 : TEXCOORD2; // vs_TEXCOORD2
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float fragment_unnamed_36;
			static float2 fragment_unnamed_61;
			static float2 fragment_unnamed_71;
			static bool fragment_unnamed_121;
			static int fragment_unnamed_127;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0.xy);
				fragment_unnamed_9.x = fragment_input_1.x;
				fragment_unnamed_9.x *= fragment_unnamed_9.w;
				fragment_unnamed_36 = -fragment_input_1.w;
				fragment_unnamed_9.x = fragment_unnamed_36 + fragment_unnamed_9.x;
				fragment_unnamed_9.x = max(fragment_unnamed_9.x, 0.0f);
				fragment_unnamed_9.x = min(fragment_unnamed_9.x, 1.0f);
				fragment_unnamed_9 = fragment_unnamed_9.xxxx * fragment_input_2;
				fragment_unnamed_61 = -_ClipRect.xy;
				fragment_unnamed_61 += _ClipRect.zw;
				fragment_unnamed_71 = -fragment_input_3.xy;
				fragment_unnamed_71 = max(fragment_unnamed_71, fragment_input_3.xy);
				fragment_unnamed_71 = -fragment_unnamed_71;
				fragment_unnamed_61 = fragment_unnamed_71 + fragment_unnamed_61;
				fragment_unnamed_71 = fragment_input_3.zw;
				fragment_unnamed_61 = fragment_unnamed_71 * fragment_unnamed_61;
				fragment_unnamed_61 = max(fragment_unnamed_61, 0.0f.xx);
				fragment_unnamed_61 = min(fragment_unnamed_61, 1.0f.xx);
				fragment_unnamed_61.x = fragment_unnamed_61.y * fragment_unnamed_61.x;
				fragment_unnamed_9 *= fragment_unnamed_61.xxxx;
				fragment_unnamed_61.x = 0.001000000047497451305389404296875f;
				fragment_unnamed_61.x = -fragment_unnamed_61.x;
				fragment_unnamed_61.x = fragment_unnamed_9.w + fragment_unnamed_61.x;
				fragment_unnamed_121 = fragment_unnamed_61.x < 0.0f;
				fragment_unnamed_127 = fragment_unnamed_121 ? (-1) : 0;
				if (fragment_unnamed_127 != 0)
				{
					discard;
				}
				fragment_output_0 = fragment_unnamed_9;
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

			#endif // defined(UNITY_UI_ALPHACLIP) && defined(UNITY_UI_CLIP_RECT) && !defined(OUTLINE_ON) && !defined(UNDERLAY_ON)


			#if defined(OUTLINE_ON) && defined(UNITY_UI_ALPHACLIP) && defined(UNITY_UI_CLIP_RECT) && !defined(UNDERLAY_ON)

			float _VertexOffsetX;
			float _VertexOffsetY;
			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 _ScreenParams;
			float4x4 glstate_matrix_projection; // hlslcc_mtx4x4glstate_matrix_projection
			float _ScaleX;
			float _ScaleY;
			float _GradientScale;
			float _Sharpness;
			float _PerspectiveFilter;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float3 _WorldSpaceCameraPos;
			float _WeightNormal;
			float _WeightBold;
			float _FaceDilate;
			float _ScaleRatioA;
			float _OutlineSoftness;
			float _OutlineWidth;
			int _UIVertexColorAlwaysGammaSpace;
			float4 _FaceColor;
			float4 _OutlineColor;
			float4 _ClipRect;
			float _MaskSoftnessX;
			float _UIMaskSoftnessX;
			float _MaskSoftnessY;
			float _UIMaskSoftnessY;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 glstate_matrix_projection__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_input_1;
			static float3 vertex_input_2;
			static float4 vertex_input_3;
			static float4 vertex_output_0;
			static float4 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_output_4;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : TEXCOORD0; // in_TEXCOORD0
				float4 vertex_input_1 : POSITION0; // in_POSITION0
				float3 vertex_input_2 : NORMAL0; // in_NORMAL0
				float4 vertex_input_3 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float4 vertex_output_1 : COLOR1; // vs_COLOR1
				float4 vertex_output_2 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_3 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static bool vertex_unnamed_17;
			static float4 vertex_unnamed_31;
			static float3 vertex_unnamed_37;
			static float vertex_unnamed_46;
			static float4 vertex_unnamed_62;
			static float4 vertex_unnamed_75;
			static float4 vertex_unnamed_108;
			static float2 vertex_unnamed_137;
			static float2 vertex_unnamed_140;
			static float2 vertex_unnamed_149;
			static float vertex_unnamed_174;
			static float vertex_unnamed_196;
			static bool vertex_unnamed_211;
			static float4 vertex_unnamed_314;
			static float vertex_unnamed_448;
			static bool vertex_unnamed_568;
			static int vertex_unnamed_579;
			static int vertex_unnamed_582;
			static float4 vertex_unnamed_653;
			static bool3 vertex_unnamed_736;
			static float2 vertex_unnamed_888;

			void vert_main()
			{
				vertex_unnamed_9.x = 0.0f;
				vertex_unnamed_17 = vertex_unnamed_9.x >= vertex_input_0.w;
				vertex_unnamed_9.x = float(vertex_unnamed_17);
				vertex_unnamed_31 = vertex_input_1.zwxy;
				vertex_unnamed_37.x = vertex_unnamed_31.z + _VertexOffsetX;
				vertex_unnamed_46 = vertex_unnamed_31.w + _VertexOffsetY;
				vertex_unnamed_37.x = vertex_unnamed_37.x;
				vertex_unnamed_37.y = vertex_unnamed_46;
				vertex_unnamed_37.z = vertex_unnamed_31.x;
				vertex_unnamed_37 = vertex_unnamed_37;
				vertex_unnamed_62 = vertex_unnamed_37.xxxx * unity_ObjectToWorld__array[0];
				vertex_unnamed_75 = vertex_unnamed_37.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = vertex_unnamed_37.zzzz * unity_ObjectToWorld__array[2];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = unity_ObjectToWorld__array[3] * 1.0f.xxxx;
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = vertex_unnamed_62.xxxx * unity_MatrixVP__array[0];
				vertex_unnamed_108 = vertex_unnamed_62.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_108 = vertex_unnamed_62.zzzz * unity_MatrixVP__array[2];
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_62 = vertex_unnamed_62.wwww * unity_MatrixVP__array[3];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_62 = vertex_unnamed_62;
				vertex_unnamed_62 = vertex_unnamed_62;
				vertex_unnamed_137 = vertex_unnamed_62.ww;
				vertex_unnamed_140 = _ScreenParams.xx * glstate_matrix_projection__array[0].xy;
				vertex_unnamed_149 = _ScreenParams.yy * glstate_matrix_projection__array[1].xy;
				vertex_unnamed_140 += vertex_unnamed_149;
				vertex_unnamed_149 = -vertex_unnamed_140;
				vertex_unnamed_140 = max(vertex_unnamed_140, vertex_unnamed_149);
				vertex_unnamed_140 *= float2(_ScaleX, _ScaleY);
				vertex_unnamed_137 /= vertex_unnamed_140;
				vertex_unnamed_174 = dot(vertex_unnamed_137, vertex_unnamed_137);
				vertex_unnamed_174 = rsqrt(vertex_unnamed_174);
				vertex_unnamed_140.x = -vertex_input_0.w;
				vertex_unnamed_140.x = max(vertex_unnamed_140.x, vertex_input_0.w);
				vertex_unnamed_140.x *= _GradientScale;
				vertex_unnamed_196 = 1.0f;
				vertex_unnamed_196 += _Sharpness;
				vertex_unnamed_140.x = vertex_unnamed_196 * vertex_unnamed_140.x;
				vertex_unnamed_174 *= vertex_unnamed_140.x;
				vertex_unnamed_140.x = 0.0f;
				vertex_unnamed_211 = vertex_unnamed_140.x == glstate_matrix_projection__array[3].w;
				if (vertex_unnamed_211)
				{
					vertex_unnamed_140.x = -vertex_unnamed_174;
					vertex_unnamed_140.x = max(vertex_unnamed_174, vertex_unnamed_140.x);
					vertex_unnamed_196 = 1.0f;
					vertex_unnamed_149.x = -_PerspectiveFilter;
					vertex_unnamed_196 += vertex_unnamed_149.x;
					vertex_unnamed_140.x = vertex_unnamed_196 * vertex_unnamed_140.x;
					vertex_unnamed_75.x = vertex_input_2.x;
					vertex_unnamed_75.y = vertex_input_2.y;
					vertex_unnamed_75.z = vertex_input_2.z;
					vertex_unnamed_108.x = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[0].xyz);
					vertex_unnamed_108.y = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[1].xyz);
					vertex_unnamed_108.z = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[2].xyz);
					vertex_unnamed_196 = dot(vertex_unnamed_108.xyz, vertex_unnamed_108.xyz);
					vertex_unnamed_196 = rsqrt(vertex_unnamed_196);
					float3 vertex_unnamed_283 = vertex_unnamed_196.xxx * vertex_unnamed_108.xyz;
					vertex_unnamed_75.x = vertex_unnamed_283.x;
					vertex_unnamed_75.y = vertex_unnamed_283.y;
					vertex_unnamed_75.z = vertex_unnamed_283.z;
					vertex_unnamed_37.x = vertex_unnamed_37.x;
					vertex_unnamed_37.y = vertex_unnamed_37.y;
					float4 vertex_unnamed_296 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_296.xy.x;
					vertex_unnamed_31.y = vertex_unnamed_296.xy.y;
					float3 vertex_unnamed_307 = vertex_unnamed_37.xxx * unity_ObjectToWorld__array[0].xyz;
					vertex_unnamed_108.x = vertex_unnamed_307.x;
					vertex_unnamed_108.y = vertex_unnamed_307.y;
					vertex_unnamed_108.z = vertex_unnamed_307.z;
					float3 vertex_unnamed_320 = vertex_unnamed_37.yyy * unity_ObjectToWorld__array[1].xyz;
					vertex_unnamed_314.x = vertex_unnamed_320.x;
					vertex_unnamed_314.y = vertex_unnamed_320.y;
					vertex_unnamed_314.z = vertex_unnamed_320.z;
					float4 vertex_unnamed_327 = vertex_unnamed_108;
					float3 vertex_unnamed_331 = vertex_unnamed_327.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_331.x;
					vertex_unnamed_108.y = vertex_unnamed_331.y;
					vertex_unnamed_108.z = vertex_unnamed_331.z;
					float3 vertex_unnamed_343 = vertex_unnamed_31.xxx * unity_ObjectToWorld__array[2].xyz;
					vertex_unnamed_314.x = vertex_unnamed_343.x;
					vertex_unnamed_314.y = vertex_unnamed_343.y;
					vertex_unnamed_314.z = vertex_unnamed_343.z;
					float4 vertex_unnamed_350 = vertex_unnamed_108;
					float3 vertex_unnamed_354 = vertex_unnamed_350.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_354.x;
					vertex_unnamed_108.y = vertex_unnamed_354.y;
					vertex_unnamed_108.z = vertex_unnamed_354.z;
					float4 vertex_unnamed_361 = vertex_unnamed_31;
					float3 vertex_unnamed_366 = vertex_unnamed_361.yyy * unity_ObjectToWorld__array[3].xyz;
					vertex_unnamed_31.x = vertex_unnamed_366.x;
					vertex_unnamed_31.y = vertex_unnamed_366.y;
					vertex_unnamed_31.w = vertex_unnamed_366.z;
					float4 vertex_unnamed_373 = vertex_unnamed_31;
					float3 vertex_unnamed_377 = vertex_unnamed_373.xyw + vertex_unnamed_108.xyz;
					vertex_unnamed_31.x = vertex_unnamed_377.x;
					vertex_unnamed_31.y = vertex_unnamed_377.y;
					vertex_unnamed_31.w = vertex_unnamed_377.z;
					float4 vertex_unnamed_384 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_384.xyw.x;
					vertex_unnamed_31.y = vertex_unnamed_384.xyw.y;
					vertex_unnamed_31.w = vertex_unnamed_384.xyw.z;
					float4 vertex_unnamed_392 = vertex_unnamed_31;
					float3 vertex_unnamed_394 = -vertex_unnamed_392.xyw;
					vertex_unnamed_31.x = vertex_unnamed_394.x;
					vertex_unnamed_31.y = vertex_unnamed_394.y;
					vertex_unnamed_31.w = vertex_unnamed_394.z;
					float4 vertex_unnamed_401 = vertex_unnamed_31;
					float3 vertex_unnamed_406 = vertex_unnamed_401.xyw + _WorldSpaceCameraPos;
					vertex_unnamed_31.x = vertex_unnamed_406.x;
					vertex_unnamed_31.y = vertex_unnamed_406.y;
					vertex_unnamed_31.w = vertex_unnamed_406.z;
					float4 vertex_unnamed_413 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_413.xyw.x;
					vertex_unnamed_31.y = vertex_unnamed_413.xyw.y;
					vertex_unnamed_31.w = vertex_unnamed_413.xyw.z;
					vertex_unnamed_149.x = dot(vertex_unnamed_31.xyw, vertex_unnamed_31.xyw);
					vertex_unnamed_149.x = rsqrt(vertex_unnamed_149.x);
					float4 vertex_unnamed_431 = vertex_unnamed_31;
					float3 vertex_unnamed_435 = vertex_unnamed_431.xyw * vertex_unnamed_149.xxx;
					vertex_unnamed_31.x = vertex_unnamed_435.x;
					vertex_unnamed_31.y = vertex_unnamed_435.y;
					vertex_unnamed_31.w = vertex_unnamed_435.z;
					vertex_unnamed_31.x = dot(vertex_unnamed_75.xyz, vertex_unnamed_31.xyw);
					vertex_unnamed_448 = -vertex_unnamed_31.x;
					vertex_unnamed_31.x = max(vertex_unnamed_448, vertex_unnamed_31.x);
					vertex_unnamed_448 = -vertex_unnamed_140.x;
					vertex_unnamed_448 = vertex_unnamed_174 + vertex_unnamed_448;
					vertex_unnamed_31.x = vertex_unnamed_448 * vertex_unnamed_31.x;
					vertex_unnamed_174 = vertex_unnamed_31.x + vertex_unnamed_140.x;
				}
				vertex_unnamed_31.x = -_WeightNormal;
				vertex_unnamed_31.x += _WeightBold;
				vertex_unnamed_9.x *= vertex_unnamed_31.x;
				vertex_unnamed_9.x += _WeightNormal;
				vertex_unnamed_9.x /= 4.0f;
				vertex_unnamed_9.x += _FaceDilate;
				vertex_unnamed_9.x *= _ScaleRatioA;
				vertex_unnamed_9.x *= 0.5f;
				vertex_unnamed_31.x = 1.0f;
				vertex_unnamed_448 = _OutlineSoftness * _ScaleRatioA;
				vertex_unnamed_448 = vertex_unnamed_174 * vertex_unnamed_448;
				vertex_unnamed_31.x = vertex_unnamed_448 + vertex_unnamed_31.x;
				vertex_unnamed_31.x = vertex_unnamed_174 / vertex_unnamed_31.x;
				vertex_unnamed_9.x = -vertex_unnamed_9.x;
				vertex_unnamed_9.x += 0.5f;
				vertex_unnamed_9.x = vertex_unnamed_31.x * vertex_unnamed_9.x;
				vertex_unnamed_174 = -0.5f;
				vertex_unnamed_196 = vertex_unnamed_174 + vertex_unnamed_9.x;
				vertex_unnamed_9.x = _OutlineWidth * _ScaleRatioA;
				vertex_unnamed_9.x *= 0.5f;
				vertex_unnamed_9.x = vertex_unnamed_31.x * vertex_unnamed_9.x;
				int4 vertex_unnamed_574 = _UIVertexColorAlwaysGammaSpace.xxxx;
				vertex_unnamed_568 = any(bool4(int4(0, 0, 0, 0).x != vertex_unnamed_574.x, int4(0, 0, 0, 0).y != vertex_unnamed_574.y, int4(0, 0, 0, 0).z != vertex_unnamed_574.z, int4(0, 0, 0, 0).w != vertex_unnamed_574.w));
				vertex_unnamed_579 = 0;
				vertex_unnamed_579 = ~vertex_unnamed_579;
				vertex_unnamed_582 = vertex_unnamed_568 ? vertex_unnamed_579 : 0;
				if (vertex_unnamed_582 != 0)
				{
					vertex_unnamed_75.x = vertex_input_3.xyz.x;
					vertex_unnamed_75.y = vertex_input_3.xyz.y;
					vertex_unnamed_75.z = vertex_input_3.xyz.z;
					vertex_unnamed_108.x = 0.084971003234386444091796875f;
					vertex_unnamed_108.y = 0.084971003234386444091796875f;
					vertex_unnamed_108.z = 0.084971003234386444091796875f;
					float4 vertex_unnamed_605 = vertex_unnamed_108;
					float3 vertex_unnamed_607 = vertex_unnamed_75.xyz * vertex_unnamed_605.xyz;
					vertex_unnamed_108.x = vertex_unnamed_607.x;
					vertex_unnamed_108.y = vertex_unnamed_607.y;
					vertex_unnamed_108.z = vertex_unnamed_607.z;
					vertex_unnamed_314.x = 0.0001630290062166750431060791015625f;
					vertex_unnamed_314.y = 0.0001630290062166750431060791015625f;
					vertex_unnamed_314.z = 0.0001630290062166750431060791015625f;
					float4 vertex_unnamed_618 = vertex_unnamed_314;
					float3 vertex_unnamed_620 = -vertex_unnamed_618.xyz;
					vertex_unnamed_314.x = vertex_unnamed_620.x;
					vertex_unnamed_314.y = vertex_unnamed_620.y;
					vertex_unnamed_314.z = vertex_unnamed_620.z;
					float4 vertex_unnamed_627 = vertex_unnamed_108;
					float3 vertex_unnamed_631 = vertex_unnamed_627.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_631.x;
					vertex_unnamed_108.y = vertex_unnamed_631.y;
					vertex_unnamed_108.z = vertex_unnamed_631.z;
					vertex_unnamed_314.x = 0.26588499546051025390625f;
					vertex_unnamed_314.y = 0.26588499546051025390625f;
					vertex_unnamed_314.z = 0.26588499546051025390625f;
					float4 vertex_unnamed_644 = vertex_unnamed_314;
					float3 vertex_unnamed_646 = vertex_unnamed_75.xyz * vertex_unnamed_644.xyz;
					vertex_unnamed_314.x = vertex_unnamed_646.x;
					vertex_unnamed_314.y = vertex_unnamed_646.y;
					vertex_unnamed_314.z = vertex_unnamed_646.z;
					vertex_unnamed_653.x = 0.736584007740020751953125f;
					vertex_unnamed_653.y = 0.736584007740020751953125f;
					vertex_unnamed_653.z = 0.736584007740020751953125f;
					float4 vertex_unnamed_658 = vertex_unnamed_314;
					float3 vertex_unnamed_662 = vertex_unnamed_658.xyz + vertex_unnamed_653.xyz;
					vertex_unnamed_314.x = vertex_unnamed_662.x;
					vertex_unnamed_314.y = vertex_unnamed_662.y;
					vertex_unnamed_314.z = vertex_unnamed_662.z;
					float4 vertex_unnamed_671 = vertex_unnamed_314;
					float3 vertex_unnamed_673 = vertex_unnamed_75.xyz * vertex_unnamed_671.xyz;
					vertex_unnamed_314.x = vertex_unnamed_673.x;
					vertex_unnamed_314.y = vertex_unnamed_673.y;
					vertex_unnamed_314.z = vertex_unnamed_673.z;
					vertex_unnamed_653.x = 0.00980184040963649749755859375f;
					vertex_unnamed_653.y = 0.00980184040963649749755859375f;
					vertex_unnamed_653.z = 0.00980184040963649749755859375f;
					float4 vertex_unnamed_684 = vertex_unnamed_653;
					float3 vertex_unnamed_686 = -vertex_unnamed_684.xyz;
					vertex_unnamed_653.x = vertex_unnamed_686.x;
					vertex_unnamed_653.y = vertex_unnamed_686.y;
					vertex_unnamed_653.z = vertex_unnamed_686.z;
					float4 vertex_unnamed_693 = vertex_unnamed_314;
					float3 vertex_unnamed_697 = vertex_unnamed_693.xyz + vertex_unnamed_653.xyz;
					vertex_unnamed_314.x = vertex_unnamed_697.x;
					vertex_unnamed_314.y = vertex_unnamed_697.y;
					vertex_unnamed_314.z = vertex_unnamed_697.z;
					float4 vertex_unnamed_706 = vertex_unnamed_314;
					float3 vertex_unnamed_708 = vertex_unnamed_75.xyz * vertex_unnamed_706.xyz;
					vertex_unnamed_314.x = vertex_unnamed_708.x;
					vertex_unnamed_314.y = vertex_unnamed_708.y;
					vertex_unnamed_314.z = vertex_unnamed_708.z;
					vertex_unnamed_653.x = 0.0031969700939953327178955078125f;
					vertex_unnamed_653.y = 0.0031969700939953327178955078125f;
					vertex_unnamed_653.z = 0.0031969700939953327178955078125f;
					float4 vertex_unnamed_719 = vertex_unnamed_314;
					float3 vertex_unnamed_723 = vertex_unnamed_719.xyz + vertex_unnamed_653.xyz;
					vertex_unnamed_314.x = vertex_unnamed_723.x;
					vertex_unnamed_314.y = vertex_unnamed_723.y;
					vertex_unnamed_314.z = vertex_unnamed_723.z;
					vertex_unnamed_653.x = 0.07254900038242340087890625f;
					vertex_unnamed_653.y = 0.07254900038242340087890625f;
					vertex_unnamed_653.z = 0.07254900038242340087890625f;
					vertex_unnamed_736 = bool4(vertex_unnamed_75.xyzx.x < vertex_unnamed_653.xyzx.x, vertex_unnamed_75.xyzx.y < vertex_unnamed_653.xyzx.y, vertex_unnamed_75.xyzx.z < vertex_unnamed_653.xyzx.z, vertex_unnamed_75.xyzx.w < vertex_unnamed_653.xyzx.w).xyz;
					float vertex_unnamed_746;
					if (vertex_unnamed_736.x)
					{
						vertex_unnamed_746 = vertex_unnamed_108.x;
					}
					else
					{
						vertex_unnamed_746 = vertex_unnamed_314.x;
					}
					vertex_unnamed_75.x = vertex_unnamed_746;
					float vertex_unnamed_758;
					if (vertex_unnamed_736.y)
					{
						vertex_unnamed_758 = vertex_unnamed_108.y;
					}
					else
					{
						vertex_unnamed_758 = vertex_unnamed_314.y;
					}
					vertex_unnamed_75.y = vertex_unnamed_758;
					float vertex_unnamed_770;
					if (vertex_unnamed_736.z)
					{
						vertex_unnamed_770 = vertex_unnamed_108.z;
					}
					else
					{
						vertex_unnamed_770 = vertex_unnamed_314.z;
					}
					vertex_unnamed_75.z = vertex_unnamed_770;
					float4 vertex_unnamed_780 = vertex_unnamed_75;
					vertex_unnamed_75.x = vertex_unnamed_780.xyz.x;
					vertex_unnamed_75.y = vertex_unnamed_780.xyz.y;
					vertex_unnamed_75.z = vertex_unnamed_780.xyz.z;
				}
				else
				{
					vertex_unnamed_75.x = vertex_input_3.xyz.x;
					vertex_unnamed_75.y = vertex_input_3.xyz.y;
					vertex_unnamed_75.z = vertex_input_3.xyz.z;
				}
				vertex_unnamed_75.w = vertex_input_3.w;
				vertex_unnamed_108 = vertex_unnamed_75 * _FaceColor;
				float4 vertex_unnamed_804 = vertex_unnamed_108;
				float4 vertex_unnamed_806 = vertex_unnamed_108;
				float3 vertex_unnamed_808 = vertex_unnamed_804.www * vertex_unnamed_806.xyz;
				vertex_unnamed_108.x = vertex_unnamed_808.x;
				vertex_unnamed_108.y = vertex_unnamed_808.y;
				vertex_unnamed_108.z = vertex_unnamed_808.z;
				vertex_unnamed_314 = _OutlineColor.wxyz;
				vertex_unnamed_75.w *= vertex_unnamed_314.x;
				float4 vertex_unnamed_824 = vertex_unnamed_75;
				float3 vertex_unnamed_828 = vertex_unnamed_824.www * vertex_unnamed_314.yzw;
				vertex_unnamed_75.x = vertex_unnamed_828.x;
				vertex_unnamed_75.y = vertex_unnamed_828.y;
				vertex_unnamed_75.z = vertex_unnamed_828.z;
				vertex_unnamed_174 = 2.0f;
				vertex_unnamed_174 *= vertex_unnamed_9.x;
				vertex_unnamed_174 = min(vertex_unnamed_174, 1.0f);
				vertex_unnamed_174 = sqrt(vertex_unnamed_174);
				vertex_unnamed_314 = -vertex_unnamed_108;
				vertex_unnamed_75 += vertex_unnamed_314;
				vertex_unnamed_75 = vertex_unnamed_174.xxxx * vertex_unnamed_75;
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_314 = max(_ClipRect, (-20000000000.0f).xxxx);
				vertex_unnamed_314 = min(vertex_unnamed_314, 20000000000.0f.xxxx);
				vertex_unnamed_149 = -vertex_unnamed_314.xy;
				vertex_unnamed_149 += vertex_unnamed_37.xy;
				float2 vertex_unnamed_874 = -vertex_unnamed_314.xy;
				vertex_unnamed_653.x = vertex_unnamed_874.x;
				vertex_unnamed_653.y = vertex_unnamed_874.y;
				float4 vertex_unnamed_881 = vertex_unnamed_653;
				float2 vertex_unnamed_883 = vertex_unnamed_314.zw + vertex_unnamed_881.xy;
				vertex_unnamed_653.x = vertex_unnamed_883.x;
				vertex_unnamed_653.y = vertex_unnamed_883.y;
				vertex_unnamed_888 = vertex_unnamed_149 / vertex_unnamed_653.xy;
				vertex_unnamed_62 = vertex_unnamed_62;
				float4 vertex_unnamed_894 = vertex_unnamed_108;
				vertex_unnamed_108.x = vertex_unnamed_894.xyz.x;
				vertex_unnamed_108.y = vertex_unnamed_894.xyz.y;
				vertex_unnamed_108.z = vertex_unnamed_894.xyz.z;
				vertex_unnamed_108.w = vertex_unnamed_108.w;
				vertex_unnamed_75 = vertex_unnamed_75;
				vertex_unnamed_653.x = vertex_input_0.xy.x;
				vertex_unnamed_653.y = vertex_input_0.xy.y;
				vertex_unnamed_653.z = vertex_unnamed_888.x;
				vertex_unnamed_653.w = vertex_unnamed_888.y;
				vertex_unnamed_174 = -vertex_unnamed_9.x;
				vertex_unnamed_31.y = vertex_unnamed_174 + vertex_unnamed_196;
				vertex_unnamed_31.z = vertex_unnamed_9.x + vertex_unnamed_196;
				vertex_unnamed_31.x = vertex_unnamed_31.x;
				vertex_unnamed_31.w = vertex_unnamed_196;
				vertex_unnamed_149.x = max(_MaskSoftnessX, _UIMaskSoftnessX);
				vertex_unnamed_149.y = max(_MaskSoftnessY, _UIMaskSoftnessY);
				vertex_unnamed_9.x = 2.0f;
				vertex_unnamed_9.w = 2.0f;
				float4 vertex_unnamed_951 = vertex_unnamed_9;
				float2 vertex_unnamed_955 = vertex_unnamed_951.xw * vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_955.x;
				vertex_unnamed_9.w = vertex_unnamed_955.y;
				float2 vertex_unnamed_962 = -vertex_unnamed_314.xy;
				vertex_unnamed_37.x = vertex_unnamed_962.x;
				vertex_unnamed_37.y = vertex_unnamed_962.y;
				float4 vertex_unnamed_967 = vertex_unnamed_9;
				float2 vertex_unnamed_971 = vertex_unnamed_967.xw + vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_971.x;
				vertex_unnamed_9.w = vertex_unnamed_971.y;
				float2 vertex_unnamed_978 = -vertex_unnamed_314.zw;
				vertex_unnamed_37.x = vertex_unnamed_978.x;
				vertex_unnamed_37.y = vertex_unnamed_978.y;
				float2 vertex_unnamed_987 = vertex_unnamed_9.xw + vertex_unnamed_37.xy;
				vertex_unnamed_314.x = vertex_unnamed_987.x;
				vertex_unnamed_314.y = vertex_unnamed_987.y;
				vertex_unnamed_9.x = 0.25f;
				vertex_unnamed_9.w = 0.25f;
				float4 vertex_unnamed_996 = vertex_unnamed_9;
				float2 vertex_unnamed_998 = vertex_unnamed_149 * vertex_unnamed_996.xw;
				vertex_unnamed_9.x = vertex_unnamed_998.x;
				vertex_unnamed_9.w = vertex_unnamed_998.y;
				float4 vertex_unnamed_1004 = vertex_unnamed_9;
				float2 vertex_unnamed_1006 = vertex_unnamed_137 + vertex_unnamed_1004.xw;
				vertex_unnamed_9.x = vertex_unnamed_1006.x;
				vertex_unnamed_9.y = vertex_unnamed_1006.y;
				float2 vertex_unnamed_1014 = 0.25f.xx / vertex_unnamed_9.xy;
				vertex_unnamed_314.z = vertex_unnamed_1014.x;
				vertex_unnamed_314.w = vertex_unnamed_1014.y;
				gl_Position = vertex_unnamed_62;
				vertex_output_0 = vertex_unnamed_108;
				vertex_output_1 = vertex_unnamed_75;
				vertex_output_2 = vertex_unnamed_653;
				vertex_output_3 = vertex_unnamed_31;
				vertex_output_4 = vertex_unnamed_314;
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

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vertex_input_2 = stage_input.vertex_input_2;
				vertex_input_3 = stage_input.vertex_input_3;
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


			float4 _ClipRect;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float4 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_input_2;
			static float4 fragment_input_3;
			static float4 fragment_input_4;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_2 : COLOR1; // vs_COLOR1
				float4 fragment_input_3 : COLOR0; // vs_COLOR0
				float4 fragment_input_4 : TEXCOORD2; // vs_TEXCOORD2
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float fragment_unnamed_36;
			static float4 fragment_unnamed_51;
			static float2 fragment_unnamed_106;
			static bool fragment_unnamed_175;
			static int fragment_unnamed_181;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0.xy);
				fragment_unnamed_9.x = fragment_input_1.x;
				fragment_unnamed_9.x *= fragment_unnamed_9.w;
				fragment_unnamed_36 = -fragment_input_1.z;
				fragment_unnamed_36 += fragment_unnamed_9.x;
				fragment_unnamed_36 = max(fragment_unnamed_36, 0.0f);
				fragment_unnamed_36 = min(fragment_unnamed_36, 1.0f);
				fragment_unnamed_51 = -fragment_input_2;
				fragment_unnamed_51 += fragment_input_3;
				fragment_unnamed_51 = fragment_unnamed_36.xxxx * fragment_unnamed_51;
				fragment_unnamed_51 += fragment_input_2;
				fragment_unnamed_36 = -fragment_input_1.y;
				fragment_unnamed_9.x = fragment_unnamed_36 + fragment_unnamed_9.x;
				fragment_unnamed_9.x = max(fragment_unnamed_9.x, 0.0f);
				fragment_unnamed_9.x = min(fragment_unnamed_9.x, 1.0f);
				fragment_unnamed_9 = fragment_unnamed_9.xxxx * fragment_unnamed_51;
				float2 fragment_unnamed_91 = -_ClipRect.xy;
				fragment_unnamed_51.x = fragment_unnamed_91.x;
				fragment_unnamed_51.y = fragment_unnamed_91.y;
				float4 fragment_unnamed_96 = fragment_unnamed_51;
				float2 fragment_unnamed_100 = fragment_unnamed_96.xy + _ClipRect.zw;
				fragment_unnamed_51.x = fragment_unnamed_100.x;
				fragment_unnamed_51.y = fragment_unnamed_100.y;
				fragment_unnamed_106 = -fragment_input_4.xy;
				fragment_unnamed_106 = max(fragment_unnamed_106, fragment_input_4.xy);
				fragment_unnamed_106 = -fragment_unnamed_106;
				float4 fragment_unnamed_118 = fragment_unnamed_51;
				float2 fragment_unnamed_120 = fragment_unnamed_106 + fragment_unnamed_118.xy;
				fragment_unnamed_51.x = fragment_unnamed_120.x;
				fragment_unnamed_51.y = fragment_unnamed_120.y;
				fragment_unnamed_106 = fragment_input_4.zw;
				float4 fragment_unnamed_128 = fragment_unnamed_51;
				float2 fragment_unnamed_130 = fragment_unnamed_106 * fragment_unnamed_128.xy;
				fragment_unnamed_51.x = fragment_unnamed_130.x;
				fragment_unnamed_51.y = fragment_unnamed_130.y;
				float4 fragment_unnamed_135 = fragment_unnamed_51;
				float2 fragment_unnamed_138 = max(fragment_unnamed_135.xy, 0.0f.xx);
				fragment_unnamed_51.x = fragment_unnamed_138.x;
				fragment_unnamed_51.y = fragment_unnamed_138.y;
				float4 fragment_unnamed_143 = fragment_unnamed_51;
				float2 fragment_unnamed_146 = min(fragment_unnamed_143.xy, 1.0f.xx);
				fragment_unnamed_51.x = fragment_unnamed_146.x;
				fragment_unnamed_51.y = fragment_unnamed_146.y;
				fragment_unnamed_51.x = fragment_unnamed_51.y * fragment_unnamed_51.x;
				fragment_unnamed_9 *= fragment_unnamed_51.xxxx;
				fragment_unnamed_51.x = 0.001000000047497451305389404296875f;
				fragment_unnamed_51.x = -fragment_unnamed_51.x;
				fragment_unnamed_51.x = fragment_unnamed_9.w + fragment_unnamed_51.x;
				fragment_unnamed_175 = fragment_unnamed_51.x < 0.0f;
				fragment_unnamed_181 = fragment_unnamed_175 ? (-1) : 0;
				if (fragment_unnamed_181 != 0)
				{
					discard;
				}
				fragment_output_0 = fragment_unnamed_9;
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

			#endif // defined(OUTLINE_ON) && defined(UNITY_UI_ALPHACLIP) && defined(UNITY_UI_CLIP_RECT) && !defined(UNDERLAY_ON)


			#if defined(UNDERLAY_ON) && defined(UNITY_UI_ALPHACLIP) && defined(UNITY_UI_CLIP_RECT) && !defined(OUTLINE_ON)

			float _VertexOffsetX;
			float _VertexOffsetY;
			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 _ScreenParams;
			float4x4 glstate_matrix_projection; // hlslcc_mtx4x4glstate_matrix_projection
			float _ScaleX;
			float _ScaleY;
			float _GradientScale;
			float _Sharpness;
			float _PerspectiveFilter;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float3 _WorldSpaceCameraPos;
			float _WeightNormal;
			float _WeightBold;
			float _FaceDilate;
			float _ScaleRatioA;
			float _OutlineSoftness;
			float _OutlineWidth;
			int _UIVertexColorAlwaysGammaSpace;
			float4 _FaceColor;
			float4 _OutlineColor;
			float _UnderlaySoftness;
			float _ScaleRatioC;
			float _UnderlayDilate;
			float _UnderlayOffsetX;
			float _TextureWidth;
			float _UnderlayOffsetY;
			float _TextureHeight;
			float4 _ClipRect;
			float _MaskSoftnessX;
			float _UIMaskSoftnessX;
			float _MaskSoftnessY;
			float _UIMaskSoftnessY;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 glstate_matrix_projection__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_input_1;
			static float3 vertex_input_2;
			static float4 vertex_input_3;
			static float4 vertex_output_0;
			static float4 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_output_4;
			static float4 vertex_output_5;
			static float2 vertex_output_6;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : TEXCOORD0; // in_TEXCOORD0
				float4 vertex_input_1 : POSITION0; // in_POSITION0
				float3 vertex_input_2 : NORMAL0; // in_NORMAL0
				float4 vertex_input_3 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float4 vertex_output_1 : COLOR1; // vs_COLOR1
				float4 vertex_output_2 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_3 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD3; // vs_TEXCOORD3
				float2 vertex_output_6 : TEXCOORD4; // vs_TEXCOORD4
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static bool vertex_unnamed_17;
			static float4 vertex_unnamed_31;
			static float3 vertex_unnamed_37;
			static float vertex_unnamed_46;
			static float4 vertex_unnamed_62;
			static float4 vertex_unnamed_75;
			static float4 vertex_unnamed_108;
			static float2 vertex_unnamed_137;
			static float2 vertex_unnamed_140;
			static float2 vertex_unnamed_149;
			static float vertex_unnamed_174;
			static float vertex_unnamed_196;
			static bool vertex_unnamed_211;
			static float4 vertex_unnamed_314;
			static float vertex_unnamed_448;
			static float vertex_unnamed_549;
			static bool vertex_unnamed_570;
			static int vertex_unnamed_581;
			static int vertex_unnamed_584;
			static float3 vertex_unnamed_655;
			static bool3 vertex_unnamed_728;
			static float vertex_unnamed_896;
			static float vertex_unnamed_935;
			static float4 vertex_unnamed_946;
			static float2 vertex_unnamed_972;
			static float2 vertex_unnamed_980;
			static float4 vertex_unnamed_998;

			void vert_main()
			{
				vertex_unnamed_9.x = 0.0f;
				vertex_unnamed_17 = vertex_unnamed_9.x >= vertex_input_0.w;
				vertex_unnamed_9.x = float(vertex_unnamed_17);
				vertex_unnamed_31 = vertex_input_1.zwxy;
				vertex_unnamed_37.x = vertex_unnamed_31.z + _VertexOffsetX;
				vertex_unnamed_46 = vertex_unnamed_31.w + _VertexOffsetY;
				vertex_unnamed_37.x = vertex_unnamed_37.x;
				vertex_unnamed_37.y = vertex_unnamed_46;
				vertex_unnamed_37.z = vertex_unnamed_31.x;
				vertex_unnamed_37 = vertex_unnamed_37;
				vertex_unnamed_62 = vertex_unnamed_37.xxxx * unity_ObjectToWorld__array[0];
				vertex_unnamed_75 = vertex_unnamed_37.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = vertex_unnamed_37.zzzz * unity_ObjectToWorld__array[2];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = unity_ObjectToWorld__array[3] * 1.0f.xxxx;
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = vertex_unnamed_62.xxxx * unity_MatrixVP__array[0];
				vertex_unnamed_108 = vertex_unnamed_62.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_108 = vertex_unnamed_62.zzzz * unity_MatrixVP__array[2];
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_62 = vertex_unnamed_62.wwww * unity_MatrixVP__array[3];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_62 = vertex_unnamed_62;
				vertex_unnamed_62 = vertex_unnamed_62;
				vertex_unnamed_137 = vertex_unnamed_62.ww;
				vertex_unnamed_140 = _ScreenParams.xx * glstate_matrix_projection__array[0].xy;
				vertex_unnamed_149 = _ScreenParams.yy * glstate_matrix_projection__array[1].xy;
				vertex_unnamed_140 += vertex_unnamed_149;
				vertex_unnamed_149 = -vertex_unnamed_140;
				vertex_unnamed_140 = max(vertex_unnamed_140, vertex_unnamed_149);
				vertex_unnamed_140 *= float2(_ScaleX, _ScaleY);
				vertex_unnamed_137 /= vertex_unnamed_140;
				vertex_unnamed_174 = dot(vertex_unnamed_137, vertex_unnamed_137);
				vertex_unnamed_174 = rsqrt(vertex_unnamed_174);
				vertex_unnamed_140.x = -vertex_input_0.w;
				vertex_unnamed_140.x = max(vertex_unnamed_140.x, vertex_input_0.w);
				vertex_unnamed_140.x *= _GradientScale;
				vertex_unnamed_196 = 1.0f;
				vertex_unnamed_196 += _Sharpness;
				vertex_unnamed_140.x = vertex_unnamed_196 * vertex_unnamed_140.x;
				vertex_unnamed_174 *= vertex_unnamed_140.x;
				vertex_unnamed_140.x = 0.0f;
				vertex_unnamed_211 = vertex_unnamed_140.x == glstate_matrix_projection__array[3].w;
				if (vertex_unnamed_211)
				{
					vertex_unnamed_140.x = -vertex_unnamed_174;
					vertex_unnamed_140.x = max(vertex_unnamed_174, vertex_unnamed_140.x);
					vertex_unnamed_196 = 1.0f;
					vertex_unnamed_149.x = -_PerspectiveFilter;
					vertex_unnamed_196 += vertex_unnamed_149.x;
					vertex_unnamed_140.x = vertex_unnamed_196 * vertex_unnamed_140.x;
					vertex_unnamed_75.x = vertex_input_2.x;
					vertex_unnamed_75.y = vertex_input_2.y;
					vertex_unnamed_75.z = vertex_input_2.z;
					vertex_unnamed_108.x = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[0].xyz);
					vertex_unnamed_108.y = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[1].xyz);
					vertex_unnamed_108.z = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[2].xyz);
					vertex_unnamed_196 = dot(vertex_unnamed_108.xyz, vertex_unnamed_108.xyz);
					vertex_unnamed_196 = rsqrt(vertex_unnamed_196);
					float3 vertex_unnamed_283 = vertex_unnamed_196.xxx * vertex_unnamed_108.xyz;
					vertex_unnamed_75.x = vertex_unnamed_283.x;
					vertex_unnamed_75.y = vertex_unnamed_283.y;
					vertex_unnamed_75.z = vertex_unnamed_283.z;
					vertex_unnamed_37.x = vertex_unnamed_37.x;
					vertex_unnamed_37.y = vertex_unnamed_37.y;
					float4 vertex_unnamed_296 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_296.xy.x;
					vertex_unnamed_31.y = vertex_unnamed_296.xy.y;
					float3 vertex_unnamed_307 = vertex_unnamed_37.xxx * unity_ObjectToWorld__array[0].xyz;
					vertex_unnamed_108.x = vertex_unnamed_307.x;
					vertex_unnamed_108.y = vertex_unnamed_307.y;
					vertex_unnamed_108.z = vertex_unnamed_307.z;
					float3 vertex_unnamed_320 = vertex_unnamed_37.yyy * unity_ObjectToWorld__array[1].xyz;
					vertex_unnamed_314.x = vertex_unnamed_320.x;
					vertex_unnamed_314.y = vertex_unnamed_320.y;
					vertex_unnamed_314.z = vertex_unnamed_320.z;
					float4 vertex_unnamed_327 = vertex_unnamed_108;
					float3 vertex_unnamed_331 = vertex_unnamed_327.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_331.x;
					vertex_unnamed_108.y = vertex_unnamed_331.y;
					vertex_unnamed_108.z = vertex_unnamed_331.z;
					float3 vertex_unnamed_343 = vertex_unnamed_31.xxx * unity_ObjectToWorld__array[2].xyz;
					vertex_unnamed_314.x = vertex_unnamed_343.x;
					vertex_unnamed_314.y = vertex_unnamed_343.y;
					vertex_unnamed_314.z = vertex_unnamed_343.z;
					float4 vertex_unnamed_350 = vertex_unnamed_108;
					float3 vertex_unnamed_354 = vertex_unnamed_350.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_354.x;
					vertex_unnamed_108.y = vertex_unnamed_354.y;
					vertex_unnamed_108.z = vertex_unnamed_354.z;
					float4 vertex_unnamed_361 = vertex_unnamed_31;
					float3 vertex_unnamed_366 = vertex_unnamed_361.yyy * unity_ObjectToWorld__array[3].xyz;
					vertex_unnamed_31.x = vertex_unnamed_366.x;
					vertex_unnamed_31.y = vertex_unnamed_366.y;
					vertex_unnamed_31.w = vertex_unnamed_366.z;
					float4 vertex_unnamed_373 = vertex_unnamed_31;
					float3 vertex_unnamed_377 = vertex_unnamed_373.xyw + vertex_unnamed_108.xyz;
					vertex_unnamed_31.x = vertex_unnamed_377.x;
					vertex_unnamed_31.y = vertex_unnamed_377.y;
					vertex_unnamed_31.w = vertex_unnamed_377.z;
					float4 vertex_unnamed_384 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_384.xyw.x;
					vertex_unnamed_31.y = vertex_unnamed_384.xyw.y;
					vertex_unnamed_31.w = vertex_unnamed_384.xyw.z;
					float4 vertex_unnamed_392 = vertex_unnamed_31;
					float3 vertex_unnamed_394 = -vertex_unnamed_392.xyw;
					vertex_unnamed_31.x = vertex_unnamed_394.x;
					vertex_unnamed_31.y = vertex_unnamed_394.y;
					vertex_unnamed_31.w = vertex_unnamed_394.z;
					float4 vertex_unnamed_401 = vertex_unnamed_31;
					float3 vertex_unnamed_406 = vertex_unnamed_401.xyw + _WorldSpaceCameraPos;
					vertex_unnamed_31.x = vertex_unnamed_406.x;
					vertex_unnamed_31.y = vertex_unnamed_406.y;
					vertex_unnamed_31.w = vertex_unnamed_406.z;
					float4 vertex_unnamed_413 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_413.xyw.x;
					vertex_unnamed_31.y = vertex_unnamed_413.xyw.y;
					vertex_unnamed_31.w = vertex_unnamed_413.xyw.z;
					vertex_unnamed_149.x = dot(vertex_unnamed_31.xyw, vertex_unnamed_31.xyw);
					vertex_unnamed_149.x = rsqrt(vertex_unnamed_149.x);
					float4 vertex_unnamed_431 = vertex_unnamed_31;
					float3 vertex_unnamed_435 = vertex_unnamed_431.xyw * vertex_unnamed_149.xxx;
					vertex_unnamed_31.x = vertex_unnamed_435.x;
					vertex_unnamed_31.y = vertex_unnamed_435.y;
					vertex_unnamed_31.w = vertex_unnamed_435.z;
					vertex_unnamed_31.x = dot(vertex_unnamed_75.xyz, vertex_unnamed_31.xyw);
					vertex_unnamed_448 = -vertex_unnamed_31.x;
					vertex_unnamed_31.x = max(vertex_unnamed_448, vertex_unnamed_31.x);
					vertex_unnamed_448 = -vertex_unnamed_140.x;
					vertex_unnamed_448 = vertex_unnamed_174 + vertex_unnamed_448;
					vertex_unnamed_31.x = vertex_unnamed_448 * vertex_unnamed_31.x;
					vertex_unnamed_174 = vertex_unnamed_31.x + vertex_unnamed_140.x;
				}
				vertex_unnamed_31.x = -_WeightNormal;
				vertex_unnamed_31.x += _WeightBold;
				vertex_unnamed_9.x *= vertex_unnamed_31.x;
				vertex_unnamed_9.x += _WeightNormal;
				vertex_unnamed_9.x /= 4.0f;
				vertex_unnamed_9.x += _FaceDilate;
				vertex_unnamed_9.x *= _ScaleRatioA;
				vertex_unnamed_9.x *= 0.5f;
				vertex_unnamed_174 = vertex_unnamed_174;
				vertex_unnamed_31.x = 1.0f;
				vertex_unnamed_448 = _OutlineSoftness * _ScaleRatioA;
				vertex_unnamed_448 = vertex_unnamed_174 * vertex_unnamed_448;
				vertex_unnamed_31.x = vertex_unnamed_448 + vertex_unnamed_31.x;
				vertex_unnamed_31.x = vertex_unnamed_174 / vertex_unnamed_31.x;
				vertex_unnamed_149.x = -vertex_unnamed_9.x;
				vertex_unnamed_149.x += 0.5f;
				vertex_unnamed_149.x = vertex_unnamed_31.x * vertex_unnamed_149.x;
				vertex_unnamed_549 = -0.5f;
				vertex_unnamed_196 = vertex_unnamed_549 + vertex_unnamed_149.x;
				vertex_unnamed_149.x = _OutlineWidth * _ScaleRatioA;
				vertex_unnamed_149.x *= 0.5f;
				vertex_unnamed_149.x = vertex_unnamed_31.x * vertex_unnamed_149.x;
				int4 vertex_unnamed_576 = _UIVertexColorAlwaysGammaSpace.xxxx;
				vertex_unnamed_570 = any(bool4(int4(0, 0, 0, 0).x != vertex_unnamed_576.x, int4(0, 0, 0, 0).y != vertex_unnamed_576.y, int4(0, 0, 0, 0).z != vertex_unnamed_576.z, int4(0, 0, 0, 0).w != vertex_unnamed_576.w));
				vertex_unnamed_581 = 0;
				vertex_unnamed_581 = ~vertex_unnamed_581;
				vertex_unnamed_584 = vertex_unnamed_570 ? vertex_unnamed_581 : 0;
				if (vertex_unnamed_584 != 0)
				{
					vertex_unnamed_75.x = vertex_input_3.xyz.x;
					vertex_unnamed_75.y = vertex_input_3.xyz.y;
					vertex_unnamed_75.z = vertex_input_3.xyz.z;
					vertex_unnamed_108.x = 0.084971003234386444091796875f;
					vertex_unnamed_108.y = 0.084971003234386444091796875f;
					vertex_unnamed_108.z = 0.084971003234386444091796875f;
					float4 vertex_unnamed_607 = vertex_unnamed_108;
					float3 vertex_unnamed_609 = vertex_unnamed_75.xyz * vertex_unnamed_607.xyz;
					vertex_unnamed_108.x = vertex_unnamed_609.x;
					vertex_unnamed_108.y = vertex_unnamed_609.y;
					vertex_unnamed_108.z = vertex_unnamed_609.z;
					vertex_unnamed_314.x = 0.0001630290062166750431060791015625f;
					vertex_unnamed_314.y = 0.0001630290062166750431060791015625f;
					vertex_unnamed_314.z = 0.0001630290062166750431060791015625f;
					float4 vertex_unnamed_620 = vertex_unnamed_314;
					float3 vertex_unnamed_622 = -vertex_unnamed_620.xyz;
					vertex_unnamed_314.x = vertex_unnamed_622.x;
					vertex_unnamed_314.y = vertex_unnamed_622.y;
					vertex_unnamed_314.z = vertex_unnamed_622.z;
					float4 vertex_unnamed_629 = vertex_unnamed_108;
					float3 vertex_unnamed_633 = vertex_unnamed_629.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_633.x;
					vertex_unnamed_108.y = vertex_unnamed_633.y;
					vertex_unnamed_108.z = vertex_unnamed_633.z;
					vertex_unnamed_314.x = 0.26588499546051025390625f;
					vertex_unnamed_314.y = 0.26588499546051025390625f;
					vertex_unnamed_314.z = 0.26588499546051025390625f;
					float4 vertex_unnamed_646 = vertex_unnamed_314;
					float3 vertex_unnamed_648 = vertex_unnamed_75.xyz * vertex_unnamed_646.xyz;
					vertex_unnamed_314.x = vertex_unnamed_648.x;
					vertex_unnamed_314.y = vertex_unnamed_648.y;
					vertex_unnamed_314.z = vertex_unnamed_648.z;
					vertex_unnamed_655.x = 0.736584007740020751953125f;
					vertex_unnamed_655.y = 0.736584007740020751953125f;
					vertex_unnamed_655.z = 0.736584007740020751953125f;
					float4 vertex_unnamed_660 = vertex_unnamed_314;
					float3 vertex_unnamed_663 = vertex_unnamed_660.xyz + vertex_unnamed_655;
					vertex_unnamed_314.x = vertex_unnamed_663.x;
					vertex_unnamed_314.y = vertex_unnamed_663.y;
					vertex_unnamed_314.z = vertex_unnamed_663.z;
					float4 vertex_unnamed_672 = vertex_unnamed_314;
					float3 vertex_unnamed_674 = vertex_unnamed_75.xyz * vertex_unnamed_672.xyz;
					vertex_unnamed_314.x = vertex_unnamed_674.x;
					vertex_unnamed_314.y = vertex_unnamed_674.y;
					vertex_unnamed_314.z = vertex_unnamed_674.z;
					vertex_unnamed_655.x = 0.00980184040963649749755859375f;
					vertex_unnamed_655.y = 0.00980184040963649749755859375f;
					vertex_unnamed_655.z = 0.00980184040963649749755859375f;
					vertex_unnamed_655 = -vertex_unnamed_655;
					float4 vertex_unnamed_687 = vertex_unnamed_314;
					float3 vertex_unnamed_690 = vertex_unnamed_687.xyz + vertex_unnamed_655;
					vertex_unnamed_314.x = vertex_unnamed_690.x;
					vertex_unnamed_314.y = vertex_unnamed_690.y;
					vertex_unnamed_314.z = vertex_unnamed_690.z;
					float4 vertex_unnamed_699 = vertex_unnamed_314;
					float3 vertex_unnamed_701 = vertex_unnamed_75.xyz * vertex_unnamed_699.xyz;
					vertex_unnamed_314.x = vertex_unnamed_701.x;
					vertex_unnamed_314.y = vertex_unnamed_701.y;
					vertex_unnamed_314.z = vertex_unnamed_701.z;
					vertex_unnamed_655.x = 0.0031969700939953327178955078125f;
					vertex_unnamed_655.y = 0.0031969700939953327178955078125f;
					vertex_unnamed_655.z = 0.0031969700939953327178955078125f;
					float4 vertex_unnamed_712 = vertex_unnamed_314;
					float3 vertex_unnamed_715 = vertex_unnamed_712.xyz + vertex_unnamed_655;
					vertex_unnamed_314.x = vertex_unnamed_715.x;
					vertex_unnamed_314.y = vertex_unnamed_715.y;
					vertex_unnamed_314.z = vertex_unnamed_715.z;
					vertex_unnamed_655.x = 0.07254900038242340087890625f;
					vertex_unnamed_655.y = 0.07254900038242340087890625f;
					vertex_unnamed_655.z = 0.07254900038242340087890625f;
					vertex_unnamed_728 = bool4(vertex_unnamed_75.xyzx.x < vertex_unnamed_655.xyzx.x, vertex_unnamed_75.xyzx.y < vertex_unnamed_655.xyzx.y, vertex_unnamed_75.xyzx.z < vertex_unnamed_655.xyzx.z, vertex_unnamed_75.xyzx.w < vertex_unnamed_655.xyzx.w).xyz;
					float vertex_unnamed_738;
					if (vertex_unnamed_728.x)
					{
						vertex_unnamed_738 = vertex_unnamed_108.x;
					}
					else
					{
						vertex_unnamed_738 = vertex_unnamed_314.x;
					}
					vertex_unnamed_75.x = vertex_unnamed_738;
					float vertex_unnamed_750;
					if (vertex_unnamed_728.y)
					{
						vertex_unnamed_750 = vertex_unnamed_108.y;
					}
					else
					{
						vertex_unnamed_750 = vertex_unnamed_314.y;
					}
					vertex_unnamed_75.y = vertex_unnamed_750;
					float vertex_unnamed_762;
					if (vertex_unnamed_728.z)
					{
						vertex_unnamed_762 = vertex_unnamed_108.z;
					}
					else
					{
						vertex_unnamed_762 = vertex_unnamed_314.z;
					}
					vertex_unnamed_75.z = vertex_unnamed_762;
					float4 vertex_unnamed_772 = vertex_unnamed_75;
					vertex_unnamed_75.x = vertex_unnamed_772.xyz.x;
					vertex_unnamed_75.y = vertex_unnamed_772.xyz.y;
					vertex_unnamed_75.z = vertex_unnamed_772.xyz.z;
				}
				else
				{
					vertex_unnamed_75.x = vertex_input_3.xyz.x;
					vertex_unnamed_75.y = vertex_input_3.xyz.y;
					vertex_unnamed_75.z = vertex_input_3.xyz.z;
				}
				vertex_unnamed_75.w = 1.0f;
				vertex_unnamed_108 = vertex_unnamed_75 * _FaceColor;
				float4 vertex_unnamed_794 = vertex_unnamed_108;
				float4 vertex_unnamed_796 = vertex_unnamed_108;
				float3 vertex_unnamed_798 = vertex_unnamed_794.www * vertex_unnamed_796.xyz;
				vertex_unnamed_108.x = vertex_unnamed_798.x;
				vertex_unnamed_108.y = vertex_unnamed_798.y;
				vertex_unnamed_108.z = vertex_unnamed_798.z;
				vertex_unnamed_314 = _OutlineColor.wxyz;
				vertex_unnamed_75.w *= vertex_unnamed_314.x;
				float4 vertex_unnamed_814 = vertex_unnamed_75;
				float3 vertex_unnamed_818 = vertex_unnamed_814.www * vertex_unnamed_314.yzw;
				vertex_unnamed_75.x = vertex_unnamed_818.x;
				vertex_unnamed_75.y = vertex_unnamed_818.y;
				vertex_unnamed_75.z = vertex_unnamed_818.z;
				vertex_unnamed_549 = 2.0f;
				vertex_unnamed_549 *= vertex_unnamed_149.x;
				vertex_unnamed_549 = min(vertex_unnamed_549, 1.0f);
				vertex_unnamed_549 = sqrt(vertex_unnamed_549);
				vertex_unnamed_314 = -vertex_unnamed_108;
				vertex_unnamed_75 += vertex_unnamed_314;
				vertex_unnamed_75 = vertex_unnamed_549.xxxx * vertex_unnamed_75;
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_549 = 1.0f;
				vertex_unnamed_314.x = _UnderlaySoftness * _ScaleRatioC;
				vertex_unnamed_314.x = vertex_unnamed_174 * vertex_unnamed_314.x;
				vertex_unnamed_549 += vertex_unnamed_314.x;
				vertex_unnamed_314.x = vertex_unnamed_174 / vertex_unnamed_549;
				vertex_unnamed_9.x = -vertex_unnamed_9.x;
				vertex_unnamed_9.x += 0.5f;
				vertex_unnamed_9.x = vertex_unnamed_314.x * vertex_unnamed_9.x;
				vertex_unnamed_174 = -0.5f;
				vertex_unnamed_9.x = vertex_unnamed_174 + vertex_unnamed_9.x;
				vertex_unnamed_174 = _UnderlayDilate * _ScaleRatioC;
				vertex_unnamed_174 *= 0.5f;
				vertex_unnamed_174 = vertex_unnamed_314.x * vertex_unnamed_174;
				vertex_unnamed_174 = -vertex_unnamed_174;
				vertex_unnamed_896 = vertex_unnamed_174 + vertex_unnamed_9.x;
				vertex_unnamed_9.x = _UnderlayOffsetX * _ScaleRatioC;
				vertex_unnamed_9.x = -vertex_unnamed_9.x;
				vertex_unnamed_9.x *= _GradientScale;
				vertex_unnamed_655.x = vertex_unnamed_9.x / _TextureWidth;
				vertex_unnamed_9.x = _UnderlayOffsetY * _ScaleRatioC;
				vertex_unnamed_9.x = -vertex_unnamed_9.x;
				vertex_unnamed_9.x *= _GradientScale;
				vertex_unnamed_935 = vertex_unnamed_9.x / _TextureHeight;
				vertex_unnamed_655.x = vertex_unnamed_655.x;
				vertex_unnamed_655.y = vertex_unnamed_935;
				vertex_unnamed_946 = max(_ClipRect, (-20000000000.0f).xxxx);
				vertex_unnamed_946 = min(vertex_unnamed_946, 20000000000.0f.xxxx);
				float2 vertex_unnamed_958 = -vertex_unnamed_946.xy;
				vertex_unnamed_9.x = vertex_unnamed_958.x;
				vertex_unnamed_9.w = vertex_unnamed_958.y;
				float4 vertex_unnamed_963 = vertex_unnamed_9;
				float2 vertex_unnamed_967 = vertex_unnamed_963.xw + vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_967.x;
				vertex_unnamed_9.w = vertex_unnamed_967.y;
				vertex_unnamed_972 = -vertex_unnamed_946.xy;
				vertex_unnamed_972 += vertex_unnamed_946.zw;
				vertex_unnamed_980 = vertex_unnamed_9.xw / vertex_unnamed_972;
				vertex_unnamed_62 = vertex_unnamed_62;
				float4 vertex_unnamed_986 = vertex_unnamed_108;
				vertex_unnamed_108.x = vertex_unnamed_986.xyz.x;
				vertex_unnamed_108.y = vertex_unnamed_986.xyz.y;
				vertex_unnamed_108.z = vertex_unnamed_986.xyz.z;
				vertex_unnamed_108.w = vertex_unnamed_108.w;
				vertex_unnamed_75 = vertex_unnamed_75;
				vertex_unnamed_998.x = vertex_input_0.xy.x;
				vertex_unnamed_998.y = vertex_input_0.xy.y;
				vertex_unnamed_998.z = vertex_unnamed_980.x;
				vertex_unnamed_998.w = vertex_unnamed_980.y;
				vertex_unnamed_9.x = -vertex_unnamed_149.x;
				vertex_unnamed_31.y = vertex_unnamed_9.x + vertex_unnamed_196;
				vertex_unnamed_31.z = vertex_unnamed_196 + vertex_unnamed_149.x;
				vertex_unnamed_31.x = vertex_unnamed_31.x;
				vertex_unnamed_31.w = vertex_unnamed_196;
				vertex_unnamed_149.x = max(_MaskSoftnessX, _UIMaskSoftnessX);
				vertex_unnamed_149.y = max(_MaskSoftnessY, _UIMaskSoftnessY);
				vertex_unnamed_9.x = 2.0f;
				vertex_unnamed_9.w = 2.0f;
				float4 vertex_unnamed_1046 = vertex_unnamed_9;
				float2 vertex_unnamed_1050 = vertex_unnamed_1046.xw * vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_1050.x;
				vertex_unnamed_9.w = vertex_unnamed_1050.y;
				float2 vertex_unnamed_1057 = -vertex_unnamed_946.xy;
				vertex_unnamed_37.x = vertex_unnamed_1057.x;
				vertex_unnamed_37.y = vertex_unnamed_1057.y;
				float4 vertex_unnamed_1062 = vertex_unnamed_9;
				float2 vertex_unnamed_1066 = vertex_unnamed_1062.xw + vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_1066.x;
				vertex_unnamed_9.w = vertex_unnamed_1066.y;
				float2 vertex_unnamed_1073 = -vertex_unnamed_946.zw;
				vertex_unnamed_37.x = vertex_unnamed_1073.x;
				vertex_unnamed_37.y = vertex_unnamed_1073.y;
				float2 vertex_unnamed_1082 = vertex_unnamed_9.xw + vertex_unnamed_37.xy;
				vertex_unnamed_946.x = vertex_unnamed_1082.x;
				vertex_unnamed_946.y = vertex_unnamed_1082.y;
				vertex_unnamed_9.x = 0.25f;
				vertex_unnamed_9.w = 0.25f;
				float4 vertex_unnamed_1091 = vertex_unnamed_9;
				float2 vertex_unnamed_1093 = vertex_unnamed_149 * vertex_unnamed_1091.xw;
				vertex_unnamed_9.x = vertex_unnamed_1093.x;
				vertex_unnamed_9.w = vertex_unnamed_1093.y;
				float4 vertex_unnamed_1099 = vertex_unnamed_9;
				float2 vertex_unnamed_1101 = vertex_unnamed_137 + vertex_unnamed_1099.xw;
				vertex_unnamed_9.x = vertex_unnamed_1101.x;
				vertex_unnamed_9.y = vertex_unnamed_1101.y;
				float2 vertex_unnamed_1109 = 0.25f.xx / vertex_unnamed_9.xy;
				vertex_unnamed_946.z = vertex_unnamed_1109.x;
				vertex_unnamed_946.w = vertex_unnamed_1109.y;
				float2 vertex_unnamed_1118 = vertex_unnamed_655.xy + vertex_input_0.xy;
				vertex_unnamed_9.x = vertex_unnamed_1118.x;
				vertex_unnamed_9.y = vertex_unnamed_1118.y;
				vertex_unnamed_9.z = vertex_input_3.w;
				vertex_unnamed_9.w = 0.0f;
				vertex_unnamed_314.x = vertex_unnamed_314.x;
				vertex_unnamed_314.y = vertex_unnamed_896;
				gl_Position = vertex_unnamed_62;
				vertex_output_0 = vertex_unnamed_108;
				vertex_output_1 = vertex_unnamed_75;
				vertex_output_2 = vertex_unnamed_998;
				vertex_output_3 = vertex_unnamed_31;
				vertex_output_4 = vertex_unnamed_946;
				vertex_output_5 = vertex_unnamed_9;
				vertex_output_6 = vertex_unnamed_314.xy;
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

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vertex_input_2 = stage_input.vertex_input_2;
				vertex_input_3 = stage_input.vertex_input_3;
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
				return stage_output;
			}


			float4 _UnderlayColor;
			float4 _ClipRect;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float4 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_input_2;
			static float4 fragment_input_3;
			static float2 fragment_input_4;
			static float4 fragment_input_5;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_2 : COLOR0; // vs_COLOR0
				float4 fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
				float2 fragment_input_4 : TEXCOORD4; // vs_TEXCOORD4
				float4 fragment_input_5 : TEXCOORD2; // vs_TEXCOORD2
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float fragment_unnamed_36;
			static float4 fragment_unnamed_60;
			static float4 fragment_unnamed_77;
			static float fragment_unnamed_98;
			static float fragment_unnamed_119;
			static float2 fragment_unnamed_152;
			static bool fragment_unnamed_225;
			static int fragment_unnamed_231;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0.xy);
				fragment_unnamed_9.x = fragment_input_1.x;
				fragment_unnamed_9.x *= fragment_unnamed_9.w;
				fragment_unnamed_36 = -fragment_input_1.w;
				fragment_unnamed_9.x = fragment_unnamed_36 + fragment_unnamed_9.x;
				fragment_unnamed_9.x = max(fragment_unnamed_9.x, 0.0f);
				fragment_unnamed_9.x = min(fragment_unnamed_9.x, 1.0f);
				fragment_unnamed_9 = fragment_unnamed_9.xxxx * fragment_input_2;
				fragment_unnamed_60 = _MainTex.Sample(sampler_MainTex, fragment_input_3.xy);
				fragment_unnamed_60.x = fragment_input_4.x;
				fragment_unnamed_60.x *= fragment_unnamed_60.w;
				float3 fragment_unnamed_85 = _UnderlayColor.www * _UnderlayColor.xyz;
				fragment_unnamed_77.x = fragment_unnamed_85.x;
				fragment_unnamed_77.y = fragment_unnamed_85.y;
				fragment_unnamed_77.z = fragment_unnamed_85.z;
				fragment_unnamed_77.w = _UnderlayColor.w;
				fragment_unnamed_98 = -fragment_input_4.y;
				fragment_unnamed_60.x = fragment_unnamed_98 + fragment_unnamed_60.x;
				fragment_unnamed_60.x = max(fragment_unnamed_60.x, 0.0f);
				fragment_unnamed_60 = min(fragment_unnamed_60.xxxx, 1.0f.xxxx);
				fragment_unnamed_60 *= fragment_unnamed_77;
				fragment_unnamed_77.x = 1.0f;
				fragment_unnamed_119 = -fragment_unnamed_9.w;
				fragment_unnamed_77 = fragment_unnamed_119.xxxx + fragment_unnamed_77.xxxx;
				fragment_unnamed_60 *= fragment_unnamed_77;
				fragment_unnamed_9 = fragment_unnamed_60 + fragment_unnamed_9;
				float2 fragment_unnamed_137 = -_ClipRect.xy;
				fragment_unnamed_60.x = fragment_unnamed_137.x;
				fragment_unnamed_60.y = fragment_unnamed_137.y;
				float4 fragment_unnamed_142 = fragment_unnamed_60;
				float2 fragment_unnamed_146 = fragment_unnamed_142.xy + _ClipRect.zw;
				fragment_unnamed_60.x = fragment_unnamed_146.x;
				fragment_unnamed_60.y = fragment_unnamed_146.y;
				fragment_unnamed_152 = -fragment_input_5.xy;
				fragment_unnamed_152 = max(fragment_unnamed_152, fragment_input_5.xy);
				fragment_unnamed_152 = -fragment_unnamed_152;
				float4 fragment_unnamed_164 = fragment_unnamed_60;
				float2 fragment_unnamed_166 = fragment_unnamed_152 + fragment_unnamed_164.xy;
				fragment_unnamed_60.x = fragment_unnamed_166.x;
				fragment_unnamed_60.y = fragment_unnamed_166.y;
				fragment_unnamed_152 = fragment_input_5.zw;
				float4 fragment_unnamed_174 = fragment_unnamed_60;
				float2 fragment_unnamed_176 = fragment_unnamed_152 * fragment_unnamed_174.xy;
				fragment_unnamed_60.x = fragment_unnamed_176.x;
				fragment_unnamed_60.y = fragment_unnamed_176.y;
				float4 fragment_unnamed_181 = fragment_unnamed_60;
				float2 fragment_unnamed_184 = max(fragment_unnamed_181.xy, 0.0f.xx);
				fragment_unnamed_60.x = fragment_unnamed_184.x;
				fragment_unnamed_60.y = fragment_unnamed_184.y;
				float4 fragment_unnamed_189 = fragment_unnamed_60;
				float2 fragment_unnamed_192 = min(fragment_unnamed_189.xy, 1.0f.xx);
				fragment_unnamed_60.x = fragment_unnamed_192.x;
				fragment_unnamed_60.y = fragment_unnamed_192.y;
				fragment_unnamed_60.x = fragment_unnamed_60.y * fragment_unnamed_60.x;
				fragment_unnamed_9 *= fragment_unnamed_60.xxxx;
				fragment_unnamed_9 *= fragment_input_3.zzzz;
				fragment_unnamed_60.x = 0.001000000047497451305389404296875f;
				fragment_unnamed_60.x = -fragment_unnamed_60.x;
				fragment_unnamed_60.x = fragment_unnamed_9.w + fragment_unnamed_60.x;
				fragment_unnamed_225 = fragment_unnamed_60.x < 0.0f;
				fragment_unnamed_231 = fragment_unnamed_225 ? (-1) : 0;
				if (fragment_unnamed_231 != 0)
				{
					discard;
				}
				fragment_output_0 = fragment_unnamed_9;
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

			#endif // defined(UNDERLAY_ON) && defined(UNITY_UI_ALPHACLIP) && defined(UNITY_UI_CLIP_RECT) && !defined(OUTLINE_ON)


			#if defined(OUTLINE_ON) && defined(UNDERLAY_ON) && defined(UNITY_UI_ALPHACLIP) && defined(UNITY_UI_CLIP_RECT)

			float _VertexOffsetX;
			float _VertexOffsetY;
			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 _ScreenParams;
			float4x4 glstate_matrix_projection; // hlslcc_mtx4x4glstate_matrix_projection
			float _ScaleX;
			float _ScaleY;
			float _GradientScale;
			float _Sharpness;
			float _PerspectiveFilter;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float3 _WorldSpaceCameraPos;
			float _WeightNormal;
			float _WeightBold;
			float _FaceDilate;
			float _ScaleRatioA;
			float _OutlineSoftness;
			float _OutlineWidth;
			int _UIVertexColorAlwaysGammaSpace;
			float4 _FaceColor;
			float4 _OutlineColor;
			float _UnderlaySoftness;
			float _ScaleRatioC;
			float _UnderlayDilate;
			float _UnderlayOffsetX;
			float _TextureWidth;
			float _UnderlayOffsetY;
			float _TextureHeight;
			float4 _ClipRect;
			float _MaskSoftnessX;
			float _UIMaskSoftnessX;
			float _MaskSoftnessY;
			float _UIMaskSoftnessY;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 glstate_matrix_projection__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float4 vertex_input_1;
			static float3 vertex_input_2;
			static float4 vertex_input_3;
			static float4 vertex_output_0;
			static float4 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_output_4;
			static float4 vertex_output_5;
			static float2 vertex_output_6;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : TEXCOORD0; // in_TEXCOORD0
				float4 vertex_input_1 : POSITION0; // in_POSITION0
				float3 vertex_input_2 : NORMAL0; // in_NORMAL0
				float4 vertex_input_3 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float4 vertex_output_0 : COLOR0; // vs_COLOR0
				float4 vertex_output_1 : COLOR1; // vs_COLOR1
				float4 vertex_output_2 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_3 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD3; // vs_TEXCOORD3
				float2 vertex_output_6 : TEXCOORD4; // vs_TEXCOORD4
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static bool vertex_unnamed_17;
			static float4 vertex_unnamed_31;
			static float3 vertex_unnamed_37;
			static float vertex_unnamed_46;
			static float4 vertex_unnamed_62;
			static float4 vertex_unnamed_75;
			static float4 vertex_unnamed_108;
			static float2 vertex_unnamed_137;
			static float2 vertex_unnamed_140;
			static float2 vertex_unnamed_149;
			static float vertex_unnamed_174;
			static float vertex_unnamed_196;
			static bool vertex_unnamed_211;
			static float4 vertex_unnamed_314;
			static float vertex_unnamed_448;
			static float vertex_unnamed_549;
			static bool vertex_unnamed_570;
			static int vertex_unnamed_581;
			static int vertex_unnamed_584;
			static float3 vertex_unnamed_655;
			static bool3 vertex_unnamed_728;
			static float vertex_unnamed_896;
			static float vertex_unnamed_935;
			static float4 vertex_unnamed_946;
			static float2 vertex_unnamed_972;
			static float2 vertex_unnamed_980;
			static float4 vertex_unnamed_998;

			void vert_main()
			{
				vertex_unnamed_9.x = 0.0f;
				vertex_unnamed_17 = vertex_unnamed_9.x >= vertex_input_0.w;
				vertex_unnamed_9.x = float(vertex_unnamed_17);
				vertex_unnamed_31 = vertex_input_1.zwxy;
				vertex_unnamed_37.x = vertex_unnamed_31.z + _VertexOffsetX;
				vertex_unnamed_46 = vertex_unnamed_31.w + _VertexOffsetY;
				vertex_unnamed_37.x = vertex_unnamed_37.x;
				vertex_unnamed_37.y = vertex_unnamed_46;
				vertex_unnamed_37.z = vertex_unnamed_31.x;
				vertex_unnamed_37 = vertex_unnamed_37;
				vertex_unnamed_62 = vertex_unnamed_37.xxxx * unity_ObjectToWorld__array[0];
				vertex_unnamed_75 = vertex_unnamed_37.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = vertex_unnamed_37.zzzz * unity_ObjectToWorld__array[2];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = unity_ObjectToWorld__array[3] * 1.0f.xxxx;
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_75 = vertex_unnamed_62.xxxx * unity_MatrixVP__array[0];
				vertex_unnamed_108 = vertex_unnamed_62.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_108 = vertex_unnamed_62.zzzz * unity_MatrixVP__array[2];
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_62 = vertex_unnamed_62.wwww * unity_MatrixVP__array[3];
				vertex_unnamed_62 += vertex_unnamed_75;
				vertex_unnamed_62 = vertex_unnamed_62;
				vertex_unnamed_62 = vertex_unnamed_62;
				vertex_unnamed_137 = vertex_unnamed_62.ww;
				vertex_unnamed_140 = _ScreenParams.xx * glstate_matrix_projection__array[0].xy;
				vertex_unnamed_149 = _ScreenParams.yy * glstate_matrix_projection__array[1].xy;
				vertex_unnamed_140 += vertex_unnamed_149;
				vertex_unnamed_149 = -vertex_unnamed_140;
				vertex_unnamed_140 = max(vertex_unnamed_140, vertex_unnamed_149);
				vertex_unnamed_140 *= float2(_ScaleX, _ScaleY);
				vertex_unnamed_137 /= vertex_unnamed_140;
				vertex_unnamed_174 = dot(vertex_unnamed_137, vertex_unnamed_137);
				vertex_unnamed_174 = rsqrt(vertex_unnamed_174);
				vertex_unnamed_140.x = -vertex_input_0.w;
				vertex_unnamed_140.x = max(vertex_unnamed_140.x, vertex_input_0.w);
				vertex_unnamed_140.x *= _GradientScale;
				vertex_unnamed_196 = 1.0f;
				vertex_unnamed_196 += _Sharpness;
				vertex_unnamed_140.x = vertex_unnamed_196 * vertex_unnamed_140.x;
				vertex_unnamed_174 *= vertex_unnamed_140.x;
				vertex_unnamed_140.x = 0.0f;
				vertex_unnamed_211 = vertex_unnamed_140.x == glstate_matrix_projection__array[3].w;
				if (vertex_unnamed_211)
				{
					vertex_unnamed_140.x = -vertex_unnamed_174;
					vertex_unnamed_140.x = max(vertex_unnamed_174, vertex_unnamed_140.x);
					vertex_unnamed_196 = 1.0f;
					vertex_unnamed_149.x = -_PerspectiveFilter;
					vertex_unnamed_196 += vertex_unnamed_149.x;
					vertex_unnamed_140.x = vertex_unnamed_196 * vertex_unnamed_140.x;
					vertex_unnamed_75.x = vertex_input_2.x;
					vertex_unnamed_75.y = vertex_input_2.y;
					vertex_unnamed_75.z = vertex_input_2.z;
					vertex_unnamed_108.x = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[0].xyz);
					vertex_unnamed_108.y = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[1].xyz);
					vertex_unnamed_108.z = dot(vertex_unnamed_75.xyz, unity_WorldToObject__array[2].xyz);
					vertex_unnamed_196 = dot(vertex_unnamed_108.xyz, vertex_unnamed_108.xyz);
					vertex_unnamed_196 = rsqrt(vertex_unnamed_196);
					float3 vertex_unnamed_283 = vertex_unnamed_196.xxx * vertex_unnamed_108.xyz;
					vertex_unnamed_75.x = vertex_unnamed_283.x;
					vertex_unnamed_75.y = vertex_unnamed_283.y;
					vertex_unnamed_75.z = vertex_unnamed_283.z;
					vertex_unnamed_37.x = vertex_unnamed_37.x;
					vertex_unnamed_37.y = vertex_unnamed_37.y;
					float4 vertex_unnamed_296 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_296.xy.x;
					vertex_unnamed_31.y = vertex_unnamed_296.xy.y;
					float3 vertex_unnamed_307 = vertex_unnamed_37.xxx * unity_ObjectToWorld__array[0].xyz;
					vertex_unnamed_108.x = vertex_unnamed_307.x;
					vertex_unnamed_108.y = vertex_unnamed_307.y;
					vertex_unnamed_108.z = vertex_unnamed_307.z;
					float3 vertex_unnamed_320 = vertex_unnamed_37.yyy * unity_ObjectToWorld__array[1].xyz;
					vertex_unnamed_314.x = vertex_unnamed_320.x;
					vertex_unnamed_314.y = vertex_unnamed_320.y;
					vertex_unnamed_314.z = vertex_unnamed_320.z;
					float4 vertex_unnamed_327 = vertex_unnamed_108;
					float3 vertex_unnamed_331 = vertex_unnamed_327.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_331.x;
					vertex_unnamed_108.y = vertex_unnamed_331.y;
					vertex_unnamed_108.z = vertex_unnamed_331.z;
					float3 vertex_unnamed_343 = vertex_unnamed_31.xxx * unity_ObjectToWorld__array[2].xyz;
					vertex_unnamed_314.x = vertex_unnamed_343.x;
					vertex_unnamed_314.y = vertex_unnamed_343.y;
					vertex_unnamed_314.z = vertex_unnamed_343.z;
					float4 vertex_unnamed_350 = vertex_unnamed_108;
					float3 vertex_unnamed_354 = vertex_unnamed_350.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_354.x;
					vertex_unnamed_108.y = vertex_unnamed_354.y;
					vertex_unnamed_108.z = vertex_unnamed_354.z;
					float4 vertex_unnamed_361 = vertex_unnamed_31;
					float3 vertex_unnamed_366 = vertex_unnamed_361.yyy * unity_ObjectToWorld__array[3].xyz;
					vertex_unnamed_31.x = vertex_unnamed_366.x;
					vertex_unnamed_31.y = vertex_unnamed_366.y;
					vertex_unnamed_31.w = vertex_unnamed_366.z;
					float4 vertex_unnamed_373 = vertex_unnamed_31;
					float3 vertex_unnamed_377 = vertex_unnamed_373.xyw + vertex_unnamed_108.xyz;
					vertex_unnamed_31.x = vertex_unnamed_377.x;
					vertex_unnamed_31.y = vertex_unnamed_377.y;
					vertex_unnamed_31.w = vertex_unnamed_377.z;
					float4 vertex_unnamed_384 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_384.xyw.x;
					vertex_unnamed_31.y = vertex_unnamed_384.xyw.y;
					vertex_unnamed_31.w = vertex_unnamed_384.xyw.z;
					float4 vertex_unnamed_392 = vertex_unnamed_31;
					float3 vertex_unnamed_394 = -vertex_unnamed_392.xyw;
					vertex_unnamed_31.x = vertex_unnamed_394.x;
					vertex_unnamed_31.y = vertex_unnamed_394.y;
					vertex_unnamed_31.w = vertex_unnamed_394.z;
					float4 vertex_unnamed_401 = vertex_unnamed_31;
					float3 vertex_unnamed_406 = vertex_unnamed_401.xyw + _WorldSpaceCameraPos;
					vertex_unnamed_31.x = vertex_unnamed_406.x;
					vertex_unnamed_31.y = vertex_unnamed_406.y;
					vertex_unnamed_31.w = vertex_unnamed_406.z;
					float4 vertex_unnamed_413 = vertex_unnamed_31;
					vertex_unnamed_31.x = vertex_unnamed_413.xyw.x;
					vertex_unnamed_31.y = vertex_unnamed_413.xyw.y;
					vertex_unnamed_31.w = vertex_unnamed_413.xyw.z;
					vertex_unnamed_149.x = dot(vertex_unnamed_31.xyw, vertex_unnamed_31.xyw);
					vertex_unnamed_149.x = rsqrt(vertex_unnamed_149.x);
					float4 vertex_unnamed_431 = vertex_unnamed_31;
					float3 vertex_unnamed_435 = vertex_unnamed_431.xyw * vertex_unnamed_149.xxx;
					vertex_unnamed_31.x = vertex_unnamed_435.x;
					vertex_unnamed_31.y = vertex_unnamed_435.y;
					vertex_unnamed_31.w = vertex_unnamed_435.z;
					vertex_unnamed_31.x = dot(vertex_unnamed_75.xyz, vertex_unnamed_31.xyw);
					vertex_unnamed_448 = -vertex_unnamed_31.x;
					vertex_unnamed_31.x = max(vertex_unnamed_448, vertex_unnamed_31.x);
					vertex_unnamed_448 = -vertex_unnamed_140.x;
					vertex_unnamed_448 = vertex_unnamed_174 + vertex_unnamed_448;
					vertex_unnamed_31.x = vertex_unnamed_448 * vertex_unnamed_31.x;
					vertex_unnamed_174 = vertex_unnamed_31.x + vertex_unnamed_140.x;
				}
				vertex_unnamed_31.x = -_WeightNormal;
				vertex_unnamed_31.x += _WeightBold;
				vertex_unnamed_9.x *= vertex_unnamed_31.x;
				vertex_unnamed_9.x += _WeightNormal;
				vertex_unnamed_9.x /= 4.0f;
				vertex_unnamed_9.x += _FaceDilate;
				vertex_unnamed_9.x *= _ScaleRatioA;
				vertex_unnamed_9.x *= 0.5f;
				vertex_unnamed_174 = vertex_unnamed_174;
				vertex_unnamed_31.x = 1.0f;
				vertex_unnamed_448 = _OutlineSoftness * _ScaleRatioA;
				vertex_unnamed_448 = vertex_unnamed_174 * vertex_unnamed_448;
				vertex_unnamed_31.x = vertex_unnamed_448 + vertex_unnamed_31.x;
				vertex_unnamed_31.x = vertex_unnamed_174 / vertex_unnamed_31.x;
				vertex_unnamed_149.x = -vertex_unnamed_9.x;
				vertex_unnamed_149.x += 0.5f;
				vertex_unnamed_149.x = vertex_unnamed_31.x * vertex_unnamed_149.x;
				vertex_unnamed_549 = -0.5f;
				vertex_unnamed_196 = vertex_unnamed_549 + vertex_unnamed_149.x;
				vertex_unnamed_149.x = _OutlineWidth * _ScaleRatioA;
				vertex_unnamed_149.x *= 0.5f;
				vertex_unnamed_149.x = vertex_unnamed_31.x * vertex_unnamed_149.x;
				int4 vertex_unnamed_576 = _UIVertexColorAlwaysGammaSpace.xxxx;
				vertex_unnamed_570 = any(bool4(int4(0, 0, 0, 0).x != vertex_unnamed_576.x, int4(0, 0, 0, 0).y != vertex_unnamed_576.y, int4(0, 0, 0, 0).z != vertex_unnamed_576.z, int4(0, 0, 0, 0).w != vertex_unnamed_576.w));
				vertex_unnamed_581 = 0;
				vertex_unnamed_581 = ~vertex_unnamed_581;
				vertex_unnamed_584 = vertex_unnamed_570 ? vertex_unnamed_581 : 0;
				if (vertex_unnamed_584 != 0)
				{
					vertex_unnamed_75.x = vertex_input_3.xyz.x;
					vertex_unnamed_75.y = vertex_input_3.xyz.y;
					vertex_unnamed_75.z = vertex_input_3.xyz.z;
					vertex_unnamed_108.x = 0.084971003234386444091796875f;
					vertex_unnamed_108.y = 0.084971003234386444091796875f;
					vertex_unnamed_108.z = 0.084971003234386444091796875f;
					float4 vertex_unnamed_607 = vertex_unnamed_108;
					float3 vertex_unnamed_609 = vertex_unnamed_75.xyz * vertex_unnamed_607.xyz;
					vertex_unnamed_108.x = vertex_unnamed_609.x;
					vertex_unnamed_108.y = vertex_unnamed_609.y;
					vertex_unnamed_108.z = vertex_unnamed_609.z;
					vertex_unnamed_314.x = 0.0001630290062166750431060791015625f;
					vertex_unnamed_314.y = 0.0001630290062166750431060791015625f;
					vertex_unnamed_314.z = 0.0001630290062166750431060791015625f;
					float4 vertex_unnamed_620 = vertex_unnamed_314;
					float3 vertex_unnamed_622 = -vertex_unnamed_620.xyz;
					vertex_unnamed_314.x = vertex_unnamed_622.x;
					vertex_unnamed_314.y = vertex_unnamed_622.y;
					vertex_unnamed_314.z = vertex_unnamed_622.z;
					float4 vertex_unnamed_629 = vertex_unnamed_108;
					float3 vertex_unnamed_633 = vertex_unnamed_629.xyz + vertex_unnamed_314.xyz;
					vertex_unnamed_108.x = vertex_unnamed_633.x;
					vertex_unnamed_108.y = vertex_unnamed_633.y;
					vertex_unnamed_108.z = vertex_unnamed_633.z;
					vertex_unnamed_314.x = 0.26588499546051025390625f;
					vertex_unnamed_314.y = 0.26588499546051025390625f;
					vertex_unnamed_314.z = 0.26588499546051025390625f;
					float4 vertex_unnamed_646 = vertex_unnamed_314;
					float3 vertex_unnamed_648 = vertex_unnamed_75.xyz * vertex_unnamed_646.xyz;
					vertex_unnamed_314.x = vertex_unnamed_648.x;
					vertex_unnamed_314.y = vertex_unnamed_648.y;
					vertex_unnamed_314.z = vertex_unnamed_648.z;
					vertex_unnamed_655.x = 0.736584007740020751953125f;
					vertex_unnamed_655.y = 0.736584007740020751953125f;
					vertex_unnamed_655.z = 0.736584007740020751953125f;
					float4 vertex_unnamed_660 = vertex_unnamed_314;
					float3 vertex_unnamed_663 = vertex_unnamed_660.xyz + vertex_unnamed_655;
					vertex_unnamed_314.x = vertex_unnamed_663.x;
					vertex_unnamed_314.y = vertex_unnamed_663.y;
					vertex_unnamed_314.z = vertex_unnamed_663.z;
					float4 vertex_unnamed_672 = vertex_unnamed_314;
					float3 vertex_unnamed_674 = vertex_unnamed_75.xyz * vertex_unnamed_672.xyz;
					vertex_unnamed_314.x = vertex_unnamed_674.x;
					vertex_unnamed_314.y = vertex_unnamed_674.y;
					vertex_unnamed_314.z = vertex_unnamed_674.z;
					vertex_unnamed_655.x = 0.00980184040963649749755859375f;
					vertex_unnamed_655.y = 0.00980184040963649749755859375f;
					vertex_unnamed_655.z = 0.00980184040963649749755859375f;
					vertex_unnamed_655 = -vertex_unnamed_655;
					float4 vertex_unnamed_687 = vertex_unnamed_314;
					float3 vertex_unnamed_690 = vertex_unnamed_687.xyz + vertex_unnamed_655;
					vertex_unnamed_314.x = vertex_unnamed_690.x;
					vertex_unnamed_314.y = vertex_unnamed_690.y;
					vertex_unnamed_314.z = vertex_unnamed_690.z;
					float4 vertex_unnamed_699 = vertex_unnamed_314;
					float3 vertex_unnamed_701 = vertex_unnamed_75.xyz * vertex_unnamed_699.xyz;
					vertex_unnamed_314.x = vertex_unnamed_701.x;
					vertex_unnamed_314.y = vertex_unnamed_701.y;
					vertex_unnamed_314.z = vertex_unnamed_701.z;
					vertex_unnamed_655.x = 0.0031969700939953327178955078125f;
					vertex_unnamed_655.y = 0.0031969700939953327178955078125f;
					vertex_unnamed_655.z = 0.0031969700939953327178955078125f;
					float4 vertex_unnamed_712 = vertex_unnamed_314;
					float3 vertex_unnamed_715 = vertex_unnamed_712.xyz + vertex_unnamed_655;
					vertex_unnamed_314.x = vertex_unnamed_715.x;
					vertex_unnamed_314.y = vertex_unnamed_715.y;
					vertex_unnamed_314.z = vertex_unnamed_715.z;
					vertex_unnamed_655.x = 0.07254900038242340087890625f;
					vertex_unnamed_655.y = 0.07254900038242340087890625f;
					vertex_unnamed_655.z = 0.07254900038242340087890625f;
					vertex_unnamed_728 = bool4(vertex_unnamed_75.xyzx.x < vertex_unnamed_655.xyzx.x, vertex_unnamed_75.xyzx.y < vertex_unnamed_655.xyzx.y, vertex_unnamed_75.xyzx.z < vertex_unnamed_655.xyzx.z, vertex_unnamed_75.xyzx.w < vertex_unnamed_655.xyzx.w).xyz;
					float vertex_unnamed_738;
					if (vertex_unnamed_728.x)
					{
						vertex_unnamed_738 = vertex_unnamed_108.x;
					}
					else
					{
						vertex_unnamed_738 = vertex_unnamed_314.x;
					}
					vertex_unnamed_75.x = vertex_unnamed_738;
					float vertex_unnamed_750;
					if (vertex_unnamed_728.y)
					{
						vertex_unnamed_750 = vertex_unnamed_108.y;
					}
					else
					{
						vertex_unnamed_750 = vertex_unnamed_314.y;
					}
					vertex_unnamed_75.y = vertex_unnamed_750;
					float vertex_unnamed_762;
					if (vertex_unnamed_728.z)
					{
						vertex_unnamed_762 = vertex_unnamed_108.z;
					}
					else
					{
						vertex_unnamed_762 = vertex_unnamed_314.z;
					}
					vertex_unnamed_75.z = vertex_unnamed_762;
					float4 vertex_unnamed_772 = vertex_unnamed_75;
					vertex_unnamed_75.x = vertex_unnamed_772.xyz.x;
					vertex_unnamed_75.y = vertex_unnamed_772.xyz.y;
					vertex_unnamed_75.z = vertex_unnamed_772.xyz.z;
				}
				else
				{
					vertex_unnamed_75.x = vertex_input_3.xyz.x;
					vertex_unnamed_75.y = vertex_input_3.xyz.y;
					vertex_unnamed_75.z = vertex_input_3.xyz.z;
				}
				vertex_unnamed_75.w = 1.0f;
				vertex_unnamed_108 = vertex_unnamed_75 * _FaceColor;
				float4 vertex_unnamed_794 = vertex_unnamed_108;
				float4 vertex_unnamed_796 = vertex_unnamed_108;
				float3 vertex_unnamed_798 = vertex_unnamed_794.www * vertex_unnamed_796.xyz;
				vertex_unnamed_108.x = vertex_unnamed_798.x;
				vertex_unnamed_108.y = vertex_unnamed_798.y;
				vertex_unnamed_108.z = vertex_unnamed_798.z;
				vertex_unnamed_314 = _OutlineColor.wxyz;
				vertex_unnamed_75.w *= vertex_unnamed_314.x;
				float4 vertex_unnamed_814 = vertex_unnamed_75;
				float3 vertex_unnamed_818 = vertex_unnamed_814.www * vertex_unnamed_314.yzw;
				vertex_unnamed_75.x = vertex_unnamed_818.x;
				vertex_unnamed_75.y = vertex_unnamed_818.y;
				vertex_unnamed_75.z = vertex_unnamed_818.z;
				vertex_unnamed_549 = 2.0f;
				vertex_unnamed_549 *= vertex_unnamed_149.x;
				vertex_unnamed_549 = min(vertex_unnamed_549, 1.0f);
				vertex_unnamed_549 = sqrt(vertex_unnamed_549);
				vertex_unnamed_314 = -vertex_unnamed_108;
				vertex_unnamed_75 += vertex_unnamed_314;
				vertex_unnamed_75 = vertex_unnamed_549.xxxx * vertex_unnamed_75;
				vertex_unnamed_75 += vertex_unnamed_108;
				vertex_unnamed_549 = 1.0f;
				vertex_unnamed_314.x = _UnderlaySoftness * _ScaleRatioC;
				vertex_unnamed_314.x = vertex_unnamed_174 * vertex_unnamed_314.x;
				vertex_unnamed_549 += vertex_unnamed_314.x;
				vertex_unnamed_314.x = vertex_unnamed_174 / vertex_unnamed_549;
				vertex_unnamed_9.x = -vertex_unnamed_9.x;
				vertex_unnamed_9.x += 0.5f;
				vertex_unnamed_9.x = vertex_unnamed_314.x * vertex_unnamed_9.x;
				vertex_unnamed_174 = -0.5f;
				vertex_unnamed_9.x = vertex_unnamed_174 + vertex_unnamed_9.x;
				vertex_unnamed_174 = _UnderlayDilate * _ScaleRatioC;
				vertex_unnamed_174 *= 0.5f;
				vertex_unnamed_174 = vertex_unnamed_314.x * vertex_unnamed_174;
				vertex_unnamed_174 = -vertex_unnamed_174;
				vertex_unnamed_896 = vertex_unnamed_174 + vertex_unnamed_9.x;
				vertex_unnamed_9.x = _UnderlayOffsetX * _ScaleRatioC;
				vertex_unnamed_9.x = -vertex_unnamed_9.x;
				vertex_unnamed_9.x *= _GradientScale;
				vertex_unnamed_655.x = vertex_unnamed_9.x / _TextureWidth;
				vertex_unnamed_9.x = _UnderlayOffsetY * _ScaleRatioC;
				vertex_unnamed_9.x = -vertex_unnamed_9.x;
				vertex_unnamed_9.x *= _GradientScale;
				vertex_unnamed_935 = vertex_unnamed_9.x / _TextureHeight;
				vertex_unnamed_655.x = vertex_unnamed_655.x;
				vertex_unnamed_655.y = vertex_unnamed_935;
				vertex_unnamed_946 = max(_ClipRect, (-20000000000.0f).xxxx);
				vertex_unnamed_946 = min(vertex_unnamed_946, 20000000000.0f.xxxx);
				float2 vertex_unnamed_958 = -vertex_unnamed_946.xy;
				vertex_unnamed_9.x = vertex_unnamed_958.x;
				vertex_unnamed_9.w = vertex_unnamed_958.y;
				float4 vertex_unnamed_963 = vertex_unnamed_9;
				float2 vertex_unnamed_967 = vertex_unnamed_963.xw + vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_967.x;
				vertex_unnamed_9.w = vertex_unnamed_967.y;
				vertex_unnamed_972 = -vertex_unnamed_946.xy;
				vertex_unnamed_972 += vertex_unnamed_946.zw;
				vertex_unnamed_980 = vertex_unnamed_9.xw / vertex_unnamed_972;
				vertex_unnamed_62 = vertex_unnamed_62;
				float4 vertex_unnamed_986 = vertex_unnamed_108;
				vertex_unnamed_108.x = vertex_unnamed_986.xyz.x;
				vertex_unnamed_108.y = vertex_unnamed_986.xyz.y;
				vertex_unnamed_108.z = vertex_unnamed_986.xyz.z;
				vertex_unnamed_108.w = vertex_unnamed_108.w;
				vertex_unnamed_75 = vertex_unnamed_75;
				vertex_unnamed_998.x = vertex_input_0.xy.x;
				vertex_unnamed_998.y = vertex_input_0.xy.y;
				vertex_unnamed_998.z = vertex_unnamed_980.x;
				vertex_unnamed_998.w = vertex_unnamed_980.y;
				vertex_unnamed_9.x = -vertex_unnamed_149.x;
				vertex_unnamed_31.y = vertex_unnamed_9.x + vertex_unnamed_196;
				vertex_unnamed_31.z = vertex_unnamed_196 + vertex_unnamed_149.x;
				vertex_unnamed_31.x = vertex_unnamed_31.x;
				vertex_unnamed_31.w = vertex_unnamed_196;
				vertex_unnamed_149.x = max(_MaskSoftnessX, _UIMaskSoftnessX);
				vertex_unnamed_149.y = max(_MaskSoftnessY, _UIMaskSoftnessY);
				vertex_unnamed_9.x = 2.0f;
				vertex_unnamed_9.w = 2.0f;
				float4 vertex_unnamed_1046 = vertex_unnamed_9;
				float2 vertex_unnamed_1050 = vertex_unnamed_1046.xw * vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_1050.x;
				vertex_unnamed_9.w = vertex_unnamed_1050.y;
				float2 vertex_unnamed_1057 = -vertex_unnamed_946.xy;
				vertex_unnamed_37.x = vertex_unnamed_1057.x;
				vertex_unnamed_37.y = vertex_unnamed_1057.y;
				float4 vertex_unnamed_1062 = vertex_unnamed_9;
				float2 vertex_unnamed_1066 = vertex_unnamed_1062.xw + vertex_unnamed_37.xy;
				vertex_unnamed_9.x = vertex_unnamed_1066.x;
				vertex_unnamed_9.w = vertex_unnamed_1066.y;
				float2 vertex_unnamed_1073 = -vertex_unnamed_946.zw;
				vertex_unnamed_37.x = vertex_unnamed_1073.x;
				vertex_unnamed_37.y = vertex_unnamed_1073.y;
				float2 vertex_unnamed_1082 = vertex_unnamed_9.xw + vertex_unnamed_37.xy;
				vertex_unnamed_946.x = vertex_unnamed_1082.x;
				vertex_unnamed_946.y = vertex_unnamed_1082.y;
				vertex_unnamed_9.x = 0.25f;
				vertex_unnamed_9.w = 0.25f;
				float4 vertex_unnamed_1091 = vertex_unnamed_9;
				float2 vertex_unnamed_1093 = vertex_unnamed_149 * vertex_unnamed_1091.xw;
				vertex_unnamed_9.x = vertex_unnamed_1093.x;
				vertex_unnamed_9.w = vertex_unnamed_1093.y;
				float4 vertex_unnamed_1099 = vertex_unnamed_9;
				float2 vertex_unnamed_1101 = vertex_unnamed_137 + vertex_unnamed_1099.xw;
				vertex_unnamed_9.x = vertex_unnamed_1101.x;
				vertex_unnamed_9.y = vertex_unnamed_1101.y;
				float2 vertex_unnamed_1109 = 0.25f.xx / vertex_unnamed_9.xy;
				vertex_unnamed_946.z = vertex_unnamed_1109.x;
				vertex_unnamed_946.w = vertex_unnamed_1109.y;
				float2 vertex_unnamed_1118 = vertex_unnamed_655.xy + vertex_input_0.xy;
				vertex_unnamed_9.x = vertex_unnamed_1118.x;
				vertex_unnamed_9.y = vertex_unnamed_1118.y;
				vertex_unnamed_9.z = vertex_input_3.w;
				vertex_unnamed_9.w = 0.0f;
				vertex_unnamed_314.x = vertex_unnamed_314.x;
				vertex_unnamed_314.y = vertex_unnamed_896;
				gl_Position = vertex_unnamed_62;
				vertex_output_0 = vertex_unnamed_108;
				vertex_output_1 = vertex_unnamed_75;
				vertex_output_2 = vertex_unnamed_998;
				vertex_output_3 = vertex_unnamed_31;
				vertex_output_4 = vertex_unnamed_946;
				vertex_output_5 = vertex_unnamed_9;
				vertex_output_6 = vertex_unnamed_314.xy;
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

				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vertex_input_2 = stage_input.vertex_input_2;
				vertex_input_3 = stage_input.vertex_input_3;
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
				return stage_output;
			}


			float4 _UnderlayColor;
			float4 _ClipRect;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float4 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_input_2;
			static float4 fragment_input_3;
			static float4 fragment_input_4;
			static float2 fragment_input_5;
			static float4 fragment_input_6;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_2 : COLOR1; // vs_COLOR1
				float4 fragment_input_3 : COLOR0; // vs_COLOR0
				float4 fragment_input_4 : TEXCOORD3; // vs_TEXCOORD3
				float2 fragment_input_5 : TEXCOORD4; // vs_TEXCOORD4
				float4 fragment_input_6 : TEXCOORD2; // vs_TEXCOORD2
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float fragment_unnamed_36;
			static float4 fragment_unnamed_51;
			static float4 fragment_unnamed_103;
			static float fragment_unnamed_122;
			static float fragment_unnamed_143;
			static float2 fragment_unnamed_176;
			static bool fragment_unnamed_249;
			static int fragment_unnamed_255;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0.xy);
				fragment_unnamed_9.x = fragment_input_1.x;
				fragment_unnamed_9.x *= fragment_unnamed_9.w;
				fragment_unnamed_36 = -fragment_input_1.z;
				fragment_unnamed_36 += fragment_unnamed_9.x;
				fragment_unnamed_36 = max(fragment_unnamed_36, 0.0f);
				fragment_unnamed_36 = min(fragment_unnamed_36, 1.0f);
				fragment_unnamed_51 = -fragment_input_2;
				fragment_unnamed_51 += fragment_input_3;
				fragment_unnamed_51 = fragment_unnamed_36.xxxx * fragment_unnamed_51;
				fragment_unnamed_51 += fragment_input_2;
				fragment_unnamed_36 = -fragment_input_1.y;
				fragment_unnamed_9.x = fragment_unnamed_36 + fragment_unnamed_9.x;
				fragment_unnamed_9.x = max(fragment_unnamed_9.x, 0.0f);
				fragment_unnamed_9.x = min(fragment_unnamed_9.x, 1.0f);
				fragment_unnamed_9 = fragment_unnamed_9.xxxx * fragment_unnamed_51;
				fragment_unnamed_51 = _MainTex.Sample(sampler_MainTex, fragment_input_4.xy);
				fragment_unnamed_51.x = fragment_input_5.x;
				fragment_unnamed_51.x *= fragment_unnamed_51.w;
				float3 fragment_unnamed_111 = _UnderlayColor.www * _UnderlayColor.xyz;
				fragment_unnamed_103.x = fragment_unnamed_111.x;
				fragment_unnamed_103.y = fragment_unnamed_111.y;
				fragment_unnamed_103.z = fragment_unnamed_111.z;
				fragment_unnamed_103.w = _UnderlayColor.w;
				fragment_unnamed_122 = -fragment_input_5.y;
				fragment_unnamed_51.x = fragment_unnamed_122 + fragment_unnamed_51.x;
				fragment_unnamed_51.x = max(fragment_unnamed_51.x, 0.0f);
				fragment_unnamed_51 = min(fragment_unnamed_51.xxxx, 1.0f.xxxx);
				fragment_unnamed_51 *= fragment_unnamed_103;
				fragment_unnamed_103.x = 1.0f;
				fragment_unnamed_143 = -fragment_unnamed_9.w;
				fragment_unnamed_103 = fragment_unnamed_143.xxxx + fragment_unnamed_103.xxxx;
				fragment_unnamed_51 *= fragment_unnamed_103;
				fragment_unnamed_9 = fragment_unnamed_51 + fragment_unnamed_9;
				float2 fragment_unnamed_161 = -_ClipRect.xy;
				fragment_unnamed_51.x = fragment_unnamed_161.x;
				fragment_unnamed_51.y = fragment_unnamed_161.y;
				float4 fragment_unnamed_166 = fragment_unnamed_51;
				float2 fragment_unnamed_170 = fragment_unnamed_166.xy + _ClipRect.zw;
				fragment_unnamed_51.x = fragment_unnamed_170.x;
				fragment_unnamed_51.y = fragment_unnamed_170.y;
				fragment_unnamed_176 = -fragment_input_6.xy;
				fragment_unnamed_176 = max(fragment_unnamed_176, fragment_input_6.xy);
				fragment_unnamed_176 = -fragment_unnamed_176;
				float4 fragment_unnamed_188 = fragment_unnamed_51;
				float2 fragment_unnamed_190 = fragment_unnamed_176 + fragment_unnamed_188.xy;
				fragment_unnamed_51.x = fragment_unnamed_190.x;
				fragment_unnamed_51.y = fragment_unnamed_190.y;
				fragment_unnamed_176 = fragment_input_6.zw;
				float4 fragment_unnamed_198 = fragment_unnamed_51;
				float2 fragment_unnamed_200 = fragment_unnamed_176 * fragment_unnamed_198.xy;
				fragment_unnamed_51.x = fragment_unnamed_200.x;
				fragment_unnamed_51.y = fragment_unnamed_200.y;
				float4 fragment_unnamed_205 = fragment_unnamed_51;
				float2 fragment_unnamed_208 = max(fragment_unnamed_205.xy, 0.0f.xx);
				fragment_unnamed_51.x = fragment_unnamed_208.x;
				fragment_unnamed_51.y = fragment_unnamed_208.y;
				float4 fragment_unnamed_213 = fragment_unnamed_51;
				float2 fragment_unnamed_216 = min(fragment_unnamed_213.xy, 1.0f.xx);
				fragment_unnamed_51.x = fragment_unnamed_216.x;
				fragment_unnamed_51.y = fragment_unnamed_216.y;
				fragment_unnamed_51.x = fragment_unnamed_51.y * fragment_unnamed_51.x;
				fragment_unnamed_9 *= fragment_unnamed_51.xxxx;
				fragment_unnamed_9 *= fragment_input_4.zzzz;
				fragment_unnamed_51.x = 0.001000000047497451305389404296875f;
				fragment_unnamed_51.x = -fragment_unnamed_51.x;
				fragment_unnamed_51.x = fragment_unnamed_9.w + fragment_unnamed_51.x;
				fragment_unnamed_249 = fragment_unnamed_51.x < 0.0f;
				fragment_unnamed_255 = fragment_unnamed_249 ? (-1) : 0;
				if (fragment_unnamed_255 != 0)
				{
					discard;
				}
				fragment_output_0 = fragment_unnamed_9;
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

			#endif // defined(OUTLINE_ON) && defined(UNDERLAY_ON) && defined(UNITY_UI_ALPHACLIP) && defined(UNITY_UI_CLIP_RECT)


			ENDHLSL
		}
	}
	CustomEditor "TMPro.EditorUtilities.TMP_SDFShaderGUI"
}
