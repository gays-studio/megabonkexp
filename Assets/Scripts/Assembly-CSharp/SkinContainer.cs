using System;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SkinContainer : MyButton, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public RawImage skinIcon;

	public GameObject locked;

	public GameObject notSelectedOverlay;

	public GameObject purchaseOverlay;

	public TextMeshProUGUI t_price;

	public SkinData skin;

	public static Action<SkinContainer> A_Hover;

	public static Action<SkinContainer> A_HoverMouse;

	public static Action<SkinContainer> A_HoverMouseExit;

	public static Action<SkinData> A_Purchased;

	public void SetSkin(SkinData skin)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2397B6D) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	public void SetSelected(bool isSelected)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2397CC8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override void StartHover()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2397D23) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type SkinContainer)}) and cannot be created as IL.");
	}

	private bool IsLocked()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2397E48) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private bool NeedPurchase()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2397EA4) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public ECharacter GetCharacter()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2397EBB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override void StopHover()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2397F09) is corrupt (Mismatched instance parameter. Expecting an instance of ToolTip, actually {'this' (function parameter, type SkinContainer)}) and cannot be created as IL.");
	}

	private void OnDisable()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2397FA9) is corrupt (Mismatched instance parameter. Expecting an instance of ToolTip, actually {'this' (function parameter, type SkinContainer)}) and cannot be created as IL.");
	}

	protected override void OnClick()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2398086) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void TooltipHoverEnter()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2397D9F) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type SkinContainer)}) and cannot be created as IL.");
	}

	private void TooltipHoverExit()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2397F59) is corrupt (Mismatched instance parameter. Expecting an instance of ToolTip, actually {'this' (function parameter, type SkinContainer)}) and cannot be created as IL.");
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		TooltipHoverEnter();
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23983F0) is corrupt (Mismatched instance parameter. Expecting an instance of ToolTip, actually {'this' (function parameter, type SkinContainer)}) and cannot be created as IL.");
	}

	public SkinContainer()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2398400) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
