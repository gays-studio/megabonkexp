using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Localization;

namespace Assets.Scripts.UI.InGame.Rewards
{
	[CreateAssetMenu(menuName = "Me/EncounterData")]
	public class EncounterData : ScriptableObject
	{
		public EEncounter encounterType;

		public EncounterOffer[] offers;

		public LocalizedString localizedName;

		public LocalizedString localizedDescription;

		public string GetName()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2215328) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public string GetDescription()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2215348) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public EncounterOffer[] GetOffers()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22153C0) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public bool HasRarity()
		{
			throw new AnalysisFailedException("An action of type EqualRegisterSetAction at (0x2215624) is corrupt (Missing a comparison argument) and cannot be created as IL.");
		}
	}
}
