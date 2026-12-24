using Assets.Scripts.Actors;
using Assets.Scripts.Managers;
using UnityEngine;

public class ExplodeEnemyTrigger : MonoBehaviour
{
	public float radius;

	private void Start()
	{
		Collider[] array = Physics.OverlapSphere(base.transform.position, radius, GameManager.Instance.whatIsEnemy);
		foreach (Collider collider in array)
		{
			if (collider.gameObject.layer == LayerMask.NameToLayer("Enemy") && EnemyManager.Instance.GetEnemy(collider, out var enemy))
			{
				float num = (Vector3.Distance(collider.transform.position, base.transform.position) - 1f) / radius;
				float num2 = 1f - Mathf.Clamp(num, 0.3f, 1f);
				DamageContainer damageContainer = new DamageContainer(0f, "ExplodeEnemyTrigger (Bug probably)");
				damageContainer.direction = (collider.transform.position - base.transform.position).normalized + Vector3.up * 0.4f;
				damageContainer.knockback = num2 * 60f;
				enemy.enemyMovement.Knockback(damageContainer);
			}
		}
	}
}
