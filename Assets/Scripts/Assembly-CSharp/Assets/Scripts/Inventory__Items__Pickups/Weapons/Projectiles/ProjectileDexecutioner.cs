using System.Collections.Generic;
using Assets.Scripts.Actors;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles
{
	public class ProjectileDexecutioner : ProjectileBase
	{
		private struct MeleeHit
		{
			public Vector3 pos;

			public Vector3 dir;

			public MeleeHit(Vector3 pos, Vector3 dir) : this()
			{
			}
		}

		public Vector3 colliderOffset;

		public float testMultiplier;

		public float projectileDistance;

		private float forwardOffset;

		private float upOffset;

		public Vector3 attackDir;

		public float executionChance;

		private static readonly RaycastHit[] sphereHits;

		private DamageContainer dcExecute;

		private List<MeleeHit> effectHits;

		private bool useAudio;

		protected override bool TryInit(int projectileIndex)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x226DE47) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected override Vector3 GetMovementDirection()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x226EC50) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		protected override void MyFixedUpdate()
		{
		}

		protected override void MyUpdate()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x226EC9D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		protected override void FindMovementDirection()
		{
		}

		public void CheckZone(WeaponBase weaponBase, float radius, GameObject hitEffect = null)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x226E478) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private void SpawnEffect()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x226EE6B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private float GetRadius()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x226F0C5) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		protected override bool CheckCollision(Collider collider, Vector3 normal)
		{
			return 0 != 0;
		}

		protected override void StepMovement()
		{
		}

		protected override void CheckSpawnCollision()
		{
		}

		public ProjectileDexecutioner()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x226F154) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		static ProjectileDexecutioner()
		{
			throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x226F2D4) is corrupt (Missing created local or type of array) and cannot be created as IL.");
		}
	}
}
