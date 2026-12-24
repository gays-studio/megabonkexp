using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using UnityEngine;
using Utility;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemCampfire : ItemBase
	{
		private float healthRegenPerMinutePerAmount = 1100f;

		private float healthRegen;

		public Campfire campfire;

		private Vector3 campfirePos;

		private float setupTime = 0.6f;

		private float distThreshold = 1.75f;

		private float startCampfireTime;

		private bool isCampActive;

		protected override void OnInitOrAmountChanged()
		{
			healthRegen = (float)amount * healthRegenPerMinutePerAmount;
		}

		public ItemCampfire(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
		}

		public override void Init()
		{
		}

		public override void Cleanup()
		{
			RemoveCamp();
		}

		public override void Tick()
		{
			if (Vector3.Distance(campfirePos, MyPlayer.Instance.transform.position) > distThreshold)
			{
				campfirePos = MyPlayer.Instance.transform.position;
				startCampfireTime = MyTime.time + setupTime;
				if (isCampActive)
				{
					RemoveCamp();
				}
			}
			if (!isCampActive && MyTime.time > startCampfireTime)
			{
				CreateCamp();
			}
		}

		private void CreateCamp()
		{
			Vector3 pos = campfirePos + MyPlayer.Instance.playerRenderer.transform.forward * 4f;
			Vector3 vector = RaycastUtility.RayToGround(pos, 5f);
			if (vector == SpawnPositions.INVALID_POS)
			{
				campfirePos = MyPlayer.Instance.transform.position;
				startCampfireTime = MyTime.time + setupTime;
				return;
			}
			isCampActive = true;
			if (campfire == null)
			{
				campfire = UnityEngine.Object.Instantiate(EffectManager.Instance.campfire).GetComponent<Campfire>();
			}
			campfire.StartFire(vector);
			SetStat(new StatModifier
			{
				stat = EStat.HealthRegen,
				modifyType = EStatModifyType.Flat,
				modification = healthRegen
			});
		}

		private void RemoveCamp()
		{
			if (isCampActive)
			{
				isCampActive = false;
				campfire.EndFire();
				SetStat(new StatModifier
				{
					stat = EStat.HealthRegen,
					modifyType = EStatModifyType.Flat,
					modification = 0f
				});
			}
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
