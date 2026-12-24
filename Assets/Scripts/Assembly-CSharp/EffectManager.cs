using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Actors.Enemies;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.MapGeneration;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using Inventory__Items__Pickups;
using UnityEngine;
using Utility;

public class EffectManager : MonoBehaviour
{
	public GameObject nukePickup;

	public GameObject magnetPickup;

	public GameObject hastePickup;

	public GameObject ragePickup;

	public GameObject shieldPickup;

	public GameObject stonksPickup;

	public GameObject healthPickup;

	public GameObject playerDamage;

	public GameObject playerLandHard;

	public GameObject smokeHit;

	public GameObject goldSkeletonBreakEffect;

	public GameObject xpSkeletonBreakEffect;

	public GameObject pickupOrbFx;

	public GameObject chestPickup;

	public GameObject chestDiscard;

	public GameObject openChestNormal;

	public GameObject openChestGhost;

	public GameObject wuiFreeChest;

	public GameObject magnetFx;

	public GameObject electricPlugFx;

	public GameObject bananaQuest;

	public GameObject luckTomeQuest;

	public GameObject shotgunQuest;

	public GameObject katanaQuest;

	public GameObject campfire;

	public GameObject banishFx;

	public GameObject stealItemWui;

	public GameObject giveItemWui;

	public GameObject mirrorFx;

	public GameObject zapEffect;

	public GameObject desertStormFx;

	public GameObject tornado;

	public GameObject tumbleweed;

	public GameObject monkeCage;

	public GameObject monkeCageKey;

	public GameObject bushQuest;

	public GameObject banditQuest;

	public GameObject boomboxQuest;

	public GameObject presentQuest;

	public GameObject frogQuest1;

	public GameObject frogQuest2;

	public GameObject frogQuest3;

	public GameObject blindSphere;

	public GameObject floorIsLava;

	public GameObject gloveLightning;

	public GameObject glovePoison;

	public GameObject gloveBlood;

	public GameObject gloveCurse;

	public GameObject glovePower;

	public GameObject[] desertGraves;

	public GameObject lanternExplosion;

	public GameObject enemyHpBar;

	private List<EffectStat> effectStatsQueue;

	public static EffectManager Instance;

	private EffectPlayer playerDamageFx;

	private float nextBloodTimeReady;

	private float bloodCooldown = 0.1f;

	private string critText = "CRIT!";

	private string megaCritText = "MEGACRIT!";

	public HashSet<Enemy> currentlyExplodingEnemy = new HashSet<Enemy>();

	private AttackHit attackHit;

	private static readonly Dictionary<EWeapon, string> weaponNamesCache = Enum.GetValues(typeof(EWeapon)).Cast<EWeapon>().ToDictionary((EWeapon w) => w, (EWeapon w) => w.ToString());

	public GameObject americanExplosionEffect;

	public GameObject americanExplosionEffectStart;

	private float baseChestDropChance = 0.0005f;

	private float lastChestAtTime;

	private EffectPlayer electricPlugEffect;

	private EffectPlayer activeMirrorFx;

	private EffectPlayer activeZapFx;

	private DesertStorm desertStorm;

	public GameObject spawnedLuckTomeObject;

	public GameObject spawnedShotgunObject;

	public GameObject spawnedKatanaObject;

	private Dictionary<GameObject, ItemProjectile> activeGhostProjectiles = new Dictionary<GameObject, ItemProjectile>();

	private bool hasSpawnedFirstEliteChest;

