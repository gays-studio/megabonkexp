using Cpp2IlInjected;
using UnityEngine;

public class LanguageButton : MonoBehaviour
{
	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B2979) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void OpenLanguages()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B2A09) is corrupt (Mismatched instance parameter. Expecting an instance of AlwaysUi, actually {'this' (function parameter, type LanguageButton)}) and cannot be created as IL.");
	}
}
