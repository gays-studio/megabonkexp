using System;
using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;
using UnityEngine;

public class PlayerRenderer : MonoBehaviour
{
	public PlayerMovement playerMovement;

	public Animator animator;

	public Material damageFlash;

	private Material defaultMaterial;

	public SkinnedMeshRenderer renderer;

	private Transform hatTransform;

	private MeshRenderer hatRenderer;

	private MeshFilter hatFilter;

	public Transform hips;

	public Transform torso;

	private Quaternion desiredLookRotation;

	private float rotationSpeed;

	private float stoppedMovingAtTime;

	private float movingToIdleTimeout;

	private bool moving;

	private float resetMaterialTime;

	private GameObject rendererObject;

	public Action<CharacterData> A_CharacterSet;

	private CharacterData characterData;

	private SkinData skinData;

	public List<Renderer> subRenderers;

	protected Material[] activeMaterials;

	private List<Material> allMaterials;

	private Color defaultGoochDarkColor;

	private HatData currentHat;

	private bool isDamageFlash;

	private Material[] beforeDamageFlashMaterials;

	private bool shieldActive;

	private Outline outline;

	private Outline hatOutline;

	public Color shieldColor;

	public Color colorFreeze;

	public Color colorMud;

	public Color poisonColor;

	public Color colorNothing;

	private Vector3 smoothedNormal;

	private Vector3 lastValidMoveDirection;

	private float smoothingMultiplier;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21758D8) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2176115) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnInventoryInit(PlayerInventory inventory)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21766C4) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SetCharacter(CharacterData characterData, PlayerInventory inventory, Vector3 spawnDir)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x217680F) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Transform, actually {'this' (function parameter, type PlayerRenderer)}) and cannot be created as IL.");
	}

	private void CreateMaterials(int amount)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2178001) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SetSkin(SkinData skinData)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2177070) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public HatData GetCurrentHat()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21784D7) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public void SetHat(HatData hatData)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2177ACE) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void LateUpdate()
	{
	}

	private bool HasRenderer()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2178547) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void ResetMaterial()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2178558) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void ForceMoving(bool b)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21785D3) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Animator, actually {'local2' (type System.Int32)}) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21786C8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void ForceRotation(Vector3 dir)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x217954E) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void ForceWalkAnimation()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21795D6) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Animator, actually {'this' (function parameter, type PlayerRenderer)}) and cannot be created as IL.");
	}

	private void OnPause(bool paused)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2179629) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDamage(PlayerHealth ph, DamageContainer dc, bool shieldDamage)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x217968D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnHeal(PlayerHealth ph, float amount, bool isShield)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2179764) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void ChangeShield(bool on)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2176719) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void RefreshPlayerOutlines()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x217980B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SetMaterial(Material mat)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2179AA5) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void SetIdle()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2179CDA) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDeath()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2179D78) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnStatusEffectAdded(EStatusEffect effect, bool newEffect)
	{
		RefreshStatusEffectColor();
	}

	private void OnStatusEffectRemoved(EStatusEffect effect)
	{
		RefreshStatusEffectColor();
	}

	private void RefreshStatusEffectColor()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2179E3F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void SetOutlineColor(Color color)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x217A66D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SetRim(Color color, float size)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x217A754) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SetRimOff()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x217A8A1) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public PlayerRenderer()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x217A977) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