	private void Awake()
	{
		if (Instance != null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		Instance = this;
		Pickup.A_PickupTriggered = (Action<Pickup>)Delegate.Combine(Pickup.A_PickupTriggered, new Action<Pickup>(OnPickup));
		PlayerHealth.A_TakeDamage = (Action<PlayerHealth, DamageContainer, bool>)Delegate.Combine(PlayerHealth.A_TakeDamage, new Action<PlayerHealth, DamageContainer, bool>(OnDamage));
		PlayerHealth.A_Heal = (Action<PlayerHealth, float, bool>)Delegate.Combine(PlayerHealth.A_Heal, new Action<PlayerHealth, float, bool>(OnHeal));
		Enemy.A_EnemyDied = (Action<Enemy, DamageContainer>)Delegate.Combine(Enemy.A_EnemyDied, new Action<Enemy, DamageContainer>(OnEnemyDied));
		Enemy.A_Damage = (Action<Enemy, DamageContainer>)Delegate.Combine(Enemy.A_Damage, new Action<Enemy, DamageContainer>(OnEnemyDamage));
		ItemInventory.A_ItemRemoved = (Action<EItem, bool>)Delegate.Combine(ItemInventory.A_ItemRemoved, new Action<EItem, bool>(OnItemRemoved));
		ItemInventory.A_ItemAdded = (Action<EItem>)Delegate.Combine(ItemInventory.A_ItemAdded, new Action<EItem>(OnItemAdded));
		MapGenerationController.A_GenerationComplete = (Action)Delegate.Combine(MapGenerationController.A_GenerationComplete, new Action(OnMapGenerationComplete));
		effectStatsQueue = new List<EffectStat>();
	}

	public void PlayerLandHard()
	{
		UnityEngine.Object.Instantiate(playerLandHard, GameManager.Instance.GetPlayerMovement().GetRbFeetPosition(), Quaternion.identity);
	}

	private void OnDamage(PlayerHealth ph, DamageContainer dc, bool shieldDamage)
	{
		Color color = (shieldDamage ? Color.cyan : Color.red);
		if (dc.element == EElement.Bleed)
		{
			color = MyColorUtility.bleedColor;
		}
		if (dc.damageEffect == EDamageEffect.Poison)
		{
			color = MyColorUtility.poisonColor;
		}
		Vector3 vector = -dc.direction;
		if (vector == Vector3.zero)
		{
			vector = Vector3.forward;
		}
		if (playerDamageFx == null)
		{
			playerDamageFx = UnityEngine.Object.Instantiate(playerDamage, GameManager.Instance.GetPlayer().transform.position, Quaternion.LookRotation(vector)).GetComponent<EffectPlayer>();
		}
		if (MyTime.time >= nextBloodTimeReady)
		{
			nextBloodTimeReady = MyTime.time + bloodCooldown;
			playerDamageFx.transform.position = MyPlayer.Instance.transform.position;
			playerDamageFx.transform.rotation = Quaternion.LookRotation(vector);
			playerDamageFx.Play();
		}
		if (SaveManager.Instance.config.cfVisualsSettings.damage_numbers == 1)
		{
			PopupText("-" + (int)dc.damage, color, MyPlayer.Instance.transform.position + Vector3.up, 20);
		}
	}

	public void NewDamageNumbers(DamageContainer dc, Enemy enemy)
	{
		if (SaveManager.Instance.config.cfVisualsSettings.damage_numbers != 0)
		{
			PopupText(dc.damage, dc.GetColor(), enemy.transform.position + Vector3.up);
			if (dc.damageEffect == EDamageEffect.Megacrit)
			{
				PopupText(megaCritText, MyColorUtility.critMegaColor, enemy.transform.position + Vector3.up * 2f, 20);
			}
			else if (dc.crit)
			{
				PopupText(critText, Color.yellow, enemy.transform.position + Vector3.up * 2f, 16);
			}
		}
	}

	public void PopupText(string text, Color color, Vector3 position, int textSize = 24)
	{
		DamageNumbers damageNumber = PoolManager.Instance.GetDamageNumber();
		if (!(damageNumber == null))
		{
			damageNumber.SetDamage(text, color, position, textSize);
		}
	}

	public void PopupText(float damage, Color color, Vector3 position, int textSize = 24)
	{
		DamageNumbers damageNumber = PoolManager.Instance.GetDamageNumber();
		if (!(damageNumber == null))
		{
			damageNumber.SetDamage(damage, color, position, textSize);
		}
	}

	public void PickupEffect()
	{
		GameObject gameObject = PoolManager.Instance.pickupeffectPool.Get();
		if (!(gameObject == null))
		{
			Vector3 position = GameManager.Instance.GetPlayer().transform.position;
			gameObject.SetActive(value: true);
			gameObject.transform.position = position;
		}
	}

	public void GoldBurstEffect(Vector3 position)
	{
		GameObject gameObject = PoolManager.Instance.goldBurstPool.Get();
		if (!(gameObject == null))
		{
			gameObject.SetActive(value: true);
			gameObject.transform.position = position;
		}
	}

	private void OnEnemyDied(Enemy enemy, DamageContainer deathSource)
	{
		CheckChestSpawn(enemy);
		if (GameManager.Instance.GetPlayerInventory().statusEffects.HasStatusEffect(EStatusEffect.Stonks))
		{
			GoldBurstEffect(enemy.transform.position);
		}
		if (enemy.enemyData.enemyName == EEnemy.GoldenSkeleton)
		{
			int chestPrice = MoneyUtility.GetChestPrice();
			UnityEngine.Object.Instantiate(goldSkeletonBreakEffect, enemy.transform.position, Quaternion.identity);
			MoneyUtility.SpawnMoney(chestPrice / 2, enemy.transform.position);
		}
		else if (enemy.enemyData.enemyName == EEnemy.XpSkeleton)
		{
			int num = XpUtility.XpToNextLevelTotal(MyPlayer.Instance.inventory.playerXp.xp);
			int num2 = Mathf.Min(10, num);
			int value = Mathf.CeilToInt((float)num / (float)num2);
			UnityEngine.Object.Instantiate(xpSkeletonBreakEffect, enemy.transform.position, Quaternion.identity);
			for (int i = 0; i < num2; i++)
			{
				Pickup pickup = PickupManager.Instance.SpawnPickup(EPickup.Xp, enemy.transform.position + Vector3.up, value, useRandomOffsetPosition: true, 0.25f);
				if (pickup != null)
				{
					pickup.StartFollowingPlayer(GameManager.Instance.GetPlayer().transform);
				}
			}
		}
	}

	private void OnEnemyDamage(Enemy enemy, DamageContainer dc)
	{
		if (dc.damageEffect == EDamageEffect.Execute)
		{
			GameObject gameObject = PoolManager.Instance.executePool.Get();
			if (!(gameObject == null))
			{
				gameObject.SetActive(value: true);
				gameObject.transform.position = enemy.transform.position + Vector3.up * 3f;
			}
		}
		else if (dc.damageEffect == EDamageEffect.Bloodmark)
		{
			GameObject gameObject2 = PoolManager.Instance.bloodmarkPool.Get();
			if (!(gameObject2 == null))
			{
				gameObject2.SetActive(value: true);
				gameObject2.transform.position = enemy.GetCenterPosition();
			}
		}
		else if (dc.damageEffect == EDamageEffect.Megacrit || dc.crit)
		{
			GameObject gameObject3 = ((dc.damageEffect != EDamageEffect.Megacrit) ? PoolManager.Instance.critEffectPool.Get() : PoolManager.Instance.megaCritPool.Get());
			if (!(gameObject3 == null))
			{
				gameObject3.SetActive(value: true);
				gameObject3.transform.position = enemy.collider.ClosestPoint(MyPlayer.Instance.transform.position);
				gameObject3.transform.position += (enemy.transform.position - gameObject3.transform.position) * 0.5f;
			}
		}
	}

	public void ExploderEnemy(Enemy enemy)
	{
		StartCoroutine(ExploderDeath(enemy));
	}

	private IEnumerator ExploderDeath(Enemy enemy)
	{
		currentlyExplodingEnemy.Add(enemy);
		enemy.MakeWhite();
		UnityEngine.Object.Instantiate(americanExplosionEffectStart, enemy.GetFeetPosition(), Quaternion.identity);
		float explosionRadius = 8f;
		float inflationTime = 0.75f;
		float timer = 0f;
		float rotationSpeed = ((UnityEngine.Random.Range(0, 2) == 0) ? 400f : (-400f));
		WarningSphere(enemy.GetFeetPosition(), explosionRadius, inflationTime, null);
		Vector3 defaultScale = enemy.transform.localScale;
		Vector3 desiredScale = defaultScale * 1.5f;
		float rotationTimer = 0f;
		while (timer < 1f)
		{
			if (MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.TimeFreeze))
			{
				yield return null;
			}
			timer += MyTime.deltaTime / inflationTime;
			rotationTimer += MyTime.deltaTime;
			if (rotationTimer > 0.1f)
			{
				enemy.transform.Rotate(Vector3.up * rotationTimer * rotationSpeed);
				rotationTimer = 0f;
			}
			enemy.transform.localScale = Vector3.Lerp(defaultScale, desiredScale, timer);
			yield return null;
		}
		CombatExplosion component = UnityEngine.Object.Instantiate(americanExplosionEffect, enemy.transform.position, Quaternion.identity).GetComponent<CombatExplosion>();
		component.radius = explosionRadius;
		component.playerDamage = enemy.enemyData.GetDamage();
		enemy.transform.localScale = defaultScale;
		enemy.ReleaseToPool();
		currentlyExplodingEnemy.Remove(enemy);
	}

