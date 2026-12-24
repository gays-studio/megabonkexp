using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class DeathScreenBlocksUI : MonoBehaviour
{
	public Material material;

	public AudioSource audio;

	private bool started;

	private float transitionTime;

	private float timer;

	public void StartTransition(float transitionTime)
	{
		this.transitionTime = transitionTime;
		started = true;
		gameObject.SetActive(true);
		material.SetFloat("_Progress", 0f);
		audio.Play();
	}

	private void Update()
	{
		if (started)
		{
			timer += Time.deltaTime / transitionTime;
			float value = Easing.InQuad(timer);
			material.SetFloat("_Progress", value);
		}
	}

	public DeathScreenBlocksUI()
	{
		transitionTime = 3f;
	}
}
