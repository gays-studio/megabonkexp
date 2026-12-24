using System;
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

		public static Action<string, Vector2> A_OpenTooltip;

		public static Action<string> A_CloseTooltip;

		private float readyTime;

		private Vector3 lastPos;

		private bool hasVisibleMouse;

		public static event HoverOnLinkEvent OnHoverOnLinkEvent;

		public static event CloseTooltipEvent OnCloseTooltipEvent;

		private void Awake()
		{
			tmpTextBox = GetComponent<TMP_Text>();
			canvas = GetComponentInParent<Canvas>();
			textBoxRectTransform = GetComponent<RectTransform>();
			if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
			{
				camera = null;
			}
			else
			{
				camera = canvas.worldCamera;
			}
		}

		private void OnEnable()
		{
			readyTime = Time.time + 1f;
		}

		private void Update()
		{
			if (Time.time < readyTime)
			{
				lastPos = new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0f);
			}
			else
			{
				CheckForLinkAtMousePosition();
			}
		}

		private void CheckForLinkAtMousePosition()
		{
			Vector3 vector = new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0f);
			if ((lastPos - vector).sqrMagnitude < 0.1f)
			{
				return;
			}
			if (!TMP_TextUtilities.IsIntersectingRectTransform(textBoxRectTransform, vector, camera))
			{
				if (currentlyActiveLinkedElement != -1)
				{
					A_CloseTooltip?.Invoke(tmpTextBox.textInfo.linkInfo[currentlyActiveLinkedElement].GetLinkID());
					currentlyActiveLinkedElement = -1;
				}
				return;
			}
			int num = TMP_TextUtilities.FindIntersectingLink(tmpTextBox, vector, camera);
			if (currentlyActiveLinkedElement != num)
			{
				if (currentlyActiveLinkedElement != -1)
				{
					A_CloseTooltip?.Invoke(tmpTextBox.textInfo.linkInfo[currentlyActiveLinkedElement].GetLinkID());
					currentlyActiveLinkedElement = -1;
				}
				if (num != -1)
				{
					TMP_LinkInfo linkInfo = tmpTextBox.textInfo.linkInfo[num];
					currentlyActiveLinkedElement = num;
					lastPos = vector;
					A_OpenTooltip?.Invoke(linkInfo.GetLinkID(), GetLinkPosition(linkInfo));
				}
			}
		}

		private Vector3 GetLinkPosition(TMP_LinkInfo linkInfo, float verticalOffset = 10f)
		{
			TMP_CharacterInfo tMP_CharacterInfo = tmpTextBox.textInfo.characterInfo[linkInfo.linkTextfirstCharacterIndex];
			TMP_CharacterInfo tMP_CharacterInfo2 = tmpTextBox.textInfo.characterInfo[linkInfo.linkTextfirstCharacterIndex + linkInfo.linkTextLength - 1];
			Vector3 vector = tmpTextBox.textInfo.meshInfo[tMP_CharacterInfo.materialReferenceIndex].vertices[tMP_CharacterInfo.vertexIndex + 1];
			Vector3 vector2 = tmpTextBox.textInfo.meshInfo[tMP_CharacterInfo2.materialReferenceIndex].vertices[tMP_CharacterInfo2.vertexIndex + 2];
			Vector3 position = (vector + vector2) * 0.5f;
			position.y += verticalOffset;
			Vector3 worldPoint = textBoxRectTransform.TransformPoint(position);
			return RectTransformUtility.WorldToScreenPoint(camera, worldPoint);
		}

		private void OnDisable()
		{
			if (currentlyActiveLinkedElement != -1)
			{
				A_CloseTooltip?.Invoke(tmpTextBox.textInfo.linkInfo[currentlyActiveLinkedElement].GetLinkID());
				currentlyActiveLinkedElement = -1;
			}
		}

		public ToolTipsText()
		{
			currentlyActiveLinkedElement = -1;
		}
	}
}
