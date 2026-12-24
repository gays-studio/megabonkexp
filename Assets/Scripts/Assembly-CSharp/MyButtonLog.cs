using System;
using Actors.Enemies;
using Assets.Scripts.Saves___Serialization.Progression;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MyButtonLog : MyButton
{
	public TextMeshProUGUI t_enemyName;

	public EEnemy eEnemy;

	public static Action<EEnemy> A_EnemySelected;

	public static Action A_ClaimedReward;

	public GameObject claimAlert;

	public GameObject greenLoggedIcon;

	public MaskableGraphic background;

	public Color defaultColor;

	public Color hoverColor;

	public override void StartHover()
	{
		A_EnemySelected?.Invoke(eEnemy);
		background.color = hoverColor;
		isHovering = true;
	}

	public override void StopHover()
	{
		background.color = defaultColor;
		isHovering = false;
	}

	public void SetEnemy(EEnemy enemy, int enemyIndex)
	{
		eEnemy = enemy;
		string text = "------";
		if (LogUtility.IsEntryUnlocked(enemy))
		{
			text = EnumUtility.EnumToReadable(enemy.ToString());
		}
		t_enemyName.text = enemyIndex.ToString("D3") + " " + text;
		greenLoggedIcon.SetActive(LogUtility.HasClaimedAllRewards(eEnemy));
		claimAlert.SetActive(LogUtility.HasUnclaimedReward(eEnemy));
	}

	public void Claim()
	{
		if (LogUtility.HasUnclaimedReward(eEnemy))
		{
			MenuParticles.Instance.CoinEffect(claimAlert.transform.position);
			SaveManager.Instance.stats.enemyLogs[eEnemy].currentChallengeTier++;
			if (!LogUtility.HasUnclaimedReward(eEnemy))
			{
				claimAlert.SetActive(value: false);
			}
			A_ClaimedReward?.Invoke();
		}
	}

	protected override void OnClick()
	{
		Claim();
	}
}
