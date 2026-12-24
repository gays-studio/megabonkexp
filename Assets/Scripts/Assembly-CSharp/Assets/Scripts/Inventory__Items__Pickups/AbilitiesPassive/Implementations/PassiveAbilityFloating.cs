using System.Collections.Generic;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{
	public class PassiveAbilityFloating : PassiveAbility
	{
		private float floatingDamagePerLevel;

		private float lastSetDamage;

		private float updateDamageAtTime;

		private float updateDamageCooldown;

		public override void Init()
		{
		}

		public override void Cleanup()
		{
		}

		public override void Tick()
		{
			if (MyPlayer.Instance == null)
			{
				return;
			}
			if (MyPlayer.Instance.playerInput.IsHoldingJump() && MyPlayer.Instance.playerMovement.CanFloat())
			{
				Vector3 velocity = MyPlayer.Instance.playerMovement.GetRb().velocity;
				MyPlayer.Instance.playerMovement.GetRb().velocity = new Vector3(velocity.x, -2f, velocity.z);
			}
			float num = 0f;
			if (!MyPlayer.Instance.playerMovement.IsTouchingGround())
			{
				num = (float)MyPlayer.Instance.inventory.GetCharacterLevel() * floatingDamagePerLevel;
			}
			if (!(MyTime.time < updateDamageAtTime))
			{
				updateDamageAtTime = MyTime.time + updateDamageCooldown;
				if (Mathf.Abs(num - lastSetDamage) > 0.005f)
				{
					StatModifier statModifier = new StatModifier
					{
						modification = num,
						stat = EStat.DamageMultiplier,
						modifyType = EStatModifyType.Flat
					};
					SetStat(statModifier);
					lastSetDamage = num;
				}
			}
		}

		public override EPassive GetPassiveType()
		{
			return EPassive.Float;
		}

		public override string GetDescription(LocalizedString localizedString)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("stat1", EnumUtility.EnumToReadable(EStat.DamageMultiplier) ?? "");
			dictionary.Add("value1", $"{floatingDamagePerLevel * 100f}%");
			return localizedString.GetLocalizedString(dictionary);
		}

		public PassiveAbilityFloating()
		{
			floatingDamagePerLevel = 0.01f;
			updateDamageCooldown = 0.5f;
		}
	}
}
