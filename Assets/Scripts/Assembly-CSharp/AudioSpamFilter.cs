using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

public class AudioSpamFilter : MonoBehaviour
{
	private class SpamFilterContainer
	{
		public bool isMuted;

		public float unmuteTime;

		public float lastPlayedTime;
	}

	public AudioSource audioSource;

	public RandomSfx randomSfx;

	private static Dictionary<string, SpamFilterContainer> spamFilter;

	public float spamDelay;

	private string id;

	private bool isStringInit;

	public float minVolumeMultiplier;

	public float maxInterval;

	public float overrideMinInterval;

	public void OnEnable()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x217D90D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public static float FindVolumeMultiplier(float minInterval, float maxInterval, float interval, float minVolumeMultiplierValue, bool log = false)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x217DD0F) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnValidate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x217DF29) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public AudioSpamFilter()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x217DF70) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	static AudioSpamFilter()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x217DFCF) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
