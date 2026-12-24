using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles
{
	public class ProjectileBasic : ProjectileBase
	{
		protected GameObject currentTarget;

		protected override bool TryInit(int projectileIndex)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x226D4B5) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		protected override void FindMovementDirection()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x226D893) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		protected override Vector3 GetMovementDirection()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x226DB47) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected override void MyFixedUpdate()
		{
		}

		protected override void MyUpdate()
		{
		}

		private void OnCollisionEnter(Collision collision)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x226DC6A) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnTriggerEnter(Collider collider)
		{
			throw new AnalysisFailedException("No IL was generated.");
		}

		public ProjectileBasic()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x226DD9E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}
