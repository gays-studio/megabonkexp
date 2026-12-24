using Assets.Scripts.Game.Other;
using Cpp2IlInjected;
using UnityEngine;

public class SelectionGroupToggleSingleButtonTier : SelectionGroupToggleSingleButton
{
	public GameObject completedIcon;

	public GameObject alert;

	private RunConfig runConfig;

	private void Start()
	{
	}

	public void SetCompleted(bool completed, RunConfig runConfig)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23B1095) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type SelectionGroupToggleSingleButtonTier)}) and cannot be created as IL.");
	}

	protected override void OnClick()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23B702A) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type SelectionGroupToggleSingleButtonTier)}) and cannot be created as IL.");
	}

	public SelectionGroupToggleSingleButtonTier()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23B71A0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
