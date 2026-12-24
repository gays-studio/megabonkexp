using Cpp2IlInjected;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{
	public class PassiveAbilityFloating : PassiveAbility
	{
		private float floatingDamagePerLevel;

		private float lastSetDamage;

		private float updateDamageAtTime;

		private float updateDamageCooldown;

		public override void Init()
		{
		}

		public override void Cleanup()
		{
		}

		public override void Tick()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22ACDAD) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		public override EPassive GetPassiveType()
		{
			return EPassive.Float;
		}

		public override string GetDescription(LocalizedString localizedString)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22AD138) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public PassiveAbilityFloating()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22A86F7) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
