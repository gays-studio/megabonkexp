using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{
	public class PassiveAbilityMissing : PassiveAbility
	{
		public override void Init()
		{
		}

		public override void Tick()
		{
		}

		public override void Cleanup()
		{
		}

		public override EPassive GetPassiveType()
		{
			return EPassive.None;
		}

		public PassiveAbilityMissing()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22A80C9) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
