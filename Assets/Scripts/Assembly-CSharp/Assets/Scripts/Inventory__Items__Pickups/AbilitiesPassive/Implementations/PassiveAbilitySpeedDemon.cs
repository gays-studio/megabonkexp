using Assets.Scripts.Actors;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{
	public class PassiveAbilitySpeedDemon : PassiveAbility
	{
		private float increaseInterval;

		private float increasePerInterval;

		private float speedIncrease;

		private float nextInterval;

		private float cap;

		private float updateStatsInterval;

		private float nextUpdateDamageTime;

		private float damagePerSpeedMultiplier;

		private float damagePerLevel;

		private int hitsToFullyResetSpeedMin;

		private int hitsToFullyResetSpeedMax;

		private int hitsToFullyResetSpeed;

		private int levelPerHitIncrease;

		public override void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22B1486) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22B16B7) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Tick()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22B18C3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		private void TickSpeedIncrease()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22B1A73) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void TickDamageIncrease()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22B1B97) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool CanTick()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22B1972) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		private void OnLevelup(int level)
		{
			throw new AnalysisFailedException("An action of type AddRegToRegAction at (0x22B1D73) is corrupt (Missing an argument) and cannot be created as IL.");
		}

		private void OnDamage(PlayerHealth ph, DamageContainer dc, bool brokeShield)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22B1E03) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		public override EPassive GetPassiveType()
		{
			return EPassive.SpeedDemon;
		}

		public PassiveAbilitySpeedDemon()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22A83AE) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
