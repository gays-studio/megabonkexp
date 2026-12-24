using System;
using System.Runtime.CompilerServices;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MyButtonQuest : MyButton
{
	public TextMeshProUGUI t_description;

	public TextMeshProUGUI t_reward;

	public TextMeshProUGUI t_progress;

	public TextMeshProUGUI t_claimAmount;

	public RawImage i_icon;

	public RawImage i_progressBar;

	public RawImage i_outline;

	public RawImage i_background;

	public MaskableGraphic i_colorBg;

	public MaskableGraphic i_colorOutline;

	public MaskableGraphic i_completeCheck;

	public GameObject claimOverlay;

	public GameObject incompleteOverlay;

	public GameObject rewardContainer;

	public GameObject hoveringOverlay;

	public Color bgColorDefault;

	public Color bgColorCompleted;

	public static Action<MyButtonQuest> A_Select;

	public static Action<MyButtonQuest> A_Hover;

	public MyAchievement achievement
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2390777) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2390787) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}
	}

	public void Set(MyAchievement achievement)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2390839) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override void StartHover()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2390E13) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type MyButtonQuest)}) and cannot be created as IL.");
	}

	public override void StopHover()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2390E5E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	protected override void OnClick()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2390EA2) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void TryClaimButton()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23910BE) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Claim()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2390F55) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public MyButtonQuest()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2391100) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
