using Cpp2IlInjected;
using UnityEngine;

public class QuestMonke : MonoBehaviour
{
	public Animator animator;

	public Rigidbody rb;

	private Vector3 runDir;

	private float speed;

	public GameObject dissapearFx;

	private float aliveTime;

	private float deadTime;

	private bool isWalking;

	private Vector3 savedVelocity;

	private float stopMusicAtTime;

	private bool isClimbingWall;

	private float climbSpeed;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22DDBA4) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22DDC69) is corrupt (Mismatched instance parameter. Expecting an instance of MusicController, actually {'this' (function parameter, type QuestMonke)}) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22DDCBF) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22DDD8B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void TryClimb()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22DE639) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void CheckDead()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22DE917) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Die()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22DEA10) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type QuestMonke)}) and cannot be created as IL.");
	}

	public QuestMonke()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22DEA80) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
