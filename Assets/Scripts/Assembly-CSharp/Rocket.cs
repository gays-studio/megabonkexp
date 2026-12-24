using System;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Cpp2IlInjected;
using UnityEngine;

public class Rocket : MonoBehaviour
{
	private float damage;

	private float spawnedAtTime;

	private float projectileSpeed;

	public float projectileRadius;

	private float upTime;

	private float expirationTime;

	private WeaponBase weaponBase;

	private bool useGenericPool;

	private string damageSource;

	public Action A_ProjectileDone;

	private Vector3 startDirection;

	private Vector3 lastDirection;

	private Enemy targetEnemy;

	private Vector3 currentDir;

	private float nextFindTime;

	protected static readonly RaycastHit[] raycastBuffer;

	private float procCoefficient;

	private DamageContainer reuseDc;

	public void Set(Vector3 pos, float damage, float procCoefficient, WeaponBase weaponBase, bool useGenericPool, string damageSource)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231C5FA) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x231C8D1) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private Vector3 GetMovementDirection()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231CA37) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void SetTarget(Enemy targetEnemy)
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x231CFC4) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	private void FindTarget()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231CF40) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected virtual void StepMovement()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231D02B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected virtual void CheckSpawnCollision()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231D464) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected virtual bool CheckCollision(Collider collider, Vector3 normal)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x231D584) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private bool HitEnemy(Collider collider, Vector3 normal)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231D6A3) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void HitOther(Collider collider, Vector3 normal)
	{
		ProjectileDone();
	}

	private void CheckTimeout()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231C968) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected void ProjectileDone()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231DA13) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public Rocket()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x231DC1F) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	static Rocket()
	{
		throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x231DCB8) is corrupt (Missing created local or type of array) and cannot be created as IL.");
	}
}
