using System;
using System.Collections.Generic;
using System.Reflection;
using Assets.Scripts.Managers;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class LanguageWindow : Window
{
	public GameObject languageButtonPrefab;

	public SelectionGroupToggleSingle selectionGroup;

	private List<SelectionGroupToggleSingleButton> buttons;

	private new void Awake()
	{
		base.Awake();
		SelectionGroupToggleSingle selectionGroupToggleSingle = selectionGroup;
		selectionGroupToggleSingle.A_ButtonSelected = (Action<SelectionGroupToggleSingleButton>)Delegate.Combine(selectionGroupToggleSingle.A_ButtonSelected, new Action<SelectionGroupToggleSingleButton>(OnLanguageSelected));
	}

	private new void Start()
	{
		base.Start();
		int language = SaveManager.Instance.config.cfGameSettings.language;
		selectionGroup.ForceSelect(language);
		startBtn = selectionGroup.GetButton(language);
		ButtonManager.ForceHoverButton(startBtn);
	}

	private new void OnDestroy()
	{
		base.OnDestroy();
		SelectionGroupToggleSingle selectionGroupToggleSingle = selectionGroup;
		selectionGroupToggleSingle.A_ButtonSelected = (Action<SelectionGroupToggleSingleButton>)Delegate.Remove(selectionGroupToggleSingle.A_ButtonSelected, new Action<SelectionGroupToggleSingleButton>(OnLanguageSelected));
	}

	private new void OnEnable()
	{
		WindowManager.WindowOpened(this);
		Refresh();
	}

	private void Refresh()
	{
		if (buttons == null)
		{
			buttons = new List<SelectionGroupToggleSingleButton>();
			buttons.Add(languageButtonPrefab.GetComponent<SelectionGroupToggleSingleButton>());
		}
		foreach (SelectionGroupToggleSingleButton button in buttons)
		{
			button.gameObject.SetActive(value: false);
		}
		List<Locale> locales = LocalizationSettings.AvailableLocales.Locales;
		for (int i = 0; i < locales.Count; i++)
		{
			if (i >= buttons.Count)
			{
				SelectionGroupToggleSingleButton component = UnityEngine.Object.Instantiate(languageButtonPrefab, languageButtonPrefab.transform.parent).GetComponent<SelectionGroupToggleSingleButton>();
				buttons.Add(component);
				Navigation navigation = buttons[i].GetButton().navigation;
				navigation.selectOnUp = buttons[i - 1].GetButton();
				navigation.selectOnDown = null;
				buttons[i].GetButton().navigation = navigation;
				Navigation navigation2 = buttons[i - 1].GetButton().navigation;
				navigation2.selectOnDown = buttons[i].GetButton();
				buttons[i - 1].GetButton().navigation = navigation2;
			}
			buttons[i].gameObject.SetActive(value: true);
			buttons[i].GetComponentInChildren<TextMeshProUGUI>().text = LocalizationUtility.GetLanguageName(locales[i]);
		}
	}

	private void OnLanguageSelected(SelectionGroupToggleSingleButton btn)
	{
		FieldInfo field = typeof(CFGameSettings).GetField("language");
		CurrentSettings.Instance.BetterUpdateCfSettings(field.Name, btn.transform.GetSiblingIndex(), SaveManager.Instance.config.cfGameSettings);
		startBtn = btn;
	}
}
