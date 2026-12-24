using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Managers
{
	public class ParticleSpawner : MonoBehaviour
	{
		public static GameObject SpawnParticles(GameObject particles, Vector3 position, Quaternion rotation)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x225844E) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}
	}
}
