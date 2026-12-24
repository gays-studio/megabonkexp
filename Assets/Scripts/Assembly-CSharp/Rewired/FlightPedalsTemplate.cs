using System;
using Cpp2IlInjected;

namespace Rewired
{
	public sealed class FlightPedalsTemplate : ControllerTemplate, IFlightPedalsTemplate, IControllerTemplate
	{
		public static readonly Guid typeGuid;

		public const int elementId_leftPedal = 0;

		public const int elementId_rightPedal = 1;

		public const int elementId_slide = 2;

		IControllerTemplateAxis IFlightPedalsTemplate.leftPedal
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5A10) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateAxis IFlightPedalsTemplate.rightPedal
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5A53) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		IControllerTemplateAxis IFlightPedalsTemplate.slide
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5A93) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		public FlightPedalsTemplate(object payload)
		{
			//IL_0009: Expected O, but got I4
			base._002Ector(0);
		}

		static FlightPedalsTemplate()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C5AF2) is corrupt (Mismatched instance parameter. Expecting an instance of System.Guid, actually {'il2cppMethodInfo' (type System.Reflection.MethodInfo)}) and cannot be created as IL.");
		}
	}
}
