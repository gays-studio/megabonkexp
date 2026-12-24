using Cpp2IlInjected;
using UnityEngine;

public class CombatExplosion : MonoBehaviour
{
	public float radius;

	[Header("Player")]
	public float playerDamage;

	public float playerKnockback;

	[Header("Enemy")]
	public float enemyKnockback;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x218EE30) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDrawGizmosSelected()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x218F915) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}
}
