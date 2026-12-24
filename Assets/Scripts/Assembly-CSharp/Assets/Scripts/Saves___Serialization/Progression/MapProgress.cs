using System;
using System.Collections.Generic;
using System.Linq;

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
			if (!numRunsByTier.ContainsKey(tier))
			{
				numRunsByTier[tier] = 0;
			}
			numRunsByTier[tier]++;
			if (victory)
			{
				if (!tierCompletionsWithCharacters.ContainsKey(tier))
				{
					tierCompletionsWithCharacters.Add(tier, new HashSet<ECharacter>());
				}
				tierCompletionsWithCharacters[tier].Add(character);
				CompleteTier(tier);
			}
		}

		public int GetNumTierRuns(int tier)
		{
			if (!numRunsByTier.ContainsKey(tier))
			{
				numRunsByTier[tier] = 0;
			}
			return numRunsByTier[tier];
		}

		public List<ECharacter> GetTierCompletionCharacters(int tier)
		{
			if (!tierCompletionsWithCharacters.ContainsKey(tier))
			{
				tierCompletionsWithCharacters[tier] = new HashSet<ECharacter>();
			}
			return tierCompletionsWithCharacters[tier].ToList();
		}

		public void CompleteTier(int tier)
		{
			if (!completedTiers.Contains(tier))
			{
				completedTiers.Add(tier);
				tierNotifications.Add(tier + 1);
				tierChallengeNotifications.Add(tier);
			}
		}

		public bool IsTierCompleted(int tier)
		{
			return completedTiers.Contains(tier);
		}

		public void SetCompletedTime(float time)
		{
			if (!tierFastestTimes.ContainsKey(lastSelectTier) || tierFastestTimes[lastSelectTier] > time)
			{
				tierFastestTimes[lastSelectTier] = time;
			}
		}

		public void SetKills(int kills)
		{
			if (!tierHighscores.ContainsKey(lastSelectTier) || (float)kills > tierHighscores[lastSelectTier])
			{
				tierHighscores[lastSelectTier] = kills;
			}
		}

		public string GetTierHighscoreString(int tier)
		{
			if (!tierHighscores.ContainsKey(tier))
			{
				return "-";
			}
			return "<size=110%><sprite name=skull></size> " + DamageNumbers.FormatDamageNumber(tierHighscores[tier]);
		}

		public string GetTierFastestTimeString(int tier)
		{
			if (!tierFastestTimes.ContainsKey(tier))
			{
				return "-";
			}
			TimeSpan timeSpan = TimeSpan.FromSeconds(tierFastestTimes[tier]);
			float num = (float)timeSpan.Seconds + (float)timeSpan.Milliseconds / 1000f;
			return "<size=110%><sprite name=clock></size> " + string.Format("{0:D2}:{1:00}<size=75%>.{2}</size>", timeSpan.Minutes, Math.Floor(num), (int)(num % 1f * 10f));
		}

		public MapProgress()
		{
			tierNotifications = new HashSet<int>();
			tierChallengeNotifications = new HashSet<int>();
			completedTiers = new List<int>();
			tierCompletionsWithCharacters = new Dictionary<int, HashSet<ECharacter>>();
			numRunsByTier = new Dictionary<int, int>();
			tierHighscores = new Dictionary<int, float>();
			tierFastestTimes = new Dictionary<int, float>();
		}
	}
}
