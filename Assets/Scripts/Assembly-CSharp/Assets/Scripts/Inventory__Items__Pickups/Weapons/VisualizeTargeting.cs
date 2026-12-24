using Assets.Scripts.Actors.Enemies;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{
	public class VisualizeTargeting : MonoBehaviour
	{
		private Enemy target;

		private void FixedUpdate()
		{
			target = EnemyTargeting.GetEnemy(base.transform.position, 100f, 0, true, null);
		}

		private void Update()
		{
			if (!(target == null) && target.IsDead())
			{
				target = null;
			}
		}
	}
}
