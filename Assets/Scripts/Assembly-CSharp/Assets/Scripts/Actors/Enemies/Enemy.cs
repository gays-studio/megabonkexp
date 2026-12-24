using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.MapGeneration;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UIElements.Experimental;
using Utility;

namespace Assets.Scripts.Actors.Enemies
{
	public class Enemy : MonoBehaviour
	{
		public AnimatedMesh animatedMesh;

		public Renderer renderer;

		public EnemyRenderer enemyRenderer;

		public Rigidbody rb;

		public CapsuleCollider collider;

		public EnemyMovementRb enemyMovement;

		public Material whiteMaterial;

		public EnemyDissolve dissolve;

		private float flashTime = 0.08f;

		public float maxHp;

		private float despawnAtTime;

		public EEnemyState state;

		private float eliteScaleMultiplier = 1.5f;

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

		private float maxDespawnTime = 30f;

		private float speedMultiplier = 1f;

		private EnemyStatusSymbols statusSymbols;

		private float armor;

		public static Action<Enemy, int, int> A_ArmorChanged;

		private EEnemyFlag eliteChallengeFlags = EEnemyFlag.Elite | EEnemyFlag.Challenge;

		private Vector3 defaultScale = Vector3.one;

		private Outline outline;

		public float teleportTime = 0.75f;

		public static float bossTeleportTime = 2f;

		public static float defaultTeleportTime = 0.75f;

		public static Action A_HpTamper;

		private float echoDamage;

		private float stopFlashTime;

		private float readyToFlashTime;

		public float flashInterval = 0.14f;

		private bool flashing;

		private bool isInvulnerable;

		public static Action<Enemy, bool> A_InvulnerableChanged;

		private bool isDyingNextFrame;

		private bool deathFunctionCalled;

		private float startTeleportThresholdDistance;

		private float lastTeleportTime;

		private List<AddDebuffContainer> _toAddBuffer = new List<AddDebuffContainer>();

		public Dictionary<EDebuff, EnemyDebuff> debuffs = new Dictionary<EDebuff, EnemyDebuff>();

		public HashSet<EDebuff> debuffsToRemove = new HashSet<EDebuff>();

		public Dictionary<EDebuff, AddDebuffContainer> debuffsToAdd = new Dictionary<EDebuff, AddDebuffContainer>();

		public Action<EDebuff> A_DebuffAdded;

		public Action<EDebuff> A_DebuffRemoved;

		private Dictionary<EDebuff, int> debuffCounts = new Dictionary<EDebuff, int>
		{
			{ EDebuff.Stun, 0 },
			{ EDebuff.Freeze, 0 },
			{ EDebuff.Charm, 0 }
		};

		private float nextVerifyTime;

		private float nextTeleportTimeCheck;

		private float teleportCheckInterval;

		private float minStayAtDistance;

		private float maxStayAtDistance;

		private bool allowSpecialAttacks;

		private float basePowerupDropChance = 0.01f;

		public EnemyData enemyData { get; private set; }

		public float meshHeight { get; private set; }

		public float meshRadius { get; private set; }

		public Vector3 feetOffset { get; private set; }

		public float hp { get; set; }

		public uint id { get; private set; }

		public int waveNumber { get; set; }

		public Rigidbody target { get; private set; }

		public float spawnedAtTime { get; private set; }

		public float extraKnockbackRes { get; set; }

		public int armorCurrent { get; private set; }

		public int armorMax { get; private set; }

		public Transform followTarget { get; private set; }

