using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI.Menu.Windows
{
	public class TabsExplicitNavigation : MonoBehaviour
	{
		private enum NavDirection
		{
			Up = 0,
			Down = 1,
			Left = 2,
			Right = 3
		}

		public Selectable topButton;

		public Selectable[] bottomButtons;

		public Transform content;

		public bool manualRefresh;

		private void Start()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2211514) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void Refresh()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22115C1) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void SetNavigation(Selectable parent, Selectable toButton, NavDirection direction)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2211D39) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}
