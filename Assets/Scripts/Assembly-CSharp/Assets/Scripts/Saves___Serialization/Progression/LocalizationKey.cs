using System;
using Cpp2IlInjected;
using UnityEngine.Localization;

namespace Assets.Scripts.Saves___Serialization.Progression
{
	[Serializable]
	public class LocalizationKey
	{
		public string key;

		public LocalizedString localizedValue;

		public LocalizationKey(string key, LocalizedString localizedValue)
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x222D4A9) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}
	}
}
