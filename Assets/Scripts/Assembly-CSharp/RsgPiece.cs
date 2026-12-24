using UnityEngine;

public class RsgPiece : MonoBehaviour
{
	public bool mirror;

	public bool reverse;

	public Transform start;

	public Transform end;

	public Transform lowestPoint;

	public GameObject children;

	public MeshFilter meshFilter;

	public MeshCollider newCollider;

	[Range(0f, 1f)]
	public float complexity;

	public int traverseTime;

	private BoxCollider boundsCollider;

	private Bounds bounds;

	private bool mirrored;

	private void OnValidate()
	{
		Transform[] componentsInChildren = GetComponentsInChildren<Transform>();
		foreach (Transform transform in componentsInChildren)
		{
			if (transform.gameObject.name == "Start")
			{
				start = transform;
			}
			else if (transform.gameObject.name == "End")
			{
				end = transform;
			}
		}
	}

	public Bounds GetBounds()
	{
		if (boundsCollider == null)
		{
			boundsCollider = base.gameObject.AddComponent<BoxCollider>();
			if (mirrored)
			{
				Vector3 center = boundsCollider.center;
				boundsCollider.center = new Vector3(0f - center.x, center.y, center.z);
			}
			bounds = boundsCollider.bounds;
			bounds.Expand(-0.05f);
			boundsCollider.enabled = false;
		}
		return bounds;
	}

	public float GetLowestCordY()
	{
		if (lowestPoint == null)
		{
			if (!(end.position.y <= start.position.y))
			{
				return start.position.y;
			}
			return end.position.y;
		}
		return lowestPoint.position.y;
	}

	public void Mirror()
	{
		mirrored = true;
		children.transform.localScale = new Vector3(-1f, 1f, 1f);
	}

	public void SetCollider()
	{
		newCollider.sharedMesh = (mirrored ? MirrorMesh(meshFilter.sharedMesh) : meshFilter.sharedMesh);
	}

	private Mesh MirrorMesh(Mesh mesh)
	{
		Mesh mesh2 = new Mesh();
		Vector3[] vertices = mesh.vertices;
		for (int i = 0; i < vertices.Length; i++)
		{
			vertices[i].x = 0f - vertices[i].x;
		}
		mesh2.vertices = vertices;
		int[] triangles = mesh.triangles;
		for (int j = 0; j < triangles.Length; j += 3)
		{
			int num = triangles[j];
			triangles[j] = triangles[j + 2];
			triangles[j + 2] = num;
		}
		mesh2.triangles = triangles;
		mesh2.RecalculateNormals();
		mesh2.RecalculateBounds();
		return mesh2;
	}

	public RsgPiece()
	{
		mirror = true;
		complexity = 0.5f;
		traverseTime = 15;
	}
}
