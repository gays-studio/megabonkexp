using Cpp2IlInjected;
using UnityEngine;

namespace Rewired.Glyphs.UnityUI
{
	[AddComponentMenu("Rewired/Glyphs/Unity UI/Unity UI Default Controller Element Glyph Settings")]
	public class UnityUIDefaultControllerElementGlyphSettings : DefaultControllerElementGlyphSettingsBase
	{
		protected override void SetDefaultGlyphOrTextPrefab()
		{
			throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x21F08EB) is corrupt (FieldRead is null) and cannot be created as IL.");
		}
	}
}
