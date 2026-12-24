using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Managers;
using UnityEngine;

public class CombatExplosion : MonoBehaviour
{
	public float radius;

	[Header("Player")]
	public float playerDamage;

	public float playerKnockback = 35f;

	[Header("Enemy")]
	public float enemyKnockback = 5f;

	private void Start()
	{
		if ((playerDamage > 0f || playerKnockback > 0f) && Physics.CheckSphere(base.transform.position, radius, GameManager.Instance.whatIsPlayer))
		{
			if (playerDamage > 0f)
			{
				Vector3 normalized = (MyPlayer.Instance.transform.position - base.transform.position).normalized;
				MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(playerDamage, 0f, normalized, ignoreShield: false, "Enemy");
			}
			if (playerKnockback > 0f)
			{
				Vector3 normalized2 = ((MyPlayer.Instance.transform.position - base.transform.position).normalized + Vector3.up * 0.75f).normalized;
				MyPlayer.Instance.playerMovement.PushPlayer(normalized2 * playerKnockback);
			}
		}
		if (!(enemyKnockback > 0f))
		{
			return;
		}
		Collider[] array = Physics.OverlapSphere(base.transform.position, radius, GameManager.Instance.whatIsEnemy);
		foreach (Collider collider in array)
		{
			if (collider.gameObject.layer == LayerMask.NameToLayer("Enemy") && EnemyManager.Instance.GetEnemy(collider, out Enemy enemy))
			{
				float value = (Vector3.Distance(collider.transform.position, base.transform.position) - 1f) / radius;
				DamageContainer damageContainer = new DamageContainer(0f, "CombatExplosion (This is a bug)");
				damageContainer.direction = (collider.transform.position - base.transform.position).normalized + Vector3.up * 0.4f;
				damageContainer.knockback = (1f - Mathf.Clamp(value, 0.3f, 1f)) * enemyKnockback;
				damageContainer.damage = 0f;
				enemy.enemyMovement.Knockback(damageContainer);
			}
		}
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(base.transform.position, radius);
	}
}
