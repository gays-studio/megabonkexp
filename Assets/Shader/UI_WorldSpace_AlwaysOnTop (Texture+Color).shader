Shader "UI/WorldSpace/AlwaysOnTop (Texture+Color)"
{
	Properties
	{
		_MainTex ("Texture", 2D) = "white" {}
		_Color ("Tint", Color) = (1,1,1,1)
		_StencilComp ("Stencil Comparison", Float) = 8
		_Stencil ("Stencil ID", Float) = 0
		_StencilOp ("Stencil Operation", Float) = 0
		_StencilWriteMask ("Stencil Write Mask", Float) = 255
		_StencilReadMask ("Stencil Read Mask", Float) = 255
		_ColorMask ("Color Mask", Float) = 15
		[Toggle(UNITY_UI_CLIP_RECT)] _UseUIClipRect ("Use Clip Rect", Float) = 0
		_ClipRect ("Clip Rect", Vector) = (-32767,-32767,32767,32767)
		_UIMaskSoftnessX ("UIMask Softness X", Float) = 0
		_UIMaskSoftnessY ("UIMask Softness Y", Float) = 0
		[Toggle(UNITY_UI_ALPHACLIP)] _UseAlphaClip ("Use Alpha Clip", Float) = 0
	}
	SubShader
	{
		Tags { "CanUseSpriteAtlas" = "true" "IGNOREPROJECTOR" = "true" "PreviewType" = "Plane" "QUEUE" = "Overlay" "RenderType" = "Transparent" }
		Pass
		{
			Name "AlwaysOnTop-UI"
			Tags { "CanUseSpriteAtlas" = "true" "IGNOREPROJECTOR" = "true" "PreviewType" = "Plane" "QUEUE" = "Overlay" "RenderType" = "Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha
			ColorMask [_ColorMask]
			ZTest Always
			ZWrite Off
			Cull Off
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
			GpuProgramID 3406

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile _ UNITY_UI_ALPHACLIP
			#pragma multi_compile _ UNITY_UI_CLIP_RECT


			#if !defined(UNITY_UI_ALPHACLIP) && !defined(UNITY_UI_CLIP_RECT)

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 _MainTex_ST;
			float4 _Color;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float2 vertex_output_0;
			static float2 vertex_input_1;
			static float4 vertex_output_1;
			static float4 vertex_input_2;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float2 vertex_input_1 : TEXCOORD0; // in_TEXCOORD0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float2 vertex_output_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_1 : COLOR0; // vs_COLOR0
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_46;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 += unity_ObjectToWorld__array[3];
				vertex_unnamed_46 = vertex_unnamed_9.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_46 = (unity_MatrixVP__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_46;
				vertex_unnamed_46 = (unity_MatrixVP__array[2] * vertex_unnamed_9.zzzz) + vertex_unnamed_46;
				gl_Position = (unity_MatrixVP__array[3] * vertex_unnamed_9.wwww) + vertex_unnamed_46;
				vertex_output_0 = (vertex_input_1 * _MainTex_ST.xy) + _MainTex_ST.zw;
				vertex_output_1 = vertex_input_2 * _Color;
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
				vertex_input_2 = stage_input.vertex_input_2;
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
			float4 _MainTex_ST;
			float4 _Color;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float2 vertex_output_0;
			static float2 vertex_input_1;
			static float4 vertex_output_1;
			static float4 vertex_input_2;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float2 vertex_input_1 : TEXCOORD0; // in_TEXCOORD0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float2 vertex_output_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_1 : COLOR0; // vs_COLOR0
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_46;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 += unity_ObjectToWorld__array[3];
				vertex_unnamed_46 = vertex_unnamed_9.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_46 = (unity_MatrixVP__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_46;
				vertex_unnamed_46 = (unity_MatrixVP__array[2] * vertex_unnamed_9.zzzz) + vertex_unnamed_46;
				gl_Position = (unity_MatrixVP__array[3] * vertex_unnamed_9.wwww) + vertex_unnamed_46;
				vertex_output_0 = (vertex_input_1 * _MainTex_ST.xy) + _MainTex_ST.zw;
				vertex_output_1 = vertex_input_2 * _Color;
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
				vertex_input_2 = stage_input.vertex_input_2;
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
			static bool fragment_unnamed_27;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_9 *= fragment_input_1;
				fragment_unnamed_27 = fragment_unnamed_9.w < 0.001000000047497451305389404296875f;
				if ((int(fragment_unnamed_27) * (-1)) != 0)
				{
					discard;
				}
				fragment_output_0 = fragment_unnamed_9;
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
			float4 _MainTex_ST;
			float4 _Color;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float2 vertex_output_0;
			static float2 vertex_input_1;
			static float4 vertex_output_1;
			static float4 vertex_input_2;
			static float4 vertex_output_2;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float2 vertex_input_1 : TEXCOORD0; // in_TEXCOORD0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float2 vertex_output_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_1 : COLOR0; // vs_COLOR0
				float4 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_46;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 += unity_ObjectToWorld__array[3];
				vertex_unnamed_46 = vertex_unnamed_9.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_46 = (unity_MatrixVP__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_46;
				vertex_unnamed_46 = (unity_MatrixVP__array[2] * vertex_unnamed_9.zzzz) + vertex_unnamed_46;
				gl_Position = (unity_MatrixVP__array[3] * vertex_unnamed_9.wwww) + vertex_unnamed_46;
				vertex_output_0 = (vertex_input_1 * _MainTex_ST.xy) + _MainTex_ST.zw;
				vertex_output_1 = vertex_input_2 * _Color;
				vertex_output_2 = vertex_input_0;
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
				vertex_input_2 = stage_input.vertex_input_2;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				stage_output.vertex_output_2 = vertex_output_2;
				return stage_output;
			}


			float _UIMaskSoftnessX;
			float _UIMaskSoftnessY;
			float4 _ClipRect;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float4 fragment_input_0;
			static float2 fragment_input_1;
			static float4 fragment_input_2;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float4 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float2 fragment_input_1 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_2 : COLOR0; // vs_COLOR0
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float4 fragment_unnamed_45;
			static float2 fragment_unnamed_67;
			static bool2 fragment_unnamed_103;
			static bool4 fragment_unnamed_111;

			void frag_main()
			{
				float2 fragment_unnamed_15 = ddx(fragment_input_0.xy);
				fragment_unnamed_9.x = fragment_unnamed_15.x;
				fragment_unnamed_9.y = fragment_unnamed_15.y;
				float2 fragment_unnamed_26 = ddy(fragment_input_0.xy);
				fragment_unnamed_9.z = fragment_unnamed_26.x;
				fragment_unnamed_9.w = fragment_unnamed_26.y;
				fragment_unnamed_9.x = dot(fragment_unnamed_9.xz, fragment_unnamed_9.xz);
				fragment_unnamed_9.y = dot(fragment_unnamed_9.yw, fragment_unnamed_9.yw);
				float2 fragment_unnamed_48 = sqrt(fragment_unnamed_9.xy);
				fragment_unnamed_45.x = fragment_unnamed_48.x;
				fragment_unnamed_45.y = fragment_unnamed_48.y;
				float2 fragment_unnamed_61 = fragment_unnamed_45.xy * float2(_UIMaskSoftnessX, _UIMaskSoftnessY);
				fragment_unnamed_9.x = fragment_unnamed_61.x;
				fragment_unnamed_9.y = fragment_unnamed_61.y;
				fragment_unnamed_67 = fragment_input_0.xy + (-_ClipRect.xy);
				float2 fragment_unnamed_81 = (-fragment_input_0.xy) + _ClipRect.zw;
				fragment_unnamed_45.x = fragment_unnamed_81.x;
				fragment_unnamed_45.y = fragment_unnamed_81.y;
				fragment_unnamed_67 = min(fragment_unnamed_67, fragment_unnamed_45.xy);
				fragment_unnamed_67 /= fragment_unnamed_9.xy;
				fragment_unnamed_67 = clamp(fragment_unnamed_67, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_103 = bool4(0.0f.xxxx.x < fragment_unnamed_9.xyxx.x, 0.0f.xxxx.y < fragment_unnamed_9.xyxx.y, 0.0f.xxxx.z < fragment_unnamed_9.xyxx.z, 0.0f.xxxx.w < fragment_unnamed_9.xyxx.w).xy;
				bool2 fragment_unnamed_117 = bool4(fragment_input_0.xyxx.x >= _ClipRect.xyxx.x, fragment_input_0.xyxx.y >= _ClipRect.xyxx.y, fragment_input_0.xyxx.z >= _ClipRect.xyxx.z, fragment_input_0.xyxx.w >= _ClipRect.xyxx.w).xy;
				fragment_unnamed_111.x = fragment_unnamed_117.x;
				fragment_unnamed_111.y = fragment_unnamed_117.y;
				bool2 fragment_unnamed_128 = bool4(_ClipRect.zzzw.x >= fragment_input_0.xxxy.x, _ClipRect.zzzw.y >= fragment_input_0.xxxy.y, _ClipRect.zzzw.z >= fragment_input_0.xxxy.z, _ClipRect.zzzw.w >= fragment_input_0.xxxy.w).zw;
				fragment_unnamed_111.z = fragment_unnamed_128.x;
				fragment_unnamed_111.w = fragment_unnamed_128.y;
				fragment_unnamed_45.x = float(fragment_unnamed_111.x);
				fragment_unnamed_45.y = float(fragment_unnamed_111.y);
				fragment_unnamed_45.z = float(fragment_unnamed_111.z);
				fragment_unnamed_45.w = float(fragment_unnamed_111.w);
				float4 fragment_unnamed_149 = fragment_unnamed_45;
				float4 fragment_unnamed_151 = fragment_unnamed_45;
				float2 fragment_unnamed_153 = fragment_unnamed_149.zw * fragment_unnamed_151.xy;
				fragment_unnamed_45.x = fragment_unnamed_153.x;
				fragment_unnamed_45.y = fragment_unnamed_153.y;
				fragment_unnamed_45.x = fragment_unnamed_45.y * fragment_unnamed_45.x;
				fragment_unnamed_67.x *= fragment_unnamed_45.x;
				float fragment_unnamed_173;
				if (fragment_unnamed_103.x)
				{
					fragment_unnamed_173 = fragment_unnamed_67.x;
				}
				else
				{
					fragment_unnamed_173 = fragment_unnamed_45.x;
				}
				fragment_unnamed_9.x = fragment_unnamed_173;
				fragment_unnamed_67.x = fragment_unnamed_67.y * fragment_unnamed_9.x;
				float fragment_unnamed_191;
				if (fragment_unnamed_103.y)
				{
					fragment_unnamed_191 = fragment_unnamed_67.x;
				}
				else
				{
					fragment_unnamed_191 = fragment_unnamed_9.x;
				}
				fragment_unnamed_9.x = fragment_unnamed_191;
				fragment_unnamed_45 = _MainTex.Sample(sampler_MainTex, fragment_input_1);
				fragment_unnamed_45 *= fragment_input_2;
				fragment_output_0.w = fragment_unnamed_9.x * fragment_unnamed_45.w;
				fragment_output_0.x = fragment_unnamed_45.xyz.x;
				fragment_output_0.y = fragment_unnamed_45.xyz.y;
				fragment_output_0.z = fragment_unnamed_45.xyz.z;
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
			float4 _MainTex_ST;
			float4 _Color;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float2 vertex_output_0;
			static float2 vertex_input_1;
			static float4 vertex_output_1;
			static float4 vertex_input_2;
			static float4 vertex_output_2;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float2 vertex_input_1 : TEXCOORD0; // in_TEXCOORD0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float2 vertex_output_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_1 : COLOR0; // vs_COLOR0
				float4 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_46;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 += unity_ObjectToWorld__array[3];
				vertex_unnamed_46 = vertex_unnamed_9.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_46 = (unity_MatrixVP__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_46;
				vertex_unnamed_46 = (unity_MatrixVP__array[2] * vertex_unnamed_9.zzzz) + vertex_unnamed_46;
				gl_Position = (unity_MatrixVP__array[3] * vertex_unnamed_9.wwww) + vertex_unnamed_46;
				vertex_output_0 = (vertex_input_1 * _MainTex_ST.xy) + _MainTex_ST.zw;
				vertex_output_1 = vertex_input_2 * _Color;
				vertex_output_2 = vertex_input_0;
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
				vertex_input_2 = stage_input.vertex_input_2;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				stage_output.vertex_output_2 = vertex_output_2;
				return stage_output;
			}


			float _UIMaskSoftnessX;
			float _UIMaskSoftnessY;
			float4 _ClipRect;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float2 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_input_2;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float4 fragment_input_2 : TEXCOORD1; // vs_TEXCOORD1
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float4 fragment_unnamed_25;
			static float2 fragment_unnamed_54;
			static bool2 fragment_unnamed_84;
			static float2 fragment_unnamed_94;
			static bool2 fragment_unnamed_106;
			static float2 fragment_unnamed_135;
			static float2 fragment_unnamed_142;
			static float fragment_unnamed_188;
			static bool fragment_unnamed_211;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_9 *= fragment_input_1;
				float2 fragment_unnamed_29 = ddx(fragment_input_2.xy);
				fragment_unnamed_25.x = fragment_unnamed_29.x;
				fragment_unnamed_25.y = fragment_unnamed_29.y;
				float2 fragment_unnamed_40 = ddy(fragment_input_2.xy);
				fragment_unnamed_25.z = fragment_unnamed_40.x;
				fragment_unnamed_25.w = fragment_unnamed_40.y;
				fragment_unnamed_25.x = dot(fragment_unnamed_25.xz, fragment_unnamed_25.xz);
				fragment_unnamed_54.x = sqrt(fragment_unnamed_25.x);
				fragment_unnamed_25.x = dot(fragment_unnamed_25.yw, fragment_unnamed_25.yw);
				fragment_unnamed_54.y = sqrt(fragment_unnamed_25.x);
				float2 fragment_unnamed_76 = fragment_unnamed_54 * float2(_UIMaskSoftnessX, _UIMaskSoftnessY);
				fragment_unnamed_25.x = fragment_unnamed_76.x;
				fragment_unnamed_25.y = fragment_unnamed_76.y;
				fragment_unnamed_84 = bool4(fragment_input_2.xyxy.x >= _ClipRect.xyxy.x, fragment_input_2.xyxy.y >= _ClipRect.xyxy.y, fragment_input_2.xyxy.z >= _ClipRect.xyxy.z, fragment_input_2.xyxy.w >= _ClipRect.xyxy.w).xy;
				fragment_unnamed_94.x = float(fragment_unnamed_84.x);
				fragment_unnamed_94.y = float(fragment_unnamed_84.y);
				fragment_unnamed_106 = bool4(_ClipRect.zwzz.x >= fragment_input_2.xyxx.x, _ClipRect.zwzz.y >= fragment_input_2.xyxx.y, _ClipRect.zwzz.z >= fragment_input_2.xyxx.z, _ClipRect.zwzz.w >= fragment_input_2.xyxx.w).xy;
				fragment_unnamed_54.x = float(fragment_unnamed_106.x);
				fragment_unnamed_54.y = float(fragment_unnamed_106.y);
				fragment_unnamed_94 *= fragment_unnamed_54;
				fragment_unnamed_94.x = fragment_unnamed_94.y * fragment_unnamed_94.x;
				fragment_unnamed_106 = bool4(0.0f.xxxx.x < fragment_unnamed_25.xyxx.x, 0.0f.xxxx.y < fragment_unnamed_25.xyxx.y, 0.0f.xxxx.z < fragment_unnamed_25.xyxx.z, 0.0f.xxxx.w < fragment_unnamed_25.xyxx.w).xy;
				fragment_unnamed_135 = fragment_input_2.xy + (-_ClipRect.xy);
				fragment_unnamed_142 = (-fragment_input_2.xy) + _ClipRect.zw;
				fragment_unnamed_135 = min(fragment_unnamed_135, fragment_unnamed_142);
				float4 fragment_unnamed_153 = fragment_unnamed_25;
				float2 fragment_unnamed_155 = fragment_unnamed_135 / fragment_unnamed_153.xy;
				fragment_unnamed_25.x = fragment_unnamed_155.x;
				fragment_unnamed_25.y = fragment_unnamed_155.y;
				float4 fragment_unnamed_160 = fragment_unnamed_25;
				float2 fragment_unnamed_164 = clamp(fragment_unnamed_160.xy, 0.0f.xx, 1.0f.xx);
				fragment_unnamed_25.x = fragment_unnamed_164.x;
				fragment_unnamed_25.y = fragment_unnamed_164.y;
				fragment_unnamed_25.x *= fragment_unnamed_94.x;
				float fragment_unnamed_178;
				if (fragment_unnamed_106.x)
				{
					fragment_unnamed_178 = fragment_unnamed_25.x;
				}
				else
				{
					fragment_unnamed_178 = fragment_unnamed_94.x;
				}
				fragment_unnamed_25.x = fragment_unnamed_178;
				fragment_unnamed_188 = fragment_unnamed_25.y * fragment_unnamed_25.x;
				float fragment_unnamed_196;
				if (fragment_unnamed_106.y)
				{
					fragment_unnamed_196 = fragment_unnamed_188;
				}
				else
				{
					fragment_unnamed_196 = fragment_unnamed_25.x;
				}
				fragment_unnamed_25.x = fragment_unnamed_196;
				fragment_unnamed_9.w *= fragment_unnamed_25.x;
				fragment_unnamed_211 = fragment_unnamed_9.w < 0.001000000047497451305389404296875f;
				if ((int(fragment_unnamed_211) * (-1)) != 0)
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

			#endif // defined(UNITY_UI_ALPHACLIP) && defined(UNITY_UI_CLIP_RECT)


			ENDHLSL
		}
	}
	FallBack "Unlit/Transparent"
}
