using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles
{
	public abstract class ProjectileBase : MonoBehaviour
	{
		public WeaponBase weaponBase;

		protected WeaponAttack weaponAttack;

		public float projectileRadius;

		private float baseProjectileRadius;

		public Vector3 direction;

		public int bounces;

		public int maxBounces;

		protected bool timedOut;

		protected float expirationTime;

		protected float projectileSpeed;

		protected static readonly RaycastHit[] raycastBuffer;

		protected Collider lastHitEnemy;

		protected HashSet<Collider> hitEnemies;

		public void Set(WeaponBase weaponBase, WeaponAttack weaponAttack, int projectileIndex)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x226BC1F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		protected float GetDuration()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x226BEBB) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		protected abstract bool TryInit(int projectileIndex);

		private void FixedUpdate()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x226BF51) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected virtual void CheckSpawnCollision()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x226C0C4) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		protected abstract Vector3 GetMovementDirection();

		protected virtual void StepMovement()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x226C1FD) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void Update()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x226C611) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void CheckTimeout()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x226C008) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		protected void ProjectileDone()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x226BED6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		protected abstract void MyFixedUpdate();

		protected abstract void MyUpdate();

		protected virtual bool CheckCollision(Collider collider, Vector3 normal)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x226C6D2) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected virtual bool HitEnemy(Collider collider, Vector3 normal)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x226C850) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		protected abstract void FindMovementDirection();

		protected virtual void HitOther(Collider collider, Vector3 normal)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x226CCE8) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		protected ProjectileBase()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x226D1CF) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		static ProjectileBase()
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x226D284) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}
	}
}
