using System;
using System.Collections.Generic;
using Cpp2IlInjected;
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
			throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x2250F42) is corrupt (Missing created local or type of array) and cannot be created as IL.");
		}

		private static int ToIndex(Vector2Int position, int width)
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x225173A) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		private static Vector2Int ToPosition(int index, int width)
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x225176C) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		private static bool IsValidPosition(Vector2Int position, int width, int height)
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanOrEqualToAction at (0x2251746) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static List<T> Shuffle<T>(List<T> list, System.Random rand)
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x26BFB89) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		static Maze()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22517DD) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
