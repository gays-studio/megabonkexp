using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class DebugUI : MonoBehaviour
{
	public TextMeshProUGUI t_fps;

	public TextMeshProUGUI t_speed;

	public TextMeshProUGUI t_ram;

	private float fpsTimer;

	private int frameCount;

	private float fpsUpdateInterval;

	private float[] speedSamples;

	private int speedSampleIndex;

	private float sampleSpeedInterval;

	private float sampleRamInterval;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x235FE0C) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (3)) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23602B3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnSettingUpdated(string setting, object oldValue, object newValue)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23603C1) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void Update()
	{
		UpdateFps();
	}

	private void UpdateFps()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23604D5) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void SampleSpeed()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23606E9) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void SampleRam()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x236094A) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public DebugUI()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2360B30) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
