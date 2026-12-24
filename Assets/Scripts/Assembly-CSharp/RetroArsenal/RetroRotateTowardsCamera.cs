using Assets.Scripts.Utility;
using UnityEngine;

namespace RetroArsenal
{
	public class RetroRotateTowardsCamera : MonoBehaviour
	{
		private Camera mainCamera;

		private void Start()
		{
			mainCamera = UnityEngine.Camera.main;
			if (mainCamera == null)
			{
				MyLogger.LogError("Main Camera not found in the scene!");
			}
		}

		private void Update()
		{
			if (mainCamera != null)
			{
				Vector3 vector = mainCamera.transform.position - base.transform.position;
				vector.y = 0f;
				if (vector != Vector3.zero)
				{
					float y = Mathf.Atan2(vector.x, vector.z) * Mathf.Rad2Deg;
					base.transform.rotation = Quaternion.Euler(-90f, y, 0f);
				}
			}
		}
	}
}
