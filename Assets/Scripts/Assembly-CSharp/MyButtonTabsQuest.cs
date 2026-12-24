using System;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.Progression;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MyButtonTabsQuest : MyButtonTabs
{
	public TextMeshProUGUI t_progress;

	public TextMeshProUGUI t_unlcaimed;

	public RawImage i_progressBar;

	public GameObject unclaimedUi;

	private EAchievementType achievementType;

	private int unclaimed;

	private new void Awake()
	{
		base.Awake();
		ProgressionSaveFile.A_AchievementClaimed = (Action<MyAchievement>)Delegate.Combine(ProgressionSaveFile.A_AchievementClaimed, new Action<MyAchievement>(OnClaimed));
	}

	private void OnDestroy()
	{
		ProgressionSaveFile.A_AchievementClaimed = (Action<MyAchievement>)Delegate.Remove(ProgressionSaveFile.A_AchievementClaimed, new Action<MyAchievement>(OnClaimed));
	}

	public void Set(EAchievementType achievementType)
	{
		MyAchievements.GetAchievementTypeProgress(achievementType, out var completed, out var total, out var num);
		unclaimed = num;
		this.achievementType = achievementType;
		t_progress.text = $"{completed} / {total}";
		if (total > 0)
		{
			i_progressBar.transform.localScale = new Vector3((float)completed / (float)total, 1f, 1f);
			i_progressBar.color = MyColorUtility.GetRedToGreenGradient((float)completed / (float)total);
		}
		unclaimedUi.SetActive(num > 0);
		t_unlcaimed.text = num.ToString();
	}

	private void OnClaimed(MyAchievement achievement)
	{
		if (!(achievement == null) && !(t_unlcaimed == null) && !(unclaimedUi == null) && achievement.achievementType == achievementType)
		{
			unclaimed--;
			t_unlcaimed.text = unclaimed.ToString();
			if (unclaimed <= 0)
			{
				unclaimedUi.SetActive(value: false);
			}
		}
	}
}
