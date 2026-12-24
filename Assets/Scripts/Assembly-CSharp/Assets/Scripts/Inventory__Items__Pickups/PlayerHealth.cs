using System;
using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Utility;
using Inventory__Items__Pickups.Xp_and_Levels;
using UnityEngine;
using Utility;

namespace Assets.Scripts.Inventory__Items__Pickups
{
	public class PlayerHealth
	{
		public static int maxMaxHp;

		public int hp;

		public int maxHp;

		public float overheal;

		public float maxOverheal;

		public float shield;

		public float maxShield;

		public static Action<PlayerHealth, DamageContainer, bool> A_TakeDamage;

		public static Action<PlayerHealth, float, bool> A_Heal;

		public static Action<PlayerHealth> A_MaxValuesChanged;

		public static Action<PlayerHealth> A_OverhealUpdate;

		public static Action A_CooldownOver;

		public static Action A_Died;

		public static Action<Enemy> A_Evaded;

		public static Action<DamageContainer, bool> A_CheckStopDamage;

		private float baseHp;

		private float baseShield;

		private string lvlHpMovingStatName;

		private float minFallDamageSpeed;

		private float maxFallDamageSpeed;

		public float fallDamageTakenAtTime;

		public const string fallDamageSource = "fallDamage";

		private const string externalDamageSource = "Enemy";

		public static Action A_StoppedDamage;

		public static Action A_DamagePlayerCalled;

		public static HashSet<string> selfDamageSources;

		public static string thornsDamageSource;

		private float shieldRechargeAtTime;

		private float shieldRegenCooldownTime;

		public const float damageCooldownTime = 0.15f;

		public static Action<Enemy, int> A_LifestealProc;

		private int lifestealHeal;

		public static Action<int> A_LifestealHealing;

		private float leftOverHeal;

		public const string healthRegenDamageSource = "HealthRegen";

		private float nextCheckDeadTime;

		private float checkDeadInterval;

		private float overhealRemovalFractionPerSecond;

		private float shieldHealingPerTick;

		private float shieldHealingValue;

		private float healingValue;

		private float healingTime;

		private float healInterval;

		private float healPerInterval;

		private float healingPerMinute;

		private int maxIntervalsPerMinute;

		private float damageCooldown;

		public PlayerHealth(PlayerStatsNew playerStats)
		{
			baseHp = 100f;
			baseShield = 25f;
			lvlHpMovingStatName = "LevelHp";
			minFallDamageSpeed = 30f;
			maxFallDamageSpeed = 140f;
			shieldRegenCooldownTime = 6f;
			checkDeadInterval = 1f;
			overhealRemovalFractionPerSecond = 0.03f;
			shieldHealingPerTick = 10f;
			healingPerMinute = 10f;
			maxIntervalsPerMinute = Mathf.RoundToInt(1f / Time.fixedDeltaTime) * 60;
			maxHp = (int)playerStats.GetStat(EStat.MaxHealth);
			maxShield = (int)playerStats.GetStat(EStat.Shield);
			hp = maxHp;
			shield = 0f;
			shieldRechargeAtTime = MyTime.time + shieldRegenCooldownTime;
			UpdateRegenValues(playerStats.GetStat(EStat.HealthRegen));
			PlayerStatsNew.A_StatUpdate += OnStatUpdate;
			PlayerMovement.A_Landed += OnPlayerLanded;
			Pickup.A_PickupTriggered += OnPickup;
			Enemy.A_Damage += OnEnemyDamaged;
			PlayerXp.A_LevelUp += OnLevelUp;
		}

		public void OnDestroy()
		{
			PlayerStatsNew.A_StatUpdate -= OnStatUpdate;
			PlayerMovement.A_Landed -= OnPlayerLanded;
			Pickup.A_PickupTriggered -= OnPickup;
			Enemy.A_Damage -= OnEnemyDamaged;
			PlayerXp.A_LevelUp -= OnLevelUp;
		}

