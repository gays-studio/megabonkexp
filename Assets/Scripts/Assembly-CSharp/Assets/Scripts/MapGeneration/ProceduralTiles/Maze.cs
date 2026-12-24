using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.MapGeneration.ProceduralTiles
{
	public static class Maze
	{
		public static class Directions
		{
			public const int TOP = 1;

			public const int RIGHT = 2;

			public const int BOTTOM = 4;

			public const int LEFT = 8;
		}

		public static readonly Dictionary<int, int> Opposite;

		public static readonly (Vector2Int direction, int dirValue)[] DirectionsWithVectors;

		public static NodeTree Generate(int width, int height, int seed)
		{
			byte[] array = new byte[width * height];
			System.Random random = new System.Random(seed);
			Stack<Vector2Int> stack = new Stack<Vector2Int>();
			Stack<NodeTree> stack2 = new Stack<NodeTree>();
			Vector2Int vector2Int = new Vector2Int(random.Next(0, width), random.Next(0, height));
			NodeTree nodeTree = new NodeTree(vector2Int, null);
			stack.Push(vector2Int);
			stack2.Push(nodeTree);
			array[ToIndex(vector2Int, width)] = 1;
			while (stack.Count > 0)
			{
				Vector2Int vector2Int2 = stack.Peek();
				NodeTree nodeTree2 = stack2.Peek();
				List<(Vector2Int, int)> list = new List<(Vector2Int, int)>();
				(Vector2Int direction, int dirValue)[] directionsWithVectors = DirectionsWithVectors;
				for (int i = 0; i < directionsWithVectors.Length; i++)
				{
					var (vector2Int3, item) = directionsWithVectors[i];
					Vector2Int vector2Int4 = vector2Int2 + vector2Int3;
					if (IsValidPosition(vector2Int4, width, height) && array[ToIndex(vector2Int4, width)] == 0)
					{
						list.Add((vector2Int4, item));
					}
				}
				if (list.Count > 0)
				{
					var (vector2Int5, num) = Shuffle(list, random)[0];
					array[ToIndex(vector2Int2, width)] |= (byte)num;
					array[ToIndex(vector2Int5, width)] |= (byte)Opposite[num];
					NodeTree nodeTree3 = new NodeTree(vector2Int5, nodeTree2);
					nodeTree2.children.Add(nodeTree3);
					stack.Push(vector2Int5);
					stack2.Push(nodeTree3);
					array[ToIndex(vector2Int5, width)] = 1;
				}
				else
				{
					stack.Pop();
					stack2.Pop();
				}
			}
			return nodeTree;
		}

		private static int ToIndex(Vector2Int position, int width)
		{
			return position.x * width + position.y;
		}

		private static Vector2Int ToPosition(int index, int width)
		{
			return new Vector2Int(index / width, index % width);
		}

		private static bool IsValidPosition(Vector2Int position, int width, int height)
		{
			if (position.x >= 0 && position.x < width && position.y >= 0)
			{
				return position.y < height;
			}
			return false;
		}

		private static List<T> Shuffle<T>(List<T> list, System.Random rand)
		{
			int num = list.Count;
			while (num > 1)
			{
				int index = rand.Next(num);
				num--;
				T value = list[num];
				list[num] = list[index];
				list[index] = value;
			}
			return list;
		}

		static Maze()
		{
			Opposite = new Dictionary<int, int>
			{
				{ 1, 4 },
				{ 2, 8 },
				{ 4, 1 },
				{ 8, 2 }
			};
			DirectionsWithVectors = new (Vector2Int, int)[4]
			{
				(new Vector2Int(-1, 0), 1),
				(new Vector2Int(0, 1), 2),
				(new Vector2Int(1, 0), 4),
				(new Vector2Int(0, -1), 8)
			};
		}
	}
}
