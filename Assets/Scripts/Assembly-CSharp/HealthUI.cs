using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class HealthUI : MonoBehaviour
{
	public Transform healthBar;

	public Transform shieldBar;

	public Transform overhealBar;

	public CanvasGroup canvasGroup;

	private Vector3 defaultPosition;

	public TextMeshProUGUI t_hp;

	public TextMeshProUGUI t_shield;

	public bool followPlayer;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B598B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21B62ED) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnPlayerInventoryInit(PlayerInventory inventory)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21B68A4) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B6C6E) is corrupt (Mismatched instance parameter. Expecting an instance of GameManager, actually {'this' (function parameter, type HealthUI)}) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21B6F1D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void UpdateBars(PlayerHealth ph)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21B68FF) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void UpdateHealthBar(Transform bar, float value, float max)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21B7382) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnPortalOpen()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21B73D5) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnPortalClose()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21B7405) is corrupt (One of the arguments is null) and cannot be created as IL.");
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
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B74C1) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void RefreshHud()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21B6CE6) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void SetHealthBarColor(EHpBarColor color)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B615F) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public HealthUI()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21B7530) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
