using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Saves___Serialization.Progression.Stats
{
	public class DamageSource
	{
		public string damageSource;

		public float addedAtTime;

		public float damage;

		public DamageSource(string damageSource, float addedAtTime)
		{
		}

		public void AddDamage(float d)
		{
		}

		public int GetLevel()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22357B8) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public Texture GetIcon()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2235A78) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}
	}
}
