using System;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Utility;

namespace Assets.Scripts.Tools
{
	public static class Potato
	{
		private static float lastCollisionTime = 0f;

		private static float noCollisionTimeThreshold = 60f;

		public static EPotatoFlags flags;

		public static float totalDamageDone;

		public static float dmgMin1;

		public static float dmgMin2;

		public static float dmgMin5;

		public static float dmgMin10;

		private static float dmgMin1Max = 100000f;

		private static float dmgMin2Max = 500000f;

		private static float dmgMin5Max = 5000000f;

		private static int totalKills;

		public static int killsMinute1;

		public static int killsMinute2;

		public static int killsMinute5;

		public static int killsMinute10;

		private static int maxKillsMinute1 = 500;

		private static int maxKillsMinute2 = 2000;

		private static int maxKillsMinute5 = 10000;

		private static int maxKillsMinute10 = 50000;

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
			GameManager.A_RunStarted = (Action)Delegate.Combine(GameManager.A_RunStarted, new Action(OnRunStarted));
			MyPlayer.A_Collided = (Action)Delegate.Combine(MyPlayer.A_Collided, new Action(OnPlayerCollided));
			Enemy.A_Damage = (Action<Enemy, DamageContainer>)Delegate.Combine(Enemy.A_Damage, new Action<Enemy, DamageContainer>(OnEnemyDamaged));
			Enemy.A_HpTamper = (Action)Delegate.Combine(Enemy.A_HpTamper, new Action(OnHpTamper));
			MyPlayer.A_CollidedEnemy = (Action)Delegate.Combine(MyPlayer.A_CollidedEnemy, new Action(OnEnemyCollision));
			PlayerHealth.A_DamagePlayerCalled = (Action)Delegate.Combine(PlayerHealth.A_DamagePlayerCalled, new Action(OnDamageCalled));
			PlayerHealth.A_StoppedDamage = (Action)Delegate.Combine(PlayerHealth.A_StoppedDamage, new Action(OnDamageStopped));
			PlayerHealth.A_TakeDamage = (Action<PlayerHealth, DamageContainer, bool>)Delegate.Combine(PlayerHealth.A_TakeDamage, new Action<PlayerHealth, DamageContainer, bool>(OnDamageTaken));
			GameManager.A_GameOver = (Action)Delegate.Combine(GameManager.A_GameOver, new Action(OnRunOver));
		}

		public static void Cleanup()
		{
			GameManager.A_RunStarted = (Action)Delegate.Remove(GameManager.A_RunStarted, new Action(OnRunStarted));
			MyPlayer.A_Collided = (Action)Delegate.Remove(MyPlayer.A_Collided, new Action(OnPlayerCollided));
			Enemy.A_Damage = (Action<Enemy, DamageContainer>)Delegate.Remove(Enemy.A_Damage, new Action<Enemy, DamageContainer>(OnEnemyDamaged));
			Enemy.A_HpTamper = (Action)Delegate.Remove(Enemy.A_HpTamper, new Action(OnHpTamper));
			MyPlayer.A_CollidedEnemy = (Action)Delegate.Remove(MyPlayer.A_CollidedEnemy, new Action(OnEnemyCollision));
			PlayerHealth.A_DamagePlayerCalled = (Action)Delegate.Remove(PlayerHealth.A_DamagePlayerCalled, new Action(OnDamageCalled));
			PlayerHealth.A_StoppedDamage = (Action)Delegate.Remove(PlayerHealth.A_StoppedDamage, new Action(OnDamageStopped));
			PlayerHealth.A_TakeDamage = (Action<PlayerHealth, DamageContainer, bool>)Delegate.Remove(PlayerHealth.A_TakeDamage, new Action<PlayerHealth, DamageContainer, bool>(OnDamageTaken));
			GameManager.A_GameOver = (Action)Delegate.Remove(GameManager.A_GameOver, new Action(OnRunOver));
		}

		private static void OnRunStarted()
		{
			lastCollisionTime = 0f;
			nextCheckTime = 0f;
			flags = EPotatoFlags.None;
			totalDamageDone = 0f;
			dmgMin1 = 0f;
			dmgMin2 = 0f;
			dmgMin5 = 0f;
			dmgMin10 = 0f;
			totalKills = 0;
			killsMinute1 = 0;
			killsMinute2 = 0;
			killsMinute5 = 0;
			killsMinute10 = 0;
			enemyCollisionCalls = 0;
			playerDamageCalls = 0;
			damageBlocksCount = 0;
			damageTakenCount = 0;
			totalDamageTaken = 0;
			lastKillCount = 0;
			lastGoldCount = 0;
			isRunning = true;
		}

		private static void OnRunOver()
		{
			isRunning = false;
		}

		private static void OnRunEnded()
		{
			isRunning = false;
		}

		private static void OnPlayerCollided()
		{
			lastCollisionTime = MyTime.time;
		}

		public static void Update()
		{
			if (isRunning && !(MyPlayer.Instance == null) && MyPlayer.Instance.inventory != null && !(GameManager.Instance == null) && GameManager.Instance.IsPlaying())
			{
				VerifyKillCount();
				VerifyGold();
				VerifyHp();
				VerifyKillCountPerMinute();
			}
		}

		private static void TestInput()
		{
		}

		private static void CheckCollision()
		{
		}

