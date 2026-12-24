using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Managers
{
	public class IconManager : MonoBehaviour
	{
		public Texture poisonIcon;

		public Texture burnIcon;

		public Texture thornsIcon;

		public Texture echoIcon;

		public Texture bloodmarkIcon;

		public Texture zapIcon;

		public Texture shadowStepIcon;

		public Texture bullseyeIcon;

		public Texture questionMark;

		public Texture[] rankIcons;

		public Texture rankFrameIcon;

		public static IconManager Instance;

		private void Awake()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2256F37) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public Texture GetDebuffIcon(EDebuff debuff)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2256FA8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}
