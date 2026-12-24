using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using Rewired.Interfaces;
using UnityEngine;

namespace Rewired.Glyphs
{
	public class GlyphProvider : MonoBehaviour, IGlyphProvider
	{
		[SerializeField]
		[Tooltip("Determines if glyphs should be fetched immediately in bulk when available. If false, glyphs will be fetched when queried.")]
		private bool _prefetch;

		[SerializeField]
		[Tooltip("A list of glyph set collections. At least one collection must be assigned.")]
		private List<GlyphSetCollection> _glyphSetCollections;

		[NonSerialized]
		private readonly Dictionary<string, object> _glyphs;

		[NonSerialized]
		private bool _initialized;

		public bool prefetch
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21ED2C3) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21ED2FE) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}
		}

		public List<GlyphSetCollection> glyphSetCollections
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21ED414) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21ED424) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		protected Dictionary<string, object> glyphs
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21ED594) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		protected virtual void OnEnable()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21ED5A8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected virtual void OnDisable()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21ED606) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected virtual void Update()
		{
		}

		protected virtual void TrySetGlyphProvider()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21ED7FE) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		protected virtual bool Initialize()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21EDAAA) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void Reload()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21ED47B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		bool IGlyphProvider.TryGetGlyph(string key, out object result)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21EE37E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public GlyphProvider()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21EE409) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
