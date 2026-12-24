using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class ToolTipMouse : MonoBehaviour
{
	public GameObject parent;

	public TextMeshProUGUI t_tooltip;

	private bool opening;

	private float lerpValue;

	private float scaleTime;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21B1129) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21B1379) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OpenTooltip(string linkID, Vector2 position)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21B152B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void CloseTooltip(string linkID)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21B1670) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B169A) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public ToolTipMouse()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21B17B0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
