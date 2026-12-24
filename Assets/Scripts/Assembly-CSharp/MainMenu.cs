using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Assets.Scripts.Managers;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class MainMenu : MonoBehaviour
{
	public static Action A_MenuOpened;

	public MenuCamera menuCamera;

	public GameObject btnUnlocks;

	public GameObject btnQuests;

	public GameObject btnShop;

	public GameObject leaderboards;

	public GameObject quickQuests;

	public MyButton btnPlay;

	private bool isAnimating;

	public GameObject blockRaycastOverlay;

	public GameObject newButtonParticles;

	public MapSelectionUi mapSelectionUi;

	public GameObject tabMenu;

	public GameObject tabCharacters;

	public GameObject tabMaps;

	public GameObject tabShop;

	public GameObject tabUnlocks;

	public GameObject tabLogs;

	public GameObject settings;

	public GameObject credits;

	public GameObject quests;

	public GameObject leaderboardsFull;

	private GameObject currentTab;

	private void Awake()
	{
		currentTab = tabMenu;
		MyTime.Unpause();
		SaveManager.A_SavesLoaded = (Action)Delegate.Combine(SaveManager.A_SavesLoaded, new Action(RefreshButtons));
	}

	private void OnDestroy()
	{
		SaveManager.A_SavesLoaded = (Action)Delegate.Remove(SaveManager.A_SavesLoaded, new Action(RefreshButtons));
	}

	private void Start()
	{
		if (SaveManager.loaded)
		{
			SaveManager.Instance.SaveProgression();
			SaveManager.Instance.SaveStats();
		}
		RefreshButtons();
		mapSelectionUi.Init();
		SteamLeaderboardsManagerNew.MenuOpened();
		MyInputManager.RefreshHorizontalNavigationForChests(false);
		A_MenuOpened?.Invoke();
	}

	private void RefreshButtons()
	{
		if (!SaveManager.loaded || SaveManager.Instance == null || SaveManager.Instance.progression == null || SaveManager.Instance.config == null)
		{
			return;
		}
		List<GameObject> list = new List<GameObject>();
		if (SaveManager.Instance.progression.menuMeta.HasMenuUnlocks())
		{
			btnUnlocks.SetActive(value: true);
			if (!SaveManager.Instance.config.preferences.hasShownUnlocks)
			{
				SaveManager.Instance.config.preferences.hasShownUnlocks = true;
				list.Add(btnUnlocks);
			}
		}
		else
		{
			btnUnlocks.SetActive(value: false);
		}
		if (SaveManager.Instance.progression.menuMeta.HasMenuQuests())
		{
			btnQuests.SetActive(value: true);
			if (!SaveManager.Instance.config.preferences.hasShownQuests)
			{
				SaveManager.Instance.config.preferences.hasShownQuests = true;
				list.Add(btnQuests);
			}
		}
		else
		{
			btnQuests.SetActive(value: false);
		}
		if (SaveManager.Instance.progression.menuMeta.HasMenuShop())
		{
			btnShop.SetActive(value: true);
			if (!SaveManager.Instance.config.preferences.hasShownShop)
			{
				SaveManager.Instance.config.preferences.hasShownShop = true;
				list.Add(btnShop);
			}
		}
		else
		{
			btnShop.SetActive(value: false);
		}
		if (SaveManager.Instance.progression.menuMeta.HasLeaderboards())
		{
			leaderboards.SetActive(value: true);
			if (!SaveManager.Instance.config.preferences.hasShownLeaderboards)
			{
				SaveManager.Instance.config.preferences.hasShownLeaderboards = true;
				list.Add(leaderboards);
			}
		}
		else
		{
			leaderboards.SetActive(value: false);
		}
		if (SaveManager.Instance.progression.menuMeta.HasQuickQuests())
		{
			quickQuests.SetActive(value: true);
			if (!SaveManager.Instance.config.preferences.hasShownQuickQuests)
			{
				SaveManager.Instance.config.preferences.hasShownQuickQuests = true;
				list.Add(quickQuests);
			}
		}
		else
		{
			quickQuests.SetActive(value: false);
		}
		if (list.Count > 0 && !isAnimating)
		{
			StartCoroutine(AnimateNewButtons(list));
		}
	}

	private IEnumerator AnimateNewButtons(List<GameObject> objects)
	{
		ButtonManager.enabled = false;
		blockRaycastOverlay.SetActive(value: true);
		isAnimating = true;
		foreach (GameObject @object in objects)
		{
			@object.SetActive(value: true);
			@object.transform.localScale = Vector3.zero;
		}
		UiUtility.RebuildUi(base.transform);
		yield return new WaitForSecondsRealtime(1f);
		foreach (GameObject o in objects)
		{
			o.SetActive(value: true);
			float scaleTime = 0.25f;
			float timer = 0f;
			GameObject gameObject = UnityEngine.Object.Instantiate(newButtonParticles, newButtonParticles.transform.parent);
			gameObject.transform.position = o.transform.position;
			gameObject.SetActive(value: true);
			gameObject.AddComponent<DestroyObject>().time = 0.8f;
			AudioManager.Instance.PlayNewMenuButton();
			while (timer < scaleTime)
			{
				timer += Time.deltaTime;
				float t = Easing.InOutQuad(Mathf.Clamp01(timer / scaleTime));
				o.transform.localScale = Vector3.LerpUnclamped(Vector3.zero, Vector3.one, t);
				yield return null;
			}
			yield return new WaitForSecondsRealtime(0.6f);
		}
		ButtonManager.enabled = true;
		blockRaycastOverlay.SetActive(value: false);
		isAnimating = false;
		ButtonManager.ForceHoverButton(btnPlay);
	}

	public void GoToMenu()
	{
		SetWindow(tabMenu);
		menuCamera.GoToMain();
		RefreshButtons();
	}

	public void GoToCharacterSelection()
	{
		SetWindow(tabCharacters);
		menuCamera.GoToCharacters();
	}

	public void GoToMapSelection()
	{
		SetWindow(tabMaps);
	}

	public void GoToShop()
	{
		SetWindow(tabShop);
	}

	public void GoToCredits()
	{
		SetWindow(credits);
	}

	public void GoToUnlocks()
	{
		SetWindow(tabUnlocks);
	}

	public void GoToQuests()
	{
		SetWindow(quests);
	}

	public void GoToLogs()
	{
		SetWindow(tabLogs);
	}

	public void GoToSettings()
	{
		SetWindow(settings);
	}

	public void GoToLeaderboards()
	{
		SetWindow(leaderboardsFull);
	}

	public void SetWindow(GameObject tabWindow)
	{
		tabWindow.SetActive(value: true);
		currentTab?.SetActive(value: false);
		currentTab = tabWindow;
	}

#if UNITY_WEBGL && !UNITY_EDITOR
	[DllImport("__Internal")]
	private static extern void PortShowExitOverlay();
#endif

	private static void QuitGame()
	{
#if UNITY_WEBGL && !UNITY_EDITOR
		// A browser tab cannot reliably close itself from script, and calling
		// Application.Quit() shuts Unity down mid-frame (spamming errors and
		// leaving a frozen canvas). Show a clean exit overlay instead.
		PortShowExitOverlay();
#else
		Application.Quit();
#endif
	}

	public void ExitGame()
	{
		string localizedString = LocalizationUtility.GetLocalizedString("Main Menu", "MENU_BUTTON_EXIT_GAME");
		string localizedString2 = LocalizationUtility.GetLocalizedString("DynamicWindows", "EXIT_GAME");
		AlwaysUi.Instance.dynamicWindows.NewWindowPrompt(localizedString, localizedString2, delegate
		{
			QuitGame();
		});
	}
}
