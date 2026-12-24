using System.Collections.Generic;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using Cpp2IlInjected;
using UnityEngine;

public class LaserBeamAttack : ConstantAttack
{
	public LineRenderer linerenderer;

	public GameObject laserStart;

	public GameObject laserEnd;

	private float radius;

	private Vector3 laserDir;

	private Enemy target;

	private float laserStopTime;

	private float laserStartedAtTime;

	private float laserReadyTime;

	private bool isShooting;

	private Vector3 prevStart;

	private Vector3 prevEnd;

	private Vector3 center;

	private Quaternion rotation;

	private Vector3 halfExtents;

	public AudioSource audioLoop;

	public GameObject explosionFx;

	private Dictionary<Collider, float> enemyHitCooldowns;

	private float hitCooldown;

	[Header("Whip Effect")]
	public int whipSegments;

	public float whipAmplitude;

	public float whipFrequency;

	public float animateWhipTime;

	private float whipAnimationTime;

	private static readonly Collider[] sphereHits;

	private static readonly Collider[] boxHits;

	private float laserRadius;

	private new void Awake()
	{
		throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x231A1E5) is corrupt (FieldRead is null) and cannot be created as IL.");
	}

	private new void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x231A305) is corrupt (FieldRead is null) and cannot be created as IL.");
	}

	private void OnWeaponToggled(WeaponBase weaponBase)
	{
		StopLaser();
	}

	protected override void Init()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231A76F) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x231A867) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void StartLaser()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231A92E) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void StopLaser()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x231A40C) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void RenderLaser()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x231ABC9) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private Vector3 GetBeamStart()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x231B74B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private Vector3 GetBeamEnd()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231B806) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void FindTarget()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231B5B8) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x231B8A4) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void ProcessHits(Collider[] colliders, int count)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x231BE42) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void HitEnemy(Collider collider)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x231BF20) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void UpdateSize()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231A7FF) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private float GetRadius()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x231C308) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public override float GetAuraRotationSpeed()
	{
		return 0f;
	}

	private float GetDuration()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231B6BD) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private float GetCooldown()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231B721) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	protected override void OnWeaponStatUpdate(EStat stat, EWeapon weapon)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x231C328) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	protected override void OnStatUpdate(EStat stat)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x231C367) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public LaserBeamAttack()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x231C42F) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	static LaserBeamAttack()
	{
		throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x231C528) is corrupt (Missing created local or type of array) and cannot be created as IL.");
	}
}
