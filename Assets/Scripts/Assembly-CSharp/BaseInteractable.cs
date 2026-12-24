using System;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using UnityEngine;

public abstract class BaseInteractable : MonoBehaviour
{
	public bool isItemSource;

	private Outline outline;

	protected DetectInteractables detectInteractables;

	public Vector3 textOffset;

	private Vector3 textOffsetCalculated;

	public static Action<string> A_DebugSpawn;

	public static Action<string> A_DebugDisable;

	public bool showOutline = true;

	protected void Start()
	{
		textOffsetCalculated = base.transform.right * textOffset.x + base.transform.up * textOffset.y + base.transform.forward * textOffset.z;
		if (!MapController.IsMainMenu() && isItemSource && ChallengesTracker.HasChallengeModifier("no_items"))
		{
			base.transform.root.gameObject.SetActive(value: false);
		}
		if (ShowInDebug())
		{
			A_DebugSpawn?.Invoke(GetDebugName());
		}
	}

	public void StartHover(DetectInteractables detectInteractables)
	{
		if (!(outline != null))
		{
			this.detectInteractables = detectInteractables;
			if (showOutline)
			{
				outline = base.gameObject.AddComponent<Outline>();
				outline.OutlineMode = Outline.Mode.OutlineVisible;
				outline.OutlineColor = GetColor();
				outline.OutlineWidth = 5f;
			}
		}
	}

	protected void RefreshInteractable()
	{
		if (!(detectInteractables == null))
		{
			detectInteractables.RefreshCurrentInteractable();
			if (outline != null)
			{
				outline.OutlineColor = GetColor();
			}
		}
	}

	public void StopHover()
	{
		detectInteractables = null;
		if (!(outline == null))
		{
			UnityEngine.Object.Destroy(outline);
			outline = null;
		}
	}

	protected void OnDestroy()
	{
		if (detectInteractables != null && base.gameObject != null)
		{
			detectInteractables.InteractableDestroyed();
		}
		StopHover();
	}

	public abstract bool Interact();

	public abstract string GetInteractString();

	public virtual Color GetColor()
	{
		return Color.white;
	}

	public virtual bool CanInteract()
	{
		return true;
	}

	public Vector3 GetOffset()
	{
		return textOffsetCalculated;
	}

	public virtual bool ShowInDebug()
	{
		return false;
	}

	public virtual string GetDebugName()
	{
		return string.Empty;
	}

	protected BaseInteractable()
	{
	}
}
