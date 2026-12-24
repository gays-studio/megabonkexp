using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using Rewired;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class KeyListener : MonoBehaviour
{
	public InputSettingNew currentlyChanging;

	public TextMeshProUGUI alertText;

	public TextMeshProUGUI t_countdown;

	public RawImage overlay;

	private float readyForKeyTime;

	private List<InputMapper.Context> contexts;

	public GameObject window;

	private bool result;

	private float timeout;

	public static KeyListener Instance;

	private List<InputMapper> mappers;

	private EventSystem eventSystem;

	private GameObject focusedObject;

	private bool hasSet;

	public static Action A_MapChanged;

	public static bool hasChangedKey;

	public bool justClosed
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2199B63) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		set
		{
		}
	}

	public bool isListening
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2199F23) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2199BE5) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void StartListening(InputSettingNew listener, List<InputMapper.Context> contexts)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2199D1F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private bool CanChange()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2199F4C) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnInputMapped(InputMapper.InputMappedEventData mapEvent)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2199FA6) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void StopMappers()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x219A1F1) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private bool OnIsElementAllowed(ControllerPollingInfo info)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x219A3CE) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x219AA12) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type KeyListener)}) and cannot be created as IL.");
	}

	private void StartMappers()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x219ABF6) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x219AF58) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void CloseListener(ActionElementMap newActionElementMap)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x219A05E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Close()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x219B39B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Cooldown()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x219B3D0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public bool IsListening()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x219B3E6) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public KeyListener()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x219B439) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
