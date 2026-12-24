using Assets.Scripts.MapGeneration;
using Assets.Scripts.Utility;
using UnityEngine;

public class QuestMonke : MonoBehaviour
{
	public Animator animator;

	public Rigidbody rb;

	private Vector3 runDir;

	private float speed = 12f;

	public GameObject dissapearFx;

	private float aliveTime = 120f;

	private float deadTime;

	private bool isWalking;

	private Vector3 savedVelocity;

	private float stopMusicAtTime;

	private bool isClimbingWall;

	private float climbSpeed = 8f;

	private void Start()
	{
		runDir = base.transform.forward;
		deadTime = MyTime.time + aliveTime;
		stopMusicAtTime = MyTime.time + 10f;
		MusicController.Instance.RefreshFilter();
	}

	private void OnDestroy()
	{
		MusicController.Instance.RefreshFilter();
	}

	private void Update()
	{
		if (animator.GetCurrentAnimatorStateInfo(0).IsName("Walking"))
		{
			if (!isWalking)
			{
				isWalking = true;
				rb.isKinematic = true;
			}
		}
		else
		{
			isWalking = false;
		}
	}

	private void FixedUpdate()
	{
		if (!isWalking)
		{
			return;
		}
		if (MyTime.paused)
		{
			if (!rb.isKinematic)
			{
				rb.isKinematic = true;
				savedVelocity = rb.velocity;
			}
			return;
		}
		if (rb.isKinematic)
		{
			rb.isKinematic = false;
			rb.velocity = savedVelocity;
		}
		TryClimb();
		rb.velocity = new Vector3(runDir.x * speed, rb.velocity.y, runDir.z * speed);
		if (isClimbingWall)
		{
			Vector3 normalized = (Vector3.up - runDir.normalized).normalized;
			Quaternion b = Quaternion.FromToRotation(base.transform.up, normalized) * base.transform.rotation;
			rb.MoveRotation(Quaternion.Slerp(rb.rotation, b, Time.fixedDeltaTime * 10f));
		}
		else if (Physics.Raycast(base.transform.position, Vector3.down, out RaycastHit hitInfo, 2f))
		{
			Vector3 normalized2 = Vector3.ProjectOnPlane(runDir, hitInfo.normal).normalized;
			if (normalized2.sqrMagnitude > 0.001f)
			{
				Quaternion b2 = Quaternion.LookRotation(normalized2, hitInfo.normal);
				rb.MoveRotation(Quaternion.Slerp(rb.rotation, b2, Time.fixedDeltaTime * 10f));
			}
		}
		CheckDead();
		isClimbingWall = false;
	}

	private void TryClimb()
	{
		if (Physics.SphereCast(new Ray(base.transform.position + Vector3.up * 0.5f, runDir.normalized), 0.3f, 2.5f, GameManager.Instance.whatIsGroundAndObjects))
		{
			Vector3 velocity = rb.velocity;
			velocity.y = climbSpeed;
			rb.velocity = velocity;
			isClimbingWall = true;
		}
	}

	private void CheckDead()
	{
		if (base.transform.position.y < MapInfo.DespawnEnemyHeight())
		{
			Die();
		}
		if (MyTime.time > deadTime)
		{
			Die();
		}
	}

	private void Die()
	{
		dissapearFx.SetActive(value: true);
		dissapearFx.transform.SetParent(null);
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
