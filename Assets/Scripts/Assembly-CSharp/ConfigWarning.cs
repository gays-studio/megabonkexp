using System.Collections;
using System.Collections.Generic;
using System.IO;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using TMPro;
using UnityEngine;

public class ConfigWarning : MonoBehaviour
{
	public GameObject overlay;

	public TextMeshProUGUI t_warning;

	public TextSizer textSizer;

	private string configFilePath;

	public static ConfigWarning Instance;

	private void Awake()
	{
		if (Instance != null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else
		{
			Instance = this;
		}
	}

	public void OpenFile()
	{
		ExplorerUtility.OpenInFileExplorer(configFilePath);
	}

	public void RefreshFile()
	{
		overlay.SetActive(value: false);
		SaveManager.Instance.Load(loadBackup: false);
	}

	public void LoadBackup()
	{
		overlay.SetActive(value: false);
		SaveManager.Instance.Load(loadBackup: true);
	}

	public void ResetFile()
	{
		string localizedString = LocalizationUtility.GetLocalizedString("MainMenuOther", "WARNING");
		Dictionary<string, string> smartStrings = new Dictionary<string, string>
		{
			{ "file", Path.GetFileName(configFilePath) }
		};
		string localizedString2 = LocalizationUtility.GetLocalizedString("MainMenuOther", "CONFIG_ERROR_RESET_WARNING", smartStrings);
		AlwaysUi.Instance.dynamicWindows.NewWindowPrompt(localizedString, localizedString2, delegate
		{
			if (File.Exists(configFilePath))
			{
				File.Delete(configFilePath);
			}
			overlay.SetActive(value: false);
			SaveManager.Instance.Load(loadBackup: false);
		});
	}

	public void IgnoreWarning()
	{
		string localizedString = LocalizationUtility.GetLocalizedString("MainMenuOther", "WARNING");
		string localizedString2 = LocalizationUtility.GetLocalizedString("MainMenuOther", "CONFIG_ERROR_IGNORE_WARNING");
		AlwaysUi.Instance.dynamicWindows.NewWindowPrompt(localizedString, localizedString2, delegate
		{
			overlay.SetActive(value: false);
			SaveManager.Instance.LoadNoSave();
		});
	}

	public void ShowWarning(string e, string filePath)
	{
		StartCoroutine(ShowWarningCoroutine(e, filePath));
	}

	private IEnumerator ShowWarningCoroutine(string e, string filepath)
	{
		yield return null;
		LanguageStartup.SetSystemLanguage();
		overlay.SetActive(value: true);
		configFilePath = filepath;
		Dictionary<string, string> smartStrings = new Dictionary<string, string>
		{
			{ "error", "\n\n<color=red><size=85%>" + e + "\n" + filepath + "</size></color>" }
		};
		t_warning.text = LocalizationUtility.GetLocalizedString("MainMenuOther", "CONFIG_ERROR_MSG", smartStrings);
		textSizer.Refresh();
		textSizer.Recalculate();
		UiUtility.RebuildUi(base.transform);
	}

	public void HideWarning()
	{
		overlay.SetActive(value: false);
	}
}
