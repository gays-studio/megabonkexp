using System;
using Cpp2IlInjected;
using UnityEngine;

namespace Rewired.Glyphs
{
	[Serializable]
	public class ControllerElementGlyphSelectorOptions
	{
		[Tooltip("Determines if the Player's last active controller is used for glyph selection.")]
		[SerializeField]
		private bool _useLastActiveController;

		[Tooltip("List of controller type priority. First in list corresponds to highest priority. This determines which controller types take precedence when displaying glyphs. If use last active controller is enabled, the active controller will always take priority, however, if there is no last active controller, selection will fall back based on this priority. In addition, keyboard and mouse are treated as a single controller for the purposes of glyph handling, so to prioritze keyboard over mouse or vice versa, the one that is lower in the list will take precedence.")]
		[SerializeField]
		private ControllerType[] _controllerTypeOrder;

		private static ControllerElementGlyphSelectorOptions s_defaultOptions;

		public bool useLastActiveController
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21ECEF3) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public ControllerType[] controllerTypeOrder
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21ECF14) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21ECF24) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		public static ControllerElementGlyphSelectorOptions defaultOptions
		{
			get
			{
				throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21ECF98) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x21ED0FA) is corrupt (FieldRead is null) and cannot be created as IL.");
			}
		}

		public virtual bool TryGetControllerTypeOrder(int index, out ControllerType controllerType)
		{
			throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x21ECF44) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public ControllerElementGlyphSelectorOptions()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21ED07F) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
