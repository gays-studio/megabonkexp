using Cpp2IlInjected;
using UnityEngine;

namespace RetroArsenal
{
	public class RetroOrbit : MonoBehaviour
	{
		public Transform target;

		public Vector3 cameraOffset;

		public float defaultDistance;

		private float _currentDistance;

		public float xSpeed;

		public float ySpeed;

		public float yMinLimit;

		public float yMaxLimit;

		public float distanceMin;

		public float distanceMax;

		public float zoomLerpSpeed;

		public float smoothingFactor;

		public float collisionOffset;

		private float rotationYAxis;

		private float rotationXAxis;

		private float velocityX;

		private float velocityY;

		private Vector3 originalTargetPosition;

		private void Start()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F6F25) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void LateUpdate()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F708D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}
	}
}
