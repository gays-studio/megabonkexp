using Cpp2IlInjected;
using UnityEngine;

public class CameraFadeObject : MonoBehaviour
{
	public Renderer renderer;

	private Material defaultMaterial;

	public Material fadeMaterial;

	private bool fading;

	private float stopFadeTime;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2181B8F) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Renderer, actually {'this' (function parameter, type CameraFadeObject)}) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2181CE1) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnFadeObject(GameObject go)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2181DD8) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2181E97) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void StopFade()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2181F14) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
