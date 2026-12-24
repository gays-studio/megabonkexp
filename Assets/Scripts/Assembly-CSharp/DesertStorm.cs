using Cpp2IlInjected;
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
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22D75D6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void FadeIn()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22D764F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void FadeOut()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22D7772) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22D7835) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public DesertStorm()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22D7AC0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
