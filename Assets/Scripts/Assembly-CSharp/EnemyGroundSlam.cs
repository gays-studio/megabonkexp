using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using UnityEngine;

public class EnemyGroundSlam : EnemySpecialAttackPrefab
{
	public GameObject hitEffect;

	public AudioSource hitSfx;

	private float finalRadius;

	protected override void Init()
	{
		hitEffect.SetActive(value: false);
		finalRadius = base.specialAttack.attackRadius;
		base.transform.position = enemy.GetFeetPosition() + enemy.transform.forward * finalRadius;
		circleWarning = EffectManager.Instance.WarningSphere(base.transform.position, finalRadius, base.specialAttack.attackChargeTime, SpawnHitEffect);
		hitEffect.transform.localScale = Vector3.one * finalRadius;
	}

	private void SpawnHitEffect()
	{
		hitEffect.SetActive(value: true);
		if (hitSfx.gameObject.activeInHierarchy)
		{
			hitSfx.Play();
		}
		if (Physics.CheckSphere(base.transform.position, finalRadius, GameManager.Instance.whatIsPlayer))
		{
			float damage = base.specialAttack.GetDamage(enemy);
			Vector3 normalized = (MyPlayer.Instance.transform.position - base.transform.position).normalized;
			MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(damage, 20f, normalized, ignoreShield: false, "Enemy");
		}
		Invoke("ReturnToPool", 0.5f);
	}
}
