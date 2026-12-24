using System;
using System.Collections.Generic;
using Assets.Scripts.UI.Localization;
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

	private List<InputMapper> mappers = new List<InputMapper>();

	private EventSystem eventSystem;

	private GameObject focusedObject;

	private bool hasSet = true;

	public static Action A_MapChanged;

	public static bool hasChangedKey;

	public bool justClosed { get; set; }

	public bool isListening { get; private set; }

	private void Awake()
	{
		if ((bool)Instance)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		Instance = this;
		window.SetActive(false);
		hasChangedKey = false;
	}

	public void StartListening(InputSettingNew listener, List<InputMapper.Context> contexts)
	{
		if (!overlay.enabled && !justClosed)
		{
			window.SetActive(true);
			this.contexts = contexts;
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("action", "</size>\n" + listener.settingName.text);
			alertText.text = "<size=70%>" + LocalizationUtility.GetLocalizedStringReference("SettingsUi", "INPUT_LISTENER").GetLocalizedString(new object[1] { dictionary });
			result = false;
			currentlyChanging = listener;
			overlay.enabled = true;
			hasSet = false;
			readyForKeyTime = Time.time + 0.2f;
			isListening = false;
			timeout = 5f;
		}
	}

	private bool CanChange()
	{
		if (Time.time >= readyForKeyTime)
		{
			return !hasSet;
		}
		return false;
	}

	private void OnInputMapped(InputMapper.InputMappedEventData mapEvent)
	{
		result = true;
		CloseListener(mapEvent.actionElementMap);
		A_MapChanged?.Invoke();
	}

	private void StopMappers()
	{
		foreach (InputMapper mapper in mappers)
		{
			mapper.Stop();
		}
	}

	private bool OnIsElementAllowed(ControllerPollingInfo info)
	{
		int actionId = ReInput.mapping.GetActionId("UIAbort");
		ControllerMap map = ReInput.players.GetPlayer(0).controllers.maps.GetMap(info.controller, "UI", "Default");
		if (map == null)
		{
			return true;
		}
		foreach (ActionElementMap elementMap in map.ElementMaps)
		{
			if (elementMap.actionId == actionId && info.elementIdentifierId == elementMap.elementIdentifierId)
			{
				foreach (InputMapper.Context context in contexts)
				{
					if (context.actionElementMapToReplace != null)
					{
						context.actionElementMapToReplace.controllerMap.DeleteElementMap(context.actionElementMapToReplace.id);
						currentlyChanging.TryRemoveInputKey(context.actionElementMapToReplace);
					}
				}
				AudioManager.Instance.uiAbort.Play();
				CloseListener(null);
				return false;
			}
		}
		return true;
	}

	private void Update()
	{
		if (!window.activeInHierarchy)
		{
			return;
		}
		timeout -= Time.deltaTime;
		t_countdown.text = string.Format("{0}", Mathf.CeilToInt(timeout));
		if (timeout <= 0f)
		{
			CloseListener(null);
		}
		else if (!CanChange() && !isListening)
		{
			isListening = true;
			StartMappers();
		}
	}

	private void StartMappers()
	{
		isListening = true;
		for (int i = 0; i < contexts.Count; i++)
		{
			if (mappers.Count <= i)
			{
				InputMapper inputMapper = new InputMapper();
				inputMapper.InputMappedEvent += OnInputMapped;
				inputMapper.options.isElementAllowedCallback += OnIsElementAllowed;
				inputMapper.options.allowKeyboardKeysWithModifiers = false;
				inputMapper.options.allowKeyboardModifierKeyAsPrimary = true;
				inputMapper.options.checkForConflicts = true;
				inputMapper.options.ignoreMouseXAxis = true;
				inputMapper.options.ignoreMouseYAxis = true;
				inputMapper.options.timeout = 5f;
				mappers.Add(inputMapper);
			}
			mappers[i].Start(contexts[i]);
		}
	}

	private void OnDestroy()
	{
		foreach (InputMapper mapper in mappers)
		{
			mapper.InputMappedEvent -= OnInputMapped;
			mapper.options.isElementAllowedCallback -= OnIsElementAllowed;
		}
	}

	private void CloseListener(ActionElementMap newActionElementMap)
	{
		if (hasSet || justClosed || !window.activeInHierarchy || currentlyChanging == null)
		{
			return;
		}
		currentlyChanging.UpdateMapping(result, newActionElementMap);
		StopMappers();
		if (result)
		{
			AudioManager.Instance.uiInputSet.Play();
			if (result)
			{
				hasChangedKey = true;
			}
		}
		hasSet = true;
		currentlyChanging = null;
		justClosed = true;
		Invoke("Close", 0.1f);
		Invoke("Cooldown", 0.25f);
	}

	private void Close()
	{
		window.SetActive(false);
		overlay.enabled = false;
		isListening = false;
	}

	private void Cooldown()
	{
		justClosed = false;
	}

	public bool IsListening()
	{
		if (!isListening)
		{
			return justClosed;
		}
		return true;
	}
}
