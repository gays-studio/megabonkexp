using Cpp2IlInjected;
using UnityEngine;

namespace Rewired.Glyphs.UnityUI
{
	[AddComponentMenu("Rewired/Glyphs/Unity UI/Unity UI Controller Element Glyph")]
	public class UnityUIControllerElementGlyph : ControllerElementGlyph
	{
		protected override GameObject GetDefaultGlyphOrTextPrefab()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21F0340) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}
	}
}
