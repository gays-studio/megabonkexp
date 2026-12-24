using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Utility;
using Unity.AI.Navigation;
using UnityEngine;

public class RsgController : MonoBehaviour
{
	public enum EDungeonType
	{
		Normal = 0,
		BossDungeon = 1
	}

	public bool combineColliderMesh;

	public NavMeshSurface navmeshSurface;

	public GameObject[] prefabs;

	public GameObject roomStart;

	public GameObject roomEnd;

	public GraveyardBossRoom roomBoss;

	private float generationDelay;

	private static ConsistentRandom random;

	public static int seed = 69420;

	public static Action<float> A_GenerationFinished;

	private static int customSeed = 0;

	private float extraTime = 1.2f;

	private float extraTimeBoss = 1f;

	public static RsgController Instance;

	public int testSeed;

	private EDungeonType dungeonType;

	public static bool isCurrentMapRandomSeed;

	private float totalTraversalTime = 60f;

	private RsgPiece previousPiece;

	private List<RsgPiece> allPieces;

	private List<Bounds> bounds;

	private int mapLength;

	public int minPieces = 3;

	public int maxPieces = 5;

	private Vector3 startPosition = Vector3.one * 2000f;

	public GameObject combinedColliderMesh;

	private bool HasCustomSeed => customSeed != 0;

	public RsgStart rsgStart { get; private set; }

	public InteractableCryptLeave rsgEnd { get; private set; }

