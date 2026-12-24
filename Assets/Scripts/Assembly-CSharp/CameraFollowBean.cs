using UnityEngine;

public class CameraFollowBean : MonoBehaviour
{
	public Transform target;

	public Rigidbody[] rbs;

	public float speed = 2f;

	public float rotationSpeed = 2f;

	public Camera camera;

	private bool falling;

	private float upOffset = 2f;

	private float rightOffset = 14f;

	public Animator animator;

	public float force = 200f;

	public float rotationForce = 200f;

	public GameObject animation;

	public GameObject ragdoll;

	private void Update()
	{
		if (falling)
		{
			upOffset = Mathf.Lerp(upOffset, 10f, Time.deltaTime * 0.35f);
			rightOffset = Mathf.Lerp(rightOffset, 0f, Time.deltaTime * 0.2f);
			camera.fieldOfView = Mathf.Lerp(camera.fieldOfView, 90f, Time.deltaTime * 0.5f);
		}
		Vector3 vector = Vector3.right * rightOffset + Vector3.up * upOffset;
		base.transform.position = Vector3.Lerp(base.transform.position, target.position + vector, Time.time * speed);
		base.transform.rotation = Quaternion.Lerp(base.transform.rotation, Quaternion.LookRotation(target.position - base.transform.position), Time.deltaTime * rotationSpeed);
	}
}
