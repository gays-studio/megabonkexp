using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using UnityEngine;
using Utility;

public class FinalFightController : MonoBehaviour
{
	public Transform bossSpawnPoint;

	public Enemy boss;

	public BossPylon[] pylons;

	private List<BossPylon> activePylons = new List<BossPylon>();

	public GameObject orbFollowing;

	public GameObject orbShooty;

	public GameObject orbBleed;

	public GameObject stealWeaponWui;

	public AudioSource audioPylonsSpawn;

	public static Action<bool> A_BossDefeated;

	public static Action<float> A_BossDefeatedTime;

	public static bool isFightingFinalBoss;

	private int numWeaponsToTake;

	private int numWeaponsTaken;

	private float takeWeaponAtTime;

	private float weaponTakeInterval = 3f;

	private float healInterval = 0.5f;

	private float nextHealTime;

	private float bossDeadGracePeriod = 10f;

	private float nextOrbsFollowingTime;

	private float nextOrbsShootyTime;

	private float nextOrbsBleedTime;

	private float lastSpecialAttackTime;

	private float goonsDeadAtTime;

	private float goonSpawnInterval = 60f;

	private List<Enemy> goons = new List<Enemy>();

	public static Action A_PylonsStarted;

	public bool isBossDefeated => boss == null;

	public int currentPhase { get; private set; }

	private void Awake()
	{
		isFightingFinalBoss = true;
		BossPylon.A_Charged = (Action<BossPylon>)Delegate.Combine(BossPylon.A_Charged, new Action<BossPylon>(OnPylonCharged));
		Enemy.A_Damage = (Action<Enemy, DamageContainer>)Delegate.Combine(Enemy.A_Damage, new Action<Enemy, DamageContainer>(OnEnemyDamage));
		Enemy.A_EnemyReleasedFromPool = (Action<Enemy>)Delegate.Combine(Enemy.A_EnemyReleasedFromPool, new Action<Enemy>(OnEnemyReleasedFromPool));
		PlayerHealth.A_Died = (Action)Delegate.Combine(PlayerHealth.A_Died, new Action(OnPlayerDied));
	}

	private void OnDestroy()
	{
		isFightingFinalBoss = false;
		BossPylon.A_Charged = (Action<BossPylon>)Delegate.Remove(BossPylon.A_Charged, new Action<BossPylon>(OnPylonCharged));
		Enemy.A_Damage = (Action<Enemy, DamageContainer>)Delegate.Remove(Enemy.A_Damage, new Action<Enemy, DamageContainer>(OnEnemyDamage));
		Enemy.A_EnemyReleasedFromPool = (Action<Enemy>)Delegate.Remove(Enemy.A_EnemyReleasedFromPool, new Action<Enemy>(OnEnemyReleasedFromPool));
		PlayerHealth.A_Died = (Action)Delegate.Remove(PlayerHealth.A_Died, new Action(OnPlayerDied));
	}

	public void SpawnBoss()
	{
		boss = EnemyManager.Instance.SpawnBoss(MapController.currentStage.stageTimeline.boss.enemyName, 0, EEnemyFlag.StageBoss | EEnemyFlag.FinalBoss, RaycastUtility.RayToGround(bossSpawnPoint.position + Vector3.up, 10f));
		boss.teleportTime = 3.5f;
		numWeaponsToTake = MyPlayer.Instance.inventory.weaponInventory.GetNumWeapons();
		takeWeaponAtTime = MyTime.time + 4f;
		nextOrbsFollowingTime = MyTime.time + 30f;
		nextOrbsShootyTime = MyTime.time + 15f;
		nextOrbsBleedTime = MyTime.time + 45f;
		goonsDeadAtTime = MyTime.time;
		isFightingFinalBoss = true;
	}

	private void FixedUpdate()
	{
		if (!(boss == null) && !(boss.hp <= 0f))
		{
			PylonHealing();
			SpecialAttacks();
			TakeWeapons();
		}
	}

	private void TakeWeapons()
	{
		if (numWeaponsTaken < numWeaponsToTake && MyTime.time >= takeWeaponAtTime)
		{
			takeWeaponAtTime = MyTime.time + weaponTakeInterval;
			TakeWeapon();
			numWeaponsTaken++;
		}
	}

