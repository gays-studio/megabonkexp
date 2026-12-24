using System;
using Cpp2IlInjected;
using UnityEngine;

namespace Rewired.Glyphs
{
	public abstract class GlyphOrTextBase : MonoBehaviour
	{
		[Flags]
		protected enum TypeFlags
		{
			None = 0,
			Glyph = 1,
			Text = 2,
			All = -1
		}

		protected abstract string textString { get; set; }

		public abstract void ShowText(string text);

		public abstract void ShowGlyph(object glyph);

		public virtual void Hide()
		{
			throw new AnalysisFailedException("No IL was generated.");
		}

		protected abstract void Hide(TypeFlags flags);
	}
	public abstract class GlyphOrTextBase<TGlyphComponent, TGlyphGraphic, TTextComponent> : GlyphOrTextBase where TGlyphComponent : Behaviour where TGlyphGraphic : class where TTextComponent : Behaviour
	{
		[SerializeField]
		private TTextComponent _textComponent;

		[SerializeField]
		private TGlyphComponent _glyphComponent;

		public TTextComponent textComponent
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x34587A4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x34587B4) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		public TGlyphComponent glyphComponent
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x34587C4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x34587D4) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		protected abstract TGlyphGraphic glyphGraphic { get; set; }

		public override void ShowText(string text)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x345882A) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public override void ShowGlyph(object glyph)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x3458978) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public virtual void ShowGlyph(TGlyphGraphic glyph)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x3458B0A) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		protected override void Hide(TypeFlags flags)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x3458C4C) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}
	}
}
