using Assets.Scripts.Settings___Saves.SaveFiles;
using Cpp2IlInjected;
using UnityEngine;

public class SettingsHeaderMonoObject : MonoBehaviour
{
	private SettingHeader settingHeader;

	public void Set(SettingHeader settingHeader)
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21A39C4) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	private void Start()
	{
		CheckVisibility();
	}

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21A3BD3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21A3D03) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnSettingUpdated(string settingName, object oldValue, object newValue)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21A3DF5) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void CheckVisibility()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A3A3A) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
