using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Actors.Enemies
{
	public class Enemy : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CDespawn_003Ed__111 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Enemy _003C_003E4__this;

			private float _003Ctime_003E5__2;

			private float _003CdesiredHeight_003E5__3;

			private Vector3 _003ClocalPos_003E5__4;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22F2CB4) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22F2D04) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			[DebuggerHidden]
			public _003CDespawn_003Ed__111(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22F2942) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22F2CD0) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
			}
		}

		[CompilerGenerated]
		private sealed class _003CStartTeleporting_003Ed__110 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Enemy _003C_003E4__this;

			public bool skipStart;

			public Vector3 toPosition;

			private float _003Ctime_003E5__2;

			private float _003CdesiredHeight_003E5__3;

			private Vector3 _003ClocalPos_003E5__4;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22F3454) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22F34A4) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			[DebuggerHidden]
			public _003CStartTeleporting_003Ed__110(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22F2D8E) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22F3470) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
			}
		}

		public AnimatedMesh animatedMesh;

		public Renderer renderer;

		public EnemyRenderer enemyRenderer;

		public Rigidbody rb;

		public CapsuleCollider collider;

		public EnemyMovementRb enemyMovement;

		public Material whiteMaterial;

		public EnemyDissolve dissolve;

		private float flashTime;

		public float maxHp;

		private float despawnAtTime;

		public EEnemyState state;

		private float eliteScaleMultiplier;

		private SpecialAttackController specialAttackController;

		public static int deaths;

		public static Action<Enemy, DamageContainer> A_EnemyDied;

		public static Action<Enemy> A_EnemyDiedPre;

		public static Action<Enemy> A_EnemySpawned;

		public static Action<Enemy> A_EnemyReleasedFromPool;

		public static Action<Enemy> A_TargetOfInterestSpawn;

		public static Action<Enemy, DamageContainer> A_Damage;

		public Action<Enemy, DamageContainer> A_DamageNonStatic;

		public static Action<Enemy> A_HealthChange;

		private float controlHp;

		private EEnemyFlag enemyFlag;

		private float maxDespawnTime;

		private float speedMultiplier;

		private EnemyStatusSymbols statusSymbols;

		private float armor;

		public static Action<Enemy, int, int> A_ArmorChanged;

		private EEnemyFlag eliteChallengeFlags;

		private Vector3 defaultScale;

		private Outline outline;

		public float teleportTime;

		public static float bossTeleportTime;

		public static float defaultTeleportTime;

		public static Action A_HpTamper;

		private float echoDamage;

		private float stopFlashTime;

		private float readyToFlashTime;

		public float flashInterval;

		private bool flashing;

		private bool isInvulnerable;

		public static Action<Enemy, bool> A_InvulnerableChanged;

		private bool isDyingNextFrame;

		private bool deathFunctionCalled;

		private float startTeleportThresholdDistance;

		private float lastTeleportTime;

		private List<AddDebuffContainer> _toAddBuffer;

		public Dictionary<EDebuff, EnemyDebuff> debuffs;

		public HashSet<EDebuff> debuffsToRemove;

		public Dictionary<EDebuff, AddDebuffContainer> debuffsToAdd;

		public Action<EDebuff> A_DebuffAdded;

		public Action<EDebuff> A_DebuffRemoved;

		private Dictionary<EDebuff, int> debuffCounts;

		private float nextVerifyTime;

		private float nextTeleportTimeCheck;

		private float teleportCheckInterval;

		private float minStayAtDistance;

		private float maxStayAtDistance;

		private bool allowSpecialAttacks;

		private float basePowerupDropChance;

		public EnemyData enemyData
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22ECCF4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x22ECD04) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		public float meshHeight
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22ECD15) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public float meshRadius
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22ECD35) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public Vector3 feetOffset
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22ECD5A) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public float hp
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22ECD78) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			set
			{
			}
		}

		public uint id
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22ECD96) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public int waveNumber
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22ECDB6) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			set
			{
			}
		}

		public Rigidbody target
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22ECDD7) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x22ECDE7) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		public float spawnedAtTime
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22ECE08) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public float extraKnockbackRes
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22ECE28) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			set
			{
			}
		}

		public int armorCurrent
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22EEBF6) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public int armorMax
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22EEC16) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public Transform followTarget
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22F2257) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x22F2267) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		public void InitEnemy(uint id, EnemyData enemyData, Vector3 pos, int waveNumber, EEnemyFlag flag = EEnemyFlag.None, bool canBeElite = true, float extraSizeMultiplier = 1f)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22ECF10) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public void SetSpeedMultiplier(float f)
		{
		}

		public void SetSwarmMultiplierHp(float f)
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x22EE320) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		public float GetSpeed()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22EE3AA) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public float GetExtraKnockback()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22EE4D8) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		public int GetMoney()
		{
			return 1;
		}

		private void Freeze()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22EE18B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void UnFreeze()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22EE4FB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void CheckScale()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22EE52B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void MakeChallenge()
		{
			CheckStatusSymbols();
		}

		private void CheckStatusSymbols()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22EE1E3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		public void Heal(int amount)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22EEACD) is corrupt (Mismatched instance parameter. Expecting an instance of System.Int32, actually {'this' (function parameter, type Assets.Scripts.Actors.Enemies.Enemy)}) and cannot be created as IL.");
		}

		private void SetBoss()
		{
			throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x22EDEAD) is corrupt (FieldRead is null) and cannot be created as IL.");
		}

		public void SetArmor(float newArmor, int current, int max)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22EDBDD) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void SetSummonerMiniboss()
		{
			throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x22EDF66) is corrupt (FieldRead is null) and cannot be created as IL.");
		}

		public bool IsStageBoss()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22EEC3D) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		public bool IsBoss()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22EE57D) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		public bool IsElite()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22EDC3D) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		public bool IsChallenge()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22EE4BD) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		public bool IsEliteChallenge()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22EEC60) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		public bool IsFinalBoss()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E0F7D) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		public void SetMinibossGoon(float hp)
		{
		}

		private void AddStatusSymbols()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22EE606) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void RemoveStatusSymbols()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22EE8E1) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void ResetUi()
		{
		}

		private void Awake()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22EED77) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnDestroy()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22EF147) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnStatusEffectAdded(EStatusEffect eStatusEffect, bool newEffect)
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x22EF414) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnStatusEffectRemoved(EStatusEffect eStatusEffect)
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x22EF454) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		[IteratorStateMachine(typeof(_003CStartTeleporting_003Ed__110))]
		private IEnumerator StartTeleporting(Vector3 toPosition, bool skipStart = false)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22EE11F) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		[IteratorStateMachine(typeof(_003CDespawn_003Ed__111))]
		private IEnumerator Despawn()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22EF4DD) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public void DamageFromPlayerWeapon(DamageContainer dc)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E4BE4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void DamageFromPlayerOther(DamageContainer dc)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E2FD4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void DamageExternal(DamageContainer dc)
		{
			Damage(dc);
		}

		public bool HasDebuff(EDebuff debuff)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22EFAE2) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public void ReleaseEcho()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E2BFC) is corrupt (Mismatched instance parameter. Expecting an instance of System.Enum, actually {'this' (function parameter, type Assets.Scripts.Actors.Enemies.Enemy)}) and cannot be created as IL.");
		}

		private void Damage(DamageContainer damageContainer)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22EF5C4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void MakeWhite()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22EFC5F) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Renderer, actually {'this' (function parameter, type Assets.Scripts.Actors.Enemies.Enemy)}) and cannot be created as IL.");
		}

		public void Kill(string damageSource = "Unkown")
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22EFCB1) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public bool CanTakeDamage()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x22EFB03) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void MakeInvulnerable(bool invulnerable)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22EFDED) is corrupt (Mismatched instance parameter. Expecting an instance of EnemyRenderer, actually {'this' (function parameter, type Assets.Scripts.Actors.Enemies.Enemy)}) and cannot be created as IL.");
		}

		public void DiedNextFrame()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22F0020) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		private void EnemyDied()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22F007A) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public void EnemyDied(DamageContainer dc)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22EFB5A) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnPaused(bool paused)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22F0108) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnDissolveFinished()
		{
			ReleaseToPool();
		}

		public void ReleaseToPoolNextFrame()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F0283) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		public void ReleaseToPool()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F0170) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public void MyFixedUpdate()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F038A) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public void AddDebuff(EDebuff eDebuff, DamageContainer dc, float duration, int stacks = 1)
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x22F14ED) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void AddDebuffImplementation(AddDebuffContainer debuffContainer)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F1273) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public void RemoveDebuff(EDebuff debuff, bool fromDeath)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F16CA) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public void DebuffTick()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F1888) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public void QueueClearAllDebuffs()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22EFEF0) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public void ClearAllDebuffs()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22EDCF9) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public void Charm(DamageContainer dc, float duration)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F1BCD) is corrupt (Method is non-static but don't have an instance) and cannot be created as IL.");
		}

		public void ReleaseCharm()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22F1FB7) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void FindTarget()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F1EAB) is corrupt (Mismatched instance parameter. Expecting an instance of GameManager, actually {'this' (function parameter, type Assets.Scripts.Actors.Enemies.Enemy)}) and cannot be created as IL.");
		}

		private void VerifyPosition()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F10CE) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public void TeleportToPlayer()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F2069) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (4)) and cannot be created as IL.");
		}

		private void TryDespawn()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22F0F2A) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public bool IsTeleporting()
		{
			throw new AnalysisFailedException("An action of type EqualRegisterSetAction at (0x22F2117) is corrupt (Missing a comparison argument) and cannot be created as IL.");
		}

		private void TryTeleport()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F08A6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public void StartSpecialAttack()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22F21F1) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public void EndSpecialAttack()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22F2221) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public void FollowTarget(Transform target)
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x22F2284) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}

		public void MyUpdate()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F22C6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public bool CanMove()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22F2167) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public bool IsRunningFromPlayer()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22F2308) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool IsStationary()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22EE468) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public int GetXp()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F2371) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		private void ResetMaterial()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22F11A4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public bool IsDead()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22E31FD) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		public bool IsDeadOrDyingNextFrame()
		{
			throw new AnalysisFailedException("An action of type NotEqualRegisterSetAction at (0x22E33E5) is corrupt (Missing a comparison argument) and cannot be created as IL.");
		}

		public Vector3 GetCenterPosition()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22EEBD3) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public Vector3 GetFeetPosition()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E8208) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public Vector3 GetHeadPosition()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F1EEA) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public Vector3 GetGroundCheckPosition()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F23AA) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public bool IsImportantEnemy()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F24B1) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		public float GetHeight()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22F24E5) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		public void DisableSpecialAttacks()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22F24F0) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public Vector3 GetBottomPosition()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F250A) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public float GetPowerupDropChance()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22F25B8) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		public float GetHpRatio()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22F25D0) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		public Enemy()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22F2680) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
