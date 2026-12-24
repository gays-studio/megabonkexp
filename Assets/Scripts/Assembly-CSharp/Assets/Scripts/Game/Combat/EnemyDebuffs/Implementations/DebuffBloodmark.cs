using System;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Menu.Shop;

namespace Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations
{
	public class DebuffBloodmark : EnemyDebuff
	{
		public const float defaultDuration = 4f;

		private int stacks;

		public static string damageSource = EDebuff.Bloodmark.ToString();

		private DamageContainer dc = new DamageContainer(0f, damageSource);

		private float baseDamageMultiplier = 0.75f;

		private float damage;

		private bool isDone;

		private bool isSubscribed;

		public override int GetStacks()
		{
			return stacks;
		}

		public override void MyTick()
		{
		}

		public float GetDamage()
		{
			return damage;
		}

		public override void AddStacks(int numStacks)
		{
			stacks += numStacks;
			float num = MyPlayer.Instance.GetBaseDamage() * baseDamageMultiplier;
			damage = (float)stacks * num * PlayerStats.GetStat(EStat.DamageMultiplier);
			if (damage >= enemy.hp)
			{
				base.ticksLeft = 0;
				isDone = true;
				dc.Reuse(0f, damageSource);
				dc.damage = damage;
				dc.enemy = enemy;
				dc.damageEffect = EDamageEffect.Bloodmark;
				enemy.DamageFromPlayerOther(dc);
				stacks = 0;
				damage = 0f;
			}
		}

		public override EDebuff GetDebuffType()
		{
			return EDebuff.Bloodmark;
		}

		public override void OnRemove(bool fromDeath)
		{
			if (isSubscribed)
			{
				Enemy obj = enemy;
				obj.A_DamageNonStatic = (Action<Enemy, DamageContainer>)Delegate.Remove(obj.A_DamageNonStatic, new Action<Enemy, DamageContainer>(OnEnemyDamaged));
				isSubscribed = false;
			}
			if (stacks > 0 && !enemy.IsDead() && !fromDeath)
			{
				dc.damage = damage;
				dc.enemy = enemy;
				dc.damageEffect = EDamageEffect.Bloodmark;
				enemy.DamageFromPlayerOther(dc);
			}
		}

		public override void OnAdded()
		{
			if (!isSubscribed)
			{
				isDone = false;
				isSubscribed = true;
				Enemy obj = enemy;
				obj.A_DamageNonStatic = (Action<Enemy, DamageContainer>)Delegate.Combine(obj.A_DamageNonStatic, new Action<Enemy, DamageContainer>(OnEnemyDamaged));
			}
		}

		private void OnEnemyDamaged(Enemy e, DamageContainer dc)
		{
			if (!(e != enemy) && !enemy.IsDeadOrDyingNextFrame() && damage >= e.hp)
			{
				e.debuffsToRemove.Add(EDebuff.Bloodmark);
			}
		}

		public override void OnRefresh()
		{
			if (isDone)
			{
				base.ticksLeft = 0;
			}
		}

		protected override void OnResetState()
		{
			stacks = 0;
			damage = 0f;
			isDone = false;
		}
	}
}
