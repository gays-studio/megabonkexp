using Cpp2IlInjected;
using TMPro;

public class EnumSetting : BetterSetting
{
	public TextMeshProUGUI valueText;

	public void UpdateValue(int dir)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x219EBF4) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override void ControllerInputDir(int dir, float multiplier)
	{
		UpdateValue(dir);
	}

	protected override void ShowValue()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x219ED6D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private int GetValue()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x219ECBB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
