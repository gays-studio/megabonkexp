using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

public class HatSelection : MonoBehaviour
{
	public HatSelectionPopupWindow hatSelectionPopupWindow;

	public Texture noHatTexture;

	public LocalizedString localizedNoHat;

	public ButtonTextWrapper textWrapper;

	public TextSizer textSizer;

	private static int index;

	public TextMeshProUGUI t_hatName;

	public RawImage i_hatIcon;

	private List<HatData> availableHats;

	private ECharacter character;

	public HatData selectedHatData;

	public static Action A_HatChanged;

	public static Action<HatData> A_HatHover;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23ACAA1) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23ACBC1) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnEnable()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23ACC89) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void CheckInit(bool force)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23ACD60) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void HoverHat(HatData hatData)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23AD3E1) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SelectHat(HatData hatData)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23AD4AA) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void UpdateHatText()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23ADA15) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void OnSelectCharacter(MyButtonCharacter characterButton)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23ADB87) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private int NumSongs()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23ADCF7) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
