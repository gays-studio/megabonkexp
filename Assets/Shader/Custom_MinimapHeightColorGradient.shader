Shader "Custom/MinimapHeightColorGradient"
{
	Properties
	{
		_Color ("Color", Color) = (1,1,1,1)
		_MaxColor ("Color in Maxmal", Color) = (0,0,0,0)
		_MinDistance ("Min Distance", Float) = 100
		_MaxDistance ("Max Distance", Float) = 1000
	}
	SubShader
	{
		Tags { "QUEUE" = "Background" "RenderType" = "Opaque" }
		Pass
		{
			Name "FORWARD"
			Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Background" "RenderType" = "Opaque" "SHADOWSUPPORT" = "true" }
			ZWrite Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 21773

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag
			#pragma shader_feature DIRECTIONAL
			#pragma shader_feature FOG_EXP
			#pragma shader_feature FOG_EXP2
			#pragma shader_feature FOG_LINEAR
			#pragma multi_compile _ LIGHTPROBE_SH
			#pragma multi_compile _ SHADOWS_SCREEN
			#pragma multi_compile _ VERTEXLIGHT_ON


			#if defined(DIRECTIONAL) && !defined(LIGHTPROBE_SH) && !defined(SHADOWS_SCREEN) && !defined(VERTEXLIGHT_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float3 vertex_output_0;
			static float3 vertex_input_1;
			static float3 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_input_2;
			static float3 vertex_output_3;
			static float4 vertex_output_4;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float3 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_2 : COLOR0; // vs_COLOR0
				float3 vertex_output_3 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_4 : TEXCOORD4; // vs_TEXCOORD4
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float vertex_unnamed_117;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_output_0 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_9 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_9;
				gl_Position = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_9;
				vertex_unnamed_9.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_9.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_9.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_117 = dot(vertex_unnamed_9.xyz, vertex_unnamed_9.xyz);
				vertex_unnamed_117 = rsqrt(vertex_unnamed_117);
				vertex_output_1 = vertex_unnamed_117.xxx * vertex_unnamed_9.xyz;
				vertex_output_2 = vertex_input_2;
				vertex_output_3 = 0.0f.xxx;
				vertex_output_4 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_output_0;
			static float3 fragment_input_2;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float3 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				float3 fragment_unnamed_68 = (fragment_unnamed_9 * fragment_input_2) + fragment_unnamed_9;
				fragment_output_0.x = fragment_unnamed_68.x;
				fragment_output_0.y = fragment_unnamed_68.y;
				fragment_output_0.z = fragment_unnamed_68.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && !defined(LIGHTPROBE_SH) && !defined(SHADOWS_SCREEN) && !defined(VERTEXLIGHT_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(DIRECTIONAL) && defined(LIGHTPROBE_SH) && !defined(SHADOWS_SCREEN) && !defined(VERTEXLIGHT_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4 unity_SHBr;
			float4 unity_SHBg;
			float4 unity_SHBb;
			float4 unity_SHC;
			float4 unity_SHAr;
			float4 unity_SHAg;
			float4 unity_SHAb;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float3 vertex_output_0;
			static float3 vertex_input_1;
			static float3 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_input_2;
			static float3 vertex_output_3;
			static float4 vertex_output_4;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float3 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_2 : COLOR0; // vs_COLOR0
				float3 vertex_output_3 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_4 : TEXCOORD4; // vs_TEXCOORD4
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float vertex_unnamed_117;
			static float4 vertex_unnamed_158;
			static float3 vertex_unnamed_165;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_output_0 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_9 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_9;
				gl_Position = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_9;
				vertex_unnamed_9.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_9.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_9.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_117 = dot(vertex_unnamed_9.xyz, vertex_unnamed_9.xyz);
				vertex_unnamed_117 = rsqrt(vertex_unnamed_117);
				float4 vertex_unnamed_127 = vertex_unnamed_9;
				float3 vertex_unnamed_129 = vertex_unnamed_117.xxx * vertex_unnamed_127.xyz;
				vertex_unnamed_9.x = vertex_unnamed_129.x;
				vertex_unnamed_9.y = vertex_unnamed_129.y;
				vertex_unnamed_9.z = vertex_unnamed_129.z;
				vertex_output_1 = vertex_unnamed_9.xyz;
				vertex_output_2 = vertex_input_2;
				vertex_unnamed_41.x = vertex_unnamed_9.y * vertex_unnamed_9.y;
				vertex_unnamed_41.x = (vertex_unnamed_9.x * vertex_unnamed_9.x) + (-vertex_unnamed_41.x);
				vertex_unnamed_158 = vertex_unnamed_9.yzzx * vertex_unnamed_9.xyzz;
				vertex_unnamed_165.x = dot(unity_SHBr, vertex_unnamed_158);
				vertex_unnamed_165.y = dot(unity_SHBg, vertex_unnamed_158);
				vertex_unnamed_165.z = dot(unity_SHBb, vertex_unnamed_158);
				float4 vertex_unnamed_184 = vertex_unnamed_41;
				float3 vertex_unnamed_188 = (unity_SHC.xyz * vertex_unnamed_184.xxx) + vertex_unnamed_165;
				vertex_unnamed_41.x = vertex_unnamed_188.x;
				vertex_unnamed_41.y = vertex_unnamed_188.y;
				vertex_unnamed_41.z = vertex_unnamed_188.z;
				vertex_unnamed_9.w = 1.0f;
				vertex_unnamed_158.x = dot(unity_SHAr, vertex_unnamed_9);
				vertex_unnamed_158.y = dot(unity_SHAg, vertex_unnamed_9);
				vertex_unnamed_158.z = dot(unity_SHAb, vertex_unnamed_9);
				vertex_output_3 = vertex_unnamed_41.xyz + vertex_unnamed_158.xyz;
				vertex_output_4 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_output_0;
			static float3 fragment_input_2;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float3 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				float3 fragment_unnamed_68 = (fragment_unnamed_9 * fragment_input_2) + fragment_unnamed_9;
				fragment_output_0.x = fragment_unnamed_68.x;
				fragment_output_0.y = fragment_unnamed_68.y;
				fragment_output_0.z = fragment_unnamed_68.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(LIGHTPROBE_SH) && !defined(SHADOWS_SCREEN) && !defined(VERTEXLIGHT_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(DIRECTIONAL) && defined(SHADOWS_SCREEN) && !defined(LIGHTPROBE_SH) && !defined(VERTEXLIGHT_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4 _ProjectionParams;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float3 vertex_output_0;
			static float3 vertex_input_1;
			static float3 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_input_2;
			static float3 vertex_output_3;
			static float4 vertex_output_4;
			static float4 vertex_output_5;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float3 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_2 : COLOR0; // vs_COLOR0
				float3 vertex_output_3 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_4 : TEXCOORD4; // vs_TEXCOORD4
				float4 vertex_output_5 : TEXCOORD5; // vs_TEXCOORD5
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float vertex_unnamed_118;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_output_0 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_9 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_9;
				gl_Position = vertex_unnamed_9;
				vertex_unnamed_41.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_118 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_118 = rsqrt(vertex_unnamed_118);
				vertex_output_1 = vertex_unnamed_118.xxx * vertex_unnamed_41.xyz;
				vertex_output_2 = vertex_input_2;
				vertex_output_3 = 0.0f.xxx;
				vertex_unnamed_9.y *= _ProjectionParams.x;
				float3 vertex_unnamed_150 = vertex_unnamed_9.xwy * 0.5f.xxx;
				vertex_unnamed_41.x = vertex_unnamed_150.x;
				vertex_unnamed_41.z = vertex_unnamed_150.y;
				vertex_unnamed_41.w = vertex_unnamed_150.z;
				vertex_output_4.z = vertex_unnamed_9.zw.x;
				vertex_output_4.w = vertex_unnamed_9.zw.y;
				float2 vertex_unnamed_171 = vertex_unnamed_41.zz + vertex_unnamed_41.xw;
				vertex_output_4.x = vertex_unnamed_171.x;
				vertex_output_4.y = vertex_unnamed_171.y;
				vertex_output_5 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_output_0;
			static float3 fragment_input_2;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float3 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				float3 fragment_unnamed_68 = (fragment_unnamed_9 * fragment_input_2) + fragment_unnamed_9;
				fragment_output_0.x = fragment_unnamed_68.x;
				fragment_output_0.y = fragment_unnamed_68.y;
				fragment_output_0.z = fragment_unnamed_68.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(SHADOWS_SCREEN) && !defined(LIGHTPROBE_SH) && !defined(VERTEXLIGHT_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(DIRECTIONAL) && defined(LIGHTPROBE_SH) && defined(SHADOWS_SCREEN) && !defined(VERTEXLIGHT_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4 unity_SHBr;
			float4 unity_SHBg;
			float4 unity_SHBb;
			float4 unity_SHC;
			float4 unity_SHAr;
			float4 unity_SHAg;
			float4 unity_SHAb;
			float4 _ProjectionParams;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float3 vertex_output_0;
			static float3 vertex_input_1;
			static float3 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_input_2;
			static float3 vertex_output_3;
			static float4 vertex_output_4;
			static float4 vertex_output_5;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float3 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_2 : COLOR0; // vs_COLOR0
				float3 vertex_output_3 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_4 : TEXCOORD4; // vs_TEXCOORD4
				float4 vertex_output_5 : TEXCOORD5; // vs_TEXCOORD5
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float vertex_unnamed_118;
			static float3 vertex_unnamed_144;
			static float4 vertex_unnamed_161;
			static float3 vertex_unnamed_167;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_output_0 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_9 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_9;
				gl_Position = vertex_unnamed_9;
				vertex_unnamed_41.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_118 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_118 = rsqrt(vertex_unnamed_118);
				float4 vertex_unnamed_128 = vertex_unnamed_41;
				float3 vertex_unnamed_130 = vertex_unnamed_118.xxx * vertex_unnamed_128.xyz;
				vertex_unnamed_41.x = vertex_unnamed_130.x;
				vertex_unnamed_41.y = vertex_unnamed_130.y;
				vertex_unnamed_41.z = vertex_unnamed_130.z;
				vertex_output_1 = vertex_unnamed_41.xyz;
				vertex_output_2 = vertex_input_2;
				vertex_unnamed_144.x = vertex_unnamed_41.y * vertex_unnamed_41.y;
				vertex_unnamed_144.x = (vertex_unnamed_41.x * vertex_unnamed_41.x) + (-vertex_unnamed_144.x);
				vertex_unnamed_161 = vertex_unnamed_41.yzzx * vertex_unnamed_41.xyzz;
				vertex_unnamed_167.x = dot(unity_SHBr, vertex_unnamed_161);
				vertex_unnamed_167.y = dot(unity_SHBg, vertex_unnamed_161);
				vertex_unnamed_167.z = dot(unity_SHBb, vertex_unnamed_161);
				vertex_unnamed_144 = (unity_SHC.xyz * vertex_unnamed_144.xxx) + vertex_unnamed_167;
				vertex_unnamed_41.w = 1.0f;
				vertex_unnamed_161.x = dot(unity_SHAr, vertex_unnamed_41);
				vertex_unnamed_161.y = dot(unity_SHAg, vertex_unnamed_41);
				vertex_unnamed_161.z = dot(unity_SHAb, vertex_unnamed_41);
				vertex_output_3 = vertex_unnamed_144 + vertex_unnamed_161.xyz;
				vertex_unnamed_9.y *= _ProjectionParams.x;
				float3 vertex_unnamed_226 = vertex_unnamed_9.xwy * 0.5f.xxx;
				vertex_unnamed_41.x = vertex_unnamed_226.x;
				vertex_unnamed_41.z = vertex_unnamed_226.y;
				vertex_unnamed_41.w = vertex_unnamed_226.z;
				vertex_output_4.z = vertex_unnamed_9.zw.x;
				vertex_output_4.w = vertex_unnamed_9.zw.y;
				float2 vertex_unnamed_246 = vertex_unnamed_41.zz + vertex_unnamed_41.xw;
				vertex_output_4.x = vertex_unnamed_246.x;
				vertex_output_4.y = vertex_unnamed_246.y;
				vertex_output_5 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_output_0;
			static float3 fragment_input_2;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float3 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				float3 fragment_unnamed_68 = (fragment_unnamed_9 * fragment_input_2) + fragment_unnamed_9;
				fragment_output_0.x = fragment_unnamed_68.x;
				fragment_output_0.y = fragment_unnamed_68.y;
				fragment_output_0.z = fragment_unnamed_68.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(LIGHTPROBE_SH) && defined(SHADOWS_SCREEN) && !defined(VERTEXLIGHT_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(DIRECTIONAL) && defined(VERTEXLIGHT_ON) && !defined(LIGHTPROBE_SH) && !defined(SHADOWS_SCREEN) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4 unity_4LightPosY0;
			float4 unity_4LightPosX0;
			float4 unity_4LightPosZ0;
			float4 unity_4LightAtten0;
			float4 unity_LightColor[8];

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float3 vertex_input_1;
			static float3 vertex_output_0;
			static float3 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_input_2;
			static float3 vertex_output_3;
			static float4 vertex_output_4;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_2 : COLOR0; // vs_COLOR0
				float3 vertex_output_3 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_4 : TEXCOORD4; // vs_TEXCOORD4
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float4 vertex_unnamed_67;
			static float vertex_unnamed_122;
			static float4 vertex_unnamed_157;
			static float4 vertex_unnamed_165;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				float4 vertex_unnamed_54 = vertex_unnamed_9;
				float3 vertex_unnamed_56 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_54.xyz;
				vertex_unnamed_9.x = vertex_unnamed_56.x;
				vertex_unnamed_9.y = vertex_unnamed_56.y;
				vertex_unnamed_9.z = vertex_unnamed_56.z;
				vertex_unnamed_67 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_67 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_67;
				vertex_unnamed_67 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_67;
				gl_Position = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_67;
				vertex_unnamed_41.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_122 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_122 = rsqrt(vertex_unnamed_122);
				float4 vertex_unnamed_132 = vertex_unnamed_41;
				float3 vertex_unnamed_134 = vertex_unnamed_122.xxx * vertex_unnamed_132.xyz;
				vertex_unnamed_41.x = vertex_unnamed_134.x;
				vertex_unnamed_41.y = vertex_unnamed_134.y;
				vertex_unnamed_41.z = vertex_unnamed_134.z;
				vertex_output_0 = vertex_unnamed_41.xyz;
				vertex_output_1 = vertex_unnamed_9.xyz;
				vertex_output_2 = vertex_input_2;
				vertex_unnamed_67 = (-vertex_unnamed_9.yyyy) + unity_4LightPosY0;
				vertex_unnamed_157 = vertex_unnamed_41.yyyy * vertex_unnamed_67;
				vertex_unnamed_67 *= vertex_unnamed_67;
				vertex_unnamed_165 = (-vertex_unnamed_9.xxxx) + unity_4LightPosX0;
				vertex_unnamed_9 = (-vertex_unnamed_9.zzzz) + unity_4LightPosZ0;
				vertex_unnamed_157 = (vertex_unnamed_165 * vertex_unnamed_41.xxxx) + vertex_unnamed_157;
				vertex_unnamed_41 = (vertex_unnamed_9 * vertex_unnamed_41.zzzz) + vertex_unnamed_157;
				vertex_unnamed_67 = (vertex_unnamed_165 * vertex_unnamed_165) + vertex_unnamed_67;
				vertex_unnamed_9 = (vertex_unnamed_9 * vertex_unnamed_9) + vertex_unnamed_67;
				vertex_unnamed_9 = max(vertex_unnamed_9, 9.9999999747524270787835121154785e-07f.xxxx);
				vertex_unnamed_67 = rsqrt(vertex_unnamed_9);
				vertex_unnamed_9 = (vertex_unnamed_9 * unity_4LightAtten0) + 1.0f.xxxx;
				vertex_unnamed_9 = 1.0f.xxxx / vertex_unnamed_9;
				vertex_unnamed_41 *= vertex_unnamed_67;
				vertex_unnamed_41 = max(vertex_unnamed_41, 0.0f.xxxx);
				vertex_unnamed_9 *= vertex_unnamed_41;
				float3 vertex_unnamed_234 = vertex_unnamed_9.yyy * unity_LightColor[1].xyz;
				vertex_unnamed_41.x = vertex_unnamed_234.x;
				vertex_unnamed_41.y = vertex_unnamed_234.y;
				vertex_unnamed_41.z = vertex_unnamed_234.z;
				float4 vertex_unnamed_247 = vertex_unnamed_41;
				float3 vertex_unnamed_249 = (unity_LightColor[0].xyz * vertex_unnamed_9.xxx) + vertex_unnamed_247.xyz;
				vertex_unnamed_41.x = vertex_unnamed_249.x;
				vertex_unnamed_41.y = vertex_unnamed_249.y;
				vertex_unnamed_41.z = vertex_unnamed_249.z;
				float4 vertex_unnamed_259 = vertex_unnamed_9;
				float3 vertex_unnamed_264 = (unity_LightColor[2].xyz * vertex_unnamed_259.zzz) + vertex_unnamed_41.xyz;
				vertex_unnamed_9.x = vertex_unnamed_264.x;
				vertex_unnamed_9.y = vertex_unnamed_264.y;
				vertex_unnamed_9.z = vertex_unnamed_264.z;
				vertex_output_3 = (unity_LightColor[3].xyz * vertex_unnamed_9.www) + vertex_unnamed_9.xyz;
				vertex_output_4 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_output_0;
			static float3 fragment_input_2;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float3 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				float3 fragment_unnamed_68 = (fragment_unnamed_9 * fragment_input_2) + fragment_unnamed_9;
				fragment_output_0.x = fragment_unnamed_68.x;
				fragment_output_0.y = fragment_unnamed_68.y;
				fragment_output_0.z = fragment_unnamed_68.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(VERTEXLIGHT_ON) && !defined(LIGHTPROBE_SH) && !defined(SHADOWS_SCREEN) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(DIRECTIONAL) && defined(LIGHTPROBE_SH) && defined(VERTEXLIGHT_ON) && !defined(SHADOWS_SCREEN) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4 unity_SHBr;
			float4 unity_SHBg;
			float4 unity_SHBb;
			float4 unity_SHC;
			float4 unity_SHAr;
			float4 unity_SHAg;
			float4 unity_SHAb;
			float4 unity_4LightPosY0;
			float4 unity_4LightPosX0;
			float4 unity_4LightPosZ0;
			float4 unity_4LightAtten0;
			float4 unity_LightColor[8];

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float3 vertex_input_1;
			static float3 vertex_output_0;
			static float3 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_input_2;
			static float3 vertex_output_3;
			static float4 vertex_output_4;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_2 : COLOR0; // vs_COLOR0
				float3 vertex_output_3 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_4 : TEXCOORD4; // vs_TEXCOORD4
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float4 vertex_unnamed_67;
			static float vertex_unnamed_122;
			static float4 vertex_unnamed_169;
			static float4 vertex_unnamed_235;
			static float4 vertex_unnamed_243;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				float4 vertex_unnamed_54 = vertex_unnamed_9;
				float3 vertex_unnamed_56 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_54.xyz;
				vertex_unnamed_9.x = vertex_unnamed_56.x;
				vertex_unnamed_9.y = vertex_unnamed_56.y;
				vertex_unnamed_9.z = vertex_unnamed_56.z;
				vertex_unnamed_67 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_67 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_67;
				vertex_unnamed_67 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_67;
				gl_Position = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_67;
				vertex_unnamed_41.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_122 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_122 = rsqrt(vertex_unnamed_122);
				float4 vertex_unnamed_132 = vertex_unnamed_41;
				float3 vertex_unnamed_134 = vertex_unnamed_122.xxx * vertex_unnamed_132.xyz;
				vertex_unnamed_41.x = vertex_unnamed_134.x;
				vertex_unnamed_41.y = vertex_unnamed_134.y;
				vertex_unnamed_41.z = vertex_unnamed_134.z;
				vertex_output_0 = vertex_unnamed_41.xyz;
				vertex_output_1 = vertex_unnamed_9.xyz;
				vertex_output_2 = vertex_input_2;
				vertex_unnamed_122 = vertex_unnamed_41.y * vertex_unnamed_41.y;
				vertex_unnamed_122 = (vertex_unnamed_41.x * vertex_unnamed_41.x) + (-vertex_unnamed_122);
				vertex_unnamed_67 = vertex_unnamed_41.yzzx * vertex_unnamed_41.xyzz;
				vertex_unnamed_169.x = dot(unity_SHBr, vertex_unnamed_67);
				vertex_unnamed_169.y = dot(unity_SHBg, vertex_unnamed_67);
				vertex_unnamed_169.z = dot(unity_SHBb, vertex_unnamed_67);
				float3 vertex_unnamed_193 = (unity_SHC.xyz * vertex_unnamed_122.xxx) + vertex_unnamed_169.xyz;
				vertex_unnamed_67.x = vertex_unnamed_193.x;
				vertex_unnamed_67.y = vertex_unnamed_193.y;
				vertex_unnamed_67.z = vertex_unnamed_193.z;
				vertex_unnamed_41.w = 1.0f;
				vertex_unnamed_169.x = dot(unity_SHAr, vertex_unnamed_41);
				vertex_unnamed_169.y = dot(unity_SHAg, vertex_unnamed_41);
				vertex_unnamed_169.z = dot(unity_SHAb, vertex_unnamed_41);
				float4 vertex_unnamed_218 = vertex_unnamed_67;
				float3 vertex_unnamed_222 = vertex_unnamed_218.xyz + vertex_unnamed_169.xyz;
				vertex_unnamed_67.x = vertex_unnamed_222.x;
				vertex_unnamed_67.y = vertex_unnamed_222.y;
				vertex_unnamed_67.z = vertex_unnamed_222.z;
				vertex_unnamed_169 = (-vertex_unnamed_9.yyyy) + unity_4LightPosY0;
				vertex_unnamed_235 = vertex_unnamed_41.yyyy * vertex_unnamed_169;
				vertex_unnamed_169 *= vertex_unnamed_169;
				vertex_unnamed_243 = (-vertex_unnamed_9.xxxx) + unity_4LightPosX0;
				vertex_unnamed_9 = (-vertex_unnamed_9.zzzz) + unity_4LightPosZ0;
				vertex_unnamed_235 = (vertex_unnamed_243 * vertex_unnamed_41.xxxx) + vertex_unnamed_235;
				vertex_unnamed_41 = (vertex_unnamed_9 * vertex_unnamed_41.zzzz) + vertex_unnamed_235;
				vertex_unnamed_169 = (vertex_unnamed_243 * vertex_unnamed_243) + vertex_unnamed_169;
				vertex_unnamed_9 = (vertex_unnamed_9 * vertex_unnamed_9) + vertex_unnamed_169;
				vertex_unnamed_9 = max(vertex_unnamed_9, 9.9999999747524270787835121154785e-07f.xxxx);
				vertex_unnamed_169 = rsqrt(vertex_unnamed_9);
				vertex_unnamed_9 = (vertex_unnamed_9 * unity_4LightAtten0) + 1.0f.xxxx;
				vertex_unnamed_9 = 1.0f.xxxx / vertex_unnamed_9;
				vertex_unnamed_41 *= vertex_unnamed_169;
				vertex_unnamed_41 = max(vertex_unnamed_41, 0.0f.xxxx);
				vertex_unnamed_9 *= vertex_unnamed_41;
				float3 vertex_unnamed_311 = vertex_unnamed_9.yyy * unity_LightColor[1].xyz;
				vertex_unnamed_41.x = vertex_unnamed_311.x;
				vertex_unnamed_41.y = vertex_unnamed_311.y;
				vertex_unnamed_41.z = vertex_unnamed_311.z;
				float4 vertex_unnamed_324 = vertex_unnamed_41;
				float3 vertex_unnamed_326 = (unity_LightColor[0].xyz * vertex_unnamed_9.xxx) + vertex_unnamed_324.xyz;
				vertex_unnamed_41.x = vertex_unnamed_326.x;
				vertex_unnamed_41.y = vertex_unnamed_326.y;
				vertex_unnamed_41.z = vertex_unnamed_326.z;
				float4 vertex_unnamed_336 = vertex_unnamed_9;
				float3 vertex_unnamed_341 = (unity_LightColor[2].xyz * vertex_unnamed_336.zzz) + vertex_unnamed_41.xyz;
				vertex_unnamed_9.x = vertex_unnamed_341.x;
				vertex_unnamed_9.y = vertex_unnamed_341.y;
				vertex_unnamed_9.z = vertex_unnamed_341.z;
				float4 vertex_unnamed_351 = vertex_unnamed_9;
				float4 vertex_unnamed_354 = vertex_unnamed_9;
				float3 vertex_unnamed_356 = (unity_LightColor[3].xyz * vertex_unnamed_351.www) + vertex_unnamed_354.xyz;
				vertex_unnamed_9.x = vertex_unnamed_356.x;
				vertex_unnamed_9.y = vertex_unnamed_356.y;
				vertex_unnamed_9.z = vertex_unnamed_356.z;
				vertex_output_3 = vertex_unnamed_9.xyz + vertex_unnamed_67.xyz;
				vertex_output_4 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_output_0;
			static float3 fragment_input_2;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float3 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				float3 fragment_unnamed_68 = (fragment_unnamed_9 * fragment_input_2) + fragment_unnamed_9;
				fragment_output_0.x = fragment_unnamed_68.x;
				fragment_output_0.y = fragment_unnamed_68.y;
				fragment_output_0.z = fragment_unnamed_68.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(LIGHTPROBE_SH) && defined(VERTEXLIGHT_ON) && !defined(SHADOWS_SCREEN) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(DIRECTIONAL) && defined(SHADOWS_SCREEN) && defined(VERTEXLIGHT_ON) && !defined(LIGHTPROBE_SH) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4 unity_4LightPosY0;
			float4 unity_4LightPosX0;
			float4 unity_4LightPosZ0;
			float4 unity_4LightAtten0;
			float4 unity_LightColor[8];
			float4 _ProjectionParams;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float3 vertex_input_1;
			static float3 vertex_output_0;
			static float3 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_input_2;
			static float3 vertex_output_3;
			static float4 vertex_output_4;
			static float4 vertex_output_5;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_2 : COLOR0; // vs_COLOR0
				float3 vertex_output_3 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_4 : TEXCOORD4; // vs_TEXCOORD4
				float4 vertex_output_5 : TEXCOORD5; // vs_TEXCOORD5
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float4 vertex_unnamed_67;
			static float vertex_unnamed_123;
			static float4 vertex_unnamed_152;
			static float4 vertex_unnamed_159;
			static float4 vertex_unnamed_167;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				float4 vertex_unnamed_54 = vertex_unnamed_9;
				float3 vertex_unnamed_56 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_54.xyz;
				vertex_unnamed_9.x = vertex_unnamed_56.x;
				vertex_unnamed_9.y = vertex_unnamed_56.y;
				vertex_unnamed_9.z = vertex_unnamed_56.z;
				vertex_unnamed_67 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_67 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_67;
				vertex_unnamed_67 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_67;
				vertex_unnamed_41 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_67;
				gl_Position = vertex_unnamed_41;
				vertex_unnamed_67.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_67.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_67.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_123 = dot(vertex_unnamed_67.xyz, vertex_unnamed_67.xyz);
				vertex_unnamed_123 = rsqrt(vertex_unnamed_123);
				float4 vertex_unnamed_133 = vertex_unnamed_67;
				float3 vertex_unnamed_135 = vertex_unnamed_123.xxx * vertex_unnamed_133.xyz;
				vertex_unnamed_67.x = vertex_unnamed_135.x;
				vertex_unnamed_67.y = vertex_unnamed_135.y;
				vertex_unnamed_67.z = vertex_unnamed_135.z;
				vertex_output_0 = vertex_unnamed_67.xyz;
				vertex_output_1 = vertex_unnamed_9.xyz;
				vertex_output_2 = vertex_input_2;
				vertex_unnamed_152 = (-vertex_unnamed_9.yyyy) + unity_4LightPosY0;
				vertex_unnamed_159 = vertex_unnamed_67.yyyy * vertex_unnamed_152;
				vertex_unnamed_152 *= vertex_unnamed_152;
				vertex_unnamed_167 = (-vertex_unnamed_9.xxxx) + unity_4LightPosX0;
				vertex_unnamed_9 = (-vertex_unnamed_9.zzzz) + unity_4LightPosZ0;
				vertex_unnamed_159 = (vertex_unnamed_167 * vertex_unnamed_67.xxxx) + vertex_unnamed_159;
				vertex_unnamed_67 = (vertex_unnamed_9 * vertex_unnamed_67.zzzz) + vertex_unnamed_159;
				vertex_unnamed_152 = (vertex_unnamed_167 * vertex_unnamed_167) + vertex_unnamed_152;
				vertex_unnamed_9 = (vertex_unnamed_9 * vertex_unnamed_9) + vertex_unnamed_152;
				vertex_unnamed_9 = max(vertex_unnamed_9, 9.9999999747524270787835121154785e-07f.xxxx);
				vertex_unnamed_152 = rsqrt(vertex_unnamed_9);
				vertex_unnamed_9 = (vertex_unnamed_9 * unity_4LightAtten0) + 1.0f.xxxx;
				vertex_unnamed_9 = 1.0f.xxxx / vertex_unnamed_9;
				vertex_unnamed_67 *= vertex_unnamed_152;
				vertex_unnamed_67 = max(vertex_unnamed_67, 0.0f.xxxx);
				vertex_unnamed_9 *= vertex_unnamed_67;
				float3 vertex_unnamed_236 = vertex_unnamed_9.yyy * unity_LightColor[1].xyz;
				vertex_unnamed_67.x = vertex_unnamed_236.x;
				vertex_unnamed_67.y = vertex_unnamed_236.y;
				vertex_unnamed_67.z = vertex_unnamed_236.z;
				float4 vertex_unnamed_249 = vertex_unnamed_67;
				float3 vertex_unnamed_251 = (unity_LightColor[0].xyz * vertex_unnamed_9.xxx) + vertex_unnamed_249.xyz;
				vertex_unnamed_67.x = vertex_unnamed_251.x;
				vertex_unnamed_67.y = vertex_unnamed_251.y;
				vertex_unnamed_67.z = vertex_unnamed_251.z;
				float4 vertex_unnamed_261 = vertex_unnamed_9;
				float3 vertex_unnamed_266 = (unity_LightColor[2].xyz * vertex_unnamed_261.zzz) + vertex_unnamed_67.xyz;
				vertex_unnamed_9.x = vertex_unnamed_266.x;
				vertex_unnamed_9.y = vertex_unnamed_266.y;
				vertex_unnamed_9.z = vertex_unnamed_266.z;
				vertex_output_3 = (unity_LightColor[3].xyz * vertex_unnamed_9.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9.x = vertex_unnamed_41.y * _ProjectionParams.x;
				vertex_unnamed_9.w = vertex_unnamed_9.x * 0.5f;
				float2 vertex_unnamed_301 = vertex_unnamed_41.xw * 0.5f.xx;
				vertex_unnamed_9.x = vertex_unnamed_301.x;
				vertex_unnamed_9.z = vertex_unnamed_301.y;
				vertex_output_4.z = vertex_unnamed_41.zw.x;
				vertex_output_4.w = vertex_unnamed_41.zw.y;
				float2 vertex_unnamed_318 = vertex_unnamed_9.zz + vertex_unnamed_9.xw;
				vertex_output_4.x = vertex_unnamed_318.x;
				vertex_output_4.y = vertex_unnamed_318.y;
				vertex_output_5 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_output_0;
			static float3 fragment_input_2;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float3 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				float3 fragment_unnamed_68 = (fragment_unnamed_9 * fragment_input_2) + fragment_unnamed_9;
				fragment_output_0.x = fragment_unnamed_68.x;
				fragment_output_0.y = fragment_unnamed_68.y;
				fragment_output_0.z = fragment_unnamed_68.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(SHADOWS_SCREEN) && defined(VERTEXLIGHT_ON) && !defined(LIGHTPROBE_SH) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(DIRECTIONAL) && defined(LIGHTPROBE_SH) && defined(SHADOWS_SCREEN) && defined(VERTEXLIGHT_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4 unity_SHBr;
			float4 unity_SHBg;
			float4 unity_SHBb;
			float4 unity_SHC;
			float4 unity_SHAr;
			float4 unity_SHAg;
			float4 unity_SHAb;
			float4 unity_4LightPosY0;
			float4 unity_4LightPosX0;
			float4 unity_4LightPosZ0;
			float4 unity_4LightAtten0;
			float4 unity_LightColor[8];
			float4 _ProjectionParams;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float3 vertex_input_1;
			static float3 vertex_output_0;
			static float3 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_input_2;
			static float3 vertex_output_3;
			static float4 vertex_output_4;
			static float4 vertex_output_5;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_2 : COLOR0; // vs_COLOR0
				float3 vertex_output_3 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_4 : TEXCOORD4; // vs_TEXCOORD4
				float4 vertex_output_5 : TEXCOORD5; // vs_TEXCOORD5
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float4 vertex_unnamed_67;
			static float vertex_unnamed_123;
			static float4 vertex_unnamed_165;
			static float4 vertex_unnamed_171;
			static float4 vertex_unnamed_237;
			static float4 vertex_unnamed_245;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				float4 vertex_unnamed_54 = vertex_unnamed_9;
				float3 vertex_unnamed_56 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_54.xyz;
				vertex_unnamed_9.x = vertex_unnamed_56.x;
				vertex_unnamed_9.y = vertex_unnamed_56.y;
				vertex_unnamed_9.z = vertex_unnamed_56.z;
				vertex_unnamed_67 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_67 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_67;
				vertex_unnamed_67 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_67;
				vertex_unnamed_41 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_67;
				gl_Position = vertex_unnamed_41;
				vertex_unnamed_67.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_67.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_67.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_123 = dot(vertex_unnamed_67.xyz, vertex_unnamed_67.xyz);
				vertex_unnamed_123 = rsqrt(vertex_unnamed_123);
				float4 vertex_unnamed_133 = vertex_unnamed_67;
				float3 vertex_unnamed_135 = vertex_unnamed_123.xxx * vertex_unnamed_133.xyz;
				vertex_unnamed_67.x = vertex_unnamed_135.x;
				vertex_unnamed_67.y = vertex_unnamed_135.y;
				vertex_unnamed_67.z = vertex_unnamed_135.z;
				vertex_output_0 = vertex_unnamed_67.xyz;
				vertex_output_1 = vertex_unnamed_9.xyz;
				vertex_output_2 = vertex_input_2;
				vertex_unnamed_123 = vertex_unnamed_67.y * vertex_unnamed_67.y;
				vertex_unnamed_123 = (vertex_unnamed_67.x * vertex_unnamed_67.x) + (-vertex_unnamed_123);
				vertex_unnamed_165 = vertex_unnamed_67.yzzx * vertex_unnamed_67.xyzz;
				vertex_unnamed_171.x = dot(unity_SHBr, vertex_unnamed_165);
				vertex_unnamed_171.y = dot(unity_SHBg, vertex_unnamed_165);
				vertex_unnamed_171.z = dot(unity_SHBb, vertex_unnamed_165);
				float3 vertex_unnamed_195 = (unity_SHC.xyz * vertex_unnamed_123.xxx) + vertex_unnamed_171.xyz;
				vertex_unnamed_165.x = vertex_unnamed_195.x;
				vertex_unnamed_165.y = vertex_unnamed_195.y;
				vertex_unnamed_165.z = vertex_unnamed_195.z;
				vertex_unnamed_67.w = 1.0f;
				vertex_unnamed_171.x = dot(unity_SHAr, vertex_unnamed_67);
				vertex_unnamed_171.y = dot(unity_SHAg, vertex_unnamed_67);
				vertex_unnamed_171.z = dot(unity_SHAb, vertex_unnamed_67);
				float4 vertex_unnamed_220 = vertex_unnamed_165;
				float3 vertex_unnamed_224 = vertex_unnamed_220.xyz + vertex_unnamed_171.xyz;
				vertex_unnamed_165.x = vertex_unnamed_224.x;
				vertex_unnamed_165.y = vertex_unnamed_224.y;
				vertex_unnamed_165.z = vertex_unnamed_224.z;
				vertex_unnamed_171 = (-vertex_unnamed_9.yyyy) + unity_4LightPosY0;
				vertex_unnamed_237 = vertex_unnamed_67.yyyy * vertex_unnamed_171;
				vertex_unnamed_171 *= vertex_unnamed_171;
				vertex_unnamed_245 = (-vertex_unnamed_9.xxxx) + unity_4LightPosX0;
				vertex_unnamed_9 = (-vertex_unnamed_9.zzzz) + unity_4LightPosZ0;
				vertex_unnamed_237 = (vertex_unnamed_245 * vertex_unnamed_67.xxxx) + vertex_unnamed_237;
				vertex_unnamed_67 = (vertex_unnamed_9 * vertex_unnamed_67.zzzz) + vertex_unnamed_237;
				vertex_unnamed_171 = (vertex_unnamed_245 * vertex_unnamed_245) + vertex_unnamed_171;
				vertex_unnamed_9 = (vertex_unnamed_9 * vertex_unnamed_9) + vertex_unnamed_171;
				vertex_unnamed_9 = max(vertex_unnamed_9, 9.9999999747524270787835121154785e-07f.xxxx);
				vertex_unnamed_171 = rsqrt(vertex_unnamed_9);
				vertex_unnamed_9 = (vertex_unnamed_9 * unity_4LightAtten0) + 1.0f.xxxx;
				vertex_unnamed_9 = 1.0f.xxxx / vertex_unnamed_9;
				vertex_unnamed_67 *= vertex_unnamed_171;
				vertex_unnamed_67 = max(vertex_unnamed_67, 0.0f.xxxx);
				vertex_unnamed_9 *= vertex_unnamed_67;
				float3 vertex_unnamed_313 = vertex_unnamed_9.yyy * unity_LightColor[1].xyz;
				vertex_unnamed_67.x = vertex_unnamed_313.x;
				vertex_unnamed_67.y = vertex_unnamed_313.y;
				vertex_unnamed_67.z = vertex_unnamed_313.z;
				float4 vertex_unnamed_326 = vertex_unnamed_67;
				float3 vertex_unnamed_328 = (unity_LightColor[0].xyz * vertex_unnamed_9.xxx) + vertex_unnamed_326.xyz;
				vertex_unnamed_67.x = vertex_unnamed_328.x;
				vertex_unnamed_67.y = vertex_unnamed_328.y;
				vertex_unnamed_67.z = vertex_unnamed_328.z;
				float4 vertex_unnamed_338 = vertex_unnamed_9;
				float3 vertex_unnamed_343 = (unity_LightColor[2].xyz * vertex_unnamed_338.zzz) + vertex_unnamed_67.xyz;
				vertex_unnamed_9.x = vertex_unnamed_343.x;
				vertex_unnamed_9.y = vertex_unnamed_343.y;
				vertex_unnamed_9.z = vertex_unnamed_343.z;
				float4 vertex_unnamed_353 = vertex_unnamed_9;
				float4 vertex_unnamed_356 = vertex_unnamed_9;
				float3 vertex_unnamed_358 = (unity_LightColor[3].xyz * vertex_unnamed_353.www) + vertex_unnamed_356.xyz;
				vertex_unnamed_9.x = vertex_unnamed_358.x;
				vertex_unnamed_9.y = vertex_unnamed_358.y;
				vertex_unnamed_9.z = vertex_unnamed_358.z;
				vertex_output_3 = vertex_unnamed_9.xyz + vertex_unnamed_165.xyz;
				vertex_unnamed_9.x = vertex_unnamed_41.y * _ProjectionParams.x;
				vertex_unnamed_9.w = vertex_unnamed_9.x * 0.5f;
				float2 vertex_unnamed_388 = vertex_unnamed_41.xw * 0.5f.xx;
				vertex_unnamed_9.x = vertex_unnamed_388.x;
				vertex_unnamed_9.z = vertex_unnamed_388.y;
				vertex_output_4.z = vertex_unnamed_41.zw.x;
				vertex_output_4.w = vertex_unnamed_41.zw.y;
				float2 vertex_unnamed_405 = vertex_unnamed_9.zz + vertex_unnamed_9.xw;
				vertex_output_4.x = vertex_unnamed_405.x;
				vertex_output_4.y = vertex_unnamed_405.y;
				vertex_output_5 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float4 fragment_output_0;
			static float3 fragment_input_2;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float3 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				float3 fragment_unnamed_68 = (fragment_unnamed_9 * fragment_input_2) + fragment_unnamed_9;
				fragment_output_0.x = fragment_unnamed_68.x;
				fragment_output_0.y = fragment_unnamed_68.y;
				fragment_output_0.z = fragment_unnamed_68.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(LIGHTPROBE_SH) && defined(SHADOWS_SCREEN) && defined(VERTEXLIGHT_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(DIRECTIONAL) && defined(FOG_LINEAR) && !defined(LIGHTPROBE_SH) && !defined(SHADOWS_SCREEN) && !defined(VERTEXLIGHT_ON) && !defined(FOG_EXP) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_FogParams;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float3 vertex_output_0;
			static float vertex_output_1;
			static float3 vertex_input_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float3 vertex_output_4;
			static float4 vertex_output_5;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float vertex_output_1 : TEXCOORD3; // vs_TEXCOORD3
				float3 vertex_output_2 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float3 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD4; // vs_TEXCOORD4
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float vertex_unnamed_131;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_output_0 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_9 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_9;
				gl_Position = vertex_unnamed_9;
				vertex_output_1 = (vertex_unnamed_9.z * unity_FogParams.z) + unity_FogParams.w;
				vertex_unnamed_9.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_9.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_9.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_131 = dot(vertex_unnamed_9.xyz, vertex_unnamed_9.xyz);
				vertex_unnamed_131 = rsqrt(vertex_unnamed_131);
				vertex_output_2 = vertex_unnamed_131.xxx * vertex_unnamed_9.xyz;
				vertex_output_3 = vertex_input_2;
				vertex_output_4 = 0.0f.xxx;
				vertex_output_5 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;
			float4 unity_FogColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float3 fragment_input_2;
			static float fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float3 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
				float fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_73;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9 * fragment_input_2) + fragment_unnamed_9;
				fragment_unnamed_9 += (-unity_FogColor.xyz);
				fragment_unnamed_73 = fragment_input_3;
				fragment_unnamed_73 = clamp(fragment_unnamed_73, 0.0f, 1.0f);
				float3 fragment_unnamed_88 = (fragment_unnamed_73.xxx * fragment_unnamed_9) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_88.x;
				fragment_output_0.y = fragment_unnamed_88.y;
				fragment_output_0.z = fragment_unnamed_88.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(FOG_LINEAR) && !defined(LIGHTPROBE_SH) && !defined(SHADOWS_SCREEN) && !defined(VERTEXLIGHT_ON) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(DIRECTIONAL) && defined(FOG_LINEAR) && defined(LIGHTPROBE_SH) && !defined(SHADOWS_SCREEN) && !defined(VERTEXLIGHT_ON) && !defined(FOG_EXP) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_FogParams;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4 unity_SHBr;
			float4 unity_SHBg;
			float4 unity_SHBb;
			float4 unity_SHC;
			float4 unity_SHAr;
			float4 unity_SHAg;
			float4 unity_SHAb;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float3 vertex_output_0;
			static float vertex_output_1;
			static float3 vertex_input_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float3 vertex_output_4;
			static float4 vertex_output_5;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float vertex_output_1 : TEXCOORD3; // vs_TEXCOORD3
				float3 vertex_output_2 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float3 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD4; // vs_TEXCOORD4
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float vertex_unnamed_131;
			static float4 vertex_unnamed_172;
			static float3 vertex_unnamed_179;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_output_0 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_9 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_9;
				gl_Position = vertex_unnamed_9;
				vertex_output_1 = (vertex_unnamed_9.z * unity_FogParams.z) + unity_FogParams.w;
				vertex_unnamed_9.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_9.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_9.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_131 = dot(vertex_unnamed_9.xyz, vertex_unnamed_9.xyz);
				vertex_unnamed_131 = rsqrt(vertex_unnamed_131);
				float4 vertex_unnamed_141 = vertex_unnamed_9;
				float3 vertex_unnamed_143 = vertex_unnamed_131.xxx * vertex_unnamed_141.xyz;
				vertex_unnamed_9.x = vertex_unnamed_143.x;
				vertex_unnamed_9.y = vertex_unnamed_143.y;
				vertex_unnamed_9.z = vertex_unnamed_143.z;
				vertex_output_2 = vertex_unnamed_9.xyz;
				vertex_output_3 = vertex_input_2;
				vertex_unnamed_41.x = vertex_unnamed_9.y * vertex_unnamed_9.y;
				vertex_unnamed_41.x = (vertex_unnamed_9.x * vertex_unnamed_9.x) + (-vertex_unnamed_41.x);
				vertex_unnamed_172 = vertex_unnamed_9.yzzx * vertex_unnamed_9.xyzz;
				vertex_unnamed_179.x = dot(unity_SHBr, vertex_unnamed_172);
				vertex_unnamed_179.y = dot(unity_SHBg, vertex_unnamed_172);
				vertex_unnamed_179.z = dot(unity_SHBb, vertex_unnamed_172);
				float4 vertex_unnamed_198 = vertex_unnamed_41;
				float3 vertex_unnamed_202 = (unity_SHC.xyz * vertex_unnamed_198.xxx) + vertex_unnamed_179;
				vertex_unnamed_41.x = vertex_unnamed_202.x;
				vertex_unnamed_41.y = vertex_unnamed_202.y;
				vertex_unnamed_41.z = vertex_unnamed_202.z;
				vertex_unnamed_9.w = 1.0f;
				vertex_unnamed_172.x = dot(unity_SHAr, vertex_unnamed_9);
				vertex_unnamed_172.y = dot(unity_SHAg, vertex_unnamed_9);
				vertex_unnamed_172.z = dot(unity_SHAb, vertex_unnamed_9);
				vertex_output_4 = vertex_unnamed_41.xyz + vertex_unnamed_172.xyz;
				vertex_output_5 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;
			float4 unity_FogColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float3 fragment_input_2;
			static float fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float3 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
				float fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_73;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9 * fragment_input_2) + fragment_unnamed_9;
				fragment_unnamed_9 += (-unity_FogColor.xyz);
				fragment_unnamed_73 = fragment_input_3;
				fragment_unnamed_73 = clamp(fragment_unnamed_73, 0.0f, 1.0f);
				float3 fragment_unnamed_88 = (fragment_unnamed_73.xxx * fragment_unnamed_9) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_88.x;
				fragment_output_0.y = fragment_unnamed_88.y;
				fragment_output_0.z = fragment_unnamed_88.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(FOG_LINEAR) && defined(LIGHTPROBE_SH) && !defined(SHADOWS_SCREEN) && !defined(VERTEXLIGHT_ON) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(DIRECTIONAL) && defined(FOG_LINEAR) && defined(SHADOWS_SCREEN) && !defined(LIGHTPROBE_SH) && !defined(VERTEXLIGHT_ON) && !defined(FOG_EXP) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4 _ProjectionParams;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float3 vertex_output_0;
			static float3 vertex_input_1;
			static float3 vertex_output_1;
			static float vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float3 vertex_output_4;
			static float4 vertex_output_5;
			static float4 vertex_output_6;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float3 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float vertex_output_2 : TEXCOORD3; // vs_TEXCOORD3
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float3 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD4; // vs_TEXCOORD4
				float4 vertex_output_6 : TEXCOORD5; // vs_TEXCOORD5
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float vertex_unnamed_118;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_output_0 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_9 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_9;
				gl_Position = vertex_unnamed_9;
				vertex_unnamed_41.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_118 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_118 = rsqrt(vertex_unnamed_118);
				vertex_output_1 = vertex_unnamed_118.xxx * vertex_unnamed_41.xyz;
				vertex_output_2 = vertex_unnamed_9.z;
				vertex_output_3 = vertex_input_2;
				vertex_output_4 = 0.0f.xxx;
				vertex_unnamed_9.y *= _ProjectionParams.x;
				float3 vertex_unnamed_154 = vertex_unnamed_9.xwy * 0.5f.xxx;
				vertex_unnamed_41.x = vertex_unnamed_154.x;
				vertex_unnamed_41.z = vertex_unnamed_154.y;
				vertex_unnamed_41.w = vertex_unnamed_154.z;
				vertex_output_5.z = vertex_unnamed_9.zw.x;
				vertex_output_5.w = vertex_unnamed_9.zw.y;
				float2 vertex_unnamed_174 = vertex_unnamed_41.zz + vertex_unnamed_41.xw;
				vertex_output_5.x = vertex_unnamed_174.x;
				vertex_output_5.y = vertex_unnamed_174.y;
				vertex_output_6 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				stage_output.vertex_output_6 = vertex_output_6;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;
			float4 unity_FogColor;
			float4 unity_FogParams;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float3 fragment_input_2;
			static float fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float3 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
				float fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_73;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9 * fragment_input_2) + fragment_unnamed_9;
				fragment_unnamed_9 += (-unity_FogColor.xyz);
				fragment_unnamed_73 = (fragment_input_3 * unity_FogParams.z) + unity_FogParams.w;
				fragment_unnamed_73 = clamp(fragment_unnamed_73, 0.0f, 1.0f);
				float3 fragment_unnamed_97 = (fragment_unnamed_73.xxx * fragment_unnamed_9) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_97.x;
				fragment_output_0.y = fragment_unnamed_97.y;
				fragment_output_0.z = fragment_unnamed_97.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(FOG_LINEAR) && defined(SHADOWS_SCREEN) && !defined(LIGHTPROBE_SH) && !defined(VERTEXLIGHT_ON) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(DIRECTIONAL) && defined(FOG_LINEAR) && defined(LIGHTPROBE_SH) && defined(SHADOWS_SCREEN) && !defined(VERTEXLIGHT_ON) && !defined(FOG_EXP) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4 unity_SHBr;
			float4 unity_SHBg;
			float4 unity_SHBb;
			float4 unity_SHC;
			float4 unity_SHAr;
			float4 unity_SHAg;
			float4 unity_SHAb;
			float4 _ProjectionParams;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float3 vertex_output_0;
			static float vertex_output_1;
			static float3 vertex_input_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float3 vertex_output_4;
			static float4 vertex_output_5;
			static float4 vertex_output_6;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float vertex_output_1 : TEXCOORD3; // vs_TEXCOORD3
				float3 vertex_output_2 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float3 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD4; // vs_TEXCOORD4
				float4 vertex_output_6 : TEXCOORD5; // vs_TEXCOORD5
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float vertex_unnamed_122;
			static float3 vertex_unnamed_148;
			static float4 vertex_unnamed_165;
			static float3 vertex_unnamed_171;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_output_0 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_9 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_9;
				gl_Position = vertex_unnamed_9;
				vertex_output_1 = vertex_unnamed_9.z;
				vertex_unnamed_41.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_122 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_122 = rsqrt(vertex_unnamed_122);
				float4 vertex_unnamed_132 = vertex_unnamed_41;
				float3 vertex_unnamed_134 = vertex_unnamed_122.xxx * vertex_unnamed_132.xyz;
				vertex_unnamed_41.x = vertex_unnamed_134.x;
				vertex_unnamed_41.y = vertex_unnamed_134.y;
				vertex_unnamed_41.z = vertex_unnamed_134.z;
				vertex_output_2 = vertex_unnamed_41.xyz;
				vertex_output_3 = vertex_input_2;
				vertex_unnamed_148.x = vertex_unnamed_41.y * vertex_unnamed_41.y;
				vertex_unnamed_148.x = (vertex_unnamed_41.x * vertex_unnamed_41.x) + (-vertex_unnamed_148.x);
				vertex_unnamed_165 = vertex_unnamed_41.yzzx * vertex_unnamed_41.xyzz;
				vertex_unnamed_171.x = dot(unity_SHBr, vertex_unnamed_165);
				vertex_unnamed_171.y = dot(unity_SHBg, vertex_unnamed_165);
				vertex_unnamed_171.z = dot(unity_SHBb, vertex_unnamed_165);
				vertex_unnamed_148 = (unity_SHC.xyz * vertex_unnamed_148.xxx) + vertex_unnamed_171;
				vertex_unnamed_41.w = 1.0f;
				vertex_unnamed_165.x = dot(unity_SHAr, vertex_unnamed_41);
				vertex_unnamed_165.y = dot(unity_SHAg, vertex_unnamed_41);
				vertex_unnamed_165.z = dot(unity_SHAb, vertex_unnamed_41);
				vertex_output_4 = vertex_unnamed_148 + vertex_unnamed_165.xyz;
				vertex_unnamed_9.y *= _ProjectionParams.x;
				float3 vertex_unnamed_230 = vertex_unnamed_9.xwy * 0.5f.xxx;
				vertex_unnamed_41.x = vertex_unnamed_230.x;
				vertex_unnamed_41.z = vertex_unnamed_230.y;
				vertex_unnamed_41.w = vertex_unnamed_230.z;
				vertex_output_5.z = vertex_unnamed_9.zw.x;
				vertex_output_5.w = vertex_unnamed_9.zw.y;
				float2 vertex_unnamed_249 = vertex_unnamed_41.zz + vertex_unnamed_41.xw;
				vertex_output_5.x = vertex_unnamed_249.x;
				vertex_output_5.y = vertex_unnamed_249.y;
				vertex_output_6 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				stage_output.vertex_output_6 = vertex_output_6;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;
			float4 unity_FogColor;
			float4 unity_FogParams;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float3 fragment_input_2;
			static float fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float3 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
				float fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_73;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9 * fragment_input_2) + fragment_unnamed_9;
				fragment_unnamed_9 += (-unity_FogColor.xyz);
				fragment_unnamed_73 = (fragment_input_3 * unity_FogParams.z) + unity_FogParams.w;
				fragment_unnamed_73 = clamp(fragment_unnamed_73, 0.0f, 1.0f);
				float3 fragment_unnamed_97 = (fragment_unnamed_73.xxx * fragment_unnamed_9) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_97.x;
				fragment_output_0.y = fragment_unnamed_97.y;
				fragment_output_0.z = fragment_unnamed_97.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(FOG_LINEAR) && defined(LIGHTPROBE_SH) && defined(SHADOWS_SCREEN) && !defined(VERTEXLIGHT_ON) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(DIRECTIONAL) && defined(FOG_LINEAR) && defined(VERTEXLIGHT_ON) && !defined(LIGHTPROBE_SH) && !defined(SHADOWS_SCREEN) && !defined(FOG_EXP) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_FogParams;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4 unity_4LightPosY0;
			float4 unity_4LightPosX0;
			float4 unity_4LightPosZ0;
			float4 unity_4LightAtten0;
			float4 unity_LightColor[8];

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float vertex_output_0;
			static float3 vertex_input_1;
			static float3 vertex_output_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float3 vertex_output_4;
			static float4 vertex_output_5;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float vertex_output_0 : TEXCOORD3; // vs_TEXCOORD3
				float3 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float3 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD4; // vs_TEXCOORD4
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float4 vertex_unnamed_67;
			static float vertex_unnamed_136;
			static float4 vertex_unnamed_171;
			static float4 vertex_unnamed_179;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				float4 vertex_unnamed_54 = vertex_unnamed_9;
				float3 vertex_unnamed_56 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_54.xyz;
				vertex_unnamed_9.x = vertex_unnamed_56.x;
				vertex_unnamed_9.y = vertex_unnamed_56.y;
				vertex_unnamed_9.z = vertex_unnamed_56.z;
				vertex_unnamed_67 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_67 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_67;
				vertex_unnamed_67 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_67;
				vertex_unnamed_41 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_67;
				gl_Position = vertex_unnamed_41;
				vertex_output_0 = (vertex_unnamed_41.z * unity_FogParams.z) + unity_FogParams.w;
				vertex_unnamed_41.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_136 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_136 = rsqrt(vertex_unnamed_136);
				float4 vertex_unnamed_146 = vertex_unnamed_41;
				float3 vertex_unnamed_148 = vertex_unnamed_136.xxx * vertex_unnamed_146.xyz;
				vertex_unnamed_41.x = vertex_unnamed_148.x;
				vertex_unnamed_41.y = vertex_unnamed_148.y;
				vertex_unnamed_41.z = vertex_unnamed_148.z;
				vertex_output_1 = vertex_unnamed_41.xyz;
				vertex_output_2 = vertex_unnamed_9.xyz;
				vertex_output_3 = vertex_input_2;
				vertex_unnamed_67 = (-vertex_unnamed_9.yyyy) + unity_4LightPosY0;
				vertex_unnamed_171 = vertex_unnamed_41.yyyy * vertex_unnamed_67;
				vertex_unnamed_67 *= vertex_unnamed_67;
				vertex_unnamed_179 = (-vertex_unnamed_9.xxxx) + unity_4LightPosX0;
				vertex_unnamed_9 = (-vertex_unnamed_9.zzzz) + unity_4LightPosZ0;
				vertex_unnamed_171 = (vertex_unnamed_179 * vertex_unnamed_41.xxxx) + vertex_unnamed_171;
				vertex_unnamed_41 = (vertex_unnamed_9 * vertex_unnamed_41.zzzz) + vertex_unnamed_171;
				vertex_unnamed_67 = (vertex_unnamed_179 * vertex_unnamed_179) + vertex_unnamed_67;
				vertex_unnamed_9 = (vertex_unnamed_9 * vertex_unnamed_9) + vertex_unnamed_67;
				vertex_unnamed_9 = max(vertex_unnamed_9, 9.9999999747524270787835121154785e-07f.xxxx);
				vertex_unnamed_67 = rsqrt(vertex_unnamed_9);
				vertex_unnamed_9 = (vertex_unnamed_9 * unity_4LightAtten0) + 1.0f.xxxx;
				vertex_unnamed_9 = 1.0f.xxxx / vertex_unnamed_9;
				vertex_unnamed_41 *= vertex_unnamed_67;
				vertex_unnamed_41 = max(vertex_unnamed_41, 0.0f.xxxx);
				vertex_unnamed_9 *= vertex_unnamed_41;
				float3 vertex_unnamed_248 = vertex_unnamed_9.yyy * unity_LightColor[1].xyz;
				vertex_unnamed_41.x = vertex_unnamed_248.x;
				vertex_unnamed_41.y = vertex_unnamed_248.y;
				vertex_unnamed_41.z = vertex_unnamed_248.z;
				float4 vertex_unnamed_261 = vertex_unnamed_41;
				float3 vertex_unnamed_263 = (unity_LightColor[0].xyz * vertex_unnamed_9.xxx) + vertex_unnamed_261.xyz;
				vertex_unnamed_41.x = vertex_unnamed_263.x;
				vertex_unnamed_41.y = vertex_unnamed_263.y;
				vertex_unnamed_41.z = vertex_unnamed_263.z;
				float4 vertex_unnamed_273 = vertex_unnamed_9;
				float3 vertex_unnamed_278 = (unity_LightColor[2].xyz * vertex_unnamed_273.zzz) + vertex_unnamed_41.xyz;
				vertex_unnamed_9.x = vertex_unnamed_278.x;
				vertex_unnamed_9.y = vertex_unnamed_278.y;
				vertex_unnamed_9.z = vertex_unnamed_278.z;
				vertex_output_4 = (unity_LightColor[3].xyz * vertex_unnamed_9.www) + vertex_unnamed_9.xyz;
				vertex_output_5 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;
			float4 unity_FogColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float3 fragment_input_2;
			static float fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float3 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
				float fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_73;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9 * fragment_input_2) + fragment_unnamed_9;
				fragment_unnamed_9 += (-unity_FogColor.xyz);
				fragment_unnamed_73 = fragment_input_3;
				fragment_unnamed_73 = clamp(fragment_unnamed_73, 0.0f, 1.0f);
				float3 fragment_unnamed_88 = (fragment_unnamed_73.xxx * fragment_unnamed_9) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_88.x;
				fragment_output_0.y = fragment_unnamed_88.y;
				fragment_output_0.z = fragment_unnamed_88.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(FOG_LINEAR) && defined(VERTEXLIGHT_ON) && !defined(LIGHTPROBE_SH) && !defined(SHADOWS_SCREEN) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(DIRECTIONAL) && defined(FOG_LINEAR) && defined(LIGHTPROBE_SH) && defined(VERTEXLIGHT_ON) && !defined(SHADOWS_SCREEN) && !defined(FOG_EXP) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_FogParams;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4 unity_SHBr;
			float4 unity_SHBg;
			float4 unity_SHBb;
			float4 unity_SHC;
			float4 unity_SHAr;
			float4 unity_SHAg;
			float4 unity_SHAb;
			float4 unity_4LightPosY0;
			float4 unity_4LightPosX0;
			float4 unity_4LightPosZ0;
			float4 unity_4LightAtten0;
			float4 unity_LightColor[8];

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float vertex_output_0;
			static float3 vertex_input_1;
			static float3 vertex_output_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float3 vertex_output_4;
			static float4 vertex_output_5;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float vertex_output_0 : TEXCOORD3; // vs_TEXCOORD3
				float3 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float3 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD4; // vs_TEXCOORD4
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float4 vertex_unnamed_67;
			static float vertex_unnamed_136;
			static float4 vertex_unnamed_183;
			static float4 vertex_unnamed_248;
			static float4 vertex_unnamed_256;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				float4 vertex_unnamed_54 = vertex_unnamed_9;
				float3 vertex_unnamed_56 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_54.xyz;
				vertex_unnamed_9.x = vertex_unnamed_56.x;
				vertex_unnamed_9.y = vertex_unnamed_56.y;
				vertex_unnamed_9.z = vertex_unnamed_56.z;
				vertex_unnamed_67 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_67 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_67;
				vertex_unnamed_67 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_67;
				vertex_unnamed_41 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_67;
				gl_Position = vertex_unnamed_41;
				vertex_output_0 = (vertex_unnamed_41.z * unity_FogParams.z) + unity_FogParams.w;
				vertex_unnamed_41.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_136 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_136 = rsqrt(vertex_unnamed_136);
				float4 vertex_unnamed_146 = vertex_unnamed_41;
				float3 vertex_unnamed_148 = vertex_unnamed_136.xxx * vertex_unnamed_146.xyz;
				vertex_unnamed_41.x = vertex_unnamed_148.x;
				vertex_unnamed_41.y = vertex_unnamed_148.y;
				vertex_unnamed_41.z = vertex_unnamed_148.z;
				vertex_output_1 = vertex_unnamed_41.xyz;
				vertex_output_2 = vertex_unnamed_9.xyz;
				vertex_output_3 = vertex_input_2;
				vertex_unnamed_136 = vertex_unnamed_41.y * vertex_unnamed_41.y;
				vertex_unnamed_136 = (vertex_unnamed_41.x * vertex_unnamed_41.x) + (-vertex_unnamed_136);
				vertex_unnamed_67 = vertex_unnamed_41.yzzx * vertex_unnamed_41.xyzz;
				vertex_unnamed_183.x = dot(unity_SHBr, vertex_unnamed_67);
				vertex_unnamed_183.y = dot(unity_SHBg, vertex_unnamed_67);
				vertex_unnamed_183.z = dot(unity_SHBb, vertex_unnamed_67);
				float3 vertex_unnamed_207 = (unity_SHC.xyz * vertex_unnamed_136.xxx) + vertex_unnamed_183.xyz;
				vertex_unnamed_67.x = vertex_unnamed_207.x;
				vertex_unnamed_67.y = vertex_unnamed_207.y;
				vertex_unnamed_67.z = vertex_unnamed_207.z;
				vertex_unnamed_41.w = 1.0f;
				vertex_unnamed_183.x = dot(unity_SHAr, vertex_unnamed_41);
				vertex_unnamed_183.y = dot(unity_SHAg, vertex_unnamed_41);
				vertex_unnamed_183.z = dot(unity_SHAb, vertex_unnamed_41);
				float4 vertex_unnamed_231 = vertex_unnamed_67;
				float3 vertex_unnamed_235 = vertex_unnamed_231.xyz + vertex_unnamed_183.xyz;
				vertex_unnamed_67.x = vertex_unnamed_235.x;
				vertex_unnamed_67.y = vertex_unnamed_235.y;
				vertex_unnamed_67.z = vertex_unnamed_235.z;
				vertex_unnamed_183 = (-vertex_unnamed_9.yyyy) + unity_4LightPosY0;
				vertex_unnamed_248 = vertex_unnamed_41.yyyy * vertex_unnamed_183;
				vertex_unnamed_183 *= vertex_unnamed_183;
				vertex_unnamed_256 = (-vertex_unnamed_9.xxxx) + unity_4LightPosX0;
				vertex_unnamed_9 = (-vertex_unnamed_9.zzzz) + unity_4LightPosZ0;
				vertex_unnamed_248 = (vertex_unnamed_256 * vertex_unnamed_41.xxxx) + vertex_unnamed_248;
				vertex_unnamed_41 = (vertex_unnamed_9 * vertex_unnamed_41.zzzz) + vertex_unnamed_248;
				vertex_unnamed_183 = (vertex_unnamed_256 * vertex_unnamed_256) + vertex_unnamed_183;
				vertex_unnamed_9 = (vertex_unnamed_9 * vertex_unnamed_9) + vertex_unnamed_183;
				vertex_unnamed_9 = max(vertex_unnamed_9, 9.9999999747524270787835121154785e-07f.xxxx);
				vertex_unnamed_183 = rsqrt(vertex_unnamed_9);
				vertex_unnamed_9 = (vertex_unnamed_9 * unity_4LightAtten0) + 1.0f.xxxx;
				vertex_unnamed_9 = 1.0f.xxxx / vertex_unnamed_9;
				vertex_unnamed_41 *= vertex_unnamed_183;
				vertex_unnamed_41 = max(vertex_unnamed_41, 0.0f.xxxx);
				vertex_unnamed_9 *= vertex_unnamed_41;
				float3 vertex_unnamed_324 = vertex_unnamed_9.yyy * unity_LightColor[1].xyz;
				vertex_unnamed_41.x = vertex_unnamed_324.x;
				vertex_unnamed_41.y = vertex_unnamed_324.y;
				vertex_unnamed_41.z = vertex_unnamed_324.z;
				float4 vertex_unnamed_337 = vertex_unnamed_41;
				float3 vertex_unnamed_339 = (unity_LightColor[0].xyz * vertex_unnamed_9.xxx) + vertex_unnamed_337.xyz;
				vertex_unnamed_41.x = vertex_unnamed_339.x;
				vertex_unnamed_41.y = vertex_unnamed_339.y;
				vertex_unnamed_41.z = vertex_unnamed_339.z;
				float4 vertex_unnamed_349 = vertex_unnamed_9;
				float3 vertex_unnamed_354 = (unity_LightColor[2].xyz * vertex_unnamed_349.zzz) + vertex_unnamed_41.xyz;
				vertex_unnamed_9.x = vertex_unnamed_354.x;
				vertex_unnamed_9.y = vertex_unnamed_354.y;
				vertex_unnamed_9.z = vertex_unnamed_354.z;
				float4 vertex_unnamed_364 = vertex_unnamed_9;
				float4 vertex_unnamed_367 = vertex_unnamed_9;
				float3 vertex_unnamed_369 = (unity_LightColor[3].xyz * vertex_unnamed_364.www) + vertex_unnamed_367.xyz;
				vertex_unnamed_9.x = vertex_unnamed_369.x;
				vertex_unnamed_9.y = vertex_unnamed_369.y;
				vertex_unnamed_9.z = vertex_unnamed_369.z;
				vertex_output_4 = vertex_unnamed_9.xyz + vertex_unnamed_67.xyz;
				vertex_output_5 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;
			float4 unity_FogColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float3 fragment_input_2;
			static float fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float3 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
				float fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_73;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9 * fragment_input_2) + fragment_unnamed_9;
				fragment_unnamed_9 += (-unity_FogColor.xyz);
				fragment_unnamed_73 = fragment_input_3;
				fragment_unnamed_73 = clamp(fragment_unnamed_73, 0.0f, 1.0f);
				float3 fragment_unnamed_88 = (fragment_unnamed_73.xxx * fragment_unnamed_9) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_88.x;
				fragment_output_0.y = fragment_unnamed_88.y;
				fragment_output_0.z = fragment_unnamed_88.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(FOG_LINEAR) && defined(LIGHTPROBE_SH) && defined(VERTEXLIGHT_ON) && !defined(SHADOWS_SCREEN) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(DIRECTIONAL) && defined(FOG_LINEAR) && defined(SHADOWS_SCREEN) && defined(VERTEXLIGHT_ON) && !defined(LIGHTPROBE_SH) && !defined(FOG_EXP) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4 unity_4LightPosY0;
			float4 unity_4LightPosX0;
			float4 unity_4LightPosZ0;
			float4 unity_4LightAtten0;
			float4 unity_LightColor[8];
			float4 _ProjectionParams;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float vertex_output_0;
			static float3 vertex_input_1;
			static float3 vertex_output_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float3 vertex_output_4;
			static float4 vertex_output_5;
			static float4 vertex_output_6;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float vertex_output_0 : TEXCOORD3; // vs_TEXCOORD3
				float3 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float3 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD4; // vs_TEXCOORD4
				float4 vertex_output_6 : TEXCOORD5; // vs_TEXCOORD5
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float4 vertex_unnamed_67;
			static float vertex_unnamed_127;
			static float4 vertex_unnamed_156;
			static float4 vertex_unnamed_163;
			static float4 vertex_unnamed_171;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				float4 vertex_unnamed_54 = vertex_unnamed_9;
				float3 vertex_unnamed_56 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_54.xyz;
				vertex_unnamed_9.x = vertex_unnamed_56.x;
				vertex_unnamed_9.y = vertex_unnamed_56.y;
				vertex_unnamed_9.z = vertex_unnamed_56.z;
				vertex_unnamed_67 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_67 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_67;
				vertex_unnamed_67 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_67;
				vertex_unnamed_41 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_67;
				gl_Position = vertex_unnamed_41;
				vertex_output_0 = vertex_unnamed_41.z;
				vertex_unnamed_67.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_67.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_67.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_127 = dot(vertex_unnamed_67.xyz, vertex_unnamed_67.xyz);
				vertex_unnamed_127 = rsqrt(vertex_unnamed_127);
				float4 vertex_unnamed_137 = vertex_unnamed_67;
				float3 vertex_unnamed_139 = vertex_unnamed_127.xxx * vertex_unnamed_137.xyz;
				vertex_unnamed_67.x = vertex_unnamed_139.x;
				vertex_unnamed_67.y = vertex_unnamed_139.y;
				vertex_unnamed_67.z = vertex_unnamed_139.z;
				vertex_output_1 = vertex_unnamed_67.xyz;
				vertex_output_2 = vertex_unnamed_9.xyz;
				vertex_output_3 = vertex_input_2;
				vertex_unnamed_156 = (-vertex_unnamed_9.yyyy) + unity_4LightPosY0;
				vertex_unnamed_163 = vertex_unnamed_67.yyyy * vertex_unnamed_156;
				vertex_unnamed_156 *= vertex_unnamed_156;
				vertex_unnamed_171 = (-vertex_unnamed_9.xxxx) + unity_4LightPosX0;
				vertex_unnamed_9 = (-vertex_unnamed_9.zzzz) + unity_4LightPosZ0;
				vertex_unnamed_163 = (vertex_unnamed_171 * vertex_unnamed_67.xxxx) + vertex_unnamed_163;
				vertex_unnamed_67 = (vertex_unnamed_9 * vertex_unnamed_67.zzzz) + vertex_unnamed_163;
				vertex_unnamed_156 = (vertex_unnamed_171 * vertex_unnamed_171) + vertex_unnamed_156;
				vertex_unnamed_9 = (vertex_unnamed_9 * vertex_unnamed_9) + vertex_unnamed_156;
				vertex_unnamed_9 = max(vertex_unnamed_9, 9.9999999747524270787835121154785e-07f.xxxx);
				vertex_unnamed_156 = rsqrt(vertex_unnamed_9);
				vertex_unnamed_9 = (vertex_unnamed_9 * unity_4LightAtten0) + 1.0f.xxxx;
				vertex_unnamed_9 = 1.0f.xxxx / vertex_unnamed_9;
				vertex_unnamed_67 *= vertex_unnamed_156;
				vertex_unnamed_67 = max(vertex_unnamed_67, 0.0f.xxxx);
				vertex_unnamed_9 *= vertex_unnamed_67;
				float3 vertex_unnamed_240 = vertex_unnamed_9.yyy * unity_LightColor[1].xyz;
				vertex_unnamed_67.x = vertex_unnamed_240.x;
				vertex_unnamed_67.y = vertex_unnamed_240.y;
				vertex_unnamed_67.z = vertex_unnamed_240.z;
				float4 vertex_unnamed_253 = vertex_unnamed_67;
				float3 vertex_unnamed_255 = (unity_LightColor[0].xyz * vertex_unnamed_9.xxx) + vertex_unnamed_253.xyz;
				vertex_unnamed_67.x = vertex_unnamed_255.x;
				vertex_unnamed_67.y = vertex_unnamed_255.y;
				vertex_unnamed_67.z = vertex_unnamed_255.z;
				float4 vertex_unnamed_265 = vertex_unnamed_9;
				float3 vertex_unnamed_270 = (unity_LightColor[2].xyz * vertex_unnamed_265.zzz) + vertex_unnamed_67.xyz;
				vertex_unnamed_9.x = vertex_unnamed_270.x;
				vertex_unnamed_9.y = vertex_unnamed_270.y;
				vertex_unnamed_9.z = vertex_unnamed_270.z;
				vertex_output_4 = (unity_LightColor[3].xyz * vertex_unnamed_9.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9.x = vertex_unnamed_41.y * _ProjectionParams.x;
				vertex_unnamed_9.w = vertex_unnamed_9.x * 0.5f;
				float2 vertex_unnamed_305 = vertex_unnamed_41.xw * 0.5f.xx;
				vertex_unnamed_9.x = vertex_unnamed_305.x;
				vertex_unnamed_9.z = vertex_unnamed_305.y;
				vertex_output_5.z = vertex_unnamed_41.zw.x;
				vertex_output_5.w = vertex_unnamed_41.zw.y;
				float2 vertex_unnamed_321 = vertex_unnamed_9.zz + vertex_unnamed_9.xw;
				vertex_output_5.x = vertex_unnamed_321.x;
				vertex_output_5.y = vertex_unnamed_321.y;
				vertex_output_6 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				stage_output.vertex_output_6 = vertex_output_6;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;
			float4 unity_FogColor;
			float4 unity_FogParams;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float3 fragment_input_2;
			static float fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float3 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
				float fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_73;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9 * fragment_input_2) + fragment_unnamed_9;
				fragment_unnamed_9 += (-unity_FogColor.xyz);
				fragment_unnamed_73 = (fragment_input_3 * unity_FogParams.z) + unity_FogParams.w;
				fragment_unnamed_73 = clamp(fragment_unnamed_73, 0.0f, 1.0f);
				float3 fragment_unnamed_97 = (fragment_unnamed_73.xxx * fragment_unnamed_9) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_97.x;
				fragment_output_0.y = fragment_unnamed_97.y;
				fragment_output_0.z = fragment_unnamed_97.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(FOG_LINEAR) && defined(SHADOWS_SCREEN) && defined(VERTEXLIGHT_ON) && !defined(LIGHTPROBE_SH) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(DIRECTIONAL) && defined(FOG_LINEAR) && defined(LIGHTPROBE_SH) && defined(SHADOWS_SCREEN) && defined(VERTEXLIGHT_ON) && !defined(FOG_EXP) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4 unity_SHBr;
			float4 unity_SHBg;
			float4 unity_SHBb;
			float4 unity_SHC;
			float4 unity_SHAr;
			float4 unity_SHAg;
			float4 unity_SHAb;
			float4 unity_4LightPosY0;
			float4 unity_4LightPosX0;
			float4 unity_4LightPosZ0;
			float4 unity_4LightAtten0;
			float4 unity_LightColor[8];
			float4 _ProjectionParams;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float vertex_output_0;
			static float3 vertex_input_1;
			static float3 vertex_output_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float3 vertex_output_4;
			static float4 vertex_output_5;
			static float4 vertex_output_6;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float vertex_output_0 : TEXCOORD3; // vs_TEXCOORD3
				float3 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float3 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD4; // vs_TEXCOORD4
				float4 vertex_output_6 : TEXCOORD5; // vs_TEXCOORD5
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float4 vertex_unnamed_67;
			static float vertex_unnamed_127;
			static float4 vertex_unnamed_169;
			static float4 vertex_unnamed_175;
			static float4 vertex_unnamed_241;
			static float4 vertex_unnamed_249;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				float4 vertex_unnamed_54 = vertex_unnamed_9;
				float3 vertex_unnamed_56 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_54.xyz;
				vertex_unnamed_9.x = vertex_unnamed_56.x;
				vertex_unnamed_9.y = vertex_unnamed_56.y;
				vertex_unnamed_9.z = vertex_unnamed_56.z;
				vertex_unnamed_67 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_67 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_67;
				vertex_unnamed_67 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_67;
				vertex_unnamed_41 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_67;
				gl_Position = vertex_unnamed_41;
				vertex_output_0 = vertex_unnamed_41.z;
				vertex_unnamed_67.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_67.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_67.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_127 = dot(vertex_unnamed_67.xyz, vertex_unnamed_67.xyz);
				vertex_unnamed_127 = rsqrt(vertex_unnamed_127);
				float4 vertex_unnamed_137 = vertex_unnamed_67;
				float3 vertex_unnamed_139 = vertex_unnamed_127.xxx * vertex_unnamed_137.xyz;
				vertex_unnamed_67.x = vertex_unnamed_139.x;
				vertex_unnamed_67.y = vertex_unnamed_139.y;
				vertex_unnamed_67.z = vertex_unnamed_139.z;
				vertex_output_1 = vertex_unnamed_67.xyz;
				vertex_output_2 = vertex_unnamed_9.xyz;
				vertex_output_3 = vertex_input_2;
				vertex_unnamed_127 = vertex_unnamed_67.y * vertex_unnamed_67.y;
				vertex_unnamed_127 = (vertex_unnamed_67.x * vertex_unnamed_67.x) + (-vertex_unnamed_127);
				vertex_unnamed_169 = vertex_unnamed_67.yzzx * vertex_unnamed_67.xyzz;
				vertex_unnamed_175.x = dot(unity_SHBr, vertex_unnamed_169);
				vertex_unnamed_175.y = dot(unity_SHBg, vertex_unnamed_169);
				vertex_unnamed_175.z = dot(unity_SHBb, vertex_unnamed_169);
				float3 vertex_unnamed_199 = (unity_SHC.xyz * vertex_unnamed_127.xxx) + vertex_unnamed_175.xyz;
				vertex_unnamed_169.x = vertex_unnamed_199.x;
				vertex_unnamed_169.y = vertex_unnamed_199.y;
				vertex_unnamed_169.z = vertex_unnamed_199.z;
				vertex_unnamed_67.w = 1.0f;
				vertex_unnamed_175.x = dot(unity_SHAr, vertex_unnamed_67);
				vertex_unnamed_175.y = dot(unity_SHAg, vertex_unnamed_67);
				vertex_unnamed_175.z = dot(unity_SHAb, vertex_unnamed_67);
				float4 vertex_unnamed_224 = vertex_unnamed_169;
				float3 vertex_unnamed_228 = vertex_unnamed_224.xyz + vertex_unnamed_175.xyz;
				vertex_unnamed_169.x = vertex_unnamed_228.x;
				vertex_unnamed_169.y = vertex_unnamed_228.y;
				vertex_unnamed_169.z = vertex_unnamed_228.z;
				vertex_unnamed_175 = (-vertex_unnamed_9.yyyy) + unity_4LightPosY0;
				vertex_unnamed_241 = vertex_unnamed_67.yyyy * vertex_unnamed_175;
				vertex_unnamed_175 *= vertex_unnamed_175;
				vertex_unnamed_249 = (-vertex_unnamed_9.xxxx) + unity_4LightPosX0;
				vertex_unnamed_9 = (-vertex_unnamed_9.zzzz) + unity_4LightPosZ0;
				vertex_unnamed_241 = (vertex_unnamed_249 * vertex_unnamed_67.xxxx) + vertex_unnamed_241;
				vertex_unnamed_67 = (vertex_unnamed_9 * vertex_unnamed_67.zzzz) + vertex_unnamed_241;
				vertex_unnamed_175 = (vertex_unnamed_249 * vertex_unnamed_249) + vertex_unnamed_175;
				vertex_unnamed_9 = (vertex_unnamed_9 * vertex_unnamed_9) + vertex_unnamed_175;
				vertex_unnamed_9 = max(vertex_unnamed_9, 9.9999999747524270787835121154785e-07f.xxxx);
				vertex_unnamed_175 = rsqrt(vertex_unnamed_9);
				vertex_unnamed_9 = (vertex_unnamed_9 * unity_4LightAtten0) + 1.0f.xxxx;
				vertex_unnamed_9 = 1.0f.xxxx / vertex_unnamed_9;
				vertex_unnamed_67 *= vertex_unnamed_175;
				vertex_unnamed_67 = max(vertex_unnamed_67, 0.0f.xxxx);
				vertex_unnamed_9 *= vertex_unnamed_67;
				float3 vertex_unnamed_317 = vertex_unnamed_9.yyy * unity_LightColor[1].xyz;
				vertex_unnamed_67.x = vertex_unnamed_317.x;
				vertex_unnamed_67.y = vertex_unnamed_317.y;
				vertex_unnamed_67.z = vertex_unnamed_317.z;
				float4 vertex_unnamed_330 = vertex_unnamed_67;
				float3 vertex_unnamed_332 = (unity_LightColor[0].xyz * vertex_unnamed_9.xxx) + vertex_unnamed_330.xyz;
				vertex_unnamed_67.x = vertex_unnamed_332.x;
				vertex_unnamed_67.y = vertex_unnamed_332.y;
				vertex_unnamed_67.z = vertex_unnamed_332.z;
				float4 vertex_unnamed_342 = vertex_unnamed_9;
				float3 vertex_unnamed_347 = (unity_LightColor[2].xyz * vertex_unnamed_342.zzz) + vertex_unnamed_67.xyz;
				vertex_unnamed_9.x = vertex_unnamed_347.x;
				vertex_unnamed_9.y = vertex_unnamed_347.y;
				vertex_unnamed_9.z = vertex_unnamed_347.z;
				float4 vertex_unnamed_357 = vertex_unnamed_9;
				float4 vertex_unnamed_360 = vertex_unnamed_9;
				float3 vertex_unnamed_362 = (unity_LightColor[3].xyz * vertex_unnamed_357.www) + vertex_unnamed_360.xyz;
				vertex_unnamed_9.x = vertex_unnamed_362.x;
				vertex_unnamed_9.y = vertex_unnamed_362.y;
				vertex_unnamed_9.z = vertex_unnamed_362.z;
				vertex_output_4 = vertex_unnamed_9.xyz + vertex_unnamed_169.xyz;
				vertex_unnamed_9.x = vertex_unnamed_41.y * _ProjectionParams.x;
				vertex_unnamed_9.w = vertex_unnamed_9.x * 0.5f;
				float2 vertex_unnamed_392 = vertex_unnamed_41.xw * 0.5f.xx;
				vertex_unnamed_9.x = vertex_unnamed_392.x;
				vertex_unnamed_9.z = vertex_unnamed_392.y;
				vertex_output_5.z = vertex_unnamed_41.zw.x;
				vertex_output_5.w = vertex_unnamed_41.zw.y;
				float2 vertex_unnamed_408 = vertex_unnamed_9.zz + vertex_unnamed_9.xw;
				vertex_output_5.x = vertex_unnamed_408.x;
				vertex_output_5.y = vertex_unnamed_408.y;
				vertex_output_6 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				stage_output.vertex_output_6 = vertex_output_6;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;
			float4 unity_FogColor;
			float4 unity_FogParams;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float3 fragment_input_2;
			static float fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float3 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
				float fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_73;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9 * fragment_input_2) + fragment_unnamed_9;
				fragment_unnamed_9 += (-unity_FogColor.xyz);
				fragment_unnamed_73 = (fragment_input_3 * unity_FogParams.z) + unity_FogParams.w;
				fragment_unnamed_73 = clamp(fragment_unnamed_73, 0.0f, 1.0f);
				float3 fragment_unnamed_97 = (fragment_unnamed_73.xxx * fragment_unnamed_9) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_97.x;
				fragment_output_0.y = fragment_unnamed_97.y;
				fragment_output_0.z = fragment_unnamed_97.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(FOG_LINEAR) && defined(LIGHTPROBE_SH) && defined(SHADOWS_SCREEN) && defined(VERTEXLIGHT_ON) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(DIRECTIONAL) && defined(FOG_EXP) && !defined(LIGHTPROBE_SH) && !defined(SHADOWS_SCREEN) && !defined(VERTEXLIGHT_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_FogParams;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float3 vertex_output_0;
			static float vertex_output_1;
			static float3 vertex_input_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float3 vertex_output_4;
			static float4 vertex_output_5;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float vertex_output_1 : TEXCOORD3; // vs_TEXCOORD3
				float3 vertex_output_2 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float3 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD4; // vs_TEXCOORD4
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float vertex_unnamed_132;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_output_0 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_9 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_9;
				gl_Position = vertex_unnamed_9;
				vertex_unnamed_9.x = vertex_unnamed_9.z * unity_FogParams.y;
				vertex_output_1 = exp2(-vertex_unnamed_9.x);
				vertex_unnamed_9.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_9.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_9.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_132 = dot(vertex_unnamed_9.xyz, vertex_unnamed_9.xyz);
				vertex_unnamed_132 = rsqrt(vertex_unnamed_132);
				vertex_output_2 = vertex_unnamed_132.xxx * vertex_unnamed_9.xyz;
				vertex_output_3 = vertex_input_2;
				vertex_output_4 = 0.0f.xxx;
				vertex_output_5 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;
			float4 unity_FogColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float3 fragment_input_2;
			static float fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float3 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
				float fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_73;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9 * fragment_input_2) + fragment_unnamed_9;
				fragment_unnamed_9 += (-unity_FogColor.xyz);
				fragment_unnamed_73 = fragment_input_3;
				fragment_unnamed_73 = clamp(fragment_unnamed_73, 0.0f, 1.0f);
				float3 fragment_unnamed_88 = (fragment_unnamed_73.xxx * fragment_unnamed_9) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_88.x;
				fragment_output_0.y = fragment_unnamed_88.y;
				fragment_output_0.z = fragment_unnamed_88.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(FOG_EXP) && !defined(LIGHTPROBE_SH) && !defined(SHADOWS_SCREEN) && !defined(VERTEXLIGHT_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)


			#if defined(DIRECTIONAL) && defined(FOG_EXP) && defined(LIGHTPROBE_SH) && !defined(SHADOWS_SCREEN) && !defined(VERTEXLIGHT_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_FogParams;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4 unity_SHBr;
			float4 unity_SHBg;
			float4 unity_SHBb;
			float4 unity_SHC;
			float4 unity_SHAr;
			float4 unity_SHAg;
			float4 unity_SHAb;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float3 vertex_output_0;
			static float vertex_output_1;
			static float3 vertex_input_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float3 vertex_output_4;
			static float4 vertex_output_5;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float vertex_output_1 : TEXCOORD3; // vs_TEXCOORD3
				float3 vertex_output_2 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float3 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD4; // vs_TEXCOORD4
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float vertex_unnamed_132;
			static float4 vertex_unnamed_173;
			static float3 vertex_unnamed_180;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_output_0 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_9 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_9;
				gl_Position = vertex_unnamed_9;
				vertex_unnamed_9.x = vertex_unnamed_9.z * unity_FogParams.y;
				vertex_output_1 = exp2(-vertex_unnamed_9.x);
				vertex_unnamed_9.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_9.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_9.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_132 = dot(vertex_unnamed_9.xyz, vertex_unnamed_9.xyz);
				vertex_unnamed_132 = rsqrt(vertex_unnamed_132);
				float4 vertex_unnamed_142 = vertex_unnamed_9;
				float3 vertex_unnamed_144 = vertex_unnamed_132.xxx * vertex_unnamed_142.xyz;
				vertex_unnamed_9.x = vertex_unnamed_144.x;
				vertex_unnamed_9.y = vertex_unnamed_144.y;
				vertex_unnamed_9.z = vertex_unnamed_144.z;
				vertex_output_2 = vertex_unnamed_9.xyz;
				vertex_output_3 = vertex_input_2;
				vertex_unnamed_41.x = vertex_unnamed_9.y * vertex_unnamed_9.y;
				vertex_unnamed_41.x = (vertex_unnamed_9.x * vertex_unnamed_9.x) + (-vertex_unnamed_41.x);
				vertex_unnamed_173 = vertex_unnamed_9.yzzx * vertex_unnamed_9.xyzz;
				vertex_unnamed_180.x = dot(unity_SHBr, vertex_unnamed_173);
				vertex_unnamed_180.y = dot(unity_SHBg, vertex_unnamed_173);
				vertex_unnamed_180.z = dot(unity_SHBb, vertex_unnamed_173);
				float4 vertex_unnamed_199 = vertex_unnamed_41;
				float3 vertex_unnamed_203 = (unity_SHC.xyz * vertex_unnamed_199.xxx) + vertex_unnamed_180;
				vertex_unnamed_41.x = vertex_unnamed_203.x;
				vertex_unnamed_41.y = vertex_unnamed_203.y;
				vertex_unnamed_41.z = vertex_unnamed_203.z;
				vertex_unnamed_9.w = 1.0f;
				vertex_unnamed_173.x = dot(unity_SHAr, vertex_unnamed_9);
				vertex_unnamed_173.y = dot(unity_SHAg, vertex_unnamed_9);
				vertex_unnamed_173.z = dot(unity_SHAb, vertex_unnamed_9);
				vertex_output_4 = vertex_unnamed_41.xyz + vertex_unnamed_173.xyz;
				vertex_output_5 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;
			float4 unity_FogColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float3 fragment_input_2;
			static float fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float3 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
				float fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_73;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9 * fragment_input_2) + fragment_unnamed_9;
				fragment_unnamed_9 += (-unity_FogColor.xyz);
				fragment_unnamed_73 = fragment_input_3;
				fragment_unnamed_73 = clamp(fragment_unnamed_73, 0.0f, 1.0f);
				float3 fragment_unnamed_88 = (fragment_unnamed_73.xxx * fragment_unnamed_9) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_88.x;
				fragment_output_0.y = fragment_unnamed_88.y;
				fragment_output_0.z = fragment_unnamed_88.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(FOG_EXP) && defined(LIGHTPROBE_SH) && !defined(SHADOWS_SCREEN) && !defined(VERTEXLIGHT_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)


			#if defined(DIRECTIONAL) && defined(FOG_EXP) && defined(SHADOWS_SCREEN) && !defined(LIGHTPROBE_SH) && !defined(VERTEXLIGHT_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4 _ProjectionParams;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float3 vertex_output_0;
			static float3 vertex_input_1;
			static float3 vertex_output_1;
			static float vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float3 vertex_output_4;
			static float4 vertex_output_5;
			static float4 vertex_output_6;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float3 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float vertex_output_2 : TEXCOORD3; // vs_TEXCOORD3
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float3 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD4; // vs_TEXCOORD4
				float4 vertex_output_6 : TEXCOORD5; // vs_TEXCOORD5
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float vertex_unnamed_118;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_output_0 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_9 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_9;
				gl_Position = vertex_unnamed_9;
				vertex_unnamed_41.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_118 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_118 = rsqrt(vertex_unnamed_118);
				vertex_output_1 = vertex_unnamed_118.xxx * vertex_unnamed_41.xyz;
				vertex_output_2 = vertex_unnamed_9.z;
				vertex_output_3 = vertex_input_2;
				vertex_output_4 = 0.0f.xxx;
				vertex_unnamed_9.y *= _ProjectionParams.x;
				float3 vertex_unnamed_154 = vertex_unnamed_9.xwy * 0.5f.xxx;
				vertex_unnamed_41.x = vertex_unnamed_154.x;
				vertex_unnamed_41.z = vertex_unnamed_154.y;
				vertex_unnamed_41.w = vertex_unnamed_154.z;
				vertex_output_5.z = vertex_unnamed_9.zw.x;
				vertex_output_5.w = vertex_unnamed_9.zw.y;
				float2 vertex_unnamed_174 = vertex_unnamed_41.zz + vertex_unnamed_41.xw;
				vertex_output_5.x = vertex_unnamed_174.x;
				vertex_output_5.y = vertex_unnamed_174.y;
				vertex_output_6 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				stage_output.vertex_output_6 = vertex_output_6;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;
			float4 unity_FogColor;
			float4 unity_FogParams;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float3 fragment_input_2;
			static float fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float3 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
				float fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_73;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9 * fragment_input_2) + fragment_unnamed_9;
				fragment_unnamed_9 += (-unity_FogColor.xyz);
				fragment_unnamed_73 = fragment_input_3 * unity_FogParams.y;
				fragment_unnamed_73 = exp2(-fragment_unnamed_73);
				fragment_unnamed_73 = min(fragment_unnamed_73, 1.0f);
				float3 fragment_unnamed_94 = (fragment_unnamed_73.xxx * fragment_unnamed_9) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_94.x;
				fragment_output_0.y = fragment_unnamed_94.y;
				fragment_output_0.z = fragment_unnamed_94.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(FOG_EXP) && defined(SHADOWS_SCREEN) && !defined(LIGHTPROBE_SH) && !defined(VERTEXLIGHT_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)


			#if defined(DIRECTIONAL) && defined(FOG_EXP) && defined(LIGHTPROBE_SH) && defined(SHADOWS_SCREEN) && !defined(VERTEXLIGHT_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4 unity_SHBr;
			float4 unity_SHBg;
			float4 unity_SHBb;
			float4 unity_SHC;
			float4 unity_SHAr;
			float4 unity_SHAg;
			float4 unity_SHAb;
			float4 _ProjectionParams;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float3 vertex_output_0;
			static float vertex_output_1;
			static float3 vertex_input_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float3 vertex_output_4;
			static float4 vertex_output_5;
			static float4 vertex_output_6;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float vertex_output_1 : TEXCOORD3; // vs_TEXCOORD3
				float3 vertex_output_2 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float3 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD4; // vs_TEXCOORD4
				float4 vertex_output_6 : TEXCOORD5; // vs_TEXCOORD5
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float vertex_unnamed_122;
			static float3 vertex_unnamed_148;
			static float4 vertex_unnamed_165;
			static float3 vertex_unnamed_171;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_output_0 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_9 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_9;
				gl_Position = vertex_unnamed_9;
				vertex_output_1 = vertex_unnamed_9.z;
				vertex_unnamed_41.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_122 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_122 = rsqrt(vertex_unnamed_122);
				float4 vertex_unnamed_132 = vertex_unnamed_41;
				float3 vertex_unnamed_134 = vertex_unnamed_122.xxx * vertex_unnamed_132.xyz;
				vertex_unnamed_41.x = vertex_unnamed_134.x;
				vertex_unnamed_41.y = vertex_unnamed_134.y;
				vertex_unnamed_41.z = vertex_unnamed_134.z;
				vertex_output_2 = vertex_unnamed_41.xyz;
				vertex_output_3 = vertex_input_2;
				vertex_unnamed_148.x = vertex_unnamed_41.y * vertex_unnamed_41.y;
				vertex_unnamed_148.x = (vertex_unnamed_41.x * vertex_unnamed_41.x) + (-vertex_unnamed_148.x);
				vertex_unnamed_165 = vertex_unnamed_41.yzzx * vertex_unnamed_41.xyzz;
				vertex_unnamed_171.x = dot(unity_SHBr, vertex_unnamed_165);
				vertex_unnamed_171.y = dot(unity_SHBg, vertex_unnamed_165);
				vertex_unnamed_171.z = dot(unity_SHBb, vertex_unnamed_165);
				vertex_unnamed_148 = (unity_SHC.xyz * vertex_unnamed_148.xxx) + vertex_unnamed_171;
				vertex_unnamed_41.w = 1.0f;
				vertex_unnamed_165.x = dot(unity_SHAr, vertex_unnamed_41);
				vertex_unnamed_165.y = dot(unity_SHAg, vertex_unnamed_41);
				vertex_unnamed_165.z = dot(unity_SHAb, vertex_unnamed_41);
				vertex_output_4 = vertex_unnamed_148 + vertex_unnamed_165.xyz;
				vertex_unnamed_9.y *= _ProjectionParams.x;
				float3 vertex_unnamed_230 = vertex_unnamed_9.xwy * 0.5f.xxx;
				vertex_unnamed_41.x = vertex_unnamed_230.x;
				vertex_unnamed_41.z = vertex_unnamed_230.y;
				vertex_unnamed_41.w = vertex_unnamed_230.z;
				vertex_output_5.z = vertex_unnamed_9.zw.x;
				vertex_output_5.w = vertex_unnamed_9.zw.y;
				float2 vertex_unnamed_249 = vertex_unnamed_41.zz + vertex_unnamed_41.xw;
				vertex_output_5.x = vertex_unnamed_249.x;
				vertex_output_5.y = vertex_unnamed_249.y;
				vertex_output_6 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				stage_output.vertex_output_6 = vertex_output_6;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;
			float4 unity_FogColor;
			float4 unity_FogParams;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float3 fragment_input_2;
			static float fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float3 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
				float fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_73;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9 * fragment_input_2) + fragment_unnamed_9;
				fragment_unnamed_9 += (-unity_FogColor.xyz);
				fragment_unnamed_73 = fragment_input_3 * unity_FogParams.y;
				fragment_unnamed_73 = exp2(-fragment_unnamed_73);
				fragment_unnamed_73 = min(fragment_unnamed_73, 1.0f);
				float3 fragment_unnamed_94 = (fragment_unnamed_73.xxx * fragment_unnamed_9) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_94.x;
				fragment_output_0.y = fragment_unnamed_94.y;
				fragment_output_0.z = fragment_unnamed_94.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(FOG_EXP) && defined(LIGHTPROBE_SH) && defined(SHADOWS_SCREEN) && !defined(VERTEXLIGHT_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)


			#if defined(DIRECTIONAL) && defined(FOG_EXP) && defined(VERTEXLIGHT_ON) && !defined(LIGHTPROBE_SH) && !defined(SHADOWS_SCREEN) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_FogParams;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4 unity_4LightPosY0;
			float4 unity_4LightPosX0;
			float4 unity_4LightPosZ0;
			float4 unity_4LightAtten0;
			float4 unity_LightColor[8];

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float vertex_output_0;
			static float3 vertex_input_1;
			static float3 vertex_output_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float3 vertex_output_4;
			static float4 vertex_output_5;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float vertex_output_0 : TEXCOORD3; // vs_TEXCOORD3
				float3 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float3 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD4; // vs_TEXCOORD4
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float4 vertex_unnamed_67;
			static float vertex_unnamed_102;
			static float4 vertex_unnamed_170;
			static float4 vertex_unnamed_178;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				float4 vertex_unnamed_54 = vertex_unnamed_9;
				float3 vertex_unnamed_56 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_54.xyz;
				vertex_unnamed_9.x = vertex_unnamed_56.x;
				vertex_unnamed_9.y = vertex_unnamed_56.y;
				vertex_unnamed_9.z = vertex_unnamed_56.z;
				vertex_unnamed_67 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_67 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_67;
				vertex_unnamed_67 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_67;
				vertex_unnamed_41 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_67;
				gl_Position = vertex_unnamed_41;
				vertex_unnamed_102 = vertex_unnamed_41.z * unity_FogParams.y;
				vertex_output_0 = exp2(-vertex_unnamed_102);
				vertex_unnamed_41.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_102 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_102 = rsqrt(vertex_unnamed_102);
				float4 vertex_unnamed_145 = vertex_unnamed_41;
				float3 vertex_unnamed_147 = vertex_unnamed_102.xxx * vertex_unnamed_145.xyz;
				vertex_unnamed_41.x = vertex_unnamed_147.x;
				vertex_unnamed_41.y = vertex_unnamed_147.y;
				vertex_unnamed_41.z = vertex_unnamed_147.z;
				vertex_output_1 = vertex_unnamed_41.xyz;
				vertex_output_2 = vertex_unnamed_9.xyz;
				vertex_output_3 = vertex_input_2;
				vertex_unnamed_67 = (-vertex_unnamed_9.yyyy) + unity_4LightPosY0;
				vertex_unnamed_170 = vertex_unnamed_41.yyyy * vertex_unnamed_67;
				vertex_unnamed_67 *= vertex_unnamed_67;
				vertex_unnamed_178 = (-vertex_unnamed_9.xxxx) + unity_4LightPosX0;
				vertex_unnamed_9 = (-vertex_unnamed_9.zzzz) + unity_4LightPosZ0;
				vertex_unnamed_170 = (vertex_unnamed_178 * vertex_unnamed_41.xxxx) + vertex_unnamed_170;
				vertex_unnamed_41 = (vertex_unnamed_9 * vertex_unnamed_41.zzzz) + vertex_unnamed_170;
				vertex_unnamed_67 = (vertex_unnamed_178 * vertex_unnamed_178) + vertex_unnamed_67;
				vertex_unnamed_9 = (vertex_unnamed_9 * vertex_unnamed_9) + vertex_unnamed_67;
				vertex_unnamed_9 = max(vertex_unnamed_9, 9.9999999747524270787835121154785e-07f.xxxx);
				vertex_unnamed_67 = rsqrt(vertex_unnamed_9);
				vertex_unnamed_9 = (vertex_unnamed_9 * unity_4LightAtten0) + 1.0f.xxxx;
				vertex_unnamed_9 = 1.0f.xxxx / vertex_unnamed_9;
				vertex_unnamed_41 *= vertex_unnamed_67;
				vertex_unnamed_41 = max(vertex_unnamed_41, 0.0f.xxxx);
				vertex_unnamed_9 *= vertex_unnamed_41;
				float3 vertex_unnamed_247 = vertex_unnamed_9.yyy * unity_LightColor[1].xyz;
				vertex_unnamed_41.x = vertex_unnamed_247.x;
				vertex_unnamed_41.y = vertex_unnamed_247.y;
				vertex_unnamed_41.z = vertex_unnamed_247.z;
				float4 vertex_unnamed_260 = vertex_unnamed_41;
				float3 vertex_unnamed_262 = (unity_LightColor[0].xyz * vertex_unnamed_9.xxx) + vertex_unnamed_260.xyz;
				vertex_unnamed_41.x = vertex_unnamed_262.x;
				vertex_unnamed_41.y = vertex_unnamed_262.y;
				vertex_unnamed_41.z = vertex_unnamed_262.z;
				float4 vertex_unnamed_272 = vertex_unnamed_9;
				float3 vertex_unnamed_277 = (unity_LightColor[2].xyz * vertex_unnamed_272.zzz) + vertex_unnamed_41.xyz;
				vertex_unnamed_9.x = vertex_unnamed_277.x;
				vertex_unnamed_9.y = vertex_unnamed_277.y;
				vertex_unnamed_9.z = vertex_unnamed_277.z;
				vertex_output_4 = (unity_LightColor[3].xyz * vertex_unnamed_9.www) + vertex_unnamed_9.xyz;
				vertex_output_5 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;
			float4 unity_FogColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float3 fragment_input_2;
			static float fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float3 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
				float fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_73;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9 * fragment_input_2) + fragment_unnamed_9;
				fragment_unnamed_9 += (-unity_FogColor.xyz);
				fragment_unnamed_73 = fragment_input_3;
				fragment_unnamed_73 = clamp(fragment_unnamed_73, 0.0f, 1.0f);
				float3 fragment_unnamed_88 = (fragment_unnamed_73.xxx * fragment_unnamed_9) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_88.x;
				fragment_output_0.y = fragment_unnamed_88.y;
				fragment_output_0.z = fragment_unnamed_88.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(FOG_EXP) && defined(VERTEXLIGHT_ON) && !defined(LIGHTPROBE_SH) && !defined(SHADOWS_SCREEN) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)


			#if defined(DIRECTIONAL) && defined(FOG_EXP) && defined(LIGHTPROBE_SH) && defined(VERTEXLIGHT_ON) && !defined(SHADOWS_SCREEN) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_FogParams;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4 unity_SHBr;
			float4 unity_SHBg;
			float4 unity_SHBb;
			float4 unity_SHC;
			float4 unity_SHAr;
			float4 unity_SHAg;
			float4 unity_SHAb;
			float4 unity_4LightPosY0;
			float4 unity_4LightPosX0;
			float4 unity_4LightPosZ0;
			float4 unity_4LightAtten0;
			float4 unity_LightColor[8];

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float vertex_output_0;
			static float3 vertex_input_1;
			static float3 vertex_output_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float3 vertex_output_4;
			static float4 vertex_output_5;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float vertex_output_0 : TEXCOORD3; // vs_TEXCOORD3
				float3 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float3 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD4; // vs_TEXCOORD4
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float4 vertex_unnamed_67;
			static float vertex_unnamed_102;
			static float4 vertex_unnamed_182;
			static float4 vertex_unnamed_248;
			static float4 vertex_unnamed_256;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				float4 vertex_unnamed_54 = vertex_unnamed_9;
				float3 vertex_unnamed_56 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_54.xyz;
				vertex_unnamed_9.x = vertex_unnamed_56.x;
				vertex_unnamed_9.y = vertex_unnamed_56.y;
				vertex_unnamed_9.z = vertex_unnamed_56.z;
				vertex_unnamed_67 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_67 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_67;
				vertex_unnamed_67 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_67;
				vertex_unnamed_41 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_67;
				gl_Position = vertex_unnamed_41;
				vertex_unnamed_102 = vertex_unnamed_41.z * unity_FogParams.y;
				vertex_output_0 = exp2(-vertex_unnamed_102);
				vertex_unnamed_41.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_102 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_102 = rsqrt(vertex_unnamed_102);
				float4 vertex_unnamed_145 = vertex_unnamed_41;
				float3 vertex_unnamed_147 = vertex_unnamed_102.xxx * vertex_unnamed_145.xyz;
				vertex_unnamed_41.x = vertex_unnamed_147.x;
				vertex_unnamed_41.y = vertex_unnamed_147.y;
				vertex_unnamed_41.z = vertex_unnamed_147.z;
				vertex_output_1 = vertex_unnamed_41.xyz;
				vertex_output_2 = vertex_unnamed_9.xyz;
				vertex_output_3 = vertex_input_2;
				vertex_unnamed_102 = vertex_unnamed_41.y * vertex_unnamed_41.y;
				vertex_unnamed_102 = (vertex_unnamed_41.x * vertex_unnamed_41.x) + (-vertex_unnamed_102);
				vertex_unnamed_67 = vertex_unnamed_41.yzzx * vertex_unnamed_41.xyzz;
				vertex_unnamed_182.x = dot(unity_SHBr, vertex_unnamed_67);
				vertex_unnamed_182.y = dot(unity_SHBg, vertex_unnamed_67);
				vertex_unnamed_182.z = dot(unity_SHBb, vertex_unnamed_67);
				float3 vertex_unnamed_206 = (unity_SHC.xyz * vertex_unnamed_102.xxx) + vertex_unnamed_182.xyz;
				vertex_unnamed_67.x = vertex_unnamed_206.x;
				vertex_unnamed_67.y = vertex_unnamed_206.y;
				vertex_unnamed_67.z = vertex_unnamed_206.z;
				vertex_unnamed_41.w = 1.0f;
				vertex_unnamed_182.x = dot(unity_SHAr, vertex_unnamed_41);
				vertex_unnamed_182.y = dot(unity_SHAg, vertex_unnamed_41);
				vertex_unnamed_182.z = dot(unity_SHAb, vertex_unnamed_41);
				float4 vertex_unnamed_231 = vertex_unnamed_67;
				float3 vertex_unnamed_235 = vertex_unnamed_231.xyz + vertex_unnamed_182.xyz;
				vertex_unnamed_67.x = vertex_unnamed_235.x;
				vertex_unnamed_67.y = vertex_unnamed_235.y;
				vertex_unnamed_67.z = vertex_unnamed_235.z;
				vertex_unnamed_182 = (-vertex_unnamed_9.yyyy) + unity_4LightPosY0;
				vertex_unnamed_248 = vertex_unnamed_41.yyyy * vertex_unnamed_182;
				vertex_unnamed_182 *= vertex_unnamed_182;
				vertex_unnamed_256 = (-vertex_unnamed_9.xxxx) + unity_4LightPosX0;
				vertex_unnamed_9 = (-vertex_unnamed_9.zzzz) + unity_4LightPosZ0;
				vertex_unnamed_248 = (vertex_unnamed_256 * vertex_unnamed_41.xxxx) + vertex_unnamed_248;
				vertex_unnamed_41 = (vertex_unnamed_9 * vertex_unnamed_41.zzzz) + vertex_unnamed_248;
				vertex_unnamed_182 = (vertex_unnamed_256 * vertex_unnamed_256) + vertex_unnamed_182;
				vertex_unnamed_9 = (vertex_unnamed_9 * vertex_unnamed_9) + vertex_unnamed_182;
				vertex_unnamed_9 = max(vertex_unnamed_9, 9.9999999747524270787835121154785e-07f.xxxx);
				vertex_unnamed_182 = rsqrt(vertex_unnamed_9);
				vertex_unnamed_9 = (vertex_unnamed_9 * unity_4LightAtten0) + 1.0f.xxxx;
				vertex_unnamed_9 = 1.0f.xxxx / vertex_unnamed_9;
				vertex_unnamed_41 *= vertex_unnamed_182;
				vertex_unnamed_41 = max(vertex_unnamed_41, 0.0f.xxxx);
				vertex_unnamed_9 *= vertex_unnamed_41;
				float3 vertex_unnamed_324 = vertex_unnamed_9.yyy * unity_LightColor[1].xyz;
				vertex_unnamed_41.x = vertex_unnamed_324.x;
				vertex_unnamed_41.y = vertex_unnamed_324.y;
				vertex_unnamed_41.z = vertex_unnamed_324.z;
				float4 vertex_unnamed_337 = vertex_unnamed_41;
				float3 vertex_unnamed_339 = (unity_LightColor[0].xyz * vertex_unnamed_9.xxx) + vertex_unnamed_337.xyz;
				vertex_unnamed_41.x = vertex_unnamed_339.x;
				vertex_unnamed_41.y = vertex_unnamed_339.y;
				vertex_unnamed_41.z = vertex_unnamed_339.z;
				float4 vertex_unnamed_349 = vertex_unnamed_9;
				float3 vertex_unnamed_354 = (unity_LightColor[2].xyz * vertex_unnamed_349.zzz) + vertex_unnamed_41.xyz;
				vertex_unnamed_9.x = vertex_unnamed_354.x;
				vertex_unnamed_9.y = vertex_unnamed_354.y;
				vertex_unnamed_9.z = vertex_unnamed_354.z;
				float4 vertex_unnamed_364 = vertex_unnamed_9;
				float4 vertex_unnamed_367 = vertex_unnamed_9;
				float3 vertex_unnamed_369 = (unity_LightColor[3].xyz * vertex_unnamed_364.www) + vertex_unnamed_367.xyz;
				vertex_unnamed_9.x = vertex_unnamed_369.x;
				vertex_unnamed_9.y = vertex_unnamed_369.y;
				vertex_unnamed_9.z = vertex_unnamed_369.z;
				vertex_output_4 = vertex_unnamed_9.xyz + vertex_unnamed_67.xyz;
				vertex_output_5 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;
			float4 unity_FogColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float3 fragment_input_2;
			static float fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float3 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
				float fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_73;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9 * fragment_input_2) + fragment_unnamed_9;
				fragment_unnamed_9 += (-unity_FogColor.xyz);
				fragment_unnamed_73 = fragment_input_3;
				fragment_unnamed_73 = clamp(fragment_unnamed_73, 0.0f, 1.0f);
				float3 fragment_unnamed_88 = (fragment_unnamed_73.xxx * fragment_unnamed_9) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_88.x;
				fragment_output_0.y = fragment_unnamed_88.y;
				fragment_output_0.z = fragment_unnamed_88.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(FOG_EXP) && defined(LIGHTPROBE_SH) && defined(VERTEXLIGHT_ON) && !defined(SHADOWS_SCREEN) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)


			#if defined(DIRECTIONAL) && defined(FOG_EXP) && defined(SHADOWS_SCREEN) && defined(VERTEXLIGHT_ON) && !defined(LIGHTPROBE_SH) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4 unity_4LightPosY0;
			float4 unity_4LightPosX0;
			float4 unity_4LightPosZ0;
			float4 unity_4LightAtten0;
			float4 unity_LightColor[8];
			float4 _ProjectionParams;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float vertex_output_0;
			static float3 vertex_input_1;
			static float3 vertex_output_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float3 vertex_output_4;
			static float4 vertex_output_5;
			static float4 vertex_output_6;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float vertex_output_0 : TEXCOORD3; // vs_TEXCOORD3
				float3 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float3 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD4; // vs_TEXCOORD4
				float4 vertex_output_6 : TEXCOORD5; // vs_TEXCOORD5
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float4 vertex_unnamed_67;
			static float vertex_unnamed_127;
			static float4 vertex_unnamed_156;
			static float4 vertex_unnamed_163;
			static float4 vertex_unnamed_171;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				float4 vertex_unnamed_54 = vertex_unnamed_9;
				float3 vertex_unnamed_56 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_54.xyz;
				vertex_unnamed_9.x = vertex_unnamed_56.x;
				vertex_unnamed_9.y = vertex_unnamed_56.y;
				vertex_unnamed_9.z = vertex_unnamed_56.z;
				vertex_unnamed_67 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_67 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_67;
				vertex_unnamed_67 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_67;
				vertex_unnamed_41 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_67;
				gl_Position = vertex_unnamed_41;
				vertex_output_0 = vertex_unnamed_41.z;
				vertex_unnamed_67.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_67.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_67.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_127 = dot(vertex_unnamed_67.xyz, vertex_unnamed_67.xyz);
				vertex_unnamed_127 = rsqrt(vertex_unnamed_127);
				float4 vertex_unnamed_137 = vertex_unnamed_67;
				float3 vertex_unnamed_139 = vertex_unnamed_127.xxx * vertex_unnamed_137.xyz;
				vertex_unnamed_67.x = vertex_unnamed_139.x;
				vertex_unnamed_67.y = vertex_unnamed_139.y;
				vertex_unnamed_67.z = vertex_unnamed_139.z;
				vertex_output_1 = vertex_unnamed_67.xyz;
				vertex_output_2 = vertex_unnamed_9.xyz;
				vertex_output_3 = vertex_input_2;
				vertex_unnamed_156 = (-vertex_unnamed_9.yyyy) + unity_4LightPosY0;
				vertex_unnamed_163 = vertex_unnamed_67.yyyy * vertex_unnamed_156;
				vertex_unnamed_156 *= vertex_unnamed_156;
				vertex_unnamed_171 = (-vertex_unnamed_9.xxxx) + unity_4LightPosX0;
				vertex_unnamed_9 = (-vertex_unnamed_9.zzzz) + unity_4LightPosZ0;
				vertex_unnamed_163 = (vertex_unnamed_171 * vertex_unnamed_67.xxxx) + vertex_unnamed_163;
				vertex_unnamed_67 = (vertex_unnamed_9 * vertex_unnamed_67.zzzz) + vertex_unnamed_163;
				vertex_unnamed_156 = (vertex_unnamed_171 * vertex_unnamed_171) + vertex_unnamed_156;
				vertex_unnamed_9 = (vertex_unnamed_9 * vertex_unnamed_9) + vertex_unnamed_156;
				vertex_unnamed_9 = max(vertex_unnamed_9, 9.9999999747524270787835121154785e-07f.xxxx);
				vertex_unnamed_156 = rsqrt(vertex_unnamed_9);
				vertex_unnamed_9 = (vertex_unnamed_9 * unity_4LightAtten0) + 1.0f.xxxx;
				vertex_unnamed_9 = 1.0f.xxxx / vertex_unnamed_9;
				vertex_unnamed_67 *= vertex_unnamed_156;
				vertex_unnamed_67 = max(vertex_unnamed_67, 0.0f.xxxx);
				vertex_unnamed_9 *= vertex_unnamed_67;
				float3 vertex_unnamed_240 = vertex_unnamed_9.yyy * unity_LightColor[1].xyz;
				vertex_unnamed_67.x = vertex_unnamed_240.x;
				vertex_unnamed_67.y = vertex_unnamed_240.y;
				vertex_unnamed_67.z = vertex_unnamed_240.z;
				float4 vertex_unnamed_253 = vertex_unnamed_67;
				float3 vertex_unnamed_255 = (unity_LightColor[0].xyz * vertex_unnamed_9.xxx) + vertex_unnamed_253.xyz;
				vertex_unnamed_67.x = vertex_unnamed_255.x;
				vertex_unnamed_67.y = vertex_unnamed_255.y;
				vertex_unnamed_67.z = vertex_unnamed_255.z;
				float4 vertex_unnamed_265 = vertex_unnamed_9;
				float3 vertex_unnamed_270 = (unity_LightColor[2].xyz * vertex_unnamed_265.zzz) + vertex_unnamed_67.xyz;
				vertex_unnamed_9.x = vertex_unnamed_270.x;
				vertex_unnamed_9.y = vertex_unnamed_270.y;
				vertex_unnamed_9.z = vertex_unnamed_270.z;
				vertex_output_4 = (unity_LightColor[3].xyz * vertex_unnamed_9.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9.x = vertex_unnamed_41.y * _ProjectionParams.x;
				vertex_unnamed_9.w = vertex_unnamed_9.x * 0.5f;
				float2 vertex_unnamed_305 = vertex_unnamed_41.xw * 0.5f.xx;
				vertex_unnamed_9.x = vertex_unnamed_305.x;
				vertex_unnamed_9.z = vertex_unnamed_305.y;
				vertex_output_5.z = vertex_unnamed_41.zw.x;
				vertex_output_5.w = vertex_unnamed_41.zw.y;
				float2 vertex_unnamed_321 = vertex_unnamed_9.zz + vertex_unnamed_9.xw;
				vertex_output_5.x = vertex_unnamed_321.x;
				vertex_output_5.y = vertex_unnamed_321.y;
				vertex_output_6 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				stage_output.vertex_output_6 = vertex_output_6;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;
			float4 unity_FogColor;
			float4 unity_FogParams;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float3 fragment_input_2;
			static float fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float3 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
				float fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_73;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9 * fragment_input_2) + fragment_unnamed_9;
				fragment_unnamed_9 += (-unity_FogColor.xyz);
				fragment_unnamed_73 = fragment_input_3 * unity_FogParams.y;
				fragment_unnamed_73 = exp2(-fragment_unnamed_73);
				fragment_unnamed_73 = min(fragment_unnamed_73, 1.0f);
				float3 fragment_unnamed_94 = (fragment_unnamed_73.xxx * fragment_unnamed_9) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_94.x;
				fragment_output_0.y = fragment_unnamed_94.y;
				fragment_output_0.z = fragment_unnamed_94.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(FOG_EXP) && defined(SHADOWS_SCREEN) && defined(VERTEXLIGHT_ON) && !defined(LIGHTPROBE_SH) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)


			#if defined(DIRECTIONAL) && defined(FOG_EXP) && defined(LIGHTPROBE_SH) && defined(SHADOWS_SCREEN) && defined(VERTEXLIGHT_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4 unity_SHBr;
			float4 unity_SHBg;
			float4 unity_SHBb;
			float4 unity_SHC;
			float4 unity_SHAr;
			float4 unity_SHAg;
			float4 unity_SHAb;
			float4 unity_4LightPosY0;
			float4 unity_4LightPosX0;
			float4 unity_4LightPosZ0;
			float4 unity_4LightAtten0;
			float4 unity_LightColor[8];
			float4 _ProjectionParams;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float vertex_output_0;
			static float3 vertex_input_1;
			static float3 vertex_output_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float3 vertex_output_4;
			static float4 vertex_output_5;
			static float4 vertex_output_6;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float vertex_output_0 : TEXCOORD3; // vs_TEXCOORD3
				float3 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float3 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD4; // vs_TEXCOORD4
				float4 vertex_output_6 : TEXCOORD5; // vs_TEXCOORD5
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float4 vertex_unnamed_67;
			static float vertex_unnamed_127;
			static float4 vertex_unnamed_169;
			static float4 vertex_unnamed_175;
			static float4 vertex_unnamed_241;
			static float4 vertex_unnamed_249;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				float4 vertex_unnamed_54 = vertex_unnamed_9;
				float3 vertex_unnamed_56 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_54.xyz;
				vertex_unnamed_9.x = vertex_unnamed_56.x;
				vertex_unnamed_9.y = vertex_unnamed_56.y;
				vertex_unnamed_9.z = vertex_unnamed_56.z;
				vertex_unnamed_67 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_67 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_67;
				vertex_unnamed_67 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_67;
				vertex_unnamed_41 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_67;
				gl_Position = vertex_unnamed_41;
				vertex_output_0 = vertex_unnamed_41.z;
				vertex_unnamed_67.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_67.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_67.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_127 = dot(vertex_unnamed_67.xyz, vertex_unnamed_67.xyz);
				vertex_unnamed_127 = rsqrt(vertex_unnamed_127);
				float4 vertex_unnamed_137 = vertex_unnamed_67;
				float3 vertex_unnamed_139 = vertex_unnamed_127.xxx * vertex_unnamed_137.xyz;
				vertex_unnamed_67.x = vertex_unnamed_139.x;
				vertex_unnamed_67.y = vertex_unnamed_139.y;
				vertex_unnamed_67.z = vertex_unnamed_139.z;
				vertex_output_1 = vertex_unnamed_67.xyz;
				vertex_output_2 = vertex_unnamed_9.xyz;
				vertex_output_3 = vertex_input_2;
				vertex_unnamed_127 = vertex_unnamed_67.y * vertex_unnamed_67.y;
				vertex_unnamed_127 = (vertex_unnamed_67.x * vertex_unnamed_67.x) + (-vertex_unnamed_127);
				vertex_unnamed_169 = vertex_unnamed_67.yzzx * vertex_unnamed_67.xyzz;
				vertex_unnamed_175.x = dot(unity_SHBr, vertex_unnamed_169);
				vertex_unnamed_175.y = dot(unity_SHBg, vertex_unnamed_169);
				vertex_unnamed_175.z = dot(unity_SHBb, vertex_unnamed_169);
				float3 vertex_unnamed_199 = (unity_SHC.xyz * vertex_unnamed_127.xxx) + vertex_unnamed_175.xyz;
				vertex_unnamed_169.x = vertex_unnamed_199.x;
				vertex_unnamed_169.y = vertex_unnamed_199.y;
				vertex_unnamed_169.z = vertex_unnamed_199.z;
				vertex_unnamed_67.w = 1.0f;
				vertex_unnamed_175.x = dot(unity_SHAr, vertex_unnamed_67);
				vertex_unnamed_175.y = dot(unity_SHAg, vertex_unnamed_67);
				vertex_unnamed_175.z = dot(unity_SHAb, vertex_unnamed_67);
				float4 vertex_unnamed_224 = vertex_unnamed_169;
				float3 vertex_unnamed_228 = vertex_unnamed_224.xyz + vertex_unnamed_175.xyz;
				vertex_unnamed_169.x = vertex_unnamed_228.x;
				vertex_unnamed_169.y = vertex_unnamed_228.y;
				vertex_unnamed_169.z = vertex_unnamed_228.z;
				vertex_unnamed_175 = (-vertex_unnamed_9.yyyy) + unity_4LightPosY0;
				vertex_unnamed_241 = vertex_unnamed_67.yyyy * vertex_unnamed_175;
				vertex_unnamed_175 *= vertex_unnamed_175;
				vertex_unnamed_249 = (-vertex_unnamed_9.xxxx) + unity_4LightPosX0;
				vertex_unnamed_9 = (-vertex_unnamed_9.zzzz) + unity_4LightPosZ0;
				vertex_unnamed_241 = (vertex_unnamed_249 * vertex_unnamed_67.xxxx) + vertex_unnamed_241;
				vertex_unnamed_67 = (vertex_unnamed_9 * vertex_unnamed_67.zzzz) + vertex_unnamed_241;
				vertex_unnamed_175 = (vertex_unnamed_249 * vertex_unnamed_249) + vertex_unnamed_175;
				vertex_unnamed_9 = (vertex_unnamed_9 * vertex_unnamed_9) + vertex_unnamed_175;
				vertex_unnamed_9 = max(vertex_unnamed_9, 9.9999999747524270787835121154785e-07f.xxxx);
				vertex_unnamed_175 = rsqrt(vertex_unnamed_9);
				vertex_unnamed_9 = (vertex_unnamed_9 * unity_4LightAtten0) + 1.0f.xxxx;
				vertex_unnamed_9 = 1.0f.xxxx / vertex_unnamed_9;
				vertex_unnamed_67 *= vertex_unnamed_175;
				vertex_unnamed_67 = max(vertex_unnamed_67, 0.0f.xxxx);
				vertex_unnamed_9 *= vertex_unnamed_67;
				float3 vertex_unnamed_317 = vertex_unnamed_9.yyy * unity_LightColor[1].xyz;
				vertex_unnamed_67.x = vertex_unnamed_317.x;
				vertex_unnamed_67.y = vertex_unnamed_317.y;
				vertex_unnamed_67.z = vertex_unnamed_317.z;
				float4 vertex_unnamed_330 = vertex_unnamed_67;
				float3 vertex_unnamed_332 = (unity_LightColor[0].xyz * vertex_unnamed_9.xxx) + vertex_unnamed_330.xyz;
				vertex_unnamed_67.x = vertex_unnamed_332.x;
				vertex_unnamed_67.y = vertex_unnamed_332.y;
				vertex_unnamed_67.z = vertex_unnamed_332.z;
				float4 vertex_unnamed_342 = vertex_unnamed_9;
				float3 vertex_unnamed_347 = (unity_LightColor[2].xyz * vertex_unnamed_342.zzz) + vertex_unnamed_67.xyz;
				vertex_unnamed_9.x = vertex_unnamed_347.x;
				vertex_unnamed_9.y = vertex_unnamed_347.y;
				vertex_unnamed_9.z = vertex_unnamed_347.z;
				float4 vertex_unnamed_357 = vertex_unnamed_9;
				float4 vertex_unnamed_360 = vertex_unnamed_9;
				float3 vertex_unnamed_362 = (unity_LightColor[3].xyz * vertex_unnamed_357.www) + vertex_unnamed_360.xyz;
				vertex_unnamed_9.x = vertex_unnamed_362.x;
				vertex_unnamed_9.y = vertex_unnamed_362.y;
				vertex_unnamed_9.z = vertex_unnamed_362.z;
				vertex_output_4 = vertex_unnamed_9.xyz + vertex_unnamed_169.xyz;
				vertex_unnamed_9.x = vertex_unnamed_41.y * _ProjectionParams.x;
				vertex_unnamed_9.w = vertex_unnamed_9.x * 0.5f;
				float2 vertex_unnamed_392 = vertex_unnamed_41.xw * 0.5f.xx;
				vertex_unnamed_9.x = vertex_unnamed_392.x;
				vertex_unnamed_9.z = vertex_unnamed_392.y;
				vertex_output_5.z = vertex_unnamed_41.zw.x;
				vertex_output_5.w = vertex_unnamed_41.zw.y;
				float2 vertex_unnamed_408 = vertex_unnamed_9.zz + vertex_unnamed_9.xw;
				vertex_output_5.x = vertex_unnamed_408.x;
				vertex_output_5.y = vertex_unnamed_408.y;
				vertex_output_6 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				stage_output.vertex_output_6 = vertex_output_6;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;
			float4 unity_FogColor;
			float4 unity_FogParams;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float3 fragment_input_2;
			static float fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float3 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
				float fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_73;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9 * fragment_input_2) + fragment_unnamed_9;
				fragment_unnamed_9 += (-unity_FogColor.xyz);
				fragment_unnamed_73 = fragment_input_3 * unity_FogParams.y;
				fragment_unnamed_73 = exp2(-fragment_unnamed_73);
				fragment_unnamed_73 = min(fragment_unnamed_73, 1.0f);
				float3 fragment_unnamed_94 = (fragment_unnamed_73.xxx * fragment_unnamed_9) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_94.x;
				fragment_output_0.y = fragment_unnamed_94.y;
				fragment_output_0.z = fragment_unnamed_94.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(FOG_EXP) && defined(LIGHTPROBE_SH) && defined(SHADOWS_SCREEN) && defined(VERTEXLIGHT_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)


			#if defined(DIRECTIONAL) && defined(FOG_EXP2) && !defined(LIGHTPROBE_SH) && !defined(SHADOWS_SCREEN) && !defined(VERTEXLIGHT_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_FogParams;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float3 vertex_output_0;
			static float vertex_output_1;
			static float3 vertex_input_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float3 vertex_output_4;
			static float4 vertex_output_5;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float vertex_output_1 : TEXCOORD3; // vs_TEXCOORD3
				float3 vertex_output_2 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float3 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD4; // vs_TEXCOORD4
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float vertex_unnamed_138;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_output_0 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_9 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_9;
				gl_Position = vertex_unnamed_9;
				vertex_unnamed_9.x = vertex_unnamed_9.z * unity_FogParams.x;
				vertex_unnamed_9.x *= (-vertex_unnamed_9.x);
				vertex_output_1 = exp2(vertex_unnamed_9.x);
				vertex_unnamed_9.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_9.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_9.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_138 = dot(vertex_unnamed_9.xyz, vertex_unnamed_9.xyz);
				vertex_unnamed_138 = rsqrt(vertex_unnamed_138);
				vertex_output_2 = vertex_unnamed_138.xxx * vertex_unnamed_9.xyz;
				vertex_output_3 = vertex_input_2;
				vertex_output_4 = 0.0f.xxx;
				vertex_output_5 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;
			float4 unity_FogColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float3 fragment_input_2;
			static float fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float3 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
				float fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_73;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9 * fragment_input_2) + fragment_unnamed_9;
				fragment_unnamed_9 += (-unity_FogColor.xyz);
				fragment_unnamed_73 = fragment_input_3;
				fragment_unnamed_73 = clamp(fragment_unnamed_73, 0.0f, 1.0f);
				float3 fragment_unnamed_88 = (fragment_unnamed_73.xxx * fragment_unnamed_9) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_88.x;
				fragment_output_0.y = fragment_unnamed_88.y;
				fragment_output_0.z = fragment_unnamed_88.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(FOG_EXP2) && !defined(LIGHTPROBE_SH) && !defined(SHADOWS_SCREEN) && !defined(VERTEXLIGHT_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP)


			#if defined(DIRECTIONAL) && defined(FOG_EXP2) && defined(LIGHTPROBE_SH) && !defined(SHADOWS_SCREEN) && !defined(VERTEXLIGHT_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_FogParams;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4 unity_SHBr;
			float4 unity_SHBg;
			float4 unity_SHBb;
			float4 unity_SHC;
			float4 unity_SHAr;
			float4 unity_SHAg;
			float4 unity_SHAb;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float3 vertex_output_0;
			static float vertex_output_1;
			static float3 vertex_input_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float3 vertex_output_4;
			static float4 vertex_output_5;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float vertex_output_1 : TEXCOORD3; // vs_TEXCOORD3
				float3 vertex_output_2 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float3 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD4; // vs_TEXCOORD4
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float vertex_unnamed_138;
			static float4 vertex_unnamed_179;
			static float3 vertex_unnamed_186;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_output_0 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_9 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_9;
				gl_Position = vertex_unnamed_9;
				vertex_unnamed_9.x = vertex_unnamed_9.z * unity_FogParams.x;
				vertex_unnamed_9.x *= (-vertex_unnamed_9.x);
				vertex_output_1 = exp2(vertex_unnamed_9.x);
				vertex_unnamed_9.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_9.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_9.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_138 = dot(vertex_unnamed_9.xyz, vertex_unnamed_9.xyz);
				vertex_unnamed_138 = rsqrt(vertex_unnamed_138);
				float4 vertex_unnamed_148 = vertex_unnamed_9;
				float3 vertex_unnamed_150 = vertex_unnamed_138.xxx * vertex_unnamed_148.xyz;
				vertex_unnamed_9.x = vertex_unnamed_150.x;
				vertex_unnamed_9.y = vertex_unnamed_150.y;
				vertex_unnamed_9.z = vertex_unnamed_150.z;
				vertex_output_2 = vertex_unnamed_9.xyz;
				vertex_output_3 = vertex_input_2;
				vertex_unnamed_41.x = vertex_unnamed_9.y * vertex_unnamed_9.y;
				vertex_unnamed_41.x = (vertex_unnamed_9.x * vertex_unnamed_9.x) + (-vertex_unnamed_41.x);
				vertex_unnamed_179 = vertex_unnamed_9.yzzx * vertex_unnamed_9.xyzz;
				vertex_unnamed_186.x = dot(unity_SHBr, vertex_unnamed_179);
				vertex_unnamed_186.y = dot(unity_SHBg, vertex_unnamed_179);
				vertex_unnamed_186.z = dot(unity_SHBb, vertex_unnamed_179);
				float4 vertex_unnamed_205 = vertex_unnamed_41;
				float3 vertex_unnamed_209 = (unity_SHC.xyz * vertex_unnamed_205.xxx) + vertex_unnamed_186;
				vertex_unnamed_41.x = vertex_unnamed_209.x;
				vertex_unnamed_41.y = vertex_unnamed_209.y;
				vertex_unnamed_41.z = vertex_unnamed_209.z;
				vertex_unnamed_9.w = 1.0f;
				vertex_unnamed_179.x = dot(unity_SHAr, vertex_unnamed_9);
				vertex_unnamed_179.y = dot(unity_SHAg, vertex_unnamed_9);
				vertex_unnamed_179.z = dot(unity_SHAb, vertex_unnamed_9);
				vertex_output_4 = vertex_unnamed_41.xyz + vertex_unnamed_179.xyz;
				vertex_output_5 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;
			float4 unity_FogColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float3 fragment_input_2;
			static float fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float3 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
				float fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_73;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9 * fragment_input_2) + fragment_unnamed_9;
				fragment_unnamed_9 += (-unity_FogColor.xyz);
				fragment_unnamed_73 = fragment_input_3;
				fragment_unnamed_73 = clamp(fragment_unnamed_73, 0.0f, 1.0f);
				float3 fragment_unnamed_88 = (fragment_unnamed_73.xxx * fragment_unnamed_9) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_88.x;
				fragment_output_0.y = fragment_unnamed_88.y;
				fragment_output_0.z = fragment_unnamed_88.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(FOG_EXP2) && defined(LIGHTPROBE_SH) && !defined(SHADOWS_SCREEN) && !defined(VERTEXLIGHT_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP)


			#if defined(DIRECTIONAL) && defined(FOG_EXP2) && defined(SHADOWS_SCREEN) && !defined(LIGHTPROBE_SH) && !defined(VERTEXLIGHT_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4 _ProjectionParams;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float3 vertex_output_0;
			static float3 vertex_input_1;
			static float3 vertex_output_1;
			static float vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float3 vertex_output_4;
			static float4 vertex_output_5;
			static float4 vertex_output_6;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float3 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float vertex_output_2 : TEXCOORD3; // vs_TEXCOORD3
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float3 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD4; // vs_TEXCOORD4
				float4 vertex_output_6 : TEXCOORD5; // vs_TEXCOORD5
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float vertex_unnamed_118;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_output_0 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_9 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_9;
				gl_Position = vertex_unnamed_9;
				vertex_unnamed_41.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_118 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_118 = rsqrt(vertex_unnamed_118);
				vertex_output_1 = vertex_unnamed_118.xxx * vertex_unnamed_41.xyz;
				vertex_output_2 = vertex_unnamed_9.z;
				vertex_output_3 = vertex_input_2;
				vertex_output_4 = 0.0f.xxx;
				vertex_unnamed_9.y *= _ProjectionParams.x;
				float3 vertex_unnamed_154 = vertex_unnamed_9.xwy * 0.5f.xxx;
				vertex_unnamed_41.x = vertex_unnamed_154.x;
				vertex_unnamed_41.z = vertex_unnamed_154.y;
				vertex_unnamed_41.w = vertex_unnamed_154.z;
				vertex_output_5.z = vertex_unnamed_9.zw.x;
				vertex_output_5.w = vertex_unnamed_9.zw.y;
				float2 vertex_unnamed_174 = vertex_unnamed_41.zz + vertex_unnamed_41.xw;
				vertex_output_5.x = vertex_unnamed_174.x;
				vertex_output_5.y = vertex_unnamed_174.y;
				vertex_output_6 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				stage_output.vertex_output_6 = vertex_output_6;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;
			float4 unity_FogColor;
			float4 unity_FogParams;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float3 fragment_input_2;
			static float fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float3 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
				float fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_73;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9 * fragment_input_2) + fragment_unnamed_9;
				fragment_unnamed_9 += (-unity_FogColor.xyz);
				fragment_unnamed_73 = fragment_input_3 * unity_FogParams.x;
				fragment_unnamed_73 *= (-fragment_unnamed_73);
				fragment_unnamed_73 = exp2(fragment_unnamed_73);
				float3 fragment_unnamed_94 = (fragment_unnamed_73.xxx * fragment_unnamed_9) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_94.x;
				fragment_output_0.y = fragment_unnamed_94.y;
				fragment_output_0.z = fragment_unnamed_94.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(FOG_EXP2) && defined(SHADOWS_SCREEN) && !defined(LIGHTPROBE_SH) && !defined(VERTEXLIGHT_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP)


			#if defined(DIRECTIONAL) && defined(FOG_EXP2) && defined(LIGHTPROBE_SH) && defined(SHADOWS_SCREEN) && !defined(VERTEXLIGHT_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4 unity_SHBr;
			float4 unity_SHBg;
			float4 unity_SHBb;
			float4 unity_SHC;
			float4 unity_SHAr;
			float4 unity_SHAg;
			float4 unity_SHAb;
			float4 _ProjectionParams;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float3 vertex_output_0;
			static float vertex_output_1;
			static float3 vertex_input_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float3 vertex_output_4;
			static float4 vertex_output_5;
			static float4 vertex_output_6;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float vertex_output_1 : TEXCOORD3; // vs_TEXCOORD3
				float3 vertex_output_2 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float3 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD4; // vs_TEXCOORD4
				float4 vertex_output_6 : TEXCOORD5; // vs_TEXCOORD5
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float vertex_unnamed_122;
			static float3 vertex_unnamed_148;
			static float4 vertex_unnamed_165;
			static float3 vertex_unnamed_171;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_output_0 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_9 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_9;
				gl_Position = vertex_unnamed_9;
				vertex_output_1 = vertex_unnamed_9.z;
				vertex_unnamed_41.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_122 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_122 = rsqrt(vertex_unnamed_122);
				float4 vertex_unnamed_132 = vertex_unnamed_41;
				float3 vertex_unnamed_134 = vertex_unnamed_122.xxx * vertex_unnamed_132.xyz;
				vertex_unnamed_41.x = vertex_unnamed_134.x;
				vertex_unnamed_41.y = vertex_unnamed_134.y;
				vertex_unnamed_41.z = vertex_unnamed_134.z;
				vertex_output_2 = vertex_unnamed_41.xyz;
				vertex_output_3 = vertex_input_2;
				vertex_unnamed_148.x = vertex_unnamed_41.y * vertex_unnamed_41.y;
				vertex_unnamed_148.x = (vertex_unnamed_41.x * vertex_unnamed_41.x) + (-vertex_unnamed_148.x);
				vertex_unnamed_165 = vertex_unnamed_41.yzzx * vertex_unnamed_41.xyzz;
				vertex_unnamed_171.x = dot(unity_SHBr, vertex_unnamed_165);
				vertex_unnamed_171.y = dot(unity_SHBg, vertex_unnamed_165);
				vertex_unnamed_171.z = dot(unity_SHBb, vertex_unnamed_165);
				vertex_unnamed_148 = (unity_SHC.xyz * vertex_unnamed_148.xxx) + vertex_unnamed_171;
				vertex_unnamed_41.w = 1.0f;
				vertex_unnamed_165.x = dot(unity_SHAr, vertex_unnamed_41);
				vertex_unnamed_165.y = dot(unity_SHAg, vertex_unnamed_41);
				vertex_unnamed_165.z = dot(unity_SHAb, vertex_unnamed_41);
				vertex_output_4 = vertex_unnamed_148 + vertex_unnamed_165.xyz;
				vertex_unnamed_9.y *= _ProjectionParams.x;
				float3 vertex_unnamed_230 = vertex_unnamed_9.xwy * 0.5f.xxx;
				vertex_unnamed_41.x = vertex_unnamed_230.x;
				vertex_unnamed_41.z = vertex_unnamed_230.y;
				vertex_unnamed_41.w = vertex_unnamed_230.z;
				vertex_output_5.z = vertex_unnamed_9.zw.x;
				vertex_output_5.w = vertex_unnamed_9.zw.y;
				float2 vertex_unnamed_249 = vertex_unnamed_41.zz + vertex_unnamed_41.xw;
				vertex_output_5.x = vertex_unnamed_249.x;
				vertex_output_5.y = vertex_unnamed_249.y;
				vertex_output_6 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				stage_output.vertex_output_6 = vertex_output_6;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;
			float4 unity_FogColor;
			float4 unity_FogParams;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float3 fragment_input_2;
			static float fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float3 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
				float fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_73;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9 * fragment_input_2) + fragment_unnamed_9;
				fragment_unnamed_9 += (-unity_FogColor.xyz);
				fragment_unnamed_73 = fragment_input_3 * unity_FogParams.x;
				fragment_unnamed_73 *= (-fragment_unnamed_73);
				fragment_unnamed_73 = exp2(fragment_unnamed_73);
				float3 fragment_unnamed_94 = (fragment_unnamed_73.xxx * fragment_unnamed_9) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_94.x;
				fragment_output_0.y = fragment_unnamed_94.y;
				fragment_output_0.z = fragment_unnamed_94.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(FOG_EXP2) && defined(LIGHTPROBE_SH) && defined(SHADOWS_SCREEN) && !defined(VERTEXLIGHT_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP)


			#if defined(DIRECTIONAL) && defined(FOG_EXP2) && defined(VERTEXLIGHT_ON) && !defined(LIGHTPROBE_SH) && !defined(SHADOWS_SCREEN) && !defined(FOG_LINEAR) && !defined(FOG_EXP)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_FogParams;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4 unity_4LightPosY0;
			float4 unity_4LightPosX0;
			float4 unity_4LightPosZ0;
			float4 unity_4LightAtten0;
			float4 unity_LightColor[8];

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float vertex_output_0;
			static float3 vertex_input_1;
			static float3 vertex_output_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float3 vertex_output_4;
			static float4 vertex_output_5;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float vertex_output_0 : TEXCOORD3; // vs_TEXCOORD3
				float3 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float3 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD4; // vs_TEXCOORD4
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float4 vertex_unnamed_67;
			static float vertex_unnamed_102;
			static float4 vertex_unnamed_173;
			static float4 vertex_unnamed_181;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				float4 vertex_unnamed_54 = vertex_unnamed_9;
				float3 vertex_unnamed_56 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_54.xyz;
				vertex_unnamed_9.x = vertex_unnamed_56.x;
				vertex_unnamed_9.y = vertex_unnamed_56.y;
				vertex_unnamed_9.z = vertex_unnamed_56.z;
				vertex_unnamed_67 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_67 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_67;
				vertex_unnamed_67 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_67;
				vertex_unnamed_41 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_67;
				gl_Position = vertex_unnamed_41;
				vertex_unnamed_102 = vertex_unnamed_41.z * unity_FogParams.x;
				vertex_unnamed_102 *= (-vertex_unnamed_102);
				vertex_output_0 = exp2(vertex_unnamed_102);
				vertex_unnamed_41.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_102 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_102 = rsqrt(vertex_unnamed_102);
				float4 vertex_unnamed_148 = vertex_unnamed_41;
				float3 vertex_unnamed_150 = vertex_unnamed_102.xxx * vertex_unnamed_148.xyz;
				vertex_unnamed_41.x = vertex_unnamed_150.x;
				vertex_unnamed_41.y = vertex_unnamed_150.y;
				vertex_unnamed_41.z = vertex_unnamed_150.z;
				vertex_output_1 = vertex_unnamed_41.xyz;
				vertex_output_2 = vertex_unnamed_9.xyz;
				vertex_output_3 = vertex_input_2;
				vertex_unnamed_67 = (-vertex_unnamed_9.yyyy) + unity_4LightPosY0;
				vertex_unnamed_173 = vertex_unnamed_41.yyyy * vertex_unnamed_67;
				vertex_unnamed_67 *= vertex_unnamed_67;
				vertex_unnamed_181 = (-vertex_unnamed_9.xxxx) + unity_4LightPosX0;
				vertex_unnamed_9 = (-vertex_unnamed_9.zzzz) + unity_4LightPosZ0;
				vertex_unnamed_173 = (vertex_unnamed_181 * vertex_unnamed_41.xxxx) + vertex_unnamed_173;
				vertex_unnamed_41 = (vertex_unnamed_9 * vertex_unnamed_41.zzzz) + vertex_unnamed_173;
				vertex_unnamed_67 = (vertex_unnamed_181 * vertex_unnamed_181) + vertex_unnamed_67;
				vertex_unnamed_9 = (vertex_unnamed_9 * vertex_unnamed_9) + vertex_unnamed_67;
				vertex_unnamed_9 = max(vertex_unnamed_9, 9.9999999747524270787835121154785e-07f.xxxx);
				vertex_unnamed_67 = rsqrt(vertex_unnamed_9);
				vertex_unnamed_9 = (vertex_unnamed_9 * unity_4LightAtten0) + 1.0f.xxxx;
				vertex_unnamed_9 = 1.0f.xxxx / vertex_unnamed_9;
				vertex_unnamed_41 *= vertex_unnamed_67;
				vertex_unnamed_41 = max(vertex_unnamed_41, 0.0f.xxxx);
				vertex_unnamed_9 *= vertex_unnamed_41;
				float3 vertex_unnamed_250 = vertex_unnamed_9.yyy * unity_LightColor[1].xyz;
				vertex_unnamed_41.x = vertex_unnamed_250.x;
				vertex_unnamed_41.y = vertex_unnamed_250.y;
				vertex_unnamed_41.z = vertex_unnamed_250.z;
				float4 vertex_unnamed_263 = vertex_unnamed_41;
				float3 vertex_unnamed_265 = (unity_LightColor[0].xyz * vertex_unnamed_9.xxx) + vertex_unnamed_263.xyz;
				vertex_unnamed_41.x = vertex_unnamed_265.x;
				vertex_unnamed_41.y = vertex_unnamed_265.y;
				vertex_unnamed_41.z = vertex_unnamed_265.z;
				float4 vertex_unnamed_275 = vertex_unnamed_9;
				float3 vertex_unnamed_280 = (unity_LightColor[2].xyz * vertex_unnamed_275.zzz) + vertex_unnamed_41.xyz;
				vertex_unnamed_9.x = vertex_unnamed_280.x;
				vertex_unnamed_9.y = vertex_unnamed_280.y;
				vertex_unnamed_9.z = vertex_unnamed_280.z;
				vertex_output_4 = (unity_LightColor[3].xyz * vertex_unnamed_9.www) + vertex_unnamed_9.xyz;
				vertex_output_5 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;
			float4 unity_FogColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float3 fragment_input_2;
			static float fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float3 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
				float fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_73;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9 * fragment_input_2) + fragment_unnamed_9;
				fragment_unnamed_9 += (-unity_FogColor.xyz);
				fragment_unnamed_73 = fragment_input_3;
				fragment_unnamed_73 = clamp(fragment_unnamed_73, 0.0f, 1.0f);
				float3 fragment_unnamed_88 = (fragment_unnamed_73.xxx * fragment_unnamed_9) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_88.x;
				fragment_output_0.y = fragment_unnamed_88.y;
				fragment_output_0.z = fragment_unnamed_88.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(FOG_EXP2) && defined(VERTEXLIGHT_ON) && !defined(LIGHTPROBE_SH) && !defined(SHADOWS_SCREEN) && !defined(FOG_LINEAR) && !defined(FOG_EXP)


			#if defined(DIRECTIONAL) && defined(FOG_EXP2) && defined(LIGHTPROBE_SH) && defined(VERTEXLIGHT_ON) && !defined(SHADOWS_SCREEN) && !defined(FOG_LINEAR) && !defined(FOG_EXP)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_FogParams;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4 unity_SHBr;
			float4 unity_SHBg;
			float4 unity_SHBb;
			float4 unity_SHC;
			float4 unity_SHAr;
			float4 unity_SHAg;
			float4 unity_SHAb;
			float4 unity_4LightPosY0;
			float4 unity_4LightPosX0;
			float4 unity_4LightPosZ0;
			float4 unity_4LightAtten0;
			float4 unity_LightColor[8];

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float vertex_output_0;
			static float3 vertex_input_1;
			static float3 vertex_output_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float3 vertex_output_4;
			static float4 vertex_output_5;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float vertex_output_0 : TEXCOORD3; // vs_TEXCOORD3
				float3 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float3 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD4; // vs_TEXCOORD4
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float4 vertex_unnamed_67;
			static float vertex_unnamed_102;
			static float4 vertex_unnamed_185;
			static float4 vertex_unnamed_251;
			static float4 vertex_unnamed_259;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				float4 vertex_unnamed_54 = vertex_unnamed_9;
				float3 vertex_unnamed_56 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_54.xyz;
				vertex_unnamed_9.x = vertex_unnamed_56.x;
				vertex_unnamed_9.y = vertex_unnamed_56.y;
				vertex_unnamed_9.z = vertex_unnamed_56.z;
				vertex_unnamed_67 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_67 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_67;
				vertex_unnamed_67 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_67;
				vertex_unnamed_41 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_67;
				gl_Position = vertex_unnamed_41;
				vertex_unnamed_102 = vertex_unnamed_41.z * unity_FogParams.x;
				vertex_unnamed_102 *= (-vertex_unnamed_102);
				vertex_output_0 = exp2(vertex_unnamed_102);
				vertex_unnamed_41.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_102 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_102 = rsqrt(vertex_unnamed_102);
				float4 vertex_unnamed_148 = vertex_unnamed_41;
				float3 vertex_unnamed_150 = vertex_unnamed_102.xxx * vertex_unnamed_148.xyz;
				vertex_unnamed_41.x = vertex_unnamed_150.x;
				vertex_unnamed_41.y = vertex_unnamed_150.y;
				vertex_unnamed_41.z = vertex_unnamed_150.z;
				vertex_output_1 = vertex_unnamed_41.xyz;
				vertex_output_2 = vertex_unnamed_9.xyz;
				vertex_output_3 = vertex_input_2;
				vertex_unnamed_102 = vertex_unnamed_41.y * vertex_unnamed_41.y;
				vertex_unnamed_102 = (vertex_unnamed_41.x * vertex_unnamed_41.x) + (-vertex_unnamed_102);
				vertex_unnamed_67 = vertex_unnamed_41.yzzx * vertex_unnamed_41.xyzz;
				vertex_unnamed_185.x = dot(unity_SHBr, vertex_unnamed_67);
				vertex_unnamed_185.y = dot(unity_SHBg, vertex_unnamed_67);
				vertex_unnamed_185.z = dot(unity_SHBb, vertex_unnamed_67);
				float3 vertex_unnamed_209 = (unity_SHC.xyz * vertex_unnamed_102.xxx) + vertex_unnamed_185.xyz;
				vertex_unnamed_67.x = vertex_unnamed_209.x;
				vertex_unnamed_67.y = vertex_unnamed_209.y;
				vertex_unnamed_67.z = vertex_unnamed_209.z;
				vertex_unnamed_41.w = 1.0f;
				vertex_unnamed_185.x = dot(unity_SHAr, vertex_unnamed_41);
				vertex_unnamed_185.y = dot(unity_SHAg, vertex_unnamed_41);
				vertex_unnamed_185.z = dot(unity_SHAb, vertex_unnamed_41);
				float4 vertex_unnamed_234 = vertex_unnamed_67;
				float3 vertex_unnamed_238 = vertex_unnamed_234.xyz + vertex_unnamed_185.xyz;
				vertex_unnamed_67.x = vertex_unnamed_238.x;
				vertex_unnamed_67.y = vertex_unnamed_238.y;
				vertex_unnamed_67.z = vertex_unnamed_238.z;
				vertex_unnamed_185 = (-vertex_unnamed_9.yyyy) + unity_4LightPosY0;
				vertex_unnamed_251 = vertex_unnamed_41.yyyy * vertex_unnamed_185;
				vertex_unnamed_185 *= vertex_unnamed_185;
				vertex_unnamed_259 = (-vertex_unnamed_9.xxxx) + unity_4LightPosX0;
				vertex_unnamed_9 = (-vertex_unnamed_9.zzzz) + unity_4LightPosZ0;
				vertex_unnamed_251 = (vertex_unnamed_259 * vertex_unnamed_41.xxxx) + vertex_unnamed_251;
				vertex_unnamed_41 = (vertex_unnamed_9 * vertex_unnamed_41.zzzz) + vertex_unnamed_251;
				vertex_unnamed_185 = (vertex_unnamed_259 * vertex_unnamed_259) + vertex_unnamed_185;
				vertex_unnamed_9 = (vertex_unnamed_9 * vertex_unnamed_9) + vertex_unnamed_185;
				vertex_unnamed_9 = max(vertex_unnamed_9, 9.9999999747524270787835121154785e-07f.xxxx);
				vertex_unnamed_185 = rsqrt(vertex_unnamed_9);
				vertex_unnamed_9 = (vertex_unnamed_9 * unity_4LightAtten0) + 1.0f.xxxx;
				vertex_unnamed_9 = 1.0f.xxxx / vertex_unnamed_9;
				vertex_unnamed_41 *= vertex_unnamed_185;
				vertex_unnamed_41 = max(vertex_unnamed_41, 0.0f.xxxx);
				vertex_unnamed_9 *= vertex_unnamed_41;
				float3 vertex_unnamed_327 = vertex_unnamed_9.yyy * unity_LightColor[1].xyz;
				vertex_unnamed_41.x = vertex_unnamed_327.x;
				vertex_unnamed_41.y = vertex_unnamed_327.y;
				vertex_unnamed_41.z = vertex_unnamed_327.z;
				float4 vertex_unnamed_340 = vertex_unnamed_41;
				float3 vertex_unnamed_342 = (unity_LightColor[0].xyz * vertex_unnamed_9.xxx) + vertex_unnamed_340.xyz;
				vertex_unnamed_41.x = vertex_unnamed_342.x;
				vertex_unnamed_41.y = vertex_unnamed_342.y;
				vertex_unnamed_41.z = vertex_unnamed_342.z;
				float4 vertex_unnamed_352 = vertex_unnamed_9;
				float3 vertex_unnamed_357 = (unity_LightColor[2].xyz * vertex_unnamed_352.zzz) + vertex_unnamed_41.xyz;
				vertex_unnamed_9.x = vertex_unnamed_357.x;
				vertex_unnamed_9.y = vertex_unnamed_357.y;
				vertex_unnamed_9.z = vertex_unnamed_357.z;
				float4 vertex_unnamed_367 = vertex_unnamed_9;
				float4 vertex_unnamed_370 = vertex_unnamed_9;
				float3 vertex_unnamed_372 = (unity_LightColor[3].xyz * vertex_unnamed_367.www) + vertex_unnamed_370.xyz;
				vertex_unnamed_9.x = vertex_unnamed_372.x;
				vertex_unnamed_9.y = vertex_unnamed_372.y;
				vertex_unnamed_9.z = vertex_unnamed_372.z;
				vertex_output_4 = vertex_unnamed_9.xyz + vertex_unnamed_67.xyz;
				vertex_output_5 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;
			float4 unity_FogColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float3 fragment_input_2;
			static float fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float3 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
				float fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_73;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9 * fragment_input_2) + fragment_unnamed_9;
				fragment_unnamed_9 += (-unity_FogColor.xyz);
				fragment_unnamed_73 = fragment_input_3;
				fragment_unnamed_73 = clamp(fragment_unnamed_73, 0.0f, 1.0f);
				float3 fragment_unnamed_88 = (fragment_unnamed_73.xxx * fragment_unnamed_9) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_88.x;
				fragment_output_0.y = fragment_unnamed_88.y;
				fragment_output_0.z = fragment_unnamed_88.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(FOG_EXP2) && defined(LIGHTPROBE_SH) && defined(VERTEXLIGHT_ON) && !defined(SHADOWS_SCREEN) && !defined(FOG_LINEAR) && !defined(FOG_EXP)


			#if defined(DIRECTIONAL) && defined(FOG_EXP2) && defined(SHADOWS_SCREEN) && defined(VERTEXLIGHT_ON) && !defined(LIGHTPROBE_SH) && !defined(FOG_LINEAR) && !defined(FOG_EXP)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4 unity_4LightPosY0;
			float4 unity_4LightPosX0;
			float4 unity_4LightPosZ0;
			float4 unity_4LightAtten0;
			float4 unity_LightColor[8];
			float4 _ProjectionParams;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float vertex_output_0;
			static float3 vertex_input_1;
			static float3 vertex_output_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float3 vertex_output_4;
			static float4 vertex_output_5;
			static float4 vertex_output_6;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float vertex_output_0 : TEXCOORD3; // vs_TEXCOORD3
				float3 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float3 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD4; // vs_TEXCOORD4
				float4 vertex_output_6 : TEXCOORD5; // vs_TEXCOORD5
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float4 vertex_unnamed_67;
			static float vertex_unnamed_127;
			static float4 vertex_unnamed_156;
			static float4 vertex_unnamed_163;
			static float4 vertex_unnamed_171;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				float4 vertex_unnamed_54 = vertex_unnamed_9;
				float3 vertex_unnamed_56 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_54.xyz;
				vertex_unnamed_9.x = vertex_unnamed_56.x;
				vertex_unnamed_9.y = vertex_unnamed_56.y;
				vertex_unnamed_9.z = vertex_unnamed_56.z;
				vertex_unnamed_67 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_67 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_67;
				vertex_unnamed_67 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_67;
				vertex_unnamed_41 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_67;
				gl_Position = vertex_unnamed_41;
				vertex_output_0 = vertex_unnamed_41.z;
				vertex_unnamed_67.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_67.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_67.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_127 = dot(vertex_unnamed_67.xyz, vertex_unnamed_67.xyz);
				vertex_unnamed_127 = rsqrt(vertex_unnamed_127);
				float4 vertex_unnamed_137 = vertex_unnamed_67;
				float3 vertex_unnamed_139 = vertex_unnamed_127.xxx * vertex_unnamed_137.xyz;
				vertex_unnamed_67.x = vertex_unnamed_139.x;
				vertex_unnamed_67.y = vertex_unnamed_139.y;
				vertex_unnamed_67.z = vertex_unnamed_139.z;
				vertex_output_1 = vertex_unnamed_67.xyz;
				vertex_output_2 = vertex_unnamed_9.xyz;
				vertex_output_3 = vertex_input_2;
				vertex_unnamed_156 = (-vertex_unnamed_9.yyyy) + unity_4LightPosY0;
				vertex_unnamed_163 = vertex_unnamed_67.yyyy * vertex_unnamed_156;
				vertex_unnamed_156 *= vertex_unnamed_156;
				vertex_unnamed_171 = (-vertex_unnamed_9.xxxx) + unity_4LightPosX0;
				vertex_unnamed_9 = (-vertex_unnamed_9.zzzz) + unity_4LightPosZ0;
				vertex_unnamed_163 = (vertex_unnamed_171 * vertex_unnamed_67.xxxx) + vertex_unnamed_163;
				vertex_unnamed_67 = (vertex_unnamed_9 * vertex_unnamed_67.zzzz) + vertex_unnamed_163;
				vertex_unnamed_156 = (vertex_unnamed_171 * vertex_unnamed_171) + vertex_unnamed_156;
				vertex_unnamed_9 = (vertex_unnamed_9 * vertex_unnamed_9) + vertex_unnamed_156;
				vertex_unnamed_9 = max(vertex_unnamed_9, 9.9999999747524270787835121154785e-07f.xxxx);
				vertex_unnamed_156 = rsqrt(vertex_unnamed_9);
				vertex_unnamed_9 = (vertex_unnamed_9 * unity_4LightAtten0) + 1.0f.xxxx;
				vertex_unnamed_9 = 1.0f.xxxx / vertex_unnamed_9;
				vertex_unnamed_67 *= vertex_unnamed_156;
				vertex_unnamed_67 = max(vertex_unnamed_67, 0.0f.xxxx);
				vertex_unnamed_9 *= vertex_unnamed_67;
				float3 vertex_unnamed_240 = vertex_unnamed_9.yyy * unity_LightColor[1].xyz;
				vertex_unnamed_67.x = vertex_unnamed_240.x;
				vertex_unnamed_67.y = vertex_unnamed_240.y;
				vertex_unnamed_67.z = vertex_unnamed_240.z;
				float4 vertex_unnamed_253 = vertex_unnamed_67;
				float3 vertex_unnamed_255 = (unity_LightColor[0].xyz * vertex_unnamed_9.xxx) + vertex_unnamed_253.xyz;
				vertex_unnamed_67.x = vertex_unnamed_255.x;
				vertex_unnamed_67.y = vertex_unnamed_255.y;
				vertex_unnamed_67.z = vertex_unnamed_255.z;
				float4 vertex_unnamed_265 = vertex_unnamed_9;
				float3 vertex_unnamed_270 = (unity_LightColor[2].xyz * vertex_unnamed_265.zzz) + vertex_unnamed_67.xyz;
				vertex_unnamed_9.x = vertex_unnamed_270.x;
				vertex_unnamed_9.y = vertex_unnamed_270.y;
				vertex_unnamed_9.z = vertex_unnamed_270.z;
				vertex_output_4 = (unity_LightColor[3].xyz * vertex_unnamed_9.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9.x = vertex_unnamed_41.y * _ProjectionParams.x;
				vertex_unnamed_9.w = vertex_unnamed_9.x * 0.5f;
				float2 vertex_unnamed_305 = vertex_unnamed_41.xw * 0.5f.xx;
				vertex_unnamed_9.x = vertex_unnamed_305.x;
				vertex_unnamed_9.z = vertex_unnamed_305.y;
				vertex_output_5.z = vertex_unnamed_41.zw.x;
				vertex_output_5.w = vertex_unnamed_41.zw.y;
				float2 vertex_unnamed_321 = vertex_unnamed_9.zz + vertex_unnamed_9.xw;
				vertex_output_5.x = vertex_unnamed_321.x;
				vertex_output_5.y = vertex_unnamed_321.y;
				vertex_output_6 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				stage_output.vertex_output_6 = vertex_output_6;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;
			float4 unity_FogColor;
			float4 unity_FogParams;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float3 fragment_input_2;
			static float fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float3 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
				float fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_73;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9 * fragment_input_2) + fragment_unnamed_9;
				fragment_unnamed_9 += (-unity_FogColor.xyz);
				fragment_unnamed_73 = fragment_input_3 * unity_FogParams.x;
				fragment_unnamed_73 *= (-fragment_unnamed_73);
				fragment_unnamed_73 = exp2(fragment_unnamed_73);
				float3 fragment_unnamed_94 = (fragment_unnamed_73.xxx * fragment_unnamed_9) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_94.x;
				fragment_output_0.y = fragment_unnamed_94.y;
				fragment_output_0.z = fragment_unnamed_94.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(FOG_EXP2) && defined(SHADOWS_SCREEN) && defined(VERTEXLIGHT_ON) && !defined(LIGHTPROBE_SH) && !defined(FOG_LINEAR) && !defined(FOG_EXP)


			#if defined(DIRECTIONAL) && defined(FOG_EXP2) && defined(LIGHTPROBE_SH) && defined(SHADOWS_SCREEN) && defined(VERTEXLIGHT_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4 unity_SHBr;
			float4 unity_SHBg;
			float4 unity_SHBb;
			float4 unity_SHC;
			float4 unity_SHAr;
			float4 unity_SHAg;
			float4 unity_SHAb;
			float4 unity_4LightPosY0;
			float4 unity_4LightPosX0;
			float4 unity_4LightPosZ0;
			float4 unity_4LightAtten0;
			float4 unity_LightColor[8];
			float4 _ProjectionParams;

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float vertex_output_0;
			static float3 vertex_input_1;
			static float3 vertex_output_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float3 vertex_output_4;
			static float4 vertex_output_5;
			static float4 vertex_output_6;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float vertex_output_0 : TEXCOORD3; // vs_TEXCOORD3
				float3 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float3 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD4; // vs_TEXCOORD4
				float4 vertex_output_6 : TEXCOORD5; // vs_TEXCOORD5
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float4 vertex_unnamed_67;
			static float vertex_unnamed_127;
			static float4 vertex_unnamed_169;
			static float4 vertex_unnamed_175;
			static float4 vertex_unnamed_241;
			static float4 vertex_unnamed_249;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				float4 vertex_unnamed_54 = vertex_unnamed_9;
				float3 vertex_unnamed_56 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_54.xyz;
				vertex_unnamed_9.x = vertex_unnamed_56.x;
				vertex_unnamed_9.y = vertex_unnamed_56.y;
				vertex_unnamed_9.z = vertex_unnamed_56.z;
				vertex_unnamed_67 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_67 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_67;
				vertex_unnamed_67 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_67;
				vertex_unnamed_41 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_67;
				gl_Position = vertex_unnamed_41;
				vertex_output_0 = vertex_unnamed_41.z;
				vertex_unnamed_67.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_67.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_67.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_127 = dot(vertex_unnamed_67.xyz, vertex_unnamed_67.xyz);
				vertex_unnamed_127 = rsqrt(vertex_unnamed_127);
				float4 vertex_unnamed_137 = vertex_unnamed_67;
				float3 vertex_unnamed_139 = vertex_unnamed_127.xxx * vertex_unnamed_137.xyz;
				vertex_unnamed_67.x = vertex_unnamed_139.x;
				vertex_unnamed_67.y = vertex_unnamed_139.y;
				vertex_unnamed_67.z = vertex_unnamed_139.z;
				vertex_output_1 = vertex_unnamed_67.xyz;
				vertex_output_2 = vertex_unnamed_9.xyz;
				vertex_output_3 = vertex_input_2;
				vertex_unnamed_127 = vertex_unnamed_67.y * vertex_unnamed_67.y;
				vertex_unnamed_127 = (vertex_unnamed_67.x * vertex_unnamed_67.x) + (-vertex_unnamed_127);
				vertex_unnamed_169 = vertex_unnamed_67.yzzx * vertex_unnamed_67.xyzz;
				vertex_unnamed_175.x = dot(unity_SHBr, vertex_unnamed_169);
				vertex_unnamed_175.y = dot(unity_SHBg, vertex_unnamed_169);
				vertex_unnamed_175.z = dot(unity_SHBb, vertex_unnamed_169);
				float3 vertex_unnamed_199 = (unity_SHC.xyz * vertex_unnamed_127.xxx) + vertex_unnamed_175.xyz;
				vertex_unnamed_169.x = vertex_unnamed_199.x;
				vertex_unnamed_169.y = vertex_unnamed_199.y;
				vertex_unnamed_169.z = vertex_unnamed_199.z;
				vertex_unnamed_67.w = 1.0f;
				vertex_unnamed_175.x = dot(unity_SHAr, vertex_unnamed_67);
				vertex_unnamed_175.y = dot(unity_SHAg, vertex_unnamed_67);
				vertex_unnamed_175.z = dot(unity_SHAb, vertex_unnamed_67);
				float4 vertex_unnamed_224 = vertex_unnamed_169;
				float3 vertex_unnamed_228 = vertex_unnamed_224.xyz + vertex_unnamed_175.xyz;
				vertex_unnamed_169.x = vertex_unnamed_228.x;
				vertex_unnamed_169.y = vertex_unnamed_228.y;
				vertex_unnamed_169.z = vertex_unnamed_228.z;
				vertex_unnamed_175 = (-vertex_unnamed_9.yyyy) + unity_4LightPosY0;
				vertex_unnamed_241 = vertex_unnamed_67.yyyy * vertex_unnamed_175;
				vertex_unnamed_175 *= vertex_unnamed_175;
				vertex_unnamed_249 = (-vertex_unnamed_9.xxxx) + unity_4LightPosX0;
				vertex_unnamed_9 = (-vertex_unnamed_9.zzzz) + unity_4LightPosZ0;
				vertex_unnamed_241 = (vertex_unnamed_249 * vertex_unnamed_67.xxxx) + vertex_unnamed_241;
				vertex_unnamed_67 = (vertex_unnamed_9 * vertex_unnamed_67.zzzz) + vertex_unnamed_241;
				vertex_unnamed_175 = (vertex_unnamed_249 * vertex_unnamed_249) + vertex_unnamed_175;
				vertex_unnamed_9 = (vertex_unnamed_9 * vertex_unnamed_9) + vertex_unnamed_175;
				vertex_unnamed_9 = max(vertex_unnamed_9, 9.9999999747524270787835121154785e-07f.xxxx);
				vertex_unnamed_175 = rsqrt(vertex_unnamed_9);
				vertex_unnamed_9 = (vertex_unnamed_9 * unity_4LightAtten0) + 1.0f.xxxx;
				vertex_unnamed_9 = 1.0f.xxxx / vertex_unnamed_9;
				vertex_unnamed_67 *= vertex_unnamed_175;
				vertex_unnamed_67 = max(vertex_unnamed_67, 0.0f.xxxx);
				vertex_unnamed_9 *= vertex_unnamed_67;
				float3 vertex_unnamed_317 = vertex_unnamed_9.yyy * unity_LightColor[1].xyz;
				vertex_unnamed_67.x = vertex_unnamed_317.x;
				vertex_unnamed_67.y = vertex_unnamed_317.y;
				vertex_unnamed_67.z = vertex_unnamed_317.z;
				float4 vertex_unnamed_330 = vertex_unnamed_67;
				float3 vertex_unnamed_332 = (unity_LightColor[0].xyz * vertex_unnamed_9.xxx) + vertex_unnamed_330.xyz;
				vertex_unnamed_67.x = vertex_unnamed_332.x;
				vertex_unnamed_67.y = vertex_unnamed_332.y;
				vertex_unnamed_67.z = vertex_unnamed_332.z;
				float4 vertex_unnamed_342 = vertex_unnamed_9;
				float3 vertex_unnamed_347 = (unity_LightColor[2].xyz * vertex_unnamed_342.zzz) + vertex_unnamed_67.xyz;
				vertex_unnamed_9.x = vertex_unnamed_347.x;
				vertex_unnamed_9.y = vertex_unnamed_347.y;
				vertex_unnamed_9.z = vertex_unnamed_347.z;
				float4 vertex_unnamed_357 = vertex_unnamed_9;
				float4 vertex_unnamed_360 = vertex_unnamed_9;
				float3 vertex_unnamed_362 = (unity_LightColor[3].xyz * vertex_unnamed_357.www) + vertex_unnamed_360.xyz;
				vertex_unnamed_9.x = vertex_unnamed_362.x;
				vertex_unnamed_9.y = vertex_unnamed_362.y;
				vertex_unnamed_9.z = vertex_unnamed_362.z;
				vertex_output_4 = vertex_unnamed_9.xyz + vertex_unnamed_169.xyz;
				vertex_unnamed_9.x = vertex_unnamed_41.y * _ProjectionParams.x;
				vertex_unnamed_9.w = vertex_unnamed_9.x * 0.5f;
				float2 vertex_unnamed_392 = vertex_unnamed_41.xw * 0.5f.xx;
				vertex_unnamed_9.x = vertex_unnamed_392.x;
				vertex_unnamed_9.z = vertex_unnamed_392.y;
				vertex_output_5.z = vertex_unnamed_41.zw.x;
				vertex_output_5.w = vertex_unnamed_41.zw.y;
				float2 vertex_unnamed_408 = vertex_unnamed_9.zz + vertex_unnamed_9.xw;
				vertex_output_5.x = vertex_unnamed_408.x;
				vertex_output_5.y = vertex_unnamed_408.y;
				vertex_output_6 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				stage_output.vertex_output_6 = vertex_output_6;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;
			float4 unity_FogColor;
			float4 unity_FogParams;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float3 fragment_input_2;
			static float fragment_input_3;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float3 fragment_input_2 : TEXCOORD2; // vs_TEXCOORD2
				float fragment_input_3 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_73;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9 * fragment_input_2) + fragment_unnamed_9;
				fragment_unnamed_9 += (-unity_FogColor.xyz);
				fragment_unnamed_73 = fragment_input_3 * unity_FogParams.x;
				fragment_unnamed_73 *= (-fragment_unnamed_73);
				fragment_unnamed_73 = exp2(fragment_unnamed_73);
				float3 fragment_unnamed_94 = (fragment_unnamed_73.xxx * fragment_unnamed_9) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_94.x;
				fragment_output_0.y = fragment_unnamed_94.y;
				fragment_output_0.z = fragment_unnamed_94.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(FOG_EXP2) && defined(LIGHTPROBE_SH) && defined(SHADOWS_SCREEN) && defined(VERTEXLIGHT_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP)


			// Fallback Shader Code
			#ifndef ANY_SHADER_VARIANT_ACTIVE

			// https://docs.unity3d.com/Manual/SL-UnityShaderVariables.html
			float4x4 unity_MatrixMVP;

			struct Vertex_Stage_Input
			{
				float3 pos : POSITION;
			};

			struct Vertex_Stage_Output
			{
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.pos = mul(unity_MatrixMVP, float4(input.pos, 1.0));
				return output;
			}

			float4 frag(Vertex_Stage_Output input) : SV_TARGET
			{
				// Output solid grey color (e.g., 50% grey)
				return float4(0.5, 0.5, 0.5, 1.0); // RGBA
			}

			#endif // !ANY_SHADER_VARIANT_ACTIVE


			ENDHLSL
		}
		Pass
		{
			Name "FORWARD"
			Tags { "LIGHTMODE" = "FORWARDADD" "QUEUE" = "Background" "RenderType" = "Opaque" }
			Blend One One
			ZWrite Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 103198

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag
			#pragma shader_feature DIRECTIONAL
			#pragma shader_feature DIRECTIONAL_COOKIE
			#pragma shader_feature FOG_EXP
			#pragma shader_feature FOG_EXP2
			#pragma shader_feature FOG_LINEAR
			#pragma shader_feature POINT
			#pragma shader_feature POINT_COOKIE
			#pragma shader_feature SPOT


			#if defined(POINT) && !defined(DIRECTIONAL) && !defined(SPOT) && !defined(POINT_COOKIE) && !defined(DIRECTIONAL_COOKIE) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4x4 unity_WorldToLight; // hlslcc_mtx4x4unity_WorldToLight

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 unity_WorldToLight__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float3 vertex_input_1;
			static float3 vertex_output_0;
			static float3 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_input_2;
			static float3 vertex_output_3;
			static float4 vertex_output_4;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_2 : COLOR0; // vs_COLOR0
				float3 vertex_output_3 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_4 : TEXCOORD3; // vs_TEXCOORD3
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float4 vertex_unnamed_47;
			static float vertex_unnamed_107;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_unnamed_47 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_47 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_47;
				vertex_unnamed_47 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_47;
				gl_Position = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_47;
				vertex_unnamed_41.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_107 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_107 = rsqrt(vertex_unnamed_107);
				vertex_output_0 = vertex_unnamed_107.xxx * vertex_unnamed_41.xyz;
				vertex_output_1 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[3] * vertex_input_0.wwww) + vertex_unnamed_9;
				vertex_output_2 = vertex_input_2;
				float3 vertex_unnamed_148 = vertex_unnamed_9.yyy * unity_WorldToLight__array[1].xyz;
				vertex_unnamed_41.x = vertex_unnamed_148.x;
				vertex_unnamed_41.y = vertex_unnamed_148.y;
				vertex_unnamed_41.z = vertex_unnamed_148.z;
				float4 vertex_unnamed_161 = vertex_unnamed_41;
				float3 vertex_unnamed_163 = (unity_WorldToLight__array[0].xyz * vertex_unnamed_9.xxx) + vertex_unnamed_161.xyz;
				vertex_unnamed_41.x = vertex_unnamed_163.x;
				vertex_unnamed_41.y = vertex_unnamed_163.y;
				vertex_unnamed_41.z = vertex_unnamed_163.z;
				float4 vertex_unnamed_173 = vertex_unnamed_9;
				float3 vertex_unnamed_178 = (unity_WorldToLight__array[2].xyz * vertex_unnamed_173.zzz) + vertex_unnamed_41.xyz;
				vertex_unnamed_9.x = vertex_unnamed_178.x;
				vertex_unnamed_9.y = vertex_unnamed_178.y;
				vertex_unnamed_9.z = vertex_unnamed_178.z;
				vertex_output_3 = (unity_WorldToLight__array[3].xyz * vertex_unnamed_9.www) + vertex_unnamed_9.xyz;
				vertex_output_4 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

				unity_WorldToLight__array[0] = float4(unity_WorldToLight[0][0], unity_WorldToLight[1][0], unity_WorldToLight[2][0], unity_WorldToLight[3][0]);
				unity_WorldToLight__array[1] = float4(unity_WorldToLight[0][1], unity_WorldToLight[1][1], unity_WorldToLight[2][1], unity_WorldToLight[3][1]);
				unity_WorldToLight__array[2] = float4(unity_WorldToLight[0][2], unity_WorldToLight[1][2], unity_WorldToLight[2][2], unity_WorldToLight[3][2]);
				unity_WorldToLight__array[3] = float4(unity_WorldToLight[0][3], unity_WorldToLight[1][3], unity_WorldToLight[2][3], unity_WorldToLight[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;

			static float3 fragment_input_0;
			static float4 fragment_output_0;
			static float4 fragment_input_1;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				float3 fragment_unnamed_62 = fragment_unnamed_9 * fragment_input_1.xyz;
				fragment_output_0.x = fragment_unnamed_62.x;
				fragment_output_0.y = fragment_unnamed_62.y;
				fragment_output_0.z = fragment_unnamed_62.z;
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

			#endif // defined(POINT) && !defined(DIRECTIONAL) && !defined(SPOT) && !defined(POINT_COOKIE) && !defined(DIRECTIONAL_COOKIE) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(DIRECTIONAL) && !defined(POINT) && !defined(SPOT) && !defined(POINT_COOKIE) && !defined(DIRECTIONAL_COOKIE) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float3 vertex_output_0;
			static float3 vertex_input_1;
			static float3 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_input_2;
			static float4 vertex_output_3;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float3 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_2 : COLOR0; // vs_COLOR0
				float4 vertex_output_3 : TEXCOORD3; // vs_TEXCOORD3
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float vertex_unnamed_117;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_output_0 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_9 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_9;
				gl_Position = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_9;
				vertex_unnamed_9.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_9.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_9.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_117 = dot(vertex_unnamed_9.xyz, vertex_unnamed_9.xyz);
				vertex_unnamed_117 = rsqrt(vertex_unnamed_117);
				vertex_output_1 = vertex_unnamed_117.xxx * vertex_unnamed_9.xyz;
				vertex_output_2 = vertex_input_2;
				vertex_output_3 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;

			static float3 fragment_input_0;
			static float4 fragment_output_0;
			static float4 fragment_input_1;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				float3 fragment_unnamed_62 = fragment_unnamed_9 * fragment_input_1.xyz;
				fragment_output_0.x = fragment_unnamed_62.x;
				fragment_output_0.y = fragment_unnamed_62.y;
				fragment_output_0.z = fragment_unnamed_62.z;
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

			#endif // defined(DIRECTIONAL) && !defined(POINT) && !defined(SPOT) && !defined(POINT_COOKIE) && !defined(DIRECTIONAL_COOKIE) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(SPOT) && !defined(POINT) && !defined(DIRECTIONAL) && !defined(POINT_COOKIE) && !defined(DIRECTIONAL_COOKIE) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4x4 unity_WorldToLight; // hlslcc_mtx4x4unity_WorldToLight

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 unity_WorldToLight__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float3 vertex_input_1;
			static float3 vertex_output_0;
			static float3 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_input_2;
			static float4 vertex_output_3;
			static float4 vertex_output_4;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_2 : COLOR0; // vs_COLOR0
				float4 vertex_output_3 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_4 : TEXCOORD3; // vs_TEXCOORD3
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float4 vertex_unnamed_47;
			static float vertex_unnamed_107;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_unnamed_47 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_47 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_47;
				vertex_unnamed_47 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_47;
				gl_Position = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_47;
				vertex_unnamed_41.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_107 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_107 = rsqrt(vertex_unnamed_107);
				vertex_output_0 = vertex_unnamed_107.xxx * vertex_unnamed_41.xyz;
				vertex_output_1 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[3] * vertex_input_0.wwww) + vertex_unnamed_9;
				vertex_output_2 = vertex_input_2;
				vertex_unnamed_41 = vertex_unnamed_9.yyyy * unity_WorldToLight__array[1];
				vertex_unnamed_41 = (unity_WorldToLight__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_41;
				vertex_unnamed_41 = (unity_WorldToLight__array[2] * vertex_unnamed_9.zzzz) + vertex_unnamed_41;
				vertex_output_3 = (unity_WorldToLight__array[3] * vertex_unnamed_9.wwww) + vertex_unnamed_41;
				vertex_output_4 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

				unity_WorldToLight__array[0] = float4(unity_WorldToLight[0][0], unity_WorldToLight[1][0], unity_WorldToLight[2][0], unity_WorldToLight[3][0]);
				unity_WorldToLight__array[1] = float4(unity_WorldToLight[0][1], unity_WorldToLight[1][1], unity_WorldToLight[2][1], unity_WorldToLight[3][1]);
				unity_WorldToLight__array[2] = float4(unity_WorldToLight[0][2], unity_WorldToLight[1][2], unity_WorldToLight[2][2], unity_WorldToLight[3][2]);
				unity_WorldToLight__array[3] = float4(unity_WorldToLight[0][3], unity_WorldToLight[1][3], unity_WorldToLight[2][3], unity_WorldToLight[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;

			static float3 fragment_input_0;
			static float4 fragment_output_0;
			static float4 fragment_input_1;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				float3 fragment_unnamed_62 = fragment_unnamed_9 * fragment_input_1.xyz;
				fragment_output_0.x = fragment_unnamed_62.x;
				fragment_output_0.y = fragment_unnamed_62.y;
				fragment_output_0.z = fragment_unnamed_62.z;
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

			#endif // defined(SPOT) && !defined(POINT) && !defined(DIRECTIONAL) && !defined(POINT_COOKIE) && !defined(DIRECTIONAL_COOKIE) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(POINT_COOKIE) && !defined(POINT) && !defined(DIRECTIONAL) && !defined(SPOT) && !defined(DIRECTIONAL_COOKIE) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4x4 unity_WorldToLight; // hlslcc_mtx4x4unity_WorldToLight

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 unity_WorldToLight__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float3 vertex_input_1;
			static float3 vertex_output_0;
			static float3 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_input_2;
			static float3 vertex_output_3;
			static float4 vertex_output_4;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_2 : COLOR0; // vs_COLOR0
				float3 vertex_output_3 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_4 : TEXCOORD3; // vs_TEXCOORD3
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float4 vertex_unnamed_47;
			static float vertex_unnamed_107;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_unnamed_47 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_47 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_47;
				vertex_unnamed_47 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_47;
				gl_Position = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_47;
				vertex_unnamed_41.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_107 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_107 = rsqrt(vertex_unnamed_107);
				vertex_output_0 = vertex_unnamed_107.xxx * vertex_unnamed_41.xyz;
				vertex_output_1 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[3] * vertex_input_0.wwww) + vertex_unnamed_9;
				vertex_output_2 = vertex_input_2;
				float3 vertex_unnamed_148 = vertex_unnamed_9.yyy * unity_WorldToLight__array[1].xyz;
				vertex_unnamed_41.x = vertex_unnamed_148.x;
				vertex_unnamed_41.y = vertex_unnamed_148.y;
				vertex_unnamed_41.z = vertex_unnamed_148.z;
				float4 vertex_unnamed_161 = vertex_unnamed_41;
				float3 vertex_unnamed_163 = (unity_WorldToLight__array[0].xyz * vertex_unnamed_9.xxx) + vertex_unnamed_161.xyz;
				vertex_unnamed_41.x = vertex_unnamed_163.x;
				vertex_unnamed_41.y = vertex_unnamed_163.y;
				vertex_unnamed_41.z = vertex_unnamed_163.z;
				float4 vertex_unnamed_173 = vertex_unnamed_9;
				float3 vertex_unnamed_178 = (unity_WorldToLight__array[2].xyz * vertex_unnamed_173.zzz) + vertex_unnamed_41.xyz;
				vertex_unnamed_9.x = vertex_unnamed_178.x;
				vertex_unnamed_9.y = vertex_unnamed_178.y;
				vertex_unnamed_9.z = vertex_unnamed_178.z;
				vertex_output_3 = (unity_WorldToLight__array[3].xyz * vertex_unnamed_9.www) + vertex_unnamed_9.xyz;
				vertex_output_4 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

				unity_WorldToLight__array[0] = float4(unity_WorldToLight[0][0], unity_WorldToLight[1][0], unity_WorldToLight[2][0], unity_WorldToLight[3][0]);
				unity_WorldToLight__array[1] = float4(unity_WorldToLight[0][1], unity_WorldToLight[1][1], unity_WorldToLight[2][1], unity_WorldToLight[3][1]);
				unity_WorldToLight__array[2] = float4(unity_WorldToLight[0][2], unity_WorldToLight[1][2], unity_WorldToLight[2][2], unity_WorldToLight[3][2]);
				unity_WorldToLight__array[3] = float4(unity_WorldToLight[0][3], unity_WorldToLight[1][3], unity_WorldToLight[2][3], unity_WorldToLight[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;

			static float3 fragment_input_0;
			static float4 fragment_output_0;
			static float4 fragment_input_1;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				float3 fragment_unnamed_62 = fragment_unnamed_9 * fragment_input_1.xyz;
				fragment_output_0.x = fragment_unnamed_62.x;
				fragment_output_0.y = fragment_unnamed_62.y;
				fragment_output_0.z = fragment_unnamed_62.z;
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

			#endif // defined(POINT_COOKIE) && !defined(POINT) && !defined(DIRECTIONAL) && !defined(SPOT) && !defined(DIRECTIONAL_COOKIE) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(DIRECTIONAL_COOKIE) && !defined(POINT) && !defined(DIRECTIONAL) && !defined(SPOT) && !defined(POINT_COOKIE) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4x4 unity_WorldToLight; // hlslcc_mtx4x4unity_WorldToLight

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 unity_WorldToLight__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float3 vertex_input_1;
			static float3 vertex_output_0;
			static float3 vertex_output_1;
			static float4 vertex_output_2;
			static float4 vertex_input_2;
			static float2 vertex_output_3;
			static float4 vertex_output_4;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_2 : COLOR0; // vs_COLOR0
				float2 vertex_output_3 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_4 : TEXCOORD3; // vs_TEXCOORD3
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float4 vertex_unnamed_47;
			static float vertex_unnamed_107;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_unnamed_47 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_47 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_47;
				vertex_unnamed_47 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_47;
				gl_Position = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_47;
				vertex_unnamed_41.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_107 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_107 = rsqrt(vertex_unnamed_107);
				vertex_output_0 = vertex_unnamed_107.xxx * vertex_unnamed_41.xyz;
				vertex_output_1 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[3] * vertex_input_0.wwww) + vertex_unnamed_9;
				vertex_output_2 = vertex_input_2;
				float2 vertex_unnamed_149 = vertex_unnamed_9.yy * unity_WorldToLight__array[1].xy;
				vertex_unnamed_41.x = vertex_unnamed_149.x;
				vertex_unnamed_41.y = vertex_unnamed_149.y;
				float4 vertex_unnamed_157 = vertex_unnamed_9;
				float2 vertex_unnamed_162 = (unity_WorldToLight__array[0].xy * vertex_unnamed_157.xx) + vertex_unnamed_41.xy;
				vertex_unnamed_9.x = vertex_unnamed_162.x;
				vertex_unnamed_9.y = vertex_unnamed_162.y;
				float4 vertex_unnamed_170 = vertex_unnamed_9;
				float4 vertex_unnamed_173 = vertex_unnamed_9;
				float2 vertex_unnamed_175 = (unity_WorldToLight__array[2].xy * vertex_unnamed_170.zz) + vertex_unnamed_173.xy;
				vertex_unnamed_9.x = vertex_unnamed_175.x;
				vertex_unnamed_9.y = vertex_unnamed_175.y;
				vertex_output_3 = (unity_WorldToLight__array[3].xy * vertex_unnamed_9.ww) + vertex_unnamed_9.xy;
				vertex_output_4 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

				unity_WorldToLight__array[0] = float4(unity_WorldToLight[0][0], unity_WorldToLight[1][0], unity_WorldToLight[2][0], unity_WorldToLight[3][0]);
				unity_WorldToLight__array[1] = float4(unity_WorldToLight[0][1], unity_WorldToLight[1][1], unity_WorldToLight[2][1], unity_WorldToLight[3][1]);
				unity_WorldToLight__array[2] = float4(unity_WorldToLight[0][2], unity_WorldToLight[1][2], unity_WorldToLight[2][2], unity_WorldToLight[3][2]);
				unity_WorldToLight__array[3] = float4(unity_WorldToLight[0][3], unity_WorldToLight[1][3], unity_WorldToLight[2][3], unity_WorldToLight[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;

			static float3 fragment_input_0;
			static float4 fragment_output_0;
			static float4 fragment_input_1;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				float3 fragment_unnamed_62 = fragment_unnamed_9 * fragment_input_1.xyz;
				fragment_output_0.x = fragment_unnamed_62.x;
				fragment_output_0.y = fragment_unnamed_62.y;
				fragment_output_0.z = fragment_unnamed_62.z;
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

			#endif // defined(DIRECTIONAL_COOKIE) && !defined(POINT) && !defined(DIRECTIONAL) && !defined(SPOT) && !defined(POINT_COOKIE) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(FOG_LINEAR) && defined(POINT) && !defined(DIRECTIONAL) && !defined(SPOT) && !defined(POINT_COOKIE) && !defined(DIRECTIONAL_COOKIE) && !defined(FOG_EXP) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_FogParams;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4x4 unity_WorldToLight; // hlslcc_mtx4x4unity_WorldToLight

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 unity_WorldToLight__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float vertex_output_0;
			static float3 vertex_input_1;
			static float3 vertex_output_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float3 vertex_output_4;
			static float4 vertex_output_5;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float vertex_output_0 : TEXCOORD4; // vs_TEXCOORD4
				float3 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float3 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD3; // vs_TEXCOORD3
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float4 vertex_unnamed_47;
			static float vertex_unnamed_121;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_unnamed_47 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_47 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_47;
				vertex_unnamed_47 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_47;
				vertex_unnamed_41 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_47;
				gl_Position = vertex_unnamed_41;
				vertex_output_0 = (vertex_unnamed_41.z * unity_FogParams.z) + unity_FogParams.w;
				vertex_unnamed_41.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_121 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_121 = rsqrt(vertex_unnamed_121);
				vertex_output_1 = vertex_unnamed_121.xxx * vertex_unnamed_41.xyz;
				vertex_output_2 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[3] * vertex_input_0.wwww) + vertex_unnamed_9;
				vertex_output_3 = vertex_input_2;
				float3 vertex_unnamed_162 = vertex_unnamed_9.yyy * unity_WorldToLight__array[1].xyz;
				vertex_unnamed_41.x = vertex_unnamed_162.x;
				vertex_unnamed_41.y = vertex_unnamed_162.y;
				vertex_unnamed_41.z = vertex_unnamed_162.z;
				float4 vertex_unnamed_175 = vertex_unnamed_41;
				float3 vertex_unnamed_177 = (unity_WorldToLight__array[0].xyz * vertex_unnamed_9.xxx) + vertex_unnamed_175.xyz;
				vertex_unnamed_41.x = vertex_unnamed_177.x;
				vertex_unnamed_41.y = vertex_unnamed_177.y;
				vertex_unnamed_41.z = vertex_unnamed_177.z;
				float4 vertex_unnamed_187 = vertex_unnamed_9;
				float3 vertex_unnamed_192 = (unity_WorldToLight__array[2].xyz * vertex_unnamed_187.zzz) + vertex_unnamed_41.xyz;
				vertex_unnamed_9.x = vertex_unnamed_192.x;
				vertex_unnamed_9.y = vertex_unnamed_192.y;
				vertex_unnamed_9.z = vertex_unnamed_192.z;
				vertex_output_4 = (unity_WorldToLight__array[3].xyz * vertex_unnamed_9.www) + vertex_unnamed_9.xyz;
				vertex_output_5 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

				unity_WorldToLight__array[0] = float4(unity_WorldToLight[0][0], unity_WorldToLight[1][0], unity_WorldToLight[2][0], unity_WorldToLight[3][0]);
				unity_WorldToLight__array[1] = float4(unity_WorldToLight[0][1], unity_WorldToLight[1][1], unity_WorldToLight[2][1], unity_WorldToLight[3][1]);
				unity_WorldToLight__array[2] = float4(unity_WorldToLight[0][2], unity_WorldToLight[1][2], unity_WorldToLight[2][2], unity_WorldToLight[3][2]);
				unity_WorldToLight__array[3] = float4(unity_WorldToLight[0][3], unity_WorldToLight[1][3], unity_WorldToLight[2][3], unity_WorldToLight[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float fragment_input_2;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float fragment_input_2 : TEXCOORD4; // vs_TEXCOORD4
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_61;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_61 = fragment_input_2;
				fragment_unnamed_61 = clamp(fragment_unnamed_61, 0.0f, 1.0f);
				float3 fragment_unnamed_73 = fragment_unnamed_9 * fragment_unnamed_61.xxx;
				fragment_output_0.x = fragment_unnamed_73.x;
				fragment_output_0.y = fragment_unnamed_73.y;
				fragment_output_0.z = fragment_unnamed_73.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(FOG_LINEAR) && defined(POINT) && !defined(DIRECTIONAL) && !defined(SPOT) && !defined(POINT_COOKIE) && !defined(DIRECTIONAL_COOKIE) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(DIRECTIONAL) && defined(FOG_LINEAR) && !defined(POINT) && !defined(SPOT) && !defined(POINT_COOKIE) && !defined(DIRECTIONAL_COOKIE) && !defined(FOG_EXP) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_FogParams;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float3 vertex_output_0;
			static float vertex_output_1;
			static float3 vertex_input_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float4 vertex_output_4;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float vertex_output_1 : TEXCOORD4; // vs_TEXCOORD4
				float3 vertex_output_2 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float4 vertex_output_4 : TEXCOORD3; // vs_TEXCOORD3
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float vertex_unnamed_131;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_output_0 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_9 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_9;
				gl_Position = vertex_unnamed_9;
				vertex_output_1 = (vertex_unnamed_9.z * unity_FogParams.z) + unity_FogParams.w;
				vertex_unnamed_9.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_9.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_9.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_131 = dot(vertex_unnamed_9.xyz, vertex_unnamed_9.xyz);
				vertex_unnamed_131 = rsqrt(vertex_unnamed_131);
				vertex_output_2 = vertex_unnamed_131.xxx * vertex_unnamed_9.xyz;
				vertex_output_3 = vertex_input_2;
				vertex_output_4 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float fragment_input_2;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float fragment_input_2 : TEXCOORD4; // vs_TEXCOORD4
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_61;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_61 = fragment_input_2;
				fragment_unnamed_61 = clamp(fragment_unnamed_61, 0.0f, 1.0f);
				float3 fragment_unnamed_73 = fragment_unnamed_9 * fragment_unnamed_61.xxx;
				fragment_output_0.x = fragment_unnamed_73.x;
				fragment_output_0.y = fragment_unnamed_73.y;
				fragment_output_0.z = fragment_unnamed_73.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(FOG_LINEAR) && !defined(POINT) && !defined(SPOT) && !defined(POINT_COOKIE) && !defined(DIRECTIONAL_COOKIE) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(FOG_LINEAR) && defined(SPOT) && !defined(POINT) && !defined(DIRECTIONAL) && !defined(POINT_COOKIE) && !defined(DIRECTIONAL_COOKIE) && !defined(FOG_EXP) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_FogParams;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4x4 unity_WorldToLight; // hlslcc_mtx4x4unity_WorldToLight

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 unity_WorldToLight__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float vertex_output_0;
			static float3 vertex_input_1;
			static float3 vertex_output_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float4 vertex_output_4;
			static float4 vertex_output_5;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float vertex_output_0 : TEXCOORD4; // vs_TEXCOORD4
				float3 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float4 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD3; // vs_TEXCOORD3
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float4 vertex_unnamed_47;
			static float vertex_unnamed_121;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_unnamed_47 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_47 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_47;
				vertex_unnamed_47 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_47;
				vertex_unnamed_41 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_47;
				gl_Position = vertex_unnamed_41;
				vertex_output_0 = (vertex_unnamed_41.z * unity_FogParams.z) + unity_FogParams.w;
				vertex_unnamed_41.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_121 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_121 = rsqrt(vertex_unnamed_121);
				vertex_output_1 = vertex_unnamed_121.xxx * vertex_unnamed_41.xyz;
				vertex_output_2 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[3] * vertex_input_0.wwww) + vertex_unnamed_9;
				vertex_output_3 = vertex_input_2;
				vertex_unnamed_41 = vertex_unnamed_9.yyyy * unity_WorldToLight__array[1];
				vertex_unnamed_41 = (unity_WorldToLight__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_41;
				vertex_unnamed_41 = (unity_WorldToLight__array[2] * vertex_unnamed_9.zzzz) + vertex_unnamed_41;
				vertex_output_4 = (unity_WorldToLight__array[3] * vertex_unnamed_9.wwww) + vertex_unnamed_41;
				vertex_output_5 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

				unity_WorldToLight__array[0] = float4(unity_WorldToLight[0][0], unity_WorldToLight[1][0], unity_WorldToLight[2][0], unity_WorldToLight[3][0]);
				unity_WorldToLight__array[1] = float4(unity_WorldToLight[0][1], unity_WorldToLight[1][1], unity_WorldToLight[2][1], unity_WorldToLight[3][1]);
				unity_WorldToLight__array[2] = float4(unity_WorldToLight[0][2], unity_WorldToLight[1][2], unity_WorldToLight[2][2], unity_WorldToLight[3][2]);
				unity_WorldToLight__array[3] = float4(unity_WorldToLight[0][3], unity_WorldToLight[1][3], unity_WorldToLight[2][3], unity_WorldToLight[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float fragment_input_2;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float fragment_input_2 : TEXCOORD4; // vs_TEXCOORD4
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_61;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_61 = fragment_input_2;
				fragment_unnamed_61 = clamp(fragment_unnamed_61, 0.0f, 1.0f);
				float3 fragment_unnamed_73 = fragment_unnamed_9 * fragment_unnamed_61.xxx;
				fragment_output_0.x = fragment_unnamed_73.x;
				fragment_output_0.y = fragment_unnamed_73.y;
				fragment_output_0.z = fragment_unnamed_73.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(FOG_LINEAR) && defined(SPOT) && !defined(POINT) && !defined(DIRECTIONAL) && !defined(POINT_COOKIE) && !defined(DIRECTIONAL_COOKIE) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(FOG_LINEAR) && defined(POINT_COOKIE) && !defined(POINT) && !defined(DIRECTIONAL) && !defined(SPOT) && !defined(DIRECTIONAL_COOKIE) && !defined(FOG_EXP) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_FogParams;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4x4 unity_WorldToLight; // hlslcc_mtx4x4unity_WorldToLight

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 unity_WorldToLight__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float vertex_output_0;
			static float3 vertex_input_1;
			static float3 vertex_output_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float3 vertex_output_4;
			static float4 vertex_output_5;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float vertex_output_0 : TEXCOORD4; // vs_TEXCOORD4
				float3 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float3 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD3; // vs_TEXCOORD3
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float4 vertex_unnamed_47;
			static float vertex_unnamed_121;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_unnamed_47 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_47 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_47;
				vertex_unnamed_47 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_47;
				vertex_unnamed_41 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_47;
				gl_Position = vertex_unnamed_41;
				vertex_output_0 = (vertex_unnamed_41.z * unity_FogParams.z) + unity_FogParams.w;
				vertex_unnamed_41.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_121 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_121 = rsqrt(vertex_unnamed_121);
				vertex_output_1 = vertex_unnamed_121.xxx * vertex_unnamed_41.xyz;
				vertex_output_2 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[3] * vertex_input_0.wwww) + vertex_unnamed_9;
				vertex_output_3 = vertex_input_2;
				float3 vertex_unnamed_162 = vertex_unnamed_9.yyy * unity_WorldToLight__array[1].xyz;
				vertex_unnamed_41.x = vertex_unnamed_162.x;
				vertex_unnamed_41.y = vertex_unnamed_162.y;
				vertex_unnamed_41.z = vertex_unnamed_162.z;
				float4 vertex_unnamed_175 = vertex_unnamed_41;
				float3 vertex_unnamed_177 = (unity_WorldToLight__array[0].xyz * vertex_unnamed_9.xxx) + vertex_unnamed_175.xyz;
				vertex_unnamed_41.x = vertex_unnamed_177.x;
				vertex_unnamed_41.y = vertex_unnamed_177.y;
				vertex_unnamed_41.z = vertex_unnamed_177.z;
				float4 vertex_unnamed_187 = vertex_unnamed_9;
				float3 vertex_unnamed_192 = (unity_WorldToLight__array[2].xyz * vertex_unnamed_187.zzz) + vertex_unnamed_41.xyz;
				vertex_unnamed_9.x = vertex_unnamed_192.x;
				vertex_unnamed_9.y = vertex_unnamed_192.y;
				vertex_unnamed_9.z = vertex_unnamed_192.z;
				vertex_output_4 = (unity_WorldToLight__array[3].xyz * vertex_unnamed_9.www) + vertex_unnamed_9.xyz;
				vertex_output_5 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

				unity_WorldToLight__array[0] = float4(unity_WorldToLight[0][0], unity_WorldToLight[1][0], unity_WorldToLight[2][0], unity_WorldToLight[3][0]);
				unity_WorldToLight__array[1] = float4(unity_WorldToLight[0][1], unity_WorldToLight[1][1], unity_WorldToLight[2][1], unity_WorldToLight[3][1]);
				unity_WorldToLight__array[2] = float4(unity_WorldToLight[0][2], unity_WorldToLight[1][2], unity_WorldToLight[2][2], unity_WorldToLight[3][2]);
				unity_WorldToLight__array[3] = float4(unity_WorldToLight[0][3], unity_WorldToLight[1][3], unity_WorldToLight[2][3], unity_WorldToLight[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float fragment_input_2;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float fragment_input_2 : TEXCOORD4; // vs_TEXCOORD4
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_61;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_61 = fragment_input_2;
				fragment_unnamed_61 = clamp(fragment_unnamed_61, 0.0f, 1.0f);
				float3 fragment_unnamed_73 = fragment_unnamed_9 * fragment_unnamed_61.xxx;
				fragment_output_0.x = fragment_unnamed_73.x;
				fragment_output_0.y = fragment_unnamed_73.y;
				fragment_output_0.z = fragment_unnamed_73.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(FOG_LINEAR) && defined(POINT_COOKIE) && !defined(POINT) && !defined(DIRECTIONAL) && !defined(SPOT) && !defined(DIRECTIONAL_COOKIE) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(DIRECTIONAL_COOKIE) && defined(FOG_LINEAR) && !defined(POINT) && !defined(DIRECTIONAL) && !defined(SPOT) && !defined(POINT_COOKIE) && !defined(FOG_EXP) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_FogParams;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4x4 unity_WorldToLight; // hlslcc_mtx4x4unity_WorldToLight

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 unity_WorldToLight__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float vertex_output_0;
			static float3 vertex_input_1;
			static float3 vertex_output_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float2 vertex_output_4;
			static float4 vertex_output_5;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float vertex_output_0 : TEXCOORD4; // vs_TEXCOORD4
				float3 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float2 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD3; // vs_TEXCOORD3
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float4 vertex_unnamed_47;
			static float vertex_unnamed_121;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_unnamed_47 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_47 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_47;
				vertex_unnamed_47 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_47;
				vertex_unnamed_41 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_47;
				gl_Position = vertex_unnamed_41;
				vertex_output_0 = (vertex_unnamed_41.z * unity_FogParams.z) + unity_FogParams.w;
				vertex_unnamed_41.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_121 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_121 = rsqrt(vertex_unnamed_121);
				vertex_output_1 = vertex_unnamed_121.xxx * vertex_unnamed_41.xyz;
				vertex_output_2 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[3] * vertex_input_0.wwww) + vertex_unnamed_9;
				vertex_output_3 = vertex_input_2;
				float2 vertex_unnamed_163 = vertex_unnamed_9.yy * unity_WorldToLight__array[1].xy;
				vertex_unnamed_41.x = vertex_unnamed_163.x;
				vertex_unnamed_41.y = vertex_unnamed_163.y;
				float4 vertex_unnamed_171 = vertex_unnamed_9;
				float2 vertex_unnamed_176 = (unity_WorldToLight__array[0].xy * vertex_unnamed_171.xx) + vertex_unnamed_41.xy;
				vertex_unnamed_9.x = vertex_unnamed_176.x;
				vertex_unnamed_9.y = vertex_unnamed_176.y;
				float4 vertex_unnamed_184 = vertex_unnamed_9;
				float4 vertex_unnamed_187 = vertex_unnamed_9;
				float2 vertex_unnamed_189 = (unity_WorldToLight__array[2].xy * vertex_unnamed_184.zz) + vertex_unnamed_187.xy;
				vertex_unnamed_9.x = vertex_unnamed_189.x;
				vertex_unnamed_9.y = vertex_unnamed_189.y;
				vertex_output_4 = (unity_WorldToLight__array[3].xy * vertex_unnamed_9.ww) + vertex_unnamed_9.xy;
				vertex_output_5 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

				unity_WorldToLight__array[0] = float4(unity_WorldToLight[0][0], unity_WorldToLight[1][0], unity_WorldToLight[2][0], unity_WorldToLight[3][0]);
				unity_WorldToLight__array[1] = float4(unity_WorldToLight[0][1], unity_WorldToLight[1][1], unity_WorldToLight[2][1], unity_WorldToLight[3][1]);
				unity_WorldToLight__array[2] = float4(unity_WorldToLight[0][2], unity_WorldToLight[1][2], unity_WorldToLight[2][2], unity_WorldToLight[3][2]);
				unity_WorldToLight__array[3] = float4(unity_WorldToLight[0][3], unity_WorldToLight[1][3], unity_WorldToLight[2][3], unity_WorldToLight[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float fragment_input_2;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float fragment_input_2 : TEXCOORD4; // vs_TEXCOORD4
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_61;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_61 = fragment_input_2;
				fragment_unnamed_61 = clamp(fragment_unnamed_61, 0.0f, 1.0f);
				float3 fragment_unnamed_73 = fragment_unnamed_9 * fragment_unnamed_61.xxx;
				fragment_output_0.x = fragment_unnamed_73.x;
				fragment_output_0.y = fragment_unnamed_73.y;
				fragment_output_0.z = fragment_unnamed_73.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL_COOKIE) && defined(FOG_LINEAR) && !defined(POINT) && !defined(DIRECTIONAL) && !defined(SPOT) && !defined(POINT_COOKIE) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(FOG_EXP) && defined(POINT) && !defined(DIRECTIONAL) && !defined(SPOT) && !defined(POINT_COOKIE) && !defined(DIRECTIONAL_COOKIE) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_FogParams;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4x4 unity_WorldToLight; // hlslcc_mtx4x4unity_WorldToLight

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 unity_WorldToLight__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float vertex_output_0;
			static float3 vertex_input_1;
			static float3 vertex_output_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float3 vertex_output_4;
			static float4 vertex_output_5;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float vertex_output_0 : TEXCOORD4; // vs_TEXCOORD4
				float3 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float3 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD3; // vs_TEXCOORD3
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float4 vertex_unnamed_47;
			static float vertex_unnamed_122;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_unnamed_47 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_47 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_47;
				vertex_unnamed_47 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_47;
				vertex_unnamed_41 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_47;
				gl_Position = vertex_unnamed_41;
				vertex_unnamed_41.x = vertex_unnamed_41.z * unity_FogParams.y;
				vertex_output_0 = exp2(-vertex_unnamed_41.x);
				vertex_unnamed_41.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_122 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_122 = rsqrt(vertex_unnamed_122);
				vertex_output_1 = vertex_unnamed_122.xxx * vertex_unnamed_41.xyz;
				vertex_output_2 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[3] * vertex_input_0.wwww) + vertex_unnamed_9;
				vertex_output_3 = vertex_input_2;
				float3 vertex_unnamed_163 = vertex_unnamed_9.yyy * unity_WorldToLight__array[1].xyz;
				vertex_unnamed_41.x = vertex_unnamed_163.x;
				vertex_unnamed_41.y = vertex_unnamed_163.y;
				vertex_unnamed_41.z = vertex_unnamed_163.z;
				float4 vertex_unnamed_176 = vertex_unnamed_41;
				float3 vertex_unnamed_178 = (unity_WorldToLight__array[0].xyz * vertex_unnamed_9.xxx) + vertex_unnamed_176.xyz;
				vertex_unnamed_41.x = vertex_unnamed_178.x;
				vertex_unnamed_41.y = vertex_unnamed_178.y;
				vertex_unnamed_41.z = vertex_unnamed_178.z;
				float4 vertex_unnamed_188 = vertex_unnamed_9;
				float3 vertex_unnamed_193 = (unity_WorldToLight__array[2].xyz * vertex_unnamed_188.zzz) + vertex_unnamed_41.xyz;
				vertex_unnamed_9.x = vertex_unnamed_193.x;
				vertex_unnamed_9.y = vertex_unnamed_193.y;
				vertex_unnamed_9.z = vertex_unnamed_193.z;
				vertex_output_4 = (unity_WorldToLight__array[3].xyz * vertex_unnamed_9.www) + vertex_unnamed_9.xyz;
				vertex_output_5 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

				unity_WorldToLight__array[0] = float4(unity_WorldToLight[0][0], unity_WorldToLight[1][0], unity_WorldToLight[2][0], unity_WorldToLight[3][0]);
				unity_WorldToLight__array[1] = float4(unity_WorldToLight[0][1], unity_WorldToLight[1][1], unity_WorldToLight[2][1], unity_WorldToLight[3][1]);
				unity_WorldToLight__array[2] = float4(unity_WorldToLight[0][2], unity_WorldToLight[1][2], unity_WorldToLight[2][2], unity_WorldToLight[3][2]);
				unity_WorldToLight__array[3] = float4(unity_WorldToLight[0][3], unity_WorldToLight[1][3], unity_WorldToLight[2][3], unity_WorldToLight[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float fragment_input_2;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float fragment_input_2 : TEXCOORD4; // vs_TEXCOORD4
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_61;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_61 = fragment_input_2;
				fragment_unnamed_61 = clamp(fragment_unnamed_61, 0.0f, 1.0f);
				float3 fragment_unnamed_73 = fragment_unnamed_9 * fragment_unnamed_61.xxx;
				fragment_output_0.x = fragment_unnamed_73.x;
				fragment_output_0.y = fragment_unnamed_73.y;
				fragment_output_0.z = fragment_unnamed_73.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(FOG_EXP) && defined(POINT) && !defined(DIRECTIONAL) && !defined(SPOT) && !defined(POINT_COOKIE) && !defined(DIRECTIONAL_COOKIE) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)


			#if defined(DIRECTIONAL) && defined(FOG_EXP) && !defined(POINT) && !defined(SPOT) && !defined(POINT_COOKIE) && !defined(DIRECTIONAL_COOKIE) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_FogParams;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float3 vertex_output_0;
			static float vertex_output_1;
			static float3 vertex_input_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float4 vertex_output_4;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float vertex_output_1 : TEXCOORD4; // vs_TEXCOORD4
				float3 vertex_output_2 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float4 vertex_output_4 : TEXCOORD3; // vs_TEXCOORD3
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float vertex_unnamed_132;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_output_0 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_9 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_9;
				gl_Position = vertex_unnamed_9;
				vertex_unnamed_9.x = vertex_unnamed_9.z * unity_FogParams.y;
				vertex_output_1 = exp2(-vertex_unnamed_9.x);
				vertex_unnamed_9.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_9.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_9.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_132 = dot(vertex_unnamed_9.xyz, vertex_unnamed_9.xyz);
				vertex_unnamed_132 = rsqrt(vertex_unnamed_132);
				vertex_output_2 = vertex_unnamed_132.xxx * vertex_unnamed_9.xyz;
				vertex_output_3 = vertex_input_2;
				vertex_output_4 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float fragment_input_2;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float fragment_input_2 : TEXCOORD4; // vs_TEXCOORD4
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_61;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_61 = fragment_input_2;
				fragment_unnamed_61 = clamp(fragment_unnamed_61, 0.0f, 1.0f);
				float3 fragment_unnamed_73 = fragment_unnamed_9 * fragment_unnamed_61.xxx;
				fragment_output_0.x = fragment_unnamed_73.x;
				fragment_output_0.y = fragment_unnamed_73.y;
				fragment_output_0.z = fragment_unnamed_73.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(FOG_EXP) && !defined(POINT) && !defined(SPOT) && !defined(POINT_COOKIE) && !defined(DIRECTIONAL_COOKIE) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)


			#if defined(FOG_EXP) && defined(SPOT) && !defined(POINT) && !defined(DIRECTIONAL) && !defined(POINT_COOKIE) && !defined(DIRECTIONAL_COOKIE) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_FogParams;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4x4 unity_WorldToLight; // hlslcc_mtx4x4unity_WorldToLight

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 unity_WorldToLight__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float vertex_output_0;
			static float3 vertex_input_1;
			static float3 vertex_output_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float4 vertex_output_4;
			static float4 vertex_output_5;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float vertex_output_0 : TEXCOORD4; // vs_TEXCOORD4
				float3 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float4 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD3; // vs_TEXCOORD3
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float4 vertex_unnamed_47;
			static float vertex_unnamed_122;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_unnamed_47 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_47 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_47;
				vertex_unnamed_47 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_47;
				vertex_unnamed_41 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_47;
				gl_Position = vertex_unnamed_41;
				vertex_unnamed_41.x = vertex_unnamed_41.z * unity_FogParams.y;
				vertex_output_0 = exp2(-vertex_unnamed_41.x);
				vertex_unnamed_41.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_122 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_122 = rsqrt(vertex_unnamed_122);
				vertex_output_1 = vertex_unnamed_122.xxx * vertex_unnamed_41.xyz;
				vertex_output_2 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[3] * vertex_input_0.wwww) + vertex_unnamed_9;
				vertex_output_3 = vertex_input_2;
				vertex_unnamed_41 = vertex_unnamed_9.yyyy * unity_WorldToLight__array[1];
				vertex_unnamed_41 = (unity_WorldToLight__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_41;
				vertex_unnamed_41 = (unity_WorldToLight__array[2] * vertex_unnamed_9.zzzz) + vertex_unnamed_41;
				vertex_output_4 = (unity_WorldToLight__array[3] * vertex_unnamed_9.wwww) + vertex_unnamed_41;
				vertex_output_5 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

				unity_WorldToLight__array[0] = float4(unity_WorldToLight[0][0], unity_WorldToLight[1][0], unity_WorldToLight[2][0], unity_WorldToLight[3][0]);
				unity_WorldToLight__array[1] = float4(unity_WorldToLight[0][1], unity_WorldToLight[1][1], unity_WorldToLight[2][1], unity_WorldToLight[3][1]);
				unity_WorldToLight__array[2] = float4(unity_WorldToLight[0][2], unity_WorldToLight[1][2], unity_WorldToLight[2][2], unity_WorldToLight[3][2]);
				unity_WorldToLight__array[3] = float4(unity_WorldToLight[0][3], unity_WorldToLight[1][3], unity_WorldToLight[2][3], unity_WorldToLight[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float fragment_input_2;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float fragment_input_2 : TEXCOORD4; // vs_TEXCOORD4
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_61;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_61 = fragment_input_2;
				fragment_unnamed_61 = clamp(fragment_unnamed_61, 0.0f, 1.0f);
				float3 fragment_unnamed_73 = fragment_unnamed_9 * fragment_unnamed_61.xxx;
				fragment_output_0.x = fragment_unnamed_73.x;
				fragment_output_0.y = fragment_unnamed_73.y;
				fragment_output_0.z = fragment_unnamed_73.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(FOG_EXP) && defined(SPOT) && !defined(POINT) && !defined(DIRECTIONAL) && !defined(POINT_COOKIE) && !defined(DIRECTIONAL_COOKIE) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)


			#if defined(FOG_EXP) && defined(POINT_COOKIE) && !defined(POINT) && !defined(DIRECTIONAL) && !defined(SPOT) && !defined(DIRECTIONAL_COOKIE) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_FogParams;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4x4 unity_WorldToLight; // hlslcc_mtx4x4unity_WorldToLight

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 unity_WorldToLight__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float vertex_output_0;
			static float3 vertex_input_1;
			static float3 vertex_output_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float3 vertex_output_4;
			static float4 vertex_output_5;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float vertex_output_0 : TEXCOORD4; // vs_TEXCOORD4
				float3 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float3 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD3; // vs_TEXCOORD3
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float4 vertex_unnamed_47;
			static float vertex_unnamed_122;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_unnamed_47 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_47 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_47;
				vertex_unnamed_47 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_47;
				vertex_unnamed_41 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_47;
				gl_Position = vertex_unnamed_41;
				vertex_unnamed_41.x = vertex_unnamed_41.z * unity_FogParams.y;
				vertex_output_0 = exp2(-vertex_unnamed_41.x);
				vertex_unnamed_41.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_122 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_122 = rsqrt(vertex_unnamed_122);
				vertex_output_1 = vertex_unnamed_122.xxx * vertex_unnamed_41.xyz;
				vertex_output_2 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[3] * vertex_input_0.wwww) + vertex_unnamed_9;
				vertex_output_3 = vertex_input_2;
				float3 vertex_unnamed_163 = vertex_unnamed_9.yyy * unity_WorldToLight__array[1].xyz;
				vertex_unnamed_41.x = vertex_unnamed_163.x;
				vertex_unnamed_41.y = vertex_unnamed_163.y;
				vertex_unnamed_41.z = vertex_unnamed_163.z;
				float4 vertex_unnamed_176 = vertex_unnamed_41;
				float3 vertex_unnamed_178 = (unity_WorldToLight__array[0].xyz * vertex_unnamed_9.xxx) + vertex_unnamed_176.xyz;
				vertex_unnamed_41.x = vertex_unnamed_178.x;
				vertex_unnamed_41.y = vertex_unnamed_178.y;
				vertex_unnamed_41.z = vertex_unnamed_178.z;
				float4 vertex_unnamed_188 = vertex_unnamed_9;
				float3 vertex_unnamed_193 = (unity_WorldToLight__array[2].xyz * vertex_unnamed_188.zzz) + vertex_unnamed_41.xyz;
				vertex_unnamed_9.x = vertex_unnamed_193.x;
				vertex_unnamed_9.y = vertex_unnamed_193.y;
				vertex_unnamed_9.z = vertex_unnamed_193.z;
				vertex_output_4 = (unity_WorldToLight__array[3].xyz * vertex_unnamed_9.www) + vertex_unnamed_9.xyz;
				vertex_output_5 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

				unity_WorldToLight__array[0] = float4(unity_WorldToLight[0][0], unity_WorldToLight[1][0], unity_WorldToLight[2][0], unity_WorldToLight[3][0]);
				unity_WorldToLight__array[1] = float4(unity_WorldToLight[0][1], unity_WorldToLight[1][1], unity_WorldToLight[2][1], unity_WorldToLight[3][1]);
				unity_WorldToLight__array[2] = float4(unity_WorldToLight[0][2], unity_WorldToLight[1][2], unity_WorldToLight[2][2], unity_WorldToLight[3][2]);
				unity_WorldToLight__array[3] = float4(unity_WorldToLight[0][3], unity_WorldToLight[1][3], unity_WorldToLight[2][3], unity_WorldToLight[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float fragment_input_2;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float fragment_input_2 : TEXCOORD4; // vs_TEXCOORD4
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_61;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_61 = fragment_input_2;
				fragment_unnamed_61 = clamp(fragment_unnamed_61, 0.0f, 1.0f);
				float3 fragment_unnamed_73 = fragment_unnamed_9 * fragment_unnamed_61.xxx;
				fragment_output_0.x = fragment_unnamed_73.x;
				fragment_output_0.y = fragment_unnamed_73.y;
				fragment_output_0.z = fragment_unnamed_73.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(FOG_EXP) && defined(POINT_COOKIE) && !defined(POINT) && !defined(DIRECTIONAL) && !defined(SPOT) && !defined(DIRECTIONAL_COOKIE) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)


			#if defined(DIRECTIONAL_COOKIE) && defined(FOG_EXP) && !defined(POINT) && !defined(DIRECTIONAL) && !defined(SPOT) && !defined(POINT_COOKIE) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_FogParams;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4x4 unity_WorldToLight; // hlslcc_mtx4x4unity_WorldToLight

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 unity_WorldToLight__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float vertex_output_0;
			static float3 vertex_input_1;
			static float3 vertex_output_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float2 vertex_output_4;
			static float4 vertex_output_5;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float vertex_output_0 : TEXCOORD4; // vs_TEXCOORD4
				float3 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float2 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD3; // vs_TEXCOORD3
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float4 vertex_unnamed_47;
			static float vertex_unnamed_122;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_unnamed_47 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_47 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_47;
				vertex_unnamed_47 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_47;
				vertex_unnamed_41 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_47;
				gl_Position = vertex_unnamed_41;
				vertex_unnamed_41.x = vertex_unnamed_41.z * unity_FogParams.y;
				vertex_output_0 = exp2(-vertex_unnamed_41.x);
				vertex_unnamed_41.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_122 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_122 = rsqrt(vertex_unnamed_122);
				vertex_output_1 = vertex_unnamed_122.xxx * vertex_unnamed_41.xyz;
				vertex_output_2 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[3] * vertex_input_0.wwww) + vertex_unnamed_9;
				vertex_output_3 = vertex_input_2;
				float2 vertex_unnamed_164 = vertex_unnamed_9.yy * unity_WorldToLight__array[1].xy;
				vertex_unnamed_41.x = vertex_unnamed_164.x;
				vertex_unnamed_41.y = vertex_unnamed_164.y;
				float4 vertex_unnamed_172 = vertex_unnamed_9;
				float2 vertex_unnamed_177 = (unity_WorldToLight__array[0].xy * vertex_unnamed_172.xx) + vertex_unnamed_41.xy;
				vertex_unnamed_9.x = vertex_unnamed_177.x;
				vertex_unnamed_9.y = vertex_unnamed_177.y;
				float4 vertex_unnamed_185 = vertex_unnamed_9;
				float4 vertex_unnamed_188 = vertex_unnamed_9;
				float2 vertex_unnamed_190 = (unity_WorldToLight__array[2].xy * vertex_unnamed_185.zz) + vertex_unnamed_188.xy;
				vertex_unnamed_9.x = vertex_unnamed_190.x;
				vertex_unnamed_9.y = vertex_unnamed_190.y;
				vertex_output_4 = (unity_WorldToLight__array[3].xy * vertex_unnamed_9.ww) + vertex_unnamed_9.xy;
				vertex_output_5 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

				unity_WorldToLight__array[0] = float4(unity_WorldToLight[0][0], unity_WorldToLight[1][0], unity_WorldToLight[2][0], unity_WorldToLight[3][0]);
				unity_WorldToLight__array[1] = float4(unity_WorldToLight[0][1], unity_WorldToLight[1][1], unity_WorldToLight[2][1], unity_WorldToLight[3][1]);
				unity_WorldToLight__array[2] = float4(unity_WorldToLight[0][2], unity_WorldToLight[1][2], unity_WorldToLight[2][2], unity_WorldToLight[3][2]);
				unity_WorldToLight__array[3] = float4(unity_WorldToLight[0][3], unity_WorldToLight[1][3], unity_WorldToLight[2][3], unity_WorldToLight[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float fragment_input_2;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float fragment_input_2 : TEXCOORD4; // vs_TEXCOORD4
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_61;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_61 = fragment_input_2;
				fragment_unnamed_61 = clamp(fragment_unnamed_61, 0.0f, 1.0f);
				float3 fragment_unnamed_73 = fragment_unnamed_9 * fragment_unnamed_61.xxx;
				fragment_output_0.x = fragment_unnamed_73.x;
				fragment_output_0.y = fragment_unnamed_73.y;
				fragment_output_0.z = fragment_unnamed_73.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL_COOKIE) && defined(FOG_EXP) && !defined(POINT) && !defined(DIRECTIONAL) && !defined(SPOT) && !defined(POINT_COOKIE) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)


			#if defined(FOG_EXP2) && defined(POINT) && !defined(DIRECTIONAL) && !defined(SPOT) && !defined(POINT_COOKIE) && !defined(DIRECTIONAL_COOKIE) && !defined(FOG_LINEAR) && !defined(FOG_EXP)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_FogParams;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4x4 unity_WorldToLight; // hlslcc_mtx4x4unity_WorldToLight

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 unity_WorldToLight__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float vertex_output_0;
			static float3 vertex_input_1;
			static float3 vertex_output_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float3 vertex_output_4;
			static float4 vertex_output_5;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float vertex_output_0 : TEXCOORD4; // vs_TEXCOORD4
				float3 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float3 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD3; // vs_TEXCOORD3
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float4 vertex_unnamed_47;
			static float vertex_unnamed_128;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_unnamed_47 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_47 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_47;
				vertex_unnamed_47 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_47;
				vertex_unnamed_41 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_47;
				gl_Position = vertex_unnamed_41;
				vertex_unnamed_41.x = vertex_unnamed_41.z * unity_FogParams.x;
				vertex_unnamed_41.x *= (-vertex_unnamed_41.x);
				vertex_output_0 = exp2(vertex_unnamed_41.x);
				vertex_unnamed_41.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_128 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_128 = rsqrt(vertex_unnamed_128);
				vertex_output_1 = vertex_unnamed_128.xxx * vertex_unnamed_41.xyz;
				vertex_output_2 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[3] * vertex_input_0.wwww) + vertex_unnamed_9;
				vertex_output_3 = vertex_input_2;
				float3 vertex_unnamed_169 = vertex_unnamed_9.yyy * unity_WorldToLight__array[1].xyz;
				vertex_unnamed_41.x = vertex_unnamed_169.x;
				vertex_unnamed_41.y = vertex_unnamed_169.y;
				vertex_unnamed_41.z = vertex_unnamed_169.z;
				float4 vertex_unnamed_182 = vertex_unnamed_41;
				float3 vertex_unnamed_184 = (unity_WorldToLight__array[0].xyz * vertex_unnamed_9.xxx) + vertex_unnamed_182.xyz;
				vertex_unnamed_41.x = vertex_unnamed_184.x;
				vertex_unnamed_41.y = vertex_unnamed_184.y;
				vertex_unnamed_41.z = vertex_unnamed_184.z;
				float4 vertex_unnamed_194 = vertex_unnamed_9;
				float3 vertex_unnamed_199 = (unity_WorldToLight__array[2].xyz * vertex_unnamed_194.zzz) + vertex_unnamed_41.xyz;
				vertex_unnamed_9.x = vertex_unnamed_199.x;
				vertex_unnamed_9.y = vertex_unnamed_199.y;
				vertex_unnamed_9.z = vertex_unnamed_199.z;
				vertex_output_4 = (unity_WorldToLight__array[3].xyz * vertex_unnamed_9.www) + vertex_unnamed_9.xyz;
				vertex_output_5 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

				unity_WorldToLight__array[0] = float4(unity_WorldToLight[0][0], unity_WorldToLight[1][0], unity_WorldToLight[2][0], unity_WorldToLight[3][0]);
				unity_WorldToLight__array[1] = float4(unity_WorldToLight[0][1], unity_WorldToLight[1][1], unity_WorldToLight[2][1], unity_WorldToLight[3][1]);
				unity_WorldToLight__array[2] = float4(unity_WorldToLight[0][2], unity_WorldToLight[1][2], unity_WorldToLight[2][2], unity_WorldToLight[3][2]);
				unity_WorldToLight__array[3] = float4(unity_WorldToLight[0][3], unity_WorldToLight[1][3], unity_WorldToLight[2][3], unity_WorldToLight[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float fragment_input_2;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float fragment_input_2 : TEXCOORD4; // vs_TEXCOORD4
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_61;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_61 = fragment_input_2;
				fragment_unnamed_61 = clamp(fragment_unnamed_61, 0.0f, 1.0f);
				float3 fragment_unnamed_73 = fragment_unnamed_9 * fragment_unnamed_61.xxx;
				fragment_output_0.x = fragment_unnamed_73.x;
				fragment_output_0.y = fragment_unnamed_73.y;
				fragment_output_0.z = fragment_unnamed_73.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(FOG_EXP2) && defined(POINT) && !defined(DIRECTIONAL) && !defined(SPOT) && !defined(POINT_COOKIE) && !defined(DIRECTIONAL_COOKIE) && !defined(FOG_LINEAR) && !defined(FOG_EXP)


			#if defined(DIRECTIONAL) && defined(FOG_EXP2) && !defined(POINT) && !defined(SPOT) && !defined(POINT_COOKIE) && !defined(DIRECTIONAL_COOKIE) && !defined(FOG_LINEAR) && !defined(FOG_EXP)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_FogParams;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float3 vertex_output_0;
			static float vertex_output_1;
			static float3 vertex_input_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float4 vertex_output_4;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float vertex_output_1 : TEXCOORD4; // vs_TEXCOORD4
				float3 vertex_output_2 : TEXCOORD0; // vs_TEXCOORD0
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float4 vertex_output_4 : TEXCOORD3; // vs_TEXCOORD3
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float vertex_unnamed_138;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_output_0 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_9 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_9;
				gl_Position = vertex_unnamed_9;
				vertex_unnamed_9.x = vertex_unnamed_9.z * unity_FogParams.x;
				vertex_unnamed_9.x *= (-vertex_unnamed_9.x);
				vertex_output_1 = exp2(vertex_unnamed_9.x);
				vertex_unnamed_9.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_9.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_9.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_138 = dot(vertex_unnamed_9.xyz, vertex_unnamed_9.xyz);
				vertex_unnamed_138 = rsqrt(vertex_unnamed_138);
				vertex_output_2 = vertex_unnamed_138.xxx * vertex_unnamed_9.xyz;
				vertex_output_3 = vertex_input_2;
				vertex_output_4 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float fragment_input_2;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float fragment_input_2 : TEXCOORD4; // vs_TEXCOORD4
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_61;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_61 = fragment_input_2;
				fragment_unnamed_61 = clamp(fragment_unnamed_61, 0.0f, 1.0f);
				float3 fragment_unnamed_73 = fragment_unnamed_9 * fragment_unnamed_61.xxx;
				fragment_output_0.x = fragment_unnamed_73.x;
				fragment_output_0.y = fragment_unnamed_73.y;
				fragment_output_0.z = fragment_unnamed_73.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL) && defined(FOG_EXP2) && !defined(POINT) && !defined(SPOT) && !defined(POINT_COOKIE) && !defined(DIRECTIONAL_COOKIE) && !defined(FOG_LINEAR) && !defined(FOG_EXP)


			#if defined(FOG_EXP2) && defined(SPOT) && !defined(POINT) && !defined(DIRECTIONAL) && !defined(POINT_COOKIE) && !defined(DIRECTIONAL_COOKIE) && !defined(FOG_LINEAR) && !defined(FOG_EXP)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_FogParams;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4x4 unity_WorldToLight; // hlslcc_mtx4x4unity_WorldToLight

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 unity_WorldToLight__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float vertex_output_0;
			static float3 vertex_input_1;
			static float3 vertex_output_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float4 vertex_output_4;
			static float4 vertex_output_5;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float vertex_output_0 : TEXCOORD4; // vs_TEXCOORD4
				float3 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float4 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD3; // vs_TEXCOORD3
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float4 vertex_unnamed_47;
			static float vertex_unnamed_128;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_unnamed_47 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_47 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_47;
				vertex_unnamed_47 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_47;
				vertex_unnamed_41 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_47;
				gl_Position = vertex_unnamed_41;
				vertex_unnamed_41.x = vertex_unnamed_41.z * unity_FogParams.x;
				vertex_unnamed_41.x *= (-vertex_unnamed_41.x);
				vertex_output_0 = exp2(vertex_unnamed_41.x);
				vertex_unnamed_41.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_128 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_128 = rsqrt(vertex_unnamed_128);
				vertex_output_1 = vertex_unnamed_128.xxx * vertex_unnamed_41.xyz;
				vertex_output_2 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[3] * vertex_input_0.wwww) + vertex_unnamed_9;
				vertex_output_3 = vertex_input_2;
				vertex_unnamed_41 = vertex_unnamed_9.yyyy * unity_WorldToLight__array[1];
				vertex_unnamed_41 = (unity_WorldToLight__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_41;
				vertex_unnamed_41 = (unity_WorldToLight__array[2] * vertex_unnamed_9.zzzz) + vertex_unnamed_41;
				vertex_output_4 = (unity_WorldToLight__array[3] * vertex_unnamed_9.wwww) + vertex_unnamed_41;
				vertex_output_5 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

				unity_WorldToLight__array[0] = float4(unity_WorldToLight[0][0], unity_WorldToLight[1][0], unity_WorldToLight[2][0], unity_WorldToLight[3][0]);
				unity_WorldToLight__array[1] = float4(unity_WorldToLight[0][1], unity_WorldToLight[1][1], unity_WorldToLight[2][1], unity_WorldToLight[3][1]);
				unity_WorldToLight__array[2] = float4(unity_WorldToLight[0][2], unity_WorldToLight[1][2], unity_WorldToLight[2][2], unity_WorldToLight[3][2]);
				unity_WorldToLight__array[3] = float4(unity_WorldToLight[0][3], unity_WorldToLight[1][3], unity_WorldToLight[2][3], unity_WorldToLight[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float fragment_input_2;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float fragment_input_2 : TEXCOORD4; // vs_TEXCOORD4
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_61;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_61 = fragment_input_2;
				fragment_unnamed_61 = clamp(fragment_unnamed_61, 0.0f, 1.0f);
				float3 fragment_unnamed_73 = fragment_unnamed_9 * fragment_unnamed_61.xxx;
				fragment_output_0.x = fragment_unnamed_73.x;
				fragment_output_0.y = fragment_unnamed_73.y;
				fragment_output_0.z = fragment_unnamed_73.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(FOG_EXP2) && defined(SPOT) && !defined(POINT) && !defined(DIRECTIONAL) && !defined(POINT_COOKIE) && !defined(DIRECTIONAL_COOKIE) && !defined(FOG_LINEAR) && !defined(FOG_EXP)


			#if defined(FOG_EXP2) && defined(POINT_COOKIE) && !defined(POINT) && !defined(DIRECTIONAL) && !defined(SPOT) && !defined(DIRECTIONAL_COOKIE) && !defined(FOG_LINEAR) && !defined(FOG_EXP)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_FogParams;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4x4 unity_WorldToLight; // hlslcc_mtx4x4unity_WorldToLight

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 unity_WorldToLight__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float vertex_output_0;
			static float3 vertex_input_1;
			static float3 vertex_output_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float3 vertex_output_4;
			static float4 vertex_output_5;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float vertex_output_0 : TEXCOORD4; // vs_TEXCOORD4
				float3 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float3 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD3; // vs_TEXCOORD3
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float4 vertex_unnamed_47;
			static float vertex_unnamed_128;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_unnamed_47 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_47 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_47;
				vertex_unnamed_47 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_47;
				vertex_unnamed_41 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_47;
				gl_Position = vertex_unnamed_41;
				vertex_unnamed_41.x = vertex_unnamed_41.z * unity_FogParams.x;
				vertex_unnamed_41.x *= (-vertex_unnamed_41.x);
				vertex_output_0 = exp2(vertex_unnamed_41.x);
				vertex_unnamed_41.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_128 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_128 = rsqrt(vertex_unnamed_128);
				vertex_output_1 = vertex_unnamed_128.xxx * vertex_unnamed_41.xyz;
				vertex_output_2 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[3] * vertex_input_0.wwww) + vertex_unnamed_9;
				vertex_output_3 = vertex_input_2;
				float3 vertex_unnamed_169 = vertex_unnamed_9.yyy * unity_WorldToLight__array[1].xyz;
				vertex_unnamed_41.x = vertex_unnamed_169.x;
				vertex_unnamed_41.y = vertex_unnamed_169.y;
				vertex_unnamed_41.z = vertex_unnamed_169.z;
				float4 vertex_unnamed_182 = vertex_unnamed_41;
				float3 vertex_unnamed_184 = (unity_WorldToLight__array[0].xyz * vertex_unnamed_9.xxx) + vertex_unnamed_182.xyz;
				vertex_unnamed_41.x = vertex_unnamed_184.x;
				vertex_unnamed_41.y = vertex_unnamed_184.y;
				vertex_unnamed_41.z = vertex_unnamed_184.z;
				float4 vertex_unnamed_194 = vertex_unnamed_9;
				float3 vertex_unnamed_199 = (unity_WorldToLight__array[2].xyz * vertex_unnamed_194.zzz) + vertex_unnamed_41.xyz;
				vertex_unnamed_9.x = vertex_unnamed_199.x;
				vertex_unnamed_9.y = vertex_unnamed_199.y;
				vertex_unnamed_9.z = vertex_unnamed_199.z;
				vertex_output_4 = (unity_WorldToLight__array[3].xyz * vertex_unnamed_9.www) + vertex_unnamed_9.xyz;
				vertex_output_5 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

				unity_WorldToLight__array[0] = float4(unity_WorldToLight[0][0], unity_WorldToLight[1][0], unity_WorldToLight[2][0], unity_WorldToLight[3][0]);
				unity_WorldToLight__array[1] = float4(unity_WorldToLight[0][1], unity_WorldToLight[1][1], unity_WorldToLight[2][1], unity_WorldToLight[3][1]);
				unity_WorldToLight__array[2] = float4(unity_WorldToLight[0][2], unity_WorldToLight[1][2], unity_WorldToLight[2][2], unity_WorldToLight[3][2]);
				unity_WorldToLight__array[3] = float4(unity_WorldToLight[0][3], unity_WorldToLight[1][3], unity_WorldToLight[2][3], unity_WorldToLight[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float fragment_input_2;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float fragment_input_2 : TEXCOORD4; // vs_TEXCOORD4
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_61;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_61 = fragment_input_2;
				fragment_unnamed_61 = clamp(fragment_unnamed_61, 0.0f, 1.0f);
				float3 fragment_unnamed_73 = fragment_unnamed_9 * fragment_unnamed_61.xxx;
				fragment_output_0.x = fragment_unnamed_73.x;
				fragment_output_0.y = fragment_unnamed_73.y;
				fragment_output_0.z = fragment_unnamed_73.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(FOG_EXP2) && defined(POINT_COOKIE) && !defined(POINT) && !defined(DIRECTIONAL) && !defined(SPOT) && !defined(DIRECTIONAL_COOKIE) && !defined(FOG_LINEAR) && !defined(FOG_EXP)


			#if defined(DIRECTIONAL_COOKIE) && defined(FOG_EXP2) && !defined(POINT) && !defined(DIRECTIONAL) && !defined(SPOT) && !defined(POINT_COOKIE) && !defined(FOG_LINEAR) && !defined(FOG_EXP)
			#define ANY_SHADER_VARIANT_ACTIVE

			float4x4 unity_ObjectToWorld; // hlslcc_mtx4x4unity_ObjectToWorld
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_FogParams;
			float4x4 unity_WorldToObject; // hlslcc_mtx4x4unity_WorldToObject
			float4x4 unity_WorldToLight; // hlslcc_mtx4x4unity_WorldToLight

			static float4 unity_ObjectToWorld__array[4];
			static float4 unity_MatrixVP__array[4];
			static float4 unity_WorldToObject__array[4];
			static float4 unity_WorldToLight__array[4];
			static float4 gl_Position;
			static float4 vertex_input_0;
			static float vertex_output_0;
			static float3 vertex_input_1;
			static float3 vertex_output_1;
			static float3 vertex_output_2;
			static float4 vertex_output_3;
			static float4 vertex_input_2;
			static float2 vertex_output_4;
			static float4 vertex_output_5;

			struct Vertex_Stage_Input
			{
				float4 vertex_input_0 : POSITION0; // in_POSITION0
				float3 vertex_input_1 : NORMAL0; // in_NORMAL0
				float4 vertex_input_2 : COLOR0; // in_COLOR0
			};

			struct Vertex_Stage_Output
			{
				float vertex_output_0 : TEXCOORD4; // vs_TEXCOORD4
				float3 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float3 vertex_output_2 : TEXCOORD1; // vs_TEXCOORD1
				float4 vertex_output_3 : COLOR0; // vs_COLOR0
				float2 vertex_output_4 : TEXCOORD2; // vs_TEXCOORD2
				float4 vertex_output_5 : TEXCOORD3; // vs_TEXCOORD3
				float4 gl_Position : SV_Position;
			};

			static float4 vertex_unnamed_9;
			static float4 vertex_unnamed_41;
			static float4 vertex_unnamed_47;
			static float vertex_unnamed_128;

			void vert_main()
			{
				vertex_unnamed_9 = vertex_input_0.yyyy * unity_ObjectToWorld__array[1];
				vertex_unnamed_9 = (unity_ObjectToWorld__array[0] * vertex_input_0.xxxx) + vertex_unnamed_9;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[2] * vertex_input_0.zzzz) + vertex_unnamed_9;
				vertex_unnamed_41 = vertex_unnamed_9 + unity_ObjectToWorld__array[3];
				vertex_unnamed_47 = vertex_unnamed_41.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_47 = (unity_MatrixVP__array[0] * vertex_unnamed_41.xxxx) + vertex_unnamed_47;
				vertex_unnamed_47 = (unity_MatrixVP__array[2] * vertex_unnamed_41.zzzz) + vertex_unnamed_47;
				vertex_unnamed_41 = (unity_MatrixVP__array[3] * vertex_unnamed_41.wwww) + vertex_unnamed_47;
				gl_Position = vertex_unnamed_41;
				vertex_unnamed_41.x = vertex_unnamed_41.z * unity_FogParams.x;
				vertex_unnamed_41.x *= (-vertex_unnamed_41.x);
				vertex_output_0 = exp2(vertex_unnamed_41.x);
				vertex_unnamed_41.x = dot(vertex_input_1, unity_WorldToObject__array[0].xyz);
				vertex_unnamed_41.y = dot(vertex_input_1, unity_WorldToObject__array[1].xyz);
				vertex_unnamed_41.z = dot(vertex_input_1, unity_WorldToObject__array[2].xyz);
				vertex_unnamed_128 = dot(vertex_unnamed_41.xyz, vertex_unnamed_41.xyz);
				vertex_unnamed_128 = rsqrt(vertex_unnamed_128);
				vertex_output_1 = vertex_unnamed_128.xxx * vertex_unnamed_41.xyz;
				vertex_output_2 = (unity_ObjectToWorld__array[3].xyz * vertex_input_0.www) + vertex_unnamed_9.xyz;
				vertex_unnamed_9 = (unity_ObjectToWorld__array[3] * vertex_input_0.wwww) + vertex_unnamed_9;
				vertex_output_3 = vertex_input_2;
				float2 vertex_unnamed_170 = vertex_unnamed_9.yy * unity_WorldToLight__array[1].xy;
				vertex_unnamed_41.x = vertex_unnamed_170.x;
				vertex_unnamed_41.y = vertex_unnamed_170.y;
				float4 vertex_unnamed_178 = vertex_unnamed_9;
				float2 vertex_unnamed_183 = (unity_WorldToLight__array[0].xy * vertex_unnamed_178.xx) + vertex_unnamed_41.xy;
				vertex_unnamed_9.x = vertex_unnamed_183.x;
				vertex_unnamed_9.y = vertex_unnamed_183.y;
				float4 vertex_unnamed_191 = vertex_unnamed_9;
				float4 vertex_unnamed_194 = vertex_unnamed_9;
				float2 vertex_unnamed_196 = (unity_WorldToLight__array[2].xy * vertex_unnamed_191.zz) + vertex_unnamed_194.xy;
				vertex_unnamed_9.x = vertex_unnamed_196.x;
				vertex_unnamed_9.y = vertex_unnamed_196.y;
				vertex_output_4 = (unity_WorldToLight__array[3].xy * vertex_unnamed_9.ww) + vertex_unnamed_9.xy;
				vertex_output_5 = 0.0f.xxxx;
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

				unity_WorldToObject__array[0] = float4(unity_WorldToObject[0][0], unity_WorldToObject[1][0], unity_WorldToObject[2][0], unity_WorldToObject[3][0]);
				unity_WorldToObject__array[1] = float4(unity_WorldToObject[0][1], unity_WorldToObject[1][1], unity_WorldToObject[2][1], unity_WorldToObject[3][1]);
				unity_WorldToObject__array[2] = float4(unity_WorldToObject[0][2], unity_WorldToObject[1][2], unity_WorldToObject[2][2], unity_WorldToObject[3][2]);
				unity_WorldToObject__array[3] = float4(unity_WorldToObject[0][3], unity_WorldToObject[1][3], unity_WorldToObject[2][3], unity_WorldToObject[3][3]);

				unity_WorldToLight__array[0] = float4(unity_WorldToLight[0][0], unity_WorldToLight[1][0], unity_WorldToLight[2][0], unity_WorldToLight[3][0]);
				unity_WorldToLight__array[1] = float4(unity_WorldToLight[0][1], unity_WorldToLight[1][1], unity_WorldToLight[2][1], unity_WorldToLight[3][1]);
				unity_WorldToLight__array[2] = float4(unity_WorldToLight[0][2], unity_WorldToLight[1][2], unity_WorldToLight[2][2], unity_WorldToLight[3][2]);
				unity_WorldToLight__array[3] = float4(unity_WorldToLight[0][3], unity_WorldToLight[1][3], unity_WorldToLight[2][3], unity_WorldToLight[3][3]);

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
				stage_output.vertex_output_4 = vertex_output_4;
				stage_output.vertex_output_5 = vertex_output_5;
				return stage_output;
			}


			float _MinDistance;
			float _MaxDistance;
			float4 _Color;
			float4 _MaxColor;

			static float3 fragment_input_0;
			static float4 fragment_input_1;
			static float fragment_input_2;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float3 fragment_input_0 : TEXCOORD1; // vs_TEXCOORD1
				float4 fragment_input_1 : COLOR0; // vs_COLOR0
				float fragment_input_2 : TEXCOORD4; // vs_TEXCOORD4
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float3 fragment_unnamed_9;
			static float3 fragment_unnamed_25;
			static float fragment_unnamed_61;

			void frag_main()
			{
				fragment_unnamed_9.x = fragment_input_0.y + (-_MinDistance);
				fragment_unnamed_25.x = (-_MinDistance) + _MaxDistance;
				fragment_unnamed_9.x /= fragment_unnamed_25.x;
				fragment_unnamed_25 = (-_Color.xyz) + _MaxColor.xyz;
				fragment_unnamed_9 = (fragment_unnamed_9.xxx * fragment_unnamed_25) + _Color.xyz;
				fragment_unnamed_9 *= fragment_input_1.xyz;
				fragment_unnamed_61 = fragment_input_2;
				fragment_unnamed_61 = clamp(fragment_unnamed_61, 0.0f, 1.0f);
				float3 fragment_unnamed_73 = fragment_unnamed_9 * fragment_unnamed_61.xxx;
				fragment_output_0.x = fragment_unnamed_73.x;
				fragment_output_0.y = fragment_unnamed_73.y;
				fragment_output_0.z = fragment_unnamed_73.z;
				fragment_output_0.w = 1.0f;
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

			#endif // defined(DIRECTIONAL_COOKIE) && defined(FOG_EXP2) && !defined(POINT) && !defined(DIRECTIONAL) && !defined(SPOT) && !defined(POINT_COOKIE) && !defined(FOG_LINEAR) && !defined(FOG_EXP)


			// Fallback Shader Code
			#ifndef ANY_SHADER_VARIANT_ACTIVE

			// https://docs.unity3d.com/Manual/SL-UnityShaderVariables.html
			float4x4 unity_MatrixMVP;

			struct Vertex_Stage_Input
			{
				float3 pos : POSITION;
			};

			struct Vertex_Stage_Output
			{
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.pos = mul(unity_MatrixMVP, float4(input.pos, 1.0));
				return output;
			}

			float4 frag(Vertex_Stage_Output input) : SV_TARGET
			{
				// Output solid grey color (e.g., 50% grey)
				return float4(0.5, 0.5, 0.5, 1.0); // RGBA
			}

			#endif // !ANY_SHADER_VARIANT_ACTIVE


			ENDHLSL
		}
	}
	FallBack "Diffuse"
}