	private void OnEnemyReleasedFromPool(Enemy enemy)
	{
		if (goons.Contains(enemy))
		{
			goons.Remove(enemy);
			if (goons.Count <= 0)
			{
				goonsDeadAtTime = MyTime.time;
			}
		}
		if (enemy != boss)
		{
			return;
		}
		isFightingFinalBoss = false;
		foreach (BossPylon activePylon in activePylons)
		{
			activePylon.Despawn();
		}
		activePylons.Clear();
		foreach (Enemy item in goons.ToList())
		{
			item.Kill();
		}
		foreach (WeaponBase value in MyPlayer.Instance.inventory.weaponInventory.weapons.Values)
		{
			MyPlayer.Instance.inventory.weaponInventory.ToggleWeapon(value.weaponData.eWeapon, enable: true);
		}
		boss = null;
		float stageTimer = MyTime.stageTimer;
		if (stageTimer < MapController.currentStage.stageTimeline.GetStageTime() - bossDeadGracePeriod)
		{
			MyTime.stageTimer = MapController.currentStage.stageTimeline.GetStageTime() - bossDeadGracePeriod;
		}
		A_BossDefeated?.Invoke(obj: false);
		A_BossDefeatedTime?.Invoke(stageTimer);
	}

	private void OnPlayerDied()
	{
		foreach (WeaponBase value in MyPlayer.Instance.inventory.weaponInventory.weapons.Values)
		{
			MyPlayer.Instance.inventory.weaponInventory.ToggleWeapon(value.weaponData.eWeapon, enable: true);
		}
	}

	private void StartPhase(int phase)
	{
		currentPhase = phase;
		StartPylons();
	}

	public void TakeWeapon()
	{
		List<WeaponBase> list = MyPlayer.Instance.inventory.weaponInventory.weapons.Values.ToList();
		for (int num = list.Count - 1; num > 0; num--)
		{
			if (list[num].enabled)
			{
				MyPlayer.Instance.inventory.weaponInventory.ToggleWeapon(list[num].weaponData.eWeapon, enable: false);
				EffectManager.Instance.TakeItem(list[num].weaponData, boss.transform, boss.GetCenterPosition() - boss.transform.position, 3f, 1f, 1.5f);
				break;
			}
		}
	}

	private void GiveWeaponBack()
	{
		List<WeaponBase> list = MyPlayer.Instance.inventory.weaponInventory.weapons.Values.ToList();
		for (int i = 0; i < list.Count; i++)
		{
			if (!list[i].enabled)
			{
				MyPlayer.Instance.inventory.weaponInventory.ToggleWeapon(list[i].weaponData.eWeapon, enable: true);
				EffectManager.Instance.GiveItem(list[i].weaponData);
				break;
			}
		}
	}

	private void SpecialAttacks()
	{
		if (MyTime.time > nextOrbsFollowingTime)
		{
			SpawnOrbsFollowing();
			float num = 45f - (float)currentPhase * 6f;
			nextOrbsFollowingTime = MyTime.time + UnityEngine.Random.Range(num * 0.6f, num * 1.4f);
		}
		if (MyTime.time > nextOrbsShootyTime)
		{
			SpawnOrbsShooty();
			float num2 = 45f - (float)currentPhase * 6f;
			nextOrbsShootyTime = MyTime.time + UnityEngine.Random.Range(num2 * 0.6f, num2 * 1.4f);
		}
		if (MyTime.time > nextOrbsBleedTime)
		{
			SpawnOrbsBleed();
			float num3 = 45f - (float)currentPhase * 6f;
			nextOrbsBleedTime = MyTime.time + UnityEngine.Random.Range(num3 * 0.6f, num3 * 1.4f);
		}
		if (MyTime.time > goonsDeadAtTime + goonSpawnInterval && goons.Count <= 0)
		{
			SpawnGoons();
		}
	}

