using System;
using Cpp2IlInjected;

namespace Rewired
{
	public sealed class HOTASTemplate : ControllerTemplate, IHOTASTemplate, IControllerTemplate
	{
		public static readonly Guid typeGuid;

		public const int elementId_stickX = 0;

		public const int elementId_stickY = 1;

		public const int elementId_stickRotate = 2;

		public const int elementId_stickMiniStick1X = 78;

		public const int elementId_stickMiniStick1Y = 79;

		public const int elementId_stickMiniStick1Press = 80;

		public const int elementId_stickMiniStick2X = 81;

		public const int elementId_stickMiniStick2Y = 82;

		public const int elementId_stickMiniStick2Press = 83;

		public const int elementId_stickTrigger = 3;

		public const int elementId_stickTriggerStage2 = 4;

		public const int elementId_stickPinkyButton = 5;

		public const int elementId_stickPinkyTrigger = 154;

		public const int elementId_stickButton1 = 6;

		public const int elementId_stickButton2 = 7;

		public const int elementId_stickButton3 = 8;

		public const int elementId_stickButton4 = 9;

		public const int elementId_stickButton5 = 10;

		public const int elementId_stickButton6 = 11;

		public const int elementId_stickButton7 = 12;

		public const int elementId_stickButton8 = 13;

		public const int elementId_stickButton9 = 14;

		public const int elementId_stickButton10 = 15;

		public const int elementId_stickBaseButton1 = 18;

		public const int elementId_stickBaseButton2 = 19;

		public const int elementId_stickBaseButton3 = 20;

		public const int elementId_stickBaseButton4 = 21;

		public const int elementId_stickBaseButton5 = 22;

		public const int elementId_stickBaseButton6 = 23;

		public const int elementId_stickBaseButton7 = 24;

		public const int elementId_stickBaseButton8 = 25;

		public const int elementId_stickBaseButton9 = 26;

		public const int elementId_stickBaseButton10 = 27;

		public const int elementId_stickBaseButton11 = 161;

		public const int elementId_stickBaseButton12 = 162;

		public const int elementId_stickHat1Up = 28;

		public const int elementId_stickHat1UpRight = 29;

		public const int elementId_stickHat1Right = 30;

		public const int elementId_stickHat1DownRight = 31;

		public const int elementId_stickHat1Down = 32;

		public const int elementId_stickHat1DownLeft = 33;

		public const int elementId_stickHat1Left = 34;

		public const int elementId_stickHat1Up_Left = 35;

		public const int elementId_stickHat2Up = 36;

		public const int elementId_stickHat2Up_right = 37;

		public const int elementId_stickHat2Right = 38;

		public const int elementId_stickHat2Down_Right = 39;

		public const int elementId_stickHat2Down = 40;

		public const int elementId_stickHat2Down_Left = 41;

		public const int elementId_stickHat2Left = 42;

		public const int elementId_stickHat2Up_Left = 43;

		public const int elementId_stickHat3Up = 84;

		public const int elementId_stickHat3Up_Right = 85;

		public const int elementId_stickHat3Right = 86;

		public const int elementId_stickHat3Down_Right = 87;

		public const int elementId_stickHat3Down = 88;

		public const int elementId_stickHat3Down_Left = 89;

		public const int elementId_stickHat3Left = 90;

		public const int elementId_stickHat3Up_Left = 91;

		public const int elementId_stickHat4Up = 92;

		public const int elementId_stickHat4Up_Right = 93;

		public const int elementId_stickHat4Right = 94;

		public const int elementId_stickHat4Down_Right = 95;

		public const int elementId_stickHat4Down = 96;

		public const int elementId_stickHat4Down_Left = 97;

		public const int elementId_stickHat4Left = 98;

		public const int elementId_stickHat4Up_Left = 99;

		public const int elementId_mode1 = 44;

		public const int elementId_mode2 = 45;

		public const int elementId_mode3 = 46;

		public const int elementId_throttle1Axis = 49;

		public const int elementId_throttle2Axis = 155;

		public const int elementId_throttle1MinDetent = 166;

		public const int elementId_throttle2MinDetent = 167;

		public const int elementId_throttleButton1 = 50;

		public const int elementId_throttleButton2 = 51;

		public const int elementId_throttleButton3 = 52;

		public const int elementId_throttleButton4 = 53;

		public const int elementId_throttleButton5 = 54;

		public const int elementId_throttleButton6 = 55;

		public const int elementId_throttleButton7 = 56;

		public const int elementId_throttleButton8 = 57;

