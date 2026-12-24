using System;
using System.Collections;
using System.Collections.Generic;
using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class GameManager : MonoBehaviour
{
	public LayerMask whatIsGround;

	public LayerMask whatIsProjectileRaycast;

	public LayerMask whatIsEnemy;

	public LayerMask whatIsObjects;

	public LayerMask whatIsPlayer;

	public LayerMask whatIsGroundAndObjects;

	public LayerMask whatIsCameraCollision;

	public LayerMask whatIsBlockingRails;

	public LayerMask whatIsProjectileObstruction;

	private float gameTimer;

	public static GameManager Instance;

	public static Action A_StageStarted;

	public static Action A_RunStarted;

	public static Action A_GameOver;

	public MyPlayer player;

	public PlayerCamera playerCamera;

	public UiManager uiManager;

	public int bossCurses;

	private bool inited;

	private bool hasSetMapDifficulty;

	private float nextGetStageTime;

	private float getMaxStageTimeInterval = 0.1f;

	private float lastFoundStageTime;

	public static Action A_DungeonStarted;

	public static Action A_DungeonEnded;

	private bool isPlaying;

	public bool cutscene;

	public bool isGameOver { get; private set; }

	public bool isCrypt { get; private set; }

	public bool isDungeonTimerStarted { get; private set; }

	public float dungeonTimeToComplete { get; private set; }

	public bool isDungeonOvertime { get; private set; }

	public int cryptIndex { get; private set; } = -1;

	private void Awake()
	{
		TryInit();
	}

	private void TryInit()
	{
		if (inited)
		{
			return;
		}
		inited = true;
		if (Instance != null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		Instance = this;
		PlayerHealth.A_Died = (Action)Delegate.Combine(PlayerHealth.A_Died, new Action(OnDied));
		EnemyManager.A_StageBossDied = (Action)Delegate.Combine(EnemyManager.A_StageBossDied, new Action(OnStageBossDied));
		MyPlayer.A_PlayerInventoryInitialized = (Action<PlayerInventory>)Delegate.Combine(MyPlayer.A_PlayerInventoryInitialized, new Action<PlayerInventory>(OnPlayerInit));
		if (MyPlayer.Instance != null && MyPlayer.Instance.hasStarted)
		{
			OnPlayerInit(MyPlayer.Instance.inventory);
		}
	}

	private void OnPlayerInit(PlayerInventory inventory)
	{
		if (!hasSetMapDifficulty)
		{
			hasSetMapDifficulty = true;
			if (MapController.currentMap.eMap == EMap.Graveyard)
			{
				inventory.statInventory.ChangeStat(new StatModifier
				{
					modification = 1.5f,
					stat = EStat.EnemyScalingMultiplier,
					modifyType = EStatModifyType.Multiplication
				}, permanent: true, 0f, addToShrineLog: true);
			}
		}
	}

	public void CreateInstances()
	{
		TryInit();
		player.TryInit();
		playerCamera.TryInit();
		uiManager.TryInit();
	}

	public float GetStageTimeMax()
	{
		if (MyTime.time < nextGetStageTime)
		{
			return lastFoundStageTime;
		}
		nextGetStageTime = MyTime.time + getMaxStageTimeInterval;
		if (EnemyManager.Instance?.summonerController == null)
		{
			return MapController.currentStage.stageTimeline.GetStageTime();
		}
		float num = EnemyManager.Instance.summonerController.GetStageTimeMax();
		if (ChallengesTracker.HasChallengeModifier("speedrun"))
		{
			ChallengeModifier[] challengeModifiers = ChallengesTracker.challengeModifiers;
			foreach (ChallengeModifier challengeModifier in challengeModifiers)
			{
				if (challengeModifier.internalName == "speedrun")
				{
					ChallengeModifierSpeedrun challengeModifierSpeedrun = (ChallengeModifierSpeedrun)challengeModifier;
					num = Mathf.Min(num, challengeModifierSpeedrun.timeLeftOnStage);
				}
			}
		}
		lastFoundStageTime = num;
		return num;
	}

	private void Start()
	{
		FinalFightController.isFightingFinalBoss = false;
		A_StageStarted?.Invoke();
		if (MapController.IsFirstStage())
		{
			A_RunStarted?.Invoke();
		}
	}

	private void OnDestroy()
	{
		ResumeEnemyGroundCollision();
		PlayerHealth.A_Died = (Action)Delegate.Remove(PlayerHealth.A_Died, new Action(OnDied));
		EnemyManager.A_StageBossDied = (Action)Delegate.Remove(EnemyManager.A_StageBossDied, new Action(OnStageBossDied));
		MyPlayer.A_PlayerInventoryInitialized = (Action<PlayerInventory>)Delegate.Remove(MyPlayer.A_PlayerInventoryInitialized, new Action<PlayerInventory>(OnPlayerInit));
	}

	private void Update()
	{
		if (isPlaying && !(GetPlayer() == null))
		{
			gameTimer += MyTime.deltaTime;
			if (isCrypt && !isDungeonOvertime && MyTime.cryptTimer > dungeonTimeToComplete)
			{
				StartDungeonOvertime();
			}
		}
	}

	public PlayerMovement GetPlayerMovement()
	{
		if (PlayerMovement.Instance == null)
		{
			return null;
		}
		return PlayerMovement.Instance;
	}

	public MyPlayer GetPlayer()
	{
		if (MyPlayer.Instance == null)
		{
			return null;
		}
		return MyPlayer.Instance;
	}

	public float GetAliveTime()
	{
		return gameTimer;
	}

	public PlayerInventory GetPlayerInventory()
	{
		if (GetPlayer() == null)
		{
			return null;
		}
		return GetPlayer().inventory;
	}

	private void OnDied()
	{
		isGameOver = true;
		A_GameOver?.Invoke();
		StartCoroutine(DoDeathAnimation());
	}

	public void OnTeleportAway()
	{
		isGameOver = true;
		A_GameOver?.Invoke();
	}

	private IEnumerator DoDeathAnimation()
	{
		Instance.cutscene = true;
		yield return new WaitForSeconds(0.1f);
		MyPlayer.Instance.playerRenderer.ResetMaterial();
		MyTime.Pause();
		PlayerCamera.Instance.DeathCamera();
		UiManager.Instance.deathScreen.PlayAudio();
		float animationTime = 2f;
		float time = 0f;
		Transform playerTransform = MyPlayer.Instance.transform;
		Vector3 rotationPoint = MyPlayer.Instance.playerMovement.GetRbFeetPosition() + Vector3.up * 0.2f;
		Vector3 rotationAxis = MyPlayer.Instance.playerRenderer.transform.forward;
		Vector3 position = playerTransform.position;
		Quaternion initialRotation = playerTransform.rotation;
		Vector3 radiusVector = position - rotationPoint;
		while (time < 1f)
		{
			time = Mathf.Min(time + Time.deltaTime / animationTime, 1f);
			float angle = Mathf.Lerp(0f, 90f, Easing.InPower(time, 5));
			Vector3 vector = Quaternion.AngleAxis(angle, rotationAxis) * radiusVector;
			playerTransform.position = rotationPoint + vector;
			playerTransform.rotation = initialRotation * Quaternion.AngleAxis(angle, rotationAxis);
			yield return null;
		}
		UiManager.Instance.deathScreen.StartDeathScreen();
	}

	public bool IsFinalSwarm()
	{
		if (EnemyManager.Instance == null)
		{
			return false;
		}
		return EnemyManager.Instance.IsFinalSwarm();
	}

	public void StartDungeon(float timeToComplete)
	{
		cryptIndex++;
		isCrypt = true;
		isDungeonOvertime = false;
		dungeonTimeToComplete = timeToComplete;
		MyTime.cryptTimer = 0f;
		if (ChallengesTracker.HasChallengeModifier("crypt"))
		{
			ChallengeData currentChallenge = ChallengesTracker.GetCurrentChallenge();
			if (currentChallenge != null)
			{
				dungeonTimeToComplete = currentChallenge.targetValue;
			}
		}
		Physics.IgnoreLayerCollision(LayerMask.NameToLayer("Enemy"), LayerMask.NameToLayer("Ground"), ignore: true);
		Physics.IgnoreLayerCollision(LayerMask.NameToLayer("Enemy"), LayerMask.NameToLayer("Object"), ignore: true);
		A_DungeonStarted?.Invoke();
	}

	public void StopDungeon()
	{
		isCrypt = false;
		isDungeonOvertime = false;
		foreach (KeyValuePair<uint, Enemy> enemy in EnemyManager.Instance.enemies)
		{
			if (!(enemy.Value == null) && !enemy.Value.IsDead())
			{
				enemy.Value.ReleaseToPoolNextFrame();
			}
		}
		ResumeEnemyGroundCollision();
		A_DungeonEnded?.Invoke();
	}

	public void StartDungeonTimer()
	{
		if (!isDungeonTimerStarted)
		{
			isDungeonTimerStarted = true;
		}
	}

	private void ResumeEnemyGroundCollision()
	{
		Physics.IgnoreLayerCollision(LayerMask.NameToLayer("Enemy"), LayerMask.NameToLayer("Ground"), ignore: false);
		Physics.IgnoreLayerCollision(LayerMask.NameToLayer("Enemy"), LayerMask.NameToLayer("Object"), ignore: false);
	}

	private void StartDungeonOvertime()
	{
		if (!isDungeonOvertime)
		{
			isDungeonOvertime = true;
			uiManager.alertUi.SetAlertTimesUp();
			Vector3 enemySpawnPositionAroundPoint = SpawnPositions.GetEnemySpawnPositionAroundPoint(MyPlayer.Instance.transform.position, 5f, 10f, 100, onlyGround: false, 999f);
			EnemyManager.Instance.SpawnBoss(EEnemy.GhostInvincible, 0, EEnemyFlag.Boss, enemySpawnPositionAroundPoint);
		}
	}

	public static float GetViewDistance()
	{
		return 50f;
	}

	public static float GetViewDistanceSqr()
	{
		return 2500f;
	}

	public static float GetEnemyTeleportDistance()
	{
		return 75f;
	}

	public static float GetEnemyTeleportDistanceSqr()
	{
		return 5625f;
	}

	public bool IsTimeFreeze()
	{
		if (MyPlayer.Instance?.inventory == null)
		{
			return false;
		}
		return MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.TimeFreeze);
	}

	public bool IsPlaying()
	{
		return isPlaying;
	}

	public bool IsFinalBossDead()
	{
		if (!MapController.IsFinalBossStage())
		{
			return false;
		}
		return EnemyManager.Instance.stageBossIsDead;
	}

	public void StartPlaying()
	{
		isPlaying = true;
	}

	public bool HasEnteredBossRoom()
	{
		if (RsgController.Instance?.roomBoss != null)
		{
			return RsgController.Instance.roomBoss.hasSpawnedBoss;
		}
		return false;
	}

	private void OnStageBossDied()
	{
		if (!MapController.IsFinalBossStage())
		{
			return;
		}
		foreach (Enemy value in EnemyManager.Instance.enemies.Values)
		{
			value.EnemyDied(null);
		}
	}
}
