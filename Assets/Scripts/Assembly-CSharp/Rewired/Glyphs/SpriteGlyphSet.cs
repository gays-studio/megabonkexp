using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace Rewired.Glyphs
{
	[Serializable]
	public class SpriteGlyphSet : GlyphSet
	{
		[Serializable]
		public class Entry : EntryBase<Sprite>
		{
			public Entry()
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21F032E) is corrupt (Mismatched instance parameter. Expecting an instance of Rewired.Glyphs.GlyphSet+EntryBase`1, actually {'this' (function parameter, type Rewired.Glyphs.SpriteGlyphSet+Entry)}) and cannot be created as IL.");
			}
		}

		[Tooltip("The list of glyphs.")]
		[SerializeField]
		private List<Entry> _glyphs;

		public List<Entry> glyphs
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21F01E4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21F01F4) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		public override int glyphCount
		{
			get
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21F0227) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		public override EntryBase GetEntry(int index)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21F0290) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}
	}
}
