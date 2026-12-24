using System;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MyButtonCharacter : MyButton
{
	public GameObject hoverOverlay;

	public GameObject unavailableOverlay;

	public TextMeshProUGUI t_name;

	public RawImage i_icon;

	public GameObject requiresPurchaseOverlay;

	public TextMeshProUGUI t_price;

	public GameObject star;

	public CharacterData characterData;

	public Material lockedMaterial;

	public static Action<MyButtonCharacter> A_Confirm;

	public static Action<MyButtonCharacter> A_Select;

	public bool canUseCharacter;

	private CharacterData data;

	public string cantUseCharacterReason;

	private new void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x238F2A2) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnEnable()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238F399) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x238F462) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnItemPurchased(UnlockableBase unlockable)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238F517) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public void SetCharacter(CharacterData data)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x238F5E8) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public void Refresh()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238F527) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public override void StartHover()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x238FA50) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public override void StopHover()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x238FAA1) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	protected override void OnClick()
	{
	}

	private new void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x238FB25) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public MyButtonCharacter()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x238FC50) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
