using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace RetroArsenal
{
	public class RetroFireProjectile : MonoBehaviour
	{
		public GameObject[] projectiles;

		[Header("GUI Links")]
		public Text missileNameText;

		public Toggle fullAutoButton;

		public Slider speedSlider;

		public bool cleanUpMissileName;

		[Header("Projectile Settings")]
		public Transform spawnPosition;

		[HideInInspector]
		public int currentProjectile;

		public float speed;

		public float spawnOffset;

		[Header("Firing Settings")]
		public float fireRate;

		public bool isFullAuto;

		[Header("Gun Settings")]
		public GameObject gunPrefab;

		public float gunOffset;

		private bool canShoot;

		private GameObject instantiatedGun;

		private void Start()
		{
			if (gunPrefab != null)
			{
				instantiatedGun = UnityEngine.Object.Instantiate(gunPrefab, Vector3.zero, Quaternion.identity);
				instantiatedGun.transform.SetParent(base.transform);
				instantiatedGun.transform.localPosition = Vector3.zero;
			}
			if (speedSlider != null)
			{
				speedSlider.onValueChanged.AddListener(OnSpeedSliderChanged);
				speed = speedSlider.value;
			}
			GameObject gameObject = GameObject.Find("ToggleAuto");
			if (gameObject != null)
			{
				fullAutoButton = gameObject.GetComponent<Toggle>();
			}
			UpdateDisplayName();
		}

		private void Update()
		{
			if (fullAutoButton != null)
			{
				isFullAuto = fullAutoButton.isOn;
			}
			if (instantiatedGun != null)
			{
				UpdateGunPositionAndRotation();
			}
			if (speedSlider != null)
			{
				speedSlider.onValueChanged.AddListener(OnSpeedSliderChanged);
				speed = speedSlider.value;
			}
		}

		private IEnumerator Shoot()
		{
			canShoot = false;
			ShootProjectile();
			yield return new WaitForSeconds(fireRate);
			canShoot = true;
		}

		private void ShootProjectile()
		{
			Ray ray = UnityEngine.Camera.main.ScreenPointToRay(Input.mousePosition);
			Vector3 normalized = ((!Physics.Raycast(ray, out var hitInfo, 100f)) ? ray.direction.normalized : (hitInfo.point - spawnPosition.position).normalized);
			Vector3 vector = spawnPosition.position + normalized * spawnOffset;
			GameObject gameObject = UnityEngine.Object.Instantiate(projectiles[currentProjectile], vector, Quaternion.identity);
			gameObject.transform.LookAt(vector + normalized * 10f);
			gameObject.GetComponent<Rigidbody>().AddForce(normalized * speed);
		}

		private void UpdateGunPositionAndRotation()
		{
			Ray ray = UnityEngine.Camera.main.ScreenPointToRay(Input.mousePosition);
			Vector3 vector = ((!Physics.Raycast(ray, out var hitInfo)) ? (ray.origin + ray.direction * 100f) : hitInfo.point);
			Vector3 normalized = (vector - base.transform.position).normalized;
			float y = Mathf.Atan2(normalized.x, normalized.z) * Mathf.Rad2Deg;
			float x = (0f - Mathf.Asin(normalized.y / normalized.magnitude)) * Mathf.Rad2Deg;
			Quaternion b = Quaternion.Euler(x, y, 0f);
			if (instantiatedGun != null)
			{
				instantiatedGun.transform.rotation = Quaternion.Slerp(instantiatedGun.transform.rotation, b, Time.deltaTime * 10f);
				instantiatedGun.transform.position = spawnPosition.position - instantiatedGun.transform.forward * gunOffset;
			}
		}

		public void nextEffect()
		{
			if (currentProjectile < projectiles.Length - 1)
			{
				currentProjectile++;
			}
			else
			{
				currentProjectile = 0;
			}
			UpdateDisplayName();
		}

		public void previousEffect()
		{
			if (currentProjectile > 0)
			{
				currentProjectile--;
			}
			else
			{
				currentProjectile = projectiles.Length - 1;
			}
			UpdateDisplayName();
		}

		private void UpdateDisplayName()
		{
			Text text = ((missileNameText != null) ? missileNameText : GetComponentInChildren<Text>());
			if (text != null)
			{
				string text2 = projectiles[currentProjectile].GetComponent<RetroProjectileScript>().projectileParticle.name;
				if (cleanUpMissileName)
				{
					text2 = CleanUpMissileName(text2);
				}
				text.text = $"{text2} ({currentProjectile + 1}/{projectiles.Length})";
			}
		}

		private string CleanUpMissileName(string name)
		{
			return name.Replace("Missile", "").Replace("Blue", " Blue").Replace("Red", " Red")
				.Replace("Yellow", " Yellow")
				.Replace("Green", " Green")
				.Replace("Purple", " Purple")
				.Replace("White", " White")
				.Replace("Black", " Black");
		}

		private void OnSpeedSliderChanged(float value)
		{
			speed = value;
		}

		public RetroFireProjectile()
		{
			speed = 1000f;
			spawnOffset = 0.3f;
			fireRate = 0.13f;
			isFullAuto = true;
			gunOffset = 0.5f;
			canShoot = true;
		}
	}
}
