using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class QuickQuestContainer : MonoBehaviour
{
	public RawImage icon;

	public RawImage progress;

	public TextMeshProUGUI t_name;

	public TextMeshProUGUI t_desc;

	public TextMeshProUGUI t_progress;

	private MyAchievement currentAchievement;

	private void Awake()
	{
		LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
	}

	private void OnDestroy()
	{
		LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
	}

	private void OnLocaleChanged(Locale obj)
	{
		SetQuest(currentAchievement);
	}

	public void SetQuest(MyAchievement ach)
	{
		if (!(ach == null))
		{
			currentAchievement = ach;
			icon.texture = ach.GetIcon();
			t_name.text = ach.GetDisplayName();
			t_desc.text = ach.GetUnlockDescription();
			float num = ach.GetProgress();
			progress.transform.localScale = new Vector3(num, 1f, 1f);
			progress.color = MyColorUtility.GetRedToGreenGradient(num);
			t_progress.color = Color.Lerp(MyColorUtility.GetRedToGreenGradient(num), Color.white, 0.5f);
			t_progress.text = $"{ach.GetCurrentValue()} / {ach.targetValue}";
		}
	}
}