		public const int elementId_throttleButton9 = 58;

		public const int elementId_throttleButton10 = 59;

		public const int elementId_throttleBaseButton1 = 60;

		public const int elementId_throttleBaseButton2 = 61;

		public const int elementId_throttleBaseButton3 = 62;

		public const int elementId_throttleBaseButton4 = 63;

		public const int elementId_throttleBaseButton5 = 64;

		public const int elementId_throttleBaseButton6 = 65;

		public const int elementId_throttleBaseButton7 = 66;

		public const int elementId_throttleBaseButton8 = 67;

		public const int elementId_throttleBaseButton9 = 68;

		public const int elementId_throttleBaseButton10 = 69;

		public const int elementId_throttleBaseButton11 = 132;

		public const int elementId_throttleBaseButton12 = 133;

		public const int elementId_throttleBaseButton13 = 134;

		public const int elementId_throttleBaseButton14 = 135;

		public const int elementId_throttleBaseButton15 = 136;

		public const int elementId_throttleSlider1 = 70;

		public const int elementId_throttleSlider2 = 71;

		public const int elementId_throttleSlider3 = 72;

		public const int elementId_throttleSlider4 = 73;

		public const int elementId_throttleDial1 = 74;

		public const int elementId_throttleDial2 = 142;

		public const int elementId_throttleDial3 = 143;

		public const int elementId_throttleDial4 = 144;

		public const int elementId_throttleMiniStickX = 75;

		public const int elementId_throttleMiniStickY = 76;

		public const int elementId_throttleMiniStickPress = 77;

		public const int elementId_throttleWheel1Forward = 145;

		public const int elementId_throttleWheel1Back = 146;

		public const int elementId_throttleWheel1Press = 147;

		public const int elementId_throttleWheel2Forward = 148;

		public const int elementId_throttleWheel2Back = 149;

		public const int elementId_throttleWheel2Press = 150;

		public const int elementId_throttleWheel3Forward = 151;

		public const int elementId_throttleWheel3Back = 152;

		public const int elementId_throttleWheel3Press = 153;

		public const int elementId_throttleHat1Up = 100;

		public const int elementId_throttleHat1Up_Right = 101;

		public const int elementId_throttleHat1Right = 102;

		public const int elementId_throttleHat1Down_Right = 103;

		public const int elementId_throttleHat1Down = 104;

		public const int elementId_throttleHat1Down_Left = 105;

		public const int elementId_throttleHat1Left = 106;

		public const int elementId_throttleHat1Up_Left = 107;

		public const int elementId_throttleHat2Up = 108;

		public const int elementId_throttleHat2Up_Right = 109;

		public const int elementId_throttleHat2Right = 110;

		public const int elementId_throttleHat2Down_Right = 111;

		public const int elementId_throttleHat2Down = 112;

		public const int elementId_throttleHat2Down_Left = 113;

		public const int elementId_throttleHat2Left = 114;

		public const int elementId_throttleHat2Up_Left = 115;

		public const int elementId_throttleHat3Up = 116;

		public const int elementId_throttleHat3Up_Right = 117;

		public const int elementId_throttleHat3Right = 118;

		public const int elementId_throttleHat3Down_Right = 119;

		public const int elementId_throttleHat3Down = 120;

		public const int elementId_throttleHat3Down_Left = 121;

		public const int elementId_throttleHat3Left = 122;

		public const int elementId_throttleHat3Up_Left = 123;

		public const int elementId_throttleHat4Up = 124;

		public const int elementId_throttleHat4Up_Right = 125;

		public const int elementId_throttleHat4Right = 126;

		public const int elementId_throttleHat4Down_Right = 127;

		public const int elementId_throttleHat4Down = 128;

		public const int elementId_throttleHat4Down_Left = 129;

		public const int elementId_throttleHat4Left = 130;

		public const int elementId_throttleHat4Up_Left = 131;

		public const int elementId_leftPedal = 168;

		public const int elementId_rightPedal = 169;

		public const int elementId_slidePedals = 170;

		public const int elementId_stick = 171;

		public const int elementId_stickMiniStick1 = 172;

		public const int elementId_stickMiniStick2 = 173;

		public const int elementId_stickHat1 = 174;

		public const int elementId_stickHat2 = 175;

		public const int elementId_stickHat3 = 176;

		public const int elementId_stickHat4 = 177;

		public const int elementId_throttle1 = 178;

		public const int elementId_throttle2 = 179;

		public const int elementId_throttleMiniStick = 180;

