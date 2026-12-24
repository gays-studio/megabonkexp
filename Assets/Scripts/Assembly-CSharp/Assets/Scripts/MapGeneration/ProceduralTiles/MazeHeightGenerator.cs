using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.MapGeneration.ProceduralTiles
{
	public class MazeHeightGenerator
	{
		public static void GenerateHeight(ProceduralTileGeneration tileGeneration, NodeTree startNode, int seed, MapParameters mapParameters)
		{
			switch (mapParameters.heightGenerationStrategy)
			{
			case EHeightGenerationStrategy.Hein:
				GenerateHeightHein(tileGeneration, startNode, seed, mapParameters);
				break;
			case EHeightGenerationStrategy.Me:
				GenerateHeightMe(tileGeneration, startNode, seed, mapParameters);
				break;
			}
		}

		public static void GenerateHeightHein(ProceduralTileGeneration tileGeneration, NodeTree startNode, int seed, MapParameters mapParameters)
		{
			IHeightBiasStrategy heightBiasStrategy = new GaussianHeightBias();
			if (mapParameters.biasStrategy == EBiasStrategy.Linear)
			{
				heightBiasStrategy = new LinearHeightBias();
			}
			List<NodeTree> list = new List<NodeTree>();
			System.Random random = new System.Random(seed);
			int num = 0;
			NodeTree nodeTree = startNode;
			while (nodeTree != null)
			{
				NodeTree nextNodeTree = null;
				bool flag = false;
				if (nodeTree.children.Count > 0)
				{
					for (int i = 0; i < nodeTree.children.Count; i++)
					{
						if (i == 0)
						{
							nextNodeTree = nodeTree.children[i];
						}
						else
						{
							list.Add(nodeTree.children[i]);
						}
					}
				}
				else if (list.Count > 0)
				{
					nextNodeTree = list[0];
					list.RemoveAt(0);
					flag = true;
				}
				Vector2Int position = nodeTree.position;
				bool flag2 = nodeTree.children.Count == 1 && nodeTree.children[0] == nextNodeTree;
				bool flag3 = nodeTree.children.Any((NodeTree x) => x == nextNodeTree);
				bool flag4 = flag2 && nodeTree.parent != null;
				Vector2Int vector2Int = Vector2Int.zero;
				int num2 = 0;
				if (flag4)
				{
					bool flag5 = true;
					if (flag3)
					{
						vector2Int = nextNodeTree.position - nodeTree.position;
						if (vector2Int != nodeTree.position - nodeTree.parent.position)
						{
							flag5 = false;
						}
					}
					if (flag5)
					{
						if (random.NextDouble() < (double)mapParameters.volatility)
						{
							if (nodeTree.yDir == 0)
							{
								num2 = ((random.NextDouble() < 0.5) ? 1 : (-1));
							}
							else
							{
								num2 = ((nodeTree.yDir >= 0) ? 1 : (-1));
							}
						}
						else
						{
							float f = heightBiasStrategy.CalculateBias(position.x, position.y, mapParameters.size, mapParameters.centerHeightTarget, mapParameters.slopeStrength) + mapParameters.yOffset - (float)num;
							if (Mathf.Round(f) > 0f)
							{
								num2 = ((nodeTree.yDir >= 0) ? 1 : 0);
							}
							else if (Mathf.Round(f) < 0f)
							{
								num2 = ((nodeTree.yDir <= 0) ? (-1) : 0);
							}
						}
					}
				}
				int num3 = num + num2;
				int height = ((num2 > 0) ? num : num3);
				nodeTree.height = num3;
				if (nodeTree.children.Count > 0)
				{
					foreach (NodeTree child in nodeTree.children)
					{
						child.yDir = num2;
					}
				}
				if (num2 < 0)
				{
					vector2Int = -vector2Int;
				}
				tileGeneration.InstantiateTile(position, height, num2, vector2Int);
				tileGeneration.TilePositionToWorldPosition(position);
				nodeTree = nextNodeTree;
				num = num3;
				if (flag)
				{
					num = nodeTree.parent.height;
				}
			}
		}

		public static void GenerateHeightMe(ProceduralTileGeneration proceduralTileGeneration, NodeTree startNode, int seed, MapParameters mapParameters)
		{
			System.Random random = new System.Random(seed);
			List<NodeTree> list = new List<NodeTree>();
			int num = 0;
			NodeTree nodeTree = startNode;
			while (nodeTree != null)
			{
				NodeTree nextNodeTree = null;
				bool flag = false;
				if (nodeTree.children.Count > 0)
				{
					for (int i = 0; i < nodeTree.children.Count; i++)
					{
						if (i == 0)
						{
							nextNodeTree = nodeTree.children[i];
						}
						else
						{
							list.Add(nodeTree.children[i]);
						}
					}
				}
				else if (list.Count > 0)
				{
					nextNodeTree = list[0];
					list.RemoveAt(0);
					flag = true;
				}
				Vector2Int position = nodeTree.position;
				Vector2Int vector2Int = Vector2Int.zero;
				int num2 = 0;
				bool flag2 = nodeTree.children.Count == 1 && nodeTree.children[0] == nextNodeTree;
				bool flag3 = nodeTree.children.Any((NodeTree x) => x == nextNodeTree);
				if (flag2 && nodeTree.parent != null)
				{
					bool flag4 = true;
					if (flag3)
					{
						vector2Int = nextNodeTree.position - nodeTree.position;
						if (vector2Int != nodeTree.position - nodeTree.parent.position)
						{
							flag4 = false;
						}
					}
					else
					{
						vector2Int = nodeTree.position - nodeTree.parent.position;
					}
					if (flag4 && random.NextDouble() < (double)mapParameters.volatility)
					{
						if (nodeTree.yDir == 0)
						{
							float num3 = Mathf.Exp((float)(-Math.Abs(num)) * mapParameters.flatMapBias);
							if (random.NextDouble() < (double)num3)
							{
								num2 = ((num < 0) ? 1 : (-1));
							}
							else
							{
								num2 = ((random.NextDouble() < 0.5) ? 1 : (-1));
							}
						}
						else
						{
							num2 = ((nodeTree.yDir >= 0) ? 1 : (-1));
						}
					}
				}
				int num4 = num + num2;
				int height = ((num2 > 0) ? num : num4);
				nodeTree.height = num4;
				if (nodeTree.children.Count > 0)
				{
					foreach (NodeTree child in nodeTree.children)
					{
						child.yDir = num2;
					}
				}
				GameObject tilePrefab = ((num2 != 0) ? proceduralTileGeneration.slopeTile : proceduralTileGeneration.flatTile);
				if (num2 < 0)
				{
					vector2Int = -vector2Int;
				}
				Vector2Int vector2Int2 = vector2Int;
				if (nodeTree.parent != null)
				{
					vector2Int2 = nodeTree.position - nodeTree.parent.position;
				}
				Vector3 direction = new Vector3(vector2Int.x, 0f, vector2Int.y);
				Vector3 parentDir = new Vector3(vector2Int2.x, 0f, vector2Int2.y);
				proceduralTileGeneration.InstantiateTile(position, height, tilePrefab, direction, parentDir);
				nodeTree = nextNodeTree;
				num = num4;
				if (flag)
				{
					num = nodeTree.parent.height;
				}
			}
		}
	}
}
