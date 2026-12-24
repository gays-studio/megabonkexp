using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemGlovesPoison : ItemBase
	{
		public float readyAtTime;

		private float cooldown = 8.5f;

		private float baseDamageMultiplier = 1.5f;

		private float baseRadius = 15f;

		private int poisonStacksPerAmount = 10;

		private static string damageSource;

		private DamageContainer reuseDc = new DamageContainer(0f, damageSource);

		private EffectPlayer fx;

		public ItemGlovesPoison(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
			if (MyTime.time < readyAtTime)
			{
				return;
			}
			readyAtTime = MyTime.time + 0.02f;
			int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, dc.enemy.transform.position, baseRadius, out var buffer);
			if (enemiesInRadiusSafe <= 0)
			{
				return;
			}
			for (int i = 0; i < enemiesInRadiusSafe; i++)
			{
				if (EnemyManager.Instance.GetEnemy(buffer[i], out var enemy))
				{
					reuseDc = WeaponUtility.GetDamageContainer(reuseDc, GetDamage(), 0f, damageSource, Vector3.zero, enemy);
					enemy.DamageFromPlayerOther(reuseDc);
					enemy.AddDebuff(EDebuff.Poison, reuseDc, 5f, poisonStacksPerAmount);
				}
			}
			readyAtTime = MyTime.time + cooldown;
			if (fx == null)
			{
				fx = UnityEngine.Object.Instantiate(EffectManager.Instance.glovePoison).GetComponent<EffectPlayer>();
			}
			fx.gameObject.SetActive(value: true);
			fx.transform.position = dc.enemy.transform.position;
			fx.Play();
		}

		public override bool HasOnHitEffectProc()
		{
			return true;
		}

		private float GetDamage()
		{
			return baseDamageMultiplier * (float)amount * MyPlayer.Instance.GetBaseDamage();
		}

		protected override void OnInitOrAmountChanged()
		{
		}

		public override void Init()
		{
		}

		public override void Cleanup()
		{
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

		static ItemGlovesPoison()
		{
			damageSource = EItem.GlovePoison.ToString();
		}
	}
}