	public void OnHeal(PlayerHealth ph, float value, bool isShield)
	{
		if (!isShield)
		{
			PopupText("+" + (int)value, Color.green, MyPlayer.Instance.transform.position + Vector3.up, 18);
		}
	}

	public void EnemyHitEffect(Vector3 hitPos, Vector3 moveDir, bool hitEnemy, string source, GameObject weaponHitEffect, bool useSfx)
	{
		attackHit = PoolManager.Instance.GetProjectileHit(source, weaponHitEffect);
		if (!(attackHit == null))
		{
			attackHit.transform.position = hitPos;
			attackHit.transform.rotation = ((moveDir == Vector3.zero) ? Quaternion.identity : Quaternion.LookRotation(-moveDir));
			attackHit.pool = PoolManager.Instance.projectileHitPools[source];
			attackHit.Play(hitEnemy, useSfx);
		}
	}

	public void EnemyHitEffect(Vector3 hitPos, Vector3 moveDir, bool hitEnemy, EWeapon eWeapon, GameObject weaponHitEffect, bool useSfx)
	{
		EnemyHitEffect(hitPos, moveDir, hitEnemy, weaponNamesCache[eWeapon], weaponHitEffect, useSfx);
	}

	public void SpawnPickupOrb(EPickup ePickup, Vector3 position)
	{
		UnityEngine.Object.Instantiate(pickupOrbFx, position, Quaternion.identity).GetComponent<PickupOrb>().Set(ePickup);
		PickupManager.Instance.CountAdd();
	}

