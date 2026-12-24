using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;
using UnityEngine;

namespace Actors.Enemies
{
	public class EnemySpawnParticles : MonoBehaviour
	{
		public RandomSfx audio;

		public ParticleSystem ps;

		public void Set(Enemy enemy)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x220945C) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public void Release()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2209534) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}
	}
}
