using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rewired.Glyphs.UnityUI
{
	public class UnityUIGlyphOrTextTMPro : GlyphOrTextBase<Image, Sprite, TMP_Text>
	{
		protected override string textString
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21F0FE2) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21F1096) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}
		}

		protected override Sprite glyphGraphic
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21F1125) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21F11A6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}
		}

		public UnityUIGlyphOrTextTMPro()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21F120E) is corrupt (Mismatched instance parameter. Expecting an instance of Rewired.Glyphs.GlyphOrTextBase`3, actually {'this' (function parameter, type Rewired.Glyphs.UnityUI.UnityUIGlyphOrTextTMPro)}) and cannot be created as IL.");
		}
	}
}
