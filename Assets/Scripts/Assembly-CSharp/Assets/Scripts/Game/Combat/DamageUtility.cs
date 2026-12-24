using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Game.Combat
{
	public class DamageUtility
	{
		public const string enemyDamageSource = "Enemy";

		private static DamageContainer reuseDc;

		public static DamageContainer GetPlayerDamage(Enemy enemy, Vector3 direction, DcFlags flags)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22C3116) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static DamageContainer GetPlayerDamage(float damage, float knockback, Vector3 direction, Enemy enemy, string damageSource, DcFlags flags)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22C3248) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static bool CheckEvade(Enemy enemy)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22C33D8) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public static bool GetCritDamageMultiplier(float critChance, out float multiplier)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22C348E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static void ApplyExecute(DamageContainer dc)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22B10E4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		static DamageUtility()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22C361F) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
