using System;
using System.Collections.Generic;
using System.Reflection;
using Assets.Scripts.Settings___Saves.SaveFiles;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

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

	private HashSet<string> hiddenSettings = new HashSet<string>
	{
		"pege_mode",
		"unlock_all",
		"debug_enemy_scaling",
		"quick_reset_time"
	};

	private HashSet<string> advancedSettings = new HashSet<string>
	{
		"keyboard_jump_ignore_extra_jumps",
		"space_navigation",
		"show_hud",
		"skip_chest_animation",
		"skip_portal_animation",
		"enable_silver_pots",
		"show_item_feed",
		"super_quick_resets",
		"keyboard_hold_to_wallrun",
		"xp_gold_hud"
	};

	private bool mouseOver;

	protected void Awake()
	{
		rectTransform = GetComponent<RectTransform>();
		TrySubscribe();
		CheckVisibility();
	}

	private void TrySubscribe()
	{
		if (!subscribed)
		{
			subscribed = true;
			LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
			CurrentSettings.A_SettingUpdated += OnSettingUpdated;
		}
	}

	private void Start()
	{
		OnLocaleChanged(LocalizationSettings.SelectedLocale);
		CheckVisibility();
	}

	protected void OnDestroy()
	{
		LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
		CurrentSettings.A_SettingUpdated -= OnSettingUpdated;
	}

	private void OnSettingUpdated(string settingName, object oldValue, object newValue)
	{
		if (settingName == "show_advanced_settings")
		{
			CheckVisibility();
		}
	}

	private void Update()
	{
		CustomPointerHandler();
	}

	public virtual void SetSetting(Action<string, object, CFSettings> saveAction, string settingName, object currentValue, Settings settings, CFSettings cfSettings)
	{
		this.saveAction = saveAction;
		_settingName = settingName;
		_settingValue = currentValue;
		this.settings = settings;
		this.cfSettings = cfSettings;
		options = ConfigSettingsUtility.GetSettingValues(settingName);
		description = ConfigSettingsUtility.GetSettingDescription(settingName);
		this.settingName.text = ConfigSettingsUtility.SettingNameToReadable(settingName, cfSettings);
		OnSetting();
		ShowValue();
		CheckExtraScripts();
	}

	private void CheckVisibility()
	{
		if (hiddenSettings.Contains(_settingName))
		{
			base.gameObject.SetActive(false);
		}
		else if (advancedSettings.Contains(_settingName))
		{
			base.gameObject.SetActive(SaveManager.Instance?.config?.cfGameSettings.show_advanced_settings == 1);
		}
	}

	private void OnLocaleChanged(Locale locale)
	{
		RefreshLanguage();
	}

	private void RefreshLanguage()
	{
		settingName.text = ConfigSettingsUtility.SettingNameToReadable(_settingName, cfSettings);
		ShowValue();
	}

	public void UpdateValue()
	{
		FieldInfo field = cfSettings.GetType().GetField(_settingName);
		if (field != null)
		{
			_settingValue = field.GetValue(cfSettings);
			options = ConfigSettingsUtility.GetSettingValues(_settingName);
			OnSetting();
			ShowValue();
		}
	}

	public abstract void ControllerInputDir(int dir, float multiplier);

	protected void SaveValue()
	{
		saveAction(_settingName, _settingValue, cfSettings);
	}

	protected virtual void OnSetting()
	{
	}

	protected abstract void ShowValue();

	private void OnMouseEnter()
	{
		mouseOver = true;
	}

	private void CustomPointerHandler()
	{
		if (rectTransform.rect.Contains(rectTransform.InverseTransformPoint(Input.mousePosition)))
		{
			if (!mouseOver)
			{
				mouseOver = true;
			}
		}
		else if (mouseOver)
		{
			mouseOver = false;
		}
	}

	private void CheckExtraScripts()
	{
		if (_settingName == "fps_limit")
		{
			base.gameObject.AddComponent<FpsLimitSetting>();
		}
		if (_settingName == "inverted_horizontal_axis" || _settingName == "inverted_vertical_axis")
		{
			base.gameObject.AddComponent<InvertedSettingTroll>();
		}
	}

	public void Disable(string disableText)
	{
		disabledOverlay.SetActive(true);
		t_disabledText.text = disableText;
	}

	public void Enable()
	{
		disabledOverlay.SetActive(false);
	}

	public bool IsDisabled()
	{
		if (disabledOverlay == null)
		{
			return false;
		}
		return disabledOverlay.activeSelf;
	}
}
