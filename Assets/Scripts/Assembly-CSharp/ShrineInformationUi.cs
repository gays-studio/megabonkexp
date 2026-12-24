using System;
using System.Collections.Generic;
using Assets.Scripts.UI;
using UnityEngine;

public class ShrineInformationUi : MonoBehaviour
{
	public Transform parent;

	public GameObject prefab;

	private List<ShrineInformationPrefab> entries;

	private int ticksUntilInit = 5;

	private void Awake()
	{
		CurrentSettings.A_SettingUpdated = (Action<string, object, object>)Delegate.Combine(CurrentSettings.A_SettingUpdated, new Action<string, object, object>(OnSettingUpdate));
		MapGenerationController.A_GenerationComplete = (Action)Delegate.Combine(MapGenerationController.A_GenerationComplete, new Action(OnMapGenerated));
		InteractablesStatus.A_InteractableUsed = (Action<string>)Delegate.Combine(InteractablesStatus.A_InteractableUsed, new Action<string>(OnInteractableStatusUpdate));
		InteractablesStatus.A_InteractableSpawned = (Action<string>)Delegate.Combine(InteractablesStatus.A_InteractableSpawned, new Action<string>(OnInteractableSpawned));
		GameManager.A_DungeonStarted = (Action)Delegate.Combine(GameManager.A_DungeonStarted, new Action(Refresh));
		GameManager.A_DungeonEnded = (Action)Delegate.Combine(GameManager.A_DungeonEnded, new Action(Refresh));
	}

	private void OnDestroy()
	{
		CurrentSettings.A_SettingUpdated = (Action<string, object, object>)Delegate.Remove(CurrentSettings.A_SettingUpdated, new Action<string, object, object>(OnSettingUpdate));
		MapGenerationController.A_GenerationComplete = (Action)Delegate.Remove(MapGenerationController.A_GenerationComplete, new Action(OnMapGenerated));
		InteractablesStatus.A_InteractableUsed = (Action<string>)Delegate.Remove(InteractablesStatus.A_InteractableUsed, new Action<string>(OnInteractableStatusUpdate));
		InteractablesStatus.A_InteractableSpawned = (Action<string>)Delegate.Remove(InteractablesStatus.A_InteractableSpawned, new Action<string>(OnInteractableSpawned));
		GameManager.A_DungeonStarted = (Action)Delegate.Remove(GameManager.A_DungeonStarted, new Action(Refresh));
		GameManager.A_DungeonEnded = (Action)Delegate.Remove(GameManager.A_DungeonEnded, new Action(Refresh));
	}

	private void Start()
	{
		CheckVisible();
	}

	private void OnInteractableSpawned(string debugName)
	{
		ticksUntilInit = 5;
	}

	private void FixedUpdate()
	{
		if (ticksUntilInit > 0)
		{
			ticksUntilInit--;
		}
		if (ticksUntilInit == 0)
		{
			ticksUntilInit = -1;
			Init();
		}
	}

	private void OnMapGenerated()
	{
		CheckVisible();
		Refresh();
	}

	private void Init()
	{
		if (entries != null)
		{
			foreach (ShrineInformationPrefab entry in entries)
			{
				UnityEngine.Object.Destroy(entry.gameObject);
			}
		}
		prefab.SetActive(value: true);
		entries = new List<ShrineInformationPrefab>();
		List<KeyValuePair<string, InteractablesStatus.InteractableStatusContainer>> list = new List<KeyValuePair<string, InteractablesStatus.InteractableStatusContainer>>(InteractablesStatus.interactablesByName);
		list.Sort((KeyValuePair<string, InteractablesStatus.InteractableStatusContainer> a, KeyValuePair<string, InteractablesStatus.InteractableStatusContainer> b) => string.Compare(a.Key, b.Key, StringComparison.Ordinal));
		foreach (KeyValuePair<string, InteractablesStatus.InteractableStatusContainer> item in list)
		{
			ShrineInformationPrefab component = UnityEngine.Object.Instantiate(prefab, prefab.transform.parent).GetComponent<ShrineInformationPrefab>();
			component.Set(item.Value, item.Key);
			entries.Add(component);
		}
		prefab.SetActive(value: false);
		Refresh();
		Invoke("Rebuild", 0.1f);
	}

	private void Rebuild()
	{
		UiUtility.RebuildUi(base.transform);
	}

	private void OnInteractableStatusUpdate(string name)
	{
		Refresh();
	}

	private void Refresh()
	{
		if (!parent.gameObject.activeSelf || entries == null)
		{
			return;
		}
		foreach (ShrineInformationPrefab entry in entries)
		{
			entry.Refresh();
		}
		UiUtility.RebuildUi(base.transform);
	}

	private void CheckVisible()
	{
		if (!(SaveManager.Instance == null))
		{
			parent.gameObject.SetActive(SaveManager.Instance.config.cfGameSettings.debug_shrines == 1);
			if (parent.gameObject.activeSelf)
			{
				Refresh();
			}
		}
	}

	private void OnSettingUpdate(string name, object oldVal, object newVal)
	{
		if (!(name != "debug_shrines"))
		{
			CheckVisible();
		}
	}
}
