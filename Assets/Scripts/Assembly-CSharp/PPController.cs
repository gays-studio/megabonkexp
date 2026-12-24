using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class PPController : MonoBehaviour
{
	private UnityEngine.Rendering.PostProcessing.Bloom bloom;

	private MotionBlur motionBlur;

	private AmbientOcclusion ao;

	private void Awake()
	{
		PostProcessVolume component = GetComponent<PostProcessVolume>();
		component.profile.TryGetSettings(out bloom);
		component.profile.TryGetSettings(out motionBlur);
		component.profile.TryGetSettings(out ao);
		CurrentSettings.A_SettingUpdated = (Action<string, object, object>)Delegate.Combine(CurrentSettings.A_SettingUpdated, new Action<string, object, object>(OnSettingUpdated));
	}

	private void OnDestroy()
	{
		CurrentSettings.A_SettingUpdated = (Action<string, object, object>)Delegate.Remove(CurrentSettings.A_SettingUpdated, new Action<string, object, object>(OnSettingUpdated));
	}

	private void Start()
	{
		if (!(SaveManager.Instance == null) && SaveManager.Instance.config != null)
		{
			SetBloom(SaveManager.Instance.config.cfVideoSettings.bloom);
			SetMotionBlur(SaveManager.Instance.config.cfVideoSettings.motion_blur);
			SetAO(SaveManager.Instance.config.cfVideoSettings.ambient_occlusion);
		}
	}

	private void OnSettingUpdated(string name, object oldValue, object newValue)
	{
		if (name == "bloom")
		{
			SetBloom((int)newValue);
		}
		else if (name == "motion_blur")
		{
			SetMotionBlur((int)newValue);
		}
		else if (name == "ambient_occlusion")
		{
			SetAO((int)newValue);
		}
	}

	public void SetBloom(int value)
	{
		switch (value)
		{
		case 0:
			bloom.enabled.value = false;
			break;
		case 1:
			bloom.enabled.value = true;
			bloom.fastMode.value = true;
			break;
		case 2:
			bloom.enabled.value = true;
			bloom.fastMode.value = false;
			break;
		}
	}

	public void SetMotionBlur(int on)
	{
		motionBlur.enabled.value = on == 1;
	}

	public void SetAO(int on)
	{
		ao.enabled.value = on == 1;
	}
}
