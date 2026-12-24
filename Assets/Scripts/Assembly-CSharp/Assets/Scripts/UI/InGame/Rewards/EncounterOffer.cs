using System;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.UI.InGame.Rewards.Effects;
using Assets.Scripts.UI.Localization;

namespace Assets.Scripts.UI.InGame.Rewards
{
	[Serializable]
	public class EncounterOffer
	{
		public ERarity rarity;

		public EffectStat[] effects;

		public string GetEffectsDescription()
		{
			string text = "";
			if (effects[0].effectType == EEncounterEffect.StatChangeBalanceShrine)
			{
				text = LocalizationUtility.GetLocalizedString("Game_Ui", "BALANCE_SHRINE_TEXT") + "\n\n";
			}
			bool flag = true;
			for (int i = 0; i < effects.Length; i++)
			{
				string description = effects[i].GetDescription();
				if (flag)
				{
					text = text + description + "\n";
					flag = false;
				}
				else
				{
					text = text + "\n" + description;
				}
			}
			return text;
		}

		public void ApplyEffects(bool showInScoreUi = true)
		{
			EffectStat[] array = effects;
			foreach (EffectStat effectStat in array)
			{
				effectStat.ApplyEffect();
				string effectName = effectStat.GetEffectName();
				string effectNumber = effectStat.GetEffectNumber();
				if (showInScoreUi && (!(effectNumber == "") || !(effectName == "")))
				{
					UiManager.Instance.scoreUi.AddScore(effectName, effectNumber);
				}
			}
		}

		public bool CanAccept(out string reason)
		{
			reason = "";
			EffectStat[] array = effects;
			for (int i = 0; i < array.Length; i++)
			{
				if (!array[i].CanApplyEffect(out var reason2))
				{
					reason = reason2;
					return false;
				}
			}
			return true;
		}
	}
}
