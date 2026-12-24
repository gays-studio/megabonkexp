using System;
using System.Collections.Generic;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Camera;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Steam;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Actors.Player
{
	public class MyPlayer : MonoBehaviour
	{
		public PlayerRenderer playerRenderer;

		public PlayerMovement playerMovement;

		public ParticleSystem levelupParticles;

		public AudioSource levelupSfx;

		public ECharacter character;

		public PlayerInput playerInput;

		public AuraAttacks playerConstantAttacks;

		public PlayerSfxs playerSfxs;

		public PlayerEffects playerEffects;

		public GameObject fogOfWar;

		public GameObject teleportEffect;

		public UnityEngine.Camera minimapCamera;

		public MinimapCamera minimapCameraScript;

		private bool inited;

		public PlayerInventory inventory;

		public static Action<PlayerInventory> A_PlayerInventoryInitialized;

		public static MyPlayer Instance;

		public static Action A_PrePlayerSpawn;

		public float height;

		public Transform feet;

		public Transform head;

		public bool hasStarted;

		public Vector3 spawnDir;

		public float width;

		private bool started;

		private float nextChangeTime;

		private bool isInvincible;

		private float damageCooldownOverAtTime;

		private float lastCalledTime;

		private Dictionary<GameObject, float> enemyCooldowns = new Dictionary<GameObject, float>();

		private float enemyAttackCooldown = 0.3f;

		private int enemyLayer;

		public static Action A_Collided;

		public static Action A_CollidedEnemy;

		private float movingDirectionBias;

		private float shootingDirectionBias;

		private float biasMoveSpeed = 0.015f;

		private Vector3 averageMovingDirection;

		private Vector3 averageMovingDirectionShooting;

		private float maxVectorSize = 4f;

		private float maxVectorSizeShooting = 3f;

		public Transform arrow;

		public Transform shootingArrow;

		public bool isTeleporting;

		private static float defaultBaseDamage = 8f;

		private float baseDamage = defaultBaseDamage;

		public float baseMovementSpeed { get; private set; }

		public void Awake()
		{
			TryInit();
		}

		public void TryInit()
		{
			if (!inited)
			{
				inited = true;
				if (Instance != null)
				{
					UnityEngine.Object.Destroy(base.gameObject);
					return;
				}
				Instance = this;
				enemyLayer = LayerMask.NameToLayer("Enemy");
				LevelupScreen.A_LevelUpClose += OnLevelUp;
				PlayerHealth.A_TakeDamage += OnDamage;
				PlayerHealth.A_CooldownOver += DamageCooldownOver;
				PlayerHealth.A_Died += OnPlayerDied;
			}
		}

		private void Start()
		{
			_ = Instance != this;
		}

		public void Spawn(Vector3 position, Vector3 direction, bool useHeightOffset = false)
		{
			A_PrePlayerSpawn?.Invoke();
			TryInit();
			base.gameObject.SetActive(value: true);
			character = CharacterMenu.selectedCharacter;
			StartPlayer(character, direction);
			playerInput.SetSpawnDirection(direction);
			height = GetComponent<CapsuleCollider>().height;
			Vector3 position2 = position + Vector3.up * height * 0.5f;
			base.transform.position = position2;
			GetComponent<Rigidbody>().position = position2;
			Physics.IgnoreLayerCollision(LayerMask.NameToLayer("Player"), LayerMask.NameToLayer("Enemy"), ignore: false);
			fogOfWar.transform.SetParent(null);
			fogOfWar.SetActive(value: true);
		}

		public void StartPlayer(ECharacter character, Vector3 direction)
		{
			CharacterData characterData = DataManager.Instance.GetCharacterData(character);
			inventory = MapController.GetPlayerInventory(characterData);
			CalculateBaseDamage();
			playerRenderer.SetCharacter(characterData, inventory, direction);
			base.gameObject.SetActive(value: true);
			spawnDir = direction;
			RefreshSize(characterData, direction);
			if (UiManager.Instance != null)
			{
				UiManager.Instance.colorFilterUi.ResetFilter();
			}
			hasStarted = true;
			A_PlayerInventoryInitialized?.Invoke(inventory);
		}

		public void RefreshSize(CharacterData characterData, Vector3 direction, float sizeMultiplier = 1f)
		{
			CapsuleCollider component = GetComponent<CapsuleCollider>();
			inventory = MapController.GetPlayerInventory(characterData);
			width = characterData.colliderWidth * sizeMultiplier;
			component.height = characterData.colliderHeight * sizeMultiplier;
			component.radius = characterData.colliderWidth * sizeMultiplier;
			feet.transform.position = base.transform.position + Vector3.down * component.height * 0.5f;
			head.transform.position = base.transform.position + Vector3.up * component.height * 0.5f;
			playerRenderer.transform.position = feet.transform.position;
			playerRenderer.transform.localScale = Vector3.one * sizeMultiplier;
			playerMovement.ResetState(character, direction);
			baseMovementSpeed = playerMovement.movementValues.maxRunSpeed;
		}

		private void FixedUpdate()
		{
			if (inventory != null)
			{
				inventory.PhysicsTick();
				UpdateSpawnDirectionBias();
				if (isInvincible && MyTime.time >= damageCooldownOverAtTime)
				{
					DamageCooldownOver();
				}
			}
		}

		private void Update()
		{
			if (inventory != null)
			{
				inventory.Update();
			}
		}

		private void LateUpdate()
		{
			if (inventory != null)
			{
				inventory.LateUpdate();
			}
		}

		private void OnDamage(PlayerHealth ph, DamageContainer dc, bool shieldDamage)
		{
			if (!(dc.knockback <= 0f))
			{
				playerMovement.PushPlayer(dc.direction * dc.knockback);
				Physics.IgnoreLayerCollision(LayerMask.NameToLayer("Player"), LayerMask.NameToLayer("Enemy"), ignore: true);
				damageCooldownOverAtTime = MyTime.time + 0.15f;
				isInvincible = true;
			}
		}

		private void DamageCooldownOver()
		{
			Physics.IgnoreLayerCollision(LayerMask.NameToLayer("Player"), LayerMask.NameToLayer("Enemy"), ignore: false);
			isInvincible = false;
		}

		public void OnLevelUp()
		{
			if (!(lastCalledTime >= MyTime.time))
			{
				lastCalledTime = MyTime.time;
				CalculateBaseDamage();
				levelupParticles.gameObject.SetActive(value: true);
				levelupParticles.Play();
				levelupSfx.Stop();
				levelupSfx.Play();
				CancelInvoke("StopLevelupParticles");
				Invoke("StopLevelupParticles", 2f);
			}
		}

		private void StopLevelupParticles()
		{
			levelupParticles.Stop();
			levelupParticles.gameObject.SetActive(value: false);
		}

		private void OnCollisionStay(Collision other)
		{
			A_Collided?.Invoke();
			if (isTeleporting || MyTime.paused || other.gameObject.layer != enemyLayer || (enemyCooldowns.ContainsKey(other.gameObject) && enemyCooldowns[other.gameObject] > MyTime.time) || !EnemyManager.Instance.GetEnemy(other.collider, out var enemy))
			{
				return;
			}
			enemyCooldowns[other.gameObject] = MyTime.time + enemyAttackCooldown;
			Vector3 direction = base.transform.position - other.GetContact(0).point;
			GameManager.Instance.GetPlayerInventory().playerHealth.DamagePlayer(enemy, direction);
			List<GameObject> list = new List<GameObject>();
			foreach (KeyValuePair<GameObject, float> enemyCooldown in enemyCooldowns)
			{
				if (MyTime.time >= enemyCooldown.Value)
				{
					list.Add(enemyCooldown.Key);
				}
			}
			foreach (GameObject item in list)
			{
				enemyCooldowns.Remove(item);
			}
			A_CollidedEnemy?.Invoke();
		}

		private void OnGUI()
		{
		}

		private bool CanTakeDamage()
		{
			return !isTeleporting;
		}

		public void UpdateSpawnDirectionBias()
		{
			if (playerMovement.GetVelocity().magnitude >= 4f)
			{
				averageMovingDirection += VectorExtensions.XZVector(playerMovement.GetVelocity().normalized * 0.04f);
				averageMovingDirectionShooting += VectorExtensions.XZVector(playerMovement.GetVelocity().normalized * 0.14f);
				if (averageMovingDirection.magnitude > maxVectorSize)
				{
					averageMovingDirection = averageMovingDirection.normalized * maxVectorSize;
				}
				if (averageMovingDirectionShooting.magnitude > maxVectorSizeShooting)
				{
					averageMovingDirectionShooting = averageMovingDirectionShooting.normalized * maxVectorSizeShooting;
				}
				movingDirectionBias = Mathf.Clamp(movingDirectionBias + biasMoveSpeed, 0f, 1f);
			}
			else
			{
				averageMovingDirection = Vector3.Lerp(averageMovingDirection, Vector3.zero, 0.02f);
				averageMovingDirectionShooting = Vector3.Lerp(averageMovingDirectionShooting, Vector3.zero, 0.06f);
				movingDirectionBias = Mathf.Clamp(movingDirectionBias - biasMoveSpeed, 0f, 1f);
			}
		}

		public float GetSpawnDirectionBias()
		{
			if (averageMovingDirection.magnitude <= 1f)
			{
				return 0f;
			}
			return Mathf.Clamp((averageMovingDirection.magnitude - 1f) / (maxVectorSize - 1f), 0f, 0.4f);
		}

		public Vector3 GetAverageMovingDirection()
		{
			return averageMovingDirection;
		}

		public Vector3 GetAverageMovingDirectionTarget()
		{
			return averageMovingDirectionShooting;
		}

		public bool IsDead()
		{
			return inventory.playerHealth.IsDead();
		}

		private void OnPlayerDied()
		{
			Physics.IgnoreLayerCollision(LayerMask.NameToLayer("Player"), LayerMask.NameToLayer("Enemy"), ignore: false);
			Leaderboards.UploadScore(RunStats.GetStat(EMyStat.kills));
			SaveManager.Instance.progression.menuMeta.GetMapProgress(MapController.currentMap.eMap).SetKills(RunStats.GetStat(EMyStat.kills));
		}

		public void TeleportPlayerNextStage()
		{
			teleportEffect.SetActive(value: true);
			isTeleporting = true;
			Invoke("TeleportEnd", 1f);
		}

		public void TeleportPlayerImmediate(Vector3 position, Vector3 dir, Vector3 cameraDir, float cameraPitch = 20f)
		{
			playerMovement.TeleportPlayer(position);
			playerRenderer.ForceRotation(dir);
			playerInput.SetSpawnDirection(cameraDir, cameraPitch);
		}

		private void TeleportEnd()
		{
			inventory.statusEffects.RemoveAllStatusEffects();
			teleportEffect.transform.SetParent(null);
			base.gameObject.SetActive(value: false);
		}

		public void PauseInventory(bool b)
		{
			inventory.pause = b;
		}

		public Vector3 GetFeetPosition()
		{
			return base.transform.position + Vector3.down * (height * 0.5f);
		}

		private void CalculateBaseDamage()
		{
			baseDamage = defaultBaseDamage + (float)inventory.GetCharacterLevel();
		}

		public float GetBaseDamage()
		{
			return baseDamage;
		}

		private void OnDestroy()
		{
			if (!(Instance != this))
			{
				LevelupScreen.A_LevelUpClose -= OnLevelUp;
				PlayerHealth.A_TakeDamage -= OnDamage;
				PlayerHealth.A_CooldownOver -= DamageCooldownOver;
				PlayerHealth.A_Died -= OnPlayerDied;
			}
		}
	}
}
