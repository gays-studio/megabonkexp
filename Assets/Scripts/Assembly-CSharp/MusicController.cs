using System;
using System.Collections.Generic;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Audio.Music;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using UnityEngine;

public class MusicController : MonoBehaviour
{
	public static MusicController Instance;

	public AudioSource musicSource;

	public AudioLowPassFilter lowpassFilter;

	private float volumeMultiplier = 1f;

	private float desiredVolumeMultiplier = 1f;

	private float desiredVolume = 1f;

	private float desiredLowpass = 22000f;

	public MusicTrack menuMusicTrack;

	private MusicTrack currentTrack;

	private bool isPlayingIntro;

	private float introLength;

	private float defaultPitch = 1f;

	private float nextCheckTime;

	private float checkCooldown = 0.05f;

	private FinalFightController finalFightController;

	private int lowpassLow = 600;

	private float currentDangerPitch = 1f;

	private Dictionary<MusicPauseZone, float> zoneInfluences = new Dictionary<MusicPauseZone, float>();

	private float zoneMultiplier = 1f;

	private void Awake()
	{
		if (Instance != null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		Instance = this;
		PlayerHealth.A_Died = (Action)Delegate.Combine(PlayerHealth.A_Died, new Action(OnPlayerDied));
		CurrentSettings.A_SettingUpdated = (Action<string, object, object>)Delegate.Combine(CurrentSettings.A_SettingUpdated, new Action<string, object, object>(OnSettingUpdated));
		ChestWindowUi.A_Open = (Action)Delegate.Combine(ChestWindowUi.A_Open, new Action(OnChestOpening));
		ChestWindowUi.A_Close = (Action)Delegate.Combine(ChestWindowUi.A_Close, new Action(OnChestClosed));
		GameManager.A_StageStarted = (Action)Delegate.Combine(GameManager.A_StageStarted, new Action(OnStageStarted));
		MainMenu.A_MenuOpened = (Action)Delegate.Combine(MainMenu.A_MenuOpened, new Action(OnMainMenu));
		TransitionUI.A_MapTransitionStart = (Action)Delegate.Combine(TransitionUI.A_MapTransitionStart, new Action(OnSceneTransitionStart));
		MyTime.A_Pause = (Action<bool>)Delegate.Combine(MyTime.A_Pause, new Action<bool>(OnPause));
	}

	private void OnDestroy()
	{
		if (!(Instance != this))
		{
			PlayerHealth.A_Died = (Action)Delegate.Remove(PlayerHealth.A_Died, new Action(OnPlayerDied));
			CurrentSettings.A_SettingUpdated = (Action<string, object, object>)Delegate.Remove(CurrentSettings.A_SettingUpdated, new Action<string, object, object>(OnSettingUpdated));
			ChestWindowUi.A_Open = (Action)Delegate.Remove(ChestWindowUi.A_Open, new Action(OnChestOpening));
			ChestWindowUi.A_Close = (Action)Delegate.Remove(ChestWindowUi.A_Close, new Action(OnChestClosed));
			GameManager.A_StageStarted = (Action)Delegate.Remove(GameManager.A_StageStarted, new Action(OnStageStarted));
			MainMenu.A_MenuOpened = (Action)Delegate.Remove(MainMenu.A_MenuOpened, new Action(OnMainMenu));
			TransitionUI.A_transitionStart = (Action)Delegate.Remove(TransitionUI.A_transitionStart, new Action(OnSceneTransitionStart));
			MyTime.A_Pause = (Action<bool>)Delegate.Remove(MyTime.A_Pause, new Action<bool>(OnPause));
		}
	}

	private void OnStageStarted()
	{
		desiredVolumeMultiplier = 0f;
		zoneInfluences.Clear();
		zoneMultiplier = 1f;
		if (!MapController.IsFinalBossStage())
		{
			PlayStageMusic();
		}
	}

	private void OnSceneTransitionStart()
	{
		zoneInfluences.Clear();
		zoneMultiplier = 1f;
		desiredVolumeMultiplier = 0f;
	}

	public void StopMusic()
	{
		desiredVolumeMultiplier = 0f;
	}

	public void PlayStageMusic()
	{
		MusicTrack musicTrackToPlay = MusicUtility.GetMusicTrackToPlay(MapController.runConfig);
		PlayMusicTrack(musicTrackToPlay);
		desiredVolume = 1f;
		musicSource.volume = 1f;
	}

	public void PlayMenuTrack()
	{
		zoneInfluences.Clear();
		zoneMultiplier = 1f;
		PlayMusicTrack(menuMusicTrack);
		desiredVolume = 0.75f;
		musicSource.volume = 0.75f;
	}

	public void PlayMusicTrack(MusicTrack musicTrack)
	{
		if (currentTrack != null && currentTrack != musicTrack)
		{
			currentTrack.UnloadFromMemory();
		}
		if (!(currentTrack == musicTrack) || desiredVolumeMultiplier == 0f)
		{
			currentTrack = musicTrack;
			musicTrack.LoadToMemory();
			if (musicTrack.intro != null)
			{
				musicSource.clip = musicTrack.intro;
				musicSource.loop = false;
				isPlayingIntro = true;
				introLength = musicTrack.intro.length;
			}
			else
			{
				musicSource.loop = true;
				isPlayingIntro = false;
				musicSource.clip = musicTrack.loop;
			}
			musicSource.Play();
			desiredVolumeMultiplier = 1f;
		}
	}

	private void OnMainMenu()
	{
		currentDangerPitch = 1f;
		PlayMenuTrack();
		foreach (MusicTrack item in DataManager.Instance.unsortedMusic)
		{
			if (item != menuMusicTrack)
			{
				item.UnloadFromMemory();
			}
		}
	}

	private void Update()
	{
		if (isPlayingIntro && (musicSource.time >= introLength - 0.02f || !musicSource.isPlaying))
		{
			musicSource.clip = currentTrack.loop;
			musicSource.loop = true;
			musicSource.Play();
			isPlayingIntro = false;
		}
		UpdateZoneInfluences();
		volumeMultiplier = Mathf.Lerp(volumeMultiplier, desiredVolumeMultiplier, Time.deltaTime * 3f);
		musicSource.volume = volumeMultiplier * desiredVolume * zoneMultiplier;
		UpdateDesiredLowpass();
		lowpassFilter.cutoffFrequency = Mathf.Lerp(lowpassFilter.cutoffFrequency, desiredLowpass, Time.deltaTime * 8f);
		UpdatePitch();
	}

	private void UpdatePitch()
	{
		if (MyPlayer.Instance == null || SaveManager.Instance.config.cfVisualsSettings.low_hp_effects == 0)
		{
			if (musicSource.pitch != defaultPitch)
			{
				musicSource.pitch = defaultPitch;
			}
			return;
		}
		float dangerRatioMusic = MyPlayer.Instance.playerEffects.GetDangerRatioMusic();
		if (dangerRatioMusic > 0.01f)
		{
			float b = (1f - dangerRatioMusic * 0.25f) * defaultPitch;
			currentDangerPitch = Mathf.Lerp(currentDangerPitch, b, Time.deltaTime * 0.5f);
		}
		else if (currentDangerPitch < 0.99f)
		{
			currentDangerPitch = Mathf.Lerp(currentDangerPitch, 1f, Time.deltaTime * 2f);
		}
		else
		{
			currentDangerPitch = 1f;
		}
		musicSource.pitch = currentDangerPitch;
	}

	private void UpdateDesiredLowpass()
	{
		if (Time.time < nextCheckTime)
		{
			return;
		}
		nextCheckTime = Time.time + checkCooldown;
		desiredLowpass = 22000f;
		if (MyTime.paused)
		{
			desiredLowpass = lowpassLow;
		}
		if (MapController.currentMap != null && MapController.currentMap.eMap == EMap.Graveyard && RsgController.Instance != null && RsgController.Instance.roomBoss.isBossDefeated && !GameManager.Instance.IsFinalSwarm())
		{
			desiredLowpass = lowpassLow;
		}
		if (MapController.IsFinalBossStage())
		{
			if (finalFightController == null)
			{
				finalFightController = UnityEngine.Object.FindAnyObjectByType<FinalFightController>();
			}
			else if (finalFightController.isBossDefeated && !GameManager.Instance.IsFinalSwarm())
			{
				desiredLowpass = lowpassLow;
			}
		}
	}

	private void OnSettingUpdated(string name, object oldValue, object newValue)
	{
	}

	public void SetMusicVolume(float volume)
	{
		desiredVolume = volume;
		musicSource.volume = volume;
	}

	public void RegisterZoneInfluence(MusicPauseZone zone, float influence)
	{
		zoneInfluences[zone] = influence;
	}

	private void UpdateZoneInfluences()
	{
		zoneMultiplier = Mathf.Lerp(zoneMultiplier, 1f, Time.deltaTime);
		foreach (float value in zoneInfluences.Values)
		{
			if (value < zoneMultiplier)
			{
				zoneMultiplier = Mathf.Lerp(zoneMultiplier, value, Time.deltaTime * 7f);
			}
		}
	}

	private void OnPlayerDied()
	{
		GetComponent<AudioSource>().Stop();
	}

	private void OnChestOpening()
	{
		desiredVolumeMultiplier = 0.2f;
	}

	private void OnChestClosed()
	{
		desiredVolumeMultiplier = 1f;
	}

	private void OnPause(bool p)
	{
		UpdateDesiredLowpass();
	}

	public void RefreshFilter()
	{
		UpdateDesiredLowpass();
	}
}
