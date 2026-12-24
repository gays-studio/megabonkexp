using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

public class LanguageButtonMenu : MonoBehaviour
{
	public TextMeshProUGUI languageText;

	public TextSizer textSizer;

	public ButtonTextWrapper buttonTextWrapper;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B2A3A) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21B2B69) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21B2BD9) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnLocaleChanged(Locale newLocale)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B2AE0) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void DelayedRefresh()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B2C57) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}
}
