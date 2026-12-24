using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Objects.Pooling;
using UnityEngine;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemSnek : ItemBase
	{
		private float poisonChancePerAmount;

		private float poisonBurstChancePerAmount;

		private float poisonChanceTotal;

		private float poisonBurstChanceTotal;

		public float damageRatio;

		public float damageRatioPerAmount;

		private int procsSinceLastTick;

		private HashSet<Enemy> queuedExplosionEnemies;

		private string damageSource;

		private DamageContainer reuseDc;

		protected override void OnInitOrAmountChanged()
		{
			poisonChanceTotal = poisonChancePerAmount * (float)amount;
			poisonBurstChanceTotal = poisonBurstChancePerAmount * (float)amount;
			damageRatio = (float)amount * damageRatioPerAmount + 0.5f;
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
			if (poisonChanceTotal <= 0f)
			{
				return;
			}
			int num = 0;
			if (poisonChancePerAmount > 0f)
			{
				num = Mathf.FloorToInt(poisonChanceTotal);
			}
			float num2 = poisonChanceTotal - (float)num;
			if (num2 > 0f && ItemUtility.TryProc(dc.procCoefficient, num2))
			{
				num++;
			}
			if (num <= 0)
			{
				return;
			}
			dc.enemy.AddDebuff(EDebuff.Poison, dc, 5f, num);
			if (!ItemUtility.TryProc(dc.procCoefficient, poisonBurstChanceTotal))
			{
				return;
			}
			reuseDc.Reuse(0f, damageSource);
			reuseDc.damage = dc.damage * damageRatio;
			reuseDc.enemy = dc.enemy;
			dc.enemy.DamageFromPlayerOther(reuseDc);
			queuedExplosionEnemies.Add(dc.enemy);
			GameObject gameObject = PoolManager.Instance.snekPool.Get();
			if ((UnityEngine.Object)gameObject != (UnityEngine.Object)null)
			{
				gameObject.transform.position = dc.enemy.collider.ClosestPointOnBounds(MyPlayer.Instance.transform.position);
				gameObject.transform.position += Vector3.up * 3f + VectorExtensions.XZVector(MyPlayer.Instance.transform.position - dc.enemy.transform.position).normalized * 0.75f;
			}
		}

		public override bool HasOnHitEffectProc()
		{
			return true;
		}

		public ItemSnek(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
			poisonChancePerAmount = 4f;
			poisonBurstChancePerAmount = 0.05f;
			damageRatio = 0.4f;
			damageRatioPerAmount = 0.4f;
			queuedExplosionEnemies = new HashSet<Enemy>();
			damageSource = EItem.Snek.ToString();
			reuseDc = new DamageContainer(0f, EItem.Snek.ToString());
		}

		public override void Init()
		{
		}

		public override void Cleanup()
		{
		}

		public override void Tick()
		{
			if (queuedExplosionEnemies.Count <= 0)
			{
				return;
			}
			foreach (Enemy queuedExplosionEnemy in queuedExplosionEnemies)
			{
				if (!((UnityEngine.Object)queuedExplosionEnemy == (UnityEngine.Object)null) && !queuedExplosionEnemy.IsDeadOrDyingNextFrame() && queuedExplosionEnemy.HasDebuff(EDebuff.Poison))
				{
					int num = queuedExplosionEnemy.debuffs[EDebuff.Poison].GetStacks();
					if (queuedExplosionEnemy.debuffsToAdd.ContainsKey(EDebuff.Poison))
					{
						int stacks = queuedExplosionEnemy.debuffsToAdd[EDebuff.Poison].stacks;
						queuedExplosionEnemy.debuffsToAdd.Remove(EDebuff.Poison);
						num += stacks;
					}
					float poisonDamagePerTick = DebuffPoison.GetPoisonDamagePerTick(num);
					float num2 = queuedExplosionEnemy.debuffs[EDebuff.Poison].ticksLeft;
					queuedExplosionEnemy.RemoveDebuff(EDebuff.Poison, fromDeath: false);
					reuseDc.Reuse(0f, damageSource);
					reuseDc.damage = poisonDamagePerTick * num2;
					reuseDc.damageEffect = EDamageEffect.Poison;
					queuedExplosionEnemy.DamageFromPlayerOther(reuseDc);
				}
			}
			queuedExplosionEnemies.Clear();
		}

		public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
		{
		}

		public override bool HasPreAttackProc()
		{
			return false;
		}

		public override string GetDescription(LocalizedString localizedString)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("value1", $"+{poisonChancePerAmount}");
			dictionary.Add("value2", $"{poisonBurstChancePerAmount * 100f}%");
			return localizedString.GetLocalizedString(dictionary);
		}
	}
}
