using System;
using Cpp2IlInjected;
using UnityEngine;

namespace Rewired.Glyphs.UnityUI
{
	public abstract class UnityUIControllerElementGlyphBase : ControllerElementGlyphBase
	{
		private static GameObject s_defaultGlyphOrTextPrefab;

		private static Func<GameObject> s_defaultGlyphOrTextPrefabProvider;

		public static GameObject defaultGlyphOrTextPrefab
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21F03AF) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x21F07FA) is corrupt (FieldRead is null) and cannot be created as IL.");
			}
		}

		public static Func<GameObject> defaultGlyphOrTextPrefabProvider
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21F0853) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.Il2CppString) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21F0895) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		protected override GameObject GetDefaultGlyphOrTextPrefab()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21F0410) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private static GameObject CreateDefaultGlyphOrTextPrefab()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21F0521) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
