using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups;
using Cpp2IlInjected;
using UnityEngine;

public class ControllerShaker : MonoBehaviour
{
	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22FE867) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22FEA87) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnPlayerTakeDamage(PlayerHealth ph, DamageContainer dc, bool isShield)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22FEC14) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnPlayerLanded(float speed)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22FEC7E) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (3)) and cannot be created as IL.");
	}

	public static void Shake(int motor, float intensity, float duration)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22FDBED) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public static void StopShakes()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22FF06D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private static bool CanShake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22FECB9) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private static float GetGlobalIntensity()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22FF0CB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
