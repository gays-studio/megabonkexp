using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Pool;

public class AttackHit : MonoBehaviour
{
	public float timeout;

	public RandomSfx randomSfx;

	public ParticleSystem ps;

	public ObjectPool<GameObject> pool;

	public AudioClip enemyHitSfx;

	public AudioClip wallHitSfx;

	public void Play(bool hitEnemy, bool useSfx)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2319CFD) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void ReleaseToPool()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2319E6C) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnValidate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2319ED9) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}
}
