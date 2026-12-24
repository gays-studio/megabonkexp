using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Utility;
using UnityEngine;

public class DamagePlayerTrigger : MonoBehaviour
{
	private Enemy enemy;

	public float activeTime;

	private float stopTime;

	private bool done;

	private void Awake()
	{
		stopTime = MyTime.time + activeTime;
	}

	public void Set(Enemy enemy)
	{
		this.enemy = enemy;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (MyTime.time >= stopTime)
		{
			base.enabled = false;
			UnityEngine.Object.Destroy(this);
		}
		else if (!done && other.gameObject.layer == LayerMask.NameToLayer("Player"))
		{
			done = true;
			DamageContainer damageContainer = new DamageContainer(0f, "Unknown");
			damageContainer.damage = enemy.enemyData.GetDamage();
			Vector3 normalized = (MyPlayer.Instance.transform.position - (base.transform.position + Vector3.up * enemy.meshHeight * -0.5f)).normalized;
			damageContainer.direction = (normalized + Vector3.up).normalized;
			damageContainer.knockback = 35f;
			MyLogger.LogError("Not using this function? Or I didn't think so lmao");
			Debug.Break();
		}
	}

	public DamagePlayerTrigger()
	{
		activeTime = 0.4f;
	}
}
