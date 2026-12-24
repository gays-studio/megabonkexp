using System;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Interactables
{
	public class DetectInteractables : MonoBehaviour
	{
		private float interactableRange;

		public LayerMask whatIsInteractable;

		private BaseInteractable currentInteractable;

		public TextMeshProUGUI t_interact;

		public Transform uiParent;

		public MyGlyphDisplay glyphContainer;

		private string tagInteractable;

		public static Action<BaseInteractable, bool> A_Interacted;

		private float animationTime;

		private float animateOverTime;

		private Vector3 fromScale;

		private Vector3 toScale;

		private void Awake()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22A55B8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void FixedUpdate()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22A563A) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public void TryInteract()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22A5DB2) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private bool CanInteract()
		{
			throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x22A5F07) is corrupt (FieldRead is null) and cannot be created as IL.");
		}

		private void Update()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22A5FE8) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void StartHovering(GameObject newObject)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22A5C3A) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void RefreshCurrentInteractable()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22A6236) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void StopHovering()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22A5B07) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public void InteractableDestroyed()
		{
			StopHovering();
		}

		private void RefreshGlyphContainer()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22A61A5) is corrupt (Mismatched instance parameter. Expecting an instance of MyGlyphDisplay, actually {'this' (function parameter, type Assets.Scripts.Inventory__Items__Pickups.Interactables.DetectInteractables)}) and cannot be created as IL.");
		}

		public DetectInteractables()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22A6290) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
