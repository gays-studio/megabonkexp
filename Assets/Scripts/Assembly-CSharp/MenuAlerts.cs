using Cpp2IlInjected;
using UnityEngine;

public class MenuAlerts : MonoBehaviour
{
	public GameObject alertUnlocks;

	public GameObject alertQuests;

	public GameObject alertShop;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23B1443) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23B1533) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnEnable()
	{
		Refresh();
	}

	private void Refresh()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23B15E2) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
