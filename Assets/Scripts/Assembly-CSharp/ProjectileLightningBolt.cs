using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using UnityEngine;

public class ProjectileLightningBolt : ProjectileBase
{
	protected override bool TryInit(int projectileIndex)
	{
		float weaponRange = WeaponUtility.GetWeaponRange(weaponBase);
		Enemy enemy = EnemyTargeting.GetEnemy(base.transform.position, weaponRange, projectileIndex, weaponBase.weaponData.useVision, null);
		if (enemy == null)
		{
			return false;
		}
		float bounceRange = WeaponUtility.GetAttackSizeMultiplier(weaponBase) * 7f;
		Vector3 direction = enemy.GetCenterPosition() - MyPlayer.Instance.transform.position;
		DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, this, enemy, direction);
		damageContainer.element = EElement.Lightning;
		WeaponUtility.LightningStrike(enemy, maxBounces, damageContainer, bounceRange, 0.5f);
		return true;
	}

	protected override Vector3 GetMovementDirection()
	{
		return Vector3.zero;
	}

	protected override void MyFixedUpdate()
	{
	}

	protected override void MyUpdate()
	{
	}

	protected override void FindMovementDirection()
	{
	}

	protected override void StepMovement()
	{
	}
}
