using System.Collections.Generic;
using Assets.Scripts.Audio.Music;
using Cpp2IlInjected;
using UnityEngine;

public class MusicController : MonoBehaviour
{
	public static MusicController Instance;

	public AudioSource musicSource;

	public AudioLowPassFilter lowpassFilter;

	private float volumeMultiplier;

	private float desiredVolumeMultiplier;

	private float desiredVolume;

	private float desiredLowpass;

	public MusicTrack menuMusicTrack;

	private MusicTrack currentTrack;

	private bool isPlayingIntro;

	private float introLength;

	private float defaultPitch;

	private float nextCheckTime;

	private float checkCooldown;

	private FinalFightController finalFightController;

	private int lowpassLow;

	private float currentDangerPitch;

	private Dictionary<MusicPauseZone, float> zoneInfluences;

	private float zoneMultiplier;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x217F126) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x217F7F6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnStageStarted()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x217FD6F) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void OnSceneTransitionStart()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x217FF13) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	public void StopMusic()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x217FF30) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public void PlayStageMusic()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x217FEA2) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public void PlayMenuTrack()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2180153) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	public void PlayMusicTrack(MusicTrack musicTrack)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x217FF93) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnMainMenu()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2180219) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x218039B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void UpdatePitch()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2180C15) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void UpdateDesiredLowpass()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21807D6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnSettingUpdated(string name, object oldValue, object newValue)
	{
	}

	public void SetMusicVolume(float volume)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x218010D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void RegisterZoneInfluence(MusicPauseZone zone, float influence)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2180EBF) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	private void UpdateZoneInfluences()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21805C9) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnPlayerDied()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2180EFD) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnChestOpening()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2180F20) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void OnChestClosed()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2180F30) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void OnPause(bool p)
	{
		UpdateDesiredLowpass();
	}

	public void RefreshFilter()
	{
		UpdateDesiredLowpass();
	}

	public MusicController()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2180F9A) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
