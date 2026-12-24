using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Cpp2IlInjected;
using UnityEngine;
using Utility;

public class RotatingProjectiles : MonoBehaviour
{
	public GameObject prefab;

	public float baseProjectileRadius;

	public AudioSource audioSpawn;

	public AudioSource audioLoop;

	private float baseLoopVolume;

	private List<ParticleSystem> prefabs;

	private int amount;

	private float projectileRadius;

	private float rotationSpeed;

	private const int maxQuantity = 50;

	private float maxRotationSpeed;

	private Vector3[] rockPositions;

	private List<RaycastUtility.ConeSphere> debugSpheres;

	private Dictionary<int, Dictionary<Collider, float>> projectileEnemiesCooldowns;

	private float enemyHitCooldown;

	public WeaponBase weaponBase;

	private float fadeTimer;

	private float fadeTime;

	private bool isActive;

	private float startTime;

	private float endTime;

	private float duration;

	public float baseDistance;

	private Vector3 defaultScale;

	private Vector3 projectileScale;

	private float scaleMultiplier;

	private float distance;

	public void SetWeapon(WeaponBase weaponBase)
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2190324) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	private void TryInit()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2190F1D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2191134) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private bool CanHitbox()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21914A9) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		StepHitboxes();
	}

	private void StepHitboxes()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2191532) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private bool HitEnemy(int projectileIndex, Collider collider)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2191819) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDrawGizmosSelected()
	{
	}

	public void Show()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2190453) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public void Hide()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2190540) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public void SetAmount(int newAmount)
	{
		throw new AnalysisFailedException("An action of type ConditionalMoveAction at (0x2190C50) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SetSize(float multiplier)
	{
		throw new AnalysisFailedException("An action of type MultiplyRegByGlobalAction at (0x2190E80) is corrupt (Operand we were multiplying by is null or local made was stripped) and cannot be created as IL.");
	}

	public void SetSpeed(float speed)
	{
	}

	public void SetDuration(float duration)
	{
	}

	public RotatingProjectiles()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2191D33) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
