using System;
using System.Collections.Generic;
using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;
using UnityEngine;

public class InteractableShrineChallenge : BaseInteractable
{
	public GameObject minimapIcon;

	public GameObject alertIcon;

	private bool done;

	public GameObject fx;

	private HashSet<Enemy> enemies;

	public static Action A_Completed;

	private bool hasGivenReward;

	public static string debugName;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x230B7C3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private new void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x230B8F3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public override bool Interact()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x230BAC7) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override bool CanInteract()
	{
		throw new AnalysisFailedException("An action of type EqualRegisterSetAction at (0x230C144) is corrupt (Missing a comparison argument) and cannot be created as IL.");
	}

	private void EnemyDied(Enemy enemy)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x230C1BA) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override string GetInteractString()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x230C330) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	public override bool ShowInDebug()
	{
		return true;
	}

	public override string GetDebugName()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x230C36B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public InteractableShrineChallenge()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x230C3C0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	static InteractableShrineChallenge()
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x230C418) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}
}
