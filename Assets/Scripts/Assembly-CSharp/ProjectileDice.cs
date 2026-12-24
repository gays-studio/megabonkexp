using System;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using UnityEngine;
using Utility;

public class ProjectileDice : ProjectileBasic
{
	public float explosionRadius = 5f;

	public GameObject diceFx;

	public GameObject diceFx6;

	public RotateObjectRandomly rotator;

	private float fxCooldown = 0.06f;

	private float maxScale = 2.5f;

	private int diceRoll;

	public static Action A_RollSix;

	private string explosionFxName = "diceFx";

	private string explosionFxName6 = "diceFx6";

	protected override bool TryInit(int projectileIndex)
	{
		currentTarget = null;
		Enemy enemy = EnemyTargeting.GetEnemy(base.transform.position, WeaponUtility.GetWeaponRange(weaponBase), projectileIndex, weaponBase.weaponData.useVision, null);
		if (enemy == null)
		{
			return false;
		}
		direction = (enemy.GetCenterPosition() - base.transform.position).normalized;
		rotator.FindNewRotation();
		diceRoll = MyRandom.random.Next(1, 7);
		if (base.transform.localScale.x > maxScale)
		{
			base.transform.localScale = Vector3.one * maxScale;
		}
		return true;
	}

	protected override bool CheckCollision(Collider collider, Vector3 normal)
	{
		int layer = collider.gameObject.layer;
		if (((int)GameManager.Instance.whatIsProjectileRaycast & (1 << layer)) != 0)
		{
			Hitscan(collider);
			ProjectileDone();
			return true;
		}
		return false;
	}

	private void Hitscan(Collider collider)
	{
		float forceDamage = weaponBase.GetValue(EStat.DamageMultiplier) + (float)diceRoll;
		float range = explosionRadius * WeaponUtility.GetAttackSizeMultiplier(weaponBase);
		int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, base.transform.position, range, out Collider[] buffer);
		bool useSfx = true;
		for (int i = 0; i < enemiesInRadiusSafe; i++)
		{
			if (EnemyManager.Instance.GetEnemy(buffer[i], out Enemy enemy))
			{
				Vector3 normalized = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
				DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, null, enemy, normalized, forceDamage);
				damageContainer.element = EElement.Neutral;
				enemy.DamageFromPlayerWeapon(damageContainer);
				weaponAttack.ProjectileHit(buffer[i].ClosestPoint(base.transform.position), damageContainer.direction, hitEnemy: true, useSfx);
				useSfx = false;
			}
		}
		if (!FxUtility.weaponCooldowns.ContainsKey(weaponBase.weaponData.eWeapon))
		{
			FxUtility.weaponCooldowns.Add(weaponBase.weaponData.eWeapon, 0f);
		}
		if (MyTime.time > FxUtility.weaponCooldowns[weaponBase.weaponData.eWeapon])
		{
			FxUtility.weaponCooldowns[weaponBase.weaponData.eWeapon] = MyTime.time + fxCooldown;
			GameObject gameObject = ((diceRoll != 6) ? PoolManager.Instance.GetProjectileDoneFx(explosionFxName6, diceFx) : PoolManager.Instance.GetProjectileDoneFx(explosionFxName, diceFx6));
			if (gameObject != null)
			{
				gameObject.transform.position = base.transform.position;
			}
		}
		if (diceRoll == 6)
		{
			A_RollSix?.Invoke();
		}
	}
}
