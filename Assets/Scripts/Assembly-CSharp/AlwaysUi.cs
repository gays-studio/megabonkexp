using Cpp2IlInjected;
using UnityEngine;

public class AlwaysUi : MonoBehaviour
{
	public UiTextPopup UiTextPopup;

	public SelectionArrow selectionArrow;

	public GameObject resolutionWindow;

	public GameObject languageWindow;

	public DynamicWindows dynamicWindows;

	public ConfigWarning configWarning;

	public TooltipNew tooltipNew;

	public static AlwaysUi Instance;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x235E777) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void OpenLanguageWindow()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x235E7E8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnGUI()
	{
	}

	private void OnApplicationFocus(bool hasFocus)
	{
	}

	private void OnApplicationPause()
	{
	}
}
