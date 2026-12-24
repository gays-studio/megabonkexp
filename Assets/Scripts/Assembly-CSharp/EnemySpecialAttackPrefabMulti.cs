using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Game.Spawning;
using UnityEngine;

public class EnemySpecialAttackPrefabMulti : EnemySpecialAttackPrefab
{
	public bool grounded = true;

	public int numLines = 1;

	public int degreesBetweenLines = 30;

	public int numHits = 5;

	public float hitsSpacingMultiplier = 1f;

	public float delayBetweenHits = 0.3f;

	private int numSpawned;

	protected override void Init()
	{
		numSpawned = 0;
		attackEffectPrefab.transform.localScale = Vector3.one * base.specialAttack.attackRadius;
		StartCoroutine(DoAttack());
	}

	private IEnumerator DoAttack()
	{
		Vector3 feetPosition = enemy.GetFeetPosition();
		Vector3 normalized = (MyPlayer.Instance.transform.position - feetPosition).normalized;
		float attackRadius = base.specialAttack.attackRadius;
		List<Vector3>[] positionsList = new List<Vector3>[numHits];
		for (int i = 0; i < numHits; i++)
		{
			positionsList[i] = new List<Vector3>();
		}
		float num = attackRadius * 2f;
		float num2 = (float)(-(degreesBetweenLines * (numLines - 1))) * 0.5f;
		for (int j = 0; j < numLines; j++)
		{
			float y = num2 + (float)(j * degreesBetweenLines);
			Vector3 vector = Quaternion.Euler(0f, y, 0f) * normalized;
			Vector3 vector2 = feetPosition + vector * base.specialAttack.attackRadius;
			for (int k = 0; k < numHits; k++)
			{
				Vector3 vector3 = vector2 + vector * ((float)k * num * hitsSpacingMultiplier);
				if (grounded)
				{
					RaycastHit[] array = Physics.RaycastAll(vector3 + Vector3.up * 99f, Vector3.down, 999f, GameManager.Instance.whatIsGround);
					if (array.Length != 0)
					{
						vector3 = SpawnPositions.FindHitClosestToPlayerY(array, out bool _).point;
					}
				}
				positionsList[k].Add(vector3);
			}
		}
		for (int i = 0; i < numHits; i++)
		{
			foreach (Vector3 pos in positionsList[i])
			{
				CreateWarningSphere(pos, delegate
				{
					SpawnHitEffect(pos);
				});
			}
			yield return WaitForSecondsCustom(delayBetweenHits);
		}
	}

	private void SpawnHitEffect(Vector3 pos)
	{
		GameObject effectPrefab = GetEffectPrefab();
		if (effectPrefab != null)
		{
			effectPrefab.transform.position = pos;
			effectPrefab.SetActive(value: true);
			effectPrefab.transform.localScale = Vector3.one * base.specialAttack.attackRadius;
		}
		if (Physics.CheckSphere(pos, base.specialAttack.attackRadius, GameManager.Instance.whatIsPlayer))
		{
			float damage = base.specialAttack.GetDamage(enemy);
			MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(damage, 25f, Vector3.up, ignoreShield: false, "Enemy", GetDamageFlags());
		}
		numSpawned++;
		if (numSpawned >= numHits * numLines)
		{
			ReturnToPool();
		}
	}
}
