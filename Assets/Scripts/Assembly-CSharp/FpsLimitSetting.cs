using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Localization;

public class FpsLimitSetting : MonoBehaviour
{
	private BetterSetting betterSetting;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2198481) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2198ACB) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnSettingUpdated(string settingName, object oldValue, object newValue)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2198BF5) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void OnLocaleChanged(Locale locale)
	{
		Refresh();
	}

	private void Refresh()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21985E6) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
