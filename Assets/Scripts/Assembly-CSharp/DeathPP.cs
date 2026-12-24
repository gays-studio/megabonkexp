using System;
using Assets.Scripts.Inventory__Items__Pickups;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class DeathPP : MonoBehaviour
{
	public PostProcessVolume volume;

	private ColorGrading cg;

	private Vignette vignette;

	private bool isEnabled = true;

	private float deadVignetteIntensity = 0.3f;

	private float deadVignetteSmoothness = 0.4f;

	private float deadContrast = 20f;

	private float deadSaturation = -40f;

	private bool dead;

	private void Awake()
	{
		cg = volume.profile.GetSetting<ColorGrading>();
		vignette = volume.profile.GetSetting<Vignette>();
		PlayerHealth.A_Died = (Action)Delegate.Combine(PlayerHealth.A_Died, new Action(OnPlayerDied));
	}

	private void OnDestroy()
	{
		PlayerHealth.A_Died = (Action)Delegate.Remove(PlayerHealth.A_Died, new Action(OnPlayerDied));
	}

	private void OnPlayerDied()
	{
		dead = true;
		if (isEnabled)
		{
			cg.enabled.value = true;
			cg.active = true;
			cg.postExposure.value = 2f;
		}
	}

	private void Update()
	{
		if (dead)
		{
			cg.postExposure.value = Mathf.Lerp(cg.postExposure, 0f, Time.deltaTime * 8f);
			cg.contrast.value = Mathf.Lerp(cg.contrast, deadContrast, Time.deltaTime * 0.5f);
			cg.saturation.value = Mathf.Lerp(cg.saturation, deadSaturation, Time.deltaTime * 0.5f);
			vignette.intensity.value = Mathf.Lerp(vignette.intensity, deadVignetteIntensity, Time.deltaTime * 0.5f);
			vignette.smoothness.value = Mathf.Lerp(vignette.smoothness, deadVignetteSmoothness, Time.deltaTime * 0.5f);
		}
	}
}
