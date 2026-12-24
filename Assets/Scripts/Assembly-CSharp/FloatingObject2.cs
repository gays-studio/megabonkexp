using UnityEngine;

public class FloatingObject2 : MonoBehaviour
{
	private Vector3 defaultPosition;

	public float heightOffset = 0.2f;

	public float rotationSpeed = 10f;

	public int moveSpeed = 1;

	private void Start()
	{
		defaultPosition = base.transform.position;
	}

	private void Update()
	{
		base.transform.Rotate(Vector3.up, Time.deltaTime * rotationSpeed, Space.World);
		float f = base.transform.eulerAngles.y * Mathf.Deg2Rad * (float)moveSpeed;
		base.transform.position = defaultPosition + Vector3.up * Mathf.Sin(f) * heightOffset;
	}
}
