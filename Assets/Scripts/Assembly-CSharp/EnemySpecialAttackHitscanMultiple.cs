using System.Collections;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using UnityEngine;
using Utility;

public class EnemySpecialAttackHitscanMultiple : EnemySpecialAttackPrefab
{
	public float delayBetweenAttacks = 0.08f;

	public int numToSpawn = 20;

	private int numSpawned;

	public float maxRange = 999f;

	public Vector3 attackOffset;

	public float randomPositionRadius = 25f;

	protected override void Init()
	{
		numSpawned = 0;
		StartCoroutine(DoAttack());
	}

	private IEnumerator DoAttack()
	{
		for (int i = 0; i < numToSpawn; i++)
		{
			Vector3 position = MyPlayer.Instance.transform.position;
			float num = (float)MyRandom.random.NextDouble();
			if (num <= 0.4f)
			{
				position = MyPlayer.Instance.transform.position + MyPlayer.Instance.playerMovement.GetVelocity() * base.specialAttack.attackChargeTime;
			}
			else if (num <= 0.8f)
			{
				position = MyPlayer.Instance.transform.position + UnityEngine.Random.insideUnitSphere * randomPositionRadius;
			}
			Vector3 startPos = enemy.GetHeadPosition() + attackOffset;
			Vector3 dir = (position - startPos).normalized;
			if (!CreateWarningHitscan(startPos, dir, maxRange, delegate
			{
				SpawnHitEffect(startPos, dir);
			}))
			{
				yield break;
			}
			yield return WaitForSecondsCustom(delayBetweenAttacks);
		}
	}

	private void SpawnHitEffect(Vector3 pos, Vector3 dir)
	{
		GameObject effectPrefab = GetEffectPrefab();
		if (effectPrefab != null)
		{
			effectPrefab.SetActive(true);
			effectPrefab.transform.position = pos;
			effectPrefab.transform.rotation = Quaternion.LookRotation(dir);
		}
		float attackRadius = base.specialAttack.attackRadius;
		if (Physics.SphereCast(new Ray(pos, dir), attackRadius, maxRange, GameManager.Instance.whatIsPlayer))
		{
			float damage = base.specialAttack.GetDamage(enemy);
			MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(damage, 5f, dir, ignoreShield: false, "Enemy", DcFlags.BypassEvade | DcFlags.BossDamage);
			if (eAttack == EEnemyAttack.PoisonSpikeProjectiles)
			{
				MyPlayer.Instance.inventory.statusEffects.PoisonPlayer(8f);
			}
		}
		numSpawned++;
		if (numSpawned >= numToSpawn)
		{
			ReturnToPool();
		}
	}
}
