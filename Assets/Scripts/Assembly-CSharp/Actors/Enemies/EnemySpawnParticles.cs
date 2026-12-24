using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Objects.Pooling;
using UnityEngine;

namespace Actors.Enemies
{
	public class EnemySpawnParticles : MonoBehaviour
	{
		public RandomSfx audio;

		public ParticleSystem ps;

		public void Set(Enemy enemy)
		{
			base.gameObject.SetActive(value: true);
			base.transform.position = enemy.GetFeetPosition();
			ps.Play();
			audio.Play();
			Invoke("Release", 2f);
		}

		public void Release()
		{
			base.gameObject.SetActive(value: false);
			PoolManager.Instance.enemySpawnFxPool.Release(base.gameObject);
		}
	}
}
