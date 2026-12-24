using Assets.Scripts.Actors.Player;
using Assets.Scripts.Utility;
using UnityEngine;

public class RobinetteAudio : MonoBehaviour
{
	public AudioSource audioSource;

	public float desiredVolume;

	public Animator animator;

	private void Awake()
	{
	}

	private void Update()
	{
		if (MyTime.paused || MyPlayer.Instance == null)
		{
			return;
		}
		float num = ((!animator.GetBool("grounded")) ? 1 : 0);
		audioSource.volume = Mathf.Lerp(audioSource.volume, num * desiredVolume, Time.deltaTime * 20f);
		if (audioSource.volume <= 0.01f)
		{
			audioSource.volume = 0f;
			audioSource.Stop();
		}
		else if (!audioSource.isPlaying)
		{
			audioSource.Play();
		}
	}

	public RobinetteAudio()
	{
		desiredVolume = 0.4f;
	}
}
