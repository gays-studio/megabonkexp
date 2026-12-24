using System;
using Cpp2IlInjected;

namespace Rewired
{
	public sealed class FlightYokeTemplate : ControllerTemplate, IFlightYokeTemplate, IControllerTemplate
	{
		public static readonly Guid typeGuid;

		public const int elementId_rotateYoke = 0;

		public const int elementId_yokeZ = 1;

		public const int elementId_leftPaddle = 59;

		public const int elementId_rightPaddle = 60;

		public const int elementId_lever1Axis = 2;

		public const int elementId_lever1MinDetent = 64;

		public const int elementId_lever2Axis = 3;

		public const int elementId_lever2MinDetent = 65;

		public const int elementId_lever3Axis = 4;

		public const int elementId_lever3MinDetent = 66;

		public const int elementId_lever4Axis = 5;

		public const int elementId_lever4MinDetent = 67;

		public const int elementId_lever5Axis = 6;

		public const int elementId_lever5MinDetent = 68;

		public const int elementId_leftGripButton1 = 7;

		public const int elementId_leftGripButton2 = 8;

		public const int elementId_leftGripButton3 = 9;

		public const int elementId_leftGripButton4 = 10;

		public const int elementId_leftGripButton5 = 11;

		public const int elementId_leftGripButton6 = 12;

		public const int elementId_rightGripButton1 = 13;

		public const int elementId_rightGripButton2 = 14;

		public const int elementId_rightGripButton3 = 15;

		public const int elementId_rightGripButton4 = 16;

		public const int elementId_rightGripButton5 = 17;

		public const int elementId_rightGripButton6 = 18;

		public const int elementId_centerButton1 = 19;

		public const int elementId_centerButton2 = 20;

		public const int elementId_centerButton3 = 21;

		public const int elementId_centerButton4 = 22;

		public const int elementId_centerButton5 = 23;

		public const int elementId_centerButton6 = 24;

		public const int elementId_centerButton7 = 25;

		public const int elementId_centerButton8 = 26;

		public const int elementId_wheel1Up = 53;

		public const int elementId_wheel1Down = 54;

		public const int elementId_wheel1Press = 55;

		public const int elementId_wheel2Up = 56;

		public const int elementId_wheel2Down = 57;

		public const int elementId_wheel2Press = 58;

		public const int elementId_leftGripHatUp = 27;

		public const int elementId_leftGripHatUpRight = 28;

		public const int elementId_leftGripHatRight = 29;

		public const int elementId_leftGripHatDownRight = 30;

		public const int elementId_leftGripHatDown = 31;

		public const int elementId_leftGripHatDownLeft = 32;

		public const int elementId_leftGripHatLeft = 33;

		public const int elementId_leftGripHatUpLeft = 34;

		public const int elementId_rightGripHatUp = 35;

		public const int elementId_rightGripHatUpRight = 36;

		public const int elementId_rightGripHatRight = 37;

		public const int elementId_rightGripHatDownRight = 38;

		public const int elementId_rightGripHatDown = 39;

		public const int elementId_rightGripHatDownLeft = 40;

		public const int elementId_rightGripHatLeft = 41;

		public const int elementId_rightGripHatUpLeft = 42;

		public const int elementId_consoleButton1 = 43;

		public const int elementId_consoleButton2 = 44;

		public const int elementId_consoleButton3 = 45;

		public const int elementId_consoleButton4 = 46;

		public const int elementId_consoleButton5 = 47;

		public const int elementId_consoleButton6 = 48;

		public const int elementId_consoleButton7 = 49;

		public const int elementId_consoleButton8 = 50;

		public const int elementId_consoleButton9 = 51;

		public const int elementId_consoleButton10 = 52;

		public const int elementId_mode1 = 61;

		public const int elementId_mode2 = 62;

		public const int elementId_mode3 = 63;

		public const int elementId_yoke = 69;

		public const int elementId_lever1 = 70;

		public const int elementId_lever2 = 71;

		public const int elementId_lever3 = 72;

		public const int elementId_lever4 = 73;

		public const int elementId_lever5 = 74;

		public const int elementId_leftGripHat = 75;

		public const int elementId_rightGripHat = 76;

		IControllerTemplateButton IFlightYokeTemplate.leftPaddle
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4D53) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.rightPaddle
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4D93) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.leftGripButton1
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4DD3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.leftGripButton2
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4E13) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.leftGripButton3
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4E53) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.leftGripButton4
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4E93) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.leftGripButton5
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4ED3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.leftGripButton6
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4F13) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.rightGripButton1
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4F53) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.rightGripButton2
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4F93) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.rightGripButton3
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C4FD3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.rightGripButton4
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5013) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.rightGripButton5
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5053) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.rightGripButton6
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5093) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.centerButton1
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C50D3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.centerButton2
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5113) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.centerButton3
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5153) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.centerButton4
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5193) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.centerButton5
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C51D3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.centerButton6
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5213) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.centerButton7
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5253) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.centerButton8
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5293) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.wheel1Up
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C52D3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.wheel1Down
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5313) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.wheel1Press
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5353) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.wheel2Up
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5393) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.wheel2Down
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C53D3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.wheel2Press
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5413) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.consoleButton1
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5453) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.consoleButton2
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5493) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.consoleButton3
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C54D3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.consoleButton4
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5513) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.consoleButton5
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5553) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.consoleButton6
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5593) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.consoleButton7
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C55D3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.consoleButton8
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5613) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.consoleButton9
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5653) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.consoleButton10
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5693) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.mode1
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C56D3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.mode2
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5713) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton IFlightYokeTemplate.mode3
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5753) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateYoke IFlightYokeTemplate.yoke
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5793) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateThrottle IFlightYokeTemplate.lever1
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C57D3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateThrottle IFlightYokeTemplate.lever2
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5813) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateThrottle IFlightYokeTemplate.lever3
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5853) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateThrottle IFlightYokeTemplate.lever4
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5893) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateThrottle IFlightYokeTemplate.lever5
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C58D3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateHat IFlightYokeTemplate.leftGripHat
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5913) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateHat IFlightYokeTemplate.rightGripHat
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5953) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		public FlightYokeTemplate(object payload)
		{
			//IL_0009: Expected O, but got I4
			base._002Ector(0);
		}

		static FlightYokeTemplate()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C59B2) is corrupt (Mismatched instance parameter. Expecting an instance of System.Guid, actually {'il2cppMethodInfo' (type System.Reflection.MethodInfo)}) and cannot be created as IL.");
		}
	}
}
