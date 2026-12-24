using System;
using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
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
	public class PassiveAbilityFlex : PassiveAbility
	{
		public static Action<bool> A_FlexReady;

		private static float cooldown;

		private static float minCooldown;

		private static float maxCooldown;

		private float cooldownReductionPerLevel;

		private float radius;

		private static float flexReadyAtTime;

		public float damagePerFlex;

		private int stacks;

		private bool canFlex;

		private DamageContainer reuseDc;

		private string damageSource;

		public override void Init()
		{
			PlayerHealth.A_CheckStopDamage += OnCheckStopDamage;
			PlayerXp.A_LevelUp += OnLevelup;
			cooldown = maxCooldown;
			stacks = 0;
			flexReadyAtTime = MyTime.time + 4f;
		}

		public override void Cleanup()
		{
			PlayerHealth.A_CheckStopDamage -= OnCheckStopDamage;
			PlayerXp.A_LevelUp -= OnLevelup;
			A_FlexReady?.Invoke(false);
		}

		private void OnLevelup(int level)
		{
			cooldown = Mathf.Clamp(maxCooldown - (float)level * cooldownReductionPerLevel, minCooldown, maxCooldown);
		}

		public override void Tick()
		{
			if (GameManager.Instance.isCrypt && (MyTime.cryptTimer <= 0f || MyTime.cryptTimer >= 600f))
			{
				return;
			}
			if (!canFlex && HasFlex())
			{
				canFlex = true;
				A_FlexReady?.Invoke(true);
			}
		}

		private void OnCheckStopDamage(DamageContainer dc, bool shieldDamage)
		{
			if (!HasFlex())
			{
				return;
			}
			if (!dc.damageSource.Equals(ItemKevin.damageSource) && !dc.damageSource.Equals("HealthRegen") && (dc.flags & DcFlags.BypassAll) == DcFlags.BypassAll)
			{
				return;
			}
			if ((dc.flags & DcFlags.BossDamage) != DcFlags.None)
			{
				dc.damage *= 0.25f;
			}
			else
			{
				dc.damage = 0f;
			}
			UseFlex();
		}

		private float GetDamage()
		{
			return MyPlayer.Instance.GetBaseDamage();
		}

		private float GetKnockback()
		{
			return PlayerStats.GetStat(EStat.KnockbackMultiplier) * 2f;
		}

		private void UseFlex()
		{
			flexReadyAtTime = MyTime.time + cooldown;
			stacks++;
			StatModifier statModifier = new StatModifier
			{
				stat = EStat.DamageMultiplier,
				modifyType = EStatModifyType.Flat,
				modification = (float)stacks * damagePerFlex
			};
			SetStat(statModifier);
			int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, MyPlayer.Instance.transform.position, radius, out var buffer);
			for (int i = 0; i < enemiesInRadiusSafe; i++)
			{
				if (EnemyManager.Instance.GetEnemy(buffer[i], out var enemy))
				{
					Vector3 normalized = (enemy.transform.position - MyPlayer.Instance.transform.position).normalized;
					reuseDc = WeaponUtility.GetDamageContainer(reuseDc, GetDamage(), 1f, damageSource, normalized, enemy);
					reuseDc.knockback = GetKnockback();
					enemy.DamageFromPlayerOther(reuseDc);
					enemy.AddDebuff(EDebuff.Stun, reuseDc, 3f);
				}
			}
			EffectManager.Instance.PopupText("FLEX", MyColorUtility.aegisColor, MyPlayer.Instance.transform.position, 22);
			MyPlayer.Instance.playerSfxs.Flex();
			canFlex = false;
			A_FlexReady?.Invoke(false);
		}

		private bool HasFlex()
		{
			return MyTime.time > flexReadyAtTime;
		}

		public override EPassive GetPassiveType()
		{
			return EPassive.Flex;
		}

		public override string GetDescription(LocalizedString localizedString)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("value1", $"{cooldownReductionPerLevel}");
			dictionary.Add("statDamage", EnumUtility.EnumToReadable(EStat.DamageMultiplier) ?? "");
			dictionary.Add("valueDamage", $"{damagePerFlex * 100f}%");
			return localizedString.GetLocalizedString(dictionary);
		}

		public PassiveAbilityFlex()
		{
			cooldownReductionPerLevel = 0.2f;
			radius = 10f;
			damagePerFlex = 0.025f;
			reuseDc = new DamageContainer(1f, "Flex");
			damageSource = "Flex";
		}

		static PassiveAbilityFlex()
		{
			cooldown = 12f;
			minCooldown = 4f;
			maxCooldown = 12f;
		}
	}
}
