using Assets.Scripts.Actors.Player;
using Assets.Scripts.Utility;
using UnityEngine;

public class DesertStorm : MonoBehaviour
{
	public MeshRenderer fogOfWarRenderer;

	private Material fogOfWarMaterial;

	public ParticleSystem[] stormParticles;

	public AudioSource audio;

	private float fadeOverTime;

	private float fadeTime;

	private bool isStorm;

	private float audioVolume;

	private float oldFogValue;

	private Color oldFogColor;

	private Color stormColor;

	private float stormFogIntensity;

	private void TryInit()
	{
		if (!(fogOfWarMaterial != null))
		{
			fogOfWarMaterial = fogOfWarRenderer.material;
			audioVolume = audio.volume;
		}
	}

	public void FadeIn()
	{
		TryInit();
		base.gameObject.SetActive(true);
		isStorm = true;
		fogOfWarRenderer.enabled = true;
		oldFogValue = RenderSettings.fogDensity;
		oldFogColor = RenderSettings.fogColor;
		stormColor = Color.Lerp(oldFogColor, Color.black, 0.65f);
		fadeTime = 0f;
		audio.volume = 0f;
		audio.Play();
		ParticleSystem[] array = stormParticles;
		for (int i = 0; i < array.Length; i++)
		{
			ParticleSystem.EmissionModule emission = array[i].emission;
			emission.enabled = true;
		}
	}

	public void FadeOut()
	{
		fadeTime = 0f;
		isStorm = false;
		ParticleSystem[] array = stormParticles;
		for (int i = 0; i < array.Length; i++)
		{
			ParticleSystem.EmissionModule emission = array[i].emission;
			emission.enabled = false;
		}
	}

	private void Update()
	{
		base.transform.position = MyPlayer.Instance.transform.position;
		if (!(fadeTime < fadeOverTime))
		{
			return;
		}
		fadeTime += MyTime.deltaTime;
		fadeTime = Mathf.Clamp(fadeTime, 0f, fadeOverTime);
		float num = fadeTime / fadeOverTime;
		float num2 = (isStorm ? num : (1f - num));
		fogOfWarMaterial.SetColor("_Color", new Color(1f, 1f, 1f, num2));
		audio.volume = num2 * audioVolume;
		if (isStorm)
		{
			RenderSettings.fogDensity = Mathf.Lerp(oldFogValue, stormFogIntensity, num);
			RenderSettings.fogColor = Color.Lerp(oldFogColor, stormColor, num);
		}
		else
		{
			RenderSettings.fogDensity = Mathf.Lerp(stormFogIntensity, oldFogValue, num);
			RenderSettings.fogColor = Color.Lerp(stormColor, oldFogColor, num);
		}
		if (fadeTime >= fadeOverTime && !isStorm)
		{
			base.gameObject.SetActive(false);
			audio.Stop();
		}
	}

	public DesertStorm()
	{
		fadeOverTime = 3f;
		stormFogIntensity = 0.03f;
	}
}
