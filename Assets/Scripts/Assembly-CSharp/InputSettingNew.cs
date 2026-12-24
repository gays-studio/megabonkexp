using System;
using System.Collections.Generic;
using System.Linq;
using Rewired;
using UnityEngine;

public class InputSettingNew : BetterSetting
{
	private class Hostage
	{
		public ActionElementMap actionElementMap;

		public Controller controller;

		public int elementIdentifierId;

		public Hostage(ActionElementMap actionElementMap)
		{
			this.actionElementMap = actionElementMap;
			controller = actionElementMap.controllerMap.controller;
			elementIdentifierId = actionElementMap.elementIdentifierId;
		}
	}

	public struct InputKey : IEquatable<InputKey>
	{
		public int elementId;

		public ControllerType controllerType;

		public int controllerId;

		public bool Equals(InputKey other)
		{
			if (elementId == other.elementId && controllerType == other.controllerType)
			{
				return controllerId == other.controllerId;
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (obj is InputKey other)
			{
				return Equals(other);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (elementId, controllerType, controllerId).GetHashCode();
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
		base.Awake();
		b_settingButton.A_StartHover += StartHover;
		b_settingButton.A_StopHover += StopHover;
		MyInputManager.A_SetCurrentController += RefreshController;
		Settings.A_ResetRewiredControls += OnControlsReset;
		A_MappingUpdated += OnMappingUpdated;
	}

	private new void OnDestroy()
	{
		base.OnDestroy();
		b_settingButton.A_StartHover += StartHover;
		b_settingButton.A_StopHover += StopHover;
		MyInputManager.A_SetCurrentController -= RefreshController;
		Settings.A_ResetRewiredControls -= OnControlsReset;
		A_MappingUpdated -= OnMappingUpdated;
	}

	private void OnMappingUpdated()
	{
		ShowValue();
	}

	private void OnEnable()
	{
		RefreshController(MyInputManager.currentController);
		CheckController();
	}

	private void CheckController()
	{
		if (isController)
		{
			disabledOverlay.SetActive(ReInput.controllers.joystickCount <= 0);
		}
	}

	private void StartHover()
	{
		glyphContainers[selectedIndex].Hover(true);
	}

	private void StopHover()
	{
		glyphContainers[selectedIndex].Hover(false);
	}

	public override void ControllerInputDir(int dir, float multiplier)
	{
		int num = selectedIndex;
		selectedIndex = Mathf.Clamp(dir, 0, glyphContainers.Length - 1);
		if (num != selectedIndex)
		{
			glyphContainers[num].Hover(false);
			glyphContainers[selectedIndex].Hover(true);
		}
	}

	private ControllerMap GetControllerMap()
	{
		return ReInput.players.GetPlayer(0).controllers.maps.GetMap(currentController, "Default", "Default");
	}

	private ControllerMap GetKeyboardMap()
	{
		return ReInput.players.GetPlayer(0).controllers.maps.GetMap(ControllerType.Keyboard, 0, "Default", "Default");
	}

	private ControllerMap GetMouseMap()
	{
		return ReInput.players.GetPlayer(0).controllers.maps.GetMap(ControllerType.Mouse, 0, "Default", "Default");
	}

	public void StartListening()
	{
		if (!disabledOverlay.activeSelf)
		{
			hostage = null;
			List<InputMapper.Context> contexts = ((!isController) ? GetContextKeyboardAndMouse() : GetContextController());
			KeyListener.Instance.StartListening(this, contexts);
		}
	}

	public void ForceListen(int index)
	{
		selectedIndex = index;
		StartListening();
	}

	private List<InputMapper.Context> GetContextController()
	{
		InputMapper.Context context = new InputMapper.Context
		{
			controllerMap = GetControllerMap(),
			actionId = actionId,
			actionRange = AxisRange.Full
		};
		ModifyContext(context);
		foreach (ActionElementMap elementMap in context.controllerMap.ElementMaps)
		{
			if (!IsElementMapFilteredOut(elementMap) && elementMap.actionId == actionId)
			{
				InputKey newInputKey = GetNewInputKey(elementMap);
				if (elementToGlyphPosition.ContainsKey(newInputKey) && elementToGlyphPosition[newInputKey] == selectedIndex)
				{
					context.actionElementMapToReplace = elementMap;
					hostage = new Hostage(elementMap);
					break;
				}
			}
		}
		return new List<InputMapper.Context> { context };
	}

	private List<InputMapper.Context> GetContextKeyboardAndMouse()
	{
		InputMapper.Context context = new InputMapper.Context
		{
			controllerMap = GetKeyboardMap(),
			actionId = actionId,
			actionRange = AxisRange.Full
		};
		InputMapper.Context context2 = new InputMapper.Context
		{
			controllerMap = GetMouseMap(),
			actionId = actionId,
			actionRange = AxisRange.Positive
		};
		ModifyContext(context);
		ModifyContext(context2);
		List<ActionElementMap> list = new List<ActionElementMap>();
		list.AddRange(context.controllerMap.ElementMaps.ToList());
		list.AddRange(context2.controllerMap.ElementMaps.ToList());
		foreach (ActionElementMap item in list)
		{
			if (!IsElementMapFilteredOut(item) && item.actionId == actionId)
			{
				InputKey newInputKey = GetNewInputKey(item);
				if (elementToGlyphPosition.ContainsKey(newInputKey) && elementToGlyphPosition[newInputKey] == selectedIndex)
				{
					if (item.controllerMap.controllerType == ControllerType.Keyboard)
					{
						context.actionElementMapToReplace = item;
						hostage = new Hostage(item);
						break;
					}
					if (item.controllerMap.controllerType == ControllerType.Mouse)
					{
						context2.actionElementMapToReplace = item;
						hostage = new Hostage(item);
						break;
					}
				}
			}
		}
		return new List<InputMapper.Context> { context, context2 };
	}

	private void TryInit()
	{
		if (ReInput.isReady && !isInitialized)
		{
			isInitialized = true;
			actionId = ReInput.mapping.GetActionId((string)_settingValue);
			isController = _settingName.Contains("controller");
			currentController = MyInputManager.currentController;
		}
	}

	protected override void ShowValue()
	{
		TryInit();
		CheckController();
		Player player = ReInput.players.GetPlayer(0);
		List<ControllerMap> list = new List<ControllerMap>();
		if (isController)
		{
			list.Add(GetControllerMap());
		}
		else
		{
			foreach (ControllerMap map in player.controllers.maps.GetMaps(player.controllers.Keyboard))
			{
				list.Add(map);
			}
			foreach (ControllerMap map2 in player.controllers.maps.GetMaps(player.controllers.Mouse))
			{
				list.Add(map2);
			}
		}
		ShowMapBindings(list);
	}

	private void ShowMapBindings(IList<ControllerMap> maps)
	{
		ClearGlyphs();
		int num = 0;
		int num2 = glyphContainers.Length;
		foreach (ControllerMap map in maps)
		{
			if (map == null || map.categoryId != ReInput.mapping.GetMapCategoryId("Default"))
			{
				continue;
			}
			foreach (ActionElementMap elementMap in map.ElementMaps)
			{
				if (IsElementMapFilteredOut(elementMap))
				{
					continue;
				}
				if (num >= num2)
				{
					break;
				}
				if (elementMap.actionId == actionId)
				{
					InputKey newInputKey = GetNewInputKey(elementMap);
					if (!elementToGlyphPosition.ContainsKey(newInputKey))
					{
						TryAddInputKey(elementMap, num);
					}
					int num3 = elementToGlyphPosition[newInputKey];
					glyphContainers[num3].Set(elementMap);
					num++;
				}
			}
		}
	}

	private bool IsElementMapFilteredOut(ActionElementMap actionElementMap)
	{
		if (_settingName == "keyboard_move_forward" || _settingName == "keyboard_move_right")
		{
			if (actionElementMap.axisContribution != Pole.Positive)
			{
				return true;
			}
		}
		else if ((_settingName == "keyboard_move_backward" || _settingName == "keyboard_move_left") && actionElementMap.axisContribution != Pole.Negative)
		{
			return true;
		}
		return false;
	}

	private void ModifyContext(InputMapper.Context context)
	{
		if (_settingName == "keyboard_move_forward" || _settingName == "keyboard_move_right")
		{
			context.actionRange = AxisRange.Positive;
		}
		else if (_settingName == "keyboard_move_backward" || _settingName == "keyboard_move_left")
		{
			context.actionRange = AxisRange.Negative;
		}
	}

	private void ClearGlyphs()
	{
		MyGlyphDisplay[] array = glyphContainers;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Set(null);
		}
	}

	private void RefreshController(Controller c)
	{
		if (c != currentController)
		{
			currentController = c;
			ShowValue();
		}
	}

	private void OnControlsReset()
	{
		elementToGlyphPosition.Clear();
		selectedIndex = 0;
		ShowValue();
	}

	public void UpdateMapping(bool result, ActionElementMap newActionElementMap)
	{
		if (newActionElementMap != null && result)
		{
			if (hostage != null && hostage.actionElementMap != null)
			{
				InputKey key = new InputKey
				{
					elementId = hostage.elementIdentifierId,
					controllerType = hostage.actionElementMap.controllerMap.controllerType,
					controllerId = hostage.actionElementMap.controllerMap.controllerId
				};
				TryRemoveInputKey(key);
				if (newActionElementMap.controllerMap.controller.name != hostage.controller.name)
				{
					hostage.actionElementMap.controllerMap.DeleteElementMap(hostage.actionElementMap.id);
				}
			}
			TryAddInputKey(newActionElementMap, selectedIndex);
		}
		ShowValue();
		A_MappingUpdated?.Invoke();
	}

	public void TryRemoveInputKey(ActionElementMap aem)
	{
		InputKey newInputKey = GetNewInputKey(aem);
		TryRemoveInputKey(newInputKey);
	}

	private void TryRemoveInputKey(InputKey key)
	{
		if (elementToGlyphPosition.ContainsKey(key))
		{
			elementToGlyphPosition.Remove(key);
		}
	}

	private void TryAddInputKey(ActionElementMap aem, int index)
	{
		InputKey newInputKey = GetNewInputKey(aem);
		elementToGlyphPosition[newInputKey] = index;
	}

	public InputKey GetNewInputKey(ActionElementMap aem)
	{
		return new InputKey
		{
			elementId = aem.elementIdentifierId,
			controllerType = aem.controllerMap.controllerType,
			controllerId = aem.controllerMap.controllerId
		};
	}

	private void OnInputMapped(InputMapper.InputMappedEventData obj)
	{
		if (obj.actionElementMap.actionId == actionId)
		{
			ShowValue();
		}
	}

	static InputSettingNew()
	{
		selectedIndex = 0;
		elementToGlyphPosition = new Dictionary<InputKey, int>();
	}
}
