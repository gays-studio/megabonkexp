using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

public class SkinSelection : MonoBehaviour
{
	public GameObject skinContainerPrefab;

	private List<SkinContainer> containers;

	public MyButton b_confirm;

	private List<SkinData> skins;

	private int currentlySelected;

	private SkinContainer previousSelected;

	public static Action<SkinContainer> A_ForceSkinDisplay;

	private SkinContainer lastSelectedSkinContainer;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x239860A) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23988BA) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void Start()
	{
	}

	private void OnSkinHover(SkinContainer skinContainer)
	{
		throw new AnalysisFailedException("An action of type Implicit4ByteFieldReadAction at (0x2398B79) is corrupt (Local local3 has been stripped out for being unused, so doesn't have a variable.) and cannot be created as IL.");
	}

	private void OnSkinHoverMouse(SkinContainer skinContainer)
	{
	}

	private void OnSkinHoverMouseExit(SkinContainer skinContainer)
	{
		OnSkinHover(skinContainer);
	}

	private void SetCurrentlySelected(int index, ECharacter character)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2398C68) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	public void DisableNavigation()
	{
	}

	public void CreateNavigation(Button backButton)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2399058) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void EnableNavigation(Button backButton)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23956A8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void SetConfirmButtonNav()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2398EEA) is corrupt (Mismatched instance parameter. Expecting an instance of MyButton, actually {'this' (function parameter, type SkinSelection)}) and cannot be created as IL.");
	}

	public void SetCharacter(MyButtonCharacter charButton)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2393A03) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SetNotUnlocked()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23937F1) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
