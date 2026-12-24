using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Game.Combat.EnemySpecialAttacks
{
	public class EnemyAttackPrefabAnimation : MonoBehaviour
	{
		public AnimationCurve animationCurveScale;

		public float animationDuration = 1f;

		private Vector3 defaultSize;

		private float animationTime;

		private void Awake()
		{
			defaultSize = base.transform.localScale;
		}

		private void Update()
		{
			animationTime += MyTime.deltaTime / animationDuration;
			float num = animationCurveScale.Evaluate(Mathf.Clamp01(animationTime));
			base.transform.localScale = defaultSize * num;
		}
	}
}
