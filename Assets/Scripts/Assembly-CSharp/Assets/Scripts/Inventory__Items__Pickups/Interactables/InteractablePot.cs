using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts._Data.MapsAndStages;
using Inventory__Items__Pickups;
using UnityEngine;
using UnityEngine.Localization;
using Utility;

namespace Assets.Scripts.Inventory__Items__Pickups.Interactables
{
	public class InteractablePot : BaseInteractable
	{
		public GameObject goldPrefab;

		public GameObject xpPrefab;

		public GameObject hpPrefab;

		public GameObject silverPrefab;

		public GameObject potBreakFx;

		private bool broken;

		public bool isBig;

		public bool isSilver;

		public LocalizedString localizedString;

		private string potLuckMovingStatName;

		private float luckPerPot;

		public bool isInCrypt;

		public static string debugName;

		public static string debugNameSilver;

		public static string debugNameCrypt;

		public static string debugGraveyardName;

		public override bool Interact()
		{
			if (broken)
			{
				return false;
			}
			broken = true;
			UnityEngine.Object.Destroy(base.gameObject);
			UnityEngine.Object.Instantiate(potBreakFx, base.transform.position + Vector3.up, Quaternion.identity);
			if (isSilver)
			{
				UnityEngine.Object.Instantiate(silverPrefab, base.transform.position + Vector3.up, Quaternion.identity);
				int amount = ((!isBig) ? 1 : 2);
				MoneyUtility.SpawnSilverNoTimerImpact(amount, base.transform.position);
				return true;
			}
			float num = (float)MyRandom.random.NextDouble();
			bool flag = ChallengesTracker.HasChallengeModifier("no_xp");
			if (num <= 0.45f && !flag)
			{
				int xp = GetXp();
				int num2 = Mathf.Min(10, xp);
				int value = Mathf.RoundToInt((float)xp / (float)num2);
				UnityEngine.Object.Instantiate(xpPrefab, base.transform.position + Vector3.up, Quaternion.identity);
				SpawnStuff(EPickup.Xp, value, 0.25f, num2);
			}
			else if (num <= 0.9f || flag)
			{
				UnityEngine.Object.Instantiate(goldPrefab, base.transform.position + Vector3.up, Quaternion.identity);
				MoneyUtility.SpawnMoney(MoneyUtility.GetPotMoney(isBig), base.transform.position);
			}
			else
			{
				UnityEngine.Object.Instantiate(hpPrefab, base.transform.position + Vector3.up, Quaternion.identity);
				SpawnStuff(EPickup.Health, 1, 0.5f, 1);
			}
			if (!isSilver)
			{
				GiveLuck();
			}
			return true;
		}

		private void GiveLuck()
		{
			float num = ((float)MapController.index * 0.5f + 0.5f) * luckPerPot;
			if (isBig)
			{
				num *= 1.5f;
			}
			StatModifier statModifier = new StatModifier
			{
				stat = EStat.Luck,
				modifyType = EStatModifyType.Flat,
				modification = num
			};
			MyPlayer.Instance.inventory.statInventory.ChangeStat(statModifier, true, 0f, false);
			UiManager.Instance.scoreUi.AddScore(statModifier, true, false, 0.8f);
		}

		private int GetXp()
		{
			int num = Mathf.RoundToInt((float)XpUtility.XpToNextLevelTotal(MyPlayer.Instance.inventory.playerXp.xp) * 0.075f);
			float num2 = (isBig ? 2f : 1f);
			if (MyPlayer.Instance.inventory.itemInventory.GetItem(EItem.Pumpkin) is ItemPumpkin itemPumpkin)
			{
				num2 *= itemPumpkin.GetRewardMultiplier();
			}
			return Mathf.RoundToInt((float)(num + 3) * num2);
		}

		private void SpawnStuff(EPickup ePickup, int value, float pickupDelay, int amount)
		{
			for (int i = 0; i < amount; i++)
			{
				if (ePickup == EPickup.Xp)
				{
					Pickup pickup = PickupManager.Instance.SpawnPickup(ePickup, base.transform.position + Vector3.up, value, true, pickupDelay);
					if ((UnityEngine.Object)pickup != null)
					{
						pickup.StartFollowingPlayer(GameManager.Instance.GetPlayer().transform);
					}
				}
				else
				{
					EffectManager.Instance.SpawnPickupOrb(ePickup, base.transform.position + Vector3.up);
				}
			}
		}

		public override string GetInteractString()
		{
			return localizedString.GetLocalizedString();
		}

		public override bool ShowInDebug()
		{
			return !isSilver;
		}

		public override string GetDebugName()
		{
			if (isSilver)
			{
				return debugNameSilver;
			}
			if (isInCrypt)
			{
				return debugNameCrypt;
			}
			if ((UnityEngine.Object)MapController.currentMap != null && MapController.currentMap.eMap == EMap.Graveyard)
			{
				return debugGraveyardName;
			}
			return debugName;
		}

		private void OnDisable()
		{
			if (ShowInDebug() && !broken)
			{
				BaseInteractable.A_DebugDisable?.Invoke(GetDebugName());
			}
		}

		public InteractablePot()
		{
			potLuckMovingStatName = "PotLuck";
			luckPerPot = 0.005f;
		}

		static InteractablePot()
		{
			debugName = "Pots";
			debugNameSilver = "Silver Pots";
			debugNameCrypt = "Crypt Pots";
			debugGraveyardName = "Pumpkin";
		}
	}
}
