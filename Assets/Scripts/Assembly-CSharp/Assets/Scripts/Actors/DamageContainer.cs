using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Actors
{
	public class DamageContainer
	{
		public const string unknownDamageSource = "Unkown";

		public Vector3 direction;

		public float damage;

		public bool crit;

		public bool isExecute;

		public float knockback;

		public Enemy enemy;

		public EDamageEffect damageEffect;

		public EElement element;

		public float procCoefficient;

		public string damageSource;

		public int damageBlockedByArmor;

		public DcFlags flags;

		public bool canProcJoe;

		public DamageContainer(float procCoefficient, string damageSource)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22E3452) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public void Reuse(float procCoefficient, string damageSource)
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x22E2F19) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}

		public void Copy(DamageContainer dcOther)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E9B87) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public Color GetColor()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E9C49) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}
