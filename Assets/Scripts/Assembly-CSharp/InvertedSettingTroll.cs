using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data.Progression.Achievements.Challenges.ChallengeModifiers;
using UnityEngine;

public class InvertedSettingTroll : MonoBehaviour
{
	private BetterSetting betterSetting;

	private static int trollStage;

	private float startedTrollingTime;

	private float trollCooldownSeconds;

	private void Start()
	{
		betterSetting = GetComponent<BetterSetting>();
		Refresh();
		CurrentSettings.A_SettingUpdated += OnSettingUpdated;
	}

	private void OnDestroy()
	{
		CurrentSettings.A_SettingUpdated -= OnSettingUpdated;
	}

	private void OnSettingUpdated(string settingName, object oldValue, object newValue)
	{
		if (settingName == "vsync")
		{
			Refresh();
		}
	}

	private void Refresh()
	{
		if (SaveManager.Instance == null || SaveManager.Instance.config == null)
		{
			return;
		}
		float time = Time.time;
		if (!ChallengeModifierInvertedControls.disableInvertedControlsOptions)
		{
			betterSetting.Enable();
		}
		else if (trollStage == 0 || time - startedTrollingTime > trollCooldownSeconds)
		{
			if (GameManager.Instance != null)
			{
				startedTrollingTime = Time.time;
				trollStage = 1;
				betterSetting.Disable(LocalizationUtility.GetLocalizedString("Other", "TROLL_INVERTED_CONTROLS") ?? "");
			}
			else
			{
				betterSetting.Disable(LocalizationUtility.GetLocalizedString("Other", "TROLL_INVERTED_CONTROLS_2") ?? "");
			}
		}
	}

	public InvertedSettingTroll()
	{
		trollCooldownSeconds = 20f;
	}
}
