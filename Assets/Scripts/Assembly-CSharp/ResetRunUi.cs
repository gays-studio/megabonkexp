using Assets.Scripts.Actors.Player;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResetRunUi : MonoBehaviour
{
	public Transform content;

	public Image progressBar;

	public TextMeshProUGUI text;

	private float startedHoldingTime;

	private bool holding;

	private bool restarting;

	private float GetHoldTime()
	{
		return SaveManager.Instance.config.cfGameSettings.quick_reset_time;
	}

	private void Update()
	{
		if (MyPlayer.Instance?.inventory == null || PlayerInput.IsConsoleOpen() || UiManager.Instance.encounterWindows.HasEncounter() || (MyTime.paused && !MyPlayer.Instance.IsDead()) || TransitionUI.Instance.isTransitioning)
		{
			if (holding)
			{
				StopProgress();
			}
			return;
		}
		if (restarting)
		{
			return;
		}
		if (holding)
		{
			UpdateBar();
		}
		if (SaveManager.Instance?.config != null && SaveManager.Instance.config.cfGameSettings.quick_reset != 0)
		{
			if (MyInputManager.GetButtonDown(MyInputManager.QuickReset))
			{
				StartProgress();
			}
			if (!MyInputManager.GetButton(MyInputManager.QuickReset) && holding)
			{
				StopProgress();
			}
		}
	}

	private void StartProgress()
	{
		content.gameObject.SetActive(true);
		startedHoldingTime = Time.time;
		holding = true;
		UpdateBar();
		text.gameObject.SetActive(true);
		text.CrossFadeAlpha(0f, 0f, ignoreTimeScale: true);
		text.CrossFadeAlpha(1f, 0.15f, ignoreTimeScale: true);
	}

	private void StopProgress()
	{
		content.gameObject.SetActive(false);
		holding = false;
		text.gameObject.SetActive(false);
	}

	private void UpdateBar()
	{
		float fillAmount = Mathf.Clamp01((Time.time - startedHoldingTime) / GetHoldTime());
		progressBar.fillAmount = fillAmount;
		if (fillAmount >= 1f)
		{
			MapController.RestartRun();
			StopProgress();
		}
	}
}
