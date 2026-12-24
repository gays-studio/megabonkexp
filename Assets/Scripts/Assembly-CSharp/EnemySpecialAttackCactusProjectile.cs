using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Utility;
using UnityEngine;

public class EnemySpecialAttackCactusProjectile : EnemySpecialAttackPrefab
{
	public bool grounded;

	public bool predictive;

	private float timer;

	private Vector3 impactPos;

	private Vector3 startPos;

	public TrailRenderer trailRenderer;

	private float arcHeight;

	protected override void Init()
	{
		base.transform.position = enemy.GetCenterPosition();
		startPos = base.transform.position;
		timer = 0f;
		trailRenderer.Clear();
		impactPos = MyPlayer.Instance.transform.position;
		if (predictive)
		{
			float attackChargeTime = base.specialAttack.attackChargeTime;
			impactPos += MyPlayer.Instance.playerMovement.GetVelocity() * attackChargeTime;
		}
		if (grounded)
		{
			RaycastHit[] hits = Physics.RaycastAll(impactPos + Vector3.up * 999f, Vector3.down, 9999f, GameManager.Instance.whatIsGround);
			bool foundPosition;
			RaycastHit raycastHit = SpawnPositions.FindHitClosestToPlayerY(hits, out foundPosition);
			impactPos = raycastHit.point;
		}
		CreateWarningSphere(impactPos, SpawnHitEffect);
		base.transform.position = impactPos;
	}

	private void Update()
	{
		if (!(timer >= 1f))
		{
			timer += MyTime.deltaTime;
			float num = Mathf.Clamp01(timer / base.specialAttack.attackChargeTime);
			Vector3 vector = Vector3.Lerp(startPos, impactPos, num);
			float num2 = 4f * num * (1f - num);
			Vector3 vector2 = Vector3.up * (num2 * arcHeight);
			base.transform.position = vector + vector2;
		}
	}

	private void SpawnHitEffect()
	{
		float attackRadius = base.specialAttack.attackRadius;
		if (Physics.CheckSphere(base.transform.position, attackRadius, GameManager.Instance.whatIsPlayer))
		{
			float damage = base.specialAttack.GetDamage(enemy);
			MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(damage, 4f, Vector3.up, ignoreShield: false, "Enemy", DcFlags.None, EDamageEffect.None, enemy);
		}
		ReturnToPool();
	}

	public EnemySpecialAttackCactusProjectile()
	{
		arcHeight = 20f;
	}
}
