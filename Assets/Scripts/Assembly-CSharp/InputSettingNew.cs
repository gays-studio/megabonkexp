using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using Rewired;

public class InputSettingNew : BetterSetting
{
	private class Hostage
	{
		public ActionElementMap actionElementMap;

		public Controller controller;

		public int elementIdentifierId;

		public Hostage(ActionElementMap actionElementMap)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A1724) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}

	public struct InputKey : IEquatable<InputKey>
	{
		public int elementId;

		public ControllerType controllerType;

		public int controllerId;

		public bool Equals(InputKey other)
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21A3122) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override bool Equals(object obj)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A3169) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override int GetHashCode()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21A3216) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}
	}

	public MyGlyphDisplay[] glyphContainers;

	public MyButtonSetting b_settingButton;

	private Controller currentController;

	private bool isController;

	private int actionId;

	private bool isInitialized;

	private static int selectedIndex;

	private static Dictionary<InputKey, int> elementToGlyphPosition;

	private Hostage hostage;

	private ActionElementMap aemKeyboard;

	private ActionElementMap aemMouse;

	private ActionElementMap aemController;

	public static Action A_MappingUpdated;

	private new void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x219F79F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private new void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x219FB98) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnMappingUpdated()
	{
		throw new AnalysisFailedException("No IL was generated.");
	}

	private void OnEnable()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x219FEF1) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void CheckController()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A0047) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void StartHover()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A00E8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void StopHover()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A0198) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override void ControllerInputDir(int dir, float multiplier)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A0206) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private ControllerMap GetControllerMap()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A032E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private ControllerMap GetKeyboardMap()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A03EB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private ControllerMap GetMouseMap()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A04AB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void StartListening()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21A057E) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type InputSettingNew)}) and cannot be created as IL.");
	}

	public void ForceListen(int index)
	{
		StartListening();
	}

	private List<InputMapper.Context> GetContextController()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21A06BC) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private List<InputMapper.Context> GetContextKeyboardAndMouse()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21A0E2F) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void TryInit()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A1785) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	protected override void ShowValue()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21A1A3B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void ShowMapBindings(IList<ControllerMap> maps)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A232D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private bool IsElementMapFilteredOut(ActionElementMap actionElementMap)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21A161D) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void ModifyContext(InputMapper.Context context)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21A153D) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void ClearGlyphs()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A2C7E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void RefreshController(Controller c)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x219FFE8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnControlsReset()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A2E91) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void UpdateMapping(bool result, ActionElementMap newActionElementMap)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x219B1C7) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void TryRemoveInputKey(ActionElementMap aem)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x219A998) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void TryRemoveInputKey(InputKey key)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A2F63) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void TryAddInputKey(ActionElementMap aem, int index)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A2D09) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public InputKey GetNewInputKey(ActionElementMap aem)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A16B8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnInputMapped(InputMapper.InputMappedEventData obj)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A3034) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	static InputSettingNew()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21A30D9) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