		public void InitEnemy(uint id, EnemyData enemyData, Vector3 pos, int waveNumber, EEnemyFlag flag = EEnemyFlag.None, bool canBeElite = true, float extraSizeMultiplier = 1f)
		{
			deathFunctionCalled = false;
			base.gameObject.SetActive(value: true);
			base.gameObject.layer = LayerMask.NameToLayer("Enemy");
			this.enemyData = enemyData;
			this.id = id;
			this.waveNumber = waveNumber;
			spawnedAtTime = MyTime.time;
			isInvulnerable = false;
			isDyingNextFrame = false;
			speedMultiplier = 1f;
			echoDamage = 0f;
			enemyFlag = flag;
			SetArmor(0f, 0, 0);
			extraKnockbackRes = 0f;
			if (!IsElite() && canBeElite && MyRandom.random.NextDouble() < (double)EnemyStats.GetEliteChance(enemyData))
			{
				enemyFlag |= EEnemyFlag.Elite;
			}
			float num = PlayerStats.GetStat(EStat.EnemySizeMultiplier) * enemyData.rendererScale;
			if (IsElite())
			{
				num *= eliteScaleMultiplier;
			}
			animatedMesh.SetAnimation(enemyData.animation);
			renderer.transform.localScale = Vector3.one;
			renderer.transform.localRotation = Quaternion.Euler(enemyData.rendererRotationOffset);
			enemyRenderer.Set(enemyData);
			dissolve.enabled = false;
			float y = renderer.bounds.size.y;
			num *= extraSizeMultiplier;
			renderer.transform.localPosition = Vector3.down * (enemyData.rendererOffset.y + y * 0.5f) * num;
			renderer.transform.localPosition += new Vector3(enemyData.rendererOffset.x * num, 0f, enemyData.rendererOffset.z * num);
			renderer.transform.localScale = Vector3.one * num;
			meshHeight = renderer.bounds.size.y;
			if (enemyData.overrideHeight > 0f)
			{
				meshHeight = enemyData.overrideHeight * num;
			}
			meshRadius = Mathf.Max(renderer.bounds.size.x, renderer.bounds.size.z);
			dissolve.Reset();
			rb.mass = enemyData.mass;
			Vector3 position = pos + Vector3.up * (meshHeight * 0.5f);
			base.transform.position = position;
			rb.position = position;
			enemyMovement.Init();
			collider.radius = enemyData.colliderRadius * num;
			collider.height = meshHeight;
			if (enemyData.colliderCenter == Vector3.zero)
			{
				collider.center = Vector3.zero;
			}
			else
			{
				collider.center = enemyData.colliderCenter * num;
			}
			hp = EnemyStats.GetHp(this);
			controlHp = hp;
			maxHp = hp;
			target = GameManager.Instance.GetPlayerMovement().GetRb();
			despawnAtTime = 0f;
			state = EEnemyState.Default;
			teleportTime = defaultTeleportTime;
			ClearAllDebuffs();
			allowSpecialAttacks = true;
			if (flag == EEnemyFlag.SummonerMiniboss)
			{
				SetSummonerMiniboss();
			}
			else if (flag == EEnemyFlag.StageBoss || flag == EEnemyFlag.Boss)
			{
				SetBoss();
			}
			specialAttackController = null;
			if (enemyData.specialAttacks.Length != 0)
			{
				specialAttackController = new SpecialAttackController(this);
			}
			startTeleportThresholdDistance = GameManager.GetEnemyTeleportDistance() * UnityEngine.Random.Range(1f, 2f);
			teleportCheckInterval = (float)UnityEngine.Random.Range(1, 3) * 5f;
			nextTeleportTimeCheck = MyTime.time + teleportCheckInterval;
			StartCoroutine(StartTeleporting(base.transform.position, skipStart: true));
			if (enemyData.minStayAtDistance > 0f)
			{
				float num2 = UnityEngine.Random.Range(0.75f, 1.5f);
				minStayAtDistance = enemyData.minStayAtDistance * num2;
				maxStayAtDistance = enemyData.maxStayAtDistance * num2;
				startTeleportThresholdDistance = maxStayAtDistance * 1.5f;
			}
			if (MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.TimeFreeze))
			{
				Freeze();
			}
			debuffCounts = new Dictionary<EDebuff, int>
			{
				{ EDebuff.Stun, 0 },
				{ EDebuff.Freeze, 0 }
			};
			CheckStatusSymbols();
			A_EnemySpawned?.Invoke(this);
			if (IsBoss())
			{
				A_TargetOfInterestSpawn?.Invoke(this);
			}
		}

		public void SetSpeedMultiplier(float f)
		{
			speedMultiplier = f;
		}

