using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Utility;
using MilkShake;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class Explosion : MonoBehaviour
{
	private Material material;

	public ShakePreset shakePreset;

	public GameObject explosionFx;

	public float sizeMultiplier = 1f;

	public float lifeTime = 1f;

	public bool disableOnFinish;

	private Color startColor;

	private float startAlpha;

	private Vector3 desiredSize;

	private Vector3 startSize;

	private float myTime;

	private void Awake()
	{
		material = GetComponent<MeshRenderer>().material;
		startColor = material.GetColor("_MainColor");
		startAlpha = startColor.a;
		PlayerCamera.Instance.shaker.Shake(shakePreset);
		if (explosionFx != null)
		{
			explosionFx.transform.SetParent(null);
		}
	}

	private void Start()
	{
		startSize = base.transform.localScale;
		desiredSize = Vector3.one * PowerupConstants.GetExplosionRadius() * sizeMultiplier;
	}

	private void OnEnable()
	{
		base.transform.localScale = startSize;
		myTime = 0f;
		material.SetColor("_MainColor", startColor);
		if (explosionFx != null)
		{
			explosionFx.gameObject.SetActive(true);
			explosionFx.transform.position = base.transform.position;
		}
	}

	private void OnDestroy()
	{
		UnityEngine.Object.Destroy(material);
	}

	private void FixedUpdate()
	{
		myTime += MyTime.fixedDeltaTime;
		float num = Easing.InOutCirc(myTime / lifeTime);
		base.transform.localScale = Vector3.Lerp(startSize, desiredSize, num);
		if (num >= 0.8f)
		{
			Color color = material.GetColor("_MainColor");
			color.a = Mathf.Lerp(startAlpha, 0f, (num - 0.8f) / 0.2f);
			material.SetColor("_MainColor", color);
		}
		if (myTime >= lifeTime)
		{
			if (disableOnFinish)
			{
				explosionFx.SetActive(false);
				base.gameObject.SetActive(false);
			}
			else
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}
	}
}
