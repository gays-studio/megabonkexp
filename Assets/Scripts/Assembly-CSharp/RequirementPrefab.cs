using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RequirementPrefab : MonoBehaviour
{
	public GameObject checkMark;

	public GameObject progress;

	public TextMeshProUGUI t_requirement;

	public RawImage progressBar;

	public TextMeshProUGUI t_progress;

	public void Set(MyAchievement ach)
	{
		bool active = ach != null && MyAchievements.IsUnlocked(ach);
		checkMark.SetActive(active);
		t_requirement.text = ((ach == null) ? "Available in Full Game" : ach.GetUnlockRequirement());
		if (ach != null && ach.IsTrackingStat())
		{
			progress.SetActive(true);
			t_progress.text = $"{Mathf.Min(MyStats.GetStat(ach.statName), ach.targetValue):N0} / {ach.targetValue:N0}";
			float num = Mathf.Clamp01(MyStats.GetStat(ach.statName) / (float)ach.targetValue);
			progressBar.transform.localScale = new Vector3(num, 1f, 1f);
			progressBar.color = MyColorUtility.GetRedToGreenGradient(num);
		}
		else
		{
			progress.SetActive(false);
		}
	}

	public void Set(UnlockableBase unlockable)
	{
		bool active = MyAchievements.IsPurchased(unlockable);
		checkMark.SetActive(active);
		t_requirement.text = LocalizationUtility.GetLocalizedString("Main Menu", "BUTTON_BUY_PURCHASE") + ": " + unlockable.GetUnlockableTypeDisplayString() + " - " + unlockable.GetName();
		progress.SetActive(false);
	}

	public void HideBar()
	{
		progress.SetActive(false);
		t_progress.text = "";
	}
}
