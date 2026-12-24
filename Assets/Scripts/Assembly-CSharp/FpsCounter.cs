using System.Collections.Generic;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class FpsCounter : MonoBehaviour
{
	public TextMeshProUGUI text;

	private List<float> samples;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2366385) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void UpdateFps()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2366420) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23665C6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}
}
