using Assets.Scripts.Actors;
using Cpp2IlInjected;

namespace Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations
{
	public class DebuffFire : EnemyDebuff
	{
		private static string damageSource;

		private DamageContainer dc;

		private bool canDamage;

		public override int GetStacks()
		{
			return 0;
		}

		public override void MyTick()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E3567) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private float GetDamage()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E374F) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected override void OnResetState()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22E37E0) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public override EDebuff GetDebuffType()
		{
			return EDebuff.Burn;
		}

		public override void OnRemove(bool fromDeath)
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

		public DebuffFire()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22E255F) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		static DebuffFire()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E3890) is corrupt (Mismatched instance parameter. Expecting an instance of System.Enum, actually {'il2cppMethodInfo' (type System.Reflection.MethodInfo)}) and cannot be created as IL.");
		}
	}
}
