using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using Inventory__Items__Pickups.Xp_and_Levels;
using UnityEngine;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{
	public class PassiveAbilityZooma : PassiveAbility
	{
		private float chargePerMeter;

		private float checkInterval;

		private float nextCheckTime;

		private Vector3 lastPos;

		private float accumulatedCharge;

		private float attractionAddPerLevel;

		private DamageContainer reuseDc;

		private string damageSource;

		public override void Init()
		{
			Enemy.A_Damage += OnEnemyDamage;
			PlayerXp.A_LevelUp += OnLevelup;
		}

		public override void Cleanup()
		{
			Enemy.A_Damage -= OnEnemyDamage;
			PlayerXp.A_LevelUp -= OnLevelup;
		}

		private void OnLevelup(int level)
		{
			StatModifier statModifier = new StatModifier
			{
				modification = (float)level * attractionAddPerLevel,
				stat = EStat.PickupRange,
				modifyType = EStatModifyType.Addition
			};
			SetStat(statModifier);
		}

		private void OnEnemyDamage(Enemy enemy, DamageContainer dc)
		{
			if (accumulatedCharge < 1f)
			{
				return;
			}
			accumulatedCharge = 0f;
			int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, enemy.transform.position, 6f, out var buffer);
			for (int i = 0; i < enemiesInRadiusSafe; i++)
			{
				if (EnemyManager.Instance.GetEnemy(buffer[i], out var enemy2))
				{
					Vector3 normalized = (enemy.transform.position - MyPlayer.Instance.transform.position).normalized;
					reuseDc = WeaponUtility.GetDamageContainer(reuseDc, GetDamage(), 0.5f, damageSource, normalized, enemy);
					reuseDc.element = EElement.Lightning;
					enemy2.DamageFromPlayerOther(reuseDc);
				}
			}
			EffectManager.Instance.ZapEffect(enemy.GetCenterPosition());
		}

		private float GetDamage()
		{
			return MyPlayer.Instance.GetBaseDamage() * 3f;
		}

		public override void Tick()
		{
			if (!(MyTime.time < nextCheckTime) && !(accumulatedCharge >= 1f))
			{
				nextCheckTime = MyTime.time + checkInterval;
				float num = Vector3.Distance(MyPlayer.Instance.transform.position, lastPos);
				accumulatedCharge = Mathf.Min(1f, accumulatedCharge + num * chargePerMeter);
				lastPos = MyPlayer.Instance.transform.position;
			}
		}

		public float GetProgress()
		{
			return accumulatedCharge;
		}

		public override EPassive GetPassiveType()
		{
			return EPassive.Zap;
		}

		public override string GetDescription(LocalizedString localizedString)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("stat1", EnumUtility.EnumToReadable(EStat.PickupRange) ?? "");
			dictionary.Add("value1", $"{attractionAddPerLevel * 100f}%");
			return localizedString.GetLocalizedString(dictionary);
		}

		public PassiveAbilityZooma()
		{
			chargePerMeter = 0.006f;
			checkInterval = 0.5f;
			attractionAddPerLevel = 0.02f;
			reuseDc = new DamageContainer(1f, "Zap");
			damageSource = "Zap";
		}
	}
}
