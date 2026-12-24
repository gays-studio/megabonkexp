using UnityEngine;

public class SpinAroundCharacter : MonoBehaviour
{
	public Transform camera;

	public Transform target;

	public float distanceFromTarget = 10f;

	public float cameraHeight = 5f;

	public Vector3 targetOffset;

	public float rotationSpeed = 0.5f;

	private float currentAngle;

	private void Update()
	{
		if (!(target == null))
		{
			base.transform.position = target.position;
			float b = Mathf.PingPong(Time.time * rotationSpeed, 120f) - 60f;
			currentAngle = Mathf.Lerp(currentAngle, b, Time.deltaTime * 0.5f);
			base.transform.rotation = Quaternion.Euler(0f, currentAngle, 0f);
			camera.localPosition = new Vector3(0f, cameraHeight, 0f - distanceFromTarget);
			camera.LookAt(target.position + targetOffset);
		}
	}
}
