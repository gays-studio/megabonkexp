using System;
using System.Collections.Generic;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Camera
{
	public class MinimapCamera : MonoBehaviour
	{
		public Transform playerIcon;

		public Transform arrowPrefab;

		public GameObject enemyIconPrefab;

		public bool staticOrientation;

		private Vector3 staticRotation;

		public UnityEngine.Camera minimapCamera;

		private bool bossSpotted;

		private Transform bossSpawner;

		public static Action<float> A_RotationUpdated;

		private Quaternion lastRotation;

		private Color bossColor;

		private Color portalColor;

		private Dictionary<Transform, MinimapArrow> arrowDict;

		private Dictionary<Enemy, GameObject> enemyIconDictionary;

		private void Start()
		{
			TryFindBossSpawner();
			Invoke("TryFindBossSpawner", 2f);
			Invoke("TryFindBossSpawner", 5f);
			InteractableBossSpawner.A_BossSpawned += OnBossSpawnerInteract;
			InteractableBossSpawner.A_BossDefeated += OnBossSpawnerCompleted;
			Enemy.A_TargetOfInterestSpawn += OnEnemySpawn;
			Enemy.A_EnemyReleasedFromPool += OnEnemyDied;
		}

		private void OnDestroy()
		{
			InteractableBossSpawner.A_BossSpawned -= OnBossSpawnerInteract;
			InteractableBossSpawner.A_BossDefeated -= OnBossSpawnerCompleted;
			Enemy.A_TargetOfInterestSpawn -= OnEnemySpawn;
			Enemy.A_EnemyReleasedFromPool -= OnEnemyDied;
		}

		private void OnEnemySpawn(Enemy enemy)
		{
			AddArrow(enemy.transform, bossColor);
		}

		private void OnEnemyDied(Enemy enemy)
		{
			if (arrowDict.ContainsKey(enemy.transform))
			{
				RemoveArrow(enemy.transform);
			}
			if (enemyIconDictionary.ContainsKey(enemy))
			{
				RemoveEnemyMinimapIcon(enemy);
			}
		}

		private void TryFindBossSpawner()
		{
			if (bossSpawner != null)
			{
				return;
			}
			InteractableBossSpawner interactableBossSpawner = UnityEngine.Object.FindAnyObjectByType<InteractableBossSpawner>();
			if (interactableBossSpawner != null)
			{
				bossSpawner = interactableBossSpawner.transform;
				return;
			}
			InteractableBossSpawnerFinal interactableBossSpawnerFinal = UnityEngine.Object.FindAnyObjectByType<InteractableBossSpawnerFinal>();
			if (interactableBossSpawnerFinal != null)
			{
				bossSpawner = interactableBossSpawnerFinal.transform;
				return;
			}
			InteractableCrypt interactableCrypt = UnityEngine.Object.FindAnyObjectByType<InteractableCrypt>();
			if (interactableCrypt != null)
			{
				bossSpawner = interactableCrypt.transform;
			}
		}

		private void Update()
		{
			if (!GameManager.Instance.IsPlaying() || MyPlayer.Instance == null)
			{
				return;
			}
			if (MyPlayer.Instance != null && MyPlayer.Instance.inventory.playerHealth.IsDead())
			{
				if (base.transform.parent != null)
				{
					base.transform.parent = null;
				}
				return;
			}
			playerIcon.transform.rotation = Quaternion.Euler(90f, MyPlayer.Instance.playerInput.cameraRotation.y, 0f);
			if (SaveManager.Instance.config.cfGameSettings.minimap_rotation == 0)
			{
				StaticOrientation();
			}
			else
			{
				DynamicOrientation();
			}
			TrySpotBossSpawner();
			UpdateArrows();
			UpdateEnemyMinimapIcons();
			lastRotation = base.transform.rotation;
		}

		private void StaticOrientation()
		{
			base.transform.rotation = Quaternion.Euler(staticRotation);
			A_RotationUpdated?.Invoke(staticRotation.y);
		}

		private void DynamicOrientation()
		{
			base.transform.rotation = Quaternion.Euler(90f, MyPlayer.Instance.playerInput.cameraRotation.y, 0f);
			A_RotationUpdated?.Invoke(MyPlayer.Instance.playerMovement.orientation.transform.rotation.eulerAngles.y);
		}

		private void UpdateArrows()
		{
			foreach (MinimapArrow value in arrowDict.Values)
			{
				float num = Vector3.Distance(VectorExtensions.XZVector(MyPlayer.Instance.transform.position), VectorExtensions.XZVector(value.target.transform.position));
				if (!value.gameObject.activeInHierarchy)
				{
					if (num > minimapCamera.orthographicSize * 0.95f)
					{
						value.gameObject.SetActive(true);
					}
					continue;
				}
				if (num < minimapCamera.orthographicSize * 0.95f)
				{
					value.gameObject.SetActive(false);
					break;
				}
				Vector3 vector = VectorExtensions.XZVector(value.target.transform.position - base.transform.position);
				float y = 0f - Mathf.Atan2(vector.z, vector.x) * 57.29578f + 90f;
				value.transform.rotation = Quaternion.Euler(90f, y, 0f);
				value.transform.position = base.transform.position + vector.normalized * minimapCamera.orthographicSize * 0.8f + Vector3.down * 20f;
			}
		}

		private void UpdateEnemyMinimapIcons()
		{
			foreach (KeyValuePair<Enemy, GameObject> item in enemyIconDictionary)
			{
				Enemy key = item.Key;
				GameObject value = item.Value;
				if (!(value == null) && !(key == null))
				{
					value.transform.position = key.renderer.transform.position;
				}
			}
		}

		private void TrySpotBossSpawner()
		{
			if (!(bossSpawner == null))
			{
				float num = Vector3.Distance(VectorExtensions.XZVector(MyPlayer.Instance.transform.position), VectorExtensions.XZVector(bossSpawner.transform.position));
				if (!bossSpotted && num < minimapCamera.orthographicSize)
				{
					AddArrow(bossSpawner.transform, bossColor);
					bossSpotted = true;
				}
			}
		}

		public void AddArrow(Transform target, Color color)
		{
			MinimapArrow component = UnityEngine.Object.Instantiate(arrowPrefab).GetComponent<MinimapArrow>();
			component.Set(target, color);
			component.transform.SetParent(null);
			component.gameObject.SetActive(true);
			arrowDict.Add(target, component);
		}

		public void RemoveArrow(Transform transform)
		{
			if (arrowDict.ContainsKey(transform))
			{
				UnityEngine.Object.Destroy(arrowDict[transform].gameObject);
				arrowDict.Remove(transform);
			}
		}

		public void AddEnemyMinimapIcon(Enemy enemy, Material iconMaterial, float sizeMultiplier)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(enemyIconPrefab);
			gameObject.GetComponent<MeshRenderer>().material = iconMaterial;
			gameObject.transform.SetParent(null);
			gameObject.SetActive(true);
			gameObject.transform.localScale *= sizeMultiplier;
			enemyIconDictionary.Add(enemy, gameObject);
		}

		public void RemoveEnemyMinimapIcon(Enemy enemy)
		{
			if (enemyIconDictionary.ContainsKey(enemy))
			{
				UnityEngine.Object.Destroy(enemyIconDictionary[enemy]);
				enemyIconDictionary.Remove(enemy);
			}
		}

		private void OnBossSpawnerInteract()
		{
			RemoveArrow(bossSpawner.transform);
		}

		private void OnBossSpawnerCompleted(bool openedPortal)
		{
			if (openedPortal)
			{
				AddArrow(bossSpawner.transform, portalColor);
			}
		}

		public MinimapCamera()
		{
			staticOrientation = true;
			staticRotation = new Vector3(90f, 0f, 0f);
			bossColor = MyColorUtility.GetHexToColor("#ff0000");
			portalColor = MyColorUtility.GetHexToColor("#00a2ff");
			arrowDict = new Dictionary<Transform, MinimapArrow>();
			enemyIconDictionary = new Dictionary<Enemy, GameObject>();
		}
	}
}
