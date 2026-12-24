using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace Assets.Scripts.Saves___Serialization.Progression.Challenges
{
	public class ChallengesTracker
	{
		public const string MODIFIER_NO_MOVEMENT = "no_movement";

		public const string MODIFIER_NO_ITEMS = "no_items";

		public const string MODIFIER_NO_WEAPONS = "no_weapons";

		public const string MODIFIER_INVERTED_CONTROLS = "inverted_controls";

		public const string MODIFIER_BLIND = "blind";

		public const string MODIFIER_SPEEDRUN = "speedrun";

		public const string MODIFIER_CRYPT = "crypt";

		public const string MODIFIER_MINIMALIST = "minimalist";

		public const string MODIFIER_NO_XP = "no_xp";

		private static ChallengeWinCondition winCondition;

		public static ChallengeModifier[] challengeModifiers;

		private static HashSet<string> modifierNames;

		public const float silverAddPerChallenge = 0.01f;

		private static bool victory;

		public static Action<ChallengeData> A_ChallengeCompleted;

		public static void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2231DA4) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public static void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2235444) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private static void OnNewRunStarted()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x223BA8D) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public static ChallengeData GetCurrentChallenge()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223BFEB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static void Tick()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223C092) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void CleanupChallengeModifiers()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223B832) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static void CompleteChallenge()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223C1BE) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static bool HasChallengeModifier(string internalName)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223C681) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static List<string> GetChallengeModifiers()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x223C75A) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		private static void OnInventoryInitialized(PlayerInventory pinv)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223C78C) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static bool HasChallenge()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223CD4B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnGameOver()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223CE85) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnStagebossDefeated()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223D195) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		static ChallengesTracker()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x223D592) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
