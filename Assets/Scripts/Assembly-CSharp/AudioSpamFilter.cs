using System.Collections.Generic;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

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

	private static Dictionary<string, SpamFilterContainer> spamFilter = new Dictionary<string, SpamFilterContainer>();

	public float spamDelay = 0.06f;

	private string id;

	private bool isStringInit;

	public float minVolumeMultiplier = 0.5f;

	public float maxInterval = 0.4f;

	public float overrideMinInterval;

	public void OnEnable()
	{
		if (!isStringInit)
		{
			isStringInit = true;
			id = base.gameObject.name;
		}
		if (!spamFilter.ContainsKey(id))
		{
			spamFilter.Add(id, new SpamFilterContainer());
		}
		if (spamFilter[id].unmuteTime > MyTime.time)
		{
			audioSource.Stop();
			audioSource.enabled = false;
			return;
		}
		float interval = MyTime.time - spamFilter[id].lastPlayedTime;
		spamFilter[id].lastPlayedTime = MyTime.time;
		spamFilter[id].unmuteTime = MyTime.time + spamDelay;
		audioSource.enabled = true;
		float minInterval = ((overrideMinInterval > 0f) ? overrideMinInterval : spamDelay);
		float volumeMultiplier = FindVolumeMultiplier(minInterval, maxInterval, interval, minVolumeMultiplier);
		randomSfx.Play(0f, volumeMultiplier);
	}

	public static float FindVolumeMultiplier(float minInterval, float maxInterval, float interval, float minVolumeMultiplierValue, bool log = false)
	{
		float num = 0f;
		if (log)
		{
			MyLogger.LogError("minInterval: " + minInterval + ", maxInterval: " + maxInterval + ", interval: " + interval);
		}
		if (interval >= maxInterval)
		{
			return 1f;
		}
		num = (interval - minInterval) / (maxInterval - minInterval);
		if (log)
		{
			MyLogger.LogError("lerpValue: " + num);
		}
		num = Easing.OutCirc(num);
		return Mathf.Lerp(minVolumeMultiplierValue, 1f, num);
	}

	private void OnValidate()
	{
		audioSource = GetComponent<AudioSource>();
		randomSfx = GetComponent<RandomSfx>();
	}
}
