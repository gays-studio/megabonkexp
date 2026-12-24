using System;
using Cpp2IlInjected;

namespace Rewired.Internal
{
	public static class ControllerTemplateFactory
	{
		private static readonly Type[] _defaultTemplateTypes;

		private static readonly Type[] _defaultTemplateInterfaceTypes;

		public static Type[] templateTypes
		{
			get
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21DF8FB) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		public static Type[] templateInterfaceTypes
		{
			get
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21DF96B) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		public static IControllerTemplate Create(Guid typeGuid, object payload)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21DFA5C) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		static ControllerTemplateFactory()
		{
			throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x21DFD23) is corrupt (Missing created local or type of array) and cannot be created as IL.");
		}
	}
}
