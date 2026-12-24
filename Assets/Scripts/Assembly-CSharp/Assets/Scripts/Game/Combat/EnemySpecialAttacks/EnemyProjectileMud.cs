using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Game.Combat.EnemySpecialAttacks
{
	public class EnemyProjectileMud : EnemySpecialAttackPrefab
	{
		public GameObject hitEffect;

		public ParticleSystem mudParticles;

		public Transform slamParticles;

		public Transform preParticles;

		public bool grounded;

		public bool predictive;

		protected override void Init()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22C4068) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type Assets.Scripts.Game.Combat.EnemySpecialAttacks.EnemyProjectileMud)}) and cannot be created as IL.");
		}

		private void SpawnHitEffect()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22C4507) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}
	}
}
