using System.Collections.Generic;
using System.Diagnostics;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.MapGeneration.ProceduralTiles
{
	public class MeshColliderCombiner
	{
		public static GameObject CombineMeshes(List<GameObject> pieces)
		{
			List<MeshCollider> list = new List<MeshCollider>();
			foreach (GameObject piece in pieces)
			{
				MeshCollider component = piece.GetComponent<MeshCollider>();
				if (component != null)
				{
					list.Add(component);
				}
			}
			List<CombineInstance> list2 = new List<CombineInstance>();
			for (int i = 0; i < list.Count; i++)
			{
				for (int j = 0; j < list[i].sharedMesh.subMeshCount; j++)
				{
					CombineInstance item = default(CombineInstance);
					item.mesh = list[i].sharedMesh;
					item.subMeshIndex = j;
					item.transform = list[i].transform.localToWorldMatrix;
					list2.Add(item);
				}
			}
			GameObject gameObject = new GameObject();
			gameObject.name = "CombinedCollisionMesh";
			MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
			Mesh mesh = new Mesh();
			mesh.CombineMeshes(list2.ToArray(), true);
			AutoWeld(mesh, 0.25f);
			meshFilter.mesh = mesh;
			gameObject.AddComponent<MeshCollider>().sharedMesh = mesh;
			gameObject.SetActive(true);
			gameObject.layer = LayerMask.NameToLayer("Ground");
			foreach (MeshCollider item2 in list)
			{
				UnityEngine.Object.Destroy(item2);
			}
			return gameObject;
		}

		private static void AutoWeld(Mesh mesh, float threshold)
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			Vector3[] vertices = mesh.vertices;
			Vector3[] array = new Vector3[vertices.Length];
			int[] array2 = new int[vertices.Length];
			int num = 0;
			int num2 = vertices.Length;
			for (int i = 0; i < vertices.Length; i++)
			{
				bool flag = false;
				for (int j = 0; j < num; j++)
				{
					if ((array[j] - vertices[i]).sqrMagnitude < threshold)
					{
						array2[i] = j;
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					array[num] = vertices[i];
					array2[i] = num;
					num++;
				}
			}
			int[] triangles = mesh.triangles;
			int[] array3 = new int[triangles.Length];
			for (int k = 0; k < triangles.Length; k++)
			{
				array3[k] = array2[triangles[k]];
			}
			Vector3[] array4 = new Vector3[num];
			for (int l = 0; l < num; l++)
			{
				array4[l] = array[l];
			}
			mesh.Clear();
			mesh.vertices = array4;
			mesh.triangles = array3;
			mesh.RecalculateNormals();
			mesh.Optimize();
			stopwatch.Stop();
			MyLogger.Log("oldverts: " + num2 + ", new size: " + num);
			MyLogger.Log("Optimizing mesh time: " + stopwatch.ElapsedMilliseconds);
		}

		private static void SimplifyMesh(Mesh mesh)
		{
			Vector3[] vertices = mesh.vertices;
			int[] triangles = mesh.triangles;
			_ = mesh.normals;
			List<Vector3> list = new List<Vector3>();
			List<int> list2 = new List<int>();
			Dictionary<Vector3, List<int>> dictionary = new Dictionary<Vector3, List<int>>();
			for (int i = 0; i < triangles.Length; i += 3)
			{
				Vector3 vector = vertices[triangles[i]];
				Vector3 vector2 = vertices[triangles[i + 1]];
				Vector3 vector3 = vertices[triangles[i + 2]];
				Vector3 normalized = Vector3.Cross(vector2 - vector, vector3 - vector).normalized;
				if (!dictionary.ContainsKey(normalized))
				{
					dictionary[normalized] = new List<int>();
				}
				dictionary[normalized].Add(i);
			}
			foreach (KeyValuePair<Vector3, List<int>> item in dictionary)
			{
				foreach (int item2 in item.Value)
				{
					list.Add(vertices[triangles[item2]]);
					list.Add(vertices[triangles[item2 + 1]]);
					list.Add(vertices[triangles[item2 + 2]]);
					int count = list.Count;
					list2.Add(count - 3);
					list2.Add(count - 2);
					list2.Add(count - 1);
				}
			}
			mesh.Clear();
			mesh.vertices = list.ToArray();
			mesh.triangles = list2.ToArray();
			mesh.RecalculateNormals();
		}
	}
}
