using Cpp2IlInjected;
using UnityEngine;

public class SpawnInteractables : MonoBehaviour
{
	public GameObject chest;

	public GameObject chestFree;

	private float chestDensity;

	private float shrineDensity;

	private float chanceForFreeChest;

	public const int numChestsPerStage = 46;

	public const int numShrines = 14;

	private int numRails;

	public GameObject[] rails;

	private Vector3 worldArea;

	private Vector3 worldCenter;

	private float areaMagnitude;

	public void SetArea(Vector3 worldArea, Vector3 worldCenter, float mag)
	{
	}

	public void SpawnShit()
	{
		SpawnRails();
		SpawnChests();
		SpawnShrines();
		SpawnOther();
	}

	public void SpawnChests()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22DBDA1) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public void SpawnShrines()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22DC42C) is corrupt (Mismatched instance parameter. Expecting an instance of System.Int32, actually {'this' (function parameter, type SpawnInteractables)}) and cannot be created as IL.");
	}

	private void SpawnOther()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22DCBB3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void SpawnRails()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22DB293) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public SpawnInteractables()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22DD36E) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
