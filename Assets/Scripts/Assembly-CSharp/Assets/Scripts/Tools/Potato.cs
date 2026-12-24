using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups;
using Cpp2IlInjected;

namespace Assets.Scripts.Tools
{
	public static class Potato
	{
		private static float lastCollisionTime;

		private static float noCollisionTimeThreshold;

		public static EPotatoFlags flags;

		public static float totalDamageDone;

		public static float dmgMin1;

		public static float dmgMin2;

		public static float dmgMin5;

		public static float dmgMin10;

		private static float dmgMin1Max;

		private static float dmgMin2Max;

		private static float dmgMin5Max;

		private static int totalKills;

		public static int killsMinute1;

		public static int killsMinute2;

		public static int killsMinute5;

		public static int killsMinute10;

		private static int maxKillsMinute1;

		private static int maxKillsMinute2;

		private static int maxKillsMinute5;

		private static int maxKillsMinute10;

		public static int enemyCollisionCalls;

		public static int playerDamageCalls;

		public static int damageBlocksCount;

		public static int damageTakenCount;

		public static int totalDamageTaken;

		private static int lastKillCount;

		private static int lastGoldCount;

		private static bool isRunning;

		private static float nextCheckTime;

		public static void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x221CA70) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public static void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x221D0D0) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private static void OnRunStarted()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x221D675) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		private static void OnRunOver()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x221D6CB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnRunEnded()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x221D73B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnPlayerCollided()
		{
		}

		public static void Update()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x221D836) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void TestInput()
		{
		}

		private static void CheckCollision()
		{
		}

		private static void VerifyKillCount()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x221DA1E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void VerifyGold()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x221DB72) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void VerifyHp()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x221DCF3) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnEnemyDamaged(Enemy enemy, DamageContainer dc)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x221E349) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void VerifyKillCountPerMinute()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x221DE67) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnHpTamper()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x221E67B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnEnemyCollision()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x221E71B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnDamageCalled()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x221E78B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnDamageStopped()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x221E7FB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnDamageTaken(PlayerHealth arg1, DamageContainer arg2, bool arg3)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x221E871) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void MarkPotato(EPotatoFlags flag, string message)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x221E243) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		static Potato()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x221E919) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
