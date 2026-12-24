using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Utility;
using TMPro;
using UnityEngine;

public class GameTimer : MonoBehaviour
{
	public TextMeshProUGUI t_timerRun;

	public TextMeshProUGUI t_timerStage;

	public TextMeshProUGUI t_timerSpeedrun;

	private float fontSizeDefault;

	private bool isRed;

	private ChallengeModifierSpeedrun speedrunModifier;

	private int lastRunMinutes;

	private int lastRunSeconds;

	private int lastStageMinutes;

	private int lastStageSeconds;

	private void Start()
	{
		fontSizeDefault = t_timerStage.fontSize;
		UpdateTimers();
	}

	private void FixedUpdate()
	{
		if (GameManager.Instance.IsPlaying())
		{
			UpdateTimers();
		}
	}

	private void UpdateTimers()
	{
		UpdateTimer(MyTime.runTimer, t_timerRun, useClock: true, ref lastRunMinutes, ref lastRunSeconds, useSpeedrunModifier: false);
		if (EnemyManager.Instance == null || !EnemyManager.Instance.enabledWaves)
		{
			return;
		}
		if (GameManager.Instance.isCrypt)
		{
			if (!GameManager.Instance.isDungeonTimerStarted)
			{
				t_timerStage.text = string.Empty;
				return;
			}
			if (!isRed)
			{
				isRed = true;
				t_timerStage.color = Color.red;
				t_timerStage.fontSize = 50f;
			}
			float time = Mathf.Clamp(GameManager.Instance.dungeonTimeToComplete - MyTime.cryptTimer, 0f, GameManager.Instance.dungeonTimeToComplete);
			UpdateTimer(time, t_timerStage, useClock: true, ref lastStageMinutes, ref lastStageSeconds, useSpeedrunModifier: true);
		}
		else
		{
			float time;
			if (EnemyManager.Instance.IsFinalSwarm())
			{
				if (!isRed)
				{
					isRed = true;
					t_timerStage.color = Color.red;
				}
				time = MyTime.finalSwarmTimer;
			}
			else
			{
				if (isRed)
				{
					isRed = false;
					t_timerStage.color = Color.white;
				}
				float stageTimeMax = GameManager.Instance.GetStageTimeMax();
				time = Mathf.Clamp(stageTimeMax - MyTime.stageTimer, 0f, stageTimeMax);
			}
			UpdateTimer(time, t_timerStage, useClock: false, ref lastStageMinutes, ref lastStageSeconds, useSpeedrunModifier: true);
		}
		if (!GameManager.Instance.isCrypt && t_timerStage.fontSize > fontSizeDefault)
		{
			t_timerStage.fontSize = fontSizeDefault;
		}
	}

	private float GetForcedTime()
	{
		float result = -1f;
		if (ChallengesTracker.HasChallengeModifier("speedrun"))
		{
			ChallengeModifier[] challengeModifiers = ChallengesTracker.challengeModifiers;
			foreach (ChallengeModifier challengeModifier in challengeModifiers)
			{
				if (challengeModifier.internalName == "speedrun")
				{
					ChallengeModifierSpeedrun challengeModifierSpeedrun = (ChallengeModifierSpeedrun)challengeModifier;
					return Mathf.Max(0f, challengeModifierSpeedrun.timeLimitMinutes * 60f - MyTime.runTimer);
				}
			}
		}
		return result;
	}

	private void UpdateTimer(float time, TextMeshProUGUI textMesh, bool useClock, ref int lastMinutes, ref int lastSeconds, bool useSpeedrunModifier)
	{
		float forcedTime = GetForcedTime();
		if (useSpeedrunModifier && forcedTime >= 0f && forcedTime < time)
		{
			time = forcedTime;
		}
		int num = Mathf.FloorToInt(time / 60f);
		int num2 = Mathf.FloorToInt(time % 60f);
		if (num != lastMinutes || num2 != lastSeconds)
		{
			lastMinutes = num;
			lastSeconds = num2;
			string format = (useClock ? "<size=110%><sprite name=clock></size> {0}:{1:00}" : "{0}:{1:00}");
			textMesh.text = string.Format(format, num, num2);
		}
	}
}
