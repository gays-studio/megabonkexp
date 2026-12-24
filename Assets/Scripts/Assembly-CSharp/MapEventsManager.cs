using Assets.Scripts.Game.MapGeneration.MapEvents;
using Cpp2IlInjected;
using UnityEngine;

public class MapEventsManager : MonoBehaviour
{
	private MapEvents mapEvents;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22D7B05) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22D7C37) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22D7C57) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
