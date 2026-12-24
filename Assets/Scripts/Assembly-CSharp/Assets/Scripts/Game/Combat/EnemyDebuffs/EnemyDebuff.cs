using System.Runtime.CompilerServices;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;

namespace Assets.Scripts.Game.Combat.EnemyDebuffs
{
	public abstract class EnemyDebuff
	{
		protected Enemy enemy;

		public int ticksLeft
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22E28E3) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			protected set
			{
			}
		}

		public EnemyDebuff()
		{
		}

		public void Set(Enemy enemy, DamageContainer dc, float duration, int stacks = 1)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22E216E) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public virtual void Tick()
		{
		}

		public bool IsDone()
		{
			throw new AnalysisFailedException("An action of type LessThanOrEqualRegisterSetAction at (0x22E2994) is corrupt (Missing a comparison argument) and cannot be created as IL.");
		}

		public void Refresh(float duration, int stacks)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E2934) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private int GetTicks(float duration)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E29FD) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private void RefreshTimeout(float duration)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E2B34) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public void ResetState()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22E2710) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public abstract void AddStacks(int numStacks);

		public abstract int GetStacks();

		public abstract void MyTick();

		public abstract EDebuff GetDebuffType();

		public abstract void OnRemove(bool fromDeath);

		public abstract void OnAdded();

		public abstract void OnRefresh();

		protected abstract void OnResetState();
	}
}
