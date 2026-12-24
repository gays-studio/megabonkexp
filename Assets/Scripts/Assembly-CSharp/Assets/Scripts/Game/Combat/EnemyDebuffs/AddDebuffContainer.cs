using Assets.Scripts.Actors;
using Cpp2IlInjected;

namespace Assets.Scripts.Game.Combat.EnemyDebuffs
{
	public struct AddDebuffContainer
	{
		public EDebuff eDebuff;

		public DamageContainer dc;

		public float duration;

		public int stacks;

		public AddDebuffContainer(EDebuff eDebuff, DamageContainer dc, float duration, int stacks = 1)
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x22E18E0) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}
	}
}
