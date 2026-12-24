using UnityEngine;

public class AnimationEffect : MonoBehaviour
{
	public RandomSfx[] audioSources;

	public ParticleSystem[] particles;

	public void PlayEffect(int index)
	{
		particles[index].Play();
	}

	public void PlayAudio(int index)
	{
		audioSources[index].Play();
	}
}
