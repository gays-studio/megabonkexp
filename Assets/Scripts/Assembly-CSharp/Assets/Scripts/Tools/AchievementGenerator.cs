using System.Collections.Generic;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Progression;
using UnityEngine;
using UnityEngine.Localization;

namespace Assets.Scripts.Tools
{
	public class AchievementGenerator : MonoBehaviour
	{
		public LocalizedString stageBossLocalizedKey;

		public LocalizedString tierLocalizedKey;

		public LocalizedString finalBossLocalizedKey;

		public LocalizedString rankLocalizedKey;

		public LocalizedString localizedKills;

		public LocalizedString localizedLevel;

		public LocalizedString localizedFinalBoss;

		public LocalizedString localizedSpeedrun;

		public LocalizedString localizedGold;

		public DataManager dataManager;

		private static Dictionary<(ECharacter, ESkinType), string> skinAchievementNameCache = new Dictionary<(ECharacter, ESkinType), string>();

		private string GetPath()
		{
			return "Assets/Scripts/_Data/Progression/Achievements/Skins";
		}

		public static int GetSkinAchValue(ESkinType skinType)
		{
			return skinType switch
			{
				ESkinType.Kills => 15000,
				ESkinType.Speedrun => 6,
				ESkinType.FinalBoss => 0,
				ESkinType.Gold => 100,
				ESkinType.Extra1 => 50000,
				ESkinType.Extra2 => 100000,
				ESkinType.Extra3 => 250000,
				ESkinType.Extra4 => 500000,
				_ => 0,
			};
		}

		private string GetSkinAchValueStat(ESkinType skinType, ECharacter character)
		{
			switch (skinType)
			{
			case ESkinType.Kills:
			case ESkinType.Extra1:
			case ESkinType.Extra2:
				return char.ToLower(character.ToString()[0]) + character.ToString().Substring(1) + "Kills";
			case ESkinType.Gold:
				return character.ToString().ToLower() + "Rank";
			default:
				return "";
			}
		}

		private LocalizedString GetLocalizedDescription(ESkinType skinType)
		{
			return skinType switch
			{
				ESkinType.Kills => localizedKills,
				ESkinType.Extra1 => localizedKills,
				ESkinType.Extra2 => localizedKills,
				ESkinType.Speedrun => localizedSpeedrun,
				ESkinType.FinalBoss => localizedFinalBoss,
				ESkinType.Gold => localizedGold,
				_ => null,
			};
		}

		private List<LocalizationKey> GetLocalizedKeys(ESkinType skinType, CharacterData characterData)
		{
			return skinType switch
			{
				ESkinType.Kills => new List<LocalizationKey>
				{
					new LocalizationKey("character", characterData.localizedName)
				},
				ESkinType.Extra1 => new List<LocalizationKey>
				{
					new LocalizationKey("character", characterData.localizedName)
				},
				ESkinType.Extra2 => new List<LocalizationKey>
				{
					new LocalizationKey("character", characterData.localizedName)
				},
				ESkinType.Speedrun => new List<LocalizationKey>
				{
					new LocalizationKey("character", characterData.localizedName),
					new LocalizationKey("stage_boss", stageBossLocalizedKey)
				},
				ESkinType.FinalBoss => new List<LocalizationKey>
				{
					new LocalizationKey("character", characterData.localizedName),
					new LocalizationKey("tier", tierLocalizedKey),
					new LocalizationKey("final_boss", finalBossLocalizedKey)
				},
				ESkinType.Gold => new List<LocalizationKey>
				{
					new LocalizationKey("character", characterData.localizedName),
					new LocalizationKey("rank", rankLocalizedKey)
				},
				_ => null,
			};
		}

		public static string GetSkinAchievementName(ECharacter character, ESkinType skinType)
		{
			(ECharacter, ESkinType) key = (character, skinType);
			if (skinAchievementNameCache.TryGetValue(key, out var value))
			{
				return value;
			}
			string arg = char.ToLower(character.ToString()[0]) + character.ToString().Substring(1);
			value = $"a_skin_{arg}{skinType}";
			skinAchievementNameCache[key] = value;
			return value;
		}

		private static EAchievementDifficulty GetSkinDifficulty(ESkinType skinType)
		{
			return skinType switch
			{
				ESkinType.Kills => EAchievementDifficulty.Easy,
				ESkinType.Speedrun => EAchievementDifficulty.Hard,
				ESkinType.FinalBoss => EAchievementDifficulty.Hard,
				ESkinType.Gold => EAchievementDifficulty.Hard,
				ESkinType.Extra1 => EAchievementDifficulty.Medium,
				ESkinType.Extra2 => EAchievementDifficulty.Medium,
				ESkinType.Extra3 => EAchievementDifficulty.Medium,
				ESkinType.Extra4 => EAchievementDifficulty.Hard,
				_ => EAchievementDifficulty.Medium,
			};
		}
	}
}
