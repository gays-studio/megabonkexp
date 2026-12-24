using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Camera
{
	public class MinimapArrow : MonoBehaviour
	{
		public Transform target;

		public MeshRenderer arrowRenderer;

		private Material material;

		public void Set(Transform target, Color color)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E5FAD) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Renderer, actually {'this' (function parameter, type Assets.Scripts.Camera.MinimapArrow)}) and cannot be created as IL.");
		}

		private void OnDestroy()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E6047) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}
	}
}
