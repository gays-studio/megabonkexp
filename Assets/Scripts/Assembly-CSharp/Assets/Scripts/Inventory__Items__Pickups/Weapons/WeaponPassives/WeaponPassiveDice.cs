using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponPassives
{
	public class WeaponPassiveDice : WeaponPassive
	{
		private int stacks;

		private float critPer6;

		private string movingStatName;

		private static float maxRollsUpgradesPerMinute;

		private float rollCooldown;

		private float nextRollTime;

		private float accumulatedCritChance;

		public override void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x226B850) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x226B930) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnStackAdded()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x226B9D1) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public WeaponPassiveDice(WeaponBase weaponBase) : base(weaponBase)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x226BB03) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