	private void SpawnOrbsFollowing()
	{
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < GetNumOrbs(); i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(orbFollowing, boss.transform.position, Quaternion.identity);
			gameObject.GetComponent<BossOrb>().Set((float)i * 0.5f, currentPhase, boss, currentPhase + 1, i);
			list.Add(gameObject);
		}
		IgnoreCollisions(list);
	}

	private void SpawnOrbsShooty()
	{
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < GetNumOrbs(); i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(orbShooty, boss.GetCenterPosition(), Quaternion.identity);
			gameObject.GetComponent<BossOrbShooty>().Set(boss, currentPhase, currentPhase + 1, i);
			list.Add(gameObject);
		}
		IgnoreCollisions(list);
	}

	private void SpawnOrbsBleed()
	{
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < GetNumOrbs(); i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(orbBleed, boss.transform.position, Quaternion.identity);
			gameObject.GetComponent<BossOrbBleed>().Set(boss, currentPhase, currentPhase + 1, i);
			list.Add(gameObject);
		}
		IgnoreCollisions(list);
	}

	private int GetNumOrbs()
	{
		return Mathf.Min(currentPhase + 1, 3);
	}

	private void IgnoreCollisions(List<GameObject> orbs)
	{
		for (int i = 0; i < orbs.Count; i++)
		{
			Collider component = orbs[i].GetComponent<Collider>();
			if (component == null)
			{
				continue;
			}
			for (int j = i + 1; j < orbs.Count; j++)
			{
				Collider component2 = orbs[j].GetComponent<Collider>();
				if (!(component2 == null))
				{
					Physics.IgnoreCollision(component, component2);
				}
			}
		}
	}

	private void SpawnGoons()
	{
		goons = new List<Enemy>();
		int num = currentPhase + 2;
		for (int i = 0; i < num; i++)
		{
			EnemyData enemyData = DataManager.Instance.GetEnemyData(MapController.currentMap.stages[0].stageTimeline.boss.enemyName);
			Enemy enemy = EnemyManager.Instance.SpawnEnemy(enemyData, 0, forceSpawn: true);
			if (!(enemy == null))
			{
				enemy.DisableSpecialAttacks();
				enemy.SetSpeedMultiplier(0.6f);
				enemy.maxHp = boss.maxHp * 0.06f;
				enemy.SetMinibossGoon(enemy.maxHp);
				goons.Add(enemy);
			}
		}
	}

	private bool ArePylonsActive()
	{
		if (activePylons != null && activePylons.Count > 0)
		{
			return boss != null;
		}
		return false;
	}

	private void OnPylonCharged(BossPylon pylon)
	{
		activePylons.Remove(pylon);
		if (activePylons.Count <= 0)
		{
			PylonsDone();
		}
	}

	private void PylonsDone()
	{
		boss.MakeInvulnerable(invulnerable: false);
		GiveWeaponBack();
	}

	private void StartPylons()
	{
		boss.MakeInvulnerable(invulnerable: true);
		activePylons = new List<BossPylon>();
		List<int> list = new List<int>();
		for (int i = 0; i < pylons.Length; i++)
		{
			list.Add(i);
		}
		for (int j = 0; j < 3; j++)
		{
			int index = UnityEngine.Random.Range(0, list.Count);
			int num = list[index];
			list.RemoveAt(index);
			activePylons.Add(pylons[num]);
		}
		foreach (BossPylon activePylon in activePylons)
		{
			activePylon.Set(boss);
		}
		audioPylonsSpawn.Play();
		A_PylonsStarted?.Invoke();
	}

	private void PylonHealing()
	{
		if (!(MyTime.time < nextHealTime))
		{
			nextHealTime = MyTime.time + healInterval;
			if (ArePylonsActive() && !(boss.hp >= boss.maxHp))
			{
				int amount = Mathf.RoundToInt(boss.maxHp * 0.023f / 60f * healInterval * (float)pylons.Length);
				boss.Heal(amount);
			}
		}
	}

	private void OnEnemyDamage(Enemy enemy, DamageContainer dc)
	{
		if (!(enemy != boss) && !(boss == null) && !(boss.hp <= 0f))
		{
			float num = boss.hp / boss.maxHp;
			if (currentPhase <= 2 && num <= 0.25f)
			{
				StartPhase(3);
			}
			else if (currentPhase <= 1 && num <= 0.5f)
			{
				StartPhase(2);
			}
			else if (currentPhase <= 0 && num <= 0.75f)
			{
				StartPhase(1);
			}
		}
	}
}
