using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;
using UnityEngine;

public class ShrineLogs : MonoBehaviour
{
	public GameObject prefab;

	private static List<StatModifier> backLog;

	private static List<StatModifier> shownLog;

	private bool isInitialized;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2386EE8) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public static void Reset()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2387486) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public void AddLog(StatModifier statModifier, bool isNew = true)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x238709D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	static ShrineLogs()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2387576) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
