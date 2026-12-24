using System;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using UnityEngine;
using UnityEngine.Localization;

public class InteractableCharacterFight : BaseInteractable
{
	public CharacterData character;

	public EnemyData enemyData;

	private bool done;

	public LocalizedString interactString;

	public GameObject chargeFx;

	public GameObject explodeFx;

	public Material enemyMat2;

	public Enemy myEnemy;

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
		if (myEnemy == enemy)
		{
			MyAchievements.TryUnlock(character.GetUnlockRequirement().internalName);
			if (enemyMat2 != null)
			{
				Material material = myEnemy.renderer.sharedMaterials[0];
				myEnemy.renderer.sharedMaterials = new Material[1] { material };
			}
		}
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
		myEnemy = EnemyManager.Instance.SpawnBoss(enemyData.enemyName, 0, EEnemyFlag.Boss, base.transform.position);
		myEnemy.teleportTime = 0.25f;
		if (MyAchievements.IsUnlocked(character.achievementRequirement))
		{
			myEnemy.SetSwarmMultiplierHp(1.5f);
		}
		if (enemyMat2 != null)
		{
			Material sharedMaterial = myEnemy.renderer.sharedMaterial;
			Material material = new Material(enemyMat2);
			myEnemy.renderer.sharedMaterials = new Material[2] { sharedMaterial, material };
		}
		base.gameObject.SetActive(false);
	}

	public override string GetInteractString()
	{
		return interactString.GetLocalizedString();
	}
}