	public CircleWarning WarningSphere(Vector3 position, float radius, float time, Action completeAction)
	{
		GameObject gameObject = PoolManager.Instance.warningSpherePool.Get();
		if (gameObject == null)
		{
			return null;
		}
		gameObject.SetActive(value: true);
		CircleWarning component = gameObject.GetComponent<CircleWarning>();
		component.Set(radius, time, completeAction);
		gameObject.transform.position = position;
		return component;
	}

	public bool WarningTube(Vector3 position, Vector3 dir, float radius, float distance, float time, Action completeAction)
	{
		GameObject gameObject = PoolManager.Instance.warningTubePool.Get();
		if (gameObject == null)
		{
			return false;
		}
		gameObject.SetActive(value: true);
		gameObject.GetComponent<TubeWarning>().Set(radius, distance, time, completeAction);
		gameObject.transform.position = position;
		gameObject.transform.rotation = Quaternion.LookRotation(dir);
		return true;
	}

	private void CheckChestSpawn(Enemy enemy)
	{
		GameObject gameObject = null;
		if (enemy.IsBoss() && !MapController.IsFinalBossStage())
		{
			gameObject = openChestNormal;
		}
		else if (!hasSpawnedFirstEliteChest && enemy.IsElite() && !enemy.IsChallenge() && MapController.IsFirstStage())
		{
			gameObject = openChestNormal;
			hasSpawnedFirstEliteChest = true;
		}
		else if (MyRandom.random.NextDouble() < (double)GetChestDropChance(enemy))
		{
			lastChestAtTime = MyTime.time;
			gameObject = openChestNormal;
		}
		if (!(gameObject == null))
		{
			SpawnChest(gameObject, enemy.GetHeadPosition() + Vector3.up * 2f);
		}
	}

	public void SpawnChest(GameObject chestPrefab, Vector3 pos)
	{
		if (!ChallengesTracker.HasChallengeModifier("no_items"))
		{
			Quaternion rotation = Quaternion.LookRotation(VectorExtensions.XZVector(MyPlayer.Instance.transform.position - pos));
			Vector3 position = RaycastUtility.RayToGround(pos);
			UnityEngine.Object.Instantiate(chestPrefab, position, rotation);
		}
	}

