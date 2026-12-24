using System;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Chests
{
	public class InteractableChest : BaseInteractable
	{
		public EChest chestType;

		private float rotation;

		public Transform icon;

		public static Action A_ChestBought;

		public static Action A_ChestOpened;

		private bool opening;

		private bool isHoveringAndCantAfford;

		public bool isInCrypt;

		public bool isShownInDebug;

		public static string debugName;

		public static string debugNameCrypt;

		private void Awake()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22A2011) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private new void OnDestroy()
		{
			throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x22A20E5) is corrupt (FieldRead is null) and cannot be created as IL.");
		}

		private new void Start()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22A21E0) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public override bool Interact()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22A239A) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void OpenChestImplementation()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22A2645) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnChestWindowClose()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22A29AD) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override string GetInteractString()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22A2FB1) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void FixedUpdate()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22A30A6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public override Color GetColor()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22A3126) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private int GetPrice()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x22A2ED6) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool CanAfford()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22A2535) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override bool ShowInDebug()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22A3543) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		public override string GetDebugName()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22A35A7) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		private void OnDisable()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22A35E8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override bool CanInteract()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22A3690) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public InteractableChest()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22A36B0) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		static InteractableChest()
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x22A3724) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}
	}
}
