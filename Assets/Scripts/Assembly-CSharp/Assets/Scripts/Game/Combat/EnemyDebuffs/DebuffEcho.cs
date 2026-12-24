using Cpp2IlInjected;

namespace Assets.Scripts.Game.Combat.EnemyDebuffs
{
	public class DebuffEcho : EnemyDebuff
	{
		public override int GetStacks()
		{
			return 0;
		}

		public override void MyTick()
		{
		}

		public override EDebuff GetDebuffType()
		{
			return EDebuff.Echo;
		}

		public override void OnRemove(bool fromDeath)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E2B78) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected override void OnResetState()
		{
		}

		public override void OnAdded()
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
