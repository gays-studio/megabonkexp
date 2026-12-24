using System;
using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Cpp2IlInjected;
using UnityEngine;

public class InteractableShadyGuy : BaseInteractable
{
	public Material matRare;

	public Material matEpic;

	public Material matLegendary;

	public SkinnedMeshRenderer meshRenderer;

	public GameObject smokeFx;

	public RandomSfx purchaseSfx;

	public GameObject[] hideAfterPurchase;

	public EItemRarity rarity;

	public List<ItemData> items;

	public List<int> prices;

	public static InteractableShadyGuy currentlyInteracting;

	private float[] pricesMultipliers;

	public static Action<InteractableShadyGuy> A_ShadyGuyDone;

	private bool done;

	public static string debugName;

	private new void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x230A93B) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void FindItems()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x230AA9D) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void UpdatePrices()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x230ABE3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private new void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x230AEC3) is corrupt (FieldRead is null) and cannot be created as IL.");
	}

	public override bool Interact()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x230AFF7) is corrupt (Mismatched instance parameter. Expecting an instance of Assets.Scripts.UI.InGame.Levelup.EncounterWindows, actually {'this' (function parameter, type InteractableShadyGuy)}) and cannot be created as IL.");
	}

	public override string GetInteractString()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x230B050) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void OnShadyGuyDone()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x230B0F0) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Disappear()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x230B295) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public override bool CanInteract()
	{
		throw new AnalysisFailedException("An action of type EqualRegisterSetAction at (0x230B457) is corrupt (Missing a comparison argument) and cannot be created as IL.");
	}

	public override bool ShowInDebug()
	{
		return true;
	}

	public override string GetDebugName()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x230B48B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public InteractableShadyGuy()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x230B4E0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	static InteractableShadyGuy()
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x230B538) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}
}
