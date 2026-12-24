using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;
using UnityEngine;

public class BossOrb : MonoBehaviour
{
	public Rigidbody rb;

	public SphereCollider collider;

	public GameObject explosion;

	public GameObject trail;

	public RandomSfx randomSfx;

	private Vector3 offset;

	private Enemy boss;

	private int iterationsBeforeExplode;

	private float overshootDistance;

	private float moveInterval;

	private float nextMoveTime;

	private float moveTimer;

	private float moveOverSeconds;

	private float maxMoveDistance;

	private Vector3 fromPosition;

	private Vector3 toPosition;

	private bool isFired;

	public float spinSpeed;

	private float currentAngle;

	private float moveDist;

	private Vector3 moveDirection;

	private float moveSpeed;

	private int numMoves;

	protected void Start()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x218BC58) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void Set(float startDelay, int currentPhase, Enemy ignoreCollisionEnemy, int numOrbs, int orbIndex)
	{
		throw new AnalysisFailedException("An action of type Implicit4ByteFieldReadAction at (0x218BC8E) is corrupt (Local local6 has been stripped out for being unused, so doesn't have a variable.) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x218BF2A) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x218CABE) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void FloatMovement()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x218C070) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void UpdateMoving()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x218C263) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void StartMoving()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x218C7B8) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void OnCollisionEnter(Collision collision)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x218CBF6) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Explode()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x218CB2E) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type BossOrb)}) and cannot be created as IL.");
	}

	private float GetDamage()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x218CF61) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (3)) and cannot be created as IL.");
	}

	public BossOrb()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x218CF9C) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