		public void SetSwarmMultiplierHp(float f)
		{
			float num = hp * f;
			if (float.IsInfinity(num) || float.IsNaN(num))
			{
				hp = float.MaxValue;
				maxHp = float.MaxValue;
				controlHp = float.MaxValue;
			}
			else
			{
				hp = Mathf.Max(0f, num);
				maxHp = hp;
				controlHp = hp;
			}
		}

		public float GetSpeed()
		{
			if (IsStationary())
			{
				return 0f;
			}
			float num = (IsChallenge() ? 1.1f : 1f);
			return EnemyStats.GetSpeed(enemyData) * num * speedMultiplier;
		}

		public float GetExtraKnockback()
		{
			return extraKnockbackRes;
		}

		public int GetMoney()
		{
			return 1;
		}

		private void Freeze()
		{
			animatedMesh.Pause();
			enemyMovement.StopMovement();
		}

		private void UnFreeze()
		{
			animatedMesh.UnPause();
			enemyMovement.StartMovement();
		}

		private void CheckScale()
		{
			renderer.transform.localScale = defaultScale;
		}

		public void MakeChallenge()
		{
			CheckStatusSymbols();
		}

		private void CheckStatusSymbols()
		{
			if (IsBoss() || IsElite() || IsChallenge())
			{
				if (statusSymbols == null)
				{
					AddStatusSymbols();
				}
				if (statusSymbols != null)
				{
					statusSymbols.Set(IsElite(), IsBoss(), IsChallenge());
				}
			}
			else
			{
				RemoveStatusSymbols();
			}
		}

		public void Heal(int amount)
		{
			hp += amount;
			if (hp > maxHp)
			{
				hp = maxHp;
			}
			controlHp = hp;
			EffectManager.Instance.PopupText("+" + amount, Color.green, base.transform.position + Vector3.up, 18);
			A_HealthChange?.Invoke(this);
		}

		private void SetBoss()
		{
			CheckStatusSymbols();
			teleportTime = bossTeleportTime;
			enemyMovement.Init();
		}

		public void SetArmor(float newArmor, int current, int max)
		{
			armorCurrent = current;
			armorMax = max;
			armor = newArmor;
			A_ArmorChanged?.Invoke(this, current, max);
		}

		public void SetSummonerMiniboss()
		{
			SetBoss();
			int minibossCount = EnemyManager.Instance.summonerController.minibossCount;
			float num = 1f;
			if (minibossCount == 0)
			{
				num = 3f;
			}
			else if (minibossCount == 1)
			{
				num = 9f;
			}
			else if (minibossCount == 2)
			{
				num = 20f;
			}
			else if (minibossCount == 3)
			{
				num = 40f;
			}
			controlHp = EnemyStats.GetHp(this) * num;
			hp = EnemyStats.GetHp(this) * num;
			controlHp = hp;
			maxHp = hp;
			enemyMovement.Init();
			A_HealthChange?.Invoke(this);
		}

		public bool IsStageBoss()
		{
			return enemyFlag.HasFlagsAny(EEnemyFlag.StageBoss);
		}

		public bool IsBoss()
		{
			return enemyFlag.HasFlagsAny(EEnemyFlag.AnyBoss);
		}

		public bool IsElite()
		{
			return enemyFlag.HasFlagsAny(EEnemyFlag.Elite);
		}

		public bool IsChallenge()
		{
			return enemyFlag.HasFlagsAny(EEnemyFlag.Challenge);
		}

		public bool IsEliteChallenge()
		{
			return enemyFlag.HasFlagsAll(eliteChallengeFlags);
		}

		public bool IsFinalBoss()
		{
			return enemyFlag.HasFlagsAny(EEnemyFlag.FinalBoss);
		}

		public void SetMinibossGoon(float hp)
		{
			this.hp = hp;
			maxHp = hp;
			controlHp = hp;
		}

