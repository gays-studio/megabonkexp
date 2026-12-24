using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemCursedDoll : ItemBase
	{
		private int maxNumCursedEnemies;

		private float damageMaxHpPercentage = 0.3f;

		private int enemiesCursedPerDoll = 2;

		private int maxNumCursesPerCheck = 5;

		private DamageContainer reuseDc = new DamageContainer(1f, EItem.CursedDoll.ToString());

		private string damageSource = EItem.CursedDoll.ToString();

		private HashSet<Enemy> cursedEnemies = new HashSet<Enemy>();

		private float attackCooldown = 1f;

		private float nextAttackTime;

		protected override void OnInitOrAmountChanged()
		{
			maxNumCursedEnemies = amount * enemiesCursedPerDoll;
		}

		public override void Tick()
		{
			if (MyTime.time < nextAttackTime)
			{
				return;
			}
			nextAttackTime = MyTime.time + attackCooldown;
			if (cursedEnemies.Count < maxNumCursedEnemies)
			{
				Dictionary<uint, Enemy>.ValueCollection values = EnemyManager.Instance.enemies.Values;
				if (values.Count == 0)
				{
					return;
				}
				int num = 0;
				foreach (Enemy item in values)
				{
					if (!(item == null) && !item.IsDead() && !item.IsTeleporting() && !cursedEnemies.Contains(item))
					{
						cursedEnemies.Add(item);
						num++;
						if (num >= maxNumCursesPerCheck || cursedEnemies.Count >= maxNumCursedEnemies)
						{
							break;
						}
					}
				}
			}
			foreach (Enemy cursedEnemy in cursedEnemies)
			{
				if (!(cursedEnemy == null) && !cursedEnemy.IsDead())
				{
					GameObject gameObject = PoolManager.Instance.cursedHitPool.Get();
					if (gameObject != null)
					{
						gameObject.transform.position = cursedEnemy.GetHeadPosition();
					}
					if (cursedEnemy.IsBoss())
					{
						reuseDc.damage = MyPlayer.Instance.GetBaseDamage() * 0.7f;
					}
					else
					{
						reuseDc.damage = Mathf.Max(cursedEnemy.maxHp * damageMaxHpPercentage);
					}
					reuseDc.enemy = cursedEnemy;
					reuseDc.damageEffect = EDamageEffect.Cursed;
					cursedEnemy.DamageFromPlayerOther(reuseDc);
				}
			}
			cursedEnemies.RemoveWhere((Enemy enemy) => enemy == null || enemy.IsDead());
		}

		private void OnEnemyDied(Enemy enemy)
		{
			if (cursedEnemies.Contains(enemy))
			{
				cursedEnemies.Remove(enemy);
			}
		}

		public override void Init()
		{
			Enemy.A_EnemyReleasedFromPool += OnEnemyDied;
		}

		public override void Cleanup()
		{
			Enemy.A_EnemyReleasedFromPool -= OnEnemyDied;
		}

		public ItemCursedDoll(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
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

		public override string GetDescription(LocalizedString localizedString)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>
			{
				{
					"value1",
					$"{damageMaxHpPercentage * 100f}%"
				}
			};
			return localizedString.GetLocalizedString(dictionary);
		}
	}
}
