using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.UI.DynamicWindows
{
	public class DWindowBase : MonoBehaviour
	{
		private int rebuildAfterFrames;

		protected void QueueRebuild()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22190C0) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		private void LateUpdate()
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2219177) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}

		public DWindowBase()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2219140) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
