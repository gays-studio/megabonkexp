using System;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using UnityEngine;

public class ProjectilePoisonFlask : ProjectileBase
{
	public Rigidbody rb;

	private float defaultProjectileRadius = 0.6f;

	private float maxProjectileSpeed = 40f;

	protected static Collider[] enemyCollidersBuffer = new Collider[EnemyManager.maxNumEnemiesPooled];

	public float explosionRadius = 5f;

	public EffectPlayer effect;

	private Vector3 explosionSizeDefault = Vector3.zero;

	protected override bool TryInit(int projectileIndex)
	{
		if (explosionSizeDefault == Vector3.zero)
		{
			explosionSizeDefault = effect.transform.localScale;
		}
		base.transform.localScale = Vector3.one;
		projectileRadius = defaultProjectileRadius;
		base.transform.position = MyPlayer.Instance.transform.position;
		rb.MovePosition(MyPlayer.Instance.transform.position);
		Enemy enemy = EnemyTargeting.GetEnemy(base.transform.position, WeaponUtility.GetWeaponRange(weaponBase), projectileIndex, weaponBase.weaponData.useVision, null);
		if (enemy == null)
		{
			return false;
		}
		float speed = GetSpeed();
		Vector3 gravity = Physics.gravity;
		Vector3 position = base.transform.position;
		Vector3 centerPosition = enemy.GetCenterPosition();
		Vector3 velocity = enemy.enemyMovement.rb.velocity;
		float num = (centerPosition - position).magnitude / speed;
		Vector3 vector = centerPosition + velocity * num;
		Vector3 vector2 = new Vector3(vector.x - position.x, 0f, vector.z - position.z);
		float magnitude = vector2.magnitude;
		float num2 = vector.y - position.y;
		float num3 = Mathf.Abs(gravity.y);
		Vector3 normalized = vector2.normalized;
		float num4 = speed * speed;
		float num5 = num4 * num4 - num3 * (num3 * magnitude * magnitude + 2f * num2 * num4);
		float f;
		if (num5 >= 0f)
		{
			float num6 = Mathf.Sqrt(num5);
			float a = Mathf.Atan((num4 + num6) / (num3 * magnitude));
			float b = Mathf.Atan((num4 - num6) / (num3 * magnitude));
			f = Mathf.Min(a, b);
		}
		else
		{
			f = 10f * ((float)Math.PI / 180f);
		}
		float num7 = Mathf.Cos(f) * speed;
		float y = Mathf.Sin(f) * speed;
		rb.velocity = new Vector3(normalized.x * num7, y, normalized.z * num7);
		return true;
	}

	private float GetSpeed()
	{
		return Mathf.Min(projectileSpeed, maxProjectileSpeed);
	}

	protected override void StepMovement()
	{
		int num = Physics.OverlapSphereNonAlloc(base.transform.position, projectileRadius, enemyCollidersBuffer);
		bool flag = false;
		for (int i = 0; i < num; i++)
		{
			if (CheckCollision(enemyCollidersBuffer[i], Vector3.zero))
			{
				flag = true;
				break;
			}
		}
		Vector3 normalized = GetMovementDirection().normalized;
		projectileSpeed = rb.velocity.magnitude * Time.fixedDeltaTime;
		if (!flag && Physics.SphereCastNonAlloc(base.transform.position, projectileRadius, normalized, ProjectileBase.raycastBuffer, projectileSpeed, GameManager.Instance.whatIsProjectileRaycast, QueryTriggerInteraction.Ignore) > 0)
		{
			CheckCollision(ProjectileBase.raycastBuffer[0].collider, ProjectileBase.raycastBuffer[0].normal);
		}
	}

	protected override bool HitEnemy(Collider collider, Vector3 normal)
	{
		ExplodeFlask();
		return true;
	}

	protected override void HitOther(Collider collider, Vector3 normal)
	{
		ExplodeFlask();
	}

	private float GetExplosionRadius()
	{
		return explosionRadius * WeaponUtility.GetAttackSizeMultiplier(weaponBase);
	}

	private float GetPoisonDuration()
	{
		return WeaponUtility.GetDuration(weaponBase);
	}

	private int GetNumPoisonStacks()
	{
		return Mathf.FloorToInt(weaponBase.GetValue(EStat.DamageMultiplier));
	}

	private void ExplodeFlask()
	{
		effect.transform.SetParent(null);
		effect.transform.position = base.transform.position;
		effect.gameObject.SetActive(value: false);
		effect.gameObject.SetActive(value: true);
		effect.transform.localScale = explosionSizeDefault * WeaponUtility.GetAttackSizeMultiplier(weaponBase);
		effect.Play();
		int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, base.transform.position, GetExplosionRadius(), out Collider[] buffer);
		for (int i = 0; i < enemiesInRadiusSafe; i++)
		{
			if (EnemyManager.Instance.GetEnemy(buffer[i], out Enemy enemy))
			{
				Vector3 vector = enemy.GetCenterPosition() - MyPlayer.Instance.transform.position;
				DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, this, enemy, vector);
				enemy.DamageFromPlayerWeapon(damageContainer);
				int numPoisonStacks = GetNumPoisonStacks();
				for (int j = 0; j < numPoisonStacks; j++)
				{
					enemy.AddDebuff(EDebuff.Poison, damageContainer, GetPoisonDuration());
				}
				weaponAttack.ProjectileHit(enemy.collider.ClosestPoint(MyPlayer.Instance.transform.position), GetMovementDirection(), hitEnemy: true, useSfx: true);
			}
		}
		ProjectileDone();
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

	protected override Vector3 GetMovementDirection()
	{
		return rb.velocity.normalized;
	}
}
