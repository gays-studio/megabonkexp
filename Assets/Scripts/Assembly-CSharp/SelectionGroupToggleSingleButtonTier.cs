using Assets.Scripts.Game.Other;
using UnityEngine;

public class SelectionGroupToggleSingleButtonTier : SelectionGroupToggleSingleButton
{
	public GameObject completedIcon;

	public GameObject alert;

	private RunConfig runConfig;

	private void Start()
	{
	}

	public void SetCompleted(bool completed, RunConfig runConfig)
	{
		this.runConfig = runConfig;
		completedIcon.SetActive(completed);
		if (SaveManager.Instance.progression.menuMeta.mapsProgress.ContainsKey(runConfig.mapData.eMap) && SaveManager.Instance.progression.menuMeta.mapsProgress[runConfig.mapData.eMap].tierNotifications.Contains(transform.GetSiblingIndex()))
		{
			alert.SetActive(true);
		}
		else
		{
			alert.SetActive(false);
		}
	}

	protected override void OnClick()
	{
		if (alert.activeSelf)
		{
			SaveManager.Instance.progression.menuMeta.mapsProgress[runConfig.mapData.eMap].tierNotifications.Remove(transform.GetSiblingIndex());
			alert.SetActive(false);
		}
	}

	public SelectionGroupToggleSingleButtonTier()
	{
	}
}
