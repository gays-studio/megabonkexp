using System;
using System.Linq;
using Assets.Scripts.Utility;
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

	private float vertUiInputDeadzoneEnter = 0.2f;

	private float vertUiInputDeadzoneExit = 0.2f;

	private float stoppedInputAtTime;

	private float resumeInputDelay = 4f;

	public static Controller currentController { get; private set; }

	private void Awake()
	{
		player = GetPlayer();
		SaveManager.A_SavesLoaded += OnSavesLoaded;
		CurrentSettings.A_SettingUpdated += OnSettingUpdated;
		WindowManager.A_WindowOpened += OnWindowOpened;
	}

	private void OnDestroy()
	{
		SaveManager.A_SavesLoaded -= OnSavesLoaded;
		CurrentSettings.A_SettingUpdated -= OnSettingUpdated;
		WindowManager.A_WindowOpened -= OnWindowOpened;
	}

	private void OnSavesLoaded()
	{
		userDataStore.UpdatePath();
		userDataStore.Load();
		RefreshSpaceNavigation();
	}

	private void Update()
	{
		CheckCurrentController();
		WindowUpdate();
		if (Input.mousePositionDelta.magnitude > 2f)
		{
			mouseLastActiveTime = ReInput.time.unscaledTime;
		}
	}

	public static bool IsUsingController()
	{
		Player player = GetPlayer();
		if (player == null)
		{
			return false;
		}
		Controller lastActiveController = player.controllers.GetLastActiveController();
		if (lastActiveController != null)
		{
			if (lastActiveController.GetLastTimeActive() < mouseLastActiveTime)
			{
				return false;
			}
			return lastActiveController.type == ControllerType.Joystick;
		}
		return false;
	}

	private void CheckCurrentController()
	{
		Controller controller = currentController;
		if (GetPlayer().controllers.joystickCount > 0 && GetPlayer().controllers.GetLastActiveController(ControllerType.Joystick) != null)
		{
			controller = GetPlayer().controllers.GetLastActiveController(ControllerType.Joystick);
		}
		if (controller != currentController)
		{
			SetController(controller);
		}
		else if (currentController == null && controller == null && player.controllers.joystickCount > 0)
		{
			SetController(player.controllers.Joysticks[0]);
		}
	}

	public static Player GetPlayer()
	{
		if (!ReInput.isReady)
		{
			return null;
		}
		if (ReInput.players == null)
		{
			return null;
		}
		if (player == null)
		{
			player = ReInput.players.GetPlayer(0);
		}
		return player;
	}

	public static Controller GetLastActiveController()
	{
		return player.controllers.GetLastActiveController();
	}

	public static bool GetButton(string action)
	{
		if (GetPlayer() == null)
		{
			return false;
		}
		return GetPlayer().GetButton(action);
	}

	public static bool GetButtonDown(string action)
	{
		if (GetPlayer() == null)
		{
			return false;
		}
		return GetPlayer().GetButtonDown(action);
	}

	public static bool GetButtonUp(string action)
	{
		if (GetPlayer() == null)
		{
			return false;
		}
		return GetPlayer().GetButtonUp(action);
	}

	public static float GetAxis(string action)
	{
		if (GetPlayer() == null)
		{
			return 0f;
		}
		return GetPlayer().GetAxis(action);
	}

	private void SetController(Controller c)
	{
		if (currentController == c)
		{
			MyLogger.LogError("Cant set the same controller twice");
			return;
		}
		currentController = c;
		A_SetCurrentController?.Invoke(currentController);
	}

	public static void RefreshSpaceNavigation()
	{
		if (SaveManager.Instance?.config?.cfControlSettings == null)
		{
			return;
		}
		bool flag = SaveManager.Instance.config.cfControlSettings.space_navigation == 1;
		if (flag == isSpaceNavigationActive)
		{
			return;
		}
		isSpaceNavigationActive = flag;
		Keyboard keyboard = player.controllers.Keyboard;
		ControllerMap map = player.controllers.maps.GetMap(keyboard, "UI", "Default");
		if (map == null)
		{
			return;
		}
		foreach (ActionElementMap item in map.ElementMapsWithAction("UISubmit"))
		{
			if (item.keyCode == KeyCode.Space)
			{
				item.enabled = isSpaceNavigationActive;
			}
		}
	}

	public static void RefreshHorizontalNavigationForChests(bool isChestWindowOpen)
	{
		if (SaveManager.Instance?.config?.cfControlSettings == null)
		{
			return;
		}
		bool flag = SaveManager.Instance.config.cfControlSettings.horizontal_navigation == 1;
		Keyboard keyboard = player.controllers.Keyboard;
		ControllerMap map = player.controllers.maps.GetMap(keyboard, "UI", "Default");
		if (map == null)
		{
			return;
		}
		foreach (ActionElementMap item in map.ElementMapsWithAction("UIHorizontal"))
		{
			if (item.keyCode == KeyCode.D || item.keyCode == KeyCode.A)
			{
				item.enabled = !isChestWindowOpen || flag;
			}
		}
	}

	public static bool IsActionBound(string action)
	{
		Keyboard keyboard = player.controllers.Keyboard;
		ControllerMap map = player.controllers.maps.GetMap(keyboard, "Default", "Default");
		if (map == null)
		{
			return false;
		}
		return map.ElementMapsWithAction(action).Any();
	}

	private void OnSettingUpdated(string settingName, object o1, object o2)
	{
		if (settingName == "space_navigation")
		{
			RefreshSpaceNavigation();
		}
	}

	private void OnWindowOpened(Window window)
	{
		if ((bool)GameManager.Instance)
		{
			float axis = GetAxis(UIVertical);
			if (isVerticalEnabled && Mathf.Abs(axis) > vertUiInputDeadzoneEnter)
			{
				ChangeVerticalUI(false);
			}
		}
	}

	private void WindowUpdate()
	{
		if (GameManager.Instance == null)
		{
			if (!isVerticalEnabled)
			{
				ChangeVerticalUI(true);
			}
		}
		else if (!isVerticalEnabled)
		{
			if (Time.time >= stoppedInputAtTime + resumeInputDelay)
			{
				ChangeVerticalUI(true);
			}
			else if (!WindowManager.HasOpenWindow())
			{
				ChangeVerticalUI(true);
			}
			else
			{
				float axis = GetAxis(UIVertical);
				if (!isVerticalEnabled && Mathf.Abs(axis) < vertUiInputDeadzoneExit)
				{
					ChangeVerticalUI(true);
				}
			}
		}
	}

	private void ChangeVerticalUI(bool active)
	{
		isVerticalEnabled = active;
		if (active)
		{
			rewiredEventSystem.verticalAxis = UIVertical;
			return;
		}
		rewiredEventSystem.verticalAxis = string.Empty;
		stoppedInputAtTime = Time.time;
	}

	static MyInputManager()
	{
		isSpaceNavigationActive = true;
		isHorizontalNavigationDuringChestActive = false;
		Jump = "Jump";
		JumpBhop = "Jump Bhop";
		Slide = "Slide";
		Aim = "Aim";
		Interact = "Interact";
		QuickReset = "QuickReset";
		MapOverlay = "MapOverlay";
		Wallrun = "Wallrun";
		MoveHorizontal = "Move Horizontal";
		MoveVertical = "Move Vertical";
		LookHorizontal = "Look Horizontal";
		LookVertical = "Look Vertical";
		UIHorizontal = "UIHorizontal";
		UIVertical = "UIVertical";
		UISubmit = "UISubmit";
		UICancel = "UICancel";
		UIAbort = "UIAbort";
		UIShoulderLeft = "UIShoulderLeft";
		UIShoulderRight = "UIShoulderRight";
	}
}
