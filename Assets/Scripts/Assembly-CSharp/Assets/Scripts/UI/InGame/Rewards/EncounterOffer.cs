using System;
using Assets.Scripts.Inventory__Items__Pickups;
using Cpp2IlInjected;

namespace Assets.Scripts.UI.InGame.Rewards
{
	[Serializable]
	public class EncounterOffer
	{
		public ERarity rarity;

		public EffectStat[] effects;

		public string GetEffectsDescription()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x221569E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void ApplyEffects(bool showInScoreUi = true)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22157CF) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public bool CanAccept(out string reason)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2215BE1) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}
