using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

public class ObjectiveArrow : MonoBehaviour
{
	private Vector3 offset;

	public Transform tutorialArrow;

	public RectTransform canvasRect;

	private float hideAtDistance;

	private float timeout;

	private float targetAtTime;

	private float minTime;

	private float scaleMultiplier;

	private Vector3 targetSize;

	private Vector3 fromScale;

	private float timer;

	private float scaleTime;

	public Transform target
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2371F14) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		set
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2371F24) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}
	}

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2371F3F) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SetTarget(Transform t, Vector3 offset, float hideAtDistance, float timeout, float scaleMultiplier = 1f)
	{
		Show();
	}

	public void ClearTarget()
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2372164) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	private void Show()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23720CB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Hide()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2372239) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private bool IsHidden()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x237227B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void UpdateSize()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2372372) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x237247A) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void TargetFollowItem()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x237297E) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private Vector3 calculateWorldPosition(Vector3 position, Camera camera)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2372B23) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public ObjectiveArrow()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2372D57) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
