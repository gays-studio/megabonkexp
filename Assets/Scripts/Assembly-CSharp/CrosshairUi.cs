using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Cpp2IlInjected;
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

	public float movingSize;

	public float airborneSize;

	private float globalSizeMultiplier;

	private float defaultSize;

	private float desiredSize;

	private bool hoveringEnemy;

	private bool isVisible;

	private static float yMin;

	private static float yMax;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2376E75) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2377155) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2377419) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void CheckVisible()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23776F5) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x23778DB) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.Il2CppClassIdentifier) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2377C44) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void FindDesiredSize()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2377AE1) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public static Vector3 GetCrosshairRaycastPosition()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2377F20) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public static Vector3 GetCrosshairUiPosition()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2377A7B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnSettingUpdated(string settingName, object oldValue, object newValue)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23780D1) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void OnWeaponAdded(WeaponBase weapon)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2378123) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnWeaponRemoved(WeaponBase weapon)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2378133) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void RefreshSize()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2377595) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void RefreshAlpha()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23774DD) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