		private static void VerifyKillCount()
		{
			if ((flags & EPotatoFlags.Kills) == EPotatoFlags.None)
			{
				int stat = RunStats.GetStat(EMyStat.kills);
				int num = (int)((float)EnemyManager.maxNumEnemiesPooled * 1.5f);
				if (stat - lastKillCount > num)
				{
					MarkPotato(EPotatoFlags.Kills, "SPIKE IN KILLS");
				}
				lastKillCount = stat;
			}
		}

		private static void VerifyGold()
		{
			if ((flags & EPotatoFlags.Gold) == EPotatoFlags.None)
			{
				int goldInt = MyPlayer.Instance.inventory.goldInt;
				int num = (int)((float)PlayerInventory.maxGoldPerFrame * 1.1f);
				if (goldInt - lastGoldCount > num)
				{
					MarkPotato(EPotatoFlags.Gold, "SPIKE IN GOLD");
				}
				lastGoldCount = goldInt;
			}
		}

		private static void VerifyHp()
		{
			if ((flags & EPotatoFlags.Hp) == EPotatoFlags.None)
			{
				PlayerHealth playerHealth = MyPlayer.Instance.inventory.playerHealth;
				float num = (float)PlayerHealth.maxMaxHp * 1.2f;
				if ((float)playerHealth.hp > num || (float)playerHealth.maxHp > num || playerHealth.shield > num)
				{
					MarkPotato(EPotatoFlags.Hp, "INVALID MAX HP");
				}
			}
		}

		private static void OnEnemyDamaged(Enemy enemy, DamageContainer dc)
		{
			if ((flags & EPotatoFlags.Damage) != EPotatoFlags.None || !(dc.damage >= 0f))
			{
				return;
			}
			int num = ((dc.damage > (float)int.MaxValue) ? int.MaxValue : ((int)dc.damage));
			if (totalDamageDone > (float)(int.MaxValue - num))
			{
				totalDamageDone = int.MaxValue;
			}
			else
			{
				totalDamageDone += num;
			}
			if (MyTime.runTimer <= 60f)
			{
				dmgMin1 = totalDamageDone;
				if (dmgMin1 > dmgMin1Max)
				{
					MarkPotato(EPotatoFlags.Damage, "TOO MUCH DAMAGE IN 1 MINUTE");
				}
			}
			if (MyTime.runTimer <= 120f)
			{
				dmgMin2 = totalDamageDone;
				if (dmgMin2 > dmgMin2Max)
				{
					MarkPotato(EPotatoFlags.Damage, "TOO MUCH DAMAGE IN 2 MINUTES");
				}
			}
			if (MyTime.runTimer <= 300f)
			{
				dmgMin5 = totalDamageDone;
				if (dmgMin5 > dmgMin5Max)
				{
					MarkPotato(EPotatoFlags.Damage, "TOO MUCH DAMAGE IN 5 MINUTES");
				}
			}
			if (MyTime.runTimer <= 600f)
			{
				dmgMin10 = totalDamageDone;
			}
		}

		private static void VerifyKillCountPerMinute()
		{
			if ((flags & EPotatoFlags.KillsPerMinute) != EPotatoFlags.None || MyTime.time < nextCheckTime)
			{
				return;
			}
			nextCheckTime = MyTime.time + 5f;
			int stat = RunStats.GetStat(EMyStat.kills);
			if (MyTime.runTimer <= 60f)
			{
				killsMinute1 = stat;
				if (killsMinute1 > maxKillsMinute1)
				{
					MarkPotato(EPotatoFlags.KillsPerMinute, "TOO MUCH KILLS IN 1 MINUTE");
				}
			}
			if (MyTime.runTimer <= 120f)
			{
				killsMinute2 = stat;
				if (killsMinute2 > maxKillsMinute2)
				{
					MarkPotato(EPotatoFlags.KillsPerMinute, "TOO MUCH KILLS IN 2 MINUTES");
				}
			}
			if (MyTime.runTimer <= 300f)
			{
				killsMinute5 = stat;
				if (killsMinute5 > maxKillsMinute5)
				{
					MarkPotato(EPotatoFlags.KillsPerMinute, "TOO MUCH KILLS IN 5 MINUTES");
				}
			}
			if (MyTime.runTimer <= 600f)
			{
				killsMinute10 = stat;
				if (killsMinute10 > maxKillsMinute10)
				{
					MarkPotato(EPotatoFlags.KillsPerMinute, "TOO MUCH KILLS IN 10 MINUTES");
				}
			}
		}

		private static void OnHpTamper()
		{
			if ((flags & EPotatoFlags.HpTamper) == EPotatoFlags.None)
			{
				MarkPotato(EPotatoFlags.HpTamper, "HP TAMPERING");
			}
		}

		private static void OnEnemyCollision()
		{
			enemyCollisionCalls++;
		}

		private static void OnDamageCalled()
		{
			playerDamageCalls++;
		}

		private static void OnDamageStopped()
		{
			damageBlocksCount++;
		}

		private static void OnDamageTaken(PlayerHealth arg1, DamageContainer arg2, bool arg3)
		{
			totalDamageTaken += (int)arg2.damage;
		}

		private static void MarkPotato(EPotatoFlags flag, string message)
		{
			if (!(MapController.runConfig.challenge != null))
			{
				flags |= flag;
			}
		}
	}
}
