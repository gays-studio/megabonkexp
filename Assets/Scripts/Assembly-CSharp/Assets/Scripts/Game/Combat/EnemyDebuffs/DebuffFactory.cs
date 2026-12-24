using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;
using UnityEngine.Pool;

namespace Assets.Scripts.Game.Combat.EnemyDebuffs
{
	public static class DebuffFactory
	{
		private static Dictionary<EDebuff, ObjectPool<EnemyDebuff>> debuffPools;

		private static int created;

		private static int returned;

		private static int getted;

		public static void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22E196C) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public static void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22E1A4C) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public static void Reset()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E1B93) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public static EnemyDebuff GetDebuff(EDebuff eDebuff, Enemy enemy, DamageContainer dc, float duration, int stacks)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E1D15) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static ObjectPool<EnemyDebuff> CreatePool(EDebuff eDebuff, int maxObjects)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22E2019) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private static EnemyDebuff CreatePooledItem(EDebuff eDebuff, ObjectPool<EnemyDebuff> pool, int maxSize)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E2237) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static void ReturnDebuff(EDebuff eDebuff, EnemyDebuff enemyDebuff)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E2423) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static EnemyDebuff CreateDebuff(EDebuff eDebuff)
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanAction at (0x22E22DC) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnTakeFromPool(EnemyDebuff obj)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E26F3) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnReturnedToPool(EnemyDebuff obj)
		{
		}

		private static void OnDestroyPoolObject(EnemyDebuff obj)
		{
		}

		static DebuffFactory()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22E278F) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
