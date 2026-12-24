using System.Collections.Generic;
using Assets.Scripts.Actors;
using Cpp2IlInjected;
using UnityEngine;

public class XpDamager : MonoBehaviour
{
	public Pickup pickup;

	private bool isEnabled;

	private float damage;

	private float radius;

	private Vector3 dir;

	private static readonly RaycastHit[] _hits;

	private Vector3 lastPos;

	private Dictionary<Collider, float> enemyHitCooldowns;

	private float hitCooldown;

	private static string damageSource;

	private static DamageContainer reuseDc;

	private void OnEnable()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2317F21) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23180EB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23181DB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnValueUpdated(int value)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2318001) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2318294) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	protected virtual void StepMovement()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23182FA) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void HitEnemy(Collider collider)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231875F) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	public XpDamager()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2318A6F) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	static XpDamager()
	{
		throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x2318B54) is corrupt (Missing created local or type of array) and cannot be created as IL.");
	}
}
