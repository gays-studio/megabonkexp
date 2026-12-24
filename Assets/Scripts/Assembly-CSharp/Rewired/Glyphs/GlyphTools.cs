using System.Collections.Generic;
using Cpp2IlInjected;

namespace Rewired.Glyphs
{
	public static class GlyphTools
	{
		public static bool TryGetActionElementMaps(int playerId, int actionId, AxisRange actionRange, ControllerElementGlyphSelectorOptions options, List<ActionElementMap> workingActionElementMaps, out ActionElementMap aemResult1, out ActionElementMap aemResult2)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21EF427) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static bool TryGetActionElementMaps(InputAction action, AxisRange actionRange, List<ActionElementMap> tempAems, out ActionElementMap aemResult1, out ActionElementMap aemResult2)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21EFAC0) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static ActionElementMap FindFirstFullAxisBinding(List<ActionElementMap> actionElementMaps)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21EFD09) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static ActionElementMap FindFirstBinding(List<ActionElementMap> actionElementMaps, AxisRange actionRange)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21EFEEC) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static bool FindFirstSplitAxisBindingPair(List<ActionElementMap> actionElementMaps, out ActionElementMap negativeAem, out ActionElementMap positiveAem)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21EFDE3) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static bool IsMousePrioritizedOverKeyboard(ControllerElementGlyphSelectorOptions options)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21EF943) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static int GetElementMapsWithAction(Player player, ControllerType controllerType, int controllerId, int actionId, bool skipDisabledMaps, List<ActionElementMap> results)
		{
			throw new AnalysisFailedException("An action of type Implicit4ByteFieldReadAction at (0x21EF9BE) is corrupt (Local local6 has been stripped out for being unused, so doesn't have a variable.) and cannot be created as IL.");
		}

		private static int GetElementMapsWithAction(Player player, ControllerType controllerType, int actionId, bool skipDisabledMaps, List<ActionElementMap> results)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21EFBEE) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static int GetElementMapsWithAction(Player player, int actionId, bool skipDisabledMaps, List<ActionElementMap> results)
		{
			throw new AnalysisFailedException("An action of type Implicit4ByteFieldReadAction at (0x21EFC4B) is corrupt (Local local4 has been stripped out for being unused, so doesn't have a variable.) and cannot be created as IL.");
		}

		private static int RemoveInvalidElementMaps(Player player, List<ActionElementMap> results, int startIndex)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21F00EB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}
