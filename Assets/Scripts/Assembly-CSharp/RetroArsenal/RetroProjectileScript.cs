using Cpp2IlInjected;
using UnityEngine;

namespace RetroArsenal
{
	public class RetroProjectileScript : MonoBehaviour
	{
		public GameObject impactParticle;

		public GameObject projectileParticle;

		public GameObject muzzleParticle;

		public GameObject[] trailParticles;

		[Header("Adjust if not using Sphere Collider")]
		public float colliderRadius;

		[Range(0f, 1f)]
		public float collideOffset;

		private Rigidbody rb;

		private Transform myTransform;

		private SphereCollider sphereCollider;

		private float destroyTimer;

		private bool destroyed;

		private void Start()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F75EE) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void FixedUpdate()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x22F7863) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void DestroyMissile()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22F80FE) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		private void RotateTowardsDirection()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22F8386) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}
