using Assets.Scripts.Utility;
using UnityEngine;

public class FloatingObject : MonoBehaviour
{
	private Vector3 defaultPosition;

	public bool useMeTime = true;

	public float heightOffset = 0.2f;

	public float floatSpeed = 1f;

	public float rotationSpeed = 10f;

	private void Awake()
	{
		defaultPosition = base.transform.position;
	}

	private void Update()
	{
		float num = (useMeTime ? MyTime.deltaTime : Time.deltaTime);
		base.transform.Rotate(Vector3.up, rotationSpeed * num);
		base.transform.position = defaultPosition + Vector3.up * Mathf.Sin(num * floatSpeed) * heightOffset;
	}
}
