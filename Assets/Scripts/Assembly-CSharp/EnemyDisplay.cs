using Actors.Enemies;
using UnityEngine;

public class EnemyDisplay : MonoBehaviour
{
	public AnimatedMesh animatedMesh;

	public MeshRenderer meshRenderer;

	public Camera camera;

	public LayerMask layerMask;

	private float cameraDistance = 1f;

	private void Awake()
	{
		MyButtonLog.A_EnemySelected += SetEnemy;
	}

	private void OnDestroy()
	{
		MyButtonLog.A_EnemySelected -= SetEnemy;
	}

	public void SetEnemy(EEnemy eEnemy)
	{
		EnemyData enemyData = DataManager.Instance.GetEnemyData(eEnemy);
		if (enemyData == null)
		{
			animatedMesh.gameObject.SetActive(false);
		}
		else
		{
			animatedMesh.gameObject.SetActive(true);
			animatedMesh.SetAnimation(enemyData.animation);
			meshRenderer.material = enemyData.material;
		}
		EncapsulateEnemyRenderer();
		animatedMesh.gameObject.layer = LayerMask.NameToLayer("UiCamera");
	}

	private void EncapsulateEnemyRenderer()
	{
		Bounds bounds = meshRenderer.bounds;
		Vector3 vector = bounds.max - bounds.min;
		float num = Mathf.Max(vector.x, vector.y, vector.z);
		float num2 = 2f * Mathf.Tan(0.5f * Mathf.Deg2Rad * camera.fieldOfView);
		float num3 = cameraDistance * num / num2;
		num3 += 0.5f * num;
		camera.transform.position = bounds.center - num3 * camera.transform.forward;
	}
}
