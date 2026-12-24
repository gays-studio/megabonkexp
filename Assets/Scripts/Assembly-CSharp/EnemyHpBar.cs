using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;
using UnityEngine;

public class EnemyHpBar : MonoBehaviour
{
	public Transform hpBar;

	private Enemy enemy;

	public void Set(Enemy enemy)
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x237C7A4) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x237C7FB) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}
}
