using Cpp2IlInjected;

namespace Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations
{
	public class DebuffIce : EnemyDebuff
	{
		public static float slowMultiplier;

		public static int numFrozenEnemies;

		public override int GetStacks()
		{
			return 0;
		}

		public override void MyTick()
		{
		}

		public override EDebuff GetDebuffType()
		{
			return EDebuff.Freeze;
		}

		public override void OnAdded()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E3940) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void OnRemove(bool fromDeath)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E39B0) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected override void OnResetState()
		{
		}

		public override void OnRefresh()
		{
		}

		public override void AddStacks(int numStacks)
		{
		}
	}
}
