using UnityEngine;

public class AttackMuzzle : MonoBehaviour
{
	public RandomSfx randomSfx;

	public ParticleSystem ps;

	private float cliplength;

	private float volumeMultiplier = 1f;

	public float minVolumeMultiplier = 0.5f;

	public float maxInterval = 0.4f;

	public float minAudioCooldown = 0.06f;

	private float lastPlayedTime;

	public void Set(int quantity, float burstInterval)
	{
		cliplength = randomSfx.sounds[0].length;
		volumeMultiplier = AudioSpamFilter.FindVolumeMultiplier(Time.fixedDeltaTime, maxInterval, burstInterval, minVolumeMultiplier);
	}

	public void Play()
	{
		if (!(lastPlayedTime + minAudioCooldown > Time.time))
		{
			lastPlayedTime = Time.time;
			if (randomSfx != null && randomSfx.enabled)
			{
				randomSfx.Play(0f, volumeMultiplier);
			}
			if (ps != null)
			{
				ps.Play();
			}
		}
	}

	private void OnValidate()
	{
		randomSfx = GetComponent<RandomSfx>();
		ps = GetComponent<ParticleSystem>();
	}
}
