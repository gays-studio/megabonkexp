using UnityEngine;

namespace RetroArsenal
{
	public class RetroOrbit : MonoBehaviour
	{
		public Transform target;

		public Vector3 cameraOffset = new Vector3(-2f, 0.5f, 0f);

		public float defaultDistance = 5f;

		private float _currentDistance = 5f;

		public float xSpeed = 1f;

		public float ySpeed = 1f;

		public float yMinLimit = -20f;

		public float yMaxLimit = 80f;

		public float distanceMin = 0.5f;

		public float distanceMax = 15f;

		public float zoomLerpSpeed = 2f;

		public float smoothingFactor = 2f;

		public float collisionOffset = 0.2f;

		private float rotationYAxis;

		private float rotationXAxis;

		private float velocityX;

		private float velocityY;

		private Vector3 originalTargetPosition;

		private void Start()
		{
			Vector3 eulerAngles = base.transform.eulerAngles;
			rotationYAxis = eulerAngles.y;
			rotationXAxis = eulerAngles.x;
			if ((bool)GetComponent<Rigidbody>())
			{
				GetComponent<Rigidbody>().freezeRotation = true;
			}
			_currentDistance = defaultDistance;
			originalTargetPosition = target.position;
		}

		private void LateUpdate()
		{
			if ((bool)target)
			{
				if (Input.GetMouseButton(1))
				{
					velocityX += xSpeed * Input.GetAxis("Mouse X") * _currentDistance * 0.02f;
					velocityY += ySpeed * Input.GetAxis("Mouse Y") * 0.02f;
				}
				rotationYAxis += velocityX;
				rotationXAxis -= velocityY;
				rotationXAxis = Mathf.Clamp(rotationXAxis, yMinLimit, yMaxLimit);
				Quaternion quaternion = Quaternion.Euler(rotationXAxis, rotationYAxis, 0f);
				defaultDistance = Mathf.Clamp(defaultDistance - Input.GetAxis("Mouse ScrollWheel") * 10f, distanceMin, distanceMax);
				float b = defaultDistance;
				if (Physics.Raycast(target.position, base.transform.position - target.position, out var hitInfo, defaultDistance) && !hitInfo.collider.gameObject.name.Contains("Missile") && !hitInfo.collider.gameObject.name.Contains("Obstacle"))
				{
					b = hitInfo.distance - collisionOffset;
				}
				_currentDistance = Mathf.Lerp(_currentDistance, b, Time.deltaTime * zoomLerpSpeed);
				Vector3 vector = new Vector3(0f, 0f, 0f - _currentDistance);
				Vector3 position = quaternion * vector + target.position + quaternion * cameraOffset;
				base.transform.rotation = quaternion;
				base.transform.position = position;
				velocityX = Mathf.Lerp(velocityX, 0f, Time.deltaTime * smoothingFactor);
				velocityY = Mathf.Lerp(velocityY, 0f, Time.deltaTime * smoothingFactor);
			}
		}
	}
}
