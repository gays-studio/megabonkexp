using Cpp2IlInjected;
using TMPro;

namespace Assets.Scripts.UI.DynamicWindows
{
	public class DWindow : DWindowBase
	{
		public TextMeshProUGUI t_header;

		public TextMeshProUGUI t_content;

		public TextMeshProUGUI t_button;

		public void Set(string header, string content, string buttonText = "Okey")
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x221904F) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void Close()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22190F5) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public DWindow()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2219130) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
