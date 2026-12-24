using System;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MyButtonQuest : MyButton
{
	public TextMeshProUGUI t_description;

	public TextMeshProUGUI t_reward;

	public TextMeshProUGUI t_progress;

	public TextMeshProUGUI t_claimAmount;

	public RawImage i_icon;

	public RawImage i_progressBar;

	public RawImage i_outline;

	public RawImage i_background;

	public MaskableGraphic i_colorBg;

	public MaskableGraphic i_colorOutline;

	public MaskableGraphic i_completeCheck;

	public GameObject claimOverlay;

	public GameObject incompleteOverlay;

	public GameObject rewardContainer;

	public GameObject hoveringOverlay;

	public Color bgColorDefault;

	public Color bgColorCompleted;

	public static Action<MyButtonQuest> A_Select;

	public static Action<MyButtonQuest> A_Hover;

	public MyAchievement achievement { get; private set; }

	public void Set(MyAchievement achievement)
	{
		this.achievement = achievement;
		bool flag = achievement.IsCompleted();
		bool flag2 = achievement.IsClaimed();
		t_description.text = achievement.GetUnlockRequirement();
		t_reward.text = $"<size=110%><sprite name=silver></size> {achievement.GetSilverReward()}";
		i_colorOutline.color = Color.Lerp(MyColorUtility.DifficultyToColor(achievement.difficulty), Color.black, 0f);
		i_completeCheck.color = Color.Lerp(MyColorUtility.DifficultyToColor(achievement.difficulty), Color.white, 0.4f);
		if (flag)
		{
			i_colorBg.color = bgColorCompleted;
		}
		else
		{
			i_colorBg.color = bgColorDefault;
		}
		if (achievement.IsTrackingStat())
		{
			float num = Mathf.Clamp(MyStats.GetStat(achievement.statName), 0f, achievement.targetValue);
			t_progress.text = $"{num:N0}/{achievement.targetValue:N0}";
			float num2 = num / (float)achievement.targetValue;
			i_progressBar.transform.localScale = new Vector3(num2, 1f, 1f);
			i_progressBar.color = MyColorUtility.GetRedToGreenGradient(num2);
		}
		else if (flag || flag2)
		{
			t_progress.text = "1 / 1";
			i_progressBar.transform.localScale = Vector3.one;
			i_progressBar.color = MyColorUtility.GetRedToGreenGradient(1f);
		}
		else
		{
			t_progress.text = "0 / 1";
			i_progressBar.transform.localScale = new Vector3(0f, 1f, 1f);
			i_progressBar.color = MyColorUtility.GetRedToGreenGradient(0f);
		}
		i_icon.texture = achievement.GetIcon();
		i_icon.color = (flag ? Color.white : Color.black);
		t_claimAmount.text = "<size=115%><sprite name=silver></size> " + achievement.GetSilverReward();
		claimOverlay.SetActive(flag && !flag2);
		rewardContainer.SetActive(!flag && !flag2);
		i_completeCheck.gameObject.SetActive(flag || flag2);
	}

	public override void StartHover()
	{
		hoveringOverlay.SetActive(true);
		isHovering = true;
		A_Hover?.Invoke(this);
	}

	public override void StopHover()
	{
		hoveringOverlay.SetActive(false);
		isHovering = false;
	}

	protected override void OnClick()
	{
		if (!(Time.time - 0.1f < selectedAtTime))
		{
			if (achievement.IsCompleted() && !achievement.IsClaimed())
			{
				Claim();
			}
			A_Select?.Invoke(this);
		}
	}

	public void TryClaimButton()
	{
		if (achievement.IsCompleted() && !achievement.IsClaimed())
		{
			Claim();
		}
	}

	private void Claim()
	{
		SaveManager.Instance.progression.ClaimAchievement(achievement);
		claimOverlay.SetActive(false);
		MenuParticles.Instance.CoinEffect(t_claimAmount.transform.position);
	}
}
