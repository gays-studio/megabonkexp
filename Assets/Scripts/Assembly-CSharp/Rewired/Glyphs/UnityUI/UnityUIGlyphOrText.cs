using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

namespace Rewired.Glyphs.UnityUI
{
	public class UnityUIGlyphOrText : GlyphOrTextBase<Image, Sprite, Text>
	{
		protected override string textString
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21F0D52) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21F0E06) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}
		}

		protected override Sprite glyphGraphic
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21F0E95) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21F0F16) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}
		}

		public UnityUIGlyphOrText()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21F0F7E) is corrupt (Mismatched instance parameter. Expecting an instance of Rewired.Glyphs.GlyphOrTextBase`3, actually {'this' (function parameter, type Rewired.Glyphs.UnityUI.UnityUIGlyphOrText)}) and cannot be created as IL.");
		}
	}
}
