Shader "Hidden/PostProcessing/Debug/Histogram"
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
			GpuProgramID 55896

			HLSLPROGRAM

			// https://docs.unity3d.com/Manual/SL-PragmaDirectives.html
			#pragma vertex vert
			#pragma fragment frag


			float2 _Params;

			struct _HistogramBuffer_type
			{
				uint value[1];
			};

			ByteAddressBuffer vertex_unnamed_15;

			static float4 gl_Position;
			static float3 vertex_input_0;
			static float vertex_output_1;
			static float2 vertex_output_0;

			struct Vertex_Stage_Input
			{
				float3 vertex_input_0 : POSITION0; // in_POSITION0
			};

			struct Vertex_Stage_Output
			{
				float2 vertex_output_0 : TEXCOORD0; // vs_TEXCOORD0
				float vertex_output_1 : TEXCOORD1; // vs_TEXCOORD1
				float4 gl_Position : SV_Position;
			};

			static uint vertex_unnamed_8;
			static uint vertex_unnamed_21;
			static float2 vertex_unnamed_1580;

			void vert_main()
			{
				vertex_unnamed_8 = vertex_unnamed_15.Load<uint>(0);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(4);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(8);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(12);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(16);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(20);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(24);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(28);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(32);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(36);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(40);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(44);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(48);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(52);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(56);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(60);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(64);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(68);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(72);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(76);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(80);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(84);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(88);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(92);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(96);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(100);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(104);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(108);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(112);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(116);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(120);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(124);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(128);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(132);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(136);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(140);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(144);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(148);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(152);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(156);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(160);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(164);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(168);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(172);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(176);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(180);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(184);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(188);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(192);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(196);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(200);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(204);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(208);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(212);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(216);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(220);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(224);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(228);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(232);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(236);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(240);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(244);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(248);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(252);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(256);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(260);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(264);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(268);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(272);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(276);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(280);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(284);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(288);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(292);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(296);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(300);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(304);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(308);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(312);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(316);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(320);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(324);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(328);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(332);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(336);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(340);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(344);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(348);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(352);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(356);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(360);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(364);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(368);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(372);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(376);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(380);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(384);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(388);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(392);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(396);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(400);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(404);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(408);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(412);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(416);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(420);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(424);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(428);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(432);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(436);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(440);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(444);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(448);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(452);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(456);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(460);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(464);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(468);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(472);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(476);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(480);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(484);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(488);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(492);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(496);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(500);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(504);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(508);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(512);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(516);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				gl_Position.x = vertex_input_0.xy.x;
				gl_Position.y = vertex_input_0.xy.y;
				gl_Position.z = 0.0f;
				gl_Position.w = 1.0f;
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(520);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(524);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(528);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(532);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(536);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(540);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(544);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(548);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(552);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(556);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(560);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(564);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(568);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(572);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(576);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(580);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(584);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(588);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(592);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(596);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(600);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(604);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(608);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(612);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(616);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(620);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(624);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(628);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(632);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(636);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(640);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(644);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(648);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(652);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(656);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(660);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(664);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(668);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(672);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(676);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(680);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(684);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(688);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(692);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(696);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(700);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(704);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(708);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(712);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(716);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(720);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(724);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(728);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(732);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(736);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(740);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(744);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(748);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(752);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(756);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(760);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(764);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(768);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(772);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(776);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(780);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(784);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(788);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(792);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(796);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(800);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(804);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(808);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(812);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(816);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(820);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(824);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(828);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(832);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(836);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(840);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(844);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(848);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(852);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(856);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(860);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(864);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(868);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(872);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(876);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(880);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(884);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(888);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(892);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(896);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(900);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(904);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(908);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(912);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(916);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(920);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(924);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(928);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(932);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(936);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(940);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(944);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(948);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(952);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(956);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(960);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(964);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(968);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(972);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(976);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(980);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(984);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(988);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(992);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(996);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(1000);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(1004);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(1008);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(1012);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(1016);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_21 = vertex_unnamed_15.Load<uint>(1020);
				vertex_unnamed_8 = max(vertex_unnamed_21, vertex_unnamed_8);
				vertex_unnamed_1580.x = float(vertex_unnamed_8);
				vertex_output_1 = _Params.y / vertex_unnamed_1580.x;
				vertex_unnamed_1580 = vertex_input_0.xy + 1.0f.xx;
				vertex_output_0 = vertex_unnamed_1580 * 0.5f.xx;
			}

			Vertex_Stage_Output vert(Vertex_Stage_Input stage_input)
			{
				vertex_input_0 = stage_input.vertex_input_0;
				vert_main();
				Vertex_Stage_Output stage_output;
				stage_output.gl_Position = gl_Position;
				stage_output.vertex_output_1 = vertex_output_1;
				stage_output.vertex_output_0 = vertex_output_0;
				return stage_output;
			}


			float2 _Params;

			struct _HistogramBuffer_type
			{
				uint value[1];
			};

			ByteAddressBuffer fragment_unnamed_44;

			static float2 fragment_input_0;
			static float fragment_input_1;
			static float4 fragment_output_0;

			struct Fragment_Stage_Input
			{
				float2 fragment_input_0 : TEXCOORD0; // vs_TEXCOORD0
				float fragment_input_1 : TEXCOORD1; // vs_TEXCOORD1
			};

			struct Fragment_Stage_Output
			{
				float4 fragment_output_0 : SV_Target0;
			};

			static float fragment_unnamed_8;
			static float2 fragment_unnamed_20;
			static uint2 fragment_unnamed_28;
			static float fragment_unnamed_55;
			static uint fragment_unnamed_59;
			static bool fragment_unnamed_110;

			void frag_main()
			{
				fragment_unnamed_8 = fragment_input_0.x * 255.0f;
				fragment_unnamed_20.x = floor(fragment_unnamed_8);
				fragment_unnamed_8 = frac(fragment_unnamed_8);
				fragment_unnamed_28.x = uint(fragment_unnamed_20.x);
				fragment_unnamed_28.y = fragment_unnamed_28.x + 1u;
				fragment_unnamed_28.x = fragment_unnamed_44.Load<uint>(fragment_unnamed_28.x * 4 + 0);
				fragment_unnamed_20 = float2(fragment_unnamed_28);
				fragment_unnamed_55 = min(fragment_unnamed_20.y, 255.0f);
				fragment_unnamed_59 = uint(fragment_unnamed_55);
				fragment_unnamed_59 = fragment_unnamed_44.Load<uint>(fragment_unnamed_59 * 4 + 0);
				fragment_unnamed_20.y = float(fragment_unnamed_59);
				fragment_unnamed_20 *= fragment_input_1.xx;
				fragment_unnamed_55 = fragment_unnamed_8 * fragment_unnamed_20.y;
				fragment_unnamed_8 = (-fragment_unnamed_8) + 1.0f;
				fragment_unnamed_8 = (fragment_unnamed_20.x * fragment_unnamed_8) + fragment_unnamed_55;
				fragment_unnamed_20.x = fragment_input_0.y * _Params.y;
				fragment_unnamed_20.x = round(fragment_unnamed_20.x);
				fragment_unnamed_28.x = uint(fragment_unnamed_20.x);
				fragment_unnamed_20.x = float(fragment_unnamed_28.x);
				fragment_unnamed_110 = fragment_unnamed_8 >= fragment_unnamed_20.x;
				float3 fragment_unnamed_123 = fragment_unnamed_110 ? 1.0f.xxx : 0.0f.xxx;
				fragment_output_0.x = fragment_unnamed_123.x;
				fragment_output_0.y = fragment_unnamed_123.y;
				fragment_output_0.z = fragment_unnamed_123.z;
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


			ENDHLSL
		}
	}
}
