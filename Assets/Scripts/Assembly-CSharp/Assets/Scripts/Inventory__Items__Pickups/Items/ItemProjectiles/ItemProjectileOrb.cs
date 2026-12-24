using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemProjectiles
{
	public class ItemProjectileOrb : ItemProjectile
	{
		private float startTime;

		private float hoverTime;

		private float offsetTime;

		private float spinSpeed;

		private float currentAngle;

		private float moveTimer;

		private Vector3 offset;

		private Transform orbitTarget;

		private Vector3 defaultScale;

		private bool fired;

		public GameObject fireSfx;

		private Vector3 movementDirection;

		protected override void Init()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2281FAC) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type Assets.Scripts.Inventory__Items__Pickups.Items.ItemProjectiles.ItemProjectileOrb)}) and cannot be created as IL.");
		}

		private void FireOrb()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2282254) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		protected override void Step()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x228280B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected override Vector3 GetMovementDirection()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2282AE0) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		protected void StepHoverMovement()
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x22828AB) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		protected override void ProjectileDone()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2282B43) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public ItemProjectileOrb()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2282BB1) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
