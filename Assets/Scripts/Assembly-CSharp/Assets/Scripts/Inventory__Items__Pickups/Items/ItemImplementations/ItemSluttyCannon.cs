using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Objects.Pooling;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemSluttyCannon : ItemBase
	{
		private float procChance;

		public float procChancePerAmount;

		public float damageRatio;

		public float damageRatioPerAmount;

		private string damageSource;

		private Dictionary<GameObject, Rocket> rocketLookup;

		private int maxProcsPerTick;

		private int numProcsThisTick;

		protected override void OnInitOrAmountChanged()
		{
			procChance = Mathf.Min(0.6f, StatScaling.HyperbolicScaling((float)amount * procChancePerAmount, 1f, 0.5f));
			damageRatio = (float)amount * damageRatioPerAmount + 1f;
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
			if (numProcsThisTick >= maxProcsPerTick || !ItemUtility.TryProc(dc.procCoefficient, procChance))
			{
				return;
			}
			numProcsThisTick++;
			GameObject gameObject = PoolManager.Instance.rocketPool.Get();
			if (!((UnityEngine.Object)gameObject == (UnityEngine.Object)null))
			{
				if (!rocketLookup.ContainsKey(gameObject))
				{
					rocketLookup.Add(gameObject, gameObject.GetComponent<Rocket>());
				}
				rocketLookup[gameObject].Set(MyPlayer.Instance.transform.position + Vector3.up, dc.damage * damageRatio, 0f, null, useGenericPool: true, damageSource);
			}
		}

		public override bool HasOnHitEffectProc()
		{
			return true;
		}

		public override void Tick()
		{
			numProcsThisTick = 0;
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

		public ItemSluttyCannon(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
			procChancePerAmount = 0.2f;
			damageRatio = 1f;
			damageRatioPerAmount = 0.4f;
			damageSource = EItem.SluttyCannon.ToString();
			rocketLookup = new Dictionary<GameObject, Rocket>(200);
			maxProcsPerTick = 4;
		}

		protected override Dictionary<string, object> GetLocalizationKeys()
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("value1", $"{procChancePerAmount * 100f}%");
			return dictionary;
		}
	}
}
