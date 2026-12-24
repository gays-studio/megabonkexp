using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class VersionNumber : MonoBehaviour
{
	public TextMeshProUGUI t_version;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23615E3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2361773) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void Refresh()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23616BA) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}
}
