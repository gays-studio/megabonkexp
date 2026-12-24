using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.Interactables
{
	public class InteractablePot : BaseInteractable
	{
		public GameObject goldPrefab;

		public GameObject xpPrefab;

		public GameObject hpPrefab;

		public GameObject silverPrefab;

		public GameObject potBreakFx;

		private bool broken;

		public bool isBig;

		public bool isSilver;

		public LocalizedString localizedString;

		private string potLuckMovingStatName;

		private float luckPerPot;

		public bool isInCrypt;

		public static string debugName;

		public static string debugNameSilver;

		public static string debugNameCrypt;

		public static string debugGraveyardName;

		public override bool Interact()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22A634A) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void GiveLuck()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22A7389) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private int GetXp()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22A6D3B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SpawnStuff(EPickup ePickup, int value, float pickupDelay, int amount)
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x22A714C) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override string GetInteractString()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22A757B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override bool ShowInDebug()
		{
			throw new AnalysisFailedException("An action of type EqualRegisterSetAction at (0x22A7597) is corrupt (Missing a comparison argument) and cannot be created as IL.");
		}

		public override string GetDebugName()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22A75E2) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnDisable()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22A7818) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public InteractablePot()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22A78AD) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		static InteractablePot()
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x22A7965) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}
	}
}
