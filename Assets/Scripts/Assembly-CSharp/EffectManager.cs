using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.InGame.Rewards;
using Cpp2IlInjected;
using UnityEngine;

public class EffectManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CDoSpawnRockets_003Ed__93 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float damage;

		public float procCoefficient;

		public string damageSource;

		public int num;

		private int _003Ci_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x233DFB4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x233E004) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CDoSpawnRockets_003Ed__93(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x233DD16) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x233DFD0) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	[CompilerGenerated]
	private sealed class _003CExploderDeath_003Ed__71 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public EffectManager _003C_003E4__this;

		public Enemy enemy;

		private float _003CexplosionRadius_003E5__2;

		private float _003CinflationTime_003E5__3;

		private float _003Ctimer_003E5__4;

		private float _003CrotationSpeed_003E5__5;

		private Vector3 _003CdefaultScale_003E5__6;

		private Vector3 _003CdesiredScale_003E5__7;

		private float _003CrotationTimer_003E5__8;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x233E614) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x233E664) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CExploderDeath_003Ed__71(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x233E09A) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x233E630) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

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

	private float bloodCooldown;

	private string critText;

	private string megaCritText;

	public HashSet<Enemy> currentlyExplodingEnemy;

	private AttackHit attackHit;

	private static readonly Dictionary<EWeapon, string> weaponNamesCache;

	public GameObject americanExplosionEffect;

	public GameObject americanExplosionEffectStart;

	private float baseChestDropChance;

	private float lastChestAtTime;

	private EffectPlayer electricPlugEffect;

	private EffectPlayer activeMirrorFx;

	private EffectPlayer activeZapFx;

	private DesertStorm desertStorm;

	public GameObject spawnedLuckTomeObject;

	public GameObject spawnedShotgunObject;

	public GameObject spawnedKatanaObject;

	private Dictionary<GameObject, ItemProjectile> activeGhostProjectiles;

	private bool hasSpawnedFirstEliteChest;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2336237) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void PlayerLandHard()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x233699E) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDamage(PlayerHealth ph, DamageContainer dc, bool shieldDamage)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2336BDF) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void NewDamageNumbers(DamageContainer dc, Enemy enemy)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2337384) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void PopupText(string text, Color color, Vector3 position, int textSize = 24)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x233726E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void PopupText(float damage, Color color, Vector3 position, int textSize = 24)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x233770D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void PickupEffect()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23377FF) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void GoldBurstEffect(Vector3 position)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x233798A) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnEnemyDied(Enemy enemy, DamageContainer deathSource)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2337B5A) is corrupt (Mismatched instance parameter. Expecting an instance of GameManager, actually {'this' (function parameter, type EffectManager)}) and cannot be created as IL.");
	}

	private void OnEnemyDamage(Enemy enemy, DamageContainer dc)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2338449) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void ExploderEnemy(Enemy enemy)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2338871) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CExploderDeath_003Ed__71))]
	private IEnumerator ExploderDeath(Enemy enemy)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2338901) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public void OnHeal(PlayerHealth ph, float value, bool isShield)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23389CC) is corrupt (Mismatched instance parameter. Expecting an instance of System.Int32, actually {'this' (function parameter, type EffectManager)}) and cannot be created as IL.");
	}

	public void EnemyHitEffect(Vector3 hitPos, Vector3 moveDir, bool hitEnemy, string source, GameObject weaponHitEffect, bool useSfx)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2338AFC) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void EnemyHitEffect(Vector3 hitPos, Vector3 moveDir, bool hitEnemy, EWeapon eWeapon, GameObject weaponHitEffect, bool useSfx)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2338DED) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SpawnPickupOrb(EPickup ePickup, Vector3 position)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2338F87) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (3)) and cannot be created as IL.");
	}

	public CircleWarning WarningSphere(Vector3 position, float radius, float time, Action completeAction)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2339041) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public bool WarningTube(Vector3 position, Vector3 dir, float radius, float distance, float time, Action completeAction)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23391F2) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void CheckChestSpawn(Enemy enemy)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23380B2) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SpawnChest(GameObject chestPrefab, Vector3 pos)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2339550) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public void SpawnChestForcePosition(GameObject chestPrefab, Vector3 pos)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23396E5) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private float GetChestDropChance(Enemy enemy)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23393B4) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private float GetChestDropTimeMultiplier()
	{
		throw new AnalysisFailedException("Writing IL for DivideRegByGlobalAction is not implemented.");
	}

	private void OnItemRemoved(EItem item, bool showEffect)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23398DF) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnItemAdded(EItem item)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2339B34) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void BanishItem(UnlockableBase unlockable)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2339D77) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void SpawnRockets(int num, float damage, float procCoefficient, string damageSource)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2339F11) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CDoSpawnRockets_003Ed__93))]
	private IEnumerator DoSpawnRockets(int num, float damage, float procCoefficient, string damageSource)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2339FC0) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public void MagnetEffect()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x233A0B6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void ElectricalPlugEffect()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x233A239) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void SpawnMirrorFx(Vector3 pos, Vector3 dir, float size)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x233A3EB) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void ZapEffect(Vector3 pos)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x233A617) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public DesertStorm GetDesertStorm()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x233A77D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void SpawnTornadoes(int amount)
	{
		throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x233A838) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SpawnTumbleWeeds(int amount)
	{
		throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x233A8E0) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void TrySpawnLuckQuest(Vector3 pos)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x233AA08) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void TrySpawnShotgunQuest(Vector3 pos)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x233AB28) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void TrySpawnKatanaQuest(Vector3 pos)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x233AC48) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void TakeItem(UnlockableBase data, Transform target, Vector3 targetOffset, float hoverTime = 1f, float moveTime = 1f, float scale = 1f)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x233AD8E) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void GiveItem(UnlockableBase data)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x233AE5A) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnMapGenerationComplete()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x233B071) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public void SpawnGhostProjectile(float damage, float duration, string damageSource)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x233CABD) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void AttachEnemyHpBar(Enemy enemy)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x233CE8A) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x233D03F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnPickup(Pickup pickup)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x233D684) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public EffectManager()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x233D8FF) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	static EffectManager()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x233DA8F) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}
}
