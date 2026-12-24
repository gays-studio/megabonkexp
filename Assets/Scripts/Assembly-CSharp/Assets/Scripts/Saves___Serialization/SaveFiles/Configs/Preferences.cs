using System.Collections.Generic;
using Assets.Scripts._Data.Hats;
using Cpp2IlInjected;

namespace Assets.Scripts.Saves___Serialization.SaveFiles.Configs
{
	public class Preferences
	{
		public Dictionary<ECharacter, int> characterSkins;

		public Dictionary<ECharacter, EHat> characterHats;

		public ECharacter selectedCharacter;

		public bool hasShownUnlocks;

		public bool hasShownQuests;

		public bool hasShownShop;

		public bool hasShownLeaderboards;

		public bool hasShownQuickQuests;

		public bool hasShownWarningForChestSkip;

		public void Init()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2229D99) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public void SetCharacterHat(ECharacter character, EHat hat)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222D055) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public EHat GetCharacterHat(ECharacter character)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222D0F1) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public Preferences()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x222A801) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
