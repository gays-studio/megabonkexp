using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponPassives
{
	public class WeaponPassiveBloodMagic : WeaponPassive
	{
		private int stacks;

		private float stackChance;

		private static string bloodMagicDamageSource;

		private static float maxRollsUpgradesPerMinute;

		private float rollCooldown;

		private float nextReadyTime;

		public override void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x226B263) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x226B393) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnEnemyDied(Enemy enemy, DamageContainer dc)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x226B539) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		public WeaponPassiveBloodMagic(WeaponBase weaponBase) : base(weaponBase)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x226B6F7) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		static WeaponPassiveBloodMagic()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x226B7A4) is corrupt (Mismatched instance parameter. Expecting an instance of System.Enum, actually {'il2cppMethodInfo' (type System.Reflection.MethodInfo)}) and cannot be created as IL.");
		}
	}
}
