using System;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI.InGame.Rewards;

namespace Assets.Scripts.Inventory__Items__Pickups.Interactables
{
	public class ChestUtility
	{
		public static EEncounter ChestTypeToEncounter(EChest chestType)
		{
			switch (chestType)
			{
			case EChest.Normal:
				return EEncounter.ChestNormal;
			case EChest.Corrupt:
				return EEncounter.ChestEvil;
			case EChest.Free:
				return EEncounter.ChestFree;
			case EChest.FreeCrypt:
				return EEncounter.ChestFreeCrypt;
			case EChest.Ghost:
				return EEncounter.ChestGhost;
			default:
				throw new Exception("Chest type not implemented: " + chestType);
			}
		}

		public static EChest EncounterToChestType(EEncounter encounter)
		{
			switch (encounter)
			{
			case EEncounter.ChestNormal:
				return EChest.Normal;
			case EEncounter.ChestFree:
				return EChest.Free;
			case EEncounter.ChestEvil:
				return EChest.Corrupt;
			case EEncounter.ChestFreeCrypt:
				return EChest.FreeCrypt;
			case EEncounter.ChestGhost:
				return EChest.Ghost;
			default:
				throw new Exception("Chest type not implemented: " + encounter);
			}
		}

		public static void OpenChestNoAnimation(EChest chestType)
		{
			ItemData randomChestItem = ItemUtility.GetRandomChestItem(chestType, PlayerStats.GetStat(EStat.Luck));
			MyPlayer.Instance.inventory.itemInventory.AddItem(randomChestItem.eItem);
		}
	}
}
