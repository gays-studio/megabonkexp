using System;
using UnityEngine;
using UnityEngine.UI;

public class StartBlackOverlay : MonoBehaviour
{
	public RawImage overlay;

	private bool hasSubscribed;

	private void Awake()
	{
		if (!(SaveManager.Instance == null) && SaveManager.Instance.config.cfGameSettings.super_quick_resets == 1)
		{
			base.gameObject.SetActive(value: false);
			overlay.enabled = false;
		}
	}

	private void Start()
	{
		if (MapGenerationController.isGenerating)
		{
			overlay.enabled = true;
			hasSubscribed = true;
			MapGenerationController.A_GenerationComplete = (Action)Delegate.Combine(MapGenerationController.A_GenerationComplete, new Action(OnGenerationComplete));
		}
	}

	private void OnGenerationComplete()
	{
		Invoke("HideBlackScreen", 0f);
	}

	private void HideBlackScreen()
	{
		overlay.enabled = false;
	}

	private void OnDestroy()
	{
		if (hasSubscribed)
		{
			MapGenerationController.A_GenerationComplete = (Action)Delegate.Remove(MapGenerationController.A_GenerationComplete, new Action(OnGenerationComplete));
		}
	}
}
