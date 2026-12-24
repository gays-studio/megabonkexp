using Cpp2IlInjected;
using UnityEngine;

public class InvertedSettingTroll : MonoBehaviour
{
	private BetterSetting betterSetting;

	private static int trollStage;

	private float startedTrollingTime;

	private float trollCooldownSeconds;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2198D09) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21991F3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnSettingUpdated(string settingName, object oldValue, object newValue)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21992E5) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void Refresh()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2198E3A) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public InvertedSettingTroll()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2199310) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
