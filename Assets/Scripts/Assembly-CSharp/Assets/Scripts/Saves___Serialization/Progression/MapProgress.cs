using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace Assets.Scripts.Saves___Serialization.Progression
{
	[Serializable]
	public class MapProgress
	{
		public HashSet<int> tierNotifications;

		public HashSet<int> tierChallengeNotifications;

		public bool newMapNotification;

		public int lastSelectTier;

		public List<int> completedTiers;

		public Dictionary<int, HashSet<ECharacter>> tierCompletionsWithCharacters;

		public Dictionary<int, int> numRunsByTier;

		public Dictionary<int, float> tierHighscores;

		public Dictionary<int, float> tierFastestTimes;

		public void OnRunFinished(ECharacter character, bool victory, int tier)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222E548) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public int GetNumTierRuns(int tier)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222E7C1) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public List<ECharacter> GetTierCompletionCharacters(int tier)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222E88F) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public void CompleteTier(int tier)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222E6C9) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public bool IsTierCompleted(int tier)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222E95F) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public void SetCompletedTime(float time)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222E9C8) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public void SetKills(int kills)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222EA82) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public string GetTierHighscoreString(int tier)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222EB69) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public string GetTierFastestTimeString(int tier)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222EC93) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public MapProgress()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x222EEAD) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
