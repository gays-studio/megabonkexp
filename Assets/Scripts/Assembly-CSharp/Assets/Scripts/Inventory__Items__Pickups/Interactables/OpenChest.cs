using System;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Interactables
{
	public class OpenChest : MonoBehaviour
	{
		public EChest chestType;

		private float delay;

		private float readyForPickupTime;

		private bool pickedup;

		public static Action A_Open;

		private void Awake()
		{
		}

		private void OnTriggerStay(Collider other)
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x22A52CA) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool CanPickup()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22A5557) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public OpenChest()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22A55A0) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
