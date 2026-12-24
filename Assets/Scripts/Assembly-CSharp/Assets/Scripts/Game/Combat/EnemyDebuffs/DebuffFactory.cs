using System;
using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using UnityEngine.Pool;

namespace Assets.Scripts.Game.Combat.EnemyDebuffs
{
	public static class DebuffFactory
	{
		private static Dictionary<EDebuff, ObjectPool<EnemyDebuff>> debuffPools = new Dictionary<EDebuff, ObjectPool<EnemyDebuff>>();

		private static int created;

		private static int returned;

		private static int getted;

		public static void Init()
		{
			GameManager.A_StageStarted = (Action)Delegate.Combine(GameManager.A_StageStarted, new Action(Reset));
		}

		public static void Cleanup()
		{
			GameManager.A_StageStarted = (Action)Delegate.Remove(GameManager.A_StageStarted, new Action(Reset));
		}

		public static void Reset()
		{
			foreach (ObjectPool<EnemyDebuff> value in debuffPools.Values)
			{
				value.Clear();
			}
			debuffPools.Clear();
		}

		public static EnemyDebuff GetDebuff(EDebuff eDebuff, Enemy enemy, DamageContainer dc, float duration, int stacks)
		{
			if (!debuffPools.ContainsKey(eDebuff))
			{
				ObjectPool<EnemyDebuff> value = CreatePool(eDebuff, EnemyManager.maxNumEnemiesPooled * 2);
				debuffPools.Add(eDebuff, value);
			}
			EnemyDebuff enemyDebuff = debuffPools[eDebuff].Get();
			if (enemyDebuff != null)
			{
				enemyDebuff.Set(enemy, dc, duration, stacks);
			}
			else
			{
				MyLogger.LogError("Failed to get debuff, maybe pool limit reached: " + eDebuff);
			}
			return enemyDebuff;
		}

		private static ObjectPool<EnemyDebuff> CreatePool(EDebuff eDebuff, int maxObjects)
		{
			ObjectPool<EnemyDebuff> newPool = null;
			newPool = new ObjectPool<EnemyDebuff>(() => CreatePooledItem(eDebuff, newPool, maxObjects), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, maxObjects, maxObjects);
			return newPool;
		}

		private static EnemyDebuff CreatePooledItem(EDebuff eDebuff, ObjectPool<EnemyDebuff> pool, int maxSize)
		{
			if (pool.CountAll >= maxSize)
			{
				return null;
			}
			return CreateDebuff(eDebuff);
		}

		public static void ReturnDebuff(EDebuff eDebuff, EnemyDebuff enemyDebuff)
		{
			debuffPools[eDebuff].Release(enemyDebuff);
		}

		private static EnemyDebuff CreateDebuff(EDebuff eDebuff)
		{
			switch (eDebuff)
			{
			case EDebuff.Burn:
				return new DebuffFire();
			case EDebuff.Freeze:
				return new DebuffIce();
			case EDebuff.Poison:
				return new DebuffPoison();
			case EDebuff.Stun:
				return new DebuffStun();
			case EDebuff.Echo:
				return new DebuffEcho();
			case EDebuff.Bloodmark:
				return new DebuffBloodmark();
			default:
				throw new Exception("Debuff factory not implemented for: " + eDebuff);
			}
		}

		private static void OnTakeFromPool(EnemyDebuff obj)
		{
			obj?.ResetState();
		}

		private static void OnReturnedToPool(EnemyDebuff obj)
		{
		}

		private static void OnDestroyPoolObject(EnemyDebuff obj)
		{
		}
	}
}
