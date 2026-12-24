using UnityEngine;

public class RandomSfx : MonoBehaviour
{
	public AudioClip[] sounds;

	[Range(0f, 3f)]
	public float maxPitch;

	[Range(0f, 3f)]
	public float minPitch;

	public float randomVolume;

	public AudioSource s;

	public bool playOnAwake;

	private float defaultVolume;

	private void Awake()
	{
		Init();
		if (playOnAwake)
		{
			Play();
		}
	}

	private void Init()
	{
		if (defaultVolume == -1f)
		{
			if (s == null)
			{
				s = GetComponent<AudioSource>();
			}
			if (s != null)
			{
				defaultVolume = s.volume;
			}
		}
	}

	public void Play(float delay = 0f, float volumeMultiplier = 1f)
	{
		Init();
		if (sounds != null && sounds.Length != 0)
		{
			s.volume = defaultVolume * volumeMultiplier * (1f + UnityEngine.Random.Range(0f - randomVolume, randomVolume));
			s.clip = sounds[UnityEngine.Random.Range(0, sounds.Length)];
			s.pitch = UnityEngine.Random.Range(minPitch, maxPitch);
			if (s.enabled)
			{
				s.PlayDelayed(delay);
			}
		}
	}

	public void Stop()
	{
		s.Stop();
	}

	private void OnValidate()
	{
		if (s == null)
		{
			s = GetComponent<AudioSource>();
		}
	}

	public RandomSfx()
	{
		maxPitch = 0.94f;
		minPitch = 1.06f;
		randomVolume = 0.1f;
		playOnAwake = true;
		defaultVolume = -1f;
	}
}
