using System;
using System.Linq;
using Assets.Scripts.Actors.Player;
using TMPro;
using UnityEngine;
using UnityEngine.Profiling;

public class DebugUI : MonoBehaviour
{
	public TextMeshProUGUI t_fps;

	public TextMeshProUGUI t_speed;

	public TextMeshProUGUI t_ram;

	private float fpsTimer;

	private int frameCount;

	private float fpsUpdateInterval = 0.25f;

	private float[] speedSamples = new float[2];

	private int speedSampleIndex;

	private float sampleSpeedInterval = 0.1f;

	private float sampleRamInterval = 0.5f;

	private void Awake()
	{
		InvokeRepeating("SampleSpeed", 0f, sampleSpeedInterval);
		InvokeRepeating("SampleRam", 0f, sampleRamInterval);
		if (SaveManager.Instance != null && SaveManager.Instance.config != null)
		{
			t_fps.gameObject.SetActive(SaveManager.Instance.config.cfGameSettings.debug_fps == 1);
			t_speed.gameObject.SetActive(SaveManager.Instance.config.cfGameSettings.debug_speed == 1);
			t_ram.gameObject.SetActive(SaveManager.Instance.config.cfGameSettings.debug_ram == 1);
		}
		CurrentSettings.A_SettingUpdated = (Action<string, object, object>)Delegate.Combine(CurrentSettings.A_SettingUpdated, new Action<string, object, object>(OnSettingUpdated));
	}

	private void OnDestroy()
	{
		CurrentSettings.A_SettingUpdated = (Action<string, object, object>)Delegate.Remove(CurrentSettings.A_SettingUpdated, new Action<string, object, object>(OnSettingUpdated));
	}

	private void OnSettingUpdated(string setting, object oldValue, object newValue)
	{
		if (setting == "debug_fps")
		{
			t_fps.gameObject.SetActive((int)newValue == 1);
		}
		else if (setting == "debug_speed")
		{
			t_speed.gameObject.SetActive((int)newValue == 1);
		}
		else if (setting == "debug_ram")
		{
			t_ram.gameObject.SetActive((int)newValue == 1);
		}
	}

	private void Update()
	{
		UpdateFps();
	}

	private void UpdateFps()
	{
		if (t_fps.gameObject.activeInHierarchy)
		{
			fpsTimer += Time.unscaledDeltaTime;
			frameCount++;
			if (fpsTimer >= fpsUpdateInterval)
			{
				float f = (float)frameCount / fpsTimer;
				t_fps.text = $"FPS: {Mathf.RoundToInt(f)}";
				fpsTimer = 0f;
				frameCount = 0;
			}
		}
	}

	private void SampleSpeed()
	{
		if (t_speed.gameObject.activeInHierarchy && !(MyPlayer.Instance == null) && !(MyPlayer.Instance.playerMovement.GetRb() == null))
		{
			if (MyPlayer.Instance == null)
			{
				t_speed.text = "SPD: 0";
				return;
			}
			speedSamples[speedSampleIndex % speedSamples.Length] = MyPlayer.Instance.playerMovement.GetSpeedHorizontal();
			speedSampleIndex++;
			float num = speedSamples.Average();
			t_speed.text = $"SPD: {num:F1}";
		}
	}

	private void SampleRam()
	{
		if (t_ram.gameObject.activeInHierarchy)
		{
			long totalReservedMemoryLong = Profiler.GetTotalReservedMemoryLong();
			int systemMemorySize = SystemInfo.systemMemorySize;
			float num = (float)totalReservedMemoryLong / 1048576f;
			int num2 = ((systemMemorySize > 0) ? systemMemorySize : 16000);
			float num3 = num / (float)num2 * 100f;
			t_ram.text = $"RAM: {num:N0} MB ({num3:N0}%)";
		}
	}
}
