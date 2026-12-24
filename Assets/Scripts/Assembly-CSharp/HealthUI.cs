using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
	public Transform healthBar;

	public Transform shieldBar;

	public Transform overhealBar;

	public CanvasGroup canvasGroup;

	private Vector3 defaultPosition;

	public TextMeshProUGUI t_hp;

	public TextMeshProUGUI t_shield;

	public bool followPlayer = true;

	private void Awake()
	{
		defaultPosition = base.transform.localPosition;
		if (SaveManager.Instance != null && SaveManager.Instance.config != null)
		{
			SetHealthBarColor((EHpBarColor)SaveManager.Instance.config.cfGameSettings.hp_bar_color);
		}
		PlayerHealth.A_TakeDamage += OnDamageTaken;
		PlayerHealth.A_MaxValuesChanged += OnMaxValuesChanged;
		PlayerHealth.A_Heal += OnHeal;
		PlayerHealth.A_OverhealUpdate += OnOverhealChanged;
		MyPlayer.A_PlayerInventoryInitialized += OnPlayerInventoryInit;
		SpawnPlayerPortal.A_PortalOpen += OnPortalOpen;
		SpawnPlayerPortal.A_PortalClosed += OnPortalClose;
		CurrentSettings.A_SettingUpdated += OnSettingUpdated;
	}

	private void OnDestroy()
	{
		PlayerHealth.A_TakeDamage -= OnDamageTaken;
		PlayerHealth.A_MaxValuesChanged -= OnMaxValuesChanged;
		MyPlayer.A_PlayerInventoryInitialized -= OnPlayerInventoryInit;
		PlayerHealth.A_Heal -= OnHeal;
		PlayerHealth.A_OverhealUpdate -= OnOverhealChanged;
		SpawnPlayerPortal.A_PortalOpen -= OnPortalOpen;
		SpawnPlayerPortal.A_PortalClosed -= OnPortalClose;
		CurrentSettings.A_SettingUpdated -= OnSettingUpdated;
	}

	private void OnPlayerInventoryInit(PlayerInventory inventory)
	{
		UpdateBars(inventory.playerHealth);
	}

	private void Start()
	{
		if (GameManager.Instance.GetPlayerInventory() != null)
		{
			UpdateBars(GameManager.Instance.GetPlayerInventory().playerHealth);
		}
		RefreshHud();
	}

	private void Update()
	{
		if (!followPlayer)
		{
			return;
		}
		Transform transform = GameManager.Instance.GetPlayer().transform;
		Transform transform2 = PlayerCamera.Instance.transform;
		Vector3 forward = transform2.forward;
		float num = Vector3.Angle(forward, Vector3.up);
		if (forward.y < 0f)
		{
			Vector3 normalized = VectorExtensions.XZVector(transform2.position - transform.position).normalized;
			float num2 = 1f - (180f - num) / 90f;
			base.transform.localPosition = defaultPosition + normalized * num2 * 2f;
		}
	}

	private void UpdateBars(PlayerHealth ph)
	{
		UpdateHealthBar(healthBar, ph.hp, ph.maxHp);
		if (t_hp != null)
		{
			t_hp.text = $"{ph.GetCombinedHp():N0}/{ph.GetCombinedMaxHp():N0}";
		}
		if (ph.maxShield > 0f)
		{
			if (!shieldBar.parent.gameObject.activeInHierarchy)
			{
				shieldBar.parent.gameObject.SetActive(true);
			}
			UpdateHealthBar(shieldBar, ph.shield, ph.maxShield);
			if (t_shield != null)
			{
				t_shield.text = $"{ph.shield:N0}/{ph.maxShield:N0}";
			}
		}
		else
		{
			shieldBar.parent.gameObject.SetActive(false);
		}
		UpdateHealthBar(overhealBar, ph.overheal, (float)ph.maxHp + ph.maxOverheal);
	}

	private void UpdateHealthBar(Transform bar, float value, float max)
	{
		bar.transform.localScale = new Vector3(value / max, 1f, 1f);
	}

	private void OnPortalOpen()
	{
		if (followPlayer)
		{
			base.gameObject.SetActive(false);
		}
	}

	private void OnPortalClose()
	{
		if (followPlayer)
		{
			base.gameObject.SetActive(true);
		}
	}

	private void OnHeal(PlayerHealth ph, float amount, bool isShield)
	{
		UpdateBars(ph);
	}

	private void OnDamageTaken(PlayerHealth ph, DamageContainer dc, bool shieldDamage)
	{
		UpdateBars(ph);
	}

	private void OnMaxValuesChanged(PlayerHealth ph)
	{
		UpdateBars(ph);
	}

	private void OnOverhealChanged(PlayerHealth ph)
	{
		UpdateBars(ph);
	}

	private void OnSettingUpdated(string settingName, object oldValue, object newValue)
	{
		if (settingName == "hp_bar_color")
		{
			SetHealthBarColor((EHpBarColor)newValue);
		}
		if (settingName == "show_hud")
		{
			RefreshHud();
		}
	}

	private void RefreshHud()
	{
		if (SaveManager.Instance != null && SaveManager.Instance.config != null && SaveManager.Instance.config.cfGameSettings != null && canvasGroup != null)
		{
			canvasGroup.alpha = ((SaveManager.Instance.config.cfGameSettings.show_hud == 1) ? 1f : 0f);
		}
	}

	private void SetHealthBarColor(EHpBarColor color)
	{
		Color healthBarColor = MyColorUtility.GetHealthBarColor(color);
		healthBar.GetComponent<RawImage>().color = healthBarColor;
	}
}
