using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class Shield : MonoBehaviour
{
	private Vector3 defaultScale;

	private float destroyTimer;

	private Renderer renderer;

	private Material shieldMaterial;

	public AudioSource sfx;

	private float defaultVolume;

	private float scaleTime = 0.3f;

	private void Awake()
	{
		renderer = GetComponent<Renderer>();
		shieldMaterial = renderer.sharedMaterial;
		destroyTimer = PowerupConstants.GetShieldTime();
		defaultScale = base.transform.localScale;
		base.transform.localScale = Vector3.zero;
		defaultVolume = sfx.volume;
		Pickup.A_PickupTriggered += OnPickup;
		UpdateAlpha(1f);
	}

	private void OnDestroy()
	{
		Pickup.A_PickupTriggered -= OnPickup;
	}

	private void OnPickup(Pickup pickup)
	{
		if (pickup.ePickup == EPickup.Shield)
		{
			destroyTimer = PowerupConstants.GetShieldTime();
		}
	}

	private void Update()
	{
		if (destroyTimer <= scaleTime)
		{
			float num = 1f - destroyTimer / scaleTime;
			base.transform.localScale = Vector3.Lerp(defaultScale, Vector3.zero, Easing.InOutCirc(num));
			sfx.volume = (1f - num) * defaultVolume;
		}
		else
		{
			float t = MyTime.deltaTime / scaleTime;
			base.transform.localScale = Vector3.Lerp(base.transform.localScale, defaultScale, t);
		}
		destroyTimer -= MyTime.deltaTime;
		if (destroyTimer <= 0f)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else if (destroyTimer <= 3f)
		{
			float t2 = (Mathf.Sin(MyTime.time * 3f * Mathf.PI * 2f) + 1f) * 0.5f;
			float alpha = Mathf.Lerp(0.1f, 1f, t2);
			UpdateAlpha(alpha);
		}
	}

	private void UpdateAlpha(float alpha)
	{
		Color color = shieldMaterial.GetColor("_MainColor");
		color.a = alpha;
		shieldMaterial.SetColor("_MainColor", color);
	}
}
