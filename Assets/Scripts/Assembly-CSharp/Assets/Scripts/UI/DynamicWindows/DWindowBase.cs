using Assets.Scripts.Managers;
using UnityEngine;

namespace Assets.Scripts.UI.DynamicWindows
{
	public class DWindowBase : MonoBehaviour
	{
		private int rebuildAfterFrames;

		protected void QueueRebuild()
		{
			rebuildAfterFrames = 3;
		}

		private void LateUpdate()
		{
			if (rebuildAfterFrames >= 0)
			{
				rebuildAfterFrames--;
				if (rebuildAfterFrames == 0)
				{
					UiUtility.RebuildUi(base.transform);
					ButtonManager.Refresh();
				}
			}
		}

		public DWindowBase()
		{
			rebuildAfterFrames = -1;
		}
	}
}
