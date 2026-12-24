using Assets.Scripts.Managers;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using UnityEngine;

public class PauseUi : MonoBehaviour
{
	public GameObject main;

	public GameObject options;

	public GameObject map;

	private GameObject current;

	public Window mainWindow;

	public Window mapWindow;

	public UpgradeInventoryUI inventory;

	private bool wasGamePaused;

	private void Awake()
	{
		GoToWindow(main);
	}

	private void Update()
	{
		if (base.gameObject.activeInHierarchy && (main.activeSelf || map.activeSelf) && !AlwaysUi.Instance.dynamicWindows.HasWindows() && !PlayerInput.IsConsoleOpen())
		{
			if (MyInputManager.GetButtonDown(MyInputManager.MapOverlay))
			{
				GoToWindow(map);
			}
			if (MyInputManager.GetButtonUp(MyInputManager.MapOverlay))
			{
				GoToWindow(main);
			}
		}
	}

	public void Pause()
	{
		if (CanPause() && !base.gameObject.activeInHierarchy)
		{
			base.gameObject.SetActive(value: true);
			inventory.Refresh();
			UiUtility.RebuildUi(inventory.transform.parent);
		}
	}

	public void Resume()
	{
		base.gameObject.SetActive(value: false);
	}

	public bool CanPause()
	{
		if (GameManager.Instance == null)
		{
			return false;
		}
		if (GameManager.Instance.cutscene)
		{
			return false;
		}
		if (base.gameObject.activeInHierarchy)
		{
			return false;
		}
		if (!GameManager.Instance.IsPlaying())
		{
			return false;
		}
		return !UiManager.Instance.encounterWindows.HasEncounter();
	}

	public void Exit()
	{
		string localizedString = LocalizationUtility.GetLocalizedString("Main Menu", "MENU_BUTTON_EXIT_GAME");
		string localizedString2 = LocalizationUtility.GetLocalizedString("DynamicWindows", "EXIT_RUN");
		AlwaysUi.Instance.dynamicWindows.NewWindowPrompt(localizedString, localizedString2, delegate
		{
			TransitionUI.Instance.LoadMenu();
		});
	}

	public void GoToMain()
	{
		GoToWindow(main);
	}

	public void GoToOptions()
	{
		GoToWindow(options);
	}

	public void GoToMap()
	{
		GoToWindow(map);
	}

	private void GoToWindow(GameObject window)
	{
		if (current != null)
		{
			current.SetActive(value: false);
		}
		current = window;
		current.SetActive(value: true);
	}

	public void Restart()
	{
		string localizedString = LocalizationUtility.GetLocalizedString("Game_PauseUi", "RESTART");
		string localizedString2 = LocalizationUtility.GetLocalizedString("DynamicWindows", "RESTART");
		AlwaysUi.Instance.dynamicWindows.NewWindowPrompt(localizedString, localizedString2, delegate
		{
			MapController.RestartRun();
		});
	}

	public void Toggle()
	{
		if (main.gameObject.activeInHierarchy)
		{
			base.gameObject.SetActive(value: false);
		}
		else
		{
			Pause();
		}
	}

	private void OnDisable()
	{
		if (!wasGamePaused)
		{
			MyTime.Unpause();
		}
	}

	private void OnEnable()
	{
		wasGamePaused = MyTime.paused;
		MyTime.Pause();
	}

	public bool IsPaused()
	{
		return base.gameObject.activeInHierarchy;
	}
}