		private void AddStatusSymbols()
		{
			if (statusSymbols != null)
			{
				return;
			}
			GameObject gameObject = PoolManager.Instance.enemyStatusSymbolsPool.Get();
			if (!(gameObject == null))
			{
				statusSymbols = gameObject.GetComponent<EnemyStatusSymbols>();
				statusSymbols.gameObject.SetActive(value: true);
				statusSymbols.transform.SetParent(null);
				statusSymbols.transform.localScale = Vector3.one;
				statusSymbols.transform.position = renderer.transform.position + Vector3.up * (meshHeight + 0.5f);
				statusSymbols.transform.SetParent(renderer.transform);
			}
		}

		private void RemoveStatusSymbols()
		{
			if (!(statusSymbols == null))
			{
				statusSymbols.transform.SetParent(null);
				statusSymbols.transform.localScale = Vector3.one;
				statusSymbols.gameObject.SetActive(value: false);
				PoolManager.Instance.enemyStatusSymbolsPool.Release(statusSymbols.gameObject);
				statusSymbols = null;
			}
		}

		private void ResetUi()
		{
		}

		private void Awake()
		{
			MyTime.A_Pause += OnPaused;
			dissolve.A_DissolveFinished += OnDissolveFinished;
			PlayerStatusEffects.A_StatusEffectAdded += OnStatusEffectAdded;
			PlayerStatusEffects.A_StatusEffectRemoved += OnStatusEffectRemoved;
			teleportCheckInterval = 4f + (float)MyRandom.random.NextDouble() * 2f;
		}

		private void OnDestroy()
		{
			MyTime.A_Pause -= OnPaused;
			dissolve.A_DissolveFinished -= OnDissolveFinished;
			PlayerStatusEffects.A_StatusEffectAdded -= OnStatusEffectAdded;
			PlayerStatusEffects.A_StatusEffectRemoved -= OnStatusEffectRemoved;
		}

		private void OnStatusEffectAdded(EStatusEffect eStatusEffect, bool newEffect)
		{
			if (eStatusEffect == EStatusEffect.TimeFreeze)
			{
				Freeze();
			}
		}

		private void OnStatusEffectRemoved(EStatusEffect eStatusEffect)
		{
			if (eStatusEffect == EStatusEffect.TimeFreeze)
			{
				UnFreeze();
			}
		}

