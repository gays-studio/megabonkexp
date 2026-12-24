using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using UnityEngine;
using Utility;

public class RotatingProjectiles : MonoBehaviour
{
	public GameObject prefab;

	public float baseProjectileRadius = 1f;

	public AudioSource audioSpawn;

	public AudioSource audioLoop;

	private float baseLoopVolume;

	private List<ParticleSystem> prefabs;

	private int amount;

	private float projectileRadius;

	private float rotationSpeed = 50f;

	private const int maxQuantity = 50;

	private float maxRotationSpeed = 450f;

	private Vector3[] rockPositions = new Vector3[50];

	private List<RaycastUtility.ConeSphere> debugSpheres = new List<RaycastUtility.ConeSphere>();

	private Dictionary<int, Dictionary<Collider, float>> projectileEnemiesCooldowns = new Dictionary<int, Dictionary<Collider, float>>();

	private float enemyHitCooldown = 0.4f;

	public WeaponBase weaponBase;

	private float fadeTimer;

	private float fadeTime = 0.25f;

	private bool isActive;

	private float startTime;

	private float endTime;

	private float duration;

	public float baseDistance = 4f;

	private Vector3 defaultScale;

	private Vector3 projectileScale;

	private float scaleMultiplier = 1f;

	private float distance;

	public void SetWeapon(WeaponBase weaponBase)
	{
		this.weaponBase = weaponBase;
		TryInit();
	}

	private void TryInit()
	{
		if (prefabs == null)
		{
			prefabs = new List<ParticleSystem>();
			prefabs.Add(prefab.GetComponent<ParticleSystem>());
			defaultScale = prefab.transform.localScale;
			projectileRadius = baseProjectileRadius;
			baseLoopVolume = audioLoop.volume;
		}
	}

	private void Update()
	{
		TryInit();
		if (fadeTimer < fadeTime)
		{
			fadeTimer = Mathf.Clamp01(fadeTimer + MyTime.deltaTime);
		}
		float num = Mathf.Clamp01(fadeTimer / fadeTime);
		float num2 = ((!isActive) ? (1f - num) : num);
		audioLoop.volume = baseLoopVolume * num2;
		Vector3 localScale = projectileScale * num2;
		if (amount > 0)
		{
			float num3 = Mathf.Clamp01((MyTime.time - startTime) / (endTime - startTime)) * distance;
			float num4 = 360f / (float)amount;
			for (int i = 0; i < amount; i++)
			{
				Vector3 vector = Quaternion.Euler(0f, (float)i * num4, 0f) * Vector3.forward;
				prefabs[i].transform.localPosition = vector * (MyPlayer.Instance.width + 2f + num3);
				prefabs[i].transform.localScale = localScale;
			}
		}
		base.transform.Rotate(Vector3.up, rotationSpeed * MyTime.deltaTime);
	}

	private bool CanHitbox()
	{
		if (!isActive)
		{
			return fadeTimer < fadeTime;
		}
		return true;
	}

	private void FixedUpdate()
	{
		StepHitboxes();
	}

	private void StepHitboxes()
	{
		if (!CanHitbox())
		{
			return;
		}
		debugSpheres.Clear();
		for (int i = 0; i < prefabs.Count; i++)
		{
			if (prefabs[i].gameObject.activeInHierarchy)
			{
				Collider[] buffer;
				int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, prefabs[i].transform.position, projectileRadius, out buffer);
				for (int j = 0; j < enemiesInRadiusSafe; j++)
				{
					HitEnemy(i, buffer[j]);
				}
				rockPositions[i] = prefabs[i].transform.position;
			}
		}
	}

	private bool HitEnemy(int projectileIndex, Collider collider)
	{
		if (collider == null)
		{
			return false;
		}
		if (!projectileEnemiesCooldowns.ContainsKey(projectileIndex))
		{
			projectileEnemiesCooldowns.Add(projectileIndex, new Dictionary<Collider, float>());
		}
		if (projectileEnemiesCooldowns[projectileIndex].TryGetValue(collider, out var value) && MyTime.time - value < enemyHitCooldown)
		{
			return false;
		}
		if (!EnemyManager.Instance.GetEnemy(collider, out var enemy))
		{
			return false;
		}
		if (enemy.IsDead())
		{
			return false;
		}
		Vector3 normalized = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
		DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, null, enemy, normalized);
		enemy.DamageFromPlayerWeapon(damageContainer);
		EffectManager.Instance.EnemyHitEffect(collider.ClosestPoint(base.transform.position), normalized, (bool)enemy, weaponBase.weaponData.eWeapon, null, useSfx: true);
		projectileEnemiesCooldowns[projectileIndex][collider] = MyTime.time;
		return true;
	}

	private void OnDrawGizmosSelected()
	{
	}

	public void Show()
	{
		fadeTimer = 0f;
		isActive = true;
		audioSpawn.Play();
		audioLoop.Play();
		startTime = MyTime.time;
		endTime = startTime + duration;
		base.gameObject.SetActive(false);
		base.gameObject.SetActive(true);
	}

	public void Hide()
	{
		fadeTimer = 0f;
		isActive = false;
	}

	public void SetAmount(int newAmount)
	{
		TryInit();
		amount = Mathf.Clamp(newAmount, 0, 49);
		for (int i = 0; i < amount; i++)
		{
			if (i >= prefabs.Count)
			{
				ParticleSystem component = UnityEngine.Object.Instantiate(prefab, base.transform).GetComponent<ParticleSystem>();
				prefabs.Add(component);
			}
			prefabs[i].gameObject.SetActive(true);
		}
		for (int j = 0; j < prefabs.Count; j++)
		{
			if (j >= amount)
			{
				prefabs[j].gameObject.SetActive(false);
			}
		}
	}

	public void SetSize(float multiplier)
	{
		TryInit();
		scaleMultiplier = multiplier;
		projectileScale = defaultScale * multiplier;
		projectileRadius = baseProjectileRadius * multiplier;
		distance = baseDistance + projectileRadius + multiplier * 0.33f;
	}

	public void SetSpeed(float speed)
	{
		rotationSpeed = Mathf.Clamp(speed, 0f, maxRotationSpeed);
	}

	public void SetDuration(float duration)
	{
		this.duration = duration;
	}
}