	public void SpawnChestForcePosition(GameObject chestPrefab, Vector3 pos)
	{
		if (!ChallengesTracker.HasChallengeModifier("no_items"))
		{
			Quaternion rotation = Quaternion.LookRotation(VectorExtensions.XZVector(MyPlayer.Instance.transform.position - pos));
			UnityEngine.Object.Instantiate(chestPrefab, pos, rotation);
		}
	}

	private float GetChestDropChance(Enemy enemy)
	{
		float num = baseChestDropChance * PlayerStats.GetStat(EStat.PowerupChance) * GetChestDropTimeMultiplier();
		if (enemy.IsElite())
		{
			num *= 2f;
		}
		return num;
	}

	private float GetChestDropTimeMultiplier()
	{
		float t = Mathf.Clamp01((MyTime.time - lastChestAtTime) / 420f);
		return Mathf.Lerp(0f, 2f, t);
	}

	private void OnItemRemoved(EItem item, bool showEffect)
	{
		if (showEffect)
		{
			UnityEngine.Object.Instantiate(chestPickup, MyPlayer.Instance.transform.position + MyPlayer.Instance.transform.up * 1.5f, Quaternion.identity).GetComponent<ChestItem>().Set(DataManager.Instance.GetItem(item), -1);
		}
	}

	private void OnItemAdded(EItem item)
	{
		UnityEngine.Object.Instantiate(chestPickup, MyPlayer.Instance.transform.position + MyPlayer.Instance.transform.up * 1.5f, Quaternion.identity).GetComponent<ChestItem>().Set(DataManager.Instance.GetItem(item), 1);
	}

	public void BanishItem(UnlockableBase unlockable)
	{
		UnityEngine.Object.Instantiate(banishFx, MyPlayer.Instance.transform.position + MyPlayer.Instance.transform.up * 1.5f, Quaternion.identity).GetComponent<global::BanishItem>().Set(unlockable);
	}

	public void SpawnRockets(int num, float damage, float procCoefficient, string damageSource)
	{
		StartCoroutine(DoSpawnRockets(num, damage, procCoefficient, damageSource));
	}

	private IEnumerator DoSpawnRockets(int num, float damage, float procCoefficient, string damageSource)
	{
		for (int i = 0; i < num; i++)
		{
			while (MyTime.paused)
			{
				yield return null;
			}
			PoolManager.Instance.rocketPool.Get().GetComponent<Rocket>().Set(MyPlayer.Instance.transform.position + Vector3.up * 2f, damage, procCoefficient, null, useGenericPool: true, damageSource);
			yield return new WaitForSeconds(0.07f + (float)MyRandom.random.NextDouble() * 0.07f);
		}
	}

	public void MagnetEffect()
	{
		UnityEngine.Object.Instantiate(magnetFx, MyPlayer.Instance.transform.position, Quaternion.identity).transform.SetParent(MyPlayer.Instance.transform);
	}

	public void ElectricalPlugEffect()
	{
		if (electricPlugEffect == null)
		{
			electricPlugEffect = UnityEngine.Object.Instantiate(electricPlugFx, MyPlayer.Instance.transform).GetComponent<EffectPlayer>();
			electricPlugEffect.transform.localPosition = Vector3.zero;
		}
		else
		{
			electricPlugEffect.Play();
		}
	}

	public void SpawnMirrorFx(Vector3 pos, Vector3 dir, float size)
	{
		if (activeMirrorFx == null)
		{
			activeMirrorFx = UnityEngine.Object.Instantiate(mirrorFx, pos, Quaternion.LookRotation(dir)).GetComponent<EffectPlayer>();
		}
		else
		{
			activeMirrorFx.Play();
		}
		activeMirrorFx.transform.position = pos;
		activeMirrorFx.transform.rotation = Quaternion.LookRotation(dir);
		activeMirrorFx.transform.localScale = Vector3.one * size;
	}

	public void ZapEffect(Vector3 pos)
	{
		if (activeZapFx == null)
		{
			activeZapFx = UnityEngine.Object.Instantiate(zapEffect, pos, Quaternion.identity).GetComponent<EffectPlayer>();
		}
		else
		{
			activeZapFx.Play();
		}
		activeZapFx.transform.position = pos;
	}

