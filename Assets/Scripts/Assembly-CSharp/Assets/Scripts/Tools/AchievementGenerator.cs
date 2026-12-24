using System.Collections.Generic;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Progression;
using Cpp2IlInjected;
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

		private static Dictionary<(ECharacter, ESkinType), string> skinAchievementNameCache;

		private string GetPath()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x221BF38) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.Il2CppString) and cannot be created as IL.");
		}

		public static int GetSkinAchValue(ESkinType skinType)
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x221BF40) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}

		private string GetSkinAchValueStat(ESkinType skinType, ECharacter character)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x221BFBE) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private LocalizedString GetLocalizedDescription(ESkinType skinType)
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x221C100) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}

		private List<LocalizationKey> GetLocalizedKeys(ESkinType skinType, CharacterData characterData)
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x221C1CF) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}

		public static string GetSkinAchievementName(ECharacter character, ESkinType skinType)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x221C712) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		private static EAchievementDifficulty GetSkinDifficulty(ESkinType skinType)
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x221C8C0) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}

		static AchievementGenerator()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x221C92F) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