		private void OnPickup(Pickup pickup)
		{
			if (pickup.ePickup == EPickup.Health)
			{
				Heal((int)((float)maxHp * 0.33f * PlayerStats.GetStat(EStat.PowerupBoostMultiplier)), false);
			}
		}

		private void OnStatUpdate(EStat stat)
		{
			if (!((UnityEngine.Object)GameManager.Instance == null))
			{
				if (stat == EStat.MaxHealth || stat == EStat.Shield || stat == EStat.Overheal)
				{
					UpdateMaxValues();
				}
				else if (stat == EStat.HealthRegen)
				{
					UpdateRegenValues();
				}
			}
		}

		private void OnLevelUp(int lvl)
		{
			MyPlayer.Instance.inventory.statInventory.ChangeMovingStat(lvlHpMovingStatName, new StatModifier
			{
				stat = EStat.MaxHealth,
				modifyType = EStatModifyType.Flat,
				modification = lvl
			});
			UpdateMaxValues();
		}

		private void UpdateRegenValues(float forceValue = 0f)
		{
			if (forceValue == 0f)
			{
				forceValue = PlayerStats.GetStat(EStat.HealthRegen);
			}
			healingPerMinute = forceValue;
			shieldHealingPerTick = Mathf.Max(2.5f * healingPerMinute, 25f);
			UpdateHealthRegen();
		}

		private void OnPlayerLanded(float speed)
		{
			if (MyPlayer.Instance.character == ECharacter.Calcium || MyPlayer.Instance.character == ECharacter.TonyMcZoom || MyPlayer.Instance.playerMovement.IsCrouching())
			{
				if (MyPlayer.Instance.playerMovement.onRamp)
				{
					return;
				}
			}
			else if (MyPlayer.Instance.character == ECharacter.Spaceman)
			{
				return;
			}
			float num = minFallDamageSpeed + PlayerStats.GetStat(EStat.JumpHeight);
			float num2 = maxFallDamageSpeed + PlayerStats.GetStat(EStat.JumpHeight);
			if (!(speed < num))
			{
				int num3 = (int)((speed - num) / num2 * 80f) + 10;
				int num4 = num3 - (int)((float)num3 * PlayerStats.GetStat(EStat.FallDamageReduction));
				if (hp - num4 <= 1)
				{
					num4 = hp - 1;
				}
				if (num4 > 0)
				{
					DamagePlayerExternal(num4, 0f, Vector3.up, false, "fallDamage");
				}
				EffectManager.Instance.PlayerLandHard();
				fallDamageTakenAtTime = MyTime.time;
			}
		}

		private void UpdateMaxValues()
		{
			if (!((UnityEngine.Object)GameManager.Instance == null))
			{
				int num = maxHp;
				maxHp = (int)PlayerStats.GetStat(EStat.MaxHealth);
				maxShield = (int)PlayerStats.GetStat(EStat.Shield);
				if (maxHp > maxMaxHp)
				{
					maxHp = maxMaxHp;
				}
				if (maxShield > (float)maxMaxHp)
				{
					maxShield = maxMaxHp;
				}
				if (hp > maxHp)
				{
					hp = maxHp;
				}
				if (shield > maxShield)
				{
					shield = maxShield;
				}
				int num2 = maxHp - num;
				Heal(num2);
				maxOverheal = (int)((float)maxHp * PlayerStats.GetStat(EStat.Overheal));
				A_MaxValuesChanged?.Invoke(this);
			}
		}

		public void DamagePlayer(Enemy enemy, Vector3 direction, DcFlags flags = DcFlags.None)
		{
			if (CanTakeDamage())
			{
				DamageContainer playerDamage = DamageUtility.GetPlayerDamage(enemy, direction, flags);
				Damage(playerDamage, false);
			}
		}

		public void DamagePlayerExternal(float damage, float knockback, Vector3 direction, bool ignoreShield = false, string damageSource = "Enemy", DcFlags flags = DcFlags.None, EDamageEffect damageEffect = EDamageEffect.None, Enemy enemy = null)
		{
			if (CanTakeDamage() && !MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.Invulnerability))
			{
				DamageContainer playerDamage = DamageUtility.GetPlayerDamage(damage, knockback, direction, null, damageSource, flags);
				playerDamage.enemy = enemy;
				playerDamage.damageEffect = EDamageEffect.None;
				if (damageSource == "Poison")
				{
					playerDamage.damageEffect = EDamageEffect.Poison;
				}
				Damage(playerDamage, ignoreShield);
			}
		}

