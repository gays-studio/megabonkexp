using System;
using Cpp2IlInjected;

public class MyButtonUnlock : MyButtonNormal
{
	public UnlockContainer unlockContainer;

	public static Action<UnlockContainer> A_Clicked;

	public override void StartHover()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2392680) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public override void StopHover()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2392690) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	protected override void OnClick()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23926C2) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private new void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x239273D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public MyButtonUnlock()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23927C0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
