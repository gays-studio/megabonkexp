using Cpp2IlInjected;
using UnityEngine;

public class Shield : MonoBehaviour
{
	private Vector3 defaultScale;

	private float destroyTimer;

	private Renderer renderer;

	private Material shieldMaterial;

	public AudioSource sfx;

	private float defaultVolume;

	private float scaleTime;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2316CDB) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2316FE2) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnPickup(Pickup pickup)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2317094) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231713E) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void UpdateAlpha(float alpha)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2316F3F) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Material, actually {'this' (function parameter, type Shield)}) and cannot be created as IL.");
	}

	public Shield()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2317450) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
