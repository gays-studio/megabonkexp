using System;
using System.Collections.Generic;
using Actors.Enemies;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Audio.Music;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using MilkShake;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class GraveyardBossRoom : MonoBehaviour
{
	private enum ELavaState
	{
		Idle = 0,
		Rising = 1,
		UpIdle = 2,
		Lowering = 3
	}

	public Transform playerTeleportTransform;

	public Transform bossSpawnTransform;

	public InteractableGhostBossLeave interactableGhostBossLeave;

	private Enemy bossEnemy;

	private float spawnBossAtTime;

	public Light directionalLight;

	public AegisRenderer bossShields;

	public MusicTrack musicTrackBoss;

	private float timer;

	private static float darknessLightIntensityMultiplier = 1f;

	public static bool isPlayerInsideLight;

	public static Action A_BossDied;

	public BossLamp[] lamps;

	private int lampCount;

	private float lightDropFromLamps = 0.4f;

	private float currentLightIntensity;

	private float defaultLightIntensity;

	private Color defaultAmbientLight;

	private float bossDeadGracePeriod = 10f;

	private float bossDeadAtTime;

	public bool isBossDefeated;

	private float bdLightFadeDuration = 4f;

	private float bdLightStartFadeDelay = 0.25f;

	private float bdLightStartIntensity;

	private float bdLightIntensity;

	private float openGateDelay = 3f;

	private bool hasOpenedGate;

	public GraveyardBossMetalGate metalGate;

	private bool hasUsedDamageOtherThanLamps;

	public Transform lava;

	public Transform risingObjects;

	public Transform pillars;

	public AudioSource sfxRumble;

	public ShakePreset rumbleShake;

	private float lavaInterval = 30f;

	private float lavaDuration = 25f;

	private float lavaRiseTime = 4f;

	private float lavaStartTime;

	private float lavaEndTime;

	private float lavaRiseTimer;

	private Vector3 risingObjectsPositionDefault;

	private Vector3 risingObjectsPositionUp;

	private Vector3 lavaPosDefault;

	private Vector3 lavaPosUp;

	private Vector3 pillarsPosDefault;

	private Vector3 pillarsPosUp;

	private ELavaState lavaState;

	public bool isFightingBoss { get; private set; }

	public bool hasSpawnedBoss { get; private set; }

	private void Awake()
	{
		BossLamp.A_Activate = (Action)Delegate.Combine(BossLamp.A_Activate, new Action(LampActivate));
		BossLamp.A_Deactivate = (Action)Delegate.Combine(BossLamp.A_Deactivate, new Action(LampDeactivate));
		Enemy.A_EnemyReleasedFromPool = (Action<Enemy>)Delegate.Combine(Enemy.A_EnemyReleasedFromPool, new Action<Enemy>(OnEnemyReleased));
		Enemy.A_EnemyDied = (Action<Enemy, DamageContainer>)Delegate.Combine(Enemy.A_EnemyDied, new Action<Enemy, DamageContainer>(OnEnemyDied));
		GhostKingAttackDarkness.A_LightIntensity = (Action<float>)Delegate.Combine(GhostKingAttackDarkness.A_LightIntensity, new Action<float>(OnLightIntensityChangeFromDarknessAttack));
		GhostKingAttackDarkness.A_DarknessAttackSetEnemyTarget = (Action)Delegate.Combine(GhostKingAttackDarkness.A_DarknessAttackSetEnemyTarget, new Action(DarknessAttackStarted));
		GhostKingAttackDarkness.A_Explode = (Action)Delegate.Combine(GhostKingAttackDarkness.A_Explode, new Action(DarknessExplosion));
		Enemy.A_Damage = (Action<Enemy, DamageContainer>)Delegate.Combine(Enemy.A_Damage, new Action<Enemy, DamageContainer>(OnEnemyDamage));
	}

	private void OnDestroy()
	{
		BossLamp.A_Activate = (Action)Delegate.Remove(BossLamp.A_Activate, new Action(LampActivate));
		BossLamp.A_Deactivate = (Action)Delegate.Remove(BossLamp.A_Deactivate, new Action(LampDeactivate));
		Enemy.A_EnemyReleasedFromPool = (Action<Enemy>)Delegate.Remove(Enemy.A_EnemyReleasedFromPool, new Action<Enemy>(OnEnemyReleased));
		Enemy.A_EnemyDied = (Action<Enemy, DamageContainer>)Delegate.Remove(Enemy.A_EnemyDied, new Action<Enemy, DamageContainer>(OnEnemyDied));
		GhostKingAttackDarkness.A_LightIntensity = (Action<float>)Delegate.Remove(GhostKingAttackDarkness.A_LightIntensity, new Action<float>(OnLightIntensityChangeFromDarknessAttack));
		GhostKingAttackDarkness.A_DarknessAttackSetEnemyTarget = (Action)Delegate.Remove(GhostKingAttackDarkness.A_DarknessAttackSetEnemyTarget, new Action(DarknessAttackStarted));
		GhostKingAttackDarkness.A_Explode = (Action)Delegate.Remove(GhostKingAttackDarkness.A_Explode, new Action(DarknessExplosion));
		Enemy.A_Damage = (Action<Enemy, DamageContainer>)Delegate.Remove(Enemy.A_Damage, new Action<Enemy, DamageContainer>(OnEnemyDamage));
	}

	private void Start()
	{
	}

	private void LampActivate()
	{
		lampCount++;
		RefreshLighting();
		RefreshBossArmor();
	}

	private void LampDeactivate()
	{
		lampCount--;
		RefreshLighting();
		RefreshBossArmor();
	}

	private void RefreshBossArmor()
	{
		if (!(bossEnemy == null))
		{
			float newArmor = lampCount switch
			{
				0 => 0.99f,
				1 => 0.95f,
				2 => 0.8f,
				3 => 0.6f,
				4 => 0f,
				_ => 0.98f,
			};
			int num = lamps.Length;
			bossEnemy.SetArmor(newArmor, num - lampCount, num);
			bossShields.SetAmount(num - lampCount);
		}
	}

	private void RefreshLighting()
	{
		currentLightIntensity = (float)lampCount / (float)lamps.Length;
		currentLightIntensity = (1f - lightDropFromLamps + currentLightIntensity * lightDropFromLamps) * darknessLightIntensityMultiplier;
		if (isBossDefeated)
		{
			currentLightIntensity = bdLightIntensity * darknessLightIntensityMultiplier;
		}
		directionalLight.intensity = currentLightIntensity * defaultLightIntensity;
		RenderSettings.ambientLight = Color.Lerp(Color.black, defaultAmbientLight, currentLightIntensity);
		RenderSettings.fogColor = Color.Lerp(Color.black, MapController.currentStage.fogColor, currentLightIntensity);
	}

	public void Activate()
	{
		base.gameObject.SetActive(value: true);
		isFightingBoss = true;
		isPlayerInsideLight = false;
		darknessLightIntensityMultiplier = 1f;
		defaultLightIntensity = MapController.currentStage.lightIntensity;
		defaultAmbientLight = MapController.currentStage.ambienceColor;
		MyTime.StartCryptBoss();
		FindNextLavaRise();
		RefreshLighting();
		risingObjectsPositionDefault = risingObjects.position;
		risingObjectsPositionUp = risingObjectsPositionDefault + new Vector3(0f, 13f, 0f);
		lavaPosDefault = lava.position;
		lavaPosUp = lavaPosDefault + new Vector3(0f, 13f, 0f);
		pillarsPosDefault = pillars.position;
		pillarsPosUp = pillarsPosDefault + new Vector3(0f, 13f, 0f);
		spawnBossAtTime = MyTime.time + 3f;
	}

	private void BossFightOver()
	{
		if (isBossDefeated)
		{
			return;
		}
		isFightingBoss = false;
		bossEnemy = null;
		isBossDefeated = true;
		bossDeadAtTime = MyTime.time;
		foreach (KeyValuePair<uint, Enemy> enemy in EnemyManager.Instance.enemies)
		{
			enemy.Value.Kill();
		}
		bdLightStartIntensity = currentLightIntensity;
		darknessLightIntensityMultiplier = 1f;
		interactableGhostBossLeave.OpenDoor();
		InteractableBossSpawner.A_BossDefeated?.Invoke(obj: false);
	}

	private void PostBossDeadUpdate()
	{
		if (!isBossDefeated)
		{
			return;
		}
		float num = MyTime.time - bossDeadAtTime;
		if (num >= bdLightStartFadeDelay && bdLightIntensity < 1f)
		{
			float t = Easing.InOutQuad(Mathf.Clamp01((num - bdLightStartFadeDelay) / bdLightFadeDuration));
			bdLightIntensity = Mathf.Lerp(bdLightStartIntensity, 1f, t);
			RefreshLighting();
		}
		if (num >= openGateDelay && !hasOpenedGate)
		{
			hasOpenedGate = true;
			metalGate.Open();
		}
	}

	private void Update()
	{
		timer += MyTime.deltaTime;
		CheckSpawnBoss();
		UpdateLava();
		UpdateShields();
		PostBossDeadUpdate();
	}

	private void FixedUpdate()
	{
		CheckIfBossDead();
		isPlayerInsideLight = false;
		BossLamp[] array = lamps;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].HasPlayer())
			{
				isPlayerInsideLight = true;
				break;
			}
		}
	}

	private void CheckIfBossDead()
	{
		if (!isBossDefeated && hasSpawnedBoss && bossEnemy != null && bossEnemy.IsDead())
		{
			BossFightOver();
		}
	}

	private void UpdateShields()
	{
		if (bossEnemy != null)
		{
			if (!bossShields.transform.parent.gameObject.activeSelf)
			{
				bossShields.transform.parent.gameObject.SetActive(value: true);
			}
			bossShields.transform.parent.position = bossEnemy.GetFeetPosition();
			bossShields.transform.parent.Rotate(Vector3.up, 2f);
		}
		else if (bossShields.transform.parent.gameObject.activeSelf)
		{
			bossShields.transform.parent.gameObject.SetActive(value: false);
		}
	}

	private void CheckSpawnBoss()
	{
		if (!hasSpawnedBoss && isFightingBoss && MyTime.time >= spawnBossAtTime)
		{
			hasSpawnedBoss = true;
			bossEnemy = EnemyManager.Instance.SpawnBoss(EEnemy.GhostKing, 0, EEnemyFlag.StageBoss, bossSpawnTransform.position);
			RefreshBossArmor();
			BossLamp[] array = lamps;
			foreach (BossLamp bossLamp in array)
			{
				Physics.IgnoreCollision(bossEnemy.collider, bossLamp.GetComponent<Collider>(), ignore: true);
			}
			MusicController.Instance.PlayMusicTrack(musicTrackBoss);
			UiManager.Instance.objective.OnBossSpawned();
		}
	}

	private void OnEnemyReleased(Enemy enemy)
	{
		if (!(enemy != bossEnemy))
		{
			BossFightOver();
		}
	}

	private void OnEnemyDied(Enemy enemy, DamageContainer dc)
	{
		if (!(enemy != bossEnemy) && enemy.enemyData.enemyName == EEnemy.GhostKing)
		{
			A_BossDied?.Invoke();
		}
	}

	private void OnLightIntensityChangeFromDarknessAttack(float i)
	{
		if (!isBossDefeated)
		{
			darknessLightIntensityMultiplier = i;
			RefreshLighting();
		}
	}

	private void DarknessAttackStarted()
	{
		bossEnemy.FollowTarget(bossSpawnTransform);
	}

	private void DarknessExplosion()
	{
		BossLamp[] array = lamps;
		foreach (BossLamp bossLamp in array)
		{
			if (!bossLamp.HasPlayer())
			{
				bossLamp.Deactivate();
			}
		}
	}

	public static bool IsDarknessAttack()
	{
		return darknessLightIntensityMultiplier < 1f;
	}

	public static float GetDarknessIntensityMultiplier()
	{
		return darknessLightIntensityMultiplier;
	}

	private void OnEnemyDamage(Enemy enemy, DamageContainer dc)
	{
		if (dc.damageSource != "Unkown")
		{
			hasUsedDamageOtherThanLamps = true;
		}
	}

	private void OnDisable()
	{
		if (isBossDefeated && !(directionalLight == null))
		{
			directionalLight.intensity = defaultLightIntensity;
			RenderSettings.ambientLight = defaultAmbientLight;
			RenderSettings.fogColor = MapController.currentStage.fogColor;
		}
	}

	private void FindNextLavaRise()
	{
		lavaStartTime = MyTime.time + lavaInterval;
		lavaEndTime = lavaStartTime + lavaDuration;
	}

	private void UpdateLava()
	{
		if (isBossDefeated)
		{
			if (lavaState == ELavaState.Idle)
			{
				return;
			}
			if (lavaState == ELavaState.UpIdle)
			{
				lavaState = ELavaState.Lowering;
				lavaRiseTimer = 0f;
				PlayerCamera.Instance.shaker.Shake(rumbleShake);
				sfxRumble.Play();
			}
		}
		if (lavaState == ELavaState.Idle && MyTime.time >= lavaStartTime)
		{
			lavaState = ELavaState.Rising;
			lavaRiseTimer = 0f;
			PlayerCamera.Instance.shaker.Shake(rumbleShake);
			sfxRumble.Play();
		}
		if (lavaState == ELavaState.UpIdle && MyTime.time >= lavaEndTime)
		{
			lavaState = ELavaState.Lowering;
			lavaRiseTimer = 0f;
			PlayerCamera.Instance.shaker.Shake(rumbleShake);
			sfxRumble.Play();
		}
		if (lavaState == ELavaState.Rising)
		{
			lavaRiseTimer += MyTime.deltaTime;
			float t = Easing.InOutQuad(Mathf.Clamp01(lavaRiseTimer / lavaRiseTime));
			float t2 = Easing.InOutQuad(Mathf.Clamp01((lavaRiseTimer - 3f) / lavaRiseTime));
			float num = Easing.InOutQuad(Mathf.Clamp01((lavaRiseTimer - 4.5f) / lavaRiseTime));
			risingObjects.transform.position = Vector3.Lerp(risingObjectsPositionDefault, risingObjectsPositionUp, t);
			lava.transform.position = Vector3.Lerp(lavaPosDefault, lavaPosUp, t2);
			pillars.transform.position = Vector3.Lerp(pillarsPosDefault, pillarsPosUp, num);
			if (num >= 1f)
			{
				lavaState = ELavaState.UpIdle;
			}
		}
		else if (lavaState == ELavaState.Lowering)
		{
			lavaRiseTimer += MyTime.deltaTime;
			float t3 = Easing.InOutQuad(Mathf.Clamp01(lavaRiseTimer / lavaRiseTime));
			float t4 = Easing.InOutQuad(Mathf.Clamp01((lavaRiseTimer - 2f) / lavaRiseTime));
			float num2 = Easing.InOutQuad(Mathf.Clamp01((lavaRiseTimer - 3.5f) / lavaRiseTime));
			risingObjects.transform.position = Vector3.Lerp(risingObjectsPositionUp, risingObjectsPositionDefault, num2);
			lava.transform.position = Vector3.Lerp(lavaPosUp, lavaPosDefault, t3);
			pillars.transform.position = Vector3.Lerp(pillarsPosUp, pillarsPosDefault, t4);
			if (num2 >= 1f)
			{
				lavaState = ELavaState.Idle;
				FindNextLavaRise();
			}
		}
	}
}
