using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Game.Combat
{
	public static class CombatScaling
	{
		private static float speedMultiplicationPerMinute = 0.025f;

		private static float hpMultiplicationPerMinute = 0.1f;

		private static float damageMultiplicationPerMinute = 0.028f;

		private static float knockbackResistancePerMinute = 0.028f;

		private static float stageSpeedMultiplier = 0.15f;

		private static float stageDamageMultiplier = 0.5f;

		private static float stageKnockbackResMultiplier = 0.5f;

		private static float GetMinutes()
		{
			return MyTime.difficultyTimer / 60f;
		}

		public static float GetStageMultiplier()
		{
			return MapController.GetStageIndex();
		}

		public static float GetStageSpeedMultiplier()
		{
			switch (MapController.GetStageIndex())
			{
			case 0:
				return 0f;
			case 1:
				return 0.18f;
			case 2:
				return 0.46f;
			default:
				return Mathf.Pow(5f, MapController.GetStageIndex()) - 1f;
			}
		}

		public static float GetStageHpMultiplier()
		{
			float num = 1f + PlayerStats.GetStat(EStat.Difficulty) * 0.45f;
			switch (MapController.GetStageIndex())
			{
			case 0:
				return 0f;
			case 1:
				return 27f * num;
			case 2:
				return 145f * num;
			default:
				return Mathf.Pow(20f, MapController.GetStageIndex()) - 1f;
			}
		}

		public static float GetStageDamageMultiplier()
		{
			switch (MapController.GetStageIndex())
			{
			case 0:
				return 0f;
			case 1:
				return 2f;
			case 2:
				return 4f;
			default:
				return Mathf.Pow(20f, MapController.GetStageIndex()) - 1f;
			}
		}

		public static float GetSpeedMultiplierAddition(out float baseAddition, out float swarmAddition, out float stageAddition)
		{
			baseAddition = GetMinutes() * speedMultiplicationPerMinute * PlayerStats.GetStat(EStat.EnemyScalingMultiplier);
			swarmAddition = GetSwarmSpeedMultiplier();
			stageAddition = GetStageSpeedMultiplier();
			return 0f + baseAddition + swarmAddition + stageAddition;
		}

		public static float GetHpMultiplierAddition(out float baseAddition, out float swarmAddition, out float stageAddition)
		{
			baseAddition = GetMinutes() * hpMultiplicationPerMinute * PlayerStats.GetStat(EStat.EnemyScalingMultiplier);
			swarmAddition = GetFinalSwarmHpMultiplier();
			stageAddition = GetStageHpMultiplier();
			return 0f + baseAddition + swarmAddition + stageAddition;
		}

		public static float GetDamageMultiplierAddition(out float baseAddition, out float swarmAddition, out float stageAddition)
		{
			baseAddition = GetMinutes() * damageMultiplicationPerMinute * PlayerStats.GetStat(EStat.EnemyScalingMultiplier);
			swarmAddition = GetFinalSwarmDamageMultiplier();
			stageAddition = GetStageDamageMultiplier();
			return 0f + baseAddition + swarmAddition + stageAddition;
		}

		public static float GetKnockbackResistanceMultiplierAddition(out float baseAddition, out float swarmAddition, out float stageAddition)
		{
			baseAddition = GetMinutes() * knockbackResistancePerMinute * PlayerStats.GetStat(EStat.EnemyScalingMultiplier);
			swarmAddition = GetFinalSwarmMultiplier();
			stageAddition = GetStageMultiplier() * stageKnockbackResMultiplier;
			return 0f + baseAddition + swarmAddition + stageAddition;
		}

		public static float GetFinalSwarmMultiplier()
		{
			float num = MyTime.finalSwarmTimer / 60f;
			return Mathf.Pow(2f, num * 2f) - 1f;
		}

		public static float GetFinalSwarmHpMultiplier()
		{
			float num = MyTime.finalSwarmTimer / 60f;
			return Mathf.Pow(2f, num * 2f) - 1f;
		}

		public static float GetFinalSwarmDamageMultiplier()
		{
			float p = MyTime.finalSwarmTimer / 60f;
			return Mathf.Pow(2f, p) - 1f;
		}

		public static float GetSwarmSpeedMultiplier()
		{
			return Mathf.Clamp(GetFinalSwarmMultiplier() * 0.5f, 0f, 20f);
		}
	}
}
