using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory.Stats
{
	public static class EnemyStats
	{
		private static float overrideMaxSpeedAtTime;

		private static float maxSpeedMultiplier;

		private static float maxSpeedMultiplierOverride;

		private static int maxStunsAndFreezes;

		private static float startStunImmunityAtTime;

		private static float decreaseCcImmunityOverTime;

		private static int lastFoundCcCap;

		private static float lastFoundCcCapTime;

		private static float startPenetrationAtTime;

		private static float penetrationPerMinute;

		public static float GetHp(Enemy enemy)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22584CA) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static float GetSpeed(EnemyData enemyData)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2258995) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static float GetMaxSpeed()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2258CD2) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		public static float GetDamage(Enemy enemy)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2258DDD) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static float GetEliteChance(EnemyData enemyData)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2258F04) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static float GetKnockbackResistance(Enemy enemy)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2258F6F) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static int GetCapCC()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x22590CE) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static float GetEvasionAndArmorPenetration()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22592CC) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static float GetParkourMultiplier()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2258C46) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		static EnemyStats()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2259427) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
