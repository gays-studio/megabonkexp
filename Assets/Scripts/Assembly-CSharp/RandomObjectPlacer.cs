using Assets.Scripts.Game.MapGeneration;
using Cpp2IlInjected;
using UnityEngine;

public class RandomObjectPlacer : MonoBehaviour
{
	public Vector3 center;

	public Vector3 size;

	private int numChargeShrines;

	public RandomMapObject[] randomObjects;

	public RandomMapObject chargeShrineSpawns;

	public RandomMapObject greedShrineSpawns;

	private int index;

	public void GenerateInteractables(MapData mapData)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22D9F40) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void Generate(RandomMapObject[] objects, float amountMultiplier)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22D9EB2) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void RandomObjectSpawner(RandomMapObject randomObject, float amountMultiplier = 1f)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22DA508) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnDrawGizmosSelected()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22DB135) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public RandomObjectPlacer()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22DB160) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
