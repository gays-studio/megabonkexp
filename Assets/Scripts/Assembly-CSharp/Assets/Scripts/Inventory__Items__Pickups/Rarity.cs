using Assets.Scripts.Inventory__Items__Pickups.Items;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups
{
	public static class Rarity
	{
		public static ERarity GetUpgradeOfferRarity(float luck)
		{
			throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x225F949) is corrupt (Missing created local or type of array) and cannot be created as IL.");
		}

		public static ERarity GetEncounterOfferRarity(float luck)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x225FB30) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static EItemRarity GetItemRarity(float luck)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x225A74C) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public static EItemRarity GetShadyGuyRarity(float luck, float[] customWeights = null)
		{
			throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x225FBA0) is corrupt (Missing created local or type of array) and cannot be created as IL.");
		}

		public static void CalculateRarityWeights(float[] rarityWeights, float luck)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x225FA51) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static float GetMultiplier(ERarity rarity)
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x225FC80) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}
	}
}