	public DesertStorm GetDesertStorm()
	{
		if (desertStorm == null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(desertStormFx);
			gameObject.SetActive(value: false);
			desertStorm = gameObject.GetComponent<DesertStorm>();
		}
		return desertStorm;
	}

	public void SpawnTornadoes(int amount)
	{
		for (int i = 0; i < amount; i++)
		{
			UnityEngine.Object.Instantiate(tornado);
		}
	}

	public void SpawnTumbleWeeds(int amount)
	{
		for (int i = 0; i < amount; i++)
		{
			GameObject gameObject = PoolManager.Instance.tumbleweedPool.Get();
			if (gameObject != null)
			{
				gameObject.SetActive(value: true);
			}
		}
	}

	public void TrySpawnLuckQuest(Vector3 pos)
	{
		if (!(spawnedLuckTomeObject != null))
		{
			spawnedLuckTomeObject = UnityEngine.Object.Instantiate(luckTomeQuest, pos, luckTomeQuest.transform.rotation);
		}
	}

	public void TrySpawnShotgunQuest(Vector3 pos)
	{
		if (!(spawnedShotgunObject != null))
		{
			spawnedShotgunObject = UnityEngine.Object.Instantiate(shotgunQuest, pos, shotgunQuest.transform.rotation);
		}
	}

	public void TrySpawnKatanaQuest(Vector3 pos)
	{
		if (!(spawnedKatanaObject != null))
		{
			spawnedKatanaObject = UnityEngine.Object.Instantiate(katanaQuest, pos, katanaQuest.transform.rotation);
		}
	}

	public void TakeItem(UnlockableBase data, Transform target, Vector3 targetOffset, float hoverTime = 1f, float moveTime = 1f, float scale = 1f)
	{
		UnityEngine.Object.Instantiate(stealItemWui).GetComponent<StealWeaponWui>().Set(data, target, targetOffset, hoverTime, moveTime, scale);
	}

	public void GiveItem(UnlockableBase data)
	{
		UnityEngine.Object.Instantiate(giveItemWui).GetComponent<ReturnWeaponWui>().Set(data);
	}

