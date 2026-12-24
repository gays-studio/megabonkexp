using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemEnergyCore : ItemBase
	{
		private int orbsPerAmount = 2;

		private int numOrbs = 4;

		private float range = 70f;

		private float cooldown = 4f;

		private float cooldownPerOrb = 0.2f;

		private float nextSpawnTime;

		private int orbsLeftToShoot;

		private float nextOrbTime;

		private string damageSource = EItem.EnergyCore.ToString();

		protected override void OnInitOrAmountChanged()
		{
			numOrbs = 5 + orbsPerAmount * amount;
			cooldownPerOrb = Mathf.Min(0.3f * (float)numOrbs, 1.5f) / (float)numOrbs;
		}

		private float GetDamage()
		{
			return MyPlayer.Instance.GetBaseDamage() * 2f + 8f;
		}

		public override void Tick()
		{
			if (orbsLeftToShoot <= 0 && MyTime.time >= nextSpawnTime)
			{
				nextSpawnTime = MyTime.time + cooldown;
				orbsLeftToShoot = numOrbs;
				nextOrbTime = MyTime.time;
			}
			if (orbsLeftToShoot > 0 && MyTime.time >= nextOrbTime)
			{
				FireOrb(numOrbs - orbsLeftToShoot);
				orbsLeftToShoot--;
				nextOrbTime = MyTime.time + cooldownPerOrb;
			}
		}

		private void FireOrb(int index)
		{
			GameObject gameObject = PoolManager.Instance.orbPool.Get();
			if (!(gameObject == null))
			{
				gameObject.SetActive(value: true);
				gameObject.GetComponent<ItemProjectile>().Set(MyPlayer.Instance.transform.position, GetDamage(), 1f, damageSource, PoolManager.Instance.orbPool, index, numOrbs, 5f, range);
			}
		}

		public ItemEnergyCore(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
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
