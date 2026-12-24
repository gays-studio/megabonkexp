using System;
using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemSpeedBoi : ItemBase
	{
		private float damageMultiplierDuringFreeze;

		private float duration;

		private float durationPerAmount;

		private float normalCooldown;

		private float slowdownReadyAtTime;

		public static Action A_Slowdown;

		private float slowdownHpRatio;

		public ItemSpeedBoi(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
			damageMultiplierDuringFreeze = 2f;
			durationPerAmount = 2f;
			normalCooldown = 10f;
			slowdownHpRatio = 0.5f;
		}

		public override void Init()
		{
			PlayerHealth.A_TakeDamage += OnTakeDamage;
			MyTime.A_TimeScaleChange += RefreshTimeScale;
			GameManager.A_StageStarted += ResetStats;
		}

		public override void Cleanup()
		{
			PlayerHealth.A_TakeDamage -= OnTakeDamage;
			MyTime.A_TimeScaleChange -= RefreshTimeScale;
			GameManager.A_StageStarted -= ResetStats;
		}

		private void RefreshTimeScale()
		{
			if (Mathf.Abs(MyTime.timeScale - 1f) < 0.01f)
			{
				ResetStats();
			}
		}

		protected override void OnInitOrAmountChanged()
		{
			duration = Mathf.Clamp((float)amount * durationPerAmount + 8f, 1f, 15f);
		}

		private void OnTakeDamage(PlayerHealth ph, DamageContainer dc, bool shieldDamage)
		{
			if ((float)ph.GetCombinedHp() / (float)ph.GetCombinedMaxHp() < slowdownHpRatio)
			{
				Slowdown();
			}
		}

		private void Slowdown()
		{
			if (!(MyTime.time < slowdownReadyAtTime))
			{
				slowdownReadyAtTime = MyTime.time + duration + normalCooldown;
				MyTime.SetTimeScale(0.3f, duration);
				StatModifier statModifier = new StatModifier
				{
					stat = EStat.DamageMultiplier,
					modification = damageMultiplierDuringFreeze,
					modifyType = EStatModifyType.Multiplication
				};
				SetStat(statModifier);
				A_Slowdown?.Invoke();
			}
		}

		private void ResetStats()
		{
			StatModifier statModifier = new StatModifier
			{
				stat = EStat.DamageMultiplier,
				modifyType = EStatModifyType.Multiplication,
				modification = 1f
			};
			SetStat(statModifier);
		}

		public override void Tick()
		{
		}

		public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
		{
		}

		public override bool HasPreAttackProc()
		{
			return false;
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
		}

		public override bool HasOnHitEffectProc()
		{
			return false;
		}

		protected override Dictionary<string, object> GetLocalizationKeys()
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("stat1", EnumUtility.EnumToReadable(EStat.MaxHealth) ?? "");
			dictionary.Add("value1", $"{slowdownHpRatio * 100f}%");
			dictionary.Add("value2", $"{damageMultiplierDuringFreeze}x");
			return dictionary;
		}
	}
}