		private void Damage(DamageContainer dc, bool ignoreShield)
		{
			A_DamagePlayerCalled?.Invoke();
			if (!CanTakeDamage() || CheckStopDamage(dc, ignoreShield))
			{
				A_StoppedDamage?.Invoke();
				return;
			}
			Retaliate(dc);
			if (dc.damage <= 0f)
			{
				return;
			}
			bool arg = false;
			if (shield > 0f && !ignoreShield)
			{
				shield = (int)Mathf.Max(shield - dc.damage, 0f);
				arg = true;
			}
			else
			{
				float num = dc.damage;
				if (overheal > 0f)
				{
					float num2 = overheal;
					overheal = Mathf.Clamp(overheal - num, 0f, maxOverheal);
					num -= num2;
				}
				if (num > 0f)
				{
					hp = (int)Mathf.Max((float)hp - num, 0f);
				}
				if (hp <= 0 && MyPlayer.Instance.inventory.itemInventory.items.ContainsKey(EItem.ZaWarudo))
				{
					MyPlayer.Instance.inventory.statusEffects.AddNewEffect(new StatusEffect(EStatusEffect.TimeFreeze, MyTime.time + ItemZaWarudo.freezeTime, new StatModifier[0]), ItemZaWarudo.freezeTime);
					MyPlayer.Instance.inventory.itemInventory.RemoveItem(EItem.ZaWarudo);
					hp = maxHp;
				}
			}
			if (IsDead())
			{
				PlayerDied();
			}
			CheckDamageCooldown(dc);
			CheckShieldRecharge(dc);
			A_TakeDamage?.Invoke(this, dc, arg);
		}

		private void CheckDamageCooldown(DamageContainer dc)
		{
			if (!(dc.damageSource != "Enemy"))
			{
				damageCooldown = GetDamageCooldown();
			}
		}

		private void CheckShieldRecharge(DamageContainer dc)
		{
			if (!selfDamageSources.Contains(dc.damageSource))
			{
				shieldRechargeAtTime = MyTime.time + shieldRegenCooldownTime;
			}
		}

		public void KillPlayer()
		{
			if (hp > 0)
			{
				hp = 0;
				PlayerDied();
			}
		}

