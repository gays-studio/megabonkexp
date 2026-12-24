using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class ToolTip : MonoBehaviour
{
	public TextMeshProUGUI t_tip;

	public CanvasGroup group;

	public Canvas parentCanvas;

	public RectTransform backDrop;

	public static ToolTip Instance;

	private bool visible;

	private bool useMouse;

	private float x;

	private float speed;

	private float offset;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B042E) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21B0613) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public void SetTip(string text)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21B071B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SetTip(string text, RectTransform uiElement)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21B078E) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public void HideTip()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21B08A0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B090C) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}
}
