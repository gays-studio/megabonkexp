using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.Audio;

public class LowpassController : MonoBehaviour
{
	public AudioLowPassFilter filter;

	private float defaultCutoff = 22000f;

	private float desiredCutoff = 22000f;

	private float lowCutoff = 1400f;

	private bool isTimeFreeze;

	private bool isUnderwater;

	public AudioMixer audioMixer;

	private float lowpassFrequency = 22000f;

	private void Awake()
	{
		PlayerStatusEffects.A_StatusEffectAdded += OnStatusEffectAdded;
		PlayerStatusEffects.A_StatusEffectRemoved += OnStatusEffectRemoved;
		Water.A_CameraEnterWater += OnWaterFilterEnter;
		Water.A_CameraExitWater += OnWaterFilterExit;
		MyTime.A_TimeScaleChange += RefreshTimeFreeze;
		Lava.A_CameraEnterWater += OnLavaEnter;
		Lava.A_CameraExitWater += OnLavaExit;
	}

	private void OnDestroy()
	{
		PlayerStatusEffects.A_StatusEffectAdded -= OnStatusEffectAdded;
		PlayerStatusEffects.A_StatusEffectRemoved -= OnStatusEffectRemoved;
		Water.A_CameraEnterWater -= OnWaterFilterEnter;
		Water.A_CameraExitWater -= OnWaterFilterExit;
		MyTime.A_TimeScaleChange -= RefreshTimeFreeze;
		Lava.A_CameraEnterWater -= OnLavaEnter;
		Lava.A_CameraExitWater -= OnLavaExit;
		audioMixer.SetFloat("AmbienceLowpass", 22000f);
		audioMixer.SetFloat("GameSfxLowpass", 22000f);
		audioMixer.SetFloat("MusicLowpass", 22000f);
	}

	private void OnWaterFilterEnter(Water filter)
	{
		isUnderwater = true;
	}

	private void OnWaterFilterExit(Water filter)
	{
		isUnderwater = false;
	}

	private void OnLavaEnter()
	{
		isUnderwater = true;
	}

	private void OnLavaExit()
	{
		isUnderwater = false;
	}

	private void OnStatusEffectAdded(EStatusEffect eStatusEffect, bool newEffect)
	{
		if (eStatusEffect == EStatusEffect.TimeFreeze)
		{
			RefreshTimeFreeze();
		}
	}

	private void OnStatusEffectRemoved(EStatusEffect eStatusEffect)
	{
		if (eStatusEffect == EStatusEffect.TimeFreeze)
		{
			RefreshTimeFreeze();
		}
	}

	private void RefreshTimeFreeze()
	{
		if (MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.TimeFreeze))
		{
			isTimeFreeze = true;
		}
		else if (MyTime.timeScale < 1f)
		{
			isTimeFreeze = true;
		}
		else
		{
			isTimeFreeze = false;
		}
	}

	private float GetDesiredCutoff()
	{
		if (isTimeFreeze || UiManager.Instance.pause.IsPaused() || isUnderwater)
		{
			return lowCutoff;
		}
		float dangerRatio = MyPlayer.Instance.playerEffects.GetDangerRatio();
		if (dangerRatio > 0.01f)
		{
			return Mathf.Lerp(defaultCutoff, 900f, dangerRatio);
		}
		return defaultCutoff;
	}

	private void Update()
	{
		lowpassFrequency = Mathf.Lerp(filter.cutoffFrequency, GetDesiredCutoff(), Time.deltaTime * 6f);
		audioMixer.SetFloat("AmbienceLowpass", lowpassFrequency);
		audioMixer.SetFloat("GameSfxLowpass", lowpassFrequency);
		audioMixer.SetFloat("MusicLowpass", lowpassFrequency);
	}
}
