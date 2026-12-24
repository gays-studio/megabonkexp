using System;
using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Cpp2IlInjected;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive
{
	public abstract class PassiveAbility
	{
		public Dictionary<EStat, StatModifiersContainer> statModifiers;

		public static Action<EStat> A_StatModified;

		protected void SetStat(StatModifier statModifier)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22A7A1D) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public abstract void Init();

		public abstract void Cleanup();

		public abstract void Tick();

		public abstract EPassive GetPassiveType();

		public virtual string GetDescription(LocalizedString localizedString)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22A7B04) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected PassiveAbility()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22A7B59) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
