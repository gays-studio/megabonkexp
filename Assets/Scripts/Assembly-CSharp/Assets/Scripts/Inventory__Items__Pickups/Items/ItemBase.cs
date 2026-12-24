using System;
using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Cpp2IlInjected;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.Items
{
	public abstract class ItemBase
	{
		private string damageSource;

		public int amount;

		private ItemInventory itemInventoryRef;

		public Dictionary<EStat, StatModifiersContainer> statModifiers;

		public static Action<ItemBase> A_ItemAdded;

		public static Action<ItemBase> A_ItemRemoved;

		protected ItemBase(ItemInventory itemInventoryRef)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x227DA8D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		protected void SetStat(StatModifier statModifier)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x227DB36) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void AddAmount()
		{
		}

		public void RemoveAmount()
		{
		}

		public abstract void Init();

		public abstract void Cleanup();

		protected abstract void OnInitOrAmountChanged();

		public abstract void Tick();

		public abstract void PreAttack(DamageContainer dc, StatComponents itemAttackModifier);

		public abstract void ProcOnHitEffects(DamageContainer dc);

		public abstract bool HasOnHitEffectProc();

		public abstract bool HasPreAttackProc();

		public virtual void LateFixedUpdate()
		{
		}

		protected virtual Dictionary<string, object> GetLocalizationKeys()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x227DF12) is corrupt (Return value has a type of System.Int32, expecting an object of type System.Collections.Generic.Dictionary`2<System.String, System.Object>) and cannot be created as IL.");
		}

		public virtual string GetDescription(LocalizedString localizedString)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x227DF69) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}
