using System;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using TMPro;
using UnityEngine;

public class AlertUi : MonoBehaviour
{
	public TextMeshProUGUI t_alert;

	public AudioSource audio;

	public AudioClip c_swarm;

	public AudioClip c_finalSwarm;

	public AudioClip c_boss;

	public Color swarmColor;

	public Color swarmFinalColor;

	public Color bossColor;

	private float timer;

	private bool startedFade;

	private void Awake()
	{
		SummonerController.A_SwarmStarted = (Action)Delegate.Combine(SummonerController.A_SwarmStarted, new Action(OnSwarmStarted));
		SummonerController.A_FinalSwarmStarted = (Action)Delegate.Combine(SummonerController.A_FinalSwarmStarted, new Action(OnFinalSwarmStarted));
		InteractableBossSpawner.A_BossSpawned = (Action)Delegate.Combine(InteractableBossSpawner.A_BossSpawned, new Action(SetAlertBoss));
	}

	private void OnDestroy()
	{
		SummonerController.A_SwarmStarted = (Action)Delegate.Remove(SummonerController.A_SwarmStarted, new Action(OnSwarmStarted));
		SummonerController.A_FinalSwarmStarted = (Action)Delegate.Remove(SummonerController.A_FinalSwarmStarted, new Action(OnFinalSwarmStarted));
		InteractableBossSpawner.A_BossSpawned = (Action)Delegate.Remove(InteractableBossSpawner.A_BossSpawned, new Action(SetAlertBoss));
	}

	private void OnSwarmStarted()
	{
		SetAlert(EWaveType.Swarm);
	}

	private void OnFinalSwarmStarted()
	{
		SetAlert(EWaveType.FinalSwarm);
	}

	private void OnNewWave(EWaveType waveType)
	{
		if (waveType == EWaveType.Swarm || waveType == EWaveType.FinalSwarm)
		{
			SetAlert(waveType);
		}
	}

	public void SetAlertBoss()
	{
		t_alert.fontSize = 62f;
		t_alert.color = bossColor;
		audio.clip = c_boss;
		t_alert.text = LocalizationUtility.GetLocalizedString("Game_HUD", "ALERT_BOSS");
		AnimateAlert();
	}

	public void SetAlertTimesUp()
	{
		t_alert.fontSize = 62f;
		t_alert.color = bossColor;
		audio.clip = c_finalSwarm;
		t_alert.text = LocalizationUtility.GetLocalizedString("Game_HUD", "ALERT_TIME_UP");
		AnimateAlert();
	}

	public void SetAlert(EWaveType waveType)
	{
		switch (waveType)
		{
		case EWaveType.Swarm:
			t_alert.fontSize = 62f;
			t_alert.color = swarmColor;
			audio.clip = c_swarm;
			t_alert.text = LocalizationUtility.GetLocalizedString("Game_HUD", "ALERT_SWARM");
			break;
		case EWaveType.FinalSwarm:
			t_alert.fontSize = 62f;
			t_alert.color = swarmFinalColor;
			audio.clip = c_finalSwarm;
			t_alert.text = LocalizationUtility.GetLocalizedString("Game_HUD", "ALERT_FINAL_SWARM");
			break;
		}
		AnimateAlert();
	}

	private void AnimateAlert()
	{
		CancelInvoke();
		audio.Play();
		t_alert.gameObject.SetActive(true);
		t_alert.transform.localScale = Vector3.zero;
		audio.Play();
		t_alert.CrossFadeAlpha(1f, 0f, true);
		startedFade = false;
		timer = 0f;
	}

	private void Update()
	{
		if (!MyTime.paused && t_alert.gameObject.activeInHierarchy)
		{
			t_alert.alpha = Mathf.PingPong(Time.time * 4f, 1f) + 0.25f;
			t_alert.transform.localScale = Vector3.Lerp(t_alert.transform.localScale, Vector3.one, Time.deltaTime * 8f);
			timer += MyTime.deltaTime;
			if (timer >= 2.5f && !startedFade)
			{
				StartFade();
			}
		}
	}

	private void StartFade()
	{
		startedFade = true;
		t_alert.CrossFadeAlpha(0f, 1f, true);
		Invoke("Disable", 1f);
	}

	private void Disable()
	{
		t_alert.gameObject.SetActive(false);
	}
}
