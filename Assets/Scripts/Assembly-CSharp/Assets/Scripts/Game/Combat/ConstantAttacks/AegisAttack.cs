using System;
using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using UnityEngine;
using Utility;

namespace Assets.Scripts.Game.Combat.ConstantAttacks
{
	public class AegisAttack : ConstantAttack
	{
		public RandomSfx shieldUseSfx;

		public RandomSfx shieldRegenSfx;

		public Transform renderer;

		public AegisRenderer aegisRenderer;

		public Transform[] particles;

		public ParticleSystem rootParticles;

		private bool isActive;

		private int currentAmount;

		private float minAegisCooldown = 0.2f;

		private float shieldReadyAtTime;

		public static Action<int> A_Used;

		public static Action<int> A_Regen;

		private float nextAmountTime;

		protected override void Init()
		{
			RegenShield();
		}

		private void FixedUpdate()
		{
			if (!isActive && MyTime.time > shieldReadyAtTime)
			{
				RegenShield();
			}
			if (MyTime.time > nextAmountTime)
			{
				AmplifyShield();
			}
		}

		public void RegenShield()
		{
			renderer.gameObject.SetActive(value: true);
			shieldRegenSfx.Play();
			isActive = true;
			currentAmount = 0;
			AmplifyShield();
		}

		private void AmplifyShield()
		{
			ResetNextAmountTime();
			if (isActive && currentAmount < GetMaxShields())
			{
				currentAmount++;
				aegisRenderer.SetAmount(currentAmount);
				shieldRegenSfx.Play();
				A_Regen?.Invoke(currentAmount);
			}
		}

		private void ResetNextAmountTime()
		{
			nextAmountTime = MyTime.time + WeaponUtility.GetWeaponCooldown(weaponBase) * 1.5f;
		}

		private int GetMaxShields()
		{
			return WeaponUtility.GetAttackQuantity(weaponBase);
		}

		public void UseShield(Vector3 enemyFeetPosition)
		{
			float attackSizeMultiplier = WeaponUtility.GetAttackSizeMultiplier(weaponBase);
			Vector3 vector = enemyFeetPosition + Vector3.up * base.transform.localPosition.y - base.transform.position;
			Transform[] array = particles;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].transform.localScale = Vector3.one * 5f * attackSizeMultiplier;
			}
			rootParticles.gameObject.SetActive(value: true);
			rootParticles.transform.rotation = Quaternion.LookRotation(vector);
			rootParticles.Play();
			List<Collider> list = RaycastUtility.ConeCastAll(base.transform.position, vector, 10f * attackSizeMultiplier, 60f);
			bool flag = true;
			foreach (Collider item in list)
			{
				if (EnemyManager.Instance.GetEnemy(item, out var enemy))
				{
					DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, null, enemy, vector);
					enemy.DamageFromPlayerWeapon(damageContainer);
					EffectManager.Instance.EnemyHitEffect(item.ClosestPoint(base.transform.position), vector, enemy, weaponBase.weaponData.eWeapon, null, flag);
					flag = false;
				}
			}
			currentAmount--;
			aegisRenderer.SetAmount(currentAmount);
			if (currentAmount <= 0)
			{
				renderer.gameObject.SetActive(value: false);
				isActive = false;
			}
			shieldUseSfx.Play();
			float num = Mathf.Max(WeaponUtility.GetWeaponCooldown(weaponBase), minAegisCooldown);
			shieldReadyAtTime = MyTime.time + num;
			ResetNextAmountTime();
			A_Used?.Invoke(currentAmount);
		}

		public bool IsActive()
		{
			return isActive;
		}

		protected override void OnWeaponStatUpdate(EStat stat, EWeapon weapon)
		{
		}

		protected override void OnStatUpdate(EStat stat)
		{
			if (stat == EStat.AttackSpeed)
			{
				float num = MyTime.time + WeaponUtility.GetWeaponCooldown(weaponBase) * 1.5f;
				if (shieldReadyAtTime > num)
				{
					shieldReadyAtTime = num;
				}
				if (nextAmountTime > num)
				{
					nextAmountTime = num;
				}
			}
		}

		public override float GetAuraRotationSpeed()
		{
			return -3.5f;
		}
	}
}
