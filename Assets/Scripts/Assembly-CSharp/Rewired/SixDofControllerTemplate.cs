using System;
using Cpp2IlInjected;

namespace Rewired
{
	public sealed class SixDofControllerTemplate : ControllerTemplate, ISixDofControllerTemplate, IControllerTemplate
	{
		public static readonly Guid typeGuid;

		public const int elementId_positionX = 1;

		public const int elementId_positionY = 2;

		public const int elementId_positionZ = 0;

		public const int elementId_rotationX = 3;

		public const int elementId_rotationY = 5;

		public const int elementId_rotationZ = 4;

		public const int elementId_throttle1Axis = 6;

		public const int elementId_throttle1MinDetent = 50;

		public const int elementId_throttle2Axis = 7;

		public const int elementId_throttle2MinDetent = 51;

		public const int elementId_extraAxis1 = 8;

		public const int elementId_extraAxis2 = 9;

		public const int elementId_extraAxis3 = 10;

		public const int elementId_extraAxis4 = 11;

		public const int elementId_button1 = 12;

		public const int elementId_button2 = 13;

		public const int elementId_button3 = 14;

		public const int elementId_button4 = 15;

		public const int elementId_button5 = 16;

		public const int elementId_button6 = 17;

		public const int elementId_button7 = 18;

		public const int elementId_button8 = 19;

		public const int elementId_button9 = 20;

		public const int elementId_button10 = 21;

		public const int elementId_button11 = 22;

		public const int elementId_button12 = 23;

		public const int elementId_button13 = 24;

		public const int elementId_button14 = 25;

		public const int elementId_button15 = 26;

		public const int elementId_button16 = 27;

		public const int elementId_button17 = 28;

		public const int elementId_button18 = 29;

		public const int elementId_button19 = 30;

		public const int elementId_button20 = 31;

		public const int elementId_button21 = 55;

		public const int elementId_button22 = 56;

		public const int elementId_button23 = 57;

		public const int elementId_button24 = 58;

		public const int elementId_button25 = 59;

		public const int elementId_button26 = 60;

		public const int elementId_button27 = 61;

		public const int elementId_button28 = 62;

		public const int elementId_button29 = 63;

		public const int elementId_button30 = 64;

		public const int elementId_button31 = 65;

		public const int elementId_button32 = 66;

		public const int elementId_hat1Up = 32;

		public const int elementId_hat1UpRight = 33;

		public const int elementId_hat1Right = 34;

		public const int elementId_hat1DownRight = 35;

		public const int elementId_hat1Down = 36;

		public const int elementId_hat1DownLeft = 37;

		public const int elementId_hat1Left = 38;

		public const int elementId_hat1UpLeft = 39;

		public const int elementId_hat2Up = 40;

		public const int elementId_hat2UpRight = 41;

		public const int elementId_hat2Right = 42;

		public const int elementId_hat2DownRight = 43;

		public const int elementId_hat2Down = 44;

		public const int elementId_hat2DownLeft = 45;

		public const int elementId_hat2Left = 46;

		public const int elementId_hat2UpLeft = 47;

		public const int elementId_hat1 = 48;

		public const int elementId_hat2 = 49;

		public const int elementId_throttle1 = 52;

		public const int elementId_throttle2 = 53;

		public const int elementId_stick = 54;

		IControllerTemplateAxis ISixDofControllerTemplate.extraAxis1
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5B53) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateAxis ISixDofControllerTemplate.extraAxis2
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5B93) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateAxis ISixDofControllerTemplate.extraAxis3
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5BD3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateAxis ISixDofControllerTemplate.extraAxis4
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5C13) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton ISixDofControllerTemplate.button1
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5C53) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton ISixDofControllerTemplate.button2
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5C93) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton ISixDofControllerTemplate.button3
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5CD3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton ISixDofControllerTemplate.button4
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5D13) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton ISixDofControllerTemplate.button5
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5D53) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton ISixDofControllerTemplate.button6
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5D93) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton ISixDofControllerTemplate.button7
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5DD3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton ISixDofControllerTemplate.button8
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5E13) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton ISixDofControllerTemplate.button9
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5E53) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton ISixDofControllerTemplate.button10
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5E93) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton ISixDofControllerTemplate.button11
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5ED3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton ISixDofControllerTemplate.button12
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5F13) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton ISixDofControllerTemplate.button13
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5F53) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton ISixDofControllerTemplate.button14
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5F93) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton ISixDofControllerTemplate.button15
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5FD3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton ISixDofControllerTemplate.button16
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C6013) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton ISixDofControllerTemplate.button17
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C6053) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton ISixDofControllerTemplate.button18
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C6093) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton ISixDofControllerTemplate.button19
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C60D3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton ISixDofControllerTemplate.button20
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C6113) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton ISixDofControllerTemplate.button21
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C6153) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton ISixDofControllerTemplate.button22
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C6193) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton ISixDofControllerTemplate.button23
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C61D3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton ISixDofControllerTemplate.button24
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C6213) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton ISixDofControllerTemplate.button25
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C6253) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton ISixDofControllerTemplate.button26
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C6293) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton ISixDofControllerTemplate.button27
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C62D3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton ISixDofControllerTemplate.button28
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C6313) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton ISixDofControllerTemplate.button29
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C6353) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton ISixDofControllerTemplate.button30
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C6393) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton ISixDofControllerTemplate.button31
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C63D3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateButton ISixDofControllerTemplate.button32
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C6413) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateHat ISixDofControllerTemplate.hat1
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C6453) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateHat ISixDofControllerTemplate.hat2
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C6493) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateThrottle ISixDofControllerTemplate.throttle1
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C64D3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateThrottle ISixDofControllerTemplate.throttle2
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C6513) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateStick6D ISixDofControllerTemplate.stick
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C6553) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		public SixDofControllerTemplate(object payload)
		{
			//IL_0009: Expected O, but got I4
			base._002Ector(0);
		}

		static SixDofControllerTemplate()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C65B2) is corrupt (Mismatched instance parameter. Expecting an instance of System.Guid, actually {'il2cppMethodInfo' (type System.Reflection.MethodInfo)}) and cannot be created as IL.");
		}
	}
}
