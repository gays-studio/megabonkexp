using Cpp2IlInjected;
using UnityEngine;

public class CameraFollowBean : MonoBehaviour
{
	public Transform target;

	public Rigidbody[] rbs;

	public float speed;

	public float rotationSpeed;

	public Camera camera;

	private bool falling;

	private float upOffset;

	private float rightOffset;

	public Animator animator;

	public float force;

	public float rotationForce;

	public GameObject animation;

	public GameObject ragdoll;

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21C1EB1) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
