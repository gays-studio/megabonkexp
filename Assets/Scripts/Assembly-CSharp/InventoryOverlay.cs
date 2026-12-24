using Assets.Scripts.UI.InGame.Levelup;
using UnityEngine;

public class InventoryOverlay : MonoBehaviour
{
	public GameObject[] windows;

	public UpgradeInventoryUI inventoryUi;

	private bool active;

	private void Awake()
	{
		EncounterWindows.A_WindowOpened += OnWindowOpened;
		EncounterWindows.A_WindowClosed += OnWindowClosed;
	}

	private void OnDestroy()
	{
		EncounterWindows.A_WindowOpened -= OnWindowOpened;
		EncounterWindows.A_WindowClosed -= OnWindowClosed;
	}

	private void OnWindowOpened()
	{
		GameObject[] array = windows;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(true);
			active = true;
		}
		inventoryUi.Refresh();
	}

	private void OnWindowClosed()
	{
		GameObject[] array = windows;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(false);
			active = false;
		}
	}

	private void Update()
	{
		if (UiManager.Instance != null && active && !UiManager.Instance.encounterWindows.HasEncounter())
		{
			GameObject[] array = windows;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(false);
				active = false;
			}
		}
	}
}
