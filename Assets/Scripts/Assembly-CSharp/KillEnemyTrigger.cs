using Cpp2IlInjected;
using UnityEngine;

public class KillEnemyTrigger : MonoBehaviour
{
	public float bossPercentage;

	public float knockback;

	public string customDamageSource;

	public bool canOneshotRedGhost;

	private float chanceToOneshotRedGhosts;

	public bool isBossLamp;

	private void OnTriggerEnter(Collider collider)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22D00CC) is corrupt (Mismatched instance parameter. Expecting an instance of Assets.Scripts.Managers.EnemyManager, actually {'local3' (type System.Int32)}) and cannot be created as IL.");
	}

	private string GetDamageSource()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22D052E) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	public KillEnemyTrigger()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22D0554) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
