using System;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UI;

public class TimeFreezeUi : MonoBehaviour
{
	public RawImage swirl;

	public RawImage vignette;

	private bool isTimeFrozen;

	public AudioSource a_start;

	public AudioSource a_end;

	public AudioSource a_loop;

	private void Awake()
	{
		PlayerStatusEffects.A_StatusEffectAdded = (Action<EStatusEffect, bool>)Delegate.Combine(PlayerStatusEffects.A_StatusEffectAdded, new Action<EStatusEffect, bool>(OnStatusEffectAdded));
		PlayerStatusEffects.A_StatusEffectRemoved = (Action<EStatusEffect>)Delegate.Combine(PlayerStatusEffects.A_StatusEffectRemoved, new Action<EStatusEffect>(OnStatusEffectRemoved));
		MyTime.A_TimeScaleChange = (Action)Delegate.Combine(MyTime.A_TimeScaleChange, new Action(RefreshTimeFreeze));
	}

	private void OnDestroy()
	{
		PlayerStatusEffects.A_StatusEffectAdded = (Action<EStatusEffect, bool>)Delegate.Remove(PlayerStatusEffects.A_StatusEffectAdded, new Action<EStatusEffect, bool>(OnStatusEffectAdded));
		PlayerStatusEffects.A_StatusEffectRemoved = (Action<EStatusEffect>)Delegate.Remove(PlayerStatusEffects.A_StatusEffectRemoved, new Action<EStatusEffect>(OnStatusEffectRemoved));
		MyTime.A_TimeScaleChange = (Action)Delegate.Remove(MyTime.A_TimeScaleChange, new Action(RefreshTimeFreeze));
	}

	private void RefreshTimeFreeze()
	{
		bool flag = isTimeFrozen;
		bool flag2 = MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.TimeFreeze);
		isTimeFrozen = MyTime.timeScale < 1f || flag2;
		if (!flag && isTimeFrozen)
		{
			StartTimeFreeze();
		}
		else if (flag && !isTimeFrozen)
		{
			EndTimeFreeze();
		}
	}

	private void StartTimeFreeze()
	{
		vignette.CrossFadeAlpha(0f, 0f, ignoreTimeScale: true);
		vignette.CrossFadeAlpha(1f, 1f, ignoreTimeScale: true);
		vignette.gameObject.SetActive(true);
		a_start.Play();
		a_loop.Play();
	}

	private void EndTimeFreeze()
	{
		vignette.gameObject.SetActive(false);
		a_end.Play();
		a_loop.Stop();
	}

	private void OnStatusEffectAdded(EStatusEffect eStatusEffect, bool newEffect)
	{
		if (eStatusEffect == EStatusEffect.TimeFreeze)
		{
			RefreshTimeFreeze();
			swirl.gameObject.SetActive(true);
			swirl.CrossFadeAlpha(0f, 0f, ignoreTimeScale: true);
			swirl.CrossFadeAlpha(1f, 1f, ignoreTimeScale: true);
		}
	}

	private void OnStatusEffectRemoved(EStatusEffect eStatusEffect)
	{
		if (eStatusEffect == EStatusEffect.TimeFreeze)
		{
			RefreshTimeFreeze();
			swirl.gameObject.SetActive(false);
		}
	}

	private void Update()
	{
		if (isTimeFrozen)
		{
			swirl.transform.Rotate(Vector3.forward, Time.deltaTime * 50f);
		}
	}
}
