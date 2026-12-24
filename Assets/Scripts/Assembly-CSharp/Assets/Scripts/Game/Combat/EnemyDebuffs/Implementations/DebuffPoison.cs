using Cpp2IlInjected;

namespace Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations
{
	public class DebuffPoison : EnemyDebuff
	{
		public static int numPoisonedEnemies;

		private int stacks;

		public static string poisonDamageSource;

		public float GetDamageForHpBar()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E3A84) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public override void MyTick()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22E3B77) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public static float GetPoisonDamagePerTick(int stacks)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E3ADE) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public override EDebuff GetDebuffType()
		{
			return EDebuff.Poison;
		}

		public override void OnRemove(bool fromDeath)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E3C9B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void OnAdded()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E3D0B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected override void OnResetState()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22E3D60) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public override void OnRefresh()
		{
		}

		public override void AddStacks(int numStacks)
		{
		}

		public override int GetStacks()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22E3D93) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		static DebuffPoison()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E3DF0) is corrupt (Mismatched instance parameter. Expecting an instance of System.Enum, actually {'il2cppMethodInfo' (type System.Reflection.MethodInfo)}) and cannot be created as IL.");
		}
	}
}
