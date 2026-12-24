using System;
using UnityEngine;

public class MyButtonUnlock : MyButtonNormal
{
	public UnlockContainer unlockContainer;

	public static Action<UnlockContainer> A_Clicked;

	public override void StartHover()
	{
		isHovering = true;
	}

	public override void StopHover()
	{
		isHovering = false;
	}

	protected override void OnClick()
	{
		if (!(selectedAtTime > Time.time - 0.15f))
		{
			A_Clicked?.Invoke(unlockContainer);
		}
	}

	private new void Update()
	{
		base.Update();
		if (selectedAtTime <= Time.time - 0.05f && isHovering && MyInputManager.GetButtonDown(MyInputManager.UISubmit))
		{
			unlockContainer.ToggleActivation();
		}
	}
}
