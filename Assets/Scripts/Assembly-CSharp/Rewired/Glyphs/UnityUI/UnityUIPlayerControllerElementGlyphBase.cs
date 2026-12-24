using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace Rewired.Glyphs.UnityUI
{
	public abstract class UnityUIPlayerControllerElementGlyphBase : UnityUIControllerElementGlyphBase
	{
		[Tooltip("Optional reference to an object that defines options. If blank, the global default options will be used.")]
		[SerializeField]
		private ControllerElementGlyphSelectorOptionsSOBase _options;

		[Tooltip("The range of the Action for which to show glyphs / text. This determines whether to show the glyph for an axis-type Action (ex: Move Horizontal), or the positive/negative pole of an Action (ex: Move Right). For button-type Actions, Full and Positive are equivalent.")]
		[SerializeField]
		private AxisRange _actionRange;

		[Tooltip("Optional parent Transform of the first group of instantiated glyph / text objects. If an axis-type Action is bound to multiple elements, the glyphs bound to the negative pole of the Action will be instantiated under this Transform. This allows you to separate negative and positive groups in order to stack glyph groups horizontally or vertically, for example. If an Action is only bound to one element, the glyph will be instantiated under this transform. If blank, objects will be created as children of this object's Transform.")]
		[SerializeField]
		private Transform _group1;

		[Tooltip("Optional parent Transform of the second group of instantiated glyph / text objects. If an axis-type Action is bound to multiple elements, the glyphs bound to the positive pole of the Action will be instantiated under this Transform. This allows you to separate negative and positive groups in order to stack glyph groups horizontally or vertically, for example. If an Action is only bound to one element, the glyph will be instantiated under group1 instead. If blank, objects will be created as children of either group1 if set or the object's Transform.")]
		[SerializeField]
		private Transform _group2;

		[NonSerialized]
		private List<ActionElementMap> _tempAems;

		[NonSerialized]
		private List<ActionElementMap> _tempCombinedElementAems;

		[NonSerialized]
		private readonly List<GlyphOrTextObject> _group1Objects;

		[NonSerialized]
		private readonly List<GlyphOrTextObject> _group2Objects;

		public virtual ControllerElementGlyphSelectorOptionsSOBase options
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21F16D4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21F16E4) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		public abstract int playerId { get; set; }

		public abstract int actionId { get; set; }

		public virtual AxisRange actionRange
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21F1713) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public virtual Transform group1
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21F1734) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21F1744) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		public virtual Transform group2
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21F1774) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21F1784) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		protected virtual bool isMousePrioritizedOverKeyboard
		{
			get
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21F17DE) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		protected virtual bool TryGetControllerTypeOrder(int index, out ControllerType controllerType)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21F184B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected override void Update()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21F18FA) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected override void ClearObjects()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21F1A77) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected virtual bool ShowBinding(ActionElementMap actionElementMap)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21F1AE7) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected virtual bool ShowSplitAxisBindings(ActionElementMap negativeAem, ActionElementMap positiveAem)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21F1B8C) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected override void EvaluateObjectVisibility()
		{
			throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x21F1DB1) is corrupt (FieldRead is null) and cannot be created as IL.");
		}

		protected virtual int ShowGlyphsOrText(IList<ActionElementMap> bindings, Transform parent, List<GlyphOrTextObject> objects)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21F1EBC) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected override void Hide()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21F2067) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		protected virtual Transform GetObjectGroupTransform(int groupIndex)
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanOrEqualToAction at (0x21F2198) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected virtual ControllerElementGlyphSelectorOptions GetOptionsOrDefault()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21F2337) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		protected UnityUIPlayerControllerElementGlyphBase()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21F1605) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
