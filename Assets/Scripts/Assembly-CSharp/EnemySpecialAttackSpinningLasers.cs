using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Cpp2IlInjected;
using UnityEngine;

public class EnemySpecialAttackSpinningLasers : EnemySpecialAttackPrefab
{
	public Rigidbody rb;

	public Transform disk;

	public Transform laserParent;

	private Transform[] lasers;

	private float overAtTime;

	private float startedAtTime;

	private float laserLength;

	private float maxLaserLength;

	private Vector3 defaultScale;

	private float defaultVolume;

	public AudioSource audio;

	private float audioFadeTime;

	private float damageCooldown;

	private float nextDamageReadyTime;

	public float defaultSpinSpeed;

	public float diskRotationSpeed;

	private float spinSpeed;

	private float spinAngle;

	private float spinPhaseOffset;

	protected override void Init()
	{
		throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x22CA9BC) is corrupt (FieldRead is null) and cannot be created as IL.");
	}

	private void OnceInit()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22CAB9D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x22CADA0) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnTriggerStay(Collider other)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22CBA36) is corrupt (Mismatched instance parameter. Expecting an instance of Assets.Scripts.Game.Combat.EnemySpecialAttacks.EnemySpecialAttack, actually {'this' (function parameter, type EnemySpecialAttackSpinningLasers)}) and cannot be created as IL.");
	}

	private void RotationStuff()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22CB28C) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
