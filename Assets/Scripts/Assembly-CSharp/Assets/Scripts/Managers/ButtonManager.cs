using System;
using Cpp2IlInjected;

namespace Assets.Scripts.Managers
{
	public class ButtonManager
	{
		private static MyButton selectedButton2;

		public static Action<MyButton> A_ButtonHover;

		public static bool enabled;

		public static void Refresh()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x225507B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static void SetFirstButton(MyButton button)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2255266) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static void ForceHoverButton(MyButton btn)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22550F6) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static void StartedHoveringButton(MyButton button)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2255384) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static void SetNull()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22554B8) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static MyButton GetCurrentButton()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x225550B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		static ButtonManager()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x225559E) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
