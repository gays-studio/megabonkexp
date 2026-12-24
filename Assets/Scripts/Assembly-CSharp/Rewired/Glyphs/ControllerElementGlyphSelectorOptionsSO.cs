using System;
using Cpp2IlInjected;
using UnityEngine;

namespace Rewired.Glyphs
{
	[Serializable]
	public class ControllerElementGlyphSelectorOptionsSO : ControllerElementGlyphSelectorOptionsSOBase
	{
		[SerializeField]
		private ControllerElementGlyphSelectorOptions _options;

		public override ControllerElementGlyphSelectorOptions options
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21ED124) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}
	}
}
