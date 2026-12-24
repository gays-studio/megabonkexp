using Assets.Scripts.Actors.Player;
using Assets.Scripts.Utility;
using UnityEngine;

public class BloodMageAnimations : MonoBehaviour
{
	public AudioSource audioHoverLoop;

	private float defaultVolume;

	private float currentPitch;

	private void Awake()
	{
		defaultVolume = audioHoverLoop.volume;
	}

	private void Update()
	{
		if (!(MyPlayer.Instance == null))
		{
			float num = Mathf.Clamp01(MyPlayer.Instance.playerMovement.GetSpeedHorizontal() / 50f);
			float b = Mathf.Lerp(1f, 1.05f, num);
			currentPitch = Mathf.Lerp(currentPitch, b, MyTime.deltaTime * 2f);
			audioHoverLoop.pitch = currentPitch;
			float num2 = Mathf.PingPong(MyTime.time * 0.6f, 0.15f) + 1f;
			float num3 = Mathf.Lerp(0.3f, 1f, num) * defaultVolume;
			audioHoverLoop.volume = num2 * num3;
		}
	}
}
