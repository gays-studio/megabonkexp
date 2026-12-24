using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesActives
{
	public abstract class ActiveAbility
	{
		protected float readyAtTime;

		public void Use()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22B4CAA) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public abstract void Tick();

		private bool IsReady()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22B4DD8) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		public abstract void Init();

		public abstract void Cleanup();

		public abstract void UseImplementation();

		public abstract float GetCooldown();
	}
}
