using System;
using System.Collections.Generic;
using Actors.Enemies;
using Assets.Scripts.Saves___Serialization.Progression;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LogsDisplayEnemy : MonoBehaviour
{
	public TextMeshProUGUI t_enemyName;

	public TextMeshProUGUI t_enemyDescription;

	public TextMeshProUGUI t_enemyStats;

	public TextMeshProUGUI t_enemyMaps;

	public TextMeshProUGUI t_killsCounter;

	public TextMeshProUGUI t_challengeCounter;

	public TextMeshProUGUI t_reward;

	public RawImage enemyRenderer;

	public RawImage barProgress;

	public RawImage i_rewardCoin;

	public List<RawImage> challengeProgress;

	public Color dotColorIncomplete;

	public Color dotColorComplete;

	public Material rainbow;

	public Texture unknownTexture;

	public Texture renderTexture;

	private EEnemy eEnemy;

	private void Awake()
	{
		MyButtonLog.A_EnemySelected = (Action<EEnemy>)Delegate.Combine(MyButtonLog.A_EnemySelected, new Action<EEnemy>(SetEnemy));
		MyButtonLog.A_ClaimedReward = (Action)Delegate.Combine(MyButtonLog.A_ClaimedReward, new Action(OnClaimedReward));
	}

	private void OnDestroy()
	{
		MyButtonLog.A_EnemySelected = (Action<EEnemy>)Delegate.Remove(MyButtonLog.A_EnemySelected, new Action<EEnemy>(SetEnemy));
		MyButtonLog.A_ClaimedReward = (Action)Delegate.Remove(MyButtonLog.A_ClaimedReward, new Action(OnClaimedReward));
	}

	private void OnClaimedReward()
	{
		SetEnemy(eEnemy);
	}

	public void SetEnemy(EEnemy eEnemy)
	{
		this.eEnemy = eEnemy;
		bool num = LogUtility.IsEntryUnlocked(eEnemy);
		bool flag = LogUtility.HasClaimedAllRewards(eEnemy);
		if (!num)
		{
			t_enemyName.text = "------";
			t_enemyDescription.text = "------";
			t_enemyStats.text = "------";
			t_enemyMaps.text = "------";
			enemyRenderer.texture = unknownTexture;
			barProgress.transform.localScale = new Vector3(0f, 1f, 1f);
			t_challengeCounter.text = "";
			t_killsCounter.text = "Kills: 0";
			t_reward.text = "";
			i_rewardCoin.gameObject.SetActive(false);
			for (int i = 0; i < challengeProgress.Count; i++)
			{
				challengeProgress[i].color = dotColorIncomplete;
			}
			return;
		}
		EnemyData enemyData = DataManager.Instance.GetEnemyData(eEnemy);
		if (enemyData == null)
		{
			t_enemyName.text = "ERROR: Enemy data not found for: " + eEnemy;
			return;
		}
		t_enemyName.text = enemyData.GetName();
		enemyRenderer.texture = renderTexture;
		if (flag)
		{
			t_reward.text = "";
			i_rewardCoin.gameObject.SetActive(false);
		}
		else
		{
			t_reward.text = $"{LogUtility.GetReward(eEnemy)}";
			i_rewardCoin.gameObject.SetActive(true);
		}
		LogUtility.GetChallengeProgress(eEnemy, out var currentChallengeProgress, out var numChallengesClaimed, out var numKills, out var numKillsForNextChallengeTier);
		for (int j = 0; j < challengeProgress.Count; j++)
		{
			challengeProgress[j].color = ((j < numChallengesClaimed) ? dotColorComplete : dotColorIncomplete);
		}
		barProgress.transform.localScale = new Vector3(currentChallengeProgress, 1f, 1f);
		if (currentChallengeProgress >= 1f && !flag)
		{
			barProgress.material = rainbow;
		}
		else
		{
			barProgress.material = null;
		}
		int num2 = Mathf.Min(numKills, numKillsForNextChallengeTier);
		t_challengeCounter.text = $"{num2}/{numKillsForNextChallengeTier}";
		t_killsCounter.text = $"Kills: {numKills}";
	}
}
