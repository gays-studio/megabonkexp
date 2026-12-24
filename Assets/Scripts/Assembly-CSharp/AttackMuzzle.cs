using Cpp2IlInjected;
using UnityEngine;

public class AttackMuzzle : MonoBehaviour
{
	public RandomSfx randomSfx;

	public ParticleSystem ps;

	private float cliplength;

	private float volumeMultiplier;

	public float minVolumeMultiplier;

	public float maxInterval;

	public float minAudioCooldown;

	private float lastPlayedTime;

	public void Set(int quantity, float burstInterval)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2319F61) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void Play()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231A026) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnValidate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231A129) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}
}