		private IEnumerator StartTeleporting(Vector3 toPosition, bool skipStart = false)
		{
			if (state == EEnemyState.Teleporting)
			{
				yield break;
			}
			collider.enabled = false;
			enemyMovement.StopMovement();
			state = EEnemyState.Teleporting;
			float time = 0f;
			float desiredHeight = (0f - meshHeight) * 1.25f;
			Vector3 localPos = renderer.transform.localPosition;
			if (!skipStart)
			{
				while (time < 1f)
				{
					time += MyTime.deltaTime / teleportTime;
					float num = Mathf.Lerp(0f, desiredHeight, Easing.InOutQuad(time));
					renderer.transform.localPosition = localPos + Vector3.up * num;
					yield return null;
				}
			}
			base.transform.position = toPosition;
			renderer.transform.localPosition = localPos + Vector3.up * desiredHeight;
			base.transform.rotation = Quaternion.LookRotation(VectorExtensions.XZVector(target.transform.position - base.transform.position));
			enemyMovement.SetDesiredRotation(target.transform.position);
			GameObject gameObject = PoolManager.Instance.enemySpawnFxPool.Get();
			if (gameObject != null)
			{
				gameObject.GetComponent<EnemySpawnParticles>().Set(this);
			}
			time = 0f;
			while (time < 1f)
			{
				time += MyTime.deltaTime / teleportTime;
				float num2 = Mathf.Lerp(desiredHeight, 0f, Easing.InOutQuad(time));
				renderer.transform.localPosition = localPos + Vector3.up * num2;
				yield return null;
			}
			state = EEnemyState.Default;
			renderer.transform.localPosition = localPos;
			collider.enabled = true;
			if (!MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.TimeFreeze))
			{
				enemyMovement.StartMovement();
			}
		}

		private IEnumerator Despawn()
		{
			if (state == EEnemyState.Teleporting || hp <= 0f)
			{
				yield break;
			}
			collider.enabled = false;
			enemyMovement.StopMovement();
			state = EEnemyState.Teleporting;
			float time = 0f;
			float desiredHeight = (0f - meshHeight) * 1.25f;
			Vector3 localPos = renderer.transform.localPosition;
			GameObject gameObject = PoolManager.Instance.enemySpawnFxPool.Get();
			if (gameObject != null)
			{
				gameObject.GetComponent<EnemySpawnParticles>().Set(this);
			}
			while (time < 1f)
			{
				time += MyTime.deltaTime / teleportTime;
				float num = Mathf.Lerp(0f, desiredHeight, Easing.InOutQuad(time));
				renderer.transform.localPosition = localPos + Vector3.up * num;
				yield return null;
			}
			state = EEnemyState.Default;
			renderer.transform.localPosition = localPos;
			collider.enabled = true;
			enemyMovement.StartMovement();
			ReleaseToPool();
		}

		public void DamageFromPlayerWeapon(DamageContainer dc)
		{
			Damage(dc);
			if (dc.procCoefficient > 0f)
			{
				MyPlayer.Instance.inventory.itemInventory.PostDamage(dc);
			}
		}

		public void DamageFromPlayerOther(DamageContainer dc)
		{
			Damage(dc);
			if (dc.procCoefficient > 0f)
			{
				MyPlayer.Instance.inventory.itemInventory.PostDamage(dc);
			}
		}

		public void DamageExternal(DamageContainer dc)
		{
			Damage(dc);
		}

		public bool HasDebuff(EDebuff debuff)
		{
			return debuffs.ContainsKey(debuff);
		}

		public void ReleaseEcho()
		{
			if (echoDamage > 0f)
			{
				DamageContainer damageContainer = new DamageContainer(0f, EDebuff.Echo.ToString());
				damageContainer.damage = echoDamage;
				damageContainer.damageEffect = EDamageEffect.Echo;
				damageContainer.enemy = this;
				DamageFromPlayerWeapon(damageContainer);
				echoDamage = 0f;
			}
		}

		private void Damage(DamageContainer damageContainer)
		{
			if (!CanTakeDamage())
			{
				return;
			}
			if (Math.Abs(controlHp - hp) > 2f)
			{
				A_HpTamper?.Invoke();
			}
			if (IsElite())
			{
				damageContainer.damage *= PlayerStats.GetStat(EStat.EliteDamageMultiplier);
			}
			if (HasDebuff(EDebuff.Echo))
			{
				echoDamage += damageContainer.damage;
				return;
			}
			if (armor > 0f && (damageContainer.flags & DcFlags.BypassAll) != DcFlags.BypassAll)
			{
				damageContainer.damage *= 1f - armor;
			}
			hp = Mathf.Clamp(hp - damageContainer.damage, 0f, float.MaxValue);
			controlHp = hp;
			if (hp <= 0f)
			{
				EnemyDied(damageContainer);
			}
			else if (SaveManager.Instance.config.cfVisualsSettings.damage_flash == 1 && MyTime.time > readyToFlashTime)
			{
				if (renderer != null)
				{
					renderer.material = whiteMaterial;
				}
				flashing = true;
				stopFlashTime = MyTime.time + flashTime;
				readyToFlashTime = stopFlashTime + flashInterval;
			}
			if (enemyData.despawnTime > 0f && despawnAtTime <= 0f)
			{
				despawnAtTime = MyTime.time + enemyData.despawnTime;
			}
			EffectManager.Instance.NewDamageNumbers(damageContainer, this);
			if (damageContainer.knockback > 0f)
			{
				enemyMovement.Knockback(damageContainer);
			}
			A_Damage?.Invoke(this, damageContainer);
			A_DamageNonStatic?.Invoke(this, damageContainer);
		}

		public void MakeWhite()
		{
			renderer.material = whiteMaterial;
			CancelInvoke("ResetMaterial");
		}

		public void Kill(string damageSource = "Unkown")
		{
			DamageContainer damageContainer = new DamageContainer(0f, damageSource);
			damageContainer.crit = false;
			damageContainer.damage = hp + 1f;
			damageContainer.direction = Vector3.zero;
			damageContainer.knockback = 0f;
			if (hp > damageContainer.damage)
			{
				damageContainer.damage = hp + 1f;
			}
			Damage(damageContainer);
		}

		public bool CanTakeDamage()
		{
			if (hp > 0f && state != EEnemyState.Teleporting)
			{
				return !isInvulnerable;
			}
			return false;
		}

		public void MakeInvulnerable(bool invulnerable)
		{
			isInvulnerable = invulnerable;
			enemyRenderer.SetInvulnerable(invulnerable);
			QueueClearAllDebuffs();
			A_InvulnerableChanged?.Invoke(this, invulnerable);
		}

		public void DiedNextFrame()
		{
			isDyingNextFrame = true;
			Invoke("EnemyDied", 0f);
		}

		private void EnemyDied()
		{
			EnemyDied(new DamageContainer(0f, "Unknown"));
		}

		public void EnemyDied(DamageContainer dc)
		{
			if (!deathFunctionCalled)
			{
				hp = 0f;
				controlHp = 0f;
				deathFunctionCalled = true;
				base.gameObject.layer = LayerMask.NameToLayer("Default");
				enemyMovement.StopMovement();
				EnemyBehaviour.DeathBehaviour(this);
				StopAllCoroutines();
				deaths++;
				A_EnemyDied?.Invoke(this, dc);
			}
		}

		private void OnPaused(bool paused)
		{
			enemyMovement.Pause(paused);
		}

		private void OnDissolveFinished()
		{
			ReleaseToPool();
		}

		public void ReleaseToPoolNextFrame()
		{
			Invoke("ReleaseToPool", 0f);
		}

		public void ReleaseToPool()
		{
			base.gameObject.SetActive(value: false);
			PoolManager.Instance.enemyPool.Release(base.gameObject);
			ClearAllDebuffs();
			A_EnemyReleasedFromPool?.Invoke(this);
		}

		public void MyFixedUpdate()
		{
			if (!base.gameObject.activeInHierarchy)
			{
				return;
			}
			if (allowSpecialAttacks && specialAttackController != null)
			{
				specialAttackController.Tick();
			}
			TryTeleport();
			TryDespawn();
			enemyMovement.MyFixedUpdate();
			EnemyBehaviour.FixedUpdate(this);
			VerifyPosition();
			if (flashing && MyTime.time > stopFlashTime)
			{
				flashing = false;
				ResetMaterial();
			}
			_toAddBuffer.Clear();
			foreach (AddDebuffContainer value in debuffsToAdd.Values)
			{
				_toAddBuffer.Add(value);
			}
			foreach (AddDebuffContainer item in _toAddBuffer)
			{
				AddDebuffImplementation(item);
			}
			debuffsToAdd.Clear();
		}

		public void AddDebuff(EDebuff eDebuff, DamageContainer dc, float duration, int stacks = 1)
		{
			if (!isInvulnerable)
			{
				if (debuffsToAdd.ContainsKey(eDebuff))
				{
					AddDebuffContainer value = debuffsToAdd[eDebuff];
					value.duration = Mathf.Max(debuffsToAdd[eDebuff].duration, duration);
					value.stacks += stacks;
					debuffsToAdd[eDebuff] = value;
				}
				else
				{
					AddDebuffContainer value2 = new AddDebuffContainer(eDebuff, dc, duration, stacks);
					debuffsToAdd.Add(eDebuff, value2);
				}
			}
		}

		private void AddDebuffImplementation(AddDebuffContainer debuffContainer)
		{
			if ((debuffContainer.eDebuff & EDebuff.DebuffsWithCap) != 0 && debuffCounts.ContainsKey(debuffContainer.eDebuff))
			{
				debuffCounts[debuffContainer.eDebuff]++;
				if (debuffCounts[debuffContainer.eDebuff] > EnemyStats.GetCapCC())
				{
					return;
				}
			}
			if (!debuffs.ContainsKey(debuffContainer.eDebuff))
			{
				EnemyDebuff debuff = DebuffFactory.GetDebuff(debuffContainer.eDebuff, this, debuffContainer.dc, debuffContainer.duration, debuffContainer.stacks);
				if (debuff != null)
				{
					debuffs.Add(debuffContainer.eDebuff, debuff);
				}
				A_DebuffAdded?.Invoke(debuffContainer.eDebuff);
			}
			else
			{
				debuffs[debuffContainer.eDebuff].Refresh(debuffContainer.duration, debuffContainer.stacks);
				A_DebuffAdded?.Invoke(debuffContainer.eDebuff);
			}
		}

		public void RemoveDebuff(EDebuff debuff, bool fromDeath)
		{
			if (debuffs.ContainsKey(debuff))
			{
				debuffs[debuff].OnRemove(fromDeath);
				DebuffFactory.ReturnDebuff(debuff, debuffs[debuff]);
				debuffs.Remove(debuff);
				A_DebuffRemoved?.Invoke(debuff);
			}
		}

		public void DebuffTick()
		{
			if (!base.gameObject.activeInHierarchy)
			{
				return;
			}
			foreach (EnemyDebuff value in debuffs.Values)
			{
				value.Tick();
				if (value.IsDone())
				{
					debuffsToRemove.Add(value.GetDebuffType());
				}
			}
			if (debuffsToRemove.Count <= 0)
			{
				return;
			}
			foreach (EDebuff item in debuffsToRemove)
			{
				RemoveDebuff(item, fromDeath: false);
			}
			debuffsToRemove.Clear();
		}

		public void QueueClearAllDebuffs()
		{
			foreach (EDebuff key in debuffs.Keys)
			{
				debuffsToRemove.Add(key);
			}
		}

		public void ClearAllDebuffs()
		{
			foreach (EnemyDebuff item in debuffs.Values.ToList())
			{
				RemoveDebuff(item.GetDebuffType(), fromDeath: true);
			}
			debuffs.Clear();
			debuffsToAdd.Clear();
		}

		public void Charm(DamageContainer dc, float duration)
		{
			AddDebuff(EDebuff.Charm, dc, duration);
			enemyMovement.state = EnemyMovementRb.State.Charmed;
			if (target == MyPlayer.Instance.playerMovement.GetRb())
			{
				FindTarget();
			}
			GameObject gameObject = PoolManager.Instance.charmPool.Get();
			if (gameObject != null)
			{
				gameObject.transform.position = GetHeadPosition() + Vector3.down;
			}
		}

		public void ReleaseCharm()
		{
			enemyMovement.state = EnemyMovementRb.State.Normal;
			target = GameManager.Instance.GetPlayerMovement().GetRb();
		}

		public void FindTarget()
		{
			target = GameManager.Instance.GetPlayerMovement().GetRb();
		}

		private void VerifyPosition()
		{
			if (!(MyTime.time < nextVerifyTime))
			{
				nextVerifyTime = MyTime.time + 5f;
				if (base.transform.position.y <= MapInfo.DespawnEnemyHeight() + 1f)
				{
					if (IsBoss())
					{
						TeleportToPlayer();
					}
					ReleaseToPoolNextFrame();
				}
			}
		}

		public void TeleportToPlayer()
		{
			Vector3 enemySpawnPosition = SpawnPositions.GetEnemySpawnPosition(enemyData);
			StartCoroutine(StartTeleporting(enemySpawnPosition, skipStart: true));
		}

		private void TryDespawn()
		{
			if (enemyData.despawnTime > 0f && despawnAtTime > 0f && MyTime.time > despawnAtTime && state != EEnemyState.Teleporting)
			{
				StartCoroutine(Despawn());
			}
		}

		public bool IsTeleporting()
		{
			return state == EEnemyState.Teleporting;
		}

		private void TryTeleport()
		{
			if (!CanMove() || MyTime.time < nextTeleportTimeCheck || IsTeleporting())
			{
				return;
			}
			nextTeleportTimeCheck = MyTime.time + teleportCheckInterval;
			if (!GameManager.Instance.isCrypt && !(enemyData.teleportCooldown <= 0f) && state == EEnemyState.Default && !(enemyMovement.distanceToTarget < startTeleportThresholdDistance) && !(MyTime.time < lastTeleportTime + enemyData.teleportCooldown))
			{
				Vector3 vector = target.position + (target.position - base.transform.position);
				if (vector.x > MapInfo.mapBoundsUpper.x)
				{
					vector.x = MapInfo.mapBoundsUpper.x - 1f;
				}
				else if (vector.x < MapInfo.mapBoundsLower.x)
				{
					vector.x = MapInfo.mapBoundsLower.x + 1f;
				}
				if (vector.z > MapInfo.mapBoundsUpper.z)
				{
					vector.z = MapInfo.mapBoundsUpper.z - 1f;
				}
				else if (vector.z < MapInfo.mapBoundsLower.z)
				{
					vector.z = MapInfo.mapBoundsLower.z + 1f;
				}
				RaycastHit[] hits = Physics.RaycastAll(vector + Vector3.up * 999f, Vector3.down, 9999f, GameManager.Instance.whatIsGroundAndObjects);
				RaycastHit raycastHit = SpawnPositions.FindHitClosestToPlayerY(hits, out var foundPosition);
				if (foundPosition)
				{
					Vector3 toPosition = raycastHit.point + Vector3.up * (meshHeight * 0.5f);
					lastTeleportTime = MyTime.time;
					StartCoroutine(StartTeleporting(toPosition));
				}
			}
		}

		public void StartSpecialAttack()
		{
			state = EEnemyState.Idle;
			enemyMovement.StopMovement();
		}

		public void EndSpecialAttack()
		{
			state = EEnemyState.Default;
			enemyMovement.StartMovement();
		}

		public void FollowTarget(Transform target)
		{
			followTarget = target;
			state = EEnemyState.FollowTarget;
			enemyMovement.StartMovement();
		}

		public void MyUpdate()
		{
			if (base.gameObject.activeInHierarchy)
			{
				enemyMovement.MyUpdate();
			}
		}

		public bool CanMove()
		{
			if (hp <= 0f)
			{
				return false;
			}
			if (state != EEnemyState.Default && state != EEnemyState.FollowTarget)
			{
				return false;
			}
			if (target != null && !rb.isKinematic)
			{
				return !GameManager.Instance.IsTimeFreeze();
			}
			return false;
		}

		public bool IsRunningFromPlayer()
		{
			if (enemyData.minStayAtDistance > 0f)
			{
				return enemyMovement.distanceToTarget < minStayAtDistance;
			}
			if (enemyData.isRunningFromPlayer)
			{
				return hp < maxHp;
			}
			return false;
		}

		private bool IsStationary()
		{
			if (enemyData.minStayAtDistance <= 0f)
			{
				return false;
			}
			if (enemyMovement.distanceToTarget > minStayAtDistance)
			{
				return enemyMovement.distanceToTarget < maxStayAtDistance;
			}
			return false;
		}

		public int GetXp()
		{
			if (IsElite())
			{
				return enemyData.GetEliteXp();
			}
			return enemyData.xp;
		}

		private void ResetMaterial()
		{
			if (hp > 0f)
			{
				renderer.material = enemyData.material;
			}
		}

		public bool IsDead()
		{
			return hp <= 0f;
		}

		public bool IsDeadOrDyingNextFrame()
		{
			if (hp <= 0f)
			{
				return true;
			}
			return isDyingNextFrame;
		}

		public Vector3 GetCenterPosition()
		{
			return base.transform.position;
		}

		public Vector3 GetFeetPosition()
		{
			return renderer.transform.position;
		}

		public Vector3 GetHeadPosition()
		{
			return base.transform.position + Vector3.up * meshHeight * 0.7f;
		}

		public Vector3 GetGroundCheckPosition()
		{
			return GetBottomPosition() + Vector3.up * 0.25f;
		}

		public bool IsImportantEnemy()
		{
			if (!IsElite())
			{
				return IsBoss();
			}
			return true;
		}

		public float GetHeight()
		{
			return meshHeight;
		}

		public void DisableSpecialAttacks()
		{
			allowSpecialAttacks = false;
		}

		public Vector3 GetBottomPosition()
		{
			return base.transform.position + Vector3.down * (meshHeight * 0.5f);
		}

		public float GetPowerupDropChance()
		{
			return basePowerupDropChance;
		}

		public float GetHpRatio()
		{
			return hp / maxHp;
		}
	}
}
