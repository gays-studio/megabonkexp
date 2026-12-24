using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Utility;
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
			this.procCoefficient = procCoefficient;
			this.damageSource = damageSource;
			knockback = 0f;
			enemy = null;
			direction = Vector3.zero;
			damage = 0f;
			crit = false;
			damageEffect = EDamageEffect.None;
			element = EElement.Neutral;
			damageBlockedByArmor = 0;
			isExecute = false;
			canProcJoe = false;
		}

		public void Reuse(float procCoefficient, string damageSource)
		{
			this.procCoefficient = procCoefficient;
			this.damageSource = damageSource;
			direction = Vector3.zero;
			crit = false;
			knockback = 0f;
			enemy = null;
			damageEffect = EDamageEffect.None;
			element = EElement.Neutral;
			isExecute = false;
			damageBlockedByArmor = 0;
			flags = DcFlags.None;
			canProcJoe = false;
		}

		public void Copy(DamageContainer dcOther)
		{
			direction = dcOther.direction;
			damage = dcOther.damage;
			crit = dcOther.crit;
			knockback = dcOther.knockback;
			enemy = dcOther.enemy;
			damageEffect = dcOther.damageEffect;
			element = dcOther.element;
			procCoefficient = dcOther.procCoefficient;
			damageSource = dcOther.damageSource;
			damageBlockedByArmor = dcOther.damageBlockedByArmor;
			flags = dcOther.flags;
			isExecute = dcOther.isExecute;
			canProcJoe = dcOther.canProcJoe;
		}

		public Color GetColor()
		{
			if (damageEffect != EDamageEffect.None)
			{
				return MyColorUtility.GetDamageEffectColor(damageEffect);
			}
			if (crit)
			{
				return Color.yellow;
			}
			return Color.white;
		}
	}
}
