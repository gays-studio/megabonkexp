using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups;
using Cpp2IlInjected;
using MilkShake;
using UnityEngine;

namespace Assets.Scripts.Camera
{
	public class CameraShakerController : MonoBehaviour
	{
		public Shaker shaker;

		public ShakePreset damageShake;

		public ShakePreset objectImpactShake;

		public ShakePreset grindShake;

		public ShakePreset pylonSpawnShake;

		private float damageShakeCooldown;

		private float damageNextShakeReadyTime;

		private ShakeInstance grindShakeInstance;

		private void Awake()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22E52A9) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnDestroy()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22E5759) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void Start()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E5B25) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnSettingUpdated(string setting, object oldValue, object newValue)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E5CF9) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		private void OnDamage(PlayerHealth ph, DamageContainer dc, bool shieldDamage)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E5DED) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		private void OnObjectImpact(float shakeMultiplier)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E5EA8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnGrindToggle(bool isGrinding)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E5ED7) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnPylonsStarted()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E5F3B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public CameraShakerController()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22E5F50) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
