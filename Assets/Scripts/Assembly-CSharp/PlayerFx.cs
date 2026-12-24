using Cpp2IlInjected;
using MilkShake;
using UnityEngine;

public class PlayerFx : MonoBehaviour
{
	public GameObject jumpFx;

	public GameObject landFx;

	public PlayerMovement playerMovement;

	public ShakePreset landingShake;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x217332B) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x217352B) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnJumped(PlayerMovement obj)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21736E9) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnLanded(float fallSpeed)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21738D2) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
