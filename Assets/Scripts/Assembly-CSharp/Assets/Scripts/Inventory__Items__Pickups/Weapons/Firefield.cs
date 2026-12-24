using System.Collections.Generic;
using Assets.Scripts.Actors;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{
	public class Firefield : MonoBehaviour
	{
		private float collisionCooldown;

		private float spawnTime;

		private float aliveTime;

		private float spawnRadius;

		private Vector3 normal;

		private WeaponBase weaponBase;

		private float damage;

		private string damageSource;

		private DamageContainer recycledDx;

		private float nextCheckDamageTime;

		private static Dictionary<Collider, int> numTimesEnemiesHitThisTick;

		private static bool hasDamage;

		private static float damageThisTick;

		private float visualRadius;

		private float desiredVisualRadius;

		public void Set(Vector3 pos, Vector3 fallbackPos, float radius, float duration, float damage, WeaponBase weaponBase, string damageSource)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2262F00) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		protected void FixedUpdate()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x22636C0) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool IsWeaponAttack()
		{
			throw new AnalysisFailedException("An action of type NotEqualRegisterSetAction at (0x2263785) is corrupt (Missing a comparison argument) and cannot be created as IL.");
		}

		private void LateUpdate()
		{
			throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x2263AEA) is corrupt (FieldRead is null) and cannot be created as IL.");
		}

		private void CheckDamage()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2263871) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void TryPopDamage()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2263C27) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private float GetEffectiveRadius()
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x2264C00) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		private float GetHitboxRadius()
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x2264420) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		protected void Update()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2264C1E) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void OnDrawGizmosSelected()
		{
			throw null;
		}

		public Firefield()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22650FF) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		static Firefield()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x226519F) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
