using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items
{
	public class ItemSuckyHoof : ItemBase
	{
		private float range;

		private float interval;

		private float nextSuckTime;

		protected override void OnInitOrAmountChanged()
		{
			interval = 15f / (float)amount;
			range = (float)amount * 50f + 100f;
		}

		public override void Tick()
		{
			if (MyTime.time < nextSuckTime)
			{
				return;
			}
			nextSuckTime = MyTime.time + interval;
			EffectManager.Instance.MagnetEffect();
			Collider[] array = Physics.OverlapSphere(MyPlayer.Instance.transform.position, range, PickupManager.Instance.whatIsPickups);
			for (int i = 0; i < array.Length; i++)
			{
				Collider collider = array[i];
				if (!((UnityEngine.Object)collider == (UnityEngine.Object)null))
				{
					Pickup component = collider.GetComponent<Pickup>();
					if (!((UnityEngine.Object)component == (UnityEngine.Object)null) && component.ePickup == EPickup.Xp)
					{
						component.StartFollowingPlayer(MyPlayer.Instance.transform);
					}
				}
			}
		}

		public ItemSuckyHoof(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
			range = 100f;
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

		public override void ProcOnHitEffects(DamageContainer dc)
		{
		}

		public override bool HasOnHitEffectProc()
		{
			return false;
		}
	}
}
