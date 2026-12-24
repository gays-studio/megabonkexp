using System;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Cpp2IlInjected;
using MilkShake;
using UnityEngine;

public class GhostKingAttackDarkness : EnemySpecialAttackPrefab
{
	public GameObject blastSphere;

	public AudioSource audioStart;

	public AudioSource audioCharge;

	public AudioSource audioBlast;

	public AudioSource audioLampSave;

	public ParticleSystem[] chargeParticles;

	public ParticleSystem blastParticles;

	public ShakePreset shakePreset;

	public static Action<float> A_LightIntensity;

	public static Action A_DarknessAttackSetEnemyTarget;

	public static Action A_Explode;

	private float timer;

	private float explodeAtTime;

	private float unchargeTime;

	private float sphereScaleBeforeBlast;

	private bool hasBlasted;

	private bool hasDamaged;

	private float blastToDamageDelay;

	private bool enemyDied;

	protected override void Init()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22CCE84) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22CCF9B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Blast()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22CD3D7) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void BlastDamage()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22CD5F0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void FinishAttack()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22CD549) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type GhostKingAttackDarkness)}) and cannot be created as IL.");
	}

	protected override void OnEnemyDied(Enemy enemy)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22CDAFB) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public GhostKingAttackDarkness()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22CDB71) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
