using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemGlovesPower : ItemBase
	{
		private float knockbackForce = 9999f;

		public float procChancePerAmount = 0.08f;

		private float procChance;

		private float baseDamageMultiplier = 1.25f;

		private float radiusPerAmount = 5f;

		private float radius = 9f;

		private static string damageSource;

		private DamageContainer reuseDc = new DamageContainer(0f, damageSource);

		private EffectPlayer fx;

		private float readyAtTime;

		private float cooldown = 1f;

		public ItemGlovesPower(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
		}

		protected override void OnInitOrAmountChanged()
		{
			cooldown = Mathf.Clamp(3.2f - (float)amount * 0.2f, 0.2f, 1.5f);
			radius = 10f + (float)amount * radiusPerAmount;
			procChance = StatScaling.HyperbolicScaling((float)amount * procChancePerAmount);
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
			if (MyTime.time < readyAtTime || !ItemUtility.TryProc(dc.procCoefficient, procChance))
			{
				return;
			}
			int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, dc.enemy.transform.position, radius, out var buffer);
			if (enemiesInRadiusSafe <= 0)
			{
				return;
			}
			readyAtTime = MyTime.time + cooldown;
			for (int i = 0; i < enemiesInRadiusSafe; i++)
			{
				if (EnemyManager.Instance.GetEnemy(buffer[i], out var enemy))
				{
					Vector3 direction = enemy.transform.position - MyPlayer.Instance.transform.position;
					reuseDc = WeaponUtility.GetDamageContainer(reuseDc, GetDamage(), 0f, damageSource, direction, enemy);
					reuseDc.knockback = knockbackForce;
					enemy.DamageFromPlayerOther(reuseDc);
				}
			}
			if (fx == null)
			{
				fx = UnityEngine.Object.Instantiate(EffectManager.Instance.glovePower).GetComponent<EffectPlayer>();
				fx.transform.SetParent(MyPlayer.Instance.feet);
				fx.transform.localPosition = Vector3.up * 0.01f;
			}
			fx.transform.localScale = Vector3.one * radius;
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

		protected override Dictionary<string, object> GetLocalizationKeys()
		{
			return new Dictionary<string, object> { 
			{
				"chance",
				$"{procChancePerAmount * 100f}%"
			} };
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

		static ItemGlovesPower()
		{
			damageSource = EItem.GlovePower.ToString();
		}
	}
}
