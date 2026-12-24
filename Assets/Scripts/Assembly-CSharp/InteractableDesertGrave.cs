using System;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Managers;
using UnityEngine;
using UnityEngine.Localization;

public class InteractableDesertGrave : BaseInteractable
{
	public EnemyData enemyData;

	public LocalizedString interactString;

	public GameObject chargeFx;

	public GameObject explodeFx;

	private Enemy myEnemy;

	private bool done;

	public ShrineSpawnAnimation nextShrine;

	public float speedMultiplier;

	public float sizeMultiplier;

	private void Awake()
	{
		Enemy.A_EnemyDied = (Action<Enemy, DamageContainer>)Delegate.Combine(Enemy.A_EnemyDied, new Action<Enemy, DamageContainer>(OnEnemyDied));
	}

	private new void OnDestroy()
	{
		Enemy.A_EnemyDied = (Action<Enemy, DamageContainer>)Delegate.Remove(Enemy.A_EnemyDied, new Action<Enemy, DamageContainer>(OnEnemyDied));
	}

	private void OnEnemyDied(Enemy enemy, DamageContainer dc)
	{
		if (myEnemy != enemy)
		{
			return;
		}
		myEnemy = null;
		if (nextShrine != null)
		{
			nextShrine.Activate();
			MyPlayer.Instance.minimapCameraScript.AddArrow(nextShrine.transform, Color.white);
			UiManager.Instance.objectiveArrow.SetTarget(nextShrine.transform, Vector3.up * 2f, 15f, 60f, 0.5f);
		}
		MyPlayer.Instance.minimapCameraScript.RemoveArrow(base.transform);
		Enemy.A_EnemyDied = (Action<Enemy, DamageContainer>)Delegate.Remove(Enemy.A_EnemyDied, new Action<Enemy, DamageContainer>(OnEnemyDied));
	}

	public override bool Interact()
	{
		if (done)
		{
			return false;
		}
		done = true;
		chargeFx.SetActive(true);
		chargeFx.transform.SetParent(null);
		Invoke("SpawnEnemy", 1f);
		return true;
	}

	private void SpawnEnemy()
	{
		explodeFx.SetActive(true);
		explodeFx.transform.SetParent(null);
		myEnemy = EnemyManager.Instance.SpawnBoss(enemyData.enemyName, 0, EEnemyFlag.Boss, base.transform.position, sizeMultiplier);
		myEnemy.teleportTime = 0.25f;
		myEnemy.SetSwarmMultiplierHp(100f);
		myEnemy.SetSpeedMultiplier(speedMultiplier);
		myEnemy.extraKnockbackRes = 3f;
		base.gameObject.SetActive(false);
	}

	public override string GetInteractString()
	{
		return interactString.GetLocalizedString();
	}

	public InteractableDesertGrave()
	{
		speedMultiplier = 1f;
		sizeMultiplier = 1f;
	}
}
