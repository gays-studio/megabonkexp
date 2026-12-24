using System;
using UnityEngine;
using UnityEngine.UI;

public class MyButtonSetting : MyButton
{
	public BetterSetting betterSetting;

	public MaskableGraphic background;

	public Color defaultColor;

	public Color hoverColor;

	public Action A_StartHover;

	public Action A_StopHover;

	private float nextUpdateTime;

	private int holdingDir;

	private float cooldownTimer;

	private float multiplier;

	private float canUseHorizontalTime;

	public override void StartHover()
	{
		background.color = hoverColor;
		isHovering = true;
		ResetCooldown();
		ResetCanUseHorizontalTime();
		A_StartHover?.Invoke();
	}

	private void ResetCanUseHorizontalTime()
	{
		canUseHorizontalTime = Time.time + 0.2f;
	}

	public override void StopHover()
	{
		background.color = defaultColor;
		isHovering = false;
		A_StopHover?.Invoke();
	}

	protected override void OnClick()
	{
	}

	private new void Update()
	{
		base.Update();
		if (betterSetting.IsDisabled())
		{
			holdingDir = 0;
		}
		else
		{
			if (!isHovering || Time.time < canUseHorizontalTime)
			{
				return;
			}
			if (isHovering)
			{
				if (MyInputManager.GetAxis(MyInputManager.UIHorizontal) > 0.5f)
				{
					if (holdingDir != 1)
					{
						ResetCooldown();
					}
					holdingDir = 1;
				}
				else if (MyInputManager.GetAxis(MyInputManager.UIHorizontal) < -0.5f)
				{
					if (holdingDir != -1)
					{
						ResetCooldown();
					}
					holdingDir = -1;
				}
				else
				{
					if (holdingDir != 0)
					{
						ResetCooldown();
					}
					holdingDir = 0;
				}
			}
			if (!(Time.time < nextUpdateTime))
			{
				nextUpdateTime = Time.time + cooldownTimer;
				cooldownTimer *= 0.6f;
				multiplier *= 1.015f;
				cooldownTimer = Mathf.Clamp(cooldownTimer, 0.01f, 0.35f);
				if (holdingDir != 0)
				{
					betterSetting.ControllerInputDir(holdingDir, multiplier);
					AudioManager.Instance?.PlayButtonSelect();
				}
			}
		}
	}

	private void ResetCooldown()
	{
		cooldownTimer = 0.3f;
		multiplier = 1f;
		nextUpdateTime = Time.time;
	}
}
