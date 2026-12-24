using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Extra
{
	public class BullseyeMarker : MonoBehaviour
	{
		private Enemy markedEnemy;

		private float doneAtTime;

		private void Awake()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22B442B) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnDestroy()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22B463B) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public void Set(Enemy enemy, float duration)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22A9C11) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void Update()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22B47E4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnEnemyReleasedFromPool(Enemy enemy)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22B4BDB) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void OnEnemyDied(Enemy enemy, DamageContainer deathSource)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22B4C4B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void Cleanup()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22B4AE4) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}
	}
}