	private void Awake()
	{
		if (Instance != null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else
		{
			Instance = this;
		}
	}

	public static void SetCustomSeed(int seed)
	{
		customSeed = seed;
	}

	private bool CanUseCustomSeed()
	{
		return !ChallengesTracker.HasChallengeModifier("crypt");
	}

	public void Generate(int newSeed, EDungeonType dungeonType, out float traversalTime)
	{
		if (HasCustomSeed && CanUseCustomSeed())
		{
			newSeed = customSeed;
			isCurrentMapRandomSeed = false;
		}
		else
		{
			isCurrentMapRandomSeed = true;
		}
		this.dungeonType = dungeonType;
		seed = newSeed;
		random = new ConsistentRandom(newSeed);
		StartCoroutine(GenerateMap());
		traversalTime = totalTraversalTime;
	}

	private int FindMapLength()
	{
		return random.Next(minPieces, maxPieces);
	}

	public void ClearMap()
	{
		if (allPieces != null)
		{
			foreach (RsgPiece allPiece in allPieces)
			{
				UnityEngine.Object.Destroy(allPiece.gameObject);
			}
		}
		allPieces = new List<RsgPiece>();
		if (combinedColliderMesh != null)
		{
			UnityEngine.Object.Destroy(combinedColliderMesh);
		}
	}

	private IEnumerator GenerateMap()
	{
		GameObject[] array = prefabs;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: true);
		}
		roomStart.SetActive(value: true);
		roomEnd.SetActive(value: true);
		MyLogger.Log("crypt seed: " + seed);
		Stopwatch timer = Stopwatch.StartNew();
		mapLength = FindMapLength();
		bounds = new List<Bounds>();
		allPieces = new List<RsgPiece>();
		float lowestCordsHeight = float.MaxValue;
		int maxPieces = mapLength + 2;
		totalTraversalTime = 0f;
		int numPieces = 0;
		int collisions = 0;
		int maxCollisions = 5;
		int lookAhead = 2;
		RsgPiece previous = null;
		RsgPiece pieceBeforeLookahead = null;
		while (numPieces < maxPieces)
		{
			List<RsgPiece> lookaheadPieces = new List<RsgPiece>();
			pieceBeforeLookahead = previous;
			for (int j = 0; j < lookAhead; j++)
			{
				if (generationDelay > 0f)
				{
					yield return new WaitForSeconds(generationDelay);
				}
				RsgPiece rsgPiece;
				if (numPieces == 0)
				{
					rsgPiece = UnityEngine.Object.Instantiate(roomStart).GetComponent<RsgPiece>();
					rsgStart = rsgPiece.GetComponent<RsgStart>();
					j = lookAhead;
				}
				else if (numPieces >= maxPieces - 1)
				{
					rsgPiece = UnityEngine.Object.Instantiate(roomEnd).GetComponent<RsgPiece>();
					rsgEnd = rsgPiece.GetComponentInChildren<InteractableCryptLeave>();
					rsgEnd.SetType(dungeonType);
					rsgEnd.gameObject.SetActive(value: true);
					j = lookAhead;
				}
				else
				{
					rsgPiece = UnityEngine.Object.Instantiate(prefabs[random.Next(0, prefabs.Length)]).GetComponent<RsgPiece>();
				}
				if (rsgPiece.mirror && random.NextDouble() >= 0.5)
				{
					MirrorPiece(rsgPiece);
				}
				if (rsgPiece.reverse && random.NextDouble() >= 0.5)
				{
					ReversePiece(rsgPiece);
				}
				rsgPiece.SetCollider();
				lookaheadPieces.Add(rsgPiece);
				rsgPiece.name = numPieces.ToString();
				GetNextTransform(previous, out var pos, out var rotation);
				rsgPiece.transform.rotation = rotation;
				rsgPiece.transform.position = pos;
				if (previous != null)
				{
					int num = Mathf.RoundToInt(Vector3.SignedAngle(previous.end.forward, rsgPiece.start.forward, Vector3.up));
					rsgPiece.transform.Rotate(Vector3.up, -num);
				}
				Vector3 vector = rsgPiece.transform.position - rsgPiece.start.position;
				rsgPiece.transform.position = pos + vector;
				if (BoundsOverlap(rsgPiece))
				{
					for (int k = lookaheadPieces.Count - 1; k >= 0; k--)
					{
						if (generationDelay > 0f)
						{
							yield return new WaitForSeconds(generationDelay);
						}
						UnityEngine.Object.Destroy(lookaheadPieces[k].gameObject);
					}
					lookaheadPieces = new List<RsgPiece>();
					collisions++;
					if (collisions >= maxCollisions)
					{
						foreach (RsgPiece allPiece in allPieces)
						{
							UnityEngine.Object.Destroy(allPiece.gameObject);
						}
						StartCoroutine(GenerateMap());
						yield break;
					}
					previous = pieceBeforeLookahead;
					break;
				}
				previous = rsgPiece;
			}
			if (lookaheadPieces.Count > 0)
			{
				if (lookaheadPieces[0].GetLowestCordY() < lowestCordsHeight)
				{
					lowestCordsHeight = lookaheadPieces[0].GetLowestCordY();
				}
				allPieces.Add(lookaheadPieces[0]);
				BoundsAdd(lookaheadPieces[0]);
				for (int l = 1; l < lookaheadPieces.Count; l++)
				{
					UnityEngine.Object.Destroy(lookaheadPieces[l].gameObject);
				}
				previous = lookaheadPieces[0];
				numPieces++;
			}
		}
		GameObject[] array2 = prefabs;
		for (int m = 0; m < array2.Length; m++)
		{
			array2[m].gameObject.SetActive(value: false);
		}
		roomStart.SetActive(value: false);
		roomEnd.SetActive(value: false);
		totalTraversalTime = 0f;
		foreach (RsgPiece allPiece2 in allPieces)
		{
			totalTraversalTime += allPiece2.traverseTime;
		}
		totalTraversalTime *= ((dungeonType == EDungeonType.Normal) ? extraTime : extraTimeBoss);
		if (combineColliderMesh)
		{
			CombineMeshes(allPieces);
		}
		timer.Stop();
		MyLogger.Log($"Generated map in {timer.ElapsedMilliseconds}ms");
		if (navmeshSurface != null)
		{
			navmeshSurface.BuildNavMesh();
		}
		A_GenerationFinished?.Invoke(lowestCordsHeight);
	}

	private void MirrorPiece(RsgPiece piece)
	{
		piece.Mirror();
	}

	private void ReversePiece(RsgPiece piece)
	{
		Transform end = piece.end;
		piece.end = piece.start;
		piece.start = end;
		piece.end.Rotate(Vector3.up, 180f);
		piece.start.Rotate(Vector3.up, 180f);
		piece.start.name = "start";
		piece.end.name = "end";
	}

	private bool BoundsOverlap(RsgPiece piece)
	{
		Bounds bounds = piece.GetBounds();
		foreach (Bounds bound in this.bounds)
		{
			if (bounds.Intersects(bound))
			{
				return true;
			}
		}
		return false;
	}

	private void BoundsAdd(RsgPiece piece)
	{
		bounds.Add(piece.GetBounds());
	}

	private void GetNextTransform(RsgPiece piece, out Vector3 pos, out Quaternion rotation)
	{
		pos = startPosition;
		rotation = Quaternion.identity;
		if (piece != null)
		{
			pos = piece.end.position;
			rotation = piece.end.rotation;
		}
	}

	public void CombineMeshes(List<RsgPiece> allPieces)
	{
		List<MeshCollider> list = new List<MeshCollider>();
		foreach (RsgPiece allPiece in allPieces)
		{
			list.Add(allPiece.newCollider);
		}
		List<CombineInstance> list2 = new List<CombineInstance>();
		for (int i = 0; i < list.Count; i++)
		{
			MeshCollider meshCollider = list[i];
			for (int j = 0; j < meshCollider.sharedMesh.subMeshCount; j++)
			{
				CombineInstance item = new CombineInstance
				{
					mesh = meshCollider.sharedMesh,
					subMeshIndex = j,
					transform = meshCollider.transform.localToWorldMatrix
				};
				list2.Add(item);
			}
		}
		combinedColliderMesh = new GameObject();
		combinedColliderMesh.name = "MapMesh";
		MeshFilter meshFilter = combinedColliderMesh.AddComponent<MeshFilter>();
		Mesh mesh = new Mesh();
		mesh.CombineMeshes(list2.ToArray(), mergeSubMeshes: true);
		AutoWeld(mesh, 0.25f);
		meshFilter.mesh = mesh;
		combinedColliderMesh.AddComponent<MeshCollider>().sharedMesh = mesh;
		combinedColliderMesh.SetActive(value: true);
		combinedColliderMesh.layer = LayerMask.NameToLayer("Ground");
		foreach (MeshCollider item2 in list)
		{
			item2.enabled = false;
		}
	}

	public static void AutoWeld(Mesh mesh, float threshold)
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

	private void OnDrawGizmos()
	{
		if (!Application.isPlaying || bounds == null || bounds.Count <= 0)
		{
			return;
		}
		foreach (Bounds bound in bounds)
		{
			Gizmos.DrawWireCube(bound.center, bound.size);
		}
	}
}
