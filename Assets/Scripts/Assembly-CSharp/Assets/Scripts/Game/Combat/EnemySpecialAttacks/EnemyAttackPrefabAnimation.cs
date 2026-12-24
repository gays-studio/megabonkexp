using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Game.Combat.EnemySpecialAttacks
{
	public class EnemyAttackPrefabAnimation : MonoBehaviour
	{
		public AnimationCurve animationCurveScale;

		public float animationDuration;

		private Vector3 defaultSize;

		private float animationTime;

		private void Awake()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22C3EC6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void Update()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22C3F7A) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.AnimationCurve, actually {'this' (function parameter, type Assets.Scripts.Game.Combat.EnemySpecialAttacks.EnemyAttackPrefabAnimation)}) and cannot be created as IL.");
		}

		public EnemyAttackPrefabAnimation()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22C3FC0) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
