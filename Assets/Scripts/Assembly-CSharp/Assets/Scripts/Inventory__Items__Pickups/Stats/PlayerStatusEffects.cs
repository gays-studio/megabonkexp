using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{
	public class PlayerStatusEffects
	{
		public Dictionary<EStatusEffect, StatusEffect> statusEffects = new Dictionary<EStatusEffect, StatusEffect>();

		public static Action<EStat> A_StatusModifiedStat;

		public static Action<EStatusEffect, bool> A_StatusEffectAdded;

		public static Action<EStatusEffect> A_StatusEffectRemoved;

		public const string poisonEffectName = "Poison";

		public const string bleedEffectName = "Bleed";

		private float nextBleedTime;

		private float bleedInterval = 0.5f;

		private float nextPoisonTime;

		private float poisonInterval = 1f;

		public PlayerStatusEffects()
		{
			Pickup.A_PickupTriggered += OnPickupTriggered;
			LevelupScreen.A_LevelUpClose += OnLevelupScreenDone;
		}

		public void OnDestroy()
		{
			Pickup.A_PickupTriggered -= OnPickupTriggered;
			LevelupScreen.A_LevelUpClose -= OnLevelupScreenDone;
		}

		public void Tick()
		{
			if (statusEffects.Count <= 0)
			{
				return;
			}
			List<StatusEffect> list = new List<StatusEffect>();
			foreach (KeyValuePair<EStatusEffect, StatusEffect> statusEffect in statusEffects)
			{
				StatusEffect value = statusEffect.Value;
				if (MyTime.time >= value.expirationTime)
				{
					list.Add(value);
				}
			}
			foreach (StatusEffect item in list)
			{
				RemoveStatusEffect(item.eStatusEffect);
			}
			TickEffects();
		}

		public void AddNewEffect(StatusEffect statusEffect, float statusLengthTime)
		{
			bool arg = false;
			if (statusEffects.ContainsKey(statusEffect.eStatusEffect))
			{
				statusEffects[statusEffect.eStatusEffect].expirationTime = MyTime.time + statusLengthTime;
			}
			else
			{
				statusEffects.Add(statusEffect.eStatusEffect, statusEffect);
				arg = true;
			}
			StatModifier[] modifiers = statusEffect.modifiers;
			foreach (StatModifier statModifier in modifiers)
			{
				A_StatusModifiedStat?.Invoke(statModifier.stat);
			}
			A_StatusEffectAdded?.Invoke(statusEffect.eStatusEffect, arg);
		}

		private void RemoveStatusEffect(EStatusEffect eStatusEffect)
		{
			StatusEffect statusEffect = null;
			if (statusEffects.ContainsKey(eStatusEffect))
			{
				statusEffect = statusEffects[eStatusEffect];
			}
			statusEffects.Remove(eStatusEffect);
			if (statusEffect != null)
			{
				StatModifier[] modifiers = statusEffect.modifiers;
				foreach (StatModifier statModifier in modifiers)
				{
					A_StatusModifiedStat?.Invoke(statModifier.stat);
				}
			}
			A_StatusEffectRemoved?.Invoke(eStatusEffect);
		}

		public void RemoveAllStatusEffects()
		{
			foreach (EStatusEffect item in statusEffects.Keys.ToList())
			{
				RemoveStatusEffect(item);
			}
		}

		public bool HasStatusEffect(EStatusEffect effect)
		{
			return statusEffects.ContainsKey(effect);
		}

		public void TestPickup(EPickup ePickup)
		{
			OnPickupTriggered(ePickup);
		}

		private void OnPickupTriggered(Pickup pickup)
		{
			OnPickupTriggered(pickup.ePickup);
		}

		public void SlowPlayer(float time)
		{
			StatModifier[] modifiers = new StatModifier[1]
			{
				new StatModifier
				{
					stat = EStat.MoveSpeedMultiplier,
					modifyType = EStatModifyType.Multiplication,
					modification = 0.5f
				}
			};
			StatusEffect statusEffect = new StatusEffect(EStatusEffect.Slow, MyTime.time + time, modifiers);
			AddNewEffect(statusEffect, time);
		}

		public void FreezePlayer(float time)
		{
			StatModifier[] modifiers = new StatModifier[1]
			{
				new StatModifier
				{
					stat = EStat.MoveSpeedMultiplier,
					modifyType = EStatModifyType.Multiplication,
					modification = 0.075f
				}
			};
			StatusEffect statusEffect = new StatusEffect(EStatusEffect.Freeze, MyTime.time + time, modifiers);
			AddNewEffect(statusEffect, time);
		}

		public void BleedPlayer(float duration)
		{
			StatusEffect statusEffect = new StatusEffect(EStatusEffect.Bleed, MyTime.time + duration, new StatModifier[0]);
			AddNewEffect(statusEffect, duration);
		}

		public void PoisonPlayer(float duration)
		{
			if (MyPlayer.Instance != null && MyPlayer.Instance.playerConstantAttacks != null && MyPlayer.Instance.playerConstantAttacks.aegisAttack != null && MyPlayer.Instance.playerConstantAttacks.aegisAttack.IsActive() && MyPlayer.Instance.character == ECharacter.Athena)
			{
				return;
			}
			StatusEffect statusEffect = new StatusEffect(EStatusEffect.Poison, MyTime.time + duration, new StatModifier[0]);
			AddNewEffect(statusEffect, duration);
		}

		public void BossPoisonPlayer(float duration)
		{
			StatusEffect statusEffect = new StatusEffect(EStatusEffect.BossPoison, MyTime.time + duration, new StatModifier[0]);
			AddNewEffect(statusEffect, duration);
		}

		private void OnPickupTriggered(EPickup ePickup)
		{
			switch (ePickup)
			{
				case EPickup.Time:
				{
					float num4 = 12f;
					StatusEffect statusEffect4 = new StatusEffect(EStatusEffect.TimeFreeze, MyTime.time + num4 * PlayerStats.GetStat(EStat.PowerupBoostMultiplier), new StatModifier[0]);
					AddNewEffect(statusEffect4, num4 * PlayerStats.GetStat(EStat.PowerupBoostMultiplier));
					break;
				}
				case EPickup.Shield:
				{
					float num5 = 15f;
					StatModifier[] modifiers3 = new StatModifier[1]
					{
						new StatModifier
						{
							stat = EStat.DamageReductionMultiplier,
							modifyType = EStatModifyType.Flat,
							modification = 1f
						}
					};
					StatusEffect statusEffect5 = new StatusEffect(EStatusEffect.Shield, MyTime.time + num5 * PlayerStats.GetStat(EStat.PowerupBoostMultiplier), modifiers3);
					AddNewEffect(statusEffect5, num5 * PlayerStats.GetStat(EStat.PowerupBoostMultiplier));
					break;
				}
				case EPickup.Rage:
				{
					float num3 = 15f;
					StatModifier[] modifiers2 = new StatModifier[2]
					{
						new StatModifier
						{
							stat = EStat.DamageMultiplier,
							modification = 1.5f * PlayerStats.GetStat(EStat.PowerupBoostMultiplier),
							modifyType = EStatModifyType.Multiplication
						},
						new StatModifier
						{
							stat = EStat.AttackSpeed,
							modification = 2f * PlayerStats.GetStat(EStat.PowerupBoostMultiplier),
							modifyType = EStatModifyType.Multiplication
						}
					};
					StatusEffect statusEffect3 = new StatusEffect(EStatusEffect.Rage, MyTime.time + num3 * PlayerStats.GetStat(EStat.PowerupBoostMultiplier), modifiers2);
					AddNewEffect(statusEffect3, num3 * PlayerStats.GetStat(EStat.PowerupBoostMultiplier));
					break;
				}
				case EPickup.Haste:
				{
					float num2 = 20f;
					StatModifier[] modifiers = new StatModifier[1]
					{
						new StatModifier
						{
							stat = EStat.MoveSpeedMultiplier,
							modification = 1.75f * PlayerStats.GetStat(EStat.PowerupBoostMultiplier),
							modifyType = EStatModifyType.Multiplication
						}
					};
					StatusEffect statusEffect2 = new StatusEffect(EStatusEffect.Haste, MyTime.time + num2 * PlayerStats.GetStat(EStat.PowerupBoostMultiplier), modifiers);
					AddNewEffect(statusEffect2, num2 * PlayerStats.GetStat(EStat.PowerupBoostMultiplier));
					break;
				}
				case EPickup.Stonks:
				{
					float num = 15f;
					StatusEffect statusEffect = new StatusEffect(EStatusEffect.Stonks, MyTime.time + num * PlayerStats.GetStat(EStat.PowerupBoostMultiplier), new StatModifier[0]);
					AddNewEffect(statusEffect, num * PlayerStats.GetStat(EStat.PowerupBoostMultiplier));
					break;
				}
			}
		}

		private void OnLevelupScreenDone()
		{
			float num = 0.25f;
			StatModifier[] modifiers = new StatModifier[1]
			{
				new StatModifier
				{
					stat = EStat.DamageReductionMultiplier,
					modifyType = EStatModifyType.Flat,
					modification = 1f
				}
			};
			StatusEffect statusEffect = new StatusEffect(EStatusEffect.Invulnerability, MyTime.time + num, modifiers);
			AddNewEffect(statusEffect, num);
		}

		private void TickEffects()
		{
			if (HasStatusEffect(EStatusEffect.Bleed) && MyTime.time > nextBleedTime)
			{
				nextBleedTime = MyTime.time + bleedInterval;
				float num = 5f;
				if (!MyPlayer.Instance.inventory.playerHealth.WillDamageKill(num, ignoreShield: true))
				{
					MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(num, 0f, Vector3.zero, ignoreShield: true, bleedEffectName, DcFlags.BypassAll, EDamageEffect.None, null);
				}
			}
			if (MyTime.time < nextPoisonTime)
			{
				return;
			}
			if (HasStatusEffect(EStatusEffect.Poison))
			{
				nextPoisonTime = MyTime.time + poisonInterval;
				float num2 = Mathf.RoundToInt(Mathf.Max((float)MyPlayer.Instance.inventory.playerHealth.maxHp * 0.01f, 1f));
				if (!MyPlayer.Instance.inventory.playerHealth.WillDamageKill(num2, ignoreShield: true))
				{
					MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(num2, 0f, Vector3.zero, ignoreShield: true, poisonEffectName, DcFlags.BypassAll | DcFlags.IgnoreArmor, EDamageEffect.Poison, null);
				}
			}
			if (HasStatusEffect(EStatusEffect.BossPoison))
			{
				nextPoisonTime = MyTime.time + poisonInterval;
				float num3 = Mathf.RoundToInt(Mathf.Max((float)MyPlayer.Instance.inventory.playerHealth.maxHp * 0.03f, 1f));
				if (!MyPlayer.Instance.inventory.playerHealth.WillDamageKill(num3, ignoreShield: true))
				{
					MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(num3, 0f, Vector3.zero, ignoreShield: true, poisonEffectName, DcFlags.BypassAll | DcFlags.IgnoreArmor, EDamageEffect.Poison, null);
				}
			}
		}
	}
}