	private void OnMapGenerationComplete()
	{
		if (!MyAchievements.IsAchievementDone("a_monke") && MapController.currentMap.eMap == EMap.Forest)
		{
			Vector3 objectSpawnPosition = SpawnPositions.GetObjectSpawnPosition(MapInfo.mapCenter, MapInfo.mapSize, 0.5f, GameManager.Instance.whatIsGroundAndObjects, out var _, 100, onlyUseGroundLayer: false);
			Vector3 objectSpawnPosition2 = SpawnPositions.GetObjectSpawnPosition(MapInfo.mapCenter, MapInfo.mapSize, 4f, GameManager.Instance.whatIsGroundAndObjects, out var _, 100, onlyUseGroundLayer: false, debug: false, canSpawnInWater: false, 1f);
			UnityEngine.Object.Instantiate(monkeCageKey, objectSpawnPosition + Vector3.up * 2f, monkeCageKey.transform.rotation);
			GameObject gameObject = UnityEngine.Object.Instantiate(monkeCage, objectSpawnPosition2, monkeCage.transform.rotation);
			gameObject.transform.Rotate(Vector3.up, UnityEngine.Random.Range(0f, 360f), Space.World);
			Vector3 normalized = new Vector3(MapInfo.mapCenter.x - objectSpawnPosition2.x, 0f, MapInfo.mapCenter.z - objectSpawnPosition2.z).normalized;
			gameObject.transform.rotation = Quaternion.LookRotation(normalized, Vector3.up) * Quaternion.Euler(-90f, 0f, 0f);
		}
		if (MapController.currentMap.eMap == EMap.Forest)
		{
			Vector3 objectSpawnPosition3 = SpawnPositions.GetObjectSpawnPosition(MapInfo.mapCenter, MapInfo.mapSize, 2f, GameManager.Instance.whatIsGroundAndObjects, out var _, 100, onlyUseGroundLayer: false, debug: false, canSpawnInWater: false, 1f);
			UnityEngine.Object.Instantiate(bushQuest, objectSpawnPosition3, bushQuest.transform.rotation).transform.Rotate(Vector3.up, UnityEngine.Random.Range(0f, 360f));
		}
		if (MapController.currentMap.eMap == EMap.Desert)
		{
			Vector3 objectSpawnPosition4 = SpawnPositions.GetObjectSpawnPosition(MapInfo.mapCenter, MapInfo.mapSize, 3f, GameManager.Instance.whatIsGroundAndObjects, out var normal, 100, onlyUseGroundLayer: false, debug: false, canSpawnInWater: false, 15f);
			UnityEngine.Object.Instantiate(banditQuest, objectSpawnPosition4, banditQuest.transform.rotation).transform.rotation = Quaternion.LookRotation(normal, Vector3.up);
		}
		if (!MyAchievements.IsAchievementDone("a_boombox") && MapController.currentMap.eMap == EMap.Forest)
		{
			int achievementTargetValue = MyAchievements.GetAchievementTargetValue("a_boombox");
			for (int i = 0; i < achievementTargetValue; i++)
			{
				Vector3 objectSpawnPosition5 = SpawnPositions.GetObjectSpawnPosition(MapInfo.mapCenter, MapInfo.mapSize, 2f, GameManager.Instance.whatIsGroundAndObjects, out var _, 100, onlyUseGroundLayer: false, debug: false, canSpawnInWater: false, 40f);
				UnityEngine.Object.Instantiate(boomboxQuest, objectSpawnPosition5, boomboxQuest.transform.rotation).transform.Rotate(Vector3.up, UnityEngine.Random.Range(0f, 360f), Space.World);
			}
		}
		if (CharacterMenu.selectedCharacter == ECharacter.Calcium && MapController.currentMap.eMap == EMap.Desert && MapController.runConfig.mapTierIndex > 0)
		{
			List<GameObject> list = new List<GameObject>();
			for (int j = 0; j < desertGraves.Length; j++)
			{
				Vector3 objectSpawnPosition6 = SpawnPositions.GetObjectSpawnPosition(MapInfo.mapCenter, MapInfo.mapSize, 2f, GameManager.Instance.whatIsGroundAndObjects, out var _, 200, onlyUseGroundLayer: true, debug: false, canSpawnInWater: false, 40f);
				GameObject gameObject2 = UnityEngine.Object.Instantiate(desertGraves[j], objectSpawnPosition6, desertGraves[j].transform.rotation);
				gameObject2.transform.Rotate(Vector3.up, UnityEngine.Random.Range(0f, 360f), Space.World);
				list.Add(gameObject2);
				if (j != 0)
				{
					gameObject2.SetActive(value: false);
				}
			}
			for (int k = 0; k < list.Count; k++)
			{
				if (k < desertGraves.Length - 1)
				{
					list[k].GetComponent<InteractableDesertGrave>().nextShrine = list[k + 1].GetComponent<ShrineSpawnAnimation>();
				}
			}
		}
		if (!MyAchievements.IsAchievementDone("a_santaHat") && MapController.currentMap.eMap == EMap.Forest)
		{
			Vector3 objectSpawnPosition7 = SpawnPositions.GetObjectSpawnPosition(MapInfo.mapCenter, MapInfo.mapSize, 3f, GameManager.Instance.whatIsGroundAndObjects, out var normal2, 100, onlyUseGroundLayer: false, debug: false, canSpawnInWater: false, 15f);
			UnityEngine.Object.Instantiate(presentQuest, objectSpawnPosition7, banditQuest.transform.rotation).transform.rotation = Quaternion.LookRotation(normal2, Vector3.up);
		}
		if (MapController.currentMap.eMap != EMap.Forest)
		{
			return;
		}
		Vector3 objectSpawnPosition8 = SpawnPositions.GetObjectSpawnPosition(MapInfo.mapCenter, MapInfo.mapSize, 2f, GameManager.Instance.whatIsGroundAndObjects, out var _, 100, onlyUseGroundLayer: false, debug: false, canSpawnInWater: false, 1f);
		GameObject gameObject3 = null;
		switch (MapController.GetStageIndex())
		{
		case 0:
			gameObject3 = frogQuest1;
			break;
		case 1:
			gameObject3 = frogQuest2;
			break;
		case 2:
			gameObject3 = frogQuest3;
			break;
		}
		if (gameObject3 != null)
		{
			UnityEngine.Object.Instantiate(gameObject3, objectSpawnPosition8, gameObject3.transform.rotation);
		}
	}

