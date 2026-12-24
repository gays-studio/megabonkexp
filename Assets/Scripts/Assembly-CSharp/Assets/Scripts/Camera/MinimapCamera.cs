using System;
using System.Collections.Generic;
using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;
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
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E6145) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		private void OnDestroy()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22E666A) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnEnemySpawn(Enemy enemy)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E6954) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnEnemyDied(Enemy enemy)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E6AE6) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void TryFindBossSpawner()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E64DB) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void Update()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E6E1B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void StaticOrientation()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E7188) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void DynamicOrientation()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E7244) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void UpdateArrows()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E7627) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		private void UpdateEnemyMinimapIcons()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E7FB4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void TrySpotBossSpawner()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E73C5) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public void AddArrow(Transform target, Color color)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E6A01) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public void RemoveArrow(Transform transform)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E6BD8) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public void AddEnemyMinimapIcon(Enemy enemy, Material iconMaterial, float sizeMultiplier)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E82B3) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public void RemoveEnemyMinimapIcon(Enemy enemy)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E6CD8) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		private void OnBossSpawnerInteract()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E838B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnBossSpawnerCompleted(bool openedPortal)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E83B4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public MinimapCamera()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22E845B) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
