using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

public class ResolutionWindow : Window
{
	public GameObject resolutionButtonPrefab;

	private List<MyButtonResolution> resolutionButtons;

	private new void OnEnable()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21AE6AD) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	private void Refresh()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21AE7EB) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public ResolutionWindow()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21AED09) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
