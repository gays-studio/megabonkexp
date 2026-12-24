using System;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using TMPro;
using UnityEngine;

public class SelectionGroupToggleSingleButtonChallenge : SelectionGroupToggleSingleButton
{
	public static Action<SelectionGroupToggleSingleButtonChallenge> A_ChallengeHovered;

	public TextMeshProUGUI t_name;

	public TextMeshProUGUI t_silver;

	public GameObject completedIcon;

	public GameObject completedOverlay;

	public bool isShowing { get; private set; }

	public ChallengeData challengeData { get; private set; }

	public void Set(ChallengeData challengeData)
	{
		this.challengeData = challengeData;
		if (challengeData.CanShow())
		{
			SetVisible();
		}
		else
		{
			SetHidden();
		}
	}

	private void SetVisible()
	{
		t_name.text = challengeData.GetDisplayName();
		t_silver.text = "<sprite name=silver> " + challengeData.GetSilverMultiplier() + "x";
		completedIcon.SetActive(MyAchievements.IsUnlocked(challengeData));
		completedOverlay.SetActive(MyAchievements.IsUnlocked(challengeData));
		disabledOverlay.SetActive(false);
		base.canSelect = true;
	}

	private void SetHidden()
	{
		t_name.text = "??";
		t_silver.text = "";
		completedIcon.SetActive(MyAchievements.IsUnlocked(challengeData));
		completedOverlay.SetActive(MyAchievements.IsUnlocked(challengeData));
		disabledOverlay.SetActive(true);
		base.canSelect = false;
	}

	public override void StartHover()
	{
		isHovering = true;
		A_ChallengeHovered?.Invoke(this);
	}

	public override void StopHover()
	{
		isHovering = false;
	}

	public SelectionGroupToggleSingleButtonChallenge()
	{
	}
}
