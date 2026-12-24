using System;
using TMPro;
using UnityEngine;

public class VersionNumber : MonoBehaviour
{
	public TextMeshProUGUI t_version;

	private void Start()
	{
		SteamManager.A_Initialized = (Action)Delegate.Combine(SteamManager.A_Initialized, new Action(Refresh));
		Refresh();
	}

	private void OnDestroy()
	{
		SteamManager.A_Initialized = (Action)Delegate.Remove(SteamManager.A_Initialized, new Action(Refresh));
	}

	private void Refresh()
	{
		t_version.text = "version " + Application.version;
	}
}
