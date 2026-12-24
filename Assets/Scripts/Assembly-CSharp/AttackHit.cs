using System;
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
		base.gameObject.SetActive(value: true);
		if (timeout <= 0f)
		{
			throw new Exception("Need a timeout on projectile hit effect");
		}
		if (useSfx && randomSfx.s.enabled)
		{
			if (hitEnemy)
			{
				randomSfx.sounds[0] = enemyHitSfx;
			}
			else
			{
				randomSfx.sounds[0] = wallHitSfx;
			}
			randomSfx.Play();
		}
		ps.Play();
		Invoke("ReleaseToPool", timeout);
	}

	private void ReleaseToPool()
	{
		pool.Release(base.gameObject);
	}

	private void OnValidate()
	{
		randomSfx = GetComponent<RandomSfx>();
		ps = GetComponent<ParticleSystem>();
	}
}
