using Assets.Scripts.UI.Animation;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

public class UiAnimation : MonoBehaviour
{
	public MaskableGraphic element;

	private MaskableGraphic[] subElements;

	private bool checkedChildren;

	private float scaleTarget;

	private float scaleTimer;

	private float scaleTimespan;

	private float fromScale;

	private EEasing scaleEasing;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2361B4D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void CheckSubElements()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2361B94) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void CrossFadeAndScaleIn(float time, EEasing easing = EEasing.Linear)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2361BFE) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void ScaleIn(float time, EEasing easing = EEasing.Linear)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2361EFE) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void CrossFade(float alpha, float time)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2361C9E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void Scale(float scale, float time, EEasing easing = EEasing.Linear)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2361D87) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2361F86) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private float GetEaseValue(float value, EEasing easing)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23620F3) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
