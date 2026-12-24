using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.MapGeneration.ProceduralTiles
{
	public class NodeTree
	{
		public int height;

		public int yDir;

		public Vector2Int position
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22519F4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public NodeTree parent
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2251A14) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2251A24) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		public List<NodeTree> children
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2251A34) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2251A44) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		public NodeTree(Vector2Int position, NodeTree parent)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22516FE) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override string ToString()
		{
			throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x2251AF1) is corrupt (Missing created local or type of array) and cannot be created as IL.");
		}
	}
}
