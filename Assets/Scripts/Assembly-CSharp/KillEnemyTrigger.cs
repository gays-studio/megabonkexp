using Actors.Enemies;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using UnityEngine;

public class KillEnemyTrigger : MonoBehaviour
{
	public float bossPercentage = 0.15f;

	public float knockback;

	public string customDamageSource = string.Empty;

	public bool canOneshotRedGhost = true;

	private float chanceToOneshotRedGhosts = 0.33f;

	public bool isBossLamp;

	private void OnTriggerEnter(Collider collider)
	{
		if (!EnemyManager.Instance.GetEnemy(collider, out Enemy enemy) || enemy == null || !enemy.CanTakeDamage())
		{
			return;
		}
		bool flag = !canOneshotRedGhost && enemy.enemyData.enemyName == EEnemy.GhostRed;
		if (!enemy.IsBoss() && (!flag || UnityEngine.Random.Range(0f, 1f) <= chanceToOneshotRedGhosts))
		{
			enemy.Kill(GetDamageSource());
			return;
		}
		DamageContainer damageContainer = new DamageContainer(0f, GetDamageSource());
		damageContainer.damage = bossPercentage * enemy.maxHp;
		damageContainer.enemy = enemy;
		damageContainer.knockback = knockback;
		damageContainer.direction = (enemy.transform.position - base.transform.position + Vector3.up).normalized;
		damageContainer.flags = DcFlags.BypassAll;
		enemy.DamageExternal(damageContainer);
		if (enemy.IsDead() && isBossLamp)
		{
			MyAchievements.TryUnlock("a_bobsLantern");
		}
	}

	private string GetDamageSource()
	{
		if (customDamageSource == string.Empty)
		{
			return "Unkown";
		}
		return customDamageSource;
	}
}
