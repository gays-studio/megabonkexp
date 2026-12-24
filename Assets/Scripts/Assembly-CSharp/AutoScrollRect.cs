using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

public class AutoScrollRect : MonoBehaviour
{
	public ScrollRect scrollRect;

	public RectTransform viewport;

	public RectTransform content;

	public GameObject lastSelected;

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21AD009) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void EnsureVisible(RectTransform target, float padding = 20f)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21AD1E7) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void ManualRefresh()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21A4772) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}
}
