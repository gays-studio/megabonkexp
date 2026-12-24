using System.Collections.Generic;
using Actors.Enemies;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;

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
			return skeletonEnemies.Contains(enemy.enemyData.enemyName);
		}

		public static bool IsWisp(Enemy enemy)
		{
			return wispEnemies.Contains(enemy.enemyData.enemyName);
		}

		public static bool IsGoblin(Enemy enemy)
		{
			return goblinEnemies.Contains(enemy.enemyData.enemyName);
		}

		public static string GetKeyKillsCharacter(ECharacter character)
		{
			if (!keysKillsCharacters.ContainsKey(character))
			{
				keysKillsCharacters.Add(character, char.ToLower(character.ToString()[0]) + character.ToString().Substring(1) + "Kills");
			}
			return keysKillsCharacters[character];
		}

		public static string GetKeyKillsEnemy(Enemy enemy)
		{
			if (!keysKillsEnemies.ContainsKey(enemy.enemyData.enemyName))
			{
				keysKillsEnemies.Add(enemy.enemyData.enemyName, char.ToLower(enemy.enemyData.enemyName.ToString()[0]) + enemy.enemyData.enemyName.ToString().Substring(1) + "Kills");
			}
			return keysKillsEnemies[enemy.enemyData.enemyName];
		}

		public static string GetKeyKillsSource(DamageContainer dc)
		{
			if (!keysKillsSources.ContainsKey(dc.damageSource))
			{
				keysKillsSources.Add(dc.damageSource, char.ToLower(dc.damageSource[0]) + dc.damageSource.Substring(1) + "Kills");
			}
			return keysKillsSources[dc.damageSource];
		}

		static StatTrackingUtility()
		{
			skeletonEnemies = new HashSet<EEnemy>
			{
				EEnemy.Skeleton,
				EEnemy.SkeletonDusty,
				EEnemy.ArmoredSkeleton,
				EEnemy.GoldenSkeleton,
				EEnemy.XpSkeleton,
				EEnemy.ArmoredSkeletonDusty
			};
			wispEnemies = new HashSet<EEnemy>
			{
				EEnemy.Wisp
			};
			goblinEnemies = new HashSet<EEnemy>
			{
				EEnemy.Goblin,
				EEnemy.GoblinStrong,
				EEnemy.GoblinTank
			};
			keysKillsCharacters = new Dictionary<ECharacter, string>();
			keysKillsEnemies = new Dictionary<EEnemy, string>();
			keysKillsSources = new Dictionary<string, string>();
		}
	}
}
