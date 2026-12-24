using Cpp2IlInjected;
using MilkShake;
using UnityEngine;

public class LanternExplosion : MonoBehaviour
{
	private Material material;

	public ShakePreset shakePreset;

	public GameObject explosionFx;

	public float sizeMultiplier;

	public float lifeTime;

	public bool disableOnFinish;

	private Color startColor;

	private float startAlpha;

	private Vector3 desiredSize;

	private Vector3 startSize;

	private float myTime;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2313CC4) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void SetRadius(float radius)
	{
		throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x2313DFC) is corrupt (FieldRead was null) and cannot be created as IL.");
	}

	private void OnEnable()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2313E44) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		Object.Destroy(this);
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2314020) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}
}
