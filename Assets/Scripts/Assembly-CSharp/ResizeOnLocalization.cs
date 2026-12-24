using Assets.Scripts.UI;
using UnityEngine;
using UnityEngine.Localization.Components;

public class ResizeOnLocalization : MonoBehaviour
{
	public Transform rebuildTransform;

	public LocalizeStringEvent localizeStringEvent;

	public TextSizer textSizer;

	public ButtonTextWrapper buttonTextWrapper;

	private bool expectingRebuild;

	private bool expectingRefresh;

	private void Start()
	{
		if (localizeStringEvent != null)
		{
			localizeStringEvent.StringReference.StringChanged += OnLocalizedStringChanged;
		}
	}

	private void OnDestroy()
	{
		if (localizeStringEvent != null)
		{
			localizeStringEvent.StringReference.StringChanged -= OnLocalizedStringChanged;
		}
	}

	private void OnEnable()
	{
		if (expectingRebuild)
		{
			Invoke("Rebuild", 0f);
		}
		if (expectingRefresh)
		{
			Invoke("DelayedRefresh", 0f);
		}
	}

	private void OnLocalizedStringChanged(string updatedString)
	{
		Invoke("DelayedRefresh", 0f);
		if (!gameObject.activeInHierarchy)
		{
			expectingRefresh = true;
		}
	}

	private void DelayedRefresh()
	{
		if (textSizer != null)
		{
			textSizer.Refresh();
			textSizer.Recalculate();
		}
		if (buttonTextWrapper != null)
		{
			buttonTextWrapper.Refresh();
		}
		if (rebuildTransform != null)
		{
			if (gameObject.activeInHierarchy)
			{
				Invoke("Rebuild", 0f);
			}
			else
			{
				expectingRebuild = true;
			}
		}
	}

	private void Rebuild()
	{
		expectingRebuild = false;
		UiUtility.RebuildUi(rebuildTransform);
	}

	private void OnValidate()
	{
		if (localizeStringEvent == null)
		{
			localizeStringEvent = GetComponentInChildren<LocalizeStringEvent>();
		}
		if (textSizer == null)
		{
			textSizer = GetComponentInChildren<TextSizer>();
		}
		if (buttonTextWrapper == null)
		{
			buttonTextWrapper = GetComponentInChildren<ButtonTextWrapper>();
		}
	}
}
