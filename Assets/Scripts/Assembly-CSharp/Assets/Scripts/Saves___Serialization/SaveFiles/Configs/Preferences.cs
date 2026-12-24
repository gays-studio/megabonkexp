using System;
using System.Collections.Generic;
using Assets.Scripts._Data.Hats;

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
			foreach (ECharacter value in Enum.GetValues(typeof(ECharacter)))
			{
				if (!characterSkins.ContainsKey(value))
				{
					characterSkins.Add(value, 0);
				}
			}
			foreach (ECharacter value2 in Enum.GetValues(typeof(ECharacter)))
			{
				if (!characterHats.ContainsKey(value2))
				{
					characterHats.Add(value2, EHat.None);
				}
			}
		}

		public void SetCharacterHat(ECharacter character, EHat hat)
		{
			if (characterHats.ContainsKey(character))
			{
				characterHats[character] = hat;
			}
			else
			{
				characterHats.Add(character, hat);
			}
		}

		public EHat GetCharacterHat(ECharacter character)
		{
			if (!characterHats.ContainsKey(character))
			{
				characterHats.Add(character, EHat.None);
			}
			return characterHats[character];
		}

		public Preferences()
		{
			characterSkins = new Dictionary<ECharacter, int>();
			characterHats = new Dictionary<ECharacter, EHat>();
		}
	}
}
