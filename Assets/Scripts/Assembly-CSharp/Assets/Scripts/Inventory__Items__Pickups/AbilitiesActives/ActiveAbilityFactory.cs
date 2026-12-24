using Assets.Scripts.Inventory__Items__Pickups.AbilitiesActives.ImplementationsFuckYou;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesActives
{
	public static class ActiveAbilityFactory
	{
		public static ActiveAbility CreateAbility(EAbiltiyActive ability)
		{
			if (ability == EAbiltiyActive.Dash)
			{
				return new AbilityDash();
			}
			return null;
		}
	}
}
