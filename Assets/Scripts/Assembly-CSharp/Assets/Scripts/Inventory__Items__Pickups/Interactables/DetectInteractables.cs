using System;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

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
			uiParent.transform.parent.SetParent(null);
		}

		private void FixedUpdate()
		{
			Collider[] array = Physics.OverlapSphere(base.transform.position, interactableRange, whatIsInteractable);
			if ((UnityEngine.Object)currentInteractable != null && !currentInteractable.CompareTag(tagInteractable))
			{
				StopHovering();
			}
			GameObject gameObject = null;
			float num = float.MaxValue;
			Collider[] array2 = array;
			foreach (Collider collider in array2)
			{
				if (collider.gameObject.CompareTag(tagInteractable))
				{
					float num2 = Vector3.Distance(base.transform.position, collider.ClosestPoint(base.transform.position));
					if (num2 < num)
					{
						BaseInteractable component = collider.gameObject.GetComponent<BaseInteractable>();
						if (!((UnityEngine.Object)component == null) && component.CanInteract())
						{
							gameObject = collider.gameObject;
							num = num2;
						}
					}
				}
			}
			if ((UnityEngine.Object)currentInteractable != null && (UnityEngine.Object)gameObject != (UnityEngine.Object)currentInteractable.gameObject)
			{
				StopHovering();
			}
			if ((UnityEngine.Object)gameObject != null)
			{
				if ((UnityEngine.Object)currentInteractable == null || (UnityEngine.Object)currentInteractable.gameObject != (UnityEngine.Object)gameObject)
				{
					StartHovering(gameObject);
				}
			}
			else
			{
				currentInteractable = null;
			}
		}

		public void TryInteract()
		{
			if (CanInteract() && !((UnityEngine.Object)currentInteractable == null))
			{
				bool arg = currentInteractable.Interact();
				if ((UnityEngine.Object)currentInteractable == null)
				{
					StopHovering();
				}
				A_Interacted?.Invoke(currentInteractable, arg);
			}
		}

		private bool CanInteract()
		{
			if (UiManager.Instance.encounterWindows.encounterInProgress)
			{
				return false;
			}
			return !MyPlayer.Instance.isTeleporting;
		}

		private void Update()
		{
			if (animationTime < animateOverTime)
			{
				animationTime = Mathf.Clamp(animationTime + MyTime.deltaTime, 0f, animateOverTime);
				if (animationTime >= animateOverTime && (UnityEngine.Object)currentInteractable == null)
				{
					uiParent.gameObject.SetActive(false);
					return;
				}
			}
			if ((UnityEngine.Object)currentInteractable != null)
			{
				Vector3 vector = currentInteractable.GetOffset() + new Vector3(0f, 3f, 0f);
				uiParent.transform.position = currentInteractable.transform.position + vector;
			}
			float t = Easing.InOutCirc(animationTime / animateOverTime);
			uiParent.transform.localScale = Vector3.Lerp(fromScale, toScale, t);
		}

		private void StartHovering(GameObject newObject)
		{
			currentInteractable = newObject.GetComponent<BaseInteractable>();
			currentInteractable.StartHover(this);
			animationTime = 0f;
			RefreshGlyphContainer();
			uiParent.gameObject.SetActive(true);
			uiParent.transform.localScale = Vector3.zero;
			fromScale = uiParent.transform.localScale;
			toScale = Vector3.one;
		}

		public void RefreshCurrentInteractable()
		{
			if (!((UnityEngine.Object)currentInteractable == null))
			{
				RefreshGlyphContainer();
			}
		}

		private void StopHovering()
		{
			if (!((UnityEngine.Object)uiParent == null) && !((UnityEngine.Object)uiParent.gameObject == null))
			{
				fromScale = uiParent.transform.localScale;
				toScale = Vector3.zero;
				if ((UnityEngine.Object)currentInteractable != null)
				{
					currentInteractable.StopHover();
				}
				animationTime = 0f;
			}
		}

		public void InteractableDestroyed()
		{
			StopHovering();
		}

		private void RefreshGlyphContainer()
		{
			glyphContainer.SetAction("Interact");
			t_interact.text = currentInteractable.GetInteractString();
		}

		public DetectInteractables()
		{
			interactableRange = 5f;
			tagInteractable = "Interactable";
			animateOverTime = 0.3f;
		}
	}
}
