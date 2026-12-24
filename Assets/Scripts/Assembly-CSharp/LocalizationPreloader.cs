using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;

public class LocalizationPreloader : MonoBehaviour
{
	private float startedLoadingTablesTime;

	public List<string> tableNamesToPreload = new List<string> { "Main Menu", "MainMenuOther", "SettingsUi", "Other", "Enemies", "Items", "Weapons" };

	private float timeoutAtTime;

	private bool startedLoading;

	private void Start()
	{
		timeoutAtTime = Time.time + 15f;
		StartCoroutine(LoadStringTablesCoroutine());
	}

	private IEnumerator LoadStringTablesCoroutine()
	{
		yield return LocalizationSettings.InitializationOperation;
		startedLoadingTablesTime = Time.time;
		foreach (string item in tableNamesToPreload)
		{
			yield return LocalizationSettings.StringDatabase.GetTableAsync(item);
		}
		MyLogger.Log("✅ All localization tables preloaded. Elapsed time: " + (Time.time - startedLoadingTablesTime) + " seconds.");
		LoadMain();
	}

	private void Update()
	{
		if (Time.time > timeoutAtTime && !startedLoading)
		{
			MyLogger.LogErrorInBuild("Localization preloading timed out after 15 seconds. Proceeding to Main Menu without preloading all tables.");
			LoadMain();
		}
	}

	private void LoadMain()
	{
		if (!startedLoading)
		{
			SceneManager.LoadScene("MainMenu");
			startedLoading = true;
		}
	}
}
