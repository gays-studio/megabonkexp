using System.Collections.Generic;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Inventory__Items__Pickups.Xp_and_Levels;
using UnityEngine;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{
	public class PassiveAbilityEnduring : PassiveAbility
	{
		private float sizePerLevel;

		private float maxSize;

		private float damageMultiplierPerFrozenEnemy;

		private float maxDamageFromFrozenEnemies;

		private int lastNumFrozenEnemies;

		public override void Init()
		{
			DebuffIce.numFrozenEnemies = 0;
			PlayerXp.A_LevelUp += OnLevelup;
			GameManager.A_StageStarted += OnStageStarted;
		}

		private void OnStageStarted()
		{
			DebuffIce.numFrozenEnemies = 0;
		}

		public override void Tick()
		{
			if (lastNumFrozenEnemies != DebuffIce.numFrozenEnemies)
			{
				lastNumFrozenEnemies = DebuffIce.numFrozenEnemies;
				float num = (float)DebuffIce.numFrozenEnemies * damageMultiplierPerFrozenEnemy;
				StatModifier statModifier = new StatModifier
				{
					stat = EStat.DamageMultiplier,
					modifyType = EStatModifyType.Multiplication,
					modification = Mathf.Min(1f + num, maxDamageFromFrozenEnemies)
				};
				SetStat(statModifier);
			}
		}

		private void OnLevelup(int level)
		{
			float a = (float)level * sizePerLevel;
			StatModifier statModifier = new StatModifier
			{
				modification = Mathf.Min(a, maxSize),
				stat = EStat.SizeMultiplier,
				modifyType = EStatModifyType.Flat
			};
			SetStat(statModifier);
		}

		public override void Cleanup()
		{
			PlayerXp.A_LevelUp -= OnLevelup;
			GameManager.A_StageStarted -= OnStageStarted;
		}

		public override EPassive GetPassiveType()
		{
			return EPassive.Enduring;
		}

		public override string GetDescription(LocalizedString localizedString)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("stat1", EnumUtility.EnumToReadable(EStat.SizeMultiplier) ?? "");
			dictionary.Add("value1", $"{sizePerLevel * 100f}%");
			dictionary.Add("damage", EnumUtility.EnumToReadable(EStat.DamageMultiplier) ?? "");
			return localizedString.GetLocalizedString(dictionary);
		}

		public PassiveAbilityEnduring()
		{
			sizePerLevel = 0.0075f;
			maxSize = 4f;
			damageMultiplierPerFrozenEnemy = 0.015f;
			maxDamageFromFrozenEnemies = 3f;
		}
	}
}
