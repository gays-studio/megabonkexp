using System;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using UnityEngine;
using Utility;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemMirror : ItemBase
	{
		public static Action<bool> A_MirrorReady;

		public float cooldown = 8f;

		private float minCooldown = 4f;

		private float damageMultiplier = 1f;

		private float damagePerAmount = 0.25f;

		private float lastReflectedTime;

		private bool canReflect;

		private string damageSource = EItem.Mirror.ToString();

		private DamageContainer reuseDc = new DamageContainer(1f, EItem.Mirror.ToString());

		protected override void OnInitOrAmountChanged()
		{
			cooldown = Mathf.Max(8f - (float)amount, minCooldown);
			damageMultiplier = 1f + (float)amount * damagePerAmount;
			A_MirrorReady?.Invoke(obj: true);
		}

		public override void Init()
		{
			PlayerHealth.A_CheckStopDamage += OnCheckStopDamage;
		}

		public override void Cleanup()
		{
			PlayerHealth.A_CheckStopDamage -= OnCheckStopDamage;
			A_MirrorReady?.Invoke(obj: false);
		}

		public override void Tick()
		{
			if (!canReflect && MyTime.time > lastReflectedTime + cooldown)
			{
				canReflect = true;
				A_MirrorReady?.Invoke(obj: true);
			}
		}

		private bool IsReady()
		{
			return canReflect;
		}

		private bool ReflectDamage(DamageContainer dc)
		{
			if (dc.enemy == null)
			{
				return false;
			}
			canReflect = false;
			float stat = PlayerStats.GetStat(EStat.SizeMultiplier);
			Vector3 normalized = (dc.enemy.GetFeetPosition() - MyPlayer.Instance.GetFeetPosition()).normalized;
			EffectManager.Instance.SpawnMirrorFx(MyPlayer.Instance.transform.position, normalized, 5f * stat);
			foreach (Collider item in RaycastUtility.ConeCastAll(MyPlayer.Instance.transform.position, normalized, 10f * stat, 60f))
			{
				if (EnemyManager.Instance.GetEnemy(item, out var enemy))
				{
					reuseDc.Reuse(1f, damageSource);
					reuseDc.damage = dc.damage * damageMultiplier * PlayerStats.GetStat(EStat.DamageMultiplier);
					reuseDc.enemy = dc.enemy;
					reuseDc.direction = normalized;
					reuseDc.knockback = PlayerStats.GetStat(EStat.KnockbackMultiplier) * 3f;
					enemy.DamageFromPlayerWeapon(reuseDc);
					EffectManager.Instance.EnemyHitEffect(item.ClosestPoint(MyPlayer.Instance.transform.position), normalized, enemy, damageSource, null, useSfx: true);
				}
			}
			EffectManager.Instance.PopupText("REFLECT", MyColorUtility.aegisColor, MyPlayer.Instance.transform.position, 22);
			lastReflectedTime = MyTime.time;
			StatusEffect statusEffect = new StatusEffect(EStatusEffect.Invulnerability, lastReflectedTime + 0.5f, new StatModifier[1]
			{
				new StatModifier
				{
					stat = EStat.DamageReductionMultiplier,
					modifyType = EStatModifyType.Flat,
					modification = 1f
				}
			});
			MyPlayer.Instance.inventory.statusEffects.AddNewEffect(statusEffect, 0.5f);
			A_MirrorReady?.Invoke(obj: false);
			return true;
		}

		private void OnCheckStopDamage(DamageContainer dc, bool shieldDamage)
		{
			if (IsReady() && ReflectDamage(dc))
			{
				if ((dc.flags & DcFlags.BossDamage) != 0)
				{
					dc.damage *= 0.25f;
				}
				else
				{
					dc.damage = 0f;
				}
			}
		}

		public ItemMirror(ItemInventory itemInventoryRef)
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
	}
}
