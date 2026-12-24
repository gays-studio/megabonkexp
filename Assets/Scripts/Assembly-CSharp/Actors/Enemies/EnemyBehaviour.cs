using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;

namespace Actors.Enemies
{
	public static class EnemyBehaviour
	{
		public static void DeathBehaviour(Enemy enemy)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2206042) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static void FixedUpdate(Enemy enemy)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2206106) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}
