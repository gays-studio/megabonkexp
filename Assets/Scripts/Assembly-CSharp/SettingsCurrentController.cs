using Cpp2IlInjected;
using Rewired;
using TMPro;
using UnityEngine;

public class SettingsCurrentController : MonoBehaviour
{
	public TextMeshProUGUI t_controller;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21A35C3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21A36F3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnControllerChange(Controller c)
	{
		Refresh();
	}

	private void OnEnable()
	{
		Refresh();
	}

	private void Refresh()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A37E5) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
