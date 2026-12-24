using Assets.Scripts.Utility;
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
		defaultMaterial = renderer.sharedMaterial;
		PlayerCamera.A_CameraFadeObjectEnter += OnFadeObject;
	}

	private void OnDestroy()
	{
		PlayerCamera.A_CameraFadeObjectEnter -= OnFadeObject;
	}

	private void OnFadeObject(GameObject go)
	{
		if (!(go != base.gameObject))
		{
			if (!fading)
			{
				renderer.sharedMaterial = fadeMaterial;
			}
			fading = true;
			stopFadeTime = MyTime.time + 0.08f;
		}
	}

	private void Update()
	{
		if (fading && !(MyTime.time < stopFadeTime))
		{
			StopFade();
		}
	}

	private void StopFade()
	{
		fading = false;
		renderer.sharedMaterial = defaultMaterial;
	}
}
