using Cpp2IlInjected;

namespace Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations
{
	public class EnemySpecialAttackPrefabSingle : EnemySpecialAttackPrefab
	{
		public bool grounded;

		public bool predictive;

		protected override void Init()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E118D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void SpawnHitEffect()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E14A3) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}
