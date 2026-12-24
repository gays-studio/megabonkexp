using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

public class StartBlackOverlay : MonoBehaviour
{
	public RawImage overlay;

	private bool hasSubscribed;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x238AF16) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Start()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x238B146) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnGenerationComplete()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238B243) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void HideBlackScreen()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x238B258) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x238B2B5) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