		public const int elementId_throttleHat1 = 181;

		public const int elementId_throttleHat2 = 182;

		public const int elementId_throttleHat3 = 183;

		public const int elementId_throttleHat4 = 184;

		IControllerTemplateButton IHOTASTemplate.stickTrigger
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C36D3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.stickTriggerStage2
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3713) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.stickPinkyButton
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3753) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.stickPinkyTrigger
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3793) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.stickButton1
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C37D3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.stickButton2
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3813) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.stickButton3
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3853) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.stickButton4
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3893) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.stickButton5
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C38D3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.stickButton6
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3913) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.stickButton7
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3953) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.stickButton8
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3993) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.stickButton9
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C39D3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.stickButton10
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3A13) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.stickBaseButton1
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3A53) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.stickBaseButton2
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3A93) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.stickBaseButton3
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3AD3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.stickBaseButton4
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3B13) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.stickBaseButton5
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3B53) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.stickBaseButton6
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3B93) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.stickBaseButton7
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3BD3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.stickBaseButton8
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3C13) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.stickBaseButton9
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3C53) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.stickBaseButton10
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3C93) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.stickBaseButton11
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3CD3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.stickBaseButton12
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3D13) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.mode1
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3D53) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.mode2
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3D93) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.mode3
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3DD3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleButton1
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3E13) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleButton2
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3E53) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleButton3
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3E93) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleButton4
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3ED3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleButton5
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3F13) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleButton6
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3F53) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleButton7
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3F93) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleButton8
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C3FD3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleButton9
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4013) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleButton10
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4053) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleBaseButton1
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4093) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleBaseButton2
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C40D3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleBaseButton3
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4113) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleBaseButton4
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4153) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleBaseButton5
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4193) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleBaseButton6
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C41D3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleBaseButton7
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4213) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleBaseButton8
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4253) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleBaseButton9
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4293) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleBaseButton10
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C42D3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleBaseButton11
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4313) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleBaseButton12
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4353) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleBaseButton13
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4393) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleBaseButton14
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C43D3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleBaseButton15
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4413) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateAxis IHOTASTemplate.throttleSlider1
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4453) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateAxis IHOTASTemplate.throttleSlider2
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4493) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateAxis IHOTASTemplate.throttleSlider3
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C44D3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateAxis IHOTASTemplate.throttleSlider4
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4513) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateAxis IHOTASTemplate.throttleDial1
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4553) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateAxis IHOTASTemplate.throttleDial2
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4593) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateAxis IHOTASTemplate.throttleDial3
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C45D3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateAxis IHOTASTemplate.throttleDial4
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4613) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleWheel1Forward
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4653) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleWheel1Back
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4693) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleWheel1Press
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C46D3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleWheel2Forward
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4713) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleWheel2Back
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4753) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleWheel2Press
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4793) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleWheel3Forward
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C47D3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleWheel3Back
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4813) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IHOTASTemplate.throttleWheel3Press
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4853) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateAxis IHOTASTemplate.leftPedal
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4893) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateAxis IHOTASTemplate.rightPedal
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C48D3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateAxis IHOTASTemplate.slidePedals
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4913) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateStick IHOTASTemplate.stick
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4953) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateThumbStick IHOTASTemplate.stickMiniStick1
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4993) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateThumbStick IHOTASTemplate.stickMiniStick2
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C49D3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateHat IHOTASTemplate.stickHat1
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4A13) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateHat IHOTASTemplate.stickHat2
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4A53) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateHat IHOTASTemplate.stickHat3
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4A93) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateHat IHOTASTemplate.stickHat4
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4AD3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateThrottle IHOTASTemplate.throttle1
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4B13) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateThrottle IHOTASTemplate.throttle2
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4B53) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateThumbStick IHOTASTemplate.throttleMiniStick
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4B93) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateHat IHOTASTemplate.throttleHat1
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4BD3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateHat IHOTASTemplate.throttleHat2
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4C13) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateHat IHOTASTemplate.throttleHat3
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4C53) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateHat IHOTASTemplate.throttleHat4
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4C93) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		public HOTASTemplate(object payload)
		{
			//IL_0009: Expected O, but got I4
			base._002Ector(0);
		}

		static HOTASTemplate()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4CF2) is corrupt (Mismatched instance parameter. Expecting an instance of System.Guid, actually {'il2cppMethodInfo' (type System.Reflection.MethodInfo)}) and cannot be created as IL.");
		}
	}
}
