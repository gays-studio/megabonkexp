using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Assets.Scripts.Camera;
using Assets.Scripts.Inventory__Items__Pickups;
using Cpp2IlInjected;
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

		private Dictionary<GameObject, float> enemyCooldowns;

		private float enemyAttackCooldown;

		private int enemyLayer;

		public static Action A_Collided;

		public static Action A_CollidedEnemy;

		private float movingDirectionBias;

		private float shootingDirectionBias;

		private float biasMoveSpeed;

		private Vector3 averageMovingDirection;

		private Vector3 averageMovingDirectionShooting;

		private float maxVectorSize;

		private float maxVectorSizeShooting;

		public Transform arrow;

		public Transform shootingArrow;

		public bool isTeleporting;

		private static float defaultBaseDamage;

		private float baseDamage;

		public float baseMovementSpeed
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22E9CB8) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public void Awake()
		{
			TryInit();
		}

		public void TryInit()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E9D8E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void Start()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22EA17C) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public void Spawn(Vector3 position, Vector3 direction, bool useHeightOffset = false)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22EA1CF) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void StartPlayer(ECharacter character, Vector3 direction)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22EA54A) is corrupt (Mismatched instance parameter. Expecting an instance of DataManager, actually {'this' (function parameter, type Assets.Scripts.Actors.Player.MyPlayer)}) and cannot be created as IL.");
		}

		public void RefreshSize(CharacterData characterData, Vector3 direction, float sizeMultiplier = 1f)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22EA876) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void FixedUpdate()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22EAC01) is corrupt (Mismatched instance parameter. Expecting an instance of PlayerInventory, actually {'this' (function parameter, type Assets.Scripts.Actors.Player.MyPlayer)}) and cannot be created as IL.");
		}

		private void Update()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22EB5CA) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void LateUpdate()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22EB5EA) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnDamage(PlayerHealth ph, DamageContainer dc, bool shieldDamage)
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x22EB680) is corrupt (Operand we were multiplying by is null or local made was stripped) and cannot be created as IL.");
		}

		private void DamageCooldownOver()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22EB567) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public void OnLevelUp()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22EB751) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void StopLevelupParticles()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22EB94B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnCollisionStay(Collision other)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22EBB15) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnGUI()
		{
		}

		private bool CanTakeDamage()
		{
			throw new AnalysisFailedException("An action of type EqualRegisterSetAction at (0x22EC1B7) is corrupt (Missing a comparison argument) and cannot be created as IL.");
		}

		public void UpdateSpawnDirectionBias()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22EAC91) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public float GetSpawnDirectionBias()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22EC332) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.UnknownGlobalAddr) and cannot be created as IL.");
		}

		public Vector3 GetAverageMovingDirection()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22EC350) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		public Vector3 GetAverageMovingDirectionTarget()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22EC370) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		public bool IsDead()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E713B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnPlayerDied()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22EC3F3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public void TeleportPlayerNextStage()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22EC640) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type Assets.Scripts.Actors.Player.MyPlayer)}) and cannot be created as IL.");
		}

		public void TeleportPlayerImmediate(Vector3 position, Vector3 dir, Vector3 cameraDir, float cameraPitch = 20f)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22EC69B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void TeleportEnd()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22EC6FB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void PauseInventory(bool b)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22EC76B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public Vector3 GetFeetPosition()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22EC78A) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void CalculateBaseDamage()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22EA791) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public float GetBaseDamage()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22EC838) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		private void OnDestroy()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22EC91C) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public MyPlayer()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22ECC15) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		static MyPlayer()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22ECCDE) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
