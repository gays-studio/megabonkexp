using System.Collections.Generic;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class MapMenu : MonoBehaviour
{
	public Transform mapGridParent;

	public GameObject mapPrefabUi;

	public MyButton b_confirm;

	public BackEscape windowBackEscape;

	private List<MyButtonMap> mapButtons;

	public TextMeshProUGUI t_buttonDisabledText;

	private MyButton selectedButton;

	public MapData selectedMap;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x239682C) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void RefreshArrow()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2397042) is corrupt (Mismatched instance parameter. Expecting an instance of SelectionArrow, actually {'this' (function parameter, type MapMenu)}) and cannot be created as IL.");
	}

	private void OnSelectMap(MyButtonMap mapButton)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2396E8B) is corrupt (Mismatched instance parameter. Expecting an instance of MyButton, actually {'this' (function parameter, type MapMenu)}) and cannot be created as IL.");
	}

	private void OnConfirmMap(MyButtonMap mapButton)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2397098) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x239713A) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23971FF) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public void StartMap()
	{
	}
}
