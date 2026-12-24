using Cpp2IlInjected;

namespace Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations
{
	public class DebuffStun : EnemyDebuff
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
			return EDebuff.Stun;
		}

		public override void OnAdded()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E3E58) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void OnRemove(bool fromDeath)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E3E78) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void OnRefresh()
		{
		}

		protected override void OnResetState()
		{
		}

		public override void AddStacks(int numStacks)
		{
		}
	}
}
