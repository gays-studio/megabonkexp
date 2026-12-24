using System;
using Cpp2IlInjected;

public class MyButtonShop : MyButtonNormal
{
	public ShopContainer shopContainer;

	public static Action<ShopContainer> A_Clicked;

	public static Action<ShopContainer> A_Select;

	public override void StartHover()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2391CD6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public override void StopHover()
	{
	}

	protected override void OnClick()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2391DB6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public MyButtonShop()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2391E50) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
