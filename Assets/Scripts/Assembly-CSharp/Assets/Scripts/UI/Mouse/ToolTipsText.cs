using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;

namespace Assets.Scripts.UI.Mouse
{
	public class ToolTipsText : MonoBehaviour
	{
		public delegate void HoverOnLinkEvent(string keyword, Vector3 mousePos);

		public delegate void CloseTooltipEvent();

		private TMP_Text tmpTextBox;

		private Canvas canvas;

		private UnityEngine.Camera camera;

		private RectTransform textBoxRectTransform;

		private int currentlyActiveLinkedElement;

		[CompilerGenerated]
		private static HoverOnLinkEvent m_OnHoverOnLinkEvent;

		[CompilerGenerated]
		private static CloseTooltipEvent m_OnCloseTooltipEvent;

		public static Action<string, Vector2> A_OpenTooltip;

		public static Action<string> A_CloseTooltip;

		private float readyTime;

		private Vector3 lastPos;

		private bool hasVisibleMouse;

		public static event HoverOnLinkEvent OnHoverOnLinkEvent
		{
			[CompilerGenerated]
			add
			{
				throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x22108A3) is corrupt (FieldRead is null) and cannot be created as IL.");
			}
			[CompilerGenerated]
			remove
			{
				throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x2210943) is corrupt (FieldRead is null) and cannot be created as IL.");
			}
		}

		public static event CloseTooltipEvent OnCloseTooltipEvent
		{
			[CompilerGenerated]
			add
			{
				throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x22109F4) is corrupt (FieldRead is null) and cannot be created as IL.");
			}
			[CompilerGenerated]
			remove
			{
				throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x2210AB4) is corrupt (FieldRead is null) and cannot be created as IL.");
			}
		}

		private void Awake()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2210B58) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void OnEnable()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2210C26) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void Update()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2210C4A) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void CheckForLinkAtMousePosition()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2210CED) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private Vector3 GetLinkPosition(TMP_LinkInfo linkInfo, float verticalOffset = 10f)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2210FFE) is corrupt (Mismatched instance parameter. Expecting an instance of TMPro.TMP_Text, actually {'this' (function parameter, type Assets.Scripts.UI.Mouse.ToolTipsText)}) and cannot be created as IL.");
		}

		private void OnDisable()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2211217) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public ToolTipsText()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22112A0) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
