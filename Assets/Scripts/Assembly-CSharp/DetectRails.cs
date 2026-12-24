using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups;
using Cpp2IlInjected;
using UnityEngine;

public class DetectRails : MonoBehaviour
{
	public LayerMask whatIsRails;

	private PlayerMovement playerMovement;

	private Collider[] buffer;

	private string railTag;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2167759) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21678D3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDamage(PlayerHealth arg1, DamageContainer arg2, bool arg3)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2167998) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2167E29) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public DetectRails()
	{
		throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x21687AB) is corrupt (Missing created local or type of array) and cannot be created as IL.");
	}
}
