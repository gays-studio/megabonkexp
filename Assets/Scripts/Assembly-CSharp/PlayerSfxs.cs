using Cpp2IlInjected;
using UnityEngine;

public class PlayerSfxs : MonoBehaviour
{
	public static PlayerSfxs Instance;

	public RandomSfx sourceEvade;

	public RandomSfx sourceFlex;

	public RandomSfx slideStart;

	public AudioSource slideLoop;

	public AudioClip evade;

	public AudioClip evadePhantom;

	public AudioSource windAudio;

	private float maxVolume;

	private float maxPitch;

	private float minSpeed;

	private float maxSpeed;

	public GameObject grindFx;

	public RandomSfx sourceGrindAction;

	public RandomSfx sourceGrindLoop;

	public AudioClip grindStart;

	public AudioClip grindStop;

	private float avgSpeed;

	private bool wasPlayingGrind;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23430F3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2343223) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2343305) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void Evade(bool phantom)
	{
		throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x23439BB) is corrupt (Missing created local or type of array) and cannot be created as IL.");
	}

	public void Flex()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2343A48) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void StartGrind()
	{
		throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x2343AA7) is corrupt (Missing created local or type of array) and cannot be created as IL.");
	}

	public void StopGrind()
	{
		throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x2343B87) is corrupt (Missing created local or type of array) and cannot be created as IL.");
	}

	private void UpdateSliding()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x234346A) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void UpdateWind()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23437A9) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnPause(bool pause)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2343C28) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
