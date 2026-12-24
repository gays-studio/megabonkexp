using System;
using System.Collections;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Game.Spawning;
using UnityEngine;

public class EnemySpecialAttackManyRandom : EnemySpecialAttackPrefab
{
	public bool grounded;

	public bool predictive = true;

	public int circles = 4;

	private int numToSpawn;

	private int numSpawned;

	public float delayBetweenCircles = 0.2f;

	public float margin = 1f;

	protected override void Init()
	{
		numToSpawn = 0;
		numSpawned = 0;
		StartCoroutine(DoAttack());
	}

	private IEnumerator DoAttack()
	{
		Vector3 playerPos = MyPlayer.Instance.transform.position;
		if (predictive)
		{
			playerPos += MyPlayer.Instance.playerMovement.GetVelocity() * base.specialAttack.attackChargeTime;
		}
		playerPos += MyPlayer.Instance.playerMovement.GetVelocity() * base.specialAttack.attackChargeTime;
		if (grounded)
		{
			RaycastHit[] array = Physics.RaycastAll(playerPos + Vector3.up * 99f, Vector3.down, 999f, GameManager.Instance.whatIsGround);
			if (array.Length != 0)
			{
				playerPos = SpawnPositions.FindHitClosestToPlayerY(array, out var _).point;
			}
		}
		CreateWarningSphere(playerPos, delegate
		{
			SpawnHitEffect(playerPos);
		});
		numToSpawn++;
		yield return WaitForSecondsCustom(delayBetweenCircles);
		float step = base.specialAttack.attackRadius * 2f + margin;
		for (int i = 1; i <= circles; i++)
		{
			float num = (float)i * step;
			int num2 = Mathf.Max(1, Mathf.CeilToInt((float)Math.PI * 2f * num / step));
			for (int j = 0; j < num2; j++)
			{
				float f = (float)j / (float)num2 * 2f * (float)Math.PI;
				Vector3 pos = playerPos + new Vector3(Mathf.Cos(f), 0f, Mathf.Sin(f)) * num;
				if (grounded)
				{
					RaycastHit[] array2 = Physics.RaycastAll(pos + Vector3.up * 99f, Vector3.down, 999f, GameManager.Instance.whatIsGround);
					if (array2.Length != 0)
					{
						pos = SpawnPositions.FindHitClosestToPlayerY(array2, out var _).point;
					}
				}
				CreateWarningSphere(pos, delegate
				{
					SpawnHitEffect(pos);
				});
				numToSpawn++;
			}
			yield return WaitForSecondsCustom(delayBetweenCircles);
		}
	}

	private void SpawnHitEffect(Vector3 pos)
	{
		GameObject effectPrefab = GetEffectPrefab();
		if (effectPrefab != null)
		{
			effectPrefab.transform.position = pos;
			effectPrefab.SetActive(true);
			effectPrefab.transform.localScale = Vector3.one * base.specialAttack.attackRadius;
		}
		if (Physics.CheckSphere(pos, base.specialAttack.attackRadius, GameManager.Instance.whatIsPlayer))
		{
			float damage = base.specialAttack.GetDamage(enemy);
			MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(damage, 25f, Vector3.up, ignoreShield: false, "Enemy", GetDamageFlags());
			if (eAttack == EEnemyAttack.PoisonSpikes)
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
