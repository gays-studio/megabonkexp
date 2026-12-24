using System;
using System.Collections;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.UI.Animation;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;

public class DeathScreen : MonoBehaviour
{
	public DeathScreenBlocksUI blocksUi;

	public GameObject deadUiWindow;

	public GameObject statsWindow;

	public GameObject background;

	public GameObject leaderboardsWindow;

	public GameObject victoryScreen;

	public UiAnimation t_dead;

	public UiAnimation b_continue;

	public AudioSource audio;

	public RawImage playerOnlyRender;

	public CanvasGroup canvasGroup;

	private float fadeInTime = 3f;

	private float fadeTimer = -0.2f;

	private bool hasNewRecord;

	private bool tierVictory;

	public GameObject restartBtn;

	public int newRecordRank { get; private set; }

	public string newRecordLbName { get; private set; }

	private void Awake()
	{
		newRecordRank = int.MaxValue;
		SteamLeaderboardsManagerNew.A_LeaderboardScoreUploaded = (Action<string, int>)Delegate.Combine(SteamLeaderboardsManagerNew.A_LeaderboardScoreUploaded, new Action<string, int>(OnLeaderboardScoreUploaded));
		InteractableBossSpawner.A_BossDefeated = (Action<bool>)Delegate.Combine(InteractableBossSpawner.A_BossDefeated, new Action<bool>(OnBossDefeated));
	}

	private void OnDestroy()
	{
		SteamLeaderboardsManagerNew.A_LeaderboardScoreUploaded = (Action<string, int>)Delegate.Remove(SteamLeaderboardsManagerNew.A_LeaderboardScoreUploaded, new Action<string, int>(OnLeaderboardScoreUploaded));
		InteractableBossSpawner.A_BossDefeated = (Action<bool>)Delegate.Combine(InteractableBossSpawner.A_BossDefeated, new Action<bool>(OnBossDefeated));
	}

	private void OnLeaderboardScoreUploaded(string lbName, int rank)
	{
		if (lbName == SteamLeaderboardsManagerNew.leaderboardKillsWeekly.lbName || lbName == SteamLeaderboardsManagerNew.leaderboardKillsWeekly.lbNameFriends)
		{
			hasNewRecord = true;
			if (rank < newRecordRank)
			{
				newRecordLbName = lbName;
				newRecordRank = rank;
			}
		}
	}

	private void OnBossDefeated(bool canSpawnPortal)
	{
		if (MapController.IsTierFinalStage())
		{
			tierVictory = true;
		}
	}

	public void PlayAudio()
	{
		audio.Play();
	}

	public void StartDeathScreen()
	{
		StartCoroutine(DoTransition());
	}

	private IEnumerator DoTransition()
	{
		blocksUi.StartTransition(2f);
		playerOnlyRender.gameObject.SetActive(value: true);
		playerOnlyRender.texture = PlayerCamera.Instance.deathRenderTexture;
		yield return new WaitForSeconds(2f);
		blocksUi.gameObject.SetActive(value: false);
		deadUiWindow.SetActive(value: true);
		background.SetActive(value: true);
		canvasGroup.gameObject.SetActive(value: true);
		canvasGroup.transform.localScale = Vector3.zero;
		yield return new WaitForSeconds(1.2f);
		b_continue.gameObject.SetActive(value: true);
		b_continue.ScaleIn(2f, EEasing.OutCirc);
		ButtonManager.ForceHoverButton(b_continue.GetComponent<MyButton>());
	}

	private void Update()
	{
		if (canvasGroup.gameObject.activeInHierarchy)
		{
			fadeTimer += Time.deltaTime / fadeInTime;
			float num = Mathf.Clamp01(fadeTimer);
			canvasGroup.alpha = Mathf.Lerp(0f, 1f, num);
			canvasGroup.transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, Easing.OutCirc(num));
		}
	}

	public void ShowLeaderboard()
	{
		leaderboardsWindow.SetActive(value: true);
	}

	public void HideVictoryScreen()
	{
		victoryScreen.SetActive(value: false);
		ShowStats();
	}

	public void ShowStats()
	{
		if (tierVictory)
		{
			victoryScreen.SetActive(value: true);
			tierVictory = false;
			return;
		}
		if (hasNewRecord)
		{
			leaderboardsWindow.SetActive(value: true);
			hasNewRecord = false;
			return;
		}
		leaderboardsWindow.SetActive(value: false);
		PlayerCamera.Instance.HideDeathCamera();
		canvasGroup.gameObject.SetActive(value: true);
		b_continue.gameObject.SetActive(value: false);
		statsWindow.SetActive(value: true);
		if (ChallengesTracker.HasChallenge())
		{
			restartBtn.SetActive(value: true);
		}
	}

	public void GoToMenu()
	{
		TransitionUI.Instance.LoadMenu();
	}

	public void Restart()
	{
		MapController.RestartRun();
	}
}
