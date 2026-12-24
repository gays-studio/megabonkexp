using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestsFooter : MonoBehaviour
{
	public UnlockContainer achievementContainer;

	public TextMeshProUGUI t_description;

	public TextMeshProUGUI t_unlock;

	public TextMeshProUGUI t_reward;

	public GameObject checkMark;

	public RawImage i_progressBar;

	public TextMeshProUGUI t_progress;

	private void Awake()
	{
		SetEmpty();
		MyButtonQuest.A_Hover += OnAchievementHover;
	}

	private void OnDestroy()
	{
		MyButtonQuest.A_Hover -= OnAchievementHover;
	}

	private void SetEmpty()
	{
		achievementContainer.SetEmpty();
		t_description.text = string.Empty;
		t_unlock.text = string.Empty;
		t_reward.text = string.Empty;
	}

	private void OnAchievementHover(MyButtonQuest questButton)
	{
		achievementContainer.SetAchievement(questButton.achievement);
		t_description.text = questButton.achievement.GetUnlockRequirement();
		t_unlock.text = questButton.achievement.GetUnlockedString();
		t_reward.text = questButton.achievement.GetRewardString();
		t_unlock.gameObject.SetActive(!string.IsNullOrEmpty(t_unlock.text));
		checkMark.SetActive(questButton.achievement.IsCompleted());
		if (questButton.achievement.IsTrackingStat())
		{
			float num = Mathf.Clamp(MyStats.GetStat(questButton.achievement.statName), 0f, questButton.achievement.targetValue);
			t_progress.text = $"{num:N0}/{questButton.achievement.targetValue:N0}";
			float num2 = num / (float)questButton.achievement.targetValue;
			i_progressBar.transform.localScale = new Vector3(num2, 1f, 1f);
			i_progressBar.color = MyColorUtility.GetRedToGreenGradient(num2);
		}
		else if (questButton.achievement.IsCompleted() || questButton.achievement.IsClaimed())
		{
			i_progressBar.transform.localScale = Vector3.one;
			i_progressBar.color = MyColorUtility.GetRedToGreenGradient(1f);
			t_progress.text = "1 / 1";
		}
		else
		{
			i_progressBar.transform.localScale = new Vector3(0f, 1f, 1f);
			i_progressBar.color = MyColorUtility.GetRedToGreenGradient(0f);
			t_progress.text = "0 / 1";
		}
	}
}
