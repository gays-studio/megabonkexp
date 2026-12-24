using Assets.Scripts.Actors.Player;
using Cpp2IlInjected;
using UnityEngine;

public class TestPlayer : MonoBehaviour
{
	public ECharacter character;

	public MyPlayer player;

	public MapData testMapData;

	public StageData testStageData;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x217AAF2) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x217AB47) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}
}
