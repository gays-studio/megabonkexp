using System;
using System.Collections.Generic;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Managers;
using Assets.Scripts.UI.Localization;
using UnityEngine;

public class InteractableBossSpawner : BaseInteractable
{
	public GameObject minimapIcon;

	private List<Enemy> bossEnemies;

	public static Action A_BossSpawned;

	public static Action<bool> A_BossDefeated;

	public static Action<int> A_NumBossesDefeated;

	public GameObject preventObjectsSpawningHere;

	public GameObject portal;

	private int numBossesDefeated;

	public GameObject bossCurseFx;

	private void Awake()
	{
		Enemy.A_EnemyReleasedFromPool = (Action<Enemy>)Delegate.Combine(Enemy.A_EnemyReleasedFromPool, new Action<Enemy>(OnEnemyReleasedFromPool));
		DetectInteractables.A_Interacted = (Action<BaseInteractable, bool>)Delegate.Combine(DetectInteractables.A_Interacted, new Action<BaseInteractable, bool>(OnInteractable));
	}

	private new void OnDestroy()
	{
		Enemy.A_EnemyReleasedFromPool = (Action<Enemy>)Delegate.Remove(Enemy.A_EnemyReleasedFromPool, new Action<Enemy>(OnEnemyReleasedFromPool));
		DetectInteractables.A_Interacted = (Action<BaseInteractable, bool>)Delegate.Remove(DetectInteractables.A_Interacted, new Action<BaseInteractable, bool>(OnInteractable));
	}

	private new void Start()
	{
		base.Start();
		preventObjectsSpawningHere.SetActive(false);
	}

	private void OnEnemyReleasedFromPool(Enemy enemy)
	{
		if (bossEnemies == null || !bossEnemies.Contains(enemy))
		{
			return;
		}
		bossEnemies.Remove(enemy);
		numBossesDefeated++;
		if (bossEnemies.Count == 0)
		{
			PickupManager.Instance.PickupAllXp();
			if (CanSpawnPortal())
			{
				portal.SetActive(true);
				UiManager.Instance.objectiveArrow.SetTarget(portal.transform, Vector3.up * 2f, 8f, 60f);
			}
			A_BossDefeated?.Invoke(CanSpawnPortal());
			A_NumBossesDefeated?.Invoke(numBossesDefeated);
		}
	}

	private bool CanSpawnPortal()
	{
		int mapTierIndex = MapController.runConfig.mapTierIndex;
		int stageIndex = MapController.GetStageIndex();
		if (!MapController.IsLastStage())
		{
			return stageIndex < mapTierIndex;
		}
		return false;
	}

	public override bool Interact()
	{
		Vector3 normalized = VectorExtensions.XZVector(base.transform.position - MyPlayer.Instance.transform.position).normalized;
		Vector3 pos = base.transform.position + normalized * 7f;
		bossEnemies = EnemyManager.Instance.summonerController.SpawnStageBoss(pos);
		minimapIcon.gameObject.SetActive(false);
		base.gameObject.tag = "Untagged";
		A_BossSpawned?.Invoke();
		return true;
	}

	private void OnInteractable(BaseInteractable interactable, bool success)
	{
		if (success && interactable is InteractableShrineCursed)
		{
			bossCurseFx.SetActive(true);
		}
	}

	public override string GetInteractString()
	{
		return LocalizationUtility.GetLocalizedString("Game_Interactables", "SPAWN_BOSS");
	}

	public InteractableBossSpawner()
	{
	}
}
