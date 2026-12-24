Shader "Custom/GrassShaderOptimized"
{
	Properties
	{
		_MainTex ("Texture", 2D) = "white" {}
		_Cutoff ("Alpha Cutoff", Range(0, 1)) = 0.5
		_BottomColor ("Bottom Color", Color) = (0.1,0.5,0.1,1)
		_TopColor ("Top Color", Color) = (0.5,1,0.5,1)
		_WindStrength ("Wind Strength", Range(0, 1)) = 0.2
		_WindSpeed ("Wind Speed", Range(0, 10)) = 2
		_WindFrequency ("Wind Frequency", Range(0, 10)) = 1.5
		_RenderDistance ("Render Distance", Float) = 100
		_PlayerPos ("Player Position", Vector) = (0,0,0,0)
	}
	SubShader
	{
		Tags { "QUEUE" = "AlphaTest" "RenderType" = "TransparentCutout" }
		Pass
		{
			Tags { "QUEUE" = "AlphaTest" "RenderType" = "TransparentCutout" }
			Blend SrcAlpha OneMinusSrcAlpha
			Cull Off
			Fog
			{
				Color [unity_FogColor]
				Density [unity_FogDensity]
				Range [unity_FogStart], [unity_FogEnd]
			}
			GpuProgramID 34668

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag
			#pragma shader_feature FOG_EXP
			#pragma shader_feature FOG_EXP2
			#pragma shader_feature FOG_LINEAR
			#pragma multi_compile_instancing


			#if !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2) && !defined(INSTANCING_ON)
			#define ANY_SHADER_VARIANT_ACTIVE

			float3 _PlayerPos;
			float _RenderDistance;
			float4 _Time;
			float _WindSpeed;
			float _WindFrequency;
			float _WindStrength;
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP

			static float4 unity_MatrixVP__array[4];
			struct _GrassBuffer_type
			{
				uint value[16];
			};

			ByteAddressBuffer vertex_unnamed_17;

			static float4 gl_Position;
			static int gl_InstanceID;
			static float3 vertex_input_0;
			static float3 vertex_output_0;
			static float2 vertex_output_1;
			static float vertex_output_2;
			static float2 vertex_input_1;

			struct Vertex_Stage_Input
			{
				float3 vertex_input_0 : POSITION0; // in_POSITION0
				float2 vertex_input_1 : TEXCOORD0; // in_TEXCOORD0
				uint gl_InstanceID : SV_InstanceID;
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float2 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float vertex_output_2 : TEXCOORD2; // vs_TEXCOORD2
				float4 gl_Position : SV_Position;
			};

			static float3 vertex_unnamed_9;
			static float4 vertex_unnamed_40;
			static float3 vertex_unnamed_67;
			static float4 vertex_unnamed_84;
			static float4 vertex_unnamed_108;
			static float4 vertex_unnamed_121;
			static float4 vertex_unnamed_137;
			static bool vertex_unnamed_179;
			static float4 phase0_Output0_0;
			static float vertex_unnamed_229;
			static float vertex_unnamed_276;

			void vert_main()
			{
				vertex_unnamed_9 = float3(asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 0)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 4)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 8)));
				float3 vertex_unnamed_56 = float3(asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 16)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 20)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 24)));
				vertex_unnamed_40.x = vertex_unnamed_56.x;
				vertex_unnamed_40.y = vertex_unnamed_56.y;
				vertex_unnamed_40.z = vertex_unnamed_56.z;
				vertex_unnamed_67 = float3(asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 32)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 36)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 40)));
				float3 vertex_unnamed_100 = float3(asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 48)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 56)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 52)));
				vertex_unnamed_84.x = vertex_unnamed_100.x;
				vertex_unnamed_84.y = vertex_unnamed_100.y;
				vertex_unnamed_84.w = vertex_unnamed_100.z;
				vertex_unnamed_108.x = vertex_unnamed_9.x;
				vertex_unnamed_108.y = vertex_unnamed_40.x;
				vertex_unnamed_108.z = vertex_unnamed_67.x;
				vertex_unnamed_108.w = vertex_unnamed_84.x;
				vertex_unnamed_121.x = vertex_input_0.x;
				vertex_unnamed_121.y = vertex_input_0.y;
				vertex_unnamed_121.z = vertex_input_0.z;
				vertex_unnamed_121.w = 1.0f;
				vertex_unnamed_108.x = dot(vertex_unnamed_108, vertex_unnamed_121);
				vertex_unnamed_137.x = vertex_unnamed_9.z;
				vertex_unnamed_137.y = vertex_unnamed_40.z;
				vertex_unnamed_137.z = vertex_unnamed_67.z;
				vertex_unnamed_137.w = vertex_unnamed_84.y;
				vertex_unnamed_108.z = dot(vertex_unnamed_137, vertex_unnamed_121);
				float2 vertex_unnamed_162 = vertex_unnamed_108.xz + (-_PlayerPos.xz);
				vertex_unnamed_9.x = vertex_unnamed_162.x;
				vertex_unnamed_9.z = vertex_unnamed_162.y;
				vertex_unnamed_9.x = dot(vertex_unnamed_9.xz, vertex_unnamed_9.xz);
				vertex_unnamed_9.x = sqrt(vertex_unnamed_9.x);
				vertex_unnamed_179 = _RenderDistance < vertex_unnamed_9.x;
				if (vertex_unnamed_179)
				{
					gl_Position = 0.0f.xxxx;
					phase0_Output0_0.x = 0.0f;
					phase0_Output0_0.y = 0.0f;
					phase0_Output0_0.z = 0.0f;
					vertex_output_0 = 0.0f.xxx;
					vertex_output_1 = phase0_Output0_0.xy;
					vertex_output_2 = phase0_Output0_0.z;
					return;
				}
				vertex_unnamed_84.x = vertex_unnamed_9.y;
				vertex_unnamed_84.y = vertex_unnamed_40.y;
				vertex_unnamed_84.z = vertex_unnamed_67.y;
				vertex_unnamed_9.y = dot(vertex_unnamed_84, vertex_unnamed_121);
				vertex_unnamed_229 = _Time.y * _WindSpeed;
				float2 vertex_unnamed_245 = (vertex_unnamed_108.xz * _WindFrequency.xx) + vertex_unnamed_229.xx;
				vertex_unnamed_40.x = vertex_unnamed_245.x;
				vertex_unnamed_40.y = vertex_unnamed_245.y;
				vertex_unnamed_229 = sin(vertex_unnamed_40.x);
				vertex_unnamed_40.x = cos(vertex_unnamed_40.y);
				vertex_unnamed_229 *= vertex_unnamed_40.x;
				vertex_unnamed_40.x = vertex_input_0.y + (-0.300000011920928955078125f);
				vertex_unnamed_40.x *= 1.4285714626312255859375f;
				vertex_unnamed_40.x = clamp(vertex_unnamed_40.x, 0.0f, 1.0f);
				vertex_unnamed_276 = (vertex_unnamed_40.x * (-2.0f)) + 3.0f;
				vertex_unnamed_40.x *= vertex_unnamed_40.x;
				vertex_unnamed_40.x *= vertex_unnamed_276;
				vertex_unnamed_229 *= _WindStrength;
				float2 vertex_unnamed_305 = (vertex_unnamed_229.xx * vertex_unnamed_40.xx) + vertex_unnamed_108.xz;
				vertex_unnamed_9.x = vertex_unnamed_305.x;
				vertex_unnamed_9.z = vertex_unnamed_305.y;
				vertex_unnamed_40 = vertex_unnamed_9.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_40 = (unity_MatrixVP__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_40;
				vertex_unnamed_40 = (unity_MatrixVP__array[2] * vertex_unnamed_9.zzzz) + vertex_unnamed_40;
				gl_Position = vertex_unnamed_40 + unity_MatrixVP__array[3];
				phase0_Output0_0.x = vertex_input_1.x;
				phase0_Output0_0.y = vertex_input_1.y;
				phase0_Output0_0.z = vertex_input_0.y;
				vertex_output_0 = vertex_unnamed_9;
				vertex_output_1 = phase0_Output0_0.xy;
				vertex_output_2 = phase0_Output0_0.z;
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				unity_MatrixVP__array[0] = float4(unity_MatrixVP[0][0], unity_MatrixVP[1][0], unity_MatrixVP[2][0], unity_MatrixVP[3][0]);
				unity_MatrixVP__array[1] = float4(unity_MatrixVP[0][1], unity_MatrixVP[1][1], unity_MatrixVP[2][1], unity_MatrixVP[3][1]);
				unity_MatrixVP__array[2] = float4(unity_MatrixVP[0][2], unity_MatrixVP[1][2], unity_MatrixVP[2][2], unity_MatrixVP[3][2]);
				unity_MatrixVP__array[3] = float4(unity_MatrixVP[0][3], unity_MatrixVP[1][3], unity_MatrixVP[2][3], unity_MatrixVP[3][3]);

				gl_InstanceID = int(stage_input.gl_InstanceID);
				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				stage_output.vertex_output_2 = vertex_output_2;
				return stage_output;
			}


			float _Cutoff;
			float4 _BottomColor;
			float4 _TopColor;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float2 fragment_input_0;
			static float fragment_input_1;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float fragment_input_1 : TEXCOORD2; // vs_TEXCOORD2
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float3 fragment_unnamed_22;
			static bool fragment_unnamed_37;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_22.x = fragment_unnamed_9.w + (-_Cutoff);
				fragment_unnamed_37 = fragment_unnamed_22.x < 0.0f;
				if ((int(fragment_unnamed_37) * (-1)) != 0)
				{
					discard;
				}
				fragment_unnamed_22 = (-_BottomColor.xyz) + _TopColor.xyz;
				fragment_unnamed_22 = (fragment_input_1.xxx * fragment_unnamed_22) + _BottomColor.xyz;
				float3 fragment_unnamed_76 = fragment_unnamed_9.xyz * fragment_unnamed_22;
				fragment_output_0.x = fragment_unnamed_76.x;
				fragment_output_0.y = fragment_unnamed_76.y;
				fragment_output_0.z = fragment_unnamed_76.z;
				fragment_output_0.w = fragment_unnamed_9.w;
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

			#endif // !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2) && !defined(INSTANCING_ON)


			#if defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2) && !defined(INSTANCING_ON)
			#define ANY_SHADER_VARIANT_ACTIVE

			float3 _PlayerPos;
			float _RenderDistance;
			float4 unity_FogParams;
			float4 _Time;
			float _WindSpeed;
			float _WindFrequency;
			float _WindStrength;
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP

			static float4 unity_MatrixVP__array[4];
			struct _GrassBuffer_type
			{
				uint value[16];
			};

			ByteAddressBuffer vertex_unnamed_17;

			static float4 gl_Position;
			static int gl_InstanceID;
			static float3 vertex_input_0;
			static float3 vertex_output_0;
			static float2 vertex_output_1;
			static float vertex_output_2;
			static float vertex_output_3;
			static float2 vertex_input_1;

			struct Vertex_Stage_Input
			{
				float3 vertex_input_0 : POSITION0; // in_POSITION0
				float2 vertex_input_1 : TEXCOORD0; // in_TEXCOORD0
				uint gl_InstanceID : SV_InstanceID;
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float2 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float vertex_output_2 : TEXCOORD2; // vs_TEXCOORD2
				float vertex_output_3 : TEXCOORD3; // vs_TEXCOORD3
				float4 gl_Position : SV_Position;
			};

			static float3 vertex_unnamed_9;
			static float4 vertex_unnamed_40;
			static float3 vertex_unnamed_67;
			static float4 vertex_unnamed_84;
			static float4 vertex_unnamed_108;
			static float4 vertex_unnamed_121;
			static float4 vertex_unnamed_137;
			static bool vertex_unnamed_179;
			static float4 phase0_Output0_0;
			static float vertex_unnamed_237;
			static float vertex_unnamed_283;

			void vert_main()
			{
				vertex_unnamed_9 = float3(asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 0)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 4)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 8)));
				float3 vertex_unnamed_56 = float3(asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 16)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 20)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 24)));
				vertex_unnamed_40.x = vertex_unnamed_56.x;
				vertex_unnamed_40.y = vertex_unnamed_56.y;
				vertex_unnamed_40.z = vertex_unnamed_56.z;
				vertex_unnamed_67 = float3(asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 32)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 36)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 40)));
				float3 vertex_unnamed_100 = float3(asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 48)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 56)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 52)));
				vertex_unnamed_84.x = vertex_unnamed_100.x;
				vertex_unnamed_84.y = vertex_unnamed_100.y;
				vertex_unnamed_84.w = vertex_unnamed_100.z;
				vertex_unnamed_108.x = vertex_unnamed_9.x;
				vertex_unnamed_108.y = vertex_unnamed_40.x;
				vertex_unnamed_108.z = vertex_unnamed_67.x;
				vertex_unnamed_108.w = vertex_unnamed_84.x;
				vertex_unnamed_121.x = vertex_input_0.x;
				vertex_unnamed_121.y = vertex_input_0.y;
				vertex_unnamed_121.z = vertex_input_0.z;
				vertex_unnamed_121.w = 1.0f;
				vertex_unnamed_108.x = dot(vertex_unnamed_108, vertex_unnamed_121);
				vertex_unnamed_137.x = vertex_unnamed_9.z;
				vertex_unnamed_137.y = vertex_unnamed_40.z;
				vertex_unnamed_137.z = vertex_unnamed_67.z;
				vertex_unnamed_137.w = vertex_unnamed_84.y;
				vertex_unnamed_108.z = dot(vertex_unnamed_137, vertex_unnamed_121);
				float2 vertex_unnamed_162 = vertex_unnamed_108.xz + (-_PlayerPos.xz);
				vertex_unnamed_9.x = vertex_unnamed_162.x;
				vertex_unnamed_9.z = vertex_unnamed_162.y;
				vertex_unnamed_9.x = dot(vertex_unnamed_9.xz, vertex_unnamed_9.xz);
				vertex_unnamed_9.x = sqrt(vertex_unnamed_9.x);
				vertex_unnamed_179 = _RenderDistance < vertex_unnamed_9.x;
				if (vertex_unnamed_179)
				{
					phase0_Output0_0.x = 0.0f;
					phase0_Output0_0.y = 0.0f;
					phase0_Output0_0.z = 0.0f;
					phase0_Output0_0.w = unity_FogParams.w;
					gl_Position = 0.0f.xxxx;
					vertex_output_0 = 0.0f.xxx;
					vertex_output_1 = phase0_Output0_0.xy;
					vertex_output_2 = phase0_Output0_0.z;
					vertex_output_3 = phase0_Output0_0.w;
					return;
				}
				vertex_unnamed_84.x = vertex_unnamed_9.y;
				vertex_unnamed_84.y = vertex_unnamed_40.y;
				vertex_unnamed_84.z = vertex_unnamed_67.y;
				vertex_unnamed_9.y = dot(vertex_unnamed_84, vertex_unnamed_121);
				vertex_unnamed_237 = _Time.y * _WindSpeed;
				float2 vertex_unnamed_252 = (vertex_unnamed_108.xz * _WindFrequency.xx) + vertex_unnamed_237.xx;
				vertex_unnamed_40.x = vertex_unnamed_252.x;
				vertex_unnamed_40.y = vertex_unnamed_252.y;
				vertex_unnamed_237 = sin(vertex_unnamed_40.x);
				vertex_unnamed_40.x = cos(vertex_unnamed_40.y);
				vertex_unnamed_237 *= vertex_unnamed_40.x;
				vertex_unnamed_40.x = vertex_input_0.y + (-0.300000011920928955078125f);
				vertex_unnamed_40.x *= 1.4285714626312255859375f;
				vertex_unnamed_40.x = clamp(vertex_unnamed_40.x, 0.0f, 1.0f);
				vertex_unnamed_283 = (vertex_unnamed_40.x * (-2.0f)) + 3.0f;
				vertex_unnamed_40.x *= vertex_unnamed_40.x;
				vertex_unnamed_40.x *= vertex_unnamed_283;
				vertex_unnamed_237 *= _WindStrength;
				float2 vertex_unnamed_312 = (vertex_unnamed_237.xx * vertex_unnamed_40.xx) + vertex_unnamed_108.xz;
				vertex_unnamed_9.x = vertex_unnamed_312.x;
				vertex_unnamed_9.z = vertex_unnamed_312.y;
				vertex_unnamed_40 = vertex_unnamed_9.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_40 = (unity_MatrixVP__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_40;
				vertex_unnamed_40 = (unity_MatrixVP__array[2] * vertex_unnamed_9.zzzz) + vertex_unnamed_40;
				vertex_unnamed_40 += unity_MatrixVP__array[3];
				phase0_Output0_0.w = (vertex_unnamed_40.z * unity_FogParams.z) + unity_FogParams.w;
				phase0_Output0_0.x = vertex_input_1.x;
				phase0_Output0_0.y = vertex_input_1.y;
				phase0_Output0_0.z = vertex_input_0.y;
				gl_Position = vertex_unnamed_40;
				vertex_output_0 = vertex_unnamed_9;
				vertex_output_1 = phase0_Output0_0.xy;
				vertex_output_2 = phase0_Output0_0.z;
				vertex_output_3 = phase0_Output0_0.w;
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				unity_MatrixVP__array[0] = float4(unity_MatrixVP[0][0], unity_MatrixVP[1][0], unity_MatrixVP[2][0], unity_MatrixVP[3][0]);
				unity_MatrixVP__array[1] = float4(unity_MatrixVP[0][1], unity_MatrixVP[1][1], unity_MatrixVP[2][1], unity_MatrixVP[3][1]);
				unity_MatrixVP__array[2] = float4(unity_MatrixVP[0][2], unity_MatrixVP[1][2], unity_MatrixVP[2][2], unity_MatrixVP[3][2]);
				unity_MatrixVP__array[3] = float4(unity_MatrixVP[0][3], unity_MatrixVP[1][3], unity_MatrixVP[2][3], unity_MatrixVP[3][3]);

				gl_InstanceID = int(stage_input.gl_InstanceID);
				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				stage_output.vertex_output_2 = vertex_output_2;
				stage_output.vertex_output_3 = vertex_output_3;
				return stage_output;
			}


			float _Cutoff;
			float4 _BottomColor;
			float4 _TopColor;
			float4 unity_FogColor;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float2 fragment_input_0;
			static float fragment_input_1;
			static float4 fragment_output_0;
			static float fragment_input_2;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float fragment_input_1 : TEXCOORD2; // vs_TEXCOORD2
				float fragment_input_2 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float3 fragment_unnamed_22;
			static bool fragment_unnamed_37;
			static float fragment_unnamed_94;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_22.x = fragment_unnamed_9.w + (-_Cutoff);
				fragment_unnamed_37 = fragment_unnamed_22.x < 0.0f;
				if ((int(fragment_unnamed_37) * (-1)) != 0)
				{
					discard;
				}
				fragment_unnamed_22 = (-_BottomColor.xyz) + _TopColor.xyz;
				fragment_unnamed_22 = (fragment_input_1.xxx * fragment_unnamed_22) + _BottomColor.xyz;
				float4 fragment_unnamed_71 = fragment_unnamed_9;
				float3 fragment_unnamed_79 = (fragment_unnamed_71.xyz * fragment_unnamed_22) + (-unity_FogColor.xyz);
				fragment_unnamed_9.x = fragment_unnamed_79.x;
				fragment_unnamed_9.y = fragment_unnamed_79.y;
				fragment_unnamed_9.z = fragment_unnamed_79.z;
				fragment_output_0.w = fragment_unnamed_9.w;
				fragment_unnamed_94 = fragment_input_2;
				fragment_unnamed_94 = clamp(fragment_unnamed_94, 0.0f, 1.0f);
				float3 fragment_unnamed_107 = (fragment_unnamed_94.xxx * fragment_unnamed_9.xyz) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_107.x;
				fragment_output_0.y = fragment_unnamed_107.y;
				fragment_output_0.z = fragment_unnamed_107.z;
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

			#endif // defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2) && !defined(INSTANCING_ON)


			#if defined(FOG_EXP) && !defined(FOG_LINEAR) && !defined(FOG_EXP2) && !defined(INSTANCING_ON)
			#define ANY_SHADER_VARIANT_ACTIVE

			float3 _PlayerPos;
			float _RenderDistance;
			float4 _Time;
			float _WindSpeed;
			float _WindFrequency;
			float _WindStrength;
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_FogParams;

			static float4 unity_MatrixVP__array[4];
			struct _GrassBuffer_type
			{
				uint value[16];
			};

			ByteAddressBuffer vertex_unnamed_17;

			static float4 gl_Position;
			static int gl_InstanceID;
			static float3 vertex_input_0;
			static float3 vertex_output_0;
			static float2 vertex_output_1;
			static float vertex_output_2;
			static float vertex_output_3;
			static float2 vertex_input_1;

			struct Vertex_Stage_Input
			{
				float3 vertex_input_0 : POSITION0; // in_POSITION0
				float2 vertex_input_1 : TEXCOORD0; // in_TEXCOORD0
				uint gl_InstanceID : SV_InstanceID;
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float2 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float vertex_output_2 : TEXCOORD2; // vs_TEXCOORD2
				float vertex_output_3 : TEXCOORD3; // vs_TEXCOORD3
				float4 gl_Position : SV_Position;
			};

			static float3 vertex_unnamed_9;
			static float4 vertex_unnamed_40;
			static float3 vertex_unnamed_67;
			static float4 vertex_unnamed_84;
			static float4 vertex_unnamed_108;
			static float4 vertex_unnamed_121;
			static float4 vertex_unnamed_137;
			static bool vertex_unnamed_179;
			static float4 phase0_Output0_0;
			static float vertex_unnamed_227;
			static float vertex_unnamed_274;

			void vert_main()
			{
				vertex_unnamed_9 = float3(asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 0)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 4)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 8)));
				float3 vertex_unnamed_56 = float3(asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 16)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 20)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 24)));
				vertex_unnamed_40.x = vertex_unnamed_56.x;
				vertex_unnamed_40.y = vertex_unnamed_56.y;
				vertex_unnamed_40.z = vertex_unnamed_56.z;
				vertex_unnamed_67 = float3(asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 32)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 36)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 40)));
				float3 vertex_unnamed_100 = float3(asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 48)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 56)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 52)));
				vertex_unnamed_84.x = vertex_unnamed_100.x;
				vertex_unnamed_84.y = vertex_unnamed_100.y;
				vertex_unnamed_84.w = vertex_unnamed_100.z;
				vertex_unnamed_108.x = vertex_unnamed_9.x;
				vertex_unnamed_108.y = vertex_unnamed_40.x;
				vertex_unnamed_108.z = vertex_unnamed_67.x;
				vertex_unnamed_108.w = vertex_unnamed_84.x;
				vertex_unnamed_121.x = vertex_input_0.x;
				vertex_unnamed_121.y = vertex_input_0.y;
				vertex_unnamed_121.z = vertex_input_0.z;
				vertex_unnamed_121.w = 1.0f;
				vertex_unnamed_108.x = dot(vertex_unnamed_108, vertex_unnamed_121);
				vertex_unnamed_137.x = vertex_unnamed_9.z;
				vertex_unnamed_137.y = vertex_unnamed_40.z;
				vertex_unnamed_137.z = vertex_unnamed_67.z;
				vertex_unnamed_137.w = vertex_unnamed_84.y;
				vertex_unnamed_108.z = dot(vertex_unnamed_137, vertex_unnamed_121);
				float2 vertex_unnamed_162 = vertex_unnamed_108.xz + (-_PlayerPos.xz);
				vertex_unnamed_9.x = vertex_unnamed_162.x;
				vertex_unnamed_9.z = vertex_unnamed_162.y;
				vertex_unnamed_9.x = dot(vertex_unnamed_9.xz, vertex_unnamed_9.xz);
				vertex_unnamed_9.x = sqrt(vertex_unnamed_9.x);
				vertex_unnamed_179 = _RenderDistance < vertex_unnamed_9.x;
				if (vertex_unnamed_179)
				{
					phase0_Output0_0 = float4(0.0f, 0.0f, 0.0f, 1.0f);
					gl_Position = 0.0f.xxxx;
					vertex_output_0 = 0.0f.xxx;
					vertex_output_1 = phase0_Output0_0.xy;
					vertex_output_2 = phase0_Output0_0.z;
					vertex_output_3 = phase0_Output0_0.w;
					return;
				}
				vertex_unnamed_84.x = vertex_unnamed_9.y;
				vertex_unnamed_84.y = vertex_unnamed_40.y;
				vertex_unnamed_84.z = vertex_unnamed_67.y;
				vertex_unnamed_9.y = dot(vertex_unnamed_84, vertex_unnamed_121);
				vertex_unnamed_227 = _Time.y * _WindSpeed;
				float2 vertex_unnamed_243 = (vertex_unnamed_108.xz * _WindFrequency.xx) + vertex_unnamed_227.xx;
				vertex_unnamed_40.x = vertex_unnamed_243.x;
				vertex_unnamed_40.y = vertex_unnamed_243.y;
				vertex_unnamed_227 = sin(vertex_unnamed_40.x);
				vertex_unnamed_40.x = cos(vertex_unnamed_40.y);
				vertex_unnamed_227 *= vertex_unnamed_40.x;
				vertex_unnamed_40.x = vertex_input_0.y + (-0.300000011920928955078125f);
				vertex_unnamed_40.x *= 1.4285714626312255859375f;
				vertex_unnamed_40.x = clamp(vertex_unnamed_40.x, 0.0f, 1.0f);
				vertex_unnamed_274 = (vertex_unnamed_40.x * (-2.0f)) + 3.0f;
				vertex_unnamed_40.x *= vertex_unnamed_40.x;
				vertex_unnamed_40.x *= vertex_unnamed_274;
				vertex_unnamed_227 *= _WindStrength;
				float2 vertex_unnamed_303 = (vertex_unnamed_227.xx * vertex_unnamed_40.xx) + vertex_unnamed_108.xz;
				vertex_unnamed_9.x = vertex_unnamed_303.x;
				vertex_unnamed_9.z = vertex_unnamed_303.y;
				vertex_unnamed_40 = vertex_unnamed_9.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_40 = (unity_MatrixVP__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_40;
				vertex_unnamed_40 = (unity_MatrixVP__array[2] * vertex_unnamed_9.zzzz) + vertex_unnamed_40;
				vertex_unnamed_40 += unity_MatrixVP__array[3];
				vertex_unnamed_227 = vertex_unnamed_40.z * unity_FogParams.y;
				phase0_Output0_0.w = exp2(-vertex_unnamed_227);
				phase0_Output0_0.x = vertex_input_1.x;
				phase0_Output0_0.y = vertex_input_1.y;
				phase0_Output0_0.z = vertex_input_0.y;
				gl_Position = vertex_unnamed_40;
				vertex_output_0 = vertex_unnamed_9;
				vertex_output_1 = phase0_Output0_0.xy;
				vertex_output_2 = phase0_Output0_0.z;
				vertex_output_3 = phase0_Output0_0.w;
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				unity_MatrixVP__array[0] = float4(unity_MatrixVP[0][0], unity_MatrixVP[1][0], unity_MatrixVP[2][0], unity_MatrixVP[3][0]);
				unity_MatrixVP__array[1] = float4(unity_MatrixVP[0][1], unity_MatrixVP[1][1], unity_MatrixVP[2][1], unity_MatrixVP[3][1]);
				unity_MatrixVP__array[2] = float4(unity_MatrixVP[0][2], unity_MatrixVP[1][2], unity_MatrixVP[2][2], unity_MatrixVP[3][2]);
				unity_MatrixVP__array[3] = float4(unity_MatrixVP[0][3], unity_MatrixVP[1][3], unity_MatrixVP[2][3], unity_MatrixVP[3][3]);

				gl_InstanceID = int(stage_input.gl_InstanceID);
				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				stage_output.vertex_output_2 = vertex_output_2;
				stage_output.vertex_output_3 = vertex_output_3;
				return stage_output;
			}


			float _Cutoff;
			float4 _BottomColor;
			float4 _TopColor;
			float4 unity_FogColor;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float2 fragment_input_0;
			static float fragment_input_1;
			static float4 fragment_output_0;
			static float fragment_input_2;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float fragment_input_1 : TEXCOORD2; // vs_TEXCOORD2
				float fragment_input_2 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float3 fragment_unnamed_22;
			static bool fragment_unnamed_37;
			static float fragment_unnamed_94;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_22.x = fragment_unnamed_9.w + (-_Cutoff);
				fragment_unnamed_37 = fragment_unnamed_22.x < 0.0f;
				if ((int(fragment_unnamed_37) * (-1)) != 0)
				{
					discard;
				}
				fragment_unnamed_22 = (-_BottomColor.xyz) + _TopColor.xyz;
				fragment_unnamed_22 = (fragment_input_1.xxx * fragment_unnamed_22) + _BottomColor.xyz;
				float4 fragment_unnamed_71 = fragment_unnamed_9;
				float3 fragment_unnamed_79 = (fragment_unnamed_71.xyz * fragment_unnamed_22) + (-unity_FogColor.xyz);
				fragment_unnamed_9.x = fragment_unnamed_79.x;
				fragment_unnamed_9.y = fragment_unnamed_79.y;
				fragment_unnamed_9.z = fragment_unnamed_79.z;
				fragment_output_0.w = fragment_unnamed_9.w;
				fragment_unnamed_94 = fragment_input_2;
				fragment_unnamed_94 = clamp(fragment_unnamed_94, 0.0f, 1.0f);
				float3 fragment_unnamed_107 = (fragment_unnamed_94.xxx * fragment_unnamed_9.xyz) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_107.x;
				fragment_output_0.y = fragment_unnamed_107.y;
				fragment_output_0.z = fragment_unnamed_107.z;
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

			#endif // defined(FOG_EXP) && !defined(FOG_LINEAR) && !defined(FOG_EXP2) && !defined(INSTANCING_ON)


			#if defined(FOG_EXP2) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(INSTANCING_ON)
			#define ANY_SHADER_VARIANT_ACTIVE

			float3 _PlayerPos;
			float _RenderDistance;
			float4 _Time;
			float _WindSpeed;
			float _WindFrequency;
			float _WindStrength;
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP
			float4 unity_FogParams;

			static float4 unity_MatrixVP__array[4];
			struct _GrassBuffer_type
			{
				uint value[16];
			};

			ByteAddressBuffer vertex_unnamed_17;

			static float4 gl_Position;
			static int gl_InstanceID;
			static float3 vertex_input_0;
			static float3 vertex_output_0;
			static float2 vertex_output_1;
			static float vertex_output_2;
			static float vertex_output_3;
			static float2 vertex_input_1;

			struct Vertex_Stage_Input
			{
				float3 vertex_input_0 : POSITION0; // in_POSITION0
				float2 vertex_input_1 : TEXCOORD0; // in_TEXCOORD0
				uint gl_InstanceID : SV_InstanceID;
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float2 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float vertex_output_2 : TEXCOORD2; // vs_TEXCOORD2
				float vertex_output_3 : TEXCOORD3; // vs_TEXCOORD3
				float4 gl_Position : SV_Position;
			};

			static float3 vertex_unnamed_9;
			static float4 vertex_unnamed_40;
			static float3 vertex_unnamed_67;
			static float4 vertex_unnamed_84;
			static float4 vertex_unnamed_108;
			static float4 vertex_unnamed_121;
			static float4 vertex_unnamed_137;
			static bool vertex_unnamed_179;
			static float4 phase0_Output0_0;
			static float vertex_unnamed_227;
			static float vertex_unnamed_274;

			void vert_main()
			{
				vertex_unnamed_9 = float3(asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 0)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 4)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 8)));
				float3 vertex_unnamed_56 = float3(asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 16)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 20)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 24)));
				vertex_unnamed_40.x = vertex_unnamed_56.x;
				vertex_unnamed_40.y = vertex_unnamed_56.y;
				vertex_unnamed_40.z = vertex_unnamed_56.z;
				vertex_unnamed_67 = float3(asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 32)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 36)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 40)));
				float3 vertex_unnamed_100 = float3(asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 48)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 56)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 52)));
				vertex_unnamed_84.x = vertex_unnamed_100.x;
				vertex_unnamed_84.y = vertex_unnamed_100.y;
				vertex_unnamed_84.w = vertex_unnamed_100.z;
				vertex_unnamed_108.x = vertex_unnamed_9.x;
				vertex_unnamed_108.y = vertex_unnamed_40.x;
				vertex_unnamed_108.z = vertex_unnamed_67.x;
				vertex_unnamed_108.w = vertex_unnamed_84.x;
				vertex_unnamed_121.x = vertex_input_0.x;
				vertex_unnamed_121.y = vertex_input_0.y;
				vertex_unnamed_121.z = vertex_input_0.z;
				vertex_unnamed_121.w = 1.0f;
				vertex_unnamed_108.x = dot(vertex_unnamed_108, vertex_unnamed_121);
				vertex_unnamed_137.x = vertex_unnamed_9.z;
				vertex_unnamed_137.y = vertex_unnamed_40.z;
				vertex_unnamed_137.z = vertex_unnamed_67.z;
				vertex_unnamed_137.w = vertex_unnamed_84.y;
				vertex_unnamed_108.z = dot(vertex_unnamed_137, vertex_unnamed_121);
				float2 vertex_unnamed_162 = vertex_unnamed_108.xz + (-_PlayerPos.xz);
				vertex_unnamed_9.x = vertex_unnamed_162.x;
				vertex_unnamed_9.z = vertex_unnamed_162.y;
				vertex_unnamed_9.x = dot(vertex_unnamed_9.xz, vertex_unnamed_9.xz);
				vertex_unnamed_9.x = sqrt(vertex_unnamed_9.x);
				vertex_unnamed_179 = _RenderDistance < vertex_unnamed_9.x;
				if (vertex_unnamed_179)
				{
					phase0_Output0_0 = float4(0.0f, 0.0f, 0.0f, 1.0f);
					gl_Position = 0.0f.xxxx;
					vertex_output_0 = 0.0f.xxx;
					vertex_output_1 = phase0_Output0_0.xy;
					vertex_output_2 = phase0_Output0_0.z;
					vertex_output_3 = phase0_Output0_0.w;
					return;
				}
				vertex_unnamed_84.x = vertex_unnamed_9.y;
				vertex_unnamed_84.y = vertex_unnamed_40.y;
				vertex_unnamed_84.z = vertex_unnamed_67.y;
				vertex_unnamed_9.y = dot(vertex_unnamed_84, vertex_unnamed_121);
				vertex_unnamed_227 = _Time.y * _WindSpeed;
				float2 vertex_unnamed_243 = (vertex_unnamed_108.xz * _WindFrequency.xx) + vertex_unnamed_227.xx;
				vertex_unnamed_40.x = vertex_unnamed_243.x;
				vertex_unnamed_40.y = vertex_unnamed_243.y;
				vertex_unnamed_227 = sin(vertex_unnamed_40.x);
				vertex_unnamed_40.x = cos(vertex_unnamed_40.y);
				vertex_unnamed_227 *= vertex_unnamed_40.x;
				vertex_unnamed_40.x = vertex_input_0.y + (-0.300000011920928955078125f);
				vertex_unnamed_40.x *= 1.4285714626312255859375f;
				vertex_unnamed_40.x = clamp(vertex_unnamed_40.x, 0.0f, 1.0f);
				vertex_unnamed_274 = (vertex_unnamed_40.x * (-2.0f)) + 3.0f;
				vertex_unnamed_40.x *= vertex_unnamed_40.x;
				vertex_unnamed_40.x *= vertex_unnamed_274;
				vertex_unnamed_227 *= _WindStrength;
				float2 vertex_unnamed_303 = (vertex_unnamed_227.xx * vertex_unnamed_40.xx) + vertex_unnamed_108.xz;
				vertex_unnamed_9.x = vertex_unnamed_303.x;
				vertex_unnamed_9.z = vertex_unnamed_303.y;
				vertex_unnamed_40 = vertex_unnamed_9.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_40 = (unity_MatrixVP__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_40;
				vertex_unnamed_40 = (unity_MatrixVP__array[2] * vertex_unnamed_9.zzzz) + vertex_unnamed_40;
				vertex_unnamed_40 += unity_MatrixVP__array[3];
				vertex_unnamed_227 = vertex_unnamed_40.z * unity_FogParams.x;
				vertex_unnamed_227 *= (-vertex_unnamed_227);
				phase0_Output0_0.w = exp2(vertex_unnamed_227);
				phase0_Output0_0.x = vertex_input_1.x;
				phase0_Output0_0.y = vertex_input_1.y;
				phase0_Output0_0.z = vertex_input_0.y;
				gl_Position = vertex_unnamed_40;
				vertex_output_0 = vertex_unnamed_9;
				vertex_output_1 = phase0_Output0_0.xy;
				vertex_output_2 = phase0_Output0_0.z;
				vertex_output_3 = phase0_Output0_0.w;
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				unity_MatrixVP__array[0] = float4(unity_MatrixVP[0][0], unity_MatrixVP[1][0], unity_MatrixVP[2][0], unity_MatrixVP[3][0]);
				unity_MatrixVP__array[1] = float4(unity_MatrixVP[0][1], unity_MatrixVP[1][1], unity_MatrixVP[2][1], unity_MatrixVP[3][1]);
				unity_MatrixVP__array[2] = float4(unity_MatrixVP[0][2], unity_MatrixVP[1][2], unity_MatrixVP[2][2], unity_MatrixVP[3][2]);
				unity_MatrixVP__array[3] = float4(unity_MatrixVP[0][3], unity_MatrixVP[1][3], unity_MatrixVP[2][3], unity_MatrixVP[3][3]);

				gl_InstanceID = int(stage_input.gl_InstanceID);
				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				stage_output.vertex_output_2 = vertex_output_2;
				stage_output.vertex_output_3 = vertex_output_3;
				return stage_output;
			}


			float _Cutoff;
			float4 _BottomColor;
			float4 _TopColor;
			float4 unity_FogColor;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float2 fragment_input_0;
			static float fragment_input_1;
			static float4 fragment_output_0;
			static float fragment_input_2;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float fragment_input_1 : TEXCOORD2; // vs_TEXCOORD2
				float fragment_input_2 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float3 fragment_unnamed_22;
			static bool fragment_unnamed_37;
			static float fragment_unnamed_94;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_22.x = fragment_unnamed_9.w + (-_Cutoff);
				fragment_unnamed_37 = fragment_unnamed_22.x < 0.0f;
				if ((int(fragment_unnamed_37) * (-1)) != 0)
				{
					discard;
				}
				fragment_unnamed_22 = (-_BottomColor.xyz) + _TopColor.xyz;
				fragment_unnamed_22 = (fragment_input_1.xxx * fragment_unnamed_22) + _BottomColor.xyz;
				float4 fragment_unnamed_71 = fragment_unnamed_9;
				float3 fragment_unnamed_79 = (fragment_unnamed_71.xyz * fragment_unnamed_22) + (-unity_FogColor.xyz);
				fragment_unnamed_9.x = fragment_unnamed_79.x;
				fragment_unnamed_9.y = fragment_unnamed_79.y;
				fragment_unnamed_9.z = fragment_unnamed_79.z;
				fragment_output_0.w = fragment_unnamed_9.w;
				fragment_unnamed_94 = fragment_input_2;
				fragment_unnamed_94 = clamp(fragment_unnamed_94, 0.0f, 1.0f);
				float3 fragment_unnamed_107 = (fragment_unnamed_94.xxx * fragment_unnamed_9.xyz) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_107.x;
				fragment_output_0.y = fragment_unnamed_107.y;
				fragment_output_0.z = fragment_unnamed_107.z;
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

			#endif // defined(FOG_EXP2) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(INSTANCING_ON)


			#if defined(INSTANCING_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float3 _PlayerPos;
			float _RenderDistance;
			float4 _Time;
			float _WindSpeed;
			float _WindFrequency;
			float _WindStrength;
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP

			static float4 unity_MatrixVP__array[4];
			struct _GrassBuffer_type
			{
				uint value[16];
			};

			ByteAddressBuffer vertex_unnamed_17;

			static float4 gl_Position;
			static int gl_InstanceID;
			static float3 vertex_input_0;
			static float3 vertex_output_0;
			static float2 vertex_output_1;
			static float vertex_output_2;
			static float2 vertex_input_1;

			struct Vertex_Stage_Input
			{
				float3 vertex_input_0 : POSITION0; // in_POSITION0
				float2 vertex_input_1 : TEXCOORD0; // in_TEXCOORD0
				uint gl_InstanceID : SV_InstanceID;
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float2 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float vertex_output_2 : TEXCOORD2; // vs_TEXCOORD2
				float4 gl_Position : SV_Position;
			};

			static float3 vertex_unnamed_9;
			static float4 vertex_unnamed_40;
			static float3 vertex_unnamed_67;
			static float4 vertex_unnamed_84;
			static float4 vertex_unnamed_108;
			static float4 vertex_unnamed_121;
			static float4 vertex_unnamed_137;
			static bool vertex_unnamed_179;
			static float4 phase0_Output0_0;
			static float vertex_unnamed_229;
			static float vertex_unnamed_276;

			void vert_main()
			{
				vertex_unnamed_9 = float3(asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 0)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 4)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 8)));
				float3 vertex_unnamed_56 = float3(asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 16)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 20)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 24)));
				vertex_unnamed_40.x = vertex_unnamed_56.x;
				vertex_unnamed_40.y = vertex_unnamed_56.y;
				vertex_unnamed_40.z = vertex_unnamed_56.z;
				vertex_unnamed_67 = float3(asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 32)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 36)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 40)));
				float3 vertex_unnamed_100 = float3(asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 48)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 56)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 52)));
				vertex_unnamed_84.x = vertex_unnamed_100.x;
				vertex_unnamed_84.y = vertex_unnamed_100.y;
				vertex_unnamed_84.w = vertex_unnamed_100.z;
				vertex_unnamed_108.x = vertex_unnamed_9.x;
				vertex_unnamed_108.y = vertex_unnamed_40.x;
				vertex_unnamed_108.z = vertex_unnamed_67.x;
				vertex_unnamed_108.w = vertex_unnamed_84.x;
				vertex_unnamed_121.x = vertex_input_0.x;
				vertex_unnamed_121.y = vertex_input_0.y;
				vertex_unnamed_121.z = vertex_input_0.z;
				vertex_unnamed_121.w = 1.0f;
				vertex_unnamed_108.x = dot(vertex_unnamed_108, vertex_unnamed_121);
				vertex_unnamed_137.x = vertex_unnamed_9.z;
				vertex_unnamed_137.y = vertex_unnamed_40.z;
				vertex_unnamed_137.z = vertex_unnamed_67.z;
				vertex_unnamed_137.w = vertex_unnamed_84.y;
				vertex_unnamed_108.z = dot(vertex_unnamed_137, vertex_unnamed_121);
				float2 vertex_unnamed_162 = vertex_unnamed_108.xz + (-_PlayerPos.xz);
				vertex_unnamed_9.x = vertex_unnamed_162.x;
				vertex_unnamed_9.z = vertex_unnamed_162.y;
				vertex_unnamed_9.x = dot(vertex_unnamed_9.xz, vertex_unnamed_9.xz);
				vertex_unnamed_9.x = sqrt(vertex_unnamed_9.x);
				vertex_unnamed_179 = _RenderDistance < vertex_unnamed_9.x;
				if (vertex_unnamed_179)
				{
					gl_Position = 0.0f.xxxx;
					phase0_Output0_0.x = 0.0f;
					phase0_Output0_0.y = 0.0f;
					phase0_Output0_0.z = 0.0f;
					vertex_output_0 = 0.0f.xxx;
					vertex_output_1 = phase0_Output0_0.xy;
					vertex_output_2 = phase0_Output0_0.z;
					return;
				}
				vertex_unnamed_84.x = vertex_unnamed_9.y;
				vertex_unnamed_84.y = vertex_unnamed_40.y;
				vertex_unnamed_84.z = vertex_unnamed_67.y;
				vertex_unnamed_9.y = dot(vertex_unnamed_84, vertex_unnamed_121);
				vertex_unnamed_229 = _Time.y * _WindSpeed;
				float2 vertex_unnamed_245 = (vertex_unnamed_108.xz * _WindFrequency.xx) + vertex_unnamed_229.xx;
				vertex_unnamed_40.x = vertex_unnamed_245.x;
				vertex_unnamed_40.y = vertex_unnamed_245.y;
				vertex_unnamed_229 = sin(vertex_unnamed_40.x);
				vertex_unnamed_40.x = cos(vertex_unnamed_40.y);
				vertex_unnamed_229 *= vertex_unnamed_40.x;
				vertex_unnamed_40.x = vertex_input_0.y + (-0.300000011920928955078125f);
				vertex_unnamed_40.x *= 1.4285714626312255859375f;
				vertex_unnamed_40.x = clamp(vertex_unnamed_40.x, 0.0f, 1.0f);
				vertex_unnamed_276 = (vertex_unnamed_40.x * (-2.0f)) + 3.0f;
				vertex_unnamed_40.x *= vertex_unnamed_40.x;
				vertex_unnamed_40.x *= vertex_unnamed_276;
				vertex_unnamed_229 *= _WindStrength;
				float2 vertex_unnamed_305 = (vertex_unnamed_229.xx * vertex_unnamed_40.xx) + vertex_unnamed_108.xz;
				vertex_unnamed_9.x = vertex_unnamed_305.x;
				vertex_unnamed_9.z = vertex_unnamed_305.y;
				vertex_unnamed_40 = vertex_unnamed_9.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_40 = (unity_MatrixVP__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_40;
				vertex_unnamed_40 = (unity_MatrixVP__array[2] * vertex_unnamed_9.zzzz) + vertex_unnamed_40;
				gl_Position = vertex_unnamed_40 + unity_MatrixVP__array[3];
				phase0_Output0_0.x = vertex_input_1.x;
				phase0_Output0_0.y = vertex_input_1.y;
				phase0_Output0_0.z = vertex_input_0.y;
				vertex_output_0 = vertex_unnamed_9;
				vertex_output_1 = phase0_Output0_0.xy;
				vertex_output_2 = phase0_Output0_0.z;
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				unity_MatrixVP__array[0] = float4(unity_MatrixVP[0][0], unity_MatrixVP[1][0], unity_MatrixVP[2][0], unity_MatrixVP[3][0]);
				unity_MatrixVP__array[1] = float4(unity_MatrixVP[0][1], unity_MatrixVP[1][1], unity_MatrixVP[2][1], unity_MatrixVP[3][1]);
				unity_MatrixVP__array[2] = float4(unity_MatrixVP[0][2], unity_MatrixVP[1][2], unity_MatrixVP[2][2], unity_MatrixVP[3][2]);
				unity_MatrixVP__array[3] = float4(unity_MatrixVP[0][3], unity_MatrixVP[1][3], unity_MatrixVP[2][3], unity_MatrixVP[3][3]);

				gl_InstanceID = int(stage_input.gl_InstanceID);
				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				stage_output.vertex_output_2 = vertex_output_2;
				return stage_output;
			}


			float _Cutoff;
			float4 _BottomColor;
			float4 _TopColor;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float2 fragment_input_0;
			static float fragment_input_1;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float fragment_input_1 : TEXCOORD2; // vs_TEXCOORD2
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float3 fragment_unnamed_22;
			static bool fragment_unnamed_37;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_22.x = fragment_unnamed_9.w + (-_Cutoff);
				fragment_unnamed_37 = fragment_unnamed_22.x < 0.0f;
				if ((int(fragment_unnamed_37) * (-1)) != 0)
				{
					discard;
				}
				fragment_unnamed_22 = (-_BottomColor.xyz) + _TopColor.xyz;
				fragment_unnamed_22 = (fragment_input_1.xxx * fragment_unnamed_22) + _BottomColor.xyz;
				float3 fragment_unnamed_76 = fragment_unnamed_9.xyz * fragment_unnamed_22;
				fragment_output_0.x = fragment_unnamed_76.x;
				fragment_output_0.y = fragment_unnamed_76.y;
				fragment_output_0.z = fragment_unnamed_76.z;
				fragment_output_0.w = fragment_unnamed_9.w;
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

			#endif // defined(INSTANCING_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(FOG_LINEAR) && defined(INSTANCING_ON) && !defined(FOG_EXP) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float3 _PlayerPos;
			float _RenderDistance;
			float4 _Time;
			float _WindSpeed;
			float _WindFrequency;
			float _WindStrength;
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP

			static float4 unity_MatrixVP__array[4];
			struct _GrassBuffer_type
			{
				uint value[16];
			};

			ByteAddressBuffer vertex_unnamed_17;

			static float4 gl_Position;
			static int gl_InstanceID;
			static float3 vertex_input_0;
			static float3 vertex_output_0;
			static float2 vertex_output_1;
			static float vertex_output_2;
			static float vertex_output_3;
			static float2 vertex_input_1;

			struct Vertex_Stage_Input
			{
				float3 vertex_input_0 : POSITION0; // in_POSITION0
				float2 vertex_input_1 : TEXCOORD0; // in_TEXCOORD0
				uint gl_InstanceID : SV_InstanceID;
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float2 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float vertex_output_2 : TEXCOORD2; // vs_TEXCOORD2
				float vertex_output_3 : TEXCOORD3; // vs_TEXCOORD3
				float4 gl_Position : SV_Position;
			};

			static float3 vertex_unnamed_9;
			static float4 vertex_unnamed_40;
			static float3 vertex_unnamed_67;
			static float4 vertex_unnamed_84;
			static float4 vertex_unnamed_108;
			static float4 vertex_unnamed_121;
			static float4 vertex_unnamed_137;
			static bool vertex_unnamed_179;
			static float4 phase0_Output0_0;
			static float vertex_unnamed_226;
			static float vertex_unnamed_273;

			void vert_main()
			{
				vertex_unnamed_9 = float3(asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 0)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 4)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 8)));
				float3 vertex_unnamed_56 = float3(asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 16)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 20)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 24)));
				vertex_unnamed_40.x = vertex_unnamed_56.x;
				vertex_unnamed_40.y = vertex_unnamed_56.y;
				vertex_unnamed_40.z = vertex_unnamed_56.z;
				vertex_unnamed_67 = float3(asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 32)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 36)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 40)));
				float3 vertex_unnamed_100 = float3(asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 48)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 56)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 52)));
				vertex_unnamed_84.x = vertex_unnamed_100.x;
				vertex_unnamed_84.y = vertex_unnamed_100.y;
				vertex_unnamed_84.w = vertex_unnamed_100.z;
				vertex_unnamed_108.x = vertex_unnamed_9.x;
				vertex_unnamed_108.y = vertex_unnamed_40.x;
				vertex_unnamed_108.z = vertex_unnamed_67.x;
				vertex_unnamed_108.w = vertex_unnamed_84.x;
				vertex_unnamed_121.x = vertex_input_0.x;
				vertex_unnamed_121.y = vertex_input_0.y;
				vertex_unnamed_121.z = vertex_input_0.z;
				vertex_unnamed_121.w = 1.0f;
				vertex_unnamed_108.x = dot(vertex_unnamed_108, vertex_unnamed_121);
				vertex_unnamed_137.x = vertex_unnamed_9.z;
				vertex_unnamed_137.y = vertex_unnamed_40.z;
				vertex_unnamed_137.z = vertex_unnamed_67.z;
				vertex_unnamed_137.w = vertex_unnamed_84.y;
				vertex_unnamed_108.z = dot(vertex_unnamed_137, vertex_unnamed_121);
				float2 vertex_unnamed_162 = vertex_unnamed_108.xz + (-_PlayerPos.xz);
				vertex_unnamed_9.x = vertex_unnamed_162.x;
				vertex_unnamed_9.z = vertex_unnamed_162.y;
				vertex_unnamed_9.x = dot(vertex_unnamed_9.xz, vertex_unnamed_9.xz);
				vertex_unnamed_9.x = sqrt(vertex_unnamed_9.x);
				vertex_unnamed_179 = _RenderDistance < vertex_unnamed_9.x;
				if (vertex_unnamed_179)
				{
					phase0_Output0_0 = 0.0f.xxxx;
					gl_Position = 0.0f.xxxx;
					vertex_output_0 = 0.0f.xxx;
					vertex_output_1 = phase0_Output0_0.xy;
					vertex_output_2 = phase0_Output0_0.z;
					vertex_output_3 = phase0_Output0_0.w;
					return;
				}
				vertex_unnamed_84.x = vertex_unnamed_9.y;
				vertex_unnamed_84.y = vertex_unnamed_40.y;
				vertex_unnamed_84.z = vertex_unnamed_67.y;
				vertex_unnamed_9.y = dot(vertex_unnamed_84, vertex_unnamed_121);
				vertex_unnamed_226 = _Time.y * _WindSpeed;
				float2 vertex_unnamed_242 = (vertex_unnamed_108.xz * _WindFrequency.xx) + vertex_unnamed_226.xx;
				vertex_unnamed_40.x = vertex_unnamed_242.x;
				vertex_unnamed_40.y = vertex_unnamed_242.y;
				vertex_unnamed_226 = sin(vertex_unnamed_40.x);
				vertex_unnamed_40.x = cos(vertex_unnamed_40.y);
				vertex_unnamed_226 *= vertex_unnamed_40.x;
				vertex_unnamed_40.x = vertex_input_0.y + (-0.300000011920928955078125f);
				vertex_unnamed_40.x *= 1.4285714626312255859375f;
				vertex_unnamed_40.x = clamp(vertex_unnamed_40.x, 0.0f, 1.0f);
				vertex_unnamed_273 = (vertex_unnamed_40.x * (-2.0f)) + 3.0f;
				vertex_unnamed_40.x *= vertex_unnamed_40.x;
				vertex_unnamed_40.x *= vertex_unnamed_273;
				vertex_unnamed_226 *= _WindStrength;
				float2 vertex_unnamed_302 = (vertex_unnamed_226.xx * vertex_unnamed_40.xx) + vertex_unnamed_108.xz;
				vertex_unnamed_9.x = vertex_unnamed_302.x;
				vertex_unnamed_9.z = vertex_unnamed_302.y;
				vertex_unnamed_40 = vertex_unnamed_9.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_40 = (unity_MatrixVP__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_40;
				vertex_unnamed_40 = (unity_MatrixVP__array[2] * vertex_unnamed_9.zzzz) + vertex_unnamed_40;
				vertex_unnamed_40 += unity_MatrixVP__array[3];
				phase0_Output0_0.x = vertex_input_1.x;
				phase0_Output0_0.y = vertex_input_1.y;
				phase0_Output0_0.z = vertex_input_0.y;
				phase0_Output0_0.w = vertex_unnamed_40.z;
				gl_Position = vertex_unnamed_40;
				vertex_output_0 = vertex_unnamed_9;
				vertex_output_1 = phase0_Output0_0.xy;
				vertex_output_2 = phase0_Output0_0.z;
				vertex_output_3 = phase0_Output0_0.w;
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				unity_MatrixVP__array[0] = float4(unity_MatrixVP[0][0], unity_MatrixVP[1][0], unity_MatrixVP[2][0], unity_MatrixVP[3][0]);
				unity_MatrixVP__array[1] = float4(unity_MatrixVP[0][1], unity_MatrixVP[1][1], unity_MatrixVP[2][1], unity_MatrixVP[3][1]);
				unity_MatrixVP__array[2] = float4(unity_MatrixVP[0][2], unity_MatrixVP[1][2], unity_MatrixVP[2][2], unity_MatrixVP[3][2]);
				unity_MatrixVP__array[3] = float4(unity_MatrixVP[0][3], unity_MatrixVP[1][3], unity_MatrixVP[2][3], unity_MatrixVP[3][3]);

				gl_InstanceID = int(stage_input.gl_InstanceID);
				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				stage_output.vertex_output_2 = vertex_output_2;
				stage_output.vertex_output_3 = vertex_output_3;
				return stage_output;
			}


			float _Cutoff;
			float4 _BottomColor;
			float4 _TopColor;
			float4 unity_FogColor;
			float4 unity_FogParams;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float2 fragment_input_0;
			static float fragment_input_1;
			static float4 fragment_output_0;
			static float fragment_input_2;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float fragment_input_1 : TEXCOORD2; // vs_TEXCOORD2
				float fragment_input_2 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float3 fragment_unnamed_22;
			static bool fragment_unnamed_37;
			static float fragment_unnamed_94;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_22.x = fragment_unnamed_9.w + (-_Cutoff);
				fragment_unnamed_37 = fragment_unnamed_22.x < 0.0f;
				if ((int(fragment_unnamed_37) * (-1)) != 0)
				{
					discard;
				}
				fragment_unnamed_22 = (-_BottomColor.xyz) + _TopColor.xyz;
				fragment_unnamed_22 = (fragment_input_1.xxx * fragment_unnamed_22) + _BottomColor.xyz;
				float4 fragment_unnamed_71 = fragment_unnamed_9;
				float3 fragment_unnamed_79 = (fragment_unnamed_71.xyz * fragment_unnamed_22) + (-unity_FogColor.xyz);
				fragment_unnamed_9.x = fragment_unnamed_79.x;
				fragment_unnamed_9.y = fragment_unnamed_79.y;
				fragment_unnamed_9.z = fragment_unnamed_79.z;
				fragment_output_0.w = fragment_unnamed_9.w;
				fragment_unnamed_94 = (fragment_input_2 * unity_FogParams.z) + unity_FogParams.w;
				fragment_unnamed_94 = clamp(fragment_unnamed_94, 0.0f, 1.0f);
				float3 fragment_unnamed_114 = (fragment_unnamed_94.xxx * fragment_unnamed_9.xyz) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_114.x;
				fragment_output_0.y = fragment_unnamed_114.y;
				fragment_output_0.z = fragment_unnamed_114.z;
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

			#endif // defined(FOG_LINEAR) && defined(INSTANCING_ON) && !defined(FOG_EXP) && !defined(FOG_EXP2)


			#if defined(FOG_EXP) && defined(INSTANCING_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)
			#define ANY_SHADER_VARIANT_ACTIVE

			float3 _PlayerPos;
			float _RenderDistance;
			float4 _Time;
			float _WindSpeed;
			float _WindFrequency;
			float _WindStrength;
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP

			static float4 unity_MatrixVP__array[4];
			struct _GrassBuffer_type
			{
				uint value[16];
			};

			ByteAddressBuffer vertex_unnamed_17;

			static float4 gl_Position;
			static int gl_InstanceID;
			static float3 vertex_input_0;
			static float3 vertex_output_0;
			static float2 vertex_output_1;
			static float vertex_output_2;
			static float vertex_output_3;
			static float2 vertex_input_1;

			struct Vertex_Stage_Input
			{
				float3 vertex_input_0 : POSITION0; // in_POSITION0
				float2 vertex_input_1 : TEXCOORD0; // in_TEXCOORD0
				uint gl_InstanceID : SV_InstanceID;
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float2 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float vertex_output_2 : TEXCOORD2; // vs_TEXCOORD2
				float vertex_output_3 : TEXCOORD3; // vs_TEXCOORD3
				float4 gl_Position : SV_Position;
			};

			static float3 vertex_unnamed_9;
			static float4 vertex_unnamed_40;
			static float3 vertex_unnamed_67;
			static float4 vertex_unnamed_84;
			static float4 vertex_unnamed_108;
			static float4 vertex_unnamed_121;
			static float4 vertex_unnamed_137;
			static bool vertex_unnamed_179;
			static float4 phase0_Output0_0;
			static float vertex_unnamed_226;
			static float vertex_unnamed_273;

			void vert_main()
			{
				vertex_unnamed_9 = float3(asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 0)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 4)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 8)));
				float3 vertex_unnamed_56 = float3(asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 16)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 20)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 24)));
				vertex_unnamed_40.x = vertex_unnamed_56.x;
				vertex_unnamed_40.y = vertex_unnamed_56.y;
				vertex_unnamed_40.z = vertex_unnamed_56.z;
				vertex_unnamed_67 = float3(asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 32)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 36)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 40)));
				float3 vertex_unnamed_100 = float3(asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 48)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 56)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 52)));
				vertex_unnamed_84.x = vertex_unnamed_100.x;
				vertex_unnamed_84.y = vertex_unnamed_100.y;
				vertex_unnamed_84.w = vertex_unnamed_100.z;
				vertex_unnamed_108.x = vertex_unnamed_9.x;
				vertex_unnamed_108.y = vertex_unnamed_40.x;
				vertex_unnamed_108.z = vertex_unnamed_67.x;
				vertex_unnamed_108.w = vertex_unnamed_84.x;
				vertex_unnamed_121.x = vertex_input_0.x;
				vertex_unnamed_121.y = vertex_input_0.y;
				vertex_unnamed_121.z = vertex_input_0.z;
				vertex_unnamed_121.w = 1.0f;
				vertex_unnamed_108.x = dot(vertex_unnamed_108, vertex_unnamed_121);
				vertex_unnamed_137.x = vertex_unnamed_9.z;
				vertex_unnamed_137.y = vertex_unnamed_40.z;
				vertex_unnamed_137.z = vertex_unnamed_67.z;
				vertex_unnamed_137.w = vertex_unnamed_84.y;
				vertex_unnamed_108.z = dot(vertex_unnamed_137, vertex_unnamed_121);
				float2 vertex_unnamed_162 = vertex_unnamed_108.xz + (-_PlayerPos.xz);
				vertex_unnamed_9.x = vertex_unnamed_162.x;
				vertex_unnamed_9.z = vertex_unnamed_162.y;
				vertex_unnamed_9.x = dot(vertex_unnamed_9.xz, vertex_unnamed_9.xz);
				vertex_unnamed_9.x = sqrt(vertex_unnamed_9.x);
				vertex_unnamed_179 = _RenderDistance < vertex_unnamed_9.x;
				if (vertex_unnamed_179)
				{
					phase0_Output0_0 = 0.0f.xxxx;
					gl_Position = 0.0f.xxxx;
					vertex_output_0 = 0.0f.xxx;
					vertex_output_1 = phase0_Output0_0.xy;
					vertex_output_2 = phase0_Output0_0.z;
					vertex_output_3 = phase0_Output0_0.w;
					return;
				}
				vertex_unnamed_84.x = vertex_unnamed_9.y;
				vertex_unnamed_84.y = vertex_unnamed_40.y;
				vertex_unnamed_84.z = vertex_unnamed_67.y;
				vertex_unnamed_9.y = dot(vertex_unnamed_84, vertex_unnamed_121);
				vertex_unnamed_226 = _Time.y * _WindSpeed;
				float2 vertex_unnamed_242 = (vertex_unnamed_108.xz * _WindFrequency.xx) + vertex_unnamed_226.xx;
				vertex_unnamed_40.x = vertex_unnamed_242.x;
				vertex_unnamed_40.y = vertex_unnamed_242.y;
				vertex_unnamed_226 = sin(vertex_unnamed_40.x);
				vertex_unnamed_40.x = cos(vertex_unnamed_40.y);
				vertex_unnamed_226 *= vertex_unnamed_40.x;
				vertex_unnamed_40.x = vertex_input_0.y + (-0.300000011920928955078125f);
				vertex_unnamed_40.x *= 1.4285714626312255859375f;
				vertex_unnamed_40.x = clamp(vertex_unnamed_40.x, 0.0f, 1.0f);
				vertex_unnamed_273 = (vertex_unnamed_40.x * (-2.0f)) + 3.0f;
				vertex_unnamed_40.x *= vertex_unnamed_40.x;
				vertex_unnamed_40.x *= vertex_unnamed_273;
				vertex_unnamed_226 *= _WindStrength;
				float2 vertex_unnamed_302 = (vertex_unnamed_226.xx * vertex_unnamed_40.xx) + vertex_unnamed_108.xz;
				vertex_unnamed_9.x = vertex_unnamed_302.x;
				vertex_unnamed_9.z = vertex_unnamed_302.y;
				vertex_unnamed_40 = vertex_unnamed_9.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_40 = (unity_MatrixVP__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_40;
				vertex_unnamed_40 = (unity_MatrixVP__array[2] * vertex_unnamed_9.zzzz) + vertex_unnamed_40;
				vertex_unnamed_40 += unity_MatrixVP__array[3];
				phase0_Output0_0.x = vertex_input_1.x;
				phase0_Output0_0.y = vertex_input_1.y;
				phase0_Output0_0.z = vertex_input_0.y;
				phase0_Output0_0.w = vertex_unnamed_40.z;
				gl_Position = vertex_unnamed_40;
				vertex_output_0 = vertex_unnamed_9;
				vertex_output_1 = phase0_Output0_0.xy;
				vertex_output_2 = phase0_Output0_0.z;
				vertex_output_3 = phase0_Output0_0.w;
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				unity_MatrixVP__array[0] = float4(unity_MatrixVP[0][0], unity_MatrixVP[1][0], unity_MatrixVP[2][0], unity_MatrixVP[3][0]);
				unity_MatrixVP__array[1] = float4(unity_MatrixVP[0][1], unity_MatrixVP[1][1], unity_MatrixVP[2][1], unity_MatrixVP[3][1]);
				unity_MatrixVP__array[2] = float4(unity_MatrixVP[0][2], unity_MatrixVP[1][2], unity_MatrixVP[2][2], unity_MatrixVP[3][2]);
				unity_MatrixVP__array[3] = float4(unity_MatrixVP[0][3], unity_MatrixVP[1][3], unity_MatrixVP[2][3], unity_MatrixVP[3][3]);

				gl_InstanceID = int(stage_input.gl_InstanceID);
				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				stage_output.vertex_output_2 = vertex_output_2;
				stage_output.vertex_output_3 = vertex_output_3;
				return stage_output;
			}


			float _Cutoff;
			float4 _BottomColor;
			float4 _TopColor;
			float4 unity_FogColor;
			float4 unity_FogParams;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float2 fragment_input_0;
			static float fragment_input_1;
			static float4 fragment_output_0;
			static float fragment_input_2;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float fragment_input_1 : TEXCOORD2; // vs_TEXCOORD2
				float fragment_input_2 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float3 fragment_unnamed_22;
			static bool fragment_unnamed_37;
			static float fragment_unnamed_94;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_22.x = fragment_unnamed_9.w + (-_Cutoff);
				fragment_unnamed_37 = fragment_unnamed_22.x < 0.0f;
				if ((int(fragment_unnamed_37) * (-1)) != 0)
				{
					discard;
				}
				fragment_unnamed_22 = (-_BottomColor.xyz) + _TopColor.xyz;
				fragment_unnamed_22 = (fragment_input_1.xxx * fragment_unnamed_22) + _BottomColor.xyz;
				float4 fragment_unnamed_71 = fragment_unnamed_9;
				float3 fragment_unnamed_79 = (fragment_unnamed_71.xyz * fragment_unnamed_22) + (-unity_FogColor.xyz);
				fragment_unnamed_9.x = fragment_unnamed_79.x;
				fragment_unnamed_9.y = fragment_unnamed_79.y;
				fragment_unnamed_9.z = fragment_unnamed_79.z;
				fragment_output_0.w = fragment_unnamed_9.w;
				fragment_unnamed_94 = fragment_input_2 * unity_FogParams.y;
				fragment_unnamed_94 = exp2(-fragment_unnamed_94);
				fragment_unnamed_94 = min(fragment_unnamed_94, 1.0f);
				float3 fragment_unnamed_114 = (fragment_unnamed_94.xxx * fragment_unnamed_9.xyz) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_114.x;
				fragment_output_0.y = fragment_unnamed_114.y;
				fragment_output_0.z = fragment_unnamed_114.z;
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

			#endif // defined(FOG_EXP) && defined(INSTANCING_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP2)


			#if defined(FOG_EXP2) && defined(INSTANCING_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP)
			#define ANY_SHADER_VARIANT_ACTIVE

			float3 _PlayerPos;
			float _RenderDistance;
			float4 _Time;
			float _WindSpeed;
			float _WindFrequency;
			float _WindStrength;
			float4x4 unity_MatrixVP; // hlslcc_mtx4x4unity_MatrixVP

			static float4 unity_MatrixVP__array[4];
			struct _GrassBuffer_type
			{
				uint value[16];
			};

			ByteAddressBuffer vertex_unnamed_17;

			static float4 gl_Position;
			static int gl_InstanceID;
			static float3 vertex_input_0;
			static float3 vertex_output_0;
			static float2 vertex_output_1;
			static float vertex_output_2;
			static float vertex_output_3;
			static float2 vertex_input_1;

			struct Vertex_Stage_Input
			{
				float3 vertex_input_0 : POSITION0; // in_POSITION0
				float2 vertex_input_1 : TEXCOORD0; // in_TEXCOORD0
				uint gl_InstanceID : SV_InstanceID;
			};

			struct Vertex_Stage_Output
			{
				float3 vertex_output_0 : TEXCOORD1; // vs_TEXCOORD1
				float2 vertex_output_1 : TEXCOORD0; // vs_TEXCOORD0
				float vertex_output_2 : TEXCOORD2; // vs_TEXCOORD2
				float vertex_output_3 : TEXCOORD3; // vs_TEXCOORD3
				float4 gl_Position : SV_Position;
			};

			static float3 vertex_unnamed_9;
			static float4 vertex_unnamed_40;
			static float3 vertex_unnamed_67;
			static float4 vertex_unnamed_84;
			static float4 vertex_unnamed_108;
			static float4 vertex_unnamed_121;
			static float4 vertex_unnamed_137;
			static bool vertex_unnamed_179;
			static float4 phase0_Output0_0;
			static float vertex_unnamed_226;
			static float vertex_unnamed_273;

			void vert_main()
			{
				vertex_unnamed_9 = float3(asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 0)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 4)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 8)));
				float3 vertex_unnamed_56 = float3(asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 16)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 20)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 24)));
				vertex_unnamed_40.x = vertex_unnamed_56.x;
				vertex_unnamed_40.y = vertex_unnamed_56.y;
				vertex_unnamed_40.z = vertex_unnamed_56.z;
				vertex_unnamed_67 = float3(asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 32)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 36)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 40)));
				float3 vertex_unnamed_100 = float3(asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 48)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 56)), asfloat(vertex_unnamed_17.Load<uint>(gl_InstanceID * 64 + 52)));
				vertex_unnamed_84.x = vertex_unnamed_100.x;
				vertex_unnamed_84.y = vertex_unnamed_100.y;
				vertex_unnamed_84.w = vertex_unnamed_100.z;
				vertex_unnamed_108.x = vertex_unnamed_9.x;
				vertex_unnamed_108.y = vertex_unnamed_40.x;
				vertex_unnamed_108.z = vertex_unnamed_67.x;
				vertex_unnamed_108.w = vertex_unnamed_84.x;
				vertex_unnamed_121.x = vertex_input_0.x;
				vertex_unnamed_121.y = vertex_input_0.y;
				vertex_unnamed_121.z = vertex_input_0.z;
				vertex_unnamed_121.w = 1.0f;
				vertex_unnamed_108.x = dot(vertex_unnamed_108, vertex_unnamed_121);
				vertex_unnamed_137.x = vertex_unnamed_9.z;
				vertex_unnamed_137.y = vertex_unnamed_40.z;
				vertex_unnamed_137.z = vertex_unnamed_67.z;
				vertex_unnamed_137.w = vertex_unnamed_84.y;
				vertex_unnamed_108.z = dot(vertex_unnamed_137, vertex_unnamed_121);
				float2 vertex_unnamed_162 = vertex_unnamed_108.xz + (-_PlayerPos.xz);
				vertex_unnamed_9.x = vertex_unnamed_162.x;
				vertex_unnamed_9.z = vertex_unnamed_162.y;
				vertex_unnamed_9.x = dot(vertex_unnamed_9.xz, vertex_unnamed_9.xz);
				vertex_unnamed_9.x = sqrt(vertex_unnamed_9.x);
				vertex_unnamed_179 = _RenderDistance < vertex_unnamed_9.x;
				if (vertex_unnamed_179)
				{
					phase0_Output0_0 = 0.0f.xxxx;
					gl_Position = 0.0f.xxxx;
					vertex_output_0 = 0.0f.xxx;
					vertex_output_1 = phase0_Output0_0.xy;
					vertex_output_2 = phase0_Output0_0.z;
					vertex_output_3 = phase0_Output0_0.w;
					return;
				}
				vertex_unnamed_84.x = vertex_unnamed_9.y;
				vertex_unnamed_84.y = vertex_unnamed_40.y;
				vertex_unnamed_84.z = vertex_unnamed_67.y;
				vertex_unnamed_9.y = dot(vertex_unnamed_84, vertex_unnamed_121);
				vertex_unnamed_226 = _Time.y * _WindSpeed;
				float2 vertex_unnamed_242 = (vertex_unnamed_108.xz * _WindFrequency.xx) + vertex_unnamed_226.xx;
				vertex_unnamed_40.x = vertex_unnamed_242.x;
				vertex_unnamed_40.y = vertex_unnamed_242.y;
				vertex_unnamed_226 = sin(vertex_unnamed_40.x);
				vertex_unnamed_40.x = cos(vertex_unnamed_40.y);
				vertex_unnamed_226 *= vertex_unnamed_40.x;
				vertex_unnamed_40.x = vertex_input_0.y + (-0.300000011920928955078125f);
				vertex_unnamed_40.x *= 1.4285714626312255859375f;
				vertex_unnamed_40.x = clamp(vertex_unnamed_40.x, 0.0f, 1.0f);
				vertex_unnamed_273 = (vertex_unnamed_40.x * (-2.0f)) + 3.0f;
				vertex_unnamed_40.x *= vertex_unnamed_40.x;
				vertex_unnamed_40.x *= vertex_unnamed_273;
				vertex_unnamed_226 *= _WindStrength;
				float2 vertex_unnamed_302 = (vertex_unnamed_226.xx * vertex_unnamed_40.xx) + vertex_unnamed_108.xz;
				vertex_unnamed_9.x = vertex_unnamed_302.x;
				vertex_unnamed_9.z = vertex_unnamed_302.y;
				vertex_unnamed_40 = vertex_unnamed_9.yyyy * unity_MatrixVP__array[1];
				vertex_unnamed_40 = (unity_MatrixVP__array[0] * vertex_unnamed_9.xxxx) + vertex_unnamed_40;
				vertex_unnamed_40 = (unity_MatrixVP__array[2] * vertex_unnamed_9.zzzz) + vertex_unnamed_40;
				vertex_unnamed_40 += unity_MatrixVP__array[3];
				phase0_Output0_0.x = vertex_input_1.x;
				phase0_Output0_0.y = vertex_input_1.y;
				phase0_Output0_0.z = vertex_input_0.y;
				phase0_Output0_0.w = vertex_unnamed_40.z;
				gl_Position = vertex_unnamed_40;
				vertex_output_0 = vertex_unnamed_9;
				vertex_output_1 = phase0_Output0_0.xy;
				vertex_output_2 = phase0_Output0_0.z;
				vertex_output_3 = phase0_Output0_0.w;
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				unity_MatrixVP__array[0] = float4(unity_MatrixVP[0][0], unity_MatrixVP[1][0], unity_MatrixVP[2][0], unity_MatrixVP[3][0]);
				unity_MatrixVP__array[1] = float4(unity_MatrixVP[0][1], unity_MatrixVP[1][1], unity_MatrixVP[2][1], unity_MatrixVP[3][1]);
				unity_MatrixVP__array[2] = float4(unity_MatrixVP[0][2], unity_MatrixVP[1][2], unity_MatrixVP[2][2], unity_MatrixVP[3][2]);
				unity_MatrixVP__array[3] = float4(unity_MatrixVP[0][3], unity_MatrixVP[1][3], unity_MatrixVP[2][3], unity_MatrixVP[3][3]);

				gl_InstanceID = int(stage_input.gl_InstanceID);
				vertex_input_0 = stage_input.vertex_input_0;
				vertex_input_1 = stage_input.vertex_input_1;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_0 = vertex_output_0;
				stage_output.vertex_output_1 = vertex_output_1;
				stage_output.vertex_output_2 = vertex_output_2;
				stage_output.vertex_output_3 = vertex_output_3;
				return stage_output;
			}


			float _Cutoff;
			float4 _BottomColor;
			float4 _TopColor;
			float4 unity_FogColor;
			float4 unity_FogParams;

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			static float2 fragment_input_0;
			static float fragment_input_1;
			static float4 fragment_output_0;
			static float fragment_input_2;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float fragment_input_1 : TEXCOORD2; // vs_TEXCOORD2
				float fragment_input_2 : TEXCOORD3; // vs_TEXCOORD3
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float4 fragment_unnamed_9;
			static float3 fragment_unnamed_22;
			static bool fragment_unnamed_37;
			static float fragment_unnamed_94;

			void frag_main()
			{
				fragment_unnamed_9 = _MainTex.Sample(sampler_MainTex, fragment_input_0);
				fragment_unnamed_22.x = fragment_unnamed_9.w + (-_Cutoff);
				fragment_unnamed_37 = fragment_unnamed_22.x < 0.0f;
				if ((int(fragment_unnamed_37) * (-1)) != 0)
				{
					discard;
				}
				fragment_unnamed_22 = (-_BottomColor.xyz) + _TopColor.xyz;
				fragment_unnamed_22 = (fragment_input_1.xxx * fragment_unnamed_22) + _BottomColor.xyz;
				float4 fragment_unnamed_71 = fragment_unnamed_9;
				float3 fragment_unnamed_79 = (fragment_unnamed_71.xyz * fragment_unnamed_22) + (-unity_FogColor.xyz);
				fragment_unnamed_9.x = fragment_unnamed_79.x;
				fragment_unnamed_9.y = fragment_unnamed_79.y;
				fragment_unnamed_9.z = fragment_unnamed_79.z;
				fragment_output_0.w = fragment_unnamed_9.w;
				fragment_unnamed_94 = fragment_input_2 * unity_FogParams.x;
				fragment_unnamed_94 *= (-fragment_unnamed_94);
				fragment_unnamed_94 = exp2(fragment_unnamed_94);
				float3 fragment_unnamed_114 = (fragment_unnamed_94.xxx * fragment_unnamed_9.xyz) + unity_FogColor.xyz;
				fragment_output_0.x = fragment_unnamed_114.x;
				fragment_output_0.y = fragment_unnamed_114.y;
				fragment_output_0.z = fragment_unnamed_114.z;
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

			#endif // defined(FOG_EXP2) && defined(INSTANCING_ON) && !defined(FOG_LINEAR) && !defined(FOG_EXP)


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
}
