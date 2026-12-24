using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

public class ShrineInformationUi : MonoBehaviour
{
	public Transform parent;

	public GameObject prefab;

	private List<ShrineInformationPrefab> entries;

	private int ticksUntilInit;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2364D75) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2365245) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void Start()
	{
		CheckVisible();
	}

	private void OnInteractableSpawned(string debugName)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2365860) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x2365875) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnMapGenerated()
	{
		CheckVisible();
		Refresh();
	}

	private void Init()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23659F8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Rebuild()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23661E3) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnInteractableStatusUpdate(string name)
	{
		Refresh();
	}

	private void Refresh()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23660BE) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void CheckVisible()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2365666) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnSettingUpdate(string name, object oldVal, object newVal)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2366245) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	public ShrineInformationUi()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2366270) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
