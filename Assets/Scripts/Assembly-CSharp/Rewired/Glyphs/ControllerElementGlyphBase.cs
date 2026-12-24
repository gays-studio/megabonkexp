using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace Rewired.Glyphs
{
	public abstract class ControllerElementGlyphBase : MonoBehaviour
	{
		protected class GlyphOrTextObject
		{
			private GlyphOrTextBase _glyphOrText;

			private int _frame;

			private bool _isVisible;

			public virtual bool isVisible
			{
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21ECC13) is corrupt (Return value is missing) and cannot be created as IL.");
				}
				protected set
				{
				}
			}

			public GlyphOrTextBase glyphOrText
			{
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21ECC34) is corrupt (Return value is missing) and cannot be created as IL.");
				}
				set
				{
					throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21ECC44) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
				}
			}

			public GlyphOrTextObject(GlyphOrTextBase glyphOrText)
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21ECBE5) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}

			public virtual void ShowGlyph(object glyph)
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21ECC9A) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
			}

			public virtual void ShowText(string text)
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21ECD2A) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
			}

			public virtual void Hide()
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21ECDB6) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
			}

			public virtual void HideIfIdle()
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21ECE0B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}

			public virtual void Destroy()
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21ECE8B) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
			}
		}

		public enum AllowedTypes
		{
			All = 0,
			Glyphs = 1,
			Text = 2
		}

		[Tooltip("If set, when glyph/text objects are created, they will be instantiated from this prefab. If left blank, the global default prefab will be used.")]
		[SerializeField]
		private GameObject _glyphOrTextPrefab;

		[Tooltip("Determines what types of objects are allowed.")]
		[SerializeField]
		private AllowedTypes _allowedTypes;

		[NonSerialized]
		private readonly List<GlyphOrTextObject> _entries;

		[NonSerialized]
		private List<object> _tempGlyphs;

		[NonSerialized]
		private GameObject _lastGlyphOrTextPrefab;

		public virtual GameObject glyphOrTextPrefab
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21EBDA4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21EBDB4) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		public virtual AllowedTypes allowedTypes
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21EBDE3) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		protected List<GlyphOrTextObject> entries
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21EBE04) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		protected virtual void Awake()
		{
		}

		protected virtual void Start()
		{
		}

		protected virtual void OnDestroy()
		{
		}

		protected virtual void OnEnable()
		{
		}

		protected virtual void OnDisable()
		{
		}

		protected virtual void Update()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21EBBA2) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public virtual void RequireRebuild()
		{
			throw new AnalysisFailedException("No IL was generated.");
		}

		protected virtual void ClearObjects()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21EBEDC) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		protected virtual void EvaluateObjectVisibility()
		{
			throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x21EBFC3) is corrupt (FieldRead is null) and cannot be created as IL.");
		}

		protected virtual void EvaluateObjectVisibility(Transform transform)
		{
			throw new AnalysisFailedException("No IL was generated.");
		}

		protected virtual void EvaluateObjectVisibility(Transform transform, List<GlyphOrTextObject> entries)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21EC07A) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		protected virtual int ShowGlyphsOrText(ActionElementMap actionElementMap, Transform parent, List<GlyphOrTextObject> entries)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21EC1CE) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected virtual int ShowGlyphsOrText(ActionElementMap actionElementMap)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21EC46C) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		protected virtual int ShowGlyphsOrText(ControllerElementIdentifier elementIdentifier, AxisRange axisRange, Transform parent, List<GlyphOrTextObject> entries)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21EC4D9) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected virtual int ShowGlyphsOrText(ControllerElementIdentifier elementIdentifier, AxisRange axisRange)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21EC63F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		protected virtual void Hide()
		{
			throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x21EC6C3) is corrupt (FieldRead is null) and cannot be created as IL.");
		}

		protected virtual GameObject GetGlyphOrTextPrefabOrDefault()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21EC756) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		protected abstract GameObject GetDefaultGlyphOrTextPrefab();

		protected virtual bool CreateObjectsAsNeeded(Transform parent, List<GlyphOrTextObject> entries, int count)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21EC892) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		protected virtual bool IsAllowed(AllowedTypes allowedType)
		{
			throw new AnalysisFailedException("An action of type EqualRegisterSetAction at (0x21ECC05) is corrupt (Missing a comparison argument) and cannot be created as IL.");
		}

		protected static int GetGlyphs(ActionElementMap actionElementMap, List<object> results)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21EC3EA) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected ControllerElementGlyphBase()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21EBD31) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
