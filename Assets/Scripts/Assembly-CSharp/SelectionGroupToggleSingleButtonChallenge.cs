using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class SelectionGroupToggleSingleButtonChallenge : SelectionGroupToggleSingleButton
{
	public static Action<SelectionGroupToggleSingleButtonChallenge> A_ChallengeHovered;

	public TextMeshProUGUI t_name;

	public TextMeshProUGUI t_silver;

	public GameObject completedIcon;

	public GameObject completedOverlay;

	public bool isShowing
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x23B6C76) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	public ChallengeData challengeData
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x23B6C97) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x23B6CA7) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}
	}

	public void Set(ChallengeData challengeData)
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x23AA24A) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	private void SetVisible()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23B6E43) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void SetHidden()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23B6D75) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public override void StartHover()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23B6F70) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public override void StopHover()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23B6FB0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public SelectionGroupToggleSingleButtonChallenge()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23B6FC0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