	public void SpawnGhostProjectile(float damage, float duration, string damageSource)
	{
		GameObject gameObject = PoolManager.Instance.ghostPool.Get();
		if (gameObject == null)
		{
			if (activeGhostProjectiles.Count > 0)
			{
				int index = MyRandom.random.Next(0, activeGhostProjectiles.Count);
				activeGhostProjectiles.ElementAt(index).Value.AddDamage(damage);
			}
			return;
		}
		if (!activeGhostProjectiles.ContainsKey(gameObject))
		{
			activeGhostProjectiles[gameObject] = gameObject.GetComponent<ItemProjectile>();
		}
		gameObject.SetActive(value: true);
		activeGhostProjectiles[gameObject].Set(MyPlayer.Instance.transform.position, damage, 1f, damageSource, PoolManager.Instance.ghostPool, 0, 1, duration, 30f);
	}

	public void AttachEnemyHpBar(Enemy enemy)
	{
		UnityEngine.Object.Instantiate(enemyHpBar).GetComponent<EnemyHpBar>().Set(enemy);
	}

	private void OnDestroy()
	{
		if (!(Instance != this))
		{
			Pickup.A_PickupTriggered = (Action<Pickup>)Delegate.Remove(Pickup.A_PickupTriggered, new Action<Pickup>(OnPickup));
			PlayerHealth.A_TakeDamage = (Action<PlayerHealth, DamageContainer, bool>)Delegate.Remove(PlayerHealth.A_TakeDamage, new Action<PlayerHealth, DamageContainer, bool>(OnDamage));
			PlayerHealth.A_Heal = (Action<PlayerHealth, float, bool>)Delegate.Remove(PlayerHealth.A_Heal, new Action<PlayerHealth, float, bool>(OnHeal));
			Enemy.A_EnemyDied = (Action<Enemy, DamageContainer>)Delegate.Remove(Enemy.A_EnemyDied, new Action<Enemy, DamageContainer>(OnEnemyDied));
			Enemy.A_Damage = (Action<Enemy, DamageContainer>)Delegate.Remove(Enemy.A_Damage, new Action<Enemy, DamageContainer>(OnEnemyDamage));
			ItemInventory.A_ItemRemoved = (Action<EItem, bool>)Delegate.Remove(ItemInventory.A_ItemRemoved, new Action<EItem, bool>(OnItemRemoved));
			ItemInventory.A_ItemAdded = (Action<EItem>)Delegate.Remove(ItemInventory.A_ItemAdded, new Action<EItem>(OnItemAdded));
			MapGenerationController.A_GenerationComplete = (Action)Delegate.Remove(MapGenerationController.A_GenerationComplete, new Action(OnMapGenerationComplete));
		}
	}

	private void OnPickup(Pickup pickup)
	{
		switch (pickup.ePickup)
		{
		case EPickup.Nuke:
			UnityEngine.Object.Instantiate(nukePickup, pickup.transform.position, Quaternion.identity);
			break;
		case EPickup.Magnet:
			UnityEngine.Object.Instantiate(magnetPickup, pickup.transform.position, Quaternion.identity);
			break;
		case EPickup.Haste:
			UnityEngine.Object.Instantiate(hastePickup, pickup.transform.position, Quaternion.identity).GetComponent<StatusEffectPickup>().Set();
			break;
		case EPickup.Rage:
			UnityEngine.Object.Instantiate(ragePickup, pickup.transform.position, Quaternion.identity).GetComponent<StatusEffectPickup>().Set();
			break;
		case EPickup.Shield:
			UnityEngine.Object.Instantiate(shieldPickup, pickup.transform.position, Quaternion.identity).GetComponent<StatusEffectPickup>().Set();
			break;
		case EPickup.Stonks:
			UnityEngine.Object.Instantiate(stonksPickup, pickup.transform.position, Quaternion.identity);
			break;
		case EPickup.Health:
			UnityEngine.Object.Instantiate(healthPickup, pickup.transform.position, Quaternion.identity);
			break;
		}
	}
}
