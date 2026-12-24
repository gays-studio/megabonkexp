using System;
using Cpp2IlInjected;

namespace Rewired.Glyphs
{
	public abstract class ControllerElementGlyph : ControllerElementGlyphBase
	{
		[NonSerialized]
		private ActionElementMap _actionElementMap;

		[NonSerialized]
		private ControllerElementIdentifier _controllerElementIdentifier;

		[NonSerialized]
		private AxisRange _axisRange;

		public ActionElementMap actionElementMap
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21EBA04) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21EBA14) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		public ControllerElementIdentifier controllerElementIdentifier
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21EBA24) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21EBA34) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		public AxisRange axisRange
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21EBA43) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		protected override void Update()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21EBABE) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}
