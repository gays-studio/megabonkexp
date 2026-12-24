using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles
{
	public class ProjectileHoming : ProjectileBase
	{
		private Enemy enemyTarget;

		protected override bool TryInit(int projectileIndex)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x226F324) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		protected override void FindMovementDirection()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x226F3EB) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private bool HasBounces()
		{
			throw new AnalysisFailedException("An action of type LessThanRegisterSetAction at (0x226F586) is corrupt (Missing a comparison argument) and cannot be created as IL.");
		}

		protected override Vector3 GetMovementDirection()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x226F59F) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected override void MyFixedUpdate()
		{
		}

		protected override void MyUpdate()
		{
		}

		private void DestroySelf()
		{
			ProjectileDone();
		}

		public ProjectileHoming()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x226F73E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}
