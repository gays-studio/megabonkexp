using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemGoldenSneakers : ItemBase
	{
		private float goldPerMeter;

		private float goldPerMeterBase = 0.1f;

		private float checkInterval = 0.5f;

		private float nextCheckTime;

		private Vector3 lastPos;

		private float accumulatedGold;

		public ItemGoldenSneakers(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
		}

		protected override void OnInitOrAmountChanged()
		{
			goldPerMeter = goldPerMeterBase + (float)(amount - 1) * (goldPerMeterBase * 0.5f);
			lastPos = MyPlayer.Instance.transform.position;
		}

		public override void Tick()
		{
			if (!(MyTime.time < nextCheckTime))
			{
				nextCheckTime = MyTime.time + checkInterval;
				float num = Vector3.Distance(MyPlayer.Instance.transform.position, lastPos);
				accumulatedGold += num * goldPerMeter;
				if (accumulatedGold >= 1f)
				{
					int num2 = Mathf.FloorToInt(accumulatedGold);
					accumulatedGold -= num2;
					MoneyUtility.SpawnMoney(num2, MyPlayer.Instance.transform.position);
				}
				lastPos = MyPlayer.Instance.transform.position;
			}
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
		}

		public override bool HasOnHitEffectProc()
		{
			return false;
		}

		public override void Init()
		{
		}

		public override void Cleanup()
		{
		}

		public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
		{
		}

		public override bool HasPreAttackProc()
		{
			return false;
		}
	}
}
