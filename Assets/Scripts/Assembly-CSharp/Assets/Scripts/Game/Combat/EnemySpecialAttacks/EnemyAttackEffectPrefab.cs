using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Game.Combat.EnemySpecialAttacks
{
	public class EnemyAttackEffectPrefab : MonoBehaviour
	{
		public EEnemyAttack eAttack;

		public float aliveTime;

		private float returnTime;

		private void OnEnable()
		{
		}

		private void Update()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22C3DF1) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public EnemyAttackEffectPrefab()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22C3EB0) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
