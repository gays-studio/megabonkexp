using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using Rewired;
using Rewired.Integration.UnityUI;
using UnityEngine;

public class MyInputManager : MonoBehaviour
{
	public UserDataStore_FileCustom userDataStore;

	public RewiredStandaloneInputModule rewiredEventSystem;

	private static Player player;

	private static bool isSpaceNavigationActive;

	private static bool isHorizontalNavigationDuringChestActive;

	public static Action<Controller> A_SetCurrentController;

	public static string Jump;

	public static string JumpBhop;

	public static string Slide;

	public static string Aim;

	public static string Interact;

	public static string QuickReset;

	public static string MapOverlay;

	public static string Wallrun;

	public static string MoveHorizontal;

	public static string MoveVertical;

	public static string LookHorizontal;

	public static string LookVertical;

	public static string UIHorizontal;

	public static string UIVertical;

	public static string UISubmit;

	public static string UICancel;

	public static string UIAbort;

	public static string UIShoulderLeft;

	public static string UIShoulderRight;

	private static double mouseLastActiveTime;

	private bool isVerticalEnabled;

	private float vertUiInputDeadzoneEnter;

	private float vertUiInputDeadzoneExit;

	private float stoppedInputAtTime;

	private float resumeInputDelay;

	public static Controller currentController
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22FF1CB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
			throw new AnalysisFailedException("No IL was generated.");
		}
	}

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22FF33C) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22FF68B) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnSavesLoaded()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22FF8FB) is corrupt (Mismatched instance parameter. Expecting an instance of UserDataStore_FileCustom, actually {'this' (function parameter, type MyInputManager)}) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23001E2) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public static bool IsUsingController()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23008F3) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void CheckCurrentController()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2300352) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public static Player GetPlayer()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22FEE93) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public static Controller GetLastActiveController()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22FEDFB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public static bool GetButton(string action)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2300C41) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public static bool GetButtonDown(string action)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2300CE1) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public static bool GetButtonUp(string action)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2300D81) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public static float GetAxis(string action)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2300E21) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void SetController(Controller c)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2300A15) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public static void RefreshSpaceNavigation()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22FF969) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public static void RefreshHorizontalNavigationForChests(bool isChestWindowOpen)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2300EDB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public static bool IsActionBound(string action)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2301704) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnSettingUpdated(string settingName, object o1, object o2)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x230193B) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void OnWindowOpened(Window window)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23019DC) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void WindowUpdate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x230074A) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void ChangeVerticalUI(bool active)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2301AC3) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public MyInputManager()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2301B4E) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	static MyInputManager()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2301C76) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
