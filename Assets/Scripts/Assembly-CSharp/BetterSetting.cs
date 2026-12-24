using System;
using System.Collections.Generic;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

public abstract class BetterSetting : MonoBehaviour
{
	protected int value;

	protected int settingType;

	protected string[] options;

	public TextMeshProUGUI settingName;

	private string description;

	private Settings settings;

	public GameObject disabledOverlay;

	public TextMeshProUGUI t_disabledText;

	private bool hasSubscribed;

	private RectTransform rectTransform;

	private bool subscribed;

	private Action<string, object, CFSettings> saveAction;

	protected string _settingName;

	protected object _settingValue;

	private CFSettings cfSettings;

	private HashSet<string> hiddenSettings;

	private HashSet<string> advancedSettings;

	private bool mouseOver;

	protected void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x219E11D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void TrySubscribe()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x219E1AD) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x219E4B9) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x219E5E2) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnSettingUpdated(string settingName, object oldValue, object newValue)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x219E735) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x219E771) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public virtual void SetSetting(Action<string, object, CFSettings> saveAction, string settingName, object currentValue, Settings settings, CFSettings cfSettings)
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x219E8F8) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	private void CheckVisibility()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x219E351) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	private void OnLocaleChanged(Locale locale)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x219E538) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void RefreshLanguage()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x219EAF8) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	public void UpdateValue()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x219D8B9) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public abstract void ControllerInputDir(int dir, float multiplier);

	protected void SaveValue()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x219DC78) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	protected virtual void OnSetting()
	{
	}

	protected abstract void ShowValue();

	private void OnMouseEnter()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x219EB50) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void CustomPointerHandler()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x219E831) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void CheckExtraScripts()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x219EA50) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	public void Disable(string disableText)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2198C3E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void Enable()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2198C88) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public bool IsDisabled()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x219EBA6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected BetterSetting()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x219DF37) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
