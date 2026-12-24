using System.Collections.Generic;
using Actors.Enemies;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;

namespace Assets.Scripts.Saves___Serialization.Progression.Stats
{
	public class StatTrackingUtility
	{
		private static HashSet<EEnemy> skeletonEnemies;

		private static HashSet<EEnemy> wispEnemies;

		private static HashSet<EEnemy> goblinEnemies;

		private static Dictionary<ECharacter, string> keysKillsCharacters;

		private static Dictionary<EEnemy, string> keysKillsEnemies;

		private static Dictionary<string, string> keysKillsSources;

		public static bool IsSkeleton(Enemy enemy)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22377B1) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static bool IsWisp(Enemy enemy)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2237851) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static bool IsGoblin(Enemy enemy)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22378F1) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static string GetKeyKillsCharacter(ECharacter character)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2237A1C) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public static string GetKeyKillsEnemy(Enemy enemy)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2237C10) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static string GetKeyKillsSource(DamageContainer dc)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2237E61) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		static StatTrackingUtility()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x223805C) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
