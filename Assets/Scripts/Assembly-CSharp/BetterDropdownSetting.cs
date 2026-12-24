using Cpp2IlInjected;
using TMPro;

public class BetterDropdownSetting : BetterSetting
{
	public TextMeshProUGUI title;

	public MyButton resButton;

	public override void ControllerInputDir(int dir, float multiplier)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x219DBEB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	protected override void OnSetting()
	{
	}

	public void ValueChanged()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x219DC38) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	protected override void ShowValue()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x219DCFA) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private int GetValue()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x219DDFB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
