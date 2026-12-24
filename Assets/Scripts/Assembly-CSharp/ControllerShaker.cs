using System;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups;
using Rewired;
using UnityEngine;

public class ControllerShaker : MonoBehaviour
{
	private void Awake()
	{
		PlayerHealth.A_TakeDamage = (Action<PlayerHealth, DamageContainer, bool>)Delegate.Combine(PlayerHealth.A_TakeDamage, new Action<PlayerHealth, DamageContainer, bool>(OnPlayerTakeDamage));
		PlayerMovement.A_Landed = (Action<float>)Delegate.Combine(PlayerMovement.A_Landed, new Action<float>(OnPlayerLanded));
	}

	private void OnDestroy()
	{
		PlayerHealth.A_TakeDamage = (Action<PlayerHealth, DamageContainer, bool>)Delegate.Remove(PlayerHealth.A_TakeDamage, new Action<PlayerHealth, DamageContainer, bool>(OnPlayerTakeDamage));
		PlayerMovement.A_Landed = (Action<float>)Delegate.Remove(PlayerMovement.A_Landed, new Action<float>(OnPlayerLanded));
	}

	private void OnPlayerTakeDamage(PlayerHealth ph, DamageContainer dc, bool isShield)
	{
		if (ph.IsDead())
		{
			Shake(1, 0.8f, 1f);
		}
		else
		{
			Shake(2, 0.2f, 0.15f);
		}
	}

	private void OnPlayerLanded(float speed)
	{
		if (speed > 25f)
		{
			Shake(1, 0.08f, 0.15f);
		}
	}

	public static void Shake(int motor, float intensity, float duration)
	{
		if (!CanShake())
		{
			return;
		}
		if (MyInputManager.GetLastActiveController() is Joystick joystick && joystick.vibrationMotorCount > 0)
		{
			if (motor > 0 && joystick.vibrationMotorCount <= 1)
			{
				motor = 0;
			}
			MyInputManager.GetPlayer().SetVibration(motor, intensity, duration);
		}
	}

	public static void StopShakes()
	{
		if (CanShake())
		{
			MyInputManager.GetPlayer().StopVibration();
		}
	}

	private static bool CanShake()
	{
		if (GetGlobalIntensity() <= 0f)
		{
			return false;
		}
		Controller lastActiveController = MyInputManager.GetLastActiveController();
		if (lastActiveController == null)
		{
			return false;
		}
		if (lastActiveController.type != ControllerType.Joystick)
		{
			return false;
		}
		if (lastActiveController is Joystick joystick)
		{
			return joystick.supportsVibration;
		}
		return false;
	}

	private static float GetGlobalIntensity()
	{
		return SaveManager.Instance.config.cfControlSettings.controller_vibration;
	}
}
