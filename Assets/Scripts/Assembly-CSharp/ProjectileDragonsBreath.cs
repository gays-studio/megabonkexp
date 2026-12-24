using System.Collections.Generic;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Menu.Shop;
using Cpp2IlInjected;
using UnityEngine;

public class ProjectileDragonsBreath : ConstantAttack
{
	public ParticleSystem ps;

	public AudioSource sfx;

	public AudioClip sfxStart;

	public AudioClip sfxLoop;

	private float defaultVolume;

	private ParticleSystem.VelocityOverLifetimeModule[] velocities;

	private ParticleSystem[] particles;

	private float startTime;

	private float stopTime;

	private float previousStopTime;

	private float stopHitboxTime;

	private Dictionary<Collider, float> enemyHitCooldowns;

	private float enemyHitCooldown;

	private float hitboxCooldown;

	private float nextHitboxTime;

	private bool isActive;

	private float range;

	private float duration;

	private float rotationSpeed;

	private float cooldown;

	private float minCooldown;

	private Vector3 attackDir;

	private float nextFindTargetTime;

	private float findTargetInterval;

	private Enemy enemyTarget;

	private float lingerTime;

	private float scaleTimer;

	private float scaleOverTime;

	private float oldRange;

	private float scale;

	private float oldScale;

	protected override void Init()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23265A9) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2326772) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void FindClosestTarget()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2326B50) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2326EB6) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private bool HitEnemy(Collider collider)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23279C2) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	private void StepActive()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2327685) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private bool IsAttacking()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2327D96) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	private void SizeUpdate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23268FB) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected override void OnWeaponStatUpdate(EStat stat, EWeapon weapon)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2327DA8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	protected override void OnStatUpdate(EStat stat)
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2327E05) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	private void UpdateSize()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2327FC3) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void UpdateCooldown()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2328074) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public override bool IsManualRotation()
	{
		return true;
	}

	public override float GetAuraRotationSpeed()
	{
		return 0f;
	}

	private void UpdateSfx()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x232699A) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnDrawGizmosSelected()
	{
	}

	public ProjectileDragonsBreath()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2328139) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
