using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Movement;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UI;

public class CrosshairUi : MonoBehaviour
{
	public Image crosshairOuter;

	public RawImage crosshairInner;

	public RectTransform parentCrosshair;

	public CanvasGroup group;

	public Color hoveringEnemyColor;

	public Color hoveringMarkedEnemyColor;

	public float movingSize = 50f;

	public float airborneSize = 65f;

	private float globalSizeMultiplier = 1f;

	private float defaultSize = 40f;

	private float desiredSize;

	private bool hoveringEnemy;

	private bool isVisible;

	private static float yMin = 0.05f;

	private static float yMax = 0.5f;

	private void Awake()
	{
		CurrentSettings.A_SettingUpdated += OnSettingUpdated;
		WeaponInventory.A_WeaponAdded += OnWeaponAdded;
		WeaponInventory.A_WeaponRemoved += OnWeaponRemoved;
	}

	private void OnDestroy()
	{
		CurrentSettings.A_SettingUpdated -= OnSettingUpdated;
		WeaponInventory.A_WeaponAdded -= OnWeaponAdded;
		WeaponInventory.A_WeaponRemoved -= OnWeaponRemoved;
	}

	private void Start()
	{
		desiredSize = defaultSize;
		if (SaveManager.Instance != null)
		{
			RefreshAlpha();
			RefreshSize();
		}
		CheckVisible();
	}

	private void CheckVisible()
	{
		if (MyPlayer.Instance == null || MyPlayer.Instance.inventory == null || MyPlayer.Instance.inventory.weaponInventory == null || MyPlayer.Instance.inventory.weaponInventory.weapons == null)
		{
			return;
		}
		bool flag = isVisible;
		isVisible = false;
		if (MyPlayer.Instance.inventory.weaponInventory.HasAimableWeapon())
		{
			isVisible = MyPlayer.Instance.playerInput.IsAiming();
		}
		if (isVisible != flag)
		{
			crosshairInner.gameObject.SetActive(isVisible);
			crosshairOuter.gameObject.SetActive(isVisible);
		}
	}

	private void Update()
	{
		CheckVisible();
		if (!MyTime.paused && isVisible)
		{
			parentCrosshair.position = GetCrosshairUiPosition();
			FindDesiredSize();
			float num = Mathf.Lerp(crosshairOuter.rectTransform.sizeDelta.x, desiredSize * globalSizeMultiplier, Time.deltaTime * 6f);
			crosshairOuter.rectTransform.sizeDelta = new Vector2(num, num);
		}
	}

	private void FixedUpdate()
	{
		if (UnityEngine.Camera.main == null)
		{
			return;
		}
		if (Physics.Raycast(UnityEngine.Camera.main.ScreenPointToRay(GetCrosshairRaycastPosition()), out var hitInfo, 999f, GameManager.Instance.whatIsEnemy))
		{
			if (hoveringEnemy)
			{
				return;
			}
			hoveringEnemy = true;
			crosshairOuter.color = hoveringEnemyColor;
			crosshairInner.color = hoveringEnemyColor;
			EnemyManager.Instance.GetEnemy(hitInfo.collider, out var enemy);
			if (enemy != null && PassiveAbilityBullseye.IsMarkedEnemy(enemy))
			{
				crosshairOuter.color = hoveringMarkedEnemyColor;
				crosshairInner.color = hoveringMarkedEnemyColor;
			}
		}
		else if (hoveringEnemy)
		{
			hoveringEnemy = false;
			crosshairOuter.color = Color.white;
			crosshairInner.color = Color.white;
		}
	}

	private void FindDesiredSize()
	{
		if (MyPlayer.Instance.playerMovement.GetMovementState() == EMovementState.Airborne)
		{
			desiredSize = airborneSize;
		}
		else if (MyPlayer.Instance.playerMovement.GetSpeed() > 5f)
		{
			desiredSize = movingSize;
		}
		else
		{
			desiredSize = defaultSize;
		}
	}

	public static Vector3 GetCrosshairRaycastPosition()
	{
		float num = (float)Screen.height * 0.5f;
		float y = Mathf.Lerp(yMin, yMax, SaveManager.Instance.config.cfGameSettings.crosshair_height) * num + num;
		return new Vector3((float)Screen.width * 0.5f, y, 0f);
	}

	public static Vector3 GetCrosshairUiPosition()
	{
		return GetCrosshairRaycastPosition();
	}

	private void OnSettingUpdated(string settingName, object oldValue, object newValue)
	{
		if (settingName == "crosshair_size")
		{
			RefreshSize();
		}
		else if (settingName == "crosshair_alpha")
		{
			RefreshAlpha();
		}
	}

	private void OnWeaponAdded(WeaponBase weapon)
	{
		if (weapon != null)
		{
			CheckVisible();
		}
	}

	private void OnWeaponRemoved(WeaponBase weapon)
	{
		if (weapon != null)
		{
			CheckVisible();
		}
	}

	private void RefreshSize()
	{
		parentCrosshair.transform.localScale = Vector3.one * SaveManager.Instance.config.cfGameSettings.crosshair_size;
	}

	private void RefreshAlpha()
	{
		group.alpha = SaveManager.Instance.config.cfGameSettings.crosshair_alpha;
	}
}
