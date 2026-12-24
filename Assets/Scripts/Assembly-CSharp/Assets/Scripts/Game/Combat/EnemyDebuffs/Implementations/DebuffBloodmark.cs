using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;

namespace Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations
{
	public class DebuffBloodmark : EnemyDebuff
	{
		public const float defaultDuration = 4f;

		private int stacks;

		public static string damageSource;

		private DamageContainer dc;

		private float baseDamageMultiplier;

		private float damage;

		private bool isDone;

		private bool isSubscribed;

		public override int GetStacks()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22E2D03) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		public override void MyTick()
		{
		}

		public float GetDamage()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22E2D25) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		public override void AddStacks(int numStacks)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E2D93) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override EDebuff GetDebuffType()
		{
			return EDebuff.Bloodmark;
		}

		public override void OnRemove(bool fromDeath)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E309D) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void OnAdded()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E3238) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnEnemyDamaged(Enemy e, DamageContainer dc)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E3357) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		public override void OnRefresh()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E33F4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected override void OnResetState()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22E3400) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public DebuffBloodmark()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22E265F) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		static DebuffBloodmark()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E34F0) is corrupt (Mismatched instance parameter. Expecting an instance of System.Enum, actually {'il2cppMethodInfo' (type System.Reflection.MethodInfo)}) and cannot be created as IL.");
		}
	}
}
