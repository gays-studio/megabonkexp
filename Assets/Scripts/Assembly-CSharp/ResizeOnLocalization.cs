using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Localization.Components;

public class ResizeOnLocalization : MonoBehaviour
{
	public Transform rebuildTransform;

	public LocalizeStringEvent localizeStringEvent;

	public TextSizer textSizer;

	public ButtonTextWrapper buttonTextWrapper;

	private bool expectingRebuild;

	private bool expectingRefresh;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238E37F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238E43F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnEnable()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x238E4D0) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnLocalizedStringChanged(string updatedString)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238E542) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void DelayedRefresh()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238E5C3) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Rebuild()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x238E7E0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void OnValidate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238E85B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}
}
