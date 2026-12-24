using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

namespace Rewired.Glyphs
{
	[Serializable]
	public class GlyphSetCollection : ScriptableObject
	{
		[CompilerGenerated]
		private sealed class _003CIterateSetsRecursively_003Ed__9 : IEnumerable<GlyphSet>, IEnumerable, IEnumerator<GlyphSet>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private GlyphSet _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			private List<GlyphSetCollection> processedCollections;

			public List<GlyphSetCollection> _003C_003E3__processedCollections;

			public GlyphSetCollection _003C_003E4__this;

			private int _003CsetCount_003E5__2;

			private int _003CcollectionCount_003E5__3;

			private int _003Ci_003E5__4;

			private IEnumerator<GlyphSet> _003C_003E7__wrap4;

			GlyphSet IEnumerator<GlyphSet>.Current
			{
				[DebuggerHidden]
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21EF234) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21EF284) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			[DebuggerHidden]
			public _003CIterateSetsRecursively_003Ed__9(int _003C_003E1__state)
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21EE7D4) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21EE80A) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}

			private bool MoveNext()
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21EE94E) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void _003C_003Em__Finally1()
			{
				throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21EF1B0) is corrupt (Instance or field is null) and cannot be created as IL.");
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21EF250) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
			}

			[DebuggerHidden]
			IEnumerator<GlyphSet> IEnumerable<GlyphSet>.GetEnumerator()
			{
				throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21EF2B8) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21EF340) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}
		}

		[Tooltip("The list of glyph sets.")]
		[SerializeField]
		private List<GlyphSet> _sets;

		[Tooltip("The list of glyph set collections.")]
		[SerializeField]
		private List<GlyphSetCollection> _collections;

		public List<GlyphSet> sets
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21EE4B4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21EE4C4) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		public List<GlyphSetCollection> collections
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21EE4D4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21EE521) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		public virtual IEnumerable<GlyphSet> IterateSetsRecursively()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21EE685) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		[IteratorStateMachine(typeof(_003CIterateSetsRecursively_003Ed__9))]
		protected virtual IEnumerable<GlyphSet> IterateSetsRecursively(List<GlyphSetCollection> processedCollections)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21EE754) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private static void LogCircularDependency()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21EE62E) is corrupt (Local il2cppMethodInfo is a function parameter but is missing its parameter definition) and cannot be created as IL.");
		}
	}
}
