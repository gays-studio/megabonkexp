using Assets.Scripts.UI.Menu.Windows;
using Cpp2IlInjected;
using UnityEngine;

public class UpdateNavOnSettingChanged : MonoBehaviour
{
	public TabsExplicitNavigation navigation;

	public AutoScrollRect autoScrollRect;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21A4463) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21A4593) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnEnable()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A465B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnSettingUpdated(string settingName, object o1, object o2)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21A46F1) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void Refresh()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A468B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnValidate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21A47ED) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}
}
