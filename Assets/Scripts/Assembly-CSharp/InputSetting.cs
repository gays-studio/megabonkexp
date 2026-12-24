using Cpp2IlInjected;

public class InputSetting : BetterSetting
{
	public KeyDisplay[] keyDisplays;

	private int listenSlot;

	private new void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x219F0F9) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private new void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x219F283) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnControllerChange(EControllerType controllerType)
	{
		throw new AnalysisFailedException("No IL was generated.");
	}

	public override void ControllerInputDir(int dir, float multiplier)
	{
	}

	protected override void ShowValue()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x219F3A4) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void StartListening(int slot)
	{
	}

	public void SetKey(int keyCode)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x219F527) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
