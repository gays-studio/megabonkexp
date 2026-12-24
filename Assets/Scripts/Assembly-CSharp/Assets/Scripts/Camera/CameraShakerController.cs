using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Utility;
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
			PlayerHealth.A_TakeDamage += OnDamage;
			SmokeAndShakeObject.A_Impact += OnObjectImpact;
			CurrentSettings.A_SettingUpdated += OnSettingUpdated;
			PlayerMovement.A_ToggleGrind += OnGrindToggle;
			FinalFightController.A_PylonsStarted += OnPylonsStarted;
		}

		private void OnDestroy()
		{
			PlayerHealth.A_TakeDamage -= OnDamage;
			SmokeAndShakeObject.A_Impact -= OnObjectImpact;
			CurrentSettings.A_SettingUpdated -= OnSettingUpdated;
			PlayerMovement.A_ToggleGrind -= OnGrindToggle;
			FinalFightController.A_PylonsStarted -= OnPylonsStarted;
		}

		private void Start()
		{
			if (SaveManager.Instance?.config != null)
			{
				shaker.enabled = SaveManager.Instance.config.cfGameSettings.camera_shake == 1;
			}
		}

		private void OnSettingUpdated(string setting, object oldValue, object newValue)
		{
			if (setting == "camera_shake")
			{
				shaker.enabled = (int)newValue == 1;
			}
		}

		private void OnDamage(PlayerHealth ph, DamageContainer dc, bool shieldDamage)
		{
			if (!(dc.damage <= 1f) && !(dc.damageSource == ItemKevin.damageSource) && !(dc.damageSource == "HealthRegen") && !(MyTime.time < damageNextShakeReadyTime))
			{
				damageNextShakeReadyTime = MyTime.time + damageShakeCooldown;
				shaker.Shake(damageShake);
			}
		}

		private void OnObjectImpact(float shakeMultiplier)
		{
			objectImpactShake.Strength = shakeMultiplier * 2f;
			shaker.Shake(objectImpactShake);
		}

		private void OnGrindToggle(bool isGrinding)
		{
			if (isGrinding)
			{
				grindShakeInstance = shaker.Shake(grindShake);
			}
			else if (grindShakeInstance != null)
			{
				grindShakeInstance.Stop(0.1f, removeWhenStopped: true);
			}
		}

		private void OnPylonsStarted()
		{
			shaker.Shake(pylonSpawnShake);
		}

		public CameraShakerController()
		{
			damageShakeCooldown = 0.25f;
		}
	}
}
