using System;
using Assets.Scripts.Camera;
using Assets.Scripts.Game.MapGeneration.MapEvents;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UI;

public class MinimapUi : MonoBehaviour
{
	public Transform border;

	public Transform[] directionLetters;

	public RawImage jammer;

	private Color jammerColor;

	private Color jammerColorClear;

	private void Awake()
	{
		if (SaveManager.Instance != null && SaveManager.Instance.config != null)
		{
			UpdateScale(SaveManager.Instance.config.cfGameSettings.minimap_size);
		}
		jammerColor = jammer.color;
		jammerColorClear = new Color(jammerColor.r, jammerColor.g, jammerColor.b, 0f);
		MinimapCamera.A_RotationUpdated = (Action<float>)Delegate.Combine(MinimapCamera.A_RotationUpdated, new Action<float>(OnRotationUpdated));
		CurrentSettings.A_SettingUpdated = (Action<string, object, object>)Delegate.Combine(CurrentSettings.A_SettingUpdated, new Action<string, object, object>(OnSettingUpdated));
	}

	private void OnDestroy()
	{
		MinimapCamera.A_RotationUpdated = (Action<float>)Delegate.Remove(MinimapCamera.A_RotationUpdated, new Action<float>(OnRotationUpdated));
		CurrentSettings.A_SettingUpdated = (Action<string, object, object>)Delegate.Remove(CurrentSettings.A_SettingUpdated, new Action<string, object, object>(OnSettingUpdated));
	}

	private void Update()
	{
		if (!IsJammed() && !jammer.enabled)
		{
			return;
		}
		if (IsJammed())
		{
			if (!jammer.enabled)
			{
				jammer.enabled = true;
			}
			jammer.color = Color.Lerp(jammer.color, jammerColor, MyTime.deltaTime * 0.3f);
		}
		else
		{
			jammer.color = Color.Lerp(jammer.color, jammerColorClear, MyTime.deltaTime);
			if (jammer.color.a <= 0.02f)
			{
				jammer.enabled = false;
			}
		}
	}

	private bool IsJammed()
	{
		if (!MapEventsDesert.IsActiveStorm())
		{
			return ChallengesTracker.HasChallengeModifier("blind");
		}
		return true;
	}

	private void OnRotationUpdated(float y)
	{
		border.transform.eulerAngles = new Vector3(0f, 0f, y);
		Transform[] array = directionLetters;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].transform.eulerAngles = new Vector3(0f, 0f, 0f);
		}
	}

	private void UpdateScale(float scale)
	{
		base.transform.localScale = Vector3.one * scale;
	}

	private void OnSettingUpdated(string settingName, object oldValue, object newValue)
	{
		if (settingName == "minimap_size")
		{
			UpdateScale((float)newValue);
		}
	}
}
