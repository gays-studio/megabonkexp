using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI.Localization;
using Inventory__Items__Pickups.Xp_and_Levels;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{
	public class PassiveAbilityShadowstep : PassiveAbility
	{
		private float evadePerLevel;

		public const string damageSource = "Shadowstep";

		private DamageContainer reuseDc;

		public override void Init()
		{
			PlayerXp.A_LevelUp += OnLevelup;
			PlayerHealth.A_Evaded += OnEvade;
		}

		public override void Cleanup()
		{
			PlayerXp.A_LevelUp -= OnLevelup;
			PlayerHealth.A_Evaded -= OnEvade;
		}

		public override void Tick()
		{
		}

		private void OnLevelup(int level)
		{
			StatModifier statModifier = new StatModifier
			{
				modification = (float)level * evadePerLevel,
				stat = EStat.Evasion,
				modifyType = EStatModifyType.Flat
			};
			SetStat(statModifier);
		}

		private void OnEvade(Enemy enemy)
		{
			if (!(enemy == null))
			{
				reuseDc.Reuse(0.1f, "Shadowstep");
				reuseDc.enemy = enemy;
				DamageUtility.ApplyExecute(reuseDc);
				enemy.DamageFromPlayerOther(reuseDc);
			}
		}

		public override EPassive GetPassiveType()
		{
			return EPassive.Shadowstep;
		}

		public override string GetDescription(LocalizedString localizedString)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("stat1", EnumUtility.EnumToReadable(EStat.Evasion) ?? "");
			dictionary.Add("value1", $"{evadePerLevel * 100f}%");
			dictionary.Add("Execute", LocalizationUtility.GetLocalizedString("DamageSources", EDamageEffect.Execute.ToString()) ?? "");
			return localizedString.GetLocalizedString(dictionary);
		}

		public PassiveAbilityShadowstep()
		{
			evadePerLevel = 0.005f;
			reuseDc = new DamageContainer(0.1f, "Shadowstep");
		}
	}
}
