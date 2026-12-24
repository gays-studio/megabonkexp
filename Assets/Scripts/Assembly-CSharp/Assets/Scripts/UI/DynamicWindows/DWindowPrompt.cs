using System;
using Cpp2IlInjected;
using TMPro;

namespace Assets.Scripts.UI.DynamicWindows
{
	public class DWindowPrompt : DWindowBase
	{
		public TextMeshProUGUI t_header;

		public TextMeshProUGUI t_content;

		private Action A_Accept;

		public void Set(string header, string content, Action A_Accept)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22191CF) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void Accept()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x221923B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void Close()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22192C5) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public DWindowPrompt()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2219300) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
