using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UIElements.Experimental;

public class SlowmoPP : MonoBehaviour
{
	public PostProcessVolume volume;

	private ColorGrading cg;

	private LensDistortion lens;

	private bool isCgEnabled;

	private bool isTimeFreeze;

	private bool isSlowmo;

	private bool isDone;

	private float timer;

	private float transitionTime;

	private float dLens;

	private float dExposure;

	private float dSaturation;

	private float fromLens;

	private float fromExposure;

	private float fromSaturation;

	private Color desiredColor;

	private Color fromColor;

	private void Awake()
	{
		cg = volume.profile.GetSetting<ColorGrading>();
		lens = volume.profile.GetSetting<LensDistortion>();
		cg.colorFilter.value = Color.white;
		cg.postExposure.value = 0f;
		cg.saturation.value = 0f;
		lens.intensity.value = 0f;
		PlayerStatusEffects.A_StatusEffectAdded += OnStatusEffectAdded;
		PlayerStatusEffects.A_StatusEffectRemoved += OnStatusEffectRemoved;
		MyTime.A_TimeScaleChange += RefreshTimeFreeze;
	}

	private void OnDestroy()
	{
		PlayerStatusEffects.A_StatusEffectAdded -= OnStatusEffectAdded;
		PlayerStatusEffects.A_StatusEffectRemoved -= OnStatusEffectRemoved;
		MyTime.A_TimeScaleChange -= RefreshTimeFreeze;
	}

	private void RefreshTimeFreeze()
	{
		bool flag = isTimeFreeze;
		isTimeFreeze = MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.TimeFreeze) || MyTime.timeScale < 1f;
		if (!flag && isTimeFreeze)
		{
			StartTimeFreeze();
		}
		else if (flag && !isTimeFreeze)
		{
			EndTimeFreeze();
		}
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

	private void StartTimeFreeze()
	{
		if (isCgEnabled)
		{
			cg.enabled.value = true;
			cg.active = true;
		}
		lens.enabled.value = true;
		lens.active = true;
		dSaturation = -35f;
		desiredColor = new Color(0.5f, 1f, 1f, 1f);
		dLens = 20f;
		dExposure = 0.6f;
		fromColor = cg.colorFilter.value;
		fromExposure = cg.postExposure.value;
		fromSaturation = cg.saturation.value;
		fromLens = lens.intensity.value;
		timer = 0f;
		isSlowmo = true;
		isDone = false;
	}

	private void EndTimeFreeze()
	{
		dSaturation = 0f;
		desiredColor = Color.white;
		dLens = 0f;
		dExposure = 0f;
		fromColor = cg.colorFilter.value;
		fromExposure = cg.postExposure.value;
		fromSaturation = cg.saturation.value;
		fromLens = lens.intensity.value;
		timer = 0f;
		isDone = true;
	}

	private void Update()
	{
		if (!(timer < 1f))
		{
			return;
		}
		timer = Mathf.Min(1f, timer + MyTime.deltaTime / transitionTime);
		float t = Easing.OutCirc(timer);
		cg.postExposure.value = Mathf.Lerp(fromExposure, dExposure, t);
		cg.saturation.value = Mathf.Lerp(fromSaturation, dSaturation, t);
		cg.colorFilter.value = Color.Lerp(fromColor, desiredColor, t);
		lens.intensity.value = Mathf.Lerp(fromLens, dLens, t);
		if (timer >= 1f && isDone)
		{
			cg.enabled.value = false;
			lens.enabled.value = false;
			cg.active = false;
			lens.active = false;
			isSlowmo = false;
		}
	}

	public SlowmoPP()
	{
		isCgEnabled = true;
		timer = 1f;
		transitionTime = 1f;
	}
}
