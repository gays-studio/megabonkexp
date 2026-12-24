using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;
using UnityEngine;

public class BossOrbBleed : MonoBehaviour
{
	public Rigidbody rb;

	public SphereCollider collider;

	public GameObject explosion;

	public GameObject trail;

	public RandomSfx randomSfx;

	private Enemy boss;

	private float acceleration;

	private bool isFired;

	private float speed;

	private float moveAtTime;

	private float destroyAtTime;

	private Vector3 offset;

	private Vector3 velocity;

	private float moveTimer;

	private float moveOverSeconds;

	public float spinSpeed;

	private float currentAngle;

	protected void Start()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x218CFC8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void Set(Enemy boss, int currentPhase, int numOrbs, int orbIndex)
	{
		throw new AnalysisFailedException("An action of type Implicit4ByteFieldReadAction at (0x218CFFC) is corrupt (Local local5 has been stripped out for being unused, so doesn't have a variable.) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x218D1E7) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x218D78E) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type BossOrbBleed)}) and cannot be created as IL.");
	}

	private void ShootOrb()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x218D4A4) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void Movement()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x218D508) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void FloatMovement()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x218D323) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void OnCollisionEnter(Collision collision)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x218D921) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Explode()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x218D83E) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type BossOrbBleed)}) and cannot be created as IL.");
	}

	private float GetDamage()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x218DDA1) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (3)) and cannot be created as IL.");
	}

	public BossOrbBleed()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x218DDC0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
