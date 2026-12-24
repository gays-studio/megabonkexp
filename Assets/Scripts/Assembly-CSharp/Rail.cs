using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.Splines;

public class Rail : MonoBehaviour
{
	private bool isRailingPlayer;

	private float stopRailTime;

	public SplineContainer splineContainer;

	private float restoreCollisionAtTime;

	private bool isIgnoringCollision;

	public Collider renderCollider;

	private Collider playerCollider;

	public bool IsOnCooldown()
	{
		return restoreCollisionAtTime > MyTime.time;
	}

	public void Cooldown(Collider playerCollider)
	{
		isIgnoringCollision = true;
		this.playerCollider = playerCollider;
		Physics.IgnoreCollision(renderCollider, playerCollider, ignore: true);
		restoreCollisionAtTime = MyTime.time + 0.5f;
	}

	private void FixedUpdate()
	{
		if (isIgnoringCollision && !(MyTime.time <= restoreCollisionAtTime))
		{
			Physics.IgnoreCollision(renderCollider, playerCollider, ignore: false);
			isIgnoringCollision = false;
		}
	}

	public bool IsValidPosition()
	{
		Transform transform = splineContainer.transform;
		Spline spline = splineContainer.Spline;
		for (int i = 0; i < 20; i++)
		{
			Vector3 position = SplineUtility.EvaluatePosition(spline, (float)i / 20f);
			Vector3 position2 = SplineUtility.EvaluatePosition(spline, (float)(i + 1) / 20f);
			Vector3 vector = transform.TransformPoint(position) + Vector3.up * 0.5f;
			Vector3 vector2 = transform.TransformPoint(position2) + Vector3.up * 0.5f;
			float maxDistance = Vector3.Distance(vector, vector2);
			Vector3 normalized = (vector2 - vector).normalized;
			RaycastHit[] array = Physics.RaycastAll(vector, normalized, maxDistance, GameManager.Instance.whatIsBlockingRails);
			for (int j = 0; j < array.Length; j++)
			{
				RaycastHit raycastHit = array[j];
				if (raycastHit.collider != renderCollider)
				{
					MyLogger.Log("Obstacle detected " + raycastHit.collider.gameObject.name + " on layer " + LayerMask.LayerToName(raycastHit.collider.gameObject.layer));
					return false;
				}
			}
		}
		return true;
	}

	private void OnValidate()
	{
		splineContainer = base.transform.parent.GetComponentInChildren<SplineContainer>();
	}
}
