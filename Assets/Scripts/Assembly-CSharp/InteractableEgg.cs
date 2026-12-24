using System.Collections.Generic;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Managers;
using Assets.Scripts.MapGeneration;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.Localization;

public class InteractableEgg : BaseInteractable
{
	public class FrogContainer
	{
		public Transform target;

		public float lastFoundRandomPositionTime;

		public float lockDirectionUntilTime;

		public FrogContainer(Transform t)
		{
			target = t;
		}
	}

	public EnemyData frogEnemyData;

	public MyAchievement unlockAchievement;

	public LocalizedString localizationEgg;

	public MeshRenderer renderer;

	public Collider collider;

	public Material frogMinimapMaterial;

	private List<Enemy> frogEnemies;

	private Dictionary<Enemy, FrogContainer> frogTargets;

	public GameObject breakFx;

	private bool done;

	private float playerDistanceThreshold;

	private float edgeDistanceThreshold;

	private float lockDirectionTime;

	private float newRandomDirectionInterval;

	private void Awake()
	{
		Enemy.A_EnemyReleasedFromPool += OnEnemyReleasedFromPool;
	}

	private new void OnDestroy()
	{
		Enemy.A_EnemyReleasedFromPool -= OnEnemyReleasedFromPool;
	}

	public override bool Interact()
	{
		if (done)
		{
			return false;
		}
		done = true;
		breakFx.SetActive(true);
		renderer.enabled = false;
		collider.enabled = false;
		frogEnemies = new List<Enemy>();
		frogTargets = new Dictionary<Enemy, FrogContainer>();
		for (int i = 1; i < 4; i++)
		{
			Vector3 pos = base.transform.position + UnityEngine.Random.insideUnitSphere * 2f;
			Enemy enemy = EnemyManager.Instance.SpawnEnemy(frogEnemyData, pos, 0, forceSpawn: true, EEnemyFlag.None, canBeElite: false);
			enemy.teleportTime = 0.05f;
			frogEnemies.Add(enemy);
			Transform transform = new GameObject("FrogTarget" + i).transform;
			frogTargets.Add(enemy, new FrogContainer(transform));
			enemy.FollowTarget(transform);
			transform.position = enemy.transform.position;
			MyPlayer.Instance.minimapCameraScript.AddEnemyMinimapIcon(enemy, frogMinimapMaterial, 0.8f);
			EffectManager.Instance.AttachEnemyHpBar(enemy);
		}
		return true;
	}

	private void Update()
	{
		if (frogEnemies == null || frogEnemies.Count <= 0)
		{
			return;
		}
		foreach (Enemy frogEnemy in frogEnemies)
		{
			if (frogEnemy.state == EEnemyState.Default)
			{
				frogEnemy.state = EEnemyState.FollowTarget;
			}
			if (Vector3.Distance(frogEnemy.transform.position, MyPlayer.Instance.transform.position) <= playerDistanceThreshold)
			{
				Vector3 normalized = (frogEnemy.transform.position - MyPlayer.Instance.transform.position).normalized;
				Vector3 position = frogEnemy.transform.position + normalized * 20f;
				if (frogTargets[frogEnemy].lockDirectionUntilTime > MyTime.time)
				{
					Vector3 normalized2 = VectorExtensions.XZVector(MapInfo.mapCenter - frogEnemy.transform.position).normalized;
					position = frogEnemy.transform.position + normalized2 * 20f;
				}
				else
				{
					Vector3 position2 = frogEnemy.transform.position;
					if (position2.x > MapInfo.mapBoundsUpper.x - 10f || position2.z > MapInfo.mapBoundsUpper.z - 10f || position2.x < MapInfo.mapBoundsLower.x + 10f || position2.z < MapInfo.mapBoundsLower.z + 10f)
					{
						frogTargets[frogEnemy].lockDirectionUntilTime = MyTime.time + lockDirectionTime;
						MyLogger.LogError("UH OH EDGE IM GOIN TO CENTER");
					}
				}
				frogTargets[frogEnemy].target.position = position;
			}
			else if (Vector3.Distance(VectorExtensions.XZVector(frogEnemy.transform.position), VectorExtensions.XZVector(frogTargets[frogEnemy].target.position)) < 2f || MyTime.time >= frogTargets[frogEnemy].lastFoundRandomPositionTime + newRandomDirectionInterval)
			{
				Vector3 randomSpawnPositionOnMap = SpawnPositions.GetRandomSpawnPositionOnMap();
				frogTargets[frogEnemy].target.position = randomSpawnPositionOnMap;
				frogTargets[frogEnemy].lastFoundRandomPositionTime = MyTime.time;
			}
		}
	}

	private void OnEnemyReleasedFromPool(Enemy enemy)
	{
		if (frogEnemies != null && frogEnemies.Contains(enemy))
		{
			frogEnemies.Remove(enemy);
			if (frogEnemies.Count == 0)
			{
				MyLogger.LogError("Completing achievement trying");
				if (MyAchievements.IsUnlocked(unlockAchievement))
				{
					EffectManager.Instance.SpawnChest(EffectManager.Instance.openChestNormal, enemy.GetHeadPosition() + Vector3.up * 2f);
					return;
				}
				MyLogger.LogError("YEP COMPLETED");
				MyAchievements.TryUnlock(unlockAchievement.internalName);
			}
		}
	}

	public override string GetInteractString()
	{
		return localizationEgg.GetLocalizedString();
	}

	public override bool CanInteract()
	{
		return !done;
	}

	public InteractableEgg()
	{
		playerDistanceThreshold = 40f;
		edgeDistanceThreshold = 10f;
		lockDirectionTime = 10f;
		newRandomDirectionInterval = 8f;
	}
}
