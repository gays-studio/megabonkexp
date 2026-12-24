using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using UnityEngine;

public class ProjectileFirefield : ProjectileBase
{
	private float spawnTime;

	private float aliveTime;

	private float spawnRadius;

	private Vector3 normal;

	public Firefield firefield;

	private string damageSource = EWeapon.Flamewalker.ToString();

	protected override bool TryInit(int projectileIndex)
	{
		float num = WeaponUtility.GetAttackSizeMultiplier(weaponBase) * 4f;
		Vector3 vector = base.transform.position + MyPlayer.Instance.playerRenderer.transform.forward * num * -0.5f;
		base.transform.position = vector;
		firefield.Set(vector, MyPlayer.Instance.GetFeetPosition(), num, GetDuration(), 0f, weaponBase, damageSource);
		return true;
	}

	protected override Vector3 GetMovementDirection()
	{
		return Vector3.zero;
	}

	protected override void MyFixedUpdate()
	{
	}

	private void CheckDamage()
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

	protected override bool CheckCollision(Collider collider, Vector3 normal)
	{
		return false;
	}
}
