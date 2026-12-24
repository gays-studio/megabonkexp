using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

public class MapEntry : MonoBehaviour
{
	public RawImage mapIcon;

	public GameObject locked;

	public GameObject notificationIcon;

	public SelectionGroupToggleSingleButton buttonScript;

	public TextMeshProUGUI t_description;

	public TextMeshProUGUI t_name;

	public MapData mapData
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x23AE894) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x23AE8A4) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}
	}

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23AE929) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23AEA99) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnLocaleChanged(Locale obj)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23AEB94) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void OnMapSelected(SelectionGroupToggleSingleButton arg1, MapData arg2)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23AEFA9) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void Set(MapData mapData)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23AEC10) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
