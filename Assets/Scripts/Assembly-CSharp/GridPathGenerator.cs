using System.Collections.Generic;
using Assets.Scripts.Utility;
using UnityEngine;

public static class GridPathGenerator
{
	public static List<Vector2Int> GenerateRandomPath(int size, int pathLength)
	{
		if (size < 2)
		{
			MyLogger.LogError("Grid size must be at least 2.");
			return null;
		}
		if (pathLength > size * size)
		{
			MyLogger.LogError("Path length exceeds the number of available tiles in the grid.");
			return null;
		}
		List<Vector2Int> list = ExtractRandomPathFromTree(GenerateRandomSpanningTree(size), pathLength);
		if (list == null)
		{
			MyLogger.LogError("Failed to extract a path of the desired length from the spanning tree.");
			return null;
		}
		return list;
	}

	private static Dictionary<Vector2Int, Vector2Int?> GenerateRandomSpanningTree(int size)
	{
		HashSet<Vector2Int> hashSet = new HashSet<Vector2Int>();
		Dictionary<Vector2Int, Vector2Int?> dictionary = new Dictionary<Vector2Int, Vector2Int?>();
		List<Vector2Int> list = new List<Vector2Int>();
		for (int i = 0; i < size; i++)
		{
			for (int j = 0; j < size; j++)
			{
				list.Add(new Vector2Int(j, i));
			}
		}
		Vector2Int vector2Int = list[UnityEngine.Random.Range(0, list.Count)];
		hashSet.Add(vector2Int);
		dictionary[vector2Int] = null;
		while (hashSet.Count < list.Count)
		{
			Vector2Int item = list[UnityEngine.Random.Range(0, list.Count)];
			int num = 0;
			while (hashSet.Contains(item))
			{
				item = list[UnityEngine.Random.Range(0, list.Count)];
				num++;
				if (num >= 1000)
				{
					MyLogger.LogError("Failed to find a starting node not in the tree.");
					return dictionary;
				}
			}
			List<Vector2Int> list2 = new List<Vector2Int> { item };
			HashSet<Vector2Int> hashSet2 = new HashSet<Vector2Int> { item };
			while (!hashSet.Contains(list2[list2.Count - 1]))
			{
				List<Vector2Int> neighbors = GetNeighbors(list2[list2.Count - 1], size);
				if (neighbors.Count == 0)
				{
					break;
				}
				Vector2Int vector2Int2 = neighbors[UnityEngine.Random.Range(0, neighbors.Count)];
				if (hashSet2.Contains(vector2Int2))
				{
					int num2 = list2.IndexOf(vector2Int2);
					list2.RemoveRange(num2 + 1, list2.Count - num2 - 1);
				}
				else
				{
					list2.Add(vector2Int2);
					hashSet2.Add(vector2Int2);
				}
			}
			for (int k = 0; k < list2.Count - 1; k++)
			{
				hashSet.Add(list2[k]);
				dictionary[list2[k]] = list2[k + 1];
			}
			if (list2.Count > 0)
			{
				hashSet.Add(list2[list2.Count - 1]);
			}
		}
		return dictionary;
	}

	private static List<Vector2Int> ExtractRandomPathFromTree(Dictionary<Vector2Int, Vector2Int?> tree, int pathLength)
	{
		List<Vector2Int> list = new List<Vector2Int>(tree.Keys);
		for (int i = 0; i < 100; i++)
		{
			Vector2Int item = list[UnityEngine.Random.Range(0, list.Count)];
			List<Vector2Int> list2 = new List<Vector2Int> { item };
			HashSet<Vector2Int> visited = new HashSet<Vector2Int> { item };
			while (list2.Count < pathLength)
			{
				List<Vector2Int> treeNeighbors = GetTreeNeighbors(list2[list2.Count - 1], tree);
				treeNeighbors.RemoveAll((Vector2Int n) => visited.Contains(n));
				if (treeNeighbors.Count == 0)
				{
					break;
				}
				Vector2Int item2 = treeNeighbors[UnityEngine.Random.Range(0, treeNeighbors.Count)];
				list2.Add(item2);
				visited.Add(item2);
			}
			if (list2.Count == pathLength)
			{
				return list2;
			}
		}
		return null;
	}

	private static List<Vector2Int> GetNeighbors(Vector2Int pos, int size)
	{
		List<Vector2Int> list = new List<Vector2Int>();
		Vector2Int[] array = new Vector2Int[4]
		{
			Vector2Int.up,
			Vector2Int.right,
			Vector2Int.down,
			Vector2Int.left
		};
		for (int i = 0; i < array.Length; i++)
		{
			Vector2Int item = pos + array[i];
			if (item.x >= 0 && item.x < size && item.y >= 0 && item.y < size)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private static List<Vector2Int> GetTreeNeighbors(Vector2Int node, Dictionary<Vector2Int, Vector2Int?> tree)
	{
		List<Vector2Int> list = new List<Vector2Int>();
		Vector2Int[] array = new Vector2Int[4]
		{
			Vector2Int.up,
			Vector2Int.right,
			Vector2Int.down,
			Vector2Int.left
		};
		for (int i = 0; i < array.Length; i++)
		{
			Vector2Int vector2Int = node + array[i];
			if (tree.ContainsKey(vector2Int) && (tree[vector2Int] == node || tree[node] == vector2Int))
			{
				list.Add(vector2Int);
			}
		}
		return list;
	}
}
