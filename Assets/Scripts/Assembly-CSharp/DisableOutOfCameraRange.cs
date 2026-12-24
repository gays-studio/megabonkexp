using Cpp2IlInjected;
using UnityEngine;

public class DisableOutOfCameraRange : MonoBehaviour
{
	private float repeatTime;

	public float range;

	private float sqrRange;

	private bool isVisible;

	public bool useXZVector;

	public GameObject[] objectsToUse;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21820C4) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void SlowUpdate()
	{
		CheckVisibility();
	}

	private void CheckVisibility()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x218221C) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Hide()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2182154) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void Show()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21823A4) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
