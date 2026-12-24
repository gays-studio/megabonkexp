using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class UiTextPopup : MonoBehaviour
{
	public TextMeshProUGUI t_text;

	public GameObject parent;

	public CanvasGroup canvasGroup;

	private float startFadeTime;

	private float fadeTime;

	private float upSpeed;

	private float scaleSpeed;

	private Vector3 desiredScale;

	public RandomSfx sfx;

	public RectTransform overlayCanvas;

	private bool fading;

	private float fadeTimer;

	public Vector2 TransformCameraToOverlaySpace(Vector3 position)
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21B17C0) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public void SetTextCameraSpace(string text, Vector3 position, Color color, float desiredScale = 1f)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B17D3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (4)) and cannot be created as IL.");
	}

	public void SetText(string text, Vector3 position, Color color, float desiredScale = 1f)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21A6BB9) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type UiTextPopup)}) and cannot be created as IL.");
	}

	private void StartFade()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21B1800) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B185C) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void HideObject()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21B1AE8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