		public bool CheckStopDamage(DamageContainer dc, bool ignoreShield)
		{
			if ((dc.flags & DcFlags.BypassAegis) == 0 && (UnityEngine.Object)MyPlayer.Instance.playerConstantAttacks.aegisAttack != null && MyPlayer.Instance.playerConstantAttacks.aegisAttack.IsActive())
			{
				if ((dc.flags & DcFlags.BossDamage) != 0)
				{
					UseAegis(dc, MyColorUtility.weakAegisColor, "Weak Block");
					if ((dc.flags & DcFlags.FinalBossDamage) != 0)
					{
						dc.damage *= 0.75f;
					}
					else
					{
						dc.damage *= 0.33f;
					}
				}
				else
				{
					UseAegis(dc, MyColorUtility.aegisColor);
					if (MyPlayer.Instance.character == ECharacter.Athena)
					{
						return true;
					}
					dc.damage *= 0.05f;
					if (dc.damage > 0f)
					{
						dc.damage = Mathf.Max(dc.damage, 1f);
					}
					dc.knockback = 0f;
				}
			}
			if ((dc.flags & DcFlags.BypassEvade) == 0 && DamageUtility.CheckEvade(dc.enemy))
			{
				Evade(dc);
				return true;
			}
			if (MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.TimeFreeze))
			{
				return true;
			}
			A_CheckStopDamage?.Invoke(dc, ignoreShield);
			return dc.damage <= 0f;
		}

		private void UseAegis(DamageContainer dc, Color color, string text = "Block")
		{
			EffectManager.Instance.PopupText(text, color, MyPlayer.Instance.transform.position, 22);
			Vector3 enemyFeetPosition = MyPlayer.Instance.transform.position - dc.direction;
			if ((UnityEngine.Object)dc.enemy != null)
			{
				enemyFeetPosition = dc.enemy.GetFeetPosition();
			}
			MyPlayer.Instance.playerConstantAttacks.aegisAttack.UseShield(enemyFeetPosition);
			ControllerShaker.Shake(0, 0.3f, 0.1f);
			MyStats.AddValue(EMyStat.aegisBlocks, 1f);
		}

		public bool WillDamageKill(DamageContainer dc, bool ignoreShield)
		{
			if (!ignoreShield && shield > 0f)
			{
				return false;
			}
			return (float)hp + overheal - dc.damage <= 0f;
		}

		public bool WillDamageKill(float damage, bool ignoreShield)
		{
			if (!ignoreShield && shield > 0f)
			{
				return false;
			}
			return (float)hp + overheal - damage <= 0f;
		}

		private void Evade(DamageContainer dc)
		{
			bool flag = MyPlayer.Instance.inventory.itemInventory.items.ContainsKey(EItem.PhantomShroud);
			Color color = (flag ? MyColorUtility.evadePhantomColor : MyColorUtility.evadeColor);
			EffectManager.Instance.PopupText("EVADE", color, MyPlayer.Instance.transform.position, 22);
			Retaliate(dc);
			MyPlayer.Instance.playerSfxs.Evade(flag);
			A_Evaded?.Invoke(dc.enemy);
		}

		public void Retaliate(DamageContainer dc)
		{
			if (!((UnityEngine.Object)dc.enemy == null))
			{
				int num = (int)PlayerStats.GetStat(EStat.Thorns);
				if (num > 0)
				{
					DamageContainer damageContainer = WeaponUtility.GetDamageContainer(null, num, 1f, thornsDamageSource, -dc.direction, dc.enemy);
					dc.enemy.DamageFromPlayerOther(damageContainer);
					EffectManager.Instance.EnemyHitEffect(dc.enemy.GetCenterPosition(), Vector3.zero, true, thornsDamageSource, null, true);
				}
			}
		}

		private float GetDamageCooldown()
		{
			return 0.15f * PlayerStats.GetStat(EStat.DamageCooldownMultiplier);
		}

		private void OnEnemyDamaged(Enemy enemy, DamageContainer dc)
		{
			if (CanLifesteal() && dc.damageEffect != EDamageEffect.Bloodmark)
			{
				TryLifestealHit(enemy, dc);
			}
		}

		private void TryLifestealHit(Enemy enemy, DamageContainer dc)
		{
			float stat = PlayerStats.GetStat(EStat.Lifesteal);
			if (!(stat <= 0f))
			{
				int num = Mathf.FloorToInt(stat);
				float num2 = stat - (float)num;
				if (MyRandom.random.NextDouble() < (double)num2)
				{
					num++;
				}
				lifestealHeal += num;
				A_LifestealProc?.Invoke(enemy, num);
			}
		}

		private void ApplyLifesteal()
		{
			int num = Heal(lifestealHeal);
			lifestealHeal = 0;
			if (num > 0)
			{
				A_LifestealHealing?.Invoke(num);
			}
		}

		public int Heal(float amount, bool allowOverheal = true)
		{
			if (MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.Bleed))
			{
				return 0;
			}
			amount *= PlayerStats.GetStat(EStat.HealingMultiplier);
			amount += leftOverHeal;
			leftOverHeal = 0f;
			int num = Mathf.FloorToInt(amount);
			leftOverHeal += amount - (float)num;
			if (hp >= maxHp && allowOverheal && overheal < maxOverheal)
			{
				int num2 = Mathf.FloorToInt(Mathf.Min(maxOverheal - overheal, num));
				if (num2 > 0)
				{
					overheal = Mathf.Clamp(overheal + (float)num, 0f, maxOverheal);
					A_Heal?.Invoke(this, num2, false);
					return num2;
				}
				return 0;
			}
			if (num <= 0)
			{
				return 0;
			}
			if (!CanHeal())
			{
				return 0;
			}
			int num3 = hp;
			hp = (int)Mathf.Clamp((float)hp + (float)num, 0f, maxHp);
			int result = hp - num3;
			A_Heal?.Invoke(this, num, false);
			return result;
		}

		public void Tick()
		{
			if (damageCooldown > 0f)
			{
				damageCooldown -= MyTime.fixedDeltaTime;
				if (damageCooldown <= 0f)
				{
					A_CooldownOver?.Invoke();
				}
			}
			ApplyLifesteal();
			healingTime += MyTime.fixedDeltaTime;
			if (healingTime >= healInterval)
			{
				healingTime -= healInterval;
				healingValue += healPerInterval;
				if (healingValue >= 1f)
				{
					int num = Mathf.FloorToInt(healingValue);
					healingValue -= num;
					Heal(num, false);
				}
				else if (healingValue <= -1f)
				{
					int num2 = Mathf.FloorToInt(healingValue);
					healingValue -= num2;
					if (hp + num2 <= 0)
					{
						num2 = 1 - hp;
					}
					int num3 = Mathf.Abs(num2);
					if (num3 > 0 && hp - num3 > 0)
					{
						DamagePlayerExternal(num3, 0f, Vector3.zero, true, "HealthRegen", DcFlags.BypassAll);
					}
				}
			}
			if (MyTime.time >= shieldRechargeAtTime && shield < maxShield)
			{
				shield = Mathf.Clamp(shield + shieldHealingPerTick * MyTime.fixedDeltaTime, 0f, maxShield);
				A_Heal?.Invoke(this, shieldHealingPerTick, true);
			}
			if (overheal > 0f)
			{
				overheal = Mathf.Clamp(overheal - overhealRemovalFractionPerSecond * maxOverheal * MyTime.fixedDeltaTime, 0f, maxOverheal);
				A_OverhealUpdate?.Invoke(this);
			}
			CheckDead();
		}

		private void CheckDead()
		{
			if (!(MyTime.time < nextCheckDeadTime))
			{
				nextCheckDeadTime = MyTime.time + checkDeadInterval;
				if (IsDead() && !GameManager.Instance.isGameOver)
				{
					PlayerDied();
				}
			}
		}

		private void UpdateHealthRegen()
		{
			float num = Mathf.Abs(healingPerMinute);
			int num2 = (int)Mathf.Min(num, maxIntervalsPerMinute);
			healInterval = Mathf.Abs(60f / (float)num2);
			healPerInterval = num / (float)num2 * Mathf.Sign(healingPerMinute);
			healingTime = 0f;
		}

		public void PlayerDied()
		{
			hp = 0;
			shield = 0f;
			overheal = 0f;
			A_Died?.Invoke();
		}

		public bool IsDead()
		{
			return hp <= 0;
		}

		public bool CanTakeDamage()
		{
			if (IsDead())
			{
				return false;
			}
			if (DamageCooldown())
			{
				return false;
			}
			return !MyPlayer.Instance.isTeleporting;
		}

		public int GetCombinedHp()
		{
			return (int)((float)hp + overheal);
		}

		public int GetCombinedMaxHp()
		{
			return (int)((float)maxHp + overheal);
		}

		public float GetHpRatio()
		{
			return (float)hp / (float)maxHp;
		}

		public bool DamageCooldown()
		{
			return damageCooldown > 0.1f;
		}

		public bool CanHeal()
		{
			if (hp < maxHp)
			{
				return hp > 0;
			}
			return false;
		}

		public bool CanLifesteal()
		{
			if (hp >= maxHp)
			{
				return overheal < maxOverheal;
			}
			return true;
		}

		static PlayerHealth()
		{
			maxMaxHp = 50000;
			selfDamageSources = new HashSet<string>
			{
				ItemKevin.damageSource,
				"HealthRegen"
			};
			thornsDamageSource = "Thorns";
		}
	}
}
