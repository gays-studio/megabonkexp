using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Splines;

public class Rail : MonoBehaviour
{
	private bool isRailingPlayer;

	private float stopRailTime;

	public SplineContainer splineContainer;

	private float restoreCollisionAtTime;

	private bool isIgnoringCollision;

	public Collider renderCollider;

	private Collider playerCollider;

	public bool IsOnCooldown()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22DEAF8) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public void Cooldown(Collider playerCollider)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22DEB33) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22DEBE4) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public bool IsValidPosition()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22DCE5F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnValidate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22DEC95) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}
}
